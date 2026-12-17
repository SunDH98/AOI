using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using RecipeLibrary;

namespace D_AOISystem.Common
{
    public class OT
    {
        public  static OT Instance 
        {
            get
            {
                if(instance == null)
                {
                    instance = new OT ();
                }
                return instance;
            }
        }
        private static OT instance = null;
        private OT() { }
        [XmlIgnore]
        public static string m_ToolName = "Tool_OT";//工具名
        //配方名
        public string m_RecipeName = "Tool_OT";
        //当前保存路径
        [XmlIgnore]
        public string m_CurRecipePath = "";


        //[Browsable (false)]//不在属性表里显示
        public Device.Aligner.CAlignerManage alignerManage { set; get; } = new Device.Aligner.CAlignerManage();

        //[DisplayName("OCR参数")]
        //[Browsable (false)]//不在属性表里显示
        public OCRManage ocrManage { get; set; } = new OCRManage();

   
        public bool RecipeChange(string strRecipePath, string recipeName)
        {
            if(instance == null)
            {
                Log.Error("OT对象丢失，无法加载配方：：" + recipeName);
            }
            bool bret = true;// Load(strRecipePath, recipeName);
            if (HW.Instance.CameraM.CameraList.Count > 3)
            {
                instance.ocrManage.SetOCRObjParam(recipeName, 
                     HW.Instance.lightConfig_2, RecipeData.Instance.lightConfig_2.lightGroupParams,
                     HW.Instance.CameraM.CameraList[2], HW.Instance.CameraM.CameraList[3]);
            }
            if (!HW.Instance.systemParam.HansAligner)
            {
                Device.Aligner.CAlignerManage aligner = instance.alignerManage;
                if (aligner != null)
                {
                    aligner.SetSerialInstance(HW.Instance.m_AlignerSerial);
                    if (aligner.GetSerialInstance() != null)
                    {
                        if (aligner.GetSerialInstance().GetSerialPortSatae() == false)
                        {
                            aligner.GetSerialInstance().OpenSerial();
                        }
                        aligner.Init();
                    }
                }
            }
          

            return bret;
        }

        public bool Init(string recipeName, HW hw, RecipeData recipe)
        {
            try
            {
                if (hw.CameraM.CameraList.Count > 3)
                {
                    instance.ocrManage.SetOCRObjParam(recipeName,
                         hw.lightConfig_2, recipe.lightConfig_2.lightGroupParams,
                         hw.CameraM.CameraList[2], hw.CameraM.CameraList[3]);
                }
                Device.Aligner.CAlignerManage aligner = instance.alignerManage;
                if (aligner != null)
                {
                
                    aligner.SetSerialInstance(hw.m_AlignerSerial);
                    if (aligner.GetSerialInstance() != null)
                    {
                        if (aligner.GetSerialInstance().GetSerialPortSatae() == false)
                        {
                            aligner.GetSerialInstance().OpenSerial();
                        }
                        aligner.Init();
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        public bool Save(string strSavePath, string recipeName)
        {
            bool bret = true;
            string strFileName = strSavePath + "\\" + recipeName + "\\" + m_ToolName + ".xml";
            bret = XMLSerializer<OT>.Save(this, strFileName);

                //if (alignerManage != null)
                //    bret &= alignerManage.Save (strSavePath, recipeName);
                //else
                //    bret = false;
                //if (ocrManage != null)
                //    bret &= ocrManage.Save (strSavePath, recipeName);
                //else
                //    bret &= false;
                return bret;
        }
        public bool Load(string strLoadPath, string recipeName)
        {
            bool bret = true;
            string strFileName = strLoadPath + "\\" + recipeName + "\\" + m_ToolName + ".xml";
            OT temp = XMLSerializer<OT>.Load(strFileName);

            if (instance != null)
            {
                if(temp == null)
                {
                    temp = new OT();                    
                }
                instance = temp;
            }
            else 
            {
                if(temp == null)
                    temp = new OT();
                instance = temp;
            }
            instance.m_CurRecipePath = strLoadPath;
            instance.m_RecipeName = recipeName;

          
            //alignerManage = new Device.Aligner.CAlignerManage ();
            //bret &= alignerManage.Load (strLoadPath, recipeName);
            //ocrManage = new OCRManage ();
            //bret &= ocrManage.Load (strLoadPath, recipeName);

            //if(instance == null)
            //{
            //    instance = new OT ();
            //}
            return bret;
        }
    }
}
