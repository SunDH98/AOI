
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CameraFactory
{
    public partial class FormSelect : Form
    {
        public string SeletcText { get; set; }

        public FormSelect(List<string> items)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;

            foreach (var item in items)
            {
                listView1.Items.Add(item);
            }
        }

        private void listView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            SeletcText = listView1.SelectedItems[0].Text;
            this.DialogResult = DialogResult.OK;
        }
    }
}
