using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PublicFuctionMeth
{
    public partial class FormProcessShow : Form
    {
        public FormProcessShow()
        {
            InitializeComponent();
        }
        public FormProcessShow(int maxValue)
        {
            InitializeComponent();
            pbr_ProcessValue.Maximum = maxValue;
        }
        public FormProcessShow(int maxValue,Action<FormProcessShow> action)
        {
            InitializeComponent();
            pbr_ProcessValue.Maximum = maxValue;
            ac=action;
        }
        Action<FormProcessShow> ac;
        public void UpdateProgress(int value,string mes="")
        {
            if (pbr_ProcessValue.InvokeRequired)
            {
                pbr_ProcessValue.Invoke(new Action<int, string>(UpdateProgress), value, mes);
            }
            else
            {
                pbr_ProcessValue.Value = value;
                txt_message.Text = mes; 
            }
        }

        private void FormProcessShow_Load(object sender, EventArgs e)
        {

        }

        private void FormProcessShow_Enter(object sender, EventArgs e)
        {
        
        }

        private void FormProcessShow_Shown(object sender, EventArgs e)
        {
            if (ac != null)
            {
                ac(this);
            }
        }
    }
}
