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
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            TopBar = new Panel();
            DrawerButton = new PictureBox();
            DefaultWindowControls = new ReaLTaiizor.Controls.MetroControlBox();
            AppTitle = new Label();
            Drawer = new FlowLayoutPanel();
            Editing = new Panel();
            EditingMenu = new Button();
            Comparison = new Panel();
            ComparisonTab = new Button();
            Search = new Panel();
            SearchTab = new Button();
            Saving = new Panel();
            SavingButton = new Button();
            ExportPDF = new Panel();
            ExportPDFButton = new Button();
            AddImage = new Button();
            pictureBox = new PictureBox();
            PicturePanel = new Panel();
            button1 = new Button();
            ControlsGroup = new GroupBox();
            label1 = new Label();
            ShapeComboBox = new ComboBox();
            MedicalState = new Label();
            FilterText = new Label();
            FilterSelect = new ComboBox();
            UndoButton = new PictureBox();
            AddNoteButton = new PictureBox();
            AddVoiceRecordButton = new PictureBox();
            ReportButton = new PictureBox();
            RedoButton = new PictureBox();
            ColorMapTitle = new Label();
            ColorMapComboBox = new ComboBox();
            CMThreshold = new NumericUpDown();
            ThresholdTitle = new Label();
            InvertColorsButton = new CheckBox();
            drawerAnimationTimer = new System.Windows.Forms.Timer(components);
            MainScreenPanel = new Panel();
            tabControl1 = new TabControl();
            editingTabPage = new TabPage();
            comparisonTabPage = new TabPage();
            comparisonPanel = new Panel();
            AfterLabel = new Label();
            BeforeLabel = new Label();
            ComparePanel2 = new Panel();
            comparePictureBox2 = new PictureBox();
            ComparePanel1 = new Panel();
            comparePictureBox1 = new PictureBox();
            CompareButton = new Label();
            searchTabPage = new TabPage();
            selectDirectoryButton = new Button();
            listViewResults = new ListView();
            imageList = new ImageList(components);
            btnSearch = new Button();
            txtQuery = new TextBox();
            txtDirectory = new TextBox();
            TopBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DrawerButton).BeginInit();
            Drawer.SuspendLayout();
            Editing.SuspendLayout();
            Comparison.SuspendLayout();
            Search.SuspendLayout();
            Saving.SuspendLayout();
            ExportPDF.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            PicturePanel.SuspendLayout();
            ControlsGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)UndoButton).BeginInit();
            ((System.ComponentModel.ISupportInitialize)AddNoteButton).BeginInit();
            ((System.ComponentModel.ISupportInitialize)AddVoiceRecordButton).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ReportButton).BeginInit();
            ((System.ComponentModel.ISupportInitialize)RedoButton).BeginInit();
            ((System.ComponentModel.ISupportInitialize)CMThreshold).BeginInit();
            MainScreenPanel.SuspendLayout();
            tabControl1.SuspendLayout();
            editingTabPage.SuspendLayout();
            comparisonTabPage.SuspendLayout();
            comparisonPanel.SuspendLayout();
            ComparePanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)comparePictureBox2).BeginInit();
            ComparePanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)comparePictureBox1).BeginInit();
            searchTabPage.SuspendLayout();
            SuspendLayout();
            // 
            // TopBar
            // 
            TopBar.BackColor = Color.FromArgb(23, 24, 29);
            TopBar.Controls.Add(DrawerButton);
            TopBar.Controls.Add(DefaultWindowControls);
            TopBar.Controls.Add(AppTitle);
            TopBar.Dock = DockStyle.Top;
            TopBar.Location = new Point(0, 0);
            TopBar.Name = "TopBar";
            TopBar.Size = new Size(1035, 43);
            TopBar.TabIndex = 0;
            TopBar.MouseDown += TopBar_MouseDown;
            TopBar.MouseMove += TopBar_MouseMove;
            // 
            // DrawerButton
            // 
            DrawerButton.Image = Properties.Resources.List;
            DrawerButton.Location = new Point(15, 10);
            DrawerButton.Name = "DrawerButton";
            DrawerButton.Size = new Size(25, 25);
            DrawerButton.SizeMode = PictureBoxSizeMode.Zoom;
            DrawerButton.TabIndex = 3;
            DrawerButton.TabStop = false;
            DrawerButton.Click += drawerButton_Click;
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
            DefaultWindowControls.Location = new Point(932, 7);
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
            // AppTitle
            // 
            AppTitle.Anchor = AnchorStyles.Top;
            AppTitle.AutoSize = true;
            AppTitle.Font = new Font("Microsoft YaHei", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AppTitle.ForeColor = Color.White;
            AppTitle.Location = new Point(468, 7);
            AppTitle.Name = "AppTitle";
            AppTitle.Size = new Size(120, 28);
            AppTitle.TabIndex = 1;
            AppTitle.Text = "XRay-Cast";
            // 
            // Drawer
            // 
            Drawer.BackColor = Color.FromArgb(23, 24, 29);
            Drawer.Controls.Add(Editing);
            Drawer.Controls.Add(Comparison);
            Drawer.Controls.Add(Search);
            Drawer.Controls.Add(Saving);
            Drawer.Controls.Add(ExportPDF);
            Drawer.Location = new Point(0, 43);
            Drawer.Name = "Drawer";
            Drawer.Padding = new Padding(0, 1, 0, 0);
            Drawer.Size = new Size(220, 565);
            Drawer.TabIndex = 1;
            // 
            // Editing
            // 
            Editing.Controls.Add(EditingMenu);
            Editing.Location = new Point(3, 4);
            Editing.Name = "Editing";
            Editing.Size = new Size(214, 59);
            Editing.TabIndex = 4;
            // 
            // EditingMenu
            // 
            EditingMenu.BackColor = Color.FromArgb(23, 24, 29);
            EditingMenu.BackgroundImageLayout = ImageLayout.Zoom;
            EditingMenu.Cursor = Cursors.Hand;
            EditingMenu.Font = new Font("Microsoft YaHei", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            EditingMenu.ForeColor = Color.White;
            EditingMenu.Image = Properties.Resources.edit_Icon;
            EditingMenu.ImageAlign = ContentAlignment.MiddleLeft;
            EditingMenu.Location = new Point(-4, -7);
            EditingMenu.Name = "EditingMenu";
            EditingMenu.Padding = new Padding(10, 0, 0, 0);
            EditingMenu.Size = new Size(242, 70);
            EditingMenu.TabIndex = 2;
            EditingMenu.Text = "Edit";
            EditingMenu.UseVisualStyleBackColor = false;
            EditingMenu.Click += EditingMenu_Click;
            // 
            // Comparison
            // 
            Comparison.Controls.Add(ComparisonTab);
            Comparison.Location = new Point(3, 69);
            Comparison.Name = "Comparison";
            Comparison.Size = new Size(214, 59);
            Comparison.TabIndex = 7;
            // 
            // ComparisonTab
            // 
            ComparisonTab.BackColor = Color.FromArgb(23, 24, 29);
            ComparisonTab.BackgroundImageLayout = ImageLayout.Zoom;
            ComparisonTab.Cursor = Cursors.Hand;
            ComparisonTab.Font = new Font("Microsoft YaHei", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ComparisonTab.ForeColor = Color.White;
            ComparisonTab.Image = Properties.Resources._3346039;
            ComparisonTab.ImageAlign = ContentAlignment.MiddleLeft;
            ComparisonTab.Location = new Point(-4, -5);
            ComparisonTab.Name = "ComparisonTab";
            ComparisonTab.Padding = new Padding(10, 0, 0, 0);
            ComparisonTab.Size = new Size(242, 70);
            ComparisonTab.TabIndex = 2;
            ComparisonTab.Text = "Compare";
            ComparisonTab.UseVisualStyleBackColor = false;
            ComparisonTab.Click += ComparisonTab_Click;
            // 
            // Search
            // 
            Search.Controls.Add(SearchTab);
            Search.Location = new Point(3, 134);
            Search.Name = "Search";
            Search.Size = new Size(214, 59);
            Search.TabIndex = 6;
            // 
            // SearchTab
            // 
            SearchTab.BackColor = Color.FromArgb(23, 24, 29);
            SearchTab.BackgroundImageLayout = ImageLayout.Zoom;
            SearchTab.Cursor = Cursors.Hand;
            SearchTab.Font = new Font("Microsoft YaHei", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            SearchTab.ForeColor = Color.White;
            SearchTab.Image = Properties.Resources.search_icon;
            SearchTab.ImageAlign = ContentAlignment.MiddleLeft;
            SearchTab.Location = new Point(-4, -5);
            SearchTab.Name = "SearchTab";
            SearchTab.Padding = new Padding(10, 0, 0, 0);
            SearchTab.Size = new Size(242, 70);
            SearchTab.TabIndex = 2;
            SearchTab.Text = "Search";
            SearchTab.UseVisualStyleBackColor = false;
            SearchTab.Click += SearchTab_Click;
            // 
            // Saving
            // 
            Saving.Controls.Add(SavingButton);
            Saving.Location = new Point(3, 199);
            Saving.Name = "Saving";
            Saving.Size = new Size(214, 59);
            Saving.TabIndex = 5;
            // 
            // SavingButton
            // 
            SavingButton.BackColor = Color.FromArgb(23, 24, 29);
            SavingButton.BackgroundImageLayout = ImageLayout.Zoom;
            SavingButton.Cursor = Cursors.Hand;
            SavingButton.Font = new Font("Microsoft YaHei", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            SavingButton.ForeColor = Color.White;
            SavingButton.Image = Properties.Resources.saveicon;
            SavingButton.ImageAlign = ContentAlignment.MiddleLeft;
            SavingButton.Location = new Point(-4, -5);
            SavingButton.Name = "SavingButton";
            SavingButton.Padding = new Padding(10, 0, 0, 0);
            SavingButton.Size = new Size(242, 70);
            SavingButton.TabIndex = 2;
            SavingButton.Text = "Save";
            SavingButton.UseVisualStyleBackColor = false;
            SavingButton.Click += SavingButton_Click;
            // 
            // ExportPDF
            // 
            ExportPDF.Controls.Add(ExportPDFButton);
            ExportPDF.Location = new Point(3, 264);
            ExportPDF.Name = "ExportPDF";
            ExportPDF.Size = new Size(214, 59);
            ExportPDF.TabIndex = 8;
            // 
            // ExportPDFButton
            // 
            ExportPDFButton.BackColor = Color.FromArgb(23, 24, 29);
            ExportPDFButton.BackgroundImageLayout = ImageLayout.Zoom;
            ExportPDFButton.Cursor = Cursors.Hand;
            ExportPDFButton.Font = new Font("Microsoft YaHei", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ExportPDFButton.ForeColor = Color.White;
            ExportPDFButton.Image = Properties.Resources.pdfIcon;
            ExportPDFButton.ImageAlign = ContentAlignment.MiddleLeft;
            ExportPDFButton.Location = new Point(-4, -5);
            ExportPDFButton.Name = "ExportPDFButton";
            ExportPDFButton.Padding = new Padding(10, 0, 0, 0);
            ExportPDFButton.Size = new Size(242, 70);
            ExportPDFButton.TabIndex = 2;
            ExportPDFButton.Text = "Export PDF";
            ExportPDFButton.UseVisualStyleBackColor = false;
            ExportPDFButton.Click += ExportPDFButton_Click;
            // 
            // AddImage
            // 
            AddImage.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            AddImage.BackColor = Color.DarkSlateGray;
            AddImage.BackgroundImageLayout = ImageLayout.Zoom;
            AddImage.Cursor = Cursors.Hand;
            AddImage.FlatAppearance.BorderSize = 0;
            AddImage.FlatStyle = FlatStyle.Flat;
            AddImage.Font = new Font("Microsoft YaHei", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AddImage.ForeColor = Color.White;
            AddImage.Image = Properties.Resources._2661440;
            AddImage.ImageAlign = ContentAlignment.MiddleLeft;
            AddImage.Location = new Point(616, 3);
            AddImage.Name = "AddImage";
            AddImage.Padding = new Padding(10, 0, 0, 0);
            AddImage.Size = new Size(161, 42);
            AddImage.TabIndex = 2;
            AddImage.Text = "Add Image";
            AddImage.TextAlign = ContentAlignment.MiddleRight;
            AddImage.UseVisualStyleBackColor = true;
            AddImage.Click += AddImage_Click;
            // 
            // pictureBox
            // 
            pictureBox.Cursor = Cursors.Hand;
            pictureBox.Image = Properties.Resources.imagePlaceHolder;
            pictureBox.InitialImage = Properties.Resources.imagePlaceHolder;
            pictureBox.Location = new Point(0, 0);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(556, 556);
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox.TabIndex = 4;
            pictureBox.TabStop = false;
            pictureBox.DragDrop += pictureBox_DragDrop;
            pictureBox.DragEnter += pictureBox_DragEnter;
            pictureBox.Paint += pictureBox_Paint;
            pictureBox.MouseDown += pictureBox_MouseDown;
            pictureBox.MouseMove += pictureBox_MouseMove;
            pictureBox.MouseUp += pictureBox_MouseUp;
            // 
            // PicturePanel
            // 
            PicturePanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            PicturePanel.BackColor = Color.Transparent;
            PicturePanel.Controls.Add(pictureBox);
            PicturePanel.Location = new Point(-4, -3);
            PicturePanel.Name = "PicturePanel";
            PicturePanel.Size = new Size(561, 559);
            PicturePanel.TabIndex = 5;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button1.BackColor = Color.DarkSlateGray;
            button1.BackgroundImageLayout = ImageLayout.Zoom;
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Microsoft YaHei", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(12, 259);
            button1.Name = "button1";
            button1.Padding = new Padding(10, 0, 0, 0);
            button1.Size = new Size(157, 42);
            button1.TabIndex = 8;
            button1.Text = "Crop";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // ControlsGroup
            // 
            ControlsGroup.Anchor = AnchorStyles.Right;
            ControlsGroup.Controls.Add(label1);
            ControlsGroup.Controls.Add(ShapeComboBox);
            ControlsGroup.Controls.Add(button1);
            ControlsGroup.Controls.Add(MedicalState);
            ControlsGroup.Controls.Add(FilterText);
            ControlsGroup.Controls.Add(FilterSelect);
            ControlsGroup.Controls.Add(UndoButton);
            ControlsGroup.Controls.Add(AddNoteButton);
            ControlsGroup.Controls.Add(AddVoiceRecordButton);
            ControlsGroup.Controls.Add(ReportButton);
            ControlsGroup.Controls.Add(RedoButton);
            ControlsGroup.Controls.Add(ColorMapTitle);
            ControlsGroup.Controls.Add(ColorMapComboBox);
            ControlsGroup.Controls.Add(CMThreshold);
            ControlsGroup.Controls.Add(ThresholdTitle);
            ControlsGroup.Controls.Add(InvertColorsButton);
            ControlsGroup.Font = new Font("Microsoft YaHei", 9F);
            ControlsGroup.ForeColor = Color.White;
            ControlsGroup.Location = new Point(604, 50);
            ControlsGroup.Name = "ControlsGroup";
            ControlsGroup.Size = new Size(181, 496);
            ControlsGroup.TabIndex = 7;
            ControlsGroup.TabStop = false;
            ControlsGroup.Text = "Options";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft YaHei", 9F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 77);
            label1.Name = "label1";
            label1.Size = new Size(44, 17);
            label1.TabIndex = 19;
            label1.Text = "Shape";
            // 
            // ShapeComboBox
            // 
            ShapeComboBox.AllowDrop = true;
            ShapeComboBox.Anchor = AnchorStyles.Top;
            ShapeComboBox.BackColor = SystemColors.ButtonFace;
            ShapeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            ShapeComboBox.ForeColor = Color.FromArgb(23, 24, 29);
            ShapeComboBox.FormattingEnabled = true;
            ShapeComboBox.Items.AddRange(new object[] { "Rectangle", "Ellipse", "Triangle" });
            ShapeComboBox.Location = new Point(92, 73);
            ShapeComboBox.Name = "ShapeComboBox";
            ShapeComboBox.Size = new Size(81, 25);
            ShapeComboBox.TabIndex = 18;
            ShapeComboBox.SelectedIndexChanged += ShapeComboBox_SelectedIndexChanged;
            // 
            // MedicalState
            // 
            MedicalState.AutoSize = true;
            MedicalState.Location = new Point(12, 349);
            MedicalState.Name = "MedicalState";
            MedicalState.Size = new Size(94, 17);
            MedicalState.TabIndex = 9;
            MedicalState.Text = "Medical State: ";
            // 
            // FilterText
            // 
            FilterText.Anchor = AnchorStyles.Top;
            FilterText.AutoSize = true;
            FilterText.Font = new Font("Microsoft YaHei", 9F);
            FilterText.ForeColor = Color.White;
            FilterText.Location = new Point(12, 151);
            FilterText.Name = "FilterText";
            FilterText.Size = new Size(36, 17);
            FilterText.TabIndex = 17;
            FilterText.Text = "Filter";
            // 
            // FilterSelect
            // 
            FilterSelect.AllowDrop = true;
            FilterSelect.Anchor = AnchorStyles.Top;
            FilterSelect.BackColor = SystemColors.ButtonFace;
            FilterSelect.DropDownStyle = ComboBoxStyle.DropDownList;
            FilterSelect.ForeColor = Color.FromArgb(23, 24, 29);
            FilterSelect.FormattingEnabled = true;
            FilterSelect.Items.AddRange(new object[] { "None", "Red ", "Blue", "Green ", "Magenta" });
            FilterSelect.Location = new Point(92, 147);
            FilterSelect.Name = "FilterSelect";
            FilterSelect.Size = new Size(81, 25);
            FilterSelect.TabIndex = 16;
            FilterSelect.SelectedIndexChanged += FilterSelect_SelectedIndexChanged;
            // 
            // UndoButton
            // 
            UndoButton.Anchor = AnchorStyles.Bottom;
            UndoButton.Cursor = Cursors.Hand;
            UndoButton.Image = Properties.Resources.undo;
            UndoButton.Location = new Point(47, 23);
            UndoButton.Name = "UndoButton";
            UndoButton.Size = new Size(32, 32);
            UndoButton.TabIndex = 11;
            UndoButton.TabStop = false;
            UndoButton.Click += UndoButton_Click;
            // 
            // AddNoteButton
            // 
            AddNoteButton.Anchor = AnchorStyles.Bottom;
            AddNoteButton.Cursor = Cursors.Hand;
            AddNoteButton.Image = Properties.Resources.note;
            AddNoteButton.Location = new Point(26, 445);
            AddNoteButton.Name = "AddNoteButton";
            AddNoteButton.Size = new Size(32, 32);
            AddNoteButton.TabIndex = 13;
            AddNoteButton.TabStop = false;
            AddNoteButton.Click += AddNoteButton_Click;
            // 
            // AddVoiceRecordButton
            // 
            AddVoiceRecordButton.Anchor = AnchorStyles.Bottom;
            AddVoiceRecordButton.Cursor = Cursors.Hand;
            AddVoiceRecordButton.Image = Properties.Resources.voiceRecord;
            AddVoiceRecordButton.Location = new Point(76, 445);
            AddVoiceRecordButton.Name = "AddVoiceRecordButton";
            AddVoiceRecordButton.Size = new Size(32, 32);
            AddVoiceRecordButton.TabIndex = 14;
            AddVoiceRecordButton.TabStop = false;
            // 
            // ReportButton
            // 
            ReportButton.Anchor = AnchorStyles.Bottom;
            ReportButton.Cursor = Cursors.Hand;
            ReportButton.Image = Properties.Resources.report1;
            ReportButton.Location = new Point(124, 445);
            ReportButton.Name = "ReportButton";
            ReportButton.Size = new Size(32, 32);
            ReportButton.TabIndex = 15;
            ReportButton.TabStop = false;
            ReportButton.Click += ReportButton_Click;
            // 
            // RedoButton
            // 
            RedoButton.Anchor = AnchorStyles.Bottom;
            RedoButton.Cursor = Cursors.Hand;
            RedoButton.Image = Properties.Resources.redo;
            RedoButton.Location = new Point(106, 23);
            RedoButton.Name = "RedoButton";
            RedoButton.Size = new Size(32, 32);
            RedoButton.TabIndex = 12;
            RedoButton.TabStop = false;
            RedoButton.Click += RedoButton_Click;
            // 
            // ColorMapTitle
            // 
            ColorMapTitle.Anchor = AnchorStyles.Top;
            ColorMapTitle.AutoSize = true;
            ColorMapTitle.Font = new Font("Microsoft YaHei", 9F);
            ColorMapTitle.ForeColor = Color.White;
            ColorMapTitle.Location = new Point(12, 113);
            ColorMapTitle.Name = "ColorMapTitle";
            ColorMapTitle.Size = new Size(71, 17);
            ColorMapTitle.TabIndex = 10;
            ColorMapTitle.Text = "Color Map";
            // 
            // ColorMapComboBox
            // 
            ColorMapComboBox.AllowDrop = true;
            ColorMapComboBox.Anchor = AnchorStyles.Top;
            ColorMapComboBox.BackColor = SystemColors.ButtonFace;
            ColorMapComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            ColorMapComboBox.ForeColor = Color.FromArgb(23, 24, 29);
            ColorMapComboBox.FormattingEnabled = true;
            ColorMapComboBox.Items.AddRange(new object[] { "None", "Red ", "Blue", "Green ", "Magenta" });
            ColorMapComboBox.Location = new Point(92, 109);
            ColorMapComboBox.Name = "ColorMapComboBox";
            ColorMapComboBox.Size = new Size(81, 25);
            ColorMapComboBox.TabIndex = 6;
            ColorMapComboBox.SelectedIndexChanged += ColorMapComboBox_SelectedIndexChanged;
            // 
            // CMThreshold
            // 
            CMThreshold.Anchor = AnchorStyles.Top;
            CMThreshold.BackColor = Color.White;
            CMThreshold.Font = new Font("Microsoft YaHei", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CMThreshold.Location = new Point(92, 186);
            CMThreshold.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            CMThreshold.Name = "CMThreshold";
            CMThreshold.Size = new Size(81, 23);
            CMThreshold.TabIndex = 8;
            CMThreshold.TextAlign = HorizontalAlignment.Center;
            CMThreshold.ValueChanged += CMThreshold_ValueChanged;
            // 
            // ThresholdTitle
            // 
            ThresholdTitle.Anchor = AnchorStyles.Top;
            ThresholdTitle.AutoSize = true;
            ThresholdTitle.Font = new Font("Microsoft YaHei", 9F);
            ThresholdTitle.ForeColor = Color.White;
            ThresholdTitle.Location = new Point(12, 190);
            ThresholdTitle.Name = "ThresholdTitle";
            ThresholdTitle.Size = new Size(66, 17);
            ThresholdTitle.TabIndex = 9;
            ThresholdTitle.Text = "Threshold";
            // 
            // InvertColorsButton
            // 
            InvertColorsButton.Anchor = AnchorStyles.Top;
            InvertColorsButton.AutoSize = true;
            InvertColorsButton.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            InvertColorsButton.Font = new Font("Microsoft YaHei", 9F);
            InvertColorsButton.ForeColor = Color.White;
            InvertColorsButton.Location = new Point(12, 225);
            InvertColorsButton.Name = "InvertColorsButton";
            InvertColorsButton.RightToLeft = RightToLeft.Yes;
            InvertColorsButton.Size = new Size(102, 21);
            InvertColorsButton.TabIndex = 7;
            InvertColorsButton.Text = "Invert Colors";
            InvertColorsButton.TextAlign = ContentAlignment.MiddleCenter;
            InvertColorsButton.UseVisualStyleBackColor = true;
            InvertColorsButton.CheckedChanged += InvertColorsButton_CheckedChanged;
            // 
            // drawerAnimationTimer
            // 
            drawerAnimationTimer.Interval = 10;
            drawerAnimationTimer.Tick += drawerAnimationTimer_Tick;
            // 
            // MainScreenPanel
            // 
            MainScreenPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            MainScreenPanel.Controls.Add(AddImage);
            MainScreenPanel.Controls.Add(ControlsGroup);
            MainScreenPanel.Controls.Add(PicturePanel);
            MainScreenPanel.Location = new Point(3, 3);
            MainScreenPanel.Name = "MainScreenPanel";
            MainScreenPanel.Size = new Size(1430, 1030);
            MainScreenPanel.TabIndex = 8;
            // 
            // tabControl1
            // 
            tabControl1.Appearance = TabAppearance.FlatButtons;
            tabControl1.Controls.Add(editingTabPage);
            tabControl1.Controls.Add(comparisonTabPage);
            tabControl1.Controls.Add(searchTabPage);
            tabControl1.ImeMode = ImeMode.Off;
            tabControl1.ItemSize = new Size(0, 1);
            tabControl1.Location = new Point(218, 40);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(817, 568);
            tabControl1.TabIndex = 2;
            // 
            // editingTabPage
            // 
            editingTabPage.BackColor = Color.DarkSlateGray;
            editingTabPage.Controls.Add(MainScreenPanel);
            editingTabPage.Location = new Point(4, 5);
            editingTabPage.Name = "editingTabPage";
            editingTabPage.Padding = new Padding(3);
            editingTabPage.Size = new Size(809, 559);
            editingTabPage.TabIndex = 0;
            editingTabPage.Text = "Coloring";
            // 
            // comparisonTabPage
            // 
            comparisonTabPage.BackColor = Color.DarkSlateGray;
            comparisonTabPage.Controls.Add(comparisonPanel);
            comparisonTabPage.Location = new Point(4, 5);
            comparisonTabPage.Name = "comparisonTabPage";
            comparisonTabPage.Padding = new Padding(3);
            comparisonTabPage.Size = new Size(809, 559);
            comparisonTabPage.TabIndex = 1;
            comparisonTabPage.Text = "Comparing";
            // 
            // comparisonPanel
            // 
            comparisonPanel.Controls.Add(AfterLabel);
            comparisonPanel.Controls.Add(BeforeLabel);
            comparisonPanel.Controls.Add(ComparePanel2);
            comparisonPanel.Controls.Add(ComparePanel1);
            comparisonPanel.Controls.Add(CompareButton);
            comparisonPanel.Dock = DockStyle.Fill;
            comparisonPanel.Location = new Point(3, 3);
            comparisonPanel.Name = "comparisonPanel";
            comparisonPanel.Size = new Size(803, 553);
            comparisonPanel.TabIndex = 12;
            // 
            // AfterLabel
            // 
            AfterLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            AfterLabel.AutoSize = true;
            AfterLabel.Font = new Font("Microsoft YaHei", 14F, FontStyle.Bold);
            AfterLabel.ForeColor = Color.White;
            AfterLabel.Location = new Point(585, 35);
            AfterLabel.Name = "AfterLabel";
            AfterLabel.Size = new Size(61, 26);
            AfterLabel.TabIndex = 10;
            AfterLabel.Text = "After";
            // 
            // BeforeLabel
            // 
            BeforeLabel.AutoSize = true;
            BeforeLabel.Font = new Font("Microsoft YaHei", 14F, FontStyle.Bold);
            BeforeLabel.ForeColor = Color.White;
            BeforeLabel.Location = new Point(156, 35);
            BeforeLabel.Name = "BeforeLabel";
            BeforeLabel.Size = new Size(75, 26);
            BeforeLabel.TabIndex = 11;
            BeforeLabel.Text = "Before";
            // 
            // ComparePanel2
            // 
            ComparePanel2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ComparePanel2.BackColor = Color.Transparent;
            ComparePanel2.BorderStyle = BorderStyle.FixedSingle;
            ComparePanel2.Controls.Add(comparePictureBox2);
            ComparePanel2.Location = new Point(437, 67);
            ComparePanel2.Name = "ComparePanel2";
            ComparePanel2.Size = new Size(350, 350);
            ComparePanel2.TabIndex = 6;
            // 
            // comparePictureBox2
            // 
            comparePictureBox2.Cursor = Cursors.Hand;
            comparePictureBox2.Dock = DockStyle.Fill;
            comparePictureBox2.Image = Properties.Resources.imagePlaceHolder;
            comparePictureBox2.InitialImage = Properties.Resources.imagePlaceHolder;
            comparePictureBox2.Location = new Point(0, 0);
            comparePictureBox2.Name = "comparePictureBox2";
            comparePictureBox2.Size = new Size(348, 348);
            comparePictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            comparePictureBox2.TabIndex = 4;
            comparePictureBox2.TabStop = false;
            comparePictureBox2.Click += comparePictureBox2_Click;
            // 
            // ComparePanel1
            // 
            ComparePanel1.BackColor = Color.Transparent;
            ComparePanel1.BorderStyle = BorderStyle.FixedSingle;
            ComparePanel1.Controls.Add(comparePictureBox1);
            ComparePanel1.Location = new Point(21, 67);
            ComparePanel1.Name = "ComparePanel1";
            ComparePanel1.Size = new Size(347, 350);
            ComparePanel1.TabIndex = 7;
            // 
            // comparePictureBox1
            // 
            comparePictureBox1.Cursor = Cursors.Hand;
            comparePictureBox1.Dock = DockStyle.Fill;
            comparePictureBox1.Image = Properties.Resources.imagePlaceHolder;
            comparePictureBox1.InitialImage = Properties.Resources.imagePlaceHolder;
            comparePictureBox1.Location = new Point(0, 0);
            comparePictureBox1.Name = "comparePictureBox1";
            comparePictureBox1.Size = new Size(345, 348);
            comparePictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            comparePictureBox1.TabIndex = 4;
            comparePictureBox1.TabStop = false;
            comparePictureBox1.Click += comparePictureBox1_Click;
            // 
            // CompareButton
            // 
            CompareButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            CompareButton.BackColor = Color.FromArgb(23, 24, 29);
            CompareButton.Font = new Font("Segoe UI", 21F);
            CompareButton.ForeColor = Color.White;
            CompareButton.Location = new Point(336, 467);
            CompareButton.Name = "CompareButton";
            CompareButton.Padding = new Padding(0, 0, 0, 5);
            CompareButton.Size = new Size(134, 46);
            CompareButton.TabIndex = 8;
            CompareButton.Text = "Compare";
            CompareButton.TextAlign = ContentAlignment.MiddleCenter;
            CompareButton.Click += CompareButton_Click;
            // 
            // searchTabPage
            // 
            searchTabPage.BackColor = Color.DarkSlateGray;
            searchTabPage.Controls.Add(selectDirectoryButton);
            searchTabPage.Controls.Add(listViewResults);
            searchTabPage.Controls.Add(btnSearch);
            searchTabPage.Controls.Add(txtQuery);
            searchTabPage.Controls.Add(txtDirectory);
            searchTabPage.Location = new Point(4, 5);
            searchTabPage.Name = "searchTabPage";
            searchTabPage.Padding = new Padding(3);
            searchTabPage.Size = new Size(809, 559);
            searchTabPage.TabIndex = 2;
            searchTabPage.Text = "tabPage3";
            // 
            // selectDirectoryButton
            // 
            selectDirectoryButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            selectDirectoryButton.BackColor = Color.FromArgb(23, 24, 29);
            selectDirectoryButton.Cursor = Cursors.Hand;
            selectDirectoryButton.FlatAppearance.BorderSize = 0;
            selectDirectoryButton.FlatStyle = FlatStyle.Flat;
            selectDirectoryButton.Font = new Font("Microsoft YaHei", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            selectDirectoryButton.ForeColor = Color.White;
            selectDirectoryButton.Location = new Point(67, 35);
            selectDirectoryButton.Name = "selectDirectoryButton";
            selectDirectoryButton.Size = new Size(75, 27);
            selectDirectoryButton.TabIndex = 4;
            selectDirectoryButton.Text = "Browse";
            selectDirectoryButton.UseVisualStyleBackColor = false;
            selectDirectoryButton.Click += selectDirectoryButton_Click;
            // 
            // listViewResults
            // 
            listViewResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listViewResults.BackColor = Color.DarkSlateGray;
            listViewResults.BorderStyle = BorderStyle.FixedSingle;
            listViewResults.Font = new Font("Microsoft YaHei", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listViewResults.ForeColor = Color.White;
            listViewResults.Location = new Point(67, 169);
            listViewResults.Name = "listViewResults";
            listViewResults.ShowItemToolTips = true;
            listViewResults.Size = new Size(675, 366);
            listViewResults.SmallImageList = imageList;
            listViewResults.TabIndex = 3;
            listViewResults.UseCompatibleStateImageBehavior = false;
            listViewResults.ColumnClick += listViewResults_ColumnClick;
            listViewResults.MouseDoubleClick += listViewResults_MouseDoubleClick;
            // 
            // imageList
            // 
            imageList.ColorDepth = ColorDepth.Depth32Bit;
            imageList.ImageSize = new Size(64, 64);
            imageList.TransparentColor = Color.Transparent;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            btnSearch.BackColor = Color.FromArgb(23, 24, 29);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Microsoft YaHei", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(213, 127);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 27);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtQuery
            // 
            txtQuery.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtQuery.Location = new Point(67, 129);
            txtQuery.Name = "txtQuery";
            txtQuery.Size = new Size(140, 23);
            txtQuery.TabIndex = 1;
            // 
            // txtDirectory
            // 
            txtDirectory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtDirectory.Location = new Point(148, 37);
            txtDirectory.Name = "txtDirectory";
            txtDirectory.Size = new Size(273, 23);
            txtDirectory.TabIndex = 0;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(1035, 608);
            Controls.Add(Drawer);
            Controls.Add(TopBar);
            Controls.Add(tabControl1);
            FormBorderStyle = FormBorderStyle.None;
            KeyPreview = true;
            MinimumSize = new Size(1035, 608);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            KeyDown += Form2_KeyDown;
            KeyUp += Form2_KeyUp;
            TopBar.ResumeLayout(false);
            TopBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DrawerButton).EndInit();
            Drawer.ResumeLayout(false);
            Editing.ResumeLayout(false);
            Comparison.ResumeLayout(false);
            Search.ResumeLayout(false);
            Saving.ResumeLayout(false);
            ExportPDF.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            PicturePanel.ResumeLayout(false);
            ControlsGroup.ResumeLayout(false);
            ControlsGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)UndoButton).EndInit();
            ((System.ComponentModel.ISupportInitialize)AddNoteButton).EndInit();
            ((System.ComponentModel.ISupportInitialize)AddVoiceRecordButton).EndInit();
            ((System.ComponentModel.ISupportInitialize)ReportButton).EndInit();
            ((System.ComponentModel.ISupportInitialize)RedoButton).EndInit();
            ((System.ComponentModel.ISupportInitialize)CMThreshold).EndInit();
            MainScreenPanel.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            editingTabPage.ResumeLayout(false);
            comparisonTabPage.ResumeLayout(false);
            comparisonPanel.ResumeLayout(false);
            comparisonPanel.PerformLayout();
            ComparePanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)comparePictureBox2).EndInit();
            ComparePanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)comparePictureBox1).EndInit();
            searchTabPage.ResumeLayout(false);
            searchTabPage.PerformLayout();
            ResumeLayout(false);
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
        private Label FilterText;
        private ComboBox FilterSelect;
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
        private Button button1;
        private Label label1;
        private ComboBox ShapeComboBox;
    }
}