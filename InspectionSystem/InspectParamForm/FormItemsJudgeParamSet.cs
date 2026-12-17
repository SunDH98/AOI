using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace InspectionSystem
{
    public partial class FormItemsJudgeParamSet : Form
    {
        public FormItemsJudgeParamSet(VisionInspectItem inspectItem,InspectPlatConfig platConfig)
        {
            InitializeComponent();
            this.Text = inspectItem.InspectItemName;
            this.globalInspectItem = inspectItem;
            PlatConfig = platConfig;
            Init();
        }
        InspectPlatConfig PlatConfig;
        VisionInspectItem globalInspectItem;

        public void Init()
        {
            tbc_inspectImg.TabPages.Clear();

            TabPage tbp_imgItem = new TabPage(globalInspectItem.InspectItemName);
            FormJudgeParamSet formJudgeParamSet = new FormJudgeParamSet(globalInspectItem, PlatConfig);
            formJudgeParamSet.Show();
            formJudgeParamSet.FormBorderStyle = FormBorderStyle.None;
            formJudgeParamSet.Dock = DockStyle.Fill;
            tbp_imgItem.Controls.Add(formJudgeParamSet);
            tbc_inspectImg.TabPages.Add(tbp_imgItem);

        }

        private void FormItemsJudgeParamSet_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Dispose();
        }
    }
}
