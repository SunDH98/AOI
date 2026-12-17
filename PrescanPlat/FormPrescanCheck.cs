using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PrescanPlat
{
    public partial class FormPrescanCheck : Form
    {
        public FormPrescanCheck()
        {
            InitializeComponent();
        }

        ShotLocaMes globalLocaMes;
        List<PublicFuctionMeth.ScanShotPoint> globalPoints;
        HObject globalImage;
        FindWaferMeth globalFindWaferMeth;
        List<FindWaferData> globalFindWaferData;
        HObject SelectDefectRegion = new HObject();
        PrescanParam _PrescanParam;
        public void UpdataData(PrescanParam prescanParam, FindWaferMeth findWaferMeth,ShotLocaMes locaMes, List<PublicFuctionMeth.ScanShotPoint> points)
        {
            globalFindWaferMeth = findWaferMeth;

            ppgt_param.SelectedObject = findWaferMeth.param;
            _PrescanParam = prescanParam;
            globalLocaMes = locaMes;
            globalPoints = points;
            lbx_showPoint.DataSource = null;
            lbx_showPoint.DataSource = points;

            if (System.IO.File.Exists(globalLocaMes.SavePreScanImage))
            {
                HOperatorSet.ReadImage(out globalImage, globalLocaMes.SavePreScanImage);
                hWindow_main.DispImage(globalImage);
            }
        }


        private void btn_showAll_Click(object sender, EventArgs e)
        {
            hWindow_main.ClearROI();
            HObject coverRegion, emptyRegion;
            globalLocaMes.ManagerShotPointsRegion(globalPoints, out coverRegion, out emptyRegion);

            hWindow_main.DispObj(coverRegion, Color.Green);
            hWindow_main.DispObj(emptyRegion, Color.Red);
            coverRegion.Dispose();
            emptyRegion.Dispose();

        }

        private void btn_show_Click(object sender, EventArgs e)
        {
            hWindow_main.ClearROI();
            HObject coverRegion, emptyRegion;
            globalLocaMes.ManagerShotPointsRegion(globalPoints, out coverRegion, out emptyRegion);

            hWindow_main.DispObj(coverRegion, Color.Green);

            coverRegion.Dispose();
            emptyRegion.Dispose();
        }

        private void lbx_showPoint_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbx_showPoint.SelectedIndex != -1)
            {
                hWindow_main.ClearROI();
                HObject coverRegion = new HObject(), emptyRegion = new HObject();
                if (cbx_showCameraArea.Checked)
                {
                    coverRegion.Dispose();
                    globalLocaMes.ManagerShotPointsRegion(globalPoints[lbx_showPoint.SelectedIndex], out coverRegion);

                }
                else
                {
                    coverRegion.Dispose();emptyRegion.Dispose();
                    globalLocaMes.ManagerShotPointsRegion(new List<PublicFuctionMeth.ScanShotPoint>() { globalPoints[lbx_showPoint.SelectedIndex] }, out coverRegion, out emptyRegion);
                }

                hWindow_main.DispObj(coverRegion, Color.Green);
                hWindow_main.DispObj(emptyRegion, Color.Red);

               

                coverRegion.Dispose();
                emptyRegion.Dispose();
            }
        }

        private void btn_test_Click(object sender, EventArgs e)
        {
            List<FindWaferData> findWaferDatas = new List<FindWaferData>();
            globalFindWaferMeth.Work(globalImage, ref globalLocaMes, out findWaferDatas);

            tvw_Data.Nodes.Clear();
            foreach (var defect in findWaferDatas)
            {
                TreeNode treeNode = new TreeNode(defect.Name);
                tvw_Data.Nodes.Add(treeNode);
            }
            if (globalFindWaferData != null)
            {
                foreach (var item in globalFindWaferData)
                {
                    if (item.Region != null)
                    {
                        item.Region.Dispose();
                    }
                }
                globalFindWaferData.Clear();
            }

            globalFindWaferData = findWaferDatas;
        }

        private void tvw_Data_AfterCheck(object sender, TreeViewEventArgs e)
        {
            TreeView treeView = (TreeView)sender;
            TreeNode treeNode = e.Node;

            TreeNode parent_node = treeNode.Parent;
            if (parent_node == null)
            {
                ShowFirstDefectRegion(treeView);
            }
        }

        private void ShowFirstDefectRegion(TreeView parent_node)
        {
            HOperatorSet.GenEmptyObj(out SelectDefectRegion);
            HTuple num;
            HObject selectRegion = new HObject();
            selectRegion.GenEmptyObj();
            hWindow_main.ClearROI();

            for (int i = 0; i < parent_node.Nodes.Count; i++)
            {
                if (parent_node.Nodes[i].Checked)
                {
                    FindWaferData defect = globalFindWaferData.Find(s => s.Name.Equals(parent_node.Nodes[i].Text));
                    if (defect.Region != null)
                    {
                        HTuple s = defect.Region.GetObjClass();
                        if (s.Length > 0 && s == "xld_cont")
                        {
                            HOperatorSet.CountObj(defect.Region, out num);
                            for (int a = 0; a < num; a++)
                            {
                                HOperatorSet.SelectObj(defect.Region, out selectRegion, a + 1);
                                hWindow_main.DispObj(selectRegion);
                            }
                        }
                        else
                        {
                            HOperatorSet.Union2(SelectDefectRegion, defect.Region, out SelectDefectRegion);
                        }

                    }
                }
            }
            hWindow_main.DispObj(SelectDefectRegion);
        }

        private void btn_cal_Click(object sender, EventArgs e)
        {
            List<FindWaferData> findWaferDatas = new List<FindWaferData>();
            string mes = "";

            globalFindWaferMeth.Work(globalImage, ref globalLocaMes, out findWaferDatas);

            if (!globalLocaMes.CalShotPoints(globalPoints,out mes))
            {
                MessageBox.Show(mes);
                return;
            }
        

            HObject coverRegion, emptyRegion;
            globalLocaMes.ManagerShotPointsRegion(globalPoints, out coverRegion, out emptyRegion);

            hWindow_main.DispObj(coverRegion, Color.Green);
            hWindow_main.DispObj(emptyRegion, Color.Red);

            tvw_Data.Nodes.Clear();
            foreach (var defect in findWaferDatas)
            {
                TreeNode treeNode = new TreeNode(defect.Name);
                tvw_Data.Nodes.Add(treeNode);
            }
            if (globalFindWaferData != null)
            {
                foreach (var item in globalFindWaferData)
                {
                    if (item.Region != null)
                    {
                        item.Region.Dispose();
                    }
                }
                globalFindWaferData.Clear();
            }

            globalFindWaferData = findWaferDatas;
        }

        private void btn_saveParam_Click(object sender, EventArgs e)
        {
            _PrescanParam.SaveParam();
        }
    }
}
