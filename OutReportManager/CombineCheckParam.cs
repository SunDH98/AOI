using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.ComponentModel;
using System.IO;

namespace OutReportManager
{
    public enum CombinecCheckType
    {
        固定空洞位检测,
        空洞位置自检,
        Map重合度检测,
    }

    public enum 空洞位置自检类型
    {
        合档后空洞区宽高,
        合档后多余晶粒数目占比,
    }
    public enum 固定空洞判断方式
    {
        单空洞区域判断,
        总空洞区域判断,

    }

    public class CombineCheckParam
    {
     
        public CombineCheckParam() { }
        public CombineCheckParam(string name)
        {
            Name = name;
        }

        [XmlElement("Name"), DisplayName("1.1:名称"), CategoryAttribute("1.:基础参数")]
        public string Name { get; set; }

        [XmlElement("Enable"),DisplayName("1.2:启用"), CategoryAttribute("1.:基础参数")]
        public bool Enable { get; set; } = false;
        [XmlElement("CheckType"),DisplayName("1.3:自检方式类型"), CategoryAttribute("1.:基础参数")]
        public CombinecCheckType CombinecCheckType { get; set; } = CombinecCheckType.空洞位置自检;
        [XmlElement("CombineCheckNum"), DisplayName("1.4:启用判断 理论颗粒数目"), CategoryAttribute("1.:基础参数")]
        public long CombineCheckNum { get; set; } = 10;
        [CategoryAttribute("1.:基础参数"), DisplayName("无空洞直接异常")]
        public bool SetEmptyWhenEmptyless { set; get; } = false;


        [CategoryAttribute("2:空洞位置自检参数"), DisplayName("轮廓内缩")]
        public int BorderRemove { set; get; } = 2;
        [CategoryAttribute("2:空洞位置自检参数"), DisplayName("标记点面积")]
        public int MarkArea { set; get; } = 2;
        [CategoryAttribute("2:空洞位置自检参数"), DisplayName("边缘突出宽高过滤大小(不能大于空洞的宽高的一半)")]
        public int BorderSizeFilter { set; get; } = 0;



        [CategoryAttribute("2:空洞位置自检参数"), DisplayName("空洞位置自检类型")]
        public 空洞位置自检类型 emptyHoleCheckType { set; get; } = 空洞位置自检类型.合档后空洞区宽高;

        [CategoryAttribute("2:空洞位置自检参数"), DisplayName("多余晶粒占比")]
        public double ErrorMarkRation { set; get; } = 0.1;

        [CategoryAttribute("2:空洞位置自检参数"), DisplayName("多余晶粒占比")]
        public double NumRation { set; get; } = 0.1;


        [CategoryAttribute("3:固定空洞位检测"), DisplayName("卡控空洞总数目")]
        public int JudgeHoleNum { set; get; } = 2;
        [CategoryAttribute("3:固定空洞位检测"), DisplayName("卡控空洞总数目")]
        public 固定空洞判断方式 固定空洞判断方式 { set; get; } = 固定空洞判断方式.总空洞区域判断;


        [CategoryAttribute("4:Map重合度检测"), DisplayName("允许重合度")]
        public double AllowOverLap { set; get; } = 0.8;



        /// <summary>
        /// 空洞整体判断
        /// </summary>
        public bool judgeHoleAll = true;


        public BindingList<CheckHoleArea> checkHoleAreas = new BindingList<CheckHoleArea>();


        public int RowIndex = 9;
        public int ColIndex = 8;
        public int BinIndex = 3;
        public int StartIndex = 1;


     


    }

    public class CheckHoleArea
    {
        public CheckHoleArea() { }
        public CheckHoleArea(string name)
        {
            Name = name;
        }
        public string Name { get; set; }
        public List<CheckChipPoint> checkChipPoints = new List<CheckChipPoint>();
    }

    public class CheckChipPoint
    {
        [DisplayName("行坐标")]
        public int Row { get; set; }
        [DisplayName("列坐标")]
        public int Col { get; set; }
    }


    public class CombineCheckParamCol
    {
        [XmlIgnore]
        public static string paramFileName = "CombineCheckParamCol.xml";

 
        public string paramFilePath = "";

        public List<CombineCheckParam> combineCheckParams = new List<CombineCheckParam>();

        public bool SaveParam(CombineCheckParamCol obj, string path)
        {
            string paramFilePath = path + "\\" + paramFileName;

            return PublicFuctionMeth.XmlSerializer<CombineCheckParamCol>.Save(obj, paramFilePath);
        }
        public bool SaveParamSelf()
        {
            if (paramFileName != string.Empty)
            {
                PublicFuctionMeth.XmlSerializer<CombineCheckParamCol>.Save(this, paramFilePath);
                return true;
            }
            else
            {
                return false;
            }


        }
        public static bool Load(string fileDir, out CombineCheckParamCol item, out string mes)
        {
            item = null;
            mes = "";
            try
            {
                string paramFilePath = fileDir + "\\" + paramFileName;

                XmlSerializer xs = new XmlSerializer(typeof(CombineCheckParamCol));
                if (File.Exists(paramFilePath))
                {
                    Stream stream = new FileStream(paramFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                    item = xs.Deserialize(stream) as CombineCheckParamCol;
                    stream.Close();
                    item.paramFilePath = paramFilePath;
                }
                else
                {
                    mes += "加载上传参数文件路径不存在，位置:" + fileDir;
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                mes += "加载上传参数文件异常，加载位置:" + fileDir + "|||" + ex.Message;
                item = null;
                return false;
            }

        }
        public static CombineCheckParamCol Load(string fileDir)
        {
            try
            {

                string paramFilePath = fileDir + "\\" + paramFileName;

                XmlSerializer xs = new XmlSerializer(typeof(CombineCheckParamCol));
                CombineCheckParamCol item = null;
                if (File.Exists(paramFilePath))
                {
                    Stream stream = new FileStream(paramFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                    item = xs.Deserialize(stream) as CombineCheckParamCol;
                    stream.Close();
                    item.paramFilePath = paramFilePath;
                }
                else
                {
                    System.Windows.Forms.MessageBox.Show("合档自检参数文件路径不存在，位置:" + fileDir);
                    item = new CombineCheckParamCol();
                    item.paramFilePath = paramFilePath;
                }

                return item;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("合档自检参数文件异常，加载位置:" + fileDir);
                System.Windows.Forms.MessageBox.Show("合档自检参数文件异常" + ex.ToString());
                return null;
            }

        }
    }
}
