using HalconDotNet;
using InspectionSystem;
using MeasureSystem.Enums;
using MeasureSystem.Meths;
using MeasureSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MeasureSystem.Views
{
    public partial class ModifyRegionMofel : Form
    {

        MeasurePlat globalInspectPlat;
        MeasureItem globalInspectItem;
        IMeasureMeth globalInspectMeth;
    
        HObject ho_Image = null;
        HObject ho_RegionDraw = null;
        HObject ho_RegionMask = null;
        HObject ho_RegionDif = null;
        //更新检测台数据委托
        public Action<MeasurePlat> A_UpdateInspectPlat;

        InspectionSystem.MatchMeths.MatchItemParam matchParam = new InspectionSystem.MatchMeths.MatchItemParam();

        HTuple hv_RowCenter = null, hv_ColCenter = null, hv_Phi = null;
        HTuple hv_len1 = null, hv_len2 = null, hv_Radius = null;
     

        //是否允许拖动当前检测区域的矩形框
        bool m_isEnableDraw = false;
        Task drawTask = null;
        ToolStripMenuItem tsiDrawStripMenu = null;

        public ModifyRegionMofel(MeasurePlat inspectPlat,List<HObject> ho_ImageList)
        {
            InitializeComponent();
            this.globalInspectPlat = inspectPlat;
            //this.ho_ImageList = ho_ImageList;
                               
            Init();
        }
      
        private void Init()
        {
            //检测对象
            lbx_inspectItem.Items.Clear();
            foreach (var item in globalInspectPlat._MeasureItems)
            {
                lbx_inspectItem.Items.Add(item.InspectItemName);

            }
            //检测方法类型
            string[] type = Enum.GetNames(typeof(MeasureMethType));
            foreach (var item in type)
            {
                cbx_inspectMethType.Items.Add(item);
            }
      
            if (lbx_inspectItem.Items.Count > 0)
            {
                lbx_inspectItem.SelectedIndex = 0;
            }
            foreach (var item in globalInspectPlat.globalMatchMeths)
            {
                cbx_followMatchName.Items.Add(item.Name);
            }
        }
        private void btn_addNewInspectItem_Click(object sender, EventArgs e)
        {
            if (txt_newInspectItemName.Text.Trim() == null)
            {
                MessageBox.Show("名称不能为空！");
                return;
            }
            foreach (var item in globalInspectPlat._MeasureItems)
            {
                if (item.InspectItemName == txt_newInspectItemName.Text.Trim())
                {
                    MessageBox.Show("已有同名检测项，请重新命名");
                    return;
                }
            }
            MeasureItem inspect = new MeasureItem(globalInspectPlat.InspectPlatPath + "\\", txt_newInspectItemName.Text.Trim());
            globalInspectPlat._MeasureItems.Add(inspect);
            globalInspectPlat._MeasurePlatParam.strl_InspectItems.Add(inspect.InspectItemName);
            lbx_inspectItem.Items.Add(inspect.InspectItemName);

            globalInspectPlat.SaveParam();

            if (A_UpdateInspectPlat != null)
            {
                A_UpdateInspectPlat(globalInspectPlat);
            }


        }
        /// <summary>
        /// 修改文件名
        /// </summary>
        /// <param name="dirPath"></param>
        /// <param name="oldName"></param>
        /// <param name="newName"></param>
        private void ModifyDirName(string dirPath, string oldName, string newName)
        {
            if (Directory.Exists(dirPath + "\\" + oldName))
            {
                DirectoryInfo directoryInfo = new DirectoryInfo(dirPath + "\\" + oldName);
                directoryInfo.MoveTo(dirPath + "\\" + newName);
            }
        }
        private void btn_modifyItemName_Click(object sender, EventArgs e)
        {
            if (txt_newItemName.Text.Trim() == null)
            {
                MessageBox.Show("修改名称不能为空！");
                return;
            }
            foreach (var item in globalInspectPlat._MeasureItems)
            {
                if (item.InspectItemName == txt_newItemName.Text.Trim())
                {
                    MessageBox.Show("已有同名检测项，请重新命名");
                    return;
                }
            }
            if (globalInspectItem != null)
            {
                if (DialogResult.OK == MessageBox.Show("是否将检测项名称:" + globalInspectItem.InspectItemName + "修改为:" + txt_newItemName.Text.Trim(), "tips", MessageBoxButtons.OKCancel))
                {
                    int i = globalInspectPlat._MeasurePlatParam.strl_InspectItems.IndexOf(globalInspectItem.InspectItemName);
                    string oldName = globalInspectItem.InspectItemName;
                    globalInspectPlat._MeasurePlatParam.strl_InspectItems[i] = txt_newItemName.Text.Trim();
                    globalInspectItem.InspectItemName = txt_newItemName.Text.Trim();
                    globalInspectItem.InspectItemPath = globalInspectPlat.InspectPlatPath + "\\" + txt_newItemName.Text.Trim() + "\\";
                    ModifyDirName(globalInspectPlat.InspectPlatPath, oldName, txt_newItemName.Text.Trim());
                    globalInspectItem.UpdateInspectMethPath(globalInspectPlat.InspectPlatPath + "\\" + txt_newItemName.Text.Trim() + "\\");
                    globalInspectPlat.SaveParam();
                    lbx_inspectItem.Items[i] = txt_newItemName.Text.Trim();
                    if (A_UpdateInspectPlat != null)
                    {
                        A_UpdateInspectPlat(globalInspectPlat);
                    }
                    MessageBox.Show("修改成功,注意前往自定义报表输出处重新修改编辑");
                }
            }
            else
            {
                MessageBox.Show("未选择需要修改的检测项");
            }
        }
      

        private void btn_delCurInspectItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (lbx_inspectItem.SelectedItem != null)
                {
                    MeasureItem inspectItem;
                    globalInspectPlat.GetInspectItem(lbx_inspectItem.SelectedItem.ToString(), out inspectItem);
                    if (inspectItem != null)
                    {
                        string Name = inspectItem.InspectItemName;
                        globalInspectPlat._MeasureItems.Remove(inspectItem);
                        globalInspectPlat._MeasurePlatParam.strl_InspectItems.Remove(Name);
                        lbx_inspectItem.Items.Remove(Name);

                        inspectItem.DeleteParamFile ();//删除检测项参数文件夹
                        inspectItem = null;
                    }

                    globalInspectPlat.SaveParam();

                }
                else
                {
                    MessageBox.Show("选择要删除的检测项后继续");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("删除失败:" + ex.ToString());
            }
        }

        private void btn_addNewMeth_Click(object sender, EventArgs e)
        {
            if (globalInspectItem != null)
            {
                if (txt_newInspectMethName.Text.Trim() == "")
                {
                    MessageBox.Show("名称不能为空！");
                    return;
                }
                foreach (var item in globalInspectItem._MeasureMeths)
                {
                    if (item.GetBaseParam().MethName == txt_newInspectMethName.Text.Trim())
                    {
                        MessageBox.Show("已有同名方法，请重新命名");
                        return;
                    }
                }
                if (cbx_inspectMethType.SelectedItem == null)
                {
                    MessageBox.Show("请选择方法类型");
                    return;
                }
                if (DialogResult.Yes == MessageBox.Show("是否向:" + globalInspectItem.InspectItemName + "添加方法 " + cbx_inspectMethType.SelectedItem.ToString() + "_ " + txt_newInspectMethName.Text.Trim(), "tips", MessageBoxButtons.YesNo))
                {
                    string str = cbx_inspectMethType.SelectedItem.ToString();
                    globalInspectItem.AddNewInspectMeth((MeasureMethType)Enum.Parse(typeof(MeasureMethType), str), txt_newInspectMethName.Text.Trim());

                 
                    globalInspectItem.SaveParam();
                    lbx_meth.Items.Add(txt_newInspectMethName.Text.Trim());
                    if (A_UpdateInspectPlat != null)
                    {
                        A_UpdateInspectPlat(globalInspectPlat);
                    }
                    MessageBox.Show("添加方法成功");
                }
            }
            else
            {
                MessageBox.Show("未选择要添加到的项");
            }
        }

    
        private void btn_save_Click(object sender, EventArgs e)
        {
            globalInspectPlat.SaveParam();
            if (A_UpdateInspectPlat != null)
            {
                A_UpdateInspectPlat(globalInspectPlat);
            }
        }

        private void btn_matchConfig_Click(object sender, EventArgs e)
        {
            try
            {
                Views.FormMeasureModelMatchManager formModelMatchManager = new FormMeasureModelMatchManager(globalInspectPlat);
                formModelMatchManager.ShowDialog();

                cbx_followMatchName.Items.Clear();
                foreach (var item in globalInspectPlat.globalMatchMeths)
                {
                    cbx_followMatchName.Items.Add(item.Name);
                }
            }
            catch (Exception)
            {

            }
        }

        private void cbx_followMatchName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_followMatchName.SelectedIndex != -1)
            {
                if (globalInspectItem!=null)
                {
                    globalInspectItem._ItemParam.FollowMatchName = cbx_followMatchName.SelectedItem.ToString();
                }
            }
        }

        private void btn_modifyMethName_Click(object sender, EventArgs e)
        {
            if (globalInspectItem!=null)
            {
                if (txt_newMethName.Text.Trim() == null)
                {
                    MessageBox.Show("修改名称不能为空！");
                    return;
                }
                foreach (var item in globalInspectItem._MeasureMeths)
                {
                    if (item.GetBaseParam().MethName == txt_newMethName.Text.Trim())
                    {
                        MessageBox.Show("已有同名方法，请重新命名");
                        return;
                    }
                }
                if (globalInspectMeth != null)
                {
                    if (DialogResult.OK == MessageBox.Show("是否将方法名称:" + globalInspectMeth.GetBaseParam().MethName + "修改为:" + txt_newMethName.Text.Trim(), "tips", MessageBoxButtons.OKCancel))
                    {
                        int i = globalInspectItem._MeasureMeths.IndexOf(globalInspectMeth);
                        string oldName = globalInspectMeth.GetBaseParam().MethName;
                        globalInspectItem._ItemParam.MeasureMeths[i] = txt_newMethName.Text.Trim();
                        globalInspectMeth.GetBaseParam().MethName = txt_newMethName.Text.Trim();

                        ModifyDirName(globalInspectItem.InspectItemPath, globalInspectMeth.GetBaseParam().MethType + "_" + oldName, globalInspectMeth.GetBaseParam().MethType + "_" + txt_newMethName.Text.Trim());
                        globalInspectMeth.UpdateInspectMethPath(globalInspectItem.InspectItemPath + "\\");
                        globalInspectItem.SaveParam();
                        lbx_meth.Items[i] = txt_newMethName.Text.Trim();
                        if (A_UpdateInspectPlat != null)
                        {
                            A_UpdateInspectPlat(globalInspectPlat);
                        }
                        MessageBox.Show("修改成功,注意前往自定义报表输出处重新修改编辑");
                    }
                }
                else
                {
                    MessageBox.Show("未选择需要修改的方法");
                }
            }
            else
            {
                MessageBox.Show("未选择要添加到的项");
            }

        }

        private void btn_delCurMeth_Click(object sender, EventArgs e)
        {
            if (globalInspectMeth != null)
            {
                if (DialogResult.Yes == MessageBox.Show("是否删除方法:" + globalInspectMeth.GetBaseParam().MethType + "_" + globalInspectMeth.GetBaseParam().MethName, "tips", MessageBoxButtons.YesNo))
                {
                    globalInspectMeth.DeleteParamFile ();

                    globalInspectItem._MeasureMeths.Remove(globalInspectMeth);
                    globalInspectItem._ItemParam.MeasureMeths.Remove(globalInspectMeth.GetBaseParam().MethName);
                    globalInspectItem._ItemParam.MethsType.Remove(globalInspectMeth.GetBaseParam().MethType);
                    globalInspectItem.SaveParam();

                    lbx_meth.Items.RemoveAt(lbx_meth.SelectedIndex);
                    if (A_UpdateInspectPlat != null)
                    {
                        A_UpdateInspectPlat(globalInspectPlat);
                    }
                }
            }
        }

        private void lbx_meth_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (globalInspectItem != null && lbx_meth.SelectedItem != null)
            {
                globalInspectMeth = globalInspectItem.GetInspectMethByName(lbx_meth.SelectedItem.ToString());
                lbl_curMeth.Text = globalInspectMeth.GetBaseParam().MethName;
            }
            
            string[] methType = Enum.GetNames(typeof(MeasureMethType));
            cbx_inspectMethType.Items.Clear();
            foreach (var item in methType)
            {
                cbx_inspectMethType.Items.Add(item);
            }
        }
  

        private void lbx_inspectItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbx_inspectItem.SelectedItem != null)
            {
                globalInspectPlat.GetInspectItem(lbx_inspectItem.SelectedItem.ToString(), out globalInspectItem);
              

                lbl_curItem.Text = globalInspectItem.InspectItemName;
                cbx_useIspectn.Checked = globalInspectItem._ItemParam.UseToInspect;
                cbx_followMatchName.SelectedText = globalInspectItem._ItemParam.FollowMatchName;
                
                globalInspectMeth = null;
                lbx_meth.Items.Clear();
                foreach (var item in globalInspectItem._MeasureMeths)
                {
                    lbx_meth.Items.Add(item.GetBaseParam().MethName);
                }
                if(globalInspectItem._MeasureMeths.Count > 0)
                {
                    lbx_meth.SelectedIndex = 0;
                }
            }
        }

    }
}
