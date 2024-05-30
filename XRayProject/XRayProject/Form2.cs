using Emgu.CV.Structure;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using System.Collections;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using XRayProject.Properties;
using Ellipse =  XRayProject.Shapes.Ellipse;
using Triangle =  XRayProject.Shapes.Triangle;
using Color = System.Drawing.Color;
using Image = System.Drawing.Image;

namespace XRayProject
{


    public partial class Form2 : Form
    {
        #region UI Related Variables
        private const int cGrip = 16;
        private const int cCaption = 32;
        Point offset;
        bool drawerExpanded = true;
        Color RectangleBorderColor = Color.OrangeRed;
        Crop? crop;
        bool cropShown;

        #endregion

        #region Main Definitions
        private enum Shape
        {
            Rectangle,
            Ellipse,
            Triangle
        }
        private Shape currentShape = Shape.Rectangle;
        private TextOnImageDialog textOnImageDialog = new TextOnImageDialog();
        private writeReportDialog reportDialog = new writeReportDialog();
        private List<dynamic> selectedRegions = new List<dynamic>();
        private List<dynamic> deletedSelectedRegions = new List<dynamic>();

        private Point startPoint = new Point(0, 0);
        private bool isMouseDown = false;
        private int currentShapeIndex = -1;
        private int currentColorMapIndex = 0;
        private int currentFilterIndex = 0;
        private int IndicesOffset = 0;
        private int sortColumn = -1;
        private bool sortAscending = true;
        private bool makeSymetric = false;
        private Image? image;
        #endregion

        #region Color Maps
        private List<Color[]> colorMaps = new List<Color[]>()
        {
              new Color[] { Color.Transparent, Color.Transparent, Color.Transparent }, // None
              //new Color[] { Color.Red, Color.Green, Color.Blue }, //RGB
              //new Color[] { Color.Cyan,Color.Magenta,Color.Yellow}, //CMY
              //new Color[] { Color.Orange, Color.Purple, Color.Teal}, // OPT
              //new Color[] { Color.Pink, Color.DarkKhaki, Color.AliceBlue}, //OTHER

              new Color[] { Color.Transparent, Color.Transparent,Color.Red },
              new Color[] { Color.Transparent, Color.Transparent,Color.Blue},
              new Color[] { Color.Transparent, Color.Transparent,Color.Green},
              new Color[] { Color.Transparent, Color.Transparent,Color.Magenta},

        };
        #endregion

        #region Form Loading
        public Form2()
        {

            InitializeComponent();
            InitializeImageList();
            InitializeListView();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.AllowDrop = true;
            this.DragEnter += new DragEventHandler(pictureBox_DragEnter!);
            this.DragDrop += new DragEventHandler(pictureBox_DragDrop!);
            ColorMapComboBox.SelectedIndex = 0;
            FilterSelect.SelectedIndex = 0;
            ShapeComboBox.SelectedIndex = 0;
            CMThreshold.Value = 25;

        }



        private void Form2_Load(object sender, EventArgs e)
        {

            txtDirectory.Text = "C:\\Users\\ccsmu\\Desktop\\Container\\Multimedia";

        }
        #endregion

        #region Dragging and Resizing the Window
        private void TopBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                offset = e.Location;
            }
        }

        private void TopBar_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left = Cursor.Position.X - offset.X;
                this.Top = Cursor.Position.Y - offset.Y;
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x84) // WM_NCHITTEST
            {
                Point pos = new Point(m.LParam.ToInt32());
                pos = this.PointToClient(pos);

                // Adjust for anchored components
                foreach (Control control in this.Controls)
                {
                    if (control.Anchor == (AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom))
                    {
                        if (pos.X >= control.Left && pos.X <= control.Right && pos.Y >= control.Top && pos.Y <= control.Bottom)
                        {
                            m.Result = (IntPtr)1; // HTCLIENT
                            return;
                        }
                    }
                }

                if (pos.Y < cCaption)
                {
                    m.Result = (IntPtr)2; // HTCAPTION
                    return;
                }

                if (pos.X >= this.ClientSize.Width - cGrip && pos.Y >= this.ClientSize.Height - cGrip)
                {
                    m.Result = (IntPtr)17; // HTBOTTOMRIGHT
                    return;
                }
            }

            base.WndProc(ref m);
        }
        #endregion

        #region Drawer Animation
        private void drawerButton_Click(object sender, EventArgs e)
        {
            drawerAnimationTimer.Start();
        }

        private void drawerAnimationTimer_Tick(object sender, EventArgs e)
        {
            if (drawerExpanded)
            {
                Drawer.Width -= drawerAnimationTimer.Interval;
                tabControl1.Location = new Point(tabControl1.Location.X - drawerAnimationTimer.Interval, tabControl1.Location.Y);
                tabControl1.Width += drawerAnimationTimer.Interval;
                if (Drawer.Width <= 61)
                {
                    drawerExpanded = false;
                    drawerAnimationTimer.Stop();
                }
            }
            else
            {
                Drawer.Width += drawerAnimationTimer.Interval;
                tabControl1.Location = new Point(tabControl1.Location.X + drawerAnimationTimer.Interval, tabControl1.Location.Y);
                tabControl1.Width -= drawerAnimationTimer.Interval;
                if (Drawer.Width >= 217)
                {
                    drawerExpanded = true;
                    drawerAnimationTimer.Stop();
                }
            }
        }
        #endregion

        #region Dragging and Dropping an Image
        private void pictureBox_DragEnter(object sender, DragEventArgs e)
        {

            if (e.Data!.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files.Length == 1 && IsImageFile(files[0]))
                {
                    e.Effect = DragDropEffects.Copy;
                }
                else
                {
                    e.Effect = DragDropEffects.None;
                }
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void pictureBox_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data!.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files.Length == 1 && IsImageFile(files[0]))
                {
                    image = Image.FromFile(files[0]);
                    pictureBox.Image = Image.FromFile(files[0]);
                }

            }
        }

        private bool IsImageFile(string filePath)
        {
            string extension = Path.GetExtension(filePath);
            if (string.IsNullOrEmpty(extension))
                return false;

            string[] validExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
            return validExtensions.Contains(extension.ToLower());
        }
        #endregion

        #region Buttons and DropDown Lists
        private void AddImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files (*.png;*.jpg;*.jpeg;*.gif;*.bmp)|*.png;*.jpg;*.jpeg;*.gif;*.bmp|All Files (*.*)|*.*";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string imagePath = openFileDialog.FileName;
                image = Image.FromFile(imagePath);
                pictureBox.Image = Image.FromFile(imagePath);
            }

        }
        private void SavingButton_Click(object sender, EventArgs e)
        {
            if (pictureBox.Image != null && (selectedRegions.Count != 0 || textOnImageDialog.EnteredText != null))
            {
                Bitmap bitmap = new Bitmap(pictureBox.Width, pictureBox.Height);

                pictureBox.DrawToBitmap(bitmap, new Rectangle(0, 0, pictureBox.Width, pictureBox.Height));

                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    for (int i = 0; i < selectedRegions.Count; i++)
                    {
                        using (Pen pen = new Pen(RectangleBorderColor, 2))
                        {
                            g.DrawRectangle(pen, selectedRegions[i]);
                        }
                    }
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Image Files (*.png;*.jpg;*.bmp)|*.png;*.jpg;*.bmp|All files (*.*)|*.*";
                saveFileDialog.FileName = "XRayImage";
                DialogResult result = saveFileDialog.ShowDialog();

                if (result == DialogResult.OK)
                {
                    bitmap.Save(saveFileDialog.FileName);
                }
            }
            else
            {
                MessageBox.Show("You have to edit the image in order to save it.");
            }
        }
        private void ColorMapComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentColorMapIndex = ColorMapComboBox.SelectedIndex;
            pictureBox.Invalidate();
        }
        private void ShapeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentShape = Enum.GetValues<Shape>().ElementAt(ShapeComboBox.SelectedIndex);
        }
        private void FilterSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentFilterIndex = FilterSelect.SelectedIndex;
            pictureBox.Invalidate();
        }
        private void InvertColorsButton_CheckedChanged(object sender, EventArgs e)
        {
            if (InvertColorsButton.Checked)
            {
                IndicesOffset = 2;
            }
            else
            {
                IndicesOffset = 0;
            }
            pictureBox.Invalidate();

        }
        private void CMThreshold_ValueChanged(object sender, EventArgs e)
        {
            pictureBox.Invalidate();
        }
        private void UndoButton_Click(object sender, EventArgs e)
        {
            if (selectedRegions.Count != 0)
            {
                deletedSelectedRegions.Add(selectedRegions[selectedRegions.Count - 1]);
                selectedRegions.RemoveAt(selectedRegions.Count - 1);
                currentShapeIndex--;
                pictureBox.Invalidate();
            }
        }
        private void RedoButton_Click(object sender, EventArgs e)
        {
            if (deletedSelectedRegions.Count != 0)
            {
                selectedRegions.Add(deletedSelectedRegions[deletedSelectedRegions.Count - 1]);
                deletedSelectedRegions.RemoveAt(deletedSelectedRegions.Count - 1);
                currentShapeIndex++;
                pictureBox.Invalidate();
            }
        }
        private async void AddNoteButton_Click(object sender, EventArgs e)
        {
            await Task.Run(() => textOnImageDialog.ShowDialog());
            if (textOnImageDialog.EnteredText != null)
            {
                DrawTextOnImage(textOnImageDialog.EnteredText, pictureBox.Image);
                pictureBox.Invalidate();
            }

        }
        private void ChangeRedoUndoButtonColorsBasedOnState()
        {
            UndoButton.Image = selectedRegions.Count == 0 ? Resources.undoGreyedOut : Resources.undo;
            RedoButton.Image = deletedSelectedRegions.Count == 0 ? Resources.redoGreyedOut : Resources.redo;
        }
        #endregion

        #region Drawing Implementation
        private void pictureBox_MouseDown(object sender, MouseEventArgs e)
        {

            deletedSelectedRegions.Clear();
            isMouseDown = true;
            startPoint = e.Location;
            currentShapeIndex++;
            if (currentShape == Shape.Rectangle)
            {
                selectedRegions.Add(new Rectangle());
            }
            else if (currentShape == Shape.Ellipse)
            {
                selectedRegions.Add(new Ellipse());
            }
        }

        private void pictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            isMouseDown = false;
        }

        private void pictureBox_MouseMove(object sender, MouseEventArgs e)
        {

            if (isMouseDown)
            {
                int width = Math.Abs(e.Location.X - startPoint.X);
                int height = Math.Abs(e.Location.Y - startPoint.Y);
                int x = Math.Min(startPoint.X, e.Location.X);
                int y = Math.Min(startPoint.Y, e.Location.Y);
                if (currentShape == Shape.Rectangle)
                {
                    if (makeSymetric)
                    {
                        int side = (int)MathF.Min(width, height);
                        selectedRegions[currentShapeIndex] = new Rectangle(x, y, side, side);
                    }
                    else
                    {
                        selectedRegions[currentShapeIndex] = new Rectangle(x, y, width, height);

                    }
                    pictureBox.Invalidate();
                }
                else if (currentShape == Shape.Ellipse)
                {
                    if (makeSymetric)
                    {
                        int radius = (int)MathF.Min(width, height);
                        selectedRegions[currentShapeIndex] = new Ellipse(x, y, radius, radius);
                    }
                    else
                    {
                        selectedRegions[currentShapeIndex] = new Ellipse(x, y, width, height);

                    }
                    pictureBox.Invalidate();
                }

            }
        }

        private void pictureBox_Paint(object sender, PaintEventArgs e)
        {
            ChangeRedoUndoButtonColorsBasedOnState();
            if (pictureBox.Image != null)
            {
                if (currentFilterIndex != 0)
                {
                    Bitmap bitmap = (Bitmap)pictureBox.Image;

                    // Calculate the scaling factors
                    float scaleX = (float)bitmap.Width / pictureBox.ClientSize.Width;
                    float scaleY = (float)bitmap.Height / pictureBox.ClientSize.Height;
                    for (int x = 0; x < pictureBox.ClientSize.Width; x++)
                    {
                        for (int y = 0; y < pictureBox.ClientSize.Height; y++)
                        {
                            int imageX = (int)(x * scaleX);
                            int imageY = (int)(y * scaleY);
                            if (imageX >= 0 && imageX < bitmap.Width && imageY >= 0 && imageY < bitmap.Height)
                            {
                                Color currentColor = bitmap.GetPixel(imageX, imageY);
                                Color mappedColor = MapColor(currentColor.GetBrightness(), 0.5f, true);
                                Brush brush = new SolidBrush(mappedColor);
                                e.Graphics.FillRectangle(brush, x, y, 1, 1);
                                brush.Dispose();
                            }
                        }
                    }
                }




                for (int i = 0; i < selectedRegions.Count; i++)
                {
                    if (selectedRegions[i] is Rectangle)
                    {
                        using (Pen pen = new Pen(RectangleBorderColor, 2))
                        {
                            e.Graphics.DrawRectangle(pen, selectedRegions[i]);
                        }
                    }
                    if (selectedRegions[i] is Ellipse)
                    {
                        using (Pen pen = new Pen(RectangleBorderColor, 2))
                        {
                            e.Graphics.DrawEllipse(pen, selectedRegions[i].X, selectedRegions[i].Y, selectedRegions[i].Width, selectedRegions[i].Height);
                            GraphicsPath graphicsPath = new GraphicsPath();

                        }
                    }

                    Bitmap bitmap = (Bitmap)pictureBox.Image;

                    // Calculate the scaling factors
                    float scaleX = (float)bitmap.Width / pictureBox.ClientSize.Width;
                    float scaleY = (float)bitmap.Height / pictureBox.ClientSize.Height;

                    // Calculate the average brightness of the selected area
                    int pixelCount = 0;
                    float averageBrightness = 0f;

                    for (int y = selectedRegions[i].Y; y < selectedRegions[i].Y + selectedRegions[i].Height; y++)
                    {
                        for (int x = selectedRegions[i].X; x < selectedRegions[i].X + selectedRegions[i].Width; x++)
                        {
                            // Calculate the corresponding pixel position in the image
                            int imageX = (int)(x * scaleX);
                            int imageY = (int)(y * scaleY);
                            if (imageX >= 0 && imageX < bitmap.Width && imageY >= 0 && imageY < bitmap.Height)
                            {
                                Color currentColor = bitmap.GetPixel(imageX, imageY);
                                averageBrightness += currentColor.GetBrightness();
                                pixelCount++;
                            }
                        }
                    }
                    averageBrightness /= pixelCount;


                    //MedicalState.Text = averageBrightness.ToString();
                    if (averageBrightness >= 0.45)
                    {
                        MedicalState.Text = "Medical State:\n Severe Inflammation";// + averageBrightness.ToString();
                    }
                    else if (averageBrightness < 0.45 && averageBrightness >= 0.35)
                    {
                        MedicalState.Text = "Medical State:\n Inflammation";// + averageBrightness.ToString();
                    }
                    else if (averageBrightness < 0.35)
                    {
                        MedicalState.Text = "Medical State:\n Healthy";// + averageBrightness.ToString();
                    }
                    if (currentColorMapIndex != 0)
                    {
                        // Map colors based on average brightness using interpolation

                        for (int y = selectedRegions[i].Y; y < selectedRegions[i].Y + selectedRegions[i].Height; y++)
                        {
                            for (int x = selectedRegions[i].X; x < selectedRegions[i].X + selectedRegions[i].Width; x++)
                            {
                                // Calculate the corresponding pixel position in the image
                                int imageX = (int)(x * scaleX);
                                int imageY = (int)(y * scaleY);
                                if (imageX >= 0 && imageX < bitmap.Width && imageY >= 0 && imageY < bitmap.Height)
                                {
                                    Color currentColor = bitmap.GetPixel(imageX, imageY);
                                    Color mappedColor = MapColor(currentColor.GetBrightness(), averageBrightness);
                                    Brush brush = new SolidBrush(mappedColor);
                                    if (selectedRegions[i] is Rectangle)
                                        e.Graphics.FillRectangle(brush, x, y, 1, 1);
                                    else if (selectedRegions[i] is Ellipse)
                                    {
                                        if (selectedRegions[i].WithinEllipse(x, y))
                                        {
                                            e.Graphics.FillRectangle(brush, x, y, 1, 1);
                                        }
                                    }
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
        private Color MapColor(double brightness, double averageBrightness, bool isFilter = false)
        {

            // Spectrum
            Color lowColor = colorMaps[!isFilter ? currentColorMapIndex : currentFilterIndex][Math.Abs(IndicesOffset - 2)];
            Color mediumColor = colorMaps[!isFilter ? currentColorMapIndex : currentFilterIndex][Math.Abs(IndicesOffset - 1)];
            Color highColor = colorMaps[!isFilter ? currentColorMapIndex : currentFilterIndex][Math.Abs(IndicesOffset - 0)];

            double percentageDifferenceFromAverage = (double)CMThreshold.Value / 100;
            double highThreshold = averageBrightness * (1 + percentageDifferenceFromAverage);
            double lowThreshold = averageBrightness * (1 - percentageDifferenceFromAverage);

            double adjustedHighThreshold = Math.Min(1.0, highThreshold);
            double adjustedLowThreshold = Math.Max(0.0, lowThreshold);

            if (brightness >= adjustedHighThreshold)
            {
                // Interpolate between mediumColor and highColor based on brightness level
                return InterpolateColor(brightness, adjustedHighThreshold, 1.0, mediumColor, highColor);
            }
            else if (brightness >= adjustedLowThreshold)
            {
                // Interpolate between lowColor and mediumColor based on brightness level
                return InterpolateColor(brightness, adjustedLowThreshold, adjustedHighThreshold, lowColor, mediumColor);
            }
            else
            {
                // Use lowColor for low brightness level
                return lowColor;
            }
        }

        private Color InterpolateColor(double value, double minValue, double maxValue, Color minColor, Color maxColor)
        {
            // Normalize value to range [0, 1]
            double normalizedValue;
            if (maxValue != minValue)
            {
                normalizedValue = (value - minValue) / (maxValue - minValue);
            }
            else
            {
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
        private void DrawTextOnImage(string text, Image image)
        {
            if (image != null)
            {
                using (Graphics g = Graphics.FromImage(image))
                {
                    int min = Math.Min(image.Width, image.Height);
                    using (Font font = new Font("Arial", (int)Math.Sqrt(min) - 2))
                    {
                        SizeF textSize = g.MeasureString(text, font);
                        int x = 10;
                        int y = image.Height - (int)textSize.Height - 10;
                        g.DrawString(text, font, Brushes.Red, x, y);
                    }
                }
            }
        }
        #endregion

        #region Export PDF
        private void ExportToPdf(string filePath)
        {
            using (PdfWriter writer = new PdfWriter(filePath))
            using (PdfDocument pdf = new PdfDocument(writer))
            using (Document document = new Document(pdf))
            {
                iText.Kernel.Colors.Color backgroundColor = new DeviceRgb(47, 79, 79);
                document.SetBackgroundColor(backgroundColor);

                Paragraph paragraph = new Paragraph("\n\n\n" + reportDialog.ReportText);
                paragraph.SetHorizontalAlignment(iText.Layout.Properties.HorizontalAlignment.CENTER);
                document.Add(paragraph);

                Bitmap bitmap = new Bitmap(pictureBox.Width, pictureBox.Height);

                pictureBox.DrawToBitmap(bitmap, new Rectangle(0, 0, pictureBox.Width, pictureBox.Height));

                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    for (int i = 0; i < selectedRegions.Count; i++)
                    {
                        using (Pen pen = new Pen(RectangleBorderColor, 2))
                        {
                            g.DrawRectangle(pen, selectedRegions[i]);
                        }
                    }
                }

                if (pictureBox.Image != null)
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                        byte[] imageBytes = ms.ToArray();
                        ImageData data = ImageDataFactory.Create(imageBytes);

                        try
                        {
                            iText.Kernel.Pdf.Xobject.PdfImageXObject pdfImage = new iText.Kernel.Pdf.Xobject.PdfImageXObject(data);
                            document.Add(new iText.Layout.Element.Image(pdfImage));
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error adding image to PDF: " + ex.Message);
                        }
                    }
                }
            }
        }

        private void ExportPDFButton_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PDF Files (*.pdf)|*.pdf";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                ExportToPdf(saveFileDialog.FileName);
            }
        }
        #endregion

        #region Image Comparison
        private void CompareButton_Click(object sender, EventArgs e)
        {
            CompareImages();
        }

        private void CompareImages()
        {
            if (comparePictureBox1.Image == null || comparePictureBox2.Image == null)
            {
                MessageBox.Show("Both images must be loaded before comparison.");
                return;
            }

            Bitmap bitmap1 = new Bitmap(comparePictureBox1.Image);
            Bitmap bitmap2 = new Bitmap(comparePictureBox2.Image);

            if (bitmap1.Width != bitmap2.Width || bitmap1.Height != bitmap2.Height)
            {
                MessageBox.Show("Both images must have the same dimensions.");
                return;
            }

            float totalBrightnessDifference = 0f;
            int pixelCount = 0;

            for (int y = 0; y < bitmap1.Height; y++)
            {
                for (int x = 0; x < bitmap1.Width; x++)
                {
                    Color color1 = bitmap1.GetPixel(x, y);
                    Color color2 = bitmap2.GetPixel(x, y);

                    float brightness1 = color1.GetBrightness();
                    float brightness2 = color2.GetBrightness();

                    totalBrightnessDifference += brightness2 - brightness1; // Subtract image2 from image1
                    pixelCount++;
                }
            }

            float averageBrightnessDifference = totalBrightnessDifference / pixelCount;

            string medicalState;
            if (averageBrightnessDifference < 0)
            {
                medicalState = "The patient's condition has improved."; // darker image
            }
            else if (averageBrightnessDifference > 0)
            {
                medicalState = "The patient's condition has worsened."; // lighter image
            }
            else
            {
                medicalState = "The patient's condition is the same.";  // same lightness
            }

            MessageBox.Show(medicalState);
        }

        private void comparePictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files (*.png;*.jpg;*.jpeg;*.gif;*.bmp)|*.png;*.jpg;*.jpeg;*.gif;*.bmp|All Files (*.*)|*.*";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string imagePath = openFileDialog.FileName;
                comparePictureBox1.Image = Image.FromFile(imagePath);
            }
        }

        private void comparePictureBox2_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files (*.png;*.jpg;*.jpeg;*.gif;*.bmp)|*.png;*.jpg;*.jpeg;*.gif;*.bmp|All Files (*.*)|*.*";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string imagePath = openFileDialog.FileName;
                comparePictureBox2.Image = Image.FromFile(imagePath);
            }
        }
        #endregion

        #region Tab Navigation Buttons
        private void EditingMenu_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = editingTabPage;
        }
        private void SearchTab_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = searchTabPage;
        }
        private void ComparisonTab_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = comparisonTabPage;
        }
        #endregion

        #region Medical Report
        private void ReportButton_Click(object sender, EventArgs e)
        {
            reportDialog.ShowDialog();
        }
        #endregion

        #region Search
        private void InitializeImageList()
        {
            imageList.Images.Clear();
            imageList = new ImageList();
            imageList.ImageSize = new Size(48, 48); // Set the size of the thumbnails
            imageList.ColorDepth = ColorDepth.Depth32Bit;
        }

        private void InitializeListView()
        {
            listViewResults.View = View.Details;
            listViewResults.Columns.Add("Name", (int)(listViewResults.Size.Width * 0.4));
            listViewResults.Columns.Add("Size (KB)", (int)(listViewResults.Size.Width * 0.2));
            listViewResults.Columns.Add("Modification Date", (int)(listViewResults.Size.Width * 0.375));
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string directory = txtDirectory.Text;
            string query = txtQuery.Text;

            if (Directory.Exists(directory))
            {
                var files = Directory.GetFiles(directory, "*.*", SearchOption.AllDirectories)
                    .Where(f => new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".pdf", ".zip", ".rar", ".tar", ".tar.gz" }.Contains(Path.GetExtension(f).ToLower()) &&
                                Path.GetFileName(f).Contains(query, StringComparison.OrdinalIgnoreCase))
                    .Select(f => new FileInfo(f))
                    .OrderBy(f => f.Length) // Sort by size
                    .ThenBy(f => f.LastWriteTime) // Then by modification date
                    .ToList();

                listViewResults.Items.Clear();
                imageList.Images.Clear();
                int imageIndex = 0;

                foreach (var file in files)
                {
                    ListViewItem item = new ListViewItem("  " + file.Name);
                    item.Tag = file.FullName;
                    item.SubItems.Add((file.Length / 1024).ToString()); // Size in KB
                    item.SubItems.Add(file.LastWriteTime.ToString());

                    // Generate a thumbnail for the image
                    if (!file.Name.Contains(".pdf") && !file.Name.Contains(".zip") && !file.Name.Contains(".rar") && !file.Name.Contains(".tar") && !file.Name.Contains(".tar.gz"))
                    {
                        Image thumbnail = GenerateThumbnail(file.FullName);
                        imageList.Images.Add(thumbnail);
                        item.ImageIndex = imageIndex++; // Correctly set ImageIndex
                    }
                    else if (file.Name.Contains(".pdf"))
                    {
                        imageList.Images.Add(Resources.pdfIcon);
                        item.ImageIndex = imageIndex++;
                    }
                    else
                    {
                        imageList.Images.Add(Resources.compressedIcon);
                        item.ImageIndex = imageIndex++;
                    }
                    listViewResults.Items.Add(item);
                    listViewResults.LargeImageList = imageList;
                    listViewResults.SmallImageList = imageList;
                    listViewResults.Refresh();
                }
            }
            else
            {
                MessageBox.Show("Directory does not exist.");
            }
        }

        private Image GenerateThumbnail(string imagePath)
        {
            using (Image image = Image.FromFile(imagePath))
            {
                return image.GetThumbnailImage(64, 64, () => false, IntPtr.Zero);
            }
        }

        private void listViewResults_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (listViewResults.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = listViewResults.SelectedItems[0];
                string filePath = selectedItem.Tag.ToString();
                if (!filePath.Contains(".pdf") && !filePath.Contains(".zip") && !filePath.Contains(".rar") && !filePath.Contains(".tar") && !filePath.Contains(".tar.gz"))
                {
                    imageOptionsDialog customDialog = new imageOptionsDialog();

                    DialogResult dialogResult = customDialog.ShowDialog();

                    switch (dialogResult)
                    {
                        case DialogResult.Yes:
                            pictureBox.Image = new Bitmap(filePath);
                            tabControl1.SelectedTab = editingTabPage;
                            break;
                        case DialogResult.No:
                            ShowImagePreview(filePath, selectedItem.Name);
                            break;
                        case DialogResult.Cancel:
                            break;
                    }
                }
                else
                {
                    Process.Start("cmd", $"/c start \"\" \"{filePath}\"");
                }
            }
        }

        private void ShowImagePreview(string filePath, string fileName)
        {
            Form imagePreviewForm = new Form
            {
                Text = Path.GetFileName(filePath),
                Size = new Size(800, 600),
                StartPosition = FormStartPosition.CenterParent,
                Name = fileName,
                BackColor = Color.DarkSlateGray
            };

            PictureBox pictureBox = new PictureBox
            {
                Dock = DockStyle.Fill,
                Image = Image.FromFile(filePath),
                SizeMode = PictureBoxSizeMode.Zoom
            };

            imagePreviewForm.Controls.Add(pictureBox);
            imagePreviewForm.ShowDialog();
        }

        private void selectDirectoryButton_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
            {
                DialogResult result = folderBrowserDialog.ShowDialog();

                if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(folderBrowserDialog.SelectedPath))
                {
                    txtDirectory.Text = folderBrowserDialog.SelectedPath;
                }
            }
        }

        private void listViewResults_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            if (e.Column == sortColumn)
            {
                sortAscending = !sortAscending;
            }
            else
            {
                sortColumn = e.Column;
                sortAscending = true;
            }

            listViewResults.ListViewItemSorter = new ListViewItemComparer(e.Column, sortAscending);
        }

        private class ListViewItemComparer : IComparer
        {
            private int col;
            private bool orderAscending;

            public ListViewItemComparer(int column, bool orderAscending)
            {
                col = column;
                this.orderAscending = orderAscending;
            }

            public int Compare(object x, object y)
            {
                int returnVal = -1;
                ListViewItem listViewItemX = x as ListViewItem;
                ListViewItem listViewItemY = y as ListViewItem;

                if (col == 1) // Size column
                {
                    int sizeX = int.Parse(listViewItemX.SubItems[col].Text);
                    int sizeY = int.Parse(listViewItemY.SubItems[col].Text);
                    returnVal = sizeX.CompareTo(sizeY);
                }
                else if (col == 2) // Modification Date column
                {
                    DateTime dateX = DateTime.Parse(listViewItemX.SubItems[col].Text);
                    DateTime dateY = DateTime.Parse(listViewItemY.SubItems[col].Text);
                    returnVal = dateX.CompareTo(dateY);
                }
                else // Name column
                {
                    returnVal = string.Compare(listViewItemX.SubItems[col].Text, listViewItemY.SubItems[col].Text);
                }

                if (!orderAscending)
                {
                    returnVal *= -1;
                }

                return returnVal;
            }
        }

        #endregion

        #region Crop
        private void button1_Click(object sender, EventArgs e)
        {
            if (image != null && !cropShown)
            {
                Crop crop = new Crop(image);
                crop.FormClosed += Crop_FormClosed;
                crop.OnCropImage += crop_OnCropImage;
                crop.Show();
                cropShown = true;
            }
        }

        private void crop_OnCropImage(object? sender, Crop.OnCropImageArgs e)
        {

            if (e.croppedImage != null)
            {
                pictureBox.Image = new Bitmap(e.croppedImage);
                pictureBox.Invalidate();
            }
        }

        private void Crop_FormClosed(object? sender, FormClosedEventArgs e)
        {
            cropShown = false;
        }
        #endregion




        private void Form2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.ControlKey)
            {
                makeSymetric = true;

            }

        }

        private void Form2_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.ControlKey)
            {
                makeSymetric = false;
            }
        }
    }
}

//this.tabControl1.Appearance = TabAppearance.FlatButtons;
//this.tabControl1.ItemSize = new Size(0, 1);
//this.tabControl1.SizeMode = TabSizeMode.Fixed;
//
//this.listViewResults.DrawColumnHeader += new DrawListViewColumnHeaderEventHandler(this.listViewResults_DrawColumnHeader);
//private void listViewResults_DrawColumnHeader(object sender,
//                                    DrawListViewColumnHeaderEventArgs e) {
//    e.Graphics.FillRectangle(Brushes.DarkSlateGray,e.Bounds);
//    e.DrawText();
//}