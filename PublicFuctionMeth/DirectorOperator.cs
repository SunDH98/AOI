using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PublicFuctionMeth
{
    public static class DirectorOperator
    {
        /// <summary>
        /// 删除文件夹
        /// </summary>
        /// <param name="dirPath"></param>
        /// <param name="mes"></param>
        /// <returns></returns>
        public static bool DeleteDirector(string dirPath, out string mes, bool setFileConfig = false)
        {
            mes = "";
            try
            {
                if (!Directory.Exists(dirPath))
                {
                    return true;//文件夹不存在，当删除完成
                }
                string[] files = Directory.GetFiles(dirPath);
                string[] dirs = Directory.GetDirectories(dirPath);

                foreach (string file in files)
                {
                    if (setFileConfig)
                    {
                        File.SetAttributes(file, FileAttributes.Normal); // 确保文件不是只读的  
                    }
                    File.Delete(file); // 删除文件  
                }

                foreach (string dir in dirs)
                {
                    DeleteDirectorItem(dir,out mes); // 递归删除每个子文件夹  
                }

                Directory.Delete(dirPath, false); // 删除空文件夹  
                return true;
            }
            catch (Exception ex)
            {
                mes += "删除文件夹:" + dirPath + "异常——" + ex.Message;
                return false;
            }
        }
        static bool DeleteDirectorItem(string dirPath, out string mes, bool setFileConfig = false)
        {
            mes = "";
            // 检查目录是否存在  
            if (!Directory.Exists(dirPath))
            {
                mes += "文件夹不存在:" + dirPath;
                return false;
            }
            // 获取文件夹内所有文件的列表  
            string[] files = Directory.GetFiles(dirPath);
            // 遍历文件并删除  
            foreach (string file in files)
            {
                try
                {
                    if (setFileConfig)
                    {
                        // 设置文件属性为正常，以防它是只读的  
                        File.SetAttributes(file, FileAttributes.Normal);
                    }
                
                    // 删除文件  
                    File.Delete(file);
                }
                catch (Exception ex)
                {
                    mes += "删除文件异常:" + file;
                    return false;
                }
            }
            // 获取文件夹内所有子文件夹的列表  
            string[] dirs = Directory.GetDirectories(dirPath);
            // 遍历子文件夹并递归删除它们的内容  
            foreach (string dir in dirs)
            {
                if (!DeleteDirectorItem(dir, out mes))
                {
                    return false;
                }
            }
            Directory.Delete(dirPath, false);
            return true;
        }
        /// <summary>
        /// 获取指定文件夹里的文件路径以及文件夹路径
        /// </summary>
        /// <param name="AimDirPath">要搜索的文件夹路径</param>
        /// <param name="productFiles">文件路径</param>
        /// <param name="DirPath">文件夹路径</param>
        /// <param name="mainPath">要搜索的文件夹路径(递归需要传入)</param>
        public static void GetFile(string AimDirPath, ref List<string> productFiles, ref List<string> DirPath, string mainPath)
        {
            //先判断当前路径下有无文件

            string[] filePaths = Directory.GetFiles(AimDirPath);
            if (filePaths.Length > 0)
            {
                //Thumbs.db
                for (int i = 0; i < filePaths.Length; i++)
                {
                    string str = filePaths[i].Substring(mainPath.Length);
                    if (str.Contains("Thumbs.db"))
                    {
                        continue;
                    }
                    productFiles.Add(str);
                }
            }

            string[] dirPath = Directory.GetDirectories(AimDirPath);
            if (dirPath.Length > 0)
            {
                for (int i = 0; i < dirPath.Length; i++)
                {
                    DirPath.Add(dirPath[i].Substring(mainPath.Length));
                    GetFile(dirPath[i], ref productFiles, ref DirPath, mainPath);
                }
            }


        }


        /// <summary>
        /// 移动文件夹至目标位置
        /// </summary>
        /// <param name="list_Files">要移动文件夹里的文件路径</param>
        /// <param name="list_DirPath">要移动文件夹里的文件夹路径</param>
        /// <param name="aimPath">移动的终点路径(不包含最后文件夹名)</param>
        /// <param name="newDirName">新文件夹名称</param>
        /// <param name="oriDirPath">要移动的文件夹路径</param>
        /// <param name="mes">信息</param>
        /// <returns>成功返回true</returns>
        public static bool CopyFileToSub(List<string> list_Files, List<string> list_DirPath, string aimPath, string newDirName, string oriDirPath, out string mes)
        {
            FileStream fs;
            mes = "";
            //已经连接的子机路径
            string cilentPath = "";
            try
            {
                cilentPath = aimPath + "\\" + newDirName;
                if (!Directory.Exists(cilentPath))
                {
                    Directory.CreateDirectory(cilentPath);
                }
                else
                {
                    Directory.Delete(cilentPath, true);
                    Directory.CreateDirectory(cilentPath);
                }
                foreach (string item in list_DirPath)
                {
                    if (!Directory.Exists(cilentPath + item))
                    {
                        Directory.CreateDirectory(cilentPath + item);
                    }
                    else
                    {
                        Directory.Delete(cilentPath + item, true);
                        Directory.CreateDirectory(cilentPath + item);
                    }
                }

                //0-ID名称  1.文件夹路径，文件路径都是在索引2后面
                for (int i = 0; i < list_Files.Count; i++)
                {
                    using (fs = File.Create(cilentPath + list_Files[i])) { }

                    File.Copy(oriDirPath + list_Files[i], cilentPath + list_Files[i], true);
                }
                mes += "已传送文件至" + aimPath;
                return true;
            }
            catch (Exception ex)
            {
                mes += "文件传输异常" + ex.ToString();
                return false;
            }

        }
        public static void ModifyDirName(string dirPath, string oldName, string newName)
        {
            if (Directory.Exists(dirPath + "\\" + oldName))
            {
                DirectoryInfo directoryInfo = new DirectoryInfo(dirPath + "\\" + oldName);
                directoryInfo.MoveTo(dirPath + "\\" + newName);
            }
        }


      

    }
}
