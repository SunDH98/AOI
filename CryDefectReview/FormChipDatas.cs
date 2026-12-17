using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CryDefectReview
{
    public partial class FormChipDatas : Form
    {
        public FormChipDatas(ChipsMesCol chipMes, BindingList<DefectCategory> categorys)
        {
            InitializeComponent();

            lbl_oriAllNum.Text = chipMes.AllNum.ToString();
            lbl_oriOKNum.Text = chipMes.OKNum.ToString();
            lbl_oriNGNum.Text = chipMes.NGNum.ToString();
            lbl_oriRation.Text = chipMes.Ration.ToString();
            lbl_oriDefectNum.Text = chipMes.DefectNum.ToString();

            lbl_allNum.DataBindings.Add(new Binding("Text", chipMes, "AllNum"));
            lbl_okNum.DataBindings.Add(new Binding("Text", chipMes, "OKNum"));
            lbl_ngNum.DataBindings.Add(new Binding("Text", chipMes, "NGNum"));
            lbl_ration.DataBindings.Add(new Binding("Text", chipMes, "Ration"));
            lbl_defectNum.DataBindings.Add(new Binding("Text", chipMes, "DefectNum"));

            dtgv_binData.DataSource = chipMes.ChipsBinRecord;
            dtgv_defectData.DataSource = chipMes.ChipsDefectRecord;

            dtgv_binData.RowHeadersVisible = false;
            dtgv_defectData.RowHeadersVisible = false;

            dtgv_binData.Columns["Bin"].Width = 80;
            dtgv_binData.Columns["Num"].Width = 80;
            dtgv_binData.Columns["Ration"].Width = 80;

            dtgv_defectData.Columns["Name"].Width = 80;
            dtgv_defectData.Columns["Num"].Width = 80;
            dtgv_defectData.Columns["Ration"].Width = 80;
            DefectCategorys = categorys;
        }
        BindingList<DefectCategory> DefectCategorys;
        private void dtgv_defectData_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex != -1)
            {
                DataGridView view = sender as DataGridView;

                if (dtgv_defectData.Columns[e.ColumnIndex].Name == "Name")
                {
                    if (e.RowIndex != -1)
                    {
                        DefectCategory cate= DefectCategorys.FirstOrDefault(s => s.DefectName.Equals(dtgv_defectData.Rows[e.RowIndex].Cells[e.ColumnIndex].Value));
                        if (cate!=null)
                        {
                            dtgv_defectData.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.BackColor = cate.DefectColor;
                        }

                    }
                }
            }
        }

        private void dtgv_binData_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex != -1)
            {
                DataGridView view = sender as DataGridView;

                if (dtgv_binData.Columns[e.ColumnIndex].Name == "Bin")
                {
                    if (e.RowIndex != -1)
                    {
                        DefectCategory cate = DefectCategorys.FirstOrDefault(s => s.Bin.Equals(dtgv_binData.Rows[e.RowIndex].Cells[e.ColumnIndex].Value));
                        if (cate != null)
                        {
                            dtgv_binData.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.BackColor = cate.DefectColor;
                        }
                    }
                }
            }
        }

        public void SetDtgvList(BindingList<ChipBinRecord> L_bin,BindingList<ChipDefectRecord> L_defect)
        {
            dtgv_binData.DataSource = null;
            dtgv_binData.DataSource = L_bin;
            dtgv_defectData.DataSource = null;
            dtgv_defectData.DataSource = L_defect;
        }
        public void RegisterDtgvList()
        {
            dtgv_binData.DataSource = null;
            dtgv_defectData.DataSource = null;
        }
    }
}
