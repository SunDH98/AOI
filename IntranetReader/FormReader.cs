using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IntranetReader
{
    public partial class FormReader : Form
    {
        public FormReader()
        {
            InitializeComponent();
        }
        public FormReader(ReaderManager readerManager)
        {
            InitializeComponent();
            this.readerManager = readerManager;
            curReadFile = readerManager.readFiles;
            Init();

        }
        ReaderManager readerManager;
        ReadFile curReadFile;
        JudgeStandard curJudgeStandard;

        DataGridViewRow curRow;
        void Init()
        {

            cbx_recipe.DataSource = readerManager.GetRecipes();
            if (curReadFile != null)
            {
                ppg_ReadFileParam.SelectedObject = curReadFile.GetFileParam();
                if (curReadFile is IUseTcpConnect)
                {
                    IUseTcpConnect useTcpConnect = curReadFile as IUseTcpConnect;
                    this.tblp_paramCan.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
                    this.tblp_paramCan.RowCount++;
                    Button button = new Button();
                    button.Dock = DockStyle.Fill;
                    button.Text = "通讯配置";
                    button.Click += Button_Click_MesTcpConfig;
                    this.tblp_paramCan.Controls.Add(button, 0, this.tblp_paramCan.RowCount - 1);
                }
            }

            if (curReadFile != null)
            {
                ppg_ReadFileParam.SelectedObject = curReadFile.GetFileParam();
            }
            else
            {
                ppg_ReadFileParam.SelectedObject = null;
            }

            dataGridView_ReciptData.Columns.Clear();
            foreach (string item in readerManager.standardControl.RecipeStandrad.RecipeStandrads)
            {
                dataGridView_ReciptData.Columns.Add(item, item);
            }
            foreach (string[] item in readerManager.standardControl.RecipeStandrad.RecipeStandradItems)
            {
                dataGridView_ReciptData.Rows.Add(item);
            }
            for (int i = 0; i < dataGridView_ReciptData.Rows.Count - 1; i++)
            {
                dataGridView_ReciptData.Rows[i].HeaderCell.Value = readerManager.standardControl.RecipeStandrad.Recipe[i];
            }
            foreach (var item in readerManager.standardControl.judgeStandards)
            {
                cbx_controlType.Items.Add(item.Name);
            }
            foreach (var item in readerManager.standardControl.judgeStandards)
            {
                if (item.Use)
                {
                    cbx_controlType.SelectedItem = item.Name;
                    dtgv_Judge.DataSource = item.judgeStandardItems;
                }
            }
        }


        private void btn_ReadFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (DialogResult.OK == openFileDialog.ShowDialog())
            {
                string filePath = openFileDialog.FileName;
                List<string> data = new List<string>();
                string headTexts;
                string mes = "";
                curReadFile.ReadByFilePath(filePath,ref mes, out data, out headTexts);
                dtgv_fileData.Columns.Clear();
                string[] headText = headTexts.Split(curReadFile.GetFileParam().Decollator);
                foreach (string item in headText)
                {
                    DataGridViewTextBoxColumn dataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
                    dataGridViewTextBoxColumn.HeaderText = item;
                    dtgv_fileData.Columns.Add(dataGridViewTextBoxColumn);
                }
                foreach (var item in data)
                {
                    string[] datas = item.Split(',');
                    dtgv_fileData.Rows.Add(datas);
                }




            }
        }

        private void FormReader_Load(object sender, EventArgs e)
        {

        }

        private void btn_updateStandard_Click(object sender, EventArgs e)
        {
            dataGridView_ReciptData.Columns.Clear();
            for (int i = 0; i < dtgv_fileData.Columns.Count; i++)
            {
                DataGridViewTextBoxColumn dataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
                dataGridViewTextBoxColumn.HeaderText = dtgv_fileData.Columns[i].HeaderText;
                dataGridView_ReciptData.Columns.Add(dataGridViewTextBoxColumn);
            }
            foreach (string[] item in readerManager.standardControl.RecipeStandrad.RecipeStandradItems)
            {
                dataGridView_ReciptData.Rows.Add(item);
            }

        }

        private void btn_addControl_Click(object sender, EventArgs e)
        {
            DataGridViewRow dataGridViewRow = dataGridView_ReciptData.CurrentRow;
            if (dataGridView_ReciptData.CurrentRow != null && cbx_recipe.SelectedItem != null)
            {
                dataGridViewRow.HeaderCell.Value = cbx_recipe.SelectedItem.ToString();
            }
        }

        private void btn_saveStandard_Click(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < dataGridView_ReciptData.Rows.Count - 1; i++)
                {
                    if (dataGridView_ReciptData.Rows[i].HeaderCell.Value == null || dataGridView_ReciptData.Rows[i].HeaderCell.Value.ToString() == string.Empty)
                    {
                        MessageBox.Show("第" + (i + 1) + "行为设置配方，无法保存");
                        return;
                    }
                }


                readerManager.standardControl.RecipeStandrad.RecipeStandrads.Clear();
                for (int i = 0; i < dataGridView_ReciptData.Columns.Count; i++)
                {
                    readerManager.standardControl.RecipeStandrad.RecipeStandrads.Add(dataGridView_ReciptData.Columns[i].HeaderText);
                }
                readerManager.standardControl.RecipeStandrad.RecipeStandradItems.Clear();
                readerManager.standardControl.RecipeStandrad.Recipe.Clear();
                for (int i = 0; i < dataGridView_ReciptData.Rows.Count - 1; i++)
                {
                    string[] values = new string[dataGridView_ReciptData.Rows[i].Cells.Count];
                    for (int a = 0; a < dataGridView_ReciptData.Rows[i].Cells.Count; a++)
                    {
                        values[a] = dataGridView_ReciptData.Rows[i].Cells[a].Value == null ? "" : dataGridView_ReciptData.Rows[i].Cells[a].Value.ToString();
                    }
                    readerManager.standardControl.RecipeStandrad.RecipeStandradItems.Add(values);
                    readerManager.standardControl.RecipeStandrad.Recipe.Add(dataGridView_ReciptData.Rows[i].HeaderCell.Value.ToString());
                }
            }
            catch (Exception ex)
            {

            }

        }

        private void btn_removeCol_Click(object sender, EventArgs e)
        {
            if (dataGridView_ReciptData.SelectedCells != null)
            {
                int i = dataGridView_ReciptData.SelectedCells[0].ColumnIndex;
                dataGridView_ReciptData.Columns.RemoveAt(i);
            }
    
        }

        private void cbx_controlType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_controlType.SelectedIndex != -1)
            {
                foreach (var item in readerManager.standardControl.judgeStandards)
                {
                    if (item.Name == cbx_controlType.SelectedItem.ToString())
                    {
                        item.Use = true;
                        dtgv_Judge.DataSource = item.judgeStandardItems;
                        curJudgeStandard = item;
                    }
                    else
                    {
                        item.Use = false;
                    }    
                }
            }
            else
            {
                dtgv_Judge.DataSource = null;
            }
        }

        private void btn_addControl_Click_1(object sender, EventArgs e)
        {
            if (txt_ControlName.Text != string.Empty)
            {
                foreach (var item in readerManager.standardControl.judgeStandards)
                {
                    if (item.Name== txt_ControlName.Text)
                    {
                        MessageBox.Show("存在同名卡控方式");
                        return;
                    }
                }
                readerManager.standardControl.judgeStandards.Add(new JudgeStandard(txt_ControlName.Text));
                cbx_controlType.Items.Add(txt_ControlName.Text);

            }
        }

        private void btn_delControl_Click(object sender, EventArgs e)
        {
            if (cbx_controlType.SelectedIndex!=-1)
            {
                readerManager.standardControl.judgeStandards.RemoveAt(cbx_controlType.SelectedIndex);
                cbx_controlType.Items.RemoveAt(cbx_controlType.SelectedIndex);
                cbx_controlType.SelectedIndex = -1;
            }
        }

        private void btn_addCotrolItem_Click(object sender, EventArgs e)
        {
            curJudgeStandard.judgeStandardItems.Add(new JudgeStandard.JudgeStandardItem());
        }

        private void btn_delControlItem_Click(object sender, EventArgs e)
        {
            DataGridViewRow dataGridViewRow = dtgv_Judge.CurrentRow;
            if (dataGridViewRow!=null)
            {
                curJudgeStandard.judgeStandardItems.RemoveAt(dataGridViewRow.Index);
            }
        }

        private void btn_testFindRecipe_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (DialogResult.OK == openFileDialog.ShowDialog())
            {
                string filePath = openFileDialog.FileName;
                List<string> data = new List<string>();
                List<string> recipes = new List<string>();
                string mes="";
                if (readerManager.ReadFileDataByFile(filePath, out data, out recipes, out mes))
                {
                    MessageBox.Show(mes + "\r\n");
                    mes = "";
                    foreach (string item in data)
                    {
                        mes += item + "\r\n";
                    }
                    MessageBox.Show(mes + "\r\n");
                    mes = "";
                    foreach (string item in recipes)
                    {
                        mes += item + "\r\n";
                    }
                    MessageBox.Show(mes + "\r\n");
                }
                else
                {
                    MessageBox.Show("失败\r\n" + mes);
                }
            }
        }

        private void btn_delRow_Click(object sender, EventArgs e)
        {
            if (dataGridView_ReciptData.SelectedCells != null)
            {
                int i = dataGridView_ReciptData.SelectedCells[0].RowIndex;
                dataGridView_ReciptData.Rows.RemoveAt(i);
            }
        }
        private void Button_Click_MesTcpConfig(object sender, EventArgs e)
        {
            if (curReadFile != null)
            {
                if (curReadFile is IUseTcpConnect)
                {
                    IUseTcpConnect useTcpConnect = curReadFile as IUseTcpConnect;
                    MesTCP form = new MesTCP(useTcpConnect.GetMesTcpObj());
                    form.ShowDialog();
                }
            }
        }
    }
}
