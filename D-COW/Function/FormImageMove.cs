using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using CameraFactory;
using HalconDotNet;

namespace D_AOISystem
{
    public partial class FormImageMove : Form
    {
     
        public FormImageMove(int cameraID, bool isfont, int lightTimes, int rowAxis,int colAxis, int rowImgAxisDir,int colImageAxisDir, CameraWorkOperator.CameraWorkOperator cameraWorkOperator)
        {
            InitializeComponent();
            this.CameraID = cameraID;
            this.IsFont = isfont;
            gbx_images.Controls.Clear();
          
            this.lightTimes = lightTimes;
            for (int i = 0; i < lightTimes; i++)
            {
                RadioButton radioButton = new RadioButton();        
                radioButton.Text = i.ToString();
                radioButton.Tag = i;
                radioButton.CheckedChanged += RadioButton_CheckedChanged;
                radioButton.Width = 50;
                radioButton.Location = new Point(10 + radioButton.Width * i, 20);
                gbx_images.Controls.Add(radioButton);
            }

            this.RowAxis = rowAxis;
            this.ColAxis = colAxis;
            this.RowImageAxisDir = rowImgAxisDir;
            this.ColumnImageAxisDir = colImageAxisDir;

            CameraWorkOperator = cameraWorkOperator;
            CameraWorkOperator.SubscribeDisplay(GetCameraImg);
        }



        private void RadioButton_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radioButton = (RadioButton)sender;
            if (radioButton.Checked)
            {
                ImgIndex = (int)radioButton.Tag;
                if (imageListTemp != null && ImgIndex <= imageListTemp.Count - 1)
                {
                    hWindow_Final1.DispImage(imageListTemp[ImgIndex]);
                }
            }

        }

        bool isStart = true;
        int CameraID = 0;
        bool IsFont = false;
        int ImgIndex = 0;
        int lightTimes = 0;

        int RowAxis = 0;
        int ColAxis = 0;
        int RowImageAxisDir = 1;
        int ColumnImageAxisDir = -1;

        List<HObject> imageListTemp = new List<HObject>();
        ImageMoveParam ImageMoveParam;
        Machine MC;
        CameraWorkOperator.CameraWorkOperator CameraWorkOperator;
        bool moveing = false;
        private void hWindow_Final1_SignalClick(object sender, HMouseEventArgs e)
        {
            //Y row, X col
            Point clickPos = new Point((int)e.Y, (int)e.X);
            HTuple width = new HTuple();
            HTuple height = new HTuple();
            if (!moveing)
            {
                moveing = true;
                this.BeginInvoke(new Action(() =>
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        if (isStart)
                        {
                            try
                            {
                                width.Dispose(); height.Dispose();
                                hWindow_Final1.Image.GetImageSize(out width, out height);
                                double distX, distY;
                                distX = clickPos.X - (height / 2);
                                distY = clickPos.Y - (width / 2);


                                double pixelSize = HW.Instance.CameraM.CameraList[CameraID].config.PixelRate;
                                HW.Instance.mCard._Card.MoveAxisToReletive(RowAxis, -RowImageAxisDir * distX * pixelSize, Convert.ToDouble(nud_moveVec.Value));
                                HW.Instance.mCard._Card.MoveAxisToReletive(ColAxis, -ColumnImageAxisDir * distY * pixelSize, Convert.ToDouble(nud_moveVec.Value));
                                HW.Instance.mCard._Card.WaitAllAxisStop(10000);
                                moveing = false;
                            }
                            catch 
                            {
                                moveing = false; 
                            }
                         
                        }
                    }
                    moveing = false;
                }));
            }
            width.Dispose();
            height.Dispose();
        }

        private void GetCameraImg(HObject img)
        {
            hWindow_Final1.DispImage(img);
        }
        private void GetImageAndShow()
        {
            HW.Instance.CameraM.CameraList[0].SetProperty(CameraProperty.TriggerMode, 1, CameraTriggerMode.ExternalTrigger);
            HW.Instance.lightConfig.SetWorkMode(2);
            HW.Instance.lightConfig.ResSeq();

            Thread.Sleep(500);
            DataCenter.ClearData();
            HW.Instance.mCard.TriggerCamera(0,HW.Instance.lightConfig.GetLightCount(OPTC.LightGroupType.正检));

            Thread.Sleep(500);

            foreach (HObject item in imageListTemp)
            {
                item.Dispose();
            }
            imageListTemp.Clear();
            ImageStruct imageStruct;
            HObject image = new HObject() ;
            if (IsFont)
            {
                for (int i = 0; i < lightTimes; i++)
                {
                    if (DataCenter.OriginImageQueue.TryDequeue(out imageStruct))
                    {
                        string errMsg = string.Empty;
                        image.Dispose();
                        //Common.ImageDataOperator.CameraImageConvert(imageStruct, true, out image, ref errMsg);
                        if (!ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(0, imageStruct, out image, out errMsg))
                        {
                            MessageBox.Show("自动对焦获取图像失败");
                            imageStruct.bytes = null;
                            return;
                        }
                        imageListTemp.Add(image);
                        imageStruct.bytes = null;
                    }
                }
            }
            else
            {
                for (int i = 0; i < lightTimes; i++)
                {
                    //if (DataCenterBack.HImageQueue.TryDequeue(out image))
                    //{
                    //    imageListTemp.Add(image);
                    //}
                }
            }

            if (imageListTemp.Count != lightTimes)
            {
                MessageBox.Show("采集图像数目异常:" + imageListTemp.Count);
                return;
            }
            if (imageListTemp != null && ImgIndex <= imageListTemp.Count - 1)
            {
                hWindow_Final1.DispImage(imageListTemp[ImgIndex]);
            }
        }


        private void FormImageMove_FormClosing(object sender, FormClosingEventArgs e)
        {
            foreach (var item in imageListTemp)
            {
                item.Dispose();
            }
         
            CameraWorkOperator.SubscribeDisplay(GetCameraImg);
        }

      
    }

    public class ImageMoveParam
    {
        public ImageMoveParam()
        {

        }

        public int Xdirect = 1;
        public int Ydirect = 1;

        public int XAixs = 1;
        public int YAixs = 0;

        public double MoveVec = 10;
    }   
}
