namespace XRayProject {
    partial class TextOnImageDialog {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.TextOnImageBox = new System.Windows.Forms.TextBox();
            this.CancelButton = new System.Windows.Forms.Label();
            this.SubmitButton = new System.Windows.Forms.Label();
            this.Title = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // TextOnImageBox
            // 
            this.TextOnImageBox.BackColor = System.Drawing.Color.DarkSlateGray;
            this.TextOnImageBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TextOnImageBox.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.TextOnImageBox.ForeColor = System.Drawing.Color.White;
            this.TextOnImageBox.Location = new System.Drawing.Point(23, 47);
            this.TextOnImageBox.Multiline = true;
            this.TextOnImageBox.Name = "TextOnImageBox";
            this.TextOnImageBox.Size = new System.Drawing.Size(260, 62);
            this.TextOnImageBox.TabIndex = 0;
            this.TextOnImageBox.TextChanged += new System.EventHandler(this.TextOnImageBox_TextChanged);
            // 
            // CancelButton
            // 
            this.CancelButton.AutoSize = true;
            this.CancelButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(28)))), ((int)(((byte)(33)))));
            this.CancelButton.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.CancelButton.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CancelButton.ForeColor = System.Drawing.Color.White;
            this.CancelButton.Location = new System.Drawing.Point(58, 124);
            this.CancelButton.Name = "CancelButton";
            this.CancelButton.Size = new System.Drawing.Size(63, 23);
            this.CancelButton.TabIndex = 1;
            this.CancelButton.Text = "Cancel";
            this.CancelButton.Click += new System.EventHandler(this.CancelButton_click);
            // 
            // SubmitButton
            // 
            this.SubmitButton.AutoSize = true;
            this.SubmitButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(28)))), ((int)(((byte)(33)))));
            this.SubmitButton.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.SubmitButton.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SubmitButton.ForeColor = System.Drawing.Color.White;
            this.SubmitButton.Location = new System.Drawing.Point(182, 124);
            this.SubmitButton.Name = "SubmitButton";
            this.SubmitButton.Size = new System.Drawing.Size(66, 23);
            this.SubmitButton.TabIndex = 2;
            this.SubmitButton.Text = "Submit";
            this.SubmitButton.Click += new System.EventHandler(this.SubmitButton_Click);
            // 
            // Title
            // 
            this.Title.AutoSize = true;
            this.Title.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Title.ForeColor = System.Drawing.Color.White;
            this.Title.Location = new System.Drawing.Point(91, 13);
            this.Title.Name = "Title";
            this.Title.Size = new System.Drawing.Size(122, 21);
            this.Title.TabIndex = 3;
            this.Title.Text = "Add Comment";
            this.Title.Click += new System.EventHandler(this.Title_Click);
            // 
            // TextOnImageDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(29)))));
            this.ClientSize = new System.Drawing.Size(306, 163);
            this.Controls.Add(this.Title);
            this.Controls.Add(this.SubmitButton);
            this.Controls.Add(this.CancelButton);
            this.Controls.Add(this.TextOnImageBox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Location = new System.Drawing.Point(200, 200);
            this.Name = "TextOnImageDialog";
            this.Text = "TextOnImageDialog";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private TextBox TextOnImageBox;
        private Label CancelButton;
        private Label SubmitButton;
        private Label Title;
    }
}