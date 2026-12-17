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
    public partial class FormItemsInspectParamSet : Form
    {
        public FormItemsInspectParamSet(VisionInspectItem inspectItem,VisionInspectPlat inspectPlat)
        {
            InitializeComponent();
            this.Text = inspectItem.InspectItemName;
            this.globalInspectItem = inspectItem;
            this.globalInspectPlat = inspectPlat;
            Init();
        }
        VisionInspectItem globalInspectItem;
        VisionInspectPlat globalInspectPlat;
        public void Init()
        {
            tbc_inspectImg.TabPages.Clear();

            TabPage tbp_imgItem = new TabPage(globalInspectItem.InspectItemName);
            FormInspectParamSet formInspectParamSet = new FormInspectParamSet(globalInspectItem, globalInspectPlat);
            formInspectParamSet.A_UIrepint += Init;
            formInspectParamSet.Show();
            formInspectParamSet.Dock = DockStyle.Fill;
            tbp_imgItem.Controls.Add(formInspectParamSet);
            tbc_inspectImg.TabPages.Add(tbp_imgItem);

        }

        private void FormItemsInspectParamSet_FormClosed(object sender, FormClosedEventArgs e)
        {
            for (int i = 0; i < tbc_inspectImg.TabPages.Count; i++)
            {
                TabPage tabPage = tbc_inspectImg.TabPages[i];
                for (int a = 0; a < tbc_inspectImg.TabPages[i].Controls.Count; a++)
                {
                    tbc_inspectImg.TabPages[i].Controls[a].Dispose();
                }

                tbc_inspectImg.TabPages.Remove(tabPage);
                tabPage.Dispose();
            }
            this.Dispose();
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }
    }
}
