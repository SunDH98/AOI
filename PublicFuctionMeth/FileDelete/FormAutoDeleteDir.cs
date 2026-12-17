using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PublicFuctionMeth.FileDelete
{

    public partial class FormAutoDeleteDir : Form
    {
        public FormAutoDeleteDir(FileDeleteManager fileDeleteManager)
        {
            InitializeComponent();
            this.FileDeleteManager = fileDeleteManager;
        }
        FileDeleteManager FileDeleteManager;

        private void FormAutoDeleteDir_Load(object sender, EventArgs e)
        {
            foreach (FileDeleteItem item in FileDeleteManager.fileDeleteItems)
            {
                lbx_autoDeleteDir.Items.Add(item.Describe+"||"+item.DeleteDirPath);
            }
            nud_deleteTimeHour.Value = FileDeleteManager.DeleteTimeHour;
            nud_deleteTimeMinute.Value = FileDeleteManager.DeleteTimeMinute;
        }

        private void btn_addDirPath_Click(object sender, EventArgs e)
        {
            if (fbg_selectDeleteDir.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                FileDeleteItem fileDeleteItem = new FileDeleteItem(fbg_selectDeleteDir.SelectedPath);
                FileDeleteManager.fileDeleteItems.Add(fileDeleteItem);
                lbx_autoDeleteDir.Items.Add(fileDeleteItem.Describe+"||"+fileDeleteItem.DeleteDirPath);

            }
        }

        private void btn_DeleteDirPath_Click(object sender, EventArgs e)
        {
            if (lbx_autoDeleteDir.SelectedIndex != -1)
            {
                FileDeleteManager.fileDeleteItems.RemoveAt(lbx_autoDeleteDir.SelectedIndex);
                lbx_autoDeleteDir.Items.RemoveAt(lbx_autoDeleteDir.SelectedIndex);
            }
            else
            {
                MessageBox.Show("未选择要删除的文件路径");
                return;
            }

        }

        private void nud_deleteTimeHour_ValueChanged(object sender, EventArgs e)
        {
            FileDeleteManager.DeleteTimeHour = (int)nud_deleteTimeHour.Value;
        }

        private void nud_deleteTimeMinute_ValueChanged(object sender, EventArgs e)
        {
            FileDeleteManager.DeleteTimeMinute = (int)nud_deleteTimeMinute.Value;
        }

        private void lbx_autoDeleteDir_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbx_autoDeleteDir.SelectedIndex != -1)
            {
                ppgt_fileDeleteItemParam.SelectedObject = FileDeleteManager.fileDeleteItems[lbx_autoDeleteDir.SelectedIndex];
            }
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
