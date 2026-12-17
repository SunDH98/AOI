using LogNetD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace MachineRunState
{
    public enum EquipmentStatus
    {
       自动运行,
       闲置,
       待料,
    
       异常报警,
       手动模式,
    }

    public enum ProcessStatus
    {
        程序关闭,
        程序开启
    }
    public enum AOIInspectedType
    {
        合档超时,
        AOIOK,
        AOING
    }

    public enum WorkStatusType
    {
        运转中,
        待机中,
    }
    public class WaferRecord
    {
        public WaferRecord() { }
        public  WaferRecord(int index,string waferID,string lotID,string recipeName,DateTime startTime)
        {
            this.Index = index;
            this.WaferID = waferID;
            this.LotID = lotID;
            this.RecipeName = recipeName;
            this.StartTime = startTime;
        }
        public WaferRecord(string waferID, string lotID, string recipeName, DateTime startTime,DateTime endTime)
        {
            this.WaferID = waferID;
            this.LotID = lotID;
            this.RecipeName = recipeName;
            this.StartTime = startTime;
            this.EndTime = endTime;
        }
        public WaferRecord(int index, string errorMes, DateTime Time)
        {
            this.Index = index;
            StartTime = Time;
            EndTime = Time;
            ErrorMes.Add(errorMes);
        }
        public WaferRecord(int index, string waferID, string errorMes, DateTime Time)
        {
            this.Index = index;
            WaferID = waferID;
            StartTime = Time;
            EndTime = Time;
            ErrorMes.Add(errorMes);
        }

        [DisplayName("序号")]
        public int Index { get; set; }
        [DisplayName("片号")]
        public string WaferID { get; set; } = "";
        [DisplayName("批号")]
        public string LotID { get; set; } = "";
        [DisplayName("配方")]
        public string RecipeName { get; set; } = "";
        [DisplayName("开始时间")]
        public DateTime StartTime { get; set; }
        [DisplayName("结束时间")]
        public DateTime EndTime { get; set; }
        [DisplayName("报警次数")]
        public int ErrorCount { get; set; }
        [DisplayName("异常信息")]
        public string ErrorMesShow { get; set; } = "";
        [DisplayName("异常信息")]
        public List<string> ErrorMes { get; set; } = new List<string>();
      
        public void SetErrorMes(string mes)
        {
            ErrorCount++;
            ErrorMes.Add(mes);
            ErrorMesShow = ErrorMesShow + mes + "|||";
        }

      
    }
    public class EquipmentData
    {
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// 该方法由每个属性Set访问器调用。
        /// </summary>
        /// <param name="propertyName"></param>
        private void NotifyPropertyChanged(string propertyName = "")
        {
            try
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
            catch (Exception)
            {

            }

        }

        #region 不可序列化参数
        /// <summary>
        /// 程序开启总时间
        /// </summary>
        [XmlIgnore]
        public TimeSpan AllProOpenTime;
        /// <summary>
        /// 待料时间
        /// </summary>
        [XmlIgnore]
        public TimeSpan IdelTime;
        /// <summary>
        /// 闲置时间
        /// </summary>
        [XmlIgnore]
        public TimeSpan WaitTime;
        /// <summary>
        /// 机台自动运行时间
        /// </summary>
        [XmlIgnore]
        public TimeSpan AutoRunTime;
        /// <summary>
        /// 机台手动运行时间
        /// </summary>
        [XmlIgnore]
        public TimeSpan SetupTime;
        /// <summary>
        /// 机台报警时间
        /// </summary>
        [XmlIgnore]
        public TimeSpan WarnTime;
        /// <summary>
        /// 机台宕机时间
        /// </summary>
        [XmlIgnore]
        public TimeSpan DownTime;


        #endregion
        public string str_AllProOpenTime = "0:0:0";
        public string str_StopTime = "0:0:0";
        public string str_WaitTime = "0:0:0";
        public string str_AutoRunTime = "0:0:0";
        public string str_ManualRunTime = "0:0:0";
        public string str_WarnTime = "0:0:0";
        public string str_DownTime = "0:0:0";
        public string str_StartCalTime = "0:0:0";
        /// <summary>
        /// AOI总数
        /// </summary>
        public double AOITotalNum = 0;
        /// <summary>
        /// AOIOK数
        /// </summary>
        public double AOIRateOKNum = 0;
        /// <summary>
        /// AOING数
        /// </summary>
        public double AOIRateNGNum = 0;
        /// <summary>
        /// AOI合档NG数
        /// </summary>
        public double AOIMappingNG = 0;
        /// <summary>
        /// 机台运行报警次数
        /// </summary>
        public double RunErrorNum = 0;
        /// <summary>
        /// 镭刻码识别错误数
        /// </summary>
        public double OCRErrorNum = 0;
        /// <summary>
        /// 机器手报警次数
        /// </summary>
        public double RobotAlert = 0;

        /// <summary>
        /// 阶段片总数
        /// </summary>
        public int ProcessWaferCount = 0;

        public List<ProcessData> processDatas = new List<ProcessData>();

        public ProcessData CurProcessData;

        /// <summary>
        /// 料片记录
        /// </summary>
        public BindingList<WaferRecord> WaferRecords = new BindingList<WaferRecord>();

        /// <summary>
        /// 当前机台运行状态
        /// </summary>
        public EquipmentStatus mCurrentStatus = EquipmentStatus.闲置;
        public EquipmentStatus CurrentStatus
        {
            get
            {
                return mCurrentStatus;
            }
            set
            {
                mCurrentStatus = value;
                NotifyPropertyChanged("CurrentStatus");
            }

        }

        /// <summary>
        /// 当前机台运行状态
        /// </summary>
        public WorkStatusType mWorkStatusType = WorkStatusType.待机中;
        public WorkStatusType WorkStatusType
        {
            get
            {
                return mWorkStatusType;
            }
            set
            {
                mWorkStatusType = value;
                NotifyPropertyChanged("WorkStatusType");
            }

        }

        /// <summary>
        /// 当前程序运行状态
        /// </summary>
        public ProcessStatus CurrentProStatus = ProcessStatus.程序开启;

        public DateTime StartRecordTime;
        public DateTime EndRecordTime;



        /// <summary>
        /// 机台状态切换时间段
        /// </summary>
        public DateTime DateTime_StausChange = DateTime.Now;
        /// <summary>
        /// 程序开启时间段
        /// </summary>
        public DateTime PeriodProOpenTime;

        /// <summary>
        /// 当前时间段
        /// </summary>
        public DateTime CurrentTime;
        /// <summary>
        /// 用于同状态切换记录的时间
        /// </summary>
        public DateTime DuringProcessTime;
        /// <summary>
        /// 班别开始统计的时间
        /// </summary>
        public DateTime StartCalRunTime;
     

        public void ClearData()
        {
            AOITotalNum = 0;
            AOIRateOKNum = 0;
            AOIRateNGNum = 0;
            AOIMappingNG = 0;
            RobotAlert = 0;
            RunErrorNum = 0;
            OCRErrorNum = 0;
            ProcessWaferCount = 0;
            AllProOpenTime = DateTime.Parse("00:00:00").TimeOfDay;
            IdelTime = DateTime.Parse("00:00:00").TimeOfDay;
            WaitTime = DateTime.Parse("00:00:00").TimeOfDay;
            AutoRunTime = DateTime.Parse("00:00:00").TimeOfDay;
            SetupTime = DateTime.Parse("00:00:00").TimeOfDay;
            WarnTime = DateTime.Parse("00:00:00").TimeOfDay;
            DownTime = DateTime.Parse("00:00:00").TimeOfDay;
            DateTime_StausChange = DateTime.Now;
            PeriodProOpenTime = DateTime.Now;
            DuringProcessTime = DateTime.Now;
            CurrentTime = DateTime.Now;
            processDatas.Clear();
            WaferRecords.Clear();
        }
        public void TimeSpanToString()
        {
            str_AllProOpenTime = AllProOpenTime.ToString();
            str_StopTime = IdelTime.ToString();
            str_AutoRunTime = AutoRunTime.ToString();
            str_ManualRunTime = SetupTime.ToString();
            str_WaitTime = WaitTime.ToString();
            str_WarnTime = WarnTime.ToString();
            str_DownTime = DownTime.ToString();
        }
        public void StringToTimeSpan()
        {
            AllProOpenTime = TimeSpan.Parse(str_AllProOpenTime);
            IdelTime = TimeSpan.Parse(str_StopTime);
            AutoRunTime = TimeSpan.Parse(str_AutoRunTime);
            SetupTime = TimeSpan.Parse(str_ManualRunTime);
            WaitTime = TimeSpan.Parse(str_WaitTime);
            WarnTime = TimeSpan.Parse(str_WarnTime);
            DownTime = TimeSpan.Parse(str_DownTime);
        }

        /// <summary>
        /// 程序阶段数据
        /// </summary>
        public class ProcessData
        {
            public ProcessData() { }
            public ProcessData(int index,EquipmentStatus statue, DateTime processStart, DateTime processEnd)
            {
                this.Index = index;
                this.Statue = statue;
                this.ProcessStart = processStart;
                this.ProcessEnd = processEnd;
            }
            public ProcessData(int index, EquipmentStatus statue, DateTime processStart, DateTime processEnd,int processWaferCount)
            {
                this.Index = index;
                this.Statue = statue;
                this.ProcessStart = processStart;
                this.ProcessEnd = processEnd;
                this.waferCount = processWaferCount;
            }
            public ProcessData(int index, EquipmentStatus statue, DateTime processStart, int processWaferCount)
            {
                this.Index = index;
                this.Statue = statue;
                this.ProcessStart = processStart;
                this.waferCount = processWaferCount;
            }
            public int Index { get; set; }
            public EquipmentStatus Statue { get; set; }
            public DateTime ProcessStart { get; set; }
            public DateTime ProcessEnd { get; set; }
            public int waferCount { get; set; } = 0;

            public string WaferID { get; set; } = "";
            public string ErrorMes { get; set; } = "";
            public string RecipeName { get; set; } = "";
            public string LotID { get; set; } = "";

            public void SetMes(string waferID,string lotID,string errorMes,string recipeNmae)
            {
                WaferID = waferID;
                LotID = lotID;
                ErrorMes = errorMes;
                RecipeName = recipeNmae;
            }
        }


    }
    public class MachineStateHelper 
    {


        /// <summary>
        /// 运行数据统计
        /// </summary>
        EquipmentData equipmentData = new EquipmentData();

        /// <summary>
        /// 设置参数
        /// </summary>
        MachineStateParam machineStateParam = new MachineStateParam();
        /// <summary>
        /// 运行数据文件路径
        /// </summary>
        string EquipmentDataFilePath = AppDomain.CurrentDomain.BaseDirectory + "\\Param\\EquipmentData.xml";
        /// <summary>
        /// 参数文件路径
        /// </summary>
        string MachineParamFilePath = AppDomain.CurrentDomain.BaseDirectory + "\\Param\\MachineParam.xml";

        /// <summary>
        /// 通知三色灯变化
        /// </summary>
        [XmlIgnore]
        public Action<int,bool> A_SingleLightChange;
        /// <summary>
        /// 通知三色灯以及蜂鸣器一起变化
        /// </summary>
        [XmlIgnore]
        public Action<int,int,int, bool> A_LightBeeChange;


        public MachineStateHelper()
        {
            SerializeRead();
           
            ProcessWorkStatus(ProcessStatus.程序开启);
            ChangeRunStatus(EquipmentStatus.闲置, null, "");
        }

        public int DelayTime =50000;
    
   
        /// <summary>
        /// 文件输出中
        /// </summary>
        public bool ReportOuting { get; set; } = false;
        public void OutMachineReoprt(TimeSpan time)
        {
            try
            {
                if (ReportOuting)
                {
                    return;
                }
                ReportOuting = true;
                if (machineStateParam.OutFile)
                {
                    ChangeRunStatus(equipmentData.CurrentStatus, null, "", true);
                    ProcessWorkStatus(equipmentData.CurrentProStatus);

                    bool result = false;
                    switch (machineStateParam.equipmentType)
                    {
                        case MachineStateParam.EquipmentType.AY:
                            result = new OutReportType.AoyYangMachineReport().OutReport(equipmentData, time, machineStateParam);
                            break;
                        case MachineStateParam.EquipmentType.WHSA:
                            result = new OutReportType.WHSAMachineReport().OutReport(equipmentData, time, machineStateParam);
                            break;
                        case MachineStateParam.EquipmentType.NCQZ:
                            result = new OutReportType.NCZCMachineReport().OutReport(equipmentData, time, machineStateParam);
                            break;
                        case MachineStateParam.EquipmentType.ReportType_COT_XM1:
                            result = new OutReportType.XMQZ_COTMachineReport().OutReport(equipmentData, time, machineStateParam);
                            break;
                        case MachineStateParam.EquipmentType.ReportType_COT_JC1:
                            result = new OutReportType.SQJC_COTMachineReport().OutReport(equipmentData, time, machineStateParam);
                            break;
                        default:
                            break;
                    }

                    if (result)
                    {
                        Log.Info("生成稼动率报表成功");
                    }
                    else
                    {
                        Log.Info("生成稼动率报表失败");
                    }
                    //生成之后清空数据
                    equipmentData.ClearData();
                    SerializeSave();
                    Thread.Sleep(60000);
                }
                else
                {
                    equipmentData.processDatas.Clear();
                    equipmentData.WaferRecords.Clear();
                }
              
                ReportOuting = false;
            }
            catch (Exception ex)
            {
                Log.Error("生成稼动率报表异常");
                Log.Exception(ex);
            }
       
        }
        public bool JudgeTime(TimeSpan time)
        {
            if (time.Hours == machineStateParam.OutReportTimeMorning.Hour || time.Hours == machineStateParam.OutReportTimeNight.Hour)
            {
                int Minutes = time.Minutes;
                if (Minutes == machineStateParam.OutReportTimeMorning.Minute || Minutes == machineStateParam.OutReportTimeNight.Minute)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public void SetWorkStatusType(WorkStatusType workStatusType)
        {
            equipmentData.WorkStatusType = workStatusType;
        }
      
        /// <summary>
        /// 改变机台状态
        /// </summary>
        /// <param name="status"></param>
        public void ChangeRunStatus(EquipmentStatus status,MainFlow.WaferInfo waferID,string mes,bool outReport = false)
        {
            ProcessLightManager lightManager = machineStateParam.ProcessLightManagers.Find(s => s.status.Equals(status));
            switch (status)
            {
                case EquipmentStatus.自动运行:
                    {
                        equipmentData.WorkStatusType = WorkStatusType.运转中;
                        ChangeStatus(status, outReport, waferID, mes);
                        if (lightManager != null)
                        {
                            if (A_LightBeeChange != null)
                            {
                                A_LightBeeChange(lightManager.RedLightWork ? 1 : 0, lightManager.GreenLightWork ? 1 : 0, lightManager.YellowLightWork ? 1 : 0, lightManager.BeeWork);
                            }
                        }
                        else
                        {
                            Log.Info("机台状态切换:" + status.ToString() + "未设置亮灯模式,已按默认亮灯");
                            if (A_SingleLightChange != null)
                            {
                                A_SingleLightChange(0, false);//0是绿灯
                            }
                        }
                        break;
                    }
                case EquipmentStatus.闲置:
                    {
                        ChangeStatus(status, outReport,waferID,mes);
                        if (lightManager != null)
                        {
                            if (A_LightBeeChange != null)
                            {
                                A_LightBeeChange(lightManager.RedLightWork ? 1 : 0, lightManager.GreenLightWork ? 1 : 0, lightManager.YellowLightWork ? 1 : 0, lightManager.BeeWork);
                            }
                        }
                        else
                        {

                            if (A_SingleLightChange != null)
                            {
                                A_SingleLightChange(1, false);//2是红灯
                            }
                        }
                        break;
                    }
                case EquipmentStatus.待料:
                    {
                        ChangeStatus(status, outReport, waferID, mes);
                        if (lightManager != null)
                        {
                            if (A_LightBeeChange != null)
                            {
                                A_LightBeeChange(lightManager.RedLightWork ? 1 : 0, lightManager.GreenLightWork ? 1 : 0, lightManager.YellowLightWork ? 1 : 0, lightManager.BeeWork);
                            }

                        }
                        else
                        {
                            if (A_SingleLightChange != null)
                            {
                                A_SingleLightChange(1, true);//2红灯
                            }
                        }
                        break;
                    }
                case EquipmentStatus.手动模式:
                    {
                        ChangeStatus(status, outReport, waferID, mes);
                        if (lightManager != null)
                        {
                            if (A_LightBeeChange != null)
                            {
                                A_LightBeeChange(lightManager.RedLightWork ? 1 : 0, lightManager.GreenLightWork ? 1 : 0, lightManager.YellowLightWork ? 1 : 0, lightManager.BeeWork);
                            }
                        }
                        else
                        {
                            Log.Info("机台状态切换:" + status.ToString() + "未设置亮灯模式,已按默认亮灯");
                            if (A_SingleLightChange != null)
                            {
                                A_SingleLightChange(1, false);//1黄灯
                            }
                        }

                        break;
                    }
                case EquipmentStatus.异常报警:
                    {
                        ChangeStatus(status, outReport,waferID, mes);
                        if (lightManager != null)
                        {
                            if (A_LightBeeChange != null)
                            {
                                A_LightBeeChange(lightManager.RedLightWork ? 1 : 0, lightManager.GreenLightWork ? 1 : 0, lightManager.YellowLightWork ? 1 : 0, lightManager.BeeWork);
                            }
                        }
                        else
                        {
                            Log.Info("机台状态切换:" + status.ToString() + "未设置亮灯模式,已按默认亮灯");
                            if (A_SingleLightChange != null)
                            {
                                A_SingleLightChange(2, true);//2红灯
                            }
                        }
                        break;
                    }
                default:
                    break;
            }
     
            Log.Info("机台状态切换:" + status.ToString());
            SerializeSave();
        }

        /// <summary>
        /// 改变软件程序状态
        /// </summary>
        /// <param name="status"></param>
        public void ProcessWorkStatus(ProcessStatus status)
        {
            switch (status)
            {
                case ProcessStatus.程序关闭:
                    if (equipmentData.CurrentProStatus == ProcessStatus.程序开启)
                    {
                        equipmentData.AllProOpenTime += DateTime.Now - equipmentData.PeriodProOpenTime;
                        equipmentData.PeriodProOpenTime = DateTime.Now;
                        equipmentData.CurrentProStatus = status;
                        SerializeSave();
                    }
                    break;
                case ProcessStatus.程序开启:
                    if (equipmentData.CurrentProStatus == ProcessStatus.程序开启)
                    {
                        equipmentData.AllProOpenTime += DateTime.Now - equipmentData.PeriodProOpenTime;
                        //记录程序开启时间
                        equipmentData.PeriodProOpenTime = DateTime.Now;
                        //切换为程序开启
                        equipmentData.CurrentProStatus = status;
                    }
                    else
                    {
                        equipmentData.DownTime += (DateTime.Now - equipmentData.PeriodProOpenTime);
                        equipmentData.PeriodProOpenTime = DateTime.Now;
                        //切换为程序开启
                        equipmentData.CurrentProStatus = status;
                    }
                    break;
                default:
                    break;
            }
            Log.Info("程序状态切换:" + status.ToString());
            SerializeSave();
        }
        private void ChangeStatus(EquipmentStatus status,bool outReport,MainFlow.WaferInfo waferID,string errorMes)
        {
            //判断当前机台状态
            switch (equipmentData.CurrentStatus)
            {
                case EquipmentStatus.自动运行:
                    CountTime(ref equipmentData.AutoRunTime, EquipmentStatus.自动运行, status, outReport, waferID, errorMes);
                    equipmentData.CurrentStatus = status;
                    break;
                case EquipmentStatus.闲置:
                    CountTime(ref equipmentData.WaitTime, EquipmentStatus.闲置, status, outReport, waferID, errorMes);
                    equipmentData.CurrentStatus = status;
                    break;
                case EquipmentStatus.待料:
                    CountTime(ref equipmentData.IdelTime, EquipmentStatus.待料, status, outReport, waferID, errorMes);
                    equipmentData.CurrentStatus = status;
                    break;
                case EquipmentStatus.手动模式:
                    CountTime(ref equipmentData.SetupTime, EquipmentStatus.手动模式, status, outReport, waferID, errorMes);
                    equipmentData.CurrentStatus = status;
                    break;
                case EquipmentStatus.异常报警:
                    CountTime(ref equipmentData.WarnTime,EquipmentStatus.异常报警, status, outReport,waferID, errorMes);
                    equipmentData.RobotAlert++;
                    equipmentData.CurrentStatus = status;
                    break;
                default:
                    break;
            }
        }
        private void CountTime(ref TimeSpan timeSpan,EquipmentStatus equipmentStatus, EquipmentStatus changeEquipmentStatus,bool outReport,MainFlow.WaferInfo waferID,string errorMes)
        {
            if (equipmentStatus == changeEquipmentStatus && !outReport)
            {
                //延续上一个状态
                equipmentData.CurrentTime = DateTime.Now;
                timeSpan += (equipmentData.CurrentTime - equipmentData.DuringProcessTime);
                equipmentData.DuringProcessTime = equipmentData.CurrentTime;
            }
            else
            {
                equipmentData.CurrentTime = DateTime.Now;
                DateTime ProcessEndTime = equipmentData.CurrentTime;
                timeSpan += (equipmentData.CurrentTime - equipmentData.DuringProcessTime);
                if (equipmentData.CurProcessData!=null)
                {
                    equipmentData.CurProcessData.ProcessEnd = ProcessEndTime;
                    equipmentData.processDatas.Add(equipmentData.CurProcessData);
                }
            
                equipmentData.CurProcessData = new EquipmentData.ProcessData(equipmentData.processDatas.Count, changeEquipmentStatus, equipmentData.CurrentTime, equipmentData.ProcessWaferCount);

                if (machineStateParam.RecordWaferMes)
                {
                    if (waferID != null)
                    {
                        equipmentData.CurProcessData.SetMes(waferID.WaferID, waferID.CasseterID, errorMes, waferID.Recipe);
                    }
                    else
                    {
                        equipmentData.CurProcessData.SetMes("UnSet", "UnSet", errorMes, "UnSet");
                    }
                }
               
                equipmentData.DateTime_StausChange = equipmentData.CurrentTime;
                equipmentData.DuringProcessTime = equipmentData.CurrentTime;
                equipmentData.ProcessWaferCount = 0;
            }
        }

        #region 文件读存
        /// <summary>
        /// 读取机台数据
        /// </summary>
        private void SerializeRead()
        {
            try
            {
                Load();
                if (!File.Exists(EquipmentDataFilePath))
                {
                    equipmentData = new EquipmentData();
                    SerializeSave();
                }
                else
                {
                    try
                    {
                        XmlSerializer xs = new XmlSerializer(typeof(EquipmentData));

                        using (Stream stream = new FileStream(EquipmentDataFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                        {
                            equipmentData = xs.Deserialize(stream) as EquipmentData;
                        }
                        equipmentData.StringToTimeSpan();
                    }
                    catch (Exception ex)
                    {
                        equipmentData = new EquipmentData();
                        Log.Error("已有机台稼动率信息读取失败:" + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        /// <summary>
        /// 保存机台数据
        /// </summary>
        private void SerializeSave()
        {

            if (!File.Exists(EquipmentDataFilePath))
            {
                using (Stream stream = File.Create(EquipmentDataFilePath))
                { }
            }

            XmlSerializer xs = new XmlSerializer(typeof(EquipmentData));
            try
            {
                equipmentData.TimeSpanToString();
                using (Stream stream = new FileStream(EquipmentDataFilePath, FileMode.Create, FileAccess.Write, FileShare.Read))
                {
                    xs.Serialize(stream, equipmentData);
                    stream.Close();
                }
            }
            catch (Exception ex)
            {
                Log.Error("保存稼动率数据异常:" + ex.Message);
            }

        }
        public bool Save()
        {
          
            bool ret = true;
            try
            {

                XmlSerializer xs = new XmlSerializer(typeof(MachineStateParam));
                using (Stream stream = new FileStream(MachineParamFilePath, FileMode.OpenOrCreate, FileAccess.Write, FileShare.Read))
                {
                    xs.Serialize(stream, machineStateParam);
                    stream.Close();
                }
            }
            catch (Exception ex)
            {
                Log.Exception(ex);
                ret = false;
            }
            return ret;
        }
        public bool Load()
        {
            bool ret = true;
            try
            {
                if (!File.Exists(MachineParamFilePath))
                {
                    machineStateParam = new MachineStateParam();
                }
                else
                {
                    XmlSerializer xs = new XmlSerializer(typeof(MachineStateParam));
                    using (Stream stream = new FileStream(MachineParamFilePath, FileMode.OpenOrCreate, FileAccess.Read, FileShare.Read))
                    {
                        machineStateParam = xs.Deserialize(stream) as MachineStateParam;
                    }
                    
                }
            }
            catch (Exception ex)
            {
                Log.Error("读取机台记录对象参数失败!" + ex.Message);
                Log.Exception(ex);
                ret = false;
            }
            return ret;
        }
        #endregion
        #region 公共方法
        public void AddWaferRecord(WaferRecord waferRecord)
        {
            if (equipmentData.WorkStatusType == WorkStatusType.运转中)
            {
                waferRecord.Index = equipmentData.WaferRecords.Count + 1;
                equipmentData.WaferRecords.Add(waferRecord);

            }

        }

        public void AddAOICount(AOIInspectedType type)
        {
            if (equipmentData.mWorkStatusType==WorkStatusType.运转中)
            {
                equipmentData.AOITotalNum += 1;
                equipmentData.ProcessWaferCount++;
                switch (type)
                {
                    case AOIInspectedType.合档超时:
                        equipmentData.AOIMappingNG += 1;
                        break;
                    case AOIInspectedType.AOIOK:
                        equipmentData.AOIRateOKNum += 1;
                        break;
                    case AOIInspectedType.AOING:
                        equipmentData.AOIRateNGNum += 1;
                        break;
                    default:
                        break;
                }
            }
         
        }
        /// <summary>
        /// 添加镭刻码异常数目,只在自动运行状态下算入
        /// </summary>
        /// <param name="type"></param>
        public void AddOCRErrorCount()
        {
            if (equipmentData.mWorkStatusType == WorkStatusType.运转中)
            {
                equipmentData.OCRErrorNum++;
            }
        }
        /// <summary>
        /// 获取设备状态
        /// </summary>
        /// <returns></returns>
        public EquipmentStatus GetEquipmentStatus()
        {
            return equipmentData.CurrentStatus;
        }
        /// <summary>
        /// 获取程序状态
        /// </summary>
        /// <returns></returns>
        public ProcessStatus GetProcessStatus()
        {
            return equipmentData.CurrentProStatus;
        }
        /// <summary>
        /// 获取运行数据
        /// </summary>
        /// <returns></returns>
        public EquipmentData GetEquipmentData()
        {
            return equipmentData;
        }
        /// <summary>
        /// 获取运行数据
        /// </summary>
        /// <returns></returns>
        public MachineStateParam GetMachineStateParam()
        {
            return machineStateParam;
        }

        public void ResetTime()
        {
            equipmentData.AllProOpenTime = DateTime.Parse("00:00:00").TimeOfDay;
            equipmentData.IdelTime = DateTime.Parse("00:00:00").TimeOfDay;
            equipmentData.WaitTime = DateTime.Parse("00:00:00").TimeOfDay;
            equipmentData.AutoRunTime = DateTime.Parse("00:00:00").TimeOfDay;
            equipmentData.SetupTime = DateTime.Parse("00:00:00").TimeOfDay;
            equipmentData.WarnTime = DateTime.Parse("00:00:00").TimeOfDay;
            equipmentData.DownTime = DateTime.Parse("00:00:00").TimeOfDay;
            equipmentData.DateTime_StausChange = DateTime.Now;
            equipmentData.PeriodProOpenTime = DateTime.Now;
            equipmentData.DuringProcessTime = DateTime.Now;
            equipmentData.CurrentTime = DateTime.Now;
            equipmentData.processDatas.Clear();
            equipmentData.WaferRecords.Clear();
        }
        public void ResetCount()
        {
            equipmentData.AOITotalNum = 0;
            equipmentData.AOIRateOKNum = 0;
            equipmentData.AOIRateNGNum = 0;
            equipmentData.AOIMappingNG = 0;
            equipmentData.RobotAlert = 0;
            equipmentData.ProcessWaferCount = 0;
        }

      
        #endregion

    }
    public class MachineStateParam
    {
        public enum EquipmentType
        {
            AY = 0,
            WHSA,
            NCQZ,
            ReportType_COT_XM1,
            ReportType_COT_JC1,
        }
        [DisplayName("输出报表类型")]
        public EquipmentType equipmentType { get; set; } = EquipmentType.AY;
        [Category("机台状态提醒设置"), DisplayName("设置集合")]
        public List<ProcessLightManager> ProcessLightManagers { get; set; } = new List<ProcessLightManager>();

        [DisplayName("输出文件")]
        public bool OutFile { get; set; } = false;
        [DisplayName("记录Wafer信息")]
        public bool RecordWaferMes { get; set; } = false;

        [DisplayName("早班时间")]
        public DateTime OutReportTimeMorning { get; set; } = DateTime.Parse("8:30");
        [DisplayName("晚班时间")]
        public DateTime OutReportTimeNight { get; set; } = DateTime.Parse("20:30");
        [DisplayName("机台名称")]
        public string MachineName { get; set; } = "Hans";
        [DisplayName("本地保存路径")]
        public string SaveFilePathLocal { get; set; } = "D:\\MachineReport\\";
        [DisplayName("上传保存路径")]
        public string SaveFilePathUpload { get; set; } = "D:\\MachineReportUp\\";
    }

  
    public class ProcessLightManager
    {
        [Category("1.工作模式"), DisplayName("启用")]
        public bool UseChange { get; set; } = false;
        [Category("2.状态"), DisplayName("状态类型")]
        public EquipmentStatus status { get; set; } = EquipmentStatus.自动运行;

        [Category("3.操作硬件"), DisplayName("黄灯")]
        public bool YellowLightWork { get; set; } = false;
        [Category("3.操作硬件"), DisplayName("绿灯")]
        public bool GreenLightWork { get; set; } = false;
        [Category("3.操作硬件"), DisplayName("红灯")]
        public bool RedLightWork { get; set; } = false;
        [Category("3.操作硬件"), DisplayName("蜂鸣器")]
        public bool BeeWork { get; set; } = false;

        public override string ToString()
        {
            return status.ToString() + "||启用？" + UseChange;
        }
    }
}
