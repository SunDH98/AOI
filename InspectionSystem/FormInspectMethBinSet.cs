using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InspectionSystem
{
    public partial class FormInspectMethBinSet : Form
    {
        public FormInspectMethBinSet(VisionInspectPlat plat)
        {
            InitializeComponent();
            inspectPlat = plat;
            Init();
        }
        VisionInspectPlat inspectPlat;

        public void Init()
        {
            List<string> meths = inspectPlat.GetInspectMethList();
            List<string> bins = inspectPlat.GetInspectMethBinList();

            if (meths.Count!=bins.Count)
            {
                MessageBox.Show("方法数目与Bin值数目对应不上:" + meths.Count + "||" + bins.Count);
                return;
            }


            for (int i = 0; i < meths.Count; i++)
            {
                dtgv_MethBinSet.Rows.Add(new object[] { meths[i], bins[i] });
            }
        

        }

        private void dtgv_MethBinSet_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            string methName = dtgv_MethBinSet.Rows[e.RowIndex].Cells["col_methType"].Value.ToString();
            string[] flagMes = methName.Split('&');
            VisionInspectItem item;
            inspectPlat.GetInspectItem(flagMes[0], out item);
            if (item != null)
            {
                VisionInspectDieType dietype = item.GetInspectDieType(flagMes[1]);
                if (dietype != null)
                {
                    VisionInspectDie die = dietype.GetDie(flagMes[2]);
                    if (die != null)
                    {
                        CartoonRegion region = die.GetRegionItem(flagMes[3]);
                        if (region != null)
                        {
                            if (flagMes[4].Contains("^"))
                            {
                                string Name = flagMes[4].Split('^').First();
                                string Type = flagMes[4].Split('^').Last();
                                InspectMeths.ICOTInspectMeth meth = region.GetInspectMethByName(Name);
                                if (meth is InspectMeths.IDeepDefectMeth)
                                {
                                    InspectMeths.IDeepDefectMeth deepDefectMeth = meth as InspectMeths.IDeepDefectMeth;
                                    List<InspectMeths.DefectClassifyType> defectClassifyTypes = deepDefectMeth.GetDefectType();
                                    InspectMeths.DefectClassifyType defectClassifyType = defectClassifyTypes.FirstOrDefault(s => s.DefectType == Type);
                                    if (defectClassifyType != null)
                                    {
                                        defectClassifyType.DefectOutBin = Convert.ToInt32(dtgv_MethBinSet.Rows[e.RowIndex].Cells["col_methBin"].Value);
                                    }
                                    else
                                    {
                                        MessageBox.Show("找不到当前选择子项检测方法" + flagMes[4]);
                                    }
                                }
                                if (meth != null)
                                {
                                    meth.GetBaseParam().MethNGBin = Convert.ToInt32(dtgv_MethBinSet.Rows[e.RowIndex].Cells["col_methBin"].Value);
                                }
                                else
                                {
                                    MessageBox.Show("找不到当前选择检测方法" + flagMes[4]);
                                }
                            }
                            else
                            {
                                InspectMeths.ICOTInspectMeth meth = region.GetInspectMethByName(flagMes[4]);
                                if (meth != null)
                                {
                                    meth.GetBaseParam().MethNGBin = Convert.ToInt32(dtgv_MethBinSet.Rows[e.RowIndex].Cells["col_methBin"].Value);
                                }
                                else
                                {
                                    MessageBox.Show("找不到当前选择检测方法" + flagMes[4]);
                                }
                            }
                           
                        }
                        else
                        {
                            MessageBox.Show("找不到当前选择区域" + flagMes[3]);
                        }
                    }
                    else
                    {
                        MessageBox.Show("找不到当前选择晶元" + flagMes[2]);
                    }
                }
                else
                {
                    MessageBox.Show("找不到当前选择晶元类型" + flagMes[1]);
                }

            }
            else
            {
                MessageBox.Show("找不到当前选择检测项" + flagMes[0]);
            }
        }

        private void dtgv_MethBinSet_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            string methName = dtgv_MethBinSet.Rows[e.RowIndex].Cells["col_methType"].Value.ToString();
            string[] flagMes = methName.Split('&');
            VisionInspectItem item;
            inspectPlat.GetInspectItem(flagMes[0], out item);
            if (item != null)
            {
                VisionInspectDieType dietype = item.GetInspectDieType(flagMes[1]);
                if (dietype!=null)
                {
                    VisionInspectDie die = dietype.GetDie(flagMes[2]);
                    if (die!=null)
                    {
                        CartoonRegion region = die.GetRegionItem(flagMes[3]);
                        if (region != null)
                        {

                            if (flagMes[4].Contains("$"))
                            {
                                string Name = flagMes[4].Split('$').First();
                                string Type = flagMes[4].Split('$').Last();
                                InspectMeths.ICOTInspectMeth meth = region.GetInspectMethByName(Name);
                                if (meth is InspectMeths.IDeepDefectMeth)
                                {
                                    InspectMeths.IDeepDefectMeth deepDefectMeth = meth as InspectMeths.IDeepDefectMeth;
                                    List<InspectMeths.DefectClassifyType> defectClassifyTypes = deepDefectMeth.GetDefectType();
                                    InspectMeths.DefectClassifyType defectClassifyType = defectClassifyTypes.FirstOrDefault(s => s.DefectType == Type);
                                    if (defectClassifyType != null)
                                    {
                                        defectClassifyType.DefectOutBin = Convert.ToInt32(dtgv_MethBinSet.Rows[e.RowIndex].Cells["col_methBin"].Value);
                                    }
                                    else
                                    {
                                        MessageBox.Show("找不到当前选择子项检测方法" + flagMes[4]);
                                    }
                                }
                                if (meth != null)
                                {
                                    meth.GetBaseParam().MethNGBin = Convert.ToInt32(dtgv_MethBinSet.Rows[e.RowIndex].Cells["col_methBin"].Value);
                                }
                                else
                                {
                                    MessageBox.Show("找不到当前选择检测方法" + flagMes[4]);
                                }
                            }
                            else
                            {
                                InspectMeths.ICOTInspectMeth meth = region.GetInspectMethByName(flagMes[4]);
                                if (meth != null)
                                {
                                    meth.GetBaseParam().MethNGBin = Convert.ToInt32(dtgv_MethBinSet.Rows[e.RowIndex].Cells["col_methBin"].Value);
                                }
                                else
                                {
                                    MessageBox.Show("找不到当前选择检测方法" + flagMes[4]);
                                }
                            }
                         
                        }
                        else
                        {
                            MessageBox.Show("找不到当前选择区域" + flagMes[3]);
                        }
                    }
                    else
                    {
                        MessageBox.Show("找不到当前选择晶元" + flagMes[2]);
                    }
                }
                else
                {
                    MessageBox.Show("找不到当前选择晶元类型" + flagMes[1]);
                }

            }
            else
            {
                MessageBox.Show("找不到当前选择检测项" + flagMes[0]);
            }
        }
    }
}
