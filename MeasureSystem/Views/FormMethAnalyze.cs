using InspectionSystem.InspectMeths;
using MeasureSystem.Meths;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MeasureSystem.Views
{
    public partial class FormMethAnalyze : Form
    {
        public FormMethAnalyze(Models.MeasureItem measureItem)
        {
            InitializeComponent();
            _MeasureItem = measureItem;
            Init();
        }
        Models.MeasureItem _MeasureItem;

        public void Init()
        {
            TabPage tbp_meth;
            foreach (var item in _MeasureItem._MeasureMeths)
            {
                tbp_meth = new TabPage();
                tbp_meth.Text = item.GetBaseParam().MethName;

                if (item is IUnionMeasureAnalyzeJudge)
                {
                    FormMeasureMethAnalyzeParamSet form = new FormMeasureMethAnalyzeParamSet(item as IUnionMeasureAnalyzeJudge);
                    form.Dock = DockStyle.Fill;
                    form.Show();
                    tbp_meth.Controls.Add(form);
                }
                tbc_methAnalyzes.TabPages.Add(tbp_meth);
            }
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (_MeasureItem != null)
            {
                _MeasureItem.SaveParam();
            }
        }
    }
}
