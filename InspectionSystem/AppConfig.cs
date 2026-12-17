using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace InspectionSystem
{
    public class ConfigFile
    {
        private string sFileFolder = @"C:\Users\Administrator\Desktop\中科\Products\";
        private string iProductID = "2";

        [CategoryAttribute("配置文件参数"), DisplayName("配置文件根目录")]
        public string FileFolder
        {
            get { return sFileFolder; }
            set { sFileFolder = value; }
        }

        [CategoryAttribute("配置文件参数"), DisplayName("配置文件ID")]
        public string ProductID
        {
            get { return iProductID; }
            set { iProductID = value; }
        }
    }

    public enum Metric
    {
        use_polarity,
        ignore_global_polarity,
        ignore_local_polarity,
        ignore_color_polarity
    }

    /// <summary>
    /// 创建Mark点模板窗体上的参数
    /// </summary>
    public class CreateShapeModelFormPara
    {
        /// <summary>
        /// 创建的模板示用来定位的还是Mark区域的模板
        /// </summary>
        public bool bLocationModel = false;
        /// <summary>
        /// 是否使用配置文件中的参数
        /// </summary>
        public bool bIsUseConfigFilePara = false;
        private int iNumLevels = 4;
        private double dScoreThd = 0.8; //
        private int iContrast = 30;
        private int iMinContrast = 10;
        private string msMetric = Enum.GetName(Metric.ignore_local_polarity.GetType(), Metric.ignore_local_polarity);

        [CategoryAttribute("创建模板参数"), DisplayName("示教层数: (单位：层)")]
        public int NumLevels
        {
            get { return iNumLevels; }
            set { iNumLevels = value; }
        }

        [CategoryAttribute("创建模板参数"), DisplayName("分数: (min=0,max=1)")]
        public double ScoreThd
        {
            get { return dScoreThd; }
            set { dScoreThd = value; }
        }

        [CategoryAttribute("创建模板参数"), DisplayName("对比度")]
        public int Contrast
        {
            get { return iContrast; }
            set { iContrast = value; }
        }

        [CategoryAttribute("创建模板参数"), DisplayName("最小对比度)")]
        public int MinContrast
        {
            get { return iMinContrast; }
            set { iMinContrast = value; }
        }

        [CategoryAttribute("创建模板参数"), DisplayName("极性")]
        public string sMetric
        {
            get { return msMetric; }
            set { msMetric = value; }
        }

    }

    /// <summary>
    /// 利用区域创建模板窗体的参数
    /// </summary>
    public class ModelMatchFormPara
    {
        /// <summary>
        /// 是否使用配置文件中的参数
        /// </summary>
        public bool bIsUseConfigFilePara = false;
        private int iContrast = 30;
        private int iMinContrast = 10;
        private double dScoreThd = 0.8; //
        private double mdMaxOverlap = 0;
        private int miSeparateRegionMinArea = 50;
        /// <summary>
        /// 用轮廓创建模板时的最小对比度
        /// </summary>
        private int miXldMinContrast = 30;
        private double dXldScoreThd = 0.8; //

        [CategoryAttribute("寻找模板参数"), DisplayName("分数: (min=0,max=1)")]
        public double ScoreThd
        {
            get { return dScoreThd; }
            set { dScoreThd = value; }
        }
        [CategoryAttribute("寻找轮廓模板参数"), DisplayName("分数: (min=0,max=1)")]
        public double XldScoreThd
        {
            get { return dXldScoreThd; }
            set { dXldScoreThd = value; }
        }
        [CategoryAttribute("寻找模板参数"), DisplayName("MaxOverlap: (min=0,max=1)")]
        public double dMaxOverlap
        {
            get { return mdMaxOverlap; }
            set { mdMaxOverlap = value; }
        }
        [CategoryAttribute("创建模板参数"), DisplayName("对比度")]
        public int Contrast
        {
            get { return iContrast; }
            set { iContrast = value; }
        }

        [CategoryAttribute("创建模板参数"), DisplayName("最小对比度)")]
        public int MinContrast
        {
            get { return iMinContrast; }
            set { iMinContrast = value; }
        }
        [CategoryAttribute("创建轮廓模板参数"), DisplayName("最小对比度)")]
        public int iXldMinContrast
        {
            get { return miXldMinContrast; }
            set { miXldMinContrast = value; }
        }
        [CategoryAttribute("分割区域参数"), DisplayName("分割区域最小面积)")]
        public int iSeparateRegionMinArea
        {
            get { return miSeparateRegionMinArea; }
            set { miSeparateRegionMinArea = value; }
        }
    }


    public class TestModelFormPara
    {
        private string sProductFullNamePath = @"C:\Users\Administrator\Desktop\中科\Products\1\\";
        
        [CategoryAttribute("配置文件参数"), DisplayName("配置文件全路径")]
        public string ProductFullNamePath
        {
            get { return sProductFullNamePath; }
            set { sProductFullNamePath = value; }
        }
    }


    public class PlayBackTestFormPara
    {
        private bool mbSaveInspDataFlag = false;
        private bool mbSaveLocationDataFlag = false;

        [CategoryAttribute("产品测试参数"), DisplayName("是否保存检测数据")]
        public bool bSaveInspDataFlag
        {
            get { return mbSaveInspDataFlag; }
            set { mbSaveInspDataFlag = value; }
        }

        [CategoryAttribute("产品测试参数"), DisplayName("是否保存定位数据")]
        public bool bSaveLocationDataFlag
        {
            get { return mbSaveLocationDataFlag; }
            set { mbSaveLocationDataFlag = value; }
        }
    }

    /// <summary>
    /// 程序中的一些配置参数文件
    /// </summary>
    public class AppConfig : IDisposable
    {
        [XmlIgnore]
        private bool disposed = false;

        public ConfigFile ConfigFile = new ConfigFile();
        public CreateShapeModelFormPara CreateShapeModelFormPara = new CreateShapeModelFormPara();
        public ModelMatchFormPara ModelMatchFormPara = new ModelMatchFormPara();
        public TestModelFormPara TestModelFormPara = new TestModelFormPara();
        public PlayBackTestFormPara PlayBackTestFormPara = new PlayBackTestFormPara();
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        // Dispose(bool disposing) executes in two distinct scenarios.
        // If disposing equals true, the method has been called directly
        // or indirectly by a user's code. Managed and unmanaged resources
        // can be disposed.
        // If disposing equals false, the method has been called by the
        // runtime from inside the finalizer and you should not reference
        // other objects. Only unmanaged resources can be disposed.
        protected virtual void Dispose(bool disposing)
        {
            // Check to see if Dispose has already been called.
            if (!this.disposed)
            {
                // If disposing equals true, dispose all managed
                // and unmanaged resources.
                if (disposing)
                {
                    // Dispose managed resources.
                }

                // Call the appropriate methods to clean up
                // unmanaged resources here.
                // If disposing is false,
                // only the following code is executed.

                // Note disposing has been done.
                disposed = true;

            }
        }
        //静态方法，放在那个类里面都可以
        public static void Serialize(string strFile, bool bSave, ref AppConfig p)
        {
            object obj = new object();
            lock (obj)
            {
                try
                {
                    XmlSerializer xs = new XmlSerializer(typeof(AppConfig));
                    if (bSave)
                    {
                        Stream stream = new FileStream(strFile, FileMode.Create, FileAccess.Write, FileShare.Read);
                        xs.Serialize(stream, p);
                        stream.Close();
                    }
                    else
                    {
                        //读取之前先释放已有的，如果涉及image，region等object，Dispose（）内部要特别处理好
                        p.Dispose();
                        Stream stream = new FileStream(strFile, FileMode.Open, FileAccess.Read, FileShare.Read);
                        p = xs.Deserialize(stream) as AppConfig;
                        stream.Close();
                    }
                }
                catch (FileNotFoundException) { }
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>路径，不包含文件名
        /// <param name="bSave"></param>
        /// <param name="configXML"></param>
        public static void SaveLoadAppConfigXML(string path, bool bSave, ref AppConfig configXML)
        {
            //确保save和load对应的文件名都一样
            string strFileName = path + "\\AppConfig.xml";
            //if (!Directory.Exists(m_ProjectFile)) Directory.CreateDirectory(m_ProjectFile);
            //当前目录是不是存在，不存在就创建
            //if (!File.Exists(strFileName))
            //{
            //    File.Create(strFileName);
            //    //mdatakeep = new SolutionProperty(); return; 
            //}
            AppConfig.Serialize(strFileName, bSave, ref configXML);
            //ProductConfig.ProductInfo.Serialize(strFileName, bSave, ref mProductInfo);

            return;
        }
    }
}
