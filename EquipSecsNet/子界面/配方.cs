using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace EquipSecsNet
{
    public partial class RecipeView : Form
    {
        string m_pRecipePath = "";        // 程式路径

        public RecipeView()
        {
            InitializeComponent();

            m_pRecipePath = JngSecs.pCfg.RecipePath;
            JngSecs.m_pSecs.SetRecipeDirectory(JngSecs.pCfg.RecipePath);      // 设置
            ResfeshRecipeList();       // 刷新
        }

        // 选择配方的路径
        private void buttonSelectRecipeDir_Click(object sender, EventArgs e)
        {
            string pRecipePath = ChooseFilePath();
            if (pRecipePath != null)
            {
                m_pRecipePath = pRecipePath;
                textBoxRecipeDir.Text = m_pRecipePath;

                ResfeshRecipeList();       // 刷新
                JngSecs.m_pSecs.SetRecipeDirectory(pRecipePath);      // 设置
            }
        }



        // 选择文件路径
        public static string ChooseFilePath(string pStartPath = null)
        {
            FolderBrowserDialog dialog = new FolderBrowserDialog();
            dialog.Description = "请选择文件夹";
            dialog.ShowNewFolderButton = true;
            dialog.SelectedPath = Directory.GetCurrentDirectory();
            if (pStartPath != null)
            {
                dialog.SelectedPath = pStartPath;
            }

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                return dialog.SelectedPath;
            }
            return null;
        }

        // 获取目录的当前目录文件
        public static List<string> GetDirAllFile(string pDir)
        {
            if (pDir == null)
            {
                return null;
            }

            try
            {
                // 遍历目录
                DirectoryInfo dir = new DirectoryInfo(pDir);
                FileInfo[] dirInfo = dir.GetFiles();
                List<string> fileList = new List<string>();

                for (int i = 0; i < dirInfo.Length; i++)
                {
                    if ((dirInfo[i].Attributes & FileAttributes.Hidden) != FileAttributes.Hidden)
                    {
                        fileList.Add(dirInfo[i].Name);
                    }
                }
                return fileList;
            }
            catch (Exception)
            {
            }
            return null;
        }

        // 刷新recipe目录
        private void buttonResfeshRecipeList_Click(object sender, EventArgs e)
        {
            ResfeshRecipeList();
        }

        // 刷新recipe目录
        void ResfeshRecipeList()
        {
            // 获取文件列表
            List<string> listFile = GetDirAllFile(m_pRecipePath);

            if (listFile != null)
            {
                listBoxProcessProgram.Items.Clear();
                for (int i = 0; i < listFile.Count; i++)
                {
                    listBoxProcessProgram.Items.Add(listFile[i]);
                }
            }
        }

        // 上传配方
        private void buttonUpload_Click(object sender, EventArgs e)
        {
            string ppid = GetCurSelReciptName();
            JngSecs.m_pSecs.ProcessProgramUpload(ppid);
        }

        //  下载配方
        private void buttonDownload_Click(object sender, EventArgs e)
        {
            string ppid = GetCurSelReciptName();
            JngSecs.m_pSecs.ProcessProgramDownload(ppid);            
        }

        // 选中的配方
        string GetCurSelReciptName()
        {
            if (listBoxProcessProgram.SelectedItems.Count > 0)
            {
                return listBoxProcessProgram.SelectedItem.ToString();
            }
            return "";
        }

        // 允许主机下载
        private void checkBoxAllowDowmload_CheckedChanged(object sender, EventArgs e)
        {
            JngSecs.m_pSecs.PPAllowHostDowmload(checkBoxAllowDowmload.Checked);   
        }

        // 配方存储方式。（打勾：配方是文件夹方式存储。不勾：配方是单个文件）
        private void checkBoxRecipeIsFile_CheckedChanged(object sender, EventArgs e)
        {
            JngSecs.m_pSecs.PPIsFolderDir(checkBoxRecipeIsFile.Checked);
        }
    }
}
