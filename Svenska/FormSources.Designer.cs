namespace Svenska
{
    partial class FormSources
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose (bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent ()
        {
            this.hintLabel = new System.Windows.Forms.Label();
            this.photosLabel = new System.Windows.Forms.Label();
            this.myPhotosLabel = new System.Windows.Forms.Label();
            this.photosBox = new System.Windows.Forms.TextBox();
            this.myPhotosBox = new System.Windows.Forms.TextBox();
            this.photosBrowse = new System.Windows.Forms.Button();
            this.myPhotosBrowse = new System.Windows.Forms.Button();
            this.okButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // hintLabel
            // 
            this.hintLabel.Location = new System.Drawing.Point(12, 10);
            this.hintLabel.Name = "hintLabel";
            this.hintLabel.Size = new System.Drawing.Size(676, 32);
            this.hintLabel.TabIndex = 0;
            this.hintLabel.Text = "Svenska uses only these folders for pictures. My Photos is preferred when the same name is in both.";
            // 
            // photosLabel
            // 
            this.photosLabel.AutoSize = true;
            this.photosLabel.Location = new System.Drawing.Point(12, 52);
            this.photosLabel.Name = "photosLabel";
            this.photosLabel.Size = new System.Drawing.Size(49, 13);
            this.photosLabel.TabIndex = 1;
            this.photosLabel.Text = "Photos:";
            // 
            // myPhotosLabel
            // 
            this.myPhotosLabel.AutoSize = true;
            this.myPhotosLabel.Location = new System.Drawing.Point(12, 86);
            this.myPhotosLabel.Name = "myPhotosLabel";
            this.myPhotosLabel.Size = new System.Drawing.Size(64, 13);
            this.myPhotosLabel.TabIndex = 2;
            this.myPhotosLabel.Text = "My Photos:";
            // 
            // photosBox
            // 
            this.photosBox.Location = new System.Drawing.Point(100, 48);
            this.photosBox.Name = "photosBox";
            this.photosBox.Size = new System.Drawing.Size(500, 20);
            this.photosBox.TabIndex = 3;
            // 
            // myPhotosBox
            // 
            this.myPhotosBox.Location = new System.Drawing.Point(100, 82);
            this.myPhotosBox.Name = "myPhotosBox";
            this.myPhotosBox.Size = new System.Drawing.Size(500, 20);
            this.myPhotosBox.TabIndex = 4;
            // 
            // photosBrowse
            // 
            this.photosBrowse.Location = new System.Drawing.Point(608, 46);
            this.photosBrowse.Name = "photosBrowse";
            this.photosBrowse.Size = new System.Drawing.Size(80, 23);
            this.photosBrowse.TabIndex = 5;
            this.photosBrowse.Text = "Browse...";
            this.photosBrowse.UseVisualStyleBackColor = true;
            this.photosBrowse.Click += new System.EventHandler(this.photosBrowse_Click);
            // 
            // myPhotosBrowse
            // 
            this.myPhotosBrowse.Location = new System.Drawing.Point(608, 80);
            this.myPhotosBrowse.Name = "myPhotosBrowse";
            this.myPhotosBrowse.Size = new System.Drawing.Size(80, 23);
            this.myPhotosBrowse.TabIndex = 6;
            this.myPhotosBrowse.Text = "Browse...";
            this.myPhotosBrowse.UseVisualStyleBackColor = true;
            this.myPhotosBrowse.Click += new System.EventHandler(this.myPhotosBrowse_Click);
            // 
            // okButton
            // 
            this.okButton.Location = new System.Drawing.Point(532, 120);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(75, 23);
            this.okButton.TabIndex = 7;
            this.okButton.Text = "OK";
            this.okButton.UseVisualStyleBackColor = true;
            this.okButton.Click += new System.EventHandler(this.okButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(613, 120);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(75, 23);
            this.cancelButton.TabIndex = 8;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.UseVisualStyleBackColor = true;
            // 
            // FormSources
            // 
            this.AcceptButton = this.okButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(700, 160);
            this.Controls.Add(this.hintLabel);
            this.Controls.Add(this.photosLabel);
            this.Controls.Add(this.myPhotosLabel);
            this.Controls.Add(this.photosBox);
            this.Controls.Add(this.myPhotosBox);
            this.Controls.Add(this.photosBrowse);
            this.Controls.Add(this.myPhotosBrowse);
            this.Controls.Add(this.okButton);
            this.Controls.Add(this.cancelButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormSources";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Photo Sources";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label hintLabel;
        private System.Windows.Forms.Label photosLabel;
        private System.Windows.Forms.Label myPhotosLabel;
        private System.Windows.Forms.TextBox photosBox;
        private System.Windows.Forms.TextBox myPhotosBox;
        private System.Windows.Forms.Button photosBrowse;
        private System.Windows.Forms.Button myPhotosBrowse;
        private System.Windows.Forms.Button okButton;
        private System.Windows.Forms.Button cancelButton;
    }
}
