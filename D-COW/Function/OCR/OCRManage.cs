using HalconDotNet;
using OPTC;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace D_AOISystem
{
    public class OCRManage
    {
        private char[] OCRAllowCode = new char[] {'a' };
        public OCRManage() { }

        public OCRManage(string strCurRecipeName, ref OPTController lightControler, ref List<LightGroupParam> listLightParam,
                ref CameraFactory.CameraBase UpCamera, ref CameraFactory.CameraBase DownCamera) 
        {
            m_RecipeName = strCurRecipeName;
            m_lightControl = lightControler;
            m_lightGroupParams = listLightParam;
            m_OCRUpCamera = UpCamera;
            m_OCRDownCamera = DownCamera;
        
        }
        //设置类内操作类
        public void SetOCRObjParam(string strCurRecipeName,  OPTController lightControler, List<LightGroupParam> listLightParam,
                 CameraFactory.CameraBase UpCamera,  CameraFactory.CameraBase DownCamera)
        {
            m_RecipeName = strCurRecipeName;
            m_lightControl = lightControler;
            m_lightGroupParams = listLightParam;
            m_OCRUpCamera = UpCamera;
            m_OCRDownCamera = DownCamera;
           
        }
        //public OCRManage(OcrNS.Ocr objUp, OcrNS.Ocr objDown)
        //{
        //    m_OcrUpObj = objUp;
        //    m_OcrDownObj = objDown;
        //}
        [XmlIgnore]
        public Action<HObject> ShowUpImage;
        [XmlIgnore]
        public Action<HObject> ShowDownImage;
        //上相机的OCR对象
        
        public OcrNS.Ocr m_OcrUpObj { set; get; } = new OcrNS.Ocr ();
        //下相机的OCR对象
        
        public OcrNS.Ocr m_OcrDownObj { set; get; } = new OcrNS.Ocr ();
        //上下相机管理参数
        public Function.OCR.OCRManageParam m_OcrManageParam = new Function.OCR.OCRManageParam();

        [XmlIgnore]
        private OPTController m_lightControl = null;
        [XmlIgnore]
        List<LightGroupParam> m_lightGroupParams = new List<LightGroupParam>();
     

        [XmlIgnore]
        private CameraFactory.CameraBase m_OCRUpCamera = null;
        [XmlIgnore]
        private CameraFactory.CameraBase m_OCRDownCamera = null;
        [XmlIgnore]
        public string m_RecipeName = "";//记录运行时的配方名，用于自动运行状态下更新配方内的OCR光控数据，
        //OCR识别是否完成，用于运动线程判断是否已经进行OCR识别,获取识别ID
        private bool m_IsOCRFinish = false;
        string m_OCRCodeUp = "";
        string m_OCRCodeDown = "";
        //相机ID
        public const int m_CameraIdUp = 2;   
        public const int m_CameraIdDown = 3;

        //离线缓存的图片
        [XmlIgnore]
        public List<HObject> m_list_ImageUp = new List<HObject> ();
        [XmlIgnore]
        public int m_listUp_index = 0;
        [XmlIgnore]
        public List<HObject> m_list_ImageDown = new List<HObject> ();
        [XmlIgnore]
        public int m_listDown_index = 0;
        //相机取图超时时间
        int m_CameraOverTiem = 2000;
        [XmlIgnore]
        public string m_ToolName = "OCR";

        [XmlIgnore]
        public static List<Function.OCR.CRecordCode> m_RecordCode = new List<Function.OCR.CRecordCode>();
        //public bool Init()
        //{
        //    try
        //    {
                
        //    }
        //    catch(Exception ex)
        //    {
        //        return false;
        //    }
        //    return true;
        //}

        //离线功能用于测试
        public bool Run( out string OCRid, out HObject Image, MainFlow.WaferInfo curWafer, bool isOffline = false)
        {
            OCRid = "";
            int UpOrDown = 0;
            HOperatorSet.GenEmptyObj (out Image);
            if (m_OcrManageParam.isEnable == false)
            {
                //如果OCR不开启，则ID默认
                UpOrDown = m_OcrManageParam.IsEnableOCRUp == true ? 0 : 1;
                UpOrDown = m_OcrManageParam.IsEnableOCRDown == true ? 1 : 0;
                Image = OCRGetImage(UpOrDown, isOffline);
                string time = DateTime.Now.ToString ("MMddhhmmss");
                if(m_OcrManageParam.isUseTimeID == true)
                {
                    curWafer.WaferID = "Error" + time;
                }
                else
                {
                    //不进行操作
                }
                return false;
            }
            Image.Dispose ();
            if (m_OcrManageParam.IsEnableOCRUp == true)
            {
                UpOrDown = 0;
                ClearOCRId (UpOrDown);
                Image = OCRGetImage (UpOrDown, isOffline);
                
                ImageProceeOCR (Image, UpOrDown, curWafer);

            }
            if(m_OcrManageParam.IsEnableOCRDown == true)
            {
                UpOrDown = 1;
                ClearOCRId (UpOrDown);
                Image = OCRGetImage (UpOrDown, isOffline);
                
                ImageProceeOCR (Image, UpOrDown, curWafer);
            }
            //查找档案，判断档案内是否存在对应的OCR，如果不存在对应的OCR则提示报警
            OCRid = GetCurOCRID();

            string strId = OCRid;
            if(curWafer != null)
            {
                if (OCRid != string.Empty)
                {
                    if (m_OcrManageParam.IsCompareRecordCode == true)
                    {
                        if (m_RecordCode.Count > 0)
                        {
                            Function.OCR.CRecordCode recordTmp = m_RecordCode.Find(s =>( s.ocrCode == strId && s.cassetName == curWafer.CasseterID));
                            if(recordTmp!=null)
                            {
                                string time = DateTime.Now.ToString("yyMMddHHmmss");
                                OCRid += "SameID" + time;
                                Log.Debug("OCR::ID相同" + recordTmp.ocrCode);
                            }
                           
                        }
                    }

                    Function.OCR.CRecordCode record = new Function.OCR.CRecordCode(curWafer.CasseterID, OCRid);
                    if(m_RecordCode.Count <= m_OcrManageParam.RecordNum)
                    {
                        m_RecordCode.Add(record);
                    }
                    else
                    {
                        m_RecordCode.RemoveAt(0);
                        m_RecordCode.Add(record);
                    }

                    curWafer.WaferID = OCRid;
                    //更新运行时的配方名
                    m_RecipeName = curWafer.Recipe;
                }
                else
                {
                    curWafer.WaferID = DateTime.Now.ToString("MMddhhmmss");
                }
            }         
            //处理完成标志位
            m_IsOCRFinish = true;
            return true;
        }
        public bool Run(out string OCRid, out HObject Image, MainFlow.WaferInfo curWafer,Function.OCR.OCRManageParam ocrParam,List<LightGroupParam> lightParams, bool isOffline = false)
        {
            OCRid = "";
            int UpOrDown = 0;
            HOperatorSet.GenEmptyObj(out Image);
            if (ocrParam.isEnable == false)
            {
                //如果OCR不开启，则ID默认
                UpOrDown = ocrParam.IsEnableOCRUp == true ? 0 : 1;
                UpOrDown = ocrParam.IsEnableOCRDown == true ? 1 : 0;
                Image = OCRGetImage(UpOrDown, isOffline);
                string time = DateTime.Now.ToString("MMddhhmmss");
                if (m_OcrManageParam.isUseTimeID == true)
                {
                    curWafer.WaferID = "Error" + time;
                }
                else
                {
                    //不进行操作
                }
                return false;
            }
            Image.Dispose();
            if (ocrParam.IsEnableOCRUp == true)
            {
                UpOrDown = 0;
                ClearOCRId(UpOrDown);
                Image = TriggerOCR(UpOrDown, ocrParam, lightParams, isOffline, 1);

                ImageProceeOCR(Image, UpOrDown, curWafer);

            }
            if (ocrParam.IsEnableOCRDown == true)
            {
                UpOrDown = 1;
                ClearOCRId(UpOrDown);
                Image = TriggerOCR(UpOrDown, ocrParam, lightParams, isOffline, 1);

                ImageProceeOCR(Image, UpOrDown, curWafer);
            }
            //查找档案，判断档案内是否存在对应的OCR，如果不存在对应的OCR则提示报警
            OCRid = GetCurOCRID();

            string strId = OCRid;
            if (curWafer != null)
            {
                if (OCRid != string.Empty)
                {
                    if (ocrParam.IsCompareRecordCode == true)
                    {
                        if (m_RecordCode.Count > 0)
                        {
                            Function.OCR.CRecordCode recordTmp = m_RecordCode.Find(s => (s.ocrCode == strId && s.cassetName == curWafer.CasseterID));
                            if (recordTmp != null)
                            {
                                string time = DateTime.Now.ToString("yyMMddHHmmss");
                                OCRid += "SameID" + time;
                                Log.Debug("OCR::ID相同" + recordTmp.ocrCode);
                            }

                        }
                    }

                    Function.OCR.CRecordCode record = new Function.OCR.CRecordCode(curWafer.CasseterID, OCRid);
                    if (m_RecordCode.Count <= m_OcrManageParam.RecordNum)
                    {
                        m_RecordCode.Add(record);
                    }
                    else
                    {
                        m_RecordCode.RemoveAt(0);
                        m_RecordCode.Add(record);
                    }

                    curWafer.WaferID = OCRid;
                    //更新运行时的配方名
                    m_RecipeName = curWafer.Recipe;
                }
                else
                {
                    curWafer.WaferID = DateTime.Now.ToString("MMddhhmmss");
                }
            }
            //处理完成标志位
            m_IsOCRFinish = true;
            return true;
        }



        //对比档案
        public string  GetCurOCRID()
        {
            string OCRID = "";
            //查找档案，判断档案内是否存在对应的OCR，如果不存在对应的OCR则提示报警
            if (m_OcrManageParam.IsEnableOCRUp == true && m_OcrManageParam.IsEnableOCRDown == true)
            {
                if (m_OCRCodeUp.Length > m_OCRCodeDown.Length)
                    OCRID = m_OCRCodeUp;
                else
                    OCRID = m_OCRCodeDown;
            }
            else if (m_OcrManageParam.IsEnableOCRUp == true)
            {
                OCRID = m_OCRCodeUp;
            }
            else if (m_OcrManageParam.IsEnableOCRDown == true)
            {
                OCRID = m_OCRCodeDown;
            }
            else
            {
                OCRID = "";
            }
            OCRID = ParseOCRID(OCRID);
            //复位完成标志位
            ReSetOCRState ();
            return OCRID;
        }             
        //获取OCR是否识别完成状态 
        public bool GetOCRState()
        {
            return m_IsOCRFinish;
        }
        //复位OCR完成状态
        public void ReSetOCRState()
        {
            m_IsOCRFinish = false;
        }
        //更新光控配方参数
   
        private string ParseOCRID(string strId)
        {
            string id = strId;

            if (m_OcrManageParam.RemoveSpecialSymbol)
            {
                id = System.Text.RegularExpressions.Regex.Replace(id, @"[^a-zA-Z0-9]", "");
            }

            if (m_OcrManageParam.ReplaceOTo0)
            {
                id = id.Replace("O", "0");
                id = id.Replace("o", "0");
            }

            if (id.ToCharArray().Count() > m_OcrManageParam.LengthCutCount)
            {
                id = id.Substring(0, m_OcrManageParam.LengthCutCount);
                id += "Cut";
            }

            //如果识别长度小于设定值，则使用固定格式写入
            if (id.Length != m_OcrManageParam.ShorterCodeLength && m_OcrManageParam.isEnableCodeLength == true)
            {
                //string time = DateTime.Now.ToString ("MMddhhmmss");
                id = id + "LengthError";
            }
            return id;
        }
        public HObject TriggerOCR(int UpOrDown, bool isOffline = false, int LightTime = 0)
        {
            HObject Image = null;
            if (m_lightControl == null)
            {
                Log.Error("OCR::光控对象为NULL");
                return Image;
            }
            if (false == isOffline)
            {
                //使用第二个光控触发OCR拍照,指定第几道光触发
                //HW.Instance.mCard.TriggerCamera_All (1, CameraId, LightTime);
               
                if(UpOrDown == 0)      
                {
                    if (m_OCRUpCamera == null)
                    {
                        Log.Error("OCR::上相机对象为NULL");
                        return Image;
                    }

                    CameraFactory.CameraTriggerMode camTriggerModel = CameraFactory.CameraTriggerMode.ExternalTrigger;
                    double dCamTriggerModel = 0;
                    m_OCRUpCamera.GetProperty (CameraFactory.CameraProperty.TriggerMode, ref dCamTriggerModel, ref camTriggerModel);
                    m_lightControl.SoftTrigger (OPTC.LightGroupType.OCR上相机, m_lightGroupParams, 1);//触发第一道光控
                    CameraFactory.ImageStruct ImageData = new CameraFactory.ImageStruct ();
                    if (m_OCRUpCamera != null)
                    {
                        for(int i = 0; i < 3; i++)
                        {
                            ImageData = m_OCRUpCamera.TakePhoto();
                            if(ImageData.DataLength > 0 )
                            {
                                break;
                            }
                        }
                        
                    }
                    else
                    {
                        Log.Error("OCR::上相机对象为NULL");
                    }
                    string errMsg = string.Empty;
                    bool bret = Common.ImageDataOperator.GenSoftTriggetImage (ImageData, out Image, ref errMsg);
                    if (bret == false)
                    {
                        if (ImageData.DataLength == 0 || ImageData.bytes == null || ImageData.Width == 0)
                        {
                            Log.Error("OCR::上相机图像数据为NULL，图像数据长度为::" + ImageData.DataLength.ToString());
                        }
                        Log.Error("OCR::上相机转码异常" + errMsg);
                    }
                    m_lightControl.TurnOffAll();
                }
                else
                {
                    if (m_OCRDownCamera == null)
                    {
                        Log.Error("OCR::下相机对象为NULL");
                        return Image;
                    }
                       
                    CameraFactory.CameraTriggerMode camTriggerModel = CameraFactory.CameraTriggerMode.ExternalTrigger;
                    double dCamTriggerModel = 0;
                    m_OCRDownCamera.GetProperty (CameraFactory.CameraProperty.TriggerMode, ref dCamTriggerModel, ref camTriggerModel);
                    m_lightControl.SoftTrigger (OPTC.LightGroupType.OCR下相机, m_lightGroupParams, 1);//触发第第一道光控的第二个通道
                    CameraFactory.ImageStruct ImageData = new CameraFactory.ImageStruct ();
                    if (m_OCRDownCamera != null)
                    {
                        for(int i = 0; i < 3; i++)
                        {
                            ImageData = m_OCRDownCamera.TakePhoto();
                            if(ImageData.DataLength > 0)
                            {
                                break;
                            }
                        }
                       
                     }
                    else
                    {
                        Log.Error("OCR::上相机对象为NULL");
                    }
                    string errMsg = string.Empty;
                    bool bret = Common.ImageDataOperator.GenSoftTriggetImage (ImageData, out Image, ref errMsg);
                    if (bret == false)
                    {
                        if (ImageData.DataLength == 0 || ImageData.bytes == null || ImageData.Width == 0)
                        {
                            Log.Error("OCR::下相机图像数据为NULL，图像数据长度为::" + ImageData.DataLength.ToString());
                        }
                        Log.Error("OCR::下相机转码异常" + errMsg);
                    }
                    m_lightControl.TurnOffAll();
                }
            }
            else
            {          
                //加载上相机图片
                if(m_OcrManageParam.IsEnableOCRUp == true && m_list_ImageUp.Count > 0 
                    && m_list_ImageUp.Count > m_listUp_index && UpOrDown == 0)
                {
                    try
                    {

                        //HOperatorSet.ReadImage (out Image, m_OcrManageParam.StrImageFileUp);
                        Image = m_list_ImageUp[m_listUp_index];
                        m_listUp_index++;
                        //DataCenterOCRUp.HImageQueue.Enqueue (img);
                    }
                    catch(Exception ex)
                    {                        
                    }
                }
                //加载下相机图片
                if (m_OcrManageParam.IsEnableOCRDown == true && m_list_ImageDown.Count > 0 
                    && m_list_ImageDown.Count > m_listDown_index && UpOrDown == 1)
                {
                    try
                    {
                        Image = m_list_ImageDown[m_listDown_index];
                        m_listDown_index++;
                    }
                    catch (Exception ex)
                    {
                    }
                }    
            }
            return Image;
        }
        public HObject TriggerOCR(int UpOrDown, Function.OCR.OCRManageParam ocrParam,List<LightGroupParam> lightParams, bool isOffline = false, int LightTime = 0)
        {
            HObject Image = null;
            if (m_lightControl == null)
            {
                Log.Error("OCR::光控对象为NULL");
                return Image;
            }
            if (false == isOffline)
            {
                if (UpOrDown == 0)
                {
                    if (m_OCRUpCamera == null)
                    {
                        Log.Error("OCR::上相机对象为NULL");
                        return Image;
                    }

                    CameraFactory.CameraTriggerMode camTriggerModel = CameraFactory.CameraTriggerMode.ExternalTrigger;
                    double dCamTriggerModel = 0;
                    m_OCRUpCamera.GetProperty(CameraFactory.CameraProperty.TriggerMode, ref dCamTriggerModel, ref camTriggerModel);
                    m_lightControl.SoftTrigger(OPTC.LightGroupType.OCR上相机, lightParams, 1);//触发第一道光控
                    CameraFactory.ImageStruct ImageData = new CameraFactory.ImageStruct();
                    if (m_OCRUpCamera != null)
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            ImageData = m_OCRUpCamera.TakePhoto();
                            if (ImageData.DataLength > 0)
                            {
                                break;
                            }
                        }

                    }
                    else
                    {
                        Log.Error("OCR::上相机对象为NULL");
                    }
                    string errMsg = string.Empty;
                    bool bret = ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(HW.Instance.systemParam.UpOCRCameraIndex, ImageData, out Image, out errMsg);
                    if (bret == false)
                    {
                        if (ImageData.DataLength == 0 || ImageData.bytes == null || ImageData.Width == 0)
                        {
                            Log.Error("OCR::上相机图像数据为NULL，图像数据长度为::" + ImageData.DataLength.ToString());
                        }
                        Log.Error("OCR::上相机转码异常" + errMsg);
                    }
                    m_lightControl.TurnOffAll();
                }
                else
                {
                    if (m_OCRDownCamera == null)
                    {
                        Log.Error("OCR::下相机对象为NULL");
                        return Image;
                    }

                    CameraFactory.CameraTriggerMode camTriggerModel = CameraFactory.CameraTriggerMode.ExternalTrigger;
                    double dCamTriggerModel = 0;
                    m_OCRDownCamera.GetProperty(CameraFactory.CameraProperty.TriggerMode, ref dCamTriggerModel, ref camTriggerModel);
                    m_lightControl.SoftTrigger(OPTC.LightGroupType.OCR下相机, lightParams, 1);//触发第第一道光控的第二个通道
                    CameraFactory.ImageStruct ImageData = new CameraFactory.ImageStruct();
                    if (m_OCRDownCamera != null)
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            ImageData = m_OCRDownCamera.TakePhoto();
                            if (ImageData.DataLength > 0)
                            {
                                break;
                            }
                        }

                    }
                    else
                    {
                        Log.Error("OCR::上相机对象为NULL");
                    }
                    string errMsg = string.Empty;
                    bool bret = ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(HW.Instance.systemParam.DownOCRCameraIndex, ImageData, out Image, out errMsg);
                    if (bret == false)
                    {
                        if (ImageData.DataLength == 0 || ImageData.bytes == null || ImageData.Width == 0)
                        {
                            Log.Error("OCR::下相机图像数据为NULL，图像数据长度为::" + ImageData.DataLength.ToString());
                        }
                        Log.Error("OCR::下相机转码异常" + errMsg);
                    }
                    m_lightControl.TurnOffAll();
                }
            }
            else
            {
                //加载上相机图片
                if (ocrParam.IsEnableOCRUp == true && m_list_ImageUp.Count > 0
                    && m_list_ImageUp.Count > m_listUp_index && UpOrDown == 0)
                {
                    try
                    {
                        Image = m_list_ImageUp[m_listUp_index];
                        m_listUp_index++;
                    }
                    catch (Exception ex)
                    {
                    }
                }
                //加载下相机图片
                if (ocrParam.IsEnableOCRDown == true && m_list_ImageDown.Count > 0
                    && m_list_ImageDown.Count > m_listDown_index && UpOrDown == 1)
                {
                    try
                    {
                        Image = m_list_ImageDown[m_listDown_index];
                        m_listDown_index++;
                    }
                    catch (Exception ex)
                    {
                    }
                }
            }
            return Image;
        }

        private HObject OCRGetImage(int UpOrDown, bool isOffline = false)
        {
            HObject img = null;
            try
            {
                //上相机取图
                if (UpOrDown == 0)
                {
                    //光控先默认等于1
                    img = TriggerOCR(UpOrDown, isOffline, 1);
                    //计时
                    //Stopwatch stopwatch = new Stopwatch ();
                    //stopwatch.Start ();
                    if (img != null)
                    {
                        //旋转图片
                        if (m_OcrUpObj != null)
                        {
                            // if(m_OcrUpObj.ImageRotateAngle != 0 && isOffline == false)
                            //{
                            //    HOperatorSet.RotateImage(img, out img, new HTuple(m_OcrUpObj.ImageRotateAngle), "bilinear");
                            //}
                        }
                        ////显示图片  
                        //if (ShowUpImage != null)
                        //    ShowUpImage(img);
                    }
                    else
                    {
                        Log.Error("OCR::上相机取图为NULL");
                    }
                }
                else
                {//下相机取图
                 //清空缓存中的图片，防止意外错误

                    //光控先默认等于1
                    img = TriggerOCR(UpOrDown, isOffline, 1);

                    if (img != null)
                    {
                        //旋转图片
                        if (m_OcrDownObj != null)
                        {
                            //if (m_OcrDownObj.ImageRotateAngle != 0 && isOffline == false)
                            //{
                            //    HOperatorSet.RotateImage(img, out img, new HTuple(m_OcrDownObj.ImageRotateAngle), "bilinear");
                            //}
                        }
                        ////显示图片     
                        //if (ShowDownImage != null)
                        //    ShowDownImage (img);
                    }
                    else
                    {
                        Log.Error("OCR::下相机取图为NULL");
                    }
                }

            }
            catch (Exception ex)
            {
                return null;
            }
            return img;
        }




        private void ClearOCRId(int UpOrDown)
        {
            if (UpOrDown == 0)
                m_OCRCodeUp = "";
            else
                m_OCRCodeDown = "";
        }
        private void ImageProceeOCR(HObject img, int nUpOrDown, MainFlow.WaferInfo curWafer)
        {
            if (m_OcrUpObj == null || m_OcrDownObj == null ) return;
            if (img == null) return;
            if (img.IsInitialized () != true) return;
            string strId = "";
            if (nUpOrDown == 0)
            {
                //strId = m_OcrUpObj.AllRun (img);
                strId = strId.Replace("/", "");
                //StorageImageOCR (img, m_OcrManageParam.IsSaveImageUp, m_OcrManageParam.StrSaveImageFileUp, strId, curWafer, nUpOrDown);
                m_OCRCodeUp = strId;
            }            
            else
            {
                //strId = m_OcrDownObj.AllRun (img);
                strId = strId.Replace("/", "");
                //StorageImageOCR (img, m_OcrManageParam.IsSaveImageDown, m_OcrManageParam.StrSaveImageFileDown,strId, curWafer, nUpOrDown);
                m_OCRCodeDown = strId;
            }
            return;
        }
        //存图
        public bool StorageImageOCR(HObject img, bool isSaveImage, string strSaveFile, string id, MainFlow.WaferInfo curWafer, int nUpOrDown = 0)
        {
            if (isSaveImage != true || strSaveFile == "")
                return false;
                     
            try
            {
                string saveDirPath = strSaveFile; //
                string strSaveFilePath = "";
                string dataTime = DateTime.Now.ToString ("MM-dd-hh-mm-ss");
                string LayerNo = "-1";
                string Recipe = "NULL";
                string StationNo = "-1";
                if (curWafer != null)
                {
                    LayerNo = curWafer.LayerNo.ToString();//层号
                    Recipe = curWafer.Recipe;//配方名
                    StationNo = curWafer.StationNo.ToString();//站号
                }
                string strID = "";
                if(id.Length > m_OcrManageParam.ShorterCodeLength)
                {
                    strID = id;
                }
                else
                {
                    strID = id + "NULL";
                }
                if (nUpOrDown == 0)
                {
                    saveDirPath = saveDirPath + "\\" + Recipe + "\\" + StationNo;
                    if (!Directory.Exists (saveDirPath))
                    {
                        Directory.CreateDirectory (saveDirPath);
                    }                   
                    if (id != "")
                    {                       
                        strSaveFilePath = saveDirPath + "\\" + Recipe + "_" + StationNo  + "_" + LayerNo + "_" + strID + "_" + dataTime + ".bmp";
                    }
                    else
                    {
                        strSaveFilePath = saveDirPath + "\\" + Recipe + "_" + StationNo + "_" + LayerNo + "_"+ dataTime + ".bmp";
                    }
                }
                else
                {
                    saveDirPath = saveDirPath + "\\" + Recipe + "\\" + StationNo;
                    if (!Directory.Exists (saveDirPath))
                    {
                        Directory.CreateDirectory (saveDirPath);
                    }
                    if (id != "")
                    {
                        strSaveFilePath = saveDirPath + "\\" + Recipe + "_" + StationNo + "_" + LayerNo + "_" + strID + "_"  + dataTime + ".bmp";
                    }
                    else
                    {
                        strSaveFilePath = saveDirPath + "\\" + Recipe + "_" + StationNo + "_" + LayerNo + "_" + ".bmp";
                    }
                }
                HOperatorSet.WriteImage (img, "bmp", 0, strSaveFilePath);
            }
            catch(Exception ex)
            {
                Log.Error("OCR::存图异常" + ex.ToString());
                Log.Exception(ex);

                return false;
            }
            return true;
        }
        public bool Save(string strBasePath, string RecipeName)
        {
            bool bret = false;
            try
            {
                string strFullPaht = strBasePath + "\\" + RecipeName + "\\" + m_ToolName;
                if(!Directory.Exists(strFullPaht))
                {
                    Directory.CreateDirectory (strFullPaht);
                }
                string strFileFullName = strFullPaht + "\\" + "Param.xml";
                bret = XMLSerializer<OCRManage>.Save (this, strFileFullName);
            }
            catch (Exception ex)
            {
                //OCR保存异常异常
                return false;
            }
            return true;
        }
        public bool Load(string strBasePath, string RecipeName)
        {
            bool bret = false;
            try
            {
                string strFullPaht = strBasePath + "\\" + RecipeName + "\\" + m_ToolName;             
                string strFileFullName = strFullPaht + "\\" + "Param.xml";
                if(!File.Exists(strFileFullName))
                {
                    return false;
                }
                OCRManage obj = XMLSerializer<OCRManage>.Load (strFileFullName);
                if(obj != null)
                {
                     m_OcrUpObj = obj.m_OcrUpObj;
                     m_OcrDownObj = obj.m_OcrDownObj;
                     m_OcrManageParam = obj.m_OcrManageParam;

                    bret = true;
                }
                else
                {
                    bret = false;
                }
            }
            catch (Exception)
            {

                return false;
            }
            return bret;
        }
        public bool SaveRecordID(List<Function.OCR.CRecordCode> recordCode, string strFilePath)
        {
            try
            {
                if(!Directory.Exists(strFilePath))
                {
                    Directory.CreateDirectory (strFilePath);
                }
                string Name = "OCR_RecordCode.xml";
                string fileFullPath = strFilePath + "\\" + Name;
                XML.XMLSerializer<List<Function.OCR.CRecordCode>>.Save (recordCode, fileFullPath);
            }
            catch(Exception ex)
            {
                return false;
            }
            return true;
        }
        public bool LoadRecordID(ref List<Function.OCR.CRecordCode> recordCode, string strFilePath)
        {
            //recordCode = new List<Function.OCR.CRecordCode> ();
            try
            {
                string Name = "OCR_RecordCode.xml";
                string fileFullPath = strFilePath + "\\" + Name;
                if (!File.Exists (fileFullPath))
                {
                    return false;
                }
                if (recordCode == null)
                {
                    recordCode = new List<Function.OCR.CRecordCode> ();
                }
                List<Function.OCR.CRecordCode> obj =  XML.XMLSerializer<List<Function.OCR.CRecordCode>>.Load (fileFullPath);
                if(obj != null)
                {
                    recordCode.AddRange (obj);
                }
            }
            catch ( Exception ex)
            {

                return false;
            }
            return true;
        }
    }
}
