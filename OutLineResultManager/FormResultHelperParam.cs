using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OutLineResultManager
{
    public partial class FormResultHelperParam : Form
    {
        public FormResultHelperParam(OutLineResultHelperParam outLineResultHelperParam)
        {
            InitializeComponent();
            this.outLineResultHelperParam = outLineResultHelperParam;
            pptg_param.SelectedObject = outLineResultHelperParam;
        }
        OutLineResultHelperParam outLineResultHelperParam;
    }
}
