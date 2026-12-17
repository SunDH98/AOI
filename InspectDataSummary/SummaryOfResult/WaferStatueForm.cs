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

namespace D_COW.SummaryOfResult
{
    public partial class WaferStatueForm : UserControl
    {
        public BindingList<WaferStatue> waferList1 = new BindingList<WaferStatue>();
       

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

        //private void btn_loadFile_Click(object sender, EventArgs e)
        //{
        //    if (txt_waferID.Text == String.Empty)
        //    {
        //        MessageBox.Show("输入要查找的WaferID");
        //        return;
        //    }
        //    if (!File.Exists(HW.Instance.TcpServer.itcpServer.ResultPath + "\\" + txt_waferID.Text + "\\WaferData.xml"))
        //    {
        //        if (DialogResult.OK == MessageBox.Show("未找到料片:" + txt_waferID.Text + "的相关文件,是否主动寻找文件？","tips",MessageBoxButtons.OKCancel))
        //        {
        //            OpenFileDialog openFileDialog = new OpenFileDialog();
        //            openFileDialog.Multiselect = false;
        //            if (openFileDialog.ShowDialog() == DialogResult.OK)
        //            {
        //                FormWaferDetailInfo formWaferDetailInfo = new FormWaferDetailInfo(openFileDialog.FileName);
        //                formWaferDetailInfo.Show();

        //            }
        //        }
        //    }
        //    else
        //    {
        //        FormWaferDetailInfo formWaferDetailInfo = new FormWaferDetailInfo(HW.Instance.TcpServer.itcpServer.ResultPath + "\\" + txt_waferID.Text + "\\WaferData.xml");
        //        formWaferDetailInfo.Show();
        //    }
        //}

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
                waferList1.Clear();
            }
        }

        private void btn_clearFinish_Click(object sender, EventArgs e)
        {
        FinishDel:
            foreach (WaferStatue item in waferList1)
            {
                if (item.IsFinishAll && item.IsDealFinish)
                {
                    waferList1.Remove(item);

                    goto FinishDel;
                }
            }
        }

        //private void btn_stopSend_Click(object sender, EventArgs e)
        //{
        //    if (dtgvr_selectRow != null)
        //    {
        //        if (DialogResult.Yes == MessageBox.Show("是否停止发送片号:" + dtgvr_selectRow.Cells["waferID"].Value.ToString(), "tips", MessageBoxButtons.YesNo))
        //        {
        //            waferList1[dtgvr_selectRow.Index].IsAllowSendImg = false;
        //        }
        //    }
        //    else
        //    {
        //        MessageBox.Show("未选中需停止片号");
        //    }
        //}

        //private void btn_startSend_Click(object sender, EventArgs e)
        //{
        //    if (dtgvr_selectRow != null && dtgvr_selectRow.Index != -1)
        //    {
        //        foreach (var item in waferList1)
        //        {
        //            if (item.SendingWafer)
        //            {
        //                MessageBox.Show("片号:" + item.WaferID + "正在发送中，请停止");
        //                return;
        //            }
        //        }

        //        if (DialogResult.Yes == MessageBox.Show("是否开始发送片号:" + dtgvr_selectRow.Cells["waferID"].Value.ToString(), "tips", MessageBoxButtons.YesNo))
        //        {
        //            waferList1[dtgvr_selectRow.Index].SendingWafer = true;
        //        }
        //    }
        //    else
        //    {
        //        MessageBox.Show("未选中需发送片号");
        //    }
        //}

        private void 删除ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dtgvr_selectRow!=null)
            {
                if (DialogResult.Yes == MessageBox.Show("是否删除料号:"+dtgvr_selectRow.Cells["waferID"].Value.ToString(),"tips",MessageBoxButtons.YesNo))
                {
                    waferList1[dtgvr_selectRow.Index].IsFinishAll = true;
                    waferList1.RemoveAt(dtgvr_selectRow.Index);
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
                if (!waferList1[index].IsSendingImg)
                {
                    if (Directory.Exists(HW.Instance.TcpServer.itcpServer.ImageSavePath+"\\"+waferList1[index].WaferID))
                    {
                        if (DialogResult.Yes == MessageBox.Show("是否重新检测:" + dtgvr_selectRow.Cells["waferID"].Value.ToString(), "tips", MessageBoxButtons.YesNo))
                        {
                            WaferStatue waferStatue = waferList1[index];
                            waferList1.RemoveAt(index);
                            waferList1.Add(waferStatue);
                        }
                    }
                    else
                    {
                        MessageBox.Show("文件夹不存在，无法重新检测" + HW.Instance.TcpServer.itcpServer.ImageSavePath + "\\" + waferList1[index].WaferID);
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
    }
}
