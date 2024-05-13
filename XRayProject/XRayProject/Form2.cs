using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;

namespace XRayProject {
    public partial class Form2 : Form {
        #region UI Related Variables
        private const int cGrip = 16;
        private const int cCaption = 32;
        Point offset;
        bool drawerExpanded = true;
        Color RectangleBorderColor = Color.Black;
        #endregion

        #region Main Definitions
        private List<Rectangle> selectedRegions = new List<Rectangle>();
        private List<Rectangle> deletedSelectedRegions = new List<Rectangle>();
        private Point startPoint = new Point(0, 0);
        private bool isMouseDown = false;
        private int currentColorMapIndex = 0;
        private int IndicesOffset = 0;
        private int currentRectangleIndex = -1;
        #endregion

        #region Color Maps
        private List<Color[]> colorMaps = new List<Color[]>()
        {
              new Color[] { Color.Red, Color.Green, Color.Blue },
              new Color[] { Color.Cyan,Color.Magenta,Color.Yellow},
              new Color[] { Color.Orange, Color.Purple, Color.Teal},
              new Color[] { Color.Orchid, Color.DarkKhaki, Color.Azure },
        };
        #endregion

        public Form2() {
            InitializeComponent();
            this.AllowDrop = true;
            this.DragEnter += new DragEventHandler(pictureBox_DragEnter!);
            this.DragDrop += new DragEventHandler(pictureBox_DragDrop!);
        }

        private void Form2_Load(object sender, EventArgs e) {
            // Initializing
            ColorMapComboBox.SelectedIndex = 0;
            CMThreshold.Value = 20;
        }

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
                if (Drawer.Width <= 63) {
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
            if (selectedRegions.Count != 0 && pictureBox.Image != null) {
                for (int i = 0; i < selectedRegions.Count; i++) {
                    using (Pen pen = new Pen(RectangleBorderColor, 2)) {
                        e.Graphics.DrawRectangle(pen, selectedRegions[i]);
                    }

                    Bitmap bitmap = (Bitmap)pictureBox.Image;

                    // Calculate the scaling factors
                    float scaleX = (float)bitmap.Width / pictureBox.ClientSize.Width;
                    float scaleY = (float)bitmap.Height / pictureBox.ClientSize.Height;

                    // Calculate the average brightness of the selected area
                    float averageBrightness = 0f;
                    int pixelCount = 0;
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
        #endregion

        #region Color Mapping Logic
        private Color MapColor(double brightness, double averageBrightness) {
            // Spectrum
            Color lowColor = colorMaps[currentColorMapIndex][Math.Abs(IndicesOffset - 2)];
            Color mediumColor = colorMaps[currentColorMapIndex][Math.Abs(IndicesOffset - 1)];
            Color highColor = colorMaps[currentColorMapIndex][Math.Abs(IndicesOffset - 0)];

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

    }
}