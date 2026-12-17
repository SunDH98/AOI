using System.Windows.Forms;

namespace D_AOISystem
{
    partial class MainForm
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.toolStrip_MainStrip = new System.Windows.Forms.ToolStrip();
            this.tsbtn_Init = new System.Windows.Forms.ToolStripButton();
            this.tsbtn_start = new System.Windows.Forms.ToolStripButton();
            this.tsbtn_pause = new System.Windows.Forms.ToolStripButton();
            this.tsbtn_stop = new System.Windows.Forms.ToolStripButton();
            this.tsbtn_proReset = new System.Windows.Forms.ToolStripButton();
            this.tsbtn_AutoOrManl = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtn_config = new System.Windows.Forms.ToolStripButton();
            this.tsbtn_solutions = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton_MapEditor = new System.Windows.Forms.ToolStripButton();
            this.tsbtn_account = new System.Windows.Forms.ToolStripButton();
            this.tsbtn_Inspection = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.tsbtn_exitSystem = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton_Lic = new System.Windows.Forms.ToolStripButton();
            this.tabControl_MainTab = new System.Windows.Forms.TabControl();
            this.tabPage_Flow = new System.Windows.Forms.TabPage();
            this.tabPage_WaferStatue = new System.Windows.Forms.TabPage();
            this.waferStatueForm1 = new D_AOISystem.SummaryOfResult.WaferStatueForm();
            this.tabPage_inspectedWafer = new System.Windows.Forms.TabPage();
            this.tabPage_ImageDisp = new System.Windows.Forms.TabPage();
            this.tabPage_Mapping = new System.Windows.Forms.TabPage();
            this.tabPage_FontMap = new System.Windows.Forms.TabPage();
            this.tabPage_BackMap = new System.Windows.Forms.TabPage();
            this.tabPage_AutoRun = new System.Windows.Forms.TabPage();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.dscriptPlus1 = new DScriptPlus.DscriptPlus();
            this.robotControl1 = new MainFlow.RobotControl();
            this.button20 = new System.Windows.Forms.Button();
            this.flowControl1 = new Flow_Control_UC.FlowControl();
            this.tabControl_SubTab = new System.Windows.Forms.TabControl();
            this.tabPage_Result = new System.Windows.Forms.TabPage();
            this.logForm1 = new LogNetD.LogForm();
            this.tabPage_MoveControl = new System.Windows.Forms.TabPage();
            this.tabPage_LIghtControl = new System.Windows.Forms.TabPage();
            this.tabPage_Recipe = new System.Windows.Forms.TabPage();
            this.tabPage_easyOpera = new System.Windows.Forms.TabPage();
            this.btn_secsGem = new System.Windows.Forms.Button();
            this.gbx_fuction = new System.Windows.Forms.GroupBox();
            this.btn_OCRStation = new System.Windows.Forms.Button();
            this.btn_lensAdapterManager = new System.Windows.Forms.Button();
            this.btn_subStation = new System.Windows.Forms.Button();
            this.btn_aligner = new System.Windows.Forms.Button();
            this.btn_preScan = new System.Windows.Forms.Button();
            this.btn_focusCheck = new System.Windows.Forms.Button();
            this.btn_lightMonitor = new System.Windows.Forms.Button();
            this.btn_recipeTran = new System.Windows.Forms.Button();
            this.gbx_moreFuction = new System.Windows.Forms.GroupBox();
            this.btn_waferAlignTest = new System.Windows.Forms.Button();
            this.button_singalMeasure = new System.Windows.Forms.Button();
            this.txt_DegreeRate = new System.Windows.Forms.TextBox();
            this.button22 = new System.Windows.Forms.Button();
            this.cbx_more = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cbx_CryEro = new System.Windows.Forms.CheckBox();
            this.btn_drawHelper = new System.Windows.Forms.Button();
            this.txt_cassetID = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btn_OpeningWaferAlignTestForm = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.txt_waferID = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.button5 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.button_GenOriMap = new System.Windows.Forms.Button();
            this.nud_delayTime = new System.Windows.Forms.NumericUpDown();
            this.nud_testNum = new System.Windows.Forms.NumericUpDown();
            this.button18 = new System.Windows.Forms.Button();
            this.button17 = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.button12 = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel_UpdatePos = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel_Performance = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslbl_communicationState = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslbl_controlState = new System.Windows.Forms.ToolStripStatusLabel();
            this.folderBrowserShow1 = new DTools.FolderBrowserShow();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.loginM1 = new LoginManage.LoginM();
            this.toolStrip_MainStrip.SuspendLayout();
            this.tabControl_MainTab.SuspendLayout();
            this.tabPage_WaferStatue.SuspendLayout();
            this.tabPage_AutoRun.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tabControl_SubTab.SuspendLayout();
            this.tabPage_Result.SuspendLayout();
            this.tabPage_easyOpera.SuspendLayout();
            this.gbx_fuction.SuspendLayout();
            this.gbx_moreFuction.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_delayTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_testNum)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip_MainStrip
            // 
            this.toolStrip_MainStrip.BackColor = System.Drawing.Color.DarkGray;
            this.toolStrip_MainStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip_MainStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtn_Init,
            this.tsbtn_start,
            this.tsbtn_pause,
            this.tsbtn_stop,
            this.tsbtn_proReset,
            this.tsbtn_AutoOrManl,
            this.toolStripSeparator1,
            this.tsbtn_config,
            this.tsbtn_solutions,
            this.toolStripButton_MapEditor,
            this.tsbtn_account,
            this.tsbtn_Inspection,
            this.toolStripSeparator2,
            this.toolStripSeparator3,
            this.toolStripButton1,
            this.tsbtn_exitSystem,
            this.toolStripButton_Lic});
            this.toolStrip_MainStrip.Location = new System.Drawing.Point(0, 0);
            this.toolStrip_MainStrip.Name = "toolStrip_MainStrip";
            this.toolStrip_MainStrip.Padding = new System.Windows.Forms.Padding(0, 0, 2, 0);
            this.toolStrip_MainStrip.Size = new System.Drawing.Size(1443, 103);
            this.toolStrip_MainStrip.TabIndex = 0;
            this.toolStrip_MainStrip.Text = "toolStrip1";
            this.toolStrip_MainStrip.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.toolStrip_MainStrip_ItemClicked);
            // 
            // tsbtn_Init
            // 
            this.tsbtn_Init.AutoSize = false;
            this.tsbtn_Init.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tsbtn_Init.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_Init.Image")));
            this.tsbtn_Init.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.tsbtn_Init.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtn_Init.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_Init.Name = "tsbtn_Init";
            this.tsbtn_Init.Size = new System.Drawing.Size(70, 100);
            this.tsbtn_Init.Text = "初始化";
            this.tsbtn_Init.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tsbtn_Init.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbtn_Init.Click += new System.EventHandler(this.toolStripButton_Init_Click);
            // 
            // tsbtn_start
            // 
            this.tsbtn_start.AutoSize = false;
            this.tsbtn_start.Enabled = false;
            this.tsbtn_start.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tsbtn_start.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_start.Image")));
            this.tsbtn_start.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.tsbtn_start.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtn_start.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_start.Name = "tsbtn_start";
            this.tsbtn_start.Size = new System.Drawing.Size(70, 100);
            this.tsbtn_start.Text = "运转";
            this.tsbtn_start.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tsbtn_start.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbtn_start.Click += new System.EventHandler(this.tsbtn_start_Click);
            // 
            // tsbtn_pause
            // 
            this.tsbtn_pause.AutoSize = false;
            this.tsbtn_pause.Enabled = false;
            this.tsbtn_pause.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tsbtn_pause.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_pause.Image")));
            this.tsbtn_pause.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.tsbtn_pause.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtn_pause.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_pause.Name = "tsbtn_pause";
            this.tsbtn_pause.Size = new System.Drawing.Size(70, 100);
            this.tsbtn_pause.Text = "暂停";
            this.tsbtn_pause.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tsbtn_pause.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbtn_pause.Click += new System.EventHandler(this.tsbtn_stop_Click);
            // 
            // tsbtn_stop
            // 
            this.tsbtn_stop.AutoSize = false;
            this.tsbtn_stop.Enabled = false;
            this.tsbtn_stop.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tsbtn_stop.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_stop.Image")));
            this.tsbtn_stop.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.tsbtn_stop.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtn_stop.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_stop.Name = "tsbtn_stop";
            this.tsbtn_stop.Size = new System.Drawing.Size(70, 100);
            this.tsbtn_stop.Text = "停止";
            this.tsbtn_stop.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tsbtn_stop.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbtn_stop.Click += new System.EventHandler(this.tsbtn_stop_Click_1);
            // 
            // tsbtn_proReset
            // 
            this.tsbtn_proReset.AutoSize = false;
            this.tsbtn_proReset.Enabled = false;
            this.tsbtn_proReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tsbtn_proReset.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_proReset.Image")));
            this.tsbtn_proReset.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.tsbtn_proReset.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtn_proReset.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_proReset.Name = "tsbtn_proReset";
            this.tsbtn_proReset.Size = new System.Drawing.Size(70, 100);
            this.tsbtn_proReset.Text = "复位";
            this.tsbtn_proReset.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tsbtn_proReset.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbtn_proReset.Click += new System.EventHandler(this.toolStripButton2_Click);
            // 
            // tsbtn_AutoOrManl
            // 
            this.tsbtn_AutoOrManl.AutoSize = false;
            this.tsbtn_AutoOrManl.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tsbtn_AutoOrManl.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_AutoOrManl.Image")));
            this.tsbtn_AutoOrManl.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.tsbtn_AutoOrManl.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtn_AutoOrManl.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_AutoOrManl.Name = "tsbtn_AutoOrManl";
            this.loginM1.SetPriorityClass(this.tsbtn_AutoOrManl, LoginManage.PriorityEnum.Engineering);
            this.tsbtn_AutoOrManl.Size = new System.Drawing.Size(70, 100);
            this.tsbtn_AutoOrManl.Text = "切手动";
            this.tsbtn_AutoOrManl.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tsbtn_AutoOrManl.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbtn_AutoOrManl.Click += new System.EventHandler(this.tsbtn_AutoOrManl_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 103);
            // 
            // tsbtn_config
            // 
            this.tsbtn_config.AutoSize = false;
            this.tsbtn_config.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tsbtn_config.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_config.Image")));
            this.tsbtn_config.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.tsbtn_config.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtn_config.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_config.Name = "tsbtn_config";
            this.tsbtn_config.Size = new System.Drawing.Size(70, 100);
            this.tsbtn_config.Text = "配置";
            this.tsbtn_config.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tsbtn_config.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbtn_config.Click += new System.EventHandler(this.toolStripButton3_Click);
            // 
            // tsbtn_solutions
            // 
            this.tsbtn_solutions.AutoSize = false;
            this.tsbtn_solutions.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tsbtn_solutions.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_solutions.Image")));
            this.tsbtn_solutions.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.tsbtn_solutions.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtn_solutions.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_solutions.Name = "tsbtn_solutions";
            this.loginM1.SetPriorityClass(this.tsbtn_solutions, LoginManage.PriorityEnum.Engineering);
            this.tsbtn_solutions.Size = new System.Drawing.Size(70, 100);
            this.tsbtn_solutions.Text = "方案管理";
            this.tsbtn_solutions.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tsbtn_solutions.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbtn_solutions.Click += new System.EventHandler(this.toolStripButton4_Click);
            // 
            // toolStripButton_MapEditor
            // 
            this.toolStripButton_MapEditor.AutoSize = false;
            this.toolStripButton_MapEditor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.toolStripButton_MapEditor.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton_MapEditor.Image")));
            this.toolStripButton_MapEditor.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.toolStripButton_MapEditor.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripButton_MapEditor.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton_MapEditor.Name = "toolStripButton_MapEditor";
            this.loginM1.SetPriorityClass(this.toolStripButton_MapEditor, LoginManage.PriorityEnum.Engineering);
            this.toolStripButton_MapEditor.Size = new System.Drawing.Size(70, 100);
            this.toolStripButton_MapEditor.Text = "晶元配置";
            this.toolStripButton_MapEditor.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.toolStripButton_MapEditor.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolStripButton_MapEditor.Click += new System.EventHandler(this.ToolStripButton_MapEditor_Click);
            // 
            // tsbtn_account
            // 
            this.tsbtn_account.AutoSize = false;
            this.tsbtn_account.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tsbtn_account.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_account.Image")));
            this.tsbtn_account.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.tsbtn_account.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtn_account.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_account.Name = "tsbtn_account";
            this.tsbtn_account.Size = new System.Drawing.Size(70, 100);
            this.tsbtn_account.Text = "账号";
            this.tsbtn_account.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tsbtn_account.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbtn_account.Click += new System.EventHandler(this.toolStripButton_Account_Click);
            // 
            // tsbtn_Inspection
            // 
            this.tsbtn_Inspection.AutoSize = false;
            this.tsbtn_Inspection.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tsbtn_Inspection.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_Inspection.Image")));
            this.tsbtn_Inspection.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.tsbtn_Inspection.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtn_Inspection.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_Inspection.Name = "tsbtn_Inspection";
            this.loginM1.SetPriorityClass(this.tsbtn_Inspection, LoginManage.PriorityEnum.Engineering);
            this.tsbtn_Inspection.Size = new System.Drawing.Size(70, 100);
            this.tsbtn_Inspection.Text = "算法";
            this.tsbtn_Inspection.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tsbtn_Inspection.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbtn_Inspection.Click += new System.EventHandler(this.toolStripButton_Inspection_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 103);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 103);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.AutoSize = false;
            this.toolStripButton1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.toolStripButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(70, 100);
            this.toolStripButton1.Text = "蜂鸣关";
            this.toolStripButton1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.toolStripButton1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // tsbtn_exitSystem
            // 
            this.tsbtn_exitSystem.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsbtn_exitSystem.AutoSize = false;
            this.tsbtn_exitSystem.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tsbtn_exitSystem.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_exitSystem.Image")));
            this.tsbtn_exitSystem.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.tsbtn_exitSystem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtn_exitSystem.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_exitSystem.Name = "tsbtn_exitSystem";
            this.tsbtn_exitSystem.Size = new System.Drawing.Size(70, 100);
            this.tsbtn_exitSystem.Text = "退出系统";
            this.tsbtn_exitSystem.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tsbtn_exitSystem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbtn_exitSystem.Click += new System.EventHandler(this.tsbtn_exitSystem_Click);
            // 
            // toolStripButton_Lic
            // 
            this.toolStripButton_Lic.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripButton_Lic.AutoSize = false;
            this.toolStripButton_Lic.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.toolStripButton_Lic.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton_Lic.Image")));
            this.toolStripButton_Lic.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.toolStripButton_Lic.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripButton_Lic.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton_Lic.Name = "toolStripButton_Lic";
            this.toolStripButton_Lic.Size = new System.Drawing.Size(70, 100);
            this.toolStripButton_Lic.Text = "注册信息";
            this.toolStripButton_Lic.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.toolStripButton_Lic.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolStripButton_Lic.Click += new System.EventHandler(this.toolStripButton_Lic_Click);
            // 
            // tabControl_MainTab
            // 
            this.tabControl_MainTab.Appearance = System.Windows.Forms.TabAppearance.Buttons;
            this.tabControl_MainTab.Controls.Add(this.tabPage_Flow);
            this.tabControl_MainTab.Controls.Add(this.tabPage_WaferStatue);
            this.tabControl_MainTab.Controls.Add(this.tabPage_inspectedWafer);
            this.tabControl_MainTab.Controls.Add(this.tabPage_ImageDisp);
            this.tabControl_MainTab.Controls.Add(this.tabPage_Mapping);
            this.tabControl_MainTab.Controls.Add(this.tabPage_FontMap);
            this.tabControl_MainTab.Controls.Add(this.tabPage_BackMap);
            this.tabControl_MainTab.Controls.Add(this.tabPage_AutoRun);
            this.tabControl_MainTab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl_MainTab.Location = new System.Drawing.Point(0, 0);
            this.tabControl_MainTab.Margin = new System.Windows.Forms.Padding(0);
            this.tabControl_MainTab.Multiline = true;
            this.tabControl_MainTab.Name = "tabControl_MainTab";
            this.tabControl_MainTab.Padding = new System.Drawing.Point(10, 3);
            this.tabControl_MainTab.SelectedIndex = 0;
            this.tabControl_MainTab.Size = new System.Drawing.Size(1150, 715);
            this.tabControl_MainTab.TabIndex = 0;
            this.tabControl_MainTab.SelectedIndexChanged += new System.EventHandler(this.tabControl_MainTab_SelectedIndexChanged);
            // 
            // tabPage_Flow
            // 
            this.tabPage_Flow.Location = new System.Drawing.Point(4, 25);
            this.tabPage_Flow.Name = "tabPage_Flow";
            this.tabPage_Flow.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_Flow.Size = new System.Drawing.Size(1142, 686);
            this.tabPage_Flow.TabIndex = 12;
            this.tabPage_Flow.Text = "流程管理";
            this.tabPage_Flow.UseVisualStyleBackColor = true;
            // 
            // tabPage_WaferStatue
            // 
            this.tabPage_WaferStatue.Controls.Add(this.waferStatueForm1);
            this.tabPage_WaferStatue.Location = new System.Drawing.Point(4, 25);
            this.tabPage_WaferStatue.Name = "tabPage_WaferStatue";
            this.tabPage_WaferStatue.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_WaferStatue.Size = new System.Drawing.Size(1142, 687);
            this.tabPage_WaferStatue.TabIndex = 9;
            this.tabPage_WaferStatue.Text = "料片状态";
            this.tabPage_WaferStatue.UseVisualStyleBackColor = true;
            // 
            // waferStatueForm1
            // 
            this.waferStatueForm1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.waferStatueForm1.Location = new System.Drawing.Point(3, 3);
            this.waferStatueForm1.Margin = new System.Windows.Forms.Padding(4);
            this.waferStatueForm1.Name = "waferStatueForm1";
            this.waferStatueForm1.Size = new System.Drawing.Size(1136, 681);
            this.waferStatueForm1.TabIndex = 0;
            // 
            // tabPage_inspectedWafer
            // 
            this.tabPage_inspectedWafer.Location = new System.Drawing.Point(4, 25);
            this.tabPage_inspectedWafer.Name = "tabPage_inspectedWafer";
            this.tabPage_inspectedWafer.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_inspectedWafer.Size = new System.Drawing.Size(1142, 687);
            this.tabPage_inspectedWafer.TabIndex = 13;
            this.tabPage_inspectedWafer.Text = "完成料片";
            this.tabPage_inspectedWafer.UseVisualStyleBackColor = true;
            // 
            // tabPage_ImageDisp
            // 
            this.tabPage_ImageDisp.Location = new System.Drawing.Point(4, 25);
            this.tabPage_ImageDisp.Margin = new System.Windows.Forms.Padding(0);
            this.tabPage_ImageDisp.Name = "tabPage_ImageDisp";
            this.tabPage_ImageDisp.Size = new System.Drawing.Size(1142, 687);
            this.tabPage_ImageDisp.TabIndex = 0;
            this.tabPage_ImageDisp.Text = "图片显示";
            this.tabPage_ImageDisp.UseVisualStyleBackColor = true;
            // 
            // tabPage_Mapping
            // 
            this.tabPage_Mapping.Location = new System.Drawing.Point(4, 25);
            this.tabPage_Mapping.Margin = new System.Windows.Forms.Padding(0);
            this.tabPage_Mapping.Name = "tabPage_Mapping";
            this.tabPage_Mapping.Size = new System.Drawing.Size(1142, 687);
            this.tabPage_Mapping.TabIndex = 1;
            this.tabPage_Mapping.Text = "Map图";
            this.tabPage_Mapping.UseVisualStyleBackColor = true;
            // 
            // tabPage_FontMap
            // 
            this.tabPage_FontMap.Location = new System.Drawing.Point(4, 25);
            this.tabPage_FontMap.Name = "tabPage_FontMap";
            this.tabPage_FontMap.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_FontMap.Size = new System.Drawing.Size(1142, 687);
            this.tabPage_FontMap.TabIndex = 14;
            this.tabPage_FontMap.Text = "正面Map";
            this.tabPage_FontMap.UseVisualStyleBackColor = true;
            // 
            // tabPage_BackMap
            // 
            this.tabPage_BackMap.Location = new System.Drawing.Point(4, 25);
            this.tabPage_BackMap.Name = "tabPage_BackMap";
            this.tabPage_BackMap.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_BackMap.Size = new System.Drawing.Size(1142, 687);
            this.tabPage_BackMap.TabIndex = 15;
            this.tabPage_BackMap.Text = "背面Map";
            this.tabPage_BackMap.UseVisualStyleBackColor = true;
            // 
            // tabPage_AutoRun
            // 
            this.tabPage_AutoRun.Controls.Add(this.splitContainer1);
            this.tabPage_AutoRun.Location = new System.Drawing.Point(4, 25);
            this.tabPage_AutoRun.Name = "tabPage_AutoRun";
            this.tabPage_AutoRun.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_AutoRun.Size = new System.Drawing.Size(1142, 687);
            this.tabPage_AutoRun.TabIndex = 5;
            this.tabPage_AutoRun.Text = "自动运行";
            this.tabPage_AutoRun.UseVisualStyleBackColor = true;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer1.Location = new System.Drawing.Point(3, 3);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.dscriptPlus1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.robotControl1);
            this.splitContainer1.Panel2.Controls.Add(this.button20);
            this.splitContainer1.Panel2.Controls.Add(this.flowControl1);
            this.splitContainer1.Size = new System.Drawing.Size(1136, 681);
            this.splitContainer1.SplitterDistance = 842;
            this.splitContainer1.TabIndex = 1;
            // 
            // dscriptPlus1
            // 
            this.dscriptPlus1.AllowDrop = true;
            this.dscriptPlus1.AutoCompleteHeight = 50;
            this.dscriptPlus1.AutoCompleteWidth = 50;
            this.dscriptPlus1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dscriptPlus1.Location = new System.Drawing.Point(0, 0);
            this.dscriptPlus1.Margin = new System.Windows.Forms.Padding(4);
            this.dscriptPlus1.Name = "dscriptPlus1";
            this.loginM1.SetPriorityClass(this.dscriptPlus1, LoginManage.PriorityEnum.Manager);
            this.dscriptPlus1.ScriptCompiled = null;
            this.dscriptPlus1.ScriptText = resources.GetString("dscriptPlus1.ScriptText");
            this.dscriptPlus1.Size = new System.Drawing.Size(842, 681);
            this.dscriptPlus1.StationName = "第一";
            this.dscriptPlus1.TabIndex = 1;
            // 
            // robotControl1
            // 
            this.robotControl1.axisType = MainFlow.AxisType.R1;
            this.robotControl1.cstNo = 1;
            this.robotControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.robotControl1.Location = new System.Drawing.Point(0, 325);
            this.robotControl1.Margin = new System.Windows.Forms.Padding(4);
            this.robotControl1.Name = "robotControl1";
            this.loginM1.SetPriorityClass(this.robotControl1, LoginManage.PriorityEnum.Engineering);
            this.robotControl1.robotType = MainFlow.RobotType.下手臂;
            this.robotControl1.Size = new System.Drawing.Size(290, 356);
            this.robotControl1.TabIndex = 4;
            this.robotControl1.waferNo = 1;
            this.robotControl1.waferSize = 4;
            this.robotControl1.workPoint = MainFlow.RobotWorkPoint.四寸镭刻码位;
            // 
            // button20
            // 
            this.button20.Dock = System.Windows.Forms.DockStyle.Top;
            this.button20.Location = new System.Drawing.Point(0, 290);
            this.button20.Name = "button20";
            this.button20.Size = new System.Drawing.Size(290, 35);
            this.button20.TabIndex = 3;
            this.button20.Text = "清除报警";
            this.button20.UseVisualStyleBackColor = true;
            this.button20.Click += new System.EventHandler(this.button20_Click_1);
            // 
            // flowControl1
            // 
            this.flowControl1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowControl1.ID = 0;
            this.flowControl1.IsAuto = false;
            this.flowControl1.IsStart = false;
            this.flowControl1.Location = new System.Drawing.Point(0, 0);
            this.flowControl1.Margin = new System.Windows.Forms.Padding(4);
            this.flowControl1.Name = "flowControl1";
            this.loginM1.SetPriorityClass(this.flowControl1, LoginManage.PriorityEnum.Manager);
            this.flowControl1.Size = new System.Drawing.Size(290, 290);
            this.flowControl1.StationName = "A1   XX工位";
            this.flowControl1.StopImmediately = true;
            this.flowControl1.TabIndex = 1;
            // 
            // tabControl_SubTab
            // 
            this.tabControl_SubTab.Appearance = System.Windows.Forms.TabAppearance.Buttons;
            this.tabControl_SubTab.Controls.Add(this.tabPage_Result);
            this.tabControl_SubTab.Controls.Add(this.tabPage_MoveControl);
            this.tabControl_SubTab.Controls.Add(this.tabPage_LIghtControl);
            this.tabControl_SubTab.Controls.Add(this.tabPage_Recipe);
            this.tabControl_SubTab.Controls.Add(this.tabPage_easyOpera);
            this.tabControl_SubTab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl_SubTab.Location = new System.Drawing.Point(1154, 3);
            this.tabControl_SubTab.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.tabControl_SubTab.Name = "tabControl_SubTab";
            this.tabControl_SubTab.Padding = new System.Drawing.Point(3, 3);
            this.tabControl_SubTab.SelectedIndex = 0;
            this.tabControl_SubTab.Size = new System.Drawing.Size(289, 716);
            this.tabControl_SubTab.TabIndex = 0;
            this.tabControl_SubTab.SelectedIndexChanged += new System.EventHandler(this.tabControl_SubTab_SelectedIndexChanged);
            // 
            // tabPage_Result
            // 
            this.tabPage_Result.Controls.Add(this.logForm1);
            this.tabPage_Result.Location = new System.Drawing.Point(4, 25);
            this.tabPage_Result.Margin = new System.Windows.Forms.Padding(0);
            this.tabPage_Result.Name = "tabPage_Result";
            this.tabPage_Result.Size = new System.Drawing.Size(281, 687);
            this.tabPage_Result.TabIndex = 0;
            this.tabPage_Result.Text = "日志";
            this.tabPage_Result.UseVisualStyleBackColor = true;
            // 
            // logForm1
            // 
            this.logForm1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.logForm1.font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.logForm1.ItemHeight = 17;
            this.logForm1.Location = new System.Drawing.Point(0, 0);
            this.logForm1.Margin = new System.Windows.Forms.Padding(0);
            this.logForm1.Name = "logForm1";
            this.logForm1.Size = new System.Drawing.Size(281, 687);
            this.logForm1.TabIndex = 0;
            // 
            // tabPage_MoveControl
            // 
            this.tabPage_MoveControl.Location = new System.Drawing.Point(4, 25);
            this.tabPage_MoveControl.Margin = new System.Windows.Forms.Padding(0);
            this.tabPage_MoveControl.Name = "tabPage_MoveControl";
            this.tabPage_MoveControl.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_MoveControl.Size = new System.Drawing.Size(281, 688);
            this.tabPage_MoveControl.TabIndex = 1;
            this.tabPage_MoveControl.Text = "运动控制";
            this.tabPage_MoveControl.UseVisualStyleBackColor = true;
            // 
            // tabPage_LIghtControl
            // 
            this.tabPage_LIghtControl.Location = new System.Drawing.Point(4, 25);
            this.tabPage_LIghtControl.Margin = new System.Windows.Forms.Padding(0);
            this.tabPage_LIghtControl.Name = "tabPage_LIghtControl";
            this.tabPage_LIghtControl.Padding = new System.Windows.Forms.Padding(3);
            this.loginM1.SetPriorityClass(this.tabPage_LIghtControl, LoginManage.PriorityEnum.Engineering);
            this.tabPage_LIghtControl.Size = new System.Drawing.Size(281, 688);
            this.tabPage_LIghtControl.TabIndex = 2;
            this.tabPage_LIghtControl.Text = "光控设置";
            this.tabPage_LIghtControl.UseVisualStyleBackColor = true;
            // 
            // tabPage_Recipe
            // 
            this.tabPage_Recipe.Location = new System.Drawing.Point(4, 25);
            this.tabPage_Recipe.Name = "tabPage_Recipe";
            this.tabPage_Recipe.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_Recipe.Size = new System.Drawing.Size(281, 688);
            this.tabPage_Recipe.TabIndex = 5;
            this.tabPage_Recipe.Text = "配方管理";
            this.tabPage_Recipe.UseVisualStyleBackColor = true;
            // 
            // tabPage_easyOpera
            // 
            this.tabPage_easyOpera.Controls.Add(this.btn_secsGem);
            this.tabPage_easyOpera.Controls.Add(this.gbx_fuction);
            this.tabPage_easyOpera.Controls.Add(this.btn_lightMonitor);
            this.tabPage_easyOpera.Controls.Add(this.btn_recipeTran);
            this.tabPage_easyOpera.Controls.Add(this.gbx_moreFuction);
            this.tabPage_easyOpera.Controls.Add(this.cbx_more);
            this.tabPage_easyOpera.Controls.Add(this.groupBox1);
            this.tabPage_easyOpera.Controls.Add(this.txt_cassetID);
            this.tabPage_easyOpera.Controls.Add(this.label4);
            this.tabPage_easyOpera.Controls.Add(this.btn_OpeningWaferAlignTestForm);
            this.tabPage_easyOpera.Controls.Add(this.button2);
            this.tabPage_easyOpera.Controls.Add(this.txt_waferID);
            this.tabPage_easyOpera.Controls.Add(this.label3);
            this.tabPage_easyOpera.Controls.Add(this.button5);
            this.tabPage_easyOpera.Controls.Add(this.label2);
            this.tabPage_easyOpera.Controls.Add(this.label1);
            this.tabPage_easyOpera.Controls.Add(this.button_GenOriMap);
            this.tabPage_easyOpera.Controls.Add(this.nud_delayTime);
            this.tabPage_easyOpera.Controls.Add(this.nud_testNum);
            this.tabPage_easyOpera.Controls.Add(this.button18);
            this.tabPage_easyOpera.Controls.Add(this.button17);
            this.tabPage_easyOpera.Controls.Add(this.comboBox1);
            this.tabPage_easyOpera.Controls.Add(this.button12);
            this.tabPage_easyOpera.Location = new System.Drawing.Point(4, 25);
            this.tabPage_easyOpera.Name = "tabPage_easyOpera";
            this.tabPage_easyOpera.Padding = new System.Windows.Forms.Padding(3);
            this.loginM1.SetPriorityClass(this.tabPage_easyOpera, LoginManage.PriorityEnum.Engineering);
            this.tabPage_easyOpera.Size = new System.Drawing.Size(281, 688);
            this.tabPage_easyOpera.TabIndex = 4;
            this.tabPage_easyOpera.Text = "快捷操作";
            this.tabPage_easyOpera.UseVisualStyleBackColor = true;
            // 
            // btn_secsGem
            // 
            this.btn_secsGem.Location = new System.Drawing.Point(108, 66);
            this.btn_secsGem.Name = "btn_secsGem";
            this.loginM1.SetPriorityClass(this.btn_secsGem, LoginManage.PriorityEnum.Engineering);
            this.btn_secsGem.Size = new System.Drawing.Size(86, 23);
            this.btn_secsGem.TabIndex = 58;
            this.btn_secsGem.Text = "SECSGEM";
            this.btn_secsGem.UseVisualStyleBackColor = true;
            this.btn_secsGem.Click += new System.EventHandler(this.btn_secsGem_Click);
            // 
            // gbx_fuction
            // 
            this.gbx_fuction.Controls.Add(this.btn_OCRStation);
            this.gbx_fuction.Controls.Add(this.btn_lensAdapterManager);
            this.gbx_fuction.Controls.Add(this.btn_subStation);
            this.gbx_fuction.Controls.Add(this.btn_aligner);
            this.gbx_fuction.Controls.Add(this.btn_preScan);
            this.gbx_fuction.Controls.Add(this.btn_focusCheck);
            this.gbx_fuction.Location = new System.Drawing.Point(9, 123);
            this.gbx_fuction.Name = "gbx_fuction";
            this.gbx_fuction.Size = new System.Drawing.Size(201, 108);
            this.gbx_fuction.TabIndex = 57;
            this.gbx_fuction.TabStop = false;
            this.gbx_fuction.Text = "硬件功能";
            // 
            // btn_OCRStation
            // 
            this.btn_OCRStation.Enabled = false;
            this.btn_OCRStation.Location = new System.Drawing.Point(104, 78);
            this.btn_OCRStation.Name = "btn_OCRStation";
            this.loginM1.SetPriorityClass(this.btn_OCRStation, LoginManage.PriorityEnum.Engineering);
            this.btn_OCRStation.Size = new System.Drawing.Size(93, 23);
            this.btn_OCRStation.TabIndex = 58;
            this.btn_OCRStation.Text = "OCR工位";
            this.btn_OCRStation.UseVisualStyleBackColor = true;
            this.btn_OCRStation.Click += new System.EventHandler(this.btn_OCRStation_Click);
            // 
            // btn_lensAdapterManager
            // 
            this.btn_lensAdapterManager.Enabled = false;
            this.btn_lensAdapterManager.Location = new System.Drawing.Point(3, 78);
            this.btn_lensAdapterManager.Name = "btn_lensAdapterManager";
            this.loginM1.SetPriorityClass(this.btn_lensAdapterManager, LoginManage.PriorityEnum.Engineering);
            this.btn_lensAdapterManager.Size = new System.Drawing.Size(93, 23);
            this.btn_lensAdapterManager.TabIndex = 57;
            this.btn_lensAdapterManager.Text = "物镜切换器管理";
            this.btn_lensAdapterManager.UseVisualStyleBackColor = true;
            this.btn_lensAdapterManager.Click += new System.EventHandler(this.btn_lensAdapterManager_Click);
            // 
            // btn_subStation
            // 
            this.btn_subStation.Enabled = false;
            this.btn_subStation.Location = new System.Drawing.Point(104, 49);
            this.btn_subStation.Name = "btn_subStation";
            this.loginM1.SetPriorityClass(this.btn_subStation, LoginManage.PriorityEnum.Engineering);
            this.btn_subStation.Size = new System.Drawing.Size(93, 23);
            this.btn_subStation.TabIndex = 55;
            this.btn_subStation.Text = "复检工位配置";
            this.btn_subStation.UseVisualStyleBackColor = true;
            this.btn_subStation.Click += new System.EventHandler(this.subStation_Click);
            // 
            // btn_aligner
            // 
            this.btn_aligner.Location = new System.Drawing.Point(3, 21);
            this.btn_aligner.Name = "btn_aligner";
            this.loginM1.SetPriorityClass(this.btn_aligner, LoginManage.PriorityEnum.Engineering);
            this.btn_aligner.Size = new System.Drawing.Size(92, 23);
            this.btn_aligner.TabIndex = 56;
            this.btn_aligner.Text = "巡边器";
            this.btn_aligner.UseVisualStyleBackColor = true;
            this.btn_aligner.Click += new System.EventHandler(this.btn_aligner_Click);
            // 
            // btn_preScan
            // 
            this.btn_preScan.Location = new System.Drawing.Point(104, 20);
            this.btn_preScan.Name = "btn_preScan";
            this.loginM1.SetPriorityClass(this.btn_preScan, LoginManage.PriorityEnum.Engineering);
            this.btn_preScan.Size = new System.Drawing.Size(93, 23);
            this.btn_preScan.TabIndex = 49;
            this.btn_preScan.Text = "预扫工位";
            this.btn_preScan.UseVisualStyleBackColor = true;
            this.btn_preScan.Visible = false;
            this.btn_preScan.Click += new System.EventHandler(this.btn_preScan_Click);
            // 
            // btn_focusCheck
            // 
            this.btn_focusCheck.Enabled = false;
            this.btn_focusCheck.Location = new System.Drawing.Point(3, 49);
            this.btn_focusCheck.Name = "btn_focusCheck";
            this.loginM1.SetPriorityClass(this.btn_focusCheck, LoginManage.PriorityEnum.Engineering);
            this.btn_focusCheck.Size = new System.Drawing.Size(92, 23);
            this.btn_focusCheck.TabIndex = 14;
            this.btn_focusCheck.Text = "焦距检测";
            this.btn_focusCheck.UseVisualStyleBackColor = true;
            this.btn_focusCheck.Click += new System.EventHandler(this.button15_Click);
            // 
            // btn_lightMonitor
            // 
            this.btn_lightMonitor.Location = new System.Drawing.Point(108, 94);
            this.btn_lightMonitor.Name = "btn_lightMonitor";
            this.loginM1.SetPriorityClass(this.btn_lightMonitor, LoginManage.PriorityEnum.Engineering);
            this.btn_lightMonitor.Size = new System.Drawing.Size(86, 23);
            this.btn_lightMonitor.TabIndex = 48;
            this.btn_lightMonitor.Text = "光源监控";
            this.btn_lightMonitor.UseVisualStyleBackColor = true;
            this.btn_lightMonitor.Click += new System.EventHandler(this.btn_lightMonitor_Click);
            // 
            // btn_recipeTran
            // 
            this.btn_recipeTran.Location = new System.Drawing.Point(11, 95);
            this.btn_recipeTran.Name = "btn_recipeTran";
            this.loginM1.SetPriorityClass(this.btn_recipeTran, LoginManage.PriorityEnum.Engineering);
            this.btn_recipeTran.Size = new System.Drawing.Size(86, 23);
            this.btn_recipeTran.TabIndex = 54;
            this.btn_recipeTran.Text = "算法分析参数转化";
            this.btn_recipeTran.UseVisualStyleBackColor = true;
            this.btn_recipeTran.Click += new System.EventHandler(this.btn_recipeTran_Click);
            // 
            // gbx_moreFuction
            // 
            this.gbx_moreFuction.Controls.Add(this.btn_waferAlignTest);
            this.gbx_moreFuction.Controls.Add(this.button_singalMeasure);
            this.gbx_moreFuction.Controls.Add(this.txt_DegreeRate);
            this.gbx_moreFuction.Controls.Add(this.button22);
            this.gbx_moreFuction.Location = new System.Drawing.Point(16, 542);
            this.gbx_moreFuction.Name = "gbx_moreFuction";
            this.gbx_moreFuction.Size = new System.Drawing.Size(264, 100);
            this.gbx_moreFuction.TabIndex = 53;
            this.gbx_moreFuction.TabStop = false;
            this.gbx_moreFuction.Text = "更多功能";
            this.gbx_moreFuction.Visible = false;
            // 
            // btn_waferAlignTest
            // 
            this.btn_waferAlignTest.Location = new System.Drawing.Point(90, 20);
            this.btn_waferAlignTest.Name = "btn_waferAlignTest";
            this.loginM1.SetPriorityClass(this.btn_waferAlignTest, LoginManage.PriorityEnum.Manager);
            this.btn_waferAlignTest.Size = new System.Drawing.Size(80, 23);
            this.btn_waferAlignTest.TabIndex = 39;
            this.btn_waferAlignTest.Text = "平边测试";
            this.btn_waferAlignTest.UseVisualStyleBackColor = true;
            this.btn_waferAlignTest.Click += new System.EventHandler(this.Btn_waferAlignTest_Click);
            // 
            // button_singalMeasure
            // 
            this.button_singalMeasure.Location = new System.Drawing.Point(9, 20);
            this.button_singalMeasure.Name = "button_singalMeasure";
            this.loginM1.SetPriorityClass(this.button_singalMeasure, LoginManage.PriorityEnum.Manager);
            this.button_singalMeasure.Size = new System.Drawing.Size(79, 23);
            this.button_singalMeasure.TabIndex = 21;
            this.button_singalMeasure.Text = "单次量测";
            this.button_singalMeasure.UseVisualStyleBackColor = true;
            this.button_singalMeasure.Click += new System.EventHandler(this.button_singalMeasure_Click);
            // 
            // txt_DegreeRate
            // 
            this.txt_DegreeRate.Location = new System.Drawing.Point(90, 48);
            this.txt_DegreeRate.Name = "txt_DegreeRate";
            this.loginM1.SetPriorityClass(this.txt_DegreeRate, LoginManage.PriorityEnum.Manager);
            this.txt_DegreeRate.Size = new System.Drawing.Size(162, 21);
            this.txt_DegreeRate.TabIndex = 36;
            // 
            // button22
            // 
            this.button22.Location = new System.Drawing.Point(9, 49);
            this.button22.Name = "button22";
            this.loginM1.SetPriorityClass(this.button22, LoginManage.PriorityEnum.Manager);
            this.button22.Size = new System.Drawing.Size(79, 23);
            this.button22.TabIndex = 35;
            this.button22.Text = "计算角度比";
            this.button22.UseVisualStyleBackColor = true;
            this.button22.Click += new System.EventHandler(this.Button22_Click);
            // 
            // cbx_more
            // 
            this.cbx_more.AutoSize = true;
            this.cbx_more.Location = new System.Drawing.Point(24, 519);
            this.cbx_more.Name = "cbx_more";
            this.cbx_more.Size = new System.Drawing.Size(72, 16);
            this.cbx_more.TabIndex = 52;
            this.cbx_more.Text = "更多功能";
            this.cbx_more.UseVisualStyleBackColor = true;
            this.cbx_more.Visible = false;
            this.cbx_more.CheckedChanged += new System.EventHandler(this.cbx_more_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cbx_CryEro);
            this.groupBox1.Controls.Add(this.btn_drawHelper);
            this.groupBox1.Location = new System.Drawing.Point(17, 285);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(268, 115);
            this.groupBox1.TabIndex = 51;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "主动功能设置(下方指定片号ID才实现)";
            this.groupBox1.Visible = false;
            // 
            // cbx_CryEro
            // 
            this.cbx_CryEro.AutoSize = true;
            this.cbx_CryEro.Location = new System.Drawing.Point(7, 19);
            this.cbx_CryEro.Margin = new System.Windows.Forms.Padding(2);
            this.cbx_CryEro.Name = "cbx_CryEro";
            this.cbx_CryEro.Size = new System.Drawing.Size(96, 16);
            this.cbx_CryEro.TabIndex = 0;
            this.cbx_CryEro.Text = "晶圆结果内缩";
            this.cbx_CryEro.UseVisualStyleBackColor = true;
            this.cbx_CryEro.Visible = false;
            // 
            // btn_drawHelper
            // 
            this.btn_drawHelper.Location = new System.Drawing.Point(8, 40);
            this.btn_drawHelper.Name = "btn_drawHelper";
            this.loginM1.SetPriorityClass(this.btn_drawHelper, LoginManage.PriorityEnum.Manager);
            this.btn_drawHelper.Size = new System.Drawing.Size(86, 23);
            this.btn_drawHelper.TabIndex = 44;
            this.btn_drawHelper.Text = "画图助手";
            this.btn_drawHelper.UseVisualStyleBackColor = true;
            this.btn_drawHelper.Visible = false;
            this.btn_drawHelper.Click += new System.EventHandler(this.btn_drawHelper_Click);
            // 
            // txt_cassetID
            // 
            this.txt_cassetID.Location = new System.Drawing.Point(117, 406);
            this.txt_cassetID.Name = "txt_cassetID";
            this.txt_cassetID.Size = new System.Drawing.Size(167, 21);
            this.txt_cassetID.TabIndex = 47;
            this.txt_cassetID.Text = "DefaultCasset";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(61, 413);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 12);
            this.label4.TabIndex = 46;
            this.label4.Text = "批号:";
            // 
            // btn_OpeningWaferAlignTestForm
            // 
            this.btn_OpeningWaferAlignTestForm.Location = new System.Drawing.Point(11, 37);
            this.btn_OpeningWaferAlignTestForm.Name = "btn_OpeningWaferAlignTestForm";
            this.loginM1.SetPriorityClass(this.btn_OpeningWaferAlignTestForm, LoginManage.PriorityEnum.Manager);
            this.btn_OpeningWaferAlignTestForm.Size = new System.Drawing.Size(86, 23);
            this.btn_OpeningWaferAlignTestForm.TabIndex = 43;
            this.btn_OpeningWaferAlignTestForm.Text = "平边测试窗体";
            this.btn_OpeningWaferAlignTestForm.UseVisualStyleBackColor = true;
            this.btn_OpeningWaferAlignTestForm.Click += new System.EventHandler(this.btn_OpeningWaferAlignTestForm_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(108, 37);
            this.button2.Name = "button2";
            this.loginM1.SetPriorityClass(this.button2, LoginManage.PriorityEnum.Manager);
            this.button2.Size = new System.Drawing.Size(86, 23);
            this.button2.TabIndex = 42;
            this.button2.Text = "配方新建助手";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // txt_waferID
            // 
            this.txt_waferID.Location = new System.Drawing.Point(116, 432);
            this.txt_waferID.Name = "txt_waferID";
            this.txt_waferID.Size = new System.Drawing.Size(167, 21);
            this.txt_waferID.TabIndex = 41;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(61, 439);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 12);
            this.label3.TabIndex = 40;
            this.label3.Text = "片号:";
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(108, 8);
            this.button5.Name = "button5";
            this.loginM1.SetPriorityClass(this.button5, LoginManage.PriorityEnum.Manager);
            this.button5.Size = new System.Drawing.Size(86, 23);
            this.button5.TabIndex = 38;
            this.button5.Text = "转码配置";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click_1);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(201, 493);
            this.label2.Name = "label2";
            this.loginM1.SetPriorityClass(this.label2, LoginManage.PriorityEnum.Manager);
            this.label2.Size = new System.Drawing.Size(29, 12);
            this.label2.TabIndex = 34;
            this.label2.Text = "延时";
            this.label2.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(111, 493);
            this.label1.Name = "label1";
            this.loginM1.SetPriorityClass(this.label1, LoginManage.PriorityEnum.Manager);
            this.label1.Size = new System.Drawing.Size(29, 12);
            this.label1.TabIndex = 33;
            this.label1.Text = "次数";
            this.label1.Visible = false;
            // 
            // button_GenOriMap
            // 
            this.button_GenOriMap.Location = new System.Drawing.Point(16, 490);
            this.button_GenOriMap.Name = "button_GenOriMap";
            this.loginM1.SetPriorityClass(this.button_GenOriMap, LoginManage.PriorityEnum.Manager);
            this.button_GenOriMap.Size = new System.Drawing.Size(86, 23);
            this.button_GenOriMap.TabIndex = 23;
            this.button_GenOriMap.Text = "生成原始Map";
            this.button_GenOriMap.UseVisualStyleBackColor = true;
            this.button_GenOriMap.Visible = false;
            this.button_GenOriMap.Click += new System.EventHandler(this.button_GenOriMap_Click);
            // 
            // nud_delayTime
            // 
            this.nud_delayTime.Location = new System.Drawing.Point(235, 487);
            this.nud_delayTime.Name = "nud_delayTime";
            this.loginM1.SetPriorityClass(this.nud_delayTime, LoginManage.PriorityEnum.Manager);
            this.nud_delayTime.Size = new System.Drawing.Size(48, 21);
            this.nud_delayTime.TabIndex = 20;
            this.nud_delayTime.Visible = false;
            this.nud_delayTime.ValueChanged += new System.EventHandler(this.nud_delayTime_ValueChanged);
            // 
            // nud_testNum
            // 
            this.nud_testNum.Location = new System.Drawing.Point(146, 487);
            this.nud_testNum.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nud_testNum.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_testNum.Name = "nud_testNum";
            this.loginM1.SetPriorityClass(this.nud_testNum, LoginManage.PriorityEnum.Manager);
            this.nud_testNum.Size = new System.Drawing.Size(48, 21);
            this.nud_testNum.TabIndex = 19;
            this.nud_testNum.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_testNum.Visible = false;
            this.nud_testNum.ValueChanged += new System.EventHandler(this.nud_testNum_ValueChanged);
            // 
            // button18
            // 
            this.button18.Location = new System.Drawing.Point(10, 8);
            this.button18.Name = "button18";
            this.loginM1.SetPriorityClass(this.button18, LoginManage.PriorityEnum.Engineering);
            this.button18.Size = new System.Drawing.Size(87, 23);
            this.button18.TabIndex = 17;
            this.button18.Text = "九点视图";
            this.button18.UseVisualStyleBackColor = true;
            this.button18.Click += new System.EventHandler(this.button18_Click);
            // 
            // button17
            // 
            this.button17.Location = new System.Drawing.Point(11, 66);
            this.button17.Name = "button17";
            this.loginM1.SetPriorityClass(this.button17, LoginManage.PriorityEnum.Engineering);
            this.button17.Size = new System.Drawing.Size(86, 23);
            this.button17.TabIndex = 16;
            this.button17.Text = "查看MAP";
            this.button17.UseVisualStyleBackColor = true;
            this.button17.Click += new System.EventHandler(this.button17_Click);
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "原始Map",
            "正检",
            "量测",
            "正检+量测"});
            this.comboBox1.Location = new System.Drawing.Point(116, 461);
            this.comboBox1.Name = "comboBox1";
            this.loginM1.SetPriorityClass(this.comboBox1, LoginManage.PriorityEnum.Manager);
            this.comboBox1.Size = new System.Drawing.Size(167, 20);
            this.comboBox1.TabIndex = 11;
            // 
            // button12
            // 
            this.button12.Location = new System.Drawing.Point(16, 461);
            this.button12.Name = "button12";
            this.loginM1.SetPriorityClass(this.button12, LoginManage.PriorityEnum.Manager);
            this.button12.Size = new System.Drawing.Size(86, 23);
            this.button12.TabIndex = 10;
            this.button12.Text = "在线测试";
            this.button12.UseVisualStyleBackColor = true;
            this.button12.Click += new System.EventHandler(this.button12_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F);
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel_UpdatePos,
            this.toolStripStatusLabel_Performance,
            this.tsslbl_communicationState,
            this.tsslbl_controlState});
            this.statusStrip1.Location = new System.Drawing.Point(0, 822);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1443, 26);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel_UpdatePos
            // 
            this.toolStripStatusLabel_UpdatePos.Name = "toolStripStatusLabel_UpdatePos";
            this.toolStripStatusLabel_UpdatePos.Size = new System.Drawing.Size(90, 21);
            this.toolStripStatusLabel_UpdatePos.Text = "轴位置更新";
            // 
            // toolStripStatusLabel_Performance
            // 
            this.toolStripStatusLabel_Performance.Name = "toolStripStatusLabel_Performance";
            this.toolStripStatusLabel_Performance.Size = new System.Drawing.Size(42, 21);
            this.toolStripStatusLabel_Performance.Text = "状态";
            // 
            // tsslbl_communicationState
            // 
            this.tsslbl_communicationState.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.tsslbl_communicationState.Name = "tsslbl_communicationState";
            this.tsslbl_communicationState.Size = new System.Drawing.Size(78, 21);
            this.tsslbl_communicationState.Text = "通讯状态:";
            // 
            // tsslbl_controlState
            // 
            this.tsslbl_controlState.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.tsslbl_controlState.Name = "tsslbl_controlState";
            this.tsslbl_controlState.Size = new System.Drawing.Size(78, 21);
            this.tsslbl_controlState.Text = "控制状态:";
            // 
            // folderBrowserShow1
            // 
            this.folderBrowserShow1.DirectoryPath = null;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 80F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel3.Controls.Add(this.tabControl_SubTab, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.tableLayoutPanel4, 0, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(0, 103);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(1443, 719);
            this.tableLayoutPanel3.TabIndex = 3;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 1;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 15F));
            this.tableLayoutPanel4.Controls.Add(this.tabControl_MainTab, 0, 0);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(2, 2);
            this.tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 1;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(1150, 715);
            this.tableLayoutPanel4.TabIndex = 1;
            // 
            // loginM1
            // 
            this.loginM1.IsLoginProtect = true;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1443, 848);
            this.Controls.Add(this.tableLayoutPanel3);
            this.Controls.Add(this.toolStrip_MainStrip);
            this.Controls.Add(this.statusStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.Text = "AOI晶元检测系统";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.toolStrip_MainStrip.ResumeLayout(false);
            this.toolStrip_MainStrip.PerformLayout();
            this.tabControl_MainTab.ResumeLayout(false);
            this.tabPage_WaferStatue.ResumeLayout(false);
            this.tabPage_AutoRun.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tabControl_SubTab.ResumeLayout(false);
            this.tabPage_Result.ResumeLayout(false);
            this.tabPage_easyOpera.ResumeLayout(false);
            this.tabPage_easyOpera.PerformLayout();
            this.gbx_fuction.ResumeLayout(false);
            this.gbx_moreFuction.ResumeLayout(false);
            this.gbx_moreFuction.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_delayTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_testNum)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip_MainStrip;
        private System.Windows.Forms.ToolStripButton tsbtn_AutoOrManl;
        private System.Windows.Forms.ToolStripButton tsbtn_Init;
        private System.Windows.Forms.ToolStripButton tsbtn_start;
        private System.Windows.Forms.ToolStripButton tsbtn_proReset;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tsbtn_account;
        private System.Windows.Forms.ToolStripButton tsbtn_config;
        private System.Windows.Forms.ToolStripButton tsbtn_solutions;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.TabControl tabControl_MainTab;
        private System.Windows.Forms.TabPage tabPage_ImageDisp;
        private System.Windows.Forms.TabPage tabPage_Mapping;
        private System.Windows.Forms.TabControl tabControl_SubTab;
        private System.Windows.Forms.TabPage tabPage_Result;
        private System.Windows.Forms.TabPage tabPage_MoveControl;
        private System.Windows.Forms.TabPage tabPage_LIghtControl;
        private System.Windows.Forms.ToolStripButton tsbtn_Inspection;
        private LogNetD.LogForm logForm1;
        private System.Windows.Forms.TabPage tabPage_easyOpera;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.TabPage tabPage_Recipe;
        private FormMove formMove1;
        private System.Windows.Forms.TabPage tabPage_AutoRun;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel_UpdatePos;
        private System.Windows.Forms.Button button12;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton toolStripButton_Lic;
        private DTools.FolderBrowserShow folderBrowserShow1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel_Performance;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private LoginManage.LoginM loginM1;
        private System.Windows.Forms.TabPage tabPage_WaferStatue;
        private SummaryOfResult.WaferStatueForm waferStatueForm1;
        private System.Windows.Forms.Button btn_focusCheck;
        private System.Windows.Forms.Button button17;
        private System.Windows.Forms.Button button18;
        private System.Windows.Forms.NumericUpDown nud_testNum;
        private System.Windows.Forms.NumericUpDown nud_delayTime;
        private System.Windows.Forms.Button button_singalMeasure;
        private System.Windows.Forms.Button button_GenOriMap;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private DScriptPlus.DscriptPlus dscriptPlus1;
        private MainFlow.RobotControl robotControl1;
        private System.Windows.Forms.Button button20;
        private Flow_Control_UC.FlowControl flowControl1;
        private System.Windows.Forms.TabPage tabPage_inspectedWafer;
        private System.Windows.Forms.ToolStripButton tsbtn_pause;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ToolStripButton tsbtn_stop;
        private System.Windows.Forms.ToolStripButton tsbtn_exitSystem;

        #region 隐藏关闭按钮的代码
        private const int CP_NOCLOSE_BUTTON = 0x200;
        private Label label2;
        private Label label1;
        private TextBox txt_DegreeRate;
        private Button button22;
        private ToolStripButton toolStripButton_MapEditor;
        private Button button5;
        private Button btn_waferAlignTest;
        private TextBox txt_waferID;
        private Label label3;
        private TabPage tabPage_FontMap;
        private TabPage tabPage_BackMap;
        private Button button2;
        private Button btn_OpeningWaferAlignTestForm;
        private Button btn_drawHelper;
        private TextBox txt_cassetID;
        private Label label4;
        private Button btn_lightMonitor;
        private Button btn_preScan;
        private GroupBox groupBox1;
        private CheckBox cbx_CryEro;
        private GroupBox gbx_moreFuction;
        private CheckBox cbx_more;
        private Button btn_recipeTran;
        private Button btn_subStation;
        private Button btn_aligner;
        private GroupBox gbx_fuction;
        private Button btn_lensAdapterManager;
        private ToolStripStatusLabel tsslbl_communicationState;
        private ToolStripStatusLabel tsslbl_controlState;
        private Button btn_OCRStation;
        private TabPage tabPage_Flow;
        private Button btn_secsGem;

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams myCp = base.CreateParams;
                myCp.ClassStyle = myCp.ClassStyle | CP_NOCLOSE_BUTTON;

                //myCp.ExStyle |= 0x2000000;//双缓冲刷新控件;
                return myCp;
            }
        }
        # endregion
    }
}

