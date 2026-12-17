using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MotionCard;
using System.Windows.Forms;
using System.Diagnostics;
using System.Threading;
using System.Xml.Serialization;
using System.ComponentModel;

namespace D_AOISystem
{
    public enum SingleLight
    {
        GreenLight = 0,
        YellowLight = 1,
        RedLight = 2
    }


    public enum ScanOrientate
    {
        Forward = 1,
        Backward = -1
    }

    public enum CasseType
    {
        Casse_4 = 4,
        Casse_6 = 6,
    }

    public class MotionCardDevice
    {
        public MotionCardManager mMotionCardManager;

        [XmlIgnore]
        public Action<List<string>> UpdatePosAction;

        [Browsable(false)]
        [XmlIgnore]
        public MotionCardConfig config
        {
            get
            {
                return mMotionCardManager.config;
            }
        }

        [Browsable(false)]
        [XmlIgnore]
        public IMotionCard _Card
        {
            get
            {
                return mMotionCardManager._Card;
            }
        }

        public MotionCardDevice()
        {
            if (mMotionCardManager == null) mMotionCardManager = new MotionCardManager();
            
        }

        private double mStartPointAixs0;
        private double mStartPointAixs1;
        private double mStartPointAixs2;
        private double mStartPointAixs3;
        private double m_StartPointAixs0MoveVel = 160, m_StartPointAixs1MoveVel = 160, m_StartPointAixs2MoveVel = 5, m_StartPointAixs3MoveVel = 3;
        private double mScanMoveVel, mMoveAcc, mMoveDec, mMoveRate;
        private double mDegreeRate = 58.4;
        private int mCylinderIO, mCylinderOKIO;
        private int mCylinderMiddleIO, mCylinderMiddleOKIO;
        private int mCylinderOutsideIO, mCylinderOutsideOKIO;
        private double mPutGetPositionAxis0, mPutGetPositionAxis1, mPutGetPositionAxis3;
        private double mPutGetPositionAxis0MoveVel = 160, mPutGetPositionAxis1MoveVel = 160, mPutGetPositionAxis2MoveVel = 5, mPutGetPositionAxis3MoveVel = 3;


        [CategoryAttribute("上下料位置"), DisplayName("坐标:轴0")]
        public double PutGetPositionAxis0
        {
            get { return mPutGetPositionAxis0; }
            set { mPutGetPositionAxis0 = value; }
        }
        [CategoryAttribute("上下料位置"), DisplayName("坐标:轴1")]
        public double PutGetPositionAxis1
        {
            get { return mPutGetPositionAxis1; }
            set { mPutGetPositionAxis1 = value; }
        }
        [CategoryAttribute("上下料位置"), DisplayName("坐标:轴3")]
        public double PutGetPositionAxis3
        {
            get { return mPutGetPositionAxis3; }
            set { mPutGetPositionAxis3 = value; }
        }
        [CategoryAttribute("上下料位置"), DisplayName("速度:轴0")]
        public double PutGetPositionAxis0MoveVel
            {
            get { return mPutGetPositionAxis0MoveVel; }
            set { mPutGetPositionAxis0MoveVel = value; }
        }
        [CategoryAttribute("上下料位置"), DisplayName("速度:轴1")]
        public double PutGetPositionAxis1MoveVel
            {
            get { return mPutGetPositionAxis1MoveVel; }
            set { mPutGetPositionAxis1MoveVel = value; }
        }
      
        [CategoryAttribute("上下料位置"), DisplayName("速度:轴3")]
        public double PutGetPositionAxis3MoveVel
            {
            get { return mPutGetPositionAxis3MoveVel; }
            set { mPutGetPositionAxis3MoveVel = value; }
        }


        /// <summary>
        /// 产品的中心位置轴0坐标
        /// </summary>
        [CategoryAttribute("拍照中心位置"), DisplayName("坐标:0轴")]
        public double CenterPointAixs0
        {
            get { return mStartPointAixs0; }
            set { mStartPointAixs0 = value; }
        }
        /// <summary>
        /// 产品的中心位置轴1坐标
        /// </summary>
        [CategoryAttribute("拍照中心位置"), DisplayName("坐标:1轴")]
        public double CenterPointAixs1
        {
            get { return mStartPointAixs1; }
            set { mStartPointAixs1 = value; }
        }
        /// <summary>
        /// 产品的中心位置轴2坐标
        /// </summary>
        [CategoryAttribute("拍照中心位置"), DisplayName("坐标:2轴")]
        public double CenterPointAixs2
        {
            get { return mStartPointAixs2; }
            set { mStartPointAixs2 = value; }
        }
        [CategoryAttribute("拍照中心位置"), DisplayName("坐标:3轴")]
        public double CenterPointAixs3
        {
            get { return mStartPointAixs3; }
            set { mStartPointAixs3 = value; }
        }
        [CategoryAttribute("拍照中心位置"), DisplayName("速度:0轴")]
        public double CenterPointAixs0MoveVel
        {
            get { return m_StartPointAixs0MoveVel; }
            set { m_StartPointAixs0MoveVel = value; }
        }
        [CategoryAttribute("拍照中心位置"), DisplayName("速度:1轴")]
        public double CenterPointAixs1MoveVel
        {
            get { return m_StartPointAixs1MoveVel; }
            set { m_StartPointAixs1MoveVel = value; }
        }
        [CategoryAttribute("拍照中心位置"), DisplayName("速度:2轴")]
        public double CenterPointAixs2MoveVel
        {
            get { return m_StartPointAixs2MoveVel; }
            set { m_StartPointAixs2MoveVel = value; }
        }
        [CategoryAttribute("拍照中心位置"), DisplayName("速度:3轴")]
        public double CenterPointAixs3MoveVel
        {
            get { return m_StartPointAixs3MoveVel; }
            set { m_StartPointAixs3MoveVel = value; }
        }

        [CategoryAttribute("运动参数"), DisplayName("扫描速度")]
        public double ScanMoveVel
        {
            get { return mScanMoveVel; }
            set { mScanMoveVel = value; }
        }
        [CategoryAttribute("运动参数"), DisplayName("加速度")]
        public double MoveAcc
        {
            get { return mMoveAcc; }
            set { mMoveAcc = value; }
        }

        [CategoryAttribute("运动参数"), DisplayName("减速度")]
        public double MoveDec
        {
            get { return mMoveDec; }
            set { mMoveDec = value; }
        }

        [CategoryAttribute("运动参数"), DisplayName("速度比例")]
        public double MoveRate
        {
            get { return mMoveRate; }
            set { mMoveRate = value; }
        }
        [CategoryAttribute("运动参数"), DisplayName("角度比例")]
        public double DegreeRate
        {
            get { return mDegreeRate; }
            set { mDegreeRate = value; }
        }

        [CategoryAttribute("运动参数"), DisplayName("图像行移动轴")]
        public int ImageRowAxis { get; set; } = 1;
        [CategoryAttribute("运动参数"), DisplayName("图像列移动轴")]
        public int ImageColumnAxis { get; set; } = 0;


        private ScanOrientate mRowOrientation = ScanOrientate.Forward;
        private ScanOrientate mColOrientation = ScanOrientate.Forward;
        private bool mScanRowFirst = false;

        [CategoryAttribute("扫描参数"), DisplayName("轴0方向")]
        public ScanOrientate Aixs0Orientation
        {
            get { return mRowOrientation; }
            set { mRowOrientation = value; }
        }

        [CategoryAttribute("扫描参数"), DisplayName("轴1方向")]
        public ScanOrientate Axis1Orientation
        {
            get { return mColOrientation; }
            set { mColOrientation = value; }
        }

        [CategoryAttribute("扫描参数"), DisplayName("是否先扫描行")]
        public bool ScanRowFirst
        {
            get { return mScanRowFirst; }
            set { mScanRowFirst = value; }
        }

        [CategoryAttribute("扫描参数"), DisplayName("拍照间隔延时")]
        /// <summary>
        ///等待三道光拍完的延时时间，50ms
        /// </summary>
        public int LightDelayTime { set; get; } = 0;

        [CategoryAttribute("扫描参数"), DisplayName("到位拍照延时")]
        /// <summary>
        /// 运动到位后的延时，保证相机不抖动
        /// </summary>
        public int AxisMoveReachDelay { set; get; } = 0;
   

        [CategoryAttribute("气缸参数"), DisplayName("吸料内圈气缸IO")]
        public int CylinderIO
        {
            get { return mCylinderIO; }
            set { mCylinderIO = value; }
        }
        [CategoryAttribute("气缸参数"), DisplayName("吸料内圈完成IO")]
        public int CylinderOKIO
        {
            get { return mCylinderOKIO; }
            set { mCylinderOKIO = value; }
        }
        [CategoryAttribute("气缸参数"), DisplayName("吸料中圈气缸IO")]
        public int CylinderIOMiddle
        {
            get { return mCylinderMiddleIO; }
            set { mCylinderMiddleIO = value; }
        }
        [CategoryAttribute("气缸参数"), DisplayName("吸料完成中圈气缸IO")]
        public int CylinderOKIOMiddle
        {
            get { return mCylinderMiddleOKIO; }
            set { mCylinderMiddleOKIO = value; }
        }
        [CategoryAttribute("气缸参数"), DisplayName("吸料外圈气缸IO")]
        public int CylinderIOOutSide
        {
            get { return mCylinderOutsideIO; }
            set { mCylinderOutsideIO = value; }
        }
        [CategoryAttribute("气缸参数"), DisplayName("吸料完成外圈气缸IO")]
        public int CylinderOKIOOutside
        {
            get { return mCylinderOutsideOKIO; }
            set { mCylinderOutsideOKIO = value; }
        }

        [CategoryAttribute("相机触发IO"), DisplayName("主相机触发IO")]
        public int TriggerCameraIODetect { set; get; }
        [CategoryAttribute("相机触发IO"), DisplayName("背面相机触发IO")]
        public int TriggerCameraIOBack { set; get; }
     

        [CategoryAttribute("IO参数"), DisplayName("黄灯IO")]
        public int YellowLightIO { set; get; }

        [CategoryAttribute("IO参数"), DisplayName("绿灯IO")]
        public int GreenLightIO { set; get; }

        [CategoryAttribute("IO参数"), DisplayName("红灯IO")]
        public int RedLightIO { set; get; }

        [CategoryAttribute("IO参数"), DisplayName("蜂鸣器IO")]
        public int BuzzerIO { set; get; }

        [CategoryAttribute("IO参数"), DisplayName("背光气缸")]
        public int BackLight { set; get; }

        [CategoryAttribute("IO参数"), DisplayName("背光气缸感应")]
        public int BackLightOK { set; get; }


        [CategoryAttribute("料盒IO"), DisplayName("料盒1_IO_1")]
        public int Casse_1_IO_1 { set; get; }

        [CategoryAttribute("料盒IO"), DisplayName("料盒1_IO_2")]
        public int Casse_1_IO_2 { set; get; }
        [CategoryAttribute("料盒IO"), DisplayName("料盒2_IO_1")]
        public int Casse_2_IO_1 { set; get; }

        [CategoryAttribute("料盒IO"), DisplayName("料盒2_IO_2")]
        public int Casse_2_IO_2 { set; get; }
        [CategoryAttribute("料盒IO"), DisplayName("料盒3_IO_1")]
        public int Casse_3_IO_1 { set; get; }

        [CategoryAttribute("料盒IO"), DisplayName("料盒3_IO_2")]
        public int Casse_3_IO_2 { set; get; }
        [CategoryAttribute("料盒IO"), DisplayName("料盒4_IO_1")]
        public int Casse_4_IO_1 { set; get; }

        [CategoryAttribute("料盒IO"), DisplayName("料盒4_IO_2")]
        public int Casse_4_IO_2 { set; get; }
        [CategoryAttribute("料盒IO"), DisplayName("料盒5_IO_1")]
        public int Casse_5_IO_1 { set; get; }

        [CategoryAttribute("料盒IO"), DisplayName("料盒5_IO_2")]
        public int Casse_5_IO_2 { set; get; }
        [CategoryAttribute("料盒IO"), DisplayName("料盒6_IO_1")]
        public int Casse_6_IO_1 { set; get; }

        [CategoryAttribute("料盒IO"), DisplayName("料盒6_IO_2")]
        public int Casse_6_IO_2 { set; get; }
        [CategoryAttribute("料盒IO"), DisplayName("料盒7_IO_1")]
        public int Casse_7_IO_1 { set; get; }

        [CategoryAttribute("料盒IO"), DisplayName("料盒7_IO_2")]
        public int Casse_7_IO_2 { set; get; }

        [CategoryAttribute("系统参数"), DisplayName("位置移动误差范围")]
        public double MoveDiffArea { set; get; } = 0.5;
        [XmlIgnore]
        public object LockObj = new object();

        public bool InitCard()
        {
            //mMotionCardManager.InitMotionCard();//创建卡对象

            bool result = true;

            if (!mMotionCardManager.InitMotionCard())//创建卡对象
            {
                System.Windows.Forms.MessageBox.Show("初始化卡失败");
                result = false;

            }
            else
            {
                if (!_Card.Initialize())
                {
                    System.Windows.Forms.MessageBox.Show("打开运动控制卡异常");
                    result = false;
                }
                else
                {
                    //_Card.LoadSystemFile(); //载入所有基础参数

                    SetAxisParamAll();//载入定制参数

                    SevonOnOffAll(true);
                }
            }
            return result;
        }


        /// <summary>
        /// 更新信号灯状态
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void NoticeSingleLight(SingleLight mSingleLight)
        {
            lock (LockObj)
                {
                switch (mSingleLight)
                    {
                    //5蜂鸣器 ，4绿灯，3橙灯，2红灯
                    case SingleLight.GreenLight:
                        _Card.WriteIO(GreenLightIO, 1);
                        _Card.WriteIO(RedLightIO, 0);
                        _Card.WriteIO(YellowLightIO, 0);
                        SetBuzzer(false);
                        break;
                    case SingleLight.RedLight:
                        _Card.WriteIO(GreenLightIO, 0);
                        _Card.WriteIO(RedLightIO, 1);
                        _Card.WriteIO(YellowLightIO, 0);
                        SetBuzzer(true);
                        break;
                    case SingleLight.YellowLight:
                        _Card.WriteIO(GreenLightIO, 0);
                        _Card.WriteIO(RedLightIO, 0);
                        _Card.WriteIO(YellowLightIO, 1);
                        SetBuzzer(true);
                        break;
                    default:
                        break;
                    }
                }
           
        }

        /// <summary>
        /// 更新信号灯状态 0:绿灯，1:黄灯 2:红灯
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void NoticeSingleLight(int mSingleLight,bool isBuzzer)
        {
            lock (LockObj)
                {
                switch (mSingleLight)
                    {
                    //5蜂鸣器 ，4绿灯，3橙灯，2红灯
                    case (int)SingleLight.GreenLight:
                        _Card.WriteIO(GreenLightIO, 1);
                        _Card.WriteIO(RedLightIO, 0);
                        _Card.WriteIO(YellowLightIO, 0);
                        SetBuzzer(isBuzzer);
                        break;
                    case (int)SingleLight.RedLight:
                        _Card.WriteIO(GreenLightIO, 0);
                        _Card.WriteIO(RedLightIO, 1);
                        _Card.WriteIO(YellowLightIO, 0);
                        SetBuzzer(isBuzzer);
                        break;
                    case (int)SingleLight.YellowLight:
                        _Card.WriteIO(GreenLightIO, 0);
                        _Card.WriteIO(RedLightIO, 0);
                        _Card.WriteIO(YellowLightIO, 1);
                        SetBuzzer(isBuzzer);
                        break;
                    default:
                        break;
                    }
                }
    
        }

        /// <summary>
        /// 更新信号灯状态 0:绿灯，1:黄灯 2:红灯
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void NoticeLightBeeWork(int redWork,int greenWork, int yellowWork,bool beeWork)
        {
            lock (LockObj)
            {
                _Card.WriteIO(GreenLightIO, greenWork);
                _Card.WriteIO(RedLightIO, redWork);
                _Card.WriteIO(YellowLightIO, yellowWork);
                SetBuzzer(beeWork);
            }
        }


        /// <summary>
        /// 更新信号灯状态 0:绿灯，1:黄灯 2:红灯
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void OperateSingleLight(int mSingleLight, bool isLightOn, bool isBuzzer)
        {
            int on = isLightOn ? 1 : 0;
            lock (LockObj)
            {
                switch (mSingleLight)
                {
                    //5蜂鸣器 ，4绿灯，3橙灯，2红灯
                    case (int)SingleLight.GreenLight:
                        _Card.WriteIO(GreenLightIO, on);
                        SetBuzzer(isBuzzer);
                        break;
                    case (int)SingleLight.RedLight:
                        _Card.WriteIO(RedLightIO, on);
                        SetBuzzer(isBuzzer);
                        break;
                    case (int)SingleLight.YellowLight:
                        _Card.WriteIO(YellowLightIO, on);
                        SetBuzzer(isBuzzer);
                        break;
                    default:
                        break;
                }
            }

        }


        public void SetBuzzer(bool OnOff)
        {
            if(OnOff)
            {
                _Card.WriteIO(BuzzerIO, 1);
            }
            else
            {
                _Card.WriteIO(BuzzerIO, 0);
            }
        }


        public void BackLightOP(bool OnOff)
        {
            if(OnOff)
            {
                _Card.WriteIO(BackLight, 1);
            }
            else
            {
                _Card.WriteIO(BackLight, 0);
            }
           
        }

        /// <summary>
        /// 关闭所有灯
        /// </summary>
        public void CloseLight()
        {
            _Card.WriteIO(GreenLightIO, 0);
            _Card.WriteIO(RedLightIO, 0);
            _Card.WriteIO(YellowLightIO, 0);
        }

        public bool SetCylinder(bool isOpen, int WaitTime)
        {
            if (_Card == null) return false;

            //WaitTime = 10000;
            bool re = false;
            int status = 0;

            if(isOpen)
            {
                //打开真空
                bool bret_IO1 =  _Card.WriteIO(CylinderIO, 1);
                bool bret_IO2 = _Card.WriteIO(CylinderIOMiddle, 1);
                bool bret_IO3 =  _Card.WriteIO(CylinderIOOutSide, 1);
                if (bret_IO1 || bret_IO2 || bret_IO3)
                {
                    Stopwatch stopw = new Stopwatch();
                    stopw.Restart();                   
                    while (stopw.ElapsedMilliseconds < WaitTime)
                    {
                        //return true;
                        int nRetSum = 0;
                        _Card.ReadIO(CylinderOKIO, out status); //判断是不是吸合完成
                        nRetSum += status;
                       _Card.ReadIO(CylinderOKIOMiddle, out status);
                        nRetSum += status;
                        _Card.ReadIO(CylinderOKIOOutside, out status);
                        nRetSum += status;
                        if (nRetSum >= 1) //代表吸合成功
                        {
                            return true;
                        }

                    }
                    //MessageBox.Show("打开气缸异常！", "报警");
                    //HW.LogNet.WriteError("打开气缸异常！");
                }
                else
                {
                    //MessageBox.Show("打开气缸异常！", "报警");
                    HW.LogNet.WriteError("打开气缸异常！");
                }
            }
            else
            {
                bool bret_IO1 = _Card.WriteIO(CylinderIO, 0);
                bool bret_IO2 = _Card.WriteIO(CylinderIOMiddle, 0);
                bool bret_IO3 = _Card.WriteIO(CylinderIOOutSide, 0);
                if (bret_IO1 || bret_IO2 || bret_IO3)
                {
                    Stopwatch stopw = new Stopwatch();
                    stopw.Restart();
                    
                    while (stopw.ElapsedMilliseconds < WaitTime)
                    {
                        //return true;
                        int nRetSum = 0;
                        _Card.ReadIO(CylinderOKIO, out status); //判断是不是吸合完成
                        nRetSum += status;
                        _Card.ReadIO(CylinderOKIOMiddle, out status);
                        nRetSum += status;
                        _Card.ReadIO(CylinderOKIOOutside, out status);
                        nRetSum += status;
                        if (nRetSum ==0) //代表吸合成功
                        {
                            return true;
                        }

                    }
                    //MessageBox.Show("关闭气缸异常！", "报警");
                    HW.LogNet.WriteError("关闭气缸异常！");
                }
                else
                {
                    //MessageBox.Show("关闭气缸异常！", "报警");
                    HW.LogNet.WriteError("关闭气缸异常！");
                }
            }

            #region
            
            return false;
            #endregion
        }

     

        public void UpdatePos()
        {
            List<string> posList = new List<string>();

            if(UpdatePosAction!=null)
            {
                for (int i = 0; i < config.AxisCount; i++)
                {
                    double pos = 0;
                    _Card.GetAxisPosition(i, ref pos);

                    posList.Add(pos.ToString("#0.00"));

                }

                UpdatePosAction(posList);
            }
        }

        //获取轴当前坐标位置
        public bool GetCurPos(out List<string> listPos)
        {
            List<string> list_CurPos = new List<string> ();    
            for(int i = 0; i < config.AxisCount; i++)
            {
                double pos = 0;
                _Card.GetAxisPosition (i, ref pos);
                list_CurPos.Add (pos.ToString ("#0.00"));
            }
            listPos = list_CurPos;
            return true;
        }

        /// <summary>
        /// 设置xy轴的速度倍率
        /// </summary>
        /// <param name="MoveRate"></param>
        public void SetMoveRate(double MoveRate)
        {
            double Pulse = config.AxisParams[0].ScrewPulse;
            double Screw = config.AxisParams[0].ScrewPitch;
            if (config.AxisParams.Count > 1)
            {
                //AxisConfig axisocnfig1 = new AxisConfig();
                //axisocnfig1.AxisID = 0;
                //axisocnfig1.SFactor = config.AxiesParams[axisocnfig1.AxisID].SFactor;
                //axisocnfig1.Acceleration = config.AxiesParams[axisocnfig1.AxisID].Acceleration * MoveRate;
                //axisocnfig1.StopDeceleration = config.AxiesParams[axisocnfig1.AxisID].StopDeceleration * MoveRate;
                //axisocnfig1.MaxVelocity = config.AxiesParams[axisocnfig1.AxisID].MaxVelocity * MoveRate;

                //_Card.SetAxisParameters(axisocnfig1);
                //axisocnfig1.AxisID = 1;
                //axisocnfig1.SFactor = config.AxiesParams[axisocnfig1.AxisID].SFactor;
                //axisocnfig1.Acceleration = config.AxiesParams[axisocnfig1.AxisID].Acceleration * MoveRate;
                //axisocnfig1.StopDeceleration = config.AxiesParams[axisocnfig1.AxisID].StopDeceleration * MoveRate;
                //axisocnfig1.MaxVelocity = config.AxiesParams[axisocnfig1.AxisID].MaxVelocity * MoveRate;
                //_Card.SetAxisParameters(axisocnfig1);
            }
        }



        /// <summary>
        /// 更新轴定制参数
        /// </summary>
        public void SetAxisParamAll()
        {
            for (int i = 0; i < config.AxisCount; i++)
            {
                _Card.SetAxisParameters(i);
            }
        }





        /// <summary>
        /// 触发相机拍照（总线式只能IO触发）
        /// triggerIndex 触发模式， 
        /// lightTimes 触发光源第几道光，0为所有光源按顺序触发
        /// </summary>
        public void TriggerCamera(int triggerIndex = 0)
        {
            ////触发相机拍照（总线式只能IO触发）
            //_Card.WriteIO(TriggerCameraIO, 1);
            //Thread.Sleep(3);
            //_Card.WriteIO(TriggerCameraIO, 0);
            int sleepTimeUp = LightDelayTime;
            int sleepTimeDown = LightDelayTime;
            lock (LockObj)
            {
                switch (triggerIndex)
                {
                    case 0:
                        //检测
                        for (int i = 0; i < HW.Instance.lightConfig.GetLightCount(OPTC.LightGroupType.正检); i++)
                        {
                            if (i == HW.Instance.lightConfig.GetLightCount(OPTC.LightGroupType.正检) - 1)
                            {
                                //触发相机拍照（总线式只能IO触发）
                                _Card.WriteIO(this.TriggerCameraIODetect, 1);
                                Thread.Sleep(sleepTimeUp);
                                _Card.WriteIO(this.TriggerCameraIODetect, 0);
                            }
                            else
                            {
                                //触发相机拍照（总线式只能IO触发）
                                _Card.WriteIO(this.TriggerCameraIODetect, 1);
                                Thread.Sleep(sleepTimeUp);
                                _Card.WriteIO(this.TriggerCameraIODetect, 0);
                                Thread.Sleep(sleepTimeUp);
                                //海康30帧相机，延迟10，20
                            }


                        }
                        break;

                    default:
                        for (int i = 0; i < HW.Instance.lightConfig.GetLightCount(OPTC.LightGroupType.正检); i++)
                        {
                            //触发相机拍照（总线式只能IO触发）
                            _Card.WriteIO(this.TriggerCameraIODetect, 1);
                            Thread.Sleep(sleepTimeUp);
                            _Card.WriteIO(this.TriggerCameraIODetect, 0);
                            Thread.Sleep(sleepTimeDown);
                            //海康30帧相机，延迟10，20
                        }
                        break;
                }
            }

        }
        /// <summary>
        /// 触发相机拍照（总线式只能IO触发），离线时跟随配方使用的触发
        /// triggerIndex 触发模式， 
        /// lightTimes 触发光源第几道光，0为所有光源按顺序触发
        /// </summary>
        public void TriggerCamera(int triggerIndex, int lightTimes)
        {
            int sleepTimeUp = LightDelayTime;
            int sleepTimeDown = LightDelayTime;
            lock (LockObj)
            {
                switch (triggerIndex)
                {
                    case 0:
                        //检测
                        for (int i = 0; i < lightTimes; i++)
                        {
                            if (i == lightTimes - 1)
                            {
                                //触发相机拍照（总线式只能IO触发）
                                _Card.WriteIO(this.TriggerCameraIODetect, 1);
                                Thread.Sleep(sleepTimeUp);
                                _Card.WriteIO(this.TriggerCameraIODetect, 0);
                            }
                            else
                            {
                                //触发相机拍照（总线式只能IO触发）
                                _Card.WriteIO(this.TriggerCameraIODetect, 1);
                                Thread.Sleep(sleepTimeUp);
                                _Card.WriteIO(this.TriggerCameraIODetect, 0);
                                Thread.Sleep(sleepTimeUp);
                                //海康30帧相机，延迟10，20
                            }


                        }
                        break;

                    default:
                        for (int i = 0; i < lightTimes; i++)
                        {
                            //触发相机拍照（总线式只能IO触发）
                            _Card.WriteIO(this.TriggerCameraIODetect, 1);
                            Thread.Sleep(sleepTimeUp);
                            _Card.WriteIO(this.TriggerCameraIODetect, 0);
                            Thread.Sleep(sleepTimeDown);
                            //海康30帧相机，延迟10，20
                        }
                        break;
                }
            }

        }

        /// <summary>
        /// 触发相机拍照（总线式只能IO触发），离线时跟随配方使用的触发
        /// triggerIndex 触发模式， 
        /// lightTimes 触发光源第几道光，0为所有光源按顺序触发
        /// </summary>
        public void TriggerCamera(int lightTimes,List<int> lightType)
        {
            int sleepTimeUp = LightDelayTime;
            int sleepTimeDown = LightDelayTime;
            lock (LockObj)
            {
                //检测
                for (int i = 0; i < lightTimes; i++)
                {
                    if (i == lightTimes - 1)
                    {
                        if (lightType[i] == 1)
                        {
                            //触发相机拍照（总线式只能IO触发） 正面
                            _Card.WriteIO(this.TriggerCameraIODetect, 1);
                            DTools.CommonMethod.DelayMs(sleepTimeUp);
                            _Card.WriteIO(this.TriggerCameraIODetect, 0);
                        }
                        else if (lightType[i] == 2)
                        {
                            //触发相机拍照（总线式只能IO触发） 背面
                            _Card.WriteIO(this.TriggerCameraIOBack, 1);
                            DTools.CommonMethod.DelayMs(sleepTimeUp);
                            _Card.WriteIO(this.TriggerCameraIOBack, 0);
                        }

                    }
                    else
                    {
                        if (lightType[i] == 1)
                        {
                            //触发相机拍照（总线式只能IO触发）
                            _Card.WriteIO(this.TriggerCameraIODetect, 1);
                            DTools.CommonMethod.DelayMs(sleepTimeUp);
                            _Card.WriteIO(this.TriggerCameraIODetect, 0);
                            DTools.CommonMethod.DelayMs(sleepTimeUp);
                        }
                        else if (lightType[i] == 2)
                        {
                            //触发相机拍照（总线式只能IO触发）
                            _Card.WriteIO(this.TriggerCameraIOBack, 1);
                            DTools.CommonMethod.DelayMs(sleepTimeUp);
                            _Card.WriteIO(this.TriggerCameraIOBack, 0);
                            DTools.CommonMethod.DelayMs(sleepTimeUp);
                        }

                    }
                }
            }
        }


        public void SevonOnOffAll(bool onOff)
        {
            if (_Card == null) return;

            for (int i = 0; i < config.AxisCount; i++)
            {
                _Card.AxisPower(i, onOff);//伺服on
            }
        }


        public void GoHomeAll()
        {
            for (int i = 0; i < config.AxisCount; i++)
            {
                _Card.GoHomeAxis(i);//伺服on
            }
        }

        /// <summary>
        /// 移动到取放料位置，然后关闭气缸
        /// </summary>
        public bool MoveToTakePutPosition(double fVel0, double fVel1, double fVel3)
        {
            bool re = true;
            try
            {
                //SetMoveRate(config.MoveRate * 0.5);//设置走流程时的速度
                double positionx = PutGetPositionAxis0;
                double positiony = PutGetPositionAxis1;
                double positionr = PutGetPositionAxis3;
            
                _Card.MoveAxisToAbsolute(0, positionx, fVel0);
                _Card.MoveAxisToAbsolute(1, positiony, fVel1);
                _Card.MoveAxisToAbsolute(3, positionr, fVel3);//旋转轴
                _Card.WaitAllAxisStop(10000);

                if (!CheckPosition(new int[] { 0, 1, 3 }, new double[] { positionx, positiony, positionr }))
                {
                    HW.LogNet.WriteError("未到达上料位置，请检查驱动器是否报警");
                    re = false;
                }

            }
            catch (Exception ex)
            {
                HW.LogNet.WriteException(ex);
            }
            return re;

        }


        /// <summary>
        /// 判断料片是否在取料位,气缸是否关闭
        /// </summary>
        /// <returns></returns>
        public bool CheckTakePutPos()
        {
            bool re = true;
            try
            {
                //SetMoveRate(config.MoveRate * 0.5);//设置走流程时的速度
                double positionx = PutGetPositionAxis0;
                double positiony = PutGetPositionAxis1;
                double positionr = PutGetPositionAxis3;
  

                if (!CheckPosition(new int[] { 0, 1, 3 }, new double[] { positionx, positiony, positionr }))
                {
                    //NoticeSingleLight(SingleLight.RedLight);
                    HW.LogNet.WriteError("载台不在上料位置");
                    return false;
                }
            
            }
            catch (Exception ex)
            {
                HW.LogNet.WriteException(ex);
                re = false;
            }
            return re;
        }



        /// <summary>
        /// 判断料片是否在取料位,气缸是否关闭
        /// </summary>
        /// <returns></returns>
        public bool CheckCenterPos()
        {
            bool re = true;
            try
            {
                //SetMoveRate(config.MoveRate * 0.5);//设置走流程时的速度
                double positionx = CenterPointAixs0;
                double positiony = CenterPointAixs1;
                double positionr = CenterPointAixs3;


                if (!CheckPosition(new int[] { 0, 1, 3 }, new double[] { positionx, positiony, positionr }))
                {
                    return false;
                }
        
            }
            catch (Exception ex)
            {
                HW.LogNet.WriteException(ex);
                re = false;
            }
            return re;
        }
        /// <summary>
        /// 移动到拍照位置，然后关闭气缸
        /// </summary>
        public bool MoveToCentrePosition(double fVel0, double fVel1, double fVel3,double positionr)
        {
            bool re = true;
            try
            {
                //SetMoveRate(config.MoveRate * 0.5);//设置走流程时的速度
                double positionx = CenterPointAixs0;
                double positiony = CenterPointAixs1;
             
            

                _Card.MoveAxisToAbsolute(0, positionx, fVel0);
                Thread.Sleep(5);
                _Card.MoveAxisToAbsolute(1, positiony, fVel1);
                Thread.Sleep(5);
                _Card.MoveAxisToAbsolute(3, positionr, fVel3);
                Thread.Sleep(5);
                _Card.WaitAllAxisStop(20000);

                if (!CheckPosition(new int[] { 0, 1,3 }, new double[] { positionx, positiony, positionr }))
                {
                    NoticeSingleLight(SingleLight.RedLight);
                    MessageBox.Show("未到达拍照位置，请检查驱动器是否报警");
                    re = false;
                }

            }
            catch (Exception ex)
            {
                HW.LogNet.WriteException(ex);
            }
            return re;

        }
        /// <summary>
        /// 移动到拍照位置，然后关闭气缸
        /// </summary>
        public bool MoveToCentrePosition(double fVel0, double fVel1, double fVel3)
        {
            bool re = true;
            try
            {
                //SetMoveRate(config.MoveRate * 0.5);//设置走流程时的速度
                double positionx = CenterPointAixs0;
                double positiony = CenterPointAixs1;
                double positionr = CenterPointAixs3;

                _Card.MoveAxisToAbsolute(0, positionx, fVel0);
                Thread.Sleep(5);
                _Card.MoveAxisToAbsolute(1, positiony, fVel1);
                Thread.Sleep(5);
                _Card.MoveAxisToAbsolute(3, positionr, fVel3);
                Thread.Sleep(5);
                _Card.WaitAllAxisStop(20000);

                if (!CheckPosition(new int[] { 0, 1, 3 }, new double[] { positionx, positiony, positionr }))
                {
                    NoticeSingleLight(SingleLight.RedLight);
                    MessageBox.Show("未到达拍照位置，请检查驱动器是否报警");
                    re = false;
                }

            }
            catch (Exception ex)
            {
                HW.LogNet.WriteException(ex);
            }
            return re;

        }


        /// <summary>
        /// 移动到拍照位置，然后关闭气缸
        /// </summary>
        public bool MoveToBaseOnCenterPosition(double position0, double position1,double position3, double fVel0 = 100, double fVel1 = 100, double fVel3 = 100)
        {
            bool re = true;
            try
            {
                //SetMoveRate(config.MoveRate * 0.5);//设置走流程时的速度
                double positionx = CenterPointAixs0 + position0;
                double positiony = CenterPointAixs1 + position1;
        

                 _Card.MoveAxisToAbsolute(0, positionx, fVel0);
                Thread.Sleep(5);
                _Card.MoveAxisToAbsolute(1, positiony, fVel1);
                Thread.Sleep(5);
                _Card.MoveAxisToAbsolute(3, position3, fVel3);
                Thread.Sleep(5);
                _Card.WaitAllAxisStop(20000);

                if (!CheckPosition(new int[] { 0, 1, 3 }, new double[] { positionx, positiony, position3 }))
                {
                    //NoticeSingleLight(SingleLight.RedLight);
                    MessageBox.Show("未到达衬底边缘位置，请检查驱动器是否报警");
                    re = false;
                }

            }
            catch (Exception ex)
            {
                HW.LogNet.WriteException(ex);
            }
            return re;

        }


        public bool CheckPosition(int[] axis_id, double[] end_pos)
        {
            double cur_pos = 0;
            bool ret = true;

            if (axis_id.Length != end_pos.Length || axis_id.Length == 0)
            {
                MessageBox.Show("位置比较输入数量不对");
                return false;
            }

            for (int i = 0; i < axis_id.Length; i++)
            {
                _Card.GetAxisPosition(axis_id[i], ref cur_pos);
                if (Math.Abs(cur_pos - end_pos[i]) > MoveDiffArea)
                {
                    ret = ret && false;
                }
            }
            return ret;
        }


        public bool WaitStop(int timeOut)
        {
            return _Card.WaitAllAxisStop(timeOut);
        }
        //判断多轴是否停止
        public bool WaitMutlAxisStop(int[] axis, int timeOut)
        {
            bool bret = false;
            int nRet = 0;
            try
            {               
                foreach (var item in axis)
                {
                    bool ret = _Card.WaitAxisStop(item, timeOut);
                    nRet += ret == true ? 0 : 1;
                }
                bret = nRet > 0 ? false : true;
            }
            catch(Exception ex)
            {
                return false;
            }
            return bret;
        }

        public bool Lightting(SingleLight mSingleLight,string mTips)
        {
            try
            {
                switch (mSingleLight)
                {
                    //5蜂鸣器 ，4绿灯，3橙灯，2红灯
                    case SingleLight.GreenLight:
                        _Card.WriteIO(GreenLightIO, 1);
                        _Card.WriteIO(RedLightIO, 0);
                        _Card.WriteIO(YellowLightIO, 0);
                        break;
                    case SingleLight.RedLight:
                        _Card.WriteIO(5, 1);
                        _Card.WriteIO(GreenLightIO, 0);
                        _Card.WriteIO(RedLightIO, 1);
                        _Card.WriteIO(YellowLightIO, 0);

                        if (DialogResult.OK == MessageBox.Show(mTips, "Message", MessageBoxButtons.OK))
                        {
                            _Card.WriteIO(5, 0);
                        }

                        break;
                    case SingleLight.YellowLight:
                        _Card.WriteIO(5, 1);
                        _Card.WriteIO(GreenLightIO, 0);
                        _Card.WriteIO(RedLightIO, 0);
                        _Card.WriteIO(YellowLightIO, 1);

                        if (DialogResult.OK == MessageBox.Show(mTips, "Message", MessageBoxButtons.OK))
                        {
                            _Card.WriteIO(5, 0);
                        }

                        break;
                    default:
                        break;
                }
                return true;
            }
            catch 
            {
                return false;
            }
        }
        /// <summary>
        /// 获取料盒当前的IO状态
        /// casseNo::料盒号1-7
        /// casseType::料片类型4-IO1/6-IO0&&1
        /// </summary>
        /// <param name="casseNo"></param>
        /// <param name="casseType"></param>
        /// <returns></returns>
        public bool GetCassteIOState(int casseNo, int casseType )
        {
            if (_Card == null) 
                return false;
            bool bret = false;
            try
            {
               
                switch(casseNo)
                {
                    case 1:
                        bret = GetCasste_1_IOState(casseType);
                        break;
                    case 2:
                        bret = GetCasste_2_IOState(casseType);
                        break;
                    case 3:
                        bret = GetCasste_3_IOState(casseType);
                        break;
                    case 4:
                        bret = GetCasste_4_IOState(casseType);
                        break;
                    case 5:
                        bret = GetCasste_5_IOState(casseType);
                        break;
                    case 6:
                        bret = GetCasste_6_IOState(casseType);
                        break;
                    case 7:
                        bret = GetCasste_7_IOState(casseType);
                        break;
                    default:
                        bret = false;
                        break;
                }
               
                
            }
            catch (Exception ex){
                return false;
            }
            return bret;
        }
        #region 获取料盒状态私有函数
        /// <summary>
        /// 获取料盒是否存在的IO状态
        /// </summary>
        /// <param name="casseType"></param>
        /// <returns></returns>
        private bool GetCasste_1_IOState(int casseType)
        {
            if (_Card == null)
                return false;
            bool bret = false;
            try
            {
                int nSumState = 0;
                int nState = 0;
                switch ((CasseType)casseType)
                {
                    case CasseType.Casse_4:
                        _Card.ReadIO(Casse_1_IO_1, out nState);
                        bret = nState == 1 ? true : false;
                        break;
                    case CasseType.Casse_6:
                        _Card.ReadIO(Casse_1_IO_1, out nState);
                        nSumState += nState;
                        _Card.ReadIO(Casse_1_IO_2, out nState);
                        nSumState += nState;
                        bret = nSumState == 2 ? true : false;
                        break;
                    default:
                        _Card.ReadIO(Casse_1_IO_1, out nState);
                        nSumState += nState;
                        _Card.ReadIO(Casse_1_IO_2, out nState);
                        nSumState += nState;
                        bret = nSumState == 2 ? true : false;
                        break;
                }                       
                
            }
            catch(Exception ex)
            {
                return false;
            }
            return bret;
        }
        private bool GetCasste_2_IOState(int casseType)
        {
            if (_Card == null)
                return false;
            bool bret = false;
            try
            {
                int nSumState = 0;
                int nState = 0;
                switch ((CasseType)casseType)
                {
                    case CasseType.Casse_4:
                        _Card.ReadIO(Casse_2_IO_1, out nState);
                        bret = nState == 1 ? true : false;
                        break;
                    case CasseType.Casse_6:
                        _Card.ReadIO(Casse_2_IO_1, out nState);
                        nSumState += nState;
                        _Card.ReadIO(Casse_2_IO_2, out nState);
                        nSumState += nState;
                        bret = nSumState == 2 ? true : false;
                        break;
                    default:
                        _Card.ReadIO(Casse_2_IO_1, out nState);
                        nSumState += nState;
                        _Card.ReadIO(Casse_2_IO_2, out nState);
                        nSumState += nState;
                        bret = nSumState == 2 ? true : false;
                        break;
                }

            }
            catch (Exception ex)
            {
                return false;
            }
            return bret;
        }
        private bool GetCasste_3_IOState(int casseType)
        {
            if (_Card == null)
                return false;
            bool bret = false;
            try
            {
                int nSumState = 0;
                int nState = 0;
                switch ((CasseType)casseType)
                {
                    case CasseType.Casse_4:
                        _Card.ReadIO(Casse_3_IO_1, out nState);
                        bret = nState == 1 ? true : false;
                        break;
                    case CasseType.Casse_6:
                        _Card.ReadIO(Casse_3_IO_1, out nState);
                        nSumState += nState;
                        _Card.ReadIO(Casse_3_IO_2, out nState);
                        nSumState += nState;
                        bret = nSumState == 2 ? true : false;
                        break;
                    default:
                        _Card.ReadIO(Casse_3_IO_1, out nState);
                        nSumState += nState;
                        _Card.ReadIO(Casse_3_IO_2, out nState);
                        nSumState += nState;
                        bret = nSumState == 2 ? true : false;
                        break;
                }

            }
            catch (Exception ex)
            {
                return false;
            }
            return bret;
        }
        private bool GetCasste_4_IOState(int casseType)
        {
            if (_Card == null)
                return false;
            bool bret = false;
            try
            {
                int nSumState = 0;
                int nState = 0;
                switch ((CasseType)casseType)
                {
                    case CasseType.Casse_4:
                        _Card.ReadIO(Casse_4_IO_1, out nState);
                        bret = nState == 1 ? true : false;
                        break;
                    case CasseType.Casse_6:
                        _Card.ReadIO(Casse_4_IO_1, out nState);
                        nSumState += nState;
                        _Card.ReadIO(Casse_4_IO_2, out nState);
                        nSumState += nState;
                        bret = nSumState == 2 ? true : false;
                        break;
                    default:
                        _Card.ReadIO(Casse_4_IO_1, out nState);
                        nSumState += nState;
                        _Card.ReadIO(Casse_4_IO_2, out nState);
                        nSumState += nState;
                        bret = nSumState == 2 ? true : false;
                        break;
                }

            }
            catch (Exception ex)
            {
                return false;
            }
            return bret;
        }
        private bool GetCasste_5_IOState(int casseType)
        {
            if (_Card == null)
                return false;
            bool bret = false;
            try
            {
                int nSumState = 0;
                int nState = 0;
                switch ((CasseType)casseType)
                {
                    case CasseType.Casse_4:
                        _Card.ReadIO(Casse_5_IO_1, out nState);
                        bret = nState == 1 ? true : false;
                        break;
                    case CasseType.Casse_6:
                        _Card.ReadIO(Casse_5_IO_1, out nState);
                        nSumState += nState;
                        _Card.ReadIO(Casse_5_IO_2, out nState);
                        nSumState += nState;
                        bret = nSumState == 2 ? true : false;
                        break;
                    default:
                        _Card.ReadIO(Casse_5_IO_1, out nState);
                        nSumState += nState;
                        _Card.ReadIO(Casse_5_IO_2, out nState);
                        nSumState += nState;
                        bret = nSumState == 2 ? true : false;
                        break;
                }

            }
            catch (Exception ex)
            {
                return false;
            }
            return bret;
        }
        private bool GetCasste_6_IOState(int casseType)
        {
            if (_Card == null)
                return false;
            bool bret = false;
            try
            {
                int nSumState = 0;
                int nState = 0;
                switch ((CasseType)casseType)
                {
                    case CasseType.Casse_4:
                        _Card.ReadIO(Casse_6_IO_1, out nState);
                        bret = nState == 1 ? true : false;
                        break;
                    case CasseType.Casse_6:
                        _Card.ReadIO(Casse_6_IO_1, out nState);
                        nSumState += nState;
                        _Card.ReadIO(Casse_6_IO_2, out nState);
                        nSumState += nState;
                        bret = nSumState == 2 ? true : false;
                        break;
                    default:
                        _Card.ReadIO(Casse_6_IO_1, out nState);
                        nSumState += nState;
                        _Card.ReadIO(Casse_6_IO_2, out nState);
                        nSumState += nState;
                        bret = nSumState == 2 ? true : false;
                        break;
                }

            }
            catch (Exception ex)
            {
                return false;
            }
            return bret;
        }
        private bool GetCasste_7_IOState(int casseType)
        {
            if (_Card == null)
                return false;
            bool bret = false;
            try
            {
                int nSumState = 0;
                int nState = 0;
                switch ((CasseType)casseType)
                {
                    case CasseType.Casse_4:
                        _Card.ReadIO(Casse_7_IO_1, out nState);
                        bret = nState == 1 ? true : false;
                        break;
                    case CasseType.Casse_6:
                        _Card.ReadIO(Casse_7_IO_1, out nState);
                        nSumState += nState;
                        _Card.ReadIO(Casse_7_IO_2, out nState);
                        nSumState += nState;
                        bret = nSumState == 2 ? true : false;
                        break;
                    default:
                        _Card.ReadIO(Casse_7_IO_1, out nState);
                        nSumState += nState;
                        _Card.ReadIO(Casse_7_IO_2, out nState);
                        nSumState += nState;
                        bret = nSumState == 2 ? true : false;
                        break;
                }

            }
            catch (Exception ex)
            {
                return false;
            }
            return bret;
        }
        #endregion
    }
}
