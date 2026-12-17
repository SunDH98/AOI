using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RecipeManager
{
    public partial class frmInputText : Form
    {

        public string ImputText { get; set; }
        public frmInputText(string description)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = string.Format("请输入：{0}:", description);
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            ImputText = txtData.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void button_Cancel_Click(object sender, EventArgs e)
        {
            //ImputText = null;
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}

