/**********************************************

      类 名 称:RecipeData
      命名空间:D_COW
      创建时间:2021/4/30 15:22:08
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using OPTC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Xml.Serialization;
using System.IO;
using PublicFuctionMeth;
using DataStructure;
using static PublicFuctionMeth.UpLoadDataFileParam;

namespace RecipeLibrary
{
    [XmlRoot("RecipeData")]
    public class RecipeData
    {
        private static RecipeData instance = null;


        public static RecipeData Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new RecipeData();
                }

                return instance;
            }
        }
        /// <summary>
        /// 检测方法数量类型
        /// </summary>
        public BindingList<string> BList_MeasureInspectMethType = new BindingList<string>();
        //由于需要自动切换配方，需要用到局部类对象，所以不能为私有类型
        private RecipeData() { }

        /// <summary>
        /// 配方名
        /// </summary>
        [XmlIgnore]
        public string RecipeName = "";
        /// <summary>
        /// 记录当前配方的路径
        /// </summary>
        [XmlIgnore]
        public static string curRecipePath = "";
        /// <summary>
        /// 当配方参数单例切换更新之后进行
        /// </summary>
        [XmlIgnore]
        public Action ERecipeChangeFinish;
        /// <summary>
        /// 记录当前配方的文件夹
        /// </summary>
        [XmlIgnore]
        public string curRecipeDir = "";
        /// <summary>
        /// 记录当前配方的路径
        /// </summary>
        [XmlIgnore]
        public string RecipePath = "";

        /// <summary>
        /// 主检光控
        /// </summary>
        public OPTController lightConfig = new OPTController();
        /// <summary>
        /// 主检光控
        /// </summary>
        public OPTController lightConfig_2 = new OPTController();


        [DisplayName("基础参数")]
        public RecipeBasicParam recipeBasic { set; get; } = new RecipeBasicParam();

        [DisplayName("晶圆参数")]
        /// <summary>
        /// 晶圆参数
        /// </summary>
        public WaferParam waferParam { set; get; }  = new WaferParam();

        [DisplayName("自动对焦参数")]
        public AutoFocusParam autoFocusParam { set; get; } = new AutoFocusParam();

        [DisplayName("转正参数")]
        public AutoRotateCorrectParam RotateParam { set; get; } = new AutoRotateCorrectParam();
        [DisplayName("主动功能参数")]
        public ActiveFuctionParam mActiveFuctionParam { set; get; } = new ActiveFuctionParam();
        /// <summary>
        /// 寻边器参数
        /// </summary>
        public Aligner.AlignerParam Aligner = new Aligner.AlignerParam();
        public OutReportManager.ProbeFile.RecipeCombineFileParam RecipeCombineFileParam { set; get; } = new OutReportManager.ProbeFile.RecipeCombineFileParam();
        /// <summary>
        /// 晶粒外扩参数
        /// </summary>
        [XmlIgnore]
        public DataStructure.CChipExpand cChipExpand { set; get; } = new CChipExpand();
        public OcrNS.OCRManageParam OcrManagerParam { get; set; } = new OcrNS.OCRManageParam();

        [XmlIgnore]
        public OutReportManager.CombineCheckParamCol CombineCheckParams { get; set; } = new OutReportManager.CombineCheckParamCol();


        /// <summary>
        /// 报表良率卡控设置
        /// </summary>
        public List<OutReportManager.ReportYeildControlMes> reportYeildControlMes = new List<OutReportManager.ReportYeildControlMes>();

        public UploadPathCol uploadPathCol = new UploadPathCol();



        public void SaveSelf()
        {
            XMLSerializer<RecipeData>.Save(this, curRecipePath);
            return;
        }
        public static bool Save(string currentProject)
        {
            try
            {
                if (curRecipePath == "")
                {
                    System.Windows.Forms.MessageBox.Show("保存路径为空");
                    return false;
                }
                else
                {
                    if (!curRecipePath.Contains(currentProject))
                    {
                        System.Windows.Forms.MessageBox.Show("保存路径存在异常:" + curRecipePath + "与当前配方名称不一致,保存失败");
                        return false;
                    }

                }
                instance.cChipExpand.SaveParam();
                instance.CombineCheckParams.SaveParam(instance.CombineCheckParams, instance.curRecipeDir);
                return XMLSerializer<RecipeData>.Save(Instance, curRecipePath);
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("保存配方参数异常:" + ex.ToString());
                return false;
            }
      
        }

        //public static bool Save(string filePath)
        //{
        //    curRecipePath = filePath;
        //    return XMLSerializer<RecipeData>.Save(Instance, filePath);
        //}

        public static bool Load(string filePath,string name,bool isMaster=false)
        {
            curRecipePath = filePath + "\\" + name + "\\Solutions\\Config.xml";
            if (File.Exists(curRecipePath))
            {
                RecipeData temp = XMLSerializer<RecipeData>.Load(curRecipePath);
                if (instance != null)
                {
                    Action action = instance.ERecipeChangeFinish;

                    if (temp == null)
                    {
                        temp = new RecipeData();
                        instance = temp;
                        return false;
                    }

                    instance = temp;
                    instance.ERecipeChangeFinish = action;
                }
                else
                {
                    if (temp == null)
                    {
                        temp = new RecipeData();
                        instance = temp;
                        return false;
                    }
                    instance = temp;
                }

                instance.RecipeName = name;
                instance.curRecipeDir = filePath + "\\" + name + "\\Solutions\\";
                instance.RecipePath = filePath + "\\" + name + "\\Solutions\\Config.xml";

                instance.cChipExpand.LoadParam(instance.curRecipeDir);
                instance.CombineCheckParams = OutReportManager.CombineCheckParamCol.Load(instance.curRecipeDir);
                if (instance.ERecipeChangeFinish != null)
                {
                    instance.ERecipeChangeFinish();
                }

                return true;

            }
            else
            {
                return false;
            }

        }

        public static RecipeData LoadItemRecipeData(string filePath, string name)
        {
            try
            {
                if (File.Exists(filePath + "\\" + name + "\\Solutions\\config.xml"))
                {
                    RecipeData temp = XMLSerializer<RecipeData>.Load(filePath + "\\" + name + "\\Solutions\\config.xml");
                    temp.RecipePath = filePath + "\\" + name + "\\Solutions\\config.xml";
                    temp.RecipeName = name;
                    temp.curRecipeDir = filePath + "\\" + name + "\\Solutions\\";
                    return temp;
                }
                else
                {
                    return null;
                }
            }
            catch
            {
                return null;
            }
          
        }
        public static bool SaveItemRecipeData(RecipeData recipeData,out string mes)
        {
            mes = "";
            try
            {
                if (recipeData.RecipePath!=string.Empty)
                {
                    recipeData.SaveSelf();
                    XMLSerializer<RecipeData>.Save(recipeData, recipeData.RecipePath);
                }
                else
                {
                    mes += "保存配方路径为空";
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                mes += "保存配方异常" + ex.Message;
                return false;
            }

        }
    }


    public class UploadPathCol
    {  
        /// <summary>
        /// 上传文件跟随配方设置
        /// </summary>
        public bool UploadDataFileFollowRecipe = false;

        /// <summary>
        /// 上传NG图片跟随配方设置
        /// </summary>
        public bool UploadNGImageFollowRecipe = false;


        [Category("NG图设置"), DisplayName("开启NG图上传")]
        public bool isUploadImage { get; set; } = false;
        /// <summary>
        /// 上传NG图路径
        /// </summary>
        [Category("NG图设置"), DisplayName("NG图上传路径")]
        public string UploadNGCryImgPath { get; set; } = "D:\\CryNGImg";
        /// <summary>
        /// 文件上传配置
        /// </summary>
        [Category("文件上传设置"), DisplayName("文件设置")]
        [TypeConverter(typeof(ExpandableObjectConverter))]
        public List<NeedFile> NeedFiles { get; set; } = new List<NeedFile>();
    }
}
