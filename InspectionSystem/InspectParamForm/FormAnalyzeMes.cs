using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InspectionSystem
{
    public partial class FormAnalyzeMes : UserControl
    {
        public FormAnalyzeMes(InspectMeths.JudgeParam judgeParam,Array source)
        {
            InitializeComponent();
            if (source!=null)
            {
                cbx_analyzeType.DataSource = source;

                //cbx_judgeAndOrType.DataSource = Enum.GetValues(typeof(JudgeAndOrType));
            }
            cbx_judgeAndOrType.DataSource = Enum.GetValues(typeof(JudgeAndOrType));
      
            cbx_analyzeType.DataBindings.Add(new Binding("SelectedIndex", judgeParam, "AnalyzeType"));
            txt_describe.DataBindings.Add(new Binding("Text", judgeParam, "JudgeShowMes"));
            txt_classFlag.DataBindings.Add(new Binding("Text", judgeParam, "ClassFlag"));
            cbx_judgeAndOrType.DataBindings.Add(new Binding("SelectedIndex", judgeParam, "mJudgeAndOrType"));

        }
    }
}
