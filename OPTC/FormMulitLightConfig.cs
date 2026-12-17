using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace OPTC
{
    public partial class FormMulitLightConfig : Form
    {
        public FormMulitLightConfig(OPTController optc,BindingList<LightConfig> lightConfigs)
        {
            InitializeComponent();
            selectLightConfigs = lightConfigs;
            string[] type = Enum.GetNames(typeof(ConnectionType));
            cbx_connectMeth.DataSource = type;

            if (lightConfigs.Count>0)
            {
                optc.GetCHNum(out int chuNum);
                if (lightConfigs[0].modelParams.Count != optc.GetModelNum() || lightConfigs[0].CHNum != chuNum)
                {
                    lightConfigs[0].modelParams.Clear();
                    int chnum;
                    optc.GetCHNum(out chnum);
                    lightConfigs[0].ModelNum = optc.GetModelNum();
                    lightConfigs[0].CHNum = chnum;
                    for (int i = 0; i < optc.GetModelNum(); i++)
                    {
                        lightConfigs[0].modelParams.Add(new ModelParam(chnum));
                    }
                }

            }
       
            AttachForm1(optc);
         
        }

        Func<List<string>> A_Updateparam;

        OPTController optc;
        /// <summary>
        /// 光控参数
        /// </summary>
        BindingList<LightConfig> selectLightConfigs = new BindingList<LightConfig>();
        LightControlModel curControlModel;

        public void AttachForm1(OPTController optc)
        {
            #region test
            this.optc = optc;

            optc.UpdateUI += UpdateUI;

         

            UpdateUI(true);

            foreach (var item in optc.mLightControls)
            {
                lbx_lightControlModel.Items.Add(item.ConnectString);
            }
            if (optc.GetConnectState())
            {
                button_Connect.BackColor = Color.Green;
                button_Connect.Text = "断开光控";
                int mode = -1;
                if (optc.ReadWorkMode(out mode))
                {
                    if (mode == 0)
                    {
                        rbtn_continue.Checked = true;
                    }
                    else if (mode == 1)
                    {
                        rbtn_trigger.Checked = true;
                    }
                }
                else
                {
                    MessageBox.Show("读取光控工作模式失败,需重新设置光控模式");
                }

            }
            else
            {
                button_Connect.BackColor = Color.Red;
                button_Connect.Text = "连接光控";
            }
            #endregion
        }
        public void UpdateUI(bool isFront)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() =>
                {
                    UpdateParam();
                }));
            }
            else
            {
                UpdateParam();
            }
        }
        public void RecipeChange(BindingList<LightConfig> lightParams)
        {
            selectLightConfigs = lightParams;
            UpdateUI(true);
        }
        private void UpdateParam()
        {
            tbc_lightConfigs.TabPages.Clear();
            foreach (LightConfig lightConfig in selectLightConfigs)
            {
                TabPage tabPage = new TabPage(lightConfig.LightName);
                FormLightConfig formLightConfig = new FormLightConfig(lightConfig, optc.CHDescribe);
                A_Updateparam += formLightConfig.UpdateParam;
                formLightConfig.Dock = DockStyle.Fill;
                formLightConfig.Show();
                tabPage.Controls.Add(formLightConfig);
                tbc_lightConfigs.TabPages.Add(tabPage);
            }
        


            for (int i = 0; i < tbc_operaUI.TabPages.Count; i++)
            {
                if (tbc_operaUI.TabPages[i].Text != "基础配置")
                {
                    TabPage page = tbc_operaUI.TabPages[i];
                    tbc_operaUI.TabPages.Remove(page);
                    page.Dispose();
                    i--;
                }
            }

            int chNum = -1;
            optc.GetCHNum(out chNum);

            for (int i = 0; i < optc.GetModelNum(); i++)
            {
                TabPage tbp_model = new TabPage("模块" + i);
                TableLayoutPanel tableLayoutPanel = new TableLayoutPanel();

                tableLayoutPanel.ColumnCount = chNum;
                for (int b = 0; b < chNum; b++)
                {
                    float size = 100 / chNum;
                    tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, size));
                }
                tableLayoutPanel.RowCount = 1;
                tableLayoutPanel.RowStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

                for (int num = 0; num < chNum; num++)
                {
                    LightC lightC = new LightC();

                    int value = 0;
                    optc.ReadLightValue(i, (i * chNum) + num + 1, ref value);
                    lightC.LightValue = value;
                    lightC.Channel = (i * chNum) + num + 1;
                    lightC.model = i;
                    lightC.SetSwitchAction += optc.SetSwitch;
                    lightC.SetLightValueAction += optc.SetLightValue;
                    tableLayoutPanel.Controls.Add(lightC, num, 0);
                    lightC.Dock = DockStyle.Fill;
                }
                tbp_model.Controls.Add(tableLayoutPanel);
                tableLayoutPanel.Dock = DockStyle.Fill;
                tbc_operaUI.TabPages.Add(tbp_model);

            }
         
        }


        private void btn_set_Click(object sender, EventArgs e)
        {
            if (curControlModel != null)
            {
                if (DialogResult.Yes == MessageBox.Show("设置模块，通道数会重置已有参数，是否继续？？光控ID" + curControlModel.ConnectString, "tips", MessageBoxButtons.YesNo))
                {
                    foreach (var item in optc.mLightControls)
                    {
                        item.CHNum = Convert.ToInt16(nud_chNum.Value);
                        item.ModelNum = Convert.ToInt16(nud_modelNum.Value);
                    }

                    optc.lightGroupParams.Clear();

                    UpdateUI(true);
                }
            }
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (A_Updateparam != null)
            {
                List<string> descr = A_Updateparam();

                //optc.CHDescribe = descr;
            }
        }

        private void button_Connect_Click(object sender, EventArgs e)
        {
            if (button_Connect.Text == "断开光控")
            {
                if (optc.CloseLightC())
                {
                    button_Connect.BackColor = Color.Red;
                    button_Connect.Text = "连接光控";
                }
            }
            else if (button_Connect.Text == "连接光控")
            {
                if (optc.OpenLightC())
                {
                    button_Connect.BackColor = Color.Green;
                    button_Connect.Text = "断开光控";
                }
            }

        }

        private void lbx_lightControlModel_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbx_lightControlModel.SelectedIndex != -1)
            {
                curControlModel = optc.mLightControls[lbx_lightControlModel.SelectedIndex];
                nud_chNum.Value = curControlModel.CHNum;
                nud_modelNum.Value = curControlModel.ModelNum;

            }
        }


        private void btn_add_Click(object sender, EventArgs e)
        {
            if (selectLightConfigs != null)
            {
                int chNum = -1;
                if (!optc.GetCHNum(out chNum))
                {
                    return;
                }

                LightConfig lightConfig = new LightConfig("new" + selectLightConfigs.Count.ToString(), 1, optc.GetModelNum(), chNum, optc.CHDescribe);
                selectLightConfigs.Add(lightConfig);
                UpdateUI(true);
            }
        }

        private void btn_del_Click(object sender, EventArgs e)
        {
            TabPage tabPage = tbc_lightConfigs.SelectedTab;
            if (tabPage != null)
            {
                if (selectLightConfigs != null)
                {
                    LightConfig lightConfig = selectLightConfigs.Cast<LightConfig>().First(s => s.LightName == tabPage.Text);
                    if (lightConfig != null)
                    {
                        if (DialogResult.OK == MessageBox.Show("是否删除:" + lightConfig.LightName, "tips", MessageBoxButtons.OKCancel))
                        {
                            selectLightConfigs.Remove(lightConfig);
                        }
                        UpdateUI(true);
                    }
                }
            }
        }
    }
}
