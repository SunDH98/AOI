using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PublicFuctionMeth
{
    public class DragableTree
    {
        CheckBox methIn;
        TreeView tree = null;
        TreeNode nodeInDrag = null;
        int Level = 1;
        public DragableTree(TreeView tree,CheckBox methIn,int level)
        {
            this.methIn = methIn;
            this.tree = tree;
            this.tree.AllowDrop = true;
            this.tree.HideSelection = false;
            this.tree.ItemDrag += Tree_ItemDrag;
            this.tree.DragDrop += (sender, e) => Tree_DragDrop(tree, nodeInDrag, e);
            this.tree.DragOver += (sender, e) => Tree_DragOver(tree, nodeInDrag, e);
            this.tree.DragLeave += (sender, e) => Tree_DragLeave(nodeInDrag);
            this.Level = level;
        }

        private void Tree_DragOver(object sender, TreeNode nodeInDrag, DragEventArgs e)
        {
            Point pointTarget = tree.PointToClient(new Point(e.X, e.Y));
            TreeNode nodeTarget = tree.GetNodeAt(pointTarget);
            tree.SelectedNode = nodeTarget;

            //if (methIn.Checked)
            {
                bool canDrop = true;
                if (nodeTarget != null && nodeTarget != nodeInDrag && nodeTarget != nodeInDrag.Parent)
                {
                    TreeNode parentNode = nodeTarget;
                    while (parentNode.Parent != null)
                    {
                        parentNode = parentNode.Parent;
                        if (parentNode == nodeInDrag)
                        {
                            canDrop = false;
                            break;
                        }
                    }
                }
                else
                {
                    canDrop = false;
                }

                if (canDrop)
                {
                    e.Effect = DragDropEffects.Move;
                    ColorToGray(nodeInDrag);
                }
                else
                {
                    e.Effect = DragDropEffects.None;
                    ColorToRed(nodeInDrag);
                }
            }
        
        }
        private void Tree_DragDrop(object sender,TreeNode nodeInDrag, DragEventArgs e)
        {
            Point pointTarget = tree.PointToClient(new Point(e.X, e.Y));
            TreeNode nodeTarget = tree.GetNodeAt(pointTarget);
            if (nodeTarget.Level < Level)
            {
                if (methIn.Checked)
                {
                    if (nodeInDrag.Parent == null)
                    {
                        tree.Nodes.Remove(nodeInDrag);
                    }
                    else
                    {
                        nodeInDrag.Parent.Nodes.Remove(nodeInDrag);
                    }
                    nodeTarget.Nodes.Add(nodeInDrag);
                }
                else
                {
                    if (nodeInDrag.Parent == null)
                    {
                        tree.Nodes.Remove(nodeInDrag);
                        tree.Nodes.Insert(nodeTarget.Index, nodeInDrag);
                       
                    }
                    else
                    {
                        TreeNode tn = (TreeNode)nodeInDrag.Parent;
                        tn.Nodes.Remove(nodeInDrag);
                        tn.Nodes.Insert(nodeTarget.Index, nodeInDrag);
                    }
                }

                nodeTarget.Expand();
                ColorToDefault(nodeInDrag);
            }
      
        }
        private void Tree_ItemDrag(object sender, ItemDragEventArgs e)
        {
            nodeInDrag = (TreeNode)e.Item;
            tree.DoDragDrop(e.Item, DragDropEffects.Move);
        }
        private void Tree_DragLeave(TreeNode nodeInDrag)
        {
            ColorToDefault(nodeInDrag);
        }

        internal static void ColorToRed(TreeNode nodeInDrag)
        {
            nodeInDrag.BackColor = Color.Pink;
            nodeInDrag.ForeColor = Color.Red;
        }
        internal static void ColorToGray(TreeNode nodeInDrag)
        {
            nodeInDrag.BackColor = Color.LightGray;
            nodeInDrag.ForeColor = SystemColors.ControlText;
        }
        internal static void ColorToDefault(TreeNode nodeInDrag)
        {
            nodeInDrag.BackColor = SystemColors.Window;
            nodeInDrag.ForeColor = SystemColors.ControlText;
        }
    }
}
