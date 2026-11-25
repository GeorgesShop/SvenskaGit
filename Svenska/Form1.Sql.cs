using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Svenska
{
    public partial class SvenskaForm1
    {
        string lastSqlDownloadPath = "";
        string lastSqlUploadPath = "";
        string sqlPrepareFatalError = "";
        bool _sqlPrepareCompleted;
        bool _sqlDeleteCompleted;

        private static readonly char[] UploadFieldSeparator = new char[] { '\t' };

        // dbo.Swedish physical order: French is column 6 (after English). User5 is column 20.
        private const int SwedishUploadFieldCount = 22;
        private const int SwedishFrenchFieldIndex = 5;
        private const int SwedishWFuncFieldIndex = 9;
        private const int SwedishMemoFieldIndex = 20;
        private const int SwedishFrequencyFieldIndex = 21;

        private const string SwedishExportSql =
            @"SELECT IDNum, Infinitive, Swedish, sLevel, English, French, IPA, Definition, Antonym, WFunc, Tense, AuxFunc, ExFunc, SPhrase, EPhrase, User1, User2, User3, User4, User5, Memo, Frequency FROM dbo.Swedish ORDER BY IDNum";

        /// <summary>
        /// LesMots AddData / Svenska DataForm-style sanitizer for SQL file export:
        /// no tabs/CR/LF in fields; straight apostrophe → typographic lookalike (Excel-safe).
        /// </summary>
        private string StripLine (string input)
        {
            if (input == null) return "";
            input = input.Replace("\'", "\u2019");
            input = input.Replace("\'", "\u2019");
            input = input.Replace("\"", "-");
            input = input.Replace("`", "");
            input = input.Replace("–", "-");
            input = input.Replace("—", "-");
            input = input.Replace("\n", String.Empty);
            input = input.Replace("\r", String.Empty);
            input = input.Replace("\t", " ");
            input = input.Trim();
            return input;
        }

        /// <summary>
        /// Excel treats a whole-cell TRUE/FALSE as boolean. Prefix with apostrophe so Download
        /// keeps vocabulary words (e.g. English "true"/"false") as text. Only exact field match.
        /// </summary>
        private static string ExcelProtectTrueFalse (string text)
        {
            if (String.Equals(text, "true", StringComparison.OrdinalIgnoreCase))
                return "'true";
            if (String.Equals(text, "false", StringComparison.OrdinalIgnoreCase))
                return "'false";
            return text;
        }

        /// <summary>
        /// Reverse Excel boolean / leading-apostrophe forms back to plain true/false text for upload.
        /// Only exact field match — does not alter Swedish words that merely contain those letters.
        /// </summary>
        private static string NormalizeExcelTrueFalseForUpload (string text)
        {
            if (String.IsNullOrEmpty(text)) return text;
            string t = text.Trim();
            // Excel text-prefix apostrophe, or typographic lookalike from a prior StripLine pass.
            if (t.Length >= 2 && (t[0] == '\'' || t[0] == '\u2019'))
                t = t.Substring(1);
            if (String.Equals(t, "true", StringComparison.OrdinalIgnoreCase))
                return "true";
            if (String.Equals(t, "false", StringComparison.OrdinalIgnoreCase))
                return "false";
            return text;
        }

        private string FormatSqlExportField (object value, bool memoField, bool frequencyField)
        {
            if (frequencyField && (value == null || value == DBNull.Value))
                return "0";
            if (value == null || value == DBNull.Value) return "";
            string text = value.ToString().Trim();
            if (memoField) text = text.Replace(",", ";");
            text = StripLine(text);
            if (frequencyField && text == "") return "0";
            return ExcelProtectTrueFalse(text);
        }

        private string UnquoteCsvField (string value)
        {
            if (String.IsNullOrEmpty(value)) return "";
            value = value.Trim();
            if (value.Length >= 2 && value[0] == '"' && value[value.Length - 1] == '"')
                return value.Substring(1, value.Length - 2).Replace("\"\"", "\"");
            return value;
        }

        private string PrepareUploadField (string value)
        {
            value = UnquoteCsvField(value);
            value = NormalizeExcelTrueFalseForUpload(value);
            return StripLine(value);
        }

        /// <summary>
        /// Normalize a TSV row to 22 fields in dbo.Swedish order (French after English).
        /// Excel/TSV often drops trailing empty Memo/Frequency (20 fields) or Frequency (21).
        /// Old 21-column files (no French) get an empty French inserted after English.
        /// </summary>
        private string[] SplitUploadFields (string tabLine)
        {
            if (tabLine == null) tabLine = "";
            string[] grid = tabLine.Split(UploadFieldSeparator);
            return NormalizeUploadFieldArray(grid);
        }

        private static string[] PadUploadFields (string[] grid, int length)
        {
            if (grid.Length >= length) return grid;
            string[] padded = new string[length];
            Array.Copy(grid, padded, grid.Length);
            for (int i = grid.Length; i < length; i++)
                padded[i] = "";
            return padded;
        }

        private static string[] InsertUploadField (string[] grid, int index, string value)
        {
            string[] inserted = new string[grid.Length + 1];
            Array.Copy(grid, 0, inserted, 0, index);
            inserted[index] = value ?? "";
            Array.Copy(grid, index, inserted, index + 1, grid.Length - index);
            return inserted;
        }

        private static string[] NormalizeUploadFieldArray (string[] grid)
        {
            if (grid == null) grid = new string[0];
            if (grid.Length == SwedishUploadFieldCount)
                return grid;
            if (grid.Length == 20)
            {
                // New 22-column layout with trailing Memo + Frequency omitted.
                // Old 21-column layout with Frequency omitted: WFunc is a 1-char code at [8].
                if (grid.Length > 8 && grid[8].Length == 1)
                    return PadUploadFields(InsertUploadField(grid, SwedishFrenchFieldIndex, ""), SwedishUploadFieldCount);
                return PadUploadFields(grid, SwedishUploadFieldCount);
            }
            if (grid.Length == 21)
            {
                // New layout minus Frequency: Antonym at [8] is empty or longer than 1.
                // Old 21-column file (no French): WFunc at [8] is the required 1-char code.
                if (grid[8].Length == 1)
                    return InsertUploadField(grid, SwedishFrenchFieldIndex, "");
                return PadUploadFields(grid, SwedishUploadFieldCount);
            }
            return grid;
        }

        /// <summary>
        /// BULK INSERT cannot convert an empty last field to int/tinyint.
        /// Missing or blank Frequency is written as 0 (same as LesMots).
        /// </summary>
        private static string[] EnsureSwedishUploadFrequencyField (string[] grid)
        {
            grid = NormalizeUploadFieldArray(grid);
            if (grid.Length > SwedishFrequencyFieldIndex && grid[SwedishFrequencyFieldIndex] == "")
                grid[SwedishFrequencyFieldIndex] = "0";
            return grid;
        }

        private string PrepareUploadLine (string tabLine)
        {
            string[] grid = SplitUploadFields(tabLine);
            for (int i = 0; i < grid.Length; i++)
                grid[i] = PrepareUploadField(grid[i]);
            grid = EnsureSwedishUploadFrequencyField(grid);
            return String.Join("\t", grid);
        }

        private string GetSqlDataDirectory ()
        {
            return (String.IsNullOrWhiteSpace(rootdir)
                ? UserMediaPaths.DefaultUserRoot()
                : rootdir).TrimEnd('\\', '/');
        }

        private string ResolveSqlDownloadDefaultPath ()
        {
            string downloadDir = GetSqlDataDirectory();
            if (!String.IsNullOrWhiteSpace(lastSqlDownloadPath))
            {
                string priorDir = Path.GetDirectoryName(lastSqlDownloadPath);
                if (!String.IsNullOrWhiteSpace(priorDir) && Directory.Exists(priorDir))
                    return lastSqlDownloadPath;
            }
            return Path.Combine(downloadDir, "Download.txt");
        }

        private string ResolveSqlUploadDefaultPath ()
        {
            string dataDir = GetSqlDataDirectory();
            if (!String.IsNullOrWhiteSpace(lastSqlUploadPath))
            {
                string priorDir = Path.GetDirectoryName(lastSqlUploadPath);
                if (!String.IsNullOrWhiteSpace(priorDir) && Directory.Exists(priorDir))
                    return lastSqlUploadPath;
            }
            return Path.Combine(dataDir, "Upload.txt");
        }

        private string ResolveSqlPrepareOpenDefaultPath ()
        {
            if (!String.IsNullOrWhiteSpace(lastSqlDownloadPath) && File.Exists(lastSqlDownloadPath))
                return lastSqlDownloadPath;
            string dataDir = GetSqlDataDirectory();
            string downloadTest = Path.Combine(dataDir, "DownloadTest1.txt");
            if (File.Exists(downloadTest)) return downloadTest;
            return Path.Combine(dataDir, "Download.txt");
        }

        private void gridError (int gErr, int lErr, int Lnum, string swedishWord = "")
        {
            string sErr = "";
            string LengthError = "";
            string fatal = "Fatal Error, Line: " + lErr.ToString();
            if (!String.IsNullOrWhiteSpace(swedishWord))
                fatal += " (" + swedishWord.Trim() + ")";
            if (Lnum == 0) LengthError = "empty";
            else LengthError = Convert.ToString(Lnum) + "  too long";
            switch (gErr.ToString())
            {
                case "0": sErr = "Unexpected end of file.";
                    fatal = ""; break;
                case "1": sErr = "Infinitive " + LengthError; break;
                case "2": sErr = "Swedish " + LengthError; break;
                case "3": sErr = "sLevel " + LengthError; break;
                case "4": sErr = "English " + LengthError; break;
                case "5": sErr = "French " + LengthError; break;
                case "6": sErr = "IPA " + LengthError; break;
                case "7": sErr = "Definition " + LengthError; break;
                case "8": sErr = "Antonym " + LengthError; break;
                case "9": sErr = (Lnum == 0) ? "WFunc empty (required)" : "WFunc length = " + LengthError; break;
                case "10": sErr = "Tense length = " + LengthError; break;
                case "11": sErr = "AuxFunc length = " + LengthError; break;
                case "12": sErr = "ExFunc length = " + LengthError; break;
                case "13": sErr = "Swedish Phrase " + LengthError; break;
                case "14": sErr = "English Phrase " + LengthError; break;
                case "15": sErr = "User1 empty"; break;
                case "16": sErr = "User2 empty"; break;
                case "17": sErr = "User3 empty"; break;
                case "18": sErr = "User4 empty"; break;
                case "19": sErr = "User5 empty"; break;
                case "20": sErr = "Memo " + LengthError; break;
                case "21": sErr = "Frequency invalid (integer or empty)"; break;
                default: sErr = "Unexpected Value gridError Unknown"; break;
            }
            sqlPrepareFatalError = fatal + lErr.ToString() + " Col: " + gErr.ToString() + " " + sErr;
            MessageBox.Show(sqlPrepareFatalError);
        }

        /// <summary>
        /// Validate one prepared upload row (22 Swedish columns, same order as dbo.Swedish / download).
        /// Required: IDNum, Swedish, sLevel, English, WFunc, User1..User5.
        /// Optional: Infinitive, French, IPA, Definition, Antonym, Tense, AuxFunc, ExFunc, SPhrase, EPhrase, Memo, Frequency.
        /// </summary>
        private bool CheckFields (string Field, int lineNO)
        {
            string[] grid = SplitUploadFields(Field);
            string rowLabel = grid.Length > 2 ? grid[2] : "";
            if (grid.Length < SwedishUploadFieldCount)
            {
                sqlPrepareFatalError = "Fatal Error, Line: " + lineNO.ToString()
                    + (rowLabel != "" ? " (" + rowLabel + ")" : "")
                    + " has " + grid.Length.ToString() + " fields; expected "
                    + SwedishUploadFieldCount.ToString()
                    + ". A tab or line break inside a field can cause this.";
                MessageBox.Show(sqlPrepareFatalError);
                return false;
            }
            if (grid[0] == "") { gridError(0, lineNO, 0, rowLabel); return false; } // IDNum
            if (Convert.ToInt32(grid[0]) != lineNO) { gridError(0, lineNO, Convert.ToInt32(grid[0]), rowLabel); return false; }
            if (grid[1].Length > C.MaxInfinitiveLength) { gridError(1, lineNO, grid[1].Length - C.MaxInfinitiveLength, rowLabel); return false; } // Infinitive
            if (grid[2] == "" || grid[2].Length > C.MaxSwedishWordLength) { gridError(2, lineNO, grid[2].Length - C.MaxSwedishWordLength, rowLabel); return false; } // Swedish
            if (grid[3] == "") { gridError(3, lineNO, 0, rowLabel); return false; } // sLevel
            if (grid[4] == "" || grid[4].Length > C.MaxEnglishLength) { gridError(4, lineNO, grid[4].Length - C.MaxEnglishLength, rowLabel); return false; } // English
            if (grid[SwedishFrenchFieldIndex].Length > C.MaxFrenchLength) { gridError(SwedishFrenchFieldIndex, lineNO, grid[SwedishFrenchFieldIndex].Length - C.MaxFrenchLength, rowLabel); return false; } // French
            if (grid[6].Length > C.MaxIPALength) { gridError(6, lineNO, grid[6].Length - C.MaxIPALength, rowLabel); return false; } // IPA
            if (grid[7].Length > C.MaxDefinitionLength) { gridError(7, lineNO, grid[7].Length - C.MaxDefinitionLength, rowLabel); return false; } // Definition
            if (grid[8].Length > C.MaxAntonymLength) { gridError(8, lineNO, grid[8].Length - C.MaxAntonymLength, rowLabel); return false; } // Antonym
            if (grid[SwedishWFuncFieldIndex] == "" || grid[SwedishWFuncFieldIndex].Length > 1) { gridError(SwedishWFuncFieldIndex, lineNO, grid[SwedishWFuncFieldIndex].Length, rowLabel); return false; } // WFunc
            if (grid[10].Length > 1) { gridError(10, lineNO, grid[10].Length, rowLabel); return false; } // Tense
            if (grid[11].Length > 1) { gridError(11, lineNO, grid[11].Length, rowLabel); return false; } // AuxFunc
            if (grid[12].Length > 1) { gridError(12, lineNO, grid[12].Length, rowLabel); return false; } // ExFunc
            if (grid[13].Length > C.MaxPhraseLength) { gridError(13, lineNO, grid[13].Length - C.MaxPhraseLength, rowLabel); return false; } // SPhrase
            if (grid[14].Length > C.MaxPhraseLength) { gridError(14, lineNO, grid[14].Length - C.MaxPhraseLength, rowLabel); return false; } // EPhrase
            if (grid[15] == "") { gridError(15, lineNO, 0, rowLabel); return false; } // User1
            if (grid[16] == "") { gridError(16, lineNO, 0, rowLabel); return false; } // User2
            if (grid[17] == "") { gridError(17, lineNO, 0, rowLabel); return false; } // User3
            if (grid[18] == "") { gridError(18, lineNO, 0, rowLabel); return false; } // User4
            if (grid[19] == "") { gridError(19, lineNO, 0, rowLabel); return false; } // User5
            if (grid[SwedishMemoFieldIndex].Length > C.MaxMemoLength) { gridError(SwedishMemoFieldIndex, lineNO, grid[SwedishMemoFieldIndex].Length, rowLabel); return false; } // Memo
            if (grid[SwedishFrequencyFieldIndex] != "")
            {
                int freq;
                if (!int.TryParse(grid[SwedishFrequencyFieldIndex], out freq))
                {
                    gridError(SwedishFrequencyFieldIndex, lineNO, 0, rowLabel);
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// LesMots SortAndReloadFrenchDatabase: renumber IDNum by level then IDNum in SQL, then Fill.
        /// No confirmation prompt (same as LesMots menu click). BindingSource position is clamped after reload.
        /// </summary>
        private void sortSQLDatabaseTSMI_Click (object sender, EventArgs e)
        {
            SortAndReloadSwedishDatabase();
        }

        private bool SortAndReloadSwedishDatabase ()
        {
            // Match LesMots: ORDER BY level, IDNum; rewrite IDNum = ROW_NUMBER(). No Yes/No prompt.
            string executeString =
                @"SELECT * FROM Swedish; WITH Temp AS(SELECT IDNum, RN = ROW_NUMBER() OVER (ORDER BY sLevel, IDNum) FROM dbo.Swedish) UPDATE Temp SET IDNum = RN";
            try
            {
                swedishBindingSource.EndEdit();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = swedishTableAdapter.Connection;
                cmd.CommandText = executeString;
                bool openedHere = false;
                try
                {
                    if (cmd.Connection.State != ConnectionState.Open)
                    {
                        cmd.Connection.Open();
                        openedHere = true;
                    }
                    cmd.ExecuteNonQuery();
                }
                finally
                {
                    if (openedHere && cmd.Connection.State == ConnectionState.Open)
                        cmd.Connection.Close();
                }
            }
            catch
            {
                MessageBox.Show("Fault No SQL Connection for SortSQL");
                return false;
            }

            int savedPos = swedishBindingSource.Position;
            try { swedishTableAdapter.Fill(svenskaDataSet.Swedish); }
            catch { /* ignore probable unexpected end-of-file, same as LesMots */ }

            DataBaseExists = svenskaDataSet.Swedish.Count > 0;
            if (swedishBindingSource.Count <= 0)
                swedishBindingSource.Position = -1;
            else if (savedPos < 0)
                swedishBindingSource.Position = 0;
            else if (savedPos >= swedishBindingSource.Count)
                swedishBindingSource.Position = swedishBindingSource.Count - 1;
            else
                swedishBindingSource.Position = savedPos;

            _lastAutoPlayedPosition = -1;
            refreshBoxes(false);
            refreshButtons();
            return true;
        }

        private void downloadSQLToFileTSMI_Click (object sender, EventArgs e)
        {
            string defaultPath = ResolveSqlDownloadDefaultPath();
            try { Directory.CreateDirectory(Path.GetDirectoryName(defaultPath)); }
            catch
            {
                MessageBox.Show(this,
                    "Could not access the user data folder:\n" + Path.GetDirectoryName(defaultPath),
                    "Download SQL Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Text File|*.txt";
            saveFileDialog.Title = "Save a Text File";
            saveFileDialog.InitialDirectory = Path.GetDirectoryName(defaultPath);
            saveFileDialog.FileName = Path.GetFileName(defaultPath);
            saveFileDialog.OverwritePrompt = true;
            saveFileDialog.RestoreDirectory = false;
            if (saveFileDialog.ShowDialog() != DialogResult.OK) return;
            if (String.IsNullOrWhiteSpace(saveFileDialog.FileName))
            {
                MessageBox.Show(this,
                    "No save location was selected.",
                    "Download SQL Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (StreamWriter file = new StreamWriter(saveFileDialog.FileName, false, Encoding.Unicode))
                {
                    SqlCommand cmd = new SqlCommand(SwedishExportSql, swedishTableAdapter.Connection);
                    bool openedHere = false;
                    try
                    {
                        if (cmd.Connection.State != ConnectionState.Open)
                        {
                            cmd.Connection.Open();
                            openedHere = true;
                        }
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string[] parts = new string[SwedishUploadFieldCount];
                                for (int c = 0; c < SwedishUploadFieldCount; c++)
                                    parts[c] = FormatSqlExportField(reader.GetValue(c),
                                        c == SwedishMemoFieldIndex, c == SwedishFrequencyFieldIndex);
                                file.WriteLine(String.Join("\t", parts));
                            }
                        }
                    }
                    finally
                    {
                        if (openedHere && cmd.Connection.State == ConnectionState.Open)
                            cmd.Connection.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Download failed:\n" + ex.Message,
                    "Download SQL Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            lastSqlDownloadPath = saveFileDialog.FileName;
            entryBox.Text = saveFileDialog.FileName + " download complete";
        }

        private void prepareSQLUploadTSMI_Click (object sender, EventArgs e)
        {
            // LesMots prepareUploadFileTSMI: Download.txt → sanitized Unicode Upload.txt for BULK INSERT.
            string openDefault = ResolveSqlPrepareOpenDefaultPath();
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Select a Text File";
            openFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            openFileDialog.FilterIndex = 1;
            try
            {
                string openDir = Path.GetDirectoryName(openDefault);
                if (!String.IsNullOrWhiteSpace(openDir) && Directory.Exists(openDir))
                {
                    openFileDialog.InitialDirectory = openDir;
                    openFileDialog.FileName = Path.GetFileName(openDefault);
                }
            }
            catch { /* use dialog defaults */ }

            if (openFileDialog.ShowDialog() != DialogResult.OK) return;
            if (String.IsNullOrWhiteSpace(openFileDialog.FileName))
            {
                MessageBox.Show(this,
                    "No source file was selected.",
                    "Prepare SQL Upload", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string defaultUploadPath = ResolveSqlUploadDefaultPath();
            try { Directory.CreateDirectory(Path.GetDirectoryName(defaultUploadPath)); }
            catch
            {
                MessageBox.Show(this,
                    "Could not access the user data folder:\n" + Path.GetDirectoryName(defaultUploadPath),
                    "Prepare SQL Upload", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Text File|*.txt";
            saveFileDialog.Title = "Save Upload File";
            saveFileDialog.InitialDirectory = Path.GetDirectoryName(defaultUploadPath);
            saveFileDialog.FileName = Path.GetFileName(defaultUploadPath);
            saveFileDialog.OverwritePrompt = true;
            saveFileDialog.RestoreDirectory = false;
            if (saveFileDialog.ShowDialog() != DialogResult.OK) return;
            if (String.IsNullOrWhiteSpace(saveFileDialog.FileName))
            {
                MessageBox.Show(this,
                    "No output file was selected.",
                    "Prepare SQL Upload", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool Continue = true;
            sqlPrepareFatalError = "";
            int Count = 1;
            try
            {
                using (StreamReader file = new StreamReader(openFileDialog.FileName, Encoding.Unicode))
                using (StreamWriter fileout = new StreamWriter(saveFileDialog.FileName, false, Encoding.Unicode))
                {
                    string line;
                    while ((line = file.ReadLine()) != null && Continue)
                    {
                        line = PrepareUploadLine(line);
                        if (CheckFields(line, Count)) fileout.WriteLine(line);
                        else Continue = false;
                        Count++;
                    }
                    Count--;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Prepare failed:\n" + ex.Message,
                    "Prepare SQL Upload", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lastSqlUploadPath = saveFileDialog.FileName;
            if (Continue)
            {
                entryBox.Text = saveFileDialog.FileName + " prep complete";
                _sqlPrepareCompleted = true;
                ApplySqlMaintenanceGates();
            }
            else entryBox.Text = sqlPrepareFatalError;
        }

        private void deleteSQLDatabaseTSMI_Click (object sender, EventArgs e)
        {
            if (!_sqlPrepareCompleted)
            {
                MessageBox.Show(this,
                    "Prepare SQL Upload first. Delete SQL Database stays disabled until that completes.",
                    "Delete SQL Database", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult answer = MessageBox.Show(this,
                "WARNING This will clear all Swedish SQL Data.\n\nDo you want to clear?",
                "Clearing...", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;

            try
            {
                swedishBindingSource.EndEdit();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = swedishTableAdapter.Connection;
                cmd.CommandText = @"DELETE FROM dbo.Swedish";
                bool openedHere = false;
                try
                {
                    if (cmd.Connection.State != ConnectionState.Open)
                    {
                        cmd.Connection.Open();
                        openedHere = true;
                    }
                    cmd.ExecuteNonQuery();
                }
                finally
                {
                    if (openedHere && cmd.Connection.State == ConnectionState.Open)
                        cmd.Connection.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Delete failed:\n" + ex.Message,
                    "Delete SQL Database", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try { swedishTableAdapter.Fill(svenskaDataSet.Swedish); }
            catch { /* ignore probable unexpected end-of-file, same as LesMots */ }

            DataBaseExists = svenskaDataSet.Swedish.Count > 0;
            swedishBindingSource.Position = DataBaseExists ? 0 : -1;
            _lastAutoPlayedPosition = -1;
            _sqlDeleteCompleted = true;
            ApplySqlMaintenanceGates();
            refreshBoxes(false);
            refreshButtons();
            entryBox.Text = "SQL database deleted";
        }

        private void uploadDataToSQLTSMI_Click (object sender, EventArgs e)
        {
            if (!_sqlPrepareCompleted || !_sqlDeleteCompleted)
            {
                MessageBox.Show(this,
                    "Upload Data to SQL is enabled only after Prepare SQL Upload and Delete SQL Database have both completed.",
                    "Upload Data to SQL", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(this, "Upload Data to SQL?", "Clearing...", MessageBoxButtons.YesNo)
                != DialogResult.Yes)
                return;

            string uploadPath = lastSqlUploadPath;
            if (String.IsNullOrWhiteSpace(uploadPath) || !File.Exists(uploadPath))
                uploadPath = Path.Combine(GetSqlDataDirectory(), "Upload.txt");
            if (!File.Exists(uploadPath))
            {
                MessageBox.Show(this,
                    "Upload file not found:\n" + uploadPath,
                    "Upload Data to SQL", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sqlPath = uploadPath.Replace("'", "''");
            string executeString = @"BULK INSERT dbo.Swedish
                  FROM '" + sqlPath + @"'
                  WITH (DATAFILETYPE = 'widechar', FIELDTERMINATOR = '\t', ROWTERMINATOR = '\n')";
            try
            {
                swedishBindingSource.EndEdit();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = swedishTableAdapter.Connection;
                cmd.CommandText = executeString;
                cmd.CommandTimeout = 0;
                bool openedHere = false;
                try
                {
                    if (cmd.Connection.State != ConnectionState.Open)
                    {
                        cmd.Connection.Open();
                        openedHere = true;
                    }
                    cmd.ExecuteNonQuery();
                }
                finally
                {
                    if (openedHere && cmd.Connection.State == ConnectionState.Open)
                        cmd.Connection.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Upload failed:\n" + ex.Message,
                    "Upload Data to SQL", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try { swedishTableAdapter.Fill(svenskaDataSet.Swedish); }
            catch { /* ignore probable unexpected end-of-file, same as LesMots */ }

            DataBaseExists = svenskaDataSet.Swedish.Count > 0;
            swedishBindingSource.Position = DataBaseExists ? 0 : -1;
            _lastAutoPlayedPosition = -1;
            _sqlPrepareCompleted = false;
            _sqlDeleteCompleted = false;
            ApplySqlMaintenanceGates();
            refreshBoxes(false);
            refreshButtons();
            entryBox.Text = uploadPath + " upload complete";
        }

        private const string DefaultSqlBackupDirectory = @"C:\Backups";

        private static string GetDefaultSqlBackupPath ()
        {
            return Path.Combine(DefaultSqlBackupDirectory, "svenska.bak");
        }

        private static bool SameBackupPath (string pathA, string pathB)
        {
            if (String.IsNullOrWhiteSpace(pathA) || String.IsNullOrWhiteSpace(pathB))
                return false;
            try
            {
                return String.Equals(
                    Path.GetFullPath(pathA).TrimEnd('\\', '/'),
                    Path.GetFullPath(pathB).TrimEnd('\\', '/'),
                    StringComparison.OrdinalIgnoreCase);
            }
            catch { return false; }
        }

        private bool TrySqlBackupToDisk (string bakPath, out string errorMessage)
        {
            errorMessage = "";
            try
            {
                string sqlPath = bakPath.Replace("'", "''");
                string executeString = "BACKUP DATABASE Svenska TO DISK = N'" + sqlPath
                    + "' WITH FORMAT, INIT, NAME = N'Svenska backup';";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = swedishTableAdapter.Connection;
                cmd.CommandText = executeString;
                cmd.CommandTimeout = 0;
                bool openedHere = false;
                try
                {
                    if (cmd.Connection.State != ConnectionState.Open)
                    {
                        cmd.Connection.Open();
                        openedHere = true;
                    }
                    cmd.ExecuteNonQuery();
                }
                finally
                {
                    if (openedHere && cmd.Connection.State == ConnectionState.Open)
                        cmd.Connection.Close();
                }
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                try
                {
                    if (swedishTableAdapter.Connection.State == ConnectionState.Open)
                        swedishTableAdapter.Connection.Close();
                }
                catch { }
                return false;
            }
        }

        private void backupSQLDAtabaseTSMI_Click (object sender, EventArgs e)
        {
            try { Directory.CreateDirectory(DefaultSqlBackupDirectory); }
            catch { }

            string defaultBakPath = GetDefaultSqlBackupPath();
            string targetPath;
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "SQL backup (*.bak)|*.bak|All files (*.*)|*.*";
                dlg.Title = "Backup SQL Database";
                dlg.InitialDirectory = DefaultSqlBackupDirectory;
                dlg.FileName = defaultBakPath;
                dlg.DefaultExt = "bak";
                dlg.AddExtension = true;
                dlg.OverwritePrompt = true;
                dlg.RestoreDirectory = true;
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                if (String.IsNullOrWhiteSpace(dlg.FileName)) return;
                targetPath = dlg.FileName;
            }

            try { swedishTableAdapter.Update(svenskaDataSet.Swedish); }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Could not save pending row changes before backup:\n" + ex.Message,
                    "Backup SQL Database", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            string targetDir = Path.GetDirectoryName(targetPath);
            try
            {
                if (!String.IsNullOrEmpty(targetDir))
                    Directory.CreateDirectory(targetDir);
            }
            catch { }

            string errorMessage;
            if (TrySqlBackupToDisk(targetPath, out errorMessage))
            {
                entryBox.Text = targetPath + " backup complete";
                return;
            }

            string stagingPath = GetDefaultSqlBackupPath();
            if (SameBackupPath(targetPath, stagingPath))
            {
                MessageBox.Show(this,
                    "Backup failed:\n" + errorMessage,
                    "Backup SQL Database", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try { Directory.CreateDirectory(DefaultSqlBackupDirectory); }
            catch { }

            if (!TrySqlBackupToDisk(stagingPath, out errorMessage))
            {
                MessageBox.Show(this,
                    "Backup failed:\n" + errorMessage,
                    "Backup SQL Database", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                File.Copy(stagingPath, targetPath, true);
                entryBox.Text = targetPath + " backup complete";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Backup was written to:\n" + stagingPath
                    + "\n\nCould not copy to:\n" + targetPath
                    + "\n\n" + ex.Message,
                    "Backup SQL Database", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}