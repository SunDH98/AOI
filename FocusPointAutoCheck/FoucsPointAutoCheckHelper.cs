using CameraFactory;
using MotionCard;
using OPTC;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace FocusPointAutoCheck
{
    public class FoucsPointAutoCheckHelper
    {
        public FoucsPointAutoCheckHelper(string baseParamDir) 
        {
            InitParam(baseParamDir);                                        
        }
        public FoucsPointAutoCheckHelper()
        {
           
        }

        void InitParam(string baseParamDir)
        {
            FocusPointAutoCheckParam.Load(baseParamDir, out focusPointAutoCheckParam, out string mes);

        }
        public void SaveParam()
        {
            focusPointAutoCheckParam.SaveParam();
        }

        public FocusPointAutoCheckParam focusPointAutoCheckParam = new FocusPointAutoCheckParam();

        public AutoFocusSystem.Focuser MainAutoFocuser;
        public MotionCardDevice Card;
        int FocusAxis = 2;

        public void SetDeviceObj(MotionCardDevice card, int focusAxis, OPTController lightControl,CameraBase cameraBase, CameraWorkOperator.CameraWorkOperator cameraOpera, AutoFocusSystem.AutoFocusParam param)
        {
            FocusAxis = focusAxis;
            MainAutoFocuser = new AutoFocusSystem.Focuser();
            MainAutoFocuser.SetDeviceObj(card, cameraBase, lightControl, focusAxis, cameraOpera);
            MainAutoFocuser.SetFocusParam(param);
          
            Card = card;
        }


        [XmlIgnore]
        public int InspectCount { get; set; } = 0;
        [XmlIgnore]
        public Stopwatch IntervalTime { get; set; }=new Stopwatch();
        public bool CanStartCheckFocusValue()
        {
            if (focusPointAutoCheckParam.EnableAutoFocusValueCheck)
            {
                switch (focusPointAutoCheckParam.CheckType)
                {
                    case FocusPointAutoCheckParam.StartCheckType.检测数目:
                        {
                            if (InspectCount==0)
                            {
                                InspectCount = 1;
                                return true;
                            }
                            if (InspectCount > focusPointAutoCheckParam.checkNumIntervel)
                            {
                                InspectCount = 1;
                                return true;
                            }
                            else
                            {
                                InspectCount++;
                            }
                        }
                        break;
                    case FocusPointAutoCheckParam.StartCheckType.时间间隔:
                        {
                            if (!IntervalTime.IsRunning)
                            {
                                IntervalTime.Start();
                                return true;
                            }
                            else if (IntervalTime.Elapsed.TotalMinutes > focusPointAutoCheckParam.checkIntervelMimute)
                            {
                                IntervalTime.Restart();
                                return true;
                            }
                            break;
                        }
                    default:
                        break;
                }


            }

            return false;
        }


        public bool StartFocusValeCheck(AxisConfig foucusAixs, out double diffValue, out string mes)
        {
            mes = "";
            diffValue = 0;

            if (!MoveToFocusLocal(out mes))
            {
                mes += "移动至对焦检测位置失败";
                return false;
            }


            if (MainAutoFocuser.AutoFocus(MainAutoFocuser.AutoFocusParam, focusPointAutoCheckParam.SettingHeightFocusValue, out mes))
            {
                double AXIT = MainAutoFocuser.FocusPosition;


                bool Change = false;


                switch (focusPointAutoCheckParam.OffsetType)
                {
                    case FocusPointAutoCheckParam.校准方式.回原偏移:
                        {
                            diffValue = AXIT - focusPointAutoCheckParam.SettingHeightFocusValue;
                            if (Math.Abs(diffValue) > focusPointAutoCheckParam.AllowAddOffsetValue)
                            {
                                Change = true;
                                focusPointAutoCheckParam.CurFocusValueOffset += diffValue;
                                diffValue = focusPointAutoCheckParam.CurFocusValueOffset;
                                if (Card.GoHomeAxit(FocusAxis, diffValue, out mes))
                                {
                                    focusPointAutoCheckParam.SaveParam();
                                }
                            }
                            break;
                        }

                    case FocusPointAutoCheckParam.校准方式.添加补偿:
                        {
                            diffValue = (AXIT - focusPointAutoCheckParam.SettingHeightFocusValue);
                            if (Math.Abs(foucusAixs.AxisDiffValue - diffValue) > focusPointAutoCheckParam.AllowAddOffsetValue)
                            {
                                Change = true;
                                focusPointAutoCheckParam.CurFocusValueOffset = diffValue;
                                focusPointAutoCheckParam.SaveParam();
                            }
                            break;
                        }
                    default:
                        break;
                }


                if (focusPointAutoCheckParam.EnableAutoFocusValueWriteFile)
                {
                    string fileDir = focusPointAutoCheckParam.FileDir + "\\" + DateTime.Now.ToString("yyyyMMdd");
                    if (!Directory.Exists(fileDir))
                    {
                        Directory.CreateDirectory(fileDir);
                    }
                    if (!File.Exists(fileDir + "\\FocusValueFile.csv"))
                    {
                        using (StreamWriter fs = new StreamWriter(fileDir + "\\FocusValueFile.csv", false, Encoding.Default))
                        {
                            fs.WriteLine("时间,对焦高度,高度差,有无补充");

                        }
                    }
                    using (StreamWriter fs = new StreamWriter(fileDir + "\\FocusValueFile.csv", true, Encoding.Default))
                    {
                        string WriteMes = DateTime.Now.ToString("yyyyMMdd-HH:mm:ss");
                        WriteMes += ("," + AXIT);
                        WriteMes += ("," + diffValue);
                        WriteMes += ("," + Change);
                        fs.WriteLine(WriteMes);
                    }
                }
                return Change;
            } 
            else
            {
                mes += "焦距检测获取不到最佳焦距";
                return false;
            }
         

         
        }

        public bool AxisGoHomeShift(out string mes)
        {
            if (Card.GoHomeAxit(FocusAxis, focusPointAutoCheckParam.CurFocusValueOffset, out mes))
            {
                focusPointAutoCheckParam.SaveParam();
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool MoveToFocusLocal(out string mes)
        {
            mes = "";
            Card._Card.MoveAxisToAbsolute(0, focusPointAutoCheckParam.FocusLocalRow, 200);
            Thread.Sleep(5);
            Card._Card.MoveAxisToAbsolute(1, focusPointAutoCheckParam.FocusLocalCol, 200);
            Thread.Sleep(5);


            Card._Card.MoveAxisToAbsolute(2, focusPointAutoCheckParam.SettingHeightFocusValue - Card.config.AxisParams[2].AxisDiffValue, 100);
            Thread.Sleep(5);
            Card._Card.MoveAxisToAbsolute(3, focusPointAutoCheckParam.FocusLocalRotatePoint, 2);
            Thread.Sleep(5);
            Card._Card.WaitAllAxisStop(500000);
            Thread.Sleep(300);
            if (!Card.CheckPosition(new int[] { 0, 1, 2, 3 }, new double[] { focusPointAutoCheckParam.FocusLocalRow, focusPointAutoCheckParam.FocusLocalCol, focusPointAutoCheckParam.SettingHeightFocusValue, focusPointAutoCheckParam.FocusLocalRotatePoint }, ref mes))
            {
                mes += "未到达对焦位置，请检查驱动器是否报警";
                return false;
            }
            return true;
        }


        public void SetFocusLocal()
        {
            if (Card != null)
            {
                //以脉冲为单位
                double zPos = 0;
                Card._Card.GetAxisPosition(0, ref zPos);
                focusPointAutoCheckParam.FocusLocalRow = zPos;
                Card._Card.GetAxisPosition(1, ref zPos);
                focusPointAutoCheckParam.FocusLocalCol = zPos;
                Card._Card.GetAxisPosition(3, ref zPos);
                focusPointAutoCheckParam.FocusLocalRotatePoint = zPos;

            }
        }
    }
}
