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
    public partial class VariableView : Form
    {
        public VariableView()
        {
            InitializeComponent();

            listViewData.Columns.Add("ID", 100);
            listViewData.Columns.Add("Name", 250);
            listViewData.Columns.Add("Value", 400);
            listViewData.Columns.Add("Type", 100, HorizontalAlignment.Center);

            listViewHistory.Columns.Add("Time", 220);
            listViewHistory.Columns.Add("ID", 150);
            listViewHistory.Columns.Add("Name", 300);
            listViewHistory.Columns.Add("Value", 300);

            // 注册远程命令响应
            JngSecs.m_pSecs.m_pVarValueCallback += OnVariableValue;

            InitData();
        }

        // 初始化数据
        void InitData()
        {
            List<VariableInfo> info = new List<VariableInfo>();
            JngSecs.m_pSecs.VariableGetList(ref info);
            for (int i = 0; i < info.Count; i++ )
            {                
                AddOneVariale(info[i]);
            }
        }


        // 添加1个变量
        void AddOneVariale(VariableInfo pVar)
        {
            ListViewItem lvi = new ListViewItem();

            lvi.Text = pVar.VID;
            lvi.SubItems.Add(pVar.Name);
            lvi.SubItems.Add(pVar.Value);
            lvi.SubItems.Add(pVar.Type);

            listViewData.BeginUpdate();
            listViewData.Items.Add(lvi);
            listViewData.EndUpdate();
        }

        // 记录操作
        void WriteLog(string pID, string pName, string pValue)
        {         
            ListViewItem lvi = new ListViewItem();
            lvi.Text = DateTime.Now.ToString();

            lvi.SubItems.Add(pID);
            lvi.SubItems.Add(pName);
            lvi.SubItems.Add(pValue);

            listViewHistory.BeginUpdate();
            if (listViewHistory.Items.Count > 5)
            {
                listViewHistory.Items.RemoveAt(0);
            }
            listViewHistory.Items.Add(lvi);
            listViewHistory.EndUpdate();
        }

        // 响应获取变量获取
        public string OnVariableValue(object sender, VariableValueEventArgs e)
        {
            // 从表拿值
            for (int i = 0; i < listViewData.Items.Count; i++ )
            {
                if (e.VID.ToString() == listViewData.Items[i].SubItems[0].Text)
                {
                    return listViewData.Items[i].SubItems[2].Text;
                }

            }

            return ""; 
        }
               

        // 选择某个变量
        private void listViewData_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 选中一列
            if (listViewData.SelectedItems.Count == 1)
            {
                string pID = listViewData.SelectedItems[0].SubItems[0].Text;
                long nID = StringToNum.atol(pID);
                string pValue = "";

                // 从SDK拿值
                JngSecs.m_pSecs.VariableGet(nID, ref pValue);      

                textBoxSelID.Text = pID;
                textBoxValue.Text = pValue;
                textBoxName.Text = listViewData.SelectedItems[0].SubItems[1].Text;
                listViewData.SelectedItems[0].SubItems[2].Text = pValue;

            }
        }

        // 设置变量新值
        private void buttonSetValue_Click(object sender, EventArgs e)
        {
            string pID = textBoxSelID.Text;
            long nID = StringToNum.atol(pID);
            string pValue = textBoxValue.Text;
            string pName = textBoxName.Text;

            // 设置值
            JngSecs.m_pSecs.VariableSet(nID, pValue);

            // 记录log
            WriteLog(pID, pName, pValue);

            // 更新值到列表
            if (listViewData.SelectedItems.Count == 1)
            {
                listViewData.SelectedItems[0].SubItems[2].Text = pValue;
            }
        }

        // 刷新所有值
        private void buttonUpdateValue_Click(object sender, EventArgs e)
        {
            // 从表拿值
            for (int i = 0; i < listViewData.Items.Count; i++)
            {
                string pID = listViewData.Items[i].SubItems[0].Text;
                long nID = StringToNum.atol(pID);
                string pValue = "";
                JngSecs.m_pSecs.VariableGet(nID, ref pValue);
                listViewData.Items[i].SubItems[2].Text = pValue;
            }
        }
    }
}
