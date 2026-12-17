using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace InspectionSystem.UI
{
    public partial class FormThresholdParam : UserControl
    {
        public FormThresholdParam()
        {
            InitializeComponent();
        }
        public FormThresholdParam(List< InspectMeths.ThresholdParam> thresholdParams)
        {
            InitializeComponent();
            this.thresholdParams = thresholdParams;
            SetParam();

        }
        List<InspectMeths.ThresholdParam> thresholdParams; 
        /// <summary>
        /// 参数设置
        /// </summary>
        private void SetParam()
        {
            tbc_thresholdParam.TabPages.Clear();
            foreach (InspectMeths.ThresholdParam item in thresholdParams)
            {
                TabPage tbp_thresParam = new TabPage(item.Name);
              
                FormMinMaxParam formMinMaxParam = new FormMinMaxParam(item);
                formMinMaxParam.Show();
                tbp_thresParam.Controls.Add(formMinMaxParam);
                formMinMaxParam.Dock = DockStyle.Fill;
                tbc_thresholdParam.TabPages.Add(tbp_thresParam);
            }
            

        }

        private void FormThresholdParam_Load(object sender, EventArgs e)
        {

        }

        private void btn_addNewLimit_Click(object sender, EventArgs e)
        {
            if (txt_newLimitName.Text.Trim() == "")
            {
                MessageBox.Show("请输入名称");
                return;
            }
            TabPage tbp_LimitName = new TabPage();
            tbp_LimitName.Text = txt_newLimitName.Text.Trim();
            InspectMeths.ThresholdParam thresholdParam = new InspectMeths.ThresholdParam(txt_newLimitName.Text.Trim());
            FormMinMaxParam formThresLimitParam = new FormMinMaxParam(thresholdParam);

            tbp_LimitName.Controls.Add(formThresLimitParam);
            formThresLimitParam.Dock = DockStyle.Fill;
            tbc_thresholdParam.Controls.Add(tbp_LimitName);
            thresholdParams.Add(thresholdParam);

        }

        private void btn_delCurLimitItem_Click(object sender, EventArgs e)
        {
            thresholdParams.Remove(thresholdParams.Find(s => s.Name == tbc_thresholdParam.SelectedTab.Text));
            tbc_thresholdParam.TabPages.Remove(tbc_thresholdParam.SelectedTab);
            
        }

       
    }
}
