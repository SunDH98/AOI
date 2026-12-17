/**********************************************

      类 名 称:CameraFormView
      命名空间:CameraFactory
      创建时间:2021/5/9 16:42:24
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CameraFactory
{
    public partial class CameraFormView : Form
    {
        CameraManager cameraManager = new CameraManager();

        //List<ImageStruct> imageList = new List<ImageStruct>();

        string filePath = Environment.CurrentDirectory + "\\CameraConfig.xml";

        public CameraFormView()
        {
            InitializeComponent();
        }

        private void CameraFormView_FormClosing(object sender, FormClosingEventArgs e)
        {
            XMLSerializer<CameraManager>.Save(cameraManager, filePath);

            if(cameraManager.CameraList.Count>0)
            {
                cameraManager.CameraList[0].CloseCamera();
            }
            
        }

        private void CameraFormView_Load(object sender, EventArgs e)
        {
            cameraManager = XMLSerializer<CameraManager>.Load(filePath);

            if(cameraManager==null)
            {
                cameraManager = new CameraManager();
            }

            CameraForm form = new CameraForm(cameraManager);

            AddFormToControl(splitContainer1.Panel2, form);

            form.imageShow += Show;
        }


        public void Show(ImageStruct image)
        {
            //HObject Himage = null;

            //HOperatorSet.GenEmptyObj(out Himage);

            //Himage.Dispose();

            //HOperatorSet.GenImage1(out Himage, "byte", image.Width, image.Height, image.ImageIntptr);

            //HOperatorSet.SetPart(hWindowControl1.HalconWindow, 0, 0, image.Height, image.Width);

            //HOperatorSet.DispImage(Himage, hWindowControl1.HalconWindow);

            //Himage.Dispose();
        }



        /// <summary>
        /// 添加窗体到控件
        /// </summary>
        /// <param name="Owner"></param>
        /// <param name="subForm"></param>
        /// <param name="dock"></param>
        private void AddFormToControl(Control Owner, Form subForm, DockStyle dock = DockStyle.Fill)
        {
            subForm.TopLevel = false;
            subForm.FormBorderStyle = FormBorderStyle.None;
            subForm.Dock = dock;
            subForm.Show();
            Owner.Controls.Add(subForm);

        }
    }
}
