using DataStructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace PublicFuctionMeth
{
    public class GenMapNameAdd
    {

        public enum AppendType
        {
            片号,
            镭刻码,
            站点,
            工序,
            品名,
            批号,
            月日时分秒,
            年月日时分秒,
            机台号,
            LotNumber,
        }
        [XmlIgnore]
        private static string paramFileName = "GenMapNameParam.xml";
        [XmlIgnore]
        private static string paramFileDir = "D:\\";
        [XmlIgnore]
        public static string paramFilePath = "D:\\";

        [DisplayName("连接符号")]
        public string AppendSymbol { set; get; } = "-";
        [DisplayName("后缀")]
        public string Subffix { set; get; } = ".bmp";
        [DisplayName("显示合档结果")]
        public bool ShowCombineResult { get; set; } = false;
        [DisplayName("显示合档结果字体大小")]
        public int ShowCombineResultSize { get; set; } = 3;
        [DisplayName("添加内容")]
        public List<AppendType> appendTypes { get; set; } = new List<AppendType>();



        public bool SaveParam(GenMapNameAdd  genMapNameAdd)
        {
            return XMLSerializer<GenMapNameAdd>.Save(genMapNameAdd, paramFilePath);
        }
        public bool SaveParam(GenMapNameAdd genMapNameAdd,string path)
        {
            paramFilePath = paramFileDir + "\\" + paramFileName;
            return XMLSerializer<GenMapNameAdd>.Save(genMapNameAdd, paramFilePath);
        }
        public static GenMapNameAdd Load(string fileDir)
        {
            paramFileDir = fileDir;
            paramFilePath = paramFileDir + "\\" + paramFileName;

            try
            {
                XmlSerializer xs = new XmlSerializer(typeof(GenMapNameAdd));
                GenMapNameAdd item = null;
                if (File.Exists(paramFilePath))
                {
                    Stream stream = new FileStream(paramFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                    item = xs.Deserialize(stream) as GenMapNameAdd;
                    stream.Close();
                }
                else
                {
                    System.Windows.Forms.MessageBox.Show("加载Map编辑参数文件路径不存在，位置:" + fileDir);
                    item = new GenMapNameAdd();
                }
                return item;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("加载Map编辑参数文件异常，加载位置:" + fileDir);
                System.Windows.Forms.MessageBox.Show("加载Map编辑参数文件异常" + ex.ToString());
                return new GenMapNameAdd();
            }
        
        }

        public static bool Load(string fileDir, out GenMapNameAdd item, out string mes)
        {
            item = null;
            mes = "";
            try
            {
                paramFileDir = fileDir;
                paramFilePath = fileDir + "\\" + paramFileName;

                XmlSerializer xs = new XmlSerializer(typeof(GenMapNameAdd));
                if (File.Exists(paramFilePath))
                {
                    Stream stream = new FileStream(paramFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                    item = xs.Deserialize(stream) as GenMapNameAdd;
                    stream.Close();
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
                return false;
            }

        }
    }
}
