using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace XRayProject {
    public partial class TextOnImageDialog : Form {
        public string EnteredText { get; private set; }

        public TextOnImageDialog() {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void CancelButton_click(object sender, EventArgs e) {
            EnteredText = null;
            Close();
        }

        private void SubmitButton_Click(object sender, EventArgs e) {
            EnteredText = TextOnImageBox.Text;
            Close();
        }

        private void TextOnImageBox_TextChanged(object sender, EventArgs e) {

        }

        private void Title_Click(object sender, EventArgs e) {

        }
    }
}
