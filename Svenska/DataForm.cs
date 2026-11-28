using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Svenska
{
    public partial class DataForm : Form
    {
        /// <summary>Use main form's dataset so edits (e.g. Memo) are visible without reloading from SQL.</summary>
        private readonly SvenskaDataSet _sharedSwedishDataset;
        private readonly int _initialBindingPosition;

        public DataForm () : this(null, -1)
        {
        }

        public DataForm (SvenskaDataSet sharedSwedishDataset) : this(sharedSwedishDataset, -1)
        {
        }

        public DataForm (SvenskaDataSet sharedSwedishDataset, int initialBindingPosition)
        {
            InitializeComponent();
            AutoSize = false;
            _sharedSwedishDataset = sharedSwedishDataset;
            _initialBindingPosition = initialBindingPosition;
        }

        string ExitBoxMessage = "Are you sure you want to Close?";
        bool Dirty = false;
        /// <summary>True after at least one successful Commit this session (Form1 may refresh UI).</summary>
        public bool EntryCommitted { get; private set; }
        /// <summary>Default 7; updated after each successful commit for the next entry.</summary>
        private static byte _lastSLevelUsed = 7;

        private void exitTSMI_Click (object sender, EventArgs e)
        {
            this.Close();
        }

        SvenskaConstants C = new SvenskaConstants();

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.CloseReason == CloseReason.WindowsShutDown) return;
            if (Dirty)
                switch (MessageBox.Show(this, ExitBoxMessage, "Closing...", MessageBoxButtons.YesNo))
                {
                    case DialogResult.No:
                        e.Cancel = true;
                        break;
                    default: break;
                }
        }

        private void swedishBindingNavigatorSaveItem_Click (object sender, EventArgs e)
        {
            this.Validate();
            this.swedishBindingSource.EndEdit();
            SvenskaDataSet ds = swedishBindingSource.DataSource as SvenskaDataSet;
            if (ds != null)
                this.tableAdapterManager.UpdateAll(ds);
        }

        private void DataForm_Load (object sender, EventArgs e)
        {
            FormLayout.FitClientToControls(this);
            if (_sharedSwedishDataset != null)
            {
                swedishBindingSource.DataSource = _sharedSwedishDataset;
                swedishBindingSource.DataMember = "Swedish";
            }
            else
                this.swedishTableAdapter.Fill(this.svenskaDataSet.Swedish);
            LevelSelectBox.Value = _lastSLevelUsed;
            WireClearDeleteButtonRefresh();
            WireTextTargetTracking(boxSwedish, boxEnglishWord, boxInfinitive, boxSwedishPhrase, boxEnglishPhrase, boxIPA, textFrench, boxFrequency, boxWFunc, boxTense, boxAuxFunc, boxExFunc);
            UpdateNextIdNumDisplay();
            SetCommitReadyState(false);
            UpdateClearDeleteButtonState();
            ScheduleShowLastDataRowAndFocusSwedish();
        }

        private void WireClearDeleteButtonRefresh()
        {
            swedishDataGridView.SelectionChanged += delegate { UpdateClearDeleteButtonState(); };

            EventHandler entryChanged = delegate
            {
                UpdateClearDeleteButtonState();
                if (buttonCommit.BackColor == Color.Green)
                    buttonCommit.BackColor = Color.Red;
            };
            boxSwedish.TextChanged += entryChanged;
            boxEnglishWord.TextChanged += entryChanged;
            boxInfinitive.TextChanged += entryChanged;
            boxSwedishPhrase.TextChanged += entryChanged;
            boxEnglishPhrase.TextChanged += entryChanged;
            boxIPA.TextChanged += entryChanged;
            textFrench.TextChanged += entryChanged;
            boxWFunc.TextChanged += entryChanged;
            boxTense.TextChanged += entryChanged;
            boxAuxFunc.TextChanged += entryChanged;
            boxExFunc.TextChanged += entryChanged;
            boxFrequency.TextChanged += entryChanged;
            comboBoxWFunc.TextChanged += entryChanged;
            comboBoxWFunc.SelectedIndexChanged += entryChanged;
            comboBoxTense.TextChanged += entryChanged;
            comboBoxTense.SelectedIndexChanged += entryChanged;
            comboBoxAuxFunc.TextChanged += entryChanged;
            comboBoxAuxFunc.SelectedIndexChanged += entryChanged;
            comboBoxExFunc.TextChanged += entryChanged;
            comboBoxExFunc.SelectedIndexChanged += entryChanged;
        }

        private bool HasEntryFieldInput()
        {
            return !string.IsNullOrWhiteSpace(boxSwedish.Text)
                || !string.IsNullOrWhiteSpace(boxEnglishWord.Text)
                || !string.IsNullOrWhiteSpace(boxInfinitive.Text)
                || !string.IsNullOrWhiteSpace(boxSwedishPhrase.Text)
                || !string.IsNullOrWhiteSpace(boxEnglishPhrase.Text)
                || !string.IsNullOrWhiteSpace(boxIPA.Text)
                || !string.IsNullOrWhiteSpace(textFrench.Text)
                || !string.IsNullOrWhiteSpace(boxWFunc.Text)
                || !string.IsNullOrWhiteSpace(boxTense.Text)
                || !string.IsNullOrWhiteSpace(boxAuxFunc.Text)
                || !string.IsNullOrWhiteSpace(boxExFunc.Text)
                || !string.IsNullOrWhiteSpace(boxFrequency.Text)
                || !string.IsNullOrWhiteSpace(comboBoxWFunc.Text)
                || !string.IsNullOrWhiteSpace(comboBoxTense.Text)
                || !string.IsNullOrWhiteSpace(comboBoxAuxFunc.Text)
                || !string.IsNullOrWhiteSpace(comboBoxExFunc.Text);
        }

        private void UpdateClearDeleteButtonState()
        {
            if (IsSwedishGridRowSelected())
            {
                buttonClearData.Text = "Delete";
                buttonClearData.Enabled = true;
            }
            else if (HasEntryFieldInput())
            {
                buttonClearData.Text = "Clear";
                buttonClearData.Enabled = true;
            }
            else
            {
                buttonClearData.Text = "Clear";
                buttonClearData.Enabled = false;
            }
        }

        /// <summary>Dataset bound to the grid (shared from Form1 or local).</summary>
        private SvenskaDataSet ActiveDataSet
        {
            get { return swedishBindingSource.DataSource as SvenskaDataSet ?? svenskaDataSet; }
        }

        private static string EscapeSwedishSelect(string swedish)
        {
            return swedish.Replace("'", "''");
        }

        private int ComputeNextIdNum()
        {
            int max = 0;
            foreach (DataRow row in ActiveDataSet.Swedish.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;
                int id = Convert.ToInt32(row["IDNum"]);
                if (id > max) max = id;
            }
            return max + 1;
        }

        private void UpdateNextIdNumDisplay()
        {
            boxIDNum.Text = ComputeNextIdNum().ToString();
        }

        /// <summary>Green = last Test passed; Commit always runs full validation regardless of color.</summary>
        private void SetCommitReadyState(bool ready)
        {
            buttonCommit.BackColor = ready ? Color.Green : Color.Red;
            buttonCommit.Enabled = true;
        }

        /// <summary>Binding index of the row with the highest IDNum.</summary>
        private int FindLastDataRowPosition()
        {
            if (swedishBindingSource.Count == 0)
                return 0;
            int bestPos = 0;
            int maxId = int.MinValue;
            for (int i = 0; i < swedishBindingSource.Count; i++)
            {
                DataRowView view = swedishBindingSource[i] as DataRowView;
                if (view == null) continue;
                int id = Convert.ToInt32(view["IDNum"]);
                if (id >= maxId)
                {
                    maxId = id;
                    bestPos = i;
                }
            }
            return bestPos;
        }

        /// <summary>Scroll the grid so the last data row (highest ID) is visible; do not leave a row selected for delete.</summary>
        private void ShowLastDataRow()
        {
            if (swedishBindingSource.Count == 0)
                return;
            int pos = FindLastDataRowPosition();
            swedishBindingSource.Position = pos;
            swedishDataGridView.ClearSelection();
            if (pos < 0 || pos >= swedishDataGridView.Rows.Count)
                return;
            int visibleRows = swedishDataGridView.DisplayedRowCount(false);
            int first = pos - visibleRows + 1;
            if (first < 0)
                first = 0;
            swedishDataGridView.FirstDisplayedScrollingRowIndex = first;
        }

        private void ScheduleShowLastDataRowAndFocusSwedish()
        {
            if (IsDisposed || !IsHandleCreated)
                return;
            BeginInvoke(new MethodInvoker(ShowLastDataRowAndFocusSwedish));
        }

        private void ShowLastDataRowAndFocusSwedish()
        {
            ShowLastDataRow();
            FocusSwedishWordBox();
        }

        private void FocusSwedishWordBox()
        {
            if (!boxSwedish.CanFocus)
                return;
            boxSwedish.Focus();
            boxSwedish.Select();
        }

        private void SyncFunctionCodesFromCombos()
        {
            if (!string.IsNullOrEmpty(comboBoxWFunc.Text))
                comboBoxWFunc_SelectedIndexChanged(comboBoxWFunc, EventArgs.Empty);
            if (!string.IsNullOrEmpty(comboBoxTense.Text))
                comboBoxTense_SelectedIndexChanged(comboBoxTense, EventArgs.Empty);
            if (!string.IsNullOrEmpty(comboBoxAuxFunc.Text))
                comboBoxAuxFunc_SelectedIndexChanged(comboBoxAuxFunc, EventArgs.Empty);
            if (!string.IsNullOrEmpty(comboBoxExFunc.Text))
                comboBoxExFunc_SelectedIndexChanged(comboBoxExFunc, EventArgs.Empty);
        }

        private void PrepareEntryFields()
        {
            SyncFunctionCodesFromCombos();
            boxSwedish.Text = StripLine(boxSwedish.Text);
            boxEnglishWord.Text = StripLine(boxEnglishWord.Text);
            boxInfinitive.Text = StripLine(boxInfinitive.Text);
            boxSwedishPhrase.Text = StripLine(boxSwedishPhrase.Text);
            boxEnglishPhrase.Text = StripLine(boxEnglishPhrase.Text);
            boxIPA.Text = StripLine(boxIPA.Text);
            textFrench.Text = StripLine(textFrench.Text);
            if (boxWFunc.Text.Length > C.MaxWFuncLength)
                boxWFunc.Text = boxWFunc.Text.Substring(0, C.MaxWFuncLength);
            if (boxTense.Text.Length > C.MaxTenseLength)
                boxTense.Text = boxTense.Text.Substring(0, C.MaxTenseLength);
            if (boxAuxFunc.Text.Length > C.MaxAuxFuncLength)
                boxAuxFunc.Text = boxAuxFunc.Text.Substring(0, C.MaxAuxFuncLength);
            if (boxExFunc.Text.Length > C.MaxExFuncLength)
                boxExFunc.Text = boxExFunc.Text.Substring(0, C.MaxExFuncLength);
        }

        private void TruncateIfLong(TextBox box, int maxLen, string fieldLabel)
        {
            if (box.Text.Length > maxLen)
            {
                box.Text = box.Text.Substring(0, maxLen);
                MessageBox.Show(fieldLabel + " truncated to " + maxLen + " characters.");
            }
        }

        private bool ValidateEntry(out string errorMessage)
        {
            errorMessage = "";
            PrepareEntryFields();

            TruncateIfLong(boxSwedish, C.MaxSwedishWordLength, "Swedish word");
            TruncateIfLong(boxEnglishWord, C.MaxEnglishLength, "English word");
            TruncateIfLong(boxInfinitive, C.MaxInfinitiveLength, "Infinitive");
            TruncateIfLong(boxSwedishPhrase, C.MaxPhraseLength, "Swedish phrase");
            TruncateIfLong(boxEnglishPhrase, C.MaxPhraseLength, "English phrase");
            TruncateIfLong(boxIPA, C.MaxIPALength, "IPA");
            TruncateIfLong(textFrench, C.MaxFrenchLength, "French");

            if (boxSwedish.Text.Length == 0)
            {
                errorMessage = "Swedish word is required.";
                return false;
            }
            if (boxEnglishWord.Text.Length == 0)
            {
                errorMessage = "English word is required.";
                return false;
            }
            string wfunc = boxWFunc.Text.Trim();
            if (wfunc.Length == 0)
            {
                errorMessage = "Word function (WFunc) is required. Choose a function from the list (Unknown is allowed).";
                return false;
            }
            if (wfunc.Length > C.MaxWFuncLength)
            {
                errorMessage = "WFunc must be " + C.MaxWFuncLength + " character(s).";
                return false;
            }
            string tense = boxTense.Text.Trim();
            if (tense.Length > C.MaxTenseLength)
            {
                errorMessage = "Tense must be at most " + C.MaxTenseLength + " character(s).";
                return false;
            }
            // Tense-only allow-list (empty/"0" OK). Do not apply to WFunc / AuxFunc / ExFunc.
            if (!SvenskaConstants.IsAllowedTenseCode(tense))
            {
                errorMessage = "Tense must be empty or one of: I (Infinitive), N (Present), P (Past Imperfect), K (Present Perfect), T (Past Perfect), F (Future Helper), S (Past Participle), V (Unspecified Verb).";
                return false;
            }
            if (boxAuxFunc.Text.Length > C.MaxAuxFuncLength)
            {
                errorMessage = "AuxFunc must be at most " + C.MaxAuxFuncLength + " character(s).";
                return false;
            }
            if (boxExFunc.Text.Length > C.MaxExFuncLength)
            {
                errorMessage = "ExFunc must be at most " + C.MaxExFuncLength + " character(s).";
                return false;
            }
            // Frequency optional (nullable int); empty OK, non-empty must parse as integer.
            string freqText = boxFrequency.Text.Trim();
            if (freqText.Length > 0)
            {
                int freq;
                if (!int.TryParse(freqText, out freq))
                {
                    errorMessage = "Frequency must be empty or an integer.";
                    return false;
                }
            }
            return true;
        }

        private Control _textInsertTarget = null;

        private void WireTextTargetTracking (params Control[] targets)
        {
            foreach (Control target in targets)
            {
                if (target == null) continue;
                target.Enter += delegate { _textInsertTarget = target; };
            }
        }

        private int SearchSwedish(string SwedishInput, bool Ask)
        {
            int Index = 0;
            DataRow[] SwedishRows;
            try
            {
                string escaped = EscapeSwedishSelect(SwedishInput);
                SwedishRows = ActiveDataSet.Swedish.Select("Swedish = '" + escaped + "'");
                int findings = SwedishRows.Length;
                if (findings > 0)
                {
                    if (Ask)
                    {
                        Index = Convert.ToInt32(SwedishRows[0]["IDNum"].ToString());
                        string message = SwedishInput + " is already entered at " + Index.ToString() + " Enter it again?";
                        string caption = "";
                        var result = MessageBox.Show(message, caption, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (result == DialogResult.No) return 1;
                        else return 0;
                    }
                    else return 1;
                }
                else return 0;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            MessageBox.Show("We should never get here - SearchSwedish");
            return 0;
        }

        private bool IsSwedishGridRowSelected()
        {
            return swedishDataGridView.SelectedRows.Count > 0;
        }

        private void ClearEntryFields()
        {
            boxSwedish.Text = "";
            boxEnglishWord.Text = "";
            boxInfinitive.Text = "";
            boxSwedishPhrase.Text = "";
            boxEnglishPhrase.Text = "";
            boxIPA.Text = "";
            textFrench.Text = "";
            boxWFunc.Text = "";
            comboBoxWFunc.Text = "";
            boxTense.Text = "";
            comboBoxTense.Text = "";
            boxAuxFunc.Text = "";
            comboBoxAuxFunc.Text = "";
            boxExFunc.Text = "";
            comboBoxExFunc.Text = "";
            boxFrequency.Text = "";
            UpdateNextIdNumDisplay();
            SetCommitReadyState(false);
            UpdateClearDeleteButtonState();
            ShowLastDataRowAndFocusSwedish();
        }

        private bool DeleteSelectedSwedishRow()
        {
            if (!IsSwedishGridRowSelected())
                return false;

            swedishBindingSource.EndEdit();
            DataGridViewRow gridRow = swedishDataGridView.SelectedRows[0];
            DataRowView rowView = gridRow.DataBoundItem as DataRowView;
            if (rowView == null)
                return false;
            SvenskaDataSet.SwedishRow swedishRow = rowView.Row as SvenskaDataSet.SwedishRow;
            if (swedishRow == null || swedishRow.RowState == DataRowState.Deleted)
                return false;

            int idNum = swedishRow.IDNum;
            string swedishWord = swedishRow.Swedish;
            string message = "Delete this entry from the database?\n\n"
                + "ID " + idNum + ": " + swedishWord + "\n\n"
                + "Other rows keep their ID numbers (gaps are allowed).";
            if (MessageBox.Show(this, message, "Data Form — Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return false;

            try
            {
                SvenskaDataSet ds = ActiveDataSet;
                swedishRow.Delete();
                this.swedishTableAdapter.Update(ds.Swedish);
                this.swedishTableAdapter.Fill(ds.Swedish);

                Dirty = true;
                ClearEntryFields();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete entry: " + ex.Message, "Data Form", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        private void buttonClearData_Click(object sender, EventArgs e)
        {
            if (!buttonClearData.Enabled)
                return;
            if (IsSwedishGridRowSelected())
            {
                DeleteSelectedSwedishRow();
                UpdateClearDeleteButtonState();
                return;
            }
            ClearEntryFields();
        }

        private byte GetSLevel()
        {
            return (byte)LevelSelectBox.Value;
        }

        string comboBoxWFuncText = "";
        private void comboBoxWFunc_SelectedIndexChanged(object sender, EventArgs e)
        {
            // WFunc only — do not clear, disable, or otherwise touch Tense.
            switch (comboBoxWFunc.Text)
            {
                case "Adverb": boxWFunc.Text = "B"; break;
                case "Noun": boxWFunc.Text = "U"; break;
                case "Verb": boxWFunc.Text = "V"; break;
                case "Adjective": boxWFunc.Text = "J"; break;
                case "Conjunction": boxWFunc.Text = "C"; break;
                case "Pronoun": boxWFunc.Text = "O"; break;
                case "Preposition": boxWFunc.Text = "P"; break;
                case "Negation": boxWFunc.Text = "N"; break;
                case "Numeral": boxWFunc.Text = "M"; break;
                case "Abbreviation": boxWFunc.Text = "T"; break;
                case "Interjection": boxWFunc.Text = "Y"; break;
                case "Unknown": boxWFunc.Text = "0"; break;
                default: boxWFunc.Text = "0"; break;
            }
            comboBoxWFuncText = comboBoxWFunc.Text;
        }

        string comboBoxTenseText = "";
        private void comboBoxTense_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Tense codes only — independent of WFunc.
            switch (comboBoxTense.Text)
            {
                case "Verb":
                case "Unspecified Verb":
                    boxTense.Text = "V"; break;
                case "Infinitive":
                    boxTense.Text = "I"; break;
                case "Present":
                    boxTense.Text = "N"; break;
                case "Past Imperfect":
                    boxTense.Text = "P"; break;
                case "Present Perfect":
                    boxTense.Text = "K"; break;
                case "Past Perfect":
                    boxTense.Text = "T"; break;
                case "Future Helper":
                    boxTense.Text = "F"; break;
                case "Past Participle":
                    boxTense.Text = "S"; break;
                default:
                    // Also accept "Symbol - English" / legacy labels via shared mapper.
                    string code = SvenskaConstants.TenseCodeFromLabel(comboBoxTense.Text);
                    boxTense.Text = string.IsNullOrEmpty(code) ? "0" : code;
                    break;
            }
            comboBoxTenseText = comboBoxTense.Text;
        }

        string comboBoxAuxFuncText = "";
        private void comboBoxAuxFunc_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBoxAuxFunc.Text)
            {
                case "Noun": boxAuxFunc.Text = "N"; break;
                case "Adjective": boxAuxFunc.Text = "J"; break;
                case "Verb": boxAuxFunc.Text = "V"; break;
                case "Animal": boxAuxFunc.Text = "A"; break;
                case "Body": boxAuxFunc.Text = "B"; break;
                case "Color": boxAuxFunc.Text = "C"; break;
                case "Direction": boxAuxFunc.Text = "D"; break;
                case "Food": boxAuxFunc.Text = "é"; break;
                case "food": boxAuxFunc.Text = "è"; break;
                case "Household": boxAuxFunc.Text = "<"; break;
                case "household": boxAuxFunc.Text = ">"; break;
                case "Numeric": boxAuxFunc.Text = "N"; break;
                case "Time": boxAuxFunc.Text = "T"; break;
                case "Work": boxAuxFunc.Text = "á"; break;
                case "Weather": boxAuxFunc.Text = "W"; break;
                case "Travel": boxAuxFunc.Text = "t"; break;
                case "Unknown": boxAuxFunc.Text = "0"; break;
                default: boxAuxFunc.Text = "0"; break;
            }
            comboBoxAuxFuncText = comboBoxAuxFunc.Text;
        }

        string comboBoxExFuncText = "";
        private void comboBoxExFunc_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Extra function codes — same style as AuxFunc; extend as needed.
            switch (comboBoxExFunc.Text)
            {
                case "Noun": boxExFunc.Text = "N"; break;
                case "Adjective": boxExFunc.Text = "J"; break;
                case "Verb": boxExFunc.Text = "V"; break;
                case "Animal": boxExFunc.Text = "A"; break;
                case "Body": boxExFunc.Text = "B"; break;
                case "Color": boxExFunc.Text = "C"; break;
                case "Direction": boxExFunc.Text = "D"; break;
                case "Food": boxExFunc.Text = "é"; break;
                case "Household": boxExFunc.Text = "<"; break;
                case "Numeric": boxExFunc.Text = "N"; break;
                case "Time": boxExFunc.Text = "T"; break;
                case "Work": boxExFunc.Text = "á"; break;
                case "Weather": boxExFunc.Text = "W"; break;
                case "Travel": boxExFunc.Text = "t"; break;
                case "Unknown": boxExFunc.Text = "0"; break;
                default: boxExFunc.Text = "0"; break;
            }
            comboBoxExFuncText = comboBoxExFunc.Text;
        }

        private string StripLine(string input)
        {
            input = input.Replace("\'", "’");
            input = input.Replace("\'", "’");
            input = input.Replace("\"", "-");
            input = input.Replace("`", "");
            input = input.Replace("–", "-");
            input = input.Replace("–", "-");
            input = input.Replace("\n", String.Empty);
            input = input.Replace("\r", String.Empty);
            input = input.Replace("\t", " ");
            input = input.Trim();
            return input;
        }

        private static void SetNullableString(DataRow row, string column, string value)
        {
            if (string.IsNullOrEmpty(value) || value == "0")
                row[column] = DBNull.Value;
            else
                row[column] = value;
        }

        private void ApplyEntryToSwedishRow(DataRow row)
        {
            byte level = GetSLevel();
            row["sLevel"] = level;
            row["Swedish"] = boxSwedish.Text;
            row["English"] = boxEnglishWord.Text;
            if (boxInfinitive.Text.Length == 0)
                row["Infinitive"] = DBNull.Value;
            else
                row["Infinitive"] = boxInfinitive.Text;
            row["IPA"] = boxIPA.Text.Length == 0 ? (object)DBNull.Value : boxIPA.Text;
            if (row.Table.Columns.Contains("French"))
                row["French"] = textFrench.Text.Length == 0 ? (object)DBNull.Value : textFrench.Text;
            row["WFunc"] = boxWFunc.Text;
            SetNullableString(row, "AuxFunc", boxAuxFunc.Text);
            SetNullableString(row, "ExFunc", boxExFunc.Text);
            SetNullableString(row, "Tense", boxTense.Text);
            if (boxSwedishPhrase.Text.Length == 0)
                row["SPhrase"] = DBNull.Value;
            else
                row["SPhrase"] = boxSwedishPhrase.Text;
            if (boxEnglishPhrase.Text.Length == 0)
                row["EPhrase"] = DBNull.Value;
            else
                row["EPhrase"] = boxEnglishPhrase.Text;
            // Definition / Antonym left null on Add (edit on Form1).
            row["Definition"] = DBNull.Value;
            row["Antonym"] = DBNull.Value;
            string freqText = boxFrequency.Text.Trim();
            if (freqText.Length == 0)
                row["Frequency"] = DBNull.Value;
            else
                row["Frequency"] = int.Parse(freqText);
        }

        /// <summary>Adds a Swedish row to the active dataset and database. Returns new IDNum, or -1 on failure.</summary>
        private int AddWordSwedish()
        {
            PrepareEntryFields();
            SvenskaDataSet ds = ActiveDataSet;
            int newId = ComputeNextIdNum();
            try
            {
                if (!ds.Swedish.Columns.Contains("sLevel"))
                {
                    MessageBox.Show("Swedish table is missing the sLevel column. Rebuild the solution and restart the application.", "Data Form", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return -1;
                }
                if (!ds.Swedish.Columns.Contains("ExFunc"))
                {
                    MessageBox.Show("Swedish table is missing the ExFunc column. Rebuild the solution and restart the application.", "Data Form", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return -1;
                }
                if (!ds.Swedish.Columns.Contains("French"))
                {
                    MessageBox.Show("Swedish table is missing the French column. Rebuild the solution and restart the application.", "Data Form", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return -1;
                }

                swedishBindingSource.EndEdit();
                SvenskaDataSet.SwedishRow workRow = ds.Swedish.NewSwedishRow();
                workRow.IDNum = newId;
                ApplyEntryToSwedishRow(workRow);
                workRow.User1 = 0;
                workRow.User2 = 0;
                workRow.User3 = 0;
                workRow.User4 = 0;
                workRow.User5 = 0;
                workRow.SetMemoNull();
                // Frequency set in ApplyEntryToSwedishRow (empty → NULL).

                ds.Swedish.AddSwedishRow(workRow);
                ApplyEntryToSwedishRow(workRow);

                this.swedishTableAdapter.Update(new DataRow[] { workRow });
                return newId;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not add entry: " + ex.Message, "Data Form", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return -1;
            }
        }

        private void buttonTest_Click(object sender, EventArgs e)
        {
            string errorMessage;
            if (!TryValidateEntryForCommit(false, out errorMessage))
            {
                if (!string.IsNullOrEmpty(errorMessage))
                    MessageBox.Show(errorMessage, "Data Form", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SetCommitReadyState(false);
            }
            else
                SetCommitReadyState(true);
            UpdateNextIdNumDisplay();
            UpdateClearDeleteButtonState();
        }

        /// <summary>Full validation used by Commit; Test uses the same checks (duplicate Swedish optional confirm).</summary>
        private bool TryValidateEntryForCommit(bool confirmDuplicateSwedish, out string errorMessage)
        {
            errorMessage = "";
            PrepareEntryFields();
            if (SearchSwedish(boxSwedish.Text, confirmDuplicateSwedish) > 0)
            {
                if (confirmDuplicateSwedish)
                    ClearEntryFields();
                errorMessage = confirmDuplicateSwedish ? "" : "This Swedish word is already in the database.";
                return false;
            }
            return ValidateEntry(out errorMessage);
        }

        private void buttonCommit_Click(object sender, EventArgs e)
        {
            string errorMessage;
            if (!TryValidateEntryForCommit(true, out errorMessage))
            {
                if (!string.IsNullOrEmpty(errorMessage))
                    MessageBox.Show(errorMessage, "Data Form", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SetCommitReadyState(false);
                return;
            }

            int newId = AddWordSwedish();
            if (newId < 0)
            {
                SetCommitReadyState(false);
                return;
            }

            _lastSLevelUsed = GetSLevel();
            Dirty = true;
            EntryCommitted = true;
            SetCommitReadyState(false);
            ClearEntryFields();
        }

        private void boxFrequency_TextChanged (object sender, EventArgs e)
        {

        }

    }
}
