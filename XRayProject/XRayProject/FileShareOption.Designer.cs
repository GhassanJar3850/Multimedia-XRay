namespace XRayProject
{
    partial class FileShareOption
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FileShareOption));
            CompressFile = new Label();
            VoiceShareButton = new Label();
            PhotoShare = new Label();
            Title = new Label();
            button2 = new ReaLTaiizor.Controls.Button();
            SuspendLayout();
            // 
            // CompressFile
            // 
            CompressFile.AutoSize = true;
            CompressFile.BackColor = Color.FromArgb(27, 28, 33);
            CompressFile.BorderStyle = BorderStyle.FixedSingle;
            CompressFile.Font = new Font("Microsoft YaHei", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CompressFile.ForeColor = Color.White;
            CompressFile.Location = new Point(197, 127);
            CompressFile.Name = "CompressFile";
            CompressFile.Size = new Size(118, 23);
            CompressFile.TabIndex = 11;
            CompressFile.Text = "Compress File";
            CompressFile.Click += CompressFile_Click;
            // 
            // VoiceShareButton
            // 
            VoiceShareButton.AutoSize = true;
            VoiceShareButton.BackColor = Color.FromArgb(27, 28, 33);
            VoiceShareButton.BorderStyle = BorderStyle.FixedSingle;
            VoiceShareButton.Font = new Font("Microsoft YaHei", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            VoiceShareButton.ForeColor = Color.White;
            VoiceShareButton.Location = new Point(331, 127);
            VoiceShareButton.Name = "VoiceShareButton";
            VoiceShareButton.Size = new Size(54, 23);
            VoiceShareButton.TabIndex = 10;
            VoiceShareButton.Text = "Voice";
            VoiceShareButton.Click += VoiceShareButton_Click;
            // 
            // PhotoShare
            // 
            PhotoShare.AutoSize = true;
            PhotoShare.BackColor = Color.FromArgb(27, 28, 33);
            PhotoShare.BorderStyle = BorderStyle.FixedSingle;
            PhotoShare.Font = new Font("Microsoft YaHei", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PhotoShare.ForeColor = Color.White;
            PhotoShare.Location = new Point(119, 127);
            PhotoShare.Name = "PhotoShare";
            PhotoShare.Size = new Size(58, 23);
            PhotoShare.TabIndex = 9;
            PhotoShare.Text = "Photo";
            PhotoShare.Click += PhotoShare_Click;
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.Font = new Font("Microsoft YaHei", 14F);
            Title.ForeColor = Color.White;
            Title.Location = new Point(158, 48);
            Title.Name = "Title";
            Title.Size = new Size(179, 25);
            Title.TabIndex = 8;
            Title.Text = "Choose an Option";
            // 
            // button2
            // 
            button2.BackColor = Color.Transparent;
            button2.BackgroundImage = (Image)resources.GetObject("button2.BackgroundImage");
            button2.BackgroundImageLayout = ImageLayout.Zoom;
            button2.BorderColor = Color.Transparent;
            button2.EnteredBorderColor = Color.Transparent;
            button2.EnteredColor = Color.Transparent;
            button2.Font = new Font("Microsoft Sans Serif", 12F);
            button2.Image = null;
            button2.ImageAlign = ContentAlignment.MiddleLeft;
            button2.InactiveColor = Color.Transparent;
            button2.Location = new Point(470, 12);
            button2.Name = "button2";
            button2.PressedBorderColor = Color.Transparent;
            button2.PressedColor = Color.Transparent;
            button2.Size = new Size(18, 20);
            button2.TabIndex = 12;
            button2.TextAlignment = StringAlignment.Center;
            button2.Click += button2_Click;
            // 
            // FileShareOption
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(23, 24, 29);
            ClientSize = new Size(500, 200);
            Controls.Add(button2);
            Controls.Add(CompressFile);
            Controls.Add(VoiceShareButton);
            Controls.Add(PhotoShare);
            Controls.Add(Title);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FileShareOption";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FileShareOption";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label CompressFile;
        private Label VoiceShareButton;
        private Label PhotoShare;
        private Label Title;
        private ReaLTaiizor.Controls.Button button2;
    }
}