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
            DefaultWindowControls = new ReaLTaiizor.Controls.MetroControlBox();
            TopBar = new Panel();
            metroControlBox1 = new ReaLTaiizor.Controls.MetroControlBox();
            AppTitle = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            panel3 = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            pictureBox1 = new PictureBox();
            TopBar.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // DefaultWindowControls
            // 
            DefaultWindowControls.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            DefaultWindowControls.CloseHoverBackColor = Color.FromArgb(183, 40, 40);
            DefaultWindowControls.CloseHoverForeColor = Color.White;
            DefaultWindowControls.CloseNormalForeColor = Color.Gray;
            DefaultWindowControls.DefaultLocation = ReaLTaiizor.Enum.Metro.LocationType.Normal;
            DefaultWindowControls.DisabledForeColor = Color.DimGray;
            DefaultWindowControls.IsDerivedStyle = true;
            DefaultWindowControls.Location = new Point(1385, 7);
            DefaultWindowControls.MaximizeBox = true;
            DefaultWindowControls.MaximizeHoverBackColor = Color.FromArgb(238, 238, 238);
            DefaultWindowControls.MaximizeHoverForeColor = Color.Gray;
            DefaultWindowControls.MaximizeNormalForeColor = Color.Gray;
            DefaultWindowControls.MinimizeBox = true;
            DefaultWindowControls.MinimizeHoverBackColor = Color.FromArgb(238, 238, 238);
            DefaultWindowControls.MinimizeHoverForeColor = Color.Gray;
            DefaultWindowControls.MinimizeNormalForeColor = Color.Gray;
            DefaultWindowControls.Name = "DefaultWindowControls";
            DefaultWindowControls.Size = new Size(100, 25);
            DefaultWindowControls.Style = ReaLTaiizor.Enum.Metro.Style.Light;
            DefaultWindowControls.StyleManager = null;
            DefaultWindowControls.TabIndex = 2;
            DefaultWindowControls.Text = "metroControlBox1";
            DefaultWindowControls.ThemeAuthor = "Taiizor";
            DefaultWindowControls.ThemeName = "MetroLight";
            // 
            // TopBar
            // 
            TopBar.BackColor = Color.FromArgb(23, 24, 29);
            TopBar.Controls.Add(metroControlBox1);
            TopBar.Controls.Add(DefaultWindowControls);
            TopBar.Controls.Add(AppTitle);
            TopBar.Dock = DockStyle.Top;
            TopBar.Location = new Point(0, 0);
            TopBar.Name = "TopBar";
            TopBar.Size = new Size(750, 43);
            TopBar.TabIndex = 1;
            // 
            // metroControlBox1
            // 
            metroControlBox1.CloseHoverBackColor = Color.FromArgb(183, 40, 40);
            metroControlBox1.CloseHoverForeColor = Color.White;
            metroControlBox1.CloseNormalForeColor = Color.Gray;
            metroControlBox1.DefaultLocation = ReaLTaiizor.Enum.Metro.LocationType.Normal;
            metroControlBox1.DisabledForeColor = Color.DimGray;
            metroControlBox1.Dock = DockStyle.Right;
            metroControlBox1.IsDerivedStyle = true;
            metroControlBox1.Location = new Point(650, 0);
            metroControlBox1.MaximizeBox = true;
            metroControlBox1.MaximizeHoverBackColor = Color.FromArgb(238, 238, 238);
            metroControlBox1.MaximizeHoverForeColor = Color.Gray;
            metroControlBox1.MaximizeNormalForeColor = Color.Gray;
            metroControlBox1.MinimizeBox = true;
            metroControlBox1.MinimizeHoverBackColor = Color.FromArgb(238, 238, 238);
            metroControlBox1.MinimizeHoverForeColor = Color.Gray;
            metroControlBox1.MinimizeNormalForeColor = Color.Gray;
            metroControlBox1.Name = "metroControlBox1";
            metroControlBox1.Size = new Size(100, 25);
            metroControlBox1.Style = ReaLTaiizor.Enum.Metro.Style.Light;
            metroControlBox1.StyleManager = null;
            metroControlBox1.TabIndex = 3;
            metroControlBox1.Text = "metroControlBox1";
            metroControlBox1.ThemeAuthor = "Taiizor";
            metroControlBox1.ThemeName = "MetroLight";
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
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(pictureBox1, 0, 1);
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
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Location = new Point(3, 90);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(734, 432);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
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
            MinimumSize = new Size(500, 500);
            Name = "Crop";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Crop";
            TopBar.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MetroControlBox DefaultWindowControls;
        private Panel TopBar;
        private Label AppTitle;
        private ReaLTaiizor.Controls.MetroControlBox metroControlBox1;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private TableLayoutPanel tableLayoutPanel1;
        public PictureBox pictureBox1;
    }
}