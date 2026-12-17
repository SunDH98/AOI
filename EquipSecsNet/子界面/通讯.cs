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
    public partial class ComunicationView : Form
    {
        public ComunicationView()
        {
            InitializeComponent();
    
            comboBoxControl.Items.Add("离线");
            comboBoxControl.Items.Add("本地在线");
            comboBoxControl.Items.Add("远程在线");
          
            InitParam();
        }
        void InitParam()
        {


            textBoxIP.Text = JngSecs.pCfg.pIpAddress;
            textBoxPort.Text = JngSecs.pCfg.nPort.ToString();
            textBoxDeviceID.Text= JngSecs.pCfg.nDeviceID.ToString();
            textBoxMDLN.Text= JngSecs.pCfg.MDLN.ToString();
            textBoxSOFTREV.Text = JngSecs.pCfg.SOFTREV.ToString();
            if (JngSecs.pCfg.bPassive == 1)
            {
                radioButtonActive.Checked = false;
            }
            else
            {
                radioButtonPassive.Checked = true;
            }
            textBoxT1.Text = JngSecs.pCfg.nT1.ToString();
            textBoxT2.Text = JngSecs.pCfg.nT2.ToString();
            textBoxT3.Text = JngSecs.pCfg.nT3.ToString();
            textBoxT4.Text = JngSecs.pCfg.nT4.ToString();
            textBoxT5.Text = JngSecs.pCfg.nT5.ToString();
            textBoxT6.Text = JngSecs.pCfg.nT6.ToString();
            textBoxT7.Text = JngSecs.pCfg.nT7.ToString();

            checkBoxComunication.Checked = JngSecs.pCfg.EnableCommunication == 1 ? true : false;
            comboBoxControl.SelectedIndex = JngSecs.pCfg.ControlModel;
            checkBoxEnableLog.Checked= JngSecs.pCfg.bEnableLog == 1 ? true : false;
        }

        // 启用通讯
        private void checkBoxComunication_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxComunication.Checked)
            {
            
                JngSecs.m_pSecs.CommEnable();
            }
            else
            {
                JngSecs.m_pSecs.CommDisable();
            }
        }

        // 控制模式
        private void comboBoxControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            int nSel = comboBoxControl.SelectedIndex;
            JngSecs.m_pSecs.SetControlMode((CONTROL_MODE)nSel);
        }

        // 启用LOG
        private void checkBoxEnableLog_CheckedChanged(object sender, EventArgs e)
        {
            JngSecs.pCfg.bEnableLog = (checkBoxEnableLog.Checked == true ? 1 : 0);
            JngSecs.m_pSecs.SetEnableLog(checkBoxEnableLog.Checked);
        }

        private void btn_setParam_Click(object sender, EventArgs e)
        {
            JngSecs.pCfg.pIpAddress = textBoxIP.Text;
            JngSecs.pCfg.nPort = Convert.ToInt16(textBoxPort.Text);
            JngSecs.pCfg.nDeviceID = Convert.ToInt16(textBoxDeviceID.Text);
            JngSecs.pCfg.MDLN = textBoxMDLN.Text;
            JngSecs.pCfg.SOFTREV = textBoxSOFTREV.Text;
            if (radioButtonActive.Checked)
            {
                JngSecs.pCfg.bPassive = 0;
            }
            else if (radioButtonPassive.Checked)
            {
                JngSecs.pCfg.bPassive = 1;
            }
            JngSecs.pCfg.nT1 = Convert.ToInt32(textBoxT1.Text);
            JngSecs.pCfg.nT2 = Convert.ToInt32(textBoxT2.Text);
            JngSecs.pCfg.nT3 = Convert.ToInt32(textBoxT3.Text);
            JngSecs.pCfg.nT4 = Convert.ToInt32(textBoxT4.Text);
            JngSecs.pCfg.nT5 = Convert.ToInt32(textBoxT5.Text);
            JngSecs.pCfg.nT6 = Convert.ToInt32(textBoxT6.Text);
            JngSecs.pCfg.nT7 = Convert.ToInt32(textBoxT7.Text);

            JngSecs.pCfg.EnableCommunication = checkBoxComunication.Checked == true ? 1 : 0;
            JngSecs.pCfg.ControlModel = comboBoxControl.SelectedIndex;

            JngSecs.m_pSecs.SetIP(JngSecs.pCfg.pIpAddress);
            JngSecs.m_pSecs.SetPort(JngSecs.pCfg.nPort);
            JngSecs.m_pSecs.SetPassive(JngSecs.pCfg.bPassive == 1 ? true : false);
            JngSecs.m_pSecs.SetMDLN(JngSecs.pCfg.MDLN);
            JngSecs.m_pSecs.SetSOFTREV(JngSecs.pCfg.SOFTREV);
            JngSecs.m_pSecs.SetDeviceID(JngSecs.pCfg.nDeviceID);
            JngSecs.m_pSecs.SetT1(JngSecs.pCfg.nT1);
            JngSecs.m_pSecs.SetT2(JngSecs.pCfg.nT2);
            JngSecs.m_pSecs.SetT3(JngSecs.pCfg.nT3);
            JngSecs.m_pSecs.SetT4(JngSecs.pCfg.nT4);
            JngSecs.m_pSecs.SetT5(JngSecs.pCfg.nT5);
            JngSecs.m_pSecs.SetT6(JngSecs.pCfg.nT6);
            JngSecs.m_pSecs.SetT7(JngSecs.pCfg.nT7);

            JngSecs.SaveSecsConfig(JngSecs.pCfg);
        }
    }
}
