using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace XRayProject {
    public partial class imageOptionsDialog : Form {
        public imageOptionsDialog() {
            InitializeComponent();
        }

        private void ImportButton_Click(object sender, EventArgs e) {
            DialogResult = DialogResult.Yes;
            Close(); 
        }

        private void PreviewButton_Click(object sender, EventArgs e) {
            DialogResult = DialogResult.No; // Set DialogResult to indicate the Preview action
            Close();
        }

        private void CancelButton_Click(object sender, EventArgs e) {
            DialogResult = DialogResult.Cancel; // Set DialogResult to indicate cancellation
            Close();
        }
    }
}
