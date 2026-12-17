using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SecsEquip;

namespace EquipSecsNet
{
    public partial class AlarmView : Form
    {
        public AlarmView()
        {
            InitializeComponent();
            
            listViewData.Columns.Add("ID", 100);
            listViewData.Columns.Add("Name", 600);
            listViewData.Columns.Add("is alarm", 100, HorizontalAlignment.Center);
            listViewData.Columns.Add("is enable", 100, HorizontalAlignment.Center);

            listViewHistory.Columns.Add("Time", 220);
            listViewHistory.Columns.Add("ID", 150);
            listViewHistory.Columns.Add("Name", 600);
            listViewHistory.Columns.Add("alarm state", 100);

            InitData();
        }

        // 初始化数据
        void InitData()
        {
            List<AlarmInfo> listInfo = new List<AlarmInfo>();
            JngSecs.m_pSecs.AlarmGetList(ref listInfo);
            for (int i = 0; i < listInfo.Count; i++)
            {
                AddOneData(listInfo[i]);
            }
        }


        // 添加1个变量
        void AddOneData(AlarmInfo pData)
        {
            ListViewItem lvi = new ListViewItem();

            lvi.Text = pData.ALID;
            lvi.SubItems.Add(pData.ALTX);
            lvi.SubItems.Add(pData.bSet ? "yes" : "");
            lvi.SubItems.Add(pData.bEnable ? "yes" : "");

            listViewData.BeginUpdate();
            listViewData.Items.Add(lvi);
            listViewData.EndUpdate();
        }


        // 记录操作
        void WriteLog(int nID, string pName, bool bSet)
        {
            string pID = (nID).ToString();

            ListViewItem lvi = new ListViewItem();
            lvi.Text = DateTime.Now.ToString();

            lvi.SubItems.Add(pID);
            lvi.SubItems.Add(pName);
            lvi.SubItems.Add(bSet ? "yes" : "");

            listViewHistory.BeginUpdate();
            if (listViewHistory.Items.Count > 5)
            {
                listViewHistory.Items.RemoveAt(0);
            }
            listViewHistory.Items.Add(lvi);
            listViewHistory.EndUpdate();
        }

        // 发生故障
        private void buttonSet_Click(object sender, EventArgs e)
        {
            int nAlarmID = StringToNum.atoi(textBoxSelID.Text);
            string pName = textBoxName.Text;

            JngSecs.m_pSecs.AlarmSet(nAlarmID, true);
            WriteLog(nAlarmID, pName, true);

            // 更新列表
            if (listViewData.SelectedItems.Count == 1)
            {
                listViewData.SelectedItems[0].SubItems[2].Text = "yes";
            }
        }

        // 清除故障
        private void buttonClear_Click(object sender, EventArgs e)
        {
            int nAlarmID = StringToNum.atoi(textBoxSelID.Text);
            string pName = textBoxName.Text;

            JngSecs.m_pSecs.AlarmSet(nAlarmID, false);
            WriteLog(nAlarmID, pName, false);

            // 更新列表
            if (listViewData.SelectedItems.Count == 1)
            {
                listViewData.SelectedItems[0].SubItems[2].Text = "";
            }
        }

        // 选择某列      
        private void listViewData_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 选中一列
            if (listViewData.SelectedItems.Count == 1)
            {
                textBoxSelID.Text = listViewData.SelectedItems[0].SubItems[0].Text;
                textBoxName.Text = listViewData.SelectedItems[0].SubItems[1].Text;
            }
        }

        // 启用警报
        private void buttonEnable_Click(object sender, EventArgs e)
        {
            int nAlarmID = StringToNum.atoi(textBoxSelID.Text);
            JngSecs.m_pSecs.AlarmEnable(nAlarmID, true);

            // 更新列表
            if (listViewData.SelectedItems.Count == 1)
            {
                listViewData.SelectedItems[0].SubItems[3].Text = "yes";
            }           
        }

        // 禁用警报
        private void buttonDisnable_Click(object sender, EventArgs e)
        {
            int nAlarmID = StringToNum.atoi(textBoxSelID.Text);
            JngSecs.m_pSecs.AlarmEnable(nAlarmID, false);
            
            // 更新列表
            if (listViewData.SelectedItems.Count == 1)
            {
                listViewData.SelectedItems[0].SubItems[3].Text = "";
            }
        }

    }
}
