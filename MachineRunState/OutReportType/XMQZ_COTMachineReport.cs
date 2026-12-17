using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineRunState.OutReportType
{
    public class XMQZ_COTMachineReport:MachineReport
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
                    string FileName = " DZToolUpTime_" + ReportDateTime.ToString("yyyyMMddHHmm") + "00.csv";

                    using (StreamWriter fileWriter = new StreamWriter(reportPathLocal + "\\" + FileName, true, Encoding.Default))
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
                  
                    File.Copy(reportPathLocal + "\\" + FileName, reportPathUpload + "\\" + FileName);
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
                data.Add("Machine NO(机台号):" + param.MachineName);
                data.Add("WorkStartTime(开始时间):" + equipmentData.StartRecordTime.ToString("yyyy-MM-dd HH:mm:ss"));
                data.Add("WorkEndTime(结束时间):" + equipmentData.EndRecordTime.ToString("yyyy-MM-dd HH:mm:ss"));
                TimeSpan totalTime = DateTime.Parse("12:00").TimeOfDay;
                double OperationRate = (equipmentData.AutoRunTime.TotalSeconds / totalTime.TotalSeconds) * 100;
                string RateOfOperation = OperationRate.ToString("F2");
                data.Add("Operation rate(作业率):" + RateOfOperation + "%");
                data.Add("Run Time(作业运行时间):" + equipmentData.AutoRunTime.ToString(@"hh\:mm\:ss"));
                TimeSpan di = equipmentData.WaitTime + equipmentData.SetupTime;
                data.Add("Setup Time(调试时间):" + di.ToString(@"hh\:mm\:ss"));
                data.Add("Idle Time(待机时间):" + equipmentData.IdelTime.ToString(@"hh\:mm\:ss"));
                data.Add("Number of alarmas(报警次数):" + equipmentData.RunErrorNum);
                data.Add("Alarm item(报警项):");
                data.Add("异常项HardwareError:1");
                data.Add("");
                data.Add("");
                data.Add("");
                data.Add("");
                data.Add("序号,晶圆类型,编号,检测开始时间,检测结束时间,报警次数,报警信息");
                string errorMes;
                foreach (var item in equipmentData.WaferRecords)
                {
                    errorMes = "";
                    foreach (var err in item.ErrorMes)
                    {
                        errorMes += err + "||";
                    }
                    data.Add(item.Index + "," + item.RecipeName + "," + item.WaferID + "," + item.StartTime.ToString("yyyy/MM/dd HH:mm:ss") + "," + item.EndTime.ToString("yyyy/MM/dd HH:mm:ss") + "," + item.ErrorCount + "," + errorMes);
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
