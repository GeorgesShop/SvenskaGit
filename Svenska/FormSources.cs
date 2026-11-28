using System;
using System.IO;
using System.Windows.Forms;

namespace Svenska
{
    /// <summary>
    /// Edits the only two folders Svenska searches for pictures: Photos and My Photos.
    /// Defaults are the LesMots folders.
    /// </summary>
    public partial class FormSources : Form
    {
        public FormSources ()
        {
            InitializeComponent();
            photosBox.Text = UserMediaPaths.PhotosSourceDirectory;
            myPhotosBox.Text = UserMediaPaths.MyPhotosSourceDirectory;
        }

        private void photosBrowse_Click (object sender, EventArgs e)
        {
            BrowseInto(photosBox);
        }

        private void myPhotosBrowse_Click (object sender, EventArgs e)
        {
            BrowseInto(myPhotosBox);
        }

        void BrowseInto (TextBox box)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Select the picture folder";
                string current = (box.Text ?? "").Trim();
                if (Directory.Exists(current))
                    dialog.SelectedPath = current;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    box.Text = dialog.SelectedPath;
            }
        }

        private void okButton_Click (object sender, EventArgs e)
        {
            string photos = (photosBox.Text ?? "").Trim();
            string mine = (myPhotosBox.Text ?? "").Trim();
            if (photos.Length == 0 || mine.Length == 0)
            {
                MessageBox.Show(this, "Enter both a Photos folder and a My Photos folder.",
                    "Photo Sources", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Directory.Exists(photos))
            {
                MessageBox.Show(this, "The Photos folder was not found.",
                    "Photo Sources", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Directory.Exists(mine))
            {
                MessageBox.Show(this, "The My Photos folder was not found.",
                    "Photo Sources", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            UserMediaPaths.SetPhotoSources(photos, mine);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
