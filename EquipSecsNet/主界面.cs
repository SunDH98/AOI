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
    public partial class MianView : Form
    {
        // 界面清单
        Dictionary<string, Form> m_mapView = new Dictionary<string, Form>();
        Form m_pCurActiveView;  // 当前显示的界面

        OnControlStateEventHandler m_controlState = null;
        OnCommStateEventHandler m_commState = null;
       
        public MianView()
        {
            InitializeComponent();
           
          
            // 初始化界面
            InitView();
            //buttonComunication.FlatAppearance.BorderColor = Color.Red;
            JngSecs.m_pSecs.m_pOnCommState += OnCommStateEventShow;
            JngSecs.m_pSecs.m_pOnControlState += OnControlStateEventShow;
            
            labelCommState.Text= JngSecs.m_pSecs.m_pOnCommState.ToString();
            labelControlState.Text= JngSecs.m_pSecs.m_pOnControlState.ToString();
        }

     
      

        void InitView()
        {
            // 初始化界面
            AddView("作业流程模拟", new WorkFlowView());
            AddView("事件", new EventView());
            AddView("变量", new VariableView());
            AddView("常量", new ConstantView());
            AddView("通讯", new ComunicationView());
            AddView("警报", new AlarmView());
            AddView("配方", new RecipeView());
            AddView("终端消息", new TerminalMessagesView());
            AddView("远程控制", new RemoteControlView());
            AddView("应用示例", new ApplicationDemoView());

            ShowView("通讯");     // 显示第一个界面
        }

        // 初始化单个窗口
        private void AddView(string pViewName, Form view)
        {
            view.TopLevel = false;
            view.BackColor = Color.White;
            view.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            view.FormBorderStyle = FormBorderStyle.None;                       
            view.Show();
            view.Hide();
            view.BackColor = this.BackColor;
            
            try
            {
                m_mapView.Add(pViewName, view);
            }
            catch (System.Exception)
            {
            }   
        }

        // 关闭软件
        private void MianView_FormClosing(object sender, FormClosingEventArgs e)
        {
            JngSecs.m_pSecs.m_pOnCommState -= OnCommStateEventShow;
            JngSecs.m_pSecs.m_pOnControlState -= OnControlStateEventShow;



        }

        // 显示窗口,设为活跃窗口
        void ShowView(string pViewName)
        {
            // 获取对象                   
            Form pView = GetViewForMap(pViewName);
          
            // 设置窗口名称
            if (pView != null &&
                pView != m_pCurActiveView)
            {
                groupBoxShow.Text = pViewName + "界面";
                          
                if (m_pCurActiveView != null)
                {
                    m_pCurActiveView.Hide();
                }
                pView.Show();
                panelShow.Controls.Add(pView);
                m_pCurActiveView = pView;                
            }
        }

        // 寻找相应的map数据
        Form GetViewForMap(string name)
        {
            Form view = null;
            try
            {
                view = m_mapView[name];
            }
            catch (System.Exception)
            {
                view = null;
            }
            return view;
        }

        // 通讯状态
        // 状态
        [Description("控制状态改变")]
        void OnCommStateEventHandler(object sender, CommStateEventArgs e)
        {
            // 把显示处理给到界面线程
            BeginInvoke(m_commState, sender, e);
        }
        void OnCommStateEventShow(object sender, CommStateEventArgs e)
        {
            this.BeginInvoke(new Action(() =>
            {
                labelCommState.Text = "通讯状态：" + CSecsAssist.GetCommunicationText(e.nState);
            }));
          
        }

        [Description("通讯状态改变")]
        void OnControlStateEventHandler(object sender, ControlStateEventArgs e)
        {
            // 把显示处理给到界面线程
            BeginInvoke(m_controlState, sender, e);
        }
        void OnControlStateEventShow(object sender, ControlStateEventArgs e)
        {
            this.BeginInvoke(new Action(() =>
            {
                labelControlState.Text = "控制状态：" + CSecsAssist.GetControlText(e.nState);
            }));
           
        }



        // 通讯界面
        private void buttonComunication_Click(object sender, EventArgs e)
        {
            ShowView("通讯");
        }

        // 变量界面
        private void buttonVarriable_Click(object sender, EventArgs e)
        {
            ShowView("变量");
        }

        // 警报界面
        private void buttonAlarm_Click(object sender, EventArgs e)
        {
            ShowView("警报");
        }

        // 自动化流程
        private void buttonAutoFlow_Click(object sender, EventArgs e)
        {
            ShowView("作业流程模拟");
        }
             

        // 事件
        private void buttonEvent_Click(object sender, EventArgs e)
        {
            ShowView("事件");
        }

        // 终端消息
        private void buttonTerminalMessages_Click(object sender, EventArgs e)
        {
            ShowView("终端消息");
        }

        // 远程控制
        private void buttonRemoteContrl_Click(object sender, EventArgs e)
        {
            ShowView("远程控制");            
        }

        // 常量
        private void buttonConstant_Click(object sender, EventArgs e)
        {
            ShowView("常量");               
        }

        private void buttonRecipe_Click(object sender, EventArgs e)
        {
            ShowView("配方");   
        }

        // 应用示例
        private void buttonApplicationDemo_Click(object sender, EventArgs e)
        {
            ShowView("应用示例");   
        }
    }
}
