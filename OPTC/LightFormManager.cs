using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OPTC
{
    public partial class LightFormManager : Form
    {
        public LightFormManager(LightControlerManager lightControlerManager)
        {
            InitializeComponent();
            LightControlerManager = lightControlerManager;
            Init();
        }

        LightControlerManager LightControlerManager;

        List<OPTCForm> LightControlForms = new List<OPTCForm>();

        public void Init()
        {
            List<OPTController> opts = LightControlerManager.GetLightControl();
            LightControlForms.Clear();
            tbc_lightForms.TabPages.Clear();

            foreach (OPTController item in opts)
            {
                TabPage tbpLight = new TabPage(item.Name);

                OPTCForm OPTCForm = new OPTC.OPTCForm(item);
                OPTCForm.FormBorderStyle = FormBorderStyle.None;
                OPTCForm.Dock = DockStyle.Fill;
                OPTCForm.TopLevel = false;
                OPTCForm.Show();
                LightControlForms.Add(OPTCForm);
                tbpLight.Controls.Add(OPTCForm);
                tbc_lightForms.TabPages.Add(tbpLight);
            }

        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            string mes;
            OPTController oPTController = null; ;
            if (LightControlerManager.AddNewLightControl(txt_newlightControl.Text.Trim(), out oPTController, out mes))
            {
                TabPage tbpLight = new TabPage(txt_newlightControl.Text.Trim());

                OPTCForm OPTCForm = new OPTC.OPTCForm(oPTController);
                OPTCForm.FormBorderStyle = FormBorderStyle.None;
                OPTCForm.Dock = DockStyle.Fill;
                OPTCForm.TopLevel = false;
                OPTCForm.Show();
                LightControlForms.Add(OPTCForm);
                tbpLight.Controls.Add(OPTCForm);
                tbc_lightForms.TabPages.Add(tbpLight);
            }
            else
            {
                MessageBox.Show(mes);
            }
        }

        private void btn_del_Click(object sender, EventArgs e)
        {
            if (tbc_lightForms.SelectedTab != null)
            {
                TabPage tabPage = tbc_lightForms.SelectedTab;
                if (DialogResult.Yes == MessageBox.Show("是否删除光控" + tabPage.Text + "??", "tips", MessageBoxButtons.YesNo))
                { 
                    string mes;
                    if (LightControlerManager.RemoveLightControl(tabPage.Text,out mes))
                    {
                        OPTCForm oPTCForm = LightControlForms.FirstOrDefault(s => s.FormName == tabPage.Text);

                        if (oPTCForm!=null)
                        {
                            LightControlForms.Remove(oPTCForm);
                            oPTCForm.Dispose();
                        }

                        tabPage.Dispose();
                        tbc_lightForms.TabPages.Remove(tabPage);
                      
                    }
                    else
                    {
                        MessageBox.Show(mes);
                    }
                }
            }
        }

        public void RecipeChange(OPTController oPTController)
        {
            TabPage tabPage = tbc_lightForms.TabPages.Cast<TabPage>().FirstOrDefault(s => s.Text == oPTController.Name);
            if (tabPage!=null)
            {
                if (tabPage.Controls.Count>0)
                {
                    OPTCForm oPTCForm = tabPage.Controls[0] as OPTCForm;
                    oPTCForm.RecipeChange(oPTController.lightGroupParams);
                    oPTCForm.Refresh();
                }
            }
        }

        public OPTCForm GetLightControlForm(string name)
        {
            return LightControlForms.FirstOrDefault(s => s.FormName == name);
        }
    }
}
