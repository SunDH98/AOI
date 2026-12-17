using LogNetD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Xml.Serialization;

namespace PublicFuctionMeth.FileDelete
{
    public class FileDeleteManager
    {
        /// <summary>
        /// 删除时间:时
        /// </summary>
        public int DeleteTimeHour { get; set; } = 8;
        /// <summary>
        /// 删除时间:分
        /// </summary>
        public int DeleteTimeMinute { get; set; } = 30;

        /// <summary>
        /// 删除的文件夹列表
        /// </summary>
        public List<FileDeleteItem> fileDeleteItems = new List<FileDeleteItem>();

    
        [XmlIgnore]
        public bool isAutoDeleteDir { get; set; } = false;

      
        /// <summary>
        /// 文件定期删除
        /// </summary>
        public void StartDeleteFile()
        {
            if (isAutoDeleteDir)
            {
                Log.Debug("定期删除文件进行中");
                return;
            }
            isAutoDeleteDir = true;
            if (fileDeleteItems.Count < 0)
            {
                Thread.Sleep(60000);
                Log.Debug("未设置需删除项,定期删除文件完成");
                isAutoDeleteDir = false;
                return;
            }
            foreach (FileDeleteItem item in fileDeleteItems)
            {
                if (!Directory.Exists(item.DeleteDirPath))
                {
                    continue;
                }
                try
                {
                    Log.Info("开始删除文件夹:" + item.DeleteDirPath);
                    DateTime nowTime = DateTime.Now;
                    #region 判断路径下是否存在过期的文件夹
                    int dirDeleteNum = 0;
                    if (item.IsDeleteDir)
                    {
                        DirectoryInfo directoryInfo = new DirectoryInfo(item.DeleteDirPath);
                        DirectoryInfo[] directoryInfos = directoryInfo.GetDirectories();
                        foreach (DirectoryInfo dirItem in directoryInfos)
                        {
                            if (item.SpecialDirs.Find(s => s.Name.Equals(dirItem.Name)) == null)
                            {
                                TimeSpan t = nowTime - dirItem.CreationTime;  //当前时间  减去 文件创建时间
                                int day = t.Days;
                                if (day >= item.SaveTime)   //保存的时间 ；  单位：天
                                {

                                    dirItem.Delete(true);  //删除超过时间的文件夹

                                    dirDeleteNum++;
                                }
                            }
                            else
                            {
                                Log.Info("特殊文件夹不删除:" + dirItem.Name);
                            }

                        }
                    }


                    #endregion
                    #region 判断路径下是否存在过期的文件
                    int fileDeleteNum = 0;
                    if (item.IsDeleteFile)
                    {
                        DirectoryInfo directoryInfo = new DirectoryInfo(item.DeleteDirPath);
                        FileInfo[] fileInfos = directoryInfo.GetFiles("*.*");
                        foreach (FileInfo fileItem in fileInfos)
                        {
                            TimeSpan t = nowTime - fileItem.CreationTime;  //当前时间  减去 文件创建时间
                            int day = t.Days;
                            if (day >= item.SaveTime)   //保存的时间 ；  单位：天
                            {
                                fileItem.Delete();  //删除超过时间的文件夹
                                fileDeleteNum++;
                            }
                        }
                    }
                    Log.Debug("删除文件夹:" + item.DeleteDirPath + "完成---删除文件夹数目:" + dirDeleteNum + "|*|删除文件数目:" + fileDeleteNum);
                    #endregion
                }
                catch (Exception ex)
                {
                    Log.Error("定期删除文件异常:" + item.DeleteDirPath + "|||" + ex.Message);
                }
           
            }
            Thread.Sleep(20000);
            isAutoDeleteDir = false;
            Log.Debug("定期删除文件完成");
        }
    }
  

    public class FileDeleteItem
    {
        public FileDeleteItem() { }
        public FileDeleteItem(string dirPath) { DeleteDirPath = dirPath; }
        [CategoryAttribute("删除配置"), DisplayName("删除文件夹")]
        public bool IsDeleteDir { get; set; } = true;
        [CategoryAttribute("删除配置"), DisplayName("删除文件")]
        public bool IsDeleteFile { get; set; } = true;
        /// <summary>
        /// 要删除的文件夹路径
        /// </summary>
        [CategoryAttribute("删除配置"), DisplayName("删除路径")]
        public string DeleteDirPath { get; set; } = "";
        /// <summary>
        /// 文件保存天数
        /// </summary>
        [CategoryAttribute("删除配置"), DisplayName("保存天数")]
        public int SaveTime { get; set; } = 7;
    
        [CategoryAttribute("删除配置"), DisplayName("描述")]
        public string Describe { get; set; } = "Null";
        [CategoryAttribute("删除配置"), DisplayName("特殊文件夹不删")]
        public List<SpecialDir> SpecialDirs { get; set; } = new List<SpecialDir>();
     
        public class SpecialDir
        {
            public SpecialDir()
            {
            }
            public SpecialDir(string describe, string dirName)
            {
                Describe = describe;
                Name = dirName;
            }
            [CategoryAttribute("删除配置"), DisplayName("描述")]
            public string Describe { get; set; } = "Null";
            [CategoryAttribute("删除配置"), DisplayName("特殊文件名")]
            public string Name { get; set; } = "DefaultCasset";
        }
    }
}
