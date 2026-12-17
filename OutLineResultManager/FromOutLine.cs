using NetWorkHelper.TCP;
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

namespace OutLineResultManager
{
    public partial class FromOutLine : Form
    {
        readonly List<Color> TreeNodeColors = new List<Color> { Color.White, Color.WhiteSmoke, Color.Gainsboro, Color.LightGray, Color.Silver, Color.DarkGray, Color.Gray };
        int CurNodeColor = 0;
        OutLineResultHelper resultHelper;

        int RunWorkNum = 0;
        public FromOutLine(ITcpClient tcpClient)
        {
            InitializeComponent();
            //Init();
            logForm1.AttachForm(Log.log);
            this.tcpClient = tcpClient;
        }
        public FromOutLine()
        {
            InitializeComponent();
            //Init();
            logForm1.AttachForm(Log.log);
        }
        /// <summary>
        /// 客户端
        /// </summary>
        ITcpClient tcpClient;

        InspectDataSummary.FormWaferDetailInfo2 formWaferDetailInfo;
        CryDefectReview.FormCryDefectAnalyze formCryDefectReviewForm;

        Object LOCK = new object();

        public BindingList<string> CombineWaferMes = new BindingList<string>();
        void Init()
        {
            resultHelper = new OutLineResultHelper();
            resultHelper.A_NewCasset += AddNewCasset;
            resultHelper.A_WaferFinish += WaferFinish;

            dtpk_endTime.Value = DateTime.Now;

            if (resultHelper.IsInitFinish)
            {
                treeView_cassets.Nodes.Clear();
                foreach (var item in resultHelper.ResultHelperParam.cassetDatas)
                {

                    if (resultHelper.ResultHelperParam.ManagerTypes == OutLineResultHelperParam.ManagerType.整批管理)
                    {
                        FormResultCol formResultCol = new FormResultCol(item, resultHelper, CloseCassetForm, ShowDetailInfoForm);
                        formResultCol.Dock = DockStyle.Fill;
                        formResultCol.Show();

                        int colorIndex = treeView_cassets.Nodes.Count % TreeNodeColors.Count;
                        CurNodeColor = colorIndex;
                        TreeNode treeNode = new TreeNode();
                        treeNode.Name = "料框" + item.CassetNo + ":" + item.CassetName + "$" + item.Station;
                        treeNode.Text = "料框" + item.CassetNo + ":" + item.CassetName + "$" + item.Station;
                        treeNode.Tag = formResultCol;
                        treeNode.BackColor = TreeNodeColors[colorIndex];
                        treeView_cassets.Nodes.Add(treeNode);
                        splitContainer2.Panel2.Controls.Add(formResultCol);
                    }
                    else
                    {
                        int colorIndex = treeView_cassets.Nodes.Count % TreeNodeColors.Count;
                        FormSingleWaferResultCol formResultCol = new FormSingleWaferResultCol(item, resultHelper, CloseCassetForm, ShowDetailInfoForm, ShowReviewForm);
                        formResultCol.Dock = DockStyle.Fill;
                        formResultCol.Show();
                        TreeNode treeNode = new TreeNode();
                        treeNode.Name = "料框" + ":" + item.CassetName + "$" + item.Station;
                        treeNode.Text = "料框" + ":" + item.CassetName + "$" + item.Station;
                        formResultCol.Dock = DockStyle.Fill;
                        treeNode.Tag = formResultCol;
                        treeNode.BackColor = TreeNodeColors[colorIndex];
                        treeView_cassets.Nodes.Add(treeNode);
                        splitContainer2.Panel2.Controls.Add(formResultCol);
                    }
                }
                splitContainer2.Panel2.Controls.Clear();


                if (treeView_cassets.Nodes.Count > 0)
                {
                    treeView_cassets.SelectedNode = treeView_cassets.Nodes[treeView_cassets.Nodes.Count - 1];
                }

            }
            lbx_waitCombineWafer.DataSource = null;
            lbx_waitCombineWafer.DataSource = CombineWaferMes;
            Task.Run(new Action(async () =>
            {
                while (true)
                {
                    try
                    {

                        if (CombineWaferMes.Count > 0)
                        {
                            string a;
                            lock (LOCK)
                            {
                                a = CombineWaferMes.First();
                                this.Invoke(new Action(() =>
                                {
                                    CombineWaferMes.Remove(a);
                                }));

                            }
                            await StartCombine(a, true);

                            Log.Info("当前料片合档结束::" + a);
                        }
                        Thread.Sleep(1500);

                    }
                    catch (Exception ex)
                    {
                        Log.Error("料片合档线程出现异常");
                        Log.Exception(ex);
                    }

                }
            }));


            if (resultHelper.ResultHelperParam.IsUpload)
            {
                tsbtn_Upload.BackColor = Color.Green;
                tsbtn_Upload.Text = "文件上传";
            }
            else
            {
                tsbtn_Upload.BackColor = Color.Red;
                tsbtn_Upload.Text = "文件不上传";
            }

        }

        async Task StartCombine(string cassetAndWaferAndStatue, bool continueAdd)
        {
            try
            {
                Log.Info("Analyze:" + cassetAndWaferAndStatue);
                string cassetName = cassetAndWaferAndStatue.Split('|')[0];
                string layerNo = cassetAndWaferAndStatue.Split('|')[1];
                string waferID = cassetAndWaferAndStatue.Split('|')[2];
                string statue = cassetAndWaferAndStatue.Split('|')[3];
                string isAlign = cassetAndWaferAndStatue.Split('|')[4];
                string cassetNo = cassetAndWaferAndStatue.Split('|')[5];
                string resultData = cassetAndWaferAndStatue.Split('|')[6];
                string station = cassetAndWaferAndStatue.Split('|')[7];

                TreeNode treeNodes = null;
                switch (resultHelper.ResultHelperParam.ManagerTypes)
                {
                    case OutLineResultHelperParam.ManagerType.单片管理:
                        {
                            treeNodes = treeView_cassets.Nodes.Cast<TreeNode>().FirstOrDefault(s => s.Text.Equals("料框:" + cassetName + "$" + station));
                        }
                        break;
                    case OutLineResultHelperParam.ManagerType.整批管理:
                        {
                            treeNodes = treeView_cassets.Nodes.Cast<TreeNode>().FirstOrDefault(s => s.Text.Equals("料框" + cassetNo + ":" + cassetName + "$" + station));
                        }
                        break;
                    default:
                        break;
                }

                if (resultHelper.ResultHelperParam.TcpClient != null && continueAdd == true && resultHelper.ResultHelperParam.NGCalling)
                {
                    if (statue != "OK")
                    {
                        resultHelper.ResultHelperParam.TcpClient.SendData("料片:" + waferID + "良率异常:" + resultData, Encoding.Default);
                    }
                }

                if (treeNodes == null)
                {
                    Log.Debug("未找到对应的料盒ID位置" + cassetNo + ":" + cassetName);

                    if (cassetName == resultHelper.ResultHelperParam.DefaultCassetID)
                    {
                        Log.Debug("添加默认料盒:" + cassetNo + ":" + cassetName);
                        AddNewCasset(cassetNo + "#" + cassetName + "#" + station);
                        Thread.Sleep(500);//等待窗体加载完毕
                        if (continueAdd)
                        {
                            await StartCombine(cassetAndWaferAndStatue, false);
                        }
                    }
                    else
                    {
                        Log.Debug("添加手动料盒:" + cassetNo + ":" + cassetName);
                        AddNewCasset(cassetNo + "#" + cassetName + "#" + station);
                        Thread.Sleep(500);//等待窗体加载完毕
                        if (continueAdd)
                        {
                            await StartCombine(cassetAndWaferAndStatue, false);
                        }
                    }
                }
                else
                {
                    bool same = false;
                    this.Invoke(new Action(() =>
                    {
                        if (treeView_cassets.SelectedNode == treeNodes)
                        {
                            same = true;
                        }
                    }));

                    if (!same)
                    {
                        Log.Debug("切换料盒节点" + treeNodes.Text);
                        if (treeView_cassets.InvokeRequired)
                        {
                            treeView_cassets.Invoke(new Action(() => { treeView_cassets.SelectedNode = treeNodes; }));
                        }
                        else
                        {
                            treeView_cassets.SelectedNode = treeNodes;
                        }
                    }


                    Thread.Sleep(100);
                    Log.Info("开始进行料片分析:" + cassetAndWaferAndStatue);
                    switch (resultHelper.ResultHelperParam.ManagerTypes)
                    {
                        case OutLineResultHelperParam.ManagerType.单片管理:
                            {
                                if (treeNodes.Tag != null)
                                {
                                    FormSingleWaferResultCol formResultCol = (FormSingleWaferResultCol)treeNodes.Tag;

                                    bool result = await formResultCol.UpdateWaferState(cassetName, waferID, layerNo, statue, isAlign, cassetNo, resultData, station);

                                    if (!result)//更新料片，并判断料ID是否对应上
                                    {
                                        Log.Error("未找到对应的数据" + waferID);
                                    }
                                }
                            }
                            break;
                        case OutLineResultHelperParam.ManagerType.整批管理:
                            {
                                if (treeNodes.Tag != null)
                                {
                                    FormResultCol formResultCol = (FormResultCol)treeNodes.Tag;
                                    if (!formResultCol.IsHandleCreated)
                                    {
                                        treeView_cassets.SelectedNode = treeNodes;
                                    }

                                    if (!formResultCol.UpdateWaferState(cassetName, waferID, layerNo, statue, isAlign, cassetNo, resultData, station))//更新料片，并判断料ID是否对应上
                                    {
                                        Log.Error("未找到对应的数据" + waferID);
                                    }

                                }
                            }
                            break;
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("添加新料片时异常");
                Log.Exception(ex);
            }
            try
            {
                if (RunWorkNum > 10)
                {
                    Log.Debug("保存机台数据");
                    resultHelper.SaveParam();
                    RunWorkNum = 0;
                }
                else
                {
                    RunWorkNum++;
                }
            }
            catch (Exception ex)
            {
                RunWorkNum = 0;
                Log.Error("保存料片数据失败");
                Log.Exception(ex);
            }

        }
        void AddNewCasset(string cassetName)
        {
            this.Invoke(new Action(() =>
            {
                try
                {
                    string[] datas = cassetName.Split('#');
                    if (datas.Length == 3)
                    {
                        string cassetNo = datas[0];
                        string casserID = datas[1];
                        string station = datas[2];
                        string[] cassets = casserID.Split('@');
                        switch (resultHelper.ResultHelperParam.ManagerTypes)
                        {
                            case OutLineResultHelperParam.ManagerType.单片管理:
                                {
                                    TreeNode treeNodes = treeView_cassets.Nodes.Cast<TreeNode>().FirstOrDefault(s => s.Text.Equals("料框" + ":" + casserID + "$" + station));
                                    if (treeNodes == null)
                                    {
                                        int nodeColorIndex = (CurNodeColor + 1) % TreeNodeColors.Count;
                                        CurNodeColor = nodeColorIndex;
                                        TreeNode treenode = new TreeNode();
                                        treenode.Text = "料框" + ":" + casserID + "$" + station;
                                        treenode.Name = "料框" + ":" + casserID + "$" + station;
                                        treenode.BackColor = TreeNodeColors[nodeColorIndex];

                                        CassetData cassetData = new CassetData(casserID, cassetNo, station, new List<string>(), "");
                                        FormSingleWaferResultCol formResultCol = new FormSingleWaferResultCol(cassetData, resultHelper, CloseCassetForm, ShowDetailInfoForm, ShowReviewForm);
                                        formResultCol.Dock = DockStyle.Fill;
                                        formResultCol.Show();
                                        treenode.Tag = formResultCol;
                                        treeView_cassets.Nodes.Add(treenode);
                                        resultHelper.ResultHelperParam.cassetDatas.Add(cassetData);
                                        treeView_cassets.SelectedNode = treenode;

                                    }
                                    else
                                    {
                                        Log.Info("已存在相同的料框数据信息:" + "料框" + ":" + casserID + "$" + station);
                                    }
                                }
                                break;
                            case OutLineResultHelperParam.ManagerType.整批管理:
                                {
                                    if (cassets.Count() > 0)
                                    {
                                        #region 多批次
                                        List<CassetData> cassetDatas = new List<CassetData>();

                                        foreach (var item in cassets)
                                        {
                                            TreeNode treeNodes = treeView_cassets.Nodes.Cast<TreeNode>().FirstOrDefault(s => s.Text.Equals("料框" + cassetNo + ":" + item + "$" + station));
                                            if (treeNodes != null)
                                            {
                                                treeView_cassets.Nodes.Remove(treeNodes);
                                                if (treeNodes.Tag != null)
                                                {
                                                    FormResultCol formResultCol = (FormResultCol)treeNodes.Tag;
                                                    formResultCol.DisposeData();
                                                    formResultCol.Dispose();
                                                }
                                                CassetData cassetObj = resultHelper.ResultHelperParam.cassetDatas.Find(s => s.CassetName.Equals(casserID) && s.CassetNo.Equals(cassetNo));
                                                if (cassetObj != null)
                                                {
                                                    resultHelper.ResultHelperParam.cassetDatas.Remove(cassetObj);
                                                }

                                                Log.Info("已存在相同的料框数据信息,进行替换:" + "料框" + cassetNo + ":" + casserID + "$" + station);
                                            }
                                            int nodeColorIndex = (CurNodeColor + 1) % TreeNodeColors.Count;
                                            CurNodeColor = nodeColorIndex;
                                            TreeNode tn_Casset = new TreeNode();
                                            tn_Casset.Text = "料框" + cassetNo + ":" + item + "$" + station;
                                            tn_Casset.Name = "料框" + cassetNo + ":" + item + "$" + station;
                                            tn_Casset.BackColor = TreeNodeColors[nodeColorIndex];


                                            List<string> data = new List<string>();
                                            string headText = "";
                                            string mes = "";
                                            CassetData cassetData = null;
                                            if (resultHelper.ReadResultCol(item, cassetNo, station, out data, out headText))
                                            {
                                                cassetData = new CassetData(item, cassetNo, station, data, headText);
                                                resultHelper.ResultHelperParam.cassetDatas.Add(cassetData);
                                                Log.Info("正在添加料框窗体:" + "料框" + cassetNo + ":" + item + "$" + station);
                                                FormResultCol formResultCol = new FormResultCol(cassetData, resultHelper, CloseCassetForm, ShowDetailInfoForm);
                                                formResultCol.Dock = DockStyle.Fill;
                                                tn_Casset.Tag = formResultCol;

                                                treeView_cassets.Nodes.Add(tn_Casset);
                                                treeView_cassets.SelectedNode = tn_Casset;
                                            }
                                            else
                                            {
                                                Log.Error("没有集合文件,添加空料框窗体");
                                                cassetData = new CassetData(item, cassetNo, station, data, headText);
                                                resultHelper.ResultHelperParam.cassetDatas.Add(cassetData);
                                                FormResultCol formResultCol = new FormResultCol(cassetData, resultHelper, CloseCassetForm, ShowDetailInfoForm);
                                                formResultCol.Dock = DockStyle.Fill;
                                                formResultCol.Show();
                                                tn_Casset.Tag = formResultCol;

                                                treeView_cassets.Nodes.Add(tn_Casset);
                                                treeView_cassets.SelectedNode = tn_Casset;
                                            }
                                            Log.Info("添加料框窗体完成:" + "料框" + cassetNo + ":" + item + "$" + station);
                                            cassetDatas.Add(cassetData);
                                        }

                                        //窗体的数据互相关联
                                        foreach (var item in cassetDatas)
                                        {
                                            foreach (var addItem in cassetDatas)
                                            {
                                                if (!item.Equals(addItem))
                                                {
                                                    item.SubCassetDatas.Add(addItem);
                                                }
                                            }
                                        }
                                        #endregion
                                    }
                                    else
                                    {
                                        #region 单批次

                                        TreeNode treeNodes = treeView_cassets.Nodes.Cast<TreeNode>().FirstOrDefault(s => s.Text.Equals("料框" + cassetNo + ":" + casserID + "$" + station));
                                        if (treeNodes != null)
                                        {
                                            treeView_cassets.Nodes.Remove(treeNodes);
                                            if (treeNodes.Tag != null)
                                            {
                                                FormResultCol formResultCol = (FormResultCol)treeNodes.Tag;
                                                formResultCol.DisposeData();
                                                formResultCol.Dispose();
                                            }
                                            CassetData cassetData = resultHelper.ResultHelperParam.cassetDatas.Find(s => s.CassetName.Equals(casserID) && s.CassetNo.Equals(cassetNo));
                                            if (cassetData != null)
                                            {
                                                resultHelper.ResultHelperParam.cassetDatas.Remove(cassetData);
                                            }

                                            Log.Info("已存在相同的料框数据信息,进行替换:" + "料框" + cassetNo + ":" + casserID + "$" + station);
                                        }

                                        int nodeColorIndex = (CurNodeColor + 1) % TreeNodeColors.Count;
                                        CurNodeColor = nodeColorIndex;
                                        TreeNode treenode = new TreeNode();
                                        treenode.Text = "料框" + cassetNo + ":" + casserID + "$" + station;
                                        treenode.Name = "料框" + cassetNo + ":" + casserID + "$" + station;
                                        treenode.BackColor = TreeNodeColors[nodeColorIndex];

                                        List<string> data = new List<string>();
                                        string headText = "";
                                        string mes = "";
                                        if (resultHelper.ReadResultCol(casserID, cassetNo, station, out data, out headText))
                                        {
                                            CassetData cassetData = new CassetData(casserID, cassetNo, station, data, headText);
                                            FormResultCol formResultCol = new FormResultCol(cassetData, resultHelper, CloseCassetForm, ShowDetailInfoForm);

                                            formResultCol.Dock = DockStyle.Fill;
                                            treenode.Tag = formResultCol;
                                            treeView_cassets.Nodes.Add(treenode);
                                            resultHelper.ResultHelperParam.cassetDatas.Add(cassetData);
                                            treeView_cassets.SelectedNode = treenode;
                                        }
                                        else
                                        {
                                            Log.Error("没有集合文件,添加空料框窗体");
                                            CassetData cassetData = new CassetData(casserID, cassetNo, station, data, headText);
                                            FormResultCol formResultCol = new FormResultCol(cassetData, resultHelper, CloseCassetForm, ShowDetailInfoForm);
                                            treenode.Tag = formResultCol;
                                            treeView_cassets.Nodes.Add(treenode);
                                            resultHelper.ResultHelperParam.cassetDatas.Add(cassetData);
                                            treeView_cassets.SelectedNode = treenode;
                                        }
                                        #endregion
                                    }


                                }
                                break;
                            default:
                                break;
                        }

                    }
                    else
                    {
                        Log.Error("添加料框信息失败,信息长度不符:" + cassetName);
                    }

                    #region 清料框
                    if (resultHelper.ResultHelperParam.cassetDatas.Count > resultHelper.ResultHelperParam.SaveCassetFormNum)
                    {
                        Log.Debug("添加料框数据已达:" + resultHelper.ResultHelperParam.cassetDatas.Count + "开始剔除");
                        CassetData cassetData1 = new CassetData();
                        bool isDelectCasset = true;
                        int index = 0;
                        bool canDelete = false;
                        do
                        {
                            if (index > resultHelper.ResultHelperParam.cassetDatas.Count - 1)
                            {
                                Log.Debug("未找到可以删除的窗体,请尽快处理窗体进行数据上传以便进行删除:");
                                break;
                            }
                            canDelete = true;
                            isDelectCasset = true;
                            cassetData1 = resultHelper.ResultHelperParam.cassetDatas[index];
                            if (index > resultHelper.ResultHelperParam.cassetDatas.Count - 7)
                            {
                                if (cassetData1.waferDatas.Count != 0)
                                {
                                    foreach (CassetData.WaferData item in cassetData1.waferDatas)
                                    {
                                        if (item.Statue != WaferResultStatue.已上传)
                                        {
                                            canDelete = false;//存在未上传的
                                            isDelectCasset = false;
                                            break;
                                        }
                                    }
                                }
                                else
                                {
                                    canDelete = false;
                                    isDelectCasset = false;
                                }
                            }
                            else
                            {
                                canDelete = true;//最后一个料盒跳出删除判断
                                isDelectCasset = false;
                            }
                            index++;
                        }
                        while (!canDelete);
                        if (isDelectCasset)
                        {
                            CloseCassetForm(cassetData1.CassetName, cassetData1.CassetNo, cassetData1.Station);
                        }
                        else
                        {
                            Log.Error("添加料框数据已超设定保存数目，未找到可以删除的窗体,请尽快处理窗体进行数据上传以便进行删除:");
                        }
                        Thread.Sleep(1000);
                        if (resultHelper.ResultHelperParam.cassetDatas.Count > resultHelper.ResultHelperParam.SaveCassetFormNumMax)
                        {

                            if (resultHelper.ResultHelperParam.cassetDatas.Count > 0)
                            {
                                cassetData1 = resultHelper.ResultHelperParam.cassetDatas[0];
                                Log.Error("添加料框数据已超设置的最大保存料盒数,正在强制删除料盒:" + cassetData1.CassetNo + ":" + cassetData1.CassetName + "请尽快处理窗体进行数据上传以便进行删除:");
                                CloseCassetForm(cassetData1.CassetName, cassetData1.CassetNo, cassetData1.Station);
                            }
                        }
                    }
                    #endregion

                }
                catch (Exception ex)
                {
                    Log.Error("添加料框窗体信息异常");
                    Log.Exception(ex);

                }
            }));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cassetNo">料盒号</param>
        /// <param name="casserID">料盒ID</param>
        /// <param name="station">站点</param>
        void AddNewCasset(string cassetName, string stationAO, string cassetNo = "1")
        {
            this.Invoke(new Action(() =>
            {
                try
                {
                    string[] datas = cassetName.Split('$');

                    //string cassetNo = datas[0];
                    string casserID = datas[0];
                    string station = datas[1];
                    string[] cassets = casserID.Split('@');
                    switch (resultHelper.ResultHelperParam.ManagerTypes)
                    {
                        case OutLineResultHelperParam.ManagerType.单片管理:
                            {
                                TreeNode treeNodes = treeView_cassets.Nodes.Cast<TreeNode>().FirstOrDefault(s => s.Text.Equals("料框" + ":" + casserID + "$" + station));
                                if (treeNodes == null)
                                {
                                    int nodeColorIndex = (CurNodeColor + 1) % TreeNodeColors.Count;
                                    CurNodeColor = nodeColorIndex;
                                    TreeNode treenode = new TreeNode();
                                    treenode.Text = "料框" + ":" + casserID + "$" + station;
                                    treenode.Name = "料框" + ":" + casserID + "$" + station;
                                    treenode.BackColor = TreeNodeColors[nodeColorIndex];

                                    CassetData cassetData = new CassetData(casserID, cassetNo, station, new List<string>(), "");
                                    FormSingleWaferResultCol formResultCol = new FormSingleWaferResultCol(cassetData, resultHelper, CloseCassetForm, ShowDetailInfoForm, ShowReviewForm);
                                    formResultCol.Dock = DockStyle.Fill;
                                    formResultCol.Show();
                                    treenode.Tag = formResultCol;
                                    treeView_cassets.Nodes.Add(treenode);
                                    resultHelper.ResultHelperParam.cassetDatas.Add(cassetData);
                                    treeView_cassets.SelectedNode = treenode;

                                }
                                else
                                {
                                    Log.Info("已存在相同的料框数据信息:" + "料框" + ":" + casserID + "$" + station);
                                }
                            }
                            break;
                        case OutLineResultHelperParam.ManagerType.整批管理:
                            {
                                if (cassets.Count() > 0)
                                {
                                    #region 多批次
                                    List<CassetData> cassetDatas = new List<CassetData>();

                                    foreach (var item in cassets)
                                    {
                                        TreeNode treeNodes = treeView_cassets.Nodes.Cast<TreeNode>().FirstOrDefault(s => s.Text.Equals("料框" + cassetNo + ":" + item + "$" + station));
                                        if (treeNodes != null)
                                        {
                                            treeView_cassets.Nodes.Remove(treeNodes);
                                            if (treeNodes.Tag != null)
                                            {
                                                FormResultCol formResultCol = (FormResultCol)treeNodes.Tag;
                                                formResultCol.DisposeData();
                                                formResultCol.Dispose();
                                            }
                                            CassetData cassetObj = resultHelper.ResultHelperParam.cassetDatas.Find(s => s.CassetName.Equals(casserID) && s.CassetNo.Equals(cassetNo));
                                            if (cassetObj != null)
                                            {
                                                resultHelper.ResultHelperParam.cassetDatas.Remove(cassetObj);
                                            }

                                            Log.Info("已存在相同的料框数据信息,进行替换:" + "料框" + cassetNo + ":" + casserID + "$" + station);
                                        }
                                        int nodeColorIndex = (CurNodeColor + 1) % TreeNodeColors.Count;
                                        CurNodeColor = nodeColorIndex;
                                        TreeNode tn_Casset = new TreeNode();
                                        tn_Casset.Text = "料框" + cassetNo + ":" + item + "$" + station;
                                        tn_Casset.Name = "料框" + cassetNo + ":" + item + "$" + station;
                                        tn_Casset.BackColor = TreeNodeColors[nodeColorIndex];


                                        List<string> data = new List<string>();
                                        string headText = "";
                                        string mes = "";
                                        CassetData cassetData = null;
                                        if (resultHelper.ReadResultCol(item, cassetNo, station, out data, out headText))
                                        {
                                            cassetData = new CassetData(item, cassetNo, station, data, headText);
                                            resultHelper.ResultHelperParam.cassetDatas.Add(cassetData);
                                            Log.Info("正在添加料框窗体:" + "料框" + cassetNo + ":" + item + "$" + station);
                                            FormResultCol formResultCol = new FormResultCol(cassetData, resultHelper, CloseCassetForm, ShowDetailInfoForm);
                                            formResultCol.Dock = DockStyle.Fill;
                                            tn_Casset.Tag = formResultCol;

                                            treeView_cassets.Nodes.Add(tn_Casset);
                                            treeView_cassets.SelectedNode = tn_Casset;
                                        }
                                        else
                                        {
                                            Log.Error("没有集合文件,添加空料框窗体");
                                            cassetData = new CassetData(item, cassetNo, station, data, headText);
                                            resultHelper.ResultHelperParam.cassetDatas.Add(cassetData);
                                            FormResultCol formResultCol = new FormResultCol(cassetData, resultHelper, CloseCassetForm, ShowDetailInfoForm);
                                            formResultCol.Dock = DockStyle.Fill;
                                            formResultCol.Show();
                                            tn_Casset.Tag = formResultCol;

                                            treeView_cassets.Nodes.Add(tn_Casset);
                                            treeView_cassets.SelectedNode = tn_Casset;
                                        }
                                        Log.Info("添加料框窗体完成:" + "料框" + cassetNo + ":" + item + "$" + station);
                                        cassetDatas.Add(cassetData);
                                    }

                                    //窗体的数据互相关联
                                    foreach (var item in cassetDatas)
                                    {
                                        foreach (var addItem in cassetDatas)
                                        {
                                            if (!item.Equals(addItem))
                                            {
                                                item.SubCassetDatas.Add(addItem);
                                            }
                                        }
                                    }
                                    #endregion
                                }
                                else
                                {
                                    #region 单批次

                                    TreeNode treeNodes = treeView_cassets.Nodes.Cast<TreeNode>().FirstOrDefault(s => s.Text.Equals("料框" + cassetNo + ":" + casserID + "$" + station));
                                    if (treeNodes != null)
                                    {
                                        treeView_cassets.Nodes.Remove(treeNodes);
                                        if (treeNodes.Tag != null)
                                        {
                                            FormResultCol formResultCol = (FormResultCol)treeNodes.Tag;
                                            formResultCol.DisposeData();
                                            formResultCol.Dispose();
                                        }
                                        CassetData cassetData = resultHelper.ResultHelperParam.cassetDatas.Find(s => s.CassetName.Equals(casserID) && s.CassetNo.Equals(cassetNo));
                                        if (cassetData != null)
                                        {
                                            resultHelper.ResultHelperParam.cassetDatas.Remove(cassetData);
                                        }

                                        Log.Info("已存在相同的料框数据信息,进行替换:" + "料框" + cassetNo + ":" + casserID + "$" + station);
                                    }

                                    int nodeColorIndex = (CurNodeColor + 1) % TreeNodeColors.Count;
                                    CurNodeColor = nodeColorIndex;
                                    TreeNode treenode = new TreeNode();
                                    treenode.Text = "料框" + cassetNo + ":" + casserID + "$" + station;
                                    treenode.Name = "料框" + cassetNo + ":" + casserID + "$" + station;
                                    treenode.BackColor = TreeNodeColors[nodeColorIndex];

                                    List<string> data = new List<string>();
                                    string headText = "";
                                    string mes = "";
                                    if (resultHelper.ReadResultCol(casserID, cassetNo, station, out data, out headText))
                                    {
                                        CassetData cassetData = new CassetData(casserID, cassetNo, station, data, headText);
                                        FormResultCol formResultCol = new FormResultCol(cassetData, resultHelper, CloseCassetForm, ShowDetailInfoForm);

                                        formResultCol.Dock = DockStyle.Fill;
                                        treenode.Tag = formResultCol;
                                        treeView_cassets.Nodes.Add(treenode);
                                        resultHelper.ResultHelperParam.cassetDatas.Add(cassetData);
                                        treeView_cassets.SelectedNode = treenode;
                                    }
                                    else
                                    {
                                        Log.Error("没有集合文件,添加空料框窗体");
                                        CassetData cassetData = new CassetData(casserID, cassetNo, station, data, headText);
                                        FormResultCol formResultCol = new FormResultCol(cassetData, resultHelper, CloseCassetForm, ShowDetailInfoForm);
                                        treenode.Tag = formResultCol;
                                        treeView_cassets.Nodes.Add(treenode);
                                        resultHelper.ResultHelperParam.cassetDatas.Add(cassetData);
                                        treeView_cassets.SelectedNode = treenode;
                                    }
                                    #endregion
                                }
                            }
                            break;
                        default:
                            break;
                    }
                    #region 清料框
                    if (resultHelper.ResultHelperParam.cassetDatas.Count > resultHelper.ResultHelperParam.SaveCassetFormNum)
                    {
                        Log.Debug("添加料框数据已达:" + resultHelper.ResultHelperParam.cassetDatas.Count + "开始剔除");
                        CassetData cassetData1 = new CassetData();
                        bool isDelectCasset = true;
                        int index = 0;
                        bool canDelete = false;
                        do
                        {
                            if (index > resultHelper.ResultHelperParam.cassetDatas.Count - 1)
                            {
                                Log.Debug("未找到可以删除的窗体,请尽快处理窗体进行数据上传以便进行删除:");
                                break;
                            }
                            canDelete = true;
                            isDelectCasset = true;
                            cassetData1 = resultHelper.ResultHelperParam.cassetDatas[index];
                            if (index > resultHelper.ResultHelperParam.cassetDatas.Count - 7)
                            {
                                if (cassetData1.waferDatas.Count != 0)
                                {
                                    foreach (CassetData.WaferData item in cassetData1.waferDatas)
                                    {
                                        if (item.Statue != WaferResultStatue.已上传)
                                        {
                                            canDelete = false;//存在未上传的
                                            isDelectCasset = false;
                                            break;
                                        }
                                    }
                                }
                                else
                                {
                                    canDelete = false;
                                    isDelectCasset = false;
                                }
                            }
                            else
                            {
                                canDelete = true;//最后一个料盒跳出删除判断
                                isDelectCasset = false;
                            }
                            index++;
                        }
                        while (!canDelete);
                        if (isDelectCasset)
                        {
                            CloseCassetForm(cassetData1.CassetName, cassetData1.CassetNo, cassetData1.Station);
                        }
                        else
                        {
                            Log.Error("添加料框数据已超设定保存数目，未找到可以删除的窗体,请尽快处理窗体进行数据上传以便进行删除:");
                        }
                        Thread.Sleep(1000);
                        if (resultHelper.ResultHelperParam.cassetDatas.Count > resultHelper.ResultHelperParam.SaveCassetFormNumMax)
                        {

                            if (resultHelper.ResultHelperParam.cassetDatas.Count > 0)
                            {
                                cassetData1 = resultHelper.ResultHelperParam.cassetDatas[0];
                                Log.Error("添加料框数据已超设置的最大保存料盒数,正在强制删除料盒:" + cassetData1.CassetNo + ":" + cassetData1.CassetName + "请尽快处理窗体进行数据上传以便进行删除:");
                                CloseCassetForm(cassetData1.CassetName, cassetData1.CassetNo, cassetData1.Station);
                            }
                        }
                    }
                    #endregion

                }
                catch (Exception ex)
                {
                    Log.Error("添加料框窗体信息异常");
                    Log.Exception(ex);

                }
            }));
        }
        void WaferFinish(string cassetAndWaferAndStatue, bool continueAdd)
        {
            lbx_waitCombineWafer.Invoke(new Action(() =>
            {
                lock (LOCK)
                {
                    CombineWaferMes.Add(cassetAndWaferAndStatue);
                    Log.Info("添加到待合档队列···" + cassetAndWaferAndStatue);
                }
            }));
        }
        void CloseCassetForm(string cassetName, string cassetNo, string station)
        {
            this.BeginInvoke(new Action(() =>
            {
                switch (resultHelper.ResultHelperParam.ManagerTypes)
                {
                    case OutLineResultHelperParam.ManagerType.单片管理:
                        {
                            TreeNode treeNodes = treeView_cassets.Nodes.Cast<TreeNode>().FirstOrDefault(s => s.Text.Equals("料框" + ":" + cassetName + "$" + station));
                            if (treeNodes != null)
                            {
                                treeView_cassets.Nodes.Remove(treeNodes);
                                if (treeNodes.Tag != null)
                                {
                                    FormSingleWaferResultCol form = (FormSingleWaferResultCol)treeNodes.Tag;
                                    form.DisposeData();
                                    form.Dispose();
                                }
                                CassetData casset = resultHelper.ResultHelperParam.cassetDatas.Find(s => s.CassetName.Equals(cassetName));
                                if (casset != null)
                                {
                                    resultHelper.ResultHelperParam.cassetDatas.Remove(casset);
                                    Log.Error("已删除窗体:" + cassetName);
                                }
                            }
                            else
                            {
                                Log.Error("未找到" + cassetName);
                                CassetData data = resultHelper.ResultHelperParam.cassetDatas.FirstOrDefault(s => s.CassetName.Equals(cassetName));
                                if (data != null)
                                {
                                    resultHelper.ResultHelperParam.cassetDatas.Remove(data);
                                    Log.Error("已删除无窗体数据:" + cassetName);
                                }
                            }
                        }
                        break;
                    case OutLineResultHelperParam.ManagerType.整批管理:
                        {
                            TreeNode treeNodes = treeView_cassets.Nodes.Cast<TreeNode>().FirstOrDefault(s => s.Text.Equals("料框" + cassetNo + ":" + cassetName + "$" + station));
                            if (treeNodes != null)
                            {
                                treeView_cassets.Nodes.Remove(treeNodes);
                                if (treeNodes.Tag != null)
                                {
                                    FormResultCol form = (FormResultCol)treeNodes.Tag;
                                    form.DisposeData();
                                    form.Dispose();
                                }

                                List<CassetData> casset = resultHelper.ResultHelperParam.cassetDatas.FindAll(s => s.CassetName.Equals(cassetName) && s.CassetNo.Equals(cassetNo));
                                foreach (CassetData dataItem in casset)
                                {
                                    if (dataItem != null)
                                    {
                                        if (!Directory.Exists(resultHelper.ResultHelperParam.ResultFileColDir + "\\" + dataItem.CassetName + "$" + station))
                                        {
                                            Directory.CreateDirectory(resultHelper.ResultHelperParam.ResultFileColDir + "\\" + dataItem.CassetName + "$" + station);
                                        }
                                        resultHelper.SaveCassetDataParam(dataItem, resultHelper.ResultHelperParam.ResultFileColDir + "\\" + dataItem.CassetName + "$" + station + "\\CassetData.xml");
                                        resultHelper.ResultHelperParam.cassetDatas.Remove(dataItem);
                                        for (int i = 0; i < dataItem.SubCassetDatas.Count; i++)
                                        {
                                            dataItem.SubCassetDatas[i] = null;
                                        }
                                        dataItem.SubCassetDatas.Clear();
                                        Log.Info("已删除窗体:" + cassetNo + "_" + cassetName);
                                    }
                                }

                            }
                            else
                            {
                                Log.Debug("删除失败,未找到料盒" + cassetName);
                                CassetData data = resultHelper.ResultHelperParam.cassetDatas.FirstOrDefault(s => s.CassetName.Equals(cassetName));
                                if (data != null)
                                {
                                    resultHelper.ResultHelperParam.cassetDatas.Remove(data);
                                    Log.Debug("已删除无窗体数据:" + cassetName);
                                }
                            }
                            GC.Collect();

                        }
                        break;
                    default:
                        break;
                }


                GC.Collect();
            }));
        }
        void ShowDetailInfoForm(string cassetID, string waferID, string station)
        {
            ///this.Invoke(new Action(() =>
            //{
            //    if (formWaferDetailInfo != null)
            //    {
            //        formWaferDetailInfo.Dispose();
            //    }
            //    tbc_fuction.SelectedTab = tbp_detailInfo;
            //    formWaferDetailInfo = new InspectDataSummary.FormWaferDetailInfo2(resultHelper.ResultHelperParam.OriFilePath, resultHelper.ResultHelperParam.RecipeParamFilePath, resultHelper.ResultHelperParam.mMapFormatSettingAOI, resultHelper.ResultHelperParam.mMapFormatSettingBack, resultHelper.ResultHelperParam.mMapFormatSettingOri, resultHelper.ResultHelperParam.mMapFormatSettingCombine, resultHelper.ResultHelperParam.mMapFormatSettingCombineOK);
            //    formWaferDetailInfo.SetItemCombineMapSet(resultHelper.ResultHelperParam.mMapFormatSettingItemCombineMain, resultHelper.ResultHelperParam.mMapFormatSettingItemCombineSub, resultHelper.ResultHelperParam.mMapFormatSettingItemCombineState, resultHelper.ResultHelperParam.mMapFormatSettingItemCombineResult);
            //    formWaferDetailInfo.FormBorderStyle = FormBorderStyle.None;
            //    formWaferDetailInfo.Dock = DockStyle.Fill;
            //    formWaferDetailInfo.Show();
            //    tbp_detailInfo.Controls.Add(formWaferDetailInfo);
            //    formWaferDetailInfo.UpdateData(cassetID, waferID, station);

            //    //formWaferDetailInfo.UpdateData(cassetID, waferID);

            InspectDataSummary.FormWaferDetailInfo2 formWaferDetailInfo = new InspectDataSummary.FormWaferDetailInfo2(resultHelper.ResultHelperParam.OriFilePath, resultHelper.ResultHelperParam.RecipeParamFilePath, resultHelper.ResultHelperParam.mapSettingColItems, resultHelper.ResultHelperParam.mMapFormatSettingAOI, resultHelper.ResultHelperParam.mMapFormatSettingBack, resultHelper.ResultHelperParam.mMapFormatSettingOri, resultHelper.ResultHelperParam.mMapFormatSettingCombine, resultHelper.ResultHelperParam.mMapFormatSettingCombineOK);

            formWaferDetailInfo.TopLevel = true;
            formWaferDetailInfo.Show();
            formWaferDetailInfo.UpdateData(cassetID, waferID, station);
            //}));
        }
        void ShowReviewForm(string cassetID, string waferID, string station)
        {

            Task.Run(new Action(() =>
            {
                this.Invoke(new Action(() =>
                {
                    if (formCryDefectReviewForm != null)
                    {
                        formCryDefectReviewForm.Dispose();
                    }
                    formCryDefectReviewForm = null;
                    formCryDefectReviewForm = new CryDefectReview.FormCryDefectAnalyze(resultHelper.ResultHelperParam.ReviewHelper);
                    formCryDefectReviewForm.Show();
                    formCryDefectReviewForm.Recombine += CombineMap;
                    formCryDefectReviewForm.MeasureResultOut += MeasureResultOut;
                    InspectDataSummary.WaferStatue waferStatue = PublicFuctionMeth.XmlSerializer<InspectDataSummary.WaferStatue>.Load(resultHelper.ResultHelperParam.OriFilePath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\WaferData.xml");
                    if (waferStatue != null)
                    {
                        CryDefectReview.WaferInspectMesCol globalWaferInspectMesCol = new CryDefectReview.WaferInspectMesCol();
                        globalWaferInspectMesCol.WaferID = waferID;
                        globalWaferInspectMesCol.CassetID = cassetID;
                        globalWaferInspectMesCol.Station = station;
                        globalWaferInspectMesCol.lightCount = waferStatue.LightCount;
                        globalWaferInspectMesCol.RecipeName = waferStatue.RecipeName;
                        globalWaferInspectMesCol.RecipeModelName = waferStatue.RecipeParamModelName;
                        //globalWaferInspectMesCol.RecipeModelPath = waferStatue.RecipeParamModelFilePath;
                        globalWaferInspectMesCol.UnAllowInspect = waferStatue.UnAllowInspect;

                        OutReportManager.ChipInfosCombineData combineData = waferStatue.m_stfinshChipInfo.chipInfosCombineDatas.Find(s => s.Name == "主检合档");

                        if (combineData != null)
                        {
                            globalWaferInspectMesCol.MainCombineRow = combineData.CombineRow;
                            globalWaferInspectMesCol.MainCombineColumn = combineData.CombineCol;
                            globalWaferInspectMesCol.RotateType = (DataStructure.RotateType)combineData.RotateType;
                        }
                        else
                        {
                            Log.Error("未找到该片的主检合档数据;" + waferID);
                        }
                        formCryDefectReviewForm.LoadData(globalWaferInspectMesCol);
                    }
                    else
                    {
                        Log.Error("无法加载检测对象数据;" + resultHelper.ResultHelperParam.OriFilePath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\WaferData.xml");
                    }
                }));
            }));
        }
        public void CombineMap(CryDefectReview.WaferInspectMesCol data)
        {
            CassetData cassetData = resultHelper.ResultHelperParam.cassetDatas.Find(s => s.CassetName == data.CassetID);
            if (cassetData != null)
            {
                CassetData.WaferData waferData = cassetData.waferDatas.FirstOrDefault(s => s.FinalWaferID.Equals(data.WaferID));
                if (waferData != null)
                {
                    TreeNode[] treeNodes = treeView_cassets.Nodes.Find("料框" + ":" + waferData.CassetID + "$" + waferData.WaferStation, false);

                    if (treeNodes.Length > 0)
                    {
                        string cassetInfo = "";
                        int nodeNum = treeNodes.Length;
                        foreach (var node in treeNodes)
                        {
                            if (node == null) continue;

                            if (node.Tag != null)
                            {
                                if (node.Tag is FormSingleWaferResultCol)
                                {
                                    FormSingleWaferResultCol form = (FormSingleWaferResultCol)node.Tag;
                                    form.CombineMap(waferData, OutlineCombineType.直接合档, data.InspectAOIMap);
                                }
                                else if (node.Tag is FormResultCol)
                                {
                                    FormResultCol form = (FormResultCol)node.Tag;
                                    form.CombineMap(waferData, OutlineCombineType.直接合档, data.InspectAOIMap);
                                }
                            }

                        }
                    }
                }
            }
        }
        public void MeasureResultOut(CryDefectReview.WaferInspectMesCol globalWaferInspectMesCol)
        {

            try
            {

                string ResultColPath = resultHelper.ResultHelperParam.ReviewHelper.cryDefectReviewHelperParam.ResultColPath;
                string OriDataPath = resultHelper.ResultHelperParam.ReviewHelper.cryDefectReviewHelperParam.OriPath;
                string recipeModelPath = resultHelper.ResultHelperParam.ReviewHelper.cryDefectReviewHelperParam.RecipeModelPath + "\\" + globalWaferInspectMesCol.RecipeModelName;
                if (!Directory.Exists(recipeModelPath))
                {
                    Log.Error("未找到配方模版文件夹,请检查配置路径是否正确！" + recipeModelPath);
                }



                string cassetID = globalWaferInspectMesCol.CassetID;
                string waferID = globalWaferInspectMesCol.WaferID;
                string station = globalWaferInspectMesCol.Station;

                DataStructure.CMeasureResult resultdata = globalWaferInspectMesCol.resultdata;

                string mes = "";


                try
                {
                    int OKNum = 0;
                    int NGNum = 0;
                    int AllNum = 0;
                    resultdata.list_MethorItemValue.Clear();
                    foreach (var item in resultdata.cryResult)
                    {
                        foreach (var itemResult in item.itemResults)
                        {
                            resultdata.list_MethorItemValue.Add(itemResult);
                            if (itemResult.ResultState == DataStructure.ResultStates.OK.ToString())
                            {
                                OKNum++;
                            }
                            else
                            {
                                NGNum++;
                            }
                            AllNum++;
                        }
                    }

                    int OKPecent = 0;
                    int NGPecent = 0;
                    if (AllNum > 0)
                    {
                        OKPecent = OKNum / AllNum;
                        NGPecent = NGNum / AllNum;
                    }

                    OutReportManager.ResultDispInfo resultDispInfo = new OutReportManager.ResultDispInfo();
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.产品ID.ToString(), resultdata.WaferID));
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.产品批号_料盒ID.ToString(), resultdata.CassetID));
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.工序.ToString(), resultdata.WaferProcess));
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.站点.ToString(), resultdata.WaferStation));
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.操作员名称.ToString(), resultdata.OperatorName));
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.机台编号.ToString(), resultdata.MachineName));
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测NG数.ToString(), NGNum));
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测OK数.ToString(), OKNum));
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_年月.ToString(), resultdata.InspectStartTime.ToString("yyyy年MM月")));
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_年月日.ToString(), resultdata.InspectStartTime.ToString("yyyy/MM/dd")));
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_年月日_横杠.ToString(), resultdata.InspectStartTime.ToString("yyyy-MM-dd")));

                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_年月日时分.ToString(), resultdata.InspectStartTime.ToString("yyyy/MM/dd HH:mm")));
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_年月日时分秒.ToString(), resultdata.InspectStartTime.ToString("yyyy/MM/dd HH:mm:ss")));
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_时分秒.ToString(), resultdata.InspectStartTime.ToString("HH:mm:ss")));
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测总数.ToString(), AllNum));
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_年月.ToString(), resultdata.InspectEndTime.ToString("yyyy年MM月")));
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_年月日.ToString(), resultdata.InspectEndTime.ToString("yyyy/MM/dd")));
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_年月日_横杠.ToString(), resultdata.InspectEndTime.ToString("yyyy-MM-dd")));
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_年月日时分.ToString(), resultdata.InspectEndTime.ToString("yyyy/MM/dd HH:mm")));
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_年月日时分秒.ToString(), resultdata.InspectEndTime.ToString("yyyy/MM/dd HH:mm:ss")));
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_时分秒.ToString(), resultdata.InspectEndTime.ToString("HH:mm:ss")));
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测良率.ToString(), OKPecent));
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.运行时间.ToString(), resultdata.InspectTime));
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.运行时间_分秒毫秒.ToString(), resultdata.InspectedTime.TotalSeconds));
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.配方名称.ToString(), resultdata.RecipeName));
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.All量测数据.ToString(), ""));
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.All量测标准差数据.ToString(), ""));
                    int hour = DateTime.Now.Hour;
                    int min = DateTime.Now.Minute;
                    if (hour >= 8 && hour < 20)
                    {
                        if (min >= 0 && hour <= 30)
                        {
                            resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.班次符8_30.ToString(), "A"));
                        }
                        else
                        {
                            resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.班次符8_30.ToString(), "B"));
                        }
                    }
                    else
                    {
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.班次符8_30.ToString(), "B"));
                    }


                    OutReportManager.OutResultFileDatas OutResultFileDatas = new OutReportManager.OutResultFileDatas();

                    string resultFileColDir = ResultColPath + "\\" + resultdata.CassetID + "$" + resultdata.WaferStation + "\\" + resultdata.WaferID;
                    string resultbaseDir = OriDataPath + "\\" + resultdata.CassetID + "$" + resultdata.WaferStation + "\\" + resultdata.WaferID;

                    OutReportManager.OutResultFileHelper outResultFileHelper = new OutReportManager.OutResultFileHelper(recipeModelPath);
                    outResultFileHelper.OutNeedMeasureFile(ref resultDispInfo, resultdata.list_MethorItemValue, resultdata.cryResult, resultbaseDir, out OutResultFileDatas, resultFileColDir);
                }
                catch (Exception ex)
                {
                    Log.Error("量测结果生成异常" + globalWaferInspectMesCol.WaferID);
                    return;
                }

                Log.Info("合档流程结束" + globalWaferInspectMesCol.WaferID);
                return;

            }
            catch (Exception ex)
            {
                return;
            }
        }
        private void FromOutLine_FormClosing(object sender, FormClosingEventArgs e)
        {
            resultHelper.Dispose();
            resultHelper.SaveParam();
        }

        private void tsbtn_setClient_Click(object sender, EventArgs e)
        {
            TcpClientForm form = new TcpClientForm(resultHelper.ResultHelperParam.TcpClient);
            form.ShowDialog();
        }

        private void FromOutLine_Load(object sender, EventArgs e)
        {
            Init();
        }

        private void tsbtn_paramSet_Click(object sender, EventArgs e)
        {
            FormResultHelperParam formResultHelperParam = new FormResultHelperParam(resultHelper.ResultHelperParam);
            formResultHelperParam.ShowDialog();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofg = new OpenFileDialog();
            ofg.InitialDirectory = resultHelper.ResultHelperParam.ResultFileColDir;
            ofg.Filter = "料框数据|CassetData.xml";
            if (DialogResult.OK == ofg.ShowDialog())
            {
                CassetData cassetData = new CassetData();
                if (resultHelper.ReadCassetDataParam(ref cassetData, ofg.FileName))
                {
                    try
                    {
                        CassetData casset = resultHelper.ResultHelperParam.cassetDatas.Find(s => s.CassetName == cassetData.CassetName && s.CassetNo == cassetData.CassetNo);

                        TreeNode[] treeNodes = treeView_cassets.Nodes.Find("料框" + cassetData.CassetNo + ":" + cassetData.CassetName, false);
                        if (treeNodes.Length > 0 || casset != null)
                        //if (tbc_cassets.TabPages.Cast<TabPage>().FirstOrDefault(s => s.Text.Equals(cassetData.CassetName)) != null)
                        {
                            MessageBox.Show("异常,已存在相同的料框数据信息");
                            return;
                        }
                        else
                        {
                            int colorIndex = (CurNodeColor + 1) % TreeNodeColors.Count;
                            TreeNode nodeCasset = new TreeNode();
                            nodeCasset.Text = "料框" + cassetData.CassetNo + ":" + cassetData.CassetName;
                            nodeCasset.Name = "料框" + cassetData.CassetNo + ":" + cassetData.CassetName;
                            nodeCasset.BackColor = TreeNodeColors[colorIndex];
                            List<string> data = cassetData.Data;
                            string headText = cassetData.HeadText;
                            resultHelper.ResultHelperParam.cassetDatas.Add(cassetData);

                            FormResultCol formResultCol = new FormResultCol(cassetData, resultHelper, CloseCassetForm, ShowDetailInfoForm);
                            nodeCasset.Tag = formResultCol;
                            treeView_cassets.Nodes.Add(nodeCasset);
                            treeView_cassets.SelectedNode = nodeCasset;

                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error("添加料框信息异常");
                        Log.Exception(ex);
                    }
                }
                else
                {
                    Log.Error("读取料盒信息异常");
                }
            }
        }

        private void tsbtn_exitSystem_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("是否退出离线数据统计系统??", "提示", MessageBoxButtons.YesNo))
            {
                this.Close();
            }
        }

        private void tsbtn_imgConvertSet_Click(object sender, EventArgs e)
        {
            ImageConvertCenter.ImageConvertHelper.Instance.SetParam();
        }

        private void Tsbtn_setCombineClient_Click(object sender, EventArgs e)
        {
            TcpClientForm form = new TcpClientForm(resultHelper.ResultHelperParam.CombinesTcpClient);
            form.ShowDialog();
        }

        private void tsbtn_ClearWindow_Click(object sender, EventArgs e)
        {
            foreach (CassetData item in resultHelper.ResultHelperParam.cassetDatas)
            {
                CloseCassetForm(item.CassetName, item.CassetNo, item.Station);
                Thread.Sleep(100);
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            CryDefectReview.FormDefectCateGoryManager form = new CryDefectReview.FormDefectCateGoryManager(resultHelper.ResultHelperParam.ReviewHelper.cryDefectReviewHelperParam);
            form.Show();
        }

        private void btn_search_Click(object sender, EventArgs e)
        {
            string mes = txt_searchMes.Text.Trim();

            if (mes == "")
            {
                MessageBox.Show("未输入搜索字眼");
                return;
            }
            DateTime startTime = dtpk_startTime.Value;
            DateTime endTime = dtpk_endTime.Value;


            string dataPath = resultHelper.ResultHelperParam.OriFilePath;
            lsw_findItem.Items.Clear();

            DirectoryInfo oriDirInfo = new DirectoryInfo(dataPath);
            DirectoryInfo[] cassetDirInfos = oriDirInfo.GetDirectories();
            IEnumerable<DirectoryInfo> lateInfo = cassetDirInfos.Where(s => s.CreationTime < endTime);
            IEnumerable<DirectoryInfo> aimInfo = lateInfo.Where(s => s.CreationTime > startTime);
            int dirNum = aimInfo.Count();
            if (rbtn_cassetIDType.Checked)
            {
                if (rbtn_id.Checked)
                {
                    List<DirectoryInfo> aimDirInfos = aimInfo.Where(s => s.Name.Contains(mes)).ToList();
                    foreach (DirectoryInfo item in aimDirInfos)
                    {
                        ListViewItem vie = new ListViewItem(item.Name);
                        vie.Tag = item.FullName;
                        lsw_findItem.Items.Add(vie);
                    }
                }
                else if (rbtn_recipeSearch.Checked)
                {
                    CassetData cassetData;
                    foreach (DirectoryInfo item in aimInfo)
                    {
                        if (File.Exists(item.FullName + "\\CassetData.xml"))
                        {
                            cassetData = PublicFuctionMeth.XmlSerializer<CassetData>.Load(item.FullName + "\\CassetData.xml");
                            if (cassetData.recipeName == mes)
                            {
                                ListViewItem vie = new ListViewItem(item.Name);
                                vie.Tag = item.FullName;
                                lsw_findItem.Items.Add(vie);
                            }
                        }
                    }
                }
            }
            else if (rbtn_waferIDType.Checked)
            {
                foreach (DirectoryInfo waferDirItem in aimInfo)
                {
                    if (rbtn_id.Checked)
                    {
                        List<DirectoryInfo> aimDirInfos = waferDirItem.GetDirectories().Where(s => s.Name.Contains(mes)).ToList();
                        foreach (DirectoryInfo item in aimDirInfos)
                        {
                            ListViewItem vie = new ListViewItem(item.Name);
                            vie.ToolTipText = waferDirItem.FullName;
                            vie.Tag = item.FullName;
                            lsw_findItem.Items.Add(vie);
                        }
                    }
                    else if (rbtn_recipeSearch.Checked)
                    {
                        InspectDataSummary.WaferStatue waferStatue = new InspectDataSummary.WaferStatue();
                        foreach (DirectoryInfo item in waferDirItem.GetDirectories())
                        {
                            if (File.Exists(item.FullName + "\\WaferData.xml"))
                            {
                                waferStatue = PublicFuctionMeth.XmlSerializer<InspectDataSummary.WaferStatue>.Load(item.FullName + "\\WaferData.xml");

                                if (waferStatue.RecipeName == mes)
                                {
                                    ListViewItem vie = new ListViewItem(item.Name);
                                    vie.ToolTipText = waferDirItem.FullName;
                                    vie.Tag = item.FullName;
                                    lsw_findItem.Items.Add(vie);
                                }
                            }
                        }
                    }
                }
            }
        }

        private void lsw_findItem_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (lsw_findItem.SelectedItems.Count > 0)
            {
                if (lsw_findItem.SelectedItems != null)
                {
                    ListViewItem selectItem = lsw_findItem.SelectedItems[0];
                    string waferID = "";
                    bool iscasset = true;
                    if (rbtn_cassetIDType.Checked)
                    {
                        TreeNode node = null;
                        for (int i = 0; i < treeView_cassets.Nodes.Count; i++)
                        {
                            if (treeView_cassets.Nodes[i].Text.Equals("料框:" + selectItem.Text))
                            {
                                node = treeView_cassets.Nodes[i];

                                break;
                            }
                        }
                        if (node != null && node.Tag != null)
                        {
                            if (node.Tag is FormResultCol)
                            {
                                FormResultCol formResultCol = (FormResultCol)node.Tag;
                                splitContainer2.Panel2.Controls.Clear();
                                splitContainer2.Panel2.Controls.Add(formResultCol);
                            }
                            else if (node.Tag is FormSingleWaferResultCol)
                            {
                                FormSingleWaferResultCol formResultCol = (FormSingleWaferResultCol)node.Tag;
                                splitContainer2.Panel2.Controls.Clear();
                                splitContainer2.Panel2.Controls.Add(formResultCol);

                                CassetData casset = formResultCol.GetCassetData();
                                waferID = casset.waferDatas[0].FinalWaferID;

                            }
                        }
                        else//料盒中没有
                        {
                            iscasset = false;
                            AddNewCasset(selectItem.Text, "AOI");

                            for (int i = 0; i < treeView_cassets.Nodes.Count; i++)
                            {
                                if (treeView_cassets.Nodes[i].Text.Equals("料框:" + selectItem.Text))
                                {
                                    node = treeView_cassets.Nodes[i];
                                    break;
                                }
                            }
                            if (node != null && node.Tag != null)
                            {
                                if (node.Tag is FormResultCol)
                                {
                                    FormResultCol formResultCol = (FormResultCol)node.Tag;
                                    splitContainer2.Panel2.Controls.Clear();
                                    splitContainer2.Panel2.Controls.Add(formResultCol);
                                }
                                else if (node.Tag is FormSingleWaferResultCol)
                                {
                                    FormSingleWaferResultCol formResultCol = (FormSingleWaferResultCol)node.Tag;
                                    splitContainer2.Panel2.Controls.Clear();
                                    splitContainer2.Panel2.Controls.Add(formResultCol);
                                }
                            }
                        }
                    }
                    else if (rbtn_waferIDType.Checked)
                    {
                        TreeNode node = treeView_cassets.Nodes.Cast<TreeNode>().FirstOrDefault(s => s.Text.Equals(selectItem.Text));
                        if (node != null && node.Tag != null)
                        {
                            if (node.Tag is FormResultCol)
                            {
                                FormResultCol formResultCol = (FormResultCol)node.Tag;
                                CassetData casset = formResultCol.GetCassetData();
                                CassetData.WaferData wafer = casset.waferDatas.FirstOrDefault(s => s.FinalWaferID == selectItem.Text);
                                formResultCol.SelectWafer(wafer);
                                splitContainer2.Panel2.Controls.Clear();
                                splitContainer2.Panel2.Controls.Add(formResultCol);
                            }
                            else if (node.Tag is FormSingleWaferResultCol)
                            {
                                FormSingleWaferResultCol formResultCol = (FormSingleWaferResultCol)node.Tag;
                                CassetData casset = formResultCol.GetCassetData();
                                CassetData.WaferData wafer = casset.waferDatas.FirstOrDefault(s => s.FinalWaferID == selectItem.Text);
                                formResultCol.SelectWafer(wafer);
                                splitContainer2.Panel2.Controls.Clear();
                                splitContainer2.Panel2.Controls.Add(formResultCol);
                            }
                        }
                    }

                    #region 
                    InspectDataSummary.WaferStatue waferStatue = new InspectDataSummary.WaferStatue();
                    switch (resultHelper.ResultHelperParam.ManagerTypes)
                    {
                        case OutLineResultHelperParam.ManagerType.单片管理:
                            {
                                if (iscasset)
                                {
                                    if (!File.Exists(selectItem.Tag.ToString() + "\\" + waferID + "\\WaferData.xml"))
                                    {
                                        MessageBox.Show("加载料片文件不存在！" + selectItem.Tag.ToString() + "\\" + waferID + "\\WaferData.xml");
                                        return;
                                    }
                                    waferStatue = PublicFuctionMeth.XmlSerializer<InspectDataSummary.WaferStatue>.Load(selectItem.Tag.ToString() + "\\" + waferID + "\\WaferData.xml");
                                    if (waferStatue == null)
                                    {
                                        Log.Error("料片信息加载失败" + selectItem.Tag.ToString() + "\\" + waferID + "\\WaferData.xml");
                                        return;
                                    }
                                    CassetData.WaferData waferData = new CassetData.WaferData();
                                    waferData.CassetNO = waferStatue.CassertteNo.ToString();
                                    waferData.CassetID = waferStatue.CassetID;
                                    waferData.LayerNO = waferStatue.LayerNo;
                                    waferData.MachineID = waferStatue.MachineID;
                                    waferData.OPID = waferStatue.OperatorID;
                                    waferData.CombineStatue = false;
                                    waferData.OCRWaferID = waferStatue.WaferID;
                                    waferData.FinalWaferID = waferStatue.WaferID;
                                    waferData.RecipeName = waferStatue.RecipeName;
                                    waferData.WaferStation = waferStatue.WaferStation;

                                    //TreeNode treeNodes = treeView_cassets.Nodes.Cast<TreeNode>().FirstOrDefault(s => s.Text.Equals("料框:" + "DefaultCasset$AOI"));
                                    TreeNode treeNodes = null;
                                    for (int i = 0; i < treeView_cassets.Nodes.Count; i++)
                                    {
                                        if (treeView_cassets.Nodes[i].Text.Equals("料框:" + selectItem.Text))
                                        {
                                            treeNodes = treeView_cassets.Nodes[i];
                                            break;
                                        }
                                    }
                                    if (treeNodes == null)
                                    {
                                        TreeNode treenode = new TreeNode();
                                        treenode.Text = "料框" + "DefaultCasset$AOI";
                                        treenode.Name = "料框" + "DefaultCasset$AOI";

                                        CassetData cassetData = new CassetData("DefaultCasset", "0", "AOI", new List<string>(), "");

                                        FormSingleWaferResultCol formResultCol = new FormSingleWaferResultCol(cassetData, resultHelper, CloseCassetForm, ShowDetailInfoForm, ShowReviewForm);
                                        formResultCol.LoadWafer(waferData, false);
                                        formResultCol.Dock = DockStyle.Fill;
                                        formResultCol.Show();
                                        treenode.Tag = formResultCol;
                                        treeView_cassets.Nodes.Add(treenode);
                                        resultHelper.ResultHelperParam.cassetDatas.Add(cassetData);
                                    }
                                    else
                                    {
                                        if (treeNodes.Tag != null)
                                        {
                                            FormSingleWaferResultCol item = (FormSingleWaferResultCol)treeNodes.Tag;
                                            // item.LoadWafer(waferData, false);
                                            item.SelectWafer(waferData);
                                        }
                                    }
                                }
                                else
                                {
                                    string dataPath = resultHelper.ResultHelperParam.OriFilePath + "\\" + selectItem.Text;
                                    DirectoryInfo oriDirInfo = new DirectoryInfo(dataPath);
                                    DirectoryInfo[] cassetDirInfos = oriDirInfo.GetDirectories();
                                    for (int i = 0; i < cassetDirInfos.Count(); i++)
                                    {
                                        waferStatue = PublicFuctionMeth.XmlSerializer<InspectDataSummary.WaferStatue>.Load(selectItem.Tag.ToString() + "\\" + cassetDirInfos[i].Name + "\\WaferData.xml");
                                        if (waferStatue == null)
                                        {
                                            Log.Error("料片信息加载失败" + selectItem.Tag.ToString() + "\\" + cassetDirInfos[i].Name + "\\WaferData.xml");
                                            return;
                                        }
                                        if (!File.Exists(selectItem.Tag.ToString() + "\\" + cassetDirInfos[i].Name + "\\WaferData.xml"))
                                        {
                                            MessageBox.Show("加载料片文件不存在！" + selectItem.Tag.ToString() + "\\" + cassetDirInfos[i].Name + "\\WaferData.xml");
                                            return;
                                        }
                                        //waferStatue = PublicFuctionMeth.XmlSerializer<InspectDataSummary.WaferStatue>.Load(selectItem.Tag.ToString() + "\\" + waferID + "\\WaferData.xml");
                                        if (waferStatue == null)
                                        {
                                            Log.Error("料片信息加载失败" + selectItem.Tag.ToString() + "\\" + cassetDirInfos[i].Name + "\\WaferData.xml");
                                            return;
                                        }
                                        CassetData.WaferData waferData = new CassetData.WaferData();
                                        waferData.CassetNO = waferStatue.CassertteNo.ToString();
                                        waferData.CassetID = waferStatue.CassetID;
                                        waferData.LayerNO = waferStatue.LayerNo;
                                        waferData.MachineID = waferStatue.MachineID;
                                        waferData.OPID = waferStatue.OperatorID;
                                        waferData.CombineStatue = false;
                                        waferData.OCRWaferID = waferStatue.WaferID;
                                        waferData.FinalWaferID = waferStatue.WaferID;
                                        waferData.RecipeName = waferStatue.RecipeName;
                                        waferData.WaferStation = waferStatue.WaferStation;


                                        TreeNode treeNodes = null;
                                        for (int j = 0; j < treeView_cassets.Nodes.Count; j++)
                                        {
                                            if (treeView_cassets.Nodes[j].Text.Equals("料框:" + selectItem.Text))
                                            {
                                                treeNodes = treeView_cassets.Nodes[j];
                                                break;
                                            }
                                        }
                                        if (treeNodes == null)
                                        {
                                            Log.Error("料片信息加载失败,未找到料框：" + selectItem.Tag.ToString());
                                            return;
                                        }
                                        else
                                        {
                                            if (treeNodes.Tag != null)
                                            {
                                                FormSingleWaferResultCol item = (FormSingleWaferResultCol)treeNodes.Tag;
                                                item.LoadWafer(waferData, false);
                                                item.SelectWafer(waferData);
                                            }
                                        }
                                    }

                                }

                            }
                            break;
                        case OutLineResultHelperParam.ManagerType.整批管理:
                            {
                                CassetData cassetData = new CassetData();
                                if (!File.Exists(selectItem.Tag.ToString() + "\\CassetData.xml"))
                                {
                                    Log.Error("加载料片文件不存在！" + selectItem.Tag.ToString() + "\\CassetData.xml");
                                    return;
                                }
                                if (rbtn_cassetIDType.Checked)
                                {
                                    if (resultHelper.ReadCassetDataParam(ref cassetData, selectItem.Tag.ToString() + "\\CassetData.xml"))
                                    {
                                        try
                                        {
                                            if (treeView_cassets.Nodes.Cast<TreeNode>().FirstOrDefault(s => s.Text.Equals(cassetData.CassetName)) != null)
                                            {
                                                Log.Debug("窗体中已存在相同的料片信息");
                                            }
                                            else
                                            {
                                                TreeNode treenode = new TreeNode();
                                                treenode.Text = "料框" + cassetData.CassetNo + ":" + cassetData.CassetName + "$" + cassetData.Station;
                                                treenode.Name = "料框" + cassetData.CassetNo + ":" + cassetData.CassetName + "$" + cassetData.Station;
                                                int nodeColorIndex = (CurNodeColor + 1) % TreeNodeColors.Count;
                                                CurNodeColor = nodeColorIndex;
                                                treenode.BackColor = TreeNodeColors[nodeColorIndex];
                                                List<string> data = cassetData.Data;
                                                string headText = cassetData.HeadText;

                                                resultHelper.ResultHelperParam.cassetDatas.Add(cassetData);
                                                FormResultCol formResultCol = new FormResultCol(cassetData, resultHelper, CloseCassetForm, ShowDetailInfoForm, ShowReviewForm);
                                                formResultCol.Dock = DockStyle.Fill;
                                                formResultCol.Show();
                                                treenode.Tag = formResultCol;
                                                treeView_cassets.Nodes.Add(treenode);

                                            }

                                        }
                                        catch (Exception ex)
                                        {
                                            Log.Error("添加料框信息异常");
                                            Log.Exception(ex);
                                        }
                                    }
                                    else
                                    {
                                        Log.Error("读取料盒信息异常");
                                    }
                                }
                                else if (rbtn_waferIDType.Checked)
                                {
                                    if (!File.Exists(selectItem.ToolTipText + "\\CassetData.xml"))
                                    {
                                        Log.Error("文件不存在:" + selectItem.ToolTipText + "\\CassetData.xml");
                                        return;
                                    }
                                    if (resultHelper.ReadCassetDataParam(ref cassetData, selectItem.ToolTipText + "\\CassetData.xml"))
                                    {
                                        try
                                        {
                                            if (treeView_cassets.Nodes.Cast<TreeNode>().FirstOrDefault(s => s.Text.Equals(cassetData.CassetName)) != null)
                                            {
                                                Log.Debug("窗体中已存在相同的料片信息");
                                            }
                                            else
                                            {
                                                TreeNode treenode = new TreeNode();
                                                treenode.Text = "料框" + cassetData.CassetNo + ":" + cassetData.CassetName + "$" + cassetData.Station;
                                                treenode.Name = "料框" + cassetData.CassetNo + ":" + cassetData.CassetName + "$" + cassetData.Station;
                                                int nodeColorIndex = (CurNodeColor + 1) % TreeNodeColors.Count;
                                                CurNodeColor = nodeColorIndex;
                                                treenode.BackColor = TreeNodeColors[nodeColorIndex];
                                                List<string> data = cassetData.Data;
                                                string headText = cassetData.HeadText;
                                                resultHelper.ResultHelperParam.cassetDatas.Add(cassetData);
                                                FormResultCol formResultCol = new FormResultCol(cassetData, resultHelper, CloseCassetForm, ShowDetailInfoForm, ShowReviewForm);
                                                formResultCol.Dock = DockStyle.Fill;
                                                formResultCol.Show();
                                                treenode.Tag = formResultCol;
                                                treeView_cassets.Nodes.Add(treenode);

                                            }

                                        }
                                        catch (Exception ex)
                                        {
                                            Log.Error("添加料框信息异常");
                                            Log.Exception(ex);
                                        }
                                    }
                                    else
                                    {
                                        Log.Error("读取料盒信息异常");
                                    }
                                }
                            }
                            break;
                        default:
                            break;
                    }
                    #endregion

                    lsw_findItem.Items.Remove(selectItem);
                }
            }
        }

        private void rbtn_cassetIDType_CheckedChanged(object sender, EventArgs e)
        {
            lsw_findItem.Items.Clear();
        }

        private void treeView_cassets_ControlAdded(object sender, ControlEventArgs e)
        {
            try
            {
                string name = e.Control.Text;
                Log.Info("添加料盒名称为:" + name);
            }
            catch (Exception ex)
            {
                Log.Error("添加料盒时出现异常" + ex.Message);
                Log.Exception(ex);
            }
        }

        private void treeView_cassets_ControlRemoved(object sender, ControlEventArgs e)
        {
            try
            {
                string name = e.Control.Text;
                Log.Info("移除料盒名称为:" + name);
            }
            catch (Exception ex)
            {
                Log.Error("移除料盒时出现异常" + ex.Message);
                Log.Exception(ex);
            }

        }

        private void treeView_cassets_AfterSelect(object sender, TreeViewEventArgs e)
        {
            splitContainer2.Panel2.Controls.Clear();
            if (e.Node.Tag != null)
            {
                if (e.Node.Tag is FormResultCol)
                {
                    FormResultCol formResultCol = (FormResultCol)e.Node.Tag;

                    splitContainer2.Panel2.Controls.Add(formResultCol);
                }
                else if (e.Node.Tag is FormSingleWaferResultCol)
                {
                    FormSingleWaferResultCol formResultCol = (FormSingleWaferResultCol)e.Node.Tag;
                    //formResultCol.Dock = DockStyle.Fill;
                    //formResultCol.Show();
                    splitContainer2.Panel2.Controls.Add(formResultCol);
                }

            }
        }

        private void tsbtn_Upload_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("是否改变上传文件状态？？？", "提示", MessageBoxButtons.YesNo))
            {
                if (resultHelper.ResultHelperParam.IsUpload)
                {
                    resultHelper.ResultHelperParam.IsUpload = false;
                    tsbtn_Upload.BackColor = Color.Red;
                    tsbtn_Upload.Text = "文件不上传";
                }
                else
                {
                    resultHelper.ResultHelperParam.IsUpload = true;
                    tsbtn_Upload.BackColor = Color.Green;
                    tsbtn_Upload.Text = "文件上传";

                }
            }
        }

        private void treeView_cassets_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                Point clickPoint = new Point(e.X, e.Y);
                TreeNode currentNode = treeView_cassets.GetNodeAt(clickPoint);
                if (currentNode != null)
                {
                    treeView_cassets.SelectedNode = currentNode;
                    ctms_RemovedCasset.Show(treeView_cassets, e.Location);
                }
            }
        }

        private void ceshiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CassetData cassetData = resultHelper.ResultHelperParam.cassetDatas[treeView_cassets.SelectedNode.Index];
            CloseCassetForm(cassetData.CassetName, cassetData.CassetNo, cassetData.Station);
        }
    }
}
