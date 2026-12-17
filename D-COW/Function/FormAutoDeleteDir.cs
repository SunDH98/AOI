using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace D_AOISystem
{

    public partial class FormAutoDeleteDir : Form
    {
        public FormAutoDeleteDir(DirDelete dirDelete)
        {
            InitializeComponent();
            this.dirDelete = dirDelete;
        }
        DirDelete dirDelete;

        private void FormAutoDeleteDir_Load(object sender, EventArgs e)
        {
            foreach (string item in dirDelete.DeleteDirs)
            {
                lbx_autoDeleteDir.Items.Add(item);
            }
            nud_saveDay.Value = dirDelete.SaveTime;
            nud_deleteTimeHour.Value = dirDelete.DeleteTimeHour;
            nud_deleteTimeMinute.Value = dirDelete.DeleteTimeMinute;
        }

        private void btn_addDirPath_Click(object sender, EventArgs e)
        {
            
            if (fbg_selectDeleteDir.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                lbx_autoDeleteDir.Items.Add(fbg_selectDeleteDir.SelectedPath);
            }
        }

        private void btn_saveSetting_Click(object sender, EventArgs e)
        {
            if (lbx_autoDeleteDir.Items.Count > 0)
            {
                dirDelete.SaveTime = (int)nud_saveDay.Value;
                dirDelete.DeleteDirs.Clear();
                foreach (var item in lbx_autoDeleteDir.Items)
                {
                    dirDelete.DeleteDirs.Add(item.ToString());
                }
            }
            else
            {
                if (DialogResult.OK== MessageBox.Show("文件列表为空，是否保存", "提示", MessageBoxButtons.YesNo))
                {
                    dirDelete.SaveTime = (int)nud_saveDay.Value;
                    dirDelete.DeleteDirs.Clear();
                } 
                else
                {
                    return;
                }
            }
            MessageBox.Show("设置成功");
        }

        private void btn_DeleteDirPath_Click(object sender, EventArgs e)
        {
            object item = lbx_autoDeleteDir.SelectedItem;
            if (item == null)
            {
                MessageBox.Show("选择要删除的文件路径");
                return;
            }

            string itemName = item.ToString();
            if (dirDelete.DeleteDirs.Contains(itemName))
            {
                dirDelete.DeleteDirs.Remove(itemName);
                lbx_autoDeleteDir.Items.Remove(item);
            }
            else
            {
                lbx_autoDeleteDir.Items.Remove(item);
            }

        }

        private void nud_deleteTimeHour_ValueChanged(object sender, EventArgs e)
        {
            dirDelete.DeleteTimeHour = (int)nud_deleteTimeHour.Value;
        }

        private void nud_deleteTimeMinute_ValueChanged(object sender, EventArgs e)
        {
            dirDelete.DeleteTimeMinute = (int)nud_deleteTimeMinute.Value;
        }
    }
    public class DirDelete
    {
        /// <summary>
        /// 要删除的文件夹列表
        /// </summary>
        public List<string> DeleteDirs = new List<string>();
        /// <summary>
        /// 文件保存天数
        /// </summary>
        public int SaveTime = 7;
        /// <summary>
        /// 删除时间:时
        /// </summary>
        public int DeleteTimeHour;
        /// <summary>
        /// 删除时间:分
        /// </summary>
        public int DeleteTimeMinute;
    }
}
