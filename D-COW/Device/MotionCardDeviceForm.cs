using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace D_AOISystem
{
    public partial class MotionCardDeviceForm : Form
    {
        public MotionCardDeviceForm()
        {
            InitializeComponent();
        }

        public void AttachForm(MotionCardDevice mCardDevice)
        {
            motionCardUC1.AttachForm(mCardDevice.mMotionCardManager);
            propertyGrid_MotionSet.SelectedObject = mCardDevice;
        }

        public MotionCardDeviceForm(MotionCardDevice mCardDevice)
        {
            InitializeComponent();

            motionCardUC1.AttachForm(mCardDevice.mMotionCardManager);
            propertyGrid_MotionSet.SelectedObject = mCardDevice;

            motionCardUC1.UpadteFormMain();
        }
    }
}
