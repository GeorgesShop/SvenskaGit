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

            // Combined boxes display decoded names, not codes — Copy only until function context menus land.
            ContextMenuStrip ctxWFuncTense = new ContextMenuStrip();
            AddClipboardMenuItems(ctxWFuncTense, boxWFuncTense);
            boxWFuncTense.ContextMenuStrip = ctxWFuncTense;

            ContextMenuStrip ctxAuxEx = new ContextMenuStrip();
            AddClipboardMenuItems(ctxAuxEx, boxAuxFuncExFunc);
            boxAuxFuncExFunc.ContextMenuStrip = ctxAuxEx;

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
            ToolStripMenuItem miSaveEPhrase = new ToolStripMenuItem("Save English Phrase");
            miSaveEPhrase.Click += delegate { SaveEnglishPhraseFromBox(); };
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
            entryBox.ContextMenuStrip = ctxMemo;

            deleteAllMemosTSMI.Click += deleteAllMemosToolStripMenuItem_Click;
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

        /* ---------------------- Memo (entryBox) ---------------------- */

        private void SaveMemoFromEntryBox ()
        {
            if (!DataBaseExists || swedishBindingSource.Count == 0) return;
            if (GetCurrentSwedishDataRow() == null) return;

            string temp = entryBox.Text ?? "";
            if (temp.Length > C.MaxMemoLength)
            {
                temp = temp.Substring(0, C.MaxMemoLength);
                MessageBox.Show(this,
                    "Memo truncated. Max Length " + C.MaxMemoLength.ToString() + " exceeded.",
                    "Svenska", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            temp = TruncateField(temp, C.MaxMemoLength);
            if (SaveCurrentRowTextColumn("Memo", temp, true))
                entryBox.Text = temp;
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

                DataRow currentRow = GetCurrentSwedishDataRow();
                if (currentRow != null && !IsInSearchMode())
                {
                    string temp = entryBox.Text ?? "";
                    if (temp.Length > C.MaxMemoLength)
                    {
                        temp = temp.Substring(0, C.MaxMemoLength);
                        entryBox.Text = temp;
                        MessageBox.Show(this,
                            "Memo truncated. Max Length " + C.MaxMemoLength.ToString() + " exceeded.",
                            "Svenska", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    if (temp.Length == 0)
                        currentRow["Memo"] = DBNull.Value;
                    else
                        currentRow["Memo"] = temp;
                }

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

