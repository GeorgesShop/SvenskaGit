using System;
using System.Windows.Forms;

namespace Svenska
{
    public partial class SvenskaForm1
    {
        private const int UserDisplayFieldCount = 12;
        private bool _suppressUserSwitchSave;
        private ContextMenuStrip _userContextMenu;
        private ToolStripMenuItem _persistUserDisplayItem;
        private int _userContextTarget;
        private readonly bool[][] _sessionDisplayByUser = new bool[6][];

        private bool[] ReadUserDisplayMenus ()
        {
            return new bool[] {
                swedishTextTSMI.Checked,
                swedishSpeechTSMI.Checked,
                speechOnlyTSMI.Checked,
                swedishPhrasesTSMI.Checked,
                englishTextTSMI.Checked,
                englishPhrasesTSMI.Checked,
                functionsTSMI.Checked,
                showMemosTSMI.Checked,
                plusPictureTSMI.Checked,
                pictureOnlyTSMI.Checked,
                showAllTSMI.Checked,
                frenchTSMI.Checked
            };
        }

        private void ApplyUserDisplayMenus (bool[] fields)
        {
            if (fields == null || fields.Length < UserDisplayFieldCount) return;
            swedishTextTSMI.Checked = fields[0];
            swedishSpeechTSMI.Checked = fields[1];
            speechOnlyTSMI.Checked = fields[2];
            swedishPhrasesTSMI.Checked = fields[3];
            englishTextTSMI.Checked = fields[4];
            englishPhrasesTSMI.Checked = fields[5];
            functionsTSMI.Checked = fields[6];
            showMemosTSMI.Checked = fields[7];
            plusPictureTSMI.Checked = fields[8];
            pictureOnlyTSMI.Checked = fields[9];
            showAllTSMI.Checked = fields[10];
            frenchTSMI.Checked = fields[11];
        }

        private static string BuildUserDisplayProfile (bool[] fields)
        {
            string[] parts = new string[UserDisplayFieldCount];
            for (int i = 0; i < UserDisplayFieldCount; i++)
                parts[i] = fields[i] ? "1" : "0";
            return string.Join(",", parts);
        }

        private static bool[] ParseUserDisplayProfile (string profile)
        {
            if (string.IsNullOrEmpty(profile)) return null;
            string[] parts = profile.Split(',');
            if (parts.Length != UserDisplayFieldCount) return null;
            bool[] fields = new bool[UserDisplayFieldCount];
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i] != "0" && parts[i] != "1") return null;
                fields[i] = parts[i] == "1";
            }
            return fields;
        }

        private static string GetUserDisplayProfileSetting (int userNum)
        {
            switch (userNum)
            {
                case 1: return Properties.Settings.Default.userDisplayProfile1;
                case 2: return Properties.Settings.Default.userDisplayProfile2;
                case 3: return Properties.Settings.Default.userDisplayProfile3;
                case 4: return Properties.Settings.Default.userDisplayProfile4;
                case 5: return Properties.Settings.Default.userDisplayProfile5;
                default: return "";
            }
        }

        private static void SetUserDisplayProfileSetting (int userNum, string profile)
        {
            switch (userNum)
            {
                case 1: Properties.Settings.Default.userDisplayProfile1 = profile; break;
                case 2: Properties.Settings.Default.userDisplayProfile2 = profile; break;
                case 3: Properties.Settings.Default.userDisplayProfile3 = profile; break;
                case 4: Properties.Settings.Default.userDisplayProfile4 = profile; break;
                case 5: Properties.Settings.Default.userDisplayProfile5 = profile; break;
            }
        }

        private void LoadUserDisplaySettings (int userNum)
        {
            bool[] fields = ParseUserDisplayProfile(GetUserDisplayProfileSetting(userNum));
            if (fields != null)
                ApplyUserDisplayMenus(fields);
        }

        private void SaveUserDisplaySettings (int userNum)
        {
            bool[] fields = ReadUserDisplayMenus();
            SetUserDisplayProfileSetting(userNum, BuildUserDisplayProfile(fields));
            if (userNum >= 1 && userNum <= 5)
                _sessionDisplayByUser[userNum] = fields;
        }

        private void CaptureSessionUserDisplay (int userNum)
        {
            if (userNum < 1 || userNum > 5) return;
            _sessionDisplayByUser[userNum] = ReadUserDisplayMenus();
        }

        private void RestoreSessionUserDisplay (int userNum)
        {
            if (userNum < 1 || userNum > 5) return;
            if (_sessionDisplayByUser[userNum] != null)
                ApplyUserDisplayMenus(_sessionDisplayByUser[userNum]);
            else
                LoadUserDisplaySettings(userNum);
        }

        private static int GetStartIdSetting (int userNum)
        {
            switch (userNum)
            {
                case 1: return Properties.Settings.Default.startId1;
                case 2: return Properties.Settings.Default.startId2;
                case 3: return Properties.Settings.Default.startId3;
                case 4: return Properties.Settings.Default.startId4;
                case 5: return Properties.Settings.Default.startId5;
                default: return 0;
            }
        }

        private static void SetStartIdSetting (int userNum, int idNum)
        {
            switch (userNum)
            {
                case 1: Properties.Settings.Default.startId1 = idNum; break;
                case 2: Properties.Settings.Default.startId2 = idNum; break;
                case 3: Properties.Settings.Default.startId3 = idNum; break;
                case 4: Properties.Settings.Default.startId4 = idNum; break;
                case 5: Properties.Settings.Default.startId5 = idNum; break;
            }
        }

        private void RestorePageSizeFromSettings ()
        {
            int size = Properties.Settings.Default.pageSize;
            decimal min = numberUpDown.Minimum;
            decimal max = numberUpDown.Maximum;
            if (size < (int)min) size = (int)min;
            if (size > (int)max) size = (int)max;
            numberUpDown.Value = size;
        }

        private void RestoreBindingPositionForUser (int userNum)
        {
            if (!DataBaseExists || swedishBindingSource.Count == 0) return;
            int idNum = GetStartIdSetting(userNum);
            int pos = 0;
            if (idNum > 0)
            {
                int found = BindingPositionForIdNum(idNum);
                if (found >= 0) pos = found;
            }
            swedishBindingSource.Position = pos;
        }

        private void SaveCurrentUserIndexToSettings ()
        {
            int? id = CurrentIdNum();
            SetStartIdSetting(_currentUserNum, id.HasValue ? id.Value : 0);
        }

        private void SaveShutdownState ()
        {
            Properties.Settings.Default.lastUser = _currentUserNum;
            SaveCurrentUserIndexToSettings();
            Properties.Settings.Default.pageSize = (int)numberUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void WireUserContextMenus ()
        {
            _userContextMenu = new ContextMenuStrip();
            _persistUserDisplayItem = new ToolStripMenuItem("Persist User[1] Display Choices");
            _persistUserDisplayItem.Click += persistSettingsTSMI_Click;
            _userContextMenu.Items.Add(_persistUserDisplayItem);
            ToolStripMenuItem rename = new ToolStripMenuItem("Change label...");
            rename.Click += changeUserLabelTSMI_Click;
            _userContextMenu.Items.Add(rename);

            ToolStripMenuItem[] userItems = new ToolStripMenuItem[] {
                user1TSMI, user2TSMI, user3TSMI, user4TSMI, user5TSMI
            };
            for (int i = 0; i < userItems.Length; i++)
            {
                userItems[i].Tag = i + 1;
                userItems[i].MouseDown += userItem_CaptionMouseDown;
            }
            ApplyUserMenuCaptionsFromSettings();
        }

        private void UpdatePersistUserDisplayMenuText ()
        {
            int n = _userContextTarget;
            if (n < 1 || n > 5) n = _currentUserNum;
            if (_persistUserDisplayItem != null)
                _persistUserDisplayItem.Text = "Persist User[" + n.ToString() + "] Display Choices";
        }

        private void userItem_CaptionMouseDown (object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right) return;
            ToolStripMenuItem item = (ToolStripMenuItem)sender;
            if (item.Tag == null) return;
            _userContextTarget = (int)item.Tag;
            UpdatePersistUserDisplayMenuText();
            ToolStripDropDown drop = item.Owner as ToolStripDropDown;
            if (drop != null)
                drop.Close(ToolStripDropDownCloseReason.CloseCalled);
            BeginInvoke(new MethodInvoker(delegate
            {
                _userContextMenu.Show(Cursor.Position);
            }));
        }

        private void persistSettingsTSMI_Click (object sender, EventArgs e)
        {
            int n = _userContextTarget;
            if (n < 1 || n > 5) n = _currentUserNum;
            SaveUserDisplaySettings(n);
            Properties.Settings.Default.Save();
        }

        private void changeUserLabelTSMI_Click (object sender, EventArgs e)
        {
            ShowUserLabelDialog(_userContextTarget);
        }

        private void ShowUserLabelDialog (int n)
        {
            if (n < 1 || n > 5) return;
            using (RenameUserCaptionDialog dlg = new RenameUserCaptionDialog(n, GetUserCaptionSuffixForEdit(n)))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                SetUserCaptionSetting(n, dlg.EnteredSuffix);
                Properties.Settings.Default.Save();
                ApplyUserMenuCaptionForIndex(n);
            }
        }

        private static string GetUserCaptionSetting (int n)
        {
            switch (n)
            {
                case 1: return Properties.Settings.Default.userCaption1 ?? "";
                case 2: return Properties.Settings.Default.userCaption2 ?? "";
                case 3: return Properties.Settings.Default.userCaption3 ?? "";
                case 4: return Properties.Settings.Default.userCaption4 ?? "";
                case 5: return Properties.Settings.Default.userCaption5 ?? "";
                default: return "";
            }
        }

        private static void SetUserCaptionSetting (int n, string value)
        {
            string v = value ?? "";
            switch (n)
            {
                case 1: Properties.Settings.Default.userCaption1 = v; break;
                case 2: Properties.Settings.Default.userCaption2 = v; break;
                case 3: Properties.Settings.Default.userCaption3 = v; break;
                case 4: Properties.Settings.Default.userCaption4 = v; break;
                case 5: Properties.Settings.Default.userCaption5 = v; break;
            }
        }

        private static string UserCaptionPrefix (int n)
        {
            return "User " + n.ToString() + " - ";
        }

        private static string NormalizeStoredUserCaptionToSuffix (int n, string raw)
        {
            if (raw == null) raw = "";
            raw = raw.Trim();
            string prefix = UserCaptionPrefix(n);
            if (raw.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                raw = raw.Substring(prefix.Length).Trim();
            if (raw.Length > RenameUserCaptionDialog.MaxSuffixLength)
                raw = raw.Substring(0, RenameUserCaptionDialog.MaxSuffixLength);
            return raw;
        }

        private string GetUserCaptionSuffixForEdit (int n)
        {
            string stored = GetUserCaptionSetting(n);
            if (!string.IsNullOrEmpty(stored))
                return NormalizeStoredUserCaptionToSuffix(n, stored);
            ToolStripMenuItem item = UserMenuItemByIndex(n);
            if (item == null) return "";
            return NormalizeStoredUserCaptionToSuffix(n, item.Text);
        }

        private ToolStripMenuItem UserMenuItemByIndex (int n)
        {
            switch (n)
            {
                case 1: return user1TSMI;
                case 2: return user2TSMI;
                case 3: return user3TSMI;
                case 4: return user4TSMI;
                case 5: return user5TSMI;
                default: return null;
            }
        }

        private void ApplyUserMenuCaptionsFromSettings ()
        {
            for (int i = 1; i <= 5; i++)
                ApplyUserMenuCaptionForIndex(i);
        }

        private void ApplyUserMenuCaptionForIndex (int n)
        {
            ToolStripMenuItem item = UserMenuItemByIndex(n);
            if (item == null) return;
            string stored = GetUserCaptionSetting(n);
            if (string.IsNullOrEmpty(stored)) return;
            string suffix = NormalizeStoredUserCaptionToSuffix(n, stored);
            item.Text = UserCaptionPrefix(n) + suffix;
        }
    }
}
