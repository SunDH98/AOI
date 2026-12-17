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
    public partial class EventView : Form
    {
        public EventView()
        {
            InitializeComponent();

            listViewData.Columns.Add("ID", 100);
            listViewData.Columns.Add("Name", 300);
            listViewData.Columns.Add("最新发送时间", 200, HorizontalAlignment.Center);

            listViewHistory.Columns.Add("Time", 220);
            listViewHistory.Columns.Add("ID", 150);
            listViewHistory.Columns.Add("Name", 300);

            InitData();
        }

        // 初始化数据
        void InitData()
        {
            List<EventInfo> info = new List<EventInfo>();
            JngSecs.m_pSecs.EventGetList(ref info);
            for (int i = 0; i < info.Count; i++)
            {
                AddOneData(info[i]);
            }
        }


        // 添加1个变量
        void AddOneData(EventInfo pData)
        {
            ListViewItem lvi = new ListViewItem();

            lvi.Text = pData.CEID;
            lvi.SubItems.Add(pData.Name);
            lvi.SubItems.Add("");

            listViewData.BeginUpdate();
            listViewData.Items.Add(lvi);
            listViewData.EndUpdate();
        }



        // 记录操作
        void WriteLog(int nID)
        {
            string pID = ((int)nID).ToString();

            ListViewItem lvi = new ListViewItem();
            lvi.Text = DateTime.Now.ToString();

            lvi.SubItems.Add(pID);
            lvi.SubItems.Add(nID.ToString());

            listViewHistory.BeginUpdate();
            if (listViewHistory.Items.Count > 5)
            {
                listViewHistory.Items.RemoveAt(0);
            }
            listViewHistory.Items.Add(lvi);
            listViewHistory.EndUpdate();
        }

        // 选择
        private void listViewData_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 选中一列
            if (listViewData.SelectedItems.Count == 1)
            {
                textBoxSelID.Text = listViewData.SelectedItems[0].SubItems[0].Text;
                textBoxName.Text = listViewData.SelectedItems[0].SubItems[1].Text;
            }
        }

        // 发送事件
        private void buttonSend_Click(object sender, EventArgs e)
        {
            int nID = StringToNum.atoi(textBoxSelID.Text);
            JngSecs.m_pSecs.EventPos(nID);
            WriteLog(nID);

            // 更新列表
            if (listViewData.SelectedItems.Count == 1)
            {
                listViewData.SelectedItems[0].SubItems[2].Text = DateTime.Now.ToString();
            }
        }
    }
}
