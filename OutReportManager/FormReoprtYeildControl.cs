using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OutReportManager
{
    public partial class FormReoprtYeildControl : UserControl
    {
        public FormReoprtYeildControl()
        {
            InitializeComponent();
            Init();
        }
        OutResultFileHelperParam outReportHelperParam;

        public void Init()
        {
            int locaX = 20;
            int locaY = 30;
            int index = 0;

            foreach (var item in outReportHelperParam.reports)
            {
                if (item.reportParam.isYeildControl)
                {
                    TabPage tbp_reportYeild = new TabPage(item.ReportNameComponent);
                    FormYeildControl formYeildControl = new FormYeildControl(item.reportParam.yieldControl, item.reportDataCols);
                    formYeildControl.Dock = DockStyle.Fill;
                    tbp_reportYeild.Controls.Add(formYeildControl);
                    formYeildControl.Show();
                    tbc_reportYeildControl.TabPages.Add(tbp_reportYeild);
                }
                TabPage tbp_reportStattistic = new TabPage(item.ReportNameComponent);
                FormStatisticControl formStatisticControl = new FormStatisticControl(item.reportParam.statisticControl, item.reportDataCols);
                formStatisticControl.Dock = DockStyle.Fill;
                tbp_reportStattistic.Controls.Add(formStatisticControl);
                formStatisticControl.Show();
                tabControl_Statistic.TabPages.Add(tbp_reportStattistic); 

                CheckBox radioButton = new CheckBox();
                radioButton.Size = new Size(gbx_yeildReport.Width, 30);
                radioButton.Text = item.ReportNameComponent;
                radioButton.Location = new Point(locaX, locaY + locaY * index);
                radioButton.Checked = item.reportParam.isYeildControl;
                radioButton.CheckedChanged += valueChange;

                gbx_yeildReport.Controls.Add(radioButton);
                index++;

            }
        }
        private void valueChange(object sender, EventArgs e)
        {
            CheckBox radioButton = (CheckBox)sender;
            foreach (var item in outReportHelperParam.reports)
            {
                if (item.ReportNameComponent == radioButton.Text)
                {
                    item.reportParam.isYeildControl = radioButton.Checked;
                }
            }

        }
    }
}
