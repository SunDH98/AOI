using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InspectDataSummary
{
    public partial class FormWaferImgDisp : Form
    {
        private string imgPath;
        public FormWaferImgDisp(string imgPath)
        {
            InitializeComponent();
            this.imgPath = imgPath;
        }

        private void FormWaferImgDisp_Load(object sender, EventArgs e)
        {
            pbx_WaferImg.ImageLocation = imgPath;
           
        }
    }
}
