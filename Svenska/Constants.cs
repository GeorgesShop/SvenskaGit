using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Svenska
{
    class SvenskaConstants
    {
        public int MaxSwedishWordLength = 50;
        public int MaxFrenchLength = 80;
        public int MaxIPALength = 30;
        public int MaxInfinitiveLength = 50;
        public int MaxEnglishLength = 120;
        public int MaxDefinitionLength = 120;
        public int MaxAntonymLength = 120;
        public int MaxPhraseLength = 380;
        public int MaxMemoLength = 120;
        public int MaxWFuncLength = 1;
        public int MaxTenseLength = 1;
        public int MaxAuxFuncLength = 1;
        public int MaxExFuncLength = 1;

        /// <summary>
        /// Allowed codes for the Tense column only (not WFunc / AuxFunc / ExFunc).
        /// Empty / null / "0" are also permitted (stored as DBNull).
        /// I Infinitive, N Present, P Past Imperfect, K Present Perfect, T Past Perfect,
        /// F Future Helper, S Past Participle, V Unspecified Verb.
        /// </summary>
        public static readonly string[] AllowedTenseCodes = { "I", "N", "P", "K", "T", "F", "S", "V" };

        /// <summary>True if code is empty/"0" or one of the allowed Tense codes.</summary>
        public static bool IsAllowedTenseCode(string code)
        {
            if (string.IsNullOrEmpty(code) || code == "0")
                return true;
            if (code.Length != 1)
                return false;
            for (int i = 0; i < AllowedTenseCodes.Length; i++)
            {
                if (AllowedTenseCodes[i] == code)
                    return true;
            }
            return false;
        }

        /// <summary>English label for a Tense code; empty for blank/unknown (Tense column only).</summary>
        public static string DescribeTense(string code)
        {
            if (string.IsNullOrEmpty(code) || code == "0")
                return "";
            switch (code)
            {
                case "I": return "Infinitive";
                case "N": return "Present";
                case "P": return "Past Imperfect";
                case "K": return "Present Perfect";
                case "T": return "Past Perfect";
                case "F": return "Future Helper";
                case "S": return "Past Participle";
                case "V": return "Unspecified Verb";
                default: return "";
            }
        }

        /// <summary>Maps a Tense combo label ("I - Infinitive", English, or legacy Swedish) to its code; empty if none.</summary>
        public static string TenseCodeFromLabel(string label)
        {
            if (string.IsNullOrEmpty(label))
                return "";
            switch (label.Trim())
            {
                case "I - Infinitive":
                case "Infinitiv":
                case "Infinitive":
                case "I":
                    return "I";
                case "N - Present":
                case "Presens":
                case "Present":
                case "N":
                    return "N";
                case "P - Past Imperfect":
                case "Preteritum":
                case "Past Imperfect":
                case "P":
                    return "P";
                case "K - Present Perfect":
                case "Perfekt":
                case "Present Perfect":
                case "K":
                    return "K";
                case "T - Past Perfect":
                case "Pluskvamperfekt":
                case "Past Perfect":
                case "T":
                    return "T";
                case "F - Future Helper":
                case "Futurum":
                case "Future Helper":
                case "Future":
                case "F":
                    return "F";
                case "S - Past Participle":
                case "Supinum":
                case "Past Participle":
                case "S":
                    return "S";
                case "V - Unspecified Verb":
                case "Unspecified Verb":
                case "Verb":
                case "V":
                    return "V";
                default:
                    return "0";
            }
        }

        /// <summary>English label for a WFunc code; empty for blank/unknown.</summary>
        public static string DescribeWFunc (string code)
        {
            if (string.IsNullOrEmpty(code) || code == "0")
                return "";
            switch (code)
            {
                case "B": return "Adverb";
                case "U": return "Noun";
                case "V": return "Verb";
                case "J": return "Adjective";
                case "C": return "Conjunction";
                case "O": return "Pronoun";
                case "P": return "Preposition";
                case "N": return "Negation";
                case "M": return "Numeral";
                case "T": return "Abbreviation";
                case "Y": return "Interjection";
                default: return code;
            }
        }

        /// <summary>English label for an AuxFunc code; empty for blank/unknown.</summary>
        public static string DescribeAuxFunc (string code)
        {
            if (string.IsNullOrEmpty(code) || code == "0")
                return "";
            switch (code)
            {
                case "N": return "Noun";
                case "J": return "Adjective";
                case "V": return "Verb";
                case "A": return "Animal";
                case "B": return "Body";
                case "C": return "Color";
                case "D": return "Direction";
                case "é": return "Food";
                case "è": return "food";
                case "<": return "Household";
                case ">": return "household";
                case "T": return "Time";
                case "á": return "Work";
                case "W": return "Weather";
                case "t": return "Travel";
                default: return code;
            }
        }

        /// <summary>English label for an ExFunc code; empty for blank/unknown.</summary>
        public static string DescribeExFunc (string code)
        {
            if (string.IsNullOrEmpty(code) || code == "0")
                return "";
            switch (code)
            {
                case "N": return "Noun";
                case "J": return "Adjective";
                case "V": return "Verb";
                case "A": return "Animal";
                case "B": return "Body";
                case "C": return "Color";
                case "D": return "Direction";
                case "é": return "Food";
                case "<": return "Household";
                case "T": return "Time";
                case "á": return "Work";
                case "W": return "Weather";
                case "t": return "Travel";
                default: return code;
            }
        }

        /// <summary>Join two display names with a comma; skip blanks.</summary>
        public static string JoinDisplayNames (string first, string second)
        {
            bool hasFirst = !string.IsNullOrEmpty(first);
            bool hasSecond = !string.IsNullOrEmpty(second);
            if (hasFirst && hasSecond) return first + ", " + second;
            if (hasFirst) return first;
            if (hasSecond) return second;
            return "";
        }
    }

    /// <summary>
    /// User media under Documents\languages\swedish (Photos, My Photos, Words, Phrases, Memos).
    /// Photo files use the French word as the file stem, same as LesMots.
    /// Kept in Constants.cs so VS always compiles it with the project.
    /// </summary>
    public static class UserMediaPaths
    {
        public const string WordsFolder = "Words";
        public const string PhotosFolder = "Photos";
        public const string MyPhotosFolder = "My Photos";
        public const string PhrasesFolder = "Phrases";
        public const string MemosFolder = "Memos";

        public static string DefaultUserRoot ()
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                @"Documents\languages\swedish\");
        }

        public static string GetUserRoot ()
        {
            return NormalizeRoot(DefaultUserRoot());
        }

        private static string NormalizeRoot (string root)
        {
            root = root.Trim();
            if (!root.EndsWith("\\"))
                root += "\\";
            return root;
        }

        public static string WordsDirectory (string rootDir)
        {
            return Path.Combine(rootDir, WordsFolder);
        }

        public static string PhotosDirectory (string rootDir)
        {
            return Path.Combine(rootDir, PhotosFolder);
        }

        public static string FrenchLesMotsRoot ()
        {
            return LesMotsUserRoot();
        }

        /// <summary>
        /// Same root LesMots uses: LocalAppData\LesMots\UserRoot.txt, otherwise Documents\French\Les Mots\.
        /// </summary>
        public static string LesMotsUserRoot ()
        {
            try
            {
                string path = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "LesMots",
                    "UserRoot.txt");
                if (File.Exists(path))
                {
                    string text = File.ReadAllText(path).Trim();
                    if (text.Length > 0)
                        return NormalizeRoot(text);
                }
            }
            catch { }
            return NormalizeRoot(Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                @"French\Les Mots\"));
        }

        static string PhotoSourcesConfigFile ()
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Svenska",
                "PhotoSources.txt");
        }

        static string _photosSource;
        static string _myPhotosSource;
        static bool _photoSourcesLoaded;

        public static void EnsurePhotoSourcesLoaded ()
        {
            if (_photoSourcesLoaded) return;
            _photoSourcesLoaded = true;
            string photos;
            string mine;
            bool fromFile = TryReadPhotoSources(out photos, out mine);
            string readPhotos = photos;
            string readMine = mine;
            string lesPhotos = Path.Combine(LesMotsUserRoot(), PhotosFolder);
            string lesMine = Path.Combine(LesMotsUserRoot(), MyPhotosFolder);
            if (!fromFile)
            {
                photos = lesPhotos;
                mine = lesMine;
            }
            // The generated LesMots\Photos folders are empty on this install.
            // Suomi names pictures Documents\...\LesMots\Visual\{French}.jpg.
            // Use the first of those folders that actually contains pictures.
            if (SameDirectory(photos, lesPhotos) && !DirectoryHasPhotoFile(photos))
            {
                string discovered = DiscoverPhotosDirectory();
                if (discovered != null) photos = discovered;
            }
            if (SameDirectory(mine, lesMine) && !DirectoryHasPhotoFile(mine))
            {
                string discovered = DiscoverMyPhotosDirectory();
                if (discovered != null) mine = discovered;
            }
            _photosSource = photos;
            _myPhotosSource = mine;
            if (!fromFile || !SameDirectory(photos, readPhotos) || !SameDirectory(mine, readMine))
                SavePhotoSourcesFile();
        }

        static void SavePhotoSourcesFile ()
        {
            try
            {
                string file = PhotoSourcesConfigFile();
                Directory.CreateDirectory(Path.GetDirectoryName(file));
                File.WriteAllText(file, _photosSource + "\r\n" + _myPhotosSource + "\r\n");
            }
            catch { }
        }

        static bool SameDirectory (string a, string b)
        {
            if (a == null || b == null) return false;
            string na = a.Trim().TrimEnd('\\', '/');
            string nb = b.Trim().TrimEnd('\\', '/');
            return string.Equals(na, nb, StringComparison.OrdinalIgnoreCase);
        }

        static bool DirectoryHasPhotoFile (string directory)
        {
            if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory)) return false;
            try
            {
                foreach (string ext in PhotoExtensions)
                {
                    foreach (string file in Directory.EnumerateFiles(directory, "*" + ext))
                    {
                        if (file != null) return true;
                    }
                }
            }
            catch { }
            return false;
        }

        static string DiscoverPhotosDirectory ()
        {
            string documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string[] candidates = new string[] {
                Path.Combine(LesMotsUserRoot(), "Visual"),
                Path.Combine(documents, @"French\LesMots\Visual"),
                Path.Combine(documents, @"Languages\French\LesMots\Visual"),
                Path.Combine(documents, @"Languages\French\Old LesMots\Visual with Family")
            };
            return FirstDirectoryWithPhotos(candidates);
        }

        static string DiscoverMyPhotosDirectory ()
        {
            string documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string[] candidates = new string[] {
                Path.Combine(LesMotsUserRoot(), MyPhotosFolder),
                Path.Combine(documents, @"Languages\French\Old LesMots\My Photos 128")
            };
            return FirstDirectoryWithPhotos(candidates);
        }

        static string FirstDirectoryWithPhotos (string[] candidates)
        {
            if (candidates == null) return null;
            for (int i = 0; i < candidates.Length; i++)
            {
                if (DirectoryHasPhotoFile(candidates[i]))
                    return candidates[i];
            }
            return null;
        }

        static bool TryReadPhotoSources (out string photos, out string mine)
        {
            photos = "";
            mine = "";
            try
            {
                string path = PhotoSourcesConfigFile();
                if (!File.Exists(path)) return false;
                string[] lines = File.ReadAllLines(path);
                if (lines.Length < 2) return false;
                photos = (lines[0] ?? "").Trim();
                mine = (lines[1] ?? "").Trim();
                return photos.Length > 0 && mine.Length > 0;
            }
            catch
            {
                return false;
            }
        }

        public static string PhotosSourceDirectory
        {
            get
            {
                EnsurePhotoSourcesLoaded();
                return _photosSource;
            }
        }

        public static string MyPhotosSourceDirectory
        {
            get
            {
                EnsurePhotoSourcesLoaded();
                return _myPhotosSource;
            }
        }

        public static void SetPhotoSources (string photosDir, string myPhotosDir)
        {
            _photosSource = (photosDir ?? "").Trim();
            _myPhotosSource = (myPhotosDir ?? "").Trim();
            _photoSourcesLoaded = true;
            string file = PhotoSourcesConfigFile();
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            File.WriteAllText(file, _photosSource + "\r\n" + _myPhotosSource + "\r\n");
        }

        public static string FrenchLesMotsVisualDirectory ()
        {
            return Path.Combine(FrenchLesMotsRoot(), "Visual");
        }

        /// <summary>
        /// Suomi/LesMots French photos: Visual\{French stem}.jpg, then LesMots My Photos / Photos.
        /// </summary>
        public static string ResolveFrenchVisualPhotoPath (string frenchWord)
        {
            string stem = PhotoStemFromWord(frenchWord);
            string visualDir = FrenchLesMotsVisualDirectory();
            string found = FindPhotoInDirectory(visualDir, stem);
            if (found != null) return found;
            string lesMotsRoot = FrenchLesMotsRoot();
            found = FindPhotoInDirectory(Path.Combine(lesMotsRoot, MyPhotosFolder), stem);
            if (found != null) return found;
            found = FindPhotoInDirectory(Path.Combine(lesMotsRoot, PhotosFolder), stem);
            if (found != null) return found;
            return Path.Combine(visualDir, stem + ".jpg");
        }

        public static string MyPhotosDirectory (string rootDir)
        {
            return Path.Combine(rootDir, MyPhotosFolder);
        }

        public static string PhrasesDirectory (string rootDir)
        {
            return Path.Combine(rootDir, PhrasesFolder);
        }

        static readonly string[] PhotoExtensions = { ".jpg", ".jpeg" };
        static readonly char[] PhotoStemSeparators = new char[] { ';', '|', '/', '(', ')', ',' };

        /// <summary>Photo file stem: first token only (e.g. before ; or |).</summary>
        public static string PhotoStemFromWord (string wordField)
        {
            if (string.IsNullOrEmpty(wordField)) return "";
            int cut = wordField.IndexOfAny(PhotoStemSeparators);
            string token = cut < 0 ? wordField : wordField.Substring(0, cut);
            return token.Trim();
        }

        static string FindPhotoInDirectory (string directory, string photoStem)
        {
            if (string.IsNullOrEmpty(directory) || string.IsNullOrEmpty(photoStem))
                return null;
            foreach (string ext in PhotoExtensions)
            {
                string path = Path.Combine(directory, photoStem + ext);
                if (File.Exists(path))
                    return path;
            }
            return null;
        }

        /// <summary>
        /// Prefer My Photos over Photos. The file stem is the French word (first token).
        /// Returns a candidate path even when the file is missing.
        /// </summary>
        public static string ResolvePhotoPath (string rootDir, string frenchWord)
        {
            string stem = PhotoStemFromWord(frenchWord);
            string photosDir = Path.Combine(rootDir, PhotosFolder);
            string myPhotosDir = Path.Combine(rootDir, MyPhotosFolder);
            string found = FindPhotoInDirectory(myPhotosDir, stem);
            if (found != null) return found;
            found = FindPhotoInDirectory(photosDir, stem);
            if (found != null) return found;
            return Path.Combine(photosDir, stem + ".jpg");
        }

        /// <summary>
        /// Pictures come only from the Photo Sources folders (My Photos, then Photos).
        /// The file stem is the French word. rootDir is unused.
        /// </summary>
        public static string ResolveDisplayPhotoPath (string rootDir, string frenchWord)
        {
            string stem = PhotoStemFromWord(frenchWord);
            EnsurePhotoSourcesLoaded();
            string found = FindPhotoInDirectory(_myPhotosSource, stem);
            if (found != null) return found;
            found = FindPhotoInDirectory(_photosSource, stem);
            if (found != null) return found;
            return Path.Combine(_photosSource ?? "", stem + ".jpg");
        }

        public static bool PhotoExists (string rootDir, string frenchWord)
        {
            return File.Exists(ResolveDisplayPhotoPath(rootDir, frenchWord));
        }

        public static void EnsureUserFolders (string rootDir)
        {
            Directory.CreateDirectory(WordsDirectory(rootDir));
            Directory.CreateDirectory(PhotosDirectory(rootDir));
            Directory.CreateDirectory(MyPhotosDirectory(rootDir));
            Directory.CreateDirectory(PhrasesDirectory(rootDir));
            Directory.CreateDirectory(Path.Combine(rootDir, MemosFolder));
        }

        static readonly string[] WavFirstAudioExtensions = { ".wav", ".WAV", ".mp3", ".MP3" };

        public static string ResolveAudioFilePath (string directory, string fileStem)
        {
            if (string.IsNullOrEmpty(directory) || string.IsNullOrEmpty(fileStem))
                return "";
            foreach (string ext in WavFirstAudioExtensions)
            {
                string path = Path.Combine(directory, fileStem + ext);
                if (File.Exists(path))
                    return path;
            }
            return "";
        }

        /// <summary>
        /// Word audio in Words\. Phrase audio tries LesMots "_P", then bare stem, then Suomi ".p".
        /// </summary>
        public static string ResolveWordAudioPath (string rootDir, string swedishWord)
        {
            string stem = PhotoStemFromWord(swedishWord);
            return ResolveAudioFilePath(WordsDirectory(rootDir), stem);
        }

        public static string ResolvePhraseAudioPath (string rootDir, string swedishWord)
        {
            string stem = PhotoStemFromWord(swedishWord);
            string phrasesDir = PhrasesDirectory(rootDir);
            string path = ResolveAudioFilePath(phrasesDir, stem + "_P");
            if (path != "") return path;
            path = ResolveAudioFilePath(phrasesDir, stem);
            if (path != "") return path;
            return ResolveAudioFilePath(phrasesDir, stem + ".p");
        }

        public static bool WordAudioExists (string rootDir, string swedishWord)
        {
            return ResolveWordAudioPath(rootDir, swedishWord) != "";
        }

        public static bool PhraseAudioExists (string rootDir, string swedishWord)
        {
            return ResolvePhraseAudioPath(rootDir, swedishWord) != "";
        }
    }

    /*
 * dbo.Swedish — columns used by DataForm
 *      IDNum (PK, int, not null)
 *      Infinitive (nvarchar(50), null)
 *      Swedish (nvarchar(50), not null)
 *      sLevel (tinyint, not null)
 *      English (nvarchar(120), not null)
 *      French (nvarchar(80), null) — photo stem; same size as LesMots dbo.French.French
 *      IPA (nvarchar(30), null)
 *      Definition (nvarchar(120), null) — not on Add form (use Form1)
 *      Antonym (nvarchar(120), null) — not on Add form (use Form1)
 *      WFunc (nvarchar(1), not null)
 *      Tense (nvarchar(1), null)
 *      AuxFunc (nvarchar(1), null)
 *      ExFunc (nvarchar(1), null)
 *      SPhrase (nvarchar(380), null)
 *      EPhrase (nvarchar(380), null)
 *      User1..User5 (tinyint, null)
 *      Memo (nvarchar(120), null)
 *      Frequency (int, null)
 * 
 * */
}
