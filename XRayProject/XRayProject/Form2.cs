using iText.IO.Image;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using XRayProject.Properties;
using Image = System.Drawing.Image;

namespace XRayProject {
    public partial class Form2 : Form {
        #region UI Related Variables
        private const int cGrip = 16;
        private const int cCaption = 32;
        Point offset;
        bool drawerExpanded = true;
        Color RectangleBorderColor = Color.GreenYellow;
        #endregion

        #region Main Definitions
        private TextOnImageDialog textOnImageDialog = new TextOnImageDialog();
        private List<Rectangle> selectedRegions = new List<Rectangle>();
        private List<Rectangle> deletedSelectedRegions = new List<Rectangle>();
        private Point startPoint = new Point(0, 0);
        private bool isMouseDown = false;
        private int currentRectangleIndex = -1;
        private int currentColorMapIndex = 0;
        private int currentFilterIndex = 0;
        private int IndicesOffset = 0;
        #endregion

        #region Color Maps
        private List<Color[]> colorMaps = new List<Color[]>()
        {
              new Color[] { Color.Transparent, Color.Transparent, Color.Transparent }, // None
              new Color[] { Color.Red, Color.Green, Color.Blue }, //RGB
              new Color[] { Color.Cyan,Color.Magenta,Color.Yellow}, //CMY
              new Color[] { Color.Orange, Color.Purple, Color.Teal}, // OPT
              new Color[] { Color.Pink, Color.DarkKhaki, Color.AliceBlue}, //OTHER

              //new Color[] { Color.Transparent, Color.Transparent,Color.Red }, 
              //new Color[] { Color.Transparent, Color.Transparent,Color.Blue}, 
              //new Color[] { Color.Transparent, Color.Transparent,Color.Green }, 
              //new Color[] { Color.Transparent, Color.Transparent,Color.Magenta}, 

        };
        #endregion

        #region Form Loading
        public Form2() {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.AllowDrop = true;
            this.DragEnter += new DragEventHandler(pictureBox_DragEnter!);
            this.DragDrop += new DragEventHandler(pictureBox_DragDrop!);
            ColorMapComboBox.SelectedIndex = 0;
            CMThreshold.Value = 25;
        }

        private void Form2_Load(object sender, EventArgs e) {

        }
        #endregion

        #region Dragging and Resizing the Window
        private void TopBar_MouseDown(object sender, MouseEventArgs e) {
            if (e.Button == MouseButtons.Left) {
                offset = e.Location;
            }
        }

        private void TopBar_MouseMove(object sender, MouseEventArgs e) {
            if (e.Button == MouseButtons.Left) {
                this.Left = Cursor.Position.X - offset.X;
                this.Top = Cursor.Position.Y - offset.Y;
            }
        }

        protected override void WndProc(ref Message m) {
            if (m.Msg == 0x84) // WM_NCHITTEST
            {
                Point pos = new Point(m.LParam.ToInt32());
                pos = this.PointToClient(pos);

                // Adjust for anchored components
                foreach (Control control in this.Controls) {
                    if (control.Anchor == (AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom)) {
                        if (pos.X >= control.Left && pos.X <= control.Right && pos.Y >= control.Top && pos.Y <= control.Bottom) {
                            m.Result = (IntPtr)1; // HTCLIENT
                            return;
                        }
                    }
                }

                if (pos.Y < cCaption) {
                    m.Result = (IntPtr)2; // HTCAPTION
                    return;
                }

                if (pos.X >= this.ClientSize.Width - cGrip && pos.Y >= this.ClientSize.Height - cGrip) {
                    m.Result = (IntPtr)17; // HTBOTTOMRIGHT
                    return;
                }
            }

            base.WndProc(ref m);
        }
        #endregion

        #region Drawer Animation
        private void drawerButton_Click(object sender, EventArgs e) {
            drawerAnimationTimer.Start();
        }

        private void drawerAnimationTimer_Tick(object sender, EventArgs e) {
            if (drawerExpanded) {
                Drawer.Width -= drawerAnimationTimer.Interval;
                MainScreenPanel.Location = new Point(MainScreenPanel.Location.X - drawerAnimationTimer.Interval, MainScreenPanel.Location.Y);
                MainScreenPanel.Width += drawerAnimationTimer.Interval;
                if (Drawer.Width <= 59) {
                    drawerExpanded = false;
                    drawerAnimationTimer.Stop();
                }
            }
            else {
                Drawer.Width += drawerAnimationTimer.Interval;
                MainScreenPanel.Location = new Point(MainScreenPanel.Location.X + drawerAnimationTimer.Interval, MainScreenPanel.Location.Y);
                MainScreenPanel.Width -= drawerAnimationTimer.Interval;
                if (Drawer.Width >= 217) {
                    drawerExpanded = true;
                    drawerAnimationTimer.Stop();
                }
            }
        }
        #endregion

        #region Dragging and Dropping an Image
        private void pictureBox_DragEnter(object sender, DragEventArgs e) {

            if (e.Data!.GetDataPresent(DataFormats.FileDrop)) {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files.Length == 1 && IsImageFile(files[0])) {
                    e.Effect = DragDropEffects.Copy;
                }
                else {
                    e.Effect = DragDropEffects.None;
                }
            }
            else {
                e.Effect = DragDropEffects.None;
            }
        }

        private void pictureBox_DragDrop(object sender, DragEventArgs e) {
            if (e.Data!.GetDataPresent(DataFormats.FileDrop)) {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files.Length == 1 && IsImageFile(files[0])) {
                    pictureBox.Image = Image.FromFile(files[0]);
                }
            }
        }

        private bool IsImageFile(string filePath) {
            string extension = Path.GetExtension(filePath);
            if (string.IsNullOrEmpty(extension))
                return false;

            string[] validExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
            return validExtensions.Contains(extension.ToLower());
        }
        #endregion

        #region Buttons and DropDown Lists
        private void AddImage_Click(object sender, EventArgs e) {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files (*.png;*.jpg;*.jpeg;*.gif;*.bmp)|*.png;*.jpg;*.jpeg;*.gif;*.bmp|All Files (*.*)|*.*";
            if (openFileDialog.ShowDialog() == DialogResult.OK) {
                string imagePath = openFileDialog.FileName;
                pictureBox.Image = Image.FromFile(imagePath);
            }
        }
        private void SavingButton_Click(object sender, EventArgs e) {
            if (pictureBox.Image != null && selectedRegions.Count != 0) {
                Bitmap bitmap = new Bitmap(pictureBox.Width, pictureBox.Height);

                pictureBox.DrawToBitmap(bitmap, new Rectangle(0, 0, pictureBox.Width, pictureBox.Height));

                using (Graphics g = Graphics.FromImage(bitmap)) {
                    for (int i = 0; i < selectedRegions.Count; i++) {
                        using (Pen pen = new Pen(RectangleBorderColor, 2)) {
                            g.DrawRectangle(pen, selectedRegions[i]);
                        }
                    }
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Image Files (*.png;*.jpg;*.bmp)|*.png;*.jpg;*.bmp|All files (*.*)|*.*";
                saveFileDialog.FileName = "XRayImage";
                DialogResult result = saveFileDialog.ShowDialog();

                if (result == DialogResult.OK) {
                    bitmap.Save(saveFileDialog.FileName);
                }
            }
        }
        private void ColorMapComboBox_SelectedIndexChanged(object sender, EventArgs e) {
            currentColorMapIndex = ColorMapComboBox.SelectedIndex;
            pictureBox.Invalidate();
        }
        private void InvertColorsButton_CheckedChanged(object sender, EventArgs e) {
            if (InvertColorsButton.Checked) {
                IndicesOffset = 2;
            }
            else {
                IndicesOffset = 0;
            }
            pictureBox.Invalidate();

        }
        private void CMThreshold_ValueChanged(object sender, EventArgs e) {
            pictureBox.Invalidate();
        }
        private void UndoButton_Click(object sender, EventArgs e) {
            if (selectedRegions.Count != 0) {
                deletedSelectedRegions.Add(selectedRegions[selectedRegions.Count - 1]);
                selectedRegions.RemoveAt(selectedRegions.Count - 1);
                currentRectangleIndex--;
                pictureBox.Invalidate();
            }
        }
        private void RedoButton_Click(object sender, EventArgs e) {
            if (deletedSelectedRegions.Count != 0) {
                selectedRegions.Add(deletedSelectedRegions[deletedSelectedRegions.Count - 1]);
                deletedSelectedRegions.RemoveAt(deletedSelectedRegions.Count - 1);
                currentRectangleIndex++;
                pictureBox.Invalidate();
            }
        }
        private async void AddNoteButton_Click(object sender, EventArgs e) {
            await Task.Run(() => textOnImageDialog.ShowDialog());
            if (textOnImageDialog.EnteredText != null) {
                DrawTextOnImage(textOnImageDialog.EnteredText, pictureBox.Image);
                pictureBox.Invalidate();
            }

        }
        private void ChangeRedoUndoButtonColorsBasedOnState() {
            UndoButton.Image = selectedRegions.Count == 0 ? Resources.undoGreyedOut : Resources.undo;
            RedoButton.Image = deletedSelectedRegions.Count == 0 ? Resources.redoGreyedOut : Resources.redo;
        }
        #endregion

        #region Drawing Implementation
        private void pictureBox_MouseDown(object sender, MouseEventArgs e) {
            deletedSelectedRegions.Clear();
            currentRectangleIndex++;
            isMouseDown = true;
            startPoint = e.Location;
            selectedRegions.Add(new Rectangle());
        }

        private void pictureBox_MouseUp(object sender, MouseEventArgs e) {
            isMouseDown = false;
        }

        private void pictureBox_MouseMove(object sender, MouseEventArgs e) {
            if (isMouseDown) {
                int width = Math.Abs(e.Location.X - startPoint.X);
                int height = Math.Abs(e.Location.Y - startPoint.Y);
                int x = Math.Min(startPoint.X, e.Location.X);
                int y = Math.Min(startPoint.Y, e.Location.Y);
                selectedRegions[currentRectangleIndex] = new Rectangle(x, y, width, height);
                pictureBox.Invalidate();
            }
        }

        private void pictureBox_Paint(object sender, PaintEventArgs e) {
            ChangeRedoUndoButtonColorsBasedOnState();
            if (pictureBox.Image != null) {
                if(currentFilterIndex != 0) {
                    Bitmap bitmap = (Bitmap)pictureBox.Image;

                    // Calculate the scaling factors
                    float scaleX = (float)bitmap.Width / pictureBox.ClientSize.Width;
                    float scaleY = (float)bitmap.Height / pictureBox.ClientSize.Height;
                    for (int x = 0; x < pictureBox.ClientSize.Width; x++) {
                        for (int y = 0; y < pictureBox.ClientSize.Height; y++) {
                            int imageX = (int)(x * scaleX);
                            int imageY = (int)(y * scaleY);
                            if (imageX >= 0 && imageX < bitmap.Width && imageY >= 0 && imageY < bitmap.Height) {
                                Color currentColor = bitmap.GetPixel(imageX, imageY);
                                Color mappedColor = MapColor(currentColor.GetBrightness(), 0.5f,true);
                                Brush brush = new SolidBrush(mappedColor);
                                e.Graphics.FillRectangle(brush, x, y, 1, 1);
                                brush.Dispose();
                            }
                        }
                    }
                }

                for (int i = 0; i < selectedRegions.Count; i++) {
                    using (Pen pen = new Pen(RectangleBorderColor, 2)) {
                        e.Graphics.DrawRectangle(pen, selectedRegions[i]);
                    }
                    if (currentColorMapIndex != 0) {
                        Bitmap bitmap = (Bitmap)pictureBox.Image;

                        // Calculate the scaling factors
                        float scaleX = (float)bitmap.Width / pictureBox.ClientSize.Width;
                        float scaleY = (float)bitmap.Height / pictureBox.ClientSize.Height;

                        // Calculate the average brightness of the selected area
                        int pixelCount = 0;
                        float averageBrightness = 0f;

                        for (int y = selectedRegions[i].Y; y < selectedRegions[i].Y + selectedRegions[i].Height; y++) {
                            for (int x = selectedRegions[i].X; x < selectedRegions[i].X + selectedRegions[i].Width; x++) {
                                // Calculate the corresponding pixel position in the image
                                int imageX = (int)(x * scaleX);
                                int imageY = (int)(y * scaleY);
                                if (imageX >= 0 && imageX < bitmap.Width && imageY >= 0 && imageY < bitmap.Height) {
                                    Color currentColor = bitmap.GetPixel(imageX, imageY);
                                    averageBrightness += currentColor.GetBrightness();
                                    pixelCount++;
                                }
                            }
                        }
                        averageBrightness /= pixelCount;

                        // Map colors based on average brightness using interpolation
                        for (int y = selectedRegions[i].Y; y < selectedRegions[i].Y + selectedRegions[i].Height; y++) {
                            for (int x = selectedRegions[i].X; x < selectedRegions[i].X + selectedRegions[i].Width; x++) {
                                // Calculate the corresponding pixel position in the image
                                int imageX = (int)(x * scaleX);
                                int imageY = (int)(y * scaleY);
                                if (imageX >= 0 && imageX < bitmap.Width && imageY >= 0 && imageY < bitmap.Height) {
                                    Color currentColor = bitmap.GetPixel(imageX, imageY);
                                    Color mappedColor = MapColor(currentColor.GetBrightness(), averageBrightness);
                                    Brush brush = new SolidBrush(mappedColor);
                                    e.Graphics.FillRectangle(brush, x, y, 1, 1);
                                    brush.Dispose();
                                }
                            }
                        }
                    }
                }
            }
        }

        
        #endregion

        #region Color Mapping Logic
        private Color MapColor(double brightness, double averageBrightness,bool isFilter = false) {

            // Spectrum
            Color lowColor = colorMaps[!isFilter ? currentColorMapIndex:currentFilterIndex][Math.Abs(IndicesOffset - 2)];
            Color mediumColor = colorMaps[!isFilter ? currentColorMapIndex: currentFilterIndex][Math.Abs(IndicesOffset - 1)];
            Color highColor = colorMaps[!isFilter ? currentColorMapIndex: currentFilterIndex][Math.Abs(IndicesOffset - 0)];

            double percentageDifferenceFromAverage = (double)CMThreshold.Value / 100;
            double highThreshold = averageBrightness * (1 + percentageDifferenceFromAverage);
            double lowThreshold = averageBrightness * (1 - percentageDifferenceFromAverage);

            double adjustedHighThreshold = Math.Min(1.0, highThreshold);
            double adjustedLowThreshold = Math.Max(0.0, lowThreshold);

            if (brightness >= adjustedHighThreshold) {
                // Interpolate between mediumColor and highColor based on brightness level
                return InterpolateColor(brightness, adjustedHighThreshold, 1.0, mediumColor, highColor);
            }
            else if (brightness >= adjustedLowThreshold) {
                // Interpolate between lowColor and mediumColor based on brightness level
                return InterpolateColor(brightness, adjustedLowThreshold, adjustedHighThreshold, lowColor, mediumColor);
            }
            else {
                // Use lowColor for low brightness level
                return lowColor;
            }
        }

        private Color InterpolateColor(double value, double minValue, double maxValue, Color minColor, Color maxColor) {
            // Normalize value to range [0, 1]
            double normalizedValue;
            if (maxValue != minValue) {
                normalizedValue = (value - minValue) / (maxValue - minValue);
            }
            else {
                normalizedValue = value;
            }

            // Interpolate between minColor and maxColor based on normalized value
            int red = (int)(minColor.R + (maxColor.R - minColor.R) * normalizedValue);
            int green = (int)(minColor.G + (maxColor.G - minColor.G) * normalizedValue);
            int blue = (int)(minColor.B + (maxColor.B - minColor.B) * normalizedValue);

            return Color.FromArgb(red, green, blue);
        }
        #endregion

        #region Text On Image
        private void DrawTextOnImage(string text, Image image) {
            if (image != null) {
                using (Graphics g = Graphics.FromImage(image)) {
                    using (Font font = new Font("Arial", 12)) {
                        SizeF textSize = g.MeasureString(text, font);
                        int x = 10;
                        int y = image.Height - (int)textSize.Height - 10;
                        g.DrawString(text, font, Brushes.Yellow, x, y);
                    }
                }
            }
        }
        #endregion

        #region Export PDF
        private void ExportToPdf(string filePath) {
            //SaveFileDialog saveFileDialog = new SaveFileDialog();
            //saveFileDialog.Filter = "PDF Files (*.pdf)|*.pdf";
            //if (saveFileDialog.ShowDialog() == DialogResult.OK) {
            //    ExportToPdf(saveFileDialog.FileName);
            //}
            using (PdfWriter writer = new PdfWriter(filePath))
            using (PdfDocument pdf = new PdfDocument(writer))
            using (Document document = new Document(pdf)) {
                Paragraph paragraph = new Paragraph("Your exported content goes here.");
                document.Add(paragraph);

                if (pictureBox.Image != null) {
                    using (MemoryStream ms = new MemoryStream()) {
                        pictureBox.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                        byte[] imageBytes = ms.ToArray();
                        ImageData data = ImageDataFactory.Create(imageBytes);

                        try {
                            iText.Kernel.Pdf.Xobject.PdfImageXObject pdfImage = new iText.Kernel.Pdf.Xobject.PdfImageXObject(data);
                            document.Add(new iText.Layout.Element.Image(pdfImage));
                        }
                        catch (Exception ex) {
                            MessageBox.Show("Error adding image to PDF: " + ex.Message);
                        }
                    }
                }
            }
        }
        #endregion
        private void EditingMenu_Click(object sender, EventArgs e) {

        }
        private void SearchTab_Click(object sender, EventArgs e) {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) {
            currentFilterIndex = comboBox1.SelectedIndex;
            pictureBox.Invalidate();
        }
    }
}