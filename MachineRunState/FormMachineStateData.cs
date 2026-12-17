using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MachineRunState
{
    public partial class FormMachineStateData : Form
    {
        public FormMachineStateData()
        {
            InitializeComponent();
        }
        public FormMachineStateData(MachineStateHelper machineStateHelper)
        {
            InitializeComponent();
            this.machineStateHelper = machineStateHelper;
            Init();
        }
        MachineStateHelper machineStateHelper;
        void Init()
        {
            propertyGrid1.SelectedObject = machineStateHelper.GetMachineStateParam();
            UpdateData();
        }
        void UpdateData()
        {
            machineStateHelper.ChangeRunStatus(machineStateHelper.GetEquipmentStatus(),null,"");
            machineStateHelper.ProcessWorkStatus(machineStateHelper.GetProcessStatus());

            EquipmentData obj = machineStateHelper.GetEquipmentData();
            lbl_AOING.Text = "AOING数:" + obj.AOIRateNGNum;
            lbl_AOIOK.Text = "AOIOK数:" + obj.AOIRateOKNum;
            lbl_AOITotal.Text = "AOI总数:" + obj.AOITotalNum;
            lbl_mapNGNum.Text = "AOIMapNG数:" + obj.AOIMappingNG;
            lbl_warnNum.Text = "报警次数:" + obj.RobotAlert;

            lbl_autoRunTime.Text = "自动运行时间:" + obj.AutoRunTime.ToString("hh':'mm':'ss");
            lbl_manaulTime.Text = "手动运行时间:" + obj.SetupTime.ToString("hh':'mm':'ss");
            lbl_stopTime.Text = "停止时间:" + obj.IdelTime.ToString("hh':'mm':'ss");
            lbl_waitTime.Text = "等待时间:" + obj.WaitTime.ToString("hh':'mm':'ss");
            lbl_warnTime.Text = "报警时间:" + obj.WarnTime.ToString("hh':'mm':'ss");
            lbl_dowmTime.Text = "宕机时间:" + obj.DownTime.ToString("hh':'mm':'ss");
            lbl_ProOpenTime.Text = "程序开启时间:" + obj.AllProOpenTime.ToString("hh':'mm':'ss");

            lbl_equipStatus.Text = "机台状态:" + obj.CurrentStatus.ToString();
            lbl_ProStatus.Text = "软件状态:" + obj.CurrentProStatus.ToString();
            lbl_equipStatusChangeTime.Text = "机台状态切换时间:" + obj.DateTime_StausChange.ToString();
            dtgv_peocessData.Rows.Clear();
            foreach (EquipmentData.ProcessData item in obj.processDatas)
            {
                dtgv_peocessData.Rows.Add(new object[] { item.Index, item.Statue, item.ErrorMes, item.ProcessStart, item.ProcessEnd, item.WaferID });
            }

            dtgv_waferRecord.DataSource = obj.WaferRecords;
        }
        private void btn_recount_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("是否重新计时？", "提示", MessageBoxButtons.YesNo))
            {
                machineStateHelper.ResetTime();
            }
        }

   

        private void btn_resetCount_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("是否重新计数？", "提示", MessageBoxButtons.YesNo))
            {
                machineStateHelper.ResetCount();
            }
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            try
            {
                UpdateData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("更新错误" + ex.ToString());
            }
        }

        private void FormMachineStateData_FormClosing(object sender, FormClosingEventArgs e)
        {
            dtgv_waferRecord.DataSource = null;
        }
    }
}
