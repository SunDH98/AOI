using CameraFactory;
using HalconDotNet;
using MotionCard;
using PublicFuctionMeth;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using RecipeLibrary;

namespace D_AOISystem
{
    public partial class FormAutoFocus : Form
    {
        public FormAutoFocus()
        {
            InitializeComponent();
        }

        int imgIndex = 0;
        int CameraID = 0;
        HObject ho_Image = null;
        double StartPointPosition = 0;
        double PointIntervalValue = 0;
        int PointCountValue = 0;
        bool StartRun = true;
        int AxisID = 2;
        AutoFocusType autoFocusType;
        List<HObject> imgs = new List<HObject>();

        public static double pulse, screw;
       
       
       
        private void AutoFocusButton_Click(object sender, EventArgs e)
        {
            CameraID = RecipeData.Instance.autoFocusParam.CameraID;
            AxisID = RecipeData.Instance.autoFocusParam.AxisID;
            PointCountValue = RecipeData.Instance.autoFocusParam.PointCount;
            StartPointPosition = RecipeData.Instance.autoFocusParam.StartPointPosition;
            PointIntervalValue = RecipeData.Instance.autoFocusParam.PointIntervalValue;
            autoFocusType = RecipeData.Instance.autoFocusParam.AutoFocusType;
            imgIndex = RecipeData.Instance.autoFocusParam.FocusImageIndex;
            if (StartRun)
            {
                Task.Factory.StartNew(new Action(() =>
                    {
                        StartRun = false;
                        AutoFocus(CameraID, AxisID, PointCountValue, StartPointPosition, PointIntervalValue, hWind.HalconWindow, autoFocusType, imgIndex);
                        StartRun = true;
                    }));
            }


        }

        public void AutoFocus(int CameraID,int AxisID,int PointCount,double StartPointPosition, double PointIntervalValue,HWindow hwindow,AutoFocusType autoFocusType,int imgIndex)
        {
            HTuple w, h;
            HObject ho_Image = null;
            double FocusValue = 0;
            double FocusValueMax = 0;
            int FocusIndex = 0;
            double BestZAixLoca = 0;
            ImageStruct struct_image;

            HW.Instance.CameraM.CameraList[0].SetProperty(CameraProperty.TriggerMode, 1, CameraTriggerMode.ExternalTrigger);
            HW.Instance.lightConfig.SetWorkMode(2);
            if (!HW.Instance.lightConfig.ResSeq())
            {
                MessageBox.Show("光控重置异常");
            }

            while (DataCenter.OriginImageQueue.Count > 0)
            {
                if (DataCenter.OriginImageQueue.TryDequeue(out struct_image))
                {
                    struct_image.Using = false;
                }
                else
                {
                    MessageBox.Show("自动对焦清图异常");
                }
            }

            Thread.Sleep(100);
            List<HObject> imgs = new List<HObject>();
     
            try
            {
                HW.Instance.mCard._Card.MoveMultiAxisToAbsolute(new int[] { AxisID }, new double[] { StartPointPosition }, 1000);
                HW.Instance.mCard._Card.WaitAxisStop(AxisID, 10000);


                for (int i = 1; i < PointCount+1; i++)
                {
                    HW.Instance.mCard._Card.MoveAxisToReletive(AxisID, PointIntervalValue, 1000);
                    HW.Instance.mCard._Card.WaitAxisStop(AxisID, 10000);

                    HW.Instance.mCard.TriggerCamera(0, HW.Instance.lightConfig.GetLightCount(OPTC.LightGroupType.正检));

                    Thread.Sleep(300);
                    imgs = new List<HObject>();
                    for (int a = 0; a < HW.Instance.lightConfig.GetLightCount(OPTC.LightGroupType.正检); a++)
                    {
                        if (DataCenter.OriginImageQueue.TryDequeue(out struct_image))
                        {
                            string errMsg = string.Empty;
                            //Common.ImageDataOperator.CameraImageConvert(struct_image, true, out image, ref errMsg);
                            HObject image;
                            if (!ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(0,struct_image, out image, out errMsg))
                            {
                                MessageBox.Show("自动对焦获取图像失败");
                                struct_image.bytes = null;
                                return;
                            }
                            imgs.Add(image);
                            struct_image.bytes = null;
                        }
                    }
                    if (imgs.Count < HW.Instance.lightConfig.GetLightCount(OPTC.LightGroupType.正检))
                    {
                        MessageBox.Show("图片缺少");
                        return;
                    }
                    ho_Image = imgs[imgIndex - 1].Clone();

                    HTuple num;
                    HOperatorSet.CountObj(ho_Image, out num);
                    if (num == 0)
                    {
                        continue;
                    }
                    HOperatorSet.GetImageSize(ho_Image, out w, out h);
                    HOperatorSet.SetPart(hwindow, 0, 0, h, w);
                    //HOperatorSet.WriteImage(ho_Image, "bmp", 0, Directory.GetCurrentDirectory() + "\\" + DateTime.Now.ToString("yyyymmddHHmmssffff"));

                    HOperatorSet.DispObj(ho_Image, hwindow);
                    HOperatorSet.SetColor(hwindow, "blue");
                    HOperatorSet.SetTposition(hwindow, 10, 10);
                    HOperatorSet.WriteString(hwindow, "往上对焦第" + i.ToString() + "个点位");
                    ImageAutoFocus.GetFocusValue(ho_Image, autoFocusType, 3, 3, ref FocusValue, new PointF(0, 0),hwindow);
                    if (FocusValueMax < FocusValue)
                    {
                        FocusValueMax = FocusValue;
                        FocusIndex = i;
                        BestZAixLoca = StartPointPosition + (i * PointIntervalValue);
                    }
                    int imgindex = 0;
                    if (RecipeData.Instance.autoFocusParam.SaveImage)
                    {
                        if (!Directory.Exists(RecipeData.Instance.autoFocusParam.SaveImageDir))
                        {
                            Directory.CreateDirectory(RecipeData.Instance.autoFocusParam.SaveImageDir);
                        }
                        foreach (var item in imgs)
                        {
                            imgindex++;
                            HOperatorSet.WriteImage(item, "jpg", 0, RecipeData.Instance.autoFocusParam.SaveImageDir + "\\" + "上_第" + i + "点" + imgindex + ".jpg");
                        }

                    }
                    foreach (var item in imgs)
                    {
                        item.Dispose();
                    }
                }
                HW.Instance.mCard._Card.MoveAxisToAbsolute(AxisID, StartPointPosition, 1000);
                HW.Instance.mCard._Card.WaitAxisStop(AxisID, 5000);

                for (int i = 1; i < PointCount+1; i++)
                {
                    HW.Instance.mCard._Card.MoveAxisToReletive(AxisID, -1 * PointIntervalValue, 1000);
                    HW.Instance.mCard._Card.WaitAxisStop(AxisID, 50000);

                    HW.Instance.mCard.TriggerCamera(0, HW.Instance.lightConfig.GetLightCount(OPTC.LightGroupType.正检));

                    Thread.Sleep(300);

                    imgs = new List<HObject>();
                    for (int a = 0; a < HW.Instance.lightConfig.GetLightCount(OPTC.LightGroupType.正检); a++)
                    {
                        if (DataCenter.OriginImageQueue.TryDequeue(out struct_image))
                        {
                            string errMsg = string.Empty;
                            HObject image;
                            if (!ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(0, struct_image, out image, out errMsg))
                            {
                                MessageBox.Show("自动对焦获取图像失败");
                                struct_image.bytes = null;
                                return;
                            }

                            imgs.Add(image);
                            struct_image.bytes = null;
                        }
                    }
                    if (imgs.Count < HW.Instance.lightConfig.GetLightCount(OPTC.LightGroupType.正检))
                    {
                        MessageBox.Show("图片缺少");
                        return;
                    }
                    ho_Image = imgs[imgIndex - 1].Clone();
                   
                    HTuple num;
                    HOperatorSet.CountObj(ho_Image, out num);
                    if (num == 0)
                    {
                        continue;
                    }
                
                    HOperatorSet.GetImageSize(ho_Image, out w, out h);
                    HOperatorSet.SetPart(hwindow, 0, 0, h, w);
                    //HOperatorSet.WriteImage(ho_Image, "bmp", 0, Directory.GetCurrentDirectory() + "\\" + DateTime.Now.ToString("yyyymmddHHmmssffff"));
                    HOperatorSet.DispObj(ho_Image, hwindow);
                    HOperatorSet.SetColor(hwindow, "blue");
                    HOperatorSet.SetTposition(hwindow, 10, 10);
                    HOperatorSet.WriteString(hwindow, "往下对焦第" + i.ToString() + "个点位");
                    ImageAutoFocus.GetFocusValue(ho_Image, autoFocusType, 3, 3, ref FocusValue, new PointF(0, 0),hwindow);
                    if (FocusValueMax < FocusValue)
                    {
                        FocusValueMax = FocusValue;
                        FocusIndex = i;
                        BestZAixLoca = StartPointPosition - (i * PointIntervalValue);
                    }
                    int imgindex = 0;
                    if (RecipeData.Instance.autoFocusParam.SaveImage)
                    {
                        if (!Directory.Exists(RecipeData.Instance.autoFocusParam.SaveImageDir))
                        {
                            Directory.CreateDirectory(RecipeData.Instance.autoFocusParam.SaveImageDir);
                        }
                        foreach (var item in imgs)
                        {
                            imgindex++;
                            HOperatorSet.WriteImage(item, "jpg", 0, RecipeData.Instance.autoFocusParam.SaveImageDir + "\\" + "下_第" + i + "点" + imgindex + ".jpg");
                        }

                    }
                    foreach (var item in imgs)
                    {

                        item.Dispose();
                    }
                }

                HW.Instance.mCard._Card.MoveAxisToAbsolute(AxisID, BestZAixLoca, 5000);
                HW.Instance.mCard._Card.WaitAxisStop(AxisID, 300000);//等待z轴定位完成

                HOperatorSet.SetColor(hwindow, "green");
                HOperatorSet.SetTposition(hwindow, 100, 100);
                HOperatorSet.WriteString(hwindow, "对焦后位置:" + BestZAixLoca.ToString());

                RecipeData.Instance.recipeBasic.FocusPos = BestZAixLoca;

                RecipeData.Save(HW.Instance.RecipeParam.CurrentProject);
               
                if (ho_Image != null) ho_Image.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show("对焦异常"+ex.ToString());
            }

         
        }


        private void OpenCamera_Click(object sender, EventArgs e)
        {
            string mes = "";
            HW.Instance.CameraM.OpenCameras(ref mes);//打开所有相机
        }

        private void CloseCamera_Click(object sender, EventArgs e)
        {
            //DeviceInit.CloseCamera();
        }

        private void Set_Click(object sender, EventArgs e)
        {
            RecipeData.Save(HW.Instance.RecipeParam.CurrentProject);
        }

        private void FormAutoFocus_Load(object sender, EventArgs e)
        {

            RecipeData.Instance.autoFocusParam.StartPointPosition = RecipeData.Instance.recipeBasic.FocusPos;

            propertyGrid1.SelectedObject = RecipeData.Instance.autoFocusParam;
          
        }

        private void FormAutoFocus_FormClosing(object sender, FormClosingEventArgs e)
        {
            RecipeData.Save(HW.Instance.RecipeParam.CurrentProject);
        }

        private void propertyGrid1_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
        {
            CameraID = RecipeData.Instance.autoFocusParam.CameraID;
            AxisID = RecipeData.Instance.autoFocusParam.AxisID;
            PointCountValue = RecipeData.Instance.autoFocusParam.PointCount;
            StartPointPosition = RecipeData.Instance.autoFocusParam.StartPointPosition;
            PointIntervalValue = RecipeData.Instance.autoFocusParam.PointIntervalValue;
       
        }
    }
}
