using HalconDotNet;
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
    public partial class FormMethDefectShow : UserControl
    {
        public FormMethDefectShow(List<DefectInfo> defectInfos)
        {
            InitializeComponent();
            this.defectInfos = defectInfos;
            Init();
        }
        List<DefectInfo> defectInfos;

        public Action<bool, HObject> GetDefectRegion;

        private void Init()
        {
            TreeView trv_defect = new TreeView();
            trv_defect.CheckBoxes = true;
         
            trv_defect.AfterCheck += Trv_defect_AfterCheck;
            trv_defect.NodeMouseDoubleClick += Trv_defect_NodeMouseDoubleClick;
            foreach (DefectInfo item in defectInfos)
            {
                trv_defect.Nodes.Add(item.Name);
            }
        }


        private void Trv_defect_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            //双击节点呼出子瑕疵区域
            TreeNode treeNode = (TreeNode)sender;
            DefectInfo defectInfo = defectInfos.Find(s => s.Name.Equals(treeNode.Text));
            if (defectInfo != null)
            {
                tbpl_defectCan.ColumnCount++;
                tbpl_defectCan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                FormMethDefectShow formMethDefectShow = new FormMethDefectShow(defectInfo.subDefectInfos);
                formMethDefectShow.Show();
                tbpl_defectCan.Controls.Add(formMethDefectShow, tbpl_defectCan.ColumnCount - 1, 0);
                formMethDefectShow.Dock = DockStyle.Fill;
            }
        }

        private void Trv_defect_AfterCheck(object sender, TreeViewEventArgs e)
        {
       
            TreeNode treeNode = (TreeNode)sender;
            DefectInfo defectInfo = defectInfos.Find(s => s.Name.Equals(treeNode.Text));
            if (defectInfo != null)
            {
                if (GetDefectRegion != null)
                {
                    if (treeNode.Checked)
                    {
                        GetDefectRegion(true, defectInfo.DefectRegion);
                    }
                    else
                    {
                        GetDefectRegion(false, defectInfo.DefectRegion);
                    }
                }
            }
          
        }
    }
}
