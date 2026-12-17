using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MachineRunState.OutReportType.MachineReport;

namespace MachineRunState.OutReportType
{
    public class NCZCMachineReport:MachineReport
    {

        /// <summary>
        /// 输出报表
        /// </summary>
        public override bool OutReport(EquipmentData equipmentData, TimeSpan timeSpan,MachineStateParam param)
        {
            try
            {
                Log.Info("开始生成稼动率报表");
                string reportPathLocal = param.SaveFilePathLocal + "\\";

                DateTime ReportDateTime = DateTime.Now;
                List<string> reportData;
                if (CalculateDate(equipmentData, timeSpan,param, out reportData))
                {
                    //创建位置
                    if (!Directory.Exists(reportPathLocal))
                    {
                        Directory.CreateDirectory(reportPathLocal);
                    }


                    using (StreamWriter fileWriter = new StreamWriter(reportPathLocal + "\\DZToolUpTime_" + ReportDateTime.ToString("yyyyMMddHHmm") + "00.csv", true, Encoding.Default))
                    {
                        foreach (string item in reportData)
                        {
                            fileWriter.WriteLine(item);
                        }
                    }

                    string reportPathUpload = param.SaveFilePathUpload + "\\";
                    if (!Directory.Exists(reportPathUpload))
                    {
                        Directory.CreateDirectory(reportPathUpload);
                    }

         
                    File.Copy(reportPathLocal + "\\DZToolUpTime_" + ReportDateTime.ToString("yyyyMMddHHmm") + "00.csv", reportPathUpload + "\\DZToolUpTime_" + ReportDateTime.ToString("yyyyMMddHHmm") + "00.csv");
                    return true;
                }
                else
                {
                    Log.Error("开始生成稼动率报表数据失败");
                    return false;
                }

            }
            catch (Exception ex)
            {
                Log.Error("开始生成稼动率报表异常");
                Log.Exception(ex);
                return false;
            }
        }
        private bool CalculateDate(EquipmentData equipmentData, TimeSpan timeSpan,MachineStateParam param, out List<string> data)
        {
            data = new List<string>();

            try
            {
                StringBuilder sb_data = new StringBuilder();
                data.Add("Date,StartTime,ToolName,WaferCount,IdleTime,RunTime,AlarmTime,ProcAlarmTime,SetupTime");
                TimeSpan totalTime = DateTime.Parse("12:00").TimeOfDay;
                double OperationRate = (equipmentData.AutoRunTime.TotalSeconds / totalTime.TotalSeconds) * 100;
                string RateOfOperation = OperationRate.ToString("F2");

                sb_data.Append(DateTime.Now.ToString("yyyy/MM/dd") + ",");
                if (timeSpan.Hours == param.OutReportTimeMorning.Hour)
                {
                    sb_data.Append(param.OutReportTimeNight.ToString("HH:mm:ss") + ",");
                }
                else if (timeSpan.Hours == param.OutReportTimeNight.Hour)
                {
                    sb_data.Append(param.OutReportTimeMorning.ToString("HH:mm:ss") + ",");
                }
                sb_data.Append(param.MachineName + ",");
                sb_data.Append(equipmentData.AOITotalNum + ",");
                sb_data.Append(equipmentData.WaitTime.ToString(@"hh\:mm\:ss") + ",");
                sb_data.Append(equipmentData.AutoRunTime.ToString(@"hh\:mm\:ss") + ",");
                sb_data.Append(equipmentData.IdelTime.ToString(@"hh\:mm\:ss") + ",");
                sb_data.Append(equipmentData.WarnTime.ToString(@"hh\:mm\:ss") + ",");
                sb_data.Append(equipmentData.SetupTime.ToString(@"hh\:mm\:ss") + ",");
                data.Add(sb_data.ToString());
                data.Add("");
                data.Add("");
                data.Add("Index,Status,WaferCount,StartTime,EndTime,TotalSecond");
                foreach (EquipmentData.ProcessData item in equipmentData.processDatas)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.Append(item.Index + ",");
                    switch (item.Statue)
                    {
                        case EquipmentStatus.自动运行:
                            sb.Append("Start,");
                            break;
                        case EquipmentStatus.闲置:
                            sb.Append("Idle,");
                            break;
                        case EquipmentStatus.待料:
                            sb.Append("Idle,");
                            break;
                        case EquipmentStatus.手动模式:
                            sb.Append("Setup,");
                            break;
                        case EquipmentStatus.异常报警:
                            sb.Append("ProcessingError" + ",");
                            break;
                        default:
                            break;
                    }
                    sb.Append(item.ProcessStart.ToString("yyyy-MM-dd HH:mm" + ","));
                    sb.Append(item.ProcessEnd.ToString("yyyy-MM-dd HH:mm" + ","));
                    sb.Append((item.ProcessEnd - item.ProcessStart).ToString("HH:mm:ss"));
                    data.Add(sb.ToString());
                }
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("生产稼动率报表异常");
                Log.Exception(ex);
                return false;
            }

        }
    }
}
