using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Svenska
{
    public partial class SvenskaForm1
    {
        private SwedishSearchOptions _searchOptions;
        private ContextMenuStrip _ctxSearchButton;
        private bool _positionSaved;
        private bool _numberReset;
        private readonly List<int> _searchResults = new List<int>();
        private int _searchResultIndex = -1;
        private int _savedBindingPosition;
        private bool _syncingSearchLanguageUi;

        private void WireSearchMenus()
        {
            _searchOptions = SwedishSearchOptions.FromPersistedSettings();
            // Designer default is Ignore Umlauts on. Persisted sessions keep searchIgnoreUmlauts.
            if (!Properties.Settings.Default.sessionPersistSearchChoices)
                _searchOptions.IgnoreUmlauts = true;

            if (Properties.Settings.Default.sessionPersistSearchChoices)
            {
                SessionPersistSearchChoicesTSMI.Checked = true;
                bool swedish = Properties.Settings.Default.swedishSearchSelected;
                SetSearchLanguage(swedish, false);
            }
            else
            {
                SessionPersistSearchChoicesTSMI.Checked = false;
                SetSearchLanguage(true, false);
            }

            SearchContextMenuHelper.Attach(
                buttonSearch,
                _searchOptions,
                SyncSearchOptionMenus,
                endSearchReturnCtxTSMI_Click,
                endSearchResetIndexCtxTSMI_Click,
                out _ctxSearchButton);
            _ctxSearchButton.Opening += contextSearchButton_Opening;

            SearchWholeWordTSMI.CheckOnClick = true;
            SearchFromRootTSMI.CheckOnClick = true;
            SearchIncludeSpaceInFindsTSMI.CheckOnClick = true;
            SearchIncludeDashInFindsTSMI.CheckOnClick = true;
            accentInsensitiveTSMI.CheckOnClick = true;
            showAllForSearchsTSMI.CheckOnClick = true;
            SessionPersistSearchChoicesTSMI.CheckOnClick = true;
            swedishSearchTSMI.CheckOnClick = true;
            englishSearchTSMI.CheckOnClick = true;

            SearchWholeWordTSMI.Click += SearchWholeWordTSMI_Click;
            SearchFromRootTSMI.Click += SearchFromRootTSMI_Click;
            SearchIncludeSpaceInFindsTSMI.Click += SearchIncludeSpaceInFindsTSMI_Click;
            SearchIncludeDashInFindsTSMI.Click += SearchIncludeDashInFindsTSMI_Click;
            accentInsensitiveTSMI.Click += accentInsensitiveTSMI_Click;
            showAllForSearchsTSMI.Click += showAllForSearchsTSMI_Click;
            SessionPersistSearchChoicesTSMI.Click += SessionPersistSearchChoicesTSMI_Click;
            swedishSearchTSMI.Click += swedishSearchTSMI_Click;
            englishSearchTSMI.Click += englishSearchTSMI_Click;
            accepttoForVerbsTSMI.CheckOnClick = true;

            radioButtonS.CheckedChanged += radioButtonS_CheckedChanged;
            radioButtonE.CheckedChanged += radioButtonE_CheckedChanged;
            radioButtonID.CheckedChanged += radioButtonID_CheckedChanged;

            FormClosing += SvenskaForm1_SearchFormClosing;
            SyncSearchOptionMenus();
            ApplyUmlautChoicesEnabled();
            ApplyAcceptToForVerbsVisibility();
            UpdateSearchEndMenuVisibility();
        }

        private void contextSearchButton_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            UpdateSearchEndMenuVisibility();
        }

        private void UpdateSearchEndMenuVisibility()
        {
            SearchContextMenuHelper.UpdateEndSearchVisibility(_ctxSearchButton, IsInSearchMode());
        }

        private void endSearchReturnCtxTSMI_Click(object sender, EventArgs e)
        {
            if (!IsInSearchMode()) return;
            ExitSearchMode();
        }

        private void endSearchResetIndexCtxTSMI_Click(object sender, EventArgs e)
        {
            if (!IsInSearchMode()) return;
            EndSearchAndResetIndex();
        }

        /// <summary>
        /// LesMots-style: exit search and keep the current hit as the new position
        /// (update saved index to current before clearing search mode).
        /// </summary>
        private void EndSearchAndResetIndex()
        {
            _savedBindingPosition = swedishBindingSource.Position;
            _numberReset = false;
            ExitSearchMode();
        }

        private void SvenskaForm1_SearchFormClosing(object sender, FormClosingEventArgs e)
        {
            PersistSearchChoicesNow();
        }

        private void PersistSearchChoicesNow()
        {
            Properties.Settings.Default.sessionPersistSearchChoices = SessionPersistSearchChoicesTSMI.Checked;
            Properties.Settings.Default.showAllForSearchs = _searchOptions != null && _searchOptions.IgnoreUmlauts;
            Properties.Settings.Default.swedishSearchSelected = radioButtonS.Checked || (!radioButtonE.Checked && !radioButtonID.Checked);
            if (SessionPersistSearchChoicesTSMI.Checked && _searchOptions != null)
                _searchOptions.PersistIfEnabled();
            else
                Properties.Settings.Default.Save();
        }

        private void SyncSearchOptionMenus()
        {
            if (_searchOptions == null) return;
            if (_searchOptions.MatchWholeWord) _searchOptions.FromRootOnly = true;
            _searchOptions.UmlautChoicesEnabled = !englishSearchTSMI.Checked && !radioButtonE.Checked;
            accentInsensitiveTSMI.Enabled = _searchOptions.UmlautChoicesEnabled;
            showAllForSearchsTSMI.Enabled = _searchOptions.UmlautChoicesEnabled;
            accentInsensitiveTSMI.Visible = _searchOptions.UmlautChoicesEnabled;
            showAllForSearchsTSMI.Visible = _searchOptions.UmlautChoicesEnabled;

            SearchContextMenuHelper.SyncMenus(_ctxSearchButton, _searchOptions);

            SearchWholeWordTSMI.Checked = _searchOptions.MatchWholeWord;
            SearchFromRootTSMI.Checked = _searchOptions.FromRootOnly;
            SearchFromRootTSMI.Enabled = !_searchOptions.MatchWholeWord;
            SearchIncludeSpaceInFindsTSMI.Checked = _searchOptions.IncludeSpaces;
            SearchIncludeDashInFindsTSMI.Checked = _searchOptions.IncludeDashes;
            // Honor and Ignore are a pair: exactly one is checked.
            accentInsensitiveTSMI.Checked = !_searchOptions.IgnoreUmlauts;
            showAllForSearchsTSMI.Checked = _searchOptions.IgnoreUmlauts;
            _searchOptions.AcceptToPrefixForVerbs = accepttoForVerbsTSMI.Checked;

            if (SessionPersistSearchChoicesTSMI.Checked)
            {
                Properties.Settings.Default.sessionPersistSearchChoices = true;
                _searchOptions.PersistIfEnabled();
            }
        }

        private void SearchWholeWordTSMI_Click(object sender, EventArgs e)
        {
            _searchOptions.MatchWholeWord = SearchWholeWordTSMI.Checked;
            if (_searchOptions.MatchWholeWord) _searchOptions.FromRootOnly = true;
            SyncSearchOptionMenus();
        }

        private void SearchFromRootTSMI_Click(object sender, EventArgs e)
        {
            if (_searchOptions.MatchWholeWord)
            {
                _searchOptions.FromRootOnly = true;
                SyncSearchOptionMenus();
                return;
            }
            _searchOptions.FromRootOnly = SearchFromRootTSMI.Checked;
            SyncSearchOptionMenus();
        }

        private void SearchIncludeSpaceInFindsTSMI_Click(object sender, EventArgs e)
        {
            _searchOptions.IncludeSpaces = SearchIncludeSpaceInFindsTSMI.Checked;
            SyncSearchOptionMenus();
        }

        private void SearchIncludeDashInFindsTSMI_Click(object sender, EventArgs e)
        {
            _searchOptions.IncludeDashes = SearchIncludeDashInFindsTSMI.Checked;
            SyncSearchOptionMenus();
        }

        private void accentInsensitiveTSMI_Click(object sender, EventArgs e)
        {
            // Honor Umlauts. The pair cannot both be off or both on.
            if (!accentInsensitiveTSMI.Enabled) return;
            _searchOptions.IgnoreUmlauts = false;
            SyncSearchOptionMenus();
        }

        private void showAllForSearchsTSMI_Click(object sender, EventArgs e)
        {
            // Ignore Umlauts. The pair cannot both be off or both on.
            if (!showAllForSearchsTSMI.Enabled) return;
            _searchOptions.IgnoreUmlauts = true;
            SyncSearchOptionMenus();
        }

        /// <summary>English search does not use å/ä/ö matching, so those options are hidden.</summary>
        private void ApplyUmlautChoicesEnabled()
        {
            bool enable = !englishSearchTSMI.Checked && !radioButtonE.Checked;
            accentInsensitiveTSMI.Enabled = enable;
            showAllForSearchsTSMI.Enabled = enable;
            accentInsensitiveTSMI.Visible = enable;
            showAllForSearchsTSMI.Visible = enable;
            if (_searchOptions != null)
                _searchOptions.UmlautChoicesEnabled = enable;
            SearchContextMenuHelper.SetUmlautChoicesEnabled(_ctxSearchButton, enable);
        }

        private void SessionPersistSearchChoicesTSMI_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.sessionPersistSearchChoices = SessionPersistSearchChoicesTSMI.Checked;
            if (SessionPersistSearchChoicesTSMI.Checked)
                PersistSearchChoicesNow();
            else
                Properties.Settings.Default.Save();
        }

        private void swedishSearchTSMI_Click(object sender, EventArgs e)
        {
            SetSearchLanguage(true, true);
        }

        private void englishSearchTSMI_Click(object sender, EventArgs e)
        {
            SetSearchLanguage(false, true);
        }

        private void SetSearchLanguage(bool swedish, bool persist)
        {
            _syncingSearchLanguageUi = true;
            try
            {
                swedishSearchTSMI.Checked = swedish;
                englishSearchTSMI.Checked = !swedish;
                if (swedish)
                {
                    radioButtonS.Checked = true;
                    radioButtonE.Checked = false;
                    radioButtonID.Checked = false;
                }
                else
                {
                    radioButtonE.Checked = true;
                    radioButtonS.Checked = false;
                    radioButtonID.Checked = false;
                }
            }
            finally
            {
                _syncingSearchLanguageUi = false;
            }
            if (persist && SessionPersistSearchChoicesTSMI.Checked)
            {
                Properties.Settings.Default.swedishSearchSelected = swedish;
                Properties.Settings.Default.Save();
            }
            ApplyUmlautChoicesEnabled();
            ApplyAcceptToForVerbsVisibility();
        }

        private void radioButtonS_CheckedChanged(object sender, EventArgs e)
        {
            if (_syncingSearchLanguageUi || !radioButtonS.Checked) return;
            _syncingSearchLanguageUi = true;
            try
            {
                swedishSearchTSMI.Checked = true;
                englishSearchTSMI.Checked = false;
            }
            finally
            {
                _syncingSearchLanguageUi = false;
            }
            ApplyUmlautChoicesEnabled();
            ApplyAcceptToForVerbsVisibility();
        }

        private void radioButtonE_CheckedChanged(object sender, EventArgs e)
        {
            if (_syncingSearchLanguageUi || !radioButtonE.Checked) return;
            _syncingSearchLanguageUi = true;
            try
            {
                swedishSearchTSMI.Checked = false;
                englishSearchTSMI.Checked = true;
            }
            finally
            {
                _syncingSearchLanguageUi = false;
            }
            ApplyUmlautChoicesEnabled();
            ApplyAcceptToForVerbsVisibility();
        }

        private void radioButtonID_CheckedChanged(object sender, EventArgs e)
        {
            // ID search does not change Swedish/English menu selection.
        }

        private void SetSearchButton()
        {
            if (!_positionSaved || _searchResults.Count == 0)
            {
                buttonSearch.Text = "Search";
                buttonSearch.ResetBackColor();
            }
            else
            {
                buttonSearch.BackColor = Color.Orange;
                int remaining = _searchResults.Count - _searchResultIndex - 1;
                if (remaining > 0)
                    buttonSearch.Text = remaining.ToString() + " More";
                else
                    buttonSearch.Text = "Search";
            }
            buttonSearch.Update();
        }

        private bool IsInSearchMode()
        {
            return _positionSaved;
        }

        private void AddSearchResult(int idNum)
        {
            if (!_searchResults.Contains(idNum))
                _searchResults.Add(idNum);
        }

        private void ShowSearchResultAt(int index)
        {
            if (index < 0 || index >= _searchResults.Count) return;
            _searchResultIndex = index;
            DisplaySearch(_searchResults[_searchResultIndex]);
            SetSearchButton();
        }

        private void ShowNextSearchResult()
        {
            if (!_positionSaved || _searchResults.Count == 0) return;
            if (_searchResultIndex < _searchResults.Count - 1)
                ShowSearchResultAt(_searchResultIndex + 1);
            else
                ExitSearchMode();
        }

        private void ShowPreviousSearchResult()
        {
            if (!_positionSaved || _searchResults.Count == 0) return;
            if (_searchResultIndex > 0)
                ShowSearchResultAt(_searchResultIndex - 1);
            else
                ExitSearchMode();
        }

        private void ExitSearchMode()
        {
            _searchResults.Clear();
            _searchResultIndex = -1;
            buttonSearch.Text = "Search";
            buttonSearch.ResetBackColor();
            buttonSearch.Update();
            entryBox.Text = "";
            if (_positionSaved && !_numberReset)
                swedishBindingSource.Position = _savedBindingPosition;
            _numberReset = false;
            _positionSaved = false;
            refreshBoxes(DebugModeTSMI.Checked);
            refreshButtons();
            UpdateSearchEndMenuVisibility();
        }

        private int PositionForIdNum(int idNum)
        {
            // Prefer BindingSource view position so Review filters (DataView) stay consistent.
            for (int i = 0; i < swedishBindingSource.Count; i++)
            {
                DataRowView drv = swedishBindingSource[i] as DataRowView;
                if (drv == null) continue;
                if (Convert.ToInt32(drv["IDNum"]) == idNum)
                    return i;
            }
            return SwedishSearchEngine.PositionForIdNum(svenskaDataSet.Swedish, idNum, swedishBindingSource.Position);
        }

        private void DisplaySearch(int idNum)
        {
            int pos = PositionForIdNum(idNum);
            swedishBindingSource.Position = pos;
            refreshBoxes(DebugModeTSMI.Checked);
            refreshButtons();
        }

        private void SearchEnglish(string englishInput)
        {
            try
            {
                foreach (int id in SwedishSearchEngine.SearchEnglish(svenskaDataSet.Swedish, englishInput, _searchOptions))
                    AddSearchResult(id);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void SearchSwedish(string swedishInput)
        {
            try
            {
                foreach (int id in SwedishSearchEngine.SearchSwedish(svenskaDataSet.Swedish, swedishInput, _searchOptions))
                    AddSearchResult(id);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private string GetSearchTextFromEntry()
        {
            string searchfor = SwedishSearchEngine.StripLine(entryBox.Text, false);
            if (boxSwedishPhrase.SelectionLength > 0)
            {
                SetSearchLanguage(true, false);
                searchfor = SwedishSearchEngine.StripLine(boxSwedishPhrase.SelectedText, false);
            }
            else if (boxEnglishPhrase.SelectionLength > 0)
            {
                SetSearchLanguage(false, false);
                searchfor = SwedishSearchEngine.StripLine(boxEnglishPhrase.SelectedText, false);
            }
            else if (boxEnglishWord.SelectionLength > 0)
            {
                SetSearchLanguage(false, false);
                searchfor = SwedishSearchEngine.StripLine(boxEnglishWord.SelectedText, false);
            }
            else if (boxSwedishWord.SelectionLength > 0)
            {
                SetSearchLanguage(true, false);
                searchfor = SwedishSearchEngine.StripLine(boxSwedishWord.SelectedText, false);
            }
            return searchfor.Trim();
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            if (!DataBaseExists)
            {
                MessageBox.Show(NoData);
                return;
            }

            if (_positionSaved && _searchResults.Count > 0)
            {
                ShowNextSearchResult();
                return;
            }

            // The query stays in entryBox and is not written to Memo.
            buttonSearch.BackColor = Color.Orange;
            _savedBindingPosition = swedishBindingSource.Position;
            _positionSaved = true;
            _searchResults.Clear();
            _searchResultIndex = -1;
            _numberReset = false;

            string searchfor = GetSearchTextFromEntry();

            if (radioButtonID.Checked)
            {
                try
                {
                    // Suomi-compatible: navigator-style entry is converted with +1.
                    int temp = Convert.ToInt32(searchfor) + 1;
                    if (temp > 0 && temp <= svenskaDataSet.Swedish.Count)
                    {
                        foreach (int id in SwedishSearchEngine.SearchByIdNum(svenskaDataSet.Swedish, temp))
                            AddSearchResult(id);
                        _numberReset = true;
                    }
                    else
                        MessageBox.Show("Input is out of range.");
                }
                catch (FormatException)
                {
                    MessageBox.Show("Input string is not a valid sequence of digits.");
                }
            }
            else if (searchfor != "")
            {
                searchfor = searchfor.Replace("'", "\u2019");
                _searchOptions.AcceptToPrefixForVerbs = accepttoForVerbsTSMI.Checked;
                if (radioButtonE.Checked || englishSearchTSMI.Checked)
                    SearchEnglish(searchfor);
                else
                    SearchSwedish(searchfor);
            }

            if (_searchResults.Count > 0)
                ShowSearchResultAt(0);
            else
            {
                SetSearchButton();
                refreshButtons();
                refreshBoxes(DebugModeTSMI.Checked);
            }
            buttonSearch.Update();
            UpdateSearchEndMenuVisibility();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape && IsInSearchMode())
            {
                ExitSearchMode();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private bool TryHandleSearchNavigationPrevious()
        {
            if (!_positionSaved) return false;
            if (_searchResults.Count == 0)
                ExitSearchMode();
            else
                ShowPreviousSearchResult();
            return true;
        }

        private bool TryHandleSearchNavigationNext()
        {
            if (!_positionSaved) return false;
            if (_searchResults.Count == 0)
                ExitSearchMode();
            else
                ShowNextSearchResult();
            return true;
        }
    }
}
