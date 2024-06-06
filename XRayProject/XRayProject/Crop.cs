using ReaLTaiizor.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace XRayProject
{
    public partial class Crop : Form
    {
        
        #region Main Variables
        // UI Related
        private Point offset;

        public EventHandler<OnCropImageArgs> OnCropImage;
        public class OnCropImageArgs : EventArgs
        {
            public Image? croppedImage;
        }

        private Image image;
        private bool isResizing;
        private bool isMoving;
        private Rectangle cropRectangle;
        private Point lastMousePosition;
        private Point initialMousePosition;
        private Point initialCropRectanglePosition;
        private Point imagePositionRelativeToPictureBox;
        private Size imageSizeRelativeToPictureBox;

        #endregion

        #region UI 
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region Form Loading
        public Crop(Image image)
        {
            InitializeComponent();
            this.image = image;
            InilializeImageVariables(image);


        }

        private void InilializeImageVariables(Image image)
        {
            pictureBox1.Image = image;



            //MessageBox.Show();
            int originalWidth = pictureBox1.Image.Width;
            int originalHeight = pictureBox1.Image.Height;

            // Get the size of the pictureBox1
            int pictureBoxWidth = pictureBox1.ClientSize.Width;
            int pictureBoxHeight = pictureBox1.ClientSize.Height;

            // Calculate aspect ratios
            float imageAspectRatio = (float)originalWidth / originalHeight;
            float pictureBoxAspectRatio = (float)pictureBoxWidth / pictureBoxHeight;

            int newWidth, newHeight;
            if (imageAspectRatio > pictureBoxAspectRatio)
            {
                // Image is wider than the PictureBox
                newWidth = pictureBoxWidth;
                newHeight = (int)(pictureBoxWidth / imageAspectRatio);
            }
            else
            {
                // Image is taller than the PictureBox
                newWidth = (int)(pictureBoxHeight * imageAspectRatio);
                newHeight = pictureBoxHeight;
            }
            imageSizeRelativeToPictureBox = new Size(newWidth, newHeight);
            // Calculate the position of the image inside the PictureBox
            int x = (pictureBoxWidth - newWidth) / 2;
            int y = (pictureBoxHeight - newHeight) / 2;
            imagePositionRelativeToPictureBox = new Point(x, y);

            cropRectangle = new Rectangle(pictureBox1.Location.X + x - (panel3.Size.Width / 2), 0, newWidth / 2, newHeight / 2);
        }

        #endregion

        #region Dragging and Resizing the Window
        private void AppTitle_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                offset = e.Location;
            }
        }

        private void AppTitle_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left = Cursor.Position.X - offset.X;
                this.Top = Cursor.Position.Y - offset.Y;
            }
        }

        #endregion

        #region Resizing And Moving Crop Rectangle
        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isResizing)
            {
                int widthChange = e.X - lastMousePosition.X;
                int heightChange = e.Y - lastMousePosition.Y;

                if (InValudRangeToResizeWidth(widthChange) && InValudRangeToResizeHeight(heightChange))
                {
                    cropRectangle.Width += widthChange;
                    cropRectangle.Height += heightChange;
                }
                else if (InValudRangeToResizeWidth(widthChange))
                {
                    cropRectangle.Width += widthChange;

                }
                else
                {
                    cropRectangle.Height += heightChange;

                }

                lastMousePosition = e.Location;
                pictureBox1.Invalidate();
            }
            else if (isMoving)
            {
                Point newMousePosition = e.Location;
                int offsetX = newMousePosition.X - initialMousePosition.X;
                int offsetY = newMousePosition.Y - initialMousePosition.Y;
                Point newPosition = new Point(initialCropRectanglePosition.X + offsetX, initialCropRectanglePosition.Y + offsetY);
                if (InValidRangeToMoveOnX(newPosition.X) && InValidRangeToMoveOnY(newPosition.Y))
                {
                    cropRectangle.Location = newPosition;
                }
                else if (InValidRangeToMoveOnX(newPosition.X))
                {
                    cropRectangle.X = newPosition.X;
                }
                else if (InValidRangeToMoveOnY(newPosition.Y))
                {
                    cropRectangle.Y = newPosition.Y;

                }

                pictureBox1.Invalidate();

            }
            else
            {
                if (MouseInRangeToResize(e.Location))
                {
                    pictureBox1.Cursor = Cursors.SizeNWSE;
                }
                else if (MouseInRangeToMove(e.Location))
                {
                    pictureBox1.Cursor = Cursors.Hand;
                }
                else
                {
                    pictureBox1.Cursor = Cursors.Default;
                }
            }
        }
        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (MouseInRangeToResize(e.Location))
            {
                isResizing = true;
                lastMousePosition = e.Location;
            }
            if (MouseInRangeToMove(e.Location))
            {
                isMoving = true;

                initialMousePosition = e.Location;
                initialCropRectanglePosition = cropRectangle.Location;
            }
        }
        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            isResizing = false;
            isMoving = false;
        }


        private bool InValidRangeToMoveOnX(int xPoint)
        {
            if (xPoint >= imagePositionRelativeToPictureBox.X && xPoint + cropRectangle.Width <= imagePositionRelativeToPictureBox.X + imageSizeRelativeToPictureBox.Width)
            {
                return true;
            }
            return false;
        }
        private bool InValidRangeToMoveOnY(int yPoint)
        {
            if (yPoint >= imagePositionRelativeToPictureBox.Y && yPoint + cropRectangle.Height <= imagePositionRelativeToPictureBox.Y + imageSizeRelativeToPictureBox.Height)
            {
                return true;
            }
            return false;
        }

        private bool InValudRangeToResizeWidth(int widthChange)
        {
            if (cropRectangle.X + cropRectangle.Width + widthChange < imagePositionRelativeToPictureBox.X + imageSizeRelativeToPictureBox.Width)
            {
                return true;
            }
            return false;
        }
        private bool InValudRangeToResizeHeight(int heightChange)
        {
            if (cropRectangle.Y + cropRectangle.Height + heightChange < imagePositionRelativeToPictureBox.Y + imageSizeRelativeToPictureBox.Height)
            {
                return true;
            }
            return false;
        }

        private bool MouseInRangeToMove(Point mouseLocation)
        {
            bool inRange = false;

            if (mouseLocation.X < cropRectangle.X + cropRectangle.Width && mouseLocation.X > cropRectangle.X)
            {
                if (mouseLocation.Y < cropRectangle.Y + cropRectangle.Height && mouseLocation.Y > cropRectangle.Y)
                {
                    inRange = true;
                }
            }
            return inRange;
        }

        private bool MouseInRangeToResize(Point mouseLocation)
        {
            bool inRange = false;
            int resizeThreshold = 10;
            if ((mouseLocation.X > cropRectangle.Location.X + cropRectangle.Width - resizeThreshold) && (mouseLocation.X < cropRectangle.Location.X + cropRectangle.Width + resizeThreshold))
            {
                if ((mouseLocation.Y > cropRectangle.Location.Y + cropRectangle.Height - resizeThreshold) && (mouseLocation.Y < cropRectangle.Location.Y + cropRectangle.Height + resizeThreshold))
                {
                    inRange = true;
                }
            }
            return inRange;
        }
        #endregion

        #region Cropping Implement
        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            /* Bitmap imageBitMap = new Bitmap(image);

             float scaleX = (float)imageBitMap.Width / imageSizeRelativeToPictureBox.Width;
             float scaleY = (float)imageBitMap.Height / imageSizeRelativeToPictureBox.Height;

             for (int x = 0; x < imageSizeRelativeToPictureBox.Width; x++)
             {
                 for (int y = 0; y < imageSizeRelativeToPictureBox.Height; y++)
                 {
                     int imageX = (int)(x * scaleX);
                     int imageY = (int)(y * scaleY);
                     if (imageX >= 0 && imageX < imageBitMap.Width && imageY >= 0 && imageY < imageBitMap.Height)
                     {
                         if (x + imagePositionRelativeToPictureBox.X < cropRectangle.X + cropRectangle.Width && x + imagePositionRelativeToPictureBox.X > cropRectangle.X)
                         {
                             if (y < cropRectangle.Y + cropRectangle.Height && y > cropRectangle.Y)
                             {
                                 Color currentColor = imageBitMap.GetPixel(imageX, imageY);
                                 int grayValue = (int)((currentColor.R * 0.3) + (currentColor.G * 0.59) + (currentColor.B * 0.11));
                                 Color grayColor = Color.FromArgb(grayValue, grayValue, grayValue);
                                 Brush brush = new SolidBrush(grayColor);
                                 e.Graphics.FillRectangle(brush, x + imagePositionRelativeToPictureBox.X, y, 1, 1);
                                 brush.Dispose();
                                 //croppedBitMap.SetPixel(x + imagePositionRelativeToPictureBox.X - cropRectangle.X, y - cropRectangle.Y, imageBitMap.GetPixel(x + imagePositionRelativeToPictureBox.X, y));
                             }
                         }
                     }
                 }
             }*/
            using (Pen pen = new Pen(Color.Yellow, 2))
            {
                e.Graphics.DrawRectangle(pen, cropRectangle);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Bitmap croppedBitMap = new Bitmap(cropRectangle.Width, cropRectangle.Height);

            Bitmap imageBitMap = new Bitmap(image);

            float scaleX = (float)imageBitMap.Width / imageSizeRelativeToPictureBox.Width;
            float scaleY = (float)imageBitMap.Height / imageSizeRelativeToPictureBox.Height;


            for (int x = 0; x < imageSizeRelativeToPictureBox.Width; x++)
            {
                for (int y = 0; y < imageSizeRelativeToPictureBox.Height; y++)
                {
                    int imageX = (int)(x * scaleX);
                    int imageY = (int)(y * scaleY);
                    if (imageX >= 0 && imageX < imageBitMap.Width && imageY >= 0 && imageY < imageBitMap.Height)
                    {
                        if (x + imagePositionRelativeToPictureBox.X < cropRectangle.X + cropRectangle.Width && x + imagePositionRelativeToPictureBox.X > cropRectangle.X)
                        {
                            if (y < cropRectangle.Y + cropRectangle.Height && y > cropRectangle.Y)
                            {
                                croppedBitMap.SetPixel(x + imagePositionRelativeToPictureBox.X - cropRectangle.X, y - cropRectangle.Y, imageBitMap.GetPixel(imageX, imageY));
                            }
                        }
                    }
                }
            }
            OnCropImage?.Invoke(this, new OnCropImageArgs
            {
                croppedImage = croppedBitMap
            });
            this.Close();
        }

        #endregion

    }
}

