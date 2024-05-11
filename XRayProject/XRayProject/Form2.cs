namespace XRayProject {
    public partial class Form2 : Form {
        // UI Related
        private const int cGrip = 16;
        private const int cCaption = 32;
        Point offset;
        bool drawerExpanded = true;
        // 

        private bool isMouseDown = false;
        private Point startPoint;
        private Rectangle selectedRegion;


        public Form2() {
            InitializeComponent();
            this.AllowDrop = true;
            this.DragEnter += new DragEventHandler(pictureBox_DragEnter);
            this.DragDrop += new DragEventHandler(pictureBox_DragDrop);
        }

        private void Form2_Load(object sender, EventArgs e) {
            
        }
        
        private void AddImagePanel_Paint(object sender, PaintEventArgs e) {

        }

        private void AddImage_Click(object sender, EventArgs e) {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files (*.png;*.jpg;*.jpeg;*.gif;*.bmp)|*.png;*.jpg;*.jpeg;*.gif;*.bmp|All Files (*.*)|*.*";
            if (openFileDialog.ShowDialog() == DialogResult.OK) {
                string imagePath = openFileDialog.FileName;
                pictureBox.Image = Image.FromFile(imagePath);
            }
        }


        private void pictureBox_DragEnter(object sender, DragEventArgs e) {
            if (e.Data.GetDataPresent(DataFormats.FileDrop)) {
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
            if (e.Data.GetDataPresent(DataFormats.FileDrop)) {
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

        private void pictureBox_MouseDown(object sender, MouseEventArgs e) {
            isMouseDown = true;
            startPoint = e.Location;
        }

        private void pictureBox_MouseUp(object sender, MouseEventArgs e) {
            isMouseDown = false;
        }

        private void pictureBox_MouseMove(object sender, MouseEventArgs e) {
            if (isMouseDown) {
                int width = e.Location.X - startPoint.X;
                int height = e.Location.Y - startPoint.Y;
                selectedRegion = new Rectangle(startPoint.X, startPoint.Y, width, height);
                //ColorSelectedRegion();
                pictureBox.Invalidate(); // إعادة رسم الصورة لتظهر التحديد المحدد
            }
        }

        private void pictureBox_Paint(object sender, PaintEventArgs e) {
            if (selectedRegion != Rectangle.Empty) {
                using (Pen pen = new Pen(Color.Red, 2)) {
                    e.Graphics.DrawRectangle(pen, selectedRegion);
                }
            }
        }

        private void ColorSelectedRegion() {
            if (selectedRegion != Rectangle.Empty && pictureBox.Image != null) {
                Bitmap bitmap = new Bitmap(pictureBox.Image);

                // تحديد اللون المستخدم للتلوين (مثال: أزرق)
                Color color = Color.Blue;

                // تحويل اللون إلى فرشاة
                SolidBrush brush = new SolidBrush(color);

                // رسم المنطقة المحددة باللون المحدد
                using (Graphics g = Graphics.FromImage(bitmap)) {
                    g.FillRectangle(brush, selectedRegion);
                }

                // عرض الصورة الملونة في PictureBox
                pictureBox.Image = bitmap;
            }
        }


        /* Dragging and Resizing the Window */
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

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e) {

        }

        private void drawerButton_Click(object sender, EventArgs e) {
            drawerAnimationTimer.Start();
        }

        private void drawerAnimationTimer_Tick(object sender, EventArgs e) {
            if (drawerExpanded) {
                Drawer.Width -= drawerAnimationTimer.Interval;
                if (Drawer.Width <= 59) {
                    drawerExpanded = false;
                    drawerAnimationTimer.Stop();
                }
            }
            else {
                Drawer.Width += drawerAnimationTimer.Interval;
                if(Drawer.Width >= 217) {
                    drawerExpanded = true;
                    drawerAnimationTimer.Stop();
                }
            }
        }

        private void TopBar_Paint(object sender, PaintEventArgs e) {

        }
    }
}
