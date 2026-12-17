/**
* 命名空间: OPTController__ExampleCSharp._2008
*
* 功 能： N/A
* 类 名： ModuleTrig
*
* Ver 变更日期 		负责人   变更内容
* ───────────────────────────────────
* V0.01 2021/2/1 14:36:41 		DingHw 初版
*
*/

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CSharp_OPTControllerAPI;

namespace OPTC
{
    public partial class ModuleTrig : UserControl
    {
        //模组号
        public int ModuleNo { set; get; } = 1;

        //可编程触发数据列表
        BindingList<SeqTableData> seqs = new BindingList<SeqTableData>();

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public BindingList<SeqTableData> Seqs {
            get
            {
                return seqs;
            }
            set
            {
                seqs = value;

                dataGridView_Data.DataSource = seqs;

                foreach (DataGridViewColumn item in dataGridView_Data.Columns)
                {
                    item.Width = (dataGridView_Data.Width - 40) / dataGridView_Data.Columns.Count;
                }
            }
        } 

        public OPTControllerAPI OPTController = null;

        public ModuleTrig()
        {
            InitializeComponent();
        }

        private void button_ADD_Click(object sender, EventArgs e)
        {
            Seqs.Add(new SeqTableData());

        }

        private void ModuleTrig_Load(object sender, EventArgs e)
        {

            dataGridView_Data.DataSource = Seqs;

            foreach (DataGridViewColumn item in dataGridView_Data.Columns)
            {
                item.Width = (dataGridView_Data.Width - 40) / dataGridView_Data.Columns.Count;
            }
        }

        private void button_DEL_Click(object sender, EventArgs e)
        {
            //DataGridViewRow selected= dataGridView_Data.SelectedRows[0];

            //if(selected!=null && dataGridView_Data.Rows.Contains(selected))
            //{

            //}

            int rowNo = dataGridView_Data.CurrentCell.RowIndex;

            Seqs.RemoveAt(rowNo);

        }

        private void button_Read_Click(object sender, EventArgs e)
        {
            int cout = 0;
            OPTController.ReadStepCount(ModuleNo, ref cout);

            int SeqCont = 0;
            int[] triggerSouce = new int[cout];
            int[] intensity = new int[cout * 4];
            int[] pulseWidth = new int[cout * 4];

            OPTController.ReadSeqTable(ModuleNo, ref SeqCont, triggerSouce, intensity, pulseWidth);


            Seqs.Clear();

            for (int i = 0; i < SeqCont; i++)
            {
                SeqTableData seq = new SeqTableData()
                {
                    TrgSrc = triggerSouce[i],
                    Int_CH1 = intensity[i * 4],
                    Int_CH2 = intensity[i * 4 + 1],
                    Int_CH3 = intensity[i * 4 + 2],
                    Int_CH4 = intensity[i * 4 + 3],

                    TrgWth_CH1 = pulseWidth[i * 4],
                    TrgWth_CH2 = pulseWidth[i * 4 + 1],
                    TrgWth_CH3 = pulseWidth[i * 4 + 2],
                    TrgWth_CH4 = pulseWidth[i * 4 + 3]

                };

                Seqs.Add(seq);
            }
        }

        private void button_Save_Click(object sender, EventArgs e)
        {
             int cout = Seqs.Count;
            //OPTController.ReadStepCount(ModuleNo, ref cout);

            int SeqCont = cout;
            int[] triggerSouce = new int[cout];
            int[] intensity = new int[cout * 4];
            int[] pulseWidth = new int[cout * 4];


            //写入数据
            for (int i = 0; i < Seqs.Count; i++)
            {
                triggerSouce[i] = Seqs[i].TrgSrc;
                intensity[i * 4] = Seqs[i].Int_CH1;
                intensity[i * 4 + 1] = Seqs[i].Int_CH2;
                intensity[i * 4 + 2] = Seqs[i].Int_CH3;
                intensity[i * 4 + 3] = Seqs[i].Int_CH4;


                pulseWidth[i * 4] = Seqs[i].TrgWth_CH1;
                pulseWidth[i * 4 + 1] = Seqs[i].TrgWth_CH2;
                pulseWidth[i * 4 + 2] = Seqs[i].TrgWth_CH3;
                pulseWidth[i * 4 + 3] = Seqs[i].TrgWth_CH4;

            }

            OPTController.SetSeqTable(ModuleNo, cout, triggerSouce, intensity, pulseWidth);
        }

        private void dataGridView_Data_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            e.Row.HeaderCell.Value = string.Format("{0}", e.Row.Index + 1);//显示表头
        }


        //数据验证
        private void dataGridView_Data_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            //如果是正整数
            if( IsInt( e.FormattedValue))
            {
                int num = int.Parse(e.FormattedValue.ToString());

                if(e.ColumnIndex==0)
                {
                    if (num > 4)
                    {
                        e.Cancel = true;
                        MessageBox.Show("触发源不能大于4，请重新输入");
                    }
                }
                else if(e.ColumnIndex==1 || e.ColumnIndex==3 || e.ColumnIndex==5 || e.ColumnIndex==7)
                {
                    if(num>255)
                    {
                        e.Cancel = true;
                        MessageBox.Show("亮度不能大于255，请重新输入");
                    }
                }
                else if (e.ColumnIndex == 2 || e.ColumnIndex == 4 || e.ColumnIndex == 6 || e.ColumnIndex == 8)
                {
                    if (num > 2000)
                    {
                        e.Cancel = true;
                        MessageBox.Show("曝光时间不能大于2000，请重新输入");
                    }
                }
            }
            else
            {
                e.Cancel = true;
                MessageBox.Show("数据格式不正确，请重新输入");
            }

        }


        public bool IsInt(object number)
        {
            if (IsNullOrEmpty(number))
            {
                return false;
            }
            return IsInt(number.ToString());
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        public static bool IsInt(string number)
        {
            if (string.IsNullOrEmpty(number))
            {
                return false;
            }
            int result = 0;
            return int.TryParse(number, out result);
        }

        public bool IsNullOrEmpty(object data)
        {
            return ((data == null) || (((data.GetType() == typeof(string)) && string.IsNullOrEmpty(data.ToString().Trim())) || (data.GetType() == typeof(DBNull))));
        }

        private void dataGridView_Data_Resize(object sender, EventArgs e)
        {
            foreach (DataGridViewColumn item in dataGridView_Data.Columns)
            {
                item.Width = (dataGridView_Data.Width - 40) / dataGridView_Data.Columns.Count;
            }
        }
    }
}
