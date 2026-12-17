using DataStructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;


namespace RecipeLibrary
{
    public class RecipeParamModelHelper
    {
        private static RecipeParamModelHelper instance = null;

        public static RecipeParamModelHelper Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new RecipeParamModelHelper();
                }

                return instance;
            }
        }
        private RecipeParamModelHelper() { }

        /// <summary>
        /// 参数文件文件夹
        /// </summary>
        private static string ParamFileDir = AppDomain.CurrentDomain.BaseDirectory + "\\Param\\RecipeParamModel\\Config.xml";


        /// <summary>
        /// 参数模板列表
        /// </summary>
        public BindingList<string> RecipeParamModels { get; set; } = new BindingList<string>();



        public static bool Load()
        {

            try
            {
                if (File.Exists(ParamFileDir))
                {
                    RecipeParamModelHelper temp = XMLSerializer<RecipeParamModelHelper>.Load(ParamFileDir);

                    if (instance != null)
                    {
                        if (temp == null)
                        {
                            temp = new RecipeParamModelHelper();
                            instance = temp;
                            return false;
                        }
                        instance = temp;
                    }
                    else
                    {
                        if (temp == null)
                        {
                            temp = new RecipeParamModelHelper();
                            instance = temp;
                            return false;
                        }
                        instance = temp;
                    }
                }
                else
                {
                    System.Windows.Forms.MessageBox.Show("模板参数文件不存在:" + ParamFileDir);
                    instance = new RecipeParamModelHelper();
                }
                return true;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("模板参数加载异常:" + ex.Message);
                return false;
            }
        
         

        }

        public static bool GetRecipeModelNames(out BindingList<string> recipeList, out string mes)
        {
            mes = "";
            recipeList = new BindingList<string>();
            try
            {
                if (File.Exists(ParamFileDir))
                {
                    RecipeParamModelHelper temp = XMLSerializer<RecipeParamModelHelper>.Load(ParamFileDir);
                    if (temp==null)
                    {
                        mes += "配方模板管理对象加载失败:" + ParamFileDir;
                        return false;
                    }

                    recipeList = temp.RecipeParamModels;
                }
                else
                {
                    mes += "配方模板管理对象参数文件不存在:" + ParamFileDir;
                    return false;
                    
                }
                return true;
            }
            catch (Exception ex)
            {
                mes += "模板参数加载异常:" + ex.Message;
                return false;
            }
        }

        public static bool Save()
        {
            try
            {
                return XMLSerializer<RecipeParamModelHelper>.Save(Instance, ParamFileDir);
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("保存配方参数异常:" + ex.ToString());
                return false;
            }

        }
    }
    public class RecipeParamModel
    {
        public RecipeParamModel() { }

        public RecipeParamModel(string name)
        {
            Name = name;
        }
        /// <summary>
        /// 模板名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 参数文件文件夹
        /// </summary>
        public static string ParamFileDir { get; } = AppDomain.CurrentDomain.BaseDirectory + "\\Param\\RecipeParamModel\\";


        /// <summary>
        /// 文件输出对象
        /// </summary>
        [XmlIgnore]
        public OutReportManager.OutResultFileHelper OutReportHelper = new OutReportManager.OutResultFileHelper();

        [XmlIgnore]
        [DisplayName("Map图生成命名")]
        public PublicFuctionMeth.GenMapNameAdd mapNameAdd { set; get; } = new PublicFuctionMeth.GenMapNameAdd();

        [XmlIgnore]
        [DisplayName("数据文件上传参数")]
        public PublicFuctionMeth.UpLoadDataFileParam upLoadDataFileParam { set; get; } = new PublicFuctionMeth.UpLoadDataFileParam();


        /// <summary>
        /// 加载参数
        /// </summary>
        /// <returns></returns>
        public bool Load()
        {
            try
            {
                if (!Directory.Exists(ParamFileDir + "\\" + Name))
                {
                    System.Windows.Forms.MessageBox.Show("配置参数模板文件夹不存在:" + ParamFileDir + "\\" + Name);   
                }
                OutReportHelper = new OutReportManager.OutResultFileHelper(ParamFileDir + "\\" + Name);
                mapNameAdd = PublicFuctionMeth.GenMapNameAdd.Load(ParamFileDir + "\\" + Name);
                upLoadDataFileParam = PublicFuctionMeth.UpLoadDataFileParam.Load(ParamFileDir + "\\" + Name);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool Save()
        {
            try
            {
                OutReportHelper.SaveParam();//保存报表输出参数
                mapNameAdd.SaveParam(mapNameAdd, ParamFileDir + "\\" + Name);
                upLoadDataFileParam.SaveParam(upLoadDataFileParam, ParamFileDir + "\\" + Name);
                System.Windows.Forms.MessageBox.Show("已保存参数模板:" + Name);
                return true;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("保存参数模板异常:" + ex.Message);
                return false;
            }

        }
    }
}
