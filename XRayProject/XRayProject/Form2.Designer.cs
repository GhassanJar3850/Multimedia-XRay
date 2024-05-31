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
            this.Editing = new System.Windows.Forms.Panel();
            this.EditingMenu = new System.Windows.Forms.Button();
            this.Comparison = new System.Windows.Forms.Panel();
            this.ComparisonTab = new System.Windows.Forms.Button();
            this.Search = new System.Windows.Forms.Panel();
            this.SearchTab = new System.Windows.Forms.Button();
            this.Saving = new System.Windows.Forms.Panel();
            this.SavingButton = new System.Windows.Forms.Button();
            this.ExportPDF = new System.Windows.Forms.Panel();
            this.ExportPDFButton = new System.Windows.Forms.Button();
            this.AddImage = new System.Windows.Forms.Button();
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.PicturePanel = new System.Windows.Forms.Panel();
            this.ControlsGroup = new System.Windows.Forms.GroupBox();
            this.ApplyFilterCheckBox = new System.Windows.Forms.CheckBox();
            this.useMultiColorMapCheckBox = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.PickColorButton = new System.Windows.Forms.Button();
            this.MedicalState = new System.Windows.Forms.Label();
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.editingTabPage = new System.Windows.Forms.TabPage();
            this.comparisonTabPage = new System.Windows.Forms.TabPage();
            this.comparisonPanel = new System.Windows.Forms.Panel();
            this.AfterLabel = new System.Windows.Forms.Label();
            this.BeforeLabel = new System.Windows.Forms.Label();
            this.ComparePanel2 = new System.Windows.Forms.Panel();
            this.comparePictureBox2 = new System.Windows.Forms.PictureBox();
            this.ComparePanel1 = new System.Windows.Forms.Panel();
            this.comparePictureBox1 = new System.Windows.Forms.PictureBox();
            this.CompareButton = new System.Windows.Forms.Label();
            this.searchTabPage = new System.Windows.Forms.TabPage();
            this.selectDirectoryButton = new System.Windows.Forms.Button();
            this.listViewResults = new System.Windows.Forms.ListView();
            this.imageList = new System.Windows.Forms.ImageList(this.components);
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtQuery = new System.Windows.Forms.TextBox();
            this.txtDirectory = new System.Windows.Forms.TextBox();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.TopBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DrawerButton)).BeginInit();
            this.Drawer.SuspendLayout();
            this.Editing.SuspendLayout();
            this.Comparison.SuspendLayout();
            this.Search.SuspendLayout();
            this.Saving.SuspendLayout();
            this.ExportPDF.SuspendLayout();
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
            this.tabControl1.SuspendLayout();
            this.editingTabPage.SuspendLayout();
            this.comparisonTabPage.SuspendLayout();
            this.comparisonPanel.SuspendLayout();
            this.ComparePanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.comparePictureBox2)).BeginInit();
            this.ComparePanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.comparePictureBox1)).BeginInit();
            this.searchTabPage.SuspendLayout();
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
            this.DefaultWindowControls.Location = new System.Drawing.Point(932, 7);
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
            this.AppTitle.Location = new System.Drawing.Point(468, 7);
            this.AppTitle.Name = "AppTitle";
            this.AppTitle.Size = new System.Drawing.Size(120, 28);
            this.AppTitle.TabIndex = 1;
            this.AppTitle.Text = "XRay-Cast";
            // 
            // Drawer
            // 
            this.Drawer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(29)))));
            this.Drawer.Controls.Add(this.Editing);
            this.Drawer.Controls.Add(this.Comparison);
            this.Drawer.Controls.Add(this.Search);
            this.Drawer.Controls.Add(this.Saving);
            this.Drawer.Controls.Add(this.ExportPDF);
            this.Drawer.Dock = System.Windows.Forms.DockStyle.Left;
            this.Drawer.Location = new System.Drawing.Point(0, 43);
            this.Drawer.Name = "Drawer";
            this.Drawer.Padding = new System.Windows.Forms.Padding(0, 1, 0, 0);
            this.Drawer.Size = new System.Drawing.Size(220, 565);
            this.Drawer.TabIndex = 1;
            // 
            // Editing
            // 
            this.Editing.Controls.Add(this.EditingMenu);
            this.Editing.Location = new System.Drawing.Point(3, 4);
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
            this.EditingMenu.Text = "Edit";
            this.EditingMenu.UseVisualStyleBackColor = false;
            this.EditingMenu.Click += new System.EventHandler(this.EditingMenu_Click);
            // 
            // Comparison
            // 
            this.Comparison.Controls.Add(this.ComparisonTab);
            this.Comparison.Location = new System.Drawing.Point(3, 69);
            this.Comparison.Name = "Comparison";
            this.Comparison.Size = new System.Drawing.Size(214, 59);
            this.Comparison.TabIndex = 7;
            // 
            // ComparisonTab
            // 
            this.ComparisonTab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(29)))));
            this.ComparisonTab.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ComparisonTab.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ComparisonTab.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ComparisonTab.ForeColor = System.Drawing.Color.White;
            this.ComparisonTab.Image = global::XRayProject.Properties.Resources._3346039;
            this.ComparisonTab.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ComparisonTab.Location = new System.Drawing.Point(-4, -7);
            this.ComparisonTab.Name = "ComparisonTab";
            this.ComparisonTab.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.ComparisonTab.Size = new System.Drawing.Size(242, 70);
            this.ComparisonTab.TabIndex = 2;
            this.ComparisonTab.Text = "Compare";
            this.ComparisonTab.UseVisualStyleBackColor = false;
            this.ComparisonTab.Click += new System.EventHandler(this.ComparisonTab_Click);
            // 
            // Search
            // 
            this.Search.Controls.Add(this.SearchTab);
            this.Search.Location = new System.Drawing.Point(3, 134);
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
            // ExportPDF
            // 
            this.ExportPDF.Controls.Add(this.ExportPDFButton);
            this.ExportPDF.Location = new System.Drawing.Point(3, 264);
            this.ExportPDF.Name = "ExportPDF";
            this.ExportPDF.Size = new System.Drawing.Size(214, 59);
            this.ExportPDF.TabIndex = 8;
            // 
            // ExportPDFButton
            // 
            this.ExportPDFButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(29)))));
            this.ExportPDFButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ExportPDFButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ExportPDFButton.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExportPDFButton.ForeColor = System.Drawing.Color.White;
            this.ExportPDFButton.Image = global::XRayProject.Properties.Resources.pdfIcon;
            this.ExportPDFButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ExportPDFButton.Location = new System.Drawing.Point(-4, -7);
            this.ExportPDFButton.Name = "ExportPDFButton";
            this.ExportPDFButton.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.ExportPDFButton.Size = new System.Drawing.Size(242, 70);
            this.ExportPDFButton.TabIndex = 2;
            this.ExportPDFButton.Text = "Export PDF";
            this.ExportPDFButton.UseVisualStyleBackColor = false;
            this.ExportPDFButton.Click += new System.EventHandler(this.ExportPDFButton_Click);
            // 
            // AddImage
            // 
            this.AddImage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.AddImage.BackColor = System.Drawing.Color.DarkSlateGray;
            this.AddImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.AddImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AddImage.FlatAppearance.BorderSize = 0;
            this.AddImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddImage.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddImage.ForeColor = System.Drawing.Color.White;
            this.AddImage.Image = global::XRayProject.Properties.Resources._2661440;
            this.AddImage.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.AddImage.Location = new System.Drawing.Point(603, 7);
            this.AddImage.Name = "AddImage";
            this.AddImage.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.AddImage.Size = new System.Drawing.Size(153, 42);
            this.AddImage.TabIndex = 2;
            this.AddImage.Text = "Add Image";
            this.AddImage.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.AddImage.UseVisualStyleBackColor = true;
            this.AddImage.Click += new System.EventHandler(this.AddImage_Click);
            // 
            // pictureBox
            // 
            this.pictureBox.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox.Image = global::XRayProject.Properties.Resources.imagePlaceHolder;
            this.pictureBox.InitialImage = global::XRayProject.Properties.Resources.imagePlaceHolder;
            this.pictureBox.Location = new System.Drawing.Point(0, 0);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new System.Drawing.Size(559, 559);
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
            this.PicturePanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PicturePanel.BackColor = System.Drawing.Color.Transparent;
            this.PicturePanel.Controls.Add(this.pictureBox);
            this.PicturePanel.Location = new System.Drawing.Point(-4, -3);
            this.PicturePanel.Name = "PicturePanel";
            this.PicturePanel.Size = new System.Drawing.Size(559, 559);
            this.PicturePanel.TabIndex = 5;
            // 
            // ControlsGroup
            // 
            this.ControlsGroup.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.ControlsGroup.Controls.Add(this.ApplyFilterCheckBox);
            this.ControlsGroup.Controls.Add(this.useMultiColorMapCheckBox);
            this.ControlsGroup.Controls.Add(this.label1);
            this.ControlsGroup.Controls.Add(this.PickColorButton);
            this.ControlsGroup.Controls.Add(this.MedicalState);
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
            this.ControlsGroup.Location = new System.Drawing.Point(576, 52);
            this.ControlsGroup.Name = "ControlsGroup";
            this.ControlsGroup.Size = new System.Drawing.Size(211, 496);
            this.ControlsGroup.TabIndex = 7;
            this.ControlsGroup.TabStop = false;
            this.ControlsGroup.Text = "Options";
            // 
            // ApplyFilterCheckBox
            // 
            this.ApplyFilterCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.ApplyFilterCheckBox.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ApplyFilterCheckBox.Font = new System.Drawing.Font("Microsoft YaHei", 9F);
            this.ApplyFilterCheckBox.ForeColor = System.Drawing.Color.White;
            this.ApplyFilterCheckBox.Location = new System.Drawing.Point(13, 177);
            this.ApplyFilterCheckBox.Name = "ApplyFilterCheckBox";
            this.ApplyFilterCheckBox.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ApplyFilterCheckBox.Size = new System.Drawing.Size(168, 21);
            this.ApplyFilterCheckBox.TabIndex = 21;
            this.ApplyFilterCheckBox.Text = "Apply Filter";
            this.ApplyFilterCheckBox.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ApplyFilterCheckBox.UseVisualStyleBackColor = true;
            this.ApplyFilterCheckBox.CheckedChanged += new System.EventHandler(this.ApplyFilterCheckBox_CheckedChanged);
            // 
            // useMultiColorMapCheckBox
            // 
            this.useMultiColorMapCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.useMultiColorMapCheckBox.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.useMultiColorMapCheckBox.Font = new System.Drawing.Font("Microsoft YaHei", 9F);
            this.useMultiColorMapCheckBox.ForeColor = System.Drawing.Color.White;
            this.useMultiColorMapCheckBox.Location = new System.Drawing.Point(13, 109);
            this.useMultiColorMapCheckBox.Name = "useMultiColorMapCheckBox";
            this.useMultiColorMapCheckBox.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.useMultiColorMapCheckBox.Size = new System.Drawing.Size(168, 21);
            this.useMultiColorMapCheckBox.TabIndex = 20;
            this.useMultiColorMapCheckBox.Text = "Use Multi-Color Map";
            this.useMultiColorMapCheckBox.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.useMultiColorMapCheckBox.UseVisualStyleBackColor = true;
            this.useMultiColorMapCheckBox.CheckedChanged += new System.EventHandler(this.useMultiColorMapsCheckBox_CheckedChanged);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei", 9F);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(13, 78);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 17);
            this.label1.TabIndex = 19;
            this.label1.Text = "Color";
            // 
            // PickColorButton
            // 
            this.PickColorButton.BackColor = System.Drawing.Color.Red;
            this.PickColorButton.FlatAppearance.BorderSize = 2;
            this.PickColorButton.ForeColor = System.Drawing.Color.White;
            this.PickColorButton.Location = new System.Drawing.Point(160, 72);
            this.PickColorButton.Name = "PickColorButton";
            this.PickColorButton.Size = new System.Drawing.Size(27, 27);
            this.PickColorButton.TabIndex = 9;
            this.PickColorButton.UseVisualStyleBackColor = false;
            this.PickColorButton.Click += new System.EventHandler(this.PickColorButtonClick);
            // 
            // MedicalState
            // 
            this.MedicalState.AutoSize = true;
            this.MedicalState.Location = new System.Drawing.Point(11, 349);
            this.MedicalState.Name = "MedicalState";
            this.MedicalState.Size = new System.Drawing.Size(94, 17);
            this.MedicalState.TabIndex = 9;
            this.MedicalState.Text = "Medical State: ";
            // 
            // UndoButton
            // 
            this.UndoButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.UndoButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.UndoButton.Image = global::XRayProject.Properties.Resources.undo;
            this.UndoButton.Location = new System.Drawing.Point(62, 23);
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
            this.AddNoteButton.Location = new System.Drawing.Point(41, 445);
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
            this.AddVoiceRecordButton.Location = new System.Drawing.Point(91, 445);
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
            this.ReportButton.Location = new System.Drawing.Point(139, 445);
            this.ReportButton.Name = "ReportButton";
            this.ReportButton.Size = new System.Drawing.Size(32, 32);
            this.ReportButton.TabIndex = 15;
            this.ReportButton.TabStop = false;
            this.ReportButton.Click += new System.EventHandler(this.ReportButton_Click);
            // 
            // RedoButton
            // 
            this.RedoButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.RedoButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.RedoButton.Image = global::XRayProject.Properties.Resources.redo;
            this.RedoButton.Location = new System.Drawing.Point(121, 23);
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
            this.ColorMapTitle.Location = new System.Drawing.Point(13, 211);
            this.ColorMapTitle.Name = "ColorMapTitle";
            this.ColorMapTitle.Size = new System.Drawing.Size(105, 17);
            this.ColorMapTitle.TabIndex = 10;
            this.ColorMapTitle.Text = "Multi-Color Map";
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
            "RGB",
            "CMY",
            "OPT",
            "OTHER"});
            this.ColorMapComboBox.Location = new System.Drawing.Point(146, 207);
            this.ColorMapComboBox.Name = "ColorMapComboBox";
            this.ColorMapComboBox.Size = new System.Drawing.Size(56, 25);
            this.ColorMapComboBox.TabIndex = 6;
            this.ColorMapComboBox.SelectedIndexChanged += new System.EventHandler(this.ColorMapComboBox_SelectedIndexChanged);
            // 
            // CMThreshold
            // 
            this.CMThreshold.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.CMThreshold.BackColor = System.Drawing.Color.White;
            this.CMThreshold.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CMThreshold.Location = new System.Drawing.Point(146, 240);
            this.CMThreshold.Maximum = new decimal(new int[] {
            99,
            0,
            0,
            0});
            this.CMThreshold.Name = "CMThreshold";
            this.CMThreshold.Size = new System.Drawing.Size(56, 23);
            this.CMThreshold.TabIndex = 8;
            this.CMThreshold.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.CMThreshold.ValueChanged += new System.EventHandler(this.CMThreshold_ValueChanged);
            // 
            // ThresholdTitle
            // 
            this.ThresholdTitle.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.ThresholdTitle.AutoSize = true;
            this.ThresholdTitle.Font = new System.Drawing.Font("Microsoft YaHei", 9F);
            this.ThresholdTitle.ForeColor = System.Drawing.Color.White;
            this.ThresholdTitle.Location = new System.Drawing.Point(13, 244);
            this.ThresholdTitle.Name = "ThresholdTitle";
            this.ThresholdTitle.Size = new System.Drawing.Size(66, 17);
            this.ThresholdTitle.TabIndex = 9;
            this.ThresholdTitle.Text = "Threshold";
            // 
            // InvertColorsButton
            // 
            this.InvertColorsButton.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.InvertColorsButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.InvertColorsButton.Font = new System.Drawing.Font("Microsoft YaHei", 9F);
            this.InvertColorsButton.ForeColor = System.Drawing.Color.White;
            this.InvertColorsButton.Location = new System.Drawing.Point(13, 143);
            this.InvertColorsButton.Name = "InvertColorsButton";
            this.InvertColorsButton.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.InvertColorsButton.Size = new System.Drawing.Size(168, 21);
            this.InvertColorsButton.TabIndex = 7;
            this.InvertColorsButton.Text = "Invert Colors";
            this.InvertColorsButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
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
            this.MainScreenPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.MainScreenPanel.Controls.Add(this.AddImage);
            this.MainScreenPanel.Controls.Add(this.ControlsGroup);
            this.MainScreenPanel.Controls.Add(this.PicturePanel);
            this.MainScreenPanel.Location = new System.Drawing.Point(3, 3);
            this.MainScreenPanel.Name = "MainScreenPanel";
            this.MainScreenPanel.Size = new System.Drawing.Size(1430, 1030);
            this.MainScreenPanel.TabIndex = 8;
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
            this.tabControl1.Controls.Add(this.editingTabPage);
            this.tabControl1.Controls.Add(this.comparisonTabPage);
            this.tabControl1.Controls.Add(this.searchTabPage);
            this.tabControl1.ImeMode = System.Windows.Forms.ImeMode.Off;
            this.tabControl1.ItemSize = new System.Drawing.Size(0, 1);
            this.tabControl1.Location = new System.Drawing.Point(218, 40);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(817, 568);
            this.tabControl1.TabIndex = 2;
            // 
            // editingTabPage
            // 
            this.editingTabPage.BackColor = System.Drawing.Color.DarkSlateGray;
            this.editingTabPage.Controls.Add(this.MainScreenPanel);
            this.editingTabPage.Location = new System.Drawing.Point(4, 5);
            this.editingTabPage.Name = "editingTabPage";
            this.editingTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.editingTabPage.Size = new System.Drawing.Size(809, 559);
            this.editingTabPage.TabIndex = 0;
            this.editingTabPage.Text = "Coloring";
            // 
            // comparisonTabPage
            // 
            this.comparisonTabPage.BackColor = System.Drawing.Color.DarkSlateGray;
            this.comparisonTabPage.Controls.Add(this.comparisonPanel);
            this.comparisonTabPage.Location = new System.Drawing.Point(4, 5);
            this.comparisonTabPage.Name = "comparisonTabPage";
            this.comparisonTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.comparisonTabPage.Size = new System.Drawing.Size(809, 559);
            this.comparisonTabPage.TabIndex = 1;
            this.comparisonTabPage.Text = "Comparing";
            // 
            // comparisonPanel
            // 
            this.comparisonPanel.Controls.Add(this.AfterLabel);
            this.comparisonPanel.Controls.Add(this.BeforeLabel);
            this.comparisonPanel.Controls.Add(this.ComparePanel2);
            this.comparisonPanel.Controls.Add(this.ComparePanel1);
            this.comparisonPanel.Controls.Add(this.CompareButton);
            this.comparisonPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comparisonPanel.Location = new System.Drawing.Point(3, 3);
            this.comparisonPanel.Name = "comparisonPanel";
            this.comparisonPanel.Size = new System.Drawing.Size(803, 553);
            this.comparisonPanel.TabIndex = 12;
            // 
            // AfterLabel
            // 
            this.AfterLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.AfterLabel.AutoSize = true;
            this.AfterLabel.Font = new System.Drawing.Font("Microsoft YaHei", 14F, System.Drawing.FontStyle.Bold);
            this.AfterLabel.ForeColor = System.Drawing.Color.White;
            this.AfterLabel.Location = new System.Drawing.Point(585, 35);
            this.AfterLabel.Name = "AfterLabel";
            this.AfterLabel.Size = new System.Drawing.Size(61, 26);
            this.AfterLabel.TabIndex = 10;
            this.AfterLabel.Text = "After";
            // 
            // BeforeLabel
            // 
            this.BeforeLabel.AutoSize = true;
            this.BeforeLabel.Font = new System.Drawing.Font("Microsoft YaHei", 14F, System.Drawing.FontStyle.Bold);
            this.BeforeLabel.ForeColor = System.Drawing.Color.White;
            this.BeforeLabel.Location = new System.Drawing.Point(156, 35);
            this.BeforeLabel.Name = "BeforeLabel";
            this.BeforeLabel.Size = new System.Drawing.Size(75, 26);
            this.BeforeLabel.TabIndex = 11;
            this.BeforeLabel.Text = "Before";
            // 
            // ComparePanel2
            // 
            this.ComparePanel2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ComparePanel2.BackColor = System.Drawing.Color.Transparent;
            this.ComparePanel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ComparePanel2.Controls.Add(this.comparePictureBox2);
            this.ComparePanel2.Location = new System.Drawing.Point(437, 67);
            this.ComparePanel2.Name = "ComparePanel2";
            this.ComparePanel2.Size = new System.Drawing.Size(350, 350);
            this.ComparePanel2.TabIndex = 6;
            // 
            // comparePictureBox2
            // 
            this.comparePictureBox2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.comparePictureBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comparePictureBox2.Image = global::XRayProject.Properties.Resources.imagePlaceHolder;
            this.comparePictureBox2.InitialImage = global::XRayProject.Properties.Resources.imagePlaceHolder;
            this.comparePictureBox2.Location = new System.Drawing.Point(0, 0);
            this.comparePictureBox2.Name = "comparePictureBox2";
            this.comparePictureBox2.Size = new System.Drawing.Size(348, 348);
            this.comparePictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.comparePictureBox2.TabIndex = 4;
            this.comparePictureBox2.TabStop = false;
            this.comparePictureBox2.Click += new System.EventHandler(this.comparePictureBox2_Click);
            // 
            // ComparePanel1
            // 
            this.ComparePanel1.BackColor = System.Drawing.Color.Transparent;
            this.ComparePanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ComparePanel1.Controls.Add(this.comparePictureBox1);
            this.ComparePanel1.Location = new System.Drawing.Point(21, 67);
            this.ComparePanel1.Name = "ComparePanel1";
            this.ComparePanel1.Size = new System.Drawing.Size(347, 350);
            this.ComparePanel1.TabIndex = 7;
            // 
            // comparePictureBox1
            // 
            this.comparePictureBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.comparePictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comparePictureBox1.Image = global::XRayProject.Properties.Resources.imagePlaceHolder;
            this.comparePictureBox1.InitialImage = global::XRayProject.Properties.Resources.imagePlaceHolder;
            this.comparePictureBox1.Location = new System.Drawing.Point(0, 0);
            this.comparePictureBox1.Name = "comparePictureBox1";
            this.comparePictureBox1.Size = new System.Drawing.Size(345, 348);
            this.comparePictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.comparePictureBox1.TabIndex = 4;
            this.comparePictureBox1.TabStop = false;
            this.comparePictureBox1.Click += new System.EventHandler(this.comparePictureBox1_Click);
            // 
            // CompareButton
            // 
            this.CompareButton.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.CompareButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(29)))));
            this.CompareButton.Font = new System.Drawing.Font("Segoe UI", 21F);
            this.CompareButton.ForeColor = System.Drawing.Color.White;
            this.CompareButton.Location = new System.Drawing.Point(336, 467);
            this.CompareButton.Name = "CompareButton";
            this.CompareButton.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.CompareButton.Size = new System.Drawing.Size(134, 46);
            this.CompareButton.TabIndex = 8;
            this.CompareButton.Text = "Compare";
            this.CompareButton.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.CompareButton.Click += new System.EventHandler(this.CompareButton_Click);
            // 
            // searchTabPage
            // 
            this.searchTabPage.BackColor = System.Drawing.Color.DarkSlateGray;
            this.searchTabPage.Controls.Add(this.selectDirectoryButton);
            this.searchTabPage.Controls.Add(this.listViewResults);
            this.searchTabPage.Controls.Add(this.btnSearch);
            this.searchTabPage.Controls.Add(this.txtQuery);
            this.searchTabPage.Controls.Add(this.txtDirectory);
            this.searchTabPage.Location = new System.Drawing.Point(4, 5);
            this.searchTabPage.Name = "searchTabPage";
            this.searchTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.searchTabPage.Size = new System.Drawing.Size(809, 559);
            this.searchTabPage.TabIndex = 2;
            this.searchTabPage.Text = "tabPage3";
            // 
            // selectDirectoryButton
            // 
            this.selectDirectoryButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.selectDirectoryButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(29)))));
            this.selectDirectoryButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.selectDirectoryButton.FlatAppearance.BorderSize = 0;
            this.selectDirectoryButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.selectDirectoryButton.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.selectDirectoryButton.ForeColor = System.Drawing.Color.White;
            this.selectDirectoryButton.Location = new System.Drawing.Point(67, 35);
            this.selectDirectoryButton.Name = "selectDirectoryButton";
            this.selectDirectoryButton.Size = new System.Drawing.Size(75, 27);
            this.selectDirectoryButton.TabIndex = 4;
            this.selectDirectoryButton.Text = "Browse";
            this.selectDirectoryButton.UseVisualStyleBackColor = false;
            this.selectDirectoryButton.Click += new System.EventHandler(this.selectDirectoryButton_Click);
            // 
            // listViewResults
            // 
            this.listViewResults.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listViewResults.BackColor = System.Drawing.Color.DarkSlateGray;
            this.listViewResults.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listViewResults.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listViewResults.ForeColor = System.Drawing.Color.White;
            this.listViewResults.Location = new System.Drawing.Point(67, 169);
            this.listViewResults.Name = "listViewResults";
            this.listViewResults.ShowItemToolTips = true;
            this.listViewResults.Size = new System.Drawing.Size(675, 366);
            this.listViewResults.SmallImageList = this.imageList;
            this.listViewResults.TabIndex = 3;
            this.listViewResults.UseCompatibleStateImageBehavior = false;
            this.listViewResults.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.listViewResults_ColumnClick);
            this.listViewResults.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.listViewResults_MouseDoubleClick);
            // 
            // imageList
            // 
            this.imageList.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            this.imageList.ImageSize = new System.Drawing.Size(64, 64);
            this.imageList.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // btnSearch
            // 
            this.btnSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(29)))));
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(213, 127);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 27);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtQuery
            // 
            this.txtQuery.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtQuery.Location = new System.Drawing.Point(67, 129);
            this.txtQuery.Name = "txtQuery";
            this.txtQuery.Size = new System.Drawing.Size(140, 23);
            this.txtQuery.TabIndex = 1;
            // 
            // txtDirectory
            // 
            this.txtDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDirectory.Location = new System.Drawing.Point(148, 37);
            this.txtDirectory.Name = "txtDirectory";
            this.txtDirectory.Size = new System.Drawing.Size(273, 23);
            this.txtDirectory.TabIndex = 0;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(1035, 608);
            this.Controls.Add(this.Drawer);
            this.Controls.Add(this.TopBar);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MinimumSize = new System.Drawing.Size(1035, 608);
            this.Name = "Form2";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.TopBar.ResumeLayout(false);
            this.TopBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DrawerButton)).EndInit();
            this.Drawer.ResumeLayout(false);
            this.Editing.ResumeLayout(false);
            this.Comparison.ResumeLayout(false);
            this.Search.ResumeLayout(false);
            this.Saving.ResumeLayout(false);
            this.ExportPDF.ResumeLayout(false);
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
            this.tabControl1.ResumeLayout(false);
            this.editingTabPage.ResumeLayout(false);
            this.comparisonTabPage.ResumeLayout(false);
            this.comparisonPanel.ResumeLayout(false);
            this.comparisonPanel.PerformLayout();
            this.ComparePanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.comparePictureBox2)).EndInit();
            this.ComparePanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.comparePictureBox1)).EndInit();
            this.searchTabPage.ResumeLayout(false);
            this.searchTabPage.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel TopBar;
        private Label AppTitle;
        private FlowLayoutPanel Drawer;
        private Button AddImage;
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
        private TabControl tabControl1;
        private TabPage editingTabPage;
        private TabPage comparisonTabPage;
        private Panel ComparePanel1;
        private PictureBox comparePictureBox1;
        private Panel ComparePanel2;
        private PictureBox comparePictureBox2;
        private Label CompareButton;
        private Label AfterLabel;
        private Label BeforeLabel;
        private Label MedicalState;
        private Panel Comparison;
        private Button ComparisonTab;
        private Panel comparisonPanel;
        private TabPage searchTabPage;
        private ListView listViewResults;
        private Button btnSearch;
        private TextBox txtQuery;
        private TextBox txtDirectory;
        private ImageList imageList;
        private Button selectDirectoryButton;
        private Panel ExportPDF;
        private Button ExportPDFButton;
        private Button PickColorButton;
        private Label label1;
        private CheckBox useMultiColorMapCheckBox;
        private ColorDialog colorDialog1;
        private CheckBox ApplyFilterCheckBox;
    }
}