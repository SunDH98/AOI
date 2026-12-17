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
    public partial class FormMinMaxParam : UserControl
    {
        public FormMinMaxParam(InspectMeths.ThresholdParam thresholdParam)
        {
            InitializeComponent();
            ThresholdParam = thresholdParam;
            Init();
        }
        InspectMeths.ThresholdParam ThresholdParam;
        DataGridViewRow selectRow;
    
        void Init()
        {
            dtgv_thresholdParam.AutoGenerateColumns = false;
            DataGridViewComboBoxColumn dataGridViewComboBoxColumn1 = new DataGridViewComboBoxColumn();
            dataGridViewComboBoxColumn1.Name = "col_imageType";
            dataGridViewComboBoxColumn1.DataSource = Enum.GetValues(typeof(ImageType));
            dataGridViewComboBoxColumn1.ValueType = typeof(ImageType);
            dataGridViewComboBoxColumn1.DataPropertyName = "ImgType";
            dataGridViewComboBoxColumn1.HeaderText = "类型";
            dataGridViewComboBoxColumn1.Width = 70;
            dtgv_thresholdParam.Columns.Insert(0, dataGridViewComboBoxColumn1);

            //DataGridViewComboBoxColumn dataGridViewComboBoxColumn1 = new DataGridViewComboBoxColumn();
            //dataGridViewComboBoxColumn1.Name = "col_name";
            //dataGridViewComboBoxColumn1.DataSource = Enum.GetValues(typeof(MethImageType));
            //dataGridViewComboBoxColumn1.ValueType = typeof(MethImageType);
            //dataGridViewComboBoxColumn1.DataPropertyName = "Name";
            //dataGridViewComboBoxColumn1.HeaderText = "类型";
            //dataGridViewComboBoxColumn1.Width = 70;
            //dtgv_thresholdParam.Columns.Insert(0, dataGridViewComboBoxColumn1);

            DataGridViewComboBoxColumn dataGridViewComboBoxColumn = new DataGridViewComboBoxColumn();
            dataGridViewComboBoxColumn.Name = "col_polarity";
            dataGridViewComboBoxColumn.DataSource = Enum.GetValues(typeof(PolarityType));
            dataGridViewComboBoxColumn.ValueType = typeof(PolarityType);
            dataGridViewComboBoxColumn.DataPropertyName = "Polarity";
            dataGridViewComboBoxColumn.HeaderText = "极性";
            dataGridViewComboBoxColumn.Width = 70;
            dtgv_thresholdParam.Columns.Add(dataGridViewComboBoxColumn);

        
         
            dtgv_thresholdParam.Rows.Clear();
            dtgv_thresholdParam.DataSource = ThresholdParam.thresGroupParams;

            ckb_useClip.Checked = ThresholdParam.UseClip;
            nud_clipHeight.Value = ThresholdParam.ClipHeight;
            nud_clipWidth.Value = ThresholdParam.ClipWidth;

            cbx_useResultDeal.Checked = ThresholdParam.UseResultDeal;

            cbx_filterBorderDefect.Checked = ThresholdParam.UseBorderDefectFilter;
            nud_borderArea.Value = ThresholdParam.BorderArea;
            nud_PassArea.Value = ThresholdParam.PassArea;
           
        }

     
        private void btn_addLimit_Click(object sender, EventArgs e)
        {
            ThresholdParam.thresGroupParams.Add(new InspectMeths.ThresGroupParam());
        }

        private void btn_delLimit_Click(object sender, EventArgs e)
        {
            selectRow = dtgv_thresholdParam.CurrentRow;
            if (selectRow!=null)
            {
                ThresholdParam.thresGroupParams.RemoveAt(selectRow.Index);
            }
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ckb_useClip_CheckedChanged(object sender, EventArgs e)
        {
            if (ckb_useClip.Checked)
            {
                ThresholdParam.UseClip = true;
            }
            else
            {
                ThresholdParam.UseClip = false;
            }
        }

        private void nud_clipWidth_ValueChanged(object sender, EventArgs e)
        {
            ThresholdParam.ClipWidth = Convert.ToInt32(nud_clipWidth.Value);
        }

        private void nud_clipHeight_ValueChanged(object sender, EventArgs e)
        {
            ThresholdParam.ClipHeight = Convert.ToInt32(nud_clipHeight.Value);
        }

        private void cbx_useResultDeal_CheckedChanged(object sender, EventArgs e)
        {
            ThresholdParam.UseResultDeal = cbx_useResultDeal.Checked;
        }

        private void cbx_filterBorderDefect_CheckedChanged(object sender, EventArgs e)
        {
            ThresholdParam.UseBorderDefectFilter = cbx_filterBorderDefect.Checked;
        }

        private void nud_borderArea_ValueChanged(object sender, EventArgs e)
        {
            ThresholdParam.BorderArea = Convert.ToInt32(nud_borderArea.Value);
        }

        private void nud_PassArea_ValueChanged(object sender, EventArgs e)
        {
            ThresholdParam.PassArea = Convert.ToInt32(nud_PassArea.Value);
        }

        private void cbx_useGlobalAverageGray_CheckedChanged(object sender, EventArgs e)
        {
            ThresholdParam.UseGlobalAverageGray = cbx_useGlobalAverageGray.Checked;
        }
    }
}
