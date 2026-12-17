using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineRunState.OutReportType
{
    public class SQJC_COTMachineReport : MachineReport
    {
        /// <summary>
        /// 输出报表
        /// </summary>
        public override bool OutReport(EquipmentData equipmentData, TimeSpan timeSpan, MachineStateParam param)
        {
            try
            {
                Log.Info("开始生成稼动率报表");
                string reportPathLocal = param.SaveFilePathLocal + "\\";

                DateTime ReportDateTime = DateTime.Now;
                List<string> reportData;
                if (CalculateDate(equipmentData, timeSpan, param, out reportData))
                {
                    //创建位置
                    if (!Directory.Exists(reportPathLocal))
                    {
                        Directory.CreateDirectory(reportPathLocal);
                    }
                    string CLASS = "";
                    if (timeSpan.Hours == param.OutReportTimeMorning.Hour)
                    {
                        CLASS = "A";
                    }
                    else if (timeSpan.Hours == param.OutReportTimeNight.Hour)
                    {
                        ReportDateTime = DateTime.Today.AddDays(-1);
                        CLASS = "B";
                    }

                    string fileName = param.MachineName + "_" + ReportDateTime.ToString("yyyyMMdd") + "_" + CLASS + ".csv";
                    using (StreamWriter fileWriter = new StreamWriter(reportPathLocal+"\\"+fileName, true, Encoding.Default))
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

                    File.Copy(reportPathLocal + "\\" + fileName, reportPathUpload + "\\" + fileName);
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
        private bool CalculateDate(EquipmentData equipmentData, TimeSpan timeSpan, MachineStateParam param, out List<string> data)
        {
            data = new List<string>();

            try
            {
                StringBuilder sb_data = new StringBuilder();

                TimeSpan totalTime = DateTime.Parse("12:00").TimeOfDay;
                double OperationRate = (equipmentData.AutoRunTime.TotalSeconds / totalTime.TotalSeconds) * 100;
                string RateOfOperation = OperationRate.ToString("F2")+@"%";
                data.Add("Rate of Operation," + RateOfOperation);
                data.Add("AOI total," + equipmentData.AOITotalNum);
                data.Add("AOI Rate OK," + equipmentData.AOIRateOKNum);
                data.Add("AOI Rate NG," + equipmentData.AOIRateNGNum);
                data.Add("AOI Mapping NG," + equipmentData.AOIMappingNG);
                data.Add("TOTAL TIME,12:00:00");
                data.Add("RUN TIME," + equipmentData.AutoRunTime.ToString(@"hh\:mm\:ss"));
                data.Add("DOWN TIME," + equipmentData.DownTime.ToString(@"hh\:mm\:ss"));
                data.Add("IDLE TIME," + (equipmentData.IdelTime+equipmentData.WaitTime).ToString(@"hh\:mm\:ss"));
                data.Add("SETUP TIME," + equipmentData.SetupTime.ToString(@"hh\:mm\:ss"));
                data.Add("PROGRAM OPEN TIME," + equipmentData.AllProOpenTime.ToString(@"hh\:mm\:ss"));
                data.Add("ROBOT ALERT," + equipmentData.RobotAlert.ToString());
                data.Add("AlARM TIME," + equipmentData.WarnTime.ToString());
                data.Add("");
                data.Add("===========================================================");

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
