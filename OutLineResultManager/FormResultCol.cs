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
    public partial class FormResultCol : UserControl
    {
        public FormResultCol(CassetData cassetData,OutLineResultHelper outLineResultHelper,Action<string,string,string> meth_closeForm,Action<string,string,string> meth_showDetailInfoForm)
        {
            InitializeComponent();
            this.imglsv_mapImg.ThumbnailSize = new Size(this.imglsv_mapImg.Width - 30, this.imglsv_mapImg.Width - 30);
            this.imglsv_mapImg.View = ImageListViewDemo.View.Thumbnails;
            A_FormClose += meth_closeForm;
            A_ShowDetailInfoForm += meth_showDetailInfoForm;
            this.outLineResultHelper = outLineResultHelper;
            this.cassetData = cassetData;
            Init(cassetData.Data, cassetData.HeadText);
        }
        public FormResultCol(CassetData cassetData, OutLineResultHelper outLineResultHelper, Action<string, string, string> meth_closeForm, Action<string, string, string> meth_showDetailInfoForm, Action<string, string, string> meth_showReviewForm)
        {
            InitializeComponent();
            this.imglsv_mapImg.ThumbnailSize = new Size(this.imglsv_mapImg.Width - 30, this.imglsv_mapImg.Width - 30);
            this.imglsv_mapImg.View = ImageListViewDemo.View.Thumbnails;
            A_FormClose += meth_closeForm;
            A_ShowDetailInfoForm += meth_showDetailInfoForm;
            A_ShowReviewForm += meth_showReviewForm;
            this.outLineResultHelper = outLineResultHelper;
            this.cassetData = cassetData;
            Init(cassetData.Data, cassetData.HeadText);
        }
        CassetData cassetData;
        OutLineResultHelper outLineResultHelper;
        DataGridViewRow selectRow;
        CassetData.WaferData selectWaferData;
    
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

        #region 公共方法
        public void DisposeData()
        {
            A_FormClose = null;
            A_ShowDetailInfoForm = null;
            A_ShowReviewForm = null;
            imglsv_mapImg.Dispose();
            dtgv_readDatas.Dispose();
            dtgv_result.Dispose();

        }

        public CassetData GetCassetData()
        {
            return this.cassetData;
        }
        #endregion

        #region 私有方法
        void Init(List<string> data, string HeadText)
        {
            try
            {
                cassetData.waferDatas.ListChanged += WaferDatas_ListChanged;
                dtgv_result.DataSource = cassetData.waferDatas;

                dtgv_readDatas.Columns.Clear();
                string[] headTexts = HeadText.Split(',');

                foreach (string item in headTexts)
                {
                    DataGridViewTextBoxColumn txt_col = new DataGridViewTextBoxColumn();
                    txt_col.Name = item;
                    txt_col.HeaderText = item;
                    dtgv_readDatas.Columns.Add(txt_col);
                }

                dtgv_readDatas.Rows.Clear();
                foreach (string item in data)
                {
                    string[] datas = item.Split(',');
                    dtgv_readDatas.Rows.Add(datas.ToArray());
                }
                cbx_readWaferIDs.Items.Clear();
                for (int i = 0; i < dtgv_readDatas.Rows.Count; i++)
                {
                    if (dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.WaferIDFlag] != null)
                    {
                        if (dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.WaferIDFlag].Value != null)
                        {
                            cbx_readWaferIDs.Items.Add(dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.WaferIDFlag].Value.ToString());
                        }
                    }
                }


                if (outLineResultHelper.ResultHelperParam.ManagerTypes == OutLineResultHelperParam.ManagerType.单片管理)
                {
                    gbx_singleManager.Visible = true;
                }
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
        private void WaferDatas_ListChanged(object sender, ListChangedEventArgs e)
        {

            Color color;
            int index = 0;
            if (e != null && e.PropertyDescriptor != null)
            {
                if (e.PropertyDescriptor.Name == "Statue")
                {
                    if (cassetData.waferDatas.Count > e.NewIndex)
                    {
                        switch (cassetData.waferDatas[e.NewIndex].Statue)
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
                                if (cassetData.waferDatas[e.NewIndex].InspectResult == "OK")
                                {
                                    color = Color.LightSeaGreen;
                                }
                                else
                                {
                                    color = Color.DarkRed;
                                }
                                break;
                            case WaferResultStatue.已上传:
                                if (cassetData.waferDatas[e.NewIndex].InspectResult == "OK")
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

                        if (dtgv_result.Rows.Count > index)
                        {
                            if (dtgv_result.Rows[e.NewIndex].DefaultCellStyle.BackColor != color)
                            {
                                dtgv_result.Rows[e.NewIndex].DefaultCellStyle.BackColor = color;
                            }
                        }
                    }


                }

            }

        }
        #endregion

        #region 功能方法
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
        public void RemoveWafer(CassetData.WaferData wafer)
        {
            try
            {
                if (Directory.Exists(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + cassetData.CassetName + "\\" + wafer.OCRWaferID))
                {
                    Directory.Delete(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + cassetData.CassetName + "\\" + wafer.OCRWaferID, true);
                }
                else if (Directory.Exists(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + cassetData.CassetName + "\\" + wafer.LaserWaferID))
                {
                    Directory.Delete(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + cassetData.CassetName + "\\" + cassetData.waferDatas[selectRow.Index].LaserWaferID, true);
                }
                else if (Directory.Exists(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + cassetData.CassetName + "\\" + cassetData.waferDatas[selectRow.Index].FinalWaferID))
                {
                    Directory.Delete(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + cassetData.CassetName + "\\" + cassetData.waferDatas[selectRow.Index].FinalWaferID, true);
                }
                ImageListViewItem lv = imglsv_mapImg.Items.ToList().Find(s => s.Text == cassetData.waferDatas[selectRow.Index].OCRWaferID || s.Text == cassetData.waferDatas[selectRow.Index].FinalWaferID);
                if (lv != null)
                {
                    imglsv_mapImg.Items.Remove(lv);
                }
                cassetData.waferDatas.RemoveAt(selectRow.Index);
            }
            catch (Exception)
            {

                throw;
            }
     
        }
        /// <summary>
        /// 更新料片wafer结果
        /// </summary>
        /// <param name="cassetID"></param>
        /// <param name="waferID"></param>
        /// <param name="layerNo"></param>
        /// <param name="state"></param>
        /// <param name="isAlign"></param>
        /// <returns></returns>
        public bool UpdateWaferState(string cassetID, string waferID, string layerNo, string state, string isAlign,string cassetNo,string resultData,string station)
        {
            try
            {
                CassetData.WaferData waferData = new CassetData.WaferData();
                int layNo = Convert.ToInt16(layerNo);
                WaferStatue waferStatue = null;
                try
                {
                    int readTime = 0;
                    do
                    {
                        Thread.Sleep(100);
                        waferStatue = XMLSerializer<WaferStatue>.Load(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\WaferData.xml");
                        readTime++;
                        if (waferStatue == null)
                        {
                            Log.Error("第" + readTime.ToString() + "次读取料片状态文件失败:" + outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\WaferData.xml");
                            Thread.Sleep(1000);
                        }
                    } while (waferStatue == null && readTime < 3);
                    waferData.LayerNO = layNo;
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

                    return false;
                }



                #region 判断是否存在相同ID的
                CassetData.WaferData sameWafer = cassetData.waferDatas.FirstOrDefault(s => s.OCRWaferID.Equals(waferID) || s.FinalWaferID.Equals(waferID));

          
                if (sameWafer != null)
                {
                    cassetData.waferDatas.Remove(sameWafer);
                    ImageListViewItem lv = imglsv_mapImg.Items.ToList().Find(s => s.Text == sameWafer.OCRWaferID || s.Text == sameWafer.FinalWaferID);
                    if (lv != null)
                    {
                        imglsv_mapImg.BeginInvoke(new Action(() =>
                        {
                            imglsv_mapImg.Items.Remove(lv);
                        }));
                       
                    }
                }

                #endregion


                #region 添加进窗体List
                if (cassetData.waferDatas.Count > layNo && layNo != 0)
                {
                    cassetData.waferDatas.Insert(layNo - 1, waferData);
                }
                else
                {
                    cassetData.waferDatas.Add(waferData);
                }
                try
                {
                    this.dtgv_result.FirstDisplayedScrollingRowIndex = this.dtgv_result.Rows.Count - 1;
                }
                catch (Exception)
                {
                    
                }
                cassetData.recipeName = cassetData.waferDatas.FirstOrDefault().RecipeName;
                Thread.Sleep(1000);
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


                Task dataDeal = Task.Run(new Action(() =>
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
                }));

                do
                {
                    Thread.Sleep(1000);
                } while (!dataDeal.IsCompleted && !dataDeal.IsFaulted);

                this.BeginInvoke(new Action(() =>
                {
                    if (cassetData.waferDatas.Count > outLineResultHelper.ResultHelperParam.FormWaferSaveNum && outLineResultHelper.ResultHelperParam.ManagerTypes == OutLineResultHelperParam.ManagerType.单片管理)
                    {
                        CassetData.WaferData data = cassetData.waferDatas.First();
                        if (data != null)
                        {
                            cassetData.waferDatas.Remove(data);
                            ImageListViewItem lv = imglsv_mapImg.Items.ToList().Find(s => s.Text == data.OCRWaferID || s.Text == data.FinalWaferID);
                            if (lv != null)
                            {
                                imglsv_mapImg.BeginInvoke(new Action(() =>
                                {
                                    imglsv_mapImg.Items.Remove(lv);
                                }));
                            }

                        }
                    }
                }));

                return true;
           
            }
            catch (Exception ex)
            {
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
                if (waferData.Statue == WaferResultStatue.ID匹配)
                {
                    #region ID匹配上
                    if (!waferData.CombineStatue)
                    {
                        #region 进行离线合档
                        if (outLineResultHelper.MoveOriDataDir(waferData, waferData.OCRWaferID, tranWaferID))
                        {
                            if (!outLineResultHelper.OutLineCombineFine(waferData, waferData.CassetID, tranWaferID, waferData.WaferStation))
                            {
                                waferData.Statue = WaferResultStatue.离线合档失败;
                                if ( outLineResultHelper.MoveOriDataDir(waferData, tranWaferID, waferData.OCRWaferID))
                                {

                                }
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
                        }
                        else
                        {
                            return false;
                        }
                        #endregion
                    }
                    else
                    {
                        #region 已经合档过，改ID
                        if (ModiWaferID(waferData.OCRWaferID, tranWaferID, matchWaferID, waferData))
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

                            return true;
                        }
                        else
                        {
                            waferData.Statue = WaferResultStatue.ID匹配失败;
                            return false;
                        }
                        #endregion
                    }
                    #endregion
                }
                else
                {
                    #region 未匹配上ID
                    if (!outLineResultHelper.ResultHelperParam.PauseOutWhenIDMatchless)
                    {
                        WaferResultStatue waferStatue = waferData.Statue;
                        if (!outLineResultHelper.OutLineCombineFine(waferData, waferData.CassetID, waferData.OCRWaferID, waferData.WaferStation))
                        {
                            waferData.Statue = waferStatue;
                            return false;
                        }
                        else
                        {
                            waferData.Statue = waferStatue;
                            string imgPath = "";
                            switch (outLineResultHelper.ResultHelperParam.ShowImgType)
                            {
                                case PublicFuctionMeth.FileType.AOIMapImg:
                                    imgPath = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.OCRWaferID + "\\" + PublicFuctionMeth.FileType.AOIMapImg.ToString() + "\\";
                                    break;
                                case PublicFuctionMeth.FileType.CombineMapImg:
                                    imgPath = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.OCRWaferID + "\\" + PublicFuctionMeth.FileType.CombineMapImg.ToString() + "\\";
                                    break;
                                case PublicFuctionMeth.FileType.FilterCombineMapImg:
                                    imgPath = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.OCRWaferID + "\\" + PublicFuctionMeth.FileType.FilterCombineMapImg.ToString() + "\\";
                                    break;
                                case PublicFuctionMeth.FileType.CombineOKMapImg:
                                    imgPath = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.OCRWaferID + "\\" + PublicFuctionMeth.FileType.CombineOKMapImg.ToString() + "\\";
                                    break;
                                default:
                                    break;
                            }
                            AddImg(imgPath, waferData.OCRWaferID);
                            waferData.CombineStatue = true; 
                            return false;
                        }
                    }
                    else
                    {
                        WaferResultStatue waferStatue = waferData.Statue;
                        if (!outLineResultHelper.PauseWaferShow(waferData, waferData.CassetID, waferData.OCRWaferID, waferData.WaferStation))
                        {
                            return false;
                        }
                        else
                        {
                            waferData.Statue = waferStatue;
                            string imgPath = "";
                            switch (outLineResultHelper.ResultHelperParam.ShowImgType)
                            {
                                case PublicFuctionMeth.FileType.AOIMapImg:
                                    imgPath = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.OCRWaferID + "\\" + PublicFuctionMeth.FileType.AOIMapImg.ToString() + "\\";
                                    break;
                                case PublicFuctionMeth.FileType.CombineMapImg:
                                    imgPath = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.OCRWaferID + "\\" + PublicFuctionMeth.FileType.CombineMapImg.ToString() + "\\";
                                    break;
                                case PublicFuctionMeth.FileType.FilterCombineMapImg:
                                    imgPath = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.OCRWaferID + "\\" + PublicFuctionMeth.FileType.FilterCombineMapImg.ToString() + "\\";
                                    break;
                                case PublicFuctionMeth.FileType.CombineOKMapImg:
                                    imgPath = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.OCRWaferID + "\\" + PublicFuctionMeth.FileType.CombineOKMapImg.ToString() + "\\";
                                    break;
                                default:
                                    break;
                            }
                            AddImg(imgPath, waferData.OCRWaferID);
                            waferData.CombineStatue = false;
                            return false;
                        }
                    }
                    #endregion
                  
                }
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
        /// 根据waferID修改相关文件文件名称
        /// </summary>
        /// <param name="oriName">原waferID</param>
        /// <param name="newName">要修改的WaferID</param>
        /// <param name="tranName">改变的WaferID的过渡WaferID</param>
        /// <param name="waferData">对应的wafer对象</param>
        /// <returns></returns>
        public bool ModiWaferID(string oriName, string newName, string tranName, CassetData.WaferData waferData)
        {
            try
            {
                PublicFuctionMeth.UpLoadDataFileParam upLoadDataFileParam = null;
                string mes = "";
                if (!PublicFuctionMeth.UpLoadDataFileParam.Load(waferData.RecipeParamModelFilePath,out upLoadDataFileParam,out mes))
                {
                    Log.Error("修改文件数据时，加载对象失败,停止修改" + waferData.RecipeParamModelFilePath+mes);
                    return false;
                }
                RecipeLibrary.RecipeData recipeTemp = RecipeLibrary.RecipeData.LoadItemRecipeData(outLineResultHelper.ResultHelperParam.RecipeParamFilePath + "\\", waferData.RecipeName);
                if (recipeTemp == null)
                {
                    Log.Error("修改文件数据时，加载配方对象失败,停止修改" + waferData.RecipeParamModelFilePath + mes);
                    return false;
                }

                List<PublicFuctionMeth.UpLoadDataFileParam.NeedFile> NeedFiles;
                if (recipeTemp.uploadPathCol.UploadDataFileFollowRecipe)
                {
                    NeedFiles = recipeTemp.uploadPathCol.NeedFiles;
                }
                else
                {
                    NeedFiles = upLoadDataFileParam.NeedFiles;
                }

                if (upLoadDataFileParam != null)
                {
                    Log.Info("开始修改ID:" + oriName + "|#|" + newName);

                    if (NeedFiles.Count == 0)
                    {
                        Log.Info("需要修改上传的文件数目为0");
                    }

                    #region 移动Data数据至新片号ID文件夹
                    if (Directory.Exists(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + oriName + "\\"))
                    {
                        if (Directory.Exists(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\"))
                        {
                            bool DelFinish = false;
                            Task.Run(new Action(() =>
                            {
                                try
                                {
                                    Log.Error("文件夹:" + outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + "已存在准备删除");
                                    Directory.Delete(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\", true);
                                    DelFinish = true;

                                }
                                catch (Exception ex)
                                {
                                    Log.Error("删除已有文件夹:" + outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "异常");
                                    Log.Exception(ex);
                                    DelFinish = true;
                                }

                            }));
                            while (!DelFinish)
                            {
                                Log.Info("文件夹:" + outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + "删除中");
                                Thread.Sleep(1000);
                            }
                        }
                        int moveTime = 0;
                    MoveOriDir:
                        DirectoryInfo directoryInfo1 = new DirectoryInfo(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + oriName + "\\");
                        try
                        {
                            if (directoryInfo1.Exists)
                            {
                                moveTime++;
                                int fileNum = 0;
                                FileInfo[] files;
                                while (true)
                                {
                                    files = directoryInfo1.GetFiles("*.*", SearchOption.AllDirectories);
                                    //防止文件夹中还有NG小图正在写入无法移动文件夹
                                    if (files.Length == fileNum)
                                    {
                                        break;
                                    }
                                    else
                                    {
                                        fileNum = files.Length;
                                        Thread.Sleep(5000);
                                    }
                                }
                                directoryInfo1.MoveTo(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\");
                            }
                        }
                        catch (Exception ex)
                        {
                            Log.Error("修改匹配ID时移动原始数据文件夹异常" + moveTime + "次");
                            Log.Error("原路径:" + directoryInfo1.FullName);
                            Log.Error("目标路径:" + outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\");
                            Log.Exception(ex);
                            if (moveTime > 3)
                            {
                                Log.Error("修改匹配ID时移动原始数据文件夹异常次数过多" + moveTime + "次");
                                Log.Error("请检测文件夹是否被打开" + directoryInfo1.FullName);
                                return false;
                            }
                            goto MoveOriDir;
                        }
                    }
                    #endregion

                    string NewDataDir = outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + oriName;
                    if (outLineResultHelper.IsFileComplete(NewDataDir, waferData, NeedFiles))
                    {
                        DirectoryInfo directoryInfo = new DirectoryInfo(NewDataDir);
                        FileInfo[] fileInfos = directoryInfo.GetFiles();
                        #region 修改配置文件
                        foreach (PublicFuctionMeth.UpLoadDataFileParam.NeedFile item in NeedFiles)
                        {
                            FileInfo file = null;
                            string fileName = "";

                            #region 改文件名

                            file = fileInfos.FirstOrDefault(s => s.Name.Contains(item.FileFlag));
                            if (file != null)
                            {
                                if (item.NameContainWaferID)
                                {
                                    if (item.NameContainTranWaferID)
                                    {
                                        fileName = file.Name.Replace(oriName, newName);

                                    }
                                    else
                                    {
                                        fileName = file.Name.Replace(oriName, tranName);

                                    }
                                    if (file.FullName == file.DirectoryName + "\\" + fileName)
                                    {
                                        Log.Error("修改文件名失败,要复制的文件名与原名称相同:" + file.FullName);
                                        Log.Error("请检查改文件是否存在可以修改片号或镭刻号ID:" + item.FileFlag);
                                        return false;
                                    }
                                    using (File.Create(file.DirectoryName + "\\" + fileName)) { }
                                    File.Copy(file.FullName, file.DirectoryName + "\\" + fileName, true);
                                }
                                else
                                {
                                    fileName = file.Name;
                                }
                            }
                            else
                            {
                                if (!waferData.IsAlign && item.CanExitSkip)
                                {
                                    continue;
                                }
                                else
                                {
                                    MessageBox.Show("缺失文件" + item.FileFlag);
                                    Log.Error("缺失文件:" + outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetNO + "\\" + oriName + "找不到文件" + item.FileFlag);
                                    return false;
                                }

                            }
                            #endregion

                            #region 改文件里数据

                            if (item.waferIDDataLocas != null && item.waferIDDataLocas.Count > 0)
                            {
                                if (File.Exists(file.DirectoryName + "\\" + fileName))
                                {
                                    List<string[]> fileData = new List<string[]>();
                                    using (StreamReader sr = new StreamReader(file.DirectoryName + "\\" + fileName, Encoding.Default))
                                    {
                                        while (!sr.EndOfStream)
                                        {
                                            string[] data = sr.ReadLine().Split(',');
                                            fileData.Add(data);
                                        }
                                        sr.Close();
                                    }

                                    foreach (PublicFuctionMeth.UpLoadDataFileParam.NeedFile.WaferIDDataLoca waferIDDataLoca in item.waferIDDataLocas)
                                    {
                                        try
                                        {
                                            string tranID = fileData[waferIDDataLoca.RowIndex][waferIDDataLoca.ColumnIndex];
                                            if (waferIDDataLoca.ChangeAllColumn)
                                            {
                                                for (int i = waferIDDataLoca.RowIndex; i < fileData.Count; i++)
                                                {
                                                    if (waferIDDataLoca.InstallTranID)//替换过渡ID
                                                    {
                                                        fileData[i][waferIDDataLoca.ColumnIndex] = tranID.Replace(oriName, tranName);
                                                    }
                                                    else
                                                    {
                                                        fileData[i][waferIDDataLoca.ColumnIndex] = tranID.Replace(oriName, newName);

                                                    }
                                                    if (waferIDDataLoca.IsExitICChipID)//更新芯片刻号ID
                                                    {
                                                        //string ICChipI = fileData[i][waferIDDataLoca.ChipIDColIndex];
                                                        fileData[i][waferIDDataLoca.ChipIDColIndex] = waferData.ICChipID;
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                if (waferIDDataLoca.InstallTranID)//替换过渡ID
                                                {
                                                    fileData[waferIDDataLoca.RowIndex][waferIDDataLoca.ColumnIndex] = tranID.Replace(oriName, tranName);
                                                }
                                                else
                                                {
                                                    fileData[waferIDDataLoca.RowIndex][waferIDDataLoca.ColumnIndex] = tranID.Replace(oriName, newName);
                                                }
                                                if (waferIDDataLoca.IsExitICChipID)//更新芯片刻号ID
                                                {
                                                    //string ICChipI = fileData[i][waferIDDataLoca.ChipIDColIndex];
                                                    fileData[waferIDDataLoca.ChipIDRowIndex][waferIDDataLoca.ChipIDColIndex] = waferData.ICChipID;
                                                }
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            Log.Error("修改" + item.FileFlag + "文件内容异常,请检查修改的索引是否存在异常");
                                            Log.Error("行索引:"+waferIDDataLoca.RowIndex+"——列索引:"+ waferIDDataLoca.ColumnIndex);
                                            Log.Exception(ex);
                                        }
                                      
                                    }

                                    using (StreamWriter sw = new StreamWriter(file.DirectoryName + "\\" + fileName, false, Encoding.Default))
                                    {
                                        StringBuilder sb = new StringBuilder();
                                        foreach (string[] data in fileData)
                                        {
                                            sb = new StringBuilder();
                                            for (int i = 0; i < data.Length; i++)
                                            {
                                                sb.Append(data[i]);
                                                if (i != data.Length - 1)
                                                {
                                                    sb.Append(',');
                                                }
                                            }
                                            sw.WriteLine(sb.ToString());
                                        }
                                        sw.Flush();
                                        sw.Close();
                                    }
                                }
                            }

                            #endregion
                      
                            #region 修改D:\\Data文件
                            if (Directory.Exists(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + item.FileType.ToString() + "\\"))
                            {
                                //删除掉原来的文件
                                DirectoryInfo dirInfo = new DirectoryInfo(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + item.FileType.ToString() + "\\");
                                string name = "";
                                string corName = "";
                                FileInfo[] files = dirInfo.GetFiles();
                                if (item.FileType == PublicFuctionMeth.FileType.AOIMapImg || item.FileType == PublicFuctionMeth.FileType.CombineMapImg || item.FileType == PublicFuctionMeth.FileType.CombineOKMapImg || item.FileType == PublicFuctionMeth.FileType.FilterCombineMapImg)
                                {
                                    name = oriName + ".bmp";
                                    corName = newName + ".bmp";
                                }
                                else
                                {
                                    name = file.Name.Replace(item.FileFlag, "");
                                    corName = fileName.Replace(item.FileFlag, "");
                                    FileInfo delFile = files.FirstOrDefault(s => s.Name.Equals(name));


                                    using (File.Create(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + item.FileType + "\\" + corName)) { }
                                    File.Copy(file.DirectoryName + "\\" + fileName, outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + item.FileType + "\\" + corName, true);
                                    if (delFile != null)
                                    {
                                        File.Delete(delFile.FullName);
                                    }
                                }
                               
                            }


                            #endregion

                            #region 删除原文件
                            if (item.NameContainWaferID)
                            {
                                if (File.Exists(file.FullName))
                                {
                                    File.Delete(file.FullName);
                                }
                            }

                            #endregion
                        }
                        #endregion
                        #region 修改Data文件夹Map图显示名称
                        #region AOIMap
                        if (Directory.Exists(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + PublicFuctionMeth.FileType.AOIMapImg + "\\"))
                        {
                            //删除掉原来的文件
                            DirectoryInfo dirInfo = new DirectoryInfo(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + PublicFuctionMeth.FileType.AOIMapImg + "\\");
                            string name = "";
                            string corName = "";
                            FileInfo[] files = dirInfo.GetFiles();

                            name = oriName + ".bmp";
                            corName = newName + ".bmp";


                            FileInfo delFile = files.FirstOrDefault(s => s.Name.Equals(name));

                            if (delFile != null)
                            {
                                using (File.Create(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + PublicFuctionMeth.FileType.AOIMapImg + "\\" + corName)) { }
                                File.Copy(delFile.FullName, outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + PublicFuctionMeth.FileType.AOIMapImg + "\\" + corName, true);
                            
                                File.Delete(delFile.FullName);
                            }
                        }
                        #endregion
                        #region OriMap
                        if (Directory.Exists(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + PublicFuctionMeth.FileType.OriMapImg + "\\"))
                        {
                            //删除掉原来的文件
                            DirectoryInfo dirInfo = new DirectoryInfo(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + PublicFuctionMeth.FileType.OriMapImg + "\\");
                            string name = "";
                            string corName = "";
                            FileInfo[] files = dirInfo.GetFiles();

                            name = oriName + ".bmp";
                            corName = newName + ".bmp";


                            FileInfo delFile = files.FirstOrDefault(s => s.Name.Equals(name));

                            if (delFile != null)
                            {
                                using (File.Create(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + PublicFuctionMeth.FileType.OriMapImg + "\\" + corName)) { }
                                File.Copy(delFile.FullName, outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + PublicFuctionMeth.FileType.OriMapImg + "\\" + corName, true);

                                File.Delete(delFile.FullName);
                            }
                        }
                        #endregion
                        #region CombineMap
                        if (Directory.Exists(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + PublicFuctionMeth.FileType.CombineMapImg + "\\"))
                        {
                            //删除掉原来的文件
                            DirectoryInfo dirInfo = new DirectoryInfo(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + PublicFuctionMeth.FileType.CombineMapImg + "\\");
                            string name = "";
                            string corName = "";
                            FileInfo[] files = dirInfo.GetFiles();

                            name = oriName + ".bmp";
                            corName = newName + ".bmp";


                            FileInfo delFile = files.FirstOrDefault(s => s.Name.Equals(name));

                            if (delFile != null)
                            {
                                using (File.Create(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + PublicFuctionMeth.FileType.CombineMapImg + "\\" + corName)) { }
                                File.Copy(delFile.FullName, outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + PublicFuctionMeth.FileType.CombineMapImg + "\\" + corName, true);
                                File.Delete(delFile.FullName);
                            }
                        }
                        #endregion
                        #region CombineOKMap
                        if (Directory.Exists(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + PublicFuctionMeth.FileType.CombineOKMapImg + "\\"))
                        {
                            //删除掉原来的文件
                            DirectoryInfo dirInfo = new DirectoryInfo(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + PublicFuctionMeth.FileType.CombineOKMapImg + "\\");
                            string name = "";
                            string corName = "";
                            FileInfo[] files = dirInfo.GetFiles();

                            name = oriName + ".bmp";
                            corName = newName + ".bmp";


                            FileInfo delFile = files.FirstOrDefault(s => s.Name.Equals(name));

                            if (delFile != null)
                            {
                                using (File.Create(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + PublicFuctionMeth.FileType.CombineOKMapImg + "\\" + corName)) { }
                                File.Copy(delFile.FullName, outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + PublicFuctionMeth.FileType.CombineOKMapImg + "\\" + corName, true);
                          
                                File.Delete(delFile.FullName);
                            }
                        }
                        #endregion
                        #region FilterCombineMap
                        if (Directory.Exists(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + PublicFuctionMeth.FileType.FilterCombineMapImg + "\\"))
                        {
                            //删除掉原来的文件
                            DirectoryInfo dirInfo = new DirectoryInfo(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + PublicFuctionMeth.FileType.FilterCombineMapImg + "\\");
                            string name = "";
                            string corName = "";
                            FileInfo[] files = dirInfo.GetFiles();

                            name = oriName + ".bmp";
                            corName = newName + ".bmp";


                            FileInfo delFile = files.FirstOrDefault(s => s.Name.Equals(name));

                            if (delFile != null)
                            {
                                using (File.Create(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + PublicFuctionMeth.FileType.FilterCombineMapImg + "\\" + corName)) { }
                                File.Copy(delFile.FullName, outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + PublicFuctionMeth.FileType.FilterCombineMapImg + "\\" + corName, true);
                         
                                File.Delete(delFile.FullName);
                            }
                        }
                        #endregion
                 
                        #endregion



                        #region 修改结果统计文件夹的名称 以料盒No来命名不用修改
                        if (Directory.Exists(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + oriName + "\\"))
                        {
                            DirectoryInfo directoryInfo1 = new DirectoryInfo(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + oriName + "\\");

                            if (Directory.Exists(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\"))
                            {
                                Log.Info("新片号ID存在对应的结果文件,进行删除:" + outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\");
                                Directory.Delete(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\", true);
                            }
                            directoryInfo1.MoveTo(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\");
                        }

                        #endregion
                        #region 修改显示图片的名称及其路径
                       
                        ImageListViewItem imageListViewItem = imglsv_mapImg.Items.FirstOrDefault(s => s.Text.Equals(oriName));
                        if (imageListViewItem != null)
                        {
                            imglsv_mapImg.Invoke(new Action(() =>
                            {
                                imageListViewItem.Text = newName;
                                string imgPath = imageListViewItem.FileName.Replace(oriName + ".bmp", newName + ".bmp");
                                imgPath = imgPath.Replace(oriName, newName);

                                //泉州三安Map图以镭刻码为主
                                //string path = imgPath.Replace(newName + ".bmp", tranName + ".bmp");
                                //imageListViewItem.Text = tranName;
                                imageListViewItem.FileName = imgPath;
                                //imglsv_mapImg.Items.Remove(imageListViewItem);

                                //int index = imageListViewItem.Index;
                                //AddImg(imgPath, index);
                            }));

                        }
                        #endregion
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("文件缺失", "离线操作窗体");
                        Log.Info("片号结果文件缺失:" + NewDataDir);
                        return false;
                    }
                }
                else
                {
                    Log.Error("加载参数文件对象失败");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Log.Error("修改片号ID异常");
                Log.Exception(ex);
                return false;
            }
        }
        public bool ModiMeasureWaferID(string oriName, string newName, string tranName, CassetData.WaferData waferData)
        {
            try
            {
                PublicFuctionMeth.UpLoadDataFileParam upLoadDataFileParam = null;
                string mes = "";
                if (!PublicFuctionMeth.UpLoadDataFileParam.Load(waferData.RecipeParamModelFilePath,out upLoadDataFileParam,out mes))
                {
                    Log.Error("修改文件数据时，加载对象失败,停止修改" + waferData.RecipeParamModelFilePath + mes);
                    return false;
                }
                RecipeLibrary.RecipeData recipeTemp = RecipeLibrary.RecipeData.LoadItemRecipeData(outLineResultHelper.ResultHelperParam.RecipeParamFilePath + "\\", waferData.RecipeName);
                if (recipeTemp == null)
                {
                    Log.Error("修改文件数据时，加载配方对象失败,停止修改" + waferData.RecipeParamModelFilePath + mes);
                    return false;
                }

                List<PublicFuctionMeth.UpLoadDataFileParam.NeedFile> NeedFiles;
                if (recipeTemp.uploadPathCol.UploadDataFileFollowRecipe)
                {
                    NeedFiles = recipeTemp.uploadPathCol.NeedFiles;
                }
                else
                {
                    NeedFiles = upLoadDataFileParam.NeedFiles;
                }

                if (NeedFiles.Count == 0)
                {
                    Log.Info("需要修改上传的");
                }
                if (upLoadDataFileParam != null)
                {
                    Log.Info("开始修改ID:" + oriName + "|#|" + newName);
                    string filesDir = outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + oriName;
                    if (outLineResultHelper.IsFileComplete(filesDir, waferData, NeedFiles))
                    {
                        DirectoryInfo directoryInfo = new DirectoryInfo(filesDir);
                        FileInfo[] fileInfos = directoryInfo.GetFiles();
                        foreach (PublicFuctionMeth.UpLoadDataFileParam.NeedFile item in NeedFiles)
                        {
                            FileInfo file = null;
                            string fileName = "";

                            #region 改文件名

                            file = fileInfos.FirstOrDefault(s => s.Name.Contains(item.FileFlag));
                            if (file != null)
                            {
                                if (item.NameContainWaferID)
                                {
                                    if (item.NameContainTranWaferID)
                                    {
                                        fileName = file.Name.Replace(oriName, newName);

                                    }
                                    else
                                    {
                                        fileName = file.Name.Replace(oriName, tranName);

                                    }
                                    using (File.Create(file.DirectoryName + "\\" + fileName)) { }
                                    File.Copy(file.FullName, file.DirectoryName + "\\" + fileName, true);

                                }
                                else
                                {
                                    fileName = file.Name;
                                }
                            }
                            else
                            {
                                if (!waferData.IsAlign && item.CanExitSkip)
                                {
                                    continue;
                                }
                                else
                                {
                                    MessageBox.Show("缺失文件" + item.FileFlag);
                                    Log.Error("缺失文件:" + outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetNO + "\\" + oriName + "找不到文件" + item.FileFlag);
                                    return false;
                                }

                            }
                            #endregion

                            #region 改文件里数据
                            if (item.waferIDDataLocas != null && item.waferIDDataLocas.Count > 0)
                            {
                                if (File.Exists(file.DirectoryName + "\\" + fileName))
                                {
                                    List<string[]> fileData = new List<string[]>();
                                    using (StreamReader sr = new StreamReader(file.DirectoryName + "\\" + fileName, Encoding.Default))
                                    {
                                        while (!sr.EndOfStream)
                                        {
                                            string[] data = sr.ReadLine().Split(',');
                                            fileData.Add(data);
                                        }
                                        sr.Close();
                                    }

                                    foreach (PublicFuctionMeth.UpLoadDataFileParam.NeedFile.WaferIDDataLoca waferIDDataLoca in item.waferIDDataLocas)
                                    {
                                        string tranID = fileData[waferIDDataLoca.RowIndex][waferIDDataLoca.ColumnIndex];
                                        if (waferIDDataLoca.ChangeAllColumn)
                                        {
                                            for (int i = waferIDDataLoca.RowIndex; i < fileData.Count; i++)
                                            {
                                                if (waferIDDataLoca.InstallTranID)//替换过渡ID
                                                {
                                                    fileData[i][waferIDDataLoca.ColumnIndex] = tranID.Replace(oriName, tranName);
                                                }
                                                else
                                                {
                                                    fileData[i][waferIDDataLoca.ColumnIndex] = tranID.Replace(oriName, newName);

                                                }
                                                if (waferIDDataLoca.IsExitICChipID)//更新芯片刻号ID
                                                {
                                                    //string ICChipI = fileData[i][waferIDDataLoca.ChipIDColIndex];
                                                    fileData[i][waferIDDataLoca.ChipIDColIndex] = waferData.ICChipID;
                                                }
                                            }
                                        }
                                        else
                                        {
                                            if (waferIDDataLoca.InstallTranID)//替换过渡ID
                                            {
                                                fileData[waferIDDataLoca.RowIndex][waferIDDataLoca.ColumnIndex] = tranID.Replace(oriName, tranName);
                                            }
                                            else
                                            {
                                                fileData[waferIDDataLoca.RowIndex][waferIDDataLoca.ColumnIndex] = tranID.Replace(oriName, newName);
                                            }
                                            if (waferIDDataLoca.IsExitICChipID)//更新芯片刻号ID
                                            {
                                                //string ICChipI = fileData[i][waferIDDataLoca.ChipIDColIndex];
                                                fileData[waferIDDataLoca.ChipIDRowIndex][waferIDDataLoca.ChipIDColIndex] = waferData.ICChipID;
                                            }
                                        }
                                    }

                                    using (StreamWriter sw = new StreamWriter(file.DirectoryName + "\\" + fileName, false, Encoding.Default))
                                    {
                                        StringBuilder sb = new StringBuilder();
                                        foreach (string[] data in fileData)
                                        {
                                            sb = new StringBuilder();
                                            for (int i = 0; i < data.Length; i++)
                                            {
                                                sb.Append(data[i]);
                                                if (i != data.Length - 1)
                                                {
                                                    sb.Append(',');
                                                }
                                            }
                                            sw.WriteLine(sb.ToString());
                                        }
                                        sw.Flush();
                                        sw.Close();
                                    }
                                }
                            }

                            #endregion

                            #region 将文件复制一份至原来路径
                            //判断T:\\data里有没有相同WaferID的料片
                            if (Directory.Exists(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + oriName + "\\"))
                            {
                                if (Directory.Exists(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\"))
                                {
                                    bool DelFinish = false;
                                    Task.Run(new Action(() =>
                                    {
                                        try
                                        {
                                            Log.Error("文件夹:" + outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + "已存在准备删除");
                                            Directory.Delete(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\", true);
                                            DelFinish = true;

                                        }
                                        catch (Exception ex)
                                        {
                                            Log.Error("删除已有文件夹:" + outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "异常");
                                            Log.Exception(ex);
                                            DelFinish = true;
                                        }

                                    }));
                                    while (!DelFinish)
                                    {
                                        Log.Info("文件夹:" + outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + "删除中");
                                        Thread.Sleep(1000);
                                    }
                                }
                                int moveTime = 0;
                            MoveOriDir:
                                DirectoryInfo directoryInfo1 = new DirectoryInfo(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + oriName + "\\");
                                try
                                {
                                    if (directoryInfo1.Exists)
                                    {
                                        moveTime++;
                                        int fileNum = 0;
                                        FileInfo[] files;
                                        while (true)
                                        {
                                            files = directoryInfo1.GetFiles("*.*", SearchOption.AllDirectories);
                                            //防止文件夹中还有NG小图正在写入无法移动文件夹
                                            if (files.Length == fileNum)
                                            {
                                                break;
                                            }
                                            else
                                            {
                                                fileNum = files.Length;
                                                Thread.Sleep(5000);
                                            }
                                        }
                                        directoryInfo1.MoveTo(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\");
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Log.Error("修改匹配ID时移动原始数据文件夹异常" + moveTime + "次");
                                    Log.Error("原路径:" + directoryInfo1.FullName);
                                    Log.Error("目标路径:" + outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\");
                                    Log.Exception(ex);
                                    if (moveTime > 3)
                                    {
                                        Log.Error("修改匹配ID时移动原始数据文件夹异常次数过多" + moveTime + "次");
                                        return false;
                                    }
                                    goto MoveOriDir;
                                }

                            }
                            if (Directory.Exists(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + item.FileType.ToString() + "\\"))
                            {
                                //删除掉原来的文件
                                DirectoryInfo dirInfo = new DirectoryInfo(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + item.FileType.ToString() + "\\");
                                string name = file.Name.Replace(item.FileFlag, "");
                                FileInfo[] files = dirInfo.GetFiles();

                                FileInfo delFile = files.FirstOrDefault(s => s.Name.Equals(name));
                                if (delFile != null)
                                {
                                    File.Delete(delFile.FullName);
                                }
                                string corName = fileName.Replace(item.FileFlag, "");
                                using (File.Create(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + item.FileType + "\\" + corName)) { }
                                File.Copy(file.DirectoryName + "\\" + fileName, outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\" + item.FileType + "\\" + corName, true);
                            }
                            #endregion

                            #region 删除原文件
                            if (item.NameContainWaferID)
                            {
                                if (File.Exists(file.FullName))
                                {
                                    File.Delete(file.FullName);
                                }
                            }

                            #endregion
                        }
                        #region 修改结果统计文件夹的名称 以料盒No来命名不用修改
                        if (Directory.Exists(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + oriName + "\\"))
                        {
                            DirectoryInfo directoryInfo1 = new DirectoryInfo(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + oriName + "\\");

                            if (Directory.Exists(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\"))
                            {
                                Log.Info("新片号ID存在对应的结果文件,进行删除:" + outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\");
                                Directory.Delete(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\", true);
                            }
                            directoryInfo1.MoveTo(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\");
                        }

                        #endregion
                        #region 修改显示图片的名称及其路径

                        ImageListViewItem imageListViewItem = imglsv_mapImg.Items.FirstOrDefault(s => s.Text.Equals(oriName));
                        if (imageListViewItem != null)
                        {
                            imglsv_mapImg.Invoke(new Action(() =>
                            {
                                imageListViewItem.Text = newName;
                                string imgPath = imageListViewItem.FileName.Replace(oriName + ".bmp", newName + ".bmp");
                                imgPath = imgPath.Replace(oriName, newName);

                                //泉州三安Map图以镭刻码为主
                                //string path = imgPath.Replace(newName + ".bmp", tranName + ".bmp");
                                //imageListViewItem.Text = tranName;
                                imageListViewItem.FileName = imgPath;
                                //imglsv_mapImg.Items.Remove(imageListViewItem);

                                //int index = imageListViewItem.Index;
                                //AddImg(imgPath, index);
                            }));

                        }
                        #endregion
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("文件缺失", "离线操作窗体");
                        Log.Info("片号结果文件缺失:" + filesDir);
                        return false;
                    }
                }
                else
                {
                    Log.Error("加载参数文件对象失败");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Log.Error("修改片号ID异常");
                Log.Exception(ex);
                return false;
            }
        }
        /// <summary>
        /// 寻找匹配ID
        /// </summary>
        private WaferResultStatue FindMatchID(CassetData.WaferData waferData, string waferID,int layNo,out string matchWaferID,out string laserID)
        {
            matchWaferID = string.Empty;
            laserID = string.Empty;
            try
            {
                if (outLineResultHelper.ResultHelperParam.MatchWaferID)
                {
                    #region 需匹配片号ID
                    PublicFuctionMeth.UpLoadDataFileParam upLoadDataFileParam = null;
                    string mes = "";
                    if (PublicFuctionMeth.UpLoadDataFileParam.Load(waferData.RecipeParamModelFilePath,out upLoadDataFileParam,out mes))
                    {
                        if (layNo == 0)
                        {
                            return WaferResultStatue.未匹配ID;
                        }
                        string waferIDFlag = outLineResultHelper.ResultHelperParam.WaferIDFlag;
                        //是否按顺序找ID
                        if (upLoadDataFileParam.OrderCompare)
                        {
                            #region 顺序比对
                            if (outLineResultHelper.ResultHelperParam.IsExitLayNo)
                            {
                                #region 根据调档文件里的层数来进行匹配
                                string layNoFlag = outLineResultHelper.ResultHelperParam.LayNoFlag;
                                int layNoIndex = -1;
                                for (int i = 0; i < dtgv_readDatas.Rows.Count; i++)
                                {
                                    if (dtgv_readDatas.Rows[i].Cells[layNoFlag] != null && Convert.ToInt32(dtgv_readDatas.Rows[i].Cells[layNoFlag].Value.ToString()).Equals(layNo))
                                    {
                                        layNoIndex = i;
                                    }
                                }
                                if (layNoIndex == -1)
                                {
                                    return WaferResultStatue.未匹配ID;
                                }

                                if (upLoadDataFileParam.FindMatchID)
                                {
                                    #region 同层匹对ID
                                    bool isWaferID = false;
                                    if (outLineResultHelper.ResultHelperParam.IsMatchAllOCRID == true)
                                    {
                                        isWaferID = (dtgv_readDatas.Rows[layNoIndex].Cells[waferIDFlag] != null && dtgv_readDatas.Rows[layNoIndex].Cells[waferIDFlag].Value.ToString().Equals(waferID));
                                    }
                                    else
                                    {
                                        isWaferID = (dtgv_readDatas.Rows[layNoIndex].Cells[waferIDFlag] != null && dtgv_readDatas.Rows[layNoIndex].Cells[waferIDFlag].Value.ToString().Contains(waferID));
                                    }
                                    if (isWaferID)
                                    {
                                        //能找到对应的WaferID
                                        foreach (CassetData.WaferData item in cassetData.waferDatas)
                                        {
                                            if (item.LaserWaferID != null && item.LaserWaferID.Equals(dtgv_readDatas.Rows[layNoIndex].Cells[waferIDFlag].Value.ToString()))
                                            {
                                                Log.Error("ID已被占用" + item.LaserWaferID);
                                                return WaferResultStatue.ID已被占用;

                                            }
                                        }
                                        matchWaferID = dtgv_readDatas.Rows[layNoIndex].Cells[waferIDFlag].Value.ToString();
                                        if (outLineResultHelper.ResultHelperParam.IsExitICID)
                                        {
                                            waferData.ICChipID = dtgv_readDatas.Rows[layNoIndex].Cells[outLineResultHelper.ResultHelperParam.ICChipIDFlag].Value.ToString();//芯片刻号默认跟随片号变化
                                        }
                                        #region 是否使用过渡ID
                                        if (outLineResultHelper.ResultHelperParam.IsExitTranWafer)
                                        {
                                            if (dtgv_readDatas.Rows[layNoIndex].Cells[outLineResultHelper.ResultHelperParam.LaserIDFlag] != null)
                                            {
                                                laserID = dtgv_readDatas.Rows[layNoIndex].Cells[outLineResultHelper.ResultHelperParam.LaserIDFlag].Value.ToString();
                                            }
                                            else
                                            {
                                                return WaferResultStatue.过渡ID不存在;
                                            }
                                        }
                                        else
                                        {
                                            laserID = dtgv_readDatas.Rows[layNoIndex].Cells[waferIDFlag].Value.ToString();
                                        }
                                        return WaferResultStatue.ID匹配;
                                        #endregion
                                    }
                                    #endregion
                                }
                                else
                                {
                                    #region 根据层数直接写入
                                    foreach (CassetData.WaferData item in cassetData.waferDatas)
                                    {
                                        if (item.LaserWaferID != null && item.LaserWaferID.Equals(dtgv_readDatas.Rows[layNoIndex].Cells[waferIDFlag].Value.ToString()))
                                        {
                                            Log.Error("ID已被占用" + item.LaserWaferID);
                                            return WaferResultStatue.ID已被占用;

                                        }
                                    }
                                    matchWaferID = dtgv_readDatas.Rows[layNoIndex].Cells[waferIDFlag].Value.ToString();
                                    if (outLineResultHelper.ResultHelperParam.IsExitICID)
                                    {
                                        waferData.ICChipID = dtgv_readDatas.Rows[layNoIndex].Cells[outLineResultHelper.ResultHelperParam.ICChipIDFlag].Value.ToString();//芯片刻号默认跟随片号变化
                                    }
                                    #region 是否使用过渡ID
                                    if (outLineResultHelper.ResultHelperParam.IsExitTranWafer)
                                    {
                                        if (dtgv_readDatas.Rows[layNoIndex].Cells[outLineResultHelper.ResultHelperParam.LaserIDFlag] != null)
                                        {
                                            laserID = dtgv_readDatas.Rows[layNoIndex].Cells[outLineResultHelper.ResultHelperParam.LaserIDFlag].Value.ToString();
                                        }
                                        else
                                        {
                                            return WaferResultStatue.过渡ID不存在;
                                        }
                                    }
                                    else
                                    {
                                        laserID = dtgv_readDatas.Rows[layNoIndex].Cells[waferIDFlag].Value.ToString();
                                    }
                                    #endregion
                                    return WaferResultStatue.ID匹配;

                                    #endregion
                                }
                                #endregion
                            }
                            else
                            {
                                #region 顺序比对
                                if (dtgv_readDatas.Rows.Count >= layNo)
                                {
                                    if (upLoadDataFileParam.FindMatchID)
                                    {
                                        #region 行ID比对
                                        //顺序比对
                                        bool isWaferID = false;
                                        if (outLineResultHelper.ResultHelperParam.IsMatchAllOCRID == true)
                                        {
                                            isWaferID = (dtgv_readDatas.Rows[layNo - 1].Cells[outLineResultHelper.ResultHelperParam.WaferIDFlag] != null && dtgv_readDatas.Rows[layNo - 1].Cells[outLineResultHelper.ResultHelperParam.WaferIDFlag].Value.ToString().Equals(waferID));
                                        }
                                        else
                                        {
                                            isWaferID = (dtgv_readDatas.Rows[layNo - 1].Cells[outLineResultHelper.ResultHelperParam.WaferIDFlag] != null && dtgv_readDatas.Rows[layNo - 1].Cells[outLineResultHelper.ResultHelperParam.WaferIDFlag].Value.ToString().Contains(waferID));
                                        }

                                
                                        if (isWaferID)
                                        {     //能找到对应的WaferID
                                            foreach (CassetData.WaferData item in cassetData.waferDatas)
                                            {
                                                if (item.LaserWaferID != null && item.LaserWaferID.Equals(dtgv_readDatas.Rows[layNo - 1].Cells[outLineResultHelper.ResultHelperParam.WaferIDFlag].Value.ToString()))
                                                {
                                                    Log.Error("ID已被占用" + item.LaserWaferID);
                                                    return WaferResultStatue.ID已被占用;

                                                }
                                            }
                                            matchWaferID = dtgv_readDatas.Rows[layNo - 1].Cells[outLineResultHelper.ResultHelperParam.WaferIDFlag].Value.ToString();
                                            if (outLineResultHelper.ResultHelperParam.IsExitICID)
                                            {
                                                waferData.ICChipID = dtgv_readDatas.Rows[layNo - 1].Cells[outLineResultHelper.ResultHelperParam.ICChipIDFlag].Value.ToString();//芯片刻号默认跟随片号变化
                                            }
                                            #region 是否使用过渡ID
                                            if (outLineResultHelper.ResultHelperParam.IsExitTranWafer)
                                            {
                                                if (dtgv_readDatas.Rows[layNo - 1].Cells[outLineResultHelper.ResultHelperParam.LaserIDFlag] != null)
                                                {
                                                    laserID = dtgv_readDatas.Rows[layNo - 1].Cells[outLineResultHelper.ResultHelperParam.LaserIDFlag].Value.ToString();
                                                }
                                                else
                                                {
                                                    return WaferResultStatue.过渡ID不存在;
                                                }
                                            }
                                            else
                                            {
                                                laserID = dtgv_readDatas.Rows[layNo - 1].Cells[outLineResultHelper.ResultHelperParam.WaferIDFlag].Value.ToString();
                                            }
                                            return WaferResultStatue.ID匹配;


                                            #endregion
                                        }
                                        #endregion
                                    }
                                    else
                                    {
                                        #region
                                        if (dtgv_readDatas.Rows[layNo - 1].Cells[outLineResultHelper.ResultHelperParam.WaferIDFlag] != null)
                                        {
                                            //能找到对应的WaferID
                                            foreach (CassetData.WaferData item in cassetData.waferDatas)
                                            {
                                                if (item.LaserWaferID != null && item.LaserWaferID.Equals(dtgv_readDatas.Rows[layNo - 1].Cells[outLineResultHelper.ResultHelperParam.WaferIDFlag].Value.ToString()))
                                                {
                                                    Log.Error("ID已被占用" + item.LaserWaferID);
                                                    return WaferResultStatue.ID已被占用;

                                                }
                                            }
                                            matchWaferID = dtgv_readDatas.Rows[layNo - 1].Cells[outLineResultHelper.ResultHelperParam.WaferIDFlag].Value.ToString();
                                            if (outLineResultHelper.ResultHelperParam.IsExitICID)
                                            {
                                                waferData.ICChipID = dtgv_readDatas.Rows[layNo - 1].Cells[outLineResultHelper.ResultHelperParam.ICChipIDFlag].Value.ToString();//芯片刻号默认跟随片号变化
                                            }

                                            #region 是否使用过渡ID
                                            if (outLineResultHelper.ResultHelperParam.IsExitTranWafer)
                                            {
                                                if (dtgv_readDatas.Rows[layNo - 1].Cells[outLineResultHelper.ResultHelperParam.LaserIDFlag] != null)
                                                {
                                                    laserID = dtgv_readDatas.Rows[layNo - 1].Cells[outLineResultHelper.ResultHelperParam.LaserIDFlag].Value.ToString();
                                                }
                                                else
                                                {
                                                    return WaferResultStatue.过渡ID不存在;
                                                }
                                            }
                                            else
                                            {
                                                laserID = dtgv_readDatas.Rows[layNo - 1].Cells[outLineResultHelper.ResultHelperParam.WaferIDFlag].Value.ToString();
                                            }
                                            return WaferResultStatue.ID匹配;
                                            #endregion
                                        }
                                        #endregion
                                    }

                                }
                               
                                #endregion
                            }
                            #endregion
                        }
                        else
                        {
                            #region 非顺序比对
                            for (int i = 0; i < dtgv_readDatas.Rows.Count; i++)
                            {
                                bool isWaferID = false;
                                if (outLineResultHelper.ResultHelperParam.IsMatchAllOCRID == true)
                                {
                                    isWaferID = (dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.WaferIDFlag] != null && dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.WaferIDFlag].Value.ToString().Contains(waferID));
                                }
                                else
                                {
                                    isWaferID = (dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.WaferIDFlag] != null && dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.WaferIDFlag].Value.ToString().Contains(waferID));
                                }

                                if (isWaferID)
                                {
                                    #region 找到包含waferID列
                                    //能找到对应的WaferID
                                    foreach (CassetData.WaferData item in cassetData.waferDatas)
                                    {
                                        if (item.LaserWaferID != null && item.LaserWaferID.Equals(dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.WaferIDFlag].Value.ToString()))
                                        {
                                            Log.Error("ID已被占用" + item.LaserWaferID);
                                            return WaferResultStatue.ID已被占用;
                                        }
                                    }

                                    matchWaferID = dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.WaferIDFlag].Value.ToString();
                                    if (outLineResultHelper.ResultHelperParam.IsExitICID)
                                    {
                                        waferData.ICChipID = dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.ICChipIDFlag].Value.ToString();//芯片刻号默认跟随片号变化
                                    }
                                    #region 是否使用过渡ID
                                    if (outLineResultHelper.ResultHelperParam.IsExitTranWafer)
                                    {
                                        if (dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.LaserIDFlag] != null)
                                        {
                                            laserID = dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.LaserIDFlag].Value.ToString();
                                        }
                                        else
                                        {
                                            return WaferResultStatue.过渡ID不存在;
                                        }
                                    }
                                    else
                                    {
                                        laserID = dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.WaferIDFlag].Value.ToString();
                                    }
                                    #endregion
                                    return WaferResultStatue.ID匹配;
                                    #endregion

                                }
                            }
                            return WaferResultStatue.未匹配ID;
                            #endregion
                        }
                       
                    }
                    else
                    {
                        Log.Error("匹配片号时，加载对象失败" + waferData.RecipeParamModelFilePath+mes);
                        return WaferResultStatue.未匹配ID;
                    }
                    return WaferResultStatue.未匹配ID;
                    #endregion
                }
                else
                {
                    matchWaferID = waferID;
                    laserID = waferID;
                    return WaferResultStatue.ID匹配;
                }
              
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
            this.Invoke(new Action(() =>
            {
                try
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
                                FileInfo needFile = files.FirstOrDefault(s => s.Name.Contains(ID));
                                if (needFile != null)
                                {
                                    ImageListViewItem imageListViewItem = imglsv_mapImg.Items.FirstOrDefault(s => s.Text.Equals(ID));
                                    if (imageListViewItem != null)
                                    {
                                        imglsv_mapImg.Items.Remove(imageListViewItem);
                                    }
                                    ImageListViewItem lvi = new ImageListViewItem(needFile.FullName);
                                    lvi.Text = Path.GetFileNameWithoutExtension(ID);
                                    // lvi.Tag = path;//为tag赋值图片地址
                                    foreach (var item in this.imglsv_mapImg.SelectedItems)
                                    {
                                        item.Selected = false;
                                    }
                                    lvi.Selected = true;
                                    if (index == -1)
                                    {
                                        this.imglsv_mapImg.Items.Add(lvi);
                                    }
                                    else
                                    {
                                        this.imglsv_mapImg.Items.Insert(index, lvi);
                                    }
                                    if (lvi != null)
                                    {
                                        this.imglsv_mapImg.EnsureVisible(lvi.Index);

                                        lvi.Selected = true;
                                        lvi.Focused = true;

                                        dtgv_result.ClearSelection();
                                        dtgv_result.Rows[lvi.Index].Selected = true;
                                        this.dtgv_result.FirstDisplayedScrollingRowIndex = lvi.Index;
                                        selectWaferData = cassetData.waferNGDatas[lvi.Index];
                                    }

                                    Thread.Sleep(10);

                                    break;
                                }

                            }
                            readTimes++;
                            Thread.Sleep(100);
                        }
                        else
                        {
                            readTimes++;
                            Thread.Sleep(100);
                        }

                    } while (readTimes < 3);
                }
                catch (Exception ex)
                {
                    Log.Error("往窗体添加map图像异常:" + ID + "||" + ex.Message);
                }
            }));
        }

        /// <summary>
        /// 添加图片
        /// </summary>
        /// <param name="path"></param>
        /// <param name="ID"></param>
        /// <param name="index"></param>
        private void RemoveImageView(string ID)
        {
            try
            {
                this.BeginInvoke(new Action(() =>
                {
                    ImageListViewItem imageListViewItem = imglsv_mapImg.Items.FirstOrDefault(s => s.Text.Equals(ID));
                    if (imageListViewItem != null)
                    {
                        imglsv_mapImg.Items.Remove(imageListViewItem);
                        Log.Error("离线操作窗体::移除料片:" + ID + "窗体");
                    }
                    Thread.Sleep(100);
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

                if (!outLineResultHelper.OutLineCombineFine(waferData, waferData.CassetID, waferID, waferData.WaferStation, combineType, aoiChips,true))
                {
                    waferData.Statue = WaferResultStatue.离线合档失败;

                    MessageBox.Show("离线合档失败!!");
                }
                else
                {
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
                    waferData.Statue = WaferResultStatue.可上传;
                }
            }));
        }
        #endregion
        #region 控件事件
        private void 指定点位合档ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (selectRow != null)
            {
                CassetData.WaferData waferData = cassetData.waferDatas[selectRow.Index];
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
                CassetData.WaferData waferData = cassetData.waferDatas[selectRow.Index];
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
            this.Invoke(new Action(() =>
            {
                if (selectRow != null)
                {
                    txt_matchWaferID.Text = cassetData.waferDatas[selectRow.Index].LaserWaferID;
                    if (cassetData.waferDatas.Count >= selectRow.Index)
                    {
                        selectWaferData = cassetData.waferDatas[selectRow.Index];
                    }
                    gbx_waferOCRImg.Text = "OCRID:" + cassetData.waferDatas[selectRow.Index].OCRWaferID;
                    if (File.Exists(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + selectWaferData.CassetID + "$" + selectWaferData.WaferStation + "\\" + selectWaferData.OCRWaferID + "\\" + "OCRImage.jpg"))
                    {
                        pbx_imgOCR.ImageLocation = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + selectWaferData.CassetID + "$" + selectWaferData.WaferStation + "\\" + selectWaferData.OCRWaferID + "\\" + "OCRImage.jpg";
                    }
                    else if (File.Exists(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + selectWaferData.CassetID + "$" + selectWaferData.WaferStation + "\\" + selectWaferData.LaserWaferID + "\\" + "OCRImage.jpg"))
                    {
                        pbx_imgOCR.ImageLocation = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + selectWaferData.CassetID + "$" + selectWaferData.WaferStation + "\\" + selectWaferData.LaserWaferID + "\\" + "OCRImage.jpg";
                    }
                    else if (File.Exists(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + selectWaferData.CassetID + "$" + selectWaferData.WaferStation + "\\" + selectWaferData.FinalWaferID + "\\" + "OCRImage.jpg"))
                    {
                        pbx_imgOCR.ImageLocation = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + selectWaferData.CassetID + "$" + selectWaferData.WaferStation + "\\" + selectWaferData.FinalWaferID + "\\" + "OCRImage.jpg";
                    }
                    else
                    {
                        pbx_imgOCR.ImageLocation = null;
                        Log.Error("未找到OCR图片");
                    }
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
                                lv.Focused = true;

                                imageListView.EnsureVisible(lv.Index);
                                imageListView.Refresh();
                            }
                        }
                        catch (Exception ex)
                        {
                            Log.Error("寻找对应map图异常");
                        }
                    }
                }
            }));
        }

        private void cbx_waferIDManagerEnable_CheckedChanged(object sender, EventArgs e)
        {
            if (e!=null)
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
            if (selectWaferData != null)
            {
                if ((int)selectWaferData.Statue >= (int)WaferResultStatue.ID匹配)
                {
                    try
                    {
                        selectWaferData.Statue = WaferResultStatue.等待上传;
                        outLineResultHelper.AddUploadWafer(selectWaferData);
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
                if (selectRow != null)
                {
                    txt_matchWaferID.Text = cassetData.waferDatas[selectRow.Index].LaserWaferID;
                    if (cassetData.waferDatas.Count >= selectRow.Index)
                    {
                        selectWaferData = cassetData.waferDatas[selectRow.Index];
                    }
                    gbx_waferOCRImg.Text = "OCRID:" + cassetData.waferDatas[selectRow.Index].OCRWaferID;

                    if (pbx_imgOCR.Image != null)
                    {
                        //pbx_imgOCR.Image.Dispose();
                    }

                    if (File.Exists(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + selectWaferData.CassetID+"$"+selectWaferData.WaferStation + "\\" + selectWaferData.OCRWaferID + "\\" + "OCRImage.jpg"))
                    {
                        pbx_imgOCR.ImageLocation = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + selectWaferData.CassetID + "$" + selectWaferData.WaferStation + "\\" + selectWaferData.OCRWaferID + "\\" + "OCRImage.jpg";
                    }
                    else if (File.Exists(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + selectWaferData.CassetID + "$" + selectWaferData.WaferStation + "\\" + selectWaferData.LaserWaferID + "\\" + "OCRImage.jpg"))
                    {
                        pbx_imgOCR.ImageLocation = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + selectWaferData.CassetID + "$" + selectWaferData.WaferStation + "\\" + selectWaferData.LaserWaferID + "\\" + "OCRImage.jpg";
                    }
                    else if (File.Exists(outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + selectWaferData.CassetID + "$" + selectWaferData.WaferStation + "\\" + selectWaferData.FinalWaferID + "\\" + "OCRImage.jpg"))
                    {
                        pbx_imgOCR.ImageLocation = outLineResultHelper.ResultHelperParam.OriFilePath + "\\" + selectWaferData.CassetID + "$" + selectWaferData.WaferStation + "\\" + selectWaferData.FinalWaferID + "\\" + "OCRImage.jpg";
                    }
                    else
                    {
                        pbx_imgOCR.ImageLocation = null;
                        Log.Error("未找到OCR图片");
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

        private void cbx_readWaferIDs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_readWaferIDs.SelectedItem != null)
            {
                txt_matchWaferID.Text = cbx_readWaferIDs.SelectedItem.ToString();
            }
        }

        private void btn_setWaferID_Click(object sender, EventArgs e)
        {
            if (selectRow != null)
            {
                string matchWaferID = txt_matchWaferID.Text.Trim();
                string finalWaferID = txt_matchWaferID.Text.Trim();
                string changeWaferID = txt_matchWaferID.Text.Trim();
             
                if (matchWaferID == string.Empty)
                {
                    MessageBox.Show("matchWaferID不能为空", "离线操作窗体");
                    return;
                }
                int num = 0;
                foreach (CassetData.WaferData item in cassetData.waferDatas)
                {
                    if (item.LaserWaferID != null && item.LaserWaferID.Equals(matchWaferID))
                    {
                        MessageBox.Show("已存在同名matchWaferID", "离线操作窗体");
                        if (dtgv_result.Rows.Count>=num)
                        {
                            dtgv_result.Rows[num].Selected = true;
                        }
                        
                        return;
                    }
                    num++;
                }
                if (cassetData.waferDatas.Count >= selectRow.Index)
                {
                    CassetData.WaferData waferData = cassetData.waferDatas[selectRow.Index];
                    if (waferData.LaserWaferID == string.Empty)
                    {
                        if (outLineResultHelper.ResultHelperParam.IsExitTranWafer)
                        {
                            for (int i = 0; i < dtgv_readDatas.Rows.Count; i++)
                            {
                                if (dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.WaferIDFlag].Value.ToString().Equals(matchWaferID))
                                {
                                    if (dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.LaserIDFlag] != null)
                                    {
                                        finalWaferID = dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.LaserIDFlag].Value.ToString();
                                        changeWaferID = dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.LaserIDFlag].Value.ToString();
                                        waferData.Statue = WaferResultStatue.ID匹配;
                                    }
                                    else
                                    {
                                        waferData.Statue = WaferResultStatue.未匹配ID;
                                        MessageBox.Show("未找到过渡ID列,请排查该列标识是否错误,或读取文件是否缺失该数据", "离线操作窗体");
                                        Log.Error("离线操作窗体::未找到过渡ID列,请排查该列标识是否错误,或读取文件是否缺失该数据");
                                        return;
                                    }
                                }
                            }
                        }
                        else
                        {
                            waferData.Statue = WaferResultStatue.ID匹配;
                        }
                        for (int i = 0; i < dtgv_readDatas.Rows.Count; i++)
                        {
                            if (outLineResultHelper.ResultHelperParam.IsExitICID)
                            {
                                if (outLineResultHelper.ResultHelperParam.IsExitTranWafer)
                                {
                                    if (dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.WaferIDFlag].Value.ToString().Equals(matchWaferID))
                                    {
                                        waferData.ICChipID = dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.ICChipIDFlag].Value.ToString();
                                    }
                                }
                                else
                                {
                                    if (dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.LaserIDFlag].Value.ToString().Equals(matchWaferID))
                                    {
                                        waferData.ICChipID = dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.ICChipIDFlag].Value.ToString();
                                    }
                                }
                            }
                        }

                        Task.Run(new Action(() =>
                        {
                            if (!WaferIDCorrect(waferData, matchWaferID, finalWaferID))
                            {
                                Log.Error("修改ID失败");
                            }
                            else
                            {
                                RemoveImageView(waferData.OCRWaferID);
                                waferData.Statue = WaferResultStatue.可上传;
                            }
                        }));
                     
                        }
                    else
                    {
                        MessageBox.Show("匹配ID已有值,请使用修改匹配ID按钮", "离线操作窗体");
                    }

                }

            }

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sendSign"></param>
        /// <returns></returns>
        public bool JudgeInspectNum(bool sendSign = false)
        {

            int inspectTestNum = 0;
            for (int i = 0; i < dtgv_readDatas.Rows.Count; i++)
            {
                if (dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.InspectFlag].Value != null && dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.InspectFlag].Value.ToString() == "1")
                {
                    inspectTestNum++;
                }
            }
            if (inspectTestNum != cassetData.waferDatas.Count)
            {
                if (sendSign)
                {
                    try
                    {
                        outLineResultHelper.ResultHelperParam.TcpClient.SendData("离线窗体上传受阻,请查看", Encoding.Default);
                    }
                    catch (Exception ex)
                    {
                        Log.Error("客户端发送信息异常:判断抽检数与完成数");
                        Log.Exception(ex);
                    }
                }


                if (DialogResult.No == MessageBox.Show("完成数目:" + cassetData.waferDatas.Count + "与抽测数目:" + inspectTestNum + "不一致,是否继续上传？？？", "离线数据窗体", MessageBoxButtons.YesNo))
                {
                    return false;
                }

            }
            return true;
        }

        private void btn_allUpload_Click(object sender, EventArgs e)
        {
            Thread.Sleep(100);
    
            int judge = outLineResultHelper.IsFinishAll(cassetData, true);
            if (judge == 1)
            {
                try
                {
                    outLineResultHelper.AddUploadCasset(cassetData);

                }
                catch (Exception ex)
                {

                    Log.Info("整批上传异常" + cassetData.CassetName);
                    Log.Exception(ex);
                }
            }
            else 
            {
                MessageBox.Show(((CassetInspectStatue)judge).ToString(), "离线窗体");
            }




        }

        private void FormResultCol_Load(object sender, EventArgs e)
        {
            if (e!=null)
            {
                this.BeginInvoke(new Action(() =>
                {
                    Thread.Sleep(500);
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
        }

        private void btn_clearCasset_Click(object sender, EventArgs e)
        {
            if (A_FormClose != null)
            {
                if (DialogResult.Yes == MessageBox.Show("是否清除该料框？？", "离线操作窗体", MessageBoxButtons.YesNo))
                {
                    if (outLineResultHelper.ResultHelperParam.ManagerTypes==OutLineResultHelperParam.ManagerType.整批管理)
                    {
                        if (cassetData.waferDatas.Count != dtgv_readDatas.Rows.Count)
                        {
                            if (DialogResult.Yes == MessageBox.Show("料框完成数目不正确,是否删除对应的料框文件夹？？", "离线操作窗体", MessageBoxButtons.YesNo))
                            {
                                if (Directory.Exists(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + cassetData.CassetName + "\\"))
                                {
                                    Directory.Delete(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + cassetData.CassetName + "\\", true);
                                }
                            }
                        }
                    }
                   
                    A_FormClose(cassetData.CassetName,cassetData.CassetNo,cassetData.Station);
                    outLineResultHelper = null;
                    cassetData = null;
                }

            }
        }

        private void imglsv_mapImg_ItemClick(object sender, ItemClickEventArgs e)
        {
            string text = e.Item.Text;
            this.imglsv_mapImg.EnsureVisible(e.Item.Index);


            CassetData.WaferData wafer = cassetData.waferDatas.FirstOrDefault(s => s.OCRWaferID == text || s.FinalWaferID == text);
            if (wafer != null)
            {
                int index = cassetData.waferDatas.IndexOf(wafer);
                dtgv_result.ClearSelection();
                dtgv_result.Rows[index].Selected = true;
                this.dtgv_result.FirstDisplayedScrollingRowIndex = index;
                selectWaferData = cassetData.waferDatas[index];
            }
            //for (int i = 0; i < cassetData.waferDatas.Count; i++)
            //{
            //    if (cassetData.waferDatas[i].OCRWaferID == text|| cassetData.waferDatas[i].MatchWaferID == text)
            //    {
            //        dtgv_result.Rows[i].Selected = true;
            //        selectRow = dtgv_result.Rows[i];//这个数据就是选中行数据。
            //        selectWaferData = cassetData.waferDatas[i];
            //        break;
            //    }
            //    else
            //    {
            //        dtgv_result.Rows[i].Selected = false;
            //    }
            //}

            if (ckb_showBig.Checked)
            {
                FormWaferImgDisp formOjb = new FormWaferImgDisp(imglsv_mapImg.SelectedItems[0].FileName.ToString());
                formOjb.Show();
            }
        }

        private void btn_modiMatchID_Click(object sender, EventArgs e)
        {
            if (selectRow != null && cbx_readWaferIDs.SelectedItem != null)
            {
                string matchWaferID = cbx_readWaferIDs.SelectedItem.ToString();
                string finalWaferID = cbx_readWaferIDs.SelectedItem.ToString();
                string changeWaferID = cbx_readWaferIDs.SelectedItem.ToString();
                if (matchWaferID == string.Empty)
                {
                    MessageBox.Show("ID不能为空");
                    return;
                }
                foreach (CassetData.WaferData item in cassetData.waferDatas)
                {
                    if (item.LaserWaferID != null && item.LaserWaferID.Equals(matchWaferID))
                    {
                        MessageBox.Show("已存在同名matchWaferID");
                        Log.Error("已存在同名matchWaferID" + item.LaserWaferID);
                        return;
                    }
                }
                if (cassetData.waferDatas.Count >= selectRow.Index)
                {
                    CassetData.WaferData waferData = cassetData.waferDatas[selectRow.Index];
                    if (waferData.LaserWaferID == string.Empty)
                    {
                        MessageBox.Show("MatchID未设置,不可以修改");
                        Log.Error("MatchID未设置,不可以修改" + waferData.OCRWaferID);
                        return;
                    }
                    if (outLineResultHelper.ResultHelperParam.IsExitTranWafer)
                    {
                        //是否存在过渡WaferID片号
                        if (waferData.FinalWaferID == string.Empty)
                        {
                            MessageBox.Show("FinalWaferID未设置,不可以修改");
                            Log.Error("FinalWaferID未设置,不可以修改" + waferData.OCRWaferID);
                            return;
                        }
                        for (int i = 0; i < dtgv_readDatas.Rows.Count; i++)
                        {
                            if (dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.WaferIDFlag].Value.ToString().Equals(matchWaferID))
                            {
                                if (dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.LaserIDFlag] != null)
                                {
                                    finalWaferID = dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.LaserIDFlag].Value.ToString();
                                    changeWaferID = dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.LaserIDFlag].Value.ToString();
                                }
                                else
                                {
                                    MessageBox.Show("未找到过渡ID列,请排查该列标识是否错误,或读取文件是否缺失该数据", "离线操作窗体");
                                    Log.Error("离线操作窗体::未找到过渡ID列,请排查该列标识是否错误,或读取文件是否缺失该数据");
                                    return;
                                }
                            }
                        }
                    }
                    for (int i = 0; i < dtgv_readDatas.Rows.Count; i++)
                    {
                        if (outLineResultHelper.ResultHelperParam.IsExitICID)
                        {
                            if (outLineResultHelper.ResultHelperParam.IsExitTranWafer)
                            {
                                if (dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.WaferIDFlag].Value.ToString().Equals(matchWaferID))
                                {
                                    waferData.ICChipID = dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.ICChipIDFlag].Value.ToString();
                                }
                            }
                            else
                            {
                                if (dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.LaserIDFlag].Value.ToString().Equals(matchWaferID))
                                {
                                    waferData.ICChipID = dtgv_readDatas.Rows[i].Cells[outLineResultHelper.ResultHelperParam.ICChipIDFlag].Value.ToString();
                                }
                            }
                        }
                    }

                    if (ModiWaferID(waferData.FinalWaferID, changeWaferID, matchWaferID, waferData))
                    {
                        waferData.LaserWaferID = matchWaferID;
                        waferData.FinalWaferID = finalWaferID;
                        waferData.Statue = WaferResultStatue.ID匹配;
                        Log.Error("设置成功,已将:" + waferData.OCRWaferID + "改为" + waferData.LaserWaferID);
                    }
                    else
                    {
                        waferData.Statue = WaferResultStatue.ID匹配失败;
                        Log.Error("设置异常:" + waferData.OCRWaferID);
                    }
                }
            }
        }

        private void 删除ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectRow != null)
            {
                if (DialogResult.Yes == MessageBox.Show("是否删除料片:" + cassetData.waferDatas[selectRow.Index].OCRWaferID + "Or" + cassetData.waferDatas[selectRow.Index].LaserWaferID,"tips",MessageBoxButtons.YesNo))
                {
                    if (Directory.Exists(outLineResultHelper.ResultHelperParam.ResultFileColDir+"\\"+cassetData.CassetName+"\\" + cassetData.waferDatas[selectRow.Index].OCRWaferID))
                    {
                        Directory.Delete(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + cassetData.CassetName + "\\" + cassetData.waferDatas[selectRow.Index].OCRWaferID, true);
                    }
                    else if (Directory.Exists(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + cassetData.CassetName + "\\" + cassetData.waferDatas[selectRow.Index].LaserWaferID))
                    {
                        Directory.Delete(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + cassetData.CassetName + "\\" + cassetData.waferDatas[selectRow.Index].LaserWaferID, true);
                    }
                    else if (Directory.Exists(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + cassetData.CassetName + "\\" + cassetData.waferDatas[selectRow.Index].FinalWaferID))
                    {
                        Directory.Delete(outLineResultHelper.ResultHelperParam.ResultFileColDir + "\\" + cassetData.CassetName + "\\" + cassetData.waferDatas[selectRow.Index].FinalWaferID, true);
                    }
                    ImageListViewItem lv = imglsv_mapImg.Items.ToList().Find(s => s.Text == cassetData.waferDatas[selectRow.Index].OCRWaferID || s.Text == cassetData.waferDatas[selectRow.Index].FinalWaferID);
                    if (lv != null)
                    {
                        imglsv_mapImg.Items.Remove(lv);
                    }
                    cassetData.waferDatas.RemoveAt(selectRow.Index);
                }
            }
        }

        private void 查看详细ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectRow!=null)
            {
                if (A_ShowDetailInfoForm!=null)
                {
                    if (cassetData.waferDatas[selectRow.Index].FinalWaferID!="")
                    {
                        A_ShowDetailInfoForm(cassetData.waferDatas[selectRow.Index].CassetID, cassetData.waferDatas[selectRow.Index].FinalWaferID, cassetData.waferDatas[selectRow.Index].WaferStation);
                    }
                    else
                    {
                        A_ShowDetailInfoForm(cassetData.waferDatas[selectRow.Index].CassetID, cassetData.waferDatas[selectRow.Index].OCRWaferID, cassetData.waferDatas[selectRow.Index].WaferStation);
                    }
                }
            }
        }

        #endregion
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
                cassetData.waferDatas.Add(wafer);
            
            }
        }
        private void 复判进行ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectRow != null)
            {
                if (A_ShowReviewForm != null)
                {
                    if (cassetData.waferDatas[selectRow.Index].FinalWaferID != "")
                    {
                        A_ShowReviewForm(cassetData.waferDatas[selectRow.Index].CassetID, cassetData.waferDatas[selectRow.Index].FinalWaferID, cassetData.waferDatas[selectRow.Index].WaferStation);
                    }
                    else
                    {
                        A_ShowReviewForm(cassetData.waferDatas[selectRow.Index].CassetID, cassetData.waferDatas[selectRow.Index].OCRWaferID, cassetData.waferDatas[selectRow.Index].WaferStation);
                    }
                }
            }
        }

        private void dtgv_result_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
