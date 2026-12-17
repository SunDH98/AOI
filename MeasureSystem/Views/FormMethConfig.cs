using InspectionSystem.MatchMeths;
using License;
using LogNetD;
using MeasureSystem.Enums;
using MeasureSystem.Meths;
using MeasureSystem.Models;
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
    public partial class FormMethConfig : Form
    {
        public FormMethConfig(MeasurePlat measurePlat,MeasureItem measureItem)
        {
            InitializeComponent();
            _MeasurePlat = measurePlat;
            _MeasureItem = measureItem;
            Init();
        }
        MeasureItem _MeasureItem;
        MeasurePlat _MeasurePlat;
        Action _SaveParam;
        MatchItem _MatchItem;


        public void Init()
        {
            string[] name =Enum.GetNames(typeof(MeasureMethType));
            cbx_methType.DataSource = name;
            foreach (MatchItem item in _MeasurePlat.globalMatchMeths)
            {
                cbx_matchFollow.Items.Add(item.Name);
            }
            cbx_matchFollow.SelectedItem = _MeasureItem._ItemParam.FollowMatchName;
            _MeasurePlat.GetMatchItem(_MeasureItem._ItemParam.FollowMatchName, out _MatchItem);
            if (_MatchItem!=null)
            {
                lbx_meths.Items.Clear();
                lbx_meths.DisplayMember = "DisplayName";
                foreach (var item in _MeasureItem._MeasureMeths)
                {
                    MethViews.IMethForm methForm = item.GetMethForm(_MatchItem);
                    _SaveParam += methForm.SaveParam;
                    lbx_meths.Items.Add(methForm);
                }
            }
            else
            {
                MessageBox.Show("未找到对应定位项！" + _MeasureItem._ItemParam.FollowMatchName);
            }
        
        }

        private void lbx_meths_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbx_meths.SelectedIndex != -1)
            {
                gbx_defectForm.Controls.Clear();
                gbx_defectForm.Controls.Add((Form)lbx_meths.SelectedItem);
            }
        }

        private void FormMethConfig_FormClosed(object sender, FormClosedEventArgs e)
        {
            foreach (var item in lbx_meths.Items.OfType<Form>())
            {
                item.Dispose();
            }
            lbx_meths.Items.Clear();
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (_SaveParam != null)
            {
                _SaveParam();
                _MeasureItem._ItemParam.FollowMatchName = cbx_matchFollow.SelectedItem.ToString();
                _MeasureItem.SaveParam();
                MessageBox.Show("参数保存完成");
            }
        }

        private void btn_addMeth_Click(object sender, EventArgs e)
        {
            if (txt_methName.Text != string.Empty)
            {
                IMeasureMeth measureMeth = _MeasureItem._MeasureMeths.FirstOrDefault(s => s.GetBaseParam().MethName == txt_methName.Text);
                if (measureMeth == null)
                {
                    if (cbx_methType.SelectedIndex!=-1)
                    {
                        if (_MeasureItem.AddNewInspectMeth((MeasureMethType)Enum.Parse(typeof(MeasureMethType), cbx_methType.SelectedItem.ToString()), txt_methName.Text))
                        {
                            IMeasureMeth measureMeth1 = _MeasureItem._MeasureMeths.LastOrDefault();
                             MethViews.IMethForm methForm = measureMeth1.GetMethForm(_MatchItem);
                            _SaveParam += methForm.SaveParam;
                            lbx_meths.Items.Add(methForm);
                        } 
                    }
                    else
                    {
                        MessageBox.Show("未选择方法类型");
                    }
                }
                else
                {
                    MessageBox.Show("方法存在同名项");
                }
            }
            else
            {
                MessageBox.Show("方法名不能为空");
            }
        }

        private void btn_delMeth_Click(object sender, EventArgs e)
        {
            if (lbx_meths.SelectedIndex!=-1)
            {
                _MeasureItem.DelInspectMeth(lbx_meths.SelectedIndex);
                lbx_meths.Items.OfType<Form>().ToList()[lbx_meths.SelectedIndex].Dispose();
                lbx_meths.Items.RemoveAt(lbx_meths.SelectedIndex);
            }
        }
    }
}
