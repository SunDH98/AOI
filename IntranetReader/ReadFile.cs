using CTCPSocket;
using IntranetReader.FileType;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace IntranetReader
{
    [XmlInclude(typeof(FileType.JXQZReader))]
    [XmlInclude(typeof(FileType.AoYangReader))]
    [XmlInclude(typeof(FileType.HBSAReader))]
    [XmlInclude(typeof(FileType.SanAnReader))]
    [XmlInclude(typeof(FileType.XMQZReader))]
    [XmlInclude(typeof(FileType.YZQZReader))]
    [XmlInclude(typeof(FileType.NCZCReader))]
    [XmlInclude(typeof(FileType.SQJC_COTReader))]
    [XmlInclude(typeof(FileType.XMQZ_COTReader))]
    [XmlInclude(typeof(FileType.XMYT_Reader))]
    [XmlInclude(typeof(FileType.AoYang_COTReader))]
    [XmlInclude(typeof(FileType.NCKX_COTReader))]
    public abstract class ReadFile
    {
        #region
        public virtual bool ReadByScan(string ScanMes, string machineID, int waferLayNo, bool isInverse, ref string mes, out List<string> data, out string headText)
        {
            data = new List<string>();
            headText = "";
            return false;
        }

        public virtual bool ReadByScan(List<string> ScanMes, int waferLayNo, bool isInverse, ref string mes, out List<CassetReadData> cassetReadDatas)
        {
            cassetReadDatas = new List<CassetReadData>();
            return false;
        }
        #endregion

        #region
        public virtual bool ReadByScan(List<string> ScanMeses, string EQPID, string OPID, int Port, int waferLayNo, bool isInverse, ref string mes, out List<CassetReadData> cassetReadDatas, out FileType.CPortParam portParam)
        {
            cassetReadDatas = new List<CassetReadData>();
            portParam = new FileType.CPortParam();

            return false;
        }

        public virtual bool ReadByScan(string ScanMes, string EQPID, string OPID, int Port, int waferLayNo, bool isInverse, ref string mes, out List<string> data, out string headText, out FileType.CPortParam portParam)
        {
            data = new List<string>();
            headText = "";
            portParam = new FileType.CPortParam();
            return false;
        }
        #endregion

        public virtual bool ReadByFilePath(string filePath, ref string mes, out List<string> data, out string headText)
        {
            data = new List<string>();
            headText = "";
            return false;
        }
        public virtual bool FindRecipe(List<string> data, ref string ErrorMes, BindingList<string> HaveRecipe, out List<string> recipes)
        {
            recipes = new List<string>();

            return false;
        }
        public virtual bool FindRecipe(List<CassetReadData> cassetReadDatas, ref string ErrorMes, BindingList<string> HaveRecipe, out List<string> recipes)
        {
            recipes = new List<string>();

            return false;
        }
        public virtual ReadFileParam GetFileParam()
        {
            return null;
        }

        public virtual bool GetDirInfo(ref string mes)
        {
            return false;
        }

    }


    [XmlInclude(typeof(FileType.HBSAReadFileParam))]
    [XmlInclude(typeof(FileType.AoYangReadFileParam))]
    [XmlInclude(typeof(FileType.JXQZReadFileParam))]
    [XmlInclude(typeof(FileType.QZSanAnReadFileParam))]
    [XmlInclude(typeof(FileType.XMQZReadFileParam))]
    [XmlInclude(typeof(FileType.YZQZReadFileParam))]
    [XmlInclude(typeof(FileType.SQJC_COTReadFileParam))]
    [XmlInclude(typeof(FileType.XMQZ_COTReadFileParam))]
    [XmlInclude(typeof(FileType.XMYT_ReadFileParam))]
    [XmlInclude(typeof(FileType.AoYang_COTReadFileParam))]
    public class ReadFileParam
    {
        [CategoryAttribute("基础配置"), DisplayName("是否从Mes获取调档数据")]
        public bool IsToReadByMes { get; set; } = false;

        [CategoryAttribute("1.1:品名获取配置"), DisplayName("从调档数据获取配方")]
        public bool FindRecipeFromFile { get; set; } = false;

        [CategoryAttribute("1.1:品名获取配置"), DisplayName("品名列索引")]
        public int RecipeIndex { get; set; } = 3;
        [CategoryAttribute("1.1:品名获取配置"), DisplayName("品名添加站点")]
        public bool RecipeAddStationName { get; set; } = true;
        [CategoryAttribute("1.1:品名获取配置"), DisplayName("品名添加信息分割符")]
        public string RecipeAddSymbol { get; set; } = "_";

        [CategoryAttribute("1.2:料号获取配置"), DisplayName("从调档数据获取料号")]
        public bool FindDeviceNameFromFile { get; set; } = false;
        [CategoryAttribute("1.2:料号获取配置"), DisplayName("品名列索引")]
        public int DeviceNameIndex { get; set; } = 3;
     
        [CategoryAttribute("1.3:料片尺寸获取配置"), DisplayName("从配方获取尺寸")]
        public bool FindWaferSizeFromRecipe { get; set; } = false;
        [CategoryAttribute("1.3:料片尺寸获取配置"), DisplayName("料片尺寸列索引")]
        public int WaferSizeIndex { get; set; } = 3;

        [CategoryAttribute("1.4数据获取配置"), DisplayName("系统指定抽料")]
        public bool IsInspectJudge { get; set; } = false;
        [CategoryAttribute("1.4数据获取配置"), DisplayName("抽测列索引")]
        public int InspectJudgeIndex { get; set; } = 5;
        [CategoryAttribute("1.4数据获取配置"), DisplayName("镭刻ID列索引")]
        public int WaferIDIndex { get; set; } = 4;
        [CategoryAttribute("1.4数据获取配置"), DisplayName("片号ID列索引")]
        public int WaferNameIndex { get; set; } = 0;
        [CategoryAttribute("1.4数据获取配置"), DisplayName("站点列索引")]
        public int WaferStationIndex { get; set; } = 7;
        [CategoryAttribute("1.4数据获取配置"), DisplayName("芯片刻号列索引,-1不读取")]
        public int ICChipIndex { get; set; } = 5;
        [CategoryAttribute("1.4数据获取配置"), DisplayName("产品类型列索引，-1不读取")]
        public int ProductIndex { get; set; } = 6;
        [CategoryAttribute("1.4数据获取配置"), DisplayName("产品料号列索引，-1不读取")]
        public int DeviceNameIDIndex { get; set; } = -1;



        [CategoryAttribute("2.批号文件配置"), DisplayName("文件后缀")]
        public string FileSuffix { get; set; } = ".csv";
        [CategoryAttribute("2.批号文件配置"), DisplayName("分割符")]
        public char Decollator { get; set; } = ',';
        [CategoryAttribute("2.批号文件配置"), DisplayName("数据起始行")]
        public int FirstDataIndex { get; set; } = 10;
        [CategoryAttribute("2.批号文件配置"), DisplayName("标题行")]
        public int HeadTextIndex { get; set; } = 10;


    }
    public enum FileEncodingType
    {
        UTF7,
        BigEndianUnicode,
        Unicode,
        Default,
        ASCII,
        UTF8,
        UTF32,
    }

    public enum MesTcpOperaCommand
    {
        获取批号数据,
        开始运行,
        结束运行,
        单片开始,
        单片结束,
    }
    public enum MesRequestDataType
    {
        CurrentInputID = 1,
        SelectedProcessPort,
        CurrentProcessRecipe,
        CurrentProductId,
        EstimatedProcessEndTime,
        RSOL,
        state,
        alarm,
    }
    public delegate bool E_RequestDataHandle(string EQPID, string OPID, int Port, int tid, List<MesRequestDataType> mesRequestDataTypes);
    public interface IUseTcpConnect
    {
        bool SetLog(LogNetD.ILogNet LogNet);
        /// <summary>
        /// 获取服务器对象
        /// </summary>
        /// <returns></returns>
        CTCPSever GetMesTcpObj();
        /// <summary>
        /// 注册接受信息事件
        /// </summary>
        /// <param name="mesData"></param>
        /// <returns></returns>
        bool RegisterMesReceive(Action<TCPSocket.SocketHelper.Sockets> mesData);
        /// <summary>
        /// 更新tcp配置，注册内部回调
        /// </summary>
        /// <returns></returns>
        bool UpdataTcpConfig();
        /// <summary>
        /// 开始监听
        /// </summary>
        /// <returns></returns>
        bool StartTcpListen();

        bool StopTcp();
        /// <summary>
        /// 根据扫描ID获取厂内数据
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="Recipes"></param>
        /// <param name="headText"></param>
        /// <returns></returns>
        bool GetMesDataByScanID(string EQPID, string OPID, int Port, List<string> lots, bool isInverse, ref string mes, out List<string> data, out string headText, out List<CProductID> cProductIDs);
        bool GetMesDataByScanID(string EQPID, string OPID, int Port, List<string> ScanMes, bool isInverse, ref string mes, out List<CassetReadData> cassetReadDatas, out List<CProductID> cProductIDs);
        /// <summary>
        /// 根据扫描ID获取厂内数据
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="Recipes"></param>
        /// <param name="headText"></param>
        /// <returns></returns>
        bool SendTcpCommand(MesTcpOperaCommand operaCommand, ref string mes, string machineID, string curlotID, string opID, string portID, string waferID, List<CProductID> cProductIDs, string stepName, object[] param);
        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="mes"></param>
        /// <returns></returns>
        bool SendMesToClient(string mes);


    }
}
