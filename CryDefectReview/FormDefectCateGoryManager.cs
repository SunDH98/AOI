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
    public partial class FormDefectCateGoryManager : Form
    {
        public DataGridViewTextBoxEditingControl editEvent;

        DataGridViewRow selectRow;
        public FormDefectCateGoryManager(CryDefectReviewHelperParam cryDefectReviewHelperParam)
        {
            InitializeComponent();
            DefectCategorys = cryDefectReviewHelperParam.DefectCategorys;
            dtgv_defectCategorys.DataSource = cryDefectReviewHelperParam.DefectCategorys;

            DataGridViewButtonColumn btn_col = new DataGridViewButtonColumn();
            btn_col.HeaderText = "颜色";
            btn_col.Name = "DefectColor";
            btn_col.UseColumnTextForButtonValue = true;
            btn_col.FlatStyle = FlatStyle.Popup;
            dtgv_defectCategorys.Columns.Add(btn_col);

            dtgv_defectCategorys.EditingControlShowing += Dtgv_defectCategorys_EditingControlShowing;
            ppgt_param.SelectedObject = cryDefectReviewHelperParam;

        }

        private void Dtgv_defectCategorys_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is DataGridViewTextBoxEditingControl)
            {
                editEvent = (DataGridViewTextBoxEditingControl)e.Control;
                editEvent.KeyDown -= new KeyEventHandler(EditEvent_KeyPress);
                editEvent.KeyDown += new KeyEventHandler(EditEvent_KeyPress);
                selectRow = dtgv_defectCategorys.CurrentRow;
            }

        }

        private void EditEvent_KeyPress(object sender, KeyEventArgs e)
       {
            if (dtgv_defectCategorys.CurrentCell.ColumnIndex==dtgv_defectCategorys.Columns["KeyValue"].Index)
            {
                if (selectRow != null)
                {
                    DefectCategorys[selectRow.Index].KeyValue = e.KeyData;
                    dtgv_defectCategorys.Update();
                }
            }
        }

        BindingList<DefectCategory> DefectCategorys;

        private void btn_add_Click(object sender, EventArgs e)
        {
            DefectCategorys.Add(new DefectCategory());
        }

        private void btn_del_Click(object sender, EventArgs e)
        {
            if (dtgv_defectCategorys.SelectedRows.Count > 0)
            {
                for (int i = 0; i < dtgv_defectCategorys.SelectedRows.Count; i++)
                {
                    DefectCategorys.RemoveAt(dtgv_defectCategorys.SelectedRows[i].Index);
                }
            }
        }

     

        private void dtgv_defectCategorys_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex!=-1)
            {
                DataGridView view = sender as DataGridView;

                if (view.Columns[e.ColumnIndex].HeaderText == "颜色")
                {
                    if (e.RowIndex!=-1)
                    {
                        if (DefectCategorys.Count> e.RowIndex)
                        {
                            view.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.BackColor = DefectCategorys[e.RowIndex].DefectColor;
                        }
                     
                    }
                }
            }
        

        }

        private void dtgv_defectCategorys_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView view = sender as DataGridView;
            if (e.RowIndex != -1)
            {
                if (view.CurrentCell.ColumnIndex == view.Rows[e.RowIndex].Cells["DefectColor"].ColumnIndex)
                {

                    ColorDialog ColorForm = new ColorDialog();
                    if (ColorForm.ShowDialog() == DialogResult.OK)
                    {
                        Color GetColor = ColorForm.Color;
                        //GetColor就是用户选择的颜色，接下来就可以使用该颜色了
                        DefectCategorys[e.RowIndex].DefectColor = GetColor;
                        view.Rows[e.RowIndex].Cells["DefectColor"].Style.BackColor = GetColor;
                        view.Rows[e.RowIndex].Cells["DefectColor"].ToolTipText = GetColor.Name;
                    }

                }
           
            }
        }

        private void dtgv_defectCategorys_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            DataGridView view = sender as DataGridView;
            if (e.RowIndex != -1)
            {
                
                

                
            }
        }

       
    }
}
