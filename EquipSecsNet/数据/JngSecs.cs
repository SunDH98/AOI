using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SecsEquip;
using IniFile;
using System.ComponentModel;
using System.Windows.Forms;

namespace EquipSecsNet
{


    public enum VariableEnum
    {
        PreProcessState = 10000,        // 设备处理状态,上一次
        ProcessState = 10001,           // 设备处理状态
        Barcode = 10010,                // 条码
        RecipeName = 10011,             // 配方名称
        EquipmentAirPressure = 10012,   // 设备气压
        ProcessPower = 10020,           // 加工功率
        ProcessVoltage = 10021,         // 加工电压
    }

    public enum ConstantEnum
    {
        EquipName = 20000,              // 设备名称
        HeatEngineTime = 20001,         // 热机时间
    }

    // 事件枚举
    public enum EventEnum
    {
        ProceesStateChange = 9000,          // 设备状态发生改变
        WorkStart = 10000,                  // 开始作业
        WorkComplate = 10001,               // 作业完成
        LoadStart = 10002,                  // 上料开始（一筐料）
        LoadComplate = 10003,               // 上料完成（一筐料）
        ReadBarcodeStart = 10004,           // 读取条码开始
        ReadBarcodeSucceed = 10005,         // 读取条码成功
        RecipeChangeStart = 10006,          // 配方切换开始
        RecipeChangeComplate = 10007,       // 配方切换完成
        ProceesStart = 10008,               // 处理开始（单片料）
        ProceesComplate = 10009,            // 处理完成（单片料）   

    }

    // 警报枚举
    public enum AlarmEnum
    {
        EquipInitFail = 20000,              // 设备初始化失败
        AxisMoveFail = 20001,               // 运动轴移动失败
        CCDError = 20002,                   // 视觉CCD出错
        RecipeCannotChangeInWork = 20003,   // 配方不能切换，因为在作业
    }

    // 设备的处理状态,用户可以自定义增删修
    public enum ProcessState
    {
        INIT = 0,                // 初始化
        IDEL = 1,                // 空闲
        IDLE_WITH_ALARMS = 2,
        SETTING_UP = 3,
        LOAD = 4,
        PROCESSING = 5,
        UNLOAD = 6,
        PAUSED = 7,
        ALARM_PAUSED = 8,

    }

    public class SecsConfig
    {
        public int ControlModel = 0;
        public int EnableCommunication = 0;
        public string pIpAddress = "0.0.0.0";  // TCP/IP地址
        public int nPort = 5555;               // TCP/IP端口号
        public int bPassive = 0;           // 1：被动，0：主动
        public int nDeviceID = 0;              // 设备ID
        public int bEnableLog = 0;         // 启用日志
        public string RecipePath = "E:\\RecipeParam";
        public string MDLN = "HansAOI";
        public string SOFTREV = "V3.4.6.8";
        public int nT1 = 45000;                // 超时
        public int nT2 = 10000;                // 超时
        public int nT3 = 45000;                // 超时
        public int nT4 = 10000;                // 超时
        public int nT5 = 10000;                // 超时
        public int nT6 = 5000;                 // 超时
        public int nT7 = 10000;                // 超时
        public int nT8 = 10000;                // 超时
    }


    // SECS操作对象，用户可以不用static方法
    // CSecsEquip 实例化1个对象，就是1个SECS/GEM通讯
    public class JngSecs
    {

        public SecsGemState secsGemState = new SecsGemState();
        // 实例化对象
        static public CSecsEquip m_pSecs
        {
            get
            {
                if (m_pInsideSecs == null)
                {
                    m_pInsideSecs = new CSecsEquip();
                    InitSecsObj();
                }
                return m_pInsideSecs;
            }
        }
        static private CSecsEquip m_pInsideSecs = null;     // 金南瓜SECS通讯对象
        public static SecsConfig pCfg;

        public static void InitSecsObj()
        {
            RcResult rc = JngSecs.m_pSecs.start();
            if (rc.rc != 0)
            {
                MessageBox.Show("连接SECS错误:" + rc.ToString());
            }

            m_pInsideSecs.LoadDataByCsvFile();        // 加载SECS的配置参数（）                 
                                                      // JngSecs.m_pSecs.LoadProtocolConfig();		// 加载SECS的协议参数（SECS的格式、功能、类型等） 


            SecsConfig pCfg = JngSecs.LoadSecsConfig();

            // 通讯参数可以配置为
            m_pInsideSecs.SetIP(pCfg.pIpAddress);      //  被动模式建议IP地址设为0.0.0.0
            m_pInsideSecs.SetPort(pCfg.nPort);
            m_pInsideSecs.SetPassive(true);
            m_pInsideSecs.SetDeviceID(pCfg.nDeviceID);
            m_pInsideSecs.SetEnableLog(pCfg.bEnableLog == 1 ? true : false); // 启用SECS运行LOG
            m_pInsideSecs.SetT3(pCfg.nT3);
            m_pInsideSecs.SetT4(pCfg.nT4);
            m_pInsideSecs.SetT5(pCfg.nT5);
            m_pInsideSecs.SetT6(pCfg.nT6);
            m_pInsideSecs.SetT7(pCfg.nT7);
            m_pInsideSecs.SetMDLN(pCfg.MDLN);
            m_pInsideSecs.SetSOFTREV(pCfg.SOFTREV);


            //m_pInsideSecs.VariableSet(230, "HANSAOI");
            //m_pInsideSecs.VariableSet(231, "3.4.6.8");

            m_pInsideSecs.PPAllowHostDowmload(false);
            m_pInsideSecs.PPIsFolderDir(true);

            JngSecs.m_pSecs.SetEnableLog(pCfg.bEnableLog == 1 ? true : false);

            // m_pSecs.m_pOnClock 该函数已经内置设置

            //m_pInsideSecs.VariableAdd(230, "MDLN", "", "A", "ttest", "");
            //m_pInsideSecs.VariableSetMethod(230, false);
        }
        #region Secs回调
        [Description("通讯状态改变")]
        void OnCommStateEventHandler(object sender, CommStateEventArgs e)
        {
            secsGemState.CommunicationState = e.nState.ToString();
        }

        [Description("控制状态改变")]
        void OnControlStateEventHandler(object sender, ControlStateEventArgs e)
        {
            secsGemState.ControlState = e.nState.ToString();
        }
        [Description("委托方式获取变量")]
        public string OnVariableValueHandler(object sender, VariableValueEventArgs e)
        {
            string pValue = "";

            // 返回VID的值
            switch (e.VID)
            {
                case 10001: pValue = "1"; break;
                case 10002: pValue = "13"; break;
                case 10003: pValue = "test"; break;
                case 10004:      // L数据类型(1层结构)
                    {

                        List<string> listData = new List<string>();
                        string nBarCode = CListOperate.listJoin("A", "123Code");     // 添加个子属性 
                        string pData2 = CListOperate.listJoin("A", "iik");     // 添加个子属性 
                        string pData3 = CListOperate.listJoin("HEX", "32EF29AX");     // 添加个子属性,HEX带的数据要偶数 

                        listData.Add("L");          // list数据
                        listData.Add(nBarCode);     // 跟随的子数据
                        listData.Add(pData2);     // 跟随的子数据
                        listData.Add(pData3);     // 跟随的子数据

                        pValue = CListOperate.listJoin(listData);
                    }
                    break;
                case 10005:      // L数据类型(2层结构)
                    {
                        //  L
                        //      L
                        //          A LOTIDA
                        //          A PROCESSIDA
                        //          A PRODUTA
                        //      L
                        //          A LOTIDB
                        //          A PROCESSIDB
                        //          A PRODUTB
                        //
                        List<string> listDataTopLevel = new List<string>();
                        List<string> listData1 = new List<string>();
                        List<string> listData2 = new List<string>();
                        string pLotID = CListOperate.listJoin("A", "lotA");     // 添加个子属性 
                        string pProcessID = CListOperate.listJoin("A", "proceeIDA");     // 添加个子属性 
                        string pProdutID = CListOperate.listJoin("A", "ProdutA");     // 添加个子属性 

                        // 1子层的内容 
                        listData1.Add("L");          // list数据
                        listData1.Add(pLotID);     // 跟随的子数据
                        listData1.Add(pProcessID);       // 跟随的子数据
                        listData1.Add(pProdutID);       // 跟随的子数据

                        pLotID = CListOperate.listJoin("A", "lotB");     // 添加个子属性 
                        pProcessID = CListOperate.listJoin("A", "proceeIDB");     // 添加个子属性 
                        pProdutID = CListOperate.listJoin("A", "ProdutB");     // 添加个子属性 

                        // 2子层的内容 
                        listData1.Add("L");          // list数据
                        listData1.Add(pLotID);     // 跟随的子数据
                        listData1.Add(pProcessID);       // 跟随的子数据
                        listData1.Add(pProdutID);       // 跟随的子数据

                        // 顶层的内容
                        listDataTopLevel.Add("L");
                        //    listDataTopLevel.Add(CListOperate.listJoin(listData1));
                        //     listDataTopLevel.Add(CListOperate.listJoin(listData2));

                        pValue = CListOperate.listJoin(listDataTopLevel);
                    }
                    break;

            }

            return pValue;
        }

        // 远程控制
        REMOTE_REPLY OnRemoteCommandEventHandler(object sender, RemoteCommandHandlerEventArgs e)
        {
            switch (e.pCMD)
            {
                case "START":
                    // 调用开始作业命令
                    // RunStart();
                    break;

                case "PP-SELECT":
                    return HandlePPSelectExample(e);

                case "LIST-CMD":
                    {
                        // 参数名称 param1
                        //
                        // 参数值是list类型
                        //  L:3
                        //      L:2
                        //          A POCKETID
                        //          A VALUE
                        //      L:2
                        //          A TX
                        //          A VALUE
                        //      L:2
                        //          A TEST1
                        //          A VALUE

                        try
                        {
                            string pValue = e.mapParament["param1"];
                            List<string> listLevel1 = new List<string>();    // 层1 
                            CListOperate.listSplit(pValue, ref listLevel1);

                            if (listLevel1.Count != 4)
                            {
                                // 个数不等于4                              
                                return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;    // 参数不满足要求
                            }

                            // 提取参数和参数名称
                            // 第一个参数
                            string pPOCKETIDNameAndValue = listLevel1[1];
                            string pPOCKETID = CListOperate.listElement(pPOCKETIDNameAndValue, 1);      // 提取list中的位置1的数据，位置从0开始算 0，1，2...
                            string pPOCKETIDValue = CListOperate.listElement(pPOCKETIDNameAndValue, 2);      // 提取list中的位置1的数据
                            pPOCKETID = CListOperate.listElement(pPOCKETIDNameAndValue, 1);     // 提取值数据,去掉类型
                            pPOCKETIDValue = CListOperate.listElement(pPOCKETIDValue, 1);       // 提取值数据,去掉类型

                            // 提取参数和参数名称
                            // 第二个参数
                            string pTXNameAndValue = listLevel1[2];
                            string pTX = CListOperate.listElement(pTXNameAndValue, 1);      // 提取list中的位置1的数据
                            string pTXValue = CListOperate.listElement(pTXNameAndValue, 2);      // 提取list中的位置1的数据
                            pTX = CListOperate.listElement(pTX, 1);                     // 提取值数据,去掉类型
                            pTXValue = CListOperate.listElement(pTXValue, 1);            // 提取值数据,去掉类型

                            // 提取参数和参数名称
                            // 第三个参数
                            string pTEST1NameAndValue = listLevel1[3];
                            string pTEST1 = CListOperate.listElement(pTXNameAndValue, 1);      // 提取list中的位置1的数据
                            string pTEST1Value = CListOperate.listElement(pTXNameAndValue, 2);      // 提取list中的位置1的数据
                            pTEST1 = CListOperate.listElement(pTEST1, 1);                       // 提取值数据,去掉类型
                            pTEST1Value = CListOperate.listElement(pTEST1Value, 1);             // 提取值数据,去掉类型

                        }
                        catch (System.Exception)
                        {
                        }
                    }
                    break;

                case "其他命令处理":
                    break;

                // 命令不存在
                default:
                    return REMOTE_REPLY.eCOMMAND_NOT_EXIST;
            }


            return REMOTE_REPLY.eCOMMAND_PERFORMED;
        }

        // PP-SLECT例子
        REMOTE_REPLY HandlePPSelectExample(RemoteCommandHandlerEventArgs e)
        {
            try
            {
                if (!e.mapParament.ContainsKey("Recipe"))
                {
                    e.listErrorCode.Add(new CodeDescription(1, "Recipe Parament Not Exist"));
                    return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;
                }
                string pRecipeName = e.mapParament["Recipe"];   // 提取名称


                // 调用切换Recipe()函数
            }
            catch (System.Exception)
            {
                // 不存在Recipe存在，Host没有发送过来
                return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;
            }

            return REMOTE_REPLY.eCOMMAND_PERFORMED;
        }

        [Description("委托方式获取常量")]
        public string OnConstantValueHandler(object sender, ConstantValueEventArgs e)
        {
            string pValue = "";

            // 返回VID的值
            switch (e.nECID)
            {
                case 22003: pValue = "12"; break;
            }

            return pValue;
        }

        [Description("常量值发生改变：常量ID和数值")]
        public void OnConstantChangeHandle(object sender, ConstantChangeEventArgs e)
        {

        }
        [Description("终端消息")]
        TERMINAL_REPLY OnTerminalEventHandler(object sender, TerminalEventArgs e)
        {
            // 把显示处理给到界面线程
            return TERMINAL_REPLY.eDISPLAY_IN_WINDOW;
        }
        [Description("PP发生改变")]
        void OnPPChangeNotifyEvent(object sender, PPChangeNotifyEventArgs e)
        {
            switch (e.nChangeEvent)
            {
                case PP_CHANGE_TYPE.ePPLoad: break;
                case PP_CHANGE_TYPE.ePPDownload: break;
                case PP_CHANGE_TYPE.ePPDelete: break;
            }
        }
        #endregion

        // 实例化对象
        static public void Release()
        {
            if (m_pInsideSecs != null)
            {
                m_pInsideSecs.Abort();
                m_pInsideSecs.Abort();
                m_pInsideSecs = null;
            }
        }


        // 设备状态发生改变
        static public void ProccessStateChange(ProcessState nState)
        {
            string pValue = "";
            m_pSecs.VariableGet((int)VariableEnum.PreProcessState, ref pValue);
            m_pSecs.VariableSet((int)VariableEnum.PreProcessState, pValue);
            m_pSecs.VariableSet((int)VariableEnum.PreProcessState, ((int)nState).ToString());
            m_pSecs.EventPos((int)EventEnum.ProceesStateChange);
        }
        static public void SetValue(int id, string value)
        {
            m_pSecs.VariableSet(id, value);


        }
        static public void Setwarning(int id, bool bset)
        {
            m_pSecs.AlarmSet(id, bset);
        }


        static public void SendEvent(int id)
        {
            m_pSecs.EventPos(id);
        }
        // 作业开始
        static public void WorkStart()
        {
            m_pSecs.EventPos((int)EventEnum.WorkStart);
        }

        // 作业完成
        static public void WorkComplate()
        {
            m_pSecs.EventPos((int)EventEnum.WorkComplate);
        }

        // 开始上料
        static public void LoadStart()
        {
            m_pSecs.EventPos((int)EventEnum.LoadStart);
        }


        // 开始完成
        static public void LoadComplate()
        {
            m_pSecs.EventPos((int)EventEnum.LoadComplate);
        }


        // 读取条码开始
        static public void ReadBarcodeStart()
        {
            m_pSecs.EventPos((int)EventEnum.ReadBarcodeStart);
        }

        // 读取条码成功
        static public void ReadBarcodeSucceed(string pBarcode)
        {
            m_pSecs.VariableSet((int)VariableEnum.Barcode, pBarcode);
            m_pSecs.EventPos((int)EventEnum.ReadBarcodeSucceed);
        }


        // 配方切换开始
        static public void RecipeChangeStart(string pCurrentRecipeName)
        {
            m_pSecs.VariableSet((int)VariableEnum.RecipeName, pCurrentRecipeName);
            m_pSecs.EventPos((int)EventEnum.RecipeChangeStart);
        }

        // 配方切换完成
        static public void RecipeChangeComplate(string pCurrentRecipeName)
        {
            m_pSecs.VariableSet((int)VariableEnum.RecipeName, pCurrentRecipeName);
            m_pSecs.EventPos((int)EventEnum.RecipeChangeComplate);
        }

        // 开始生产
        static public void ProceesStart(string pRecipeName, string pBarcode)
        {
            m_pSecs.VariableSet((int)VariableEnum.Barcode, pBarcode);
            m_pSecs.VariableSet((int)VariableEnum.RecipeName, pRecipeName);
            m_pSecs.EventPos((int)EventEnum.ProceesStart);
        }

        // 生产完成
        static public void ProceesComplate(string pRecipeName, string pBarcode, bool bAbnormal)
        {
            m_pSecs.VariableSet((int)VariableEnum.Barcode, pBarcode);
            m_pSecs.VariableSet((int)VariableEnum.RecipeName, pRecipeName);
            m_pSecs.EventPos((int)EventEnum.ProceesComplate);
        }


        // 参数保存和读取        
        static public void SaveSecsConfig(SecsConfig pCfg, string pPath = "./SecsConfig.ini")
        {
            IniHandleEx pIniHandle = new IniHandleEx();
            string pSection = "cfg";
            pIniHandle.SetPath(pPath);
            pIniHandle.WriteString(pSection, "IpAddress", pCfg.pIpAddress);
            pIniHandle.WriteString(pSection, "MDLN", pCfg.MDLN);
            pIniHandle.WriteInt(pSection, "Port", pCfg.nPort);
            pIniHandle.WriteInt(pSection, "Passive", pCfg.bPassive);
            pIniHandle.WriteInt(pSection, "DeviceID", pCfg.nDeviceID);
            pIniHandle.WriteInt(pSection, "EnableLog", pCfg.bEnableLog);
            pIniHandle.WriteInt(pSection, "EnableCommunication", pCfg.EnableCommunication);
            pIniHandle.WriteInt(pSection, "ControlModel", pCfg.ControlModel);
            pIniHandle.WriteInt(pSection, "T3", pCfg.nT3);
            pIniHandle.WriteInt(pSection, "T4", pCfg.nT4);
            pIniHandle.WriteInt(pSection, "T5", pCfg.nT5);
            pIniHandle.WriteInt(pSection, "T6", pCfg.nT6);
            pIniHandle.WriteInt(pSection, "T7", pCfg.nT7);
        }

        static public SecsConfig LoadSecsConfig(string pPath = "./SecsConfig.ini")
        {
            JngSecs.pCfg = new SecsConfig();
            IniHandleEx pIniHandle = new IniHandleEx();
            string pSection = "cfg";
            pIniHandle.SetPath(pPath);
            pCfg.pIpAddress = pIniHandle.ReadString(pSection, "IpAddress", "0.0.0.0");
            pCfg.MDLN = pIniHandle.ReadString(pSection, "MDLN", "HANSAOI");
            pCfg.nPort = pIniHandle.ReadInt(pSection, "Port", 5555);
            pCfg.bPassive = pIniHandle.ReadInt(pSection, "Passive", -1);
            pCfg.nDeviceID = pIniHandle.ReadInt(pSection, "DeviceID", 0);
            pCfg.bEnableLog = pIniHandle.ReadInt(pSection, "EnableLog", -1);
            pCfg.EnableCommunication = pIniHandle.ReadInt(pSection, "EnableCommunication", -1);
            pCfg.ControlModel = pIniHandle.ReadInt(pSection, "ControlModel", 0);
            pCfg.nT3 = pIniHandle.ReadInt(pSection, "T3", 45000);
            pCfg.nT4 = pIniHandle.ReadInt(pSection, "T4", 10000);
            pCfg.nT5 = pIniHandle.ReadInt(pSection, "T5", 10000);
            pCfg.nT6 = pIniHandle.ReadInt(pSection, "T6", 5000);
            pCfg.nT7 = pIniHandle.ReadInt(pSection, "T7", 10000);
            return pCfg;
        }



    }
}
