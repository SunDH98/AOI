using HalconDotNet;
using OPTC;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MotionCard;
using CameraFactory;
using PublicFuctionMeth;
using System.Windows.Forms;

namespace LightWeakDetection
{
    public class CImageGrayMonitor
    {
     
        public CImageGrayMonitor(List<CameraBase> cameraBases, MotionCardDevice motionCardDevice,OPTController controller,string MachineID)
        {
            mCard = motionCardDevice;
            LightControl = controller;
            this.MachineID = MachineID;
            CameraBases = cameraBases;
           
        }
        public List<CameraBase> CameraBases;
        public MotionCardDevice mCard;
        string MachineID;
        public OPTController LightControl;
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     
        string grayMonitorParamFileName = "grayMonitorParam.xml";
        string grayMonitorDataFileName = "grayMonitorData.xml";
        public string m_ParamPath = "D:\\Param";

        public ImageGrayMonitorParam m_imageGrayMonitorParam = new ImageGrayMonitorParam();
        public List<ImageGrayMonitorData> m_imageGrayMonitorDatas = new List<ImageGrayMonitorData>();

        public void UpdateCategory()
        {
            foreach (var item in m_imageGrayMonitorParam.lightWeakDetectionCategories)
            {
                if (item.CameraIndex != -1 && item.CameraIndex < CameraBases.Count)
                {
                    item.Camera = CameraBases[item.CameraIndex];
                }
                else
                {
                    MessageBox.Show("未配置相机索引");
                }
            }
        }

        public bool CalImageGrayValue(LightWeakDetectionCategory weakDetectionCategory,int index, out HObject img, out double grayValue)
        {
            bool rst = true;
            grayValue = 0;
            img = new HObject();
            try
            {
                if (GetImage(weakDetectionCategory.Camera, weakDetectionCategory._imageGrayMonitorLightParams[index], index + 1, ref img))
                {
                    HObject region;
                    HTuple grayMean = new HTuple(), grayDeviation = new HTuple();
                    List<HObject> imgs = new List<HObject>();
                    RgbToGray(img, out imgs);
                    HOperatorSet.GetDomain(img, out region);
                    switch (weakDetectionCategory._imageGrayMonitorLightParams[index].ImageChannelType)
                    {
                        case ImageGrayMonitorLightParam.ImageChannel.原图:
                            HOperatorSet.Intensity(region, imgs[(int)ImageGrayMonitorLightParam.ImageChannel.原图], out grayMean, out grayDeviation);
                            break;
                        case ImageGrayMonitorLightParam.ImageChannel.红:
                            HOperatorSet.Intensity(region, imgs[(int)ImageGrayMonitorLightParam.ImageChannel.红], out grayMean, out grayDeviation);
                            break;
                        case ImageGrayMonitorLightParam.ImageChannel.绿:
                            HOperatorSet.Intensity(region, imgs[(int)ImageGrayMonitorLightParam.ImageChannel.绿], out grayMean, out grayDeviation);
                            break;
                        case ImageGrayMonitorLightParam.ImageChannel.蓝:
                            HOperatorSet.Intensity(region, imgs[(int)ImageGrayMonitorLightParam.ImageChannel.蓝], out grayMean, out grayDeviation);
                            break;
                        case ImageGrayMonitorLightParam.ImageChannel.黑白:
                            HOperatorSet.Intensity(region, imgs[(int)ImageGrayMonitorLightParam.ImageChannel.黑白], out grayMean, out grayDeviation);
                            break;
                        default:
                            break;
                    }
                 
                    grayValue = grayMean.D;
                    if (region != null) region.Dispose();
                    grayMean.Dispose();
                    grayDeviation.Dispose();
                    foreach (HObject item in imgs)
                    {
                        item.Dispose();
                    }
                    imgs.Clear();
                }
            }
            catch(Exception ex)
            {

            }
            return rst;
        }
        /// <summary>
        /// 彩图转三通道，灰度图
        /// </summary>
        /// <param name="rgbImg">彩色图</param>
        /// <param name="imgRed"></param>
        /// <param name="imgGreen"></param>
        /// <param name="imgBlue"></param>
        /// <param name="imgGray"></param>
        public void RgbToGray(HObject rgbImg, out List<HObject> InspectImages)
        {
            InspectImages = new List<HObject>();

            HObject imgRed;
            HObject imgGreen;
            HObject imgBlue;
            HObject imgGray;
            HOperatorSet.Decompose3(rgbImg, out imgRed, out imgGreen, out imgBlue);
            HOperatorSet.Rgb1ToGray(rgbImg, out imgGray);
            InspectImages.Add(rgbImg.Clone());
            InspectImages.Add(imgRed);
            InspectImages.Add(imgGreen);
            InspectImages.Add(imgBlue);
            InspectImages.Add(imgGray);
        }

        public bool CalAllImageGrayValue(Action<HObject> dispImage)
        {
            string mes = "";
            bool rst = true;
            try
            {
                m_imageGrayMonitorDatas.Clear();
                LightControl.SoftTrigger(0, 0);
                mCard.SetCylinder(true, 2000);
                foreach (var item in m_imageGrayMonitorParam.lightWeakDetectionCategories)
                {
                    item.Camera.SetProperty(CameraProperty.TriggerMode, 1, CameraTriggerMode.SoftTrigger);

                    HObject img = null;
                    for (int index = 0; index < m_imageGrayMonitorParam._monitorNum; index++)
                    {
                        mCard._Card.MoveAxisToAbsolute(0, item.CheckLocalAxis0, 100);
                        Thread.Sleep(5);
                        mCard._Card.MoveAxisToAbsolute(1, item.CheckLocalAxis1, 100);
                        Thread.Sleep(5);
                        mCard._Card.MoveAxisToAbsolute(2, item.CheckLocalAxis2, 10);
                        Thread.Sleep(5);
                        mCard._Card.MoveAxisToAbsolute(3, item.CheckLocalAxis3, 10);

                        if (!mCard.CheckPosition(new int[] { 0, 1,2, 3 }, new double[] { item.CheckLocalAxis0, item.CheckLocalAxis1, item.CheckLocalAxis2, item.CheckLocalAxis3 }, ref mes))
                        {
                            mes += "未到达拍照位置，请检查驱动器是否报警";
                            MessageBox.Show(mes);
                        }


                        Task.Delay(20).Wait();
                 
                        for (int i = 0; i < item._imageGrayMonitorLightParams.Count; i++)
                        {
                            if (!item._imageGrayMonitorLightParams[i].IsCheck)
                            {
                                continue;
                            }
                            if (img != null) { img.Dispose(); img = null; }
                            rst &= GetImage(item.Camera, item._imageGrayMonitorLightParams[i], i + 1, ref img);
                            if (img != null)
                            {
                                List<HObject> imgs = new List<HObject>();
                                HObject region;
                                HTuple grayMean = new HTuple(), grayDeviation = new HTuple();
                                RgbToGray(img, out imgs);
                                HOperatorSet.GetDomain(img, out region);
                                grayMean.Dispose();grayDeviation.Dispose();
                                switch (item._imageGrayMonitorLightParams[i].ImageChannelType)
                                {
                                    case ImageGrayMonitorLightParam.ImageChannel.原图:
                                        HOperatorSet.Intensity(region, imgs[(int)ImageGrayMonitorLightParam.ImageChannel.原图], out grayMean, out grayDeviation);
                                        break;
                                    case ImageGrayMonitorLightParam.ImageChannel.红:
                                        HOperatorSet.Intensity(region, imgs[(int)ImageGrayMonitorLightParam.ImageChannel.红], out grayMean, out grayDeviation);
                                        break;
                                    case ImageGrayMonitorLightParam.ImageChannel.绿:
                                        HOperatorSet.Intensity(region, imgs[(int)ImageGrayMonitorLightParam.ImageChannel.绿], out grayMean, out grayDeviation);
                                        break;
                                    case ImageGrayMonitorLightParam.ImageChannel.蓝:
                                        HOperatorSet.Intensity(region, imgs[(int)ImageGrayMonitorLightParam.ImageChannel.蓝], out grayMean, out grayDeviation);
                                        break;
                                    case ImageGrayMonitorLightParam.ImageChannel.黑白:
                                        HOperatorSet.Intensity(region, imgs[(int)ImageGrayMonitorLightParam.ImageChannel.黑白], out grayMean, out grayDeviation);
                                        break;
                                    default:
                                        break;
                                }
                                double grayValue = grayMean.D;
                                if (dispImage != null)
                                    dispImage(imgs[(int)item._imageGrayMonitorLightParams[i].ImageChannelType]);
                                ImageGrayMonitorLightParam lightParam = item._imageGrayMonitorLightParams[i];
                                double errorValue = grayValue - lightParam.StandardData;
                                EResult result = EResult.NG;
                                if ((Math.Abs(errorValue) - lightParam.ControlRange) > 0)
                                {
                                    result = EResult.NG;
                                }
                                else
                                {
                                    result = EResult.OK;
                                }
                                ImageGrayMonitorData imageGrayMonitorData = new ImageGrayMonitorData();
                                imageGrayMonitorData.Index = m_imageGrayMonitorDatas.Count + 1;
                                imageGrayMonitorData.DataTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                                imageGrayMonitorData.MichineID = MachineID;
                                imageGrayMonitorData.LightIndex = lightParam.LightIndex;
                                imageGrayMonitorData.LightType = lightParam.LightType;
                                imageGrayMonitorData.LightColor = lightParam.LightColor;
                                imageGrayMonitorData.LightValue = item._imageGrayMonitorLightParams[i].LightUpValueSet;
                                imageGrayMonitorData.PositonIndex = index + 1;
                                imageGrayMonitorData.LightName = lightParam.LightName;
                                imageGrayMonitorData.StandardData = lightParam.StandardData;
                                imageGrayMonitorData.ControlRange = lightParam.ControlRange;
                                imageGrayMonitorData.GrayValue = grayValue;
                                imageGrayMonitorData.ErrorRange = errorValue;
                                imageGrayMonitorData.Result = result;
                                m_imageGrayMonitorDatas.Add(imageGrayMonitorData);


                                if (region != null) region.Dispose();
                            
                                img.Dispose();
                                grayMean.Dispose();
                                grayDeviation.Dispose();
                                foreach (HObject item1 in imgs)
                                {
                                    item1.Dispose();
                                }
                                imgs.Clear();
                            }

                        }
                    }
                    if (img != null) { img.Dispose(); img = null; }
                    item.Camera.SetProperty(CameraFactory.CameraProperty.TriggerMode, 1, CameraFactory.CameraTriggerMode.ExternalTrigger);
                }
            }
            catch(Exception ex)
            {
                Log.Error("光源监控过程出现异常" + ex.Message);
            }
            return rst;
        }

        public bool GetImage(CameraBase cameraBase, ImageGrayMonitorLightParam lightParam, int lightTime, ref HObject img)
        {
            bool rst = true;
            img = null;
            try
            {

                LightControl.SoftTrigger(lightParam.LightUpValueSet, lightTime);//触发对应光源

                ImageStruct imageStruct = new ImageStruct();
                for (int i = 0; i < 3; i++)
                {
                    imageStruct = cameraBase.TakePhoto();
                    if (imageStruct.DataLength > 0)
                        break;
                }
                string errMsg = string.Empty;
                rst &= ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(cameraBase.config.CameraIndex, imageStruct, out img, out errMsg);

                LightControl.TurnOffAll();
            }
            catch (Exception ex)
            {

            }
            return rst;
        }

        #region 参数操作
        public bool LoadData(string fullpath)
        {
            try
            {
                char splitChar = ',';
                if (File.Exists(fullpath))
                {
                    m_imageGrayMonitorDatas.Clear();
                    using (StreamReader reader = new StreamReader(fullpath, Encoding.UTF8))
                    {
                        string text = "";
                        int cnt = -1;
                 
                        while (!reader.EndOfStream)
                        {
                            cnt++;
                            text = reader.ReadLine();
                            if (cnt == 0) continue;
                            if(text != string.Empty)
                            {
                                string[] strArray2 = text.Split(splitChar);
                                int index = 0;
                                ImageGrayMonitorData imageGrayMonitorData = new ImageGrayMonitorData();
                                foreach (string item in strArray2)
                                {
                                    int n_data;
                                    double d_data;
                                    switch(index)
                                    {
                                        case 0:
                                            int.TryParse(item, out n_data);
                                            imageGrayMonitorData.Index = n_data;
                                            break;
                                        case 1:
                                            imageGrayMonitorData.DataTime = item;
                                            break;
                                        case 2:
                                            imageGrayMonitorData.MichineID = item;
                                            break;
                                        case 3:
                                            int.TryParse(item, out n_data);
                                            imageGrayMonitorData.LightIndex = n_data;
                                            break;
                                        case 4:
                                            ELightType lightType = ELightType.Coaxial;
                                            Enum.TryParse<ELightType>(item, out lightType);
                                            imageGrayMonitorData.LightType = lightType;
                                            break;
                                        case 5:
                                            ELightColor lightColor = ELightColor.White;
                                            Enum.TryParse<ELightColor>(item, out lightColor);
                                            imageGrayMonitorData.LightColor = lightColor;
                                            break;
                                        case 6:
                                            double.TryParse(item, out d_data);

                                            imageGrayMonitorData.LightValue = d_data;
                                            break;
                                        case 7:
                                            int.TryParse(item, out n_data);
                                            imageGrayMonitorData.PositonIndex = n_data;
                                            break;
                                        case 8:
                                            imageGrayMonitorData.LightName = item;
                                            break;
                                        case 9:
                                            double.TryParse(item, out d_data);
                                            imageGrayMonitorData.StandardData = d_data;
                                            break;
                                        case 10:
                                            double.TryParse(item, out d_data);
                                            imageGrayMonitorData.ControlRange = d_data;
                                            break;
                                        case 11:
                                            double.TryParse(item, out d_data);
                                            imageGrayMonitorData.GrayValue = d_data;
                                            break;
                                        case 12:
                                            double.TryParse(item, out d_data);
                                            imageGrayMonitorData.ErrorRange = d_data;
                                            break;
                                        case 13:
                                            EResult result = EResult.OK;
                                            Enum.TryParse<EResult>(item, out result);
                                            imageGrayMonitorData.Result = result;
                                            break;
                                    }
                                    index++;
                                }
                                m_imageGrayMonitorDatas.Add(imageGrayMonitorData);
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return true;
        }
        public bool SaveData(string fullpath)
        {
            bool rst = true;
            try
            {
                m_imageGrayMonitorParam.grayMonitorDataFileFullPath = fullpath;
                DirectoryInfo file = new DirectoryInfo(fullpath);
                if (!file.Parent.Exists)
                {
                    file.Parent.Create();
                }
                using (StreamWriter fileWriter = new StreamWriter(fullpath, false, Encoding.UTF8))
                {
                    for(int i = 0; i< m_imageGrayMonitorDatas.Count; i++)
                    {
                        ImageGrayMonitorData dataObj = m_imageGrayMonitorDatas[i];
                        string data = string.Empty;
                        if(i == 0 )
                        {
                            data = "编号,时间,机台号,光源编号,光源种类,光源颜色,光源强度,位置,光源名称,标准值,标准值范围(±),检测值,误差值,检测结果";
                            fileWriter.WriteLine(data);
                        }
                        data = (i + 1) + "," + dataObj.DataTime + "," + dataObj.MichineID + "," + dataObj.LightIndex + "," + dataObj.LightType.ToString() + ","
                            + dataObj.LightColor.ToString() + "," + dataObj.LightValue + "," + dataObj.PositonIndex.ToString() + "," + dataObj.LightName + ","
                            + dataObj.StandardData.ToString("f2") + "," + dataObj.ControlRange.ToString("f2") + "," + dataObj.GrayValue.ToString("f2") + "," + dataObj.ErrorRange.ToString("f2") + ","
                            + dataObj.Result.ToString();
                        fileWriter.WriteLine(data);
                    }
                }
            }
            catch (Exception ex)
            {
                rst = false;
            }
            return rst;
        }
        public bool LoadParam(string path)
        {
            try
            {
                m_ParamPath = path;
                string fullPath = path + "\\" + grayMonitorParamFileName;
                string fullDataPath = path + "\\" + grayMonitorDataFileName;
                if (File.Exists(fullPath))
                {
                    m_imageGrayMonitorParam = XmlSerializer<ImageGrayMonitorParam>.Load(fullPath);           
                    if (m_imageGrayMonitorParam == null) m_imageGrayMonitorParam = new ImageGrayMonitorParam();                
                }
                if(File.Exists(fullDataPath))
                {
                    m_imageGrayMonitorDatas = XmlSerializer<List<ImageGrayMonitorData>>.Load(fullDataPath);
                    if (m_imageGrayMonitorDatas == null)
                        m_imageGrayMonitorDatas = new List<ImageGrayMonitorData>();
                }
                UpdateCategory();
            }
            catch(Exception ex)
            {

            }
            return true;
        }
        public bool SaveParam()
        {
            try
            {
                string fullPath = m_ParamPath + "\\" + grayMonitorParamFileName;
                string fullDataPath = m_ParamPath + "\\" + grayMonitorDataFileName;
                DirectoryInfo file = new DirectoryInfo(fullPath);
                if (!file.Parent.Exists)
                {
                    file.Parent.Create();
                }
                XmlSerializer<ImageGrayMonitorParam>.Save(m_imageGrayMonitorParam, fullPath);
                XmlSerializer<List<ImageGrayMonitorData>>.Save(m_imageGrayMonitorDatas, fullDataPath);
            }
            catch (Exception ex)
            {

            }
            return true;
        }
        public bool SaveParam(string path)
        {
            try
            {
                string fullPath = path + "\\" + grayMonitorParamFileName;
                string fullDataPath = path + "\\" + grayMonitorDataFileName;
                DirectoryInfo file = new DirectoryInfo(fullPath);
                if (!file.Parent.Exists)
                {
                    file.Parent.Create();
                }
                XmlSerializer<ImageGrayMonitorParam>.Save(m_imageGrayMonitorParam, fullPath);
                XmlSerializer<List<ImageGrayMonitorData>>.Save(m_imageGrayMonitorDatas, fullDataPath);
            }
            catch(Exception ex)
            {

            }
            return true;
        }
        #endregion
    }
    public class ImageGrayMonitorParam
    {
        //public string FileFullPath { get; set; } = "D:\\Gray";
        public string grayMonitorDataFileFullPath { get; set; } = "D:\\Gray\\grayMonitorData.csv";
        public string _saveDataFilePath = "D:\\GrayMonitor";
        public string _saveDataFileName = "Result.csv";
        public DateTime _saveDataFileTime = DateTime.Now;

        //测试数目
        public int _monitorNum = 5;

        public BindingList<LightWeakDetectionCategory> lightWeakDetectionCategories = new BindingList<LightWeakDetectionCategory>();
    }

    public class LightWeakDetectionCategory
    {
        public LightWeakDetectionCategory() { }
        public LightWeakDetectionCategory(CameraBase cameraBase,int cameraIndex,int ChNum,int ModelNum)
        {
            Name = cameraBase.config.CameraName + "点检类型";
            Camera = cameraBase;
            CameraIndex = cameraIndex;
            int num = ChNum * ModelNum;
            for (int i = 0; i < num; i++)
            {
                _imageGrayMonitorLightParams.Add(new ImageGrayMonitorLightParam());
            }
        }
        public string Name { get; set; }

        public int CameraIndex = -1;
        [System.Xml.Serialization.XmlIgnore]
        public CameraBase Camera;

        public double CheckLocalAxis0;
        public double CheckLocalAxis1;
        public double CheckLocalAxis2;
        public double CheckLocalAxis3;

        public double FocusPos;

        //检测光源配置
        public List<ImageGrayMonitorLightParam> _imageGrayMonitorLightParams = new List<ImageGrayMonitorLightParam>();
        public int GetTestLightNum()
        {
            return _imageGrayMonitorLightParams.FindAll(s => s.IsCheck == true).Count;
        }
    }
    public class ImageGrayMonitorLightParam
    {
        public enum ImageChannel
        {
            原图,
            红,
            绿,
            蓝,
            黑白,
        }

        [DisplayName("是否检测")]
        public bool IsCheck { get; set; }
        int mLightUpValueSet;
        [DisplayName("光源触发强度")]
        public int LightUpValueSet
        {
            get 
            {
                return mLightUpValueSet; 
            }
            set
            {
                if (value<0)
                {
                    mLightUpValueSet = 0;
                }
                else if (value>255)
                {
                    mLightUpValueSet = 255;
                }
                else
                {
                    mLightUpValueSet = value;
                }
            }
        }
        [DisplayName("名称")]
        public string LightShowName { get; set; } = "检测光_道次:";
        [DisplayName("图像通道")]
        public ImageChannel ImageChannelType { get; set; } = ImageChannel.原图; 
        public int LightIndex { get; set; }
        [DisplayName("光源类型")]
        public ELightType LightType { get; set; }
        [DisplayName("光源颜色")]
        public ELightColor LightColor { get; set; }
        [DisplayName("光源名称")]
        public string LightName { get; set; }
        [DisplayName("标准亮度值")]
        public double StandardData { get; set; }
        [DisplayName("标准范围")]
        public double ControlRange { get; set; }
       
    }

    public class ImageGrayMonitorData
    {
        public int Index { get; set; } = 0;

        public string MichineID { get; set; } = "AOI";

        //public DateTime _Time = DateTime.Now;

        public string DataTime { get; set; } = "2024/04/26 15:00:00";

        public double GrayValue { get; set; } = 10;

        public int LightIndex { get; set; } = 0;

        public ELightType LightType { get; set; } = ELightType.Coaxial;

        public ELightColor LightColor { get; set; } = ELightColor.White;

        public double LightValue { get; set; } = 10;

        public int PositonIndex { get; set; } = 0;

        public string LightName { get; set; } = "测试";

        public double StandardData { get; set; } = 20;

        public double ControlRange { get; set; } = 10;

        public double ErrorRange { get; set; } = 0;

        public EResult Result { get; set; } = EResult.OK;

    }
    public enum ELightType
    {
        Coaxial = 0,
        Ring = 1,
    }
    public enum ELightColor
    {
        White = 0,
        Red = 1,
        Green = 2,
        Blue = 3,
        UV,

    }
    public enum EResult
    {
        OK = 0,
        NG,
    }

}
