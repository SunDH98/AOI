using MainFlow;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using RecipeLibrary;

namespace D_AOISystem.Common
{
    /// <summary>
    /// 自动运行时切换配方工具,
    /// </summary>
    public class AutoRunningReciepChangeTool
    {
        private static AutoRunningReciepChangeTool instance = null;

        public static AutoRunningReciepChangeTool Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new AutoRunningReciepChangeTool ();
                }
                return instance;
            }
        }
        private AutoRunningReciepChangeTool()
        {
            
        }

        enum ToolType
        {
            Tool_Measure,
            Tool_OCR,
            Tool_Aligner,
        }

        //public string m_strBaseReciep { get; set; } = "";
        [XmlIgnore]
        public string m_strCurReiep { get; set; } = "";
        //[XmlIgnore]
        //public string m_strLastReip { get; set; } = "";

        [XmlIgnore]
        public string curRecipePath = "";
        [XmlIgnore]
        public string RecipeName = "";

        //配方参数对象
        List<RecipeDataStruct> m_LRecipeObj = new List<RecipeDataStruct> ();


        private string m_OCRLastRecipeName = "";
        private string m_AlignerLastRecipeName = "";
        private string m_ImageProcessRecipeName = "";
        //OCR对象
        //public OCRManage m_OCR { get; set; } = null;
        //量测对象

        //寻边器对象
        //[System.ComponentModel.Browsable (false)]//不在属性表里显示
        //public Device.Aligner.CAlignerManage alignerManage { set; get; } = null;

        private RecipeDataStruct GetObjRecipe(string recipeName)
        {
            RecipeDataStruct data = null;
            try 
            {
                if(m_LRecipeObj.Count > 0)
                {
                    data = m_LRecipeObj.Find (s => s.strRecipeName == recipeName);
                    if (data == null)
                    {
                        string strFullName = HW.Instance.RecipeParam.RecipeParamPath + "\\" + recipeName + "\\Solutions\\config.xml";
                        string strFullOTName = HW.Instance.RecipeParam.RecipeParamPath + "\\" + recipeName + "\\Solutions\\" + OT.m_ToolName + ".xml";
                        if (File.Exists (strFullName))
                        {
                            data = new RecipeDataStruct ();
                            data.recipe = XMLSerializer<RecipeData>.Load (strFullName);
                            data.ot = XMLSerializer<OT>.Load(strFullOTName);
                            //data.ot.Load (HW.Instance.RecipeParam.SolutionBasePath, recipeName);

                            //HW.Instance.lightConfig_2.lightGroupParams = data.recipe.lightConfig_2.lightGroupParams;
                       
                            data.ot.ocrManage.SetOCRObjParam(data.strRecipeName, 
                                 HW.Instance.lightConfig_2, data.recipe.lightConfig_2.lightGroupParams,
                                 HW.Instance.CameraM.CameraList[2], HW.Instance.CameraM.CameraList[3]);
                       
                            data.ot.alignerManage.SetSerialInstance(HW.Instance.m_AlignerSerial);

                            data.strRecipeName = recipeName;
                            
                            //HW.Instance.lightConfig_2.lightConfigsFont = data.lightConfig_2.lightConfigsFont;
                            //HW.Instance.lightConfig_2.lightConfigsMeasure = data.lightConfig_2.lightConfigsMeasure;
                            //HW.Instance.lightConfig_2.lightConfigsOCRUp = data.lightConfig_2.lightConfigsOCRUp;
                            //HW.Instance.lightConfig_2.lightConfigsOCRDown = data.lightConfig_2.lightConfigsOCRDown;
                            //修改光控参数,在外部进行光控参数修改
                            // HW.Instance.lightConfig.ApplyParas (2);
                            m_LRecipeObj.Add (data);

                        }
                        else
                        {
                            Log.Error("配方不存在::" + recipeName);
                            return null;
                        }
                    }
                }
                else
                {
                    string strFullName = HW.Instance.RecipeParam.RecipeParamPath + "\\" + recipeName + "\\Solutions\\config.xml";
                    string strFullOTName = HW.Instance.RecipeParam.RecipeParamPath + "\\" + recipeName + "\\Solutions\\" + OT.m_ToolName + ".xml";
                    data = new RecipeDataStruct ();
                    data.recipe = XMLSerializer<RecipeData>.Load (strFullName);
                    data.ot = XMLSerializer<OT>.Load(strFullOTName);
                    //data.ot.Load (HW.Instance.RecipeParam.SolutionBasePath, recipeName);
                    //HW.Instance.lightConfig_2.lightGroupParams = data.recipe.lightConfig_2.lightGroupParams;
                
                    data.ot.ocrManage.SetOCRObjParam(data.strRecipeName,
                         HW.Instance.lightConfig_2, data.recipe.lightConfig_2.lightGroupParams,
                         HW.Instance.CameraM.CameraList[2], HW.Instance.CameraM.CameraList[3]);
                   
                    data.ot.alignerManage.SetSerialInstance(HW.Instance.m_AlignerSerial);

                    data.strRecipeName = recipeName;
                    //HW.Instance.lightConfig_2.lightConfigsFont = data.lightConfig_2.lightConfigsFont;
                    //HW.Instance.lightConfig_2.lightConfigsMeasure = data.lightConfig_2.lightConfigsMeasure;
                    //HW.Instance.lightConfig_2.lightConfigsOCRUp = data.lightConfig_2.lightConfigsOCRUp;
                    //HW.Instance.lightConfig_2.lightConfigsOCRDown = data.lightConfig_2.lightConfigsOCRDown;
                    //修改光控参数,在外部进行光控参数修改
                    // HW.Instance.lightConfig.ApplyParas (2);
                    m_LRecipeObj.Add (data);
                }
                
                return data;
            }
            catch (Exception ex)
            {
                //加载配方异常
                Log.Error("加载配方异常::" + recipeName);
                Log.Exception(ex);
                return null;
            }
            
        }

        public RecipeData ImageProcessRun(string RecipeName)
        {
            RecipeData obj = null;
            
            RecipeDataStruct data = GetObjRecipe(RecipeName);
            if(data != null)
            {
                if (data.recipe != null)
                    obj = data.recipe;
                else
                    obj = RecipeData.Instance;
                data.LastRecipeName = data.strRecipeName;
                
            }
            else
            {
                obj = RecipeData.Instance;
               
            }
            m_ImageProcessRecipeName = RecipeName;            
            return obj;
        }
        //自动流程运行OCR
        public int OCRRun(out string strID,out HalconDotNet.HObject Image, WaferInfo curWafer, out OCRManage ocr)
        {
            strID = "";
            int nRet = 0;
            ocr = null;
            HalconDotNet.HOperatorSet.GenEmptyObj (out Image);
            if (/*m_OCR == null ||*/  curWafer == null)
            {
                Log.Error("Auto:OCR::OCR传入配方为NULL");
                return -1;
            }
            string strRecipe = curWafer.Recipe;
            RecipeDataStruct data = GetObjRecipe (curWafer.Recipe);
            if(data != null)
            {
                ocr = data.ot.ocrManage;
                if(data.strRecipeName !=  m_OCRLastRecipeName)
                {
                    //更新状态/
                    if (HW.Instance.CameraM.CameraList.Count > 3)
                    {
                        //更新对象状态
                        //HW.Instance.lightConfig_2.lightGroupParams = data.recipe.lightConfig_2.lightGroupParams;
                       
                        ocr.SetOCRObjParam (data.strRecipeName,
                             HW.Instance.lightConfig_2, data.recipe.lightConfig_2.lightGroupParams,
                             HW.Instance.CameraM.CameraList[2], HW.Instance.CameraM.CameraList[3]);                       
                    }
                    Log.Info("Auto:OCR::OCR切换配方,上次配方为::" + m_OCRLastRecipeName + "当前配方为::" + data.strRecipeName);
                }
                bool bret = false;
                Image.Dispose ();
                bret = ocr.Run(out strID, out Image, curWafer, false);
             
                nRet += bret == true ? 0 : 1;
                m_OCRLastRecipeName = data.strRecipeName;
                //data.LastRecipeName = data.strRecipeName;
            }
            else
            {
                //配方不存在                
                Log.Error ("Auto:OCR::OCR获取配方异常，配方名为::" + strRecipe); 
                return -2;
            }
            
            return nRet;
        }
        public int AlignerRun(WaferInfo info)
        {
            int nRet = 0;
            if(info == null)
            {
                Log.Error("Auto:Aligner::寻边器寻边传入配方为NULL");
                return -1;
            }
            RecipeDataStruct data = GetObjRecipe (info.Recipe);
            if(data != null)
            {
                Device.Aligner.CAlignerManage aligner = data.ot.alignerManage;
                if (data.strRecipeName != m_AlignerLastRecipeName)
                {
                    //更新状态
                    if (aligner != null)
                    {
                        aligner.SetSerialInstance (HW.Instance.m_AlignerSerial);
                        if (aligner.GetSerialInstance () != null)
                        {
                            if (aligner.GetSerialInstance ().GetSerialPortSatae () == false)
                            {
                                aligner.GetSerialInstance ().OpenSerial ();
                            }
                            aligner.Init ();
                        }
                    }
                    Log.Info("Auto:Aligner::寻边器寻边切换配方,上次配方为::" + m_AlignerLastRecipeName + "当前配方为::" + data.strRecipeName);
                }
                bool bret = aligner.Run ();
                nRet = bret == true ? 0 : 1;
                m_AlignerLastRecipeName = data.strRecipeName;
                //data.LastRecipeName = data.strRecipeName;
            }
            return nRet;
        }
        public int AlignerGetWaferState(WaferInfo info )
        {
            int nRet = 0;
            if(info == null)
            {
                Log.Error("Auto:Aligner::寻边器获取料片状态传入配方为NULL");
                return -1;
            }
            RecipeDataStruct data = GetObjRecipe (info.Recipe);
            
            if (data != null)
            {
                Device.Aligner.CAlignerManage aligner = data.ot.alignerManage;
                if (data.strRecipeName != m_AlignerLastRecipeName)
                {                  
                    //更新状态
                    if (aligner != null)
                    {
                        aligner.SetSerialInstance (HW.Instance.m_AlignerSerial);
                        if (aligner.GetSerialInstance () != null)
                        {
                            if (aligner.GetSerialInstance ().GetSerialPortSatae () == false)
                            {
                                aligner.GetSerialInstance ().OpenSerial ();
                            }
                            aligner.Init ();
                        }
                    }
                    Log.Info("Auto:Aligner::寻边器获取料片状态切换配方,上次配方为::"+m_AlignerLastRecipeName + "当前配方为::" + data.strRecipeName);
                }
                bool bret = aligner.GetWaferState();
                //bret &= data.alignerManage.RestError ();
                //复位
                //bret &= data.alignerManage.Rest ();
                nRet = bret == true ? 0 : 1;
                m_AlignerLastRecipeName = data.strRecipeName;
                //data.LastRecipeName = data.strRecipeName;
            }
            return nRet;
        }

        //更新缓存配方参数
        public int RecipeUpdate( string RecipeName)
        {
            int nret = 0;
            try
            {
                RecipeDataStruct data = GetObjRecipe (RecipeName);
                if(data != null)
                {
                    RecipeDataStruct temp = new RecipeDataStruct();
                    temp.recipe = XMLSerializer<RecipeData>.Load (HW.Instance.RecipeParam.RecipeParamPath + "\\" + RecipeName + "\\Solutions\\config.xml");
                    string strFullOTName = HW.Instance.RecipeParam.RecipeParamPath + "\\" + RecipeName + "\\Solutions\\" + OT.m_ToolName + ".xml";
                    temp.ot = XMLSerializer<OT>.Load(strFullOTName);
                    //temp.ot.Load(HW.Instance.RecipeParam.SolutionBasePath, RecipeName);

                    //HW.Instance.lightConfig_2.lightGroupParams = temp.recipe.lightConfig_2.lightGroupParams;//修改为直接把光控参数对象传入对象中

                    temp.ot.ocrManage.SetOCRObjParam(temp.strRecipeName,
                         HW.Instance.lightConfig_2, temp.recipe.lightConfig_2.lightGroupParams,
                         HW.Instance.CameraM.CameraList[2], HW.Instance.CameraM.CameraList[3]);
         
                    temp.ot.alignerManage.SetSerialInstance(HW.Instance.m_AlignerSerial);

                    temp.LastRecipeName = "";
                    temp.strRecipeName = RecipeName;
                    //更新配方后需要重置状态
                    m_OCRLastRecipeName = "";
                    m_AlignerLastRecipeName = "";
                    m_ImageProcessRecipeName = "";
                    m_LRecipeObj.Remove(data);
                    m_LRecipeObj.Add(temp);
                    Log.Info("Auto:更新配方状态为::" + RecipeName);
                }
            }
            catch (Exception ex)
            {
                Log.Error("Auto:更新配方状态异常::" + ex.Message + "||" + RecipeName);
                return -1;
            }
            return nret;
        }
        
        public class RecipeDataStruct
        {
            public RecipeDataStruct() { }
            public OT ot = null;
            public RecipeData recipe = null;
            public string strRecipeName = "";
            public string LastRecipeName = "";
        }
    }
}
