using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using DataStructure;
using HalconDotNet;
using InspectDataSummary;
using InspectionSystem;
using PublicFuctionMeth;
using SubInspectStation.Models;
using SubInspectStation.Param;
using SubInspectStation.Result;

namespace SubInspectStation.Station
{
    public class ReviewStation : Station,Service.IReviewService
    {
        public ReviewStation() { }
        public ReviewStation(string name) : base(name) { }


        public ReviewWorkerParam _WokerParam;
        public override DevicesCol GetDeviceCol()
        {
            return _DevicesCol;
        }

        public override UserControl GetStationForm()
        {
            View.ReviewStationView View = new View.ReviewStationView(this);
            View.Dock = DockStyle.Fill;
            View.Show();
            return View;
        }

        public override WorkerParam GetWorkParam()
        {
            return _WokerParam;
        }

        public override WorkerParam LoadWorkParam(string paramDir, string recipeName)
        {
            string recipeDir = paramDir + "\\" + recipeName + "\\SubStation\\" + Name + "\\";
            string paramFilePath = recipeDir + WorkerParam.ParamFileName;
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(ReviewWorkerParam));
            ReviewWorkerParam param = null;
            if (File.Exists(paramFilePath))
            {
                using (FileStream fs = new FileStream(paramFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    param = xmlSerializer.Deserialize(fs) as ReviewWorkerParam;
                }
            }
            else
            {

                param = new ReviewWorkerParam();
            }

            param.RecipeDir = paramDir;
            param.ParamFilePath = paramFilePath;
            param.ParamFileDir = recipeDir;
            param.RecipeName = recipeName;
            param.LoadParam(recipeDir, recipeName);
            return param;
        }

        public override bool Run(WaferStatue waferStatue, WorkerParam workParam, RunProcessData runProcessData, out WorkedResult resultdata, out string mes)
        {
            mes = "";
            resultdata = new WorkedResult();
            return true;
        }




        public override void SetDeviceCol(DevicesCol deviceCol)
        {
            _DevicesCol = deviceCol;
            Focuser = new AutoFocusSystem.Focuser();
            Focuser.SetDeviceObj(deviceCol.mCard, deviceCol.SubCamera, deviceCol.lightConfig, _StationParam.FocusAxisIndex, deviceCol._SubCameraOperator);
        }

        public override void SetWorkParam(string paramDir, string recipeName)
        {
            WorkerParam workerParam = LoadWorkParam(paramDir, recipeName);
            if (workerParam is ReviewWorkerParam)
            {
                _WokerParam = (ReviewWorkerParam)workerParam;
            }
        }

        public bool Run(List<ChipInfo> chipInfos, WaferStatue waferStatue, ReviewWorkerParam workParam, RunProcessData runProcessData, out string mes)
        {
            mes = "";
         
            try
            {
                if (!waferStatue.UnAllowInspect)
                {
                    if (!GetRecordMesData(chipInfos, runProcessData.DataBaseDir, out List<CryRecordData> ChipsRecordDatas, out mes))
                    {
                        return false;
                    }

                    for (int i = 0; i < ChipsRecordDatas.Count; i++)
                    {
                        if (i < _WokerParam.MaxPointNum)
                        {
                            if (!PointWork(ChipsRecordDatas[i], workParam,_StationParam,runProcessData,out mes))
                            {
                                return false;
                            }
                        }
                    }

                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
          
        }

        public bool PointWork(CryRecordData cryRecordData, ReviewWorkerParam workerParam, StationParam workStationParam, RunProcessData runProcessData, out string mes)
        {

            if (workerParam.EnableSingleFocus)
            {
                if (MoveLocation(cryRecordData,workStationParam))
                {
                    Focuser.AutoFocus(workerParam._AutoFocusParam, workerParam.MainFocusAxisValue, out mes);
                  
                }
            }

            mes = "";
            for (int i = 0; i < cryRecordData.DefectDatas.Count; i++)
            {
                if (i < workerParam.MaxSinglePointNum)
                {
                    if (MoveLocation(cryRecordData.DefectDatas[i] , workStationParam))
                    {
                        if (!workerParam.EnableSingleFocus)
                        {
                            Focuser.AutoFocus(workerParam._AutoFocusParam, workerParam.MainFocusAxisValue, out mes);
                        }

                        if (!_DevicesCol._SubCameraOperator.CameraSoftTrigger(workerParam._MainLightConfigs, out HObject img, out mes, true))
                        {
                            return false;
                        }

                        DateTime dateTime = DateTime.Now;
                        string cryDir = runProcessData.DataBaseDir + "\\DefectDataImg\\" + cryRecordData.ShotRow + "_" + cryRecordData.ShotColumn + "_" + cryRecordData.WaferImageRow + "_" + cryRecordData.WaferImageCol + "\\";
                        if (!Directory.Exists(cryDir))
                        {
                            Directory.CreateDirectory(cryDir);
                        }
                        string strFileFullPath = cryDir + cryRecordData.DefectDatas[i].CenterRow + "_" + cryRecordData.DefectDatas[i].CenterColumn+ ".bmp";

                        HOperatorSet.WriteImage(img, "bmp", 0, strFileFullPath);
                    }
                    else
                    {
                        mes += "移动至指定位置复检位置失败";
                        return false;
                    }
                }
            }
            return true;
        }
        public bool MoveLocation(CryDefectData cryDefectData, StationParam workStationParam)
        {
            double RowAxis = cryDefectData.DefectAxisRow + workStationParam.pRowOffset ;
            double ColumnAxis = cryDefectData.DefectAxisColumn + workStationParam.pColOffset;
        
            _DevicesCol.mCard._Card.MoveAxisToAbsolute(workStationParam.RowAxisIndex, RowAxis, 100);
            _DevicesCol.mCard._Card.MoveAxisToAbsolute(workStationParam.ColAxisIndex, ColumnAxis, 100);
           

            _DevicesCol.mCard._Card.WaitAllAxisStop(60000);
            Thread.Sleep(100);//等待100ms等轴停稳定，这里不可能没停稳定
            double curRow = 0, curCol = 0, curZ = 0, curA = 0;
            _DevicesCol.mCard._Card.GetAxisPosition(workStationParam.RowAxisIndex, ref curRow);
            _DevicesCol.mCard._Card.GetAxisPosition(workStationParam.ColAxisIndex, ref curCol);
            _DevicesCol.mCard._Card.GetAxisPosition(workStationParam.FocusAxisIndex, ref curZ);
            _DevicesCol.mCard._Card.GetAxisPosition(workStationParam.AngleAxisIndex, ref curA);
            Log.Info("||目标晶粒：R_" + cryDefectData.WaferRow + "||C_" + cryDefectData.WaferColumn + "\r\n" +
               "移动坐标Row::" + RowAxis + "_" + "移动坐标Col::" + ColumnAxis);

            //判断轴是否走到位
            string mes = "";
            if (!_DevicesCol.mCard.CheckPosition(new int[] { workStationParam.RowAxisIndex, workStationParam.ColAxisIndex }, new double[] { RowAxis, ColumnAxis }, ref mes))
            {
                //轴没走到位
                //异常不再进行下步动作
                Log.Error("ERROR::未移动到指定位置请检查驱动器是否报警_" + mes);
                return false;
            }

            return true;
        }

        public bool MoveLocation(CryRecordData Data, StationParam workStationParam)
        {
            double RowAxis = Data.CryAxisRow + workStationParam.pRowOffset;
            double ColumnAxis = Data.CryAxisCol + workStationParam.pColOffset;

            _DevicesCol.mCard._Card.MoveAxisToAbsolute(workStationParam.RowAxisIndex, RowAxis, 100);
            _DevicesCol.mCard._Card.MoveAxisToAbsolute(workStationParam.ColAxisIndex, ColumnAxis, 100);


            _DevicesCol.mCard._Card.WaitAllAxisStop(60000);
            Thread.Sleep(100);//等待100ms等轴停稳定，这里不可能没停稳定
            double curRow = 0, curCol = 0;
            _DevicesCol.mCard._Card.GetAxisPosition(workStationParam.RowAxisIndex, ref curRow);
            _DevicesCol.mCard._Card.GetAxisPosition(workStationParam.ColAxisIndex, ref curCol);
           
            Log.Info("||目标晶粒：R_" + Data.WaferRow + "||C_" + Data.WaferCol + "\r\n" +
               "移动坐标Row::" + RowAxis + "_" + "移动坐标Col::" + ColumnAxis);

            //判断轴是否走到位
            string mes = "";
            if (!_DevicesCol.mCard.CheckPosition(new int[] { workStationParam.RowAxisIndex, workStationParam.ColAxisIndex }, new double[] { RowAxis, ColumnAxis }, ref mes))
            {
                //轴没走到位
                //异常不再进行下步动作
                Log.Error("ERROR::未移动到指定位置请检查驱动器是否报警_" + mes);
                return false;
            }

            return true;
        }

        public bool GetRecordMesData(List<ChipInfo> chips,string chipFilePath, out List<CryRecordData> ChipsRecordDatas,out string mes)
        {
            ChipsRecordDatas = new List<CryRecordData>();
            StringBuilder str = new StringBuilder();
            bool rst = true;
            if (Directory.Exists(chipFilePath + "\\DefectData"))
            {

                DirectoryInfo defectInfo = new DirectoryInfo(chipFilePath + "\\DefectData");
                FileInfo[] defectFiles = defectInfo.GetFiles("*.xml");

                foreach (ChipInfo item in chips)
                {
                    if (item.m_Bin > 1)
                    {
                        FileInfo file = defectFiles.FirstOrDefault(s => s.Name.Equals(item.m_RowIndex + "_" + item.m_ColIndex + "_" + item.m_row_Image + "_" + item.m_col_Image + ".xml"));
                        if (file != null)
                        {
                            CryRecordData cryData = XmlSerializer<CryRecordData>.Load(file.FullName);
                            if (cryData != null)
                            {
                                cryData.SetWaferPoint(item.m_waferrow, item.m_wafercol);
                                cryData.SetWaferImagePoint(item.m_row_Image, item.m_col_Image);
                                cryData.SetCryAxisPoint(item.m_AxisRowWorld, item.m_AxisColWorld);
                                ChipsRecordDatas.Add(cryData);
                            }
                            else
                            {
                                str.Append("加载晶粒瑕疵数据失败:R_" + item.m_waferrow + "_C_" + item.m_wafercol + file.FullName);
                                rst = false;
                            }
                        }
                        else
                        {
                            str.Append("瑕疵文件夹中:" + chipFilePath + "\\DefectData||找不到晶粒瑕疵文件:" + item.m_RowIndex + "_" + item.m_ColIndex + "_" + item.m_row_Image + "_" + item.m_col_Image + ".xml");
                            rst = false;
                        }
                    }
                }
            }
            else
            {
                str.Append("未找到瑕疵信息文件夹,请确认是否设置保留瑕疵文件" + chipFilePath + "\\DefectData");
                rst = false;
              
            }

            mes = str.ToString();
            return rst;
        }
    }
}
