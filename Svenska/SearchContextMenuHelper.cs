using System;
using System.Windows.Forms;

namespace Svenska
{
    internal static class SearchContextMenuHelper
    {
        public const string MatchWholeWordName = "searchMatchWholeWord";
        public const string FromRootOnlyName = "searchFromRootOnly";
        public const string IncludeSpacesName = "searchIncludeSpaces";
        public const string IncludeDashesName = "searchIncludeDashes";
        public const string IgnoreUmlautsName = "searchIgnoreUmlauts";
        public const string EndSearchReturnName = "endSearchReturn";
        public const string EndSearchResetIndexName = "endSearchResetIndex";
        public const string EndSearchSeparatorName = "endSearchSeparator";

        /// <summary>
        /// Search options / End Search live on the Search button only (not entryBox).
        /// </summary>
        public static void Attach(
            Button searchButton,
            SwedishSearchOptions options,
            Action syncMenus,
            EventHandler endSearchReturnClick,
            EventHandler endSearchResetIndexClick,
            out ContextMenuStrip buttonMenu)
        {
            buttonMenu = new ContextMenuStrip();
            ToolStripMenuItem endReturn = new ToolStripMenuItem("End Search and Return");
            endReturn.Name = EndSearchReturnName;
            endReturn.Click += endSearchReturnClick;
            buttonMenu.Items.Add(endReturn);

            ToolStripMenuItem endReset = new ToolStripMenuItem("End Search and Reset Index");
            endReset.Name = EndSearchResetIndexName;
            endReset.Click += endSearchResetIndexClick;
            buttonMenu.Items.Add(endReset);

            ToolStripSeparator endSep = new ToolStripSeparator();
            endSep.Name = EndSearchSeparatorName;
            buttonMenu.Items.Add(endSep);

            AddOptionItems(buttonMenu, options, syncMenus);
            searchButton.ContextMenuStrip = buttonMenu;

            syncMenus();
        }

        public static void SyncMenus(ContextMenuStrip buttonMenu, SwedishSearchOptions options)
        {
            SyncOptionChecks(buttonMenu, options);
        }

        public static void UpdateEndSearchVisibility(ContextMenuStrip buttonMenu, bool searchActive)
        {
            if (buttonMenu == null) return;
            SetItemVisible(buttonMenu, EndSearchReturnName, searchActive);
            SetItemVisible(buttonMenu, EndSearchResetIndexName, searchActive);
            SetItemVisible(buttonMenu, EndSearchSeparatorName, searchActive);
        }

        private static void AddOptionItems(ContextMenuStrip menu, SwedishSearchOptions options, Action syncMenus)
        {
            menu.Items.Add(CreateToggleItem("Match whole word only", MatchWholeWordName, value =>
            {
                options.MatchWholeWord = value;
                if (value) options.FromRootOnly = true;
                syncMenus();
            }));

            ToolStripMenuItem fromRootOnly = new ToolStripMenuItem("Search from Root only");
            fromRootOnly.Name = FromRootOnlyName;
            fromRootOnly.CheckOnClick = true;
            fromRootOnly.Click += delegate
            {
                if (options.MatchWholeWord && !fromRootOnly.Checked)
                {
                    fromRootOnly.Checked = true;
                    syncMenus();
                    return;
                }
                options.FromRootOnly = fromRootOnly.Checked;
                syncMenus();
            };
            menu.Items.Add(fromRootOnly);

            menu.Items.Add(CreateToggleItem("Include Spaces", IncludeSpacesName, value =>
            {
                options.IncludeSpaces = value;
                syncMenus();
            }));
            menu.Items.Add(CreateToggleItem("Include Dashes", IncludeDashesName, value =>
            {
                options.IncludeDashes = value;
                syncMenus();
            }));
            menu.Items.Add(CreateToggleItem("Ignore Umlauts", IgnoreUmlautsName, value =>
            {
                options.IgnoreUmlauts = value;
                syncMenus();
            }));
        }

        private static ToolStripMenuItem CreateToggleItem(string text, string name, Action<bool> setter)
        {
            ToolStripMenuItem item = new ToolStripMenuItem(text);
            item.Name = name;
            item.CheckOnClick = true;
            item.Click += delegate
            {
                setter(item.Checked);
            };
            return item;
        }

        private static void SyncOptionChecks(ContextMenuStrip menu, SwedishSearchOptions options)
        {
            if (menu == null) return;
            SetChecked(menu, MatchWholeWordName, options.MatchWholeWord);
            SetChecked(menu, FromRootOnlyName, options.FromRootOnly);
            SetEnabled(menu, FromRootOnlyName, !options.MatchWholeWord);
            SetChecked(menu, IncludeSpacesName, options.IncludeSpaces);
            SetChecked(menu, IncludeDashesName, options.IncludeDashes);
            SetChecked(menu, IgnoreUmlautsName, options.IgnoreUmlauts);
            SetEnabled(menu, IgnoreUmlautsName, options.UmlautChoicesEnabled);
            SetItemVisible(menu, IgnoreUmlautsName, options.UmlautChoicesEnabled);
        }

        public static void SetUmlautChoicesEnabled(ContextMenuStrip menu, bool enabled)
        {
            SetEnabled(menu, IgnoreUmlautsName, enabled);
            SetItemVisible(menu, IgnoreUmlautsName, enabled);
        }

        private static void SetChecked(ContextMenuStrip menu, string name, bool value)
        {
            ToolStripMenuItem item = FindMenuItem(menu, name);
            if (item != null) item.Checked = value;
        }

        private static void SetEnabled(ContextMenuStrip menu, string name, bool value)
        {
            ToolStripItem item = FindItem(menu, name);
            if (item != null) item.Enabled = value;
        }

        private static void SetItemVisible(ContextMenuStrip menu, string name, bool visible)
        {
            ToolStripItem item = FindItem(menu, name);
            if (item != null) item.Visible = visible;
        }

        private static ToolStripMenuItem FindMenuItem(ContextMenuStrip menu, string name)
        {
            return FindItem(menu, name) as ToolStripMenuItem;
        }

        private static ToolStripItem FindItem(ContextMenuStrip menu, string name)
        {
            if (menu == null) return null;
            foreach (ToolStripItem item in menu.Items)
            {
                if (item.Name == name)
                    return item;
            }
            return null;
        }
    }
}
