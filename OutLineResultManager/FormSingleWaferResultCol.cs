using DataStructure;
using ImageListViewDemo;
using InspectDataSummary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WaferDisp;
using static OutLineResultManager.CassetData;

namespace OutLineResultManager
{
  
    public enum WaferWorkSpace
    {
        检测结果收集窗体,
        NG结果收集,
    }
    public partial class FormSingleWaferResultCol : UserControl
    {
        class DataGridViewForWs : DataGridView
        {

            protected override void OnPaint(PaintEventArgs e)
            {

                try
                {
                    base.OnPaint(e);
                }
                catch
                {
                    Invalidate();

                }
            }

        }


        public FormSingleWaferResultCol(CassetData cassetData,OutLineResultHelper outLineResultHelper,Action<string,string,string> meth_closeForm,Action<string,string,string> meth_showDetailInfoForm)
        {
            InitializeComponent();
            this.imglsv_mapImg.ThumbnailSize = new Size(this.imglsv_mapImg.Width - 30, this.imglsv_mapImg.Width - 30);
            this.imglsv_mapImg.View = ImageListViewDemo.View.Thumbnails;

          

            A_FormClose += meth_closeForm;
            A_ShowDetailInfoForm += meth_showDetailInfoForm;
            this.outLineResultHelper = outLineResultHelper;
            this.cassetData = cassetData;
            Init();
        }
        public FormSingleWaferResultCol(CassetData cassetData, OutLineResultHelper outLineResultHelper, Action<string, string, string> meth_closeForm, Action<string, string, string> meth_showDetailInfoForm, Action<string, string, string> meth_showReviewForm)
        {
            InitializeComponent();
            this.imglsv_mapImg.ThumbnailSize = new Size(this.imglsv_mapImg.Width - 30, this.imglsv_mapImg.Width - 30);
            this.imglsv_mapImg.View = ImageListViewDemo.View.Thumbnails;

            A_FormClose += meth_closeForm;
            A_ShowDetailInfoForm += meth_showDetailInfoForm;
            A_ShowReviewForm += meth_showReviewForm;
            this.outLineResultHelper = outLineResultHelper;
            this.cassetData = cassetData;
            Init();
        }
        CassetData cassetData;
        OutLineResultHelper outLineResultHelper;
        DataGridViewRow selectRow;
        CassetData.WaferData selectWaferData;
        WaferWorkSpace mWaferWorkSpace;
        bool isCombining = false;
        /// <summary>
        /// 通知进行窗体关闭
        /// </summary>
        Action<string,string,string> A_FormClose;
        /// <summary>
        /// 切换详细信息窗体
        /// </summary>
        Action<string,string,string> A_ShowDetailInfoForm;
        /// <summary>
        /// 切换复判信息窗体
        /// </summary>
        Action<string, string, string> A_ShowReviewForm;

        public bool GetCombineState()
        {
            return isCombining;
        }
        public void DisposeData()
        {
            A_FormClose = null;
            A_ShowDetailInfoForm = null;
            A_ShowReviewForm = null;
            imglsv_mapImg.Dispose();
            dtgv_result.Dispose();
            dtgv_ngResult.Dispose();
          
        }
        public void SelectWafer(CassetData.WaferData wafer)
        {
            try
            {
                if (wafer != null && cassetData != null)
                {
                    int index = cassetData.waferDatas.ToList().FindIndex(s => (s.FinalWaferID == wafer.FinalWaferID && s.FinalWaferID != "") || s.OCRWaferID == wafer.OCRWaferID);
                    if (index >= 0)
                    {
                        dtgv_result.CurrentCell = dtgv_result[0, index];
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Exception(ex);
            }
        }
        public CassetData GetCassetData()
        {
            return this.cassetData;
        }
        void Init()
        {
            try
            {
                cassetData.waferDatas.ListChanged += WaferDatas_ListChanged;
                dtgv_result.DataSource = cassetData.waferDatas;
                cassetData.waferNGDatas.ListChanged += WaferNGDatas_ListChanged;
                dtgv_ngResult.DataSource = cassetData.waferNGDatas;


                dtgv_result.Columns.Remove("IsAlign");
                dtgv_result.Columns.Remove("OCRWaferID");
                dtgv_result.Columns.Remove("LaserWaferID");
                dtgv_result.Columns.Remove("ResultData");
                dtgv_result.Columns.Remove("CassetID");
                dtgv_result.AutoGenerateColumns = false;

                dtgv_ngResult.Columns.Remove("IsAlign");
                dtgv_ngResult.Columns.Remove("OCRWaferID");
                dtgv_ngResult.Columns.Remove("LaserWaferID");
                dtgv_ngResult.Columns.Remove("ResultData");
                dtgv_ngResult.Columns.Remove("CassetID");
                dtgv_ngResult.AutoGenerateColumns = false;

                mWaferWorkSpace = WaferWorkSpace.检测结果收集窗体;
            }
            catch (Exception ex)
            {
                Log.Error("加载批次窗体异常" + ex.ToString());
            }
          
        }
        void DispMap()
        {
            foreach (CassetData.WaferData item in cassetData.waferDatas)
            {
                string imgPath = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + item.CassetID + "$" + item.WaferStation + "\\" + item.OCRWaferID + "\\";
                string imgPath2 = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + item.CassetID + "$" + item.WaferStation + "\\" + item.FinalWaferID + "\\";
                switch (outLineResultHelper.ResultHelperParam.ShowImgType)
                {
                    case PublicFuctionMeth.FileType.AOIMapImg:
                        imgPath += PublicFuctionMeth.FileType.AOIMapImg.ToString() + "\\";
                        imgPath2 += PublicFuctionMeth.FileType.AOIMapImg.ToString() + "\\";
                        break;
                    case PublicFuctionMeth.FileType.CombineMapImg:
                        imgPath += PublicFuctionMeth.FileType.CombineMapImg.ToString() + "\\";
                        imgPath2 += PublicFuctionMeth.FileType.CombineMapImg.ToString() + "\\";
                        break;
                    case PublicFuctionMeth.FileType.FilterCombineMapImg:
                        imgPath += PublicFuctionMeth.FileType.FilterCombineMapImg.ToString() + "\\";
                        imgPath2 += PublicFuctionMeth.FileType.FilterCombineMapImg.ToString() + "\\";
                        break;
                    case PublicFuctionMeth.FileType.CombineOKMapImg:
                        imgPath += PublicFuctionMeth.FileType.CombineOKMapImg.ToString() + "\\";
                        imgPath2 += PublicFuctionMeth.FileType.CombineOKMapImg.ToString() + "\\";
                        break;
                    default:
                        break;
                }
            
                if (Directory.Exists(imgPath))
                {
                    AddImg(imgPath, item.OCRWaferID);
                }
                else if (Directory.Exists(imgPath2))
                {
                    AddImg(imgPath2, item.FinalWaferID);
                }
                else
                {
                    switch (outLineResultHelper.ResultHelperParam.ShowImgType)
                    {
                        case PublicFuctionMeth.FileType.AOIMapImg:
                            imgPath = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + item.CassetID + "$" + item.WaferStation + "\\" + item.LaserWaferID + "\\" + PublicFuctionMeth.FileType.AOIMapImg.ToString() + "\\";
                            break;
                        case PublicFuctionMeth.FileType.CombineMapImg:
                            imgPath = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + item.CassetID + "$" + item.WaferStation + "\\" + item.LaserWaferID + "\\" + PublicFuctionMeth.FileType.CombineMapImg.ToString() + "\\";
                            break;
                        case PublicFuctionMeth.FileType.FilterCombineMapImg:
                            imgPath = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + item.CassetID + "$" + item.WaferStation + "\\" + item.LaserWaferID + "\\" + PublicFuctionMeth.FileType.FilterCombineMapImg.ToString() + "\\";
                            break;
                        case PublicFuctionMeth.FileType.CombineOKMapImg:
                            imgPath = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + item.CassetID + "$" + item.WaferStation + "\\" + item.LaserWaferID + "\\" + PublicFuctionMeth.FileType.CombineOKMapImg.ToString() + "\\";
                            break;
                        default:
                            break;
                    }
                    AddImg(imgPath, item.LaserWaferID);
                }

            }
        }

        public bool GetNgMapPath(CassetData.WaferData item,out string path)
        {
            path = "";
            string Path1 = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + item.CassetID + "$" + item.WaferStation + "\\" + item.OCRWaferID + "\\";
            string Path2 = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + item.CassetID + "$" + item.WaferStation + "\\" + item.FinalWaferID + "\\";
            switch (outLineResultHelper.ResultHelperParam.ShowImgType)
            {
                case PublicFuctionMeth.FileType.AOIMapImg:
                    Path1 += PublicFuctionMeth.FileType.AOIMapImg.ToString() + "\\";
                    Path2 += PublicFuctionMeth.FileType.AOIMapImg.ToString() + "\\";
                    break;
                case PublicFuctionMeth.FileType.CombineMapImg:
                    Path1 += PublicFuctionMeth.FileType.CombineMapImg.ToString() + "\\";
                    Path2 += PublicFuctionMeth.FileType.CombineMapImg.ToString() + "\\";
                    break;
                case PublicFuctionMeth.FileType.FilterCombineMapImg:
                    Path1 += PublicFuctionMeth.FileType.FilterCombineMapImg.ToString() + "\\";
                    Path2 += PublicFuctionMeth.FileType.FilterCombineMapImg.ToString() + "\\";
                    break;
                case PublicFuctionMeth.FileType.CombineOKMapImg:
                    Path1 += PublicFuctionMeth.FileType.CombineOKMapImg.ToString() + "\\";
                    Path2 += PublicFuctionMeth.FileType.CombineOKMapImg.ToString() + "\\";
                    break;
                default:
                    break;
            }

            DirectoryInfo dir = new DirectoryInfo(Path1);
            if (dir.Exists)
            {
                FileInfo[] files = dir.GetFiles();
                if (files.Count() > 0)
                {
                    FileInfo needFile = files.FirstOrDefault(s => Path.GetFileNameWithoutExtension(s.Name).Equals(item.OCRWaferID));
                    if (needFile != null)
                    {
                        path = needFile.FullName;
                        return true;
                    }
                }
            }
           

            dir = new DirectoryInfo(Path2);
            if (dir.Exists)
            {
                FileInfo[] files = dir.GetFiles();
                if (files.Count() > 0)
                {
                    FileInfo needFile = files.FirstOrDefault(s => Path.GetFileNameWithoutExtension(s.Name).Equals(item.FinalWaferID));
                    if (needFile != null)
                    {
                        path = needFile.FullName;
                        return true;
                    }
                }
            }
            

            return false;
        }


        private void WaferDatas_ListChanged(object sender, ListChangedEventArgs e)
        {
            try
            {
                Color color;
                int index = 0;
               
                if (sender != null && e != null && e.PropertyDescriptor != null)
                {
                    foreach (var item in cassetData.waferDatas)
                    {
                        switch (item.Statue)
                        {
                            case WaferResultStatue.未匹配ID:
                                color = Color.Orange;
                                break;
                            case WaferResultStatue.文件夹缺失:
                                color = Color.OrangeRed;
                                break;
                            case WaferResultStatue.文件缺失:
                                color = Color.OrangeRed;
                                break;
                            case WaferResultStatue.离线合档中:
                                color = Color.Blue;
                                break;
                            case WaferResultStatue.ID匹配:
                                color = Color.SkyBlue;
                                break;
                            case WaferResultStatue.可上传:
                                if (item.InspectResult == "OK")
                                {
                                    color = Color.LightSeaGreen;
                                }
                                else
                                {
                                    color = Color.DarkRed;
                                }
                                break;
                            case WaferResultStatue.已上传:
                                if (item.InspectResult == "OK")
                                {
                                    color = Color.Green;
                                }
                                else
                                {
                                    color = Color.Red;
                                }
                                break;
                            default:
                                color = Color.Pink;
                                break;

                        }

                        if (dtgv_result.Rows.Count > index)
                        {
                            if (dtgv_result.Rows[index].DefaultCellStyle.BackColor != color)
                            {
                                dtgv_result.Rows[index].DefaultCellStyle.BackColor = color;
                            }
                        }
                        index++;
                    }
                    return;
                
                }
            }
            catch (Exception ex)
            {
                Log.Error("料片状态信息切换时出现异常:" + ex.Message);
            }
        }
        private void WaferNGDatas_ListChanged(object sender, ListChangedEventArgs e)
        {
            Color color;
            int index = 0;
            try
            {
                if (sender == null && e == null)
                {
                    foreach (var item in cassetData.waferNGDatas)
                    {
                        switch (item.Statue)
                        {
                            case WaferResultStatue.未匹配ID:
                                color = Color.Orange;
                                break;
                            case WaferResultStatue.文件夹缺失:
                                color = Color.OrangeRed;
                                break;
                            case WaferResultStatue.文件缺失:
                                color = Color.OrangeRed;
                                break;
                            case WaferResultStatue.离线合档中:
                                color = Color.Blue;
                                break;
                            case WaferResultStatue.ID匹配:
                                color = Color.SkyBlue;
                                break;
                            case WaferResultStatue.可上传:
                                if (item.InspectResult == "OK")
                                {
                                    color = Color.LightSeaGreen;
                                }
                                else
                                {
                                    color = Color.DarkRed;
                                }
                                break;
                            case WaferResultStatue.已上传:
                                if (item.InspectResult == "OK")
                                {
                                    color = Color.Green;
                                }
                                else
                                {
                                    color = Color.Red;
                                }
                                break;
                            default:
                                color = Color.Pink;
                                break;

                        }

                        if (dtgv_ngResult.Rows.Count > index)
                        {
                            if (dtgv_ngResult.Rows[index].DefaultCellStyle.BackColor != color)
                            {
                                dtgv_ngResult.Rows[index].DefaultCellStyle.BackColor = color;
                            }
                        }
                        index++;
                    }
                    return;
                }
                if (e.ListChangedType == ListChangedType.PropertyDescriptorChanged)
                {
                    if (e.PropertyDescriptor.Name == "Statue")
                    {
                        if (cassetData.waferNGDatas.Count > e.NewIndex)
                        {
                            switch (cassetData.waferNGDatas[e.NewIndex].Statue)
                            {
                                case WaferResultStatue.未匹配ID:
                                    color = Color.Orange;
                                    break;
                                case WaferResultStatue.文件夹缺失:
                                    color = Color.OrangeRed;
                                    break;
                                case WaferResultStatue.文件缺失:
                                    color = Color.OrangeRed;
                                    break;
                                case WaferResultStatue.离线合档中:
                                    color = Color.Blue;
                                    break;
                                case WaferResultStatue.ID匹配:
                                    color = Color.SkyBlue;
                                    break;
                                case WaferResultStatue.可上传:
                                    if (cassetData.waferNGDatas[e.NewIndex].InspectResult == "OK")
                                    {
                                        color = Color.LightSeaGreen;
                                    }
                                    else
                                    {
                                        color = Color.DarkRed;
                                    }
                                    break;
                                case WaferResultStatue.已上传:
                                    if (cassetData.waferNGDatas[e.NewIndex].InspectResult == "OK")
                                    {
                                        color = Color.LightSeaGreen;
                                    }
                                    else
                                    {
                                        color = Color.DarkRed;
                                    }
                                    break;
                                default:
                                    color = Color.Pink;
                                    break;

                            }

                            if (dtgv_ngResult.Rows.Count > e.NewIndex)
                            {
                                if (dtgv_ngResult.Rows[e.NewIndex].DefaultCellStyle.BackColor != color)
                                {
                                    dtgv_ngResult.Rows[e.NewIndex].DefaultCellStyle.BackColor = color;
                                }
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Log.Error("料片状态信息切换时出现异常:" + ex.Message);
            }
            

        }
        #region 功能方法

        /// <summary>
        /// 更新料片wafer结果
        /// </summary>
        /// <param name="cassetID"></param>
        /// <param name="waferID"></param>
        /// <param name="layerNo"></param>
        /// <param name="state"></param>
        /// <param name="isAlign"></param>
        /// <returns></returns>
        public async Task<bool> UpdateWaferState(string cassetID, string waferID, string layerNo, string state, string isAlign,string cassetNo,string resultData,string station)
        {
            try
            {
                isCombining = true;
                CassetData.WaferData waferData = new CassetData.WaferData();
                int layNo = Convert.ToInt16(layerNo);
                

                #region 判断是否存在相同ID的
                CassetData.WaferData sameWafer = cassetData.waferDatas.FirstOrDefault(s => s.OCRWaferID.Equals(waferID) || s.FinalWaferID.Equals(waferID));
                if (sameWafer != null)
                {
                    ImageListViewItem lv1 = imglsv_mapImg.Items.ToList().Find(s => s.Text == sameWafer.OCRWaferID || s.Text == sameWafer.FinalWaferID);
                    this.Invoke(new Action(() =>
                    {
                       cassetData.waferDatas.Remove(sameWafer);
                       if (lv1 != null)
                       {
                           imglsv_mapImg.Items.Remove(lv1);
                       }
                    }));
                }
                #endregion
                #region 添加进窗体List

                this.Invoke(new Action(() =>
                {
                    if (cassetData.waferDatas.Count > layNo && layNo != 0 && outLineResultHelper.ResultHelperParam.SortByLayNo)
                    {
                        cassetData.waferDatas.Insert(layNo - 1, waferData);
                    }
                    else
                    {
                        cassetData.waferDatas.Add(waferData);
                    }
                }));
                Thread.Sleep(300);
                try
                {
                    this.Invoke(new Action(() =>
                    {
                        this.dtgv_result.FirstDisplayedScrollingRowIndex = this.dtgv_result.Rows.Count - 1;
                    }));
                 
                }
                catch (Exception ex)
                {
                    Log.Error("展示最新一列时出现异常" + ex.Message);
                }
                Thread.Sleep(200);
                #region 有无量测标记
                if (isAlign == "1")
                {
                    waferData.IsAlign = true;
                }
                else
                {
                    waferData.IsAlign = false;
                }
                #endregion
                #endregion



                WaferStatue waferStatue =null;
                try
                {
                    int readTime = 0;
                    do
                    {
                        Thread.Sleep(100);
                        waferStatue = XMLSerializer<WaferStatue>.Load(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\WaferData.xml");
                        readTime++;
                        if (waferStatue==null)
                        {
                            Log.Error("第" + readTime.ToString() + "次读取料片状态文件失败:" + outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\WaferData.xml");
                            Thread.Sleep(1000);
                        }
                    } while (waferStatue == null && readTime < 3);
                    waferData.RecipeName = waferStatue.RecipeName;
                    waferData.WaferStation = station;
                    waferData.MachineID = waferStatue.MachineID;
                    waferData.OPID = waferStatue.OperatorID;
                    waferData.RecipeParamModelFilePath = waferStatue.RecipeParamModelFilePath;
                }
                catch (Exception ex)
                {
                    Log.Error("读取料片状态文件异常:" + outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\WaferData.xml");
                    Log.Exception(ex);
                }
                if (waferStatue == null)
                {
                    Log.Error("无法读取料片状态文件" + waferID);
                    waferData.LayerNO = layNo;
                    waferData.OCRWaferID = waferID;
                    waferData.CassetNO = cassetNo;
                    waferData.ResultData = resultData;
                    isCombining = false;
                    return false;
                }

                string matchWaferID = "";
                string tranWaferID = "";
                WaferResultStatue waferResultStatue = FindMatchID(waferData,waferID, layNo,out matchWaferID, out tranWaferID);
             
                waferData.Statue = waferResultStatue;
                waferData.InspectResult = state;
                waferData.CassetID = cassetID;
                waferData.LayerNO = layNo;
                waferData.OCRWaferID = waferID;
                waferData.CassetNO = cassetNo;
                waferData.ResultData = resultData;
                waferData.FinalWaferID = waferID;

                await Task.Run(() =>
                {
                    if (WaferIDCorrect(waferData, matchWaferID, tranWaferID))
                    {

                        waferData.Statue = WaferResultStatue.可上传;
                        outLineResultHelper.StartUploadFile(waferData);
                    }
                    else
                    {
                        Log.Error("更新料片ID失败" + cassetData.CassetName + "_" + waferID);
                    }
                    Log.Info(waferData.FinalWaferID + "数据分析准备完成！！");

                });

                Log.Info(waferData.FinalWaferID + "数据分析完成！！");
                int MaxRemoveCount = 0;//每次最多移除10片
                while (cassetData.waferDatas.Count > outLineResultHelper.ResultHelperParam.FormWaferSaveNum && outLineResultHelper.ResultHelperParam.ManagerTypes == OutLineResultHelperParam.ManagerType.单片管理 && MaxRemoveCount < 10)
                {
                    CassetData.WaferData data = cassetData.waferDatas[0];

                    if (data != null)
                    {
                        Log.Debug("料片ID信息已经开始堆积,请进行料片确认后清除料片！！！！！！");

                        ImageListViewItem lv = imglsv_mapImg.Items.ToList().Find(s => s.Text == data.OCRWaferID || s.Text == data.FinalWaferID);
                        this.Invoke(new Action(() =>
                        {
                            if (lv != null)
                            {
                                imglsv_mapImg.Items.Remove(lv);
                            }
                            cassetData.waferDatas.Remove(data);
                            if (data.Statue != WaferResultStatue.已上传)
                            {
                                cassetData.waferNGDatas.Add(waferData);
                            }

                        }));

                        Log.Debug(data.FinalWaferID + "料片进行移除！！");

                        MaxRemoveCount++;
                    }
                }
                MaxRemoveCount = 0;
                Thread.Sleep(1000);
                while (cassetData.waferNGDatas.Count > outLineResultHelper.ResultHelperParam.FormWaferSaveNum && outLineResultHelper.ResultHelperParam.ManagerTypes == OutLineResultHelperParam.ManagerType.单片管理&&MaxRemoveCount<10)
                {
                    CassetData.WaferData data = cassetData.waferNGDatas[0];

                    if (data != null)
                    {
                        Log.Debug("NG料片ID信息已经开始堆积,请进行料片确认后清除料片！！！！！！");
                        this.Invoke(new Action(() =>
                        {
                       
                            cassetData.waferNGDatas.Remove(data);
                        }));
                        Log.Debug(data.FinalWaferID + "NG料片进行移除！！");
                        MaxRemoveCount++;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                isCombining = false;
                Log.Error("更新料片ID异常" + cassetData.CassetName + "_" + waferID);
                Log.Exception(ex);
                return false;
            }
        }

 
        public bool WaferIDCorrect(CassetData.WaferData waferData,string matchWaferID, string tranWaferID)
        {
            #region
            try
            {
                #region ID匹配上

                if (!waferData.CombineStatue)
                {
                    #region 进行离线合档
                    if (!outLineResultHelper.OutLineCombineFine(waferData, waferData.CassetID, tranWaferID, waferData.WaferStation))
                    {
                        waferData.Statue = WaferResultStatue.离线合档失败;
                     
                        return false;
                    }
                    else
                    {
                        waferData.LaserWaferID = matchWaferID;
                        waferData.FinalWaferID = tranWaferID;
                        string imgPath = "";
                        switch (outLineResultHelper.ResultHelperParam.ShowImgType)
                        {
                            case PublicFuctionMeth.FileType.AOIMapImg:
                                imgPath = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID + "\\" + PublicFuctionMeth.FileType.AOIMapImg.ToString() + "\\";
                                break;
                            case PublicFuctionMeth.FileType.CombineMapImg:
                                imgPath = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID + "\\" + PublicFuctionMeth.FileType.CombineMapImg.ToString() + "\\";
                                break;
                            case PublicFuctionMeth.FileType.FilterCombineMapImg:
                                imgPath = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID + "\\" + PublicFuctionMeth.FileType.FilterCombineMapImg.ToString() + "\\";
                                break;
                            case PublicFuctionMeth.FileType.CombineOKMapImg:
                                imgPath = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID + "\\" + PublicFuctionMeth.FileType.CombineOKMapImg.ToString() + "\\";
                                break;
                            default:
                                break;
                        }
                        AddImg(imgPath, waferData.FinalWaferID);
                        waferData.CombineStatue = true;
                        return true;
                    }

                    #endregion
                }
                else
                {
                    #region 已经合档过，改ID

                    waferData.LaserWaferID = matchWaferID;
                    waferData.FinalWaferID = tranWaferID;
                    string imgPath = "";
                    switch (outLineResultHelper.ResultHelperParam.ShowImgType)
                    {
                        case PublicFuctionMeth.FileType.AOIMapImg:
                            imgPath = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID + "\\" + PublicFuctionMeth.FileType.AOIMapImg.ToString() + "\\";
                            break;
                        case PublicFuctionMeth.FileType.CombineMapImg:
                            imgPath = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID + "\\" + PublicFuctionMeth.FileType.CombineMapImg.ToString() + "\\";
                            break;
                        case PublicFuctionMeth.FileType.FilterCombineMapImg:
                            imgPath = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID + "\\" + PublicFuctionMeth.FileType.FilterCombineMapImg.ToString() + "\\";
                            break;
                        case PublicFuctionMeth.FileType.CombineOKMapImg:
                            imgPath = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID + "\\" + PublicFuctionMeth.FileType.CombineOKMapImg.ToString() + "\\";
                            break;
                        default:
                            break;
                    }

                    AddImg(imgPath, waferData.FinalWaferID);

                    return true;

                    #endregion
                }
                #endregion
            }
            catch (Exception ex)
            {
                Log.Error("料片ID附加功能运行异常" + cassetData.CassetName + "_" + waferData.OCRWaferID);
                Log.Exception(ex);
                return false;
            }

            #endregion
        }
      
     
        /// <summary>
        /// 寻找匹配ID
        /// </summary>
        private WaferResultStatue FindMatchID(CassetData.WaferData waferData, string waferID, int layNo, out string matchWaferID, out string laserID)
        {
            matchWaferID = string.Empty;
            laserID = string.Empty;
            try
            {
                matchWaferID = waferID;
                laserID = waferID;
                return WaferResultStatue.ID匹配;
            }
            catch (Exception ex)
            {
                Log.Error("寻找ID进行匹配时异常");
                Log.Exception(ex);
                return WaferResultStatue.未匹配ID;
            }
        }
        /// <summary>
        /// 添加图片
        /// </summary>
        /// <param name="path"></param>
        /// <param name="ID"></param>
        /// <param name="index"></param>
        private void AddImg(string path, string ID, int index = -1)
        {
            try
            {
                this.Invoke(new Action(() =>
                {
                    int readTimes = 0;
                    do
                    {
                        if (Directory.Exists(path))
                        {
                            DirectoryInfo dir = new DirectoryInfo(path);
                            FileInfo[] files = dir.GetFiles();
                            if (files.Count() > 0)
                            {
                                FileInfo needFile = files.FirstOrDefault(s => Path.GetFileNameWithoutExtension(s.Name).Equals(ID));
                                if (needFile != null)
                                {
                                    ImageListViewItem imageListViewItem = imglsv_mapImg.Items.FirstOrDefault(s => s.Text.Equals(ID));
                                    if (imageListViewItem != null)
                                    {
                                        imglsv_mapImg.Items.Remove(imageListViewItem);
                                    }
                                    ImageListViewItem lvi = new ImageListViewItem(needFile.FullName);
                                    lvi.Text = ID;
                                    // lvi.Tag = path;//为tag赋值图片地址
                                    foreach (var item in this.imglsv_mapImg.SelectedItems)
                                    {
                                        item.Selected = false;
                                    }
                                    //lvi.Selected = true;
                                    if (index == -1)
                                    {
                                        this.imglsv_mapImg.Items.Add(lvi);
                                    }
                                    else
                                    {
                                        this.imglsv_mapImg.Items.Insert(index, lvi);
                                    }
                                    Thread.Sleep(10);
                                    if (lvi!=null)
                                    {
                                        this.imglsv_mapImg.EnsureVisible(lvi.Index);
                                 
                                        lvi.Selected = true;
                                        lvi.Focused = true;
                                       
                                        dtgv_result.ClearSelection();
                                        dtgv_result.Rows[lvi.Index].Selected = true;
                                        int lastRow = dtgv_result.Rows.Count - 1;
                                        if (lastRow > 0)
                                        {
                                            dtgv_result.FirstDisplayedScrollingRowIndex = lastRow;
                                        }
                                    }
                                    Thread.Sleep(10);

                                    break;
                                }

                            }
                            readTimes++;
                            Thread.Sleep(10);
                        }
                        else
                        {
                            readTimes++;
                            Thread.Sleep(10);
                        }
                    } while (readTimes < 3);
                }));
            }
            catch (Exception)
            {
            }
        }
      

      

       
        public void CombineMap(CassetData.WaferData waferData, OutlineCombineType combineType = OutlineCombineType.直接合档,List<ChipInfo> aoiChips=null)
        {
            Task.Run(new Action(() =>
            {
                string waferID = "";
                if (waferData.FinalWaferID == string.Empty)
                {
                    waferID = waferData.OCRWaferID;
                }
                else
                {
                    waferID = waferData.FinalWaferID;
                }
                if (!outLineResultHelper.DeleteCombineFile(waferData))
                {
                    return;
                }

                if (aoiChips != null)
                {
                    if (!outLineResultHelper.OutLineCombineFine(waferData, waferData.CassetID, waferID, waferData.WaferStation, combineType, aoiChips,true))
                    {
                        waferData.Statue = WaferResultStatue.离线合档失败;

                        MessageBox.Show("离线合档失败!!");
                        return;
                    }
                }
                else
                {
                    if (!outLineResultHelper.OutLineCombineFine(waferData, waferData.CassetID, waferID, waferData.WaferStation, combineType,null,true))
                    {
                        waferData.Statue = WaferResultStatue.离线合档失败;

                        MessageBox.Show("离线合档失败!!");
                        return;
                    }
                }
            
               
                    string imgPath = "";
                    switch (outLineResultHelper.ResultHelperParam.ShowImgType)
                    {
                        case PublicFuctionMeth.FileType.AOIMapImg:
                            imgPath = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID + "\\" + PublicFuctionMeth.FileType.AOIMapImg.ToString() + "\\";
                            break;
                        case PublicFuctionMeth.FileType.CombineMapImg:
                            imgPath = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID + "\\" + PublicFuctionMeth.FileType.CombineMapImg.ToString() + "\\";
                            break;
                        case PublicFuctionMeth.FileType.FilterCombineMapImg:
                            imgPath = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID + "\\" + PublicFuctionMeth.FileType.FilterCombineMapImg.ToString() + "\\";
                            break;
                        case PublicFuctionMeth.FileType.CombineOKMapImg:
                            imgPath = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID + "\\" + PublicFuctionMeth.FileType.CombineOKMapImg.ToString() + "\\";
                            break;
                        default:
                            break;
                    }
                    switch (mWaferWorkSpace)
                    {
                        case WaferWorkSpace.检测结果收集窗体:
                            AddImg(imgPath, waferData.FinalWaferID);
                            break;
                        case WaferWorkSpace.NG结果收集:
                         
                            break;
                        default:
                            break;
                    }
               
                    waferData.CombineStatue = true;
                    waferData.Statue = WaferResultStatue.可上传;
                
            }));
        }

        public void SortMap(CassetData.WaferData waferData)
        {
            List<List<ChipInfo>> UnSortFinshChipInfoListFont = new List<List<ChipInfo>>();
            List<ChipInfo> list_FontChipInfo = new List<ChipInfo>();
            #region 获取正背检测的检测文件
            string rstDir;
            string[] files;
            try
            {
                //1,获取所有单张结果，获取结果的保存文件夹,正检
                UnSortFinshChipInfoListFont = new List<List<ChipInfo>>();
                rstDir = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID + "\\Front\\";
                if (!Directory.Exists(rstDir))
                {
                    Log.Error("未找到检测结果文件夹-请检测定位模板与拍摄焦距是否正常");

                    waferData.Statue = WaferResultStatue.离线合档失败;
                    return;
                }
                Log.Info("开始读取检测文件-" + waferData.FinalWaferID + ":···");
                files = Directory.GetFiles(rstDir, "*.csv");
                foreach (var item in files)
                {
                    List<ChipInfo> imageRst = PublicFuctionMeth.ResultCsv.ReadCSV(item);
                    UnSortFinshChipInfoListFont.Add(imageRst);
                }
                Log.Info("读取检测文件完成-" + waferData.FinalWaferID + "，开始进行排序···");
                #endregion
                RecipeLibrary.RecipeData recipeTemp = RecipeLibrary.RecipeData.LoadItemRecipeData(outLineResultHelper.ResultHelperParam.RecipeParamFilePath + "\\", waferData.RecipeName);
                if (UnSortFinshChipInfoListFont.Count > 0)
                {
                    CombianSort(recipeTemp.waferParam.AllowGapDis, UnSortFinshChipInfoListFont, out list_FontChipInfo, recipeTemp.waferParam.ChipRowDis, recipeTemp.waferParam.ChipColDis, recipeTemp.waferParam.EnlargeRate, outLineResultHelper.ResultHelperParam.cameraPixel, recipeTemp.waferParam.Scale, recipeTemp.waferParam.GapDis);
                    foreach (List<ChipInfo> item in UnSortFinshChipInfoListFont)
                    {
                        item.Clear();
                    }

                    UnSortFinshChipInfoListFont.Clear();
                }
                Log.Info("排序完成-" + waferData.FinalWaferID + ",开始写入文件···");
                //不能走异步保存，存在信息差
                //写入正检AOI文件
                if (list_FontChipInfo != null)
                {
                    PublicFuctionMeth.PublicFuctionMeths.WriteChipInfoList(list_FontChipInfo, outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID + "\\AOIFontChipInfo.csv");
                }

                Log.Info("排序流程完成！！！-" + waferData.FinalWaferID);
            }
            catch (Exception ex)
            {
                Log.Info("排序流程出现异常！！！-" + waferData.FinalWaferID);
                Log.Debug(ex.Message);
            }

        }
        public void CombianSort(bool useGapdis, List<List<ChipInfo>> UnSortFinshChipInfoList, out List<ChipInfo> SortFinshChipInfoList, int rowDis, int colDis, double enLarge, double pixelRate, int scale = 20, int gapDis = 2)//间距用图像坐标表示
        {
            List<ChipInfo> Wafer = new List<ChipInfo>();
            SortFinshChipInfoList = new List<ChipInfo>();
            foreach (List<ChipInfo> item1 in UnSortFinshChipInfoList)
            {
                foreach (ChipInfo item2 in item1)
                {
                    if (item2 == null)
                        continue;
                    Wafer.Add(item2);
                    item2.m_IsSortOK = false;
                }
            }

            List<DataStructureBase.ChipInfoBase> waferBase = new List<DataStructureBase.ChipInfoBase>(Wafer);
            List<DataStructureBase.ChipInfoBase> SortFinshChipBase;
            if (!useGapdis)
            {
                SortFinshChipBase = OrderNS.CombianImageD.SOrderAll(waferBase, rowDis, colDis, enLarge, pixelRate, scale);
            }
            else
            {
                SortFinshChipBase = OrderNS.CombianImageD.SOrderAllD(waferBase, rowDis, colDis, enLarge, pixelRate, scale, gapDis);
            }



            SortFinshChipInfoList.Clear();
            foreach (DataStructureBase.ChipInfoBase item in SortFinshChipBase)
            {
                SortFinshChipInfoList.Add(item as ChipInfo);
            }
            SortFinshChipBase.Clear();
            Wafer.Clear();
            waferBase.Clear();
        }
        #endregion
        #region 控件事件
        private void 指定点位合档ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (selectRow != null)
            {
                CassetData.WaferData waferData = null;
                switch (mWaferWorkSpace)
                {
                    case WaferWorkSpace.检测结果收集窗体:
                        waferData = cassetData.waferDatas[selectRow.Index];
                        break;
                    case WaferWorkSpace.NG结果收集:
                        waferData = cassetData.waferNGDatas[selectRow.Index];
                        break;
                    default:
                        break;
                }

                string waferID = "";
                if (waferData.FinalWaferID == string.Empty)
                {
                    waferID = waferData.OCRWaferID;
                }
                else
                {
                    waferID = waferData.FinalWaferID;
                }
                WaferStatue waferstatue = outLineResultHelper.GetWaferResult(waferData, waferData.CassetID, waferID, waferData.WaferStation);
                if (waferstatue != null)
                {
                    Log.Info("手动开始指定点位合档:" + waferData.OCRWaferID + "最终ID:" + waferData.FinalWaferID);
                    FormOutlineCombine form = new FormOutlineCombine(waferData, waferstatue, outLineResultHelper.ResultHelperParam, CombineMap);
                    form.Show();
                }
            }
        }
        private void 重新合档ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectRow != null)
            {
                CassetData.WaferData waferData = null;
                switch (mWaferWorkSpace)
                {
                    case WaferWorkSpace.检测结果收集窗体:
                        waferData = cassetData.waferDatas[selectRow.Index];
                        break;
                    case WaferWorkSpace.NG结果收集:
                        waferData = cassetData.waferNGDatas[selectRow.Index];
                        break;
                    default:
                        break;
                }
                CombineMap(waferData);

            }
        }
        private void dtgv_result_SelectionChanged(object sender, EventArgs e)
        {
            if (dtgv_result.SelectedRows.Count < 1)
            {
                return;
            }
            selectRow = dtgv_result.SelectedRows[0];

            if (selectRow != null && selectRow.Index != -1)
            {

                if (cassetData.waferDatas.Count > selectRow.Index)
                {
                    selectWaferData = cassetData.waferDatas[selectRow.Index];
                }
                txt_searchRecipe.Text = selectWaferData.FinalWaferID;
                string text = selectWaferData.OCRWaferID;

                string matchID = selectWaferData.LaserWaferID;
                string finalID = selectWaferData.FinalWaferID;
                if (text != null)
                {
                    try
                    {
                        ImageListViewItem lv = this.imglsv_mapImg.Items.ToList().Find(s => s.Text == text || s.Text == matchID || s.Text == finalID);

                        if (lv != null)
                        {
                            ImageListView imageListView = lv.ImageListView;

                            foreach (var item in imageListView.SelectedItems)
                            {
                                item.Selected = false;
                            }
                            lv.Selected = true;
                            //if (!lv.Focused)
                            //{
                            //    lv.Focused = true;
                            //}

                            imageListView.EnsureVisible(lv.Index);
                            //imageListView.Refresh();

                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error("寻找对应map图异常");
                    }
                }
            }

        }

        private void cbx_waferIDManagerEnable_CheckedChanged(object sender, EventArgs e)
        {
            if (ckb_waferIDManagerEnable.Checked)
            {
                if (dtgv_result.Columns.Cast<DataGridViewColumn>().FirstOrDefault(s => s.DataPropertyName.Equals("MatchWaferID")) != null)
                {
                    dtgv_result.Columns.Cast<DataGridViewColumn>().FirstOrDefault(s => s.DataPropertyName.Equals("MatchWaferID")).ReadOnly = false;
                }
                if (dtgv_result.Columns.Cast<DataGridViewColumn>().FirstOrDefault(s => s.DataPropertyName.Equals("OCRWaferID")) != null)
                {
                    dtgv_result.Columns.Cast<DataGridViewColumn>().FirstOrDefault(s => s.DataPropertyName.Equals("OCRWaferID")).ReadOnly = false;
                }
                if (dtgv_result.Columns.Cast<DataGridViewColumn>().FirstOrDefault(s => s.DataPropertyName.Equals("FinalWaferID")) != null)
                {
                    dtgv_result.Columns.Cast<DataGridViewColumn>().FirstOrDefault(s => s.DataPropertyName.Equals("FinalWaferID")).ReadOnly = false;
                }
            }
            else
            {
                if (dtgv_result.Columns.Cast<DataGridViewColumn>().FirstOrDefault(s => s.DataPropertyName.Equals("MatchWaferID")) != null)
                {
                    dtgv_result.Columns.Cast<DataGridViewColumn>().FirstOrDefault(s => s.DataPropertyName.Equals("MatchWaferID")).ReadOnly = true;
                }
                if (dtgv_result.Columns.Cast<DataGridViewColumn>().FirstOrDefault(s => s.DataPropertyName.Equals("OCRWaferID")) != null)
                {
                    dtgv_result.Columns.Cast<DataGridViewColumn>().FirstOrDefault(s => s.DataPropertyName.Equals("OCRWaferID")).ReadOnly = true;
                }
                if (dtgv_result.Columns.Cast<DataGridViewColumn>().FirstOrDefault(s => s.DataPropertyName.Equals("FinalWaferID")) != null)
                {
                    dtgv_result.Columns.Cast<DataGridViewColumn>().FirstOrDefault(s => s.DataPropertyName.Equals("FinalWaferID")).ReadOnly = true;
                }
            }
        }

        private void Dtgv_result_Paint(object sender, PaintEventArgs e)
        {
            this.BeginInvoke(new Action(() =>
            {
                WaferDatas_ListChanged(null, null);
            }));
        }
        private void btn_uploadSingle_Click(object sender, EventArgs e)
        {
            if (selectWaferData!=null)
            {
                if ((int)selectWaferData.Statue >= (int)WaferResultStatue.ID匹配)
                {
                    if ( selectWaferData.Statue == WaferResultStatue.正在上传中)
                    {
                        Log.Debug("料片:" + selectWaferData.FinalWaferID + "_" + selectWaferData.Statue.ToString() + ",无法继续添加上传");

                        return;
                    }

                    try
                    {
                        if (outLineResultHelper.ResultHelperParam.WaferNGNoUpload)
                        {
                            if (selectWaferData.InspectResult == "NG")
                            {
                                if (DialogResult.Yes != MessageBox.Show("当前料片:" + selectWaferData.FinalWaferID + "良率NG,是否继续上传？？", "Tips", MessageBoxButtons.YesNo))
                                {
                                    return;
                                }
                            }
                        }


                        outLineResultHelper.AddUploadWafer(selectWaferData);

                        if (cbx_deleteAfterUpload.Checked)
                        {
                            if (mWaferWorkSpace == WaferWorkSpace.NG结果收集)
                            {
                                Task.Run(new Action(() =>
                                {
                                    CassetData.WaferData waferData = selectWaferData;
                                    int count = 0;
                                    while (waferData.Statue != WaferResultStatue.已上传)
                                    {
                                        if (count == 50)
                                        {
                                            Log.Error(waferData.CassetID + "&" + waferData.WaferStation + "__" + waferData.FinalWaferID + "处于上传超时！！已退出--" + waferData.Statue.ToString());
                                            break;
                                        }
                                        Thread.Sleep(5000);

                                    }

                                    this.Invoke(new Action(() =>
                                    {
                                        cassetData.waferNGDatas.Remove(waferData);
                                        outLineResultHelper.SaveParam();
                                    }));

                                }));


                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error("上传异常" + selectWaferData.FinalWaferID);
                        Log.Exception(ex);
                    }
                 
                }
                else
                {
                    MessageBox.Show("未完成,无法上传", "离线操作窗体");

                }
            }
            else
            {
                MessageBox.Show("未选中行", "离线操作窗体");
            }
        }

        private void dtgv_result_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (selectRow != null&&selectRow.Index!=-1)
                {
                  
                    if (cassetData.waferDatas.Count > selectRow.Index)
                    {
                        selectWaferData = cassetData.waferDatas[selectRow.Index];
                    }

                    string text = selectWaferData.OCRWaferID;
                    string matchID = selectWaferData.FinalWaferID;
                    if (text != null)
                    {
                        try
                        {
                            ImageListViewItem lv = this.imglsv_mapImg.Items.ToList().Find(s => s.Text == text || s.Text == matchID);
                            if (lv != null)
                            {
                                ImageListView imageListView = lv.ImageListView;

                                foreach (var item in imageListView.SelectedItems)
                                {
                                    item.Selected = false;
                                }
                                lv.Selected = true;
                                lv.Focused = true;

                                imageListView.EnsureVisible(lv.Index);
                                imageListView.Refresh();
                            }
                        }
                        catch (Exception ex)
                        {

                        }

                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("点击料片数据列异常");
                Log.Exception(ex);
            }
           


        }

 
        private void FormResultCol_Load(object sender, EventArgs e)
        {
            this.BeginInvoke(new Action(() =>
            {
                Thread.Sleep(100);
                DispMap();
                if (dtgv_result.Columns.Cast<DataGridViewColumn>().FirstOrDefault(s => s.DataPropertyName.Equals("MatchWaferID")) != null)
                {
                    dtgv_result.Columns.Cast<DataGridViewColumn>().FirstOrDefault(s => s.DataPropertyName.Equals("MatchWaferID")).ReadOnly = true;
                }
                if (dtgv_result.Columns.Cast<DataGridViewColumn>().FirstOrDefault(s => s.DataPropertyName.Equals("OCRWaferID")) != null)
                {
                    dtgv_result.Columns.Cast<DataGridViewColumn>().FirstOrDefault(s => s.DataPropertyName.Equals("OCRWaferID")).ReadOnly = true;
                }
                if (dtgv_result.Columns.Cast<DataGridViewColumn>().FirstOrDefault(s => s.DataPropertyName.Equals("FinalWaferID")) != null)
                {
                    dtgv_result.Columns.Cast<DataGridViewColumn>().FirstOrDefault(s => s.DataPropertyName.Equals("FinalWaferID")).ReadOnly = true;
                }
                WaferDatas_ListChanged(null, null);
            }));
        }

      

        private void imglsv_mapImg_ItemClick(object sender, ItemClickEventArgs e)
        {
            string text = e.Item.Text;
            this.imglsv_mapImg.EnsureVisible(e.Item.Index);


            CassetData.WaferData wafer = cassetData.waferDatas.FirstOrDefault(s => s.OCRWaferID == text || s.FinalWaferID == text);
            if (wafer != null)
            {
                int index = cassetData.waferDatas.IndexOf(wafer);
                if (index!=-1)
                {
                    dtgv_result.ClearSelection();
                    dtgv_result.Rows[index].Selected = true;
                    this.dtgv_result.FirstDisplayedScrollingRowIndex = index;
                    selectWaferData = cassetData.waferDatas[index];
                }
            }
         
            if (ckb_showBig.Checked)
            {
                FormWaferImgDisp formOjb = new FormWaferImgDisp(imglsv_mapImg.SelectedItems[0].FileName.ToString());
                formOjb.Show();
            }
        }

      

        private void 删除ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectRow != null)
            {
                CassetData.WaferData wafer = selectWaferData;
                ImageListViewItem lv = null;
                if (DialogResult.Yes == MessageBox.Show("是否删除料片:" + wafer.OCRWaferID + "Or" + wafer.LaserWaferID, "tips", MessageBoxButtons.YesNo))
                {
                    switch (mWaferWorkSpace)
                    {
                        case WaferWorkSpace.检测结果收集窗体:
                            wafer = cassetData.waferDatas[selectRow.Index];
                            lv = imglsv_mapImg.Items.ToList().Find(s => s.Text == wafer.OCRWaferID || s.Text == wafer.FinalWaferID);
                            if (lv != null)
                            {
                                imglsv_mapImg.Items.Remove(lv);
                            }
                            cassetData.waferDatas.RemoveAt(selectRow.Index);
                            break;
                        case WaferWorkSpace.NG结果收集:
                            wafer = cassetData.waferNGDatas[selectRow.Index];
                            cassetData.waferNGDatas.RemoveAt(selectRow.Index);
                            break;
                        default:
                            break;
                    }

                    if (Directory.Exists(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + cassetData.CassetName + "\\" + wafer.OCRWaferID))
                    {
                        Directory.Delete(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + cassetData.CassetName + "\\" + wafer.OCRWaferID, true);
                    }
                    else if (Directory.Exists(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + cassetData.CassetName + "\\" + wafer.LaserWaferID))
                    {
                        Directory.Delete(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + cassetData.CassetName + "\\" + wafer.LaserWaferID, true);
                    }
                    else if (Directory.Exists(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + cassetData.CassetName + "\\" + wafer.FinalWaferID))
                    {
                        Directory.Delete(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + cassetData.CassetName + "\\" + wafer.FinalWaferID, true);
                    }
                  
                }
            }
        }

        private void 查看详细ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectRow!=null&&selectRow.Index!=-1)
            {
                if (A_ShowDetailInfoForm!=null)
                {
                    CassetData.WaferData wafer = null;
                    switch (mWaferWorkSpace)
                    {
                        case WaferWorkSpace.检测结果收集窗体:
                            wafer = cassetData.waferDatas[selectRow.Index];
                            break;
                        case WaferWorkSpace.NG结果收集:
                            wafer = cassetData.waferNGDatas[selectRow.Index];
                            break;
                        default:
                            break;
                    }

                    if (wafer.FinalWaferID!="")
                    {
                        A_ShowDetailInfoForm(wafer.CassetID, wafer.FinalWaferID, wafer.WaferStation);
                    }
                    else
                    {
                        A_ShowDetailInfoForm(wafer.CassetID, wafer.OCRWaferID, wafer.WaferStation);
                    }
                }
            }
        }
        private void btn_readWafer_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofg = new OpenFileDialog();
            ofg.InitialDirectory = outLineResultHelper.ResultHelperParam.OriFilePath;
            ofg.Filter = "料片数据|WaferData.xml";
            if (DialogResult.OK == ofg.ShowDialog())
            {
                WaferStatue waferStatue = XMLSerializer<WaferStatue>.Load(ofg.FileName);

                if (waferStatue == null)
                {
                    Log.Error("获取料片检测数据失败");
                    return;
                }

                CassetData.WaferData wafer = new WaferData();
                wafer.CassetNO = waferStatue.CassertteNo.ToString();
                wafer.CassetID = waferStatue.CassetID;
                wafer.LayerNO = waferStatue.LayerNo;
                wafer.MachineID = waferStatue.MachineID;
                wafer.OPID = waferStatue.OperatorID;
                wafer.CombineStatue = false;
                wafer.OCRWaferID = waferStatue.WaferID;
                wafer.FinalWaferID = waferStatue.WaferID;
                wafer.RecipeName = waferStatue.RecipeName;
                wafer.WaferStation = waferStatue.WaferStation;
                LoadWafer(wafer);

            }
        }

        public void LoadWafer(CassetData.WaferData wafer, bool setOnNGList = true)
        {
            if (setOnNGList)
            {
                cassetData.waferNGDatas.Add(wafer);
            }
            else
            {
                cassetData.waferDatas.Add(wafer);
            }
          
           
        }

        private void 复判进行ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectRow != null)
            {
                if (A_ShowReviewForm != null)
                {
                    CassetData.WaferData wafer = null;
                    switch (mWaferWorkSpace)
                    {
                        case WaferWorkSpace.检测结果收集窗体:
                            wafer = cassetData.waferDatas[selectRow.Index];
                            break;
                        case WaferWorkSpace.NG结果收集:
                            wafer = cassetData.waferNGDatas[selectRow.Index];
                            break;
                        default:
                            break;
                    }

                    if (wafer.FinalWaferID != "")
                    {
                        A_ShowReviewForm(wafer.CassetID, wafer.FinalWaferID, wafer.WaferStation);
                    }
                    else
                    {
                        A_ShowReviewForm(wafer.CassetID, wafer.OCRWaferID, wafer.WaferStation);
                    }
                }
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectRow = null;
            selectWaferData = null;
            dtgv_ngResult.ClearSelection();
            dtgv_result.ClearSelection();
            if (tabControl1.SelectedIndex != -1)
            {
                mWaferWorkSpace = (WaferWorkSpace)tabControl1.SelectedIndex;
                lbl_waferSpace.Text = mWaferWorkSpace.ToString();
                if (mWaferWorkSpace == WaferWorkSpace.NG结果收集)
                {
                    btn_readWafer.Enabled = true;
                }
                else
                {
                    btn_readWafer.Enabled = false;
                }
            }
        }

        private void dtgv_ngResult_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (selectRow != null && selectRow.Index != -1)
                {
                    if (cassetData.waferNGDatas.Count > selectRow.Index)
                    {
                        selectWaferData = cassetData.waferNGDatas[selectRow.Index];
                    }

                    string text = selectWaferData.OCRWaferID;
                    string matchID = selectWaferData.FinalWaferID;
                    if (text != null)
                    {
                        try
                        {
                            GetNgMapPath(selectWaferData, out string path);
                            pbx_NGMap.ImageLocation = path;
                        }
                        catch (Exception ex)
                        {

                        }

                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("点击料片数据列异常");
                Log.Exception(ex);
            }

        }

        private void dtgv_ngResult_Paint(object sender, PaintEventArgs e)
        {
            this.BeginInvoke(new Action(() =>
            {
                WaferNGDatas_ListChanged(null, null);
            }));
        }

        private void dtgv_ngResult_SelectionChanged(object sender, EventArgs e)
        {
            if (dtgv_ngResult.SelectedRows.Count < 1)
            {
                return;
            }
            selectRow = dtgv_ngResult.SelectedRows[0];

            if (selectRow != null && selectRow.Index != -1)
            {

                if (cassetData.waferNGDatas.Count > selectRow.Index)
                {
                    selectWaferData = cassetData.waferNGDatas[selectRow.Index];
                }

                string text = selectWaferData.OCRWaferID;
                string matchID = selectWaferData.LaserWaferID;
                string finalID = selectWaferData.FinalWaferID;
                if (text != null)
                {
                    try
                    {
                     
                        GetNgMapPath(selectWaferData, out string path);
                        pbx_NGMap.ImageLocation = path;
                    }
                    catch (Exception ex)
                    {
                        Log.Error("寻找对应map图异常");
                    }
                }
            }

        }


      

        private void btn_clearWafer_Click(object sender, EventArgs e)
        {
        START:
            switch (mWaferWorkSpace)
            {
                case WaferWorkSpace.检测结果收集窗体:
                    {
                        foreach (WaferData item in cassetData.waferDatas)
                        {
                            if (item.Statue > WaferResultStatue.离线合档中 && item.Statue != WaferResultStatue.ID匹配)
                            {
                                if (item.Statue == WaferResultStatue.已上传)
                                {
                                    ImageListViewItem lv = imglsv_mapImg.Items.ToList().Find(s => s.Text == item.OCRWaferID || s.Text == item.FinalWaferID);

                                    if (lv != null)
                                    {
                                        imglsv_mapImg.Items.Remove(lv);
                                    }



                                    cassetData.waferDatas.Remove(item);

                                    goto START;
                                }
                                else if (item.Statue < WaferResultStatue.已上传)
                                {
                                    ImageListViewItem lv = imglsv_mapImg.Items.ToList().Find(s => s.Text == item.OCRWaferID || s.Text == item.FinalWaferID);


                                    if (lv != null)
                                    {
                                        imglsv_mapImg.Items.Remove(lv);
                                    }



                                    cassetData.waferDatas.Remove(item);

                                    cassetData.waferNGDatas.Add(item);
                                    goto START;

                                }
                            }
                        }
                    }
                    break;
                case WaferWorkSpace.NG结果收集:
                    foreach (WaferData item in cassetData.waferNGDatas)
                    {
                        cassetData.waferNGDatas.Remove(item);
                        goto START;
                    }
                    break;
                default:
                    break;
            }
        }
        #endregion
        private void txt_searchRecipe_TextChanged(object sender, EventArgs e)
        {
            string searchFlag = txt_searchRecipe.Text;
            if (searchFlag != string.Empty)
            {
                lbx_waferSearch.Items.Clear();
                switch (mWaferWorkSpace)
                {
                    case WaferWorkSpace.检测结果收集窗体:
                        {
                            List<WaferData> findRecipes = cassetData.waferDatas.Where(s => s.FinalWaferID.ToLower().Contains(searchFlag.ToLower())).ToList();
                            foreach (WaferData recipe in findRecipes)
                            {
                                lbx_waferSearch.Items.Add(recipe);
                            }
                        }
                        break;
                    case WaferWorkSpace.NG结果收集:
                        {
                            List<WaferData> findRecipes = cassetData.waferNGDatas.Where(s => s.FinalWaferID.ToLower().Contains(searchFlag.ToLower())).ToList();
                            foreach (WaferData recipe in findRecipes)
                            {
                                lbx_waferSearch.Items.Add(recipe);
                            }
                        }
                        break;
                    default:
                        break;
                }


            }
            else
            {
                lbx_waferSearch.Items.Clear();
            }
        }
        private void lbx_waferSearch_Click(object sender, EventArgs e)
        {
            if (lbx_waferSearch.SelectedIndex != -1)
            {
                switch (mWaferWorkSpace)
                {
                    case WaferWorkSpace.检测结果收集窗体:
                        {
                            int index = cassetData.waferDatas.IndexOf((WaferData)lbx_waferSearch.Items[lbx_waferSearch.SelectedIndex]);
                            if (index != -1)
                            {
                                dtgv_result.ClearSelection();
                                dtgv_result.Rows[index].Selected = true;
                                this.dtgv_result.FirstDisplayedScrollingRowIndex = index;

                                this.imglsv_mapImg.EnsureVisible(index);

                             
                            }
                        }
                        break;
                    case WaferWorkSpace.NG结果收集:
                        {
                            int index = cassetData.waferNGDatas.IndexOf((WaferData)lbx_waferSearch.Items[lbx_waferSearch.SelectedIndex]);
                            if (index != -1)
                            {
                                dtgv_ngResult.ClearSelection();
                                dtgv_ngResult.Rows[index].Selected = true;
                                this.dtgv_ngResult.FirstDisplayedScrollingRowIndex = index;

                                GetNgMapPath(cassetData.waferNGDatas[index], out string path);
                                pbx_NGMap.ImageLocation = path;
                            }
                        }
                        break;
                    default:
                        break;
                }


            }
        }

    

        private void 重新排序ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectRow != null)
            {
                CassetData.WaferData waferData = null;
                switch (mWaferWorkSpace)
                {
                    case WaferWorkSpace.检测结果收集窗体:
                        waferData = cassetData.waferDatas[selectRow.Index];
                        break;
                    case WaferWorkSpace.NG结果收集:
                        waferData = cassetData.waferNGDatas[selectRow.Index];
                        break;
                    default:
                        break;
                }
                SortMap(waferData);

            }
        }

        private void imglsv_mapImg_SizeChanged(object sender, EventArgs e)
        {
            this.imglsv_mapImg.ThumbnailSize = new Size(this.imglsv_mapImg.Width - 30, this.imglsv_mapImg.Width - 30);
        }
    }
}
