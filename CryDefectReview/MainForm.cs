using PublicFuctionMeth;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WaferDisp;

namespace CryDefectReview
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            //toolStrip1.KeyPreview = true;
            //logForm1.AttachForm(Log.log);
        }
        CryDefectReviewHelper helper;

        FormCryDefectAnalyze formCryDefectReviewForm;

        Action<Keys> A_keyActice;

        FileSystemWatcher fileWatch = new FileSystemWatcher();
        FileSystemWatcher defaultFileWatch = new FileSystemWatcher();

        List<FileSystemWatcher> ItemFileWatchs = new List<FileSystemWatcher>();

        int ItemFileWatchsNum = 10;


        private void Form1_Load(object sender, EventArgs e)
        {
            helper = new CryDefectReviewHelper();
            //日志对象绑定窗口

            //Init();
        }

        public void Init()
        {
            DirectoryInfo dicInfo = new DirectoryInfo(helper.cryDefectReviewHelperParam.OriPath);
            DirectoryInfo[] dictInfo1 = dicInfo.GetDirectories();
            foreach (DirectoryInfo item in dictInfo1)
            {
                TreeNode tn = new TreeNode(item.Name);
                DirectoryInfo[] dictInfo2 = item.GetDirectories();
                foreach (DirectoryInfo item1 in dictInfo2)
                {
                    TreeNode tn1 = new TreeNode(item1.Name);
                    tn.Nodes.Add(tn1);
                }
                trvw_recordReviewList.Nodes.Add(tn);
            }

            trvw_recordReviewList.ExpandAll();



            #region 主文件夹监控
            // 设置要监控的文件夹路径  
            fileWatch.Path = helper.cryDefectReviewHelperParam.OriPath;

            // 启用监控文件夹内文件的创建  
            fileWatch.NotifyFilter = NotifyFilters.DirectoryName;

            // 订阅Created事件，当有新文件夹创建时触发  
            fileWatch.Created += OnCreated;

            // 开始监控  
            fileWatch.EnableRaisingEvents = true;
            #endregion

            if (Directory.Exists(helper.cryDefectReviewHelperParam.OriPath + "\\DefaultCasset$AOI\\"))
            {
                defaultFileWatch.Path = helper.cryDefectReviewHelperParam.OriPath + "\\DefaultCasset$AOI\\";
                // 启用监控文件夹内文件的创建  
                defaultFileWatch.NotifyFilter = NotifyFilters.DirectoryName;

                // 订阅Created事件，当有新文件夹创建时触发  
                defaultFileWatch.Created += OnCreatedDefault;

                // 开始监控  
                defaultFileWatch.EnableRaisingEvents = true;

                TreeNode tn_node = new TreeNode("DefaultCasset$AOI");
                trev_reciewWaferList.Invoke(new Action(() => { trev_reciewWaferList.Nodes.Add(tn_node); }));
            }

        }
        // 文件夹创建事件处理程序  
        private void OnCreated(object source, FileSystemEventArgs e)
        {
            // 检查是否是文件夹被创建  
            if (Directory.Exists(e.FullPath))
            {
                Log.Info("监控到新文件夹:" + e.Name);

                TreeNode tn_node = new TreeNode(e.Name);
                trev_reciewWaferList.Invoke(new Action(() => { trev_reciewWaferList.Nodes.Add(tn_node); }));

                // 递归地添加新创建的文件夹的监控  
                AddWatcherRecursively(e.FullPath);

                DirectoryInfo dirs = new DirectoryInfo(e.FullPath);
                DirectoryInfo[] dirItems = dirs.GetDirectories();
                for (int i = 0; i < dirItems.Count(); i++)
                {
                    trev_reciewWaferList.Invoke(new Action(() => { tn_node.Nodes.Add(new TreeNode(dirItems[i].Name)); }));
                }

            }
        }
        private void OnCreatedDefault(object source, FileSystemEventArgs e)
        {
            // 检查是否是文件夹被创建  
            if (Directory.Exists(e.FullPath))
            {
                Log.Info("监控到新文件夹:" + e.Name);

                // 检查是否是文件夹被创建  
                if (Directory.Exists(e.FullPath))
                {
                    string[] path = e.FullPath.Split('\\');

                    string cassID = path[path.Length - 2];

                    TreeNode parentNode = null;
                    foreach (TreeNode item in trev_reciewWaferList.Nodes)
                    {
                        if (item.Text == cassID)
                        {
                            parentNode = item;
                            break;
                        }
                    }

                    if (parentNode != null)
                    {
                        TreeNode tn_node = new TreeNode(e.Name);
                        trev_reciewWaferList.Invoke(new Action(() => { parentNode.Nodes.Add(tn_node); }));
                    }
                }

            }
        }
        // 递归添加FileSystemWatcher以监控新创建的文件夹  
        private void AddWatcherRecursively(string folderPath)
        {
            if (ItemFileWatchs.Count > ItemFileWatchsNum)
            {
                FileSystemWatcher obj = ItemFileWatchs.First();
                ItemFileWatchs.Remove(obj);
                obj.Dispose();

                Log.Info("移除多余文件夹监控:" + obj.Path);

            }

            FileSystemWatcher watcher = new FileSystemWatcher();

            // 设置新创建的文件夹为监控路径  
            watcher.Path = folderPath;

            // 设置监控过滤器  
            watcher.NotifyFilter = NotifyFilters.DirectoryName;

            // 订阅文件夹创建事件  
            watcher.Created += ItemOnCreated;

            // 开始监控新创建的文件夹  
            watcher.EnableRaisingEvents = true;

            ItemFileWatchs.Add(watcher);

        }

        // 文件夹创建事件处理程序  
        private void ItemOnCreated(object source, FileSystemEventArgs e)
        {
            // 检查是否是文件夹被创建  
            if (Directory.Exists(e.FullPath))
            {
                string[] path = e.FullPath.Split('\\');

                string cassID = path[path.Length - 2];

                TreeNode parentNode = null;
                foreach (TreeNode item in trev_reciewWaferList.Nodes)
                {
                    if (item.Text == cassID)
                    {
                        parentNode = item;
                        break;
                    }
                }

                if (parentNode != null)
                {
                    TreeNode tn_node = new TreeNode(e.Name);
                    trev_reciewWaferList.Invoke(new Action(() => { parentNode.Nodes.Add(tn_node); }));
                }
            }
        }


        public void Combine(WaferInspectMesCol globalWaferInspectMesCol)
        {
            WaferGrid waferGrid_map = new WaferGrid();

            OutReportManager.OutResultFileHelper outResultFileHelper;
            InspectDataSummary.WaferStatue waferStatue;
            try
            {
                double InspectAllNum = 0;
                double InspectOKNum = 0;
                double InspectNGNum = 0;

                string ResultColPath = helper.cryDefectReviewHelperParam.ResultColPath;
                string OriDataPath = helper.cryDefectReviewHelperParam.OriPath;

                string cassetID = globalWaferInspectMesCol.CassetID;
                string waferID = globalWaferInspectMesCol.WaferID;
                string station = globalWaferInspectMesCol.Station;

                int readTime = 0;
                string mes = "";
                //读出料片数据
                do
                {
                    System.Threading.Thread.Sleep(500);
                    waferStatue = XmlSerializer<InspectDataSummary.WaferStatue>.Load(OriDataPath + "\\" + globalWaferInspectMesCol.CassetID + "$" + globalWaferInspectMesCol.Station + "\\" + globalWaferInspectMesCol.WaferID + "\\WaferData.xml");
                    readTime++;
                } while (waferStatue == null && readTime < 3);
                if (waferStatue == null)
                {
                    Log.Error("获取料片检测数据失败");
                    return;
                }
                waferStatue.WaferID = globalWaferInspectMesCol.WaferID;

                if (!waferStatue.UnAllowInspect)
                {
                    waferStatue.m_stfinshChipInfo.chipInfosCombineDatas.Clear();

                    if (!Directory.Exists(helper.cryDefectReviewHelperParam.RecipeModelPath))
                    {
                        Log.Error("未找到配方模板的文件夹" + helper.cryDefectReviewHelperParam.RecipeModelPath + "||请检查对应路径是否存在或者映射关系是否丢失！！");
                        return;
                    }
                    if (!Directory.Exists(helper.cryDefectReviewHelperParam.RecipeModelPath + "\\" + waferStatue.RecipeParamModelName))
                    {
                        Log.Error("未找到配方模板的文件夹" + helper.cryDefectReviewHelperParam.RecipeModelPath + "\\" + waferStatue.RecipeParamModelName);
                        return;
                    }
                    Log.Info("开始进行合档,使用配方参数模板" + helper.cryDefectReviewHelperParam.RecipeModelPath + "\\" + waferStatue.RecipeParamModelName);
                    string RecipeParamModelFilePath = helper.cryDefectReviewHelperParam.RecipeModelPath + "\\" + waferStatue.RecipeParamModelName;
                    outResultFileHelper = new OutReportManager.OutResultFileHelper(RecipeParamModelFilePath);
                    foreach (var item in outResultFileHelper.outReportHelperParam.probeFiles)
                    {
                        if (item is OutReportManager.ProbeFile.ISourceFileCombine)
                        {
                            OutReportManager.ProbeFile.ISourceFileCombine sourceFile = item as OutReportManager.ProbeFile.ISourceFileCombine;

                            if (!sourceFile.IsDataFileExit(OriDataPath, globalWaferInspectMesCol.WaferID, waferStatue.DeviceNameid, waferStatue.RecipeName, globalWaferInspectMesCol.CassetID, globalWaferInspectMesCol.Station,out  mes))
                            {
                                //设置料片状态
                                Log.Error("找不到来源档，停止合档输出数据");
                                return;
                            }
                        }
                    }

                    Log.Info("开始进行合档,输出数据" + globalWaferInspectMesCol.WaferID);


                    PublicFuctionMeth.GenMapNameAdd genMapNameAdd = null;
                    if (!PublicFuctionMeth.GenMapNameAdd.Load(RecipeParamModelFilePath, out genMapNameAdd, out mes))
                    {
                        Log.Error("获取Map生成参数失败,请检查路径与参数:" + RecipeParamModelFilePath + mes);
                        return;
                    }
                    PublicFuctionMeth.UpLoadDataFileParam upLoadDataFileParam = null;
                    if (!PublicFuctionMeth.UpLoadDataFileParam.Load(RecipeParamModelFilePath, out upLoadDataFileParam, out mes))
                    {
                        Log.Error("获取关联参数失败,请检查路径与参数:" + RecipeParamModelFilePath + mes);
                        return;
                    }

                    #region 生成名称
                    string mapName = "";
                    try
                    {
                        if (genMapNameAdd.appendTypes.Count == 0)
                        {
                            mapName += waferStatue.WaferID;
                        }
                        else
                        {
                            for (int i = 0; i < genMapNameAdd.appendTypes.Count; i++)
                            {
                                switch (genMapNameAdd.appendTypes[i])
                                {
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.片号:
                                        mapName += waferStatue.WaferID;
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.镭刻码:
                                        mapName += waferStatue.LaserWaferID;
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.站点:
                                        mapName += waferStatue.WaferStation;
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.工序:
                                        mapName += waferStatue.WaferProcess;
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.品名:
                                        mapName += waferStatue.RecipeName;
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.批号:
                                        mapName += waferStatue.CassetID;
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.月日时分秒:
                                        mapName += waferStatue.InspectEndTime.ToString("MMddHHmmss");
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.年月日时分秒:
                                        mapName += waferStatue.InspectEndTime.ToString("yyyyMMddHHmmss");
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.机台号:
                                        mapName += waferStatue.MachineID;
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.LotNumber:
                                        mapName += "LotNumber";
                                        break;
                                    default:
                                        break;
                                }
                                if (i != genMapNameAdd.appendTypes.Count - 1)
                                {
                                    mapName += genMapNameAdd.AppendSymbol;
                                }
                            }
                        }

                        mapName += genMapNameAdd.Subffix;

                    }
                    catch (Exception ex)
                    {
                        mapName = "GenMapNameError";
                    }
                    #endregion
                    #region 检测结果相关统计

                    if (globalWaferInspectMesCol.InspectMap != null && globalWaferInspectMesCol.InspectMap.Count > 0)
                    {
                        PublicFuctionMeth.WaferMapOp.AnalyzeWaferNum(globalWaferInspectMesCol.InspectMap, out InspectAllNum, out InspectNGNum, out InspectOKNum);
                        waferStatue.m_stfinshChipInfo.list_InspectedChipInfo.Clear();
                        foreach (var item in globalWaferInspectMesCol.InspectMap)
                        {
                            waferStatue.m_stfinshChipInfo.list_InspectedChipInfo.Add(item.Clone());
                        }
                    }
                    #endregion

                    #region 公共数据生成
                    waferStatue.resultDispInfo = new OutReportManager.ResultDispInfo();
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.产品ID.ToString(), waferStatue.WaferID));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.产品批号_料盒ID.ToString(), waferStatue.CassetID));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.操作员名称.ToString(), waferStatue.OperatorID));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.机台编号.ToString(), waferStatue.MachineID));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.配方名称.ToString(), waferStatue.RecipeName));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.层号.ToString(), waferStatue.LayerNo));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测总数.ToString(), InspectAllNum));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测OK数.ToString(), InspectOKNum));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测NG数.ToString(), InspectNGNum));
                    if (InspectAllNum > 0)
                    {
                        waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测良率.ToString(), (InspectOKNum / InspectAllNum) * 100));
                    }
                    else
                    {
                        waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测良率.ToString(), -1));
                    }


                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测开始时间_年月日时分秒.ToString(), waferStatue.InspectStartTime.ToString("yyyy/MM/dd HH:mm:ss")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测开始时间_日月年时分秒.ToString(), waferStatue.InspectStartTime.ToString("dd/MM/yyyy HH:mm:ss")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测开始时间年月日时分秒.ToString(), waferStatue.InspectStartTime.ToString("yyyyMMddHHmmss")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测开始时间_年月日时分.ToString(), waferStatue.InspectStartTime.ToString("yyyy/MM/dd HH:mm")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测开始时间_年月日.ToString(), waferStatue.InspectStartTime.ToString("yyyy_MM_dd")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测开始时间_年月日_格式1.ToString(), waferStatue.InspectStartTime.ToString("yyyy/MM/dd")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测开始时间_年月日_横杠.ToString(), waferStatue.InspectStartTime.ToString("yyyy-MM-dd")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测开始时间_年月.ToString(), waferStatue.InspectStartTime.ToString("yyyy年MM月")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测开始时间_时分秒.ToString(), waferStatue.InspectStartTime.ToString("HH:mm:ss")));

                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测结束时间_年月日时分秒.ToString(), waferStatue.InspectEndTime.ToString("yyyy/MM/dd HH:mm:ss")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测结束时间_日月年时分秒.ToString(), waferStatue.InspectEndTime.ToString("dd/MM/yyyy HH:mm:ss")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测结束时间年月日时分秒.ToString(), waferStatue.InspectEndTime.ToString("yyyyMMddHHmmss")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测结束时间_年月日时分.ToString(), waferStatue.InspectEndTime.ToString("yyyy/MM/dd HH:mm")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测结束时间_年月日_格式1.ToString(), waferStatue.InspectEndTime.ToString("yyyy/MM/dd")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测结束时间_年月日_横杠.ToString(), waferStatue.InspectEndTime.ToString("yyyy-MM-dd")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测结束时间_年月日.ToString(), waferStatue.InspectEndTime.ToString("yyyy_MM_dd")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测结束时间_年月.ToString(), waferStatue.InspectEndTime.ToString("yyyy年MM月")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测结束时间_时分秒.ToString(), waferStatue.InspectEndTime.ToString("HH:mm:ss")));

                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.运行时间.ToString(), waferStatue.InspectTime));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.运行时间_分秒毫秒.ToString(), (Convert.ToDouble(waferStatue.InspectTime) / 1000)));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.运行时间_标准式.ToString(), waferStatue.InspectTime_标准式));
                    int hour = DateTime.Now.Hour;
                    if (hour >= 8 && hour < 20)
                    {
                        waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.班次符8_20_20_8.ToString(), "A"));
                    }
                    else
                    {
                        waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.班次符8_20_20_8.ToString(), "B"));
                    }

                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.晶圆衬底角度差.ToString(), waferStatue.WaferPhiDiff));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.镭刻ID.ToString(), waferStatue.LaserWaferID));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.判断结果.ToString(), ""));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.判断日志.ToString(), ""));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.芯片刻号.ToString(), waferStatue.ICChipID));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.站点.ToString(), waferStatue.WaferStation));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.工序.ToString(), waferStatue.WaferProcess));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.产品型号.ToString(), waferStatue.ProductType));
                    #endregion

                    #region 统计输出报表
                    try
                    {
                        string resultFileColDir = ResultColPath + "\\" + cassetID + "$" + station + "\\" + waferID;
                        outResultFileHelper.OutNeedFile(waferStatue.resultDispInfo, waferStatue.m_stfinshChipInfo, OriDataPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID, out waferStatue.OutResultFileDatas,null ,out mes,resultFileColDir);
                    }
                    catch (Exception ex)
                    {
                        Log.Error("生成报表输出对象异常");
                        Log.Exception(ex);
                    }
                    Log.Info("输出数据完成,开始生成Map" + waferStatue.WaferID);

                    #endregion
                    #region 正检圆饼图生成

                    string[] datas = waferStatue.resultDispInfo.JudgeMes.Split('-');
                    mes = "";
                    foreach (string item in datas)
                    {
                        mes += item + "\r\n";
                    }
                    //3，生成圆饼图
                    if (waferStatue.m_stfinshChipInfo.list_FontChipInfo.Count > 0)
                    {
                        waferGrid_map.SetMapConfig(helper.cryDefectReviewHelperParam.mMapFormatSettingAOI);
                        waferGrid_map.UpdateMap(waferStatue.m_stfinshChipInfo.list_FontChipInfo.Cast<DataStructureBase.ChipInfoBase>().ToList());
                        waferGrid_map.ShowInfo(mes, 6);
                        System.Drawing.Bitmap bitmap = waferGrid_map.ExportMapImage();


                        string savePath = OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\AOIMapImg\\" + waferID + ".bmp";
                        string savePathForOutline = ResultColPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\AOIMapImgFlag" + mapName;
                        try
                        {
                            if (!Directory.Exists(OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\AOIMapImg\\"))
                            {
                                Directory.CreateDirectory(OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\AOIMapImg\\");
                            }
                            bitmap.Save(savePath, System.Drawing.Imaging.ImageFormat.Png);
                            if (!Directory.Exists(ResultColPath + "\\" + cassetID + "$" + station + "\\" + waferID))
                            {
                                Directory.CreateDirectory(ResultColPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\");
                            }
                            bitmap.Save(savePathForOutline, System.Drawing.Imaging.ImageFormat.Png);
                            bitmap.Dispose();
                        }
                        catch (Exception ex)
                        {
                            Log.Error("生成正检Map图异常");
                            Log.Exception(ex);
                            bitmap.Dispose();
                        }

                    }
                    #endregion

                }
                else
                {
                    Log.Info("无检测流程！！");
                }

                waferGrid_map.Dispose();
                outResultFileHelper = null;
                waferGrid_map = null;


                foreach (TreeNode item in trev_reciewWaferList.Nodes)
                {
                    if (item.Text == cassetID + "$" + station)
                    {
                        foreach (TreeNode itemNode in item.Nodes)
                        {
                            if (itemNode.Text == waferID)
                            {
                                trev_reciewWaferList.Invoke(new Action(() => { item.Nodes.Remove(itemNode); }));

                                bool isfind = false;
                                foreach (TreeNode a in trvw_recordReviewList.Nodes)
                                {
                                    if (a.Text == cassetID + "$" + station)
                                    {
                                        trvw_recordReviewList.Invoke(new Action(() => { a.Nodes.Add(new TreeNode(waferID)); }));
                                        isfind = true;
                                        break;
                                    }
                                }
                                if (!isfind)
                                {
                                    TreeNode parentNode = new TreeNode(cassetID + "$" + station);
                                    parentNode.Nodes.Add(new TreeNode(waferID));
                                    trvw_recordReviewList.Invoke(new Action(() => { trvw_recordReviewList.Nodes.Add(parentNode); }));
                                }
                                break;
                            }
                        }
                        break;
                    }
                }


                Log.Info("合档流程结束" + globalWaferInspectMesCol.WaferID);
                return;

            }
            catch (Exception ex)
            {
                waferGrid_map.Dispose();
                waferGrid_map = null;
                outResultFileHelper = null;
                waferStatue = null;
                return;
            }
        }

        public void MeasureResultOut(CryDefectReview.WaferInspectMesCol globalWaferInspectMesCol)
        {

            try
            {

                string ResultColPath = helper.cryDefectReviewHelperParam.ResultColPath;
                string OriDataPath = helper.cryDefectReviewHelperParam.OriPath;
                string recipeModelPath = helper.cryDefectReviewHelperParam.RecipeModelPath + "\\" + globalWaferInspectMesCol.RecipeModelName;
                if (!Directory.Exists(recipeModelPath))
                {
                    Log.Error("未找到配方模板,请检查配置路径是否正确！！" + recipeModelPath);
                    return;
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

                    OutReportManager.OutResultFileHelper outResultFileHelper = new OutReportManager.OutResultFileHelper(helper.cryDefectReviewHelperParam.RecipeModelPath + "\\" + globalWaferInspectMesCol.RecipeModelName);
                    outResultFileHelper.OutNeedMeasureFile(ref resultDispInfo, resultdata.list_MethorItemValue, resultdata.cryResult, resultbaseDir, out OutResultFileDatas, resultFileColDir);
                }
                catch (Exception ex)
                {
                    Log.Error("量测结果生成异常" + globalWaferInspectMesCol.WaferID);
                    return;
                }
                foreach (TreeNode item in trev_reciewWaferList.Nodes)
                {
                    if (item.Text == cassetID + "$" + station)
                    {
                        foreach (TreeNode itemNode in item.Nodes)
                        {
                            if (itemNode.Text == waferID)
                            {
                                trev_reciewWaferList.Invoke(new Action(() => { item.Nodes.Remove(itemNode); }));

                                bool isfind = false;
                                foreach (TreeNode a in trvw_recordReviewList.Nodes)
                                {
                                    if (a.Text == cassetID + "$" + station)
                                    {
                                        trvw_recordReviewList.Invoke(new Action(() => { a.Nodes.Add(new TreeNode(waferID)); }));
                                        isfind = true;
                                        break;
                                    }
                                }
                                if (!isfind)
                                {
                                    TreeNode parentNode = new TreeNode(cassetID + "$" + station);
                                    parentNode.Nodes.Add(new TreeNode(waferID));
                                    trvw_recordReviewList.Invoke(new Action(() => { trvw_recordReviewList.Nodes.Add(parentNode); }));
                                }
                                break;
                            }
                        }
                        break;
                    }
                }
                Log.Info("合档流程结束" + globalWaferInspectMesCol.WaferID);
                return;

            }
            catch (Exception ex)
            {
                return;
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Dispose();
        }

        private void tsbtn_setParam_Click(object sender, EventArgs e)
        {
            FormDefectCateGoryManager form = new FormDefectCateGoryManager(helper.cryDefectReviewHelperParam);
            form.Show();
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (A_keyActice != null)
            {
                A_keyActice(keyData);
            }
            return false;
            //return base.ProcessCmdKey(ref msg, keyData);
        }
        private void tsbtn_saveParam_Click(object sender, EventArgs e)
        {
            helper.SaveParam();
        }

        private void trev_reciewWaferList_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            TreeNode node = e.Node;
            if (node.Level == 1)
            {
                this.Invoke(new Action(() =>
                {
                    if (formCryDefectReviewForm != null)
                    {
                        formCryDefectReviewForm.Close();
                        formCryDefectReviewForm.Dispose();
                    }
                    gbx_operator.Controls.Clear();
                    TreeNode parentNode = node.Parent;
                    string cassetID = parentNode.Text.Split('$').First();
                    string station = parentNode.Text.Split('$').Last();
                    string waferID = node.Text;
                    if (!File.Exists(helper.cryDefectReviewHelperParam.OriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\WaferData.xml"))
                    {
                        Log.Error("无法加载检测对象数据;" + helper.cryDefectReviewHelperParam.OriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\WaferData.xml" + "--请检查该料片是否检测完成!!");
                        return;
                    }

                    InspectDataSummary.WaferStatue waferStatue = PublicFuctionMeth.XmlSerializer<InspectDataSummary.WaferStatue>.Load(helper.cryDefectReviewHelperParam.OriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\WaferData.xml");
                    if (waferStatue != null)
                    {
                        formCryDefectReviewForm = new FormCryDefectAnalyze(helper);
                        formCryDefectReviewForm.Show();
                        formCryDefectReviewForm.Dock = DockStyle.Fill;
                        formCryDefectReviewForm.FormBorderStyle = FormBorderStyle.None;
                        formCryDefectReviewForm.TopLevel = false;
                        A_keyActice = null;
                        A_keyActice += formCryDefectReviewForm.ProcessKey;
                        formCryDefectReviewForm.Recombine += Combine;
                        formCryDefectReviewForm.MeasureResultOut += MeasureResultOut;
                        gbx_operator.Controls.Add(formCryDefectReviewForm);


                        CryDefectReview.WaferInspectMesCol globalWaferInspectMesCol = new CryDefectReview.WaferInspectMesCol();
                        globalWaferInspectMesCol.WaferID = waferID;
                        globalWaferInspectMesCol.CassetID = cassetID;
                        globalWaferInspectMesCol.Station = station;
                        globalWaferInspectMesCol.lightCount = waferStatue.LightCount;
                        globalWaferInspectMesCol.RecipeName = waferStatue.RecipeName;
                        globalWaferInspectMesCol.MachineID = waferStatue.MachineID;
                        globalWaferInspectMesCol.RecipeModelName = waferStatue.RecipeParamModelName;
                        globalWaferInspectMesCol.IsAlign = waferStatue.IsAlign;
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
                        Log.Error("无法加载检测对象数据;" + helper.cryDefectReviewHelperParam.OriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\WaferData.xml" + "--请检查该料片是否检测完成!!");
                    }
                }));
            }
        }

        private void tsbtn_imgConvertSet_Click(object sender, EventArgs e)
        {
            ImageConvertCenter.ImageConvertHelper.Instance.SetParam();
        }



        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (A_keyActice != null)
            {
                A_keyActice(e.KeyCode);
            }
        }

        private void trvw_recordReviewList_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            TreeNode node = e.Node;
            if (node.Level == 1)
            {
                this.Invoke(new Action(() =>
                {
                    if (formCryDefectReviewForm != null)
                    {
                        formCryDefectReviewForm.Close();
                        formCryDefectReviewForm.Dispose();
                    }
                    gbx_operator.Controls.Clear();
                    TreeNode parentNode = node.Parent;
                    string cassetID = parentNode.Text.Split('$').First();
                    string station = parentNode.Text.Split('$').Last();
                    string waferID = node.Text;

                    //formCryDefectReviewForm.Recombine += CombineMap;
                    InspectDataSummary.WaferStatue waferStatue = PublicFuctionMeth.XmlSerializer<InspectDataSummary.WaferStatue>.Load(helper.cryDefectReviewHelperParam.OriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\WaferData.xml");
                    if (waferStatue != null)
                    {
                        formCryDefectReviewForm = new FormCryDefectAnalyze(helper);
                        formCryDefectReviewForm.Show();
                        formCryDefectReviewForm.Dock = DockStyle.Fill;
                        formCryDefectReviewForm.FormBorderStyle = FormBorderStyle.None;
                        formCryDefectReviewForm.TopLevel = false;
                        A_keyActice = null;
                        A_keyActice += formCryDefectReviewForm.ProcessKey;
                        formCryDefectReviewForm.Recombine += Combine;
                        gbx_operator.Controls.Add(formCryDefectReviewForm);


                        CryDefectReview.WaferInspectMesCol globalWaferInspectMesCol = new CryDefectReview.WaferInspectMesCol();
                        globalWaferInspectMesCol.WaferID = waferID;
                        globalWaferInspectMesCol.CassetID = cassetID;
                        globalWaferInspectMesCol.Station = station;
                        globalWaferInspectMesCol.lightCount = waferStatue.LightCount;
                        globalWaferInspectMesCol.RecipeName = waferStatue.RecipeName;
                        globalWaferInspectMesCol.MachineID = waferStatue.MachineID;
                        globalWaferInspectMesCol.RecipeModelName = waferStatue.RecipeParamModelName;
                        globalWaferInspectMesCol.IsAlign = waferStatue.IsAlign;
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
                        Log.Error("无法加载检测对象数据;" + helper.cryDefectReviewHelperParam.OriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\WaferData.xml" + "--请检查该料片是否检测完成!!");
                    }
                }));
            }
        }

        private void txt_searchRecipe_TextChanged(object sender, EventArgs e)
        {
            string searchFlag = txt_searchMes.Text;
            if (searchFlag != string.Empty)
            {
                trvw_findWafers.Nodes.Clear();
                List<CassetDir> cassetDirs = new List<CassetDir>();
        
                DirectoryInfo dirInfo = new DirectoryInfo(helper.cryDefectReviewHelperParam.OriPath);
                if (dirInfo.Exists)
                {
                    DirectoryInfo[] dirInfo1Casset = dirInfo.GetDirectories();
                    foreach (var item in dirInfo1Casset)
                    {
                        IEnumerable<DirectoryInfo> item1= item.GetDirectories().Where(s => s.Name.Contains(searchFlag));
                        if (item1.Count()==0)
                        {
                            continue;
                        }
                        CassetDir cass = new CassetDir(item.Name);
                        foreach (var item2 in item1)
                        {
                            cass.WaferIDs.Add(item2.Name);
                        }
                        cassetDirs.Add(cass);
                    }

                    foreach (var item in cassetDirs)
                    {
                        TreeNode tn = new TreeNode(item.CassetID);
                        foreach (var id in item.WaferIDs)
                        {
                            TreeNode tn1 = new TreeNode(id);
                            tn.Nodes.Add(tn1);
                        }
                        trvw_findWafers.Nodes.Add(tn);
                    }

                }
                
            }
       
        }

        class CassetDir
        {
            public CassetDir(string id)
            {
                CassetID = id;
            }
            public string CassetID { get; set; }
            public List<string> WaferIDs { get; set; } = new List<string>();
        }

        private void trvw_findWafers_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            TreeNode node = e.Node;
            if (node.Level == 1)
            {
                this.Invoke(new Action(() =>
                {
                    if (formCryDefectReviewForm != null)
                    {
                        formCryDefectReviewForm.Close();
                        formCryDefectReviewForm.Dispose();
                    }
                    gbx_operator.Controls.Clear();
                    TreeNode parentNode = node.Parent;
                    string cassetID = parentNode.Text.Split('$').First();
                    string station = parentNode.Text.Split('$').Last();
                    string waferID = node.Text;

                    //formCryDefectReviewForm.Recombine += CombineMap;
                    InspectDataSummary.WaferStatue waferStatue = PublicFuctionMeth.XmlSerializer<InspectDataSummary.WaferStatue>.Load(helper.cryDefectReviewHelperParam.OriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\WaferData.xml");
                    if (waferStatue != null)
                    {
                        formCryDefectReviewForm = new FormCryDefectAnalyze(helper);
                        formCryDefectReviewForm.Show();
                        formCryDefectReviewForm.Dock = DockStyle.Fill;
                        formCryDefectReviewForm.FormBorderStyle = FormBorderStyle.None;
                        formCryDefectReviewForm.TopLevel = false;
                        A_keyActice = null;
                        A_keyActice += formCryDefectReviewForm.ProcessKey;
                        formCryDefectReviewForm.Recombine += Combine;
                        gbx_operator.Controls.Add(formCryDefectReviewForm);


                        CryDefectReview.WaferInspectMesCol globalWaferInspectMesCol = new CryDefectReview.WaferInspectMesCol();
                        globalWaferInspectMesCol.WaferID = waferID;
                        globalWaferInspectMesCol.CassetID = cassetID;
                        globalWaferInspectMesCol.Station = station;
                        globalWaferInspectMesCol.lightCount = waferStatue.LightCount;
                        globalWaferInspectMesCol.RecipeName = waferStatue.RecipeName;
                        globalWaferInspectMesCol.MachineID = waferStatue.MachineID;
                        globalWaferInspectMesCol.RecipeModelName = waferStatue.RecipeParamModelName;
                        globalWaferInspectMesCol.IsAlign = waferStatue.IsAlign;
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
                        Log.Error("无法加载检测对象数据;" + helper.cryDefectReviewHelperParam.OriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\WaferData.xml" + "--请检查该料片是否检测完成!!");
                    }
                }));
            }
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


            string dataPath = helper.cryDefectReviewHelperParam.OriPath;
            trvw_findWafers.Nodes.Clear();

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
                        TreeNode tn_casset = new TreeNode(item.Name);
                     
                        DirectoryInfo[] wafers = item.GetDirectories();
                        foreach (var dir_Wafer in wafers)
                        {
                            TreeNode tn_wafer = new TreeNode(dir_Wafer.Name);
                          
                            tn_casset.Nodes.Add(tn_wafer);
                        }
                     
                        trvw_findWafers.Nodes.Add(tn_casset);
                    }
                }
                else if (rbtn_recipeSearch.Checked)
                {
                    foreach (DirectoryInfo item in aimInfo)
                    {
                        if (File.Exists(item.FullName + "\\CassetData.xml"))
                        {
                            string RecipeName = "";
                            string workMes = "";
                            if (!PublicFuctionMeth.PublicFuctionMeths.ReadXmlFileNode(item.FullName + "\\CassetData.xml", "/CassetData/recipeName", out RecipeName, out workMes))
                            {
                                Log.Error(mes);
                                return;
                            } 
                            if (RecipeName == mes)
                            {
                                TreeNode tn_casset = new TreeNode(item.Name);
                                DirectoryInfo[] wafers = item.GetDirectories();
                                foreach (var dir_Wafer in wafers)
                                {
                                    TreeNode tn_wafer = new TreeNode(dir_Wafer.Name);
                                
                                    tn_casset.Nodes.Add(tn_wafer);
                                }
                                trvw_findWafers.Nodes.Add(tn_casset);
                            }
                        }
                    }
                }
            }
            else if (rbtn_waferIDType.Checked)
            {
                foreach (DirectoryInfo cassetDirItem in aimInfo)
                {
                    if (rbtn_id.Checked)
                    {
                        List<DirectoryInfo> aimDirInfos = cassetDirItem.GetDirectories().Where(s => s.Name.Contains(mes)).ToList();
                        TreeNode tn_casset;
                        if (aimDirInfos.Count>0)
                        {
                            tn_casset = new TreeNode(cassetDirItem.Name);
                            foreach (DirectoryInfo item in aimDirInfos)
                            {
                                TreeNode tn_wafer = new TreeNode(item.Name);
                                tn_casset.Nodes.Add(tn_wafer);
                            }
                            trvw_findWafers.Nodes.Add(tn_casset);
                        }
                        
                    }
                    else if (rbtn_recipeSearch.Checked)
                    {
                        InspectDataSummary.WaferStatue waferStatue = new InspectDataSummary.WaferStatue();
                        TreeNode tn_casset = new TreeNode(cassetDirItem.Name);
                        bool findOne = false;
                        foreach (DirectoryInfo item in cassetDirItem.GetDirectories())
                        {
                          
                            if (File.Exists(item.FullName + "\\WaferData.xml"))
                            {
                                waferStatue = PublicFuctionMeth.XmlSerializer<InspectDataSummary.WaferStatue>.Load(item.FullName + "\\WaferData.xml");

                                if (waferStatue.RecipeName == mes)
                                {
                                    TreeNode tn_wafer = new TreeNode(item.Name);
                                    tn_casset.Nodes.Add(tn_wafer);
                                    findOne = true;
                                }
                            }
                        }
                        if (findOne)
                        {
                            trvw_findWafers.Nodes.Add(tn_casset);
                        }
                    }
                }
            }
        }

        private void trvw_findWafers_NodeMouseDoubleClick_1(object sender, TreeNodeMouseClickEventArgs e)
        {
            TreeNode node = e.Node;
            if (node.Level == 1)
            {
                this.Invoke(new Action(() =>
                {
                    if (formCryDefectReviewForm != null)
                    {
                        formCryDefectReviewForm.Close();
                        formCryDefectReviewForm.Dispose();
                    }
                    gbx_operator.Controls.Clear();
                    TreeNode parentNode = node.Parent;
                    string cassetID = parentNode.Text.Split('$').First();
                    string station = parentNode.Text.Split('$').Last();
                    string waferID = node.Text;
                    if (!File.Exists(helper.cryDefectReviewHelperParam.OriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\WaferData.xml"))
                    {
                        Log.Error("无法加载检测对象数据;" + helper.cryDefectReviewHelperParam.OriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\WaferData.xml" + "--请检查该料片是否检测完成!!");
                        return;
                    }

                    InspectDataSummary.WaferStatue waferStatue = PublicFuctionMeth.XmlSerializer<InspectDataSummary.WaferStatue>.Load(helper.cryDefectReviewHelperParam.OriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\WaferData.xml");
                    if (waferStatue != null)
                    {
                        formCryDefectReviewForm = new FormCryDefectAnalyze(helper);
                        formCryDefectReviewForm.Show();
                        formCryDefectReviewForm.Dock = DockStyle.Fill;
                        formCryDefectReviewForm.FormBorderStyle = FormBorderStyle.None;
                        formCryDefectReviewForm.TopLevel = false;
                        A_keyActice = null;
                        A_keyActice += formCryDefectReviewForm.ProcessKey;
                        formCryDefectReviewForm.Recombine += Combine;
                        formCryDefectReviewForm.MeasureResultOut += MeasureResultOut;
                        gbx_operator.Controls.Add(formCryDefectReviewForm);


                        CryDefectReview.WaferInspectMesCol globalWaferInspectMesCol = new CryDefectReview.WaferInspectMesCol();
                        globalWaferInspectMesCol.WaferID = waferID;
                        globalWaferInspectMesCol.CassetID = cassetID;
                        globalWaferInspectMesCol.Station = station;
                        globalWaferInspectMesCol.lightCount = waferStatue.LightCount;
                        globalWaferInspectMesCol.RecipeName = waferStatue.RecipeName;
                        globalWaferInspectMesCol.MachineID = waferStatue.MachineID;
                        globalWaferInspectMesCol.RecipeModelName = waferStatue.RecipeParamModelName;
                        globalWaferInspectMesCol.IsAlign = waferStatue.IsAlign;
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
                        Log.Error("无法加载检测对象数据;" + helper.cryDefectReviewHelperParam.OriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\WaferData.xml" + "--请检查该料片是否检测完成!!");
                    }
                }));
            }
        }
    }
}
