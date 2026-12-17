using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;
namespace D_AOISystem
{
    public partial class FormWaferAlignCheck : Form
    {
        public FormWaferAlignCheck(AutoRotateCorrect  autoRotateCorrect,RecipeLibrary.AutoRotateCorrectParam param)
        {
            InitializeComponent();
            this.AutoRotateObj = autoRotateCorrect;
            Param = param;
            ppgt_param.SelectedObject = Param;
            InspectPlat = autoRotateCorrect.VisionInspectPlat;
            comboBox_choice.SelectedIndex = 0;
            Init();
        }

        AutoRotateCorrect AutoRotateObj;
        RecipeLibrary.AutoRotateCorrectParam Param;
        InspectionSystem.VisionInspectPlat InspectPlat;

        /// <summary>
        /// 当前显示的瑕疵区域
        /// </summary>
        HObject SelectDefectRegion = new HObject();
        HObject Image = new HObject();
        HObject LineRec = new HObject();
        List<RecipeLibrary.AutoRotateCorrectParam.WaferAlignData> GlobalWaferAlignDatas;

        void Init()
        {
            Image = new HObject();
            HOperatorSet.GenRectangle2(out LineRec, Param.FindLineRecRow, Param.FindLineRecColumn, Param.FindLineRecPhi, Param.FindLineRecLength1, Param.FindLineRecLength2);
            tvw_Data.AfterCheck += Tvw_Data_AfterCheck;
            tvw_Data.CheckBoxes = true;
        }

        private void Tvw_Data_AfterCheck(object sender, TreeViewEventArgs e)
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
            hWindow_Final1.ClearROI();

            for (int i = 0; i < parent_node.Nodes.Count; i++)
            {
                if (parent_node.Nodes[i].Checked)
                {
                    RecipeLibrary.AutoRotateCorrectParam.WaferAlignData defect = GlobalWaferAlignDatas.Find(s => s.Name.Equals(parent_node.Nodes[i].Text));
                    if (defect.Region != null)
                    {
                        HTuple s = defect.Region.GetObjClass();
                        if (s.Length > 0 && s == "xld_cont")
                        {
                            HOperatorSet.CountObj(defect.Region, out num);
                            for (int a = 0; a < num; a++)
                            {
                                HOperatorSet.SelectObj(defect.Region, out selectRegion, a + 1);
                                hWindow_Final1.DispObj(selectRegion);
                            }
                        }
                        else
                        {
                            HOperatorSet.Union2(SelectDefectRegion, defect.Region, out SelectDefectRegion);
                        }

                    }
                }
            }
            hWindow_Final1.DispObj(SelectDefectRegion);
        }
        private void Btn_drawRec_Click(object sender, EventArgs e)
        {
            hWindow_Final1.Focus();
            HOperatorSet.SetColor(hWindow_Final1.HalconWindow, "red");
            HOperatorSet.WriteString(hWindow_Final1.HalconWindow, "绘制找线矩形,按右键停止");
            HTuple Row, Column, Phi, Length1, Length2;
            HObject rec;
            HOperatorSet.DrawRectangle2(hWindow_Final1.HalconWindow, out Row, out Column, out Phi, out Length1, out Length2);
            HOperatorSet.GenRectangle2(out rec, Row, Column, Phi, Length1, Length2);

            Param.FindLineRecRow = Row;
            Param.FindLineRecColumn = Column;
            Param.FindLineRecPhi = Phi;
            Param.FindLineRecLength1 = Length1;
            Param.FindLineRecLength2 = Length2;

            hWindow_Final1.DispObj(rec);
            Row.Dispose();
            Column.Dispose();
            Phi.Dispose();
            Length1.Dispose();
            Length2.Dispose();
        }

        private void Btn_readImg_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                Image.Dispose();
                HOperatorSet.ReadImage(out Image, ofd.FileName);

                hWindow_Final1.DispImage(Image);
                hWindow_Final1.DispObj(LineRec);
            }
        }

        private void Btn_test_Click(object sender, EventArgs e)
        {
            HObject EmptyObj;
            HOperatorSet.GenEmptyObj(out EmptyObj);
            HTuple isEqual;
            HOperatorSet.TestEqualObj(Image, EmptyObj, out isEqual);
            if (isEqual.Length > 0 && isEqual != 1)
            {
                if (comboBox_choice.SelectedItem.ToString() == "平边测试")
                {

                    double phiDiff;
                    List<RecipeLibrary.AutoRotateCorrectParam.WaferAlignData> waferAlignDatas = new List<RecipeLibrary.AutoRotateCorrectParam.WaferAlignData>();
                    AutoRotateObj.AlignCheck(new List<HObject>() { Image}, Param, true, out phiDiff, out waferAlignDatas);
                    tvw_Data.Nodes.Clear();
                    foreach (var defect in waferAlignDatas)
                    {
                        TreeNode treeNode = new TreeNode(defect.Name);
                        tvw_Data.Nodes.Add(treeNode);
                    }
                    if (GlobalWaferAlignDatas != null)
                    {
                        foreach (var item in GlobalWaferAlignDatas)
                        {
                            if (item.Region != null)
                            {
                                item.Region.Dispose();
                            }
                        }
                        GlobalWaferAlignDatas.Clear();
                    }

                    GlobalWaferAlignDatas = waferAlignDatas;

                }
                else if (comboBox_choice.SelectedItem.ToString() == "找大晶体切割道")
                {
                    List<RecipeLibrary.AutoRotateCorrectParam.WaferAlignData> WaferAlignData = new List<RecipeLibrary.AutoRotateCorrectParam.WaferAlignData>();

                    AutoRotateObj.IsFindLargeCrystal(Image, Param, out WaferAlignData);
                    tvw_Data.Nodes.Clear();
                    foreach (var defect in WaferAlignData)
                    {
                        TreeNode treeNode = new TreeNode(defect.Name);
                        tvw_Data.Nodes.Add(treeNode);
                    }
                    if (GlobalWaferAlignDatas != null)
                    {
                        foreach (var item in GlobalWaferAlignDatas)
                        {
                            if (item.Region != null)
                            {
                                item.Region.Dispose();
                            }
                        }
                        GlobalWaferAlignDatas.Clear();
                    }

                    GlobalWaferAlignDatas = WaferAlignData;
                }
            }

            

           
        }

        private void Btn_showMeaRec_Click(object sender, EventArgs e)
        {
            HObject EmptyObj;
            HOperatorSet.GenEmptyObj(out EmptyObj);
            HObject MeaRec;
            HOperatorSet.GenEmptyObj(out MeaRec);
            double ClipWidth;
            HTuple isEqual;
            HOperatorSet.TestEqualObj(Image, EmptyObj, out isEqual);
            if (isEqual.Length > 0 && isEqual != 1)
            {
                MeaRec.Dispose();
                AutoRotateObj.GenFindLineMeaRec(Param, out MeaRec, out ClipWidth);
                hWindow_Final1.ClearROI();
                hWindow_Final1.DispObj(MeaRec);
            }

            EmptyObj.Dispose();
            isEqual.Dispose();
        }

        private void Btn_dealImg_Click(object sender, EventArgs e)
        {

            HObject EmptyObj;
            HOperatorSet.GenEmptyObj(out EmptyObj);
            HObject DealImg;
            HOperatorSet.GenEmptyObj(out DealImg);
            HTuple isEqual;
            HOperatorSet.TestEqualObj(Image, EmptyObj, out isEqual);
            if (isEqual.Length > 0 && isEqual != 1)
            {
                if (comboBox_choice.SelectedItem.ToString() == "平边测试")
                {
                   
                    AutoRotateObj.Dealmg(Image, Param, out DealImg);
                    hWindow_Final1.DispImage(DealImg);
                }
                else if (comboBox_choice.SelectedItem.ToString() == "找大晶体切割道")
                {
                    
                    AutoRotateObj.DealmgIsFindLargeCrystal(Image, Param, out DealImg);
                    hWindow_Final1.DispObj(DealImg);
                }

            }
           
           

            EmptyObj.Dispose();
            isEqual.Dispose();
        }

     

        private void FormWaferAlignCheck_FormClosing(object sender, FormClosingEventArgs e)
        {
            Image.Dispose();
            LineRec.Dispose();
            if (GlobalWaferAlignDatas!=null)
            {
                foreach (var item in GlobalWaferAlignDatas)
                {
                    item.Region.Dispose();
                }
            }
            this.Dispose();
        }
    }
}
