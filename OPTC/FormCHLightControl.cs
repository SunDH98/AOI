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
    public partial class FormCHLightControl : UserControl
    {
        public FormCHLightControl(OPTController oPTController)
        {
            InitializeComponent();
            optc = oPTController;
            Init();
        }
        OPTController optc;
        public void Init()
        {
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
                    optc.ReadLightValue(i,(i * chNum) + num + 1, ref value);
                    lightC.LightValue = value;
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
        }
    }
}
