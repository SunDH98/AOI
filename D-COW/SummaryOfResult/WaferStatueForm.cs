using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using System.IO;
using InspectDataSummary;

namespace D_AOISystem.SummaryOfResult
{
    public partial class WaferStatueForm : UserControl
    {
        public BindingList<WaferStatue> waferList1 = new BindingList<WaferStatue>();


        Task task_InspectProcess;
        Task task_RunProcess;

        CancellationTokenSource cs_inspect = new CancellationTokenSource();
        CancellationTokenSource cs_run = new CancellationTokenSource();

        public WaferStatueForm()
        {
            InitializeComponent();
        }

        private void WaferStatueForm_Load(object sender, EventArgs e)
        {
            dataGridView_WaferDatas.AutoGenerateColumns = false;

            dataGridView_WaferDatas.DataSource = waferList1;

            WaferStatue.UpdateStatusAction += UpdateUI;
            WaferManage.A_UpdateInspectWafer += UpdateInspectWafer;
            WaferManage.A_RegisterWaferBar += RegisterWaferBar;
            //this.DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint, true); //禁止擦除背景
            SetStyle(ControlStyles.DoubleBuffer, true);         //双缓冲
        }

        public void LastRowLook()
        {
            this.dataGridView_WaferDatas.FirstDisplayedScrollingRowIndex = this.dataGridView_WaferDatas.Rows.Count - 1;
        }


        public void InitForm()
        {
            foreach (var item in waferList1)
            {
                string waferid = item.WaferID;
                bool isOk = item.isOk;
                UpdateUI(waferid, isOk);
            }
        }

        /// <summary>
        /// 开始启动离线发图
        /// </summary>
        /// <param name="isStart"></param>
        public void TrigStart(bool isStart)
        {
            this.BeginInvoke(new Action(() =>
            {
                if (isStart)
                {
                    if (btn_start.Text != "停止")
                    {
                        button5_Click(null, null);
                    }
                }
            }));
        }


        public void UpdateUI(string waferid, bool isOK)
        {
            DataGridViewRow row = dataGridView_WaferDatas.Rows.Cast<DataGridViewRow>().First(s => s.Cells[0].Value == (object)waferid);
            if (row!=null)
            {
                if (isOK)
                {
                    row.DefaultCellStyle = new DataGridViewCellStyle() { BackColor = Color.Green };

                }
                else
                {
                    row.DefaultCellStyle = new DataGridViewCellStyle() { BackColor = Color.Red };
                }
            }
        }

        public void UpdateInspectWafer(string waferid)
        {
            this.BeginInvoke(new Action(() =>
            {
                lbl_curInspectWafer.Text = waferid;
            }));
        }
        public void RegisterWaferBar(WaferStatue wafer,bool isRun)
        {
            if (HW.Instance.basicParam.ProcessBarTips)
            {
                this.Invoke(new Action(() =>
                {
                    if (isRun)
                    {
                        pbar_run.Minimum = 0;
                        pbar_run.Maximum = wafer.SnapPosAll;
                        lbl_workWafer.Text = wafer.WaferID;
                        pbar_run.Value = 0;
                    }
                    else
                    {
                        pbar_inspect.Minimum = 0;
                        pbar_inspect.Maximum = wafer.SnapPosAll;
                        lbl_inspectWafer.Text = wafer.WaferID;
                        pbar_inspect.Value = 0;
                    }
                }));

                if (isRun)
                {
                    if (task_RunProcess != null)
                    {
                        if (!task_RunProcess.IsCompleted)
                        {
                            cs_run.Cancel();
                        }
                        do
                        {
                            Thread.Sleep(1000);
                        } while (!task_RunProcess.IsCompleted);
                        task_RunProcess.Dispose();
                    }
                    if (cs_run != null)
                    {
                        cs_run.Dispose();
                    }
                    cs_run = new CancellationTokenSource();
                    task_RunProcess = new Task(new Action(() => RunProcess(cs_run.Token)), cs_run.Token);
                    task_RunProcess.Start();

                }
                else
                {
                    if (task_InspectProcess != null)
                    {
                        if (!task_InspectProcess.IsCompleted)
                        {
                            cs_inspect.Cancel();
                        }
                        do
                        {
                            Thread.Sleep(1000);
                        } while (!task_InspectProcess.IsCompleted);
                        task_InspectProcess.Dispose();
                    }
                    if (cs_inspect != null)
                    {
                        cs_inspect.Dispose();
                    }
                    cs_inspect = new CancellationTokenSource();
                    task_InspectProcess = new Task(new Action(() => InspectProcess(cs_inspect.Token)), cs_inspect.Token);
                    task_InspectProcess.Start();
                }
            }
            
        }
        public void InspectProcess(CancellationToken ct)
        {
            try
            {
                while (WaferManage.Instance.wafer_Inspecting != null)
                {
                    //Task.Delay(1000);
                    Thread.Sleep(500);
                    if (ct.IsCancellationRequested)
                    {
                        Log.Error("上一片检测进度强制退出");
                        return;
                    }
                    if (pbar_inspect.InvokeRequired)
                    {
                        pbar_inspect.Invoke(new Action(() => { pbar_inspect.Value = WaferManage.Instance.wafer_Inspecting.FinishNum; }));
                    }
                    else
                    {
                        pbar_inspect.Value = WaferManage.Instance.wafer_Inspecting.FinishNum;
                    }
                    if (pbar_inspect.Maximum == WaferManage.Instance.wafer_Inspecting.FinishNum)
                    {
                        break;

                    }
                }
                Log.Info("检测进度完成:" + WaferManage.Instance.wafer_Inspecting.WaferID);
            }
            catch (Exception ex)
            {
                Log.Info("检测进度异常:" + WaferManage.Instance.wafer_Inspecting.WaferID);
                Log.Exception(ex);
            }
        
        }
        public void RunProcess(CancellationToken ct)
        {
            try
            {
                while (WaferManage.Instance.wafer_shoting != null )
                {
                    //Task.Delay(1000);
                    Thread.Sleep(500);
                    if (ct.IsCancellationRequested)
                    {
                        Log.Error("上一片扫描进度强制退出");
                        return;
                    }
                
                    if (pbar_run.InvokeRequired)
                    {
                        pbar_run.Invoke(new Action(() => { pbar_run.Value = WaferManage.Instance.wafer_shoting.SnapPosNum; }));
                    }
                    else
                    {
                        pbar_run.Value = WaferManage.Instance.wafer_shoting.SnapPosNum;
                    }

                    if (pbar_run.Maximum == WaferManage.Instance.wafer_shoting.SnapPosNum)
                    {
                        break;
                    }
                }
                Log.Info("扫描进度完成:" + WaferManage.Instance.wafer_shoting.WaferID);
            }
            catch (Exception ex)
            {
                Log.Info("扫描进度异常:" + WaferManage.Instance.wafer_shoting.WaferID);
                Log.Exception(ex);
            }
            
        }
        /// <summary>
        /// 选中行
        /// </summary>
        DataGridViewRow dtgvr_selectRow;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int row = e.RowIndex;
            if (row == -1)
            {
                return;
            }

            for (int i = 0; i < dataGridView_WaferDatas.Rows.Count; i++)
            {
                if (i == row)
                {
                    dtgvr_selectRow = dataGridView_WaferDatas.Rows[i];
                    dtgvr_selectRow.Selected = true;
                }
                else
                {
                    dataGridView_WaferDatas.Rows[i].Selected = false;
                }
            }
            string text = dtgvr_selectRow.Cells["waferid"].Value.ToString();

        }


        private void button5_Click(object sender, EventArgs e)
        {
            //WaferManage.Instance.StartProcess();
            if (btn_start.Text=="启动")
            {
                WaferManage.Instance.IsStart = true;
                btn_start.Text = "停止";
                btn_start.BackColor = Color.Green;
            }
            else if (btn_start.Text=="停止")
            {
                WaferManage.Instance.IsStart = false;
                btn_start.Text = "启动";
                btn_start.BackColor = Color.Red;
                WaferManage.Instance.StopSendWafer();
                //foreach (WaferStatue item in waferList1)
                //{
                //    item.SendingWafer = false;
                //}
            }
        }

        private void dataGridView_WaferDatas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int row = e.RowIndex;
            if (row == -1)
            {
                return;
            }
       
            for (int i = 0; i < dataGridView_WaferDatas.Rows.Count; i++)
            {
                if (i==row)
                {
                    dtgvr_selectRow = dataGridView_WaferDatas.Rows[i];
                    dtgvr_selectRow.Selected = true;
                }
                else
                {
                    dataGridView_WaferDatas.Rows[i].Selected = false;
                }
            }
            string text = dtgvr_selectRow.Cells["waferid"].Value.ToString();  //实际获取的名称根据实际情况确定。要跟ListViewItem.Text保持一致，因为就是靠Text在listview中寻找相应图片的。

            //if (text != null)
            //{
            //    FormWaferDetailInfo form = new FormWaferDetailInfo(waferList1[row]);
            //    form.ShowDialog();

            //}
        }


        private void dataGridView_WaferDatas_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Rectangle rectangle = new Rectangle(e.RowBounds.Location.X,
              e.RowBounds.Location.Y,
              dataGridView_WaferDatas.RowHeadersWidth - 4,
              e.RowBounds.Height);

            TextRenderer.DrawText(e.Graphics, (e.RowIndex + 1).ToString(),
                dataGridView_WaferDatas.RowHeadersDefaultCellStyle.Font,
                rectangle,
                dataGridView_WaferDatas.RowHeadersDefaultCellStyle.ForeColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Right);
        }

        private void btn_delSelect_Click(object sender, EventArgs e)
        {
         
            if (DialogResult.Yes == MessageBox.Show("是否删除所有片号" , "tips", MessageBoxButtons.YesNo))
            {
                foreach (WaferStatue item in waferList1)
                {
                    item.IsFinishAll = true;
                }
                Task.Run(new Action(() =>
                {
                    foreach (var item in waferList1)
                    {
                        if (Directory.Exists(HW.Instance.systemParam.ImageSavePath + "\\" + item.WaferID))
                        {
                            try
                            {
                                Directory.Delete(HW.Instance.systemParam.ImageSavePath + "\\" + item.WaferID, true);
                                Log.Info("开始删除缓存料片原图:" + HW.Instance.systemParam.ImageSavePath + "\\" + item.WaferID);
                            }
                            catch (Exception ex)
                            {
                                Log.Error("删除缓存料片原图异常:" + HW.Instance.systemParam.ImageSavePath + "\\" + item.WaferID);
                                Log.Exception(ex);
                            }
                        }
                    }

                    dataGridView_WaferDatas.BeginInvoke(new Action(() => { waferList1.Clear(); }));
                 
                }));

            }
        }
      

        private void 删除ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dtgvr_selectRow!=null)
            {
                if (DialogResult.Yes == MessageBox.Show("是否删除料号:"+dtgvr_selectRow.Cells["waferID"].Value.ToString(),"tips",MessageBoxButtons.YesNo))
                {
                    Task.Run(new Action(() =>
                    {
                        try
                        {
                            if (!Directory.Exists(HW.Instance.systemParam.ImageSavePath+"\\" + waferList1[dtgvr_selectRow.Index].WaferID))
                            {
                                return;
                            }
                            Directory.Delete(HW.Instance.systemParam.ImageSavePath + "\\" + waferList1[dtgvr_selectRow.Index].WaferID, true);
                            Log.Info("开始删除所有缓存料片原图:" + HW.Instance.systemParam.ImageSavePath + "\\" + waferList1[dtgvr_selectRow.Index].WaferID);
                        }
                        catch (Exception ex)
                        {
                            Log.Error("删除所有缓存料片原图异常:" + HW.Instance.systemParam.ImageSavePath + "\\" + waferList1[dtgvr_selectRow.Index].WaferID);
                            Log.Exception(ex);
                        }

                        waferList1[dtgvr_selectRow.Index].IsFinishAll = true;
                        dataGridView_WaferDatas.BeginInvoke(new Action(() => { waferList1.RemoveAt(dtgvr_selectRow.Index); }));
                      
                    }));
                }
            }
            else
            {
                MessageBox.Show("未选择删除片号");
            }
        }

        private void 上移ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dtgvr_selectRow != null)
            {
                if (DialogResult.Yes == MessageBox.Show("是否上移料号:" + dtgvr_selectRow.Cells["waferID"].Value.ToString(), "tips", MessageBoxButtons.YesNo))
                {
                    int index = dtgvr_selectRow.Index;
                    WaferStatue waferStatue = waferList1[index];
                    waferList1.RemoveAt(index);
                    waferList1.Insert(index - 1, waferStatue);
                }
            }
            else
            {
                MessageBox.Show("未选择需上移片号");
            }
        }

        private void 下移ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dtgvr_selectRow != null)
            {
                if (DialogResult.Yes == MessageBox.Show("是否下移料号:" + dtgvr_selectRow.Cells["waferID"].Value.ToString(), "tips", MessageBoxButtons.YesNo))
                {
                    int index = dtgvr_selectRow.Index;
                    WaferStatue waferStatue = waferList1[index];
                    waferList1.RemoveAt(index);
                    waferList1.Insert(index + 1, waferStatue);
                }
            }
            else
            {
                MessageBox.Show("未选择需下移片号");
            }
        }

        private void 重新检测ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dtgvr_selectRow != null)
            {
                int index = dtgvr_selectRow.Index;
                if (waferList1[index].HaveSendingImg)
                {
                    if (Directory.Exists(HW.Instance.systemParam.ImageSavePath + "\\" + waferList1[index].WaferID + "\\Front\\"))
                    {
                        DirectoryInfo directoryInfo = new DirectoryInfo(HW.Instance.systemParam.ImageSavePath + "\\" + waferList1[index].WaferID + "\\Front\\");
                        FileInfo[] imgs = directoryInfo.GetFiles();
                        if (waferList1[index].SnapPosNum != waferList1[index].SnapPosAll)
                        {
                            MessageBox.Show("实际拍照数:" + waferList1[index].SnapPosNum + "_与理论拍照数:" + waferList1[index].SnapPosAll + "不对等,丢帧,无法重新检测");
                            return;
                        }
                        if (imgs.Count() != (waferList1[index].LightCount * waferList1[index].SnapPosNum))
                        {
                            MessageBox.Show("文件夹图像数目:" + imgs.Count() + "_与拍照数:" + waferList1[index].LightCount * waferList1[index].SnapPosAll + "不对等,图像丢失,无法重新检测");
                            return;
                        }
                        if (DialogResult.Yes == MessageBox.Show("是否重新检测:" + dtgvr_selectRow.Cells["waferID"].Value.ToString(), "tips", MessageBoxButtons.YesNo))
                        {
                            WaferStatue waferStatue = waferList1[index];
                            if (waferStatue.ResetSend())
                            {
                                waferList1.RemoveAt(index);
                                waferList1.Add(waferStatue);
                            }
                         
                        
                        }
                    }
                    else
                    {
                        MessageBox.Show("文件夹不存在，无法重新检测" + HW.Instance.systemParam.ImageSavePath + "\\" + waferList1[index].WaferID);
                    }
                    
                }
            
            }
            else
            {
                MessageBox.Show("未选择需下移片号");
            }
        }

        private void btn_exitCurSendWafer_Click(object sender, EventArgs e)
        {
            WaferManage.Instance.StopSendWafer();
        }

        private void 获取详细ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dtgvr_selectRow != null)
            {
                int index = dtgvr_selectRow.Index;
                if (waferList1.Count >= index && waferList1[index] != null)
                {
                    FormWaferDetailInfo2 formWaferDetailInfo = new FormWaferDetailInfo2(HW.Instance.systemParam.ResultPath, HW.Instance.RecipeParam.RecipeParamPath);
                    formWaferDetailInfo.UpdateData(waferList1[index]);
                    formWaferDetailInfo.Show();
                }
            }
        }
    }
}
