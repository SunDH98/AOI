using PublicFuctionMeth;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace FocusPointAutoCheck
{

    public class FocusPointAutoCheckParam
    {

        public enum StartCheckType
        {
            检测数目,
            时间间隔,
        }
        public enum 校准方式
        {
            回原偏移,
            添加补偿,
        }
        [XmlIgnore]
        private static string paramFileName = "AutoFocusCheckParam.xml";
        [CategoryAttribute("保存文件配置"), DisplayName("参数文件名")]
        public static string ParamFileName
        {
            get
            {
                return paramFileName;
            }
        }
        [XmlIgnore]
        private static string paramFileDir = "D:\\";
        [CategoryAttribute("保存文件配置"), DisplayName("参数文件夹路径")]
        public static string ParamFileDir
        {
            get
            {
                return paramFileDir;
            }
        }
        [XmlIgnore]
        public static string paramFilePath = "D:\\";
        [CategoryAttribute("保存文件配置"), DisplayName("参数文件路径")]
        public static string ParamFilePath
        {
            get
            {
                return paramFilePath;
            }
        }

        [CategoryAttribute("3.对焦参数"), DisplayName("载台行坐标")]
        public double FocusLocalRow { get; set; }
        [CategoryAttribute("3.对焦参数"), DisplayName("载台列坐标")]
        public double FocusLocalCol { get; set; }
        [CategoryAttribute("3.对焦参数"), DisplayName("载台转轴坐标")]
        public double FocusLocalRotatePoint { get; set; } = 0;
        [CategoryAttribute("3.对焦参数"), DisplayName("对焦基础高度")]
        public double SettingHeightFocusValue { get; set; } = 0;
        [CategoryAttribute("3.对焦参数"), DisplayName("允许进行补偿偏差值")]
        public double AllowAddOffsetValue { get; set; } = 0.001;
        [CategoryAttribute("3.对焦参数"), DisplayName("偏差校准方式")]
        public 校准方式 OffsetType { get; set; } = 校准方式.回原偏移;

        [CategoryAttribute("3.间隔设置"), DisplayName("间隔统计方式")]
        public StartCheckType CheckType { get; set; } = FocusPointAutoCheckParam.StartCheckType.检测数目;
        [CategoryAttribute("3.间隔设置"), DisplayName("数目间隔")]
        public int checkNumIntervel { get; set; } = 30;
        [CategoryAttribute("3.间隔设置"), DisplayName("时间间隔(分钟)")]
        public int checkIntervelMimute { get; set; } = 30;


        public bool mEnableAutoFocusValueCheck = false;
        [CategoryAttribute("1.基础参数配置"), DisplayName("启用焦距变化监测")]
        public bool EnableAutoFocusValueCheck
        {
            get
            {                                                                           
                return mEnableAutoFocusValueCheck;
            }
            set
            {
                mEnableAutoFocusValueCheck = value;
                if (value == false)
                {
                    CurFocusValueOffset = 0;
                }
            }
        }

        [CategoryAttribute("1.基础参数配置"), DisplayName("当前焦距误差补偿"), ReadOnly(true)]
        public double CurFocusValueOffset { get; set; } = 0;   

        [CategoryAttribute("2.监测文件配置"), DisplayName("启用监测数据记录至文件")]
        public bool EnableAutoFocusValueWriteFile { get; set; }

        [CategoryAttribute("2.监测文件配置"), DisplayName("文件路径")]
        public string FileDir { get; set; } = "D:\\FocusValueCheck";





        public bool SaveParam()
        {
            return XmlSerializer<FocusPointAutoCheckParam>.Save(this, paramFilePath);
        }
        public bool SaveParam(FocusPointAutoCheckParam upLoadDataFileParam, string path)
        {
            paramFilePath = path + "\\" + paramFileName;

            return XmlSerializer<FocusPointAutoCheckParam>.Save(upLoadDataFileParam, paramFilePath);
        }
        public static bool Load(string fileDir, out FocusPointAutoCheckParam item, out string mes)
        {
            item = null;
            mes = "";
            try
            {
                paramFileDir = fileDir;
                paramFilePath = fileDir + "\\" + paramFileName;

                XmlSerializer xs = new XmlSerializer(typeof(FocusPointAutoCheckParam));
                if (File.Exists(paramFilePath))
                {
                    Stream stream = new FileStream(paramFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                    item = xs.Deserialize(stream) as FocusPointAutoCheckParam;
                    stream.Close();
                }
                else
                {
                    item=new FocusPointAutoCheckParam();                                                            
                    mes += "加载上传参数文件路径不存在，位置:" + fileDir;
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                mes += "加载上传参数文件异常，加载位置:" + fileDir + "|||" + ex.Message;
                return false;
            }

        }
     
    }
}
