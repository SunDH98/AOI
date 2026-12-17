using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace InspectionSystem
{
    public partial class FormInspectMethManager : Form
    {
       

        VisionInspectPlat COWInspectPlat;
    

        TabPage tbp_curSelectRegion;
     

        TabControl tbc_curSelectInspectItem;
 
        TabControl tbc_curSelectRegion;
        
        VisionInspectItem curInspectItem;

      
        int Level = 2;


        private bool FinishWork { get; set; } = false;
        public bool GetWorkState()
        {
            return FinishWork;
        }
        public void ResetWorkState()
        {
            FinishWork = false;
        }

        public FormInspectMethManager(VisionInspectPlat inspectPlat)
        {
            InitializeComponent();

            COWInspectPlat = inspectPlat;
        }

      

        private void Init()
        {
            trev_methPriority.Nodes.Clear();
            foreach (var item in COWInspectPlat.InspectItems)
            {

                TreeNode tn_inspect = new TreeNode(item.InspectItemName);
                foreach (var dieType in item.dieTypes)
                {
                    TreeNode tn_dieType = new TreeNode(dieType.DieTypeName);
                    tn_dieType.BackColor = dieType.inspectDieTypeParam.RegionColor;

                    foreach (var die in dieType.Dies)
                    {
                        TreeNode tn_die = new TreeNode(die.DieName);
                        foreach (var region in die.regions)
                        {
                            TreeNode tn_region = new TreeNode(region.RegionName);
                            foreach (var meth in region.InspectMeths)
                            {
                                TreeNode tn_meth = new TreeNode(meth.GetBaseParam().MethType + "_" + meth.GetBaseParam().MethName);
                                tn_region.Nodes.Add(tn_meth);
                            }


                            tn_die.Nodes.Add(tn_region);
                        }
                        tn_dieType.Nodes.Add(tn_die);
                    }

                    tn_inspect.Nodes.Add(tn_dieType);
                    
                }
                tv_platConfig.Nodes.Add(tn_inspect);
            }

            List<MethPriorityManager.Priority> meth_pros = COWInspectPlat.inspectPlatParam.methPriorityManager.GetMethPriority();
            if (meth_pros.Count == 0)
            {
                MessageBox.Show("未设置优先级，已默认分配");
                List<string> meths = COWInspectPlat.GetInspectMethList();
                foreach (var item in meths)
                {
                    meth_pros.Add(new MethPriorityManager.Priority(item));
                }
            }

            foreach (var item in meth_pros)
            {
                TreeNode tn = new TreeNode(item.MainMeth);
                foreach (var subMeth in item.SubMeth)
                {
                    TreeNode subtn = new TreeNode(subMeth);
                    tn.Nodes.Add(subtn);
                }
                trev_methPriority.Nodes.Add(tn);
            }
            PublicFuctionMeth.DragableTree DT = new PublicFuctionMeth.DragableTree(trev_methPriority, ckb_methIn,1);


            FormInspectMethBinSet form = new FormInspectMethBinSet(COWInspectPlat);
            form.TopLevel = false;
            form.Dock = DockStyle.Fill;
            form.Show();
            tbp_methForm.Controls.Add(form);
        }

        private void Trvw_InspectMeths_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent("System.Windows.Forms.TreeNode"))
            {
                e.Effect = DragDropEffects.Move;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

    

        private void Trvw_InspectMeths_ItemDrag(object sender, ItemDragEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                DoDragDrop(e.Item, DragDropEffects.Move);
            }
        }

        private void FormInspectMethManager_Load(object sender, EventArgs e)
        {
            Init();
        }
      


    

        private void tssl_saveConfig_Click(object sender, EventArgs e)
        {
            try
            {
                List<MethPriorityManager.Priority> methPriority = COWInspectPlat.inspectPlatParam.methPriorityManager.GetMethPriority();
                methPriority.Clear();

                List<string> meth = COWInspectPlat.GetInspectMethList();
                List<string> bin = COWInspectPlat.GetInspectMethBinList();

                int index = 0;
                for (int i = 0; i < trev_methPriority.Nodes.Count; i++)
                {
                    MethPriorityManager.Priority itemPriority = new MethPriorityManager.Priority();
                    itemPriority.MainMeth = trev_methPriority.Nodes[i].Text;

                    index = meth.FindIndex(s => s == itemPriority.MainMeth);
                    if (index!=-1)
                    {
                        itemPriority.Bin = bin[index];
                    }
                    else
                    {
                        MessageBox.Show("找不到方法对应Bin值,保存失败" + itemPriority.MainMeth);
                        return;
                    }

                    for (int a = 0; a < trev_methPriority.Nodes[i].Nodes.Count; a++)
                    {
                        itemPriority.SubMeth.Add(trev_methPriority.Nodes[i].Nodes[a].Text);
                    }
                    itemPriority.levelIndex = i;
                    methPriority.Add(itemPriority);
                }

                COWInspectPlat.SaveParam();

                FinishWork = true;


                MessageBox.Show("保存成功");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
          
        }



        private void 参数配置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormInspectPlatConfig1 form = new FormInspectPlatConfig1(COWInspectPlat);
            form.ShowDialog();
        }
        
        private void UpdateInspectPlat(VisionInspectPlat inspectPlat)
        {
            COWInspectPlat = inspectPlat;
            Init();
        }

        private void 修改名称ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void 移至顶层ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TreeNode tn = trev_methPriority.SelectedNode;
            if (tn != null)
            {
                if (tn.Level == 0)
                {
                    trev_methPriority.Nodes.Remove(tn);
                    trev_methPriority.Nodes.Insert(0,tn);
                }

            }
        }

        private void 往上一级ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TreeNode tn = trev_methPriority.SelectedNode;
            if (tn != null)
            {
                if (tn.Level ==1)
                {
                    TreeNode tnP = tn.Parent;
                    tnP.Nodes.Remove(tn);
                    trev_methPriority.Nodes.Insert(tnP.Index, tn);
                   
                }

            }
        }

        private void btn_updateMeth_Click(object sender, EventArgs e)
        {
            List<MethPriorityManager.Priority> meth_pros = new List<MethPriorityManager.Priority>();

            List<string> meths = COWInspectPlat.GetInspectMethList();
            foreach (var item in meths)
            {
                meth_pros.Add(new MethPriorityManager.Priority(item));
            }

            trev_methPriority.Nodes.Clear();
            foreach (var item in meth_pros)
            {
                TreeNode tn = new TreeNode(item.MainMeth);
                foreach (var subMeth in item.SubMeth)
                {
                    TreeNode subtn = new TreeNode(subMeth);
                    tn.Nodes.Add(subtn);
                }
                trev_methPriority.Nodes.Add(tn);
            }
        }

        private void dtgv_methBin_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btn_loadModel_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "请选择配置模板文件";
            string ReportModelFilePath = "";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                ReportModelFilePath = openFileDialog.FileName;
            }
            try
            {
                InspectConfigModel platModel = new InspectConfigModel();
                if (File.Exists(ReportModelFilePath))
                {
                    string HeadText;
                    string[] HeadTexts;
                    int length;
                    using (StreamReader reader = new StreamReader(ReportModelFilePath, Encoding.Default))
                    {
                        InspectConfigModel.ItemModel item = null;
                        InspectConfigModel.DieTypeModel dietype = null;
                        InspectConfigModel.DieModel die = null;
                        InspectConfigModel.RegionModel region = null;

                        while (!reader.EndOfStream)
                        {
                            HeadText = reader.ReadLine();
                            string flag = HeadText.Split(':').First();
                            if (flag == "Start")
                            {
                                item = null;
                                region = null;
                                die = null;
                                dietype = null;
                            }
                            else if (flag == "1")
                            {
                                item = new InspectConfigModel.ItemModel(HeadText.Split(':').Last());
                            }
                            else if (flag == "2")
                            {
                                string dieTypeMes = HeadText.Split(':').Last();
                                dietype = new InspectConfigModel.DieTypeModel(dieTypeMes.Split('$').First(), Convert.ToInt32(dieTypeMes.Split('$').Last()));
                                item.DieTypeModels.Add(dietype);
                            }
                            else if (flag == "3")
                            {
                                string dieMes = HeadText.Split(':').Last();
                                die = new InspectConfigModel.DieModel(dieMes.Split('$').First());
                                dietype.DieModels.Add(die);
                            }
                            else if (flag == "4")
                            {
                                string regionMes = HeadText.Split(':').Last();
                                region = new InspectConfigModel.RegionModel(regionMes.Split('$').First(), Convert.ToInt32(regionMes.Split('$').Last()));
                                die.RegionModels.Add(region);
                            }
                            else if (flag == "5")
                            {
                                string meth  = HeadText.Split(':').Last();
                                region.MethName.Add(meth.Split('$').Last());
                                region.MethType.Add((InspectMethType)(Enum.Parse(typeof(InspectMethType), meth.Split('$').First())));
                            }
                            else if (flag == "End")
                            {
                                platModel.ItemModels.Add(item);
                            }
                        }

                    }

                }

                COWInspectPlat.inspectPlatParam.InspectItems.Clear();
                foreach (var item in platModel.ItemModels)
                {
                    COWInspectPlat.inspectPlatParam.InspectItems.Add(item.Name);
                    VisionInspectItem InspectItem = COWInspectPlat.InspectItems.Find(s => s.InspectItemName.Equals(item.Name));
                    if (InspectItem == null)
                    {
                        InspectItem = new VisionInspectItem(COWInspectPlat.InspectPlatPath, item.Name);
                        COWInspectPlat.InspectItems.Add(InspectItem);
                    }
                    InspectItem.inspectItemParam.DieTypes.Clear();
                    foreach (var dieType in item.DieTypeModels)
                    {
                        InspectItem.inspectItemParam.DieTypes.Add(dieType.Name);
                        VisionInspectDieType inspectDieType = InspectItem.dieTypes.Find(s => s.DieTypeName.Equals(dieType.Name));
                        if (inspectDieType==null)
                        {
                            inspectDieType = new VisionInspectDieType(InspectItem.InspectItemPath, dieType.Name);
                            inspectDieType.inspectDieTypeParam.RegionColor = Color.FromArgb(dieType.Color);
                            InspectItem.dieTypes.Add(inspectDieType);
                        }
                        inspectDieType.inspectDieTypeParam.Dies.Clear();
                        foreach (var die in dieType.DieModels)
                        {
                            inspectDieType.inspectDieTypeParam.Dies.Add(die.Name);
                            VisionInspectDie inspectDie = inspectDieType.Dies.Find(s => s.DieName.Equals(die.Name));
                            if (inspectDie == null)
                            {
                                inspectDie = new VisionInspectDie(inspectDieType.InspectDieTypePath, die.Name);
                                inspectDieType.Dies.Add(inspectDie);
                            }

                            inspectDie.inspectDieParam.Regions.Clear();
                            foreach (var region in die.RegionModels)
                            {
                                inspectDie.inspectDieParam.Regions.Add(region.Name);
                                CartoonRegion InspectRegion = inspectDie.regions.Find(s => s.RegionName.Equals(region.Name));
                                if (InspectRegion == null)
                                {
                                    InspectRegion = new CartoonRegion(inspectDie.InspectDiePath, region.Name);
                                    InspectRegion.regionParam.RegionColor = Color.FromArgb(region.Color);
                                    inspectDie.regions.Add(InspectRegion);
                                }
                                InspectRegion.regionParam.inspectMethsName.Clear();
                                InspectRegion.regionParam.inspectMethsName.AddRange(region.MethName);
                                InspectRegion.regionParam.inspectMethsType.Clear();
                                InspectRegion.regionParam.inspectMethsType.AddRange(region.MethType);
                            }
                        }
                    }
                }
                COWInspectPlat.SaveParam();
                MessageBox.Show("加载模板完成,请关闭窗体,重新进入点击算法按钮进入");
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载模板失败!!" + ex.ToString());
            }
        }

        private void btn_outModel_Click(object sender, EventArgs e)
        {
            InspectConfigModel platModel;
            OutInspectConfigModel(out platModel);


            string outPath;
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel文件(*.csv)|*.csv";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    outPath = saveFileDialog.FileName;

                    using (File.Create(outPath)) { }
                    using (StreamWriter fileWriter = new StreamWriter(outPath, false, Encoding.Default))
                    {
                        //数据写入
                        foreach (var item in platModel.ItemModels)
                        {
                            fileWriter.WriteLine("Start:");
                            fileWriter.WriteLine("1:" + item.Name);
                            foreach (var dietype in item.DieTypeModels)
                            {
                                fileWriter.WriteLine("2:" + dietype.Name + "$" + dietype.Color);
                                foreach (var die in dietype.DieModels)
                                {
                                    fileWriter.WriteLine("3:" + die.Name);
                                    foreach (var region in die.RegionModels)
                                    {
                                        fileWriter.WriteLine("4:" + region.Name + "$" + region.Color);
                                        for (int i = 0; i < region.MethName.Count; i++)
                                        {
                                            fileWriter.WriteLine("5:" + region.MethType[i] + "$" + region.MethName[i]);
                                        }
                                    }
                                }
                            }
                            fileWriter.WriteLine("End:");
                        }

                        fileWriter.Flush();
                        fileWriter.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("输出模板失败!!" + ex.ToString());
                }

            }
        }
        private void OutInspectConfigModel(out InspectConfigModel platModel)
        {
            platModel = new InspectConfigModel();
            if (COWInspectPlat != null)
            {
                foreach (VisionInspectItem item in COWInspectPlat.InspectItems)
                {
                    InspectConfigModel.ItemModel itemModel = new InspectConfigModel.ItemModel(item.InspectItemName);
                    foreach (VisionInspectDieType dietype in item.dieTypes)
                    {
                        InspectConfigModel.DieTypeModel dieTypeModel = new InspectConfigModel.DieTypeModel(dietype.DieTypeName, dietype.inspectDieTypeParam._RegionColor);
                        foreach (VisionInspectDie die in dietype.Dies)
                        {
                            InspectConfigModel.DieModel dieModel = new InspectConfigModel.DieModel(die.DieName);
                            foreach (CartoonRegion region in die.regions)
                            {
                                InspectConfigModel.RegionModel regionModel = new InspectConfigModel.RegionModel(region.RegionName, region.regionParam.RegionColor.ToArgb());
                                regionModel.MethType.AddRange(region.regionParam.inspectMethsType);
                                regionModel.MethName.AddRange(region.regionParam.inspectMethsName);
                                dieModel.RegionModels.Add(regionModel);
                            }
                            dieTypeModel.DieModels.Add(dieModel);
                        }
                        itemModel.DieTypeModels.Add(dieTypeModel);
                    }
                    platModel.ItemModels.Add(itemModel);
                }
            }
        }

 

        private void btn_update_Click(object sender, EventArgs e)
        {
            List<MethPriorityManager.Priority> meth_pros = COWInspectPlat.GetInspectMethPriority();
            trev_methPriority.Nodes.Clear();
            foreach (var item in meth_pros)
            {
                TreeNode tn = new TreeNode(item.MainMeth);
                foreach (var subMeth in item.SubMeth)
                {
                    TreeNode subtn = new TreeNode(subMeth);
                    tn.Nodes.Add(subtn);
                }
                trev_methPriority.Nodes.Add(tn);
            }
        }
    }


}
