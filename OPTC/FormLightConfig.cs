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
    public partial class FormLightConfig : UserControl
    {
        public FormLightConfig(LightConfig lightConfig, List<string> CHDescribe)
        {
            InitializeComponent();
            this.LightConfig = lightConfig;
            this.CHDescribe = CHDescribe;
            lightName = lightConfig.LightName;
            Init();
        }

        LightConfig LightConfig;
        string lightName;
        List<string> CHDescribe;
        void Init()
        {
            nud_triggerSouce.Value = LightConfig.TriggerSouce;
            dtgv_lights.Rows.Clear();

            for (int i = 0; i < LightConfig.modelParams.Count; i++)
            {
                for (int a = 0; a < LightConfig.modelParams[i].CHNum; a++)
                {
                    int index = (i * LightConfig.CHNum) + a + 1;
                    string descr = "";
                    if (CHDescribe.Count > i * LightConfig.modelParams[i].CHNum + a)
                    {
                        descr = CHDescribe[i * LightConfig.modelParams[i].CHNum + a];
                    }

                    dtgv_lights.Rows.Add(new object[] { "CH" + (index).ToString(), LightConfig.modelParams[i].LightValue[a], LightConfig.modelParams[i].LightTime[a], descr });
                }
            }
        }
        
        public List<string> UpdateParam()
        {
            LightConfig.TriggerSouce = Convert.ToInt32(nud_triggerSouce.Value);
            List<string> decribe = new List<string>();
            for (int i = 0; i < LightConfig.ModelNum; i++)
            {
                for (int a = 0; a < LightConfig.CHNum; a++)
                {
                    LightConfig.modelParams[i].LightValue[a] = Convert.ToInt32(dtgv_lights.Rows[(i * LightConfig.CHNum) + a].Cells["colValue"].Value);
                    LightConfig.modelParams[i].LightTime[a] = Convert.ToInt32(dtgv_lights.Rows[(i * LightConfig.CHNum) + a].Cells["colTime"].Value);
                    LightConfig.modelParams[i].CHDescribe[a] = dtgv_lights.Rows[(i * LightConfig.CHNum) + a].Cells["colDescribe"].Value.ToString();
                    decribe.Add(dtgv_lights.Rows[(i * LightConfig.CHNum) + a].Cells["colDescribe"].Value.ToString());
                }
            }
            LightConfig.LightName = lightName;
            return decribe;
        }

        private void btn_modifyName_Click(object sender, EventArgs e)
        {
            if (txt_newName.Text.Trim()!=string.Empty)
            {
                lightName = txt_newName.Text.Trim();
                TabPage tabPage = (TabPage)this.Parent;
                tabPage.Text = txt_newName.Text.Trim(); 
            }
        }

        private void nud_triggerSouce_ValueChanged(object sender, EventArgs e)
        {
            LightConfig.TriggerSouce = (int)nud_triggerSouce.Value;
        }
    }
}
