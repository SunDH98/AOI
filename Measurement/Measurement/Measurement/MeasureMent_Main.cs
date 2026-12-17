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
using System.IO;

namespace Measurement
{
    
    public partial class MeasureMent_Main : Form
    {

        HalconWindowHelper halconWindowHelper = new HalconWindowHelper();

        //全局检测台对象
        VisionInspectPlat globalInspectPlat;
        //当前检测项
        CowInspectItem globalInspectItem;
        //当前区域
        MeasureRegion globalInspectRegion;
        //当前方法
        CowInspectMethInterface globalInspectMeth;  
        /// 三道光检测结果 
        List<InspectResult> inspectResults;
        /// 当前项的检测结果
        InspectResult globalInspectResult;

        //当前显示图像
        HObject ho_Image = null;
        //存放所有图像
        /// <summary>
        /// 要展示的图像集合
        /// </summary>
        public List<HObject> DispImages = new List<HObject> ();

        string m_sProductName;
        string m_sProductBasePath;
        string m_sPosition;
        InspectPlatType m_inspectPlatType = InspectPlatType.量测;
        //当前显示图像ID
        int m_iCaptureIndex = 0;
        //存放图像的文件夹路径
        //string PicturePath = null;
        

        //图像加载文件路径
        List<string> PicturePath = new List<string> ();
        //对加载进来的图片进行分组
        List<List<string>> ImageGroups = new List<List<string>> ();
        /// <summary>
        /// 拖入到窗体的图像名称都保存在这里，与上面对应一致
        /// </summary>
        private List<string> PictureName = new List<string> ();

        //当前图像索引
        int m_PictureIndex = 0;
        //当前图片路径
        string m_CurPicturePath = "";

        /// <summary>
        /// 默认启动
        /// </summary>
        public MeasureMent_Main()
        {
            InitializeComponent();

            m_sProductName = "test2";
            m_sProductBasePath = "C:\\Products";
            LoadProduct();
            Init();

        }
        /// <summary>
        /// 传入档案路径和检测台情况启动
        /// </summary>
        /// <param name="ProductName"></param>
        /// <param name="ProductBasePath"></param>
        /// <param name="inspectPlatType"></param>
        public MeasureMent_Main(string ProductName, string ProductBasePath, InspectPlatType inspectPlatType, string position)
        {
            InitializeComponent();


            m_sProductName = ProductName;
            m_sProductBasePath = ProductBasePath;
            m_inspectPlatType = inspectPlatType;
            m_sPosition = position;
        }
        /// <summary>
        /// 传入档案名和路径启动
        /// </summary>
        /// <param name="ProductName"></param>
        /// <param name="ProductBasePath"></param>
        public MeasureMent_Main(string ProductName, string ProductBasePath)
        {
            InitializeComponent();


            m_sProductName = ProductName;
            m_sProductBasePath = ProductBasePath;
            
        }
        /// <summary>
        /// 传入检测台对象启动
        /// </summary>
        /// <param name="VisionInspectPlat"></param>
        public MeasureMent_Main(ref VisionInspectPlat VisionInspectPlat)
        {
            InitializeComponent();

            globalInspectPlat = VisionInspectPlat;
            m_sProductBasePath = globalInspectPlat.InspectPlatPath;
            m_sProductName = globalInspectPlat.InspectPlatName;
            int nindex = globalInspectPlat.InspectPlatPath.LastIndexOf (m_sProductName);
            if (nindex > -1)
                m_sProductBasePath = globalInspectPlat.InspectPlatPath.Substring (0, 24);
            else
                m_sProductBasePath = globalInspectPlat.InspectPlatPath;
            m_inspectPlatType = globalInspectPlat.inspectPlatParam.InspectPlatType;
            m_sPosition = globalInspectPlat.InspectPlatPosition;
            Init();

        }
        private void MeasureMent_Main_Load(object sender, EventArgs e)
        {
            
        }
        private void LoadProduct()
        {

            if (globalInspectPlat == null)
                globalInspectPlat = new VisionInspectPlat (m_sProductBasePath, m_sProductName, m_inspectPlatType, m_sPosition);
            else
                globalInspectPlat.LoadParam(m_sProductBasePath, m_sProductName, m_inspectPlatType, m_sPosition) ;
            string mes;
            if (!globalInspectPlat.IsInitFinish(out mes))
            {
                MessageBox.Show(mes);
            }
        }
        private bool Init()
        {
            try
            {
                LoadProduct ();//加载平台参数

                //给右键菜单的检测项添加子项
                ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem ();
                toolStripMenuItem.Name = "检测项ToolStripMenuItem";
                toolStripMenuItem.Text = "检测项";
                //toolStripMenuItem.Click += new System.EventHandler (this.检测项ToolStripMenuItem_Click);
                hWindow_Final_Measurement.hv_MenuStrip.Items.Add (toolStripMenuItem);

                UpdataUI ();//更新UI
                return true;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return false;
            }
        }
        private void UpdataUI()
        {
            cbx_curInspectItem.Items.Clear ();
            foreach (var item in globalInspectPlat.InspectItems)
            {
                cbx_curInspectItem.Items.Add (item.InspectItemName);
            }
            if (cbx_curInspectItem.Items.Count > 0)
            {
                cbx_curInspectItem.SelectedIndex = 0;
            }
            
            //图像窗体右键添加项
            ToolStripDropDownItem ts = (ToolStripDropDownItem)hWindow_Final_Measurement.hv_MenuStrip.Items["检测项ToolStripMenuItem"];//
            ts.DropDownItems.Clear ();
            foreach (CowInspectItem item in globalInspectPlat.InspectItems)
            {
                ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem ();
                toolStripMenuItem.Text = item.InspectItemName;
                //toolStripMenuItem.BackColor = item.regionParam.RegionColor;
                foreach (var item1 in item.regions)
                {
                    ToolStripMenuItem tsi_Region = new ToolStripMenuItem ();
                    tsi_Region.Text = item1.RegionName;
                    tsi_Region.BackColor = item1.regionParam.RegionColor;
                    tsi_Region.Click += new System.EventHandler (this.InspectRegionToolStripMenuItem_Click);
                    toolStripMenuItem.DropDownItems.Add (tsi_Region);
                }
                toolStripMenuItem.Click += new System.EventHandler (this.InspectItemToolStripMenuItem_Click);
                ts.DropDownItems.Add (toolStripMenuItem);               
            }

            return;
        }
        private void button_readImg_Click(object sender, EventArgs e)
        {
            //return;
            HOperatorSet.GenEmptyObj(out ho_Image);
            OpenFileDialog dlg = new OpenFileDialog ();
            if(DialogResult.OK == dlg.ShowDialog())
            {
                string imgPath = dlg.FileName;
                //获取文件名,找到相似的文件和当前的组成组
                FileInfo fi = new FileInfo (imgPath);
                string fileName = fi.Name;
                string PicDicPath = Path.GetDirectoryName (imgPath);
                string[] FilePathStrs = Directory.GetFiles (PicDicPath);

                if (FilePathStrs.Length > 0)
                {
                    if (PicturePath != null)
                    {
                        PicturePath.Clear ();
                        ImageGroups.Clear ();
                        PictureName.Clear ();
                        PicturePath.Clear ();
                        comboBox_AllImage.Items.Clear ();
                        comboBox_GroupList.Items.Clear ();
                        comboBox_AllImage.Text = "";
                    }
                    if (FilePathStrs.Length > 0)
                    {
                        SelectPic (imgPath);
                    }
                    List<string> imageGroup = new List<string> ();
                    int itemNum = globalInspectPlat.inspectPlatParam.InspectItemNum;
                    foreach (var item in PictureName)
                    {
                        imageGroup.Add (item);
                        if (imageGroup.Count == itemNum)
                        {
                            ImageGroups.Add (imageGroup);
                            imageGroup = new List<string> ();
                        }
                    }
                    for (int i = 0; i < ImageGroups.Count; i++)
                    {
                        comboBox_GroupList.Items.Add ("组" + i.ToString ());
                    }
                    comboBox_AllImage.SelectedIndex = m_PictureIndex;

                }
            }
        }
           
        //创建模板窗体
        private void button_ModelOpt_Click(object sender, EventArgs e)
        {
            CreatModel Cl = new CreatModel(globalInspectPlat, DispImages);
            Cl.ShowDialog();
            UpdataUI ();
        }
        //结果表格显示
        private void DefectMesShow(List<InspectResult> listResult)
        {
            #region 单颗晶粒量测信息显示
            dtgv_LineToLineDisInspectedInfo.Rows.Clear();
            dtgv_RectangleMeasureInspectedInfo.Rows.Clear();
            dtgv_CircularMeasureInspectedInfo.Rows.Clear();
            dtgv_CirLineDistInspectedInfo.Rows.Clear ();
            dtgv_CirToCirDistInspectedInfo.Rows.Clear();
            dtgv_LineDisInspectedInfo.Rows.Clear();
            int RowIndex;
            ///正常只有一颗晶粒
            foreach (var itemResult in listResult)
            {
                if (itemResult.CryInspectMes.Count > 0)
                {
                    foreach (var cryMes in itemResult.CryInspectMes)
                    {
                        foreach (var cryInfo in cryMes.cryInspectedInfos)
                        {
                            if (cryInfo is LineToLineDisInspectedInfo)
                            {
                                LineToLineDisInspectedInfo lineToLineDisInspectedInfo = cryInfo as LineToLineDisInspectedInfo;

                                dtgv_LineToLineDisInspectedInfo.Rows.Add (new object[] { lineToLineDisInspectedInfo.RegionName, lineToLineDisInspectedInfo.MethsName.ToString (), lineToLineDisInspectedInfo.InspectMethType.ToString () });
                                RowIndex = dtgv_LineToLineDisInspectedInfo.Rows.GetLastRow (DataGridViewElementStates.None);
                                dtgv_LineToLineDisInspectedInfo.Rows[RowIndex].Cells["colRegion"].Style.BackColor = lineToLineDisInspectedInfo.RegionColor;                               
                                dtgv_LineToLineDisInspectedInfo.Rows[RowIndex].Cells["colMidDis"].Value = lineToLineDisInspectedInfo.dMidDisc.ToString("f5");
                                dtgv_LineToLineDisInspectedInfo.Rows[RowIndex].Cells["colMinDis"].Value = lineToLineDisInspectedInfo.dMinDisc.ToString ("f5");
                                dtgv_LineToLineDisInspectedInfo.Rows[RowIndex].Cells["colMaxDis"].Value = lineToLineDisInspectedInfo.dMaxDisc.ToString ("f5");                                
                                dtgv_LineToLineDisInspectedInfo.Rows[RowIndex].Cells["colMidDistResult"].Value = lineToLineDisInspectedInfo.dMaxDisc.ToString("f5");
                                dtgv_LineToLineDisInspectedInfo.Rows[RowIndex].Cells["colMinDistResult"].Value = lineToLineDisInspectedInfo.strMinAnalyResult.ToString ();                                
                                dtgv_LineToLineDisInspectedInfo.Rows[RowIndex].Cells["colMaxDistResult"].Value = lineToLineDisInspectedInfo.strMaxAnalyResult.ToString ();
                                Color color = new Color ();                                
                                switch (lineToLineDisInspectedInfo.strMinAnalyResult)
                                {                                    
                                    case JudgeResultType.NG:
                                        color = Color.Red;
                                        break;
                                    case JudgeResultType.OK:
                                        color = Color.Green;
                                        break;
                                    case JudgeResultType.None:
                                        color = Color.Yellow;
                                        break;
                                    default:
                                        color = Color.White;
                                        break;
                                }
                                dtgv_LineToLineDisInspectedInfo.Rows[RowIndex].Cells["colMinDistResult"].Style.BackColor = color;
                                dtgv_LineToLineDisInspectedInfo.Rows[RowIndex].Cells["colMinDis"].Style.BackColor = color;                               
                                color = new Color ();
                                switch (lineToLineDisInspectedInfo.strMaxAnalyResult)
                                {
                                    case JudgeResultType.NG:
                                        color = Color.Red;
                                        break;
                                    case JudgeResultType.OK:
                                        color = Color.Green;
                                        break;
                                    case JudgeResultType.None:
                                        color = Color.Yellow;
                                        break;
                                    default:
                                        color = Color.White;
                                        break;
                                }
                                dtgv_LineToLineDisInspectedInfo.Rows[RowIndex].Cells["colMaxDistResult"].Style.BackColor = color;
                                dtgv_LineToLineDisInspectedInfo.Rows[RowIndex].Cells["colMaxDis"].Style.BackColor = color;
                                color = new Color();
                                switch (lineToLineDisInspectedInfo.strMidAnalyResult)
                                {
                                    case JudgeResultType.NG:
                                        color = Color.Red;
                                        break;
                                    case JudgeResultType.OK:
                                        color = Color.Green;
                                        break;
                                    case JudgeResultType.None:
                                        color = Color.Yellow;
                                        break;
                                    default:
                                        color = Color.White;
                                        break;
                                }
                                dtgv_LineToLineDisInspectedInfo.Rows[RowIndex].Cells["colMidDistResult"].Style.BackColor = color;
                                dtgv_LineToLineDisInspectedInfo.Rows[RowIndex].Cells["colMidDis"].Style.BackColor = color;

                            }
                            else if (cryInfo is RectangleMeasureInspectedInfo)
                            {
                                RectangleMeasureInspectedInfo rectangleMeasureInspectedInfo = cryInfo as RectangleMeasureInspectedInfo;
                                dtgv_RectangleMeasureInspectedInfo.Rows.Add (new object[] { rectangleMeasureInspectedInfo.RegionName, rectangleMeasureInspectedInfo.MethsName.ToString (), rectangleMeasureInspectedInfo.InspectMethType.ToString () });
                                RowIndex = dtgv_RectangleMeasureInspectedInfo.Rows.GetLastRow (DataGridViewElementStates.None);

                                dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colRegionRect"].Style.BackColor = rectangleMeasureInspectedInfo.RegionColor;
                                dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colRaLen1"].Value = rectangleMeasureInspectedInfo.dResultLen1.ToString ("f5");
                                dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colRbLen2"].Value = rectangleMeasureInspectedInfo.dResultLen2.ToString ("f5");
                                dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colCircumferenceRect"].Value = rectangleMeasureInspectedInfo.dResultCircumference.ToString ("f5");
                                dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colAreaRect"].Value = rectangleMeasureInspectedInfo.dResultArea.ToString ("f5");
                                dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colLen1Result"].Value = rectangleMeasureInspectedInfo.strLen1AnalyResult.ToString ();
                                dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colLen2Result"].Value = rectangleMeasureInspectedInfo.strLen2AnalyResult.ToString ();
                                dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colCircumferenceResult"].Value = rectangleMeasureInspectedInfo.strCircumferenceResult.ToString ();
                                dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colAreaResult"].Value = rectangleMeasureInspectedInfo.strAreaResult.ToString ();
                                Color color = new Color ();                                
                                switch (rectangleMeasureInspectedInfo.strLen1AnalyResult)
                                {
                                    case JudgeResultType.NG:
                                        //dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colLen1Result"].Style.BackColor = Color.Red;
                                        color = Color.Red;
                                        break;
                                    case JudgeResultType.OK:
                                        //dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colLen1Result"].Style.BackColor = Color.Green;
                                        color = Color.Green;
                                        break;
                                    case JudgeResultType.None:
                                        //dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colLen1Result"].Style.BackColor = Color.Yellow;
                                        color = Color.Yellow;
                                        break;
                                    default:
                                        //dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colLen1Result"].Style.BackColor = Color.White;
                                        color = Color.White;
                                        break;
                                }
                                dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colLen1Result"].Style.BackColor = color;
                                dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colRaLen1"].Style.BackColor = color;
                             
                                color = new Color ();
                                switch (rectangleMeasureInspectedInfo.strLen2AnalyResult)
                                {
                                    case JudgeResultType.NG:
                                        //dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colLen2Result"].Style.BackColor = Color.Red;
                                        color = Color.Red;
                                        break;
                                    case JudgeResultType.OK:
                                        //dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colLen2Result"].Style.BackColor = Color.Green;
                                        color = Color.Green;
                                        break;
                                    case JudgeResultType.None:
                                        //dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colLen2Result"].Style.BackColor = Color.Yellow;
                                        color = Color.Yellow;
                                        break;
                                    default:
                                        //dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colLen2Result"].Style.BackColor = Color.White;
                                        color = Color.White;
                                        break;
                                }
                                dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colLen2Result"].Style.BackColor = color;
                                dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colRbLen2"].Style.BackColor = color;
         
                                color = new Color ();
                                switch (rectangleMeasureInspectedInfo.strCircumferenceResult)
                                {
                                    case JudgeResultType.NG:
                                        //dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colCircumferenceResult"].Style.BackColor = Color.Red;
                                        color = Color.Red;
                                        break;
                                    case JudgeResultType.OK:
                                        //dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colCircumferenceResult"].Style.BackColor = Color.Green;
                                        color = Color.Green;
                                        break;
                                    case JudgeResultType.None:
                                        //dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colCircumferenceResult"].Style.BackColor = Color.Yellow;
                                        color = Color.Yellow;
                                        break;
                                    default:
                                        //dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colCircumferenceResult"].Style.BackColor = Color.White;
                                        color = Color.White;
                                        break;
                                }
                                dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colCircumferenceResult"].Style.BackColor = color;
                                dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colCircumferenceRect"].Style.BackColor = color;
    
                                color = new Color ();
                                switch (rectangleMeasureInspectedInfo.strAreaResult)
                                {
                                    case JudgeResultType.NG:
                                        //dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colAreaResult"].Style.BackColor = Color.Red;
                                        color = Color.Red;
                                        break;
                                    case JudgeResultType.OK:
                                        //dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colAreaResult"].Style.BackColor = Color.Green;
                                        color = Color.Green;
                                        break;
                                    case JudgeResultType.None:
                                        //dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colAreaResult"].Style.BackColor = Color.Yellow;
                                        color = Color.Yellow;
                                        break;
                                    default:
                                        //dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colAreaResult"].Style.BackColor = Color.White;
                                        color = Color.White;
                                        break;
                                }
                                dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colAreaResult"].Style.BackColor = color;
                                dtgv_RectangleMeasureInspectedInfo.Rows[RowIndex].Cells["colAreaRect"].Style.BackColor = color;
                            }
                            else if (cryInfo is CircularMeasureInspectedInfo)
                            {
                                CircularMeasureInspectedInfo circularMeasureInspectedInfo = cryInfo as CircularMeasureInspectedInfo;
                                dtgv_CircularMeasureInspectedInfo.Rows.Add (new object[] { circularMeasureInspectedInfo.RegionName,
                                circularMeasureInspectedInfo.MethsName.ToString(), circularMeasureInspectedInfo.InspectMethType.ToString()});

                                RowIndex = dtgv_CircularMeasureInspectedInfo.Rows.GetLastRow (DataGridViewElementStates.None);
                                dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colRegionCir"].Style.BackColor = circularMeasureInspectedInfo.RegionColor;
                                dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colRadiusCir"].Value = circularMeasureInspectedInfo.dResultRadius.ToString ("f5");
                                dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colDiameterCir"].Value = circularMeasureInspectedInfo.dResultDiameter.ToString ("f5");
                                dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colCircumferenceCir"].Value = circularMeasureInspectedInfo.dResultCircumference.ToString ("f5");
                                dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colAreaCir"].Value = circularMeasureInspectedInfo.dResultArea.ToString ("f5");
                                dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colRadiusResult"].Value = circularMeasureInspectedInfo.RadiusAnalyResult.ToString ();
                                dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colDiameterResult"].Value = circularMeasureInspectedInfo.DiameterAnalyResult.ToString ();
                                dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colCircumferenceResultCir"].Value = circularMeasureInspectedInfo.CircumferenceAnalyResult.ToString ();
                                dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colAreaResultCir"].Value = circularMeasureInspectedInfo.AreaAnalyResult.ToString ();
                                Color color = new Color ();
                                switch (circularMeasureInspectedInfo.RadiusAnalyResult)
                                {
                                    case JudgeResultType.NG:
                                        //dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colRadiusResult"].Style.BackColor = Color.Red;
                                        color = Color.Red;
                                        break;
                                    case JudgeResultType.OK:
                                        //dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colRadiusResult"].Style.BackColor = Color.Green;
                                        color = Color.Green;
                                        break;
                                    case JudgeResultType.None:
                                        //dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colRadiusResult"].Style.BackColor = Color.Yellow;
                                        color = Color.Yellow;
                                        break;
                                    default:
                                        //dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colRadiusResult"].Style.BackColor = Color.White;
                                        color = Color.White;
                                        break;
                                }
                                dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colRadiusResult"].Style.BackColor = color;
                                dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colRadiusCir"].Style.BackColor = color;

                                color = new Color ();
                                switch (circularMeasureInspectedInfo.DiameterAnalyResult)
                                {
                                    case JudgeResultType.NG:
                                        //dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colDiameterResult"].Style.BackColor = Color.Red;
                                        color = Color.Red;
                                        break;
                                    case JudgeResultType.OK:
                                        //dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colDiameterResult"].Style.BackColor = Color.Green;
                                        color = Color.Green;
                                        break;
                                    case JudgeResultType.None:
                                        //dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colDiameterResult"].Style.BackColor = Color.Yellow;
                                        color = Color.Yellow;
                                        break;
                                    default:
                                        //dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colDiameterResult"].Style.BackColor = Color.White;
                                        color = Color.White;
                                        break;
                                }
                                dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colDiameterResult"].Style.BackColor = color;
                                dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colDiameterCir"].Style.BackColor = color;
         

                                color = new Color ();
                                switch (circularMeasureInspectedInfo.CircumferenceAnalyResult)
                                {
                                    case JudgeResultType.NG:
                                        //dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colCircumferenceResultCir"].Style.BackColor = Color.Red;
                                        color = Color.Red;
                                        break;
                                    case JudgeResultType.OK:
                                        //dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colCircumferenceResultCir"].Style.BackColor = Color.Green;
                                        color = Color.Green;
                                        break;
                                    case JudgeResultType.None:
                                        //dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colCircumferenceResultCir"].Style.BackColor = Color.Yellow;
                                        color = Color.Yellow;
                                        break;
                                    default:
                                        //dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colCircumferenceResultCir"].Style.BackColor = Color.White;
                                        color = Color.White;
                                        break;
                                }
                                dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colCircumferenceResultCir"].Style.BackColor = color;
                                dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colCircumferenceCir"].Style.BackColor = color;
                                
                                color = new Color ();
                                switch (circularMeasureInspectedInfo.AreaAnalyResult)
                                {
                                    case JudgeResultType.NG:
                                        //dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colAreaResultCir"].Style.BackColor = Color.Red;
                                        color = Color.Red;
                                        break;
                                    case JudgeResultType.OK:
                                        //dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colAreaResultCir"].Style.BackColor = Color.Green;
                                        color = Color.Green;
                                        break;
                                    case JudgeResultType.None:
                                        //dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colAreaResultCir"].Style.BackColor = Color.Yellow;
                                        color = Color.Yellow;
                                        break;
                                    default:
                                        //dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colAreaResultCir"].Style.BackColor = Color.White;
                                        color = Color.White;
                                        break;
                                }
                                dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colAreaResultCir"].Style.BackColor = color;
                                dtgv_CircularMeasureInspectedInfo.Rows[RowIndex].Cells["colAreaCir"].Style.BackColor = color;
                            }
                            else if (cryInfo is CirLineDistMeasureInspectedInfo)
                            {
                                CirLineDistMeasureInspectedInfo cirLineDistInspectedInfo = cryInfo as CirLineDistMeasureInspectedInfo;

                                dtgv_CirLineDistInspectedInfo.Rows.Add (new object[] { cirLineDistInspectedInfo.RegionName, cirLineDistInspectedInfo.MethsName.ToString (), cirLineDistInspectedInfo.InspectMethType.ToString () });
                                RowIndex = dtgv_CirLineDistInspectedInfo.Rows.GetLastRow (DataGridViewElementStates.None);
                                dtgv_CirLineDistInspectedInfo.Rows[RowIndex].Cells["colRegionCirLine"].Style.BackColor = cirLineDistInspectedInfo.RegionColor;
                                dtgv_CirLineDistInspectedInfo.Rows[RowIndex].Cells["colDistMidCirLine"].Value = cirLineDistInspectedInfo.dMidDisc.ToString("f5");
                                dtgv_CirLineDistInspectedInfo.Rows[RowIndex].Cells["colDistMinCirLine"].Value = cirLineDistInspectedInfo.dMinDisc.ToString ("f5");
                                dtgv_CirLineDistInspectedInfo.Rows[RowIndex].Cells["colDistMaxCirLine"].Value = cirLineDistInspectedInfo.dMaxDisc.ToString ("f5");
                                dtgv_CirLineDistInspectedInfo.Rows[RowIndex].Cells["colDistMinResultCirLine"].Value = cirLineDistInspectedInfo.strMinAnalyResult.ToString ();
                                dtgv_CirLineDistInspectedInfo.Rows[RowIndex].Cells["colDistMaxResultCirLine"].Value = cirLineDistInspectedInfo.strMaxAnalyResult.ToString ();
                                dtgv_CirLineDistInspectedInfo.Rows[RowIndex].Cells["colDistMidResultCirLine"].Value = cirLineDistInspectedInfo.strMidAnalyResult.ToString();
                                Color color = new Color ();
                                switch (cirLineDistInspectedInfo.strMinAnalyResult)
                                {
                                    case JudgeResultType.NG:
                                        color = Color.Red;
                                        break;
                                    case JudgeResultType.OK:
                                        color = Color.Green;
                                        break;
                                    case JudgeResultType.None:
                                        color = Color.Yellow;
                                        break;
                                    default:
                                        color = Color.White;
                                        break;
                                }
                                dtgv_CirLineDistInspectedInfo.Rows[RowIndex].Cells["colDistMinResultCirLine"].Style.BackColor = color;
                                dtgv_CirLineDistInspectedInfo.Rows[RowIndex].Cells["colDistMinCirLine"].Style.BackColor = color;
                                
                                color = new Color ();
                                switch (cirLineDistInspectedInfo.strMinAnalyResult)
                                {
                                    case JudgeResultType.NG:
                                        //dtgv_CirLineDistInspectedInfo.Rows[RowIndex].Cells["colDistMaxResultCirLine"].Style.BackColor = Color.Red;
                                        color = Color.Red;
                                        break;
                                    case JudgeResultType.OK:
                                        //dtgv_CirLineDistInspectedInfo.Rows[RowIndex].Cells["colDistMaxResultCirLine"].Style.BackColor = Color.Green;
                                        color = Color.Green;
                                        break;
                                    case JudgeResultType.None:
                                        //dtgv_CirLineDistInspectedInfo.Rows[RowIndex].Cells["colDistMaxResultCirLine"].Style.BackColor = Color.Yellow;
                                        color = Color.Yellow;
                                        break;
                                    default:
                                        //dtgv_CirLineDistInspectedInfo.Rows[RowIndex].Cells["colDistMinResultCirLine"].Style.BackColor = Color.White;
                                        color = Color.White;
                                        break;
                                }
                                dtgv_CirLineDistInspectedInfo.Rows[RowIndex].Cells["colDistMaxResultCirLine"].Style.BackColor = color;
                                dtgv_CirLineDistInspectedInfo.Rows[RowIndex].Cells["colDistMaxCirLine"].Style.BackColor = color;
                                color = new Color();
                                switch (cirLineDistInspectedInfo.strMidAnalyResult)
                                {
                                    case JudgeResultType.NG:
                                        //dtgv_CirLineDistInspectedInfo.Rows[RowIndex].Cells["colDistMaxResultCirLine"].Style.BackColor = Color.Red;
                                        color = Color.Red;
                                        break;
                                    case JudgeResultType.OK:
                                        //dtgv_CirLineDistInspectedInfo.Rows[RowIndex].Cells["colDistMaxResultCirLine"].Style.BackColor = Color.Green;
                                        color = Color.Green;
                                        break;
                                    case JudgeResultType.None:
                                        color = Color.Yellow;
                                        break;
                                    default:
                                        color = Color.White;
                                        break;
                                }
                                dtgv_CirLineDistInspectedInfo.Rows[RowIndex].Cells["colDistMidResultCirLine"].Style.BackColor = color;
                                dtgv_CirLineDistInspectedInfo.Rows[RowIndex].Cells["colDistMidCirLine"].Style.BackColor = color;
                            }
                            else if(cryInfo is CircularToCircularDisInspectedInfo)
                            {
                                CircularToCircularDisInspectedInfo CirToCirDistInspectedInfo = cryInfo as CircularToCircularDisInspectedInfo;
                                dtgv_CirToCirDistInspectedInfo.Rows.Add(new object[] { CirToCirDistInspectedInfo.RegionName, CirToCirDistInspectedInfo.MethsName.ToString(), CirToCirDistInspectedInfo.InspectMethType.ToString() });
                                RowIndex = dtgv_CirToCirDistInspectedInfo.Rows.GetLastRow(DataGridViewElementStates.None);
                                dtgv_CirToCirDistInspectedInfo.Rows[RowIndex].Cells["colRegionCirToCir"].Style.BackColor = CirToCirDistInspectedInfo.RegionColor;
                                dtgv_CirToCirDistInspectedInfo.Rows[RowIndex].Cells["colDistCirCenter"].Value = CirToCirDistInspectedInfo.dCirCenterDisc.ToString("f5");
                                dtgv_CirToCirDistInspectedInfo.Rows[RowIndex].Cells["colDistCirToCirMin"].Value = CirToCirDistInspectedInfo.dCirToCirDistMin.ToString("f5");
                                dtgv_CirToCirDistInspectedInfo.Rows[RowIndex].Cells["colRadiusCir1"].Value = CirToCirDistInspectedInfo.dCir1_RadiusDisc.ToString("f5");
                                dtgv_CirToCirDistInspectedInfo.Rows[RowIndex].Cells["colRadiusCir2"].Value = CirToCirDistInspectedInfo.dCir2_RadiusDisc.ToString("f5");
                                dtgv_CirToCirDistInspectedInfo.Rows[RowIndex].Cells["colRadiusResultCir1"].Value = CirToCirDistInspectedInfo.Cir1_RadiusAnalyResult.ToString();
                                dtgv_CirToCirDistInspectedInfo.Rows[RowIndex].Cells["colRadiusResultCir2"].Value = CirToCirDistInspectedInfo.Cir2_RadiusAnalyResult.ToString();
                                dtgv_CirToCirDistInspectedInfo.Rows[RowIndex].Cells["colDistCirResultCirCenter"].Value = CirToCirDistInspectedInfo.CirCenterAnalyResult.ToString();
                                dtgv_CirToCirDistInspectedInfo.Rows[RowIndex].Cells["colDistCirResultCirToCirMin"].Value = CirToCirDistInspectedInfo.CirToCirDistMinAnalyResult.ToString();
                                Color color = new Color();
                                switch (CirToCirDistInspectedInfo.CirCenterAnalyResult)
                                {
                                    case JudgeResultType.NG:
                                        color = Color.Red;
                                        break;
                                    case JudgeResultType.OK:
                                        color = Color.Green;
                                        break;
                                    case JudgeResultType.None:
                                        color = Color.Yellow;
                                        break;
                                    default:
                                        color = Color.White;
                                        break;
                                }
                                dtgv_CirToCirDistInspectedInfo.Rows[RowIndex].Cells["colDistCirCenter"].Style.BackColor = color;
                                dtgv_CirToCirDistInspectedInfo.Rows[RowIndex].Cells["colDistCirResultCirCenter"].Style.BackColor = color;
                                color = new Color();
                                switch (CirToCirDistInspectedInfo.Cir1_RadiusAnalyResult)
                                {
                                    case JudgeResultType.NG:
                                        color = Color.Red;
                                        break;
                                    case JudgeResultType.OK:
                                        color = Color.Green;
                                        break;
                                    case JudgeResultType.None:
                                        color = Color.Yellow;
                                        break;
                                    default:
                                        color = Color.White;
                                        break;
                                }
                                dtgv_CirToCirDistInspectedInfo.Rows[RowIndex].Cells["colRadiusResultCir1"].Style.BackColor = color;
                                dtgv_CirToCirDistInspectedInfo.Rows[RowIndex].Cells["colRadiusCir1"].Style.BackColor = color;
                                color = new Color();
                                switch (CirToCirDistInspectedInfo.Cir2_RadiusAnalyResult)
                                {
                                    case JudgeResultType.NG:
                                        color = Color.Red;
                                        break;
                                    case JudgeResultType.OK:
                                        color = Color.Green;
                                        break;
                                    case JudgeResultType.None:
                                        color = Color.Yellow;
                                        break;
                                    default:
                                        color = Color.White;
                                        break;
                                }
                                dtgv_CirToCirDistInspectedInfo.Rows[RowIndex].Cells["colRadiusResultCir2"].Style.BackColor = color;
                                dtgv_CirToCirDistInspectedInfo.Rows[RowIndex].Cells["colRadiusCir2"].Style.BackColor = color;
                                color = new Color();
                                switch (CirToCirDistInspectedInfo.CirToCirDistMinAnalyResult)
                                {
                                    case JudgeResultType.NG:
                                        color = Color.Red;
                                        break;
                                    case JudgeResultType.OK:
                                        color = Color.Green;
                                        break;
                                    case JudgeResultType.None:
                                        color = Color.Yellow;
                                        break;
                                    default:
                                        color = Color.White;
                                        break;
                                }
                                dtgv_CirToCirDistInspectedInfo.Rows[RowIndex].Cells["colDistCirResultCirCenter"].Style.BackColor = color;
                                dtgv_CirToCirDistInspectedInfo.Rows[RowIndex].Cells["colDistCirResultCirToCirMin"].Style.BackColor = color;
                            }
                            else if(cryInfo is LineDistInspectedInfo)
                            {
                                LineDistInspectedInfo lineDisInspectedInfo = cryInfo as LineDistInspectedInfo;

                                dtgv_LineDisInspectedInfo.Rows.Add(new object[] { lineDisInspectedInfo.RegionName, lineDisInspectedInfo.MethsName.ToString(), lineDisInspectedInfo.InspectMethType.ToString() });
                                RowIndex = dtgv_LineDisInspectedInfo.Rows.GetLastRow(DataGridViewElementStates.None);
                                dtgv_LineDisInspectedInfo.Rows[RowIndex].Cells["colRegionLineRatio"].Style.BackColor = lineDisInspectedInfo.RegionColor;
                                dtgv_LineDisInspectedInfo.Rows[RowIndex].Cells["colLine1DistLineRatio"].Value = lineDisInspectedInfo.dLine1Disc.ToString("f5");
                                dtgv_LineDisInspectedInfo.Rows[RowIndex].Cells["colLine2DistLineRatio"].Value = lineDisInspectedInfo.dLine2Disc.ToString("f5");
                                dtgv_LineDisInspectedInfo.Rows[RowIndex].Cells["colRatioDistLineRatio"].Value = lineDisInspectedInfo.dLineRatioDisc.ToString("f5");
                                
                                dtgv_LineDisInspectedInfo.Rows[RowIndex].Cells["colLine1ResultLineRatio"].Value = lineDisInspectedInfo.strLine1AnalyResult.ToString();
                                dtgv_LineDisInspectedInfo.Rows[RowIndex].Cells["colLine2ResultLineRatio"].Value = lineDisInspectedInfo.strLine2AnalyResult.ToString();
                                dtgv_LineDisInspectedInfo.Rows[RowIndex].Cells["colRatioResultLineRatio"].Value = lineDisInspectedInfo.strLindRatioAnalyResult.ToString();
                                Color color = new Color();
                                switch (lineDisInspectedInfo.strLine1AnalyResult)
                                {
                                    case JudgeResultType.NG:
                                        color = Color.Red;
                                        break;
                                    case JudgeResultType.OK:
                                        color = Color.Green;
                                        break;
                                    case JudgeResultType.None:
                                        color = Color.Yellow;
                                        break;
                                    default:
                                        color = Color.White;
                                        break;
                                }
                                dtgv_LineDisInspectedInfo.Rows[RowIndex].Cells["colLine1ResultLineRatio"].Style.BackColor = color;
                                dtgv_LineDisInspectedInfo.Rows[RowIndex].Cells["colLine1DistLineRatio"].Style.BackColor = color;
                                color = new Color();
                                switch (lineDisInspectedInfo.strLine2AnalyResult)
                                {
                                    case JudgeResultType.NG:
                                        color = Color.Red;
                                        break;
                                    case JudgeResultType.OK:
                                        color = Color.Green;
                                        break;
                                    case JudgeResultType.None:
                                        color = Color.Yellow;
                                        break;
                                    default:
                                        color = Color.White;
                                        break;
                                }
                                dtgv_LineDisInspectedInfo.Rows[RowIndex].Cells["colLine2ResultLineRatio"].Style.BackColor = color;
                                dtgv_LineDisInspectedInfo.Rows[RowIndex].Cells["colLine2DistLineRatio"].Style.BackColor = color;
                                color = new Color();
                                switch (lineDisInspectedInfo.strLindRatioAnalyResult)
                                {
                                    case JudgeResultType.NG:
                                        color = Color.Red;
                                        break;
                                    case JudgeResultType.OK:
                                        color = Color.Green;
                                        break;
                                    case JudgeResultType.None:
                                        color = Color.Yellow;
                                        break;
                                    default:
                                        color = Color.White;
                                        break;
                                }
                                dtgv_LineDisInspectedInfo.Rows[RowIndex].Cells["colRatioResultLineRatio"].Style.BackColor = color;
                                dtgv_LineDisInspectedInfo.Rows[RowIndex].Cells["colRatioDistLineRatio"].Style.BackColor = color;
                            }
                        }
                    }
                }
            }            
            #endregion
        }

        private void iCaptureRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (PicturePath.Count == 0)
                return;
            int nOldCaptureIndex = m_iCaptureIndex;

            if (radioButton1.Checked == true)
            {
                 m_iCaptureIndex = 0;
            }
            else if (radioButton2.Checked == true)
            {
                m_iCaptureIndex = 1;
            }
            else if (radioButton3.Checked == true)
            {
                m_iCaptureIndex = 2;
            }
            else
            {
                m_iCaptureIndex = 3;
            }

            if(PicturePath.Count > m_iCaptureIndex)
            {
                SelectPic (m_iCaptureIndex);
                //ho_Image = ho_ImageList[m_iCaptureIndex];
                //hWindow_Final_Measurement.ClearWindow();
                //hWindow_Final_Measurement.DispImage(ho_Image);
            }
            else
            {              
                if(nOldCaptureIndex == 0)
                {
                    radioButton1.Checked = true;
                }
                else if(nOldCaptureIndex == 1)
                {
                    radioButton2.Checked = true;
                }
                else if(nOldCaptureIndex == 2)
                {
                    radioButton3.Checked = true;
                }
                else
                {
                    radioButton4.Checked = true;
                }
                MessageBox.Show("没有多的图像可用于显示了");
            }
        }
        //开始检测按钮
        private void btn_StartInsp_Click(object sender, EventArgs e)
        {
            try
            {
                List<InspectResult> listInspectResult = new List<InspectResult> ();

                    //List<HObject> imagelist = new List<HObject> ();
                    //HObject image;
                    //HOperatorSet.ReadImage (out image, PicturePath[i]);
                    //imagelist.Add (image);
                    InspectRunStatus status = globalInspectPlat.StartSingleInspect (DispImages, out inspectResults);
                    List<int> listLight = globalInspectPlat.GetInspectLightTimeList ();
                    globalInspectResult = new InspectResult ();//当前检测Item的结果
                    if (status != InspectRunStatus.检测正常)
                    {
                        //for (int i = 0; i < inspectResults.Count; i++)
                        //{
                        //    if (globalInspectItem.InspectItemName == inspectResults[i].InspectItemName)
                        //    {
                        //        globalInspectResult = inspectResults[i];
                        //        break;
                        //    }
                        //}
                        //MessageBox.Show (status.ToString ());
                        //return;
                        //listInspectResult.Add (globalInspectResult);
                        //foreach (var itemImage in imagelist)
                        //{
                        //    if (itemImage != null)
                        //        itemImage.Dispose ();
                        //}
                        //continue;
                        return;
                    }
                    for (int j = 0; j < inspectResults.Count; j++)
                    {
                        //if (globalInspectItem.InspectItemName == inspectResults[j].InspectItemName)
                        //{
                        //    globalInspectResult = inspectResults[j];
                        //    break;
                        //}
                        globalInspectResult = inspectResults[j];
                        listInspectResult.Add (globalInspectResult);
                    }

                //显示检测         
                foreach(InspectResult var in inspectResults)
                {
                    for (int m = 0; m < var.CryInspectMes.Count; m++)
                    {
                        foreach (DefectRegion item in var.CryInspectMes[m].list_CryDefectRegion)
                        {

                            foreach (var item1 in item.defectRegionInfos)
                            {
                                if (item1.ObjName == (PreRegionName.结果区域))
                                {
                                    hWindow_Final_Measurement.DispObj (item1.DefectRegion, ViewWindow.iColor.green);

                                }
                                if (item1.ObjName == PreRegionName.查找区域)
                                {
                                    hWindow_Final_Measurement.DispObj (item1.DefectRegion, ViewWindow.iColor.blue);

                                }
                            }
                        }
                    }
                }
                
                //foreach (var itemImage in imagelist)
                //{
                //    if (itemImage != null)
                //        itemImage.Dispose ();
                //}

                DefectMesShow (listInspectResult);
                                              
                //HOperatorSet.ClearWindow(hWindow_Final_Measurement.HalconWindow);
                //hWindow_Final_Measurement.DispImage(ho_Image);
                //hWindow_Final_Measurement.DispObj(globalInspectResult.AllInspectRegion, ViewWindow.iColor.red);

                //显示检测               
                //for(int m = 0; m < globalInspectResult.CryInspectMes.Count; m++)
                //{
                //    foreach (DefectRegion item in globalInspectResult.CryInspectMes[m].list_CryDefectRegion)
                //    {
                //        foreach (var item1 in item.defectRegionInfos)
                //        {
                //            if(item1.ObjName == (PreRegionName.结果区域))
                //            {
                //                hWindow_Final_Measurement.DispObj (item1.DefectRegion, ViewWindow.iColor.green);
                //            }
                //            if(item1.ObjName == PreRegionName.查找区域)
                //            {
                //                hWindow_Final_Measurement.DispObj (item1.DefectRegion, ViewWindow.iColor.blue);
                //            }
                //        }                        
                //    } 
                //}        
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.TargetSite + ex.Message + ex.StackTrace);
            }

        }

        //临时测试按钮
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                InspectRunStatus status = globalInspectPlat.StartSingleInspect (DispImages, out inspectResults);
                List<InspectResult> listInspectResult = new List<InspectResult> ();
                globalInspectResult = new InspectResult ();//当前检测Item的结果
                if (status != InspectRunStatus.检测正常)
                {
                    for (int i = 0; i < inspectResults.Count; i++)
                    {
                        if (globalInspectItem.InspectItemName == inspectResults[i].InspectItemName)
                        {
                            globalInspectResult = inspectResults[i];
                            break;
                        }
                    }                   
                    DefectMesShow (listInspectResult);

                    MessageBox.Show (status.ToString ());
                    return;
                }
                for (int i = 0; i < inspectResults.Count; i++)
                {
                    if (globalInspectItem.InspectItemName == inspectResults[i].InspectItemName)
                    {
                        globalInspectResult = inspectResults[i];
                        break;
                    }
                }
                listInspectResult.Add (globalInspectResult);
                DefectMesShow (listInspectResult);
                HOperatorSet.ClearWindow (hWindow_Final_Measurement.HalconWindow);
                hWindow_Final_Measurement.DispImage (ho_Image);
                hWindow_Final_Measurement.DispObj (globalInspectResult.AllInspectRegion, ViewWindow.iColor.red);

                //显示检测               
                for (int m = 0; m < globalInspectResult.CryInspectMes.Count; m++)
                {
                    foreach (DefectRegion item in globalInspectResult.CryInspectMes[m].list_CryDefectRegion)
                    {
                       
                        foreach (var item1 in item.defectRegionInfos)
                        {
                            if (item1.ObjName == (PreRegionName.结果区域))
                            {
                                hWindow_Final_Measurement.DispObj (item1.DefectRegion, ViewWindow.iColor.green);
                                                            
                            }
                            if (item1.ObjName == PreRegionName.查找区域)
                            {
                                hWindow_Final_Measurement.DispObj (item1.DefectRegion, ViewWindow.iColor.blue);
                               
                            }
                        }                                         
                    }
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show (ex.TargetSite + ex.Message + ex.StackTrace);
            }
        }
        //检测项选择事件
        private void cbx_curInspectItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_curInspectItem.SelectedItem != null)
            {
                globalInspectPlat.GetInspectItem(cbx_curInspectItem.SelectedItem.ToString(), out globalInspectItem);


                if (inspectResults != null)
                {
                    globalInspectResult = new InspectResult();
                    for (int i = 0; i < inspectResults.Count; i++)
                    {
                        if (inspectResults[i].InspectItemName == globalInspectItem.InspectItemName)
                        {
                            globalInspectResult = inspectResults[i];
                            hWindow_Final_Measurement.DispObj(globalInspectResult.AllInspectRegion, ViewWindow.iColor.red);

                            break;
                        }
                    }
                }
                lbx_region.Items.Clear ();
                foreach (var item in globalInspectItem.regions)
                {
                    lbx_region.Items.Add(item.RegionName);
                }
                if (globalInspectItem.regions.Count > 0)
                {
                    lbx_region.SelectedIndex = 0;
                }
            }

            
        }
        private Brush GetBrush(int index)
        {
            Brush brush = new SolidBrush(globalInspectItem.GetRegionItem(lbx_region.Items[index].ToString()).regionParam.RegionColor);
            return brush;
        }
        //检测区域重绘
        private void lbx_region_DrawItem(object sender, DrawItemEventArgs e)
        {
            int index = e.Index;//获取当前要进行绘制的行的序号，从0开始。
            if (index != -1)
            {
                Graphics g = e.Graphics;//获取Graphics对象。
                Rectangle bound = e.Bounds;//获取当前要绘制的行的一个矩形范围。
                string text = lbx_region.Items[index].ToString();//获取当前要绘制的行的显示文本。
                if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
                {
                    //如果当前行为选中行。
                    //绘制选中时要显示的蓝色边框。
                    g.DrawRectangle(Pens.Red, bound.Left, bound.Top, bound.Width - 1, bound.Height - 1);
                    Rectangle rect = new Rectangle(bound.Left + 2, bound.Top + 2,
                                                   bound.Width - 4, bound.Height - 4);
                    //绘制选中时要显示的蓝色背景。
                    g.FillRectangle(Brushes.DarkOrange, rect);
                    //绘制显示文本。
                    TextRenderer.DrawText(g, text, this.Font, rect, Color.White,
                                          TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
                }
                else
                {   //GetBrush为自定义方法，根据当前的行号来选择Brush进行绘制。
                    using (Brush brush = GetBrush(e.Index))
                    {
                        g.FillRectangle(brush, bound);//绘制背景色。
                    }
                    TextRenderer.DrawText(g, text, this.Font, bound, Color.Black,
                                          TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
                }
            }
        }
        //检测区域高度更新
        private void lbx_region_MeasureItem(object sender, MeasureItemEventArgs e)
        {
            e.ItemHeight = e.ItemHeight + 12;
        }
        //选择检测区域响应函数
        private void lbx_region_SelectedIndexChanged(object sender, EventArgs e)
        {
          try
          {         
                if (lbx_region.SelectedItem != null)
                {
                    globalInspectRegion = globalInspectItem.GetRegionItem(lbx_region.SelectedItem.ToString());
                    if (globalInspectRegion != null)
                    {
                        lbx_meth.Items.Clear();
                        globalInspectMeth = null;
                        foreach (var item in globalInspectRegion.InspectMeths)
                        {
                            lbx_meth.Items.Add(item.GetBaseParam().MethName.ToString());
                        }
                        if (globalInspectRegion.InspectMeths.Count > 0)
                        {
                            lbx_meth.SelectedIndex = 0;
                        }
                        hWindow_Final_Measurement.ClearROI ();
                        hWindow_Final_Measurement.DispObj(globalInspectRegion.MeasurementRegion, globalInspectRegion.regionParam.RegionColor);
                    }
                }
           }
           catch(Exception eX)
            {
                MessageBox.Show (eX.ToString ());
            }
        }
        /// <summary>
        /// 选择方法响应函数
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void lbx_meth_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (globalInspectRegion != null && lbx_meth.SelectedItem != null)
            {
                globalInspectMeth = globalInspectRegion.GetInspectMethByName(lbx_meth.SelectedItem.ToString());

                //更新结果项
                checkedListBox_Result.Items.Clear ();
                if (globalInspectResult != null)
                {                   
                    if(globalInspectResult.CryInspectMes.Count > 0)
                    {
                        foreach (var item in globalInspectResult.CryInspectMes[0].list_CryDefectRegion)
                        {
                            if(item.MethorName == lbx_meth.SelectedItem.ToString () && item.Name == globalInspectRegion.RegionName)
                            {
                                foreach (var item1 in item.defectRegionInfos)
                                {
                                    checkedListBox_Result.Items.Add (item1.Name + "_" + item1.ObjName.ToString ());
                                }                              
                            }                            
                        }
                    }                   
                }
                
            }  
        }

        private void btn_inspParam_Click(object sender, EventArgs e)
        {
            if(cbx_curInspectItem.SelectedItem != null)
            {
                SettingParameter SetParamForm = new SettingParameter(SettingParamName.检测项参数修改, ref globalInspectItem);
                SetParamForm.Show();
            }
            
        }

        private void btn_methParam_Click(object sender, EventArgs e)
        {
            if(lbx_meth != null)
            {
                SettingParameter SetParamForm = new SettingParameter(SettingParamName.方法参数修改, ref globalInspectItem, lbx_region.SelectedItem.ToString(), lbx_meth.SelectedItem.ToString());
                SetParamForm.Show();
            }
        }
        private void button_MethJudge_Click(object sender, EventArgs e)
        {
            if (lbx_meth != null)
            {
                SettingParameter SetParamForm = new SettingParameter (SettingParamName.方法分析参数修改, ref globalInspectItem, lbx_region.SelectedItem.ToString (), lbx_meth.SelectedItem.ToString ());
                SetParamForm.Show ();
            }
        }

        //图像窗口拖入事件响应
        private void hWindow_Final_Measurement_DragDrop(object sender, DragEventArgs e)
        {
            try
            {
                if (e.Data.GetDataPresent(DataFormats.FileDrop))
                {
                    string[] strs = (string[])e.Data.GetData(DataFormats.FileDrop);
                    if (strs.Length > 0)
                    {                      
                        if(PicturePath != null)
                        {
                            PicturePath.Clear ();
                            ImageGroups.Clear ();
                            PictureName.Clear ();
                            PicturePath.Clear ();
                            comboBox_AllImage.Items.Clear ();
                            comboBox_GroupList.Items.Clear ();
                            comboBox_AllImage.Text = "";
                        }

                        if(strs.Length > 0)
                        {
                            SelectPic (strs[0]);
                        }
                         List<string> imageGroup = new List<string> ();
                        int itemNum = globalInspectPlat.inspectPlatParam.InspectItemNum;
                        foreach (var item in PictureName)
                        {
                            imageGroup.Add (item);
                            if (imageGroup.Count == itemNum)
                            {
                                ImageGroups.Add (imageGroup);
                                imageGroup = new List<string> ();
                            }
                        }
                        for (int i = 0; i < ImageGroups.Count; i++)
                        {
                            comboBox_GroupList.Items.Add ("组" + i.ToString ());
                        }
                        comboBox_AllImage.SelectedIndex = m_PictureIndex;
                    }
                }
            }
            catch (SystemException ex)
            {
                MessageBox.Show(ex.StackTrace + ex.Message);
            }
        }

        private void hWindow_Final_Measurement_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.Bitmap, true) || e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Link;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }
        //结果list_box选择事件
        private void checkedListBox_Result_SelectedIndexChanged(object sender, EventArgs e)
        {
           // System.Threading.Thread.Sleep (100);
            hWindow_Final_Measurement.ClearROI ();

            //CheckedListBox box =  (CheckedListBox)checkedListBox_Result.SelectedItem;

            for (int i = 0; i < checkedListBox_Result.Items.Count; i++)
            {
                //CheckedListBox box = (CheckedListBox)checkedListBox_Result.CheckedItems[i];
                CheckState state = checkedListBox_Result.GetItemCheckState (i);
                if (state == CheckState.Checked)
                {
                    if (globalInspectResult.CryInspectMes.Count > 0)
                    {
                        foreach (var itemCryMes in globalInspectResult.CryInspectMes)
                        {
                            foreach (var itemCryRegion in itemCryMes.list_CryDefectRegion)
                            {
                                if (itemCryRegion.MethorName == lbx_meth.SelectedItem.ToString () && itemCryRegion.Name == globalInspectRegion.RegionName)
                                {
                                    foreach (var itemRegionInfo in itemCryRegion.defectRegionInfos)
                                    {
                                        if (checkedListBox_Result.Items[i].ToString () == itemRegionInfo.Name + "_" + itemRegionInfo.ObjName.ToString ())
                                        {
                                            hWindow_Final_Measurement.DispObj (itemRegionInfo.DefectRegion);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
       
        //检测项右键菜单响应函数
        private void InspectItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool isRegionShow = false;
            string inspectName = "";
            string regionName = "";
            ToolStripMenuItem tsi = (ToolStripMenuItem)sender;
            inspectName = tsi.Text;
            regionName = "all";
            isRegionShow = true;
            //显示对应区域
            if (isRegionShow == true)
            {
                ShowInspectRefRegion (inspectName, regionName);
            }
            return;
        }
        //检测项区域右键菜单响应函数
        private void InspectRegionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool isRegionShow = false;
            string inspectName = "";
            string regionName = "";
            
            ToolStripMenuItem tsi = (ToolStripMenuItem)sender;
            ToolStripItem tsi_Inspect =  tsi.OwnerItem;
            if(tsi_Inspect != null)
            {
                inspectName = tsi_Inspect.Text;
                regionName = tsi.Text;
                isRegionShow = true;
            }
            
            //显示对应区域
            if (isRegionShow == true)
            {
                ShowInspectRefRegion (inspectName, regionName);
            }
            return;
        }
        //显示定义的检测区域
        private void ShowInspectRefRegion(string inspectName, string regionName)
        {           
            try
            {
                if (globalInspectPlat == null)
                    return;

                CowInspectItem inspectItemTmp = null;
                List<MeasureRegion> list_regionTmp = new List<MeasureRegion> ();
                globalInspectPlat.GetInspectItem (inspectName, out inspectItemTmp);
                if (inspectItemTmp != null)
                {
                    if (regionName == "all")
                    {
                        list_regionTmp = inspectItemTmp.regions;
                    }
                    else
                    {
                        MeasureRegion region = inspectItemTmp.GetRegionItem (regionName);
                        if (region != null)
                        {
                            list_regionTmp.Add (region);
                        }
                    }
                }
                hWindow_Final_Measurement.ClearROI ();
                foreach (var item in list_regionTmp)
                {
                    hWindow_Final_Measurement.DispObj (item.MeasurementRegion);
                }
            }
            catch(Exception ex)
            {
                
            }
        }
        private void SelectPic(string PicPath)
        {
            string PicDicPath = Path.GetDirectoryName (PicPath);
            m_CurPicturePath = PicPath;
            int Index = 0;
            string[] FilePathStrs = Directory.GetFiles (PicDicPath);
            this.comboBox_AllImage.Items.Clear ();
            foreach (var filepath in FilePathStrs)
            {
                FileInfo fi = new FileInfo (filepath);
                if (fi.Extension == ".bmp" || fi.Extension == ".hobj" || fi.Extension == ".raw")
                {
                    this.comboBox_AllImage.Items.Add (fi.Name);
                    PicturePath.Add (fi.FullName);
                    PictureName.Add (fi.Name);
                    Index++;
                }
                if (m_CurPicturePath != null && m_CurPicturePath.Equals (filepath))
                {
                    m_PictureIndex = Index - 1;
                }
            }

        }

        //选择图片
        private void SelectPic(int index )
        {
             if(index >= 0 && PicturePath.Count > index  )
            {
                m_PictureIndex = index;
                m_CurPicturePath = PicturePath[index];
                if(ho_Image != null)
                    ho_Image.Dispose ();
                HOperatorSet.ReadImage (out ho_Image, m_CurPicturePath);//读取当做当前图片

                foreach (var item in DispImages)
                {
                    if(item != null)
                        item.Dispose ();    
                }
                DispImages.Clear ();
                DispImages.Add (ho_Image);
                hWindow_Final_Measurement.DispImage (ho_Image);//显示当前图片
            }
        }
        //增加图像队列
        private int AddImageList(string path)
        {
            PicturePath.Add (path);
            return PicturePath.Count ;
        }

        private void button_Forward_Click(object sender, EventArgs e)
        {
            if(PicturePath.Count > m_PictureIndex + 1)
            {
                SelectPic (m_PictureIndex + 1);
            }
        }
        private void button_BackWark_Click(object sender, EventArgs e)
        {
            if (PicturePath.Count > m_PictureIndex - 1 && m_PictureIndex - 1 >= 0)
            {
                SelectPic (m_PictureIndex - 1);
            }
        }

        private void button_SystemParam_Click(object sender, EventArgs e)
        {
            if(globalInspectPlat != null)
            {
                SettingParameter SetParamForm = new SettingParameter (SettingParamName.检测系统参数, ref globalInspectPlat);
                SetParamForm.Show ();
            }
        }

        private void comboBox_AllImage_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //不允许拖入图像，即生成窗体时，就需要传入图像和配置文件的路径

                string filepath = PicturePath[comboBox_AllImage.SelectedIndex];
                filepath = filepath.Substring (filepath.LastIndexOf ('\\') + 1);
                //m_CurPicturePath
                m_PictureIndex = comboBox_AllImage.SelectedIndex;

                List<string> imageGroup = new List<string> ();
                for (int i = 0; i < ImageGroups.Count; i++)
                {
                    imageGroup = ImageGroups[i];
                    for (int b = 0; b < imageGroup.Count; b++)
                    {
                        if (filepath == imageGroup[b])
                        {
                            if (comboBox_GroupList.SelectedIndex != i)
                            {
                                comboBox_GroupList.SelectedIndex = i;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show (ex.Message);
            }
        }

        private void comboBox_GroupList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                foreach(var item in DispImages)
                {
                    if (item != null)
                        item.Dispose ();
                }
                DispImages.Clear ();
                listBox_ImageGroup.Items.Clear ();
                int index = comboBox_GroupList.SelectedIndex;
                for (int i = 0; i < ImageGroups[index].Count; i++)
                {
                    listBox_ImageGroup.Items.Add (ImageGroups[index][i]);
                    HObject img = new HObject ();

                    string path = PicturePath[0 + (index * globalInspectPlat.inspectPlatParam.InspectItemNum) + i];
                    string fileExt = path.Substring (path.LastIndexOf ('.'));
                    bool bret = File.Exists (path);
                    if (path.Substring (path.LastIndexOf ('.')) == ".raw")
                    {
                        //读图
                        byte[] bytes = null;
                        int nLength = 0;
                        string errMsg = string.Empty;
                        PublicFuctionMeth.ImageDataOperator.ReadBytes (out bytes, ref nLength, PicturePath[0 + (index * globalInspectPlat.inspectPlatParam.InspectItemNum) + i], out errMsg);
                        img.Dispose ();
                        PublicFuctionMeth.ImageDataOperator.CameraImageConvert (bytes, nLength, 5120, 5120, 1, out img, out errMsg);
                    }
                    else if (path.Substring (path.LastIndexOf ('.')) == ".bmp" || path.Substring (path.LastIndexOf ('.')) == ".hobj")
                    {
                        img.Dispose ();
                        HOperatorSet.ReadImage (out img, path);
                    }

                    DispImages.Add (img);
                }
                listBox_ImageGroup.SelectedIndex = 0;
                if(inspectResults != null)
                {
                    foreach (InspectResult item in inspectResults)
                    {
                        item.DisposeData ();
                    }
                    inspectResults.Clear ();
                    inspectResults = new List<InspectResult> ();
                }
                if(globalInspectResult != null)
                {
                    globalInspectResult.DisposeData ();
                    globalInspectResult = new InspectResult ();
                }
                
                hWindow_Final_Measurement.ClearROI ();
                //cbx_curInspectItem.SelectedIndex = -1;              
            }
            catch (Exception ex)
            {
                MessageBox.Show (ex.ToString ());
            }

        }

        private void listBox_ImageGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            //listview发现点击不同的Item后，事件执行2次 //第一次是取消当前Item选中状态，导致整个ListView的SelectedIndices变为0
            //第二次才将新选中的Item设置为选中状态，SelectedIndices变为1
            //如果不加listview.SelectedIndices.Count>0判断，将导致获取listview.Items[]索引超界的异常
            if (listBox_ImageGroup.SelectedIndices != null && listBox_ImageGroup.SelectedIndices.Count > 0 && listBox_ImageGroup.SelectedIndex >= 0)
            {
                string imgPath;

                //CurrentImagePath = imgPath;
                int index;
                index = listBox_ImageGroup.SelectedIndex;
                ho_Image = DispImages[index];

                imgPath = listBox_ImageGroup.SelectedItem.ToString ();
                m_CurPicturePath = imgPath;
                if (comboBox_AllImage.SelectedItem == null && comboBox_AllImage.SelectedItem.ToString () != imgPath)
                {
                    comboBox_AllImage.SelectedItem = imgPath;
                }

                foreach (var item in globalInspectPlat.InspectItems)
                {
                    if (item.inspectItemParam.ImageIndex == listBox_ImageGroup.SelectedIndex)
                    {
                        cbx_curInspectItem.SelectedItem = item.InspectItemName;
                        break;
                    }
                }
                //HTuple channel;
                //HOperatorSet.CountChannels (ho_Image, out channel);
                //if (channel == 3)
                //{
                //    ho_ImgRed.Dispose (); ho_ImgGreen.Dispose (); ho_ImgBlue.Dispose (); ho_ImgGray.Dispose ();
                //    RgbToGray (ho_DispImage, out ho_ImgRed, out ho_ImgGreen, out ho_ImgBlue, out ho_ImgGray);
                //    pnl_imageTypeShow.Controls.Clear ();

                //    string[] imgTypes = Enum.GetNames (typeof (ImageType));
                //    for (int i = 0; i < imgTypes.Length; i++)
                //    {
                //        RadioButton radioButton = new RadioButton ();
                //        radioButton.Text = imgTypes[i];
                //        radioButton.Width = 50;
                //        radioButton.Location = new Point (10 + radioButton.Width * i, 10);
                //        if (imgTypes[i] == ImageType.原图.ToString ())//默认显示原图
                //        {
                //            radioButton.Checked = true;
                //        }
                //        radioButton.CheckedChanged += imageType_CheckedChanged;
                //        pnl_imageTypeShow.Controls.Add (radioButton);
                //    }
                //}
                hWindow_Final_Measurement.DispImage (ho_Image);

                //ho_DispImgChannel = ho_DispImage;
            }
        }
    }
}
