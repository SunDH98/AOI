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
using ImageListViewDemo;

namespace InspectDataSummary
{


    public partial class FormSummaryOfResult : UserControl
    {
       
        /// <summary>
        /// 结果汇总窗体
        /// </summary>
        /// <param name="reportItem">显示的报表列项</param>
        /// <param name="waferSummaryResults">汇总的数据</param>
        public FormSummaryOfResult(BindingList<WaferStatue> waferStatues,string inspectResultPath,string inspectImgPath,string productBasePath,int ImageSaveNum)
        {
            InitializeComponent();
            InspectResultPath = inspectResultPath;
            InspectImgPath = inspectImgPath;
            ProductBasePath = productBasePath;
            this.list_waferStatuesFinish = waferStatues;
            SaveImgNum = ImageSaveNum;
            if (ImageSaveNum > nud_imgSaveNum.Maximum)
            {
                nud_imgSaveNum.Value = nud_imgSaveNum.Maximum;
            }
            else
            {
                nud_imgSaveNum.Value = ImageSaveNum;
            }
          
            InitDTGVCol();
        }

        /// <summary>
        /// 结果汇总窗体
        /// </summary>
        /// <param name="reportItem">显示的报表列项</param>
        /// <param name="waferSummaryResults">汇总的数据</param>
        public FormSummaryOfResult(BindingList<WaferStatue> waferStatues, string inspectResultPath, string inspectImgPath, string productBasePath, SaveWaferImgParam saveWaferImgParam)
        {
            InitializeComponent();
            InspectResultPath = inspectResultPath;
            InspectImgPath = inspectImgPath;
            ProductBasePath = productBasePath;
            this.list_waferStatuesFinish = waferStatues;
            this.saveWaferImgParam = saveWaferImgParam;

            dtpk_timeStart.Value = saveWaferImgParam.TimeStart;
            dtpk_timeEnd.Value = saveWaferImgParam.TimeEnd;
            cbx_useSaveNGNum.Checked = saveWaferImgParam.OnlySaveNGInTime;
            nud_imgSaveNum.Value = saveWaferImgParam.WaferSaveNum;
           
            InitDTGVCol();
        }
        /// <summary>
        /// 结果汇总窗体
        /// </summary>
        /// <param name="reportItem">显示的报表列项</param>
        /// <param name="waferSummaryResults">汇总的数据</param>
        public FormSummaryOfResult(BindingList<WaferStatue> waferStatuesFinish,BindingList<WaferStatue> waferStatuesInspect, string inspectResultPath, string inspectImgPath, string productBasePath, SaveWaferImgParam saveWaferImgParam)
        {
            InitializeComponent();
            InspectResultPath = inspectResultPath;
            InspectImgPath = inspectImgPath;
            ProductBasePath = productBasePath;
            this.list_waferStatuesFinish = waferStatuesFinish;
            this.list_waferStatuesInspect = waferStatuesInspect;
            this.saveWaferImgParam = saveWaferImgParam;

            dtpk_timeStart.Value = saveWaferImgParam.TimeStart;
            dtpk_timeEnd.Value = saveWaferImgParam.TimeEnd;
            cbx_useSaveNGNum.Checked = saveWaferImgParam.OnlySaveNGInTime;
            nud_imgSaveNum.Value = saveWaferImgParam.WaferSaveNum;
       
            InitDTGVCol();
        }

        /// <summary>
        /// 检测结果的数据保存路径
        /// </summary>
        public string InspectResultPath { get; set; }
        /// <summary>
        /// 检测结果的数据保存路径
        /// </summary>
        public string InspectImgPath { get; set; }
        public string ProductBasePath { get; set; }
        public int SaveImgNum { get; set; }

        BindingList<WaferStatue> list_waferStatuesFinish;
        BindingList<WaferStatue> list_waferStatuesInspect;
        /// <summary>
        /// 选中行
        /// </summary>
        DataGridViewRow dtgvr_selectRow;

        /// <summary>
        /// 保存原图设置
        /// </summary>
        SaveWaferImgParam saveWaferImgParam;

        /// <summary>
        /// 初始化窗体行列
        /// </summary>
        /// <param name="reportItem"></param>
        public void InitDTGVCol()
        {
            DataGridViewTextBoxColumn dtgv_col = new DataGridViewTextBoxColumn();
            dtgv_col.Width = 50;
            dtgv_col.Name = "_State";
            dataGridView_WaferDatas.Columns.Add(dtgv_col);

            dtgv_col = new DataGridViewTextBoxColumn();
            dtgv_col.Width = 50;
            dtgv_col.Name = "_盒号";
            dataGridView_WaferDatas.Columns.Add(dtgv_col);

            dtgv_col = new DataGridViewTextBoxColumn();
            dtgv_col.Width = 100;
            dtgv_col.Name = "_CassetID";
            dataGridView_WaferDatas.Columns.Add(dtgv_col);

            dtgv_col = new DataGridViewTextBoxColumn();
            dtgv_col.Width = 50;
            dtgv_col.Name = "_层号";
            dataGridView_WaferDatas.Columns.Add(dtgv_col);

            dtgv_col = new DataGridViewTextBoxColumn();
            dtgv_col.Width = 400;
            dtgv_col.Name = "_状态信息";
            dataGridView_WaferDatas.Columns.Add(dtgv_col);

            dtgv_col = new DataGridViewTextBoxColumn();
            dtgv_col.Width = 100;
            dtgv_col.Name = "_WaferID";
            dataGridView_WaferDatas.Columns.Add(dtgv_col);
      

            dtgv_col = new DataGridViewTextBoxColumn();
            dtgv_col.Name = "_InspectTime";
            dataGridView_WaferDatas.Columns.Add(dtgv_col);


            string resultMes;
            foreach (WaferStatue item in this.list_waferStatuesFinish)
            {
                resultMes = string.Empty;
                resultMes = item.Status + "," + item.CassertteNo + "," + item.CassetID + "," + item.LayerNo + "," + item.resultDispInfo.JudgeMes + "," + item.WaferID + "," + item.InspectTime;
                dataGridView_WaferDatas.Rows.Add(resultMes.Split(','));
            }

            for (int i = 0; i < dataGridView_WaferDatas.Rows.Count; i++)
            {
                if (dataGridView_WaferDatas.Rows[i].Cells["_State"].Value.ToString() == "OK")
                {
                    dataGridView_WaferDatas.Rows[i].DefaultCellStyle.BackColor = Color.Green;
                }
                else
                {
                    dataGridView_WaferDatas.Rows[i].DefaultCellStyle.BackColor = Color.OrangeRed;
                }
            }
        }


        /// <summary>
        /// 添加新的wafer展示项
        /// </summary>
        /// <param name="waferSummaryResult"></param>
        public void AddWafer(WaferStatue waferStatue)
        {
            this.Invoke(new Action(() =>
            {
                WaferStatue item = list_waferStatuesFinish.FirstOrDefault(s => { return s.WaferID.Equals(waferStatue.WaferID); });
                if (item != null)
                {
                    dataGridView_WaferDatas.Rows.RemoveAt(list_waferStatuesFinish.IndexOf(item));
                    list_waferStatuesFinish.Remove(item);
                }

                string resultMes = "";
                
                list_waferStatuesFinish.Add(waferStatue);

                resultMes = waferStatue.Status + "," + waferStatue.CassertteNo + "," + waferStatue.CassetID + "," + waferStatue.LayerNo + "," + waferStatue.resultDispInfo.JudgeMes + "," + waferStatue.WaferID + "," + waferStatue.InspectTime;
                dataGridView_WaferDatas.Rows.Add(resultMes.Split(','));


                int index = dataGridView_WaferDatas.Rows.GetLastRow(DataGridViewElementStates.Visible);
                Thread.Sleep(10);
                string ImagePath = "";


                if (dataGridView_WaferDatas.Rows[index].Cells["_State"].Value.ToString() == enWaferState.OK.ToString())
                {
                    dataGridView_WaferDatas.Rows[index].DefaultCellStyle.BackColor = Color.Green;
                    //根据WaferID找到保存这个片子的文件夹图片和数据
                    ImagePath = InspectResultPath + "\\" + dataGridView_WaferDatas.Rows[index].Cells["_CassetID"].Value.ToString() + "\\" + dataGridView_WaferDatas.Rows[index].Cells["_WaferID"].Value.ToString() + "\\AOIMapImg\\" + dataGridView_WaferDatas.Rows[index].Cells["_WaferID"].Value.ToString() + ".bmp";

                }
                else if (dataGridView_WaferDatas.Rows[index].Cells["_State"].Value.ToString() == enWaferState.NG.ToString())
                {
                    dataGridView_WaferDatas.Rows[index].DefaultCellStyle.BackColor = Color.Red;
                    //根据WaferID找到保存这个片子的文件夹图片和数据
                    ImagePath = InspectResultPath + "\\" + dataGridView_WaferDatas.Rows[index].Cells["_CassetID"].Value.ToString() + "\\" + dataGridView_WaferDatas.Rows[index].Cells["_WaferID"].Value.ToString() + "\\AOIMapImg\\" + dataGridView_WaferDatas.Rows[index].Cells["_WaferID"].Value.ToString() + ".bmp";

                }

                RemoveWaferWhenMax();//当检测料片数目过多时进行删除
            }));
        }
        public void UpdateWaferData(string WaferID, string result)
        {
            this.Invoke(new Action(() =>
            {
                WaferStatue waferStatue = list_waferStatuesFinish.FirstOrDefault(s => s.WaferID.Equals(WaferID));
                if (list_waferStatuesFinish != null)
                {
                    for (int i = 0; i < dataGridView_WaferDatas.Rows.Count; i++)
                    {
                        if (dataGridView_WaferDatas.Rows[i].Cells["_WaferID"].Value.ToString() == waferStatue.WaferID)
                        {
                            dataGridView_WaferDatas.Rows[i].Cells["_State"].Value = result;
                        }
                    }
                    if (result == "OK")
                    {
                        waferStatue.Status = enWaferState.OK.ToString();
                    }
                    else
                    {
                        waferStatue.Status = enWaferState.NG.ToString();
                    }
                }
            }));
        }

        /// <summary>
        /// 数目过多进行移除
        /// </summary>
        public void RemoveWaferWhenMax()
        {
            while (dataGridView_WaferDatas.Rows.Count > saveWaferImgParam.WaferSaveNum)
            {
                if (cbx_useSaveNGNum.Checked)
                {
                    if (saveWaferImgParam.JudgeInTime(DateTime.Now))
                    {
                        #region 删除NG
                        bool isFind = false;
                        int FindIndex = 0;
                        WaferStatue waferStatue = null;
                        for (int i = 0; i < dataGridView_WaferDatas.Rows.Count - 15; i++)
                        {
                            if (dataGridView_WaferDatas.Rows[i].Cells["_State"].Value.ToString() == "OK")
                            {
                                isFind = true;
                                FindIndex = i;
                                waferStatue = list_waferStatuesFinish.FirstOrDefault(s => s.WaferID == dataGridView_WaferDatas.Rows[i].Cells["_WaferID"].Value.ToString());
                                break;
                            }
                        }
                        if (waferStatue == null)
                        {
                            waferStatue = list_waferStatuesFinish.FirstOrDefault(s => s.WaferID == dataGridView_WaferDatas.Rows[0].Cells["_WaferID"].Value.ToString());
                            FindIndex = 0;
                            Log.Debug("保存NG数目已超，开始删除首片料");
                        }

                        if (waferStatue != null)
                        {
                            dataGridView_WaferDatas.Rows.RemoveAt(FindIndex);
                            RemoveFinishWaferFile(waferStatue.WaferID);
                            list_waferStatuesFinish.Remove(waferStatue);
                        }

                        #endregion
                    }
                    else
                    {
                        WaferStatue waferStatue = list_waferStatuesFinish.FirstOrDefault(s => s.WaferID == dataGridView_WaferDatas.Rows[0].Cells["_WaferID"].Value.ToString());
                        if (waferStatue != null)
                        {
                            dataGridView_WaferDatas.Rows.RemoveAt(0);
                       
                            list_waferStatuesFinish.Remove(waferStatue);
                            RemoveFinishWaferFile(waferStatue.WaferID);
                        }
                    }
                }
                else
                {
                    WaferStatue waferStatue = list_waferStatuesFinish.FirstOrDefault(s => s.WaferID == dataGridView_WaferDatas.Rows[0].Cells["_WaferID"].Value.ToString());
                    if (waferStatue != null)
                    {
                        dataGridView_WaferDatas.Rows.RemoveAt(0);
                        RemoveFinishWaferFile(waferStatue.WaferID);
                        list_waferStatuesFinish.Remove(waferStatue);
                    }
                }
            }
        }

        /// <summary>
        /// 删除保留的片号文件
        /// </summary>
        /// <param name="waferID"></param>
        /// <returns></returns>
        private  bool RemoveFinishWaferFile(string waferID)
        {
            try
            {
                string saveFile = AppDomain.CurrentDomain.BaseDirectory + "\\Param\\Wafers\\Finish\\" + waferID + ".xml";
                if (File.Exists(saveFile))
                {
                    File.Delete(saveFile);
                }
                Task.Run(new Action(() =>
                {
                    try
                    {
                        if (!Directory.Exists(InspectImgPath + "\\" + waferID))
                        {
                            return;
                        }
                        Directory.Delete(InspectImgPath + "\\" + waferID, true);
                        Log.Debug("开始删除缓存料片原图:" + InspectImgPath + "\\" + waferID);
                    }
                    catch (Exception ex)
                    {
                        Log.Error("删除缓存料片原图异常:" + InspectImgPath + "\\" + waferID);
                        Log.Exception(ex);
                    }
                }));


                return true;
            }
            catch (Exception ex)
            {
                Log.Error(waferID + "移除料片异常");
                Log.Exception(ex);
                return false;
            }
        }


        /// <summary>
        /// 删除保留的片号文件
        /// </summary>
        /// <param name="waferID"></param>
        /// <returns></returns>
        private bool ClearInspectData(WaferStatue wafer)
        {
            try
            {
                if (Directory.Exists(InspectResultPath + "\\"+wafer.CassetID+"$"+wafer.WaferStation+"\\"+wafer.WaferID+"\\Front"))
                {
                    Directory.Delete(InspectResultPath + "\\" + wafer.CassetID + "$" + wafer.WaferStation + "\\" + wafer.WaferID + "\\Front",true);
                    Log.Info(wafer.WaferID + "重检移除料片检测结果");
                    return true;
                }
                else
                {
                    return false;
                }
              
            }
            catch (Exception ex)
            {
                Log.Error(wafer.WaferID + "移除料片检测结果数据异常");
                Log.Exception(ex);
                return false;
            }
        }
        #region 控件事件


        private void button_Delete_Click(object sender, EventArgs e)
        {
            list_waferStatuesFinish.Clear();
            dataGridView_WaferDatas.Rows.Clear();
            list_waferStatuesFinish.Clear();
        }

        #endregion


        private void dataGridView_WaferDatas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int row = e.RowIndex;
            if (row == -1)
            {
                return;
            }
            dataGridView_WaferDatas.ClearSelection();
            dtgvr_selectRow = dataGridView_WaferDatas.Rows[row];
            dtgvr_selectRow.Selected = true;
         
        }

        private void dataGridView_WaferDatas_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            int row = e.RowIndex;
            if (row == -1)
            {
                return;
            }
            dtgvr_selectRow = dataGridView_WaferDatas.Rows[row];

            string text = dtgvr_selectRow.Cells["_WaferID"].Value.ToString();  //实际获取的名称根据实际情况确定。要跟ListViewItem.Text保持一致，因为就是靠Text在listview中寻找相应图片的。
            if (text != null)
            {
                FormWaferDetailInfo2 form = new FormWaferDetailInfo2(InspectResultPath, ProductBasePath);
                form.ShowDialog();

            }
        }

        private void Nud_imgSaveNum_ValueChanged(object sender, EventArgs e)
        {
            saveWaferImgParam.WaferSaveNum = Convert.ToInt32(nud_imgSaveNum.Value);
        }

        private void Dtpk_timeEnd_ValueChanged(object sender, EventArgs e)
        {
            saveWaferImgParam.TimeEnd = dtpk_timeEnd.Value;
        }

        private void Dtpk_timeStart_ValueChanged(object sender, EventArgs e)
        {
            saveWaferImgParam.TimeStart = dtpk_timeStart.Value;
        }

        private void Label2_Click(object sender, EventArgs e)
        {

        }

        private void Cbx_useSaveNGNum_CheckedChanged(object sender, EventArgs e)
        {
            saveWaferImgParam.OnlySaveNGInTime = cbx_useSaveNGNum.Checked;
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            RemoveWaferWhenMax();
        }

        private void 重新检测ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dtgvr_selectRow != null)
            {
                int index = dtgvr_selectRow.Index;
                WaferStatue waferStatue = list_waferStatuesFinish[index];
                if (waferStatue != null && waferStatue.HaveSendingImg)
                {
                    string imagePath = InspectImgPath + "\\" + waferStatue.WaferID + "\\Front\\";
                    DirectoryInfo directoryInfo = new DirectoryInfo(imagePath);
                    if (directoryInfo.Exists)
                    {

                        FileInfo[] imgs = directoryInfo.GetFiles();
                        if (waferStatue.SnapPosNum != waferStatue.SnapPosAll)
                        {
                            MessageBox.Show("实际拍照数:" + waferStatue.SnapPosNum + "_与理论拍照数:" + waferStatue.SnapPosAll + "不对等,丢帧,无法重新检测");
                            return;
                        }
                        if (imgs.Count() != (waferStatue.LightCount * waferStatue.SnapPosNum))
                        {
                            MessageBox.Show("文件夹图像数目:" + imgs.Count() + "_与拍照数:" + waferStatue.LightCount * waferStatue.SnapPosAll + "不对等,图像丢失,无法重新检测");
                            return;
                        }
                        if (DialogResult.Yes == MessageBox.Show("是否重新检测:" + dtgvr_selectRow.Cells["_WaferID"].Value.ToString(), "tips", MessageBoxButtons.YesNo))
                        {
                            if (waferStatue.WaferID == dtgvr_selectRow.Cells["_WaferID"].Value.ToString())
                            {
                                waferStatue.ResetSend();
                                ClearInspectData(waferStatue);
                                list_waferStatuesFinish.Remove(waferStatue);
                                list_waferStatuesInspect.Add(waferStatue);
                                dataGridView_WaferDatas.Rows.RemoveAt(index);
                            }
                            else
                            {
                                MessageBox.Show("ID未对应无法重新检测:" + waferStatue.WaferID);
                            }

                        }
                    }
                    else
                    {
                        MessageBox.Show("图像文件夹不存在，无法重新检测:" + imagePath);
                    }
                }
                else
                {

                }
            }
            else
            {
                MessageBox.Show("未选择料片");
            }
        }

        private void 获取详细ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dtgvr_selectRow != null)
            {
                int index = dtgvr_selectRow.Index;
                if (list_waferStatuesFinish.Count >= index && list_waferStatuesFinish[index] != null)
                {
                    FormWaferDetailInfo2 formWaferDetailInfo = new FormWaferDetailInfo2(list_waferStatuesFinish[index], InspectResultPath, ProductBasePath);
                    formWaferDetailInfo.Show();
                    formWaferDetailInfo.UpdateData(list_waferStatuesFinish[index]);
                }
            }
        }

        private void 删除ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dtgvr_selectRow != null && dtgvr_selectRow.Index != -1)
            {
                if (DialogResult.Yes == MessageBox.Show("是否删除料号:" + dtgvr_selectRow.Cells["_WaferID"].Value.ToString(), "tips", MessageBoxButtons.YesNo))
                {
                    this.Invoke(new Action(() =>
                    {
                        int index = dtgvr_selectRow.Index;
                        dataGridView_WaferDatas.Rows.RemoveAt(index);
                    
                        RemoveFinishWaferFile(list_waferStatuesFinish[index].WaferID);
                        list_waferStatuesFinish.RemoveAt(index);
                    }));
                }
            }
            else
            {
                MessageBox.Show("未选择删除片号");
            }
        }

        private void 建立差异模板ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dtgvr_selectRow != null)
            {
                List<DataStructure.ChipInfo> chips = new List<DataStructure.ChipInfo>();
                PublicFuctionMeth.PublicFuctionMeths.ReadChipInfoList(InspectResultPath + "\\" + list_waferStatuesFinish[dtgvr_selectRow.Index].CassetID + "$" + list_waferStatuesFinish[dtgvr_selectRow.Index].WaferStation + "\\" + list_waferStatuesFinish[dtgvr_selectRow.Index].WaferID + "\\AOIFontChipInfo.csv", out chips);

                InspectionSystem.VisionInspectPlat inspectPlat = new InspectionSystem.VisionInspectPlat(ProductBasePath, list_waferStatuesFinish[dtgvr_selectRow.Index].RecipeName, InspectionSystem.InspectPlatType.正检);
                string mes;
                if (!inspectPlat.IsInitFinish(out mes))
                {
                    MessageBox.Show("初始化失败:" + mes.ToString());
                }
                InspectionSystem.FormGoldenDie form = new InspectionSystem.FormGoldenDie(inspectPlat, chips);
                form.Show();
            }
        }
    }
}
