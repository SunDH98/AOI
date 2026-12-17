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
    public partial class RemoteControlView : Form
    {
        OnRemoteCommandEventHandler m_remote = null;            // 远程命令委托，转到窗口线程


        public RemoteControlView()
        {
            InitializeComponent();
            m_remote = OnRemoteCommandEventShow;

            // 注册远程命令响应
            //JngSecs.m_pSecs.m_pOnRemoteCommand += OnRemoteCommandEventHandler;

            // 控件初始化
            listViewParament.Columns.Add("参数名称", 140);
            listViewParament.Columns.Add("参数值", 600);

            listViewHistory.Columns.Add("Time", 220);
            listViewHistory.Columns.Add("远程命令", 150);
            listViewHistory.Columns.Add("远程参数", 800);
        }




          // 远程控制
        REMOTE_REPLY OnRemoteCommandEventHandler(object sender, RemoteCommandHandlerEventArgs e)
        {
            // 给窗口显示，无需参考
            if (this.IsHandleCreated)
            {
                BeginInvoke(m_remote, sender, e);
            }

            // 参考：下边调用函数是设备处理远程命令
            return OnRemoteCommandEventHandlerDemo(e);    
        }

        // 远程控制命令显示
        REMOTE_REPLY OnRemoteCommandEventShow(object sender, RemoteCommandHandlerEventArgs e)
        {
            textBoxCMD.Text = e.pCMD;

            listViewParament.Items.Clear();
            foreach (string key in e.mapParament.Keys)
            {
                try
                {                   

                    ListViewItem lvi = new ListViewItem();
                    lvi.Text = key.ToString();
                    lvi.SubItems.Add(e.mapParament[key]);
                    
                    listViewParament.BeginUpdate();
                    listViewParament.Items.Add(lvi);
                    listViewParament.EndUpdate();
                }
                catch
                {
                }
            }
            WriteLog(e);

            return REMOTE_REPLY.eCOMMAND_REJECTED;
        }


        // 设备远程控制 处理参考
        REMOTE_REPLY OnRemoteCommandEventHandlerDemo(RemoteCommandHandlerEventArgs e)
        {
            
            switch (e.pCMD)
            {
                case "START":
                    // 调用开始作业命令
                    // RunStart();
                    break;
                                        
                case "PP-SELECT":
                    // 切换设备配方
                    return HandlePPSelectExample(e);

                    
                case "LIST-CMD":
                    {
                        // 远程命令参数是list的场景参考
                        //
                        // 参数名称 param1
                        //
                        // 参数值是list类型
                        //  L:3
                        //      L:2
                        //          A POCKETID
                        //          A VALUE
                        //      L:2
                        //          A TX
                        //          A VALUE
                        //      L:2
                        //          A TEST1
                        //          A VALUE

                        try
                        {
                            string pValue = e.mapParament["param1"];
                            List<string> listLevel1 = new List<string>();    // 层1 
                            CListOperate.listSplit(pValue, ref listLevel1);

                            if (listLevel1.Count != 4)
                            {
                                // 个数不等于4                              
                                return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;    // 参数不满足要求
                            }

                            // 提取参数和参数名称
                            // 第一个参数
                            string pPOCKETIDNameAndValue = listLevel1[1];
                            string pPOCKETID = CListOperate.listElement(pPOCKETIDNameAndValue, 1);      // 提取list中的位置1的数据，位置从0开始算 0，1，2...
                            string pPOCKETIDValue = CListOperate.listElement(pPOCKETIDNameAndValue, 2);      // 提取list中的位置1的数据
                            pPOCKETID = CListOperate.listElement(pPOCKETIDNameAndValue, 1);     // 提取值数据,去掉类型
                            pPOCKETIDValue = CListOperate.listElement(pPOCKETIDValue, 1);       // 提取值数据,去掉类型

                            // 提取参数和参数名称
                            // 第二个参数
                            string pTXNameAndValue = listLevel1[2];
                            string pTX = CListOperate.listElement(pTXNameAndValue, 1);      // 提取list中的位置1的数据
                            string pTXValue = CListOperate.listElement(pTXNameAndValue, 2);      // 提取list中的位置1的数据
                            pTX = CListOperate.listElement(pTX, 1);                     // 提取值数据,去掉类型
                            pTXValue = CListOperate.listElement(pTXValue, 1);            // 提取值数据,去掉类型

                            // 提取参数和参数名称
                            // 第三个参数
                            string pTEST1NameAndValue = listLevel1[3];
                            string pTEST1 = CListOperate.listElement(pTXNameAndValue, 1);      // 提取list中的位置1的数据
                            string pTEST1Value = CListOperate.listElement(pTXNameAndValue, 2);      // 提取list中的位置1的数据
                            pTEST1 = CListOperate.listElement(pTEST1, 1);                       // 提取值数据,去掉类型
                            pTEST1Value = CListOperate.listElement(pTEST1Value, 1);             // 提取值数据,去掉类型

                        }
                        catch (System.Exception)
                        {
                        }
                    }
                    break;

                case "其他命令处理":
                    break;

                // 命令不存在
                default:
                    return REMOTE_REPLY.eCOMMAND_NOT_EXIST;
            }


            return REMOTE_REPLY.eCOMMAND_PERFORMED;
        }

        // PP-SLECT例子
        REMOTE_REPLY HandlePPSelectExample(RemoteCommandHandlerEventArgs e)
        {
            try
            {
                if (!e.mapParament.ContainsKey("Recipe"))
                {
                    e.listErrorCode.Add(new CodeDescription(1, "Recipe Parament Not Exist"));
                    return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;
                }
                string pRecipeName = e.mapParament["Recipe"];   // 提取名称


                // 调用切换Recipe()函数
            }
            catch (System.Exception)
            {
                // 不存在Recipe存在，Host没有发送过来
                return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;
            }

            return REMOTE_REPLY.eCOMMAND_PERFORMED;
        }


        // 记录操作
        void WriteLog(RemoteCommandHandlerEventArgs e)
        {
            string pParament = "";
            bool bFrist = true;
            foreach (string key in e.mapParament.Keys)
            {
                try
                {
                    if (bFrist)
                    {
                        pParament += "参数名称：";
                    }
                    else
                    {
                        pParament += "，参数名称：";
                        bFrist = false;
                    }

                    pParament += key.ToString();
                    pParament += "，参数值：";
                    pParament += e.mapParament[key];
                }
                catch
                {
                }
            }


            ListViewItem lvi = new ListViewItem();
            lvi.Text = DateTime.Now.ToString();

            lvi.SubItems.Add(e.pCMD);
            lvi.SubItems.Add(pParament);

            listViewHistory.BeginUpdate();
            if (listViewHistory.Items.Count > 5)
            {
                listViewHistory.Items.RemoveAt(0);
            }
            listViewHistory.Items.Add(lvi);
            listViewHistory.EndUpdate();
        }

        private void RemoteControlView_FormClosed(object sender, FormClosedEventArgs e)
        {
            JngSecs.m_pSecs.m_pOnRemoteCommand -= OnRemoteCommandEventHandler;
        }
    }
}
