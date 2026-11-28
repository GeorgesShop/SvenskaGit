using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Svenska
{
    public partial class SvenskaForm1
    {
        private bool _reviewLevelRangeEnabled;
        private bool _reviewRangeByIndex;
        private int _reviewLevelMin;
        private int _reviewLevelMax;
        private int _reviewRangeFirstIndex;
        private int _reviewRangeLastIndex;
        private string _reviewUserColumn = "User1";
        private int _currentUserNum = 1;
        private readonly Random _reviewRandom = new Random();

        private const string ReviewLevelRangeMenuIdle = "Review Level Range...";
        private const string ReviewLevelRangeMenuLevelFormat = "Review Level Range: {0}-{1}";
        private const string ReviewLevelRangeMenuIndexFormat = "Review Range: {0}-{1}";
        private const string ReviewLevelRangeDialogTitle = "Review Level Range";
        private const string ReviewLevelRangeLevelPrompt = "Enter review level range (1-9), e.g. 2-3:";
        private const string ReviewLevelRangeIndexPromptFormat = "Or enter index range (1-{0}), e.g. 100-500:";
        private const string ReviewLevelRangeClearHint = "Leave both blank to clear.";
        private const string ReviewLevelRangeNoItemsFormat = "No database items found for review levels {0}-{1}.";
        private const string ReviewRangeInvalidIndexFormat = "Invalid index input. Use one index (e.g. 100) or a range (e.g. 100-500) within 1-{0}.";
        private const string ReviewRangeInvalidLevelFormat = "Invalid level input. Use one level (e.g. 3) or a range (e.g. 2-3) within {0}-{1}.";
        private const string RandomReviewOrderTitle = "Random review order";
        private const string RandomReviewSetLevelRangeFirst = "Set a Review Level Range first, then turn on random review order.";
        private const string RandomReviewEmptyPoolMessage = "No items available for random review in the current range.";

        private void WireReviewMenus ()
        {
            allWordsTSMI.Checked = true;
            allWordsTSMI.Click += allWordsTSMI_Click;
            reviewLevelRangeTSMI.Click += reviewLevelRangeTSMI_Click;
            userStudyItemsTSMI.Click += userStudyItemsTSMI_Click;
            randomReviewOrderTSMI.Click += randomReviewOrderTSMI_Click;
            WireNextOptionMenus();
            UpdateReviewRangeMenuText();
            UpdateRandomReviewOrderAvailability();
        }

        private void WireNextOptionMenus ()
        {
            skipKnownTSMI.Click += skipKnownTSMI_Click;
            skipKnownOnPreviousTSMI.Click += skipKnownOnPreviousTSMI_Click;
            currentPositionTSMI.Click += currentPositionTSMI_Click;
            nextOnKnownTSMI.Click += nextOnKnownTSMI_Click;
            showKnownPercentTSMI.Click += showKnownPercentTSMI_Click;
            showStatisticsTSMI.Click += showStatisticsTSMI_Click;
            autoReviewResetTSMI.Click += autoReviewResetTSMI_Click;
        }

        private void ToggleNextOption (ToolStripMenuItem item)
        {
            item.Checked = !item.Checked;
        }

        private void skipKnownTSMI_Click (object sender, EventArgs e)
        {
            ToggleNextOption(skipKnownTSMI);
            if (userStudyItemsTSMI.Checked && DataBaseExists)
                ApplyReviewBindingFilter(BuildUserStudyFilter(), true);
        }

        private void skipKnownOnPreviousTSMI_Click (object sender, EventArgs e)
        {
            ToggleNextOption(skipKnownOnPreviousTSMI);
        }

        private void currentPositionTSMI_Click (object sender, EventArgs e)
        {
            ToggleNextOption(currentPositionTSMI);
        }

        private void nextOnKnownTSMI_Click (object sender, EventArgs e)
        {
            ToggleNextOption(nextOnKnownTSMI);
        }

        private void showKnownPercentTSMI_Click (object sender, EventArgs e)
        {
            ToggleNextOption(showKnownPercentTSMI);
            ApplyKnownButtonColor();
        }

        private void showStatisticsTSMI_Click (object sender, EventArgs e)
        {
            ToggleNextOption(showStatisticsTSMI);
        }

        private void autoReviewResetTSMI_Click (object sender, EventArgs e)
        {
            ToggleNextOption(autoReviewResetTSMI);
        }

        private int CurrentUserMark ()
        {
            int mark;
            if (!int.TryParse(CurrentField(_reviewUserColumn), out mark)) return 0;
            return mark;
        }

        private void ApplyKnownButtonColor ()
        {
            int mark = DataBaseExists ? CurrentUserMark() : 0;
            bool known = mark == 1 || mark == 3;
            buttonKnown.UseVisualStyleBackColor = false;
            buttonKnown.BackColor = known ? Color.LawnGreen : Color.AliceBlue;
            buttonKnown.Text = "Known";
            if (!showKnownPercentTSMI.Checked)
            {
                toolTipCodes.SetToolTip(buttonKnown, "");
                return;
            }
            int knownCount = 0;
            int total = 0;
            string col = _reviewUserColumn;
            if (svenskaDataSet.Swedish.Columns.Contains(col))
            {
                foreach (DataRow row in svenskaDataSet.Swedish.Rows)
                {
                    if (row.RowState == DataRowState.Deleted) continue;
                    total++;
                    string value = FieldText(row[col]);
                    if (value == "1" || value == "3") knownCount++;
                }
            }
            int percent = total == 0 ? 0 : (knownCount * 100) / total;
            toolTipCodes.SetToolTip(buttonKnown, knownCount.ToString() + " known (" + percent.ToString() + "%)");
        }

        private void buttonKnown_Click (object sender, EventArgs e)
        {
            if (!DataBaseExists || GetCurrentSwedishDataRow() == null) return;
            int mark = CurrentUserMark();
            int next;
            switch (mark)
            {
                case 1: next = 0; break;
                case 2: next = 3; break;
                case 3: next = 2; break;
                default: next = 1; break;
            }
            DataRow row = GetCurrentSwedishDataRow();
            if (row == null) return;
            row[_reviewUserColumn] = (byte)next;
            if (!TryPersistSwedishChanges()) return;
            ApplyKnownButtonColor();
            bool nowKnown = next == 1 || next == 3;
            if (nowKnown && nextOnKnownTSMI.Checked && !IsInSearchMode())
                buttonNext.PerformClick();
        }

        /// <summary>
        /// User menu + display-only buttonUserNumber (LesMots/Suomi menuUserBox pattern: digit only).
        /// </summary>
        private void WireUserMenus ()
        {
            WireUserContextMenus();
            user1TSMI.Click += user1TSMI_Click;
            user2TSMI.Click += user2TSMI_Click;
            user3TSMI.Click += user3TSMI_Click;
            user4TSMI.Click += user4TSMI_Click;
            user5TSMI.Click += user5TSMI_Click;
            clearUserDataTSMI.Click += clearUserDataTSMI_Click;
            // Display-only: keep enabled so text is not grayed; no Click handler changes state.
            SetUserNum(_currentUserNum);
        }

        private void SetUserNum (int userNum)
        {
            if (userNum < 1 || userNum > 5) userNum = 1;
            int oldUser = _currentUserNum;
            bool switching = (userNum != oldUser);
            if (!_suppressUserSwitchSave && switching)
            {
                CaptureSessionUserDisplay(oldUser);
                if (DataBaseExists)
                    SaveCurrentUserIndexToSettings();
            }

            _currentUserNum = userNum;
            _reviewUserColumn = "User" + userNum.ToString();

            user1TSMI.Checked = (userNum == 1);
            user2TSMI.Checked = (userNum == 2);
            user3TSMI.Checked = (userNum == 3);
            user4TSMI.Checked = (userNum == 4);
            user5TSMI.Checked = (userNum == 5);

            // LesMots/Suomi: show the digit beside the User menu (menuUserBox.Text = N).
            buttonUserNumber.Text = userNum.ToString();
            clearUserDataTSMI.Text = "Clear User " + userNum.ToString() + " Data";
            userStudyItemsTSMI.Text = _reviewUserColumn + " MY Study Items";

            if (!_suppressUserSwitchSave && switching)
                RestoreSessionUserDisplay(userNum);

            if (userStudyItemsTSMI.Checked && DataBaseExists)
                ApplyReviewBindingFilter(BuildUserStudyFilter(), false);

            if (!_suppressUserSwitchSave && DataBaseExists)
            {
                RestoreBindingPositionForUser(userNum);
                refreshBoxes(false);
                refreshButtons();
            }
        }

        private void clearUserDataTSMI_Click (object sender, EventArgs e)
        {
            if (!DataBaseExists || !svenskaDataSet.Swedish.Columns.Contains(_reviewUserColumn)) return;
            string title = "Clear User " + _currentUserNum.ToString() + " Data";
            if (MessageBox.Show(this,
                "Clear Known and study marks for User " + _currentUserNum.ToString() + "?",
                title,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            Validate();
            swedishBindingSource.EndEdit();
            string column = _reviewUserColumn;
            foreach (DataRow row in svenskaDataSet.Swedish.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;
                string mark = FieldText(row[column]);
                if (mark.Length == 0 || mark == "0") continue;
                row[column] = (byte)0;
            }
            if (TryPersistSwedishChanges())
                ApplyKnownButtonColor();
        }

        private void user1TSMI_Click (object sender, EventArgs e) { SetUserNum(1); }
        private void user2TSMI_Click (object sender, EventArgs e) { SetUserNum(2); }
        private void user3TSMI_Click (object sender, EventArgs e) { SetUserNum(3); }
        private void user4TSMI_Click (object sender, EventArgs e) { SetUserNum(4); }
        private void user5TSMI_Click (object sender, EventArgs e) { SetUserNum(5); }

        private bool IsReviewLevelRangeOnlyActive ()
        {
            return _reviewLevelRangeEnabled
                && reviewLevelRangeTSMI.Checked
                && !userStudyItemsTSMI.Checked;
        }

        private bool IsRandomReviewActive ()
        {
            return randomReviewOrderTSMI.Checked && IsReviewLevelRangeOnlyActive();
        }

        private void UpdateReviewRangeMenuText ()
        {
            if (!_reviewLevelRangeEnabled)
                reviewLevelRangeTSMI.Text = ReviewLevelRangeMenuIdle;
            else if (_reviewRangeByIndex)
                reviewLevelRangeTSMI.Text = string.Format(ReviewLevelRangeMenuIndexFormat, _reviewRangeFirstIndex, _reviewRangeLastIndex);
            else
                reviewLevelRangeTSMI.Text = string.Format(ReviewLevelRangeMenuLevelFormat, _reviewLevelMin, _reviewLevelMax);
        }

        private void UpdateRandomReviewOrderAvailability ()
        {
            if (!IsReviewLevelRangeOnlyActive() && randomReviewOrderTSMI.Checked)
                randomReviewOrderTSMI.Checked = false;
            randomReviewOrderTSMI.Enabled = IsReviewLevelRangeOnlyActive();
            ApplyRandomReviewNavigationChrome();
        }

        private void ApplyRandomReviewNavigationChrome ()
        {
            if (!DataBaseExists)
            {
                buttonPrevious.Enabled = false;
                return;
            }
            bool randomReviews = IsRandomReviewActive();
            if (randomReviews)
                buttonPrevious.Enabled = false;
            else
                buttonPrevious.Enabled = swedishBindingSource.Position > 0;
        }

        private void ClearReviewRangeState ()
        {
            _reviewLevelRangeEnabled = false;
            _reviewRangeByIndex = false;
            _reviewRangeFirstIndex = 0;
            _reviewRangeLastIndex = 0;
            _reviewLevelMin = 0;
            _reviewLevelMax = 0;
            reviewLevelRangeTSMI.Checked = false;
            UpdateReviewRangeMenuText();
        }

        private int? CurrentIdNum ()
        {
            DataRow row = GetCurrentSwedishDataRow();
            if (row == null || row.IsNull("IDNum")) return null;
            return Convert.ToInt32(row["IDNum"]);
        }

        private int BindingPositionForIdNum (int idNum)
        {
            for (int i = 0; i < swedishBindingSource.Count; i++)
            {
                DataRowView drv = swedishBindingSource[i] as DataRowView;
                if (drv == null) continue;
                if (Convert.ToInt32(drv["IDNum"]) == idNum)
                    return i;
            }
            return -1;
        }

        /// <summary>
        /// Apply BindingSource.Filter for the active review mode; restore position by IDNum when possible.
        /// </summary>
        private void ApplyReviewBindingFilter (string filter, bool preferKeepCurrentId)
        {
            int? keepId = preferKeepCurrentId ? CurrentIdNum() : null;

            try
            {
                swedishBindingSource.RaiseListChangedEvents = false;
                swedishBindingSource.Filter = filter ?? "";
            }
            finally
            {
                swedishBindingSource.RaiseListChangedEvents = true;
                swedishBindingSource.ResetBindings(false);
            }

            if (swedishBindingSource.Count <= 0)
            {
                refreshBoxes(false);
                refreshButtons();
                return;
            }

            int pos = 0;
            if (keepId.HasValue)
            {
                int found = BindingPositionForIdNum(keepId.Value);
                if (found >= 0) pos = found;
            }
            swedishBindingSource.Position = pos;
            ClearTransientRevealState();
            refreshBoxes(false);
            refreshButtons();
            ApplyRandomReviewNavigationChrome();
        }

        private void ClearReviewBindingFilter (bool preferKeepCurrentId)
        {
            swedishBindingSource.Sort = "IDNum ASC";
            ApplyReviewBindingFilter("", preferKeepCurrentId);
        }

        private string BuildLevelRangeFilter (int minLevel, int maxLevel)
        {
            return "sLevel >= " + minLevel + " AND sLevel <= " + maxLevel;
        }

        private string BuildIndexRangeFilter (int firstIndex1Based, int lastIndex1Based)
        {
            int count = svenskaDataSet.Swedish.Count;
            if (firstIndex1Based < 1 || lastIndex1Based > count || firstIndex1Based > lastIndex1Based)
                return null;
            int idMin = Convert.ToInt32(svenskaDataSet.Swedish[firstIndex1Based - 1]["IDNum"]);
            int idMax = Convert.ToInt32(svenskaDataSet.Swedish[lastIndex1Based - 1]["IDNum"]);
            if (idMin > idMax)
            {
                int t = idMin;
                idMin = idMax;
                idMax = t;
            }
            return "IDNum >= " + idMin + " AND IDNum <= " + idMax;
        }

        private string BuildUserStudyFilter ()
        {
            string col = _reviewUserColumn;
            if (!svenskaDataSet.Swedish.Columns.Contains(col))
                col = "User1";
            // LesMots MY marks: 2 = study, 3 = study+known. Include 3 unless Skip Known is on.
            if (skipKnownTSMI.Checked)
                return col + " = 2";
            return "(" + col + " = 2 OR " + col + " = 3)";
        }

        private bool TryGetExistingLevelBounds (out int minLevel, out int maxLevel)
        {
            minLevel = 0;
            maxLevel = 0;
            bool any = false;
            for (int i = 0; i < svenskaDataSet.Swedish.Count; i++)
            {
                object raw = svenskaDataSet.Swedish[i]["sLevel"];
                if (raw == null || raw == DBNull.Value) continue;
                int level;
                if (!int.TryParse(raw.ToString(), out level)) continue;
                if (!any)
                {
                    minLevel = maxLevel = level;
                    any = true;
                }
                else
                {
                    if (level < minLevel) minLevel = level;
                    if (level > maxLevel) maxLevel = level;
                }
            }
            return any;
        }

        private bool TryParseNumericRange (string value, int minAllowed, int maxAllowed, out int min, out int max)
        {
            min = 0;
            max = 0;
            if (string.IsNullOrEmpty(value)) return false;
            value = value.Trim();
            int dash = value.IndexOf('-');
            if (dash < 0)
            {
                int single;
                if (!int.TryParse(value, out single)) return false;
                min = max = single;
            }
            else
            {
                string left = value.Substring(0, dash).Trim();
                string right = value.Substring(dash + 1).Trim();
                if (!int.TryParse(left, out min) || !int.TryParse(right, out max)) return false;
            }
            if (min > max)
            {
                int t = min;
                min = max;
                max = t;
            }
            if (min < minAllowed || max > maxAllowed) return false;
            return true;
        }

        private bool TryParseReviewLevelRange (string value, out int min, out int max)
        {
            min = 0;
            max = 0;
            int existingMin, existingMax;
            if (!TryGetExistingLevelBounds(out existingMin, out existingMax)) return false;
            return TryParseNumericRange(value, existingMin, existingMax, out min, out max);
        }

        private bool TryParseIndexRange (string value, out int min, out int max)
        {
            min = 0;
            max = 0;
            int eof = svenskaDataSet.Swedish.Count;
            if (eof < 1) return false;
            return TryParseNumericRange(value, 1, eof, out min, out max);
        }

        private bool LevelRangeHasRows (int minLevel, int maxLevel)
        {
            for (int i = 0; i < svenskaDataSet.Swedish.Count; i++)
            {
                object raw = svenskaDataSet.Swedish[i]["sLevel"];
                if (raw == null || raw == DBNull.Value) continue;
                int level;
                if (!int.TryParse(raw.ToString(), out level)) continue;
                if (level >= minLevel && level <= maxLevel) return true;
            }
            return false;
        }

        private bool TryPreviewReviewRange (string levelText, string indexText, out int firstIndex, out int lastIndex)
        {
            firstIndex = 0;
            lastIndex = 0;
            if (!string.IsNullOrEmpty(indexText) && indexText.Trim().Length > 0)
                return TryParseIndexRange(indexText.Trim(), out firstIndex, out lastIndex);
            if (!string.IsNullOrEmpty(levelText) && levelText.Trim().Length > 0)
            {
                int minLevel, maxLevel;
                if (!TryParseReviewLevelRange(levelText.Trim(), out minLevel, out maxLevel)) return false;
                bool any = false;
                for (int i = 0; i < svenskaDataSet.Swedish.Count; i++)
                {
                    object raw = svenskaDataSet.Swedish[i]["sLevel"];
                    if (raw == null || raw == DBNull.Value) continue;
                    int level;
                    if (!int.TryParse(raw.ToString(), out level)) continue;
                    if (level < minLevel || level > maxLevel) continue;
                    if (!any)
                    {
                        firstIndex = i + 1;
                        any = true;
                    }
                    lastIndex = i + 1;
                }
                return any;
            }
            return false;
        }

        /// <summary>
        /// Known is user mark 1 or 3. My words is user mark 2 or 3. Same column as LesMots.
        /// </summary>
        private void CountRangeMarks (string levelText, string indexText, out int total, out int known, out int mine)
        {
            total = 0;
            known = 0;
            mine = 0;
            string col = _reviewUserColumn;
            bool hasCol = svenskaDataSet.Swedish.Columns.Contains(col);
            int minLevel = 0, maxLevel = 0;
            int first = 0, last = 0;
            bool byIndex = false;
            bool byLevel = false;
            if (!string.IsNullOrEmpty(indexText) && indexText.Trim().Length > 0)
            {
                if (!TryParseIndexRange(indexText.Trim(), out first, out last)) return;
                byIndex = true;
            }
            else if (!string.IsNullOrEmpty(levelText) && levelText.Trim().Length > 0)
            {
                if (!TryParseReviewLevelRange(levelText.Trim(), out minLevel, out maxLevel)) return;
                byLevel = true;
            }
            else return;

            for (int i = 0; i < svenskaDataSet.Swedish.Count; i++)
            {
                if (byIndex && (i < first - 1 || i > last - 1)) continue;
                if (byLevel)
                {
                    object raw = svenskaDataSet.Swedish[i]["sLevel"];
                    int level;
                    if (raw == null || raw == DBNull.Value || !int.TryParse(raw.ToString(), out level)) continue;
                    if (level < minLevel || level > maxLevel) continue;
                }
                total++;
                if (!hasCol) continue;
                string value = FieldText(svenskaDataSet.Swedish[i][col]);
                if (value == "1" || value == "3") known++;
                if (value == "2" || value == "3") mine++;
            }
        }

        private void StartReviewByRange ()
        {
            if (IsInSearchMode())
                ExitSearchMode();

            allWordsTSMI.Checked = false;
            userStudyItemsTSMI.Checked = false;
            randomReviewOrderTSMI.Checked = false;
            reviewLevelRangeTSMI.Checked = true;
            _reviewLevelRangeEnabled = true;

            string filter;
            if (_reviewRangeByIndex)
                filter = BuildIndexRangeFilter(_reviewRangeFirstIndex, _reviewRangeLastIndex);
            else
            {
                if (!LevelRangeHasRows(_reviewLevelMin, _reviewLevelMax))
                {
                    ClearReviewRangeState();
                    allWordsTSMI.Checked = true;
                    ClearReviewBindingFilter(true);
                    MessageBox.Show(this, string.Format(ReviewLevelRangeNoItemsFormat, _reviewLevelMin, _reviewLevelMax),
                        ReviewLevelRangeDialogTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UpdateRandomReviewOrderAvailability();
                    return;
                }
                filter = BuildLevelRangeFilter(_reviewLevelMin, _reviewLevelMax);
            }

            if (filter == null)
            {
                ClearReviewRangeState();
                allWordsTSMI.Checked = true;
                ClearReviewBindingFilter(true);
                MessageBox.Show(this, string.Format(ReviewRangeInvalidIndexFormat, svenskaDataSet.Swedish.Count),
                    ReviewLevelRangeDialogTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                UpdateRandomReviewOrderAvailability();
                return;
            }

            bool keepCurrent = currentPositionTSMI.Checked;
            ApplyReviewBindingFilter(filter, keepCurrent);
            if (swedishBindingSource.Count == 0)
            {
                ClearReviewRangeState();
                allWordsTSMI.Checked = true;
                ClearReviewBindingFilter(true);
                MessageBox.Show(this, string.Format(ReviewLevelRangeNoItemsFormat, _reviewLevelMin, _reviewLevelMax),
                    ReviewLevelRangeDialogTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            UpdateReviewRangeMenuText();
            UpdateRandomReviewOrderAvailability();
        }

        private bool PromptForReviewRange ()
        {
            string defaultLevel = (!_reviewRangeByIndex && _reviewLevelRangeEnabled)
                ? (_reviewLevelMin + "-" + _reviewLevelMax) : "";
            string defaultIndex = (_reviewRangeByIndex && _reviewLevelRangeEnabled)
                ? (_reviewRangeFirstIndex + "-" + _reviewRangeLastIndex) : "";
            int eof = Math.Max(1, svenskaDataSet.Swedish.Count);

            using (Form promptForm = new Form())
            {
                Label levelLabel = new Label();
                TextBox levelBox = new TextBox();
                Label indexLabel = new Label();
                TextBox indexBox = new TextBox();
                Label rangeCaption = new Label();
                TextBox rangeDisplay = new TextBox();
                Label knownLabel = new Label();
                TextBox knownCountBox = new TextBox();
                TextBox knownPercentBox = new TextBox();
                Label myLabel = new Label();
                TextBox myCountBox = new TextBox();
                TextBox myPercentBox = new TextBox();
                Button okButton = new Button();
                Button cancelButton = new Button();

                const int sideMargin = 12;
                const int extraMargin = 8;
                const int levelInputWidth = 56;
                const int indexInputWidth = 88;
                const int rangeDisplayWidth = 80;
                const int rangeDisplayGap = 8;
                const int statBoxWidth = 56;
                const int statGap = 6;
                int clientHeight = 274;

                promptForm.Text = ReviewLevelRangeDialogTitle;
                promptForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                promptForm.StartPosition = FormStartPosition.CenterParent;
                promptForm.MinimizeBox = false;
                promptForm.MaximizeBox = false;
                promptForm.ShowInTaskbar = false;
                promptForm.Font = this.Font;

                levelLabel.Text = ReviewLevelRangeLevelPrompt;
                indexLabel.Text = string.Format(ReviewLevelRangeIndexPromptFormat, eof);
                rangeCaption.Text = ReviewLevelRangeClearHint;
                knownLabel.Text = "Words Known in Range:";
                myLabel.Text = "My Words in Range:";
                okButton.Text = "OK";
                cancelButton.Text = "Cancel";
                okButton.Width = 75;
                cancelButton.Width = 75;

                int maxLineWidth = 0;
                foreach (string line in new[] { levelLabel.Text, indexLabel.Text, promptForm.Text })
                {
                    int lineWidth = TextRenderer.MeasureText(line, promptForm.Font).Width;
                    if (lineWidth > maxLineWidth) maxLineWidth = lineWidth;
                }

                int captionWidth = TextRenderer.MeasureText(rangeCaption.Text, promptForm.Font).Width;
                int rangeRowWidth = sideMargin + captionWidth + rangeDisplayGap + rangeDisplayWidth + sideMargin;
                int knownLabelWidth = TextRenderer.MeasureText(knownLabel.Text, promptForm.Font).Width;
                int myLabelWidth = TextRenderer.MeasureText(myLabel.Text, promptForm.Font).Width;
                int statLabelWidth = Math.Max(knownLabelWidth, myLabelWidth);
                int statRowWidth = sideMargin + statLabelWidth + statGap + statBoxWidth + statGap + statBoxWidth + sideMargin;
                int buttonRowWidth = okButton.Width + 6 + cancelButton.Width + sideMargin * 2;
                int width = Math.Max(maxLineWidth + sideMargin * 2 + extraMargin, buttonRowWidth);
                width = Math.Max(width, rangeRowWidth);
                width = Math.Max(width, statRowWidth);
                promptForm.ClientSize = new Size(width, clientHeight);

                levelLabel.Left = sideMargin;
                levelLabel.Top = 10;
                levelLabel.Width = width - sideMargin * 2;
                levelLabel.Height = 34;

                levelBox.Left = sideMargin;
                levelBox.Top = 46;
                levelBox.Width = levelInputWidth;
                levelBox.Text = defaultLevel;

                indexLabel.Left = sideMargin;
                indexLabel.Top = 78;
                indexLabel.Width = width - sideMargin * 2;
                indexLabel.Height = 17;

                indexBox.Left = sideMargin;
                indexBox.Top = 98;
                indexBox.Width = indexInputWidth;
                indexBox.Text = defaultIndex;

                rangeCaption.Left = sideMargin;
                rangeCaption.Top = 130;
                rangeCaption.AutoSize = true;

                rangeDisplay.Left = sideMargin + captionWidth + rangeDisplayGap;
                rangeDisplay.Top = 127;
                rangeDisplay.Width = rangeDisplayWidth;
                rangeDisplay.Height = 22;
                rangeDisplay.ReadOnly = true;
                rangeDisplay.TabStop = false;
                rangeDisplay.TextAlign = HorizontalAlignment.Center;
                rangeDisplay.BorderStyle = BorderStyle.Fixed3D;
                rangeDisplay.BackColor = SystemColors.Window;

                knownLabel.Left = sideMargin;
                knownLabel.Top = 164;
                knownLabel.AutoSize = true;
                myLabel.Left = sideMargin;
                myLabel.Top = 196;
                myLabel.AutoSize = true;

                knownCountBox.Left = sideMargin + statLabelWidth + statGap;
                knownCountBox.Top = 160;
                knownCountBox.Width = statBoxWidth;
                knownCountBox.ReadOnly = true;
                knownCountBox.TabStop = false;
                knownPercentBox.Left = knownCountBox.Left + statBoxWidth + statGap;
                knownPercentBox.Top = 160;
                knownPercentBox.Width = statBoxWidth;
                knownPercentBox.ReadOnly = true;
                knownPercentBox.TabStop = false;

                myCountBox.Left = knownCountBox.Left;
                myCountBox.Top = 192;
                myCountBox.Width = statBoxWidth;
                myCountBox.ReadOnly = true;
                myCountBox.TabStop = false;
                myPercentBox.Left = knownPercentBox.Left;
                myPercentBox.Top = 192;
                myPercentBox.Width = statBoxWidth;
                myPercentBox.ReadOnly = true;
                myPercentBox.TabStop = false;

                okButton.Left = width - 168;
                okButton.Top = 230;
                okButton.DialogResult = DialogResult.OK;

                cancelButton.Left = width - 87;
                cancelButton.Top = 230;
                cancelButton.DialogResult = DialogResult.Cancel;

                Action updateRangeDisplay = delegate ()
                {
                    int first = 0; int last = 0;
                    if (TryPreviewReviewRange(levelBox.Text, indexBox.Text, out first, out last))
                    {
                        if (first > 0 && last > 0)
                            rangeDisplay.Text = (first == last) ? first.ToString() : (first + "-" + last);
                        else
                            rangeDisplay.Text = "";
                    }
                    else if (_reviewLevelRangeEnabled && _reviewRangeFirstIndex > 0 && _reviewRangeLastIndex > 0)
                    {
                        rangeDisplay.Text = (_reviewRangeFirstIndex == _reviewRangeLastIndex)
                            ? _reviewRangeFirstIndex.ToString()
                            : (_reviewRangeFirstIndex + "-" + _reviewRangeLastIndex);
                    }
                    else
                        rangeDisplay.Text = "";

                    int total;
                    int known;
                    int mine;
                    CountRangeMarks(levelBox.Text, indexBox.Text, out total, out known, out mine);
                    if (total <= 0)
                    {
                        knownCountBox.Text = "";
                        knownPercentBox.Text = "";
                        myCountBox.Text = "";
                        myPercentBox.Text = "";
                    }
                    else
                    {
                        knownCountBox.Text = known.ToString();
                        knownPercentBox.Text = string.Format("{0:0%}", (float)known / total);
                        myCountBox.Text = mine.ToString();
                        myPercentBox.Text = string.Format("{0:0%}", (float)mine / total);
                    }
                };

                levelBox.TextChanged += delegate { updateRangeDisplay(); };
                indexBox.TextChanged += delegate { updateRangeDisplay(); };
                updateRangeDisplay();

                promptForm.Controls.Add(levelLabel);
                promptForm.Controls.Add(levelBox);
                promptForm.Controls.Add(indexLabel);
                promptForm.Controls.Add(indexBox);
                promptForm.Controls.Add(rangeCaption);
                promptForm.Controls.Add(rangeDisplay);
                promptForm.Controls.Add(knownLabel);
                promptForm.Controls.Add(knownCountBox);
                promptForm.Controls.Add(knownPercentBox);
                promptForm.Controls.Add(myLabel);
                promptForm.Controls.Add(myCountBox);
                promptForm.Controls.Add(myPercentBox);
                promptForm.Controls.Add(okButton);
                promptForm.Controls.Add(cancelButton);
                promptForm.AcceptButton = okButton;
                promptForm.CancelButton = cancelButton;

                if (promptForm.ShowDialog(this) != DialogResult.OK)
                    return false;

                string levelText = levelBox.Text.Trim();
                string indexText = indexBox.Text.Trim();
                if (levelText == "" && indexText == "")
                {
                    bool wasRangeReview = reviewLevelRangeTSMI.Checked;
                    ClearReviewRangeState();
                    if (wasRangeReview)
                        allWordsTSMI_Click(allWordsTSMI, EventArgs.Empty);
                    else
                        UpdateRandomReviewOrderAvailability();
                    return true;
                }

                if (indexText != "")
                {
                    int minIndex, maxIndex;
                    if (!TryParseIndexRange(indexText, out minIndex, out maxIndex))
                    {
                        MessageBox.Show(this, string.Format(ReviewRangeInvalidIndexFormat, eof),
                            ReviewLevelRangeDialogTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    _reviewRangeByIndex = true;
                    _reviewRangeFirstIndex = minIndex;
                    _reviewRangeLastIndex = maxIndex;
                    _reviewLevelRangeEnabled = true;
                    StartReviewByRange();
                    return true;
                }

                int minLevel, maxLevel;
                if (!TryParseReviewLevelRange(levelText, out minLevel, out maxLevel))
                {
                    int minExisting = 0, maxExisting = 0;
                    TryGetExistingLevelBounds(out minExisting, out maxExisting);
                    MessageBox.Show(this, string.Format(ReviewRangeInvalidLevelFormat, minExisting, maxExisting),
                        ReviewLevelRangeDialogTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                _reviewRangeByIndex = false;
                _reviewLevelMin = minLevel;
                _reviewLevelMax = maxLevel;
                _reviewLevelRangeEnabled = true;
                StartReviewByRange();
                return true;
            }
        }

        private void allWordsTSMI_Click (object sender, EventArgs e)
        {
            allWordsTSMI.Checked = true;
            userStudyItemsTSMI.Checked = false;
            randomReviewOrderTSMI.Checked = false;
            ClearReviewRangeState();
            if (IsInSearchMode())
                ExitSearchMode();
            ClearReviewBindingFilter(true);
            UpdateRandomReviewOrderAvailability();
        }

        private void reviewLevelRangeTSMI_Click (object sender, EventArgs e)
        {
            if (!DataBaseExists || svenskaDataSet.Swedish.Count == 0)
            {
                MessageBox.Show(NoData);
                return;
            }
            PromptForReviewRange();
        }

        private void userStudyItemsTSMI_Click (object sender, EventArgs e)
        {
            if (!DataBaseExists || svenskaDataSet.Swedish.Count == 0)
            {
                MessageBox.Show(NoData);
                return;
            }
            if (IsInSearchMode())
                ExitSearchMode();

            ClearReviewRangeState();
            allWordsTSMI.Checked = false;
            userStudyItemsTSMI.Checked = true;
            randomReviewOrderTSMI.Checked = false;
            userStudyItemsTSMI.Text = _reviewUserColumn + " MY Study Items";

            string filter = BuildUserStudyFilter();
            ApplyReviewBindingFilter(filter, currentPositionTSMI.Checked);
            if (swedishBindingSource.Count == 0)
            {
                MessageBox.Show(this, "No study items found for " + _reviewUserColumn + ".",
                    "User Study Items", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            UpdateRandomReviewOrderAvailability();
        }

        private void randomReviewOrderTSMI_Click (object sender, EventArgs e)
        {
            randomReviewOrderTSMI.Checked = !randomReviewOrderTSMI.Checked;
            if (randomReviewOrderTSMI.Checked)
            {
                if (!IsReviewLevelRangeOnlyActive())
                {
                    MessageBox.Show(this, RandomReviewSetLevelRangeFirst, RandomReviewOrderTitle,
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    randomReviewOrderTSMI.Checked = false;
                    ApplyRandomReviewNavigationChrome();
                    return;
                }
            }
            ApplyRandomReviewNavigationChrome();
            refreshButtons();
        }

        /// <summary>If random review is active, jump Next to a random filtered BindingSource position.</summary>
        private bool TryHandleRandomReviewNext ()
        {
            if (!IsRandomReviewActive()) return false;
            int count = swedishBindingSource.Count;
            if (count <= 0)
            {
                MessageBox.Show(this, RandomReviewEmptyPoolMessage, RandomReviewOrderTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            int current = swedishBindingSource.Position;
            int pick = _reviewRandom.Next(count);
            if (count > 1)
            {
                for (int g = 0; g < 48 && pick == current; g++)
                    pick = _reviewRandom.Next(count);
            }
            swedishBindingSource.Position = pick;
            AfterBindingNavigatorMove(1);
            return true;
        }
    }
}
