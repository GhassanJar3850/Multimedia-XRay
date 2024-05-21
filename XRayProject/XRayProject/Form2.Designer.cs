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
            this.DefaultWindowControls = new ReaLTaiizor.Controls.MetroControlBox();
            this.AppTitle = new System.Windows.Forms.Label();
            this.Drawer = new System.Windows.Forms.FlowLayoutPanel();
            this.AddImagePanel = new System.Windows.Forms.Panel();
            this.AddImage = new System.Windows.Forms.Button();
            this.Search = new System.Windows.Forms.Panel();
            this.SearchTab = new System.Windows.Forms.Button();
            this.Editing = new System.Windows.Forms.Panel();
            this.EditingMenu = new System.Windows.Forms.Button();
            this.Saving = new System.Windows.Forms.Panel();
            this.SavingButton = new System.Windows.Forms.Button();
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.PicturePanel = new System.Windows.Forms.Panel();
            this.ControlsGroup = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.UndoButton = new System.Windows.Forms.PictureBox();
            this.AddNoteButton = new System.Windows.Forms.PictureBox();
            this.AddVoiceRecordButton = new System.Windows.Forms.PictureBox();
            this.ReportButton = new System.Windows.Forms.PictureBox();
            this.RedoButton = new System.Windows.Forms.PictureBox();
            this.ColorMapTitle = new System.Windows.Forms.Label();
            this.ColorMapComboBox = new System.Windows.Forms.ComboBox();
            this.CMThreshold = new System.Windows.Forms.NumericUpDown();
            this.ThresholdTitle = new System.Windows.Forms.Label();
            this.InvertColorsButton = new System.Windows.Forms.CheckBox();
            this.drawerAnimationTimer = new System.Windows.Forms.Timer(this.components);
            this.MainScreenPanel = new System.Windows.Forms.Panel();
            this.TopBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DrawerButton)).BeginInit();
            this.Drawer.SuspendLayout();
            this.AddImagePanel.SuspendLayout();
            this.Search.SuspendLayout();
            this.Editing.SuspendLayout();
            this.Saving.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.PicturePanel.SuspendLayout();
            this.ControlsGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.UndoButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AddNoteButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AddVoiceRecordButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReportButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RedoButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CMThreshold)).BeginInit();
            this.MainScreenPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // TopBar
            // 
            this.TopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(29)))));
            this.TopBar.Controls.Add(this.DrawerButton);
            this.TopBar.Controls.Add(this.DefaultWindowControls);
            this.TopBar.Controls.Add(this.AppTitle);
            this.TopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.TopBar.Location = new System.Drawing.Point(0, 0);
            this.TopBar.Name = "TopBar";
            this.TopBar.Size = new System.Drawing.Size(1035, 43);
            this.TopBar.TabIndex = 0;
            this.TopBar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TopBar_MouseDown);
            this.TopBar.MouseMove += new System.Windows.Forms.MouseEventHandler(this.TopBar_MouseMove);
            // 
            // DrawerButton
            // 
            this.DrawerButton.Image = global::XRayProject.Properties.Resources.List;
            this.DrawerButton.Location = new System.Drawing.Point(15, 10);
            this.DrawerButton.Name = "DrawerButton";
            this.DrawerButton.Size = new System.Drawing.Size(25, 25);
            this.DrawerButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.DrawerButton.TabIndex = 3;
            this.DrawerButton.TabStop = false;
            this.DrawerButton.Click += new System.EventHandler(this.drawerButton_Click);
            // 
            // DefaultWindowControls
            // 
            this.DefaultWindowControls.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.DefaultWindowControls.CloseHoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.DefaultWindowControls.CloseHoverForeColor = System.Drawing.Color.White;
            this.DefaultWindowControls.CloseNormalForeColor = System.Drawing.Color.Gray;
            this.DefaultWindowControls.DefaultLocation = ReaLTaiizor.Enum.Metro.LocationType.Normal;
            this.DefaultWindowControls.DisabledForeColor = System.Drawing.Color.DimGray;
            this.DefaultWindowControls.IsDerivedStyle = true;
            this.DefaultWindowControls.Location = new System.Drawing.Point(935, 5);
            this.DefaultWindowControls.MaximizeBox = true;
            this.DefaultWindowControls.MaximizeHoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.DefaultWindowControls.MaximizeHoverForeColor = System.Drawing.Color.Gray;
            this.DefaultWindowControls.MaximizeNormalForeColor = System.Drawing.Color.Gray;
            this.DefaultWindowControls.MinimizeBox = true;
            this.DefaultWindowControls.MinimizeHoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.DefaultWindowControls.MinimizeHoverForeColor = System.Drawing.Color.Gray;
            this.DefaultWindowControls.MinimizeNormalForeColor = System.Drawing.Color.Gray;
            this.DefaultWindowControls.Name = "DefaultWindowControls";
            this.DefaultWindowControls.Size = new System.Drawing.Size(100, 25);
            this.DefaultWindowControls.Style = ReaLTaiizor.Enum.Metro.Style.Light;
            this.DefaultWindowControls.StyleManager = null;
            this.DefaultWindowControls.TabIndex = 2;
            this.DefaultWindowControls.Text = "metroControlBox1";
            this.DefaultWindowControls.ThemeAuthor = "Taiizor";
            this.DefaultWindowControls.ThemeName = "MetroLight";
            // 
            // AppTitle
            // 
            this.AppTitle.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.AppTitle.AutoSize = true;
            this.AppTitle.Font = new System.Drawing.Font("Microsoft YaHei", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AppTitle.ForeColor = System.Drawing.Color.White;
            this.AppTitle.Location = new System.Drawing.Point(444, 6);
            this.AppTitle.Name = "AppTitle";
            this.AppTitle.Size = new System.Drawing.Size(120, 28);
            this.AppTitle.TabIndex = 1;
            this.AppTitle.Text = "XRay-Cast";
            // 
            // Drawer
            // 
            this.Drawer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(29)))));
            this.Drawer.Controls.Add(this.AddImagePanel);
            this.Drawer.Controls.Add(this.Search);
            this.Drawer.Controls.Add(this.Editing);
            this.Drawer.Controls.Add(this.Saving);
            this.Drawer.Dock = System.Windows.Forms.DockStyle.Left;
            this.Drawer.Location = new System.Drawing.Point(0, 43);
            this.Drawer.Name = "Drawer";
            this.Drawer.Padding = new System.Windows.Forms.Padding(0, 1, 0, 0);
            this.Drawer.Size = new System.Drawing.Size(220, 565);
            this.Drawer.TabIndex = 1;
            // 
            // AddImagePanel
            // 
            this.AddImagePanel.Controls.Add(this.AddImage);
            this.AddImagePanel.Location = new System.Drawing.Point(3, 4);
            this.AddImagePanel.Name = "AddImagePanel";
            this.AddImagePanel.Size = new System.Drawing.Size(214, 59);
            this.AddImagePanel.TabIndex = 3;
            // 
            // AddImage
            // 
            this.AddImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(29)))));
            this.AddImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.AddImage.Cursor = System.Windows.Forms.Cursors.Hand;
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
            // Search
            // 
            this.Search.Controls.Add(this.SearchTab);
            this.Search.Location = new System.Drawing.Point(3, 69);
            this.Search.Name = "Search";
            this.Search.Size = new System.Drawing.Size(214, 59);
            this.Search.TabIndex = 6;
            // 
            // SearchTab
            // 
            this.SearchTab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(29)))));
            this.SearchTab.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.SearchTab.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SearchTab.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchTab.ForeColor = System.Drawing.Color.White;
            this.SearchTab.Image = global::XRayProject.Properties.Resources.search_icon;
            this.SearchTab.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.SearchTab.Location = new System.Drawing.Point(-4, -7);
            this.SearchTab.Name = "SearchTab";
            this.SearchTab.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.SearchTab.Size = new System.Drawing.Size(242, 70);
            this.SearchTab.TabIndex = 2;
            this.SearchTab.Text = "Search";
            this.SearchTab.UseVisualStyleBackColor = false;
            this.SearchTab.Click += new System.EventHandler(this.SearchTab_Click);
            // 
            // Editing
            // 
            this.Editing.Controls.Add(this.EditingMenu);
            this.Editing.Location = new System.Drawing.Point(3, 134);
            this.Editing.Name = "Editing";
            this.Editing.Size = new System.Drawing.Size(214, 59);
            this.Editing.TabIndex = 4;
            // 
            // EditingMenu
            // 
            this.EditingMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(29)))));
            this.EditingMenu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.EditingMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.EditingMenu.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EditingMenu.ForeColor = System.Drawing.Color.White;
            this.EditingMenu.Image = global::XRayProject.Properties.Resources.edit_Icon;
            this.EditingMenu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.EditingMenu.Location = new System.Drawing.Point(-4, -7);
            this.EditingMenu.Name = "EditingMenu";
            this.EditingMenu.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.EditingMenu.Size = new System.Drawing.Size(242, 70);
            this.EditingMenu.TabIndex = 2;
            this.EditingMenu.Text = "Editing";
            this.EditingMenu.UseVisualStyleBackColor = false;
            this.EditingMenu.Click += new System.EventHandler(this.EditingMenu_Click);
            // 
            // Saving
            // 
            this.Saving.Controls.Add(this.SavingButton);
            this.Saving.Location = new System.Drawing.Point(3, 199);
            this.Saving.Name = "Saving";
            this.Saving.Size = new System.Drawing.Size(214, 59);
            this.Saving.TabIndex = 5;
            // 
            // SavingButton
            // 
            this.SavingButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(29)))));
            this.SavingButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.SavingButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SavingButton.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SavingButton.ForeColor = System.Drawing.Color.White;
            this.SavingButton.Image = global::XRayProject.Properties.Resources.saveicon;
            this.SavingButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.SavingButton.Location = new System.Drawing.Point(-4, -7);
            this.SavingButton.Name = "SavingButton";
            this.SavingButton.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.SavingButton.Size = new System.Drawing.Size(242, 70);
            this.SavingButton.TabIndex = 2;
            this.SavingButton.Text = "Save";
            this.SavingButton.UseVisualStyleBackColor = false;
            this.SavingButton.Click += new System.EventHandler(this.SavingButton_Click);
            // 
            // pictureBox
            // 
            this.pictureBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox.Image = global::XRayProject.Properties.Resources.imagePlaceHolder;
            this.pictureBox.InitialImage = global::XRayProject.Properties.Resources.imagePlaceHolder;
            this.pictureBox.Location = new System.Drawing.Point(0, -1);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new System.Drawing.Size(551, 548);
            this.pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox.TabIndex = 4;
            this.pictureBox.TabStop = false;
            this.pictureBox.DragDrop += new System.Windows.Forms.DragEventHandler(this.pictureBox_DragDrop);
            this.pictureBox.DragEnter += new System.Windows.Forms.DragEventHandler(this.pictureBox_DragEnter);
            this.pictureBox.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox_Paint);
            this.pictureBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBox_MouseDown);
            this.pictureBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pictureBox_MouseMove);
            this.pictureBox.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pictureBox_MouseUp);
            // 
            // PicturePanel
            // 
            this.PicturePanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PicturePanel.BackColor = System.Drawing.Color.Transparent;
            this.PicturePanel.Controls.Add(this.pictureBox);
            this.PicturePanel.Location = new System.Drawing.Point(3, 7);
            this.PicturePanel.Name = "PicturePanel";
            this.PicturePanel.Size = new System.Drawing.Size(553, 550);
            this.PicturePanel.TabIndex = 5;
            // 
            // ControlsGroup
            // 
            this.ControlsGroup.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ControlsGroup.Controls.Add(this.label1);
            this.ControlsGroup.Controls.Add(this.comboBox1);
            this.ControlsGroup.Controls.Add(this.UndoButton);
            this.ControlsGroup.Controls.Add(this.AddNoteButton);
            this.ControlsGroup.Controls.Add(this.AddVoiceRecordButton);
            this.ControlsGroup.Controls.Add(this.ReportButton);
            this.ControlsGroup.Controls.Add(this.RedoButton);
            this.ControlsGroup.Controls.Add(this.ColorMapTitle);
            this.ControlsGroup.Controls.Add(this.ColorMapComboBox);
            this.ControlsGroup.Controls.Add(this.CMThreshold);
            this.ControlsGroup.Controls.Add(this.ThresholdTitle);
            this.ControlsGroup.Controls.Add(this.InvertColorsButton);
            this.ControlsGroup.Font = new System.Drawing.Font("Microsoft YaHei", 9F);
            this.ControlsGroup.ForeColor = System.Drawing.Color.White;
            this.ControlsGroup.Location = new System.Drawing.Point(608, 28);
            this.ControlsGroup.Name = "ControlsGroup";
            this.ControlsGroup.Size = new System.Drawing.Size(181, 496);
            this.ControlsGroup.TabIndex = 7;
            this.ControlsGroup.TabStop = false;
            this.ControlsGroup.Text = "Options";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei", 9F);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(15, 111);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(36, 17);
            this.label1.TabIndex = 17;
            this.label1.Text = "Filter";
            // 
            // comboBox1
            // 
            this.comboBox1.AllowDrop = true;
            this.comboBox1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.comboBox1.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(29)))));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "None",
            "Red ",
            "Blue",
            "Green ",
            "Magenta"});
            this.comboBox1.Location = new System.Drawing.Point(92, 107);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(81, 25);
            this.comboBox1.TabIndex = 16;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // UndoButton
            // 
            this.UndoButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.UndoButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.UndoButton.Image = global::XRayProject.Properties.Resources.undo;
            this.UndoButton.Location = new System.Drawing.Point(47, 23);
            this.UndoButton.Name = "UndoButton";
            this.UndoButton.Size = new System.Drawing.Size(32, 32);
            this.UndoButton.TabIndex = 11;
            this.UndoButton.TabStop = false;
            this.UndoButton.Click += new System.EventHandler(this.UndoButton_Click);
            // 
            // AddNoteButton
            // 
            this.AddNoteButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.AddNoteButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AddNoteButton.Image = global::XRayProject.Properties.Resources.note;
            this.AddNoteButton.Location = new System.Drawing.Point(26, 445);
            this.AddNoteButton.Name = "AddNoteButton";
            this.AddNoteButton.Size = new System.Drawing.Size(32, 32);
            this.AddNoteButton.TabIndex = 13;
            this.AddNoteButton.TabStop = false;
            this.AddNoteButton.Click += new System.EventHandler(this.AddNoteButton_Click);
            // 
            // AddVoiceRecordButton
            // 
            this.AddVoiceRecordButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.AddVoiceRecordButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AddVoiceRecordButton.Image = global::XRayProject.Properties.Resources.voiceRecord;
            this.AddVoiceRecordButton.Location = new System.Drawing.Point(76, 445);
            this.AddVoiceRecordButton.Name = "AddVoiceRecordButton";
            this.AddVoiceRecordButton.Size = new System.Drawing.Size(32, 32);
            this.AddVoiceRecordButton.TabIndex = 14;
            this.AddVoiceRecordButton.TabStop = false;
            // 
            // ReportButton
            // 
            this.ReportButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.ReportButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ReportButton.Image = global::XRayProject.Properties.Resources.report1;
            this.ReportButton.Location = new System.Drawing.Point(124, 445);
            this.ReportButton.Name = "ReportButton";
            this.ReportButton.Size = new System.Drawing.Size(32, 32);
            this.ReportButton.TabIndex = 15;
            this.ReportButton.TabStop = false;
            // 
            // RedoButton
            // 
            this.RedoButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.RedoButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.RedoButton.Image = global::XRayProject.Properties.Resources.redo;
            this.RedoButton.Location = new System.Drawing.Point(106, 23);
            this.RedoButton.Name = "RedoButton";
            this.RedoButton.Size = new System.Drawing.Size(32, 32);
            this.RedoButton.TabIndex = 12;
            this.RedoButton.TabStop = false;
            this.RedoButton.Click += new System.EventHandler(this.RedoButton_Click);
            // 
            // ColorMapTitle
            // 
            this.ColorMapTitle.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.ColorMapTitle.AutoSize = true;
            this.ColorMapTitle.Font = new System.Drawing.Font("Microsoft YaHei", 9F);
            this.ColorMapTitle.ForeColor = System.Drawing.Color.White;
            this.ColorMapTitle.Location = new System.Drawing.Point(15, 73);
            this.ColorMapTitle.Name = "ColorMapTitle";
            this.ColorMapTitle.Size = new System.Drawing.Size(71, 17);
            this.ColorMapTitle.TabIndex = 10;
            this.ColorMapTitle.Text = "Color Map";
            // 
            // ColorMapComboBox
            // 
            this.ColorMapComboBox.AllowDrop = true;
            this.ColorMapComboBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.ColorMapComboBox.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.ColorMapComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ColorMapComboBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(29)))));
            this.ColorMapComboBox.FormattingEnabled = true;
            this.ColorMapComboBox.Items.AddRange(new object[] {
            "None",
            "Red ",
            "Blue",
            "Green ",
            "Magenta"});
            this.ColorMapComboBox.Location = new System.Drawing.Point(92, 69);
            this.ColorMapComboBox.Name = "ColorMapComboBox";
            this.ColorMapComboBox.Size = new System.Drawing.Size(81, 25);
            this.ColorMapComboBox.TabIndex = 6;
            this.ColorMapComboBox.SelectedIndexChanged += new System.EventHandler(this.ColorMapComboBox_SelectedIndexChanged);
            // 
            // CMThreshold
            // 
            this.CMThreshold.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.CMThreshold.BackColor = System.Drawing.Color.White;
            this.CMThreshold.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CMThreshold.Location = new System.Drawing.Point(92, 146);
            this.CMThreshold.Maximum = new decimal(new int[] {
            99,
            0,
            0,
            0});
            this.CMThreshold.Name = "CMThreshold";
            this.CMThreshold.Size = new System.Drawing.Size(81, 23);
            this.CMThreshold.TabIndex = 8;
            this.CMThreshold.ValueChanged += new System.EventHandler(this.CMThreshold_ValueChanged);
            // 
            // ThresholdTitle
            // 
            this.ThresholdTitle.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.ThresholdTitle.AutoSize = true;
            this.ThresholdTitle.Font = new System.Drawing.Font("Microsoft YaHei", 9F);
            this.ThresholdTitle.ForeColor = System.Drawing.Color.White;
            this.ThresholdTitle.Location = new System.Drawing.Point(15, 150);
            this.ThresholdTitle.Name = "ThresholdTitle";
            this.ThresholdTitle.Size = new System.Drawing.Size(66, 17);
            this.ThresholdTitle.TabIndex = 9;
            this.ThresholdTitle.Text = "Threshold";
            // 
            // InvertColorsButton
            // 
            this.InvertColorsButton.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.InvertColorsButton.AutoSize = true;
            this.InvertColorsButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.InvertColorsButton.Font = new System.Drawing.Font("Microsoft YaHei", 9F);
            this.InvertColorsButton.ForeColor = System.Drawing.Color.White;
            this.InvertColorsButton.Location = new System.Drawing.Point(15, 182);
            this.InvertColorsButton.Name = "InvertColorsButton";
            this.InvertColorsButton.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.InvertColorsButton.Size = new System.Drawing.Size(102, 21);
            this.InvertColorsButton.TabIndex = 7;
            this.InvertColorsButton.Text = "Invert Colors";
            this.InvertColorsButton.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.InvertColorsButton.UseVisualStyleBackColor = true;
            this.InvertColorsButton.CheckedChanged += new System.EventHandler(this.InvertColorsButton_CheckedChanged);
            // 
            // drawerAnimationTimer
            // 
            this.drawerAnimationTimer.Interval = 10;
            this.drawerAnimationTimer.Tick += new System.EventHandler(this.drawerAnimationTimer_Tick);
            // 
            // MainScreenPanel
            // 
            this.MainScreenPanel.Controls.Add(this.ControlsGroup);
            this.MainScreenPanel.Controls.Add(this.PicturePanel);
            this.MainScreenPanel.Location = new System.Drawing.Point(220, 43);
            this.MainScreenPanel.Name = "MainScreenPanel";
            this.MainScreenPanel.Size = new System.Drawing.Size(815, 565);
            this.MainScreenPanel.TabIndex = 8;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(1035, 608);
            this.Controls.Add(this.MainScreenPanel);
            this.Controls.Add(this.Drawer);
            this.Controls.Add(this.TopBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MinimumSize = new System.Drawing.Size(1035, 608);
            this.Name = "Form2";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.TopBar.ResumeLayout(false);
            this.TopBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DrawerButton)).EndInit();
            this.Drawer.ResumeLayout(false);
            this.AddImagePanel.ResumeLayout(false);
            this.Search.ResumeLayout(false);
            this.Editing.ResumeLayout(false);
            this.Saving.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.PicturePanel.ResumeLayout(false);
            this.ControlsGroup.ResumeLayout(false);
            this.ControlsGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.UndoButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AddNoteButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AddVoiceRecordButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReportButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RedoButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CMThreshold)).EndInit();
            this.MainScreenPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Panel TopBar;
        private Label AppTitle;
        private FlowLayoutPanel Drawer;
        private Button AddImage;
        private Panel AddImagePanel;
        private PictureBox pictureBox;
        private ReaLTaiizor.Controls.MetroControlBox DefaultWindowControls;
        private Panel PicturePanel;
        private PictureBox DrawerButton;
        private System.Windows.Forms.Timer drawerAnimationTimer;
        private Panel Editing;
        private Button EditingMenu;
        private Panel MainScreenPanel;
        private Panel Saving;
        private Button SavingButton;
        private GroupBox ControlsGroup;
        private Label ColorMapTitle;
        private ComboBox ColorMapComboBox;
        private NumericUpDown CMThreshold;
        private Label ThresholdTitle;
        private CheckBox InvertColorsButton;
        private PictureBox UndoButton;
        private PictureBox RedoButton;
        private PictureBox AddNoteButton;
        private PictureBox AddVoiceRecordButton;
        private PictureBox ReportButton;
        private Panel Search;
        private Button SearchTab;
        private Label label1;
        private ComboBox comboBox1;
    }
}