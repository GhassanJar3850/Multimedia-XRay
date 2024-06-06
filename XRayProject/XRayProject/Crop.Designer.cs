namespace XRayProject
{
    partial class Crop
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Crop));
            TopBar = new Panel();
            button2 = new ReaLTaiizor.Controls.Button();
            AppTitle = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            panel3 = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel3 = new TableLayoutPanel();
            button3 = new ReaLTaiizor.Controls.Button();
            pictureBox1 = new PictureBox();
            tableLayoutPanel2 = new TableLayoutPanel();
            button1 = new ReaLTaiizor.Controls.Button();
            TopBar.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tableLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // TopBar
            // 
            TopBar.BackColor = Color.FromArgb(23, 24, 29);
            TopBar.Controls.Add(button2);
            TopBar.Controls.Add(AppTitle);
            TopBar.Dock = DockStyle.Top;
            TopBar.Location = new Point(0, 0);
            TopBar.Name = "TopBar";
            TopBar.Size = new Size(750, 43);
            TopBar.TabIndex = 1;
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
            button2.Location = new Point(709, 3);
            button2.Name = "button2";
            button2.PressedBorderColor = Color.Transparent;
            button2.PressedColor = Color.Transparent;
            button2.Size = new Size(33, 34);
            button2.TabIndex = 2;
            button2.TextAlignment = StringAlignment.Center;
            button2.Click += button2_Click;
            // 
            // AppTitle
            // 
            AppTitle.BackColor = Color.Transparent;
            AppTitle.Dock = DockStyle.Fill;
            AppTitle.Font = new Font("Microsoft YaHei", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AppTitle.ForeColor = Color.White;
            AppTitle.Location = new Point(0, 0);
            AppTitle.Name = "AppTitle";
            AppTitle.Size = new Size(750, 43);
            AppTitle.TabIndex = 1;
            AppTitle.Text = "Crop";
            AppTitle.TextAlign = ContentAlignment.MiddleCenter;
            AppTitle.MouseDown += AppTitle_MouseDown;
            AppTitle.MouseMove += AppTitle_MouseMove;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(23, 24, 29);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 745);
            panel1.Name = "panel1";
            panel1.Size = new Size(750, 5);
            panel1.TabIndex = 4;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(23, 24, 29);
            panel2.Dock = DockStyle.Right;
            panel2.Location = new Point(745, 43);
            panel2.Name = "panel2";
            panel2.Size = new Size(5, 702);
            panel2.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(23, 24, 29);
            panel3.Dock = DockStyle.Left;
            panel3.Location = new Point(0, 43);
            panel3.Name = "panel3";
            panel3.Size = new Size(5, 702);
            panel3.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.Transparent;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(tableLayoutPanel3, 0, 3);
            tableLayoutPanel1.Controls.Add(pictureBox1, 0, 1);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(5, 43);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.502656F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 62.49578F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.4989033F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.502656F));
            tableLayoutPanel1.Size = new Size(740, 702);
            tableLayoutPanel1.TabIndex = 5;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 3;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel3.Controls.Add(button3, 1, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(3, 615);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100.000008F));
            tableLayoutPanel3.Size = new Size(734, 84);
            tableLayoutPanel3.TabIndex = 3;
            // 
            // button3
            // 
            button3.BackColor = Color.Transparent;
            button3.BorderColor = Color.FromArgb(23, 24, 29);
            button3.Dock = DockStyle.Fill;
            button3.EnteredBorderColor = Color.LightSlateGray;
            button3.EnteredColor = Color.FromArgb(23, 24, 29);
            button3.Font = new Font("Microsoft YaHei", 11.25F, FontStyle.Bold);
            button3.Image = null;
            button3.ImageAlign = ContentAlignment.MiddleLeft;
            button3.InactiveColor = Color.FromArgb(23, 24, 29);
            button3.Location = new Point(264, 10);
            button3.Margin = new Padding(20, 10, 20, 20);
            button3.Name = "button3";
            button3.PressedBorderColor = Color.LightSlateGray;
            button3.PressedColor = Color.LightSlateGray;
            button3.Size = new Size(204, 54);
            button3.TabIndex = 2;
            button3.Text = "Cancel";
            button3.TextAlignment = StringAlignment.Center;
            button3.Click += button3_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Location = new Point(3, 90);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(734, 432);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Paint += pictureBox1_Paint;
            pictureBox1.MouseDown += pictureBox1_MouseDown;
            pictureBox1.MouseMove += pictureBox1_MouseMove;
            pictureBox1.MouseUp += pictureBox1_MouseUp;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 3;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel2.Controls.Add(button1, 1, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 528);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100.000008F));
            tableLayoutPanel2.Size = new Size(734, 81);
            tableLayoutPanel2.TabIndex = 2;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.BorderColor = Color.FromArgb(23, 24, 29);
            button1.Dock = DockStyle.Fill;
            button1.EnteredBorderColor = Color.LightSlateGray;
            button1.EnteredColor = Color.FromArgb(23, 24, 29);
            button1.Font = new Font("Microsoft YaHei", 11.25F, FontStyle.Bold);
            button1.Image = null;
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.InactiveColor = Color.FromArgb(23, 24, 29);
            button1.Location = new Point(264, 20);
            button1.Margin = new Padding(20, 20, 20, 10);
            button1.Name = "button1";
            button1.PressedBorderColor = Color.LightSlateGray;
            button1.PressedColor = Color.LightSlateGray;
            button1.Size = new Size(204, 51);
            button1.TabIndex = 2;
            button1.Text = "Crop";
            button1.TextAlignment = StringAlignment.Center;
            button1.Click += button1_Click;
            // 
            // Crop
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(750, 750);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(TopBar);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimumSize = new Size(500, 500);
            Name = "Crop";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Crop";
            TopBar.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tableLayoutPanel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel TopBar;
        private Label AppTitle;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private TableLayoutPanel tableLayoutPanel1;
        public PictureBox pictureBox1;
        private TableLayoutPanel tableLayoutPanel2;
        private ReaLTaiizor.Controls.Button button1;
        private TableLayoutPanel tableLayoutPanel3;
        private ReaLTaiizor.Controls.Button button3;
        private ReaLTaiizor.Controls.Button button2;
    }
}