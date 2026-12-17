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
    public partial class TerminalMessagesView : Form
    {
        OnTerminalEventHandler m_pTerminalEvent = null;

        public TerminalMessagesView()
        {
            InitializeComponent();
            m_pTerminalEvent = OnTerminalEventShow;
                      
            // 注册终端消息通知
            JngSecs.m_pSecs.m_pOnTerminal += OnTerminalEventHandler;
          
            // 控件初始化
            listViewHistory.Columns.Add("Time", 220);
            listViewHistory.Columns.Add("类型", 200);
            listViewHistory.Columns.Add("内容", 600);
        }


        [Description("终端消息")]
        TERMINAL_REPLY OnTerminalEventHandler(object sender, TerminalEventArgs e)
        {
            // 把显示处理给到界面线程
            BeginInvoke(m_pTerminalEvent, sender, e);
            return TERMINAL_REPLY.eDISPLAY_IN_WINDOW;
        }

        TERMINAL_REPLY OnTerminalEventShow(object sender, TerminalEventArgs e)
        {
            textBoxMessage.Text = e.pText;
            WriteLog("收到消息", e.pText);
            return TERMINAL_REPLY.eDISPLAY_IN_WINDOW;
        }


        // 记录操作
        void WriteLog(string pType, string pText)
        {            
            ListViewItem lvi = new ListViewItem();
            lvi.Text = DateTime.Now.ToString();
            lvi.SubItems.Add(pType);
            lvi.SubItems.Add(pText);

            listViewHistory.BeginUpdate();
            if (listViewHistory.Items.Count > 5)
            {
                listViewHistory.Items.RemoveAt(0);
            }
            listViewHistory.Items.Add(lvi);
            listViewHistory.EndUpdate();
        }

        // 发送消息
        private void buttonSendMsg_Click(object sender, EventArgs e)
        {
            JngSecs.m_pSecs.SendSingleTerminal(textBoxSendMsg.Text);
            WriteLog("发送消息", textBoxSendMsg.Text);
        }

        // 确认信息
        private void buttonEnsureMsg_Click(object sender, EventArgs e)
        {
            JngSecs.m_pSecs.EventPos(250);
            WriteLog("发送事件", "事件：250");
        }

    }
}
