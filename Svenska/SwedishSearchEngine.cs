using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;

namespace Svenska
{
    internal class SwedishSearchOptions
    {
        public bool MatchWholeWord;
        public bool FromRootOnly;
        public bool IncludeSpaces;
        public bool IncludeDashes;
        public bool IgnoreUmlauts;
        /// <summary>English from-root search also tries a leading "to " (LesMots). Not persisted.</summary>
        public bool AcceptToPrefixForVerbs;
        /// <summary>Search Options umlaut items apply only to Swedish search. Not persisted.</summary>
        public bool UmlautChoicesEnabled = true;

        public static SwedishSearchOptions FromPersistedSettings()
        {
            var options = new SwedishSearchOptions();
            if (!Properties.Settings.Default.sessionPersistSearchChoices)
                return options;
            options.MatchWholeWord = Properties.Settings.Default.searchMatchWholeWord;
            options.FromRootOnly = Properties.Settings.Default.searchFromRootOnly;
            if (options.MatchWholeWord) options.FromRootOnly = true;
            options.IncludeSpaces = Properties.Settings.Default.searchIncludeSpaces;
            options.IncludeDashes = Properties.Settings.Default.searchIncludeDashes;
            options.IgnoreUmlauts = Properties.Settings.Default.searchIgnoreUmlauts;
            return options;
        }

        public void PersistIfEnabled()
        {
            Properties.Settings.Default.searchMatchWholeWord = MatchWholeWord;
            Properties.Settings.Default.searchFromRootOnly = FromRootOnly;
            Properties.Settings.Default.searchIncludeSpaces = IncludeSpaces;
            Properties.Settings.Default.searchIncludeDashes = IncludeDashes;
            Properties.Settings.Default.searchIgnoreUmlauts = IgnoreUmlauts;
            Properties.Settings.Default.Save();
        }
    }

    internal static class SwedishSearchEngine
    {
        public static string StripLine(string input, bool removeDiacritical)
        {
            input = input.Replace("\'", "\u2019");
            input = input.Replace("\'", "\u2019");
            input = input.Replace("`", "");
            input = input.Replace("?", "");
            input = input.Replace("!", "");
            input = input.Replace("–", "-");
            input = input.Replace("–", "-");
            input = input.Replace("_", " ");
            input = input.Replace(".", "");
            input = input.Replace(";", "");
            input = input.Trim();
            if (removeDiacritical)
            {
                string stFormD = input.Normalize(NormalizationForm.FormD);
                int len = stFormD.Length;
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < len; i++)
                {
                    UnicodeCategory uc = CharUnicodeInfo.GetUnicodeCategory(stFormD[i]);
                    if (uc != UnicodeCategory.NonSpacingMark)
                        sb.Append(stFormD[i]);
                }
                return sb.ToString().Normalize(NormalizationForm.FormC);
            }
            return input;
        }

        public static string NormalizeSwedishSearchKey(string input)
        {
            input = input.Replace("\n", string.Empty);
            input = input.Replace("\r", string.Empty);
            input = input.Replace("\'", "\u2019");
            input = input.Replace("\'", "\u2019");
            input = input.Replace("`", string.Empty);
            input = input.Replace("–", "-");
            input = input.Replace("?", string.Empty);
            input = input.Replace("!", string.Empty);
            input = input.Replace(";", string.Empty);
            input = input.Replace(",", string.Empty);
            input = input.Replace(".", string.Empty);
            input = input.Replace("_", " ");
            return input.Trim();
        }

        public static string NormalizeSearchText(string input)
        {
            return StripLine(input ?? "", true).ToLowerInvariant();
        }

        public static List<int> SearchByIdNum(DataTable swedish, int idNum)
        {
            var results = new List<int>();
            if (idNum > 0 && idNum <= swedish.Rows.Count)
                results.Add(idNum);
            return results;
        }

        public static List<int> SearchSwedish(DataTable table, string swedishInput, SwedishSearchOptions options)
        {
            return SearchTargetLanguage(table, "Swedish", swedishInput, options);
        }

        public static List<int> SearchTargetLanguage(DataTable table, string wordColumn, string searchInput, SwedishSearchOptions options)
        {
            var results = new List<int>();
            string strippedInput = NormalizeSwedishSearchKey(searchInput);
            if (strippedInput.Length == 0 || string.IsNullOrEmpty(wordColumn))
                return results;
            foreach (DataRow row in table.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;
                if (row.IsNull(wordColumn)) continue;
                string fieldWord = row[wordColumn].ToString();
                if (SwedishFieldMatches(fieldWord, searchInput, options))
                    results.Add(Convert.ToInt32(row["IDNum"].ToString()));
            }
            return results;
        }

        public static List<int> SearchEnglish(DataTable swedish, string englishInput, SwedishSearchOptions options)
        {
            var results = new List<int>();
            string searchKey = NormalizeSearchText(englishInput);
            if (searchKey.Length == 0)
                return results;
            foreach (DataRow row in swedish.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;
                string englishWord = row["English"].ToString();
                if (EnglishFieldMatches(englishWord, searchKey, options))
                    results.Add(Convert.ToInt32(row["IDNum"].ToString()));
            }
            return results;
        }

        public static bool SwedishFieldMatches(string swedishWord, string searchInput, SwedishSearchOptions options)
        {
            string strippedWord = ApplySearchCharacterOptions(NormalizeSwedishSearchKey(swedishWord), options);
            string strippedInput = ApplySearchCharacterOptions(NormalizeSwedishSearchKey(searchInput), options);
            // Case-insensitive Swedish matching; umlaut sensitivity remains controlled by IgnoreUmlauts.
            strippedWord = strippedWord.ToLowerInvariant();
            strippedInput = strippedInput.ToLowerInvariant();
            if (strippedInput.Length == 0) return false;
            if (options.MatchWholeWord)
                return SwedishDiacriticAwareEquals(strippedWord, strippedInput, options)
                    || SwedishDiacriticAwareEquals(strippedWord, strippedInput + "_", options);
            if (options.FromRootOnly)
                return SwedishDiacriticAwareStartsWith(strippedWord, strippedInput, options);
            return SwedishDiacriticAwareContains(strippedWord, strippedInput, options);
        }

        public static bool EnglishFieldMatches(string englishWord, string searchKey, SwedishSearchOptions options)
        {
            if (EnglishFieldMatchesCore(englishWord, searchKey, options))
                return true;

            // LesMots: from-root English search also matches a leading "to " so "pull" finds "to pull".
            if (options == null || !options.AcceptToPrefixForVerbs || !options.FromRootOnly)
                return false;
            string compareKey = NormalizeSearchText(searchKey);
            if (compareKey.Length == 0 || NeedleAlreadyHasToPrefix(compareKey))
                return false;
            string trimmed = (searchKey ?? "").Trim();
            if (trimmed.Length == 0) return false;
            return EnglishFieldMatchesCore(englishWord, "to " + trimmed, options);
        }

        private static bool NeedleAlreadyHasToPrefix(string compareKey)
        {
            return compareKey.Equals("to", StringComparison.OrdinalIgnoreCase)
                || compareKey.StartsWith("to ", StringComparison.OrdinalIgnoreCase);
        }

        private static bool EnglishFieldMatchesCore(string englishWord, string searchKey, SwedishSearchOptions options)
        {
            string englishNorm = NormalizeSearchText(englishWord);
            searchKey = NormalizeSearchText(searchKey);
            if (searchKey.Length == 0) return false;

            string[] tokens = englishNorm.Split(GetEnglishSearchSeparators(options), StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length == 0 && englishNorm.Length > 0)
                tokens = new string[] { englishNorm };

            foreach (string sin in tokens)
            {
                string token = sin.Trim();
                if (token.Length == 0) continue;
                if (TokenMatchesSearchKey(token, searchKey, options)) return true;
            }
            return false;
        }

        private static char[] GetEnglishSearchSeparators(SwedishSearchOptions options)
        {
            var seps = new List<char>(new char[] { ';', '|', '/', '(', ')' });
            if (!options.IncludeDashes) seps.Add('-');
            if (!options.IncludeSpaces) seps.Add(' ');
            return seps.ToArray();
        }

        private static string ApplySearchCharacterOptions(string normalized, SwedishSearchOptions options)
        {
            if (!options.IncludeSpaces)
                normalized = normalized.Replace(" ", string.Empty);
            if (!options.IncludeDashes)
                normalized = normalized.Replace("-", string.Empty);
            return normalized;
        }

        private static bool TokenMatchesSearchKey(string token, string searchKey, SwedishSearchOptions options)
        {
            token = ApplySearchCharacterOptions(token, options);
            searchKey = ApplySearchCharacterOptions(searchKey, options);
            if (searchKey.Length == 0) return false;
            if (options.MatchWholeWord)
                return token == searchKey;
            if (options.FromRootOnly)
                return token.StartsWith(searchKey, StringComparison.Ordinal);
            return token.IndexOf(searchKey, StringComparison.Ordinal) >= 0;
        }

        // Same å/ä/ö mapping as Suomi FinnishSearchCharMatchesFieldChar.
        // Inputs are lowercased in SwedishFieldMatches before comparison.
        private static bool SwedishSearchCharMatchesFieldChar(char searchChar, char fieldChar)
        {
            if (searchChar == fieldChar) return true;
            if (searchChar == 'a') return fieldChar == 'ä' || fieldChar == 'å';
            if (searchChar == 'o') return fieldChar == 'ö';
            return false;
        }

        private static bool SwedishCharsMatchForSearch(char searchChar, char fieldChar, SwedishSearchOptions options)
        {
            if (!options.IgnoreUmlauts) return searchChar == fieldChar;
            return SwedishSearchCharMatchesFieldChar(searchChar, fieldChar);
        }

        private static bool SwedishDiacriticAwareEquals(string field, string search, SwedishSearchOptions options)
        {
            if (field.Length != search.Length) return false;
            for (int i = 0; i < search.Length; i++)
                if (!SwedishCharsMatchForSearch(search[i], field[i], options)) return false;
            return true;
        }

        private static bool SwedishDiacriticAwareStartsWith(string field, string search, SwedishSearchOptions options)
        {
            if (field.Length < search.Length) return false;
            for (int i = 0; i < search.Length; i++)
                if (!SwedishCharsMatchForSearch(search[i], field[i], options)) return false;
            return true;
        }

        private static bool SwedishDiacriticAwareContains(string field, string search, SwedishSearchOptions options)
        {
            if (search.Length == 0 || search.Length > field.Length) return false;
            for (int start = 0; start <= field.Length - search.Length; start++)
            {
                bool matched = true;
                for (int i = 0; i < search.Length; i++)
                {
                    if (!SwedishCharsMatchForSearch(search[i], field[start + i], options))
                    {
                        matched = false;
                        break;
                    }
                }
                if (matched) return true;
            }
            return false;
        }

        public static int PositionForIdNum(DataTable swedish, int idNum, int fallbackPosition)
        {
            for (int i = 0; i < swedish.Rows.Count; i++)
            {
                if (swedish.Rows[i].RowState == DataRowState.Deleted) continue;
                if (Convert.ToInt32(swedish.Rows[i]["IDNum"]) == idNum)
                    return i;
            }
            if (idNum > 0 && idNum <= swedish.Rows.Count)
                return idNum - 1;
            return fallbackPosition;
        }
    }
}
