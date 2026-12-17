using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace OPTC
{
    public partial class OPTCForm : Form
    {
        public OPTCForm()
        {
            InitializeComponent();
        }
        public OPTCForm(OPTController optc)
        {
            InitializeComponent();
            string[] type = Enum.GetNames(typeof(LightGroupType));
            cbx_lightGroupType.DataSource = type;
            type = Enum.GetNames(typeof(ConnectionType));
            cbx_connectMeth.DataSource = type;
            FormName = optc.Name;
            AttachForm1(optc);
        }

        public string FormName { get; set; } = "";

        Func<List<string>> A_Updateparam;

        OPTController optc;

        /// <summary>
        /// 区分证正背检测
        /// </summary>
        BindingList<LightConfig> selectLightConfigs;

        TabPage tbp_selectParamType;

        LightControlModel curControlModel;

        public void AttachForm1(OPTController optc)
        {
            #region test
            this.optc = optc;
         

            optc.UpdateUI += UpdateUI;

            //selectLightConfigs = optc.lightConfigsFont;

            UpdateUI(true);
            if (tbc_paramType.TabPages.Count > 0)
            {
                tbc_paramType.SelectedIndex = -1;
                tbc_paramType.SelectedIndex = 0;
            }

            foreach (var item in optc.mLightControls)
            {
                lbx_lightControlModel.Items.Add(item.ConnectString);
            }


            cbx_connectMeth.SelectedIndex = (int)optc.mConnectionType;
          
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
      

        public void RecipeChange(List<LightGroupParam> lightParams)
        {
            this.optc.lightGroupParams = lightParams;
            if (this.optc.lightGroupParams.Count > 0)
            {
                selectLightConfigs = this.optc.lightGroupParams[0].lightConfigs;
            }

            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() =>
                {
                    tbc_paramType.SelectedIndex = 0;
                }));
            }
            UpdateUI(true);
            if (this.optc.lightGroupParams.Count > 0)
            {
                selectLightConfigs = this.optc.lightGroupParams[0].lightConfigs;
                optc.SetParamToControl(selectLightConfigs);
            }
        }
        public void SetLightParam(List<LightGroupParam> lightParams)
        {
            foreach (LightGroupParam item in lightParams)
            {
                LightGroupParam temp = optc.lightGroupParams.Find(s => s.LightGroupType.Equals(item.LightGroupType));
                if (temp != null)
                {
                    temp.lightConfigs.Clear();
                    foreach (var config in item.lightConfigs)
                    {
                        temp.lightConfigs.Add(config);
                    }
                }
            }

            UpdateUI(true);
            if (this.optc.lightGroupParams.Count > 0)
            {
                selectLightConfigs = this.optc.lightGroupParams[0].lightConfigs;
            }

        }
        public List<LightGroupParam> GetLightParam()
        {
            return optc.lightGroupParams;
        }
        public void UpdateUI(bool isFront)
        {
            if(this.InvokeRequired)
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

        private void UpdateParam()
        {
            if (A_Updateparam != null)
            {
                Delegate[] sd = A_Updateparam.GetInvocationList();
                for (int i = 0; i < sd.Length; i++)
                {
                    A_Updateparam -= (Func<List<string>>)sd[i];

                }
            }

            for (int i = 0; i < tbc_paramType.TabPages.Count; i++)
            {
                TabPage tabPage = tbc_paramType.TabPages[i];
                tabPage.Dispose();
            }
            tbc_paramType.TabPages.Clear();
            foreach (LightGroupParam item in optc.lightGroupParams)
            {
                TabPage tbp_lightGroup = new TabPage(item.LightGroupType.ToString());
                TabControl tabControl = new TabControl();
                tabControl.Dock = DockStyle.Fill;
                tbp_lightGroup.Controls.Add(tabControl);
                foreach (LightConfig lightConfig in item.lightConfigs)
                {
                    TabPage tabPage = new TabPage(lightConfig.LightName);
                    FormLightConfig formLightConfig = new FormLightConfig(lightConfig, optc.CHDescribe);
                    A_Updateparam += formLightConfig.UpdateParam;
                    formLightConfig.Dock = DockStyle.Fill;
                    formLightConfig.Show();
                    tabPage.Controls.Add(formLightConfig);
                    tabControl.TabPages.Add(tabPage);
                }
                tbc_paramType.TabPages.Add(tbp_lightGroup);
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
            if (!optc.GetCHNum(out chNum))
            {
                return;
            }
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
                    optc.ReadLightValue(i,(i * chNum) + num + 1, ref value);
                    lightC.LightValue = value;
                    lightC.model = i;
                    lightC.Channel = (i * chNum) + num + 1;
                    lightC.SetSwitchAction += optc.SetSwitch;
                    lightC.SetLightValueAction += optc.SetLightValue;
                    tableLayoutPanel.Controls.Add(lightC, num, 0);
                    lightC.Dock = DockStyle.Fill;
                }
                tbp_model.Controls.Add(tableLayoutPanel);
                tableLayoutPanel.Dock = DockStyle.Fill;
                tbc_operaUI.TabPages.Add(tbp_model);
           
            }
            if (optc.lightGroupParams.Count>0)
            {
                selectLightConfigs = optc.lightGroupParams.First().lightConfigs;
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
            else if(button_Connect.Text == "连接光控")
            {
                if (optc.OpenLightC())
                {
                    button_Connect.BackColor = Color.Green;
                    button_Connect.Text = "断开光控";
                }
            }
        
        }
  
       

        private void btn_load_Click(object sender, EventArgs e)
        {
            int count2 = 0;

            foreach (var item in optc.mLightControls)
            {
                if (item.ReadStepCount(out count2))
                {
                    if (count2 != selectLightConfigs.Count)
                    {
                        MessageBox.Show("光控ID"+item.ConnectString + " 读取光控数目不一致:" + count2.ToString());
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("光控ID" + item.ConnectString + " 读取光控数目不一致:" + count2.ToString());
                    return;
                }
            }

            int maxCount = count2;

            int chNum = -1;
            if (!optc.GetCHNum(out chNum))
            {
                return;
            }
            int model = 0;
            foreach (LightControlModel item in optc.mLightControls)
            {
                item.ReadSeqTable(model, selectLightConfigs);
                model += item.ModelNum;
            }
         

            #region
            //读取两个模组
            //optc.OPTControllerApi.ReadSeqTable(1, ref SeqCont, triggerSouceF, intensityF, pulseWidthF);
            //optc.OPTControllerApi.ReadSeqTable(2, ref SeqCont, triggerSouceB, intensityB, pulseWidthB);

            //if (selectLightConfigs.Count!= maxCount)
            //{
            //    MessageBox.Show("读取光控数目不一致:" + maxCount.ToString());
            //    return;
            //}
            //for (int i = 0; i < selectLightConfigs.Count; i++)
            //{
            //    selectLightConfigs[i].TriggerSouce = triggerSouceF[0];
         
            //    for (int a = 0; a < 4; a++)
            //    {
            //        selectLightConfigs[i].LightValueF[a] = intensityF[4 * i + a];
            //        selectLightConfigs[i].LightTimeF[a] = pulseWidthF[4 * i + a];

            //        selectLightConfigs[i].LightValueB[a] = intensityB[4 * i + a];
            //        selectLightConfigs[i].LightTimeB[a] = pulseWidthB[4 * i + a];
            //    }
               
            //}
            #endregion
            UpdateUI(true);
        }

        private void btn_writeIn_Click(object sender, EventArgs e)
        {
            if (A_Updateparam!=null)
            {
                A_Updateparam();
            }
            int model = 0;
            foreach (LightControlModel item in optc.mLightControls)
            {
                item.SetSeqTable(model, selectLightConfigs);
                model += item.ModelNum;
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

        private void btn_delete_Click(object sender, EventArgs e)
        {
            TabControl tabControl = (TabControl)splitContainer1.Panel2.Controls[0];
            TabPage tabPage = tabControl.SelectedTab;
            if (tabPage != null)
            {
                TabControl tabControl1 = (TabControl)tabPage.Controls[0];
                tabPage = tabControl1.SelectedTab;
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

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (A_Updateparam!=null)
            {
                List<string> descr = A_Updateparam();

                optc.CHDescribe = descr;
            }

        }

        private void rbtn_lightMode_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtn_continue.Checked)
            {
                optc.SetWorkMode(1);
            }
            else if (rbtn_trigger.Checked)
            {
                optc.SetWorkMode(2);
            }
        }
      

        private void tbc_paramType_SelectedIndexChanged(object sender, EventArgs e)
        {
            optc.TurnOffAll();

            tbp_selectParamType = tbc_paramType.SelectedTab;
            if (tbp_selectParamType!=null)
            {
                LightGroupParam lightGroupParam = optc.lightGroupParams.Find(s => s.LightGroupType.ToString().Equals(tbp_selectParamType.Text));
                if (lightGroupParam != null)
                {
                    selectLightConfigs = lightGroupParam.lightConfigs;
                }

            }

        }

        private void btn_set_Click(object sender, EventArgs e)
        {
            if (curControlModel!=null)
            {
                if (DialogResult.Yes == MessageBox.Show("设置模块，通道数会重置已有参数，是否继续？？光控ID"+curControlModel.ConnectString, "tips", MessageBoxButtons.YesNo))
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

        private void btn_newLightGroup_Click(object sender, EventArgs e)
        {
            if (cbx_lightGroupType.SelectedItem.ToString() != string.Empty)
            {
                if (optc.lightGroupParams.Find(s => s.LightGroupType == (LightGroupType)(Enum.Parse(typeof(LightGroupType), cbx_lightGroupType.SelectedItem.ToString()))) == null)
                {
                    LightGroupParam lightGroupParam = new LightGroupParam((LightGroupType)(Enum.Parse(typeof(LightGroupType), cbx_lightGroupType.SelectedItem.ToString())));
                    optc.lightGroupParams.Add(lightGroupParam);
                    UpdateUI(true);
                    if (tbc_paramType.TabPages.Count > 0)
                    {
                        tbc_paramType.SelectedIndex = -1;
                        tbc_paramType.SelectedIndex = 0;
                    }
                }
                else
                {
                    MessageBox.Show("已存在同类型光控组参数");
                }
            }
            else
            {
                MessageBox.Show("新光控组参数类型不能为空");
            }
        }

        private void btn_delLightGroup_Click(object sender, EventArgs e)
        {
            if (tbp_selectParamType != null)
            {
                LightGroupParam lightGroupParam = optc.lightGroupParams.Find(s => s.LightGroupType.ToString() == tbp_selectParamType.Text);
                if (lightGroupParam != null)
                {
                    if (DialogResult.Yes == MessageBox.Show("是否删除光控组参数:" + tbp_selectParamType.Text, "提示", MessageBoxButtons.YesNo))
                    {
                        optc.lightGroupParams.Remove(lightGroupParam);
                        UpdateUI (true);
                    }
                }
            }
        }

        private void btn_addLightModel_Click(object sender, EventArgs e)
        {
            if (txt_lightControlModelConnectStr.Text != string.Empty && nud_chNum.Value > 0 && nud_modelNum.Value > 0)
            {
                if (optc.mLightControls.FirstOrDefault(s => s.ConnectString.Equals(txt_lightControlModelConnectStr.Text)) != null)
                {
                    MessageBox.Show("添加失败,已有相同连接ID" + txt_lightControlModelConnectStr.Text);
                }

                if (DialogResult.Yes == MessageBox.Show("是否添加光控ID:" + txt_lightControlModelConnectStr.Text + "_模组数:" + nud_modelNum.Value + "_通道数:" + nud_chNum.Value + "??","Tips",MessageBoxButtons.YesNo))
                {
                    optc.mLightControls.Add(new LightControlModel(txt_lightControlModelConnectStr.Text, Convert.ToInt16(nud_modelNum.Value), Convert.ToInt16(nud_chNum.Value)));
                    lbx_lightControlModel.Items.Add(txt_lightControlModelConnectStr.Text);
                    MessageBox.Show("添加完成");
                }
            }
            else
            {
                MessageBox.Show("添加失败,请检查控制器连接字符,模组数以及通道数目是否正确");
            }
        }

        private void btn_deleteLightModel_Click(object sender, EventArgs e)
        {
            if (lbx_lightControlModel.SelectedIndex!=-1)
            {

                if (DialogResult.Yes == MessageBox.Show("是否删除光控ID:" + lbx_lightControlModel.SelectedItem.ToString(),"tips",MessageBoxButtons.YesNo))
                {
                    optc.mLightControls.RemoveAt(lbx_lightControlModel.SelectedIndex);
                    lbx_lightControlModel.Items.RemoveAt(lbx_lightControlModel.SelectedIndex);
                    MessageBox.Show("删除完成");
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

        private void btn_saveLightDescri_Click(object sender, EventArgs e)
        {
            if (selectLightConfigs!=null)
            {
                LightConfig config = selectLightConfigs.FirstOrDefault();
                if (config!=null)
                {
                    optc.CHDescribe.Clear();
                    foreach (var item in config.modelParams)
                    {
                        optc.CHDescribe.AddRange(item.CHDescribe);
                    }
                }
            }
        }
    }
}
