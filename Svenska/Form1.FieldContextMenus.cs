using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Svenska
{
    public partial class SvenskaForm1
    {
        /* ---------------------- Field context menus (LesMots parity) ---------------------- */

        private void WireFieldContextMenus ()
        {
            ContextMenuStrip ctxSwedish = new ContextMenuStrip();
            ToolStripMenuItem miSaveSwedish = new ToolStripMenuItem("Save Swedish Word");
            miSaveSwedish.Click += delegate { SaveSwedishWordFromBox(); };
            ctxSwedish.Items.Add(miSaveSwedish);
            AddClipboardMenuItems(ctxSwedish, boxSwedishWord);
            boxSwedishWord.ContextMenuStrip = ctxSwedish;

            ContextMenuStrip ctxIpa = new ContextMenuStrip();
            ToolStripMenuItem miSaveIpa = new ToolStripMenuItem("Save IPA");
            miSaveIpa.Click += delegate { SaveIpaFromBox(); };
            ctxIpa.Items.Add(miSaveIpa);
            textBoxIPA.ContextMenuStrip = ctxIpa;

            ContextMenuStrip ctxEnglish = new ContextMenuStrip();
            ToolStripMenuItem miSaveEnglish = new ToolStripMenuItem("Save English Words");
            miSaveEnglish.Click += delegate { SaveEnglishWordFromBox(); };
            ToolStripMenuItem miShowDefCount = new ToolStripMenuItem("Show Definition Count");
            miShowDefCount.Click += delegate { ShowDefinitionCountForCurrentRow(); };
            ToolStripMenuItem miSaveDefCount = new ToolStripMenuItem("Save Definition Count");
            miSaveDefCount.Click += delegate { SaveDefinitionCountDeferred(); };
            ctxEnglish.Items.Add(miSaveEnglish);
            ctxEnglish.Items.Add(miShowDefCount);
            ctxEnglish.Items.Add(miSaveDefCount);
            AddClipboardMenuItems(ctxEnglish, boxEnglishWord);
            boxEnglishWord.ContextMenuStrip = ctxEnglish;

            WireFunctionEditMenus();

            ContextMenuStrip ctxFrench = new ContextMenuStrip();
            ToolStripMenuItem miSaveFrench = new ToolStripMenuItem("Save French Word");
            miSaveFrench.Click += delegate { SaveFrenchWordFromBox(); };
            ctxFrench.Items.Add(miSaveFrench);
            AddClipboardMenuItems(ctxFrench, boxFrench);
            boxFrench.ContextMenuStrip = ctxFrench;

            ContextMenuStrip ctxSwedishPhrase = new ContextMenuStrip();
            ToolStripMenuItem miSaveDef = new ToolStripMenuItem("Save Swedish Definition");
            miSaveDef.Click += delegate { SaveSwedishDefinitionFromBox(); };
            ToolStripMenuItem miSaveSPhrase = new ToolStripMenuItem("Save Swedish Phrase");
            miSaveSPhrase.Click += delegate { SaveSwedishPhraseFromBox(); };
            ToolStripMenuItem miSaveAntonym = new ToolStripMenuItem("Save Antonym");
            miSaveAntonym.Click += delegate { SaveAntonymFromBox(); };
            ctxSwedishPhrase.Items.Add(miSaveDef);
            ctxSwedishPhrase.Items.Add(new ToolStripSeparator());
            ctxSwedishPhrase.Items.Add(miSaveSPhrase);
            ctxSwedishPhrase.Items.Add(miSaveAntonym);
            AddClipboardMenuItems(ctxSwedishPhrase, boxSwedishPhrase);
            boxSwedishPhrase.ContextMenuStrip = ctxSwedishPhrase;

            ContextMenuStrip ctxEnglishPhrase = new ContextMenuStrip();
            ToolStripMenuItem miSaveIpaSwedishEnglish = new ToolStripMenuItem("Save IPA, Swedish Phrase and English Phrase");
            miSaveIpaSwedishEnglish.Click += delegate { SaveIpaSwedishAndEnglishPhrases(); };
            ToolStripMenuItem miSaveEPhrase = new ToolStripMenuItem("Save English Phrase");
            miSaveEPhrase.Click += delegate { SaveEnglishPhraseFromBox(); };
            ctxEnglishPhrase.Items.Add(miSaveIpaSwedishEnglish);
            ctxEnglishPhrase.Items.Add(miSaveEPhrase);
            AddClipboardMenuItems(ctxEnglishPhrase, boxEnglishPhrase);
            boxEnglishPhrase.ContextMenuStrip = ctxEnglishPhrase;

            // entryBox: memo only (search options live on buttonSearch).
            ContextMenuStrip ctxMemo = new ContextMenuStrip();
            ToolStripMenuItem miSaveMemo = new ToolStripMenuItem("Save Memo");
            miSaveMemo.Click += delegate { SaveMemoFromEntryBox(); };
            ToolStripMenuItem miClearMemo = new ToolStripMenuItem("Clear Memo");
            miClearMemo.Click += delegate { ClearMemoForCurrentRow(); };
            ctxMemo.Items.Add(miSaveMemo);
            ctxMemo.Items.Add(miClearMemo);
            AddClipboardMenuItems(ctxMemo, entryBox);
            entryBox.ContextMenuStrip = ctxMemo;

            ContextMenuStrip ctxLevel = new ContextMenuStrip();
            ToolStripMenuItem miSaveLevel = new ToolStripMenuItem("Save Level");
            miSaveLevel.Click += delegate { SaveLevelFromBox(); };
            ctxLevel.Items.Add(miSaveLevel);
            boxLevel.ContextMenuStrip = ctxLevel;

            deleteAllMemosTSMI.Click += deleteAllMemosToolStripMenuItem_Click;
        }

        private void WireFunctionEditMenus ()
        {
            ContextMenuStrip onWFunc = new ContextMenuStrip();
            AddFunctionEditItems(onWFunc);
            AddClipboardMenuItems(onWFunc, boxWFuncTense);
            boxWFuncTense.ContextMenuStrip = onWFunc;

            ContextMenuStrip onAuxEx = new ContextMenuStrip();
            AddFunctionEditItems(onAuxEx);
            AddClipboardMenuItems(onAuxEx, boxAuxFuncExFunc);
            boxAuxFuncExFunc.ContextMenuStrip = onAuxEx;

            // LesMots contextShowBoxes, shared by the companion buttons.
            ContextMenuStrip showBoxes = new ContextMenuStrip();
            ToolStripMenuItem showUpdatable = new ToolStripMenuItem("Show Updatable Boxes");
            showUpdatable.Name = "showUpdatableBoxesTSMI";
            showUpdatable.Click += showUpdatableBoxesTSMI_Click;
            showBoxes.Items.Add(showUpdatable);
            buttonIPA.ContextMenuStrip = showBoxes;
            buttonFunction.ContextMenuStrip = showBoxes;
            buttonSPhrase.ContextMenuStrip = showBoxes;
            buttonEPhrase.ContextMenuStrip = showBoxes;
        }

        private void AddFunctionEditItems (ContextMenuStrip menu)
        {
            menu.Items.Add(BuildFunctionSubmenu("Word function", "WFunc", false,
                "Adverb", "B", "Noun", "U", "Verb", "V", "Adjective", "J",
                "Conjunction", "C", "Pronoun", "O", "Preposition", "P",
                "Negation", "N", "Numeral", "M", "Abbreviation", "T",
                "Interjection", "Y", "Unknown", "0"));
            menu.Items.Add(BuildFunctionSubmenu("Tense", "Tense", true,
                "Infinitive", "I", "Present", "N", "Past Imperfect", "P",
                "Present Perfect", "K", "Past Perfect", "T", "Future Helper", "F",
                "Past Participle", "S", "Verb", "V"));
            menu.Items.Add(BuildFunctionSubmenu("Aux function", "AuxFunc", true,
                "Noun", "N", "Adjective", "J", "Verb", "V", "Animal", "A",
                "Body", "B", "Color", "C", "Direction", "D", "Food", "é",
                "Household", "<", "Time", "T", "Work", "á", "Weather", "W", "Travel", "t"));
            menu.Items.Add(BuildFunctionSubmenu("Extra function", "ExFunc", true,
                "Noun", "N", "Adjective", "J", "Verb", "V", "Animal", "A",
                "Body", "B", "Color", "C", "Direction", "D", "Food", "é",
                "Household", "<", "Time", "T", "Work", "á", "Weather", "W", "Travel", "t"));
        }

        private ToolStripMenuItem BuildFunctionSubmenu (string title, string column, bool allowClear, params string[] labelCodePairs)
        {
            ToolStripMenuItem parent = new ToolStripMenuItem(title);
            for (int i = 0; i + 1 < labelCodePairs.Length; i += 2)
            {
                string label = labelCodePairs[i];
                string code = labelCodePairs[i + 1];
                ToolStripMenuItem item = new ToolStripMenuItem(label);
                string saveCode = code;
                string saveColumn = column;
                bool clearable = allowClear;
                item.Click += delegate { SaveFunctionCode(saveColumn, saveCode, clearable); };
                parent.DropDownItems.Add(item);
            }
            if (allowClear)
            {
                ToolStripMenuItem clear = new ToolStripMenuItem("Clear");
                string saveColumn = column;
                clear.Click += delegate { SaveFunctionCode(saveColumn, "", true); };
                parent.DropDownItems.Add(new ToolStripSeparator());
                parent.DropDownItems.Add(clear);
            }
            return parent;
        }

        private void SaveFunctionCode (string columnName, string code, bool allowNull)
        {
            bool storeNull = allowNull && (code == null || code.Length == 0 || code == "0");
            if (SaveCurrentRowTextColumn(columnName, storeNull ? "" : code, storeNull))
            {
                functionsTSMI.Checked = true;
                ApplyFunctionNameBoxes(true);
                refreshButtons();
            }
        }

        private DataRow FindSwedishRowById (int idNum)
        {
            foreach (DataRow row in svenskaDataSet.Swedish.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;
                if (row.IsNull("IDNum")) continue;
                if (Convert.ToInt32(row["IDNum"]) == idNum) return row;
            }
            return null;
        }

        /// <summary>
        /// Add Copy / Paste to word and phrase context menus (not Function), LesMots-style.
        /// </summary>
        private void AddClipboardMenuItems (ContextMenuStrip menu, TextBox box)
        {
            if (menu == null || box == null) return;

            ToolStripMenuItem copyItem = new ToolStripMenuItem("Copy");
            copyItem.Name = box.Name + "CopyTSMI";
            copyItem.Click += delegate { CopyTextBoxSelection(box); };

            ToolStripMenuItem pasteItem = new ToolStripMenuItem("Paste");
            pasteItem.Name = box.Name + "PasteTSMI";
            pasteItem.Click += delegate { PasteIntoTextBox(box); };

            menu.Opening += delegate
            {
                copyItem.Enabled = box.SelectionLength > 0;
                pasteItem.Enabled = Clipboard.ContainsText() && box.Enabled && !box.ReadOnly;
            };

            menu.Items.Insert(0, copyItem);
            menu.Items.Insert(1, pasteItem);
            if (menu.Items.Count > 2)
                menu.Items.Insert(2, new ToolStripSeparator());
        }

        private static void CopyTextBoxSelection (TextBox box)
        {
            if (box == null || box.SelectionLength == 0) return;
            try { Clipboard.SetText(box.SelectedText); }
            catch { }
        }

        private static void PasteIntoTextBox (TextBox box)
        {
            if (box == null || box.ReadOnly || !Clipboard.ContainsText()) return;
            string text;
            try { text = Clipboard.GetText(); }
            catch { return; }
            if (String.IsNullOrEmpty(text)) return;
            box.Focus();
            int start = box.SelectionStart;
            box.SelectedText = text;
            box.SelectionStart = start + text.Length;
            box.SelectionLength = 0;
        }

        /* ---------------------- Persist helpers ---------------------- */

        private string StripLineForSave (string input)
        {
            if (input == null) return "";
            input = input.Replace("\n", String.Empty);
            input = input.Replace("\r", String.Empty);
            input = input.Replace("’", "\'");
            input = input.Replace("\u2018", "\'");
            input = input.Replace("`", String.Empty);
            input = input.Replace("–", "-");
            input = input.TrimStart();
            input = input.TrimEnd();
            return input;
        }

        private static string TruncateField (string value, int maxLen)
        {
            if (value == null) return "";
            if (maxLen > 0 && value.Length > maxLen)
                value = value.Substring(0, maxLen);
            return value;
        }

        private bool TryPersistSwedishChanges ()
        {
            try
            {
                Validate();
                swedishBindingSource.EndEdit();
                swedishTableAdapter.Update(svenskaDataSet.Swedish);
                svenskaDataSet.Swedish.AcceptChanges();
                return true;
            }
            catch (Exception ex)
            {
                svenskaDataSet.Swedish.RejectChanges();
                MessageBox.Show("Could not save to database: " + ex.Message, "Svenska",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        private bool SaveCurrentRowTextColumn (string columnName, string value, bool allowNull)
        {
            if (!DataBaseExists || swedishBindingSource.Count == 0) return false;
            if (!svenskaDataSet.Swedish.Columns.Contains(columnName))
            {
                MessageBox.Show("Column " + columnName + " is not in the Swedish table.", "Svenska",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            Validate();
            swedishBindingSource.EndEdit();
            DataRow row = GetCurrentSwedishDataRow();
            if (row == null) return false;
            value = value ?? "";
            if (allowNull && value.Length == 0)
                row[columnName] = DBNull.Value;
            else
                row[columnName] = value;
            return TryPersistSwedishChanges();
        }

        private int ParseEnglishDefinitionCount (string linein)
        {
            int count = 0;
            if (linein == null) return 0;
            linein = linein.TrimStart();
            linein = linein.TrimEnd();
            char[] separators = new char[] { '\t', '\n', '\r', ',', ';', '\\', '/' };
            string[] tokens = linein.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            foreach (string sin in tokens)
                count++;
            return count;
        }

        /* ---------------------- Save / show handlers ---------------------- */

        private void SaveSwedishWordFromBox ()
        {
            string temp = StripLineForSave(boxSwedishWord.Text);
            switch (MessageBox.Show(this,
                "Warning: changing the Swedish Word can cause problems!\n\nAre you sure you want to change the Swedish word?",
                "Saving Swedish Word", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                case DialogResult.No:
                    boxSwedishWord.Text = CurrentField("Swedish");
                    break;
                default:
                    if (temp.Length == 0)
                    {
                        MessageBox.Show("Swedish word cannot be empty.", "Svenska",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        boxSwedishWord.Text = CurrentField("Swedish");
                        return;
                    }
                    temp = TruncateField(temp, C.MaxSwedishWordLength);
                    if (SaveCurrentRowTextColumn("Swedish", temp, false))
                        boxSwedishWord.Text = temp;
                    break;
            }
        }

        private void SaveIpaFromBox ()
        {
            string temp = textBoxIPA.Text.Replace("’", "\'").Replace("\u2018", "\'");
            temp = TruncateField(temp, C.MaxIPALength);
            if (SaveCurrentRowTextColumn("IPA", temp, true))
            {
                textBoxIPA.Text = FieldText(temp);
                _addingIpa = false;
                _ipaRevealedByClick = CurrentRowHasIpa();
                UpdateIpaCompanionButton();
                refreshBoxes(false);
                refreshButtons();
            }
        }

        private void SaveEnglishWordFromBox ()
        {
            string temp = StripLineForSave(boxEnglishWord.Text);
            temp = temp.Replace(",", ";");
            temp = temp.TrimStart();
            temp = temp.TrimEnd();
            if (temp.Length == 0)
            {
                MessageBox.Show("English word cannot be empty.", "Svenska",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            temp = TruncateField(temp, C.MaxEnglishLength);
            if (SaveCurrentRowTextColumn("English", temp, false))
                boxEnglishWord.Text = temp;
        }

        private void ShowDefinitionCountForCurrentRow ()
        {
            int count = ParseEnglishDefinitionCount(boxEnglishWord.Text);
            if (count > 9) count = 9;
            MessageBox.Show(
                "English definition count (parsed from English text): " + count +
                "\n\nNote: Swedish has no genIndex column yet, so this is display-only.",
                "Svenska", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SaveDefinitionCountDeferred ()
        {
            MessageBox.Show(
                "Save Definition Count will be available when a genIndex / DefinitionCount column is added to the Swedish table.",
                "Svenska", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SaveFrenchWordFromBox ()
        {
            string temp = TruncateField(StripLineForSave(boxFrench.Text), C.MaxFrenchLength);
            if (SaveCurrentRowTextColumn("French", temp, true))
                boxFrench.Text = temp;
        }

        private void SaveSwedishPhraseFromBox ()
        {
            // Always writes SPhrase (not Definition/Antonym overlay columns).
            string temp = StripLineForSave(boxSwedishPhrase.Text);
            temp = TruncateField(temp, C.MaxPhraseLength);
            if (SaveCurrentRowTextColumn("SPhrase", temp, true))
            {
                _addingSwedishPhrase = false;
                if (!_showingDefinition && !_showingAntonym)
                    boxSwedishPhrase.Text = temp;
                UpdatePhraseCompanionButtons();
                ApplySwedishPhraseVisibility(false);
                refreshButtons();
            }
        }

        private void SaveSwedishDefinitionFromBox ()
        {
            string temp = StripLineForSave(boxSwedishPhrase.Text);
            temp = TruncateField(temp, C.MaxDefinitionLength);
            if (SaveCurrentRowTextColumn("Definition", temp, true))
            {
                if (_showingDefinition)
                    boxSwedishPhrase.Text = temp;
                refreshBoxes(false);
                refreshButtons();
            }
        }

        private void SaveAntonymFromBox ()
        {
            // LesMots Save Antonyme on French phrase → QPhrase; Svenska stores Antonym.
            string temp = StripLineForSave(boxSwedishPhrase.Text);
            temp = TruncateField(temp, C.MaxAntonymLength);
            if (SaveCurrentRowTextColumn("Antonym", temp, true))
            {
                if (_showingAntonym)
                    boxSwedishPhrase.Text = temp;
                refreshBoxes(false);
                refreshButtons();
            }
        }

        private void SaveIpaSwedishAndEnglishPhrases ()
        {
            if (!DataBaseExists || swedishBindingSource.Count == 0) return;
            if (!svenskaDataSet.Swedish.Columns.Contains("IPA")
                || !svenskaDataSet.Swedish.Columns.Contains("SPhrase")
                || !svenskaDataSet.Swedish.Columns.Contains("EPhrase"))
            {
                MessageBox.Show(this, "IPA, SPhrase, or EPhrase is not in the Swedish table.", "Svenska",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ipa = textBoxIPA.Text.Replace("’", "\'").Replace("\u2018", "\'");
            ipa = TruncateField(ipa, C.MaxIPALength);
            // Definition/Antonym share this box. Do not write that overlay into SPhrase.
            string sPhrase = (_showingDefinition || _showingAntonym)
                ? CurrentField("SPhrase")
                : TruncateField(StripLineForSave(boxSwedishPhrase.Text), C.MaxPhraseLength);
            string ePhrase = TruncateField(StripLineForSave(boxEnglishPhrase.Text), C.MaxPhraseLength);

            Validate();
            swedishBindingSource.EndEdit();
            DataRow row = GetCurrentSwedishDataRow();
            if (row == null) return;
            row["IPA"] = ipa.Length == 0 ? (object)DBNull.Value : ipa;
            row["SPhrase"] = sPhrase.Length == 0 ? (object)DBNull.Value : sPhrase;
            row["EPhrase"] = ePhrase.Length == 0 ? (object)DBNull.Value : ePhrase;
            if (!TryPersistSwedishChanges()) return;

            _addingIpa = false;
            _addingSwedishPhrase = false;
            _addingEnglishPhrase = false;
            _ipaRevealedByClick = CurrentRowHasIpa();
            textBoxIPA.Text = FieldText(ipa);
            if (!_showingDefinition && !_showingAntonym)
                boxSwedishPhrase.Text = sPhrase;
            boxEnglishPhrase.Text = ePhrase;
            UpdateIpaCompanionButton();
            UpdatePhraseCompanionButtons();
            refreshBoxes(false);
            refreshButtons();
        }

        private void SaveEnglishPhraseFromBox ()
        {
            string temp = StripLineForSave(boxEnglishPhrase.Text);
            temp = TruncateField(temp, C.MaxPhraseLength);
            if (SaveCurrentRowTextColumn("EPhrase", temp, true))
            {
                _addingEnglishPhrase = false;
                boxEnglishPhrase.Text = temp;
                UpdatePhraseCompanionButtons();
                ApplyEnglishPhraseVisibility(false);
                refreshButtons();
            }
        }

        /* ---------------------- Level (debug, with Frequency) ---------------------- */

        private void SaveLevelFromBox ()
        {
            if (!DataBaseExists || swedishBindingSource.Count == 0) return;
            string current = CurrentField("sLevel");
            string typed = (boxLevel.Text ?? "").Trim();
            int level;
            if (!int.TryParse(typed, out level) || level < 1 || level > 9)
            {
                MessageBox.Show(this, "Level must be an integer from 1 to 9.", "Save Level",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                boxLevel.Text = current;
                return;
            }
            if (current == level.ToString())
            {
                boxLevel.Text = current;
                return;
            }
            if (MessageBox.Show(this,
                "Level changes affect Search and Random Review. After a level is changed, Search and Random Review will not work correctly until File → Sort SQL Database has been run. Closing and restarting Svenska is also recommended.\r\n\r\nSave this level?",
                "Save Level",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                boxLevel.Text = current;
                return;
            }
            DataRow row = GetCurrentSwedishDataRow();
            if (row == null) return;
            row["sLevel"] = (byte)level;
            if (!TryPersistSwedishChanges())
            {
                boxLevel.Text = CurrentField("sLevel");
                return;
            }
            boxLevel.Text = level.ToString();
        }

        /* ---------------------- Memo (entryBox) ---------------------- */

        private void SaveMemoFromEntryBox ()
        {
            if (!DataBaseExists || swedishBindingSource.Count == 0) return;
            DataRow row = GetCurrentSwedishDataRow();
            if (row == null || row.IsNull("IDNum")) return;
            SaveMemoTextToRow(Convert.ToInt32(row["IDNum"]), entryBox.Text ?? "");
        }

        private bool SaveMemoTextToRow (int idNum, string temp)
        {
            if (!DataBaseExists) return false;
            DataRow row = FindSwedishRowById(idNum);
            if (row == null) return false;

            if (temp == null) temp = "";
            if (temp.Length > C.MaxMemoLength)
            {
                temp = temp.Substring(0, C.MaxMemoLength);
                if (GetCurrentSwedishDataRow() == row)
                    entryBox.Text = temp;
                MessageBox.Show(this,
                    "Memo truncated. Max Length " + C.MaxMemoLength.ToString() + " exceeded.",
                    "Svenska", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            temp = TruncateField(temp, C.MaxMemoLength);
            if (temp.Length == 0)
                row["Memo"] = DBNull.Value;
            else
                row["Memo"] = temp;
            if (!TryPersistSwedishChanges()) return false;
            if (GetCurrentSwedishDataRow() == row)
                entryBox.Text = temp;
            return true;
        }

        private void ClearMemoForCurrentRow ()
        {
            DataRow row = GetCurrentSwedishDataRow();
            if (row == null) return;

            string existing = FieldText(row["Memo"]);
            if (existing.Length == 0)
            {
                entryBox.Text = "";
                return;
            }

            if (SaveCurrentRowTextColumn("Memo", "", true))
                entryBox.Text = "";
        }

        /* ---------------------- File → Save Memos (LesMots file export) ---------------------- */

        private void saveMemosToolStripMenuItem_Click (object sender, EventArgs e)
        {
            try
            {
                if (!DataBaseExists || swedishBindingSource.Count == 0) return;

                Directory.CreateDirectory(rootdir);
                UserMediaPaths.EnsureUserFolders(rootdir);
                string memosDir = Path.Combine(rootdir, UserMediaPaths.MemosFolder);

                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "Text File|*.txt";
                    saveFileDialog.Title = "Save Memos to File";
                    saveFileDialog.InitialDirectory = memosDir;
                    saveFileDialog.FileName = "Memos.txt";
                    if (saveFileDialog.ShowDialog(this) != DialogResult.OK) return;

                    using (StreamWriter file = new StreamWriter(saveFileDialog.FileName, false, Encoding.Unicode))
                    {
                        int count = svenskaDataSet.Swedish.Count;
                        for (int i = 0; i < count; i++)
                        {
                            string holdMemo = FieldText(svenskaDataSet.Swedish[i]["Memo"]);
                            if (holdMemo == "") continue;
                            string line = FieldText(svenskaDataSet.Swedish[i]["IDNum"]);
                            line = line + ", " + FieldText(svenskaDataSet.Swedish[i]["Swedish"]);
                            file.WriteLine(line + ", " + holdMemo);
                        }
                    }
                }
                fileTSMI.HideDropDown();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not save memos: " + ex.Message, "Save Memos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void deleteAllMemosToolStripMenuItem_Click (object sender, EventArgs e)
        {
            if (MessageBox.Show(this,
                "Are you sure you want to Delete All Memos? They cannot be restored.",
                "Svenska",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            if (!DataBaseExists || svenskaDataSet.Swedish.Count == 0) return;
            if (!svenskaDataSet.Swedish.Columns.Contains("Memo")) return;

            Validate();
            swedishBindingSource.EndEdit();
            foreach (System.Data.DataRow row in svenskaDataSet.Swedish.Rows)
            {
                if (row.RowState == System.Data.DataRowState.Deleted) continue;
                object current = row["Memo"];
                if (current == null || current == DBNull.Value) continue;
                if (current.ToString().Length == 0) continue;
                row["Memo"] = DBNull.Value;
            }

            if (TryPersistSwedishChanges())
                entryBox.Text = "";
        }
    }
}

