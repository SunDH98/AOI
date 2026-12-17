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
    public partial class ConstantView : Form
    {
        OnConstantChangeHandler m_pConstantChang = null;

        public ConstantView()
        {
            InitializeComponent();
            
            // 注册常量改变响应
            JngSecs.m_pSecs.m_pConstantChangeCallback += OnConstantChange;
            m_pConstantChang = OnConstantChangeView;

            // 界面控件初始化
            listViewData.Columns.Add("ID", 100);
            listViewData.Columns.Add("Name", 350);
            listViewData.Columns.Add("Value", 200);
            listViewData.Columns.Add("Type", 100, HorizontalAlignment.Center);
            listViewData.Columns.Add("Min value", 200);
            listViewData.Columns.Add("Min value", 200);

            listViewHistory.Columns.Add("Time", 220);
            listViewHistory.Columns.Add("ID", 150);
            listViewHistory.Columns.Add("Name", 300);
            listViewHistory.Columns.Add("Value", 300);
            listViewHistory.Columns.Add("Equip/Host change", 200);

            InitData();
        }

        // 初始化数据
        void InitData()
        {
            List<VariableInfo> info = new List<VariableInfo>();
            JngSecs.m_pSecs.ConstantsInfoGet(ref info);
            for (int i = 0; i < info.Count; i++)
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
            lvi.SubItems.Add(pVar.MinValue);
            lvi.SubItems.Add(pVar.MaxValue);

            listViewData.BeginUpdate();
            listViewData.Items.Add(lvi);
            listViewData.EndUpdate();
        }
        
        // 记录操作
        void WriteLog(long nID, string pName, string pValue, bool bEquipChange = true)
        {
            string pID = ((int)nID).ToString();

            ListViewItem lvi = new ListViewItem();
            lvi.Text = DateTime.Now.ToString();

            lvi.SubItems.Add(pID);
            lvi.SubItems.Add(pName);
            lvi.SubItems.Add(pValue);
            lvi.SubItems.Add(bEquipChange ? "equip" : "host");

            listViewHistory.BeginUpdate();
            if (listViewHistory.Items.Count > 5)
            {
                listViewHistory.Items.RemoveAt(0);
            }
            listViewHistory.Items.Add(lvi);
            listViewHistory.EndUpdate();
        }

        [Description("常量值发生改变：常量ID和数值")]
        void OnConstantChange(object sender, ConstantChangeEventArgs e)
        {
            // 把显示处理给到界面线程
            BeginInvoke(m_pConstantChang, sender, e);
        }

        void OnConstantChangeView(object sender, ConstantChangeEventArgs e)
        {
            string pName = "";
            for (int i = 0; i < listViewData.Items.Count; i++ )
            {
                int nID = StringToNum.atoi(listViewData.Items[i].SubItems[0].Text);
                if (nID == e.nECID)
                {
                    listViewData.Items[i].SubItems[2].Text = e.pValue;
                    pName = listViewData.Items[i].SubItems[1].Text;
                    break;
                }
            }

            WriteLog(e.nECID, pName, e.pValue, false); 
        }

        
        // 设置新值
        private void buttonSetValue_Click(object sender, EventArgs e)
        {      
            string pID = textBoxSelID.Text;
            long nID = StringToNum.atol(pID);
            string pValue = textBoxValue.Text;
            string pName = textBoxName.Text;

            // 设置值
            JngSecs.m_pSecs.ConstantsSet(nID, pValue);

            // 记录log
            WriteLog(nID, pName, pValue);

            // 更新值到列表
            if (listViewData.SelectedItems.Count == 1)
            {
                listViewData.SelectedItems[0].SubItems[2].Text = pValue;
            }
        }

        private void listViewData_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 选中一列
            if (listViewData.SelectedItems.Count == 1)
            {                            
                textBoxSelID.Text = listViewData.SelectedItems[0].SubItems[0].Text;
                textBoxName.Text = listViewData.SelectedItems[0].SubItems[1].Text;
                textBoxValue.Text = listViewData.SelectedItems[0].SubItems[2].Text;
                textBoxMinValue.Text = listViewData.SelectedItems[0].SubItems[4].Text;
                textBoxMaxValue.Text = listViewData.SelectedItems[0].SubItems[5].Text;               
            }
        }
    }
}
