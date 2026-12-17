using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SubInspectStation.Models
{
    public class PlatRotate
    {
        public PlatRotate() { }
        public PlatRotate(Param.StationParam stationParam, MotionCard.MotionCardDevice card, OPTC.OPTController  lightControl, CameraWorkOperator.CameraWorkOperator cameraWorkOperator)
        {
            _LightControl = lightControl;
            _Card = card;
            _CameraWorkOperator = cameraWorkOperator;

            RowAxisIndex = _Card.ImageRowAxis;
            ColAxisIndex = _Card.ImageColumnAxis;
          
            velRow = stationParam.RowVel;
            velCol = stationParam.ColVel;
            velFocus = stationParam.FocusVel;
            velAngle = stationParam.RotateVel;
        }
            

        MotionCard.MotionCardDevice _Card = new MotionCard.MotionCardDevice();
        OPTC.OPTController _LightControl;
        CameraWorkOperator.CameraWorkOperator _CameraWorkOperator;

        int RowAxisIndex = 0;
        int ColAxisIndex = 0;
        int FocusAxisIndex = 2;
        int AngleAxisIndex = 3;

        double velRow = 0;
        double velCol = 0;
        double velAngle = 0;
        double velFocus = 0;
        /// <summary>
        /// 失败后，带大晶体寻找拍照视野
        /// </summary>
        /// <param name="CameraID"></param>
        /// <returns></returns>
        public bool AutoCorrect(PlatRotateParam platRotateParam, InspectionSystem.VisionMatchWorker visionMatchWorker,BindingList<OPTC.LightConfig> lightConfigs,double focusAxis, double axis0Local, double axis1Local, out string mes, ViewWindow.HWindow_Final hwindow = null)
        {
            mes = "";
            bool result = false;

            List<HObject> imgs = new List<HObject>();
            int num = 0;
            Stopwatch stopw = new Stopwatch();
            List<double> MoveLocalAxis0 = new List<double>();
            List<double> MoveLocalAxis1 = new List<double>();

            _Card._Card.MoveAxisToAbsolute(FocusAxisIndex, focusAxis, velFocus);
            _Card._Card.WaitAllAxisStop(20000);
            Thread.Sleep(50);
       
            MoveLocalAxis0.Add(axis0Local);
            MoveLocalAxis1.Add(axis1Local);
            if (platRotateParam.EnableMutilRotate)
            {
                double step = 360 / platRotateParam.RotateCount;
                for (int i = 0; i < platRotateParam.RotateCount; i++)
                {
                    double angle = i * step;

                    // 将角度转换为弧度
                    double thetaRadians = angle * (Math.PI / 180.0);

                    // 使用三角函数计算新点的坐标
                    MoveLocalAxis0.Add(axis0Local + platRotateParam.DilaArea * Math.Cos(thetaRadians));
                    MoveLocalAxis1.Add(axis1Local + platRotateParam.DilaArea * Math.Sin(thetaRadians));
                }
            }
      
            for (int a = 0; a < MoveLocalAxis0.Count; a++)
            {
                _Card._Card.MoveAxisToAbsolute(RowAxisIndex, MoveLocalAxis0[a], velRow);
                _Card._Card.MoveAxisToAbsolute(ColAxisIndex, MoveLocalAxis1[a], velCol);
                _Card._Card.WaitAllAxisStop(20000);
                Thread.Sleep(50);
                num = 0;
                while (num < platRotateParam.RotateCount)
                {
                    num++;
                    foreach (HObject item in imgs)
                    {
                        item.Dispose();
                    }
                    imgs.Clear();
                    if (!_CameraWorkOperator.CameraSoftTriggers(lightConfigs.ToList(), out imgs, out mes,true))
                    {
                        mes += "载台转正转码出现异常" ;
                        Log.Error(mes);
                        return false;
                    }
               
                    InspectionSystem.MatchMeths.MatchResult matchResult = new InspectionSystem.MatchMeths.MatchResult();

                    visionMatchWorker.StartMatchOnly(imgs, out matchResult, "All", platRotateParam.StartAngle, platRotateParam.StepAngle, platRotateParam.MatchNum, platRotateParam.MatchScore);
                    //显示
                    if (hwindow != null)
                    {
                        HOperatorSet.SetDraw(hwindow.HalconWindow, "margin");
                        hwindow.DispImage(imgs[0]);

                    }
                    bool re;
                    if (matchResult.Rows.Length > 0)
                    {
                        HTuple sortAngles = matchResult.Phis.TupleSort();
                        //取中值
                        double angle = sortAngles.TupleMedian();
                        //大于45度则认为异常
                        if (angle > (45 * 3.14 / 180) || angle < -(45 * 3.14 / 180))
                        {
                            result = false;
                            continue;
                        }

                        double posiiton = -angle *_Card.DegreeRate; //算出实际要走的位置
                        sortAngles.Dispose();
                        HOperatorSet.TupleDeg(angle, out sortAngles);
                        re = _Card._Card.MoveAxisToReletive(AngleAxisIndex, posiiton, velAngle);
                        _Card.WaitMutlAxisStop(new int[] { 3 }, 10000);
                        if (platRotateParam.RotateWaferOnce)
                        {
                            //角度已经满足要求退出
                            Log.Info("最后图片角度为:" + sortAngles.D);
                            result = true;

                            goto RotateFinish;
                        }

                        if (Math.Abs(sortAngles.D) < platRotateParam.RoatateAllowOffset)
                        {
                            //角度已经满足要求退出
                            Log.Info("最后图片角度为:" + sortAngles.D);
                            result = true;

                            goto RotateFinish;
                        }


                        if (re)
                        {
                            Log.Info("角度:" + sortAngles.D);
                            result = false;
                        }
                        else
                        {
                            Log.Error("转轴移动失败:请检测驱动器是否异常" + posiiton);
                            result = false;
                            goto RotateFinish;
                        }

                        if (num == platRotateParam.RotateCount)
                        {
                            mes = "未获取到晶粒角度-次数已超出--请检查图片是否清晰,加载档案是否正确!!\r\n";
                            result = false;
                            goto RotateFinish;
                        }
                    }
                    else
                    {
                        mes = "未定位到晶粒数目--请检查图片是否清晰,加载档案是否正确!!\r\n";
                        result = false;
                        break;

                    }
                    Thread.Sleep(50);
                }
            }
            RotateFinish:

            foreach (HObject item in imgs)
            {
                item.Dispose();
            }
            imgs.Clear();
         
     
            return result;
        }
    }

    public class  PlatRotateParam
    {


        [CategoryAttribute("1.晶圆片转正"), DisplayName("2.1:定位参数-起始角度")]
        public double StartAngle { get; set; } = -15;
        [CategoryAttribute("1.晶圆片转正"), DisplayName("2.2:定位参数-角度范围")]
        public double StepAngle { get; set; } = 30;
        [CategoryAttribute("1.晶圆片转正"), DisplayName("2.3:定位参数-匹配数目")]
        public int MatchNum { get; set; } = 100;
        [CategoryAttribute("1.晶圆片转正"), DisplayName("2.4:定位参数-匹配分数")]
        public double MatchScore { get; set; } = 0.65;
        [CategoryAttribute("1.晶圆片转正"), DisplayName("2.5:定位参数-转正允许误差")]
        public double RoatateAllowOffset { get; set; } = 0.2;
        [CategoryAttribute("1.晶圆片转正"), DisplayName("2.6:定位参数-转正最大判断次数")]
        public double RoatateCount { get; set; } = 4;


        [CategoryAttribute("1.晶圆片转正"), DisplayName("1.1:启用多次转正")]
        public bool EnableMutilRotate { get; set; } = false;
        [CategoryAttribute("1.晶圆片转正"), DisplayName("1.2:转正扩散范围")]
        public int DilaArea { get; set; } = 50;
        [CategoryAttribute("1.晶圆片转正"), DisplayName("1.3:多次转正点位次数")]
        public int RotateCount { get; set; } = 8;
        [CategoryAttribute("1.晶圆片转正"), DisplayName("1.4:启用一次定位转正"), DescriptionAttribute("启用后，一次定位后便直接转正，不再确认转正角度")]
        public bool RotateWaferOnce { get; set; } = false;
    }
}
