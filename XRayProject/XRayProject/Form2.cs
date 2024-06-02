using Emgu.CV.Structure;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using System.Collections;
using System.Diagnostics;
using System.Windows.Forms;
using XRayProject.Properties;
using Ellipse = XRayProject.Shapes.Ellipse;
using Triangle = XRayProject.Shapes.Triangle;
using Color = System.Drawing.Color;
using Image = System.Drawing.Image;
using NAudio.Wave;
using SharpCompress.Archives;
using SharpCompress.Archives.Zip;
using SharpCompress.Common;
using SharpCompress.Writers;
using System.Runtime.InteropServices;
using AForge.Imaging.Filters;
using AForge.Imaging;
using XRayProject.Shapes;
using Timer = System.Timers.Timer;
using static iText.Layout.Borders.Border;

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
        private Point pictureBoxDefaultLocation = new Point(0, 23);
        private Size pictureBoxDefaultSize = new Size(620, 602);

        #endregion

        #region Main Definitions
        private enum Shape
        {
            Rectangle,
            Ellipse,
            Triangle,
            Curve1,
            Curve2,
            Curve3,
            Curve4
        }
        private Shape currentShape = Shape.Rectangle;
        private TextOnImageDialog textOnImageDialog = new TextOnImageDialog();
        private writeReportDialog reportDialog = new writeReportDialog();
        private FileShareOption fileShareOptionDialog = new FileShareOption();
        private List<dynamic> selectedRegions = new List<dynamic>();
        private List<dynamic> deletedSelectedRegions = new List<dynamic>();
        private Point startPoint = new Point(0, 0);
        private bool isMouseDown = false;
        private int currentShapeIndex = -1;
        private int currentColorMapIndex = 0;
        private int IndicesOffset = 0;
        private int sortColumn = -1;
        private bool sortAscending = true;
        private bool makeSymetric = false;
        private Image? image;
        private WaveInEvent? waveIn;
        private WaveFileWriter? writer;
        private WaveOutEvent? waveOut;
        private MemoryStream audioStream;
        private bool isRecording = false;
        private bool isPlaying = false;
        private bool useMultiColorMaps = false;
        private bool applyFilter = false;
        private bool applyFFT = false;
        private string? savedImagePath;
        private string? savedCompressedFilePath;
        private string? savedAudioFilePath;

        #endregion

        #region Key Listener
        private void Form2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.ControlKey)
            {
                makeSymetric = true;

            }
            if (e.Control && e.KeyCode == Keys.Z)
            {
                Undo();
                e.Handled = true;
            }
            else if (e.Control && e.KeyCode == Keys.Y)
            {
                Redo();
                e.Handled = true;
            }

        }

        private void Form2_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.ControlKey)
            {
                makeSymetric = false;
            }
        }



        #endregion

        #region Color Maps
        private List<Color[]> colorMaps = new List<Color[]>()
        {
              new Color[] { Color.Red, Color.Green, Color.Blue }, //RGB
              new Color[] { Color.Cyan,Color.Magenta,Color.Yellow}, //CMY
              new Color[] { Color.Orange, Color.Purple, Color.Teal}, // OPT
              new Color[] { Color.Pink, Color.DarkKhaki, Color.AliceBlue}, //OTHER
        };
        private Color[] singleColorMap = new Color[] { Color.Transparent, Color.Transparent, Color.Red };
        #endregion

        #region Form Loading
        public Form2()
        {

            InitializeComponent();
            InitializeImageList();
            InitializeListView();
            fileShareOptionDialog.OnFileChoose += FileShareOptionDialog_OnFileChooseAsync;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.AllowDrop = true;
            this.DragEnter += new DragEventHandler(pictureBox_DragEnter!);
            this.DragDrop += new DragEventHandler(pictureBox_DragDrop!);
            ColorMapComboBox.SelectedIndex = 0;
            ShapeComboBox.SelectedIndex = 0;
            CMThreshold.Value = 25;
            singleColorMap[2] = Color.Transparent;
            PickColorButton.BackColor = Color.Transparent;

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


                    float aspectRatio = (float)image.Width / image.Height;
                    if (aspectRatio <= 1)
                    {
                        int width = (int)(pictureBoxDefaultSize.Height * aspectRatio);
                        int x = (pictureBoxDefaultSize.Width - width) / 2;
                        pictureBox.Size = new Size(width, pictureBoxDefaultSize.Height);
                        pictureBox.Location = new Point(pictureBoxDefaultLocation.X + x, pictureBoxDefaultLocation.Y);
                    }
                    else if (aspectRatio > 1)
                    {
                        int height = (int)(pictureBoxDefaultSize.Width / aspectRatio);
                        int y = (pictureBoxDefaultSize.Height - height) / 2;
                        pictureBox.Size = new Size(pictureBoxDefaultSize.Width, height);
                        pictureBox.Location = new Point(pictureBoxDefaultLocation.X, pictureBoxDefaultLocation.Y + y);

                    }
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

                float aspectRatio = (float)image.Width / image.Height;
                if (aspectRatio <= 1)
                {
                    int width = (int)(pictureBoxDefaultSize.Height * aspectRatio);
                    int x = (pictureBoxDefaultSize.Width - width) / 2;
                    pictureBox.Size = new Size(width, pictureBoxDefaultSize.Height);
                    pictureBox.Location = new Point(pictureBoxDefaultLocation.X + x, pictureBoxDefaultLocation.Y);
                }
                else if (aspectRatio > 1)
                {
                    int height = (int)(pictureBoxDefaultSize.Width / aspectRatio);
                    int y = (pictureBoxDefaultSize.Height - height) / 2;
                    pictureBox.Size = new Size(pictureBoxDefaultSize.Width, height);
                    pictureBox.Location = new Point(pictureBoxDefaultLocation.X, pictureBoxDefaultLocation.Y + y);

                }

            }

        }
        private void SavingButton_Click(object sender, EventArgs e)
        {
            try
            {
                savedImagePath = SaveImage();
                Process.Start(new ProcessStartInfo(savedImagePath) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private string SaveImage()
        {
            if (pictureBox.Image != null && (selectedRegions.Count != 0 || textOnImageDialog.EnteredText != null))
            {
                Bitmap bitmap = RenderImage();

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Image Files (*.png;*.jpg;*.bmp)|*.png;*.jpg;*.bmp|All files (*.*)|*.*";
                saveFileDialog.FileName = "XRayImage";
                DialogResult result = saveFileDialog.ShowDialog();

                if (result == DialogResult.OK)
                {
                    bitmap.Save(saveFileDialog.FileName);
                    return saveFileDialog.FileName;
                }
                throw new Exception("Operation Canceled by user");

            }
            else
            {
                throw new Exception("You have to edit the image in order to save it.");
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
            Undo();
        }

        private void Undo()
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
            Redo();
        }

        private void Redo()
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
        private void PickColorButtonClick(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            colorDialog.ShowDialog();

            colorDialog.Color = colorDialog.Color == Color.White ? Color.Transparent : colorDialog.Color;

            singleColorMap[2] = colorDialog.Color;
            PickColorButton.BackColor = colorDialog.Color;
            pictureBox.Invalidate();
        }

        private void useMultiColorMapsCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            useMultiColorMaps = useMultiColorMapCheckBox.Checked;
            pictureBox.Invalidate();
        }

        private void ApplyFilterCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            applyFilter = ApplyFilterCheckBox.Checked;
            pictureBox.Invalidate();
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
            else if (currentShape == Shape.Triangle)
            {
                selectedRegions.Add(new Triangle());
            }
            else if (currentShape == Shape.Curve1)
            {
                selectedRegions.Add(new Curve(XRayProject.Properties.Resources.curve1));
            }
            else if (currentShape == Shape.Curve2)
            {
                selectedRegions.Add(new Curve(XRayProject.Properties.Resources.curve2));
            }
            else if (currentShape == Shape.Curve3)
            {
                selectedRegions.Add(new Curve(XRayProject.Properties.Resources.curve3));
            }
            else if (currentShape == Shape.Curve4)
            {
                selectedRegions.Add(new Curve(XRayProject.Properties.Resources.curve4));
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
                else if (currentShape == Shape.Triangle)
                {
                    if (makeSymetric)
                    {
                        int side = (int)MathF.Min(width, height);
                        selectedRegions[currentShapeIndex] = new Triangle(x, y, side, side, flipped: y < startPoint.Y);
                    }
                    else
                    {

                        selectedRegions[currentShapeIndex] = new Triangle(x, y, width, height, flipped: y < startPoint.Y);

                    }
                    pictureBox.Invalidate();
                }
                else if (currentShape == Shape.Curve1 || currentShape == Shape.Curve2 || currentShape == Shape.Curve3 || currentShape == Shape.Curve4)
                {
                    if (makeSymetric)
                    {
                        int side = (int)MathF.Min(width, height);
                        selectedRegions[currentShapeIndex].Height = side;
                        selectedRegions[currentShapeIndex].Width = side;
                        selectedRegions[currentShapeIndex].Location = new Point(x, y);
                    }
                    else
                    {

                        selectedRegions[currentShapeIndex].Height = height;
                        selectedRegions[currentShapeIndex].Width = width;
                        selectedRegions[currentShapeIndex].Location = new Point(x, y);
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


                if (applyFilter && singleColorMap[2] != Color.Transparent)
                {
                    Bitmap bitmap = (Bitmap)pictureBox.Image;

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
                                Color mappedColor = MapColor(currentColor.GetBrightness(), 0.5f);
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
                            e.Graphics.DrawEllipse(pen, selectedRegions[i].X, selectedRegions[i].Y, selectedRegions[i].Width, selectedRegions[i].Height);
                    }
                    if (selectedRegions[i] is Triangle)
                    {
                        using (Pen pen = new Pen(RectangleBorderColor, 2))
                            e.Graphics.DrawPolygon(pen, new Point[] { selectedRegions[i].A, selectedRegions[i].B, selectedRegions[i].C });
                    }
                    if (selectedRegions[i] is Curve)
                    {
                        e.Graphics.DrawImage(selectedRegions[i].CruveImage, selectedRegions[i].X, selectedRegions[i].Y, selectedRegions[i].Width, selectedRegions[i].Height);
                    }
                    Bitmap bitmap = (Bitmap)pictureBox.Image;

                    // Calculate the scaling factors
                    float scaleX = (float)bitmap.Width / pictureBox.ClientSize.Width;
                    float scaleY = (float)bitmap.Height / pictureBox.ClientSize.Height;

                    // Calculate the average brightness of the selected area
                    int pixelCount = 0;
                    float averageBrightness = 0f;
                    if (selectedRegions[i] is not Curve)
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
                    if (singleColorMap[2] != Color.Transparent || useMultiColorMaps)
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
                                    else if (selectedRegions[i] is Triangle)
                                    {
                                        if (selectedRegions[i].WithinTriangle(new Point(x, y)))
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
        private Color MapColor(double brightness, double averageBrightness)
        {

            // Spectrum
            Color lowColor = useMultiColorMaps ? colorMaps[currentColorMapIndex][Math.Abs(IndicesOffset - 2)] : singleColorMap[2];
            Color mediumColor = useMultiColorMaps ? colorMaps[currentColorMapIndex][Math.Abs(IndicesOffset - 1)] : singleColorMap[1];
            Color highColor = useMultiColorMaps ? colorMaps[currentColorMapIndex][Math.Abs(IndicesOffset - 0)] : singleColorMap[0];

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
            PdfWriter writer = new PdfWriter(filePath);
            RenderPdf(writer);
            Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
        }

        private void ExportPDFButton_Click(object sender, EventArgs e)
        {
            if (pictureBox.Image != null && (selectedRegions.Count != 0 || textOnImageDialog.Text != null) && reportDialog.ReportText != null)
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "PDF Files (*.pdf)|*.pdf";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportToPdf(saveFileDialog.FileName);
                }
            }
            else
            {
                MessageBox.Show("You must add an Xray Image and select infected regions and write a medical report before exporting to PDF.");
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

        #region Apply Fourier

        #endregion

        #region Crop
        private void CropButton_Click(object sender, EventArgs e)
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

        private void UnCrop_Click(object sender, EventArgs e)
        {
            ColorMapComboBox.SelectedIndex = 0;
            ShapeComboBox.SelectedIndex = 0;
            CMThreshold.Value = 25;
            singleColorMap[2] = Color.Transparent;
            PickColorButton.BackColor = Color.Transparent;
            useMultiColorMapCheckBox.Checked = false;
            InvertColorsButton.Checked = false;
            ApplyFilterCheckBox.Checked = false;
            FFT_ComboBox.SelectedIndex = -1;
            if (image != null)
                pictureBox.Image = image;
            pictureBox.Invalidate();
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

        #region recored 
        private void AddVoiceRecordButton_Click(object sender, EventArgs e)
        {
            isRecording = !isRecording;
            if (isRecording)
            {
                AddVoiceRecordButton.Image = XRayProject.Properties.Resources.stop_button;
                AddVoiceRecordButton.Invalidate();
                audioStream = new MemoryStream();
                waveIn = new WaveInEvent();
                waveIn.WaveFormat = new WaveFormat(44100, 1); // 44.1kHz mono
                waveIn.DataAvailable += OnDataAvailable;
                waveIn.RecordingStopped += OnRecordingStopped;

                writer = new WaveFileWriter(new IgnoreDisposeStream(audioStream), waveIn.WaveFormat);
                waveIn.StartRecording();
            }
            else
            {
                waveIn?.StopRecording();
                AddVoiceRecordButton.Image = XRayProject.Properties.Resources.voiceRecord;
                AddVoiceRecordButton.Invalidate();
            }

        }
        private void OnDataAvailable(object? sender, WaveInEventArgs e)
        {
            if (writer != null)
            {
                writer.Write(e.Buffer, 0, e.BytesRecorded);
                writer.Flush();
            }
        }

        private void OnRecordingStopped(object? sender, StoppedEventArgs e)
        {
            if (writer != null)
            {
                writer.Dispose();
                writer = null;
            }

            if (waveIn != null)
            {
                waveIn.Dispose();
                waveIn = null;
            }
            if (waveOut != null)
            {
                waveOut.Dispose();
                waveOut = null;
            }
        }

        private void PlayButton_Click(object sender, EventArgs e)
        {
            if (waveOut == null)
            {
                if (audioStream != null)
                {
                    IntializeAudioWave();
                }
            }
            else
            {
                if (waveOut.PlaybackState == PlaybackState.Playing)
                {
                    waveOut?.Pause();
                    PlayButton.Image = XRayProject.Properties.Resources.play_button1;
                    PlayButton.Invalidate();
                }
                else if (waveOut.PlaybackState == PlaybackState.Paused)
                {
                    waveOut.Play();
                    PlayButton.Image = XRayProject.Properties.Resources.stop_button;
                    PlayButton.Invalidate();
                }
                else if (waveOut.PlaybackState == PlaybackState.Stopped)
                {
                    IntializeAudioWave();

                }
            }

        }

        private void IntializeAudioWave()
        {
            audioStream.Position = 0; // Reset stream position to the beginning
            var waveReader = new WaveFileReader(audioStream);
            waveOut = new WaveOutEvent();
            waveOut.Init(waveReader);
            waveOut.Play();
            PlayButton.Image = XRayProject.Properties.Resources.stop_button;
            PlayButton.Invalidate();
            waveOut.PlaybackStopped += WaveOut_PlaybackStopped;
        }

        private void WaveOut_PlaybackStopped(object? sender, StoppedEventArgs e)
        {
            PlayButton.Image = XRayProject.Properties.Resources.play_button1;
            PlayButton.Invalidate();
        }
        #endregion

        #region Copmress Files
        private void CompressButton_Click(object sender, EventArgs e)
        {
            if (!(pictureBox.Image != null && (selectedRegions.Count != 0 || textOnImageDialog.Text != null) && reportDialog.ReportText != null))
            {
                MessageBox.Show("You must add an Xray Image and select infected regions and write a medical report before exporting to PDF.");
                return;
            }
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "ZIP files (*.zip)|*.zip";
            saveFileDialog.DefaultExt = "zip";
            saveFileDialog.AddExtension = true;
            saveFileDialog.Title = "Save Compressed Files";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                CompressFiles(saveFileDialog.FileName);
                savedCompressedFilePath = saveFileDialog.FileName;
                Process.Start(new ProcessStartInfo(savedCompressedFilePath) { UseShellExecute = true });

            }
        }

        private bool CompressFiles(string filePath)
        {
            var archiveStream = new MemoryStream();
            var archive = ZipArchive.Create();


            Bitmap bitmap = RenderImage();


            MemoryStream imageStream = new MemoryStream();

            bitmap.Save(imageStream, System.Drawing.Imaging.ImageFormat.Png);
            imageStream.Position = 0;

            archive.AddEntry("image.png", imageStream, true);
            archive.SaveTo(archiveStream, new WriterOptions(CompressionType.Deflate));


            if (audioStream != null)
            {
                audioStream.Position = 0;

                archive.AddEntry("voice.wav", audioStream, true);
                archive.SaveTo(archiveStream, new WriterOptions(CompressionType.Deflate));
            }

            MemoryStream pdfStream = new MemoryStream();
            PdfWriter writer = new PdfWriter(new IgnoreDisposeStream(pdfStream));
            RenderPdf(writer);

            pdfStream.Position = 0;
            archive.AddEntry("report.pdf", pdfStream, true);
            archive.SaveTo(archiveStream, new WriterOptions(CompressionType.Deflate));


            File.WriteAllBytes(filePath, archiveStream.ToArray());
            return true;
        }

        #endregion

        #region Render Pdf
        private void RenderPdf(PdfWriter writer)
        {
            using (PdfDocument pdf = new PdfDocument(writer))
            using (Document document = new Document(pdf))
            {
                iText.Kernel.Colors.Color backgroundColor = new DeviceRgb(47, 79, 79);
                document.SetBackgroundColor(backgroundColor);

               


                if (pictureBox.Image != null)
                {
                    Bitmap bitmap = RenderImage();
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
                Paragraph paragraph = new Paragraph("\n\n\n" + reportDialog.ReportText);
                paragraph.SetHorizontalAlignment(iText.Layout.Properties.HorizontalAlignment.CENTER);
                document.Add(paragraph);

            }
        }
        #endregion

        #region Image Rendering
        private Bitmap RenderImage()
        {
            int imageWidth = this.pictureBox.Image.Width;
            int imageHeight = this.pictureBox.Image.Height;

            Bitmap imageBitMap = new Bitmap(pictureBox.Image);
            Bitmap bitmap = new Bitmap(imageWidth, imageHeight);



            using (Graphics g = Graphics.FromImage(bitmap))
            {

                if (applyFilter && singleColorMap[2] != Color.Transparent)
                {

                    for (int x = 0; x < imageWidth; x++)
                    {
                        for (int y = 0; y < imageHeight; y++)
                        {
                            Color currentColor = imageBitMap.GetPixel(x, y);
                            Color mappedColor = MapColor(currentColor.GetBrightness(), 0.5f);
                            Brush brush = new SolidBrush(mappedColor);
                            g.FillRectangle(brush, x, y, 1, 1);
                            brush.Dispose();
                        }
                    }
                }
                else
                {
                    g.DrawImage(imageBitMap, new Rectangle(0, 0, imageWidth, imageHeight));
                }
                float scaleX = (float)imageWidth / pictureBox.ClientSize.Width;
                float scaleY = (float)imageHeight / pictureBox.ClientSize.Height;

                for (int i = 0; i < selectedRegions.Count; i++)
                {


                    if (selectedRegions[i] is Rectangle)
                    {
                        using (Pen pen = new Pen(RectangleBorderColor, 2))
                        {
                            Rectangle rectangle = selectedRegions[i];
                            g.DrawRectangle(pen, new Rectangle((int)(rectangle.X * scaleX), (int)(rectangle.Y * scaleY), (int)(rectangle.Width * scaleX), (int)(rectangle.Height * scaleY)));
                        }
                    }
                    if (selectedRegions[i] is Ellipse)
                    {
                        using (Pen pen = new Pen(RectangleBorderColor, 2))
                        {
                            Ellipse ellipse = selectedRegions[i];
                            g.DrawEllipse(pen, ellipse.X * scaleX, ellipse.Y * scaleY, ellipse.Width * scaleX, ellipse.Height * scaleY);
                        }
                    }
                    if (selectedRegions[i] is Triangle)
                    {
                        using (Pen pen = new Pen(RectangleBorderColor, 2))
                        {
                            Triangle triangle = selectedRegions[i];
                            Point A = new Point((int)(triangle.A.X * scaleX), (int)(triangle.A.Y * scaleY));
                            Point B = new Point((int)(triangle.B.X * scaleX), (int)(triangle.B.Y * scaleY));
                            Point C = new Point((int)(triangle.C.X * scaleX), (int)(triangle.C.Y * scaleY));
                            g.DrawPolygon(pen, new Point[] { A, B, C });
                        }
                    }

                    int pixelCount = 0;
                    float averageBrightness = 0f;

                    for (int y = selectedRegions[i].Y; y < selectedRegions[i].Y + selectedRegions[i].Height; y++)
                    {
                        for (int x = selectedRegions[i].X; x < selectedRegions[i].X + selectedRegions[i].Width; x++)
                        {
                            // Calculate the corresponding pixel position in the image

                            Color currentColor = imageBitMap.GetPixel((int)(x * scaleX), (int)(y * scaleY));
                            averageBrightness += currentColor.GetBrightness();
                            pixelCount++;

                        }
                    }
                    averageBrightness /= pixelCount;

                    if (singleColorMap[2] != Color.Transparent || useMultiColorMaps)
                    {
                        // Map colors based on average brightness using interpolation

                        int yStartScaled = (int)(selectedRegions[i].Y * scaleY);
                        int xStartScaled = (int)(selectedRegions[i].X * scaleX);
                        int yEndScaled = (int)((selectedRegions[i].Y + selectedRegions[i].Height) * scaleY);
                        int xEndScaled = (int)((selectedRegions[i].X + selectedRegions[i].Width) * scaleX);

                        for (int y = yStartScaled; y < yEndScaled; y++)
                        {
                            for (int x = xStartScaled; x < xEndScaled; x++)
                            {
                                Color currentColor = bitmap.GetPixel(x, y);
                                Color mappedColor = MapColor(currentColor.GetBrightness(), averageBrightness);
                                Brush brush = new SolidBrush(mappedColor);
                                if (selectedRegions[i] is Rectangle)
                                    g.FillRectangle(brush, x, y, 1, 1);
                                else if (selectedRegions[i] is Ellipse)
                                {
                                    int originalX = (int)(x / scaleX);
                                    int originalY = (int)(y / scaleY);
                                    if (selectedRegions[i].WithinEllipse(originalX, originalY))
                                    {
                                        g.FillRectangle(brush, x, y, 1, 1);
                                    }
                                }
                                else if (selectedRegions[i] is Triangle)
                                {
                                    int originalX = (int)(x / scaleX);
                                    int originalY = (int)(y / scaleY);
                                    if (selectedRegions[i].WithinTriangle(new Point(originalX, originalY)))
                                    {
                                        g.FillRectangle(brush, x, y, 1, 1);
                                    }
                                }
                                brush.Dispose();

                            }
                        }

                    }
                }


            }

            return bitmap;
        }
        #endregion

        #region Share
        [DllImport("user32.dll")]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        private const int SW_RESTORE = 9;

        private void FileShareOptionDialog_OnFileChooseAsync(object? sender, FileShareOption.OnFileChooseArgs e)
        {
            if (e.index == 0)
            {
                if (image != null)
                {
                    try
                    {

                        if (savedImagePath == null)
                            savedImagePath = SaveImage();
                        MessageBox.Show("press on share button to share");

                        OpenShareDialog(savedImagePath, 14);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
                else
                {
                    MessageBox.Show("You need to add Image First");
                }
            }
            if (e.index == 1)
            {
                if (savedCompressedFilePath == null)
                {
                    if (!(pictureBox.Image != null && (selectedRegions.Count != 0 || textOnImageDialog.Text != null) && reportDialog.ReportText != null))
                    {
                        MessageBox.Show("You must add an Xray Image and select infected regions and write a medical report before exporting to PDF.");
                        return;
                    }
                    SaveFileDialog saveFileDialog = new SaveFileDialog();
                    saveFileDialog.Filter = "ZIP files (*.zip)|*.zip";
                    saveFileDialog.DefaultExt = "zip";
                    saveFileDialog.AddExtension = true;
                    saveFileDialog.Title = "Save Compressed Files";
                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        if (CompressFiles(saveFileDialog.FileName))
                        {
                            savedCompressedFilePath = saveFileDialog.FileName;
                        }
                    }
                    else
                    {
                        return;
                    }
                }
                MessageBox.Show("press on share button to share");

                OpenShareDialog(savedCompressedFilePath, 15);
            }
            if (e.index == 2)
            {
                if (audioStream != null)
                {

                    audioStream.Position = 0;
                    if (savedAudioFilePath == null)
                    {
                        SaveFileDialog saveFileDialog = new SaveFileDialog();
                        saveFileDialog.Filter = "WAV files (*.wav)|*.wav";
                        saveFileDialog.DefaultExt = "wav";
                        saveFileDialog.AddExtension = true;
                        saveFileDialog.Title = "Save Compressed Files";

                        if (saveFileDialog.ShowDialog() == DialogResult.OK)
                        {
                            savedAudioFilePath = saveFileDialog.FileName;
                            using (FileStream fileStream = new FileStream(saveFileDialog.FileName, FileMode.Create, FileAccess.Write))
                            {
                                audioStream.WriteTo(fileStream);
                            }
                        }
                        else
                        {
                            return;
                        }
                    }
                    MessageBox.Show("press on share button to share");
                    OpenShareDialog(savedAudioFilePath, 13);

                    //archive.AddEntry("voice.wav", audioStream, true);
                    //archive.SaveTo(archiveStream, new WriterOptions(CompressionType.Deflate));

                }
                else
                {
                    MessageBox.Show("You need to record something First");
                }
            }

        }

        private static void OpenShareDialog(string path, int numberOfKeys)
        {
            Process.Start("explorer.exe", $"/select,\"{path}\"");

            System.Threading.Thread.Sleep(1000);

            // Find the handle of the Explorer window
            IntPtr hWnd = FindWindow("CabinetWClass", null);
            if (hWnd != IntPtr.Zero)
            {
                // Restore and bring the Explorer window to the foreground
                ShowWindow(hWnd, SW_RESTORE);
                SetForegroundWindow(hWnd);
            }

            System.Threading.Thread.Sleep(500);
            SendKeys.SendWait("+{F10}"); // Simulates Shift + F10 (right-click)

        }

        private void ShareButton_Click(object sender, EventArgs e)
        {
            fileShareOptionDialog.Show();
        }
        #endregion

        #region Forrier 

        private void FFT_ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (image == null) return;
            if (FFT_ComboBox.SelectedIndex == 0)
            {
                ApplyHighPassFilterAndSharpen(new Bitmap(pictureBox.Image));
            }
            else
            {
                ApplyLowPassFilterAndSharpen(new Bitmap(pictureBox.Image));
            }
        }


        private void ApplyLowPassFilterAndSharpen(Bitmap inputImage)
        {
            // Convert the input image to grayscale
            Grayscale filter = new Grayscale(0.2125, 0.7154, 0.0721);
            Bitmap grayscaleImage = filter.Apply(inputImage);

            // Resize to the next power of two dimensions for FFT optimization
            int width = NextPowerOfTwo(grayscaleImage.Width);
            int height = NextPowerOfTwo(grayscaleImage.Height);
            ResizeBilinear resizeFilter = new ResizeBilinear(width, height);
            Bitmap resizedImage = resizeFilter.Apply(grayscaleImage);

            // Apply FFT to the resized grayscale image
            ComplexImage complexImage = ComplexImage.FromBitmap(resizedImage);
            complexImage.ForwardFourierTransform();

            // Create a low-pass filter mask
            int radius = 10; // Set the radius for your low-pass filter
            int cx = width / 2;
            int cy = height / 2;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if ((x - cx) * (x - cx) + (y - cy) * (y - cy) > radius * radius)
                    {
                        complexImage.Data[y, x].Re = 0;
                        complexImage.Data[y, x].Im = 0;
                    }
                }
            }

            // Apply the inverse FFT to convert back to the spatial domain
            complexImage.BackwardFourierTransform();

            // Get the low-pass filtered image
            Bitmap lowPassImage = complexImage.ToBitmap();

            // Resize the low-pass filtered image back to the original dimensions
            ResizeBilinear resizeFilterOriginal = new ResizeBilinear(inputImage.Width, inputImage.Height);
            Bitmap lowPassResizedImage = resizeFilterOriginal.Apply(lowPassImage);

            // (Optional) Combine the low-pass filtered image with the original image for a smoothing effect
            // Here we use a weighted average to blend the low-pass image with the original
            Bitmap finalImage = CombineWithOriginal(inputImage, lowPassResizedImage, 0.5);

            // Display the low-pass filtered image in a picture box
            pictureBox.Image = finalImage;
        }
        private void ApplyHighPassFilterAndSharpen(Bitmap inputImage)
        {
            // Convert the input image to grayscale
            Grayscale filter = new Grayscale(0.2125, 0.7154, 0.0721);
            Bitmap grayscaleImage = filter.Apply(inputImage);

            // Resize to the next power of two dimensions for FFT optimization
            int width = NextPowerOfTwo(grayscaleImage.Width);
            int height = NextPowerOfTwo(grayscaleImage.Height);
            ResizeBilinear resizeFilter = new ResizeBilinear(width, height);
            Bitmap resizedImage = resizeFilter.Apply(grayscaleImage);

            // Apply FFT to the resized grayscale image
            ComplexImage complexImage = ComplexImage.FromBitmap(resizedImage);
            complexImage.ForwardFourierTransform();

            // Create a high-pass filter mask
            int radius = 10; // Set the radius for your high-pass filter
            int cx = width / 2;
            int cy = height / 2;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= radius * radius)
                    {
                        complexImage.Data[y, x].Re = 0;
                        complexImage.Data[y, x].Im = 0;
                    }
                }
            }

            // Apply the inverse FFT to convert back to the spatial domain
            complexImage.BackwardFourierTransform();

            // Get the high-pass filtered image
            Bitmap highPassImage = complexImage.ToBitmap();

            // Resize the high-pass filtered image back to the original dimensions
            ResizeBilinear resizeFilterOriginal = new ResizeBilinear(inputImage.Width, inputImage.Height);
            Bitmap highPassResizedImage = resizeFilterOriginal.Apply(highPassImage);

            // Combine the high-pass filtered image with the original image
            Bitmap finalImage = CombineWithOriginal(inputImage, highPassResizedImage);

            // Display the high-pass filtered image in a picture box
            pictureBox.Image = finalImage;
        }

        private int NextPowerOfTwo(int n)
        {
            int power = 1;
            while (power < n)
            {
                power *= 2;
            }
            return power;
        }

        private Bitmap CombineWithOriginal(Bitmap original, Bitmap lowPass, double alpha)
        {
            Bitmap result = new Bitmap(original.Width, original.Height);
            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    Color originalColor = original.GetPixel(x, y);
                    Color lowPassColor = lowPass.GetPixel(x, y);

                    int r = Clip((int)(alpha * originalColor.R + (1 - alpha) * lowPassColor.R));
                    int g = Clip((int)(alpha * originalColor.G + (1 - alpha) * lowPassColor.G));
                    int b = Clip((int)(alpha * originalColor.B + (1 - alpha) * lowPassColor.B));

                    result.SetPixel(x, y, Color.FromArgb(r, g, b));
                }
            }
            return result;
        }
        private Bitmap CombineWithOriginal(Bitmap original, Bitmap highPass)
        {
            Bitmap result = new Bitmap(original.Width, original.Height);
            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    Color originalColor = original.GetPixel(x, y);
                    Color highPassColor = highPass.GetPixel(x, y);

                    int r = Clip(originalColor.R + highPassColor.R);
                    int g = Clip(originalColor.G + highPassColor.G);
                    int b = Clip(originalColor.B + highPassColor.B);

                    result.SetPixel(x, y, Color.FromArgb(r, g, b));
                }
            }
            return result;
        }

        private int Clip(int value)
        {
            return Math.Max(0, Math.Min(255, value));
        }
        #endregion



    }
}