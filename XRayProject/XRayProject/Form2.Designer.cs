namespace XRayProject {
    partial class Form2 {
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
            this.components = new System.ComponentModel.Container();
            this.TopBar = new System.Windows.Forms.Panel();
            this.DrawerButton = new System.Windows.Forms.PictureBox();
            this.metroControlBox1 = new ReaLTaiizor.Controls.MetroControlBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Drawer = new System.Windows.Forms.FlowLayoutPanel();
            this.AddImagePanel = new System.Windows.Forms.Panel();
            this.AddImage = new System.Windows.Forms.Button();
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.PicturePanel = new System.Windows.Forms.Panel();
            this.drawerAnimationTimer = new System.Windows.Forms.Timer(this.components);
            this.TopBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DrawerButton)).BeginInit();
            this.Drawer.SuspendLayout();
            this.AddImagePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.PicturePanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // TopBar
            // 
            this.TopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(29)))));
            this.TopBar.Controls.Add(this.DrawerButton);
            this.TopBar.Controls.Add(this.metroControlBox1);
            this.TopBar.Controls.Add(this.label1);
            this.TopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.TopBar.Location = new System.Drawing.Point(0, 0);
            this.TopBar.Name = "TopBar";
            this.TopBar.Size = new System.Drawing.Size(854, 43);
            this.TopBar.TabIndex = 0;
            this.TopBar.Paint += new System.Windows.Forms.PaintEventHandler(this.TopBar_Paint);
            this.TopBar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TopBar_MouseDown);
            this.TopBar.MouseMove += new System.Windows.Forms.MouseEventHandler(this.TopBar_MouseMove);
            // 
            // DrawerButton
            // 
            this.DrawerButton.Image = global::XRayProject.Properties.Resources.List;
            this.DrawerButton.Location = new System.Drawing.Point(17, 9);
            this.DrawerButton.Name = "DrawerButton";
            this.DrawerButton.Size = new System.Drawing.Size(25, 25);
            this.DrawerButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.DrawerButton.TabIndex = 3;
            this.DrawerButton.TabStop = false;
            this.DrawerButton.Click += new System.EventHandler(this.drawerButton_Click);
            // 
            // metroControlBox1
            // 
            this.metroControlBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.metroControlBox1.CloseHoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.metroControlBox1.CloseHoverForeColor = System.Drawing.Color.White;
            this.metroControlBox1.CloseNormalForeColor = System.Drawing.Color.Gray;
            this.metroControlBox1.DefaultLocation = ReaLTaiizor.Enum.Metro.LocationType.Normal;
            this.metroControlBox1.DisabledForeColor = System.Drawing.Color.DimGray;
            this.metroControlBox1.IsDerivedStyle = true;
            this.metroControlBox1.Location = new System.Drawing.Point(754, 5);
            this.metroControlBox1.MaximizeBox = true;
            this.metroControlBox1.MaximizeHoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.metroControlBox1.MaximizeHoverForeColor = System.Drawing.Color.Gray;
            this.metroControlBox1.MaximizeNormalForeColor = System.Drawing.Color.Gray;
            this.metroControlBox1.MinimizeBox = true;
            this.metroControlBox1.MinimizeHoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.metroControlBox1.MinimizeHoverForeColor = System.Drawing.Color.Gray;
            this.metroControlBox1.MinimizeNormalForeColor = System.Drawing.Color.Gray;
            this.metroControlBox1.Name = "metroControlBox1";
            this.metroControlBox1.Size = new System.Drawing.Size(100, 25);
            this.metroControlBox1.Style = ReaLTaiizor.Enum.Metro.Style.Light;
            this.metroControlBox1.StyleManager = null;
            this.metroControlBox1.TabIndex = 2;
            this.metroControlBox1.Text = "metroControlBox1";
            this.metroControlBox1.ThemeAuthor = "Taiizor";
            this.metroControlBox1.ThemeName = "MetroLight";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(354, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 28);
            this.label1.TabIndex = 1;
            this.label1.Text = "XRay-Cast";
            // 
            // Drawer
            // 
            this.Drawer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(29)))));
            this.Drawer.Controls.Add(this.AddImagePanel);
            this.Drawer.Dock = System.Windows.Forms.DockStyle.Left;
            this.Drawer.Location = new System.Drawing.Point(0, 43);
            this.Drawer.Name = "Drawer";
            this.Drawer.Size = new System.Drawing.Size(217, 488);
            this.Drawer.TabIndex = 1;
            this.Drawer.Paint += new System.Windows.Forms.PaintEventHandler(this.flowLayoutPanel1_Paint);
            // 
            // AddImagePanel
            // 
            this.AddImagePanel.Controls.Add(this.AddImage);
            this.AddImagePanel.Location = new System.Drawing.Point(3, 3);
            this.AddImagePanel.Name = "AddImagePanel";
            this.AddImagePanel.Size = new System.Drawing.Size(214, 59);
            this.AddImagePanel.TabIndex = 3;
            this.AddImagePanel.Paint += new System.Windows.Forms.PaintEventHandler(this.AddImagePanel_Paint);
            // 
            // AddImage
            // 
            this.AddImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(29)))));
            this.AddImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.AddImage.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddImage.ForeColor = System.Drawing.Color.White;
            this.AddImage.Image = global::XRayProject.Properties.Resources._2661440;
            this.AddImage.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.AddImage.Location = new System.Drawing.Point(-4, -7);
            this.AddImage.Name = "AddImage";
            this.AddImage.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.AddImage.Size = new System.Drawing.Size(242, 70);
            this.AddImage.TabIndex = 2;
            this.AddImage.Text = "Add Image";
            this.AddImage.UseVisualStyleBackColor = false;
            this.AddImage.Click += new System.EventHandler(this.AddImage_Click);
            // 
            // pictureBox
            // 
            this.pictureBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox.Image = global::XRayProject.Properties.Resources.imagePlaceHolder;
            this.pictureBox.InitialImage = global::XRayProject.Properties.Resources.imagePlaceHolder;
            this.pictureBox.Location = new System.Drawing.Point(0, 0);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new System.Drawing.Size(416, 416);
            this.pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox.TabIndex = 4;
            this.pictureBox.TabStop = false;
            this.pictureBox.DragDrop += new System.Windows.Forms.DragEventHandler(this.pictureBox_DragDrop);
            this.pictureBox.DragEnter += new System.Windows.Forms.DragEventHandler(this.pictureBox_DragEnter);
            this.pictureBox.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox_Paint);
            this.pictureBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBox_MouseDown);
            this.pictureBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pictureBox_MouseMove);
            // 
            // PicturePanel
            // 
            this.PicturePanel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.PicturePanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.PicturePanel.Controls.Add(this.pictureBox);
            this.PicturePanel.Location = new System.Drawing.Point(321, 62);
            this.PicturePanel.Name = "PicturePanel";
            this.PicturePanel.Size = new System.Drawing.Size(416, 416);
            this.PicturePanel.TabIndex = 5;
            // 
            // drawerAnimationTimer
            // 
            this.drawerAnimationTimer.Interval = 10;
            this.drawerAnimationTimer.Tick += new System.EventHandler(this.drawerAnimationTimer_Tick);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(854, 531);
            this.Controls.Add(this.Drawer);
            this.Controls.Add(this.TopBar);
            this.Controls.Add(this.PicturePanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form2";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.TopBar.ResumeLayout(false);
            this.TopBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DrawerButton)).EndInit();
            this.Drawer.ResumeLayout(false);
            this.AddImagePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.PicturePanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Panel TopBar;
        private Label label1;
        private FlowLayoutPanel Drawer;
        private Button AddImage;
        private Panel AddImagePanel;
        private PictureBox pictureBox;
        private ReaLTaiizor.Controls.MetroControlBox metroControlBox1;
        private Panel PicturePanel;
        private PictureBox DrawerButton;
        private System.Windows.Forms.Timer drawerAnimationTimer;
    }
}