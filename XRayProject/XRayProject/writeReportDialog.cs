using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace XRayProject {
    public partial class writeReportDialog : Form {
        public string ReportText { get; private set; }
        public writeReportDialog() {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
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

                if (pos.Y < 32) {
                    m.Result = (IntPtr)2; // HTCAPTION
                    return;
                }
            }

            base.WndProc(ref m);
        }

        private void TextOnImageBox_TextChanged(object sender, EventArgs e) {

        }

        private void CancelButton_Click(object sender, EventArgs e) {
            Close();
        }

        private void SubmitButton_Click(object sender, EventArgs e) {
            ReportText = ReportTextBox.Text;
            Close();
        }
    }
}
