/**********************************************

      类 名 称:RecipeBasicParam
      命名空间:D_COW.DataInfo
      创建时间:2021/5/28 13:59:31
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using CameraFactory;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.Design;

namespace RecipeLibrary
{
    public class RecipeBasicParam
    {

        [DisplayName("Z轴对焦高度")]
        public double FocusPos { set; get; } = 0;

        [DisplayName("量测Z轴对焦高度")]
        public double MeasureFocusPos { set; get; } = 0;
        /// <summary>
        /// 量测点位设置
        /// </summary>
        public List<string> AlignLoca  = new List<string>();
        [Category("流程设置")]
        [DisplayName("量测料片点位")]
        public string AlignLocaDisp
        {
            get
            {
                string s = "";
                foreach (string item in AlignLoca)
                {
                    s += item;
                }
                return s;
            }
        }

        [Category("流程设置"), DisplayName("复检平台类型索引")]
        public int SubStationIndex { get; set; } = -1;


        [Category("流程设置-回拍设置"), DisplayName("回拍平台类型索引")]
        public int ReviewStationIndex { get; set; } = -1;
        [Category("流程设置-回拍设置"), DisplayName("启用回拍")]
        public bool EnableReview { get; set; } = false;

        [Category("功能设置"), DisplayName("机械手配方")]
        public string RobotRecipeName { get; set; } = "1";


        public int mWaferSize = 4;
        [Category("功能设置"), DisplayName("料片尺寸")]
        public int WaferSize
        {
            get { return mWaferSize; }
            set
            {
                if (!(mWaferSize==4||mWaferSize==6))
                {
                    System.Windows.Forms.MessageBox.Show("未允许的晶圆尺寸:" + value);
                    mWaferSize = 4;
                }
                else
                {
                    mWaferSize = value;
                }
            }
        } 
        [Category("功能设置"), DisplayName("开启OCR")]
        public bool isOCRMode { get; set; } = true;

        [Category("功能设置")]
        [DisplayName("衬底角度检测")]
        public bool AngleCheck { get; set; } = false;

        [Category("功能设置")]
        [DisplayName("是否进行转正")]
        public bool IsUseRotateWafer { get; set; } = true;
      
        [Category("功能设置")]
        [DisplayName("转正类型,0为定位转正,其余值为固定转正距离")]
        public double RotateTypeValue { get; set; } = 0;
        [Category("功能设置")]
        [DisplayName("载台晶圆预扫")]
        public bool EnableWaferPrescan { get; set; } = false;

        [Category("配方参数模板设置")]
        [DisplayName("使用参数模板名称")]
        [Editor(typeof(RecipeModelNameEditor), typeof(UITypeEditor))]
        public string RecipeModelName { get; set; } = "Default";
        
        public BindingList<string> RecipeModelNames = new BindingList<string>();

        [Category("配方参数模板设置")]
        [DisplayName("来源档名称固定启用")]
        public bool UseScoureFile { get; set; } = false;

        [Category("配方参数模板设置")]
        [DisplayName("来源档名称")]
        public string ScoureFileName { get; set; } = "Default";

        [Category("基础参数")]
        [DisplayName("理论颗粒数")]
        public int BaseCryNum { get; set; } = 100;


        [Category("基础参数")]
        [DisplayName("相机补偿设置")]
        public List<CameraAppendParamSet> cameraAppendParamSets { get; set; } = new List<CameraAppendParamSet>();

        
        
        /// <summary>
        /// 报表良率卡控跟随配方设置
        /// </summary>
        public bool ReportYeildControlFollowRecipe = false;

    
    }

   


    public class RecipeModelNameEditor: UITypeEditor
    {
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
        {
            return UITypeEditorEditStyle.DropDown; // 下拉样式
        }

        public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
        {
            var editorService = provider?.GetService(typeof(IWindowsFormsEditorService)) as IWindowsFormsEditorService;
            if (editorService == null) return value;
            var settings = context.Instance as RecipeBasicParam;
            var listBox = new System.Windows.Forms.ListBox
            {
                SelectionMode = System.Windows.Forms.SelectionMode.One
            };
            listBox.Height = 200;
            // 添加选项（可从数据库/配置文件动态加载）
            listBox.Items.AddRange(settings.RecipeModelNames.ToArray());

            // 处理选择事件
            listBox.SelectedValueChanged += (sender, e) =>
            {
                if (listBox.SelectedItem != null)
                {
                    editorService.CloseDropDown();
                }
            };

            editorService.DropDownControl(listBox); // 显示下拉

            return listBox.SelectedItem?.ToString() ?? value;
        }
    }
}
