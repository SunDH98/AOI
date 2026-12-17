using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;
using System.Runtime.InteropServices;
using DTools;

namespace CameraFactory
{
    public partial class CameraForm : Form
    {
        //public CameraManager cameraManager=new CameraManager();

        List<ImageStruct> imageList = new List<ImageStruct>();

        CameraBase CurrentCamera;


        public Action<ImageStruct> imageShow;

        public CameraForm()
        {
            InitializeComponent();
        }

        public CameraForm(CameraManager cameraManager)
        {
            InitializeComponent();

            collectionEditControl1.Collection = cameraManager.CameraList;
        }



        /// <summary>
        /// 依附与实体
        /// </summary>
        /// <param name="cameraManager"></param>
        public void AttachCamera(CameraManager cameraManager)
        {
            collectionEditControl1.Collection = cameraManager.CameraList;
        }
       

        private void button_FindCamera_Click(object sender, EventArgs e)
        {
            //CurrentCamera = Cameras[collectionEditControl1.CurrentIndex];

            List<string> cameraList = CurrentCamera.GetCameraList();

            FormSelect fs = new FormSelect(cameraList);

            if (DialogResult.OK == fs.ShowDialog())
            {
                CurrentCamera.config.CameraSN = fs.SeletcText;
                //CameraConfigs[collectionEditControl1.CurrentIndex].CameraSN = fs.SeletcText;
                //CurrentCamera.config.CameraId = fs.SeletcText;
                collectionEditControl1.Refresh();
            }

        }

        private void button_init_Click(object sender, EventArgs e)
        {
           if( CurrentCamera.Init() && CurrentCamera.config.CameraSN!="")
            {
                CurrentCamera.GetCameraList();
            }
        }

        private void button_OpenCamera_Click(object sender, EventArgs e)
        {
            bool rst = CurrentCamera.OpenCamera();
            if (true != rst)
                MessageBox.Show ("打开相机失败");
            //CurrentCamera.ImageReceive = null;
            //CurrentCamera.ImageReceive += ShowImage;
        }


        private void ShowImage(ImageStruct image,bool isContinue)
        {
            if(imageShow!=null)
            {
                imageShow(image);
            }


            //imageList.Add(image);

            //if(imageList.Count>3)
            //{
            //    imageList.RemoveAt(0);
            //}

        }

        private void button_CloseCamera_Click(object sender, EventArgs e)
        {
            CurrentCamera.CloseCamera();
        }

        private void button_StartCapture_Click(object sender, EventArgs e)
        {
            bool rst = CurrentCamera.StartCapture();
        }

        private void button_StopCapture_Click(object sender, EventArgs e)
        {
            CurrentCamera.StopCapture();
        }

        private void button_SetPara_Click(object sender, EventArgs e)
        {
            CurrentCamera.AppalySetting();
        }

        private void button_SoftTrig_Click(object sender, EventArgs e)
        {
            CurrentCamera.SoftTrigger();
        }

        private void button_Show_Click(object sender, EventArgs e)
        {
            int index =(int) numericUpDown1.Value;

            ImageStruct image = imageList[index];


            if (imageShow != null)
            {
                imageShow(image);
            }
        }

        private void collectionEditControl1_ItemSelectedChange(object sender, object instance)
        {
            CurrentCamera = instance as CameraBase;
        }

        private void collectionEditControl1_ItemRemoved(object sender, object instance)
        {
            CameraBase ss = instance as CameraBase;

            //ss.CloseCamera();
        }

        private void CameraForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            //CurrentCamera.CloseCamera();
        }

        private void collectionEditControl1_Load(object sender, EventArgs e)
        {

        }
    }
}
