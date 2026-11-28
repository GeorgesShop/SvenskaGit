using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using WMPLib;

namespace Svenska
{
    public partial class SvenskaForm1 : Form
    {
        bool DataBaseExists = false;
        string EOFMessage = "You have reached the end of the data base.\n\nReturn to beginning?";
        string NoData = "No data loaded.";

        string rootdir = UserMediaPaths.GetUserRoot();
        bool JPGExists;
        bool WordAudioExists;
        bool PhraseAudioExists;
        // Auto-play only when BindingSource position changes (not on every refreshBoxes).
        int _lastAutoPlayedPosition = -1;

        // boxSwedishPhrase hosts SPhrase, Definition, or Antonym (LesMots boxFrenchPhrase pattern).
        bool _showingDefinition;
        bool _showingAntonym;
        bool _addingSwedishPhrase;
        bool _addingEnglishPhrase;
        bool _addingIpa;
        bool _ipaRevealedByClick;
        bool _frenchRevealedByClick;

        Point _defaultAntonymLocation;
        Point _definitionButtonLocation;
        bool _antonymLayoutDefaultsCaptured;

        Size _defaultSPhraseButtonSize;
        Size _defaultEPhraseButtonSize;
        Size _defaultIpaButtonSize;
        Font _defaultSPhraseButtonFont;
        Font _defaultEPhraseButtonFont;
        Font _defaultIpaButtonFont;
        bool _optionalFieldButtonDefaultsCaptured;

        const string LabelSwedishPhrase = "Swedish Phrase";
        const string LabelEnglishPhrase = "English Phrase";
        const string LabelIpa = "IPA";
        const string LabelAddSwedishPhrase = "Add Swedish\nPhrase";
        const string LabelAddEnglishPhrase = "Add English\nPhrase";
        const string LabelAddIpa = "Add IPA";

        readonly SvenskaConstants C = new SvenskaConstants();
        WindowsMediaPlayer wplayer = new WindowsMediaPlayer();
        readonly ToolTip toolTipCodes = new ToolTip();

        static readonly Color PictureAvailableColor = Color.LightGreen;

        public SvenskaForm1 ()
        {
            InitializeComponent();
            CaptureAntonymLayoutDefaults();
            CaptureOptionalFieldButtonDefaults();
            WireFieldContextMenus();
            WireSearchMenus();
            WireReviewMenus();
            WireUserMenus();
            WireHelpMenus();
            swedishBindingSource.CurrentChanged += swedishBindingSource_CurrentChanged;
            buttonFrench.Click += buttonFrench_Click;
            buttonKnown.Click += buttonKnown_Click;
            FormClosing += SvenskaForm1_MainFormClosing;
            SettingsTSMI.DropDownOpening += SettingsTSMI_DropDownOpening;
            ApplyDebugSessionVisibility();
            ApplySqlMaintenanceGates();
        }

        private void SvenskaForm1_MainFormClosing (object sender, FormClosingEventArgs e)
        {
            SaveShutdownState();
        }

        private void exitTSMI_Click (object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load (object sender, EventArgs e)
        {
            FormLayout.FitClientToControls(this);
            try
            {
                Directory.CreateDirectory(rootdir);
                UserMediaPaths.EnsureUserFolders(rootdir);
            }
            catch { /* folders may already exist */ }

            RestorePageSizeFromSettings();
            ApplyDebugSessionVisibility();
            ApplySqlMaintenanceGates();

            try
            {
                this.swedishTableAdapter.Fill(this.svenskaDataSet.Swedish);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load Swedish database:\n" + ex.Message);
                DataBaseExists = false;
                refreshButtons();
                return;
            }

            if ((int)svenskaDataSet.Swedish.Count > 0) DataBaseExists = true;

            int lastUser = Properties.Settings.Default.lastUser;
            _suppressUserSwitchSave = true;
            SetUserNum(lastUser);
            _suppressUserSwitchSave = false;
            LoadUserDisplaySettings(_currentUserNum);

            if (DataBaseExists)
            {
                RestoreBindingPositionForUser(_currentUserNum);
                refreshBoxes(false);
                refreshButtons();
            }
            else
            {
                refreshButtons();
                MessageBox.Show(NoData);
            }
        }

        private string FieldText (object value)
        {
            if (value == null || value == DBNull.Value) return "";
            return value.ToString().Trim();
        }

        private DataRow GetCurrentSwedishDataRow ()
        {
            if (!DataBaseExists || swedishBindingSource.Count == 0) return null;
            DataRowView drv = swedishBindingSource.Current as DataRowView;
            return drv == null ? null : drv.Row;
        }

        private string BindingFieldAt (int position, string columnName)
        {
            if (position < 0 || position >= swedishBindingSource.Count) return "";
            DataRowView drv = swedishBindingSource[position] as DataRowView;
            if (drv == null) return "";
            return FieldText(drv[columnName]);
        }

        private string CurrentField (string columnName)
        {
            DataRow row = GetCurrentSwedishDataRow();
            if (row == null || !row.Table.Columns.Contains(columnName)) return "";
            return FieldText(row[columnName]);
        }

        private int BindingLastIndex ()
        {
            return swedishBindingSource.Count - 1;
        }

        private string CurrentSwedishWord ()
        {
            return CurrentField("Swedish");
        }

        private bool CurrentRowHasSwedishPhrase ()
        {
            return CurrentField("SPhrase") != "";
        }

        private bool CurrentRowHasEnglishPhrase ()
        {
            return CurrentField("EPhrase") != "";
        }

        private bool CurrentRowHasIpa ()
        {
            return CurrentField("IPA") != "";
        }

        private bool CurrentRowHasDefinition ()
        {
            return CurrentField("Definition") != "";
        }

        private bool CurrentRowHasAntonym ()
        {
            return CurrentField("Antonym") != "";
        }

        /* ---------------------------------- Definition / Antonym layout --------------------------------- */

        private void CaptureAntonymLayoutDefaults ()
        {
            if (_antonymLayoutDefaultsCaptured) return;
            _defaultAntonymLocation = buttonAntonym.Location;
            _definitionButtonLocation = buttonDefinition.Location;
            _antonymLayoutDefaultsCaptured = true;
        }

        private void LayoutAntonymButtonPosition ()
        {
            CaptureAntonymLayoutDefaults();
            // With Definition: Antonym stays lower. Without Definition: Antonym occupies Definition's slot.
            if (CurrentRowHasDefinition())
                buttonAntonym.Location = _defaultAntonymLocation;
            else
                buttonAntonym.Location = _definitionButtonLocation;
        }

        private void ClearDefinitionAntonymDisplay ()
        {
            _showingDefinition = false;
            _showingAntonym = false;
            buttonDefinition.BackColor = Color.AliceBlue;
            buttonDefinition.UseVisualStyleBackColor = false;
            buttonAntonym.BackColor = Color.AliceBlue;
            buttonAntonym.UseVisualStyleBackColor = false;
        }

        private void ClearTransientRevealState ()
        {
            ClearDefinitionAntonymDisplay();
            _addingSwedishPhrase = false;
            _addingEnglishPhrase = false;
            _addingIpa = false;
            _ipaRevealedByClick = false;
            _frenchRevealedByClick = false;
        }

        private void RestoreSwedishPhraseBox (bool forceVisible)
        {
            ClearDefinitionAntonymDisplay();
            string phrase = CurrentField("SPhrase");
            boxSwedishPhrase.Text = phrase;
            if (forceVisible)
            {
                boxSwedishPhrase.Visible = true;
                if (phrase == "")
                {
                    _addingSwedishPhrase = true;
                    boxSwedishPhrase.Focus();
                }
            }
            else
                ApplySwedishPhraseVisibility(false);
        }

        /* ---------------------------------- Optional-field companion buttons (LesMots) --------------------------------- */

        private void CaptureOptionalFieldButtonDefaults ()
        {
            if (_optionalFieldButtonDefaultsCaptured) return;
            _defaultSPhraseButtonSize = buttonSPhrase.Size;
            _defaultEPhraseButtonSize = buttonEPhrase.Size;
            _defaultIpaButtonSize = buttonIPA.Size;
            _defaultSPhraseButtonFont = buttonSPhrase.Font;
            _defaultEPhraseButtonFont = buttonEPhrase.Font;
            _defaultIpaButtonFont = buttonIPA.Font;
            _optionalFieldButtonDefaultsCaptured = true;
        }

        private void ApplyOptionalFieldCompanionButton (Button button, Size defaultSize, Font defaultFont,
            string filledText, string emptyText, bool hasContent)
        {
            CaptureOptionalFieldButtonDefaults();
            button.Enabled = true;
            button.Size = defaultSize;
            button.TextAlign = ContentAlignment.MiddleCenter;
            button.UseVisualStyleBackColor = false;
            if (hasContent)
            {
                button.Font = defaultFont;
                button.Text = filledText;
            }
            else
            {
                // Smaller font so "Add …" fits the existing button size (LesMots keepDefaultSize).
                button.Font = new Font(defaultFont.FontFamily, 8.25f, defaultFont.Style);
                button.Text = emptyText;
            }
            button.BackColor = Color.AliceBlue;
            button.ForeColor = SystemColors.ControlText;
        }

        private void UpdatePhraseCompanionButtons ()
        {
            ApplyOptionalFieldCompanionButton(buttonSPhrase, _defaultSPhraseButtonSize, _defaultSPhraseButtonFont,
                LabelSwedishPhrase, LabelAddSwedishPhrase, CurrentRowHasSwedishPhrase());
            ApplyOptionalFieldCompanionButton(buttonEPhrase, _defaultEPhraseButtonSize, _defaultEPhraseButtonFont,
                LabelEnglishPhrase, LabelAddEnglishPhrase, CurrentRowHasEnglishPhrase());
            ApplyPhraseAudioButtonColor();
        }

        private void ApplyPhraseAudioButtonColor ()
        {
            // DarkBlue when Phrases\ audio exists for current word; keep Add-caption logic intact.
            buttonSPhrase.UseVisualStyleBackColor = false;
            if (PhraseAudioExists)
            {
                buttonSPhrase.BackColor = Color.DarkBlue;
                buttonSPhrase.ForeColor = Color.White;
            }
            else
            {
                buttonSPhrase.BackColor = Color.AliceBlue;
                buttonSPhrase.ForeColor = SystemColors.ControlText;
            }
        }

        private void ApplySpeakButtonColor ()
        {
            // DarkBlue when Words\ audio exists; stay enabled (click no-ops if missing).
            button15.Enabled = true;
            button15.UseVisualStyleBackColor = false;
            if (WordAudioExists)
            {
                button15.BackColor = Color.DarkBlue;
                button15.ForeColor = Color.White;
            }
            else
            {
                button15.BackColor = Color.AliceBlue;
                button15.ForeColor = SystemColors.ControlText;
            }
        }

        private void UpdateIpaCompanionButton ()
        {
            ApplyOptionalFieldCompanionButton(buttonIPA, _defaultIpaButtonSize, _defaultIpaButtonFont,
                LabelIpa, LabelAddIpa, CurrentRowHasIpa());
        }

        private void RefreshOptionalFieldCompanionButtons ()
        {
            if (!DataBaseExists) return;
            UpdatePhraseCompanionButtons();
            UpdateIpaCompanionButton();
        }

        /* ---------------------------------- Phrase / IPA visibility --------------------------------- */

        private void ApplySwedishPhraseVisibility (bool showAll)
        {
            if (showAllTSMI.Checked) showAll = true;
            bool debug = DebugModeTSMI.Checked;
            bool menuWants = swedishPhrasesTSMI.Checked || showAll || debug;
            bool hasPhrase = CurrentRowHasSwedishPhrase();

            if (_showingDefinition)
            {
                boxSwedishPhrase.Text = CurrentField("Definition");
                boxSwedishPhrase.Visible = boxSwedishPhrase.Text != "";
                return;
            }
            if (_showingAntonym)
            {
                boxSwedishPhrase.Text = CurrentField("Antonym");
                boxSwedishPhrase.Visible = boxSwedishPhrase.Text != "";
                return;
            }

            // Keep a typed phrase until Previous/Next (which clears the add flag) or Save.
            if (_addingSwedishPhrase && !hasPhrase)
            {
                boxSwedishPhrase.Visible = true;
                return;
            }
            boxSwedishPhrase.Text = CurrentField("SPhrase");
            // Display Swedish Phrases: show only when checked AND data exists (or Show All / Debug).
            boxSwedishPhrase.Visible = menuWants && hasPhrase;
        }

        private void ApplyEnglishPhraseVisibility (bool showAll)
        {
            if (showAllTSMI.Checked) showAll = true;
            bool debug = DebugModeTSMI.Checked;
            bool menuWants = englishPhrasesTSMI.Checked || showAll || debug;
            bool hasPhrase = CurrentRowHasEnglishPhrase();
            if (_addingEnglishPhrase && !hasPhrase)
            {
                boxEnglishPhrase.Visible = true;
                return;
            }
            boxEnglishPhrase.Text = CurrentField("EPhrase");
            boxEnglishPhrase.Visible = menuWants && hasPhrase;
        }

        private void ApplyIpaVisibility (bool showAll)
        {
            if (showAllTSMI.Checked) showAll = true;
            bool debug = DebugModeTSMI.Checked;
            bool hasIpa = CurrentRowHasIpa();
            textBoxIPA.Text = CurrentField("IPA");

            if (_addingIpa && !hasIpa)
            {
                textBoxIPA.Visible = true;
                return;
            }

            // IPA shows with Swedish Text (or Show All / Debug / click reveal) only when data exists.
            bool wantShow = swedishTextTSMI.Checked || showAll || debug || _ipaRevealedByClick;
            textBoxIPA.Visible = hasIpa && wantShow;
        }

        /* ---------------------------------- Media --------------------------------- */

        private string CheckJPG ()
        {
            string pictoshow = UserMediaPaths.ResolveDisplayPhotoPath(
                rootdir, CurrentField("French"));
            JPGExists = File.Exists(pictoshow);
            ApplyShowPictureButton();
            return pictoshow;
        }

        /// <summary>
        /// Light green and enabled whenever a photo file exists, for every user, Known or not.
        /// </summary>
        private void ApplyShowPictureButton ()
        {
            buttonPhoto.Enabled = JPGExists;
            buttonPhoto.UseVisualStyleBackColor = false;
            buttonPhoto.ForeColor = SystemColors.ControlText;
            buttonPhoto.BackColor = JPGExists ? PictureAvailableColor : Color.AliceBlue;
        }

        private void CheckSoundFiles ()
        {
            string word = CurrentSwedishWord();
            WordAudioExists = UserMediaPaths.WordAudioExists(rootdir, word);
            PhraseAudioExists = UserMediaPaths.PhraseAudioExists(rootdir, word);
            ApplySpeakButtonColor();
            // Phrase button color applied after companion caption update (refreshButtons).
            if (_optionalFieldButtonDefaultsCaptured)
                ApplyPhraseAudioButtonColor();
        }

        private void ShowPicture ()
        {
            string pictoshow = CheckJPG();
            if (pictureBox1.Image != null)
            {
                pictureBox1.Image.Dispose();
                pictureBox1.Image = null;
            }
            pictureBox1.Visible = false;
            if (!JPGExists) return;
            try
            {
                pictureBox1.Image = Image.FromFile(pictoshow);
                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                pictureBox1.Visible = true;
            }
            catch
            {
                JPGExists = false;
                ApplyShowPictureButton();
            }
        }

        private bool _updatingPicture;

        private void UpdatePictureForCurrentRow ()
        {
            if (_updatingPicture) return;
            _updatingPicture = true;
            try
            {
                CheckJPG();
                bool show = showAllTSMI.Checked || DebugModeTSMI.Checked
                    || plusPictureTSMI.Checked || pictureOnlyTSMI.Checked;
                if (show && JPGExists) ShowPicture();
                else HidePicture();
            }
            finally
            {
                _updatingPicture = false;
            }
        }

        private void swedishBindingSource_CurrentChanged (object sender, EventArgs e)
        {
            if (!DataBaseExists) return;
            UpdatePictureForCurrentRow();
        }

        private void HidePicture ()
        {
            if (pictureBox1.Image != null)
            {
                pictureBox1.Image.Dispose();
                pictureBox1.Image = null;
            }
            pictureBox1.Visible = false;
        }

        private void PlayAudioPath (string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;
            try
            {
                wplayer.URL = path;
                wplayer.controls.play();
            }
            catch
            {
                MessageBox.Show("Could not play: " + path);
            }
        }

        private void PlayWordAudio ()
        {
            PlayAudioPath(UserMediaPaths.ResolveWordAudioPath(rootdir, CurrentSwedishWord()));
        }

        private void PlayPhraseAudio ()
        {
            PlayAudioPath(UserMediaPaths.ResolvePhraseAudioPath(rootdir, CurrentSwedishWord()));
        }

        // Arrive / speech-menu auto-play: word if speech menus + Words audio; else Phrases if no word audio.
        private void AutoPlayArrivalAudio (bool force)
        {
            if (!DataBaseExists) return;
            int pos = swedishBindingSource.Position;
            if (!force && pos == _lastAutoPlayedPosition) return;
            _lastAutoPlayedPosition = pos;

            if ((swedishSpeechTSMI.Checked || speechOnlyTSMI.Checked) && WordAudioExists)
                PlayWordAudio();
            else if (!WordAudioExists && PhraseAudioExists)
                PlayPhraseAudio();
        }

        private bool RowHasPhoto (int pos)
        {
            return UserMediaPaths.PhotoExists(rootdir, BindingFieldAt(pos, "French"));
        }

        private bool RowHasWordAudio (int pos)
        {
            string word = BindingFieldAt(pos, "Swedish");
            if (word == "") return false;
            return UserMediaPaths.WordAudioExists(rootdir, word);
        }

        private bool RowIsEligible (int pos)
        {
            if (pictureOnlyTSMI.Checked && !RowHasPhoto(pos)) return false;
            if (speechOnlyTSMI.Checked && !RowHasWordAudio(pos)) return false;
            return true;
        }

        private void SkipToEligible (int direction)
        {
            if (!pictureOnlyTSMI.Checked && !speechOnlyTSMI.Checked) return;
            int last = BindingLastIndex();
            if (last < 0) return;
            int pos = swedishBindingSource.Position;
            while (pos >= 0 && pos <= last && !RowIsEligible(pos))
                pos += direction;
            if (pos < 0) pos = 0;
            if (pos > last) pos = last;
            swedishBindingSource.Position = pos;
        }

        /* ---------------------------------- Refresh --------------------------------- */

        private void refreshBoxes (bool showAll)
        {
            if (showAllTSMI.Checked) showAll = true;
            bool debug = DebugModeTSMI.Checked;
            boxSwedishWord.Visible = swedishTextTSMI.Checked || showAll || debug;
            boxEnglishWord.Visible = englishTextTSMI.Checked || showAll || debug;

            ApplyEnglishPhraseVisibility(showAll);
            ApplyIpaVisibility(showAll);
            ApplySwedishPhraseVisibility(showAll);
            ApplyFrenchVisibility(showAll);

            bool showFunctions = functionsTSMI.Checked || showAll;
            ApplyFunctionNameBoxes(showFunctions);

            // Debug-only codes panel (WFunc / Tense / AuxFunc / ExFunc display).
            groupBox2.Visible = debug;

            ApplyFrequencyVisibility(showAll);

            // Shared entryBox (LesMots-style): search query + memo.
            // Show the saved Memo for Show Memos / Show All / Debug, and only when not in search mode
            // so an active search string is not overwritten. Unsaved box text is not written here.
            if (!IsInSearchMode())
            {
                if (showMemosTSMI.Checked || showAll || debug)
                {
                    entryBox.Visible = true;
                    entryBox.Text = CurrentField("Memo");
                }
                else
                    entryBox.Text = "";
            }

            CheckSoundFiles();
            UpdatePictureForCurrentRow();

            // Play-on-arrive only (gated by BindingSource position); colors already updated above.
            AutoPlayArrivalAudio(false);
        }

        private void refreshButtons ()
        {
            int pos = swedishBindingSource.Position;
            int last = BindingLastIndex();
            if (DataBaseExists && last >= 0)
            {
                buttonNext.Enabled = pos < last || IsRandomReviewActive();
                buttonPrevious.Enabled = pos > 0 && !IsRandomReviewActive();
                bindingNavigatorMovePreviousItem.Enabled = pos > 0 && !IsRandomReviewActive();
                bindingNavigatorMoveNextItem.Enabled = pos < last || IsRandomReviewActive();
                // Stay enabled when the function is empty so the context menu can open the box.
                buttonFunction.Enabled = true;
                buttonWFunc.Text = FuncCodeDisplay("WFunc");
                string tenseCode = FuncCodeDisplay("Tense");
                buttonTense.Text = tenseCode;
                // Debug panel: code on the button; English gloss via tooltip (Tense only).
                toolTipCodes.SetToolTip(buttonTense, SvenskaConstants.DescribeTense(tenseCode));
                buttonAuxFunc.Text = FuncCodeDisplay("AuxFunc");
                buttonExFunc.Text = FuncCodeDisplay("ExFunc");
                ApplyKnownButtonColor();

                RefreshOptionalFieldCompanionButtons();

                bool hasDef = CurrentRowHasDefinition();
                bool hasAnt = CurrentRowHasAntonym();
                buttonDefinition.Visible = hasDef;
                buttonDefinition.Enabled = hasDef;
                if (!_showingDefinition)
                {
                    buttonDefinition.BackColor = Color.AliceBlue;
                    buttonDefinition.UseVisualStyleBackColor = false;
                }

                buttonAntonym.Visible = hasAnt;
                buttonAntonym.Enabled = hasAnt;
                if (!_showingAntonym)
                {
                    buttonAntonym.BackColor = Color.AliceBlue;
                    buttonAntonym.UseVisualStyleBackColor = false;
                }
                LayoutAntonymButtonPosition();

                CheckJPG();
                CheckSoundFiles();
            }
            else
            {
                buttonNext.Enabled = false;
                buttonPrevious.Enabled = false;
                bindingNavigatorMovePreviousItem.Enabled = false;
                bindingNavigatorMoveNextItem.Enabled = false;
                buttonPhoto.Enabled = false;
                buttonPhoto.UseVisualStyleBackColor = false;
                buttonPhoto.BackColor = Color.AliceBlue;
                buttonPhoto.ForeColor = SystemColors.ControlText;
                button15.Enabled = false;
                button15.BackColor = Color.AliceBlue;
                button15.ForeColor = SystemColors.ControlText;
                button15.UseVisualStyleBackColor = false;
                buttonDefinition.Visible = false;
                buttonAntonym.Visible = false;
                buttonFunction.Enabled = false;
                buttonSPhrase.Enabled = true;
                buttonEPhrase.Enabled = true;
                buttonIPA.Enabled = true;
                buttonWFunc.Text = "";
                buttonTense.Text = "";
                toolTipCodes.SetToolTip(buttonTense, "");
                buttonAuxFunc.Text = "";
                buttonExFunc.Text = "";
                ApplyKnownButtonColor();
            }
        }

        private bool HasFuncCode (string columnName)
        {
            string value = CurrentField(columnName);
            return value != "" && value != "0";
        }

        private string FuncCodeDisplay (string columnName)
        {
            string value = CurrentField(columnName);
            if (value == "" || value == "0") return "";
            return value;
        }

        /// <summary>
        /// boxWFuncTense / boxAuxFuncExFunc show decoded names, not raw codes.
        /// An empty line stays hidden until Show Updatable Boxes or the Function button.
        /// </summary>
        private void ApplyFunctionNameBoxes (bool show)
        {
            ApplyFunctionNameBoxes(show, false);
        }

        /// <param name="showEmpty">Show Updatable Boxes: keep both lines visible so an empty function can be set.</param>
        private void ApplyFunctionNameBoxes (bool show, bool showEmpty)
        {
            boxWFuncTense.Text = SvenskaConstants.JoinDisplayNames(
                SvenskaConstants.DescribeWFunc(CurrentField("WFunc")),
                SvenskaConstants.DescribeTense(CurrentField("Tense")));
            boxWFuncTense.Visible = show && (showEmpty || boxWFuncTense.Text != "");

            string auxEx = SvenskaConstants.JoinDisplayNames(
                SvenskaConstants.DescribeAuxFunc(CurrentField("AuxFunc")),
                SvenskaConstants.DescribeExFunc(CurrentField("ExFunc")));
            boxAuxFuncExFunc.Text = auxEx;
            boxAuxFuncExFunc.Visible = show && (showEmpty || auxEx != "");
        }

        private void ApplyFrenchVisibility (bool showAll)
        {
            if (showAllTSMI.Checked) showAll = true;
            bool frenchUi = frenchTSMI.Checked || showAll || DebugModeTSMI.Checked;
            buttonFrench.Visible = frenchUi;
            boxFrench.Text = CurrentField("French");
            boxFrench.Visible = frenchUi || _frenchRevealedByClick;
        }

        private void ApplyFrequencyVisibility (bool showAll)
        {
            if (showAllTSMI.Checked) showAll = true;
            bool show = showFrequencyTSMI.Checked || showAll || DebugModeTSMI.Checked;
            groupFrequency.Visible = show;
            boxFrequency.Visible = show;
            labelFrequency.Visible = show;
            groupLevel.Visible = show;
            boxLevel.Text = CurrentField("sLevel");
        }

        private void AfterBindingNavigatorMove (int skipDirection)
        {
            ClearTransientRevealState();
            if (pictureOnlyTSMI.Checked || speechOnlyTSMI.Checked)
                SkipToEligible(skipDirection);
            refreshBoxes(false);
            refreshButtons();
        }

        private void MoveBinding (int delta)
        {
            int last = BindingLastIndex();
            if (last < 0) return;
            int step = delta >= 0 ? 1 : -1;
            bool skipKnown = step > 0 ? skipKnownTSMI.Checked : skipKnownOnPreviousTSMI.Checked;
            int pos = swedishBindingSource.Position;
            int guard = swedishBindingSource.Count + 1;
            do
            {
                pos += step;
                if (pos < 0 || pos > last)
                {
                    pos = step > 0 ? last : 0;
                    break;
                }
                guard--;
            }
            while (skipKnown && pos != (step > 0 ? last : 0) && RowIsKnownAt(pos) && guard > 0);
            swedishBindingSource.Position = pos;
            AfterBindingNavigatorMove(step);
        }

        private bool RowIsKnownAt (int pos)
        {
            string mark = BindingFieldAt(pos, _reviewUserColumn);
            return mark == "1" || mark == "3";
        }

        private void PageLeft ()
        {
            if (IsRandomReviewActive()) return;
            int page = (int)numberUpDown.Value;
            int pos = swedishBindingSource.Position;
            if (pos < page) swedishBindingSource.Position = 0;
            else swedishBindingSource.Position = pos - page;
            AfterBindingNavigatorMove(-1);
        }

        private void PageRight ()
        {
            int page = (int)numberUpDown.Value;
            int pos = swedishBindingSource.Position;
            int count = swedishBindingSource.Count;
            if (count <= 0) return;
            if (pos > count - page) swedishBindingSource.Position = count - 1;
            else swedishBindingSource.Position = pos + page;
            AfterBindingNavigatorMove(1);
        }

        private void bindingNavigatorMoveFirstItem_Click (object sender, EventArgs e)
        {
            AfterBindingNavigatorMove(1);
        }

        private void bindingNavigatorMovePreviousItem_Click (object sender, EventArgs e)
        {
            PageLeft();
        }

        private void bindingNavigatorMoveNextItem_Click (object sender, EventArgs e)
        {
            PageRight();
        }

        private void bindingNavigatorMoveLastItem_Click (object sender, EventArgs e)
        {
            AfterBindingNavigatorMove(-1);
        }

        private void AreWeEOF ()
        {
            if (IsRandomReviewActive()) return;
            int pos = swedishBindingSource.Position;
            int last = BindingLastIndex();
            if (pos >= last)
            {
                switch (MessageBox.Show(this, EOFMessage, "Svenska", MessageBoxButtons.YesNo))
                {
                    case DialogResult.No:
                        break;
                    default:
                        bindingNavigatorMoveFirstItem.PerformClick();
                        break;
                }
            }
        }

        /* ---------------------------------- Navigation --------------------------------- */

        private void buttonPrevious_Click (object sender, EventArgs e)
        {
            if (TryHandleSearchNavigationPrevious())
                return;
            if (IsRandomReviewActive())
                return;
            if (!DataBaseExists)
            {
                MessageBox.Show(NoData);
                return;
            }
            MoveBinding(-1);
        }

        private void buttonNext_Click (object sender, EventArgs e)
        {
            if (TryHandleSearchNavigationNext())
                return;
            if (!DataBaseExists)
            {
                MessageBox.Show(NoData);
                return;
            }
            if (TryHandleRandomReviewNext())
                return;
            int last = BindingLastIndex();
            if (swedishBindingSource.Position >= last)
            {
                AreWeEOF();
                return;
            }
            MoveBinding(1);
            AreWeEOF();
        }

        private void buttonShowAll_Click (object sender, EventArgs e)
        {
            ToggleShowAll();
        }

        private void showAllTSMI_Click (object sender, EventArgs e)
        {
            ToggleShowAll();
        }

        /// <summary>
        /// Show All stays checked for this session and is part of the user display profile.
        /// </summary>
        private void ToggleShowAll ()
        {
            showAllTSMI.Checked = !showAllTSMI.Checked;
            refreshBoxes(showAllTSMI.Checked);
            refreshButtons();
        }

        /* ---------------------------------- Reveal buttons --------------------------------- */

        private void buttonSwedish_Click (object sender, EventArgs e)
        {
            boxSwedishWord.Visible = true;
            if (CurrentRowHasIpa())
            {
                _ipaRevealedByClick = true;
                textBoxIPA.Text = CurrentField("IPA");
                textBoxIPA.Visible = true;
            }
            if (WordAudioExists) PlayWordAudio();
        }

        private void buttonEnglish_Click (object sender, EventArgs e)
        {
            boxEnglishWord.Visible = true;
        }

        private void buttonFunction_Click (object sender, EventArgs e)
        {
            // Names only. Codes are set from the box context menu (for example Aux function → Animal).
            ApplyFunctionNameBoxes(true, true);
        }

        /// <summary>LesMots contextShowBoxes: reveal IPA, function, and phrase boxes even when empty.</summary>
        private void showUpdatableBoxesTSMI_Click (object sender, EventArgs e)
        {
            if (!DataBaseExists || GetCurrentSwedishDataRow() == null) return;

            textBoxIPA.Text = CurrentField("IPA");
            textBoxIPA.Visible = true;
            if (CurrentRowHasIpa())
            {
                _addingIpa = false;
                _ipaRevealedByClick = true;
            }
            else
                _addingIpa = true;

            ApplyFunctionNameBoxes(true, true);

            ClearDefinitionAntonymDisplay();
            boxSwedishPhrase.Text = CurrentField("SPhrase");
            boxSwedishPhrase.Visible = true;
            _addingSwedishPhrase = !CurrentRowHasSwedishPhrase();

            boxEnglishPhrase.Text = CurrentField("EPhrase");
            boxEnglishPhrase.Visible = true;
            _addingEnglishPhrase = !CurrentRowHasEnglishPhrase();
        }

        private void buttonFrench_Click (object sender, EventArgs e)
        {
            _frenchRevealedByClick = true;
            boxFrench.Text = CurrentField("French");
            boxFrench.Visible = true;
        }

        private void buttonSPhrase_Click (object sender, EventArgs e)
        {
            bool keepDraft = _addingSwedishPhrase && !CurrentRowHasSwedishPhrase();
            ClearDefinitionAntonymDisplay();
            string phrase = CurrentField("SPhrase");
            if (!keepDraft)
                boxSwedishPhrase.Text = phrase;

            // Play Phrases audio even when there is no SPhrase text (box stays hidden).
            if (PhraseAudioExists)
                PlayPhraseAudio();

            if (keepDraft)
            {
                _addingSwedishPhrase = true;
                boxSwedishPhrase.Visible = true;
                boxSwedishPhrase.Focus();
            }
            else if (phrase != "")
            {
                _addingSwedishPhrase = false;
                boxSwedishPhrase.Visible = true;
            }
            else if (!PhraseAudioExists)
            {
                // Add Swedish Phrase when no text and no phrase audio.
                _addingSwedishPhrase = true;
                boxSwedishPhrase.Visible = true;
                boxSwedishPhrase.Focus();
            }
            else
            {
                // Audio-only: playback above; keep phrase box hidden.
                _addingSwedishPhrase = false;
                boxSwedishPhrase.Visible = false;
            }
        }

        private void buttonEPhrase_Click (object sender, EventArgs e)
        {
            bool keepEnglishDraft = _addingEnglishPhrase && !CurrentRowHasEnglishPhrase();
            ClearDefinitionAntonymDisplay();
            // Restore SPhrase visibility from Display menu after clearing Def overlay.
            // An unsaved Swedish phrase stays in the box until Previous/Next or Save.
            ApplySwedishPhraseVisibility(false);

            string phrase = CurrentField("EPhrase");
            if (!keepEnglishDraft)
                boxEnglishPhrase.Text = phrase;
            boxEnglishPhrase.Visible = true;
            if (phrase == "")
            {
                _addingEnglishPhrase = true;
                boxEnglishPhrase.Focus();
            }
            else
                _addingEnglishPhrase = false;
        }

        private void buttonDefinition_Click (object sender, EventArgs e)
        {
            // LesMots: Definition uses the French/Swedish phrase box.
            _showingAntonym = false;
            _addingSwedishPhrase = false;
            buttonAntonym.BackColor = Color.AliceBlue;
            buttonAntonym.UseVisualStyleBackColor = false;
            boxSwedishPhrase.Text = CurrentField("Definition");
            if (boxSwedishPhrase.Text != "")
            {
                _showingDefinition = true;
                buttonDefinition.UseVisualStyleBackColor = false;
                buttonDefinition.BackColor = Color.Orange;
                boxSwedishPhrase.Visible = true;
                boxEnglishPhrase.Visible = false;
            }
        }

        private void buttonAntonym_Click (object sender, EventArgs e)
        {
            // LesMots: Antonym also uses the phrase box.
            _showingDefinition = false;
            _addingSwedishPhrase = false;
            buttonDefinition.BackColor = Color.AliceBlue;
            buttonDefinition.UseVisualStyleBackColor = false;
            boxSwedishPhrase.Text = CurrentField("Antonym");
            if (boxSwedishPhrase.Text != "")
            {
                _showingAntonym = true;
                buttonAntonym.UseVisualStyleBackColor = false;
                buttonAntonym.BackColor = Color.Orange;
                boxSwedishPhrase.Visible = true;
            }
        }

        private void buttonSWE_Click (object sender, EventArgs e)
        {
            boxSwedishWord.Visible = true;
            RestoreSwedishPhraseBox(true);
            if (CurrentRowHasIpa())
            {
                _ipaRevealedByClick = true;
                textBoxIPA.Text = CurrentField("IPA");
                textBoxIPA.Visible = true;
            }
            else
                textBoxIPA.Visible = false;
        }

        private void buttonENG_Click (object sender, EventArgs e)
        {
            boxEnglishWord.Visible = true;
            string phrase = CurrentField("EPhrase");
            boxEnglishPhrase.Text = phrase;
            boxEnglishPhrase.Visible = true;
            if (phrase == "")
            {
                _addingEnglishPhrase = true;
                boxEnglishPhrase.Focus();
            }
        }

        private void buttonPhoto_Click (object sender, EventArgs e)
        {
            ShowPicture();
        }

        private void buttonSpeak_Click (object sender, EventArgs e)
        {
            // Speak button plays Words\ audio only (no phrase fallback).
            if (WordAudioExists) PlayWordAudio();
        }

        private void buttonIPA_Click (object sender, EventArgs e)
        {
            textBoxIPA.Text = CurrentField("IPA");
            textBoxIPA.Visible = true;
            if (!CurrentRowHasIpa())
            {
                _addingIpa = true;
                textBoxIPA.Focus();
            }
            else
            {
                _addingIpa = false;
                _ipaRevealedByClick = true;
            }
        }

        /* ---------------------------------- Display menu --------------------------------- */

        private void swedishTextTSMI_Click (object sender, EventArgs e)
        {
            boxSwedishWord.Visible = swedishTextTSMI.Checked || showAllTSMI.Checked || DebugModeTSMI.Checked;
            ApplyIpaVisibility(false);
        }

        private void swedishSpeechTSMI_Click (object sender, EventArgs e)
        {
            if (swedishSpeechTSMI.Checked)
                AutoPlayArrivalAudio(true);
        }

        private void speechOnlyTSMI_Click (object sender, EventArgs e)
        {
            if (speechOnlyTSMI.Checked)
            {
                pictureOnlyTSMI.Checked = false;
                SkipToEligible(1);
                // Allow arrive auto-play for current (or newly skipped) row with Speech Only on.
                _lastAutoPlayedPosition = -1;
            }
            refreshBoxes(false);
            refreshButtons();
        }

        private void swedishPhrasesTSMI_Click (object sender, EventArgs e)
        {
            // Display Swedish Phrases = phrase text visibility (not speech).
            if (!swedishPhrasesTSMI.Checked)
                _addingSwedishPhrase = false;
            if (!_showingDefinition && !_showingAntonym)
                ApplySwedishPhraseVisibility(false);
        }

        private void englishTextTSMI_Click (object sender, EventArgs e)
        {
            boxEnglishWord.Visible = englishTextTSMI.Checked || showAllTSMI.Checked || DebugModeTSMI.Checked;
            if (englishTextTSMI.Checked)
            {
                plusPictureTSMI.Checked = true;
                pictureOnlyTSMI.Checked = false;
                if (JPGExists) ShowPicture();
            }
        }

        private void englishPhrasesTSMI_Click (object sender, EventArgs e)
        {
            if (!englishPhrasesTSMI.Checked)
                _addingEnglishPhrase = false;
            ApplyEnglishPhraseVisibility(false);
        }

        private void functionsTSMI_Click (object sender, EventArgs e)
        {
            ApplyFunctionNameBoxes(functionsTSMI.Checked || showAllTSMI.Checked);
        }

        private void showMemosTSMI_Click (object sender, EventArgs e)
        {
            if (IsInSearchMode()) return;
            if (showMemosTSMI.Checked || DebugModeTSMI.Checked || showAllTSMI.Checked)
            {
                entryBox.Visible = true;
                entryBox.Text = CurrentField("Memo");
            }
            else
                entryBox.Text = "";
        }

        private void plusPictureTSMI_Click (object sender, EventArgs e)
        {
            if (plusPictureTSMI.Checked)
            {
                speechOnlyTSMI.Checked = false;
                pictureOnlyTSMI.Checked = false;
            }
            UpdatePictureForCurrentRow();
        }

        private void pictureOnlyTSMI_Click (object sender, EventArgs e)
        {
            if (pictureOnlyTSMI.Checked)
            {
                speechOnlyTSMI.Checked = false;
                plusPictureTSMI.Checked = false;
                SkipToEligible(1);
                if (JPGExists) ShowPicture();
            }
            else if (!plusPictureTSMI.Checked)
                HidePicture();
            refreshBoxes(false);
            refreshButtons();
        }

        private void showFrequencyTSMI_Click (object sender, EventArgs e)
        {
            ApplyFrequencyVisibility(false);
        }

        private void frenchTSMI_Click (object sender, EventArgs e)
        {
            ApplyFrenchVisibility(false);
            refreshButtons();
        }

        private void ApplyDebugSessionVisibility ()
        {
            bool debug = DebugModeTSMI.Checked;
            backupSQLDAtabaseTSMI.Visible = debug;
            refreshSQLDataTSMI.Visible = debug;
            showFrequencyTSMI.Visible = debug;
            SessionPersistSearchChoicesTSMI.Visible = debug;
            photoSourcesTSMI.Visible = debug;
            ApplyAcceptToForVerbsVisibility();
        }

        /// <summary>
        /// Accept "to " for verbs is an English-search switch. The check stays put while hidden.
        /// </summary>
        private void ApplyAcceptToForVerbsVisibility ()
        {
            bool english = englishSearchTSMI.Checked || radioButtonE.Checked;
            accepttoForVerbsTSMI.Visible = english;
            accepttoForVerbsTSMI.Enabled = english;
        }

        private void WireHelpMenus ()
        {
            readMeTSMI.Click += delegate { ShowProjectTextFile("Readme.txt", readMeTSMI.Text); };
            knownBugsTSMI.Click += delegate { ShowProjectTextFile("Known Bugs.txt", knownBugsTSMI.Text); };
            umlautTSMI.Click += delegate { ShowProjectTextFile("Umlaut.txt", umlautTSMI.Text); };
        }

        private static string ResolveProjectTextFile (string fileName)
        {
            string[] candidates = new string[] {
                Path.Combine(Application.StartupPath, fileName),
                Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..", fileName)),
                Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\..", fileName))
            };
            foreach (string path in candidates)
            {
                if (File.Exists(path)) return path;
            }
            return null;
        }

        private void ShowProjectTextFile (string fileName, string title)
        {
            string path = ResolveProjectTextFile(fileName);
            if (path == null)
            {
                MessageBox.Show(this, fileName + " was not found.", title,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string text;
            try { text = File.ReadAllText(path); }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not open " + fileName + ":\n" + ex.Message, title,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (Form dlg = new Form())
            {
                dlg.Text = title;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MinimizeBox = false;
                dlg.ShowInTaskbar = false;
                dlg.ClientSize = new Size(720, 480);
                TextBox box = new TextBox();
                box.Multiline = true;
                box.ReadOnly = true;
                box.ScrollBars = ScrollBars.Both;
                box.WordWrap = true;
                box.Dock = DockStyle.Fill;
                box.Font = new Font("Segoe UI", 10f);
                box.Text = text ?? "";
                dlg.Controls.Add(box);
                dlg.ShowDialog(this);
            }
        }

        private void ApplySqlMaintenanceGates ()
        {
            deleteSQLDatabaseTSMI.Enabled = _sqlPrepareCompleted;
            uploadDataToSQLTSMI.Enabled = _sqlPrepareCompleted && _sqlDeleteCompleted;
        }

        private void DebugModeTSMI_Click (object sender, EventArgs e)
        {
            ApplyDebugSessionVisibility();
            refreshBoxes(false);
            refreshButtons();
        }

        private void fileTSMI_DropDownOpening (object sender, EventArgs e)
        {
            ApplyDebugSessionVisibility();
            ApplySqlMaintenanceGates();
        }

        private void SettingsTSMI_DropDownOpening (object sender, EventArgs e)
        {
            ApplyDebugSessionVisibility();
        }

        private void displayTSMI_DropDownOpening (object sender, EventArgs e)
        {
            ApplyDebugSessionVisibility();
            CheckJPG();
            CheckSoundFiles();
        }

        private void addVocabularyTSMI_Click (object sender, EventArgs e)
        {
            int savedPos = swedishBindingSource.Position;
            DataForm addDataForm = new DataForm(this.svenskaDataSet, -1);
            addDataForm.ShowDialog();
            // Do not Fill here — it reloads from SQL and drops memos/edits not yet written to the database.
            if (savedPos >= 0 && savedPos < svenskaDataSet.Swedish.Count)
                swedishBindingSource.Position = savedPos;
            if (addDataForm.EntryCommitted)
                DataBaseExists = svenskaDataSet.Swedish.Count > 0;
            refreshBoxes(false);
            refreshButtons();
        }

        private void photoSourcesTSMI_Click (object sender, EventArgs e)
        {
            using (FormSources sources = new FormSources())
            {
                if (sources.ShowDialog(this) != DialogResult.OK)
                    return;
            }
            if (pictureBox1.Visible)
                ShowPicture();
            else
                CheckJPG();
        }

    }
}
