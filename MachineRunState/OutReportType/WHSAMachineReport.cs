using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineRunState.OutReportType
{
    public class WHSAMachineReport : MachineReport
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
                if (CalculateDate(equipmentData, timeSpan, param ,out reportData))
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
                data.Add("机台号,班别,作业开始日期,作业开始时间,作业结束日期,作业结束时间,总时间(分),运行时间(分),待机时间(分),报警时间(分),稼动率,产量,报警次数,重复码,识别错误,报警率");
                //计算稼动率
                TimeSpan totalTime = DateTime.Parse("12:00").TimeOfDay;
                double OperationRate = (equipmentData.AutoRunTime.TotalSeconds / totalTime.TotalSeconds) * 100;
                string RateOfOperation = OperationRate.ToString("F2");
                //数据内容
                sb_data.Append(param.MachineName + ",");
                if (timeSpan.Hours == param.OutReportTimeMorning.Hour)
                {
                    sb_data.Append("夜班");
                }
                else if (timeSpan.Hours == param.OutReportTimeNight.Hour)
                {
                    sb_data.Append("白班");
                }
                sb_data.Append(equipmentData.StartCalRunTime.ToString("yyyy/MM/dd") + ",");
                sb_data.Append(equipmentData.StartCalRunTime.ToString("HH:mm:ss") + ",");
                sb_data.Append(DateTime.Now.ToString("yyyy/MM/dd") + ",");
                sb_data.Append(DateTime.Now.ToString("HH:mm:ss") + ",");
                sb_data.Append(equipmentData.AllProOpenTime.TotalMinutes + ",");
                sb_data.Append(equipmentData.AutoRunTime.TotalMinutes + ",");
                double waitTime = equipmentData.WaitTime.TotalMinutes + equipmentData.IdelTime.TotalMinutes + equipmentData.SetupTime.TotalMinutes;
                sb_data.Append(waitTime + ",");
                sb_data.Append(equipmentData.WarnTime.TotalMinutes + "," + ",");

                double runRate = equipmentData.AutoRunTime.TotalMinutes / equipmentData.AllProOpenTime.TotalMinutes;
                sb_data.Append(runRate.ToString("f0") + "%,");
                sb_data.Append(equipmentData.AOITotalNum + ",");
                sb_data.Append(equipmentData.RunErrorNum + ",");
                sb_data.Append(equipmentData.AOIRateNGNum + ",");//拍照校验失败
                sb_data.Append("0,");//重复码
                sb_data.Append(equipmentData.OCRErrorNum + ",");//识别错误
                sb_data.Append("0,");//识别错误
                sb_data.Append("0%,");//报警率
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
