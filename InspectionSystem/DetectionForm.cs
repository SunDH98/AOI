//using DataStructure;
using HalconDotNet;
using Inspection_COT;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inspection_COT
{
    public partial class DetectionForm : Form
    {
        public DetectionForm()
        {
            InitializeComponent();
        }

        HObject ho_Image = null;

        public EventHandler UpdateImageEvent;

        Rectangle rect = new Rectangle();


      

        /// <summary>
        /// src 存储wafer原图，dst存储贴图
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UpdateImage(object sender,EventArgs e)
        {
            object[] obj = sender as object[];
            HObject srcImage = (HObject)obj[0];
            HObject dstImage = (HObject)obj[1];

            HOperatorSet.DispObj(srcImage, SrchWindowControl.HalconWindow);
            HOperatorSet.DispObj(dstImage, DsthWindowControl.HalconWindow);
            if (srcImage != null) srcImage.Dispose();
            if (dstImage != null) dstImage.Dispose();
        }

        private void DetectionForm_Load(object sender, EventArgs e)
        {
            //已经知道是第几行第几列拍的图
            //ChipInfo chipinfo = MathCalculate.MathCompute.ChipInfoDictionary[]
        }


       
     
    }
}
