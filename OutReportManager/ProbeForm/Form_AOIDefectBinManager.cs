using OutReportManager.ProbeFile;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OutReportManager.ProbeForm
{
    public partial class Form_AOIDefectBinManager : Form
    {
        public Form_AOIDefectBinManager(List<AOISpecialDefectBinSet> mAOISpecialDefectBinSets,List<string> methType,List<string> subMethTypes)
        {
            InitializeComponent();
            _MethTypes = new List<string>();
            foreach (var item in methType)
            {
                _MethTypes.Add(item);
            }

            if (subMethTypes!=null)
            {
                _MethTypes.AddRange(subMethTypes);
            }

            _AOISpecialDefectBinSetsOri = mAOISpecialDefectBinSets;
            foreach (var item in _AOISpecialDefectBinSetsOri)
            {
                Blist_AOISpecialDefectBinSets.Add(item);
            }
      
            dtgv_list.DataSource = Blist_AOISpecialDefectBinSets;

            cbx_aoiDefectItems.DataSource = _MethTypes.ToArray();
         
        }
        List<string> _MethTypes = new List<string>();
        List<string> _MethBins = new List<string>();
        List<AOISpecialDefectBinSet> _AOISpecialDefectBinSetsOri;
        BindingList<AOISpecialDefectBinSet> Blist_AOISpecialDefectBinSets=new BindingList<AOISpecialDefectBinSet>();
        private void cbx_aoiDefectItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_aoiDefectItems.SelectedIndex!=-1)
            {
                lbl_binValue.Text = _MethTypes[cbx_aoiDefectItems.SelectedIndex].Split("|&|".ToCharArray()).Last();
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (cbx_aoiDefectItems.SelectedIndex!=-1)
            {
                if (Blist_AOISpecialDefectBinSets.FirstOrDefault(s=>s.AOISpecialDefect == _MethTypes[cbx_aoiDefectItems.SelectedIndex])!=null)
                {
                    MessageBox.Show("列表中已存在相同AOIBin的数据，无法添加.Bin:" + _MethBins[cbx_aoiDefectItems.SelectedIndex]);
                    return;
                }

                AOISpecialDefectBinSet aOISpecialDefectBinSet = new AOISpecialDefectBinSet();
                aOISpecialDefectBinSet.DescriptionName = cbx_aoiDefectItems.SelectedItem.ToString();
                aOISpecialDefectBinSet.AOISpecialDefect = _MethTypes[cbx_aoiDefectItems.SelectedIndex].Split("|&|".ToCharArray()).Last();
            
            aOISpecialDefectBinSet.SpecialDefectBin = "99";
                Blist_AOISpecialDefectBinSets.Add(aOISpecialDefectBinSet);
            
            }
            else
            {
                MessageBox.Show("未选择需要定义的瑕疵名称");
            }
        }

        private void btn_del_Click(object sender, EventArgs e)
        {
            if (dtgv_list.SelectedRows.Count>0)
            {
                Blist_AOISpecialDefectBinSets.RemoveAt(dtgv_list.SelectedRows[0].Index);
            }
        }

        private void Form_AOIDefectBinManager_FormClosed(object sender, FormClosedEventArgs e)
        {
            _AOISpecialDefectBinSetsOri.Clear();
            foreach (var item in Blist_AOISpecialDefectBinSets)
            {
                _AOISpecialDefectBinSetsOri.Add(item);
            }
        }
    }
}
