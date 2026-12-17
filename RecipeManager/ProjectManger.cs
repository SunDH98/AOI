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
using OutReportManager;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace RecipeManager
{
    public partial class ProjectManger : UserControl
    {
        RecipeM recipeM = new RecipeM();

        string NewRecipeName { get; set; } = "";

      

        public delegate void SaveRecipeParam();

        /// <summary>
        /// 配方保存事件
        /// </summary>
        public event SaveRecipeParam E_saveRecipeParam;



        public ProjectManger(RecipeM recipeM, SaveRecipeParam saveRecipeParam, bool isMaster = false)
        {
            InitializeComponent();
            AttachForm(recipeM);
            E_saveRecipeParam += saveRecipeParam;
            trev_recipeList.HideSelection = true;
            trev_recipeList.FullRowSelect = true;
            trev_recipeList.ExpandAll();
        }

        public void InitRecipeTreeView()
        {
            trev_recipeList.Nodes.Clear();
            TreeNode node_recipe = new TreeNode("正式配方");
            foreach (var item in recipeM.RecipeList)
            {
                node_recipe.Nodes.Add(new TreeNode(item) { Name =item, Tag = item });
            }
            trev_recipeList.Nodes.Add(node_recipe);

            TreeNode node_testrecipe = new TreeNode("测试配方");
            foreach (var item in recipeM.TestRecipeList)
            {
                node_testrecipe.Nodes.Add(new TreeNode(item) { Name = item, Tag = item });
            }
            trev_recipeList.Nodes.Add(node_testrecipe);
            trev_recipeList.ExpandAll();
        }
        private void UpdateRecipeList(bool isAdd, string recipeName)
        {
            this.Invoke(new Action(() =>
            {
                //if (isAdd)
                //{
                //    recipeM.RecipeList.Add(recipeName);
                //}
                //else
                //{
                //    recipeM.RecipeList.Remove(recipeName);
                //}
                if (isAdd)
                {
                    trev_recipeList.Nodes[1].Nodes.Add(new TreeNode(recipeName) { Name = recipeName, Tag = recipeName });
                    recipeM.TestRecipeList.Add(recipeName);
                }
                else
                {
                    TreeNode node = null;
                    TreeNode[] nodes = trev_recipeList.Nodes.Find(recipeName, true);
                    if (nodes.Length>0)
                    {
                        node = nodes[0];
                        if (node.Parent.Index == 0)
                        {
                            recipeM.RecipeList.Remove(recipeName);

                        }
                        else
                        {
                            recipeM.TestRecipeList.Remove(recipeName);
                        }
                        trev_recipeList.Nodes.Remove(node);
                        
                    }
                }
            }));

        }

        public void AttachForm(RecipeM recipeM, bool isMaster = false)
        {
            
            this.recipeM = recipeM;
            this.recipeM.EUIRecipeListUpdate += UpdateRecipeList;
            textBox_WorkPath.Text = recipeM.RecipeParamPath;
            //lbx_AllProject.DataSource = recipeM.RecipeList;


            InitRecipeTreeView();

            txt_currentProject.Text = recipeM.CurrentProject;

            if (isMaster)
            {
                recipeM.EChangeRecipeAction += ShowMessage;
            }
        }

        public string GetNewRecipe()
        {
            return NewRecipeName;
        }
     
        #region 控件事件
        private void btnAddNewProject_Click(object sender, EventArgs e)
        {
            if (txt_newReceipeName.Text.Trim() == string.Empty)
            {
                MessageBox.Show("配方名不能为空");
                return;
            }
         
            if (trev_recipeList.Nodes.ContainsKey(txt_newReceipeName.Text.Trim()))
            {
                MessageBox.Show("该名称已存在,请重新输入");
                return;
            }
            if (ckb_isCopy.Checked)
            {
                if (lbl_copyReceipe.Text != string.Empty)
                {
                    if (DialogResult.Yes == MessageBox.Show("是否复制:" + lbl_copyReceipe.Text + "的参数？？？", "tips", MessageBoxButtons.YesNo))
                    {
                        //新建 在复制
                        recipeM.NewRecipe(txt_newReceipeName.Text.Trim());
                        recipeM.CopyRecipe(lbl_copyReceipe.Text.Trim(), txt_newReceipeName.Text.Trim());
                        MessageBox.Show("新建成功");
                    }
                    else
                    {
                        MessageBox.Show("新建项目取消成功");

                    }
                }
            }
            else
            {
                recipeM.NewRecipe(txt_newReceipeName.Text.Trim());
                MessageBox.Show("新建成功");
            }
            NewRecipeName = txt_newReceipeName.Text.Trim();
            
        }
       
        public static string RecipeID = ""; 
      //  OutReportManager.ProbeFile.ComBineProbeFile probeReport;
        private void btnSetCurrentProject_Click(object sender, EventArgs e)
        {
            TreeNode node = trev_recipeList.SelectedNode;
            if (node == null)
            {
                MessageBox.Show("请先选择项目！"); return;
            }
            if (node.Level != 0)
            {
                if (recipeM.LoadRecipe(node.Text.ToString()))
                {
                    RecipeID = txt_currentProject.Text = recipeM.CurrentProject;//sunDH当前配方
                }
            }
           
        }

        private void button_Del_Click(object sender, EventArgs e)
        {

            TreeNode node = trev_recipeList.SelectedNode;
            if (node == null && node.Level != 0)
            {
                MessageBox.Show("请先选择项目！"); return;
            }

            if (node.Text == recipeM.CurrentProject)
            {
                MessageBox.Show("当前项目正在使用中，不能删除");
                return;
            }
            if (MessageBox.Show("确定要删除" + node.Text + "方案？", "警告", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                recipeM.DelRecipe(node);
            }

        }

      

        public bool ShowMessage(string path, string recipeName, bool tips)
        {
            MessageBox.Show("切换放到到：" + recipeName);
            return true;
        }

        private void lbx_AllProject_DrawItem(object sender, DrawItemEventArgs e)
        {
            //int index = e.Index;//获取当前要进行绘制的行的序号，从0开始。
            //if (index != -1)
            //{
            //    Graphics g = e.Graphics;//获取Graphics对象。
            //    Rectangle bound = e.Bounds;//获取当前要绘制的行的一个矩形范围。
            //    string text = lbx_AllProject.Items[index].ToString();//获取当前要绘制的行的显示文本。


            //    if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            //    {
            //        //如果当前行为选中行。
            //        //绘制选中时要显示的蓝色边框。
            //        g.DrawRectangle(Pens.Red, bound.Left, bound.Top, bound.Width - 1, bound.Height - 1);
            //        Rectangle rect = new Rectangle(bound.Left + 2, bound.Top + 2,
            //                                       bound.Width - 4, bound.Height - 4);
            //        //绘制选中时要显示的蓝色背景。
            //        g.FillRectangle(Brushes.Blue, rect);
            //        //绘制显示文本。
            //        TextRenderer.DrawText(g, text, this.Font, rect, Color.Black,
            //                              TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
            //    }
            //    else
            //    {

            //        if (lbx_AllProject.Items[index].ToString() == recipeM.CurrentProject)
            //        {
            //            txt_currentProject.Text = recipeM.CurrentProject;
            //            //如果当前行为选中行。
            //            //绘制选中时要显示的蓝色边框。
            //            g.DrawRectangle(Pens.Blue, bound.Left, bound.Top, bound.Width - 1, bound.Height - 1);
            //            Rectangle rect = new Rectangle(bound.Left + 2, bound.Top + 2,
            //                                           bound.Width - 4, bound.Height - 4);
            //            //绘制选中时要显示的蓝色背景。
            //            g.FillRectangle(Brushes.Red, rect);
            //            //绘制显示文本。
            //            TextRenderer.DrawText(g, text, this.Font, rect, Color.Black,
            //                                  TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
            //        }
            //        else
            //        {
            //            //GetBrush为自定义方法，根据当前的行号来选择Brush进行绘制。
            //            g.FillRectangle(Brushes.White, bound);//绘制背景色。
            //            TextRenderer.DrawText(g, text, this.Font, bound, Color.Black,
            //                                  TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
            //        }

            //    }
            //}
        }


        private void btn_saveSolutionBasePath_Click(object sender, EventArgs e)
        {
            recipeM.RecipeParamPath = textBox_WorkPath.Text;

        }

        private void btn_updateUI_Click(object sender, EventArgs e)
        {
            recipeM.RecipeList.ResetBindings();
            recipeM.TestRecipeList.Clear();
            BindingList<string> recipes = recipeM.UpdateRecipe();
            List<string> Diff = new List<string>();
            Diff = recipes.Except(recipeM.RecipeList).ToList();
            List<string> Diff2 = new List<string>();

            Diff2 = Diff.Except(recipeM.TestRecipeList).ToList();
            if (Diff2.Count > 0)
            {
                string mes = "\r\n";
                foreach (string item in Diff2)
                {
                    mes += item + "\r\n";
                }

                if (DialogResult.Yes == MessageBox.Show("存在新加入的配方，是否加入列表？？" + mes, "提示", MessageBoxButtons.YesNo))
                {
                    foreach (string item in Diff2)
                    {
                        recipeM.TestRecipeList.Add(item);
                    }
                }
            }
            else
            {
                MessageBox.Show("未扫描到新加入的配方");
            }

            Diff = recipeM.RecipeList.Except(recipes).ToList();
          
            if (Diff.Count > 0)
            {
                string mes = "\r\n";
                foreach (string item in Diff)
                {
                    mes += item + "\r\n";
                }
                if (DialogResult.Yes == MessageBox.Show("检测到多余的配方，是否从中剔除？？" + mes, "提示", MessageBoxButtons.YesNo))
                {
                    foreach (string item in Diff)
                    {
                        recipeM.RecipeList.Remove(item);
                    }
                }
            }
            Diff = recipeM.TestRecipeList.Except(recipes).ToList();
            if (Diff.Count > 0)
            {
                string mes = "\r\n";
                foreach (string item in Diff)
                {
                    mes += item + "\r\n";
                }
                if (DialogResult.Yes == MessageBox.Show("检测到多余的配方，是否从中剔除？？" + mes, "提示", MessageBoxButtons.YesNo))
                {
                    foreach (string item in Diff)
                    {
                        recipeM.TestRecipeList.Remove(item);
                    }
                }
            }
            InitRecipeTreeView();
        }

        private void btn_saveParam_Click(object sender, EventArgs e)
        {
            if (E_saveRecipeParam != null)
            {
                E_saveRecipeParam();
            }
            MessageBox.Show("保存成功");
        }

        private void btn_tranRecipe_Click(object sender, EventArgs e)
        {
            try
            {
                if (Directory.Exists(recipeM.RecipeParamPath + "\\Products"))
                {
                    DirectoryInfo directoryInfo = new DirectoryInfo(recipeM.RecipeParamPath + "\\Products");
                    DirectoryInfo[] dir_recipe = directoryInfo.GetDirectories();
                    foreach (DirectoryInfo item in dir_recipe)
                    {
                        if (!Directory.Exists(recipeM.RecipeParamPath + "\\" + item.Name + "\\Products\\"))
                        {
                            Directory.CreateDirectory(recipeM.RecipeParamPath + "\\" + item.Name + "\\Products\\");
                        }
                        DirectoryInfo[] dir_ProductsData = item.GetDirectories();
                        foreach (DirectoryInfo ProductsData in dir_ProductsData)
                        {
                            //ProductsData.MoveTo(recipeM.RecipeParamPath + "\\" + item.Name + "\\Products\\" + ProductsData.Name);

                            FileOperate.CopyDir(ProductsData.FullName, recipeM.RecipeParamPath + "\\" + item.Name + "\\Products\\" + ProductsData.Name);
                        }
                    }
                }

                if (Directory.Exists(recipeM.RecipeParamPath + "\\Solutions"))
                {
                    DirectoryInfo directoryInfo = new DirectoryInfo(recipeM.RecipeParamPath + "\\Solutions");
                    DirectoryInfo[] dir_recipe = directoryInfo.GetDirectories();
                    foreach (DirectoryInfo item in dir_recipe)
                    {
                        if (!Directory.Exists(recipeM.RecipeParamPath + "\\" + item.Name + "\\Solutions\\"))
                        {
                            Directory.CreateDirectory(recipeM.RecipeParamPath + "\\" + item.Name + "\\Solutions\\");
                        }
                        FileInfo[] dir_ProductsData = item.GetFiles();
                        foreach (FileInfo ProductsData in dir_ProductsData)
                        {
                            if (File.Exists(recipeM.RecipeParamPath + "\\" + item.Name + "\\Solutions\\" + ProductsData.Name))
                            {
                                File.Delete(recipeM.RecipeParamPath + "\\" + item.Name + "\\Solutions\\" + ProductsData.Name);
                            }
                            ProductsData.CopyTo(recipeM.RecipeParamPath + "\\" + item.Name + "\\Solutions\\" + ProductsData.Name);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("转换异常" + ex.Message);
            }

        }

        private void txt_searchRecipe_TextChanged(object sender, EventArgs e)
        {
            string searchFlag = txt_searchRecipe.Text;
            if (searchFlag != string.Empty)
            {
                List<string> findRecipes = recipeM.RecipeList.Where(s => s.ToLower().Contains(searchFlag.ToLower())).ToList();
                findRecipes.AddRange(recipeM.TestRecipeList.Where(s => s.ToLower().Contains(searchFlag.ToLower())).ToList());
                lbx_recipeSearch.Items.Clear();
                foreach (string recipe in findRecipes)
                {
                    lbx_recipeSearch.Items.Add(recipe);
                }
            }
            else
            {
                lbx_recipeSearch.Items.Clear();
            }
        }

        private void lbx_recipeSearch_Click(object sender, EventArgs e)
        {
            if (lbx_recipeSearch.SelectedIndex != -1)
            {
                TreeNode[] nodes = trev_recipeList.Nodes.Find(lbx_recipeSearch.Items[lbx_recipeSearch.SelectedIndex].ToString(), true);
                if (nodes.Length > 0)
                {
                    trev_recipeList.SelectedNode = nodes[0];
                
                    trev_recipeList.Select();
                    trev_recipeList.Refresh();
                }

            }
        }
        #endregion

    

        private void trev_recipeList_DrawNode(object sender, DrawTreeNodeEventArgs e)
        {
            // 根据节点的状态设置节点的前景色和背景色  
            if (e.Node.Text==recipeM.CurrentProject)
            {
                e.Graphics.FillRectangle(SystemBrushes.Highlight, e.Bounds);
                TextRenderer.DrawText(e.Graphics, e.Node.Text, trev_recipeList.Font, e.Bounds, Color.Red, TextFormatFlags.GlyphOverhangPadding);
            }
            else if ((e.State & TreeNodeStates.Selected) != 0)
            {
                e.Graphics.FillRectangle(SystemBrushes.Highlight, e.Bounds);
                TextRenderer.DrawText(e.Graphics, e.Node.Text, trev_recipeList.Font, e.Bounds, SystemColors.HighlightText, TextFormatFlags.GlyphOverhangPadding);
            }
            else
            {
                e.Graphics.FillRectangle(SystemBrushes.Window, e.Bounds);
                TextRenderer.DrawText(e.Graphics, e.Node.Text, trev_recipeList.Font, e.Bounds, SystemColors.WindowText, TextFormatFlags.GlyphOverhangPadding);
            }
        }
        private void trev_recipeList_AfterSelect(object sender, TreeViewEventArgs e)
        {
            TreeNode node = trev_recipeList.SelectedNode;
            if (node != null && node.Level != 0)
            {
                DirectoryInfo directoryInfo = new DirectoryInfo(recipeM.RecipeParamPath + "\\" + node.Text.ToString() + "\\Products\\正检");
                if (!directoryInfo.Exists)
                {
                    MessageBox.Show("配方:" + node.Text.ToString() + "文件夹不存在:");
                    return;
                }
                try
                {
                    DirectoryInfo[] dirs_InspectItem = directoryInfo.GetDirectories();
                    tbc_inspectItem.TabPages.Clear();
                    for (int i = 0; i < dirs_InspectItem.Length; i++)
                    {
                        if (dirs_InspectItem[i].Name=="MatchParam")
                        {
                            continue;
                        }
                        TabPage tbp_inspectItem = new TabPage(dirs_InspectItem[i].Name);
                        PictureBox ptb_cartImg = new PictureBox();
                        ptb_cartImg.Dock = DockStyle.Fill;
                        ptb_cartImg.ImageLocation = dirs_InspectItem[i].FullName + "\\ColorFul.bmp";
                        ptb_cartImg.SizeMode = PictureBoxSizeMode.StretchImage;
                        ptb_cartImg.Show();
                        tbp_inspectItem.Controls.Add(ptb_cartImg);
                        tbc_inspectItem.TabPages.Add(tbp_inspectItem);
                    }


                    lbl_copyReceipe.Text = node.Text.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("配方:" + node.Text.ToString() + "文件异常:" + ex.ToString());
                }

            }
        }

        private void trev_recipeList_DragDrop(object sender, DragEventArgs e)
        {
            Point targetPoint = trev_recipeList.PointToClient(new Point(e.X, e.Y));
            TreeNode targetNode = trev_recipeList.GetNodeAt(targetPoint);
            TreeNode draggedNode = (TreeNode)e.Data.GetData(typeof(TreeNode));
            if (targetNode != null)
            {
                if (targetNode.Level != 0 && draggedNode.Level != 0)
                {

                    if (draggedNode.Parent.Index==targetNode.Parent.Index)
                    {
                        return;
                    }

                    draggedNode.Remove();
                    targetNode.Parent.Nodes.Insert(targetNode.Index, (TreeNode)e.Data.GetData(typeof(TreeNode)));

                    if (targetNode.Parent.Index == 0)
                    {
                        recipeM.RecipeList.Insert(targetNode.Index, draggedNode.Text);
                        recipeM.TestRecipeList.Remove(draggedNode.Text);
                    }
                    else
                    {
                        recipeM.TestRecipeList.Insert(targetNode.Index, draggedNode.Text);
                        recipeM.RecipeList.Remove(draggedNode.Text);
                    }
                }
                else if (targetNode.Level == 0 && draggedNode.Level != 0)
                {
                  
                  
                    if (draggedNode.Parent.Index==1)
                    {
                       
                        recipeM.RecipeList.Add(draggedNode.Text);
                        recipeM.TestRecipeList.Remove(draggedNode.Text);
                    }
                    else if (true)
                    {

                        recipeM.TestRecipeList.Add(draggedNode.Text);
                        recipeM.RecipeList.Remove(draggedNode.Text);
                    }
                    draggedNode.Remove();
                    targetNode.Nodes.Add((TreeNode)e.Data.GetData(typeof(TreeNode)));

                }
            }
        }

        private void trev_recipeList_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(TreeNode)))
                e.Effect = DragDropEffects.Move;
            else
                e.Effect = DragDropEffects.None;
        }

        private void trev_recipeList_ItemDrag(object sender, ItemDragEventArgs e)
        {
            DoDragDrop(e.Item, DragDropEffects.Move);
        }

        private void btn_sort_Click(object sender, EventArgs e)
        {
            List<string> list = new List<string>();
            list = recipeM.RecipeList.ToList();
            list.Sort();
            recipeM.RecipeList.Clear();
            foreach (string item in list)
            {
                recipeM.RecipeList.Add(item);
            }
            list = recipeM.TestRecipeList.ToList();
            list.Sort();
            recipeM.TestRecipeList.Clear();
            foreach (string item in list)
            {
                recipeM.TestRecipeList.Add(item);
            }

            InitRecipeTreeView();

        }

        private void 切换另一类型配方ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (trev_recipeList.SelectedNode != null)
            {
                TreeNode node = trev_recipeList.SelectedNode;
                if (node.Level != 0)
                {
                    if (node.Parent.Index==0)
                    {
                        recipeM.RecipeList.Remove(node.Text);
                        recipeM.TestRecipeList.Add(node.Text);
                        node.Remove();
                        trev_recipeList.Nodes[1].Nodes.Add(node);
                    }
                    else
                    {
                        recipeM.TestRecipeList.Remove(node.Text);
                        recipeM.RecipeList.Add(node.Text);
                        node.Remove();
                        trev_recipeList.Nodes[0].Nodes.Add(node);
                    }
                }
            }
        }

        //private void trev_recipeList_DragOver(object sender, DragEventArgs e)
        //{
        //    Point clientPoint = trev_recipeList.PointToClient(new Point(e.X, e.Y));

        //    // 检查是否接近边缘并触发滚动  
        //    if (clientPoint.Y < 50) // 接近顶部  
        //    {
        //        trev_recipeList.Top -= 50; // 向上滚动  
        //    }
        //    else if (clientPoint.Y > trev_recipeList.ClientSize.Height - 50) // 接近底部  
        //    {
        //        trev_recipeList.Top += 50; // 向下滚动  
        //    }

        //    // 需要在合适的位置重新绘制或处理，这里简单处理  
        //    // 实际应用中可能需要更复杂的逻辑来平滑滚动  
        //    trev_recipeList.Invalidate();
        //}
    }
}
