using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace InspectionSystem
{
    public partial class FormShowTime : Form
    {
        public FormShowTime(List<InspectResult> outlineInspectItemResults)
        {
            InitializeComponent();
            this.outlineInspectItemResults = outlineInspectItemResults;
            Init();
        }

        List<InspectResult> outlineInspectItemResults;
        void Init()
        {
            try
            {
                tv_times.Nodes.Clear();
                tv_times.ExpandAll();
                foreach (var result in outlineInspectItemResults)
                {
                    TreeNode tn_img = new TreeNode(result.InspectItemName + ":" + result.InspectItemTime);
                    foreach (var item in result.InspectItemTimes)
                    {
                        TreeNode tn_item = new TreeNode(item.Name + ":" + item.Time);
                        foreach (var dietype in item.ColTimes)
                        {
                            TreeNode tn_dietype = new TreeNode(dietype.Name + ":" + dietype.Time);
                            foreach (var die in dietype.DieTime)
                            {
                                TreeNode tn_die = new TreeNode(die.Name + ":" + die.Time);
                                foreach (var regionTime in die.regionTime)
                                {
                                    TreeNode tn_region = new TreeNode(regionTime.Name + ":" + regionTime.Time);
                                    foreach (var methTime in regionTime.inspectMethTimes)
                                    {
                                        TreeNode tn_meth = new TreeNode(methTime.Name+":"+methTime.Time);
                                        tn_region.Nodes.Add(tn_meth);
                                    }
                                    tn_die.Nodes.Add(tn_region);
                                }
                                tn_dietype.Nodes.Add(tn_die);
                            }
                            tn_item.Nodes.Add(tn_dietype);
                        }
                        tn_img.Nodes.Add(tn_item);
                    }
                    tv_times.Nodes.Add(tn_img);
                }
              
            
            }
            catch (Exception ex)
            {

                throw;
            }
      
        }
    }
}
