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
    public partial class FileShareOption : Form
    {
        public EventHandler<OnFileChooseArgs> OnFileChoose;
        public class OnFileChooseArgs : EventArgs
        {
            public int index;
        }

        public FileShareOption()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Hide();
        }

        private void PhotoShare_Click(object sender, EventArgs e)
        {
            OnFileChoose?.Invoke(this, new OnFileChooseArgs
            {
                index = 0
            });
        }

        private void CompressFile_Click(object sender, EventArgs e)
        {
            OnFileChoose?.Invoke(this, new OnFileChooseArgs
            {
                index = 1
            });
        }

        private void VoiceShareButton_Click(object sender, EventArgs e)
        {
            OnFileChoose?.Invoke(this, new OnFileChooseArgs
            {
                index = 2
            });
        }
    }
}
