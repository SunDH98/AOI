using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InspectionSystem
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            Log.ConfigEnv();
            InitializeComponent();
        }

        private void btn_load_Click(object sender, EventArgs e)
        {
            string recipePath = txt_recipePath.Text;
            string recipeName = txt_recipeName.Text;

            FormInspectPlats formInspectPlats = new FormInspectPlats( recipeName, recipePath, null);
            formInspectPlats.Show();
        }
    }
}
