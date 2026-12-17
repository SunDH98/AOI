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
using EquipSecsNet;

namespace MotionCard
{
    public enum SingleLight
    {
        GreenLight = 0,
        YellowLight = 1,
        RedLight = 2
    }

    public enum PlatType
    {
        圆孔载台,
        升降气缸载台,
    }
    public enum AxisImageDirection
    {
        同向 = 1,
        反向 = -1
    }
    public enum CasseType
    {
        Casse_4 = 4,
        Casse_6 = 6,
    }
    public enum IOStateType
    {
        一号料框,
        二号料框,
        三号料框,
        四号料框,
        五号料框,
        六号料框,
        七号料框,
        //前10默认为料框
    }
    public class IOState
    {
        public IOState(IOStateType iOState, List<int> io)
        {
            Type = iOState;
            IOs = io;
        }
        public IOStateType Type { get; set; }

        public List<int> IOs = new List<int>();
        public int IOstate { get; set; } = -1;
    }
    public enum CassetSensorType
    {
        光电,
        接触常闭,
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
        private double mScanMoveVel;
        private double mDegreeRate = 58.4;
        private int mCylinderIO, mCylinderOKIO;
        private int mCylinderMiddleIO, mCylinderMiddleOKIO;
        private int mCylinderOutsideIO, mCylinderOutsideOKIO;
        private double mPutGetPositionAxis0, mPutGetPositionAxis1, mPutGetPositionAxis3;
        private double mPutGetPositionAxis0MoveVel = 160, mPutGetPositionAxis1MoveVel = 160, mPutGetPositionAxis2MoveVel = 5, mPutGetPositionAxis3MoveVel = 3;

        #region 蜂鸣器工作流程
        [XmlIgnore]
        Task task_BeeWork;
        /// <summary>
        /// 蜂鸣器
        /// </summary>
        [XmlIgnore]
        CancellationTokenSource canceltokenSourceBee = new CancellationTokenSource();
        [XmlIgnore]
        bool BeeWorking = false;
        public void StartBeeWork()
        {
            try
            {
                if (BeeWorking)
                {
                    return;
                }
                BeeWorking = true;
                if (task_BeeWork != null)
                {
                    task_BeeWork.Dispose();
                }
                canceltokenSourceBee.Dispose();
                canceltokenSourceBee = new CancellationTokenSource();
                task_BeeWork = new Task(new Action(() => BeeWork(canceltokenSourceBee.Token)), canceltokenSourceBee.Token);
                task_BeeWork.Start();
            }
            catch (Exception)
            {

            }

        }
        public void EndBeeWork()
        {
            if (task_BeeWork != null && task_BeeWork.Status == TaskStatus.Running)
            {
                BeeWorking = false;
                int count = 0;
                if (canceltokenSourceBee != null)
                {
                    canceltokenSourceBee.Cancel();
                }
                do
                {
                    Thread.Sleep(300);
                    count++;
                } while (!task_BeeWork.IsCanceled && count < 5);
                task_BeeWork.Dispose();
            }
            if (_Card != null)
            {
                _Card.WriteIO(BuzzerIO, 0);
            }

        }
        public void BeeWork(CancellationToken ct)
        {
            while (true)
            {
                //task取消
                if (ct.IsCancellationRequested)
                {
                    return;
                }
                _Card.WriteIO(BuzzerIO, 1);
                Thread.Sleep(200);
                _Card.WriteIO(BuzzerIO, 0);
                Thread.Sleep(1000);
            }
        }
        #endregion



        public List<bool> GetIOState(List<int> ios)
        {

            List<bool> results = new List<bool>();
            if (_Card == null)
                return results;
            int state = -1;
            foreach (int item in ios)
            {
                _Card.ReadIO(item, out state);
                results.Add(state == 1 ? true : false);//测试使用
            }
            return results;
        }
        public bool SetIOState(int IO, bool state)
        {

            bool results = false;
            if (_Card == null)
                return results;
            if (state)
                _Card.WriteIO(IO, 1);
            else
                _Card.WriteIO(IO, 0);
            return results;
        }



        #region 属性参数
        private double mMoveXYDistance1 = 0.5, mMoveXYDistance2 = 2, mMoveXYDistance3 = 30, mMoveXYDistance4 = 500, mMoveXYDistance5 = 3000;
        private double mMoveZDistance1 = 3, mMoveZDistance2 = 10, mMoveZDistance3 = 100;
        private double mMoveQDistance1 = 10, mMoveQDistance2 = 100, mMoveQDistance3 = 1000;

        [CategoryAttribute("轴快捷响应"), DisplayName("快捷设置X_Y 1档移动距离")]
        public double MoveXYDis1
        {
            get { return mMoveXYDistance1; }
            set { mMoveXYDistance1 = value; }
        }

        [CategoryAttribute("轴快捷响应"), DisplayName("快捷设置X_Y 2档移动距离")]
        public double MoveXYDis2
        {
            get { return mMoveXYDistance2; }
            set { mMoveXYDistance2 = value; }
        }

        [CategoryAttribute("轴快捷响应"), DisplayName("快捷设置X_Y 3档移动距离")]
        public double MoveXYDis3
        {
            get { return mMoveXYDistance3; }
            set { mMoveXYDistance3 = value; }
        }

        [CategoryAttribute("轴快捷响应"), DisplayName("快捷设置X_Y 4档移动距离")]
        public double MoveXYDis4
        {
            get { return mMoveXYDistance4; }
            set { mMoveXYDistance4 = value; }
        }

        [CategoryAttribute("轴快捷响应"), DisplayName("快捷设置X_Y 5档移动距离")]
        public double MoveXYDis5
        {
            get { return mMoveXYDistance5; }
            set { mMoveXYDistance5 = value; }
        }

        [CategoryAttribute("轴快捷响应"), DisplayName("快捷设置Z 1档移动距离")]
        public double MoveZDis1
        {
            get { return mMoveZDistance1; }
            set { mMoveZDistance1 = value; }
        }
        [CategoryAttribute("轴快捷响应"), DisplayName("快捷设置Z 2档移动距离")]
        public double MoveZDis2
        {
            get { return mMoveZDistance2; }
            set { mMoveZDistance2 = value; }
        }
        [CategoryAttribute("轴快捷响应"), DisplayName("快捷设置Z 3档移动距离")]
        public double MoveZDis3
        {
            get { return mMoveZDistance3; }
            set { mMoveZDistance3 = value; }
        }



        [CategoryAttribute("轴快捷响应"), DisplayName("快捷设置Q 1档移动距离")]
        public double MoveQDis1
        {
            get { return mMoveQDistance1; }
            set { mMoveQDistance1 = value; }
        }
        [CategoryAttribute("轴快捷响应"), DisplayName("快捷设置Q 2档移动距离")]
        public double MoveQDis2
        {
            get { return mMoveQDistance2; }
            set { mMoveQDistance2 = value; }
        }
        [CategoryAttribute("轴快捷响应"), DisplayName("快捷设置Q 3档移动距离")]
        public double MoveQDis3
        {
            get { return mMoveQDistance3; }
            set { mMoveQDistance3 = value; }
        }




        [CategoryAttribute("1.上下料位置"), DisplayName("坐标:轴0")]
        public double PutGetPositionAxis0
        {
            get { return mPutGetPositionAxis0; }
            set { mPutGetPositionAxis0 = value; }
        }
        [CategoryAttribute("1.上下料位置"), DisplayName("坐标:轴1")]
        public double PutGetPositionAxis1
        {
            get { return mPutGetPositionAxis1; }
            set { mPutGetPositionAxis1 = value; }
        }
        [CategoryAttribute("1.上下料位置"), DisplayName("坐标:轴3")]
        public double PutGetPositionAxis3
        {
            get { return mPutGetPositionAxis3; }
            set { mPutGetPositionAxis3 = value; }
        }
        [CategoryAttribute("1.上下料位置"), DisplayName("速度:轴0")]
        public double PutGetPositionAxis0MoveVel
        {
            get { return mPutGetPositionAxis0MoveVel; }
            set { mPutGetPositionAxis0MoveVel = value; }
        }
        [CategoryAttribute("1.上下料位置"), DisplayName("速度:轴1")]
        public double PutGetPositionAxis1MoveVel
        {
            get { return mPutGetPositionAxis1MoveVel; }
            set { mPutGetPositionAxis1MoveVel = value; }
        }

        [CategoryAttribute("1.上下料位置"), DisplayName("速度:轴3")]
        public double PutGetPositionAxis3MoveVel
        {
            get { return mPutGetPositionAxis3MoveVel; }
            set { mPutGetPositionAxis3MoveVel = value; }
        }


        /// <summary>
        /// 产品的中心位置轴0坐标
        /// </summary>
        [CategoryAttribute("2.拍照中心位置"), DisplayName("行坐标")]
        public double CenterPointAixs0
        {
            get { return mStartPointAixs0; }
            set { mStartPointAixs0 = value; }
        }
        /// <summary>
        /// 产品的中心位置轴1坐标
        /// </summary>
        [CategoryAttribute("2.拍照中心位置"), DisplayName("列坐标")]
        public double CenterPointAixs1
        {
            get { return mStartPointAixs1; }
            set { mStartPointAixs1 = value; }
        }
        /// <summary>
        /// 产品的中心位置轴2坐标
        /// </summary>
        [CategoryAttribute("2.拍照中心位置"), DisplayName("坐标:2轴")]
        public double CenterPointAixs2
        {
            get { return mStartPointAixs2; }
            set { mStartPointAixs2 = value; }
        }
        [CategoryAttribute("2.拍照中心位置"), DisplayName("坐标:3轴")]
        public double CenterPointAixs3
        {
            get { return mStartPointAixs3; }
            set { mStartPointAixs3 = value; }
        }
        [CategoryAttribute("2.拍照中心位置"), DisplayName("速度:0轴")]
        public double CenterPointAixs0MoveVel
        {
            get { return m_StartPointAixs0MoveVel; }
            set { m_StartPointAixs0MoveVel = value; }
        }
        [CategoryAttribute("2.拍照中心位置"), DisplayName("速度:1轴")]
        public double CenterPointAixs1MoveVel
        {
            get { return m_StartPointAixs1MoveVel; }
            set { m_StartPointAixs1MoveVel = value; }
        }
        [CategoryAttribute("2.拍照中心位置"), DisplayName("速度:2轴")]
        public double CenterPointAixs2MoveVel
        {
            get { return m_StartPointAixs2MoveVel; }
            set { m_StartPointAixs2MoveVel = value; }
        }
        [CategoryAttribute("2.拍照中心位置"), DisplayName("速度:3轴")]
        public double CenterPointAixs3MoveVel
        {
            get { return m_StartPointAixs3MoveVel; }
            set { m_StartPointAixs3MoveVel = value; }
        }


        [CategoryAttribute("复检中心位置"), DisplayName("坐标:轴0")]
        public double MeasurePosAixs0 { get; set; }

        [CategoryAttribute("复检中心位置"), DisplayName("坐标:轴1")]
        public double MeasurePosAixs1 { get; set; }

        [CategoryAttribute("复检中心位置"), DisplayName("坐标:轴2")]
        public double MeasurePosAixs2 { get; set; }

        [CategoryAttribute("复检中心位置"), DisplayName("坐标:轴3")]
        public double MeasurePosAixs3 { get; set; }



        [CategoryAttribute("运动参数"), DisplayName("1.1:扫描速度")]
        public double ScanMoveVel
        {
            get { return mScanMoveVel; }
            set { mScanMoveVel = value; }
        }


        [CategoryAttribute("运动参数"), DisplayName("载台旋转角度比例")]
        public double DegreeRate
        {
            get { return mDegreeRate; }
            set { mDegreeRate = value; }
        }

        [CategoryAttribute("运动参数"), DisplayName("图像行移动轴")]
        public int ImageRowAxis { get; set; } = 1;
        [CategoryAttribute("运动参数"), DisplayName("图像列移动轴")]
        public int ImageColumnAxis { get; set; } = 0;
        [CategoryAttribute("运动参数"), DisplayName("图像高度轴")]
        public int ImageFocusAxis { get; set; } = 2;
        [CategoryAttribute("运动参数"), DisplayName("图像角度轴")]
        public int ImageRotateAxis { get; set; } = 3;

        [CategoryAttribute("运动参数"), DisplayName("行_图像与轴方向")]
        public AxisImageDirection RowAxisImageDirection { get; set; } = AxisImageDirection.同向;
        [CategoryAttribute("运动参数"), DisplayName("列_图像与轴方向")]
        public AxisImageDirection ColumnAxisImageDirection { get; set; } = AxisImageDirection.同向;


        private bool mScanRowFirst = false;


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

        [CategoryAttribute("扫描参数"), DisplayName("0轴到位拍照延时")]
        /// <summary>
        /// 运动到位后的延时，保证相机不抖动
        /// </summary>
        public int AxisMoveReachDelay { set; get; } = 10;

        [CategoryAttribute("扫描参数"), DisplayName("1轴到位拍照延时")]
        /// <summary>
        /// 运动到位后的延时，保证相机不抖动
        /// </summary>
        public int Axis1MoveReachDelay { set; get; } = 10;

        [CategoryAttribute("扫描参数"), DisplayName("最小到位拍照延时")]
        /// <summary>
        /// 运动到位后的延时，保证相机不抖动
        /// </summary>
        public int MoveReachDelayTimeMin { set; get; } = 10;
        [CategoryAttribute("扫描参数"), DisplayName("最大到位拍照延时")]
        /// <summary>
        /// 运动到位后的延时，保证相机不抖动
        /// </summary>
        public int MoveReachDelayTimeMax { set; get; } = 5000;

        [CategoryAttribute("扫描参数"), DisplayName("首次移动到位延时")]
        /// <summary>
        /// 运动到位后的延时，保证相机不抖动
        /// </summary>
        public int FirstAxisMoveDelay { set; get; } = 1000;




        #region 载台气缸类
        [CategoryAttribute("气缸参数"), DisplayName("载台类型")]
        public PlatType WaferPlatType { get; set; } = PlatType.圆孔载台;


        [CategoryAttribute("气缸参数-升降气缸载台"), DisplayName("1.下降气缸IO")]
        public int DescendingCylinderIO { get; set; } = 14;
        [CategoryAttribute("气缸参数-升降气缸载台"), DisplayName("1.上升气缸IO")]
        public int AscendingCylinderIO { get; set; } = 13;
        [CategoryAttribute("气缸参数-升降气缸载台"), DisplayName("2.内圈真空IO")]
        public int CylinderIOIn_1 { get; set; } = 11;
        [CategoryAttribute("气缸参数-升降气缸载台"), DisplayName("2.外圈真空IO")]
        public int CylinderIOOutside_1 { get; set; } = 10;
        [CategoryAttribute("气缸参数-升降气缸载台"), DisplayName("2.升降柱真空IO")]
        public int BollardIO_1 { get; set; } = 17;
        [CategoryAttribute("气缸参数-升降气缸载台"), DisplayName("3.判断IO_内圈真空")]
        public int Judge_CylinderIOIn_1 { get; set; } = 12;
        [CategoryAttribute("气缸参数-升降气缸载台"), DisplayName("3.判断IO_外圈真空")]
        public int Judge_CylinderIOOutside_1 { get; set; } = 12;
        [CategoryAttribute("气缸参数-升降气缸载台"), DisplayName("3.判断IO_升降柱")]
        public int Judge_BollardIO_1 { get; set; } = 12;
        [CategoryAttribute("气缸参数-升降气缸载台"), DisplayName("4.到位IO_下降气缸")]
        public int Judge_DescendingCylinder { get; set; } = 15;
        [CategoryAttribute("气缸参数-升降气缸载台"), DisplayName("4.到位IO_上升气缸")]
        public int Judge_AscendingCylinderIO { get; set; } = 16;




        [CategoryAttribute("气缸参数-圆孔载台"), DisplayName("1.吸料气缸IO-内圈")]
        public int CylinderIO
        {
            get { return mCylinderIO; }
            set { mCylinderIO = value; }
        }
        [CategoryAttribute("气缸参数-圆孔载台"), DisplayName("2.吸料气缸IO-中圈")]
        public int CylinderIOMiddle
        {
            get { return mCylinderMiddleIO; }
            set { mCylinderMiddleIO = value; }
        }
        [CategoryAttribute("气缸参数-圆孔载台"), DisplayName("3.吸料气缸IO-外圈")]
        public int CylinderIOOutSide
        {
            get { return mCylinderOutsideIO; }
            set { mCylinderOutsideIO = value; }
        }
        [CategoryAttribute("气缸参数-圆孔载台"), DisplayName("4.吸料完成IO-内圈")]
        public int CylinderOKIO
        {
            get { return mCylinderOKIO; }
            set { mCylinderOKIO = value; }
        }

        [CategoryAttribute("气缸参数-圆孔载台"), DisplayName("5.吸料完成IO-中圈")]
        public int CylinderOKIOMiddle
        {
            get { return mCylinderMiddleOKIO; }
            set { mCylinderMiddleOKIO = value; }
        }

        [CategoryAttribute("气缸参数-圆孔载台"), DisplayName("6.吸料完成IO-外圈")]
        public int CylinderOKIOOutside
        {
            get { return mCylinderOutsideOKIO; }
            set { mCylinderOutsideOKIO = value; }
        }


        /// <summary>
        /// 载台运作
        /// </summary>
        /// <param name="isOpen">是否打开</param>
        /// <param name="waitTime">等待时间,(0为不判断是否吸料,，且返回有无料为空)</param>
        /// <param name="waferSize"></param>
        /// <param name="mes"></param>
        /// <param name="haveWafer"></param>
        /// <returns></returns>
        public bool SetCylinder(bool isOpen, int waitTime, int waferSize, ref string mes, out bool haveWafer)
        {
            haveWafer = false;
            switch (WaferPlatType)
            {
                case PlatType.圆孔载台:
                    return SetCylinder_圆孔载台(isOpen, waitTime, waferSize, ref mes, out haveWafer);
                case PlatType.升降气缸载台:
                    return SetCylinder_升降气缸载台(isOpen, waitTime, waferSize, ref mes, out haveWafer);
                default:
                    return false;
            }
        }
        public bool JudgeCyliner(int waitTime, int waferSize, ref string mes, out bool haveWafer)
        {
            haveWafer = false;
            try
            {
                Stopwatch stopw = new Stopwatch();
                stopw.Restart();
                while (stopw.ElapsedMilliseconds < waitTime)
                {
                    int nRetSum = 0;
                    int status = 0;
                    _Card.ReadIO(CylinderOKIO, out status); //判断是不是吸合完成
                    nRetSum += status;
                    _Card.ReadIO(CylinderOKIOMiddle, out status);
                    nRetSum += status;
                    _Card.ReadIO(CylinderOKIOOutside, out status);
                    nRetSum += status;
                    if (nRetSum >= 1) //代表吸合成功
                    {
                        haveWafer = true;
                        break;
                    }
                    Thread.Sleep(100);
                }
                return true;
            }
            catch (Exception ex)
            {
                mes += "判断载台真空状态异常:" + ex.Message;
                return false;
            }


        }
        //增加单独控制气缸
        public bool SetCylinder(bool isOpen, int waitTime, int waferSize, ref string mes, out bool haveWafer, bool onlyUpAndDown, bool onlyVacuum)
        {
            haveWafer = false;
            switch (WaferPlatType)
            {
                case PlatType.圆孔载台:
                    return SetCylinder_圆孔载台(isOpen, waitTime, waferSize, ref mes, out haveWafer);
                case PlatType.升降气缸载台:
                    return SetCylinder_升降气缸载台(isOpen, waitTime, waferSize, ref mes, out haveWafer, onlyUpAndDown, onlyVacuum);
                default:
                    return false;
            }
        }



        bool SetCylinder_圆孔载台(bool isOpen, int WaitTime, int waferSize, ref string mes, out bool haveWafer)
        {
            haveWafer = false;
            if (_Card == null) return false;

            try
            {
                int status = 0;

                if (isOpen)
                {
                    bool bret_IO1 = false, bret_IO2 = false, bret_IO3 = false;
                    if (waferSize == 4)
                    {
                        bret_IO1 = _Card.WriteIO(CylinderIO, 1);
                        //bret_IO2 = _Card.WriteIO(CylinderIOMiddle, 1);
                    }
                    else if (waferSize == 6)
                    {
                        bret_IO1 = _Card.WriteIO(CylinderIO, 1);
                        //bret_IO2 = _Card.WriteIO(CylinderIOMiddle, 1);
                        bret_IO3 = _Card.WriteIO(CylinderIOOutSide, 1);
                    }
                    else
                    {
                        bret_IO1 = _Card.WriteIO(CylinderIO, 1);
                        //bret_IO2 = _Card.WriteIO(CylinderIOMiddle, 1);
                        bret_IO3 = _Card.WriteIO(CylinderIOOutSide, 1);
                    }

                    if (WaitTime != 0)
                    {
                        //打开真空
                        if (bret_IO1 || /*bret_IO2 ||*/ bret_IO3)
                        {
                            Stopwatch stopw = new Stopwatch();
                            stopw.Restart();
                            while (stopw.ElapsedMilliseconds < WaitTime)
                            {
                                int nRetSum = 0;
                                _Card.ReadIO(CylinderOKIO, out status); //判断是不是吸合完成
                                nRetSum += status;
                                //_Card.ReadIO(CylinderOKIOMiddle, out status);
                                //nRetSum += status;
                                _Card.ReadIO(CylinderOKIOOutside, out status);
                                nRetSum += status;
                                if (nRetSum >= 1) //代表吸合成功
                                {
                                    haveWafer = true;
                                    return true;
                                    //break;
                                }

                            }
                            return true;
                        }
                        else
                        {
                            mes += "写入IO口信息出现异常";
                            return false;
                        }
                    }
                }
                else
                {
                    bool bret_IO1 = _Card.WriteIO(CylinderIO, 0);
                    //bool bret_IO2 = _Card.WriteIO(CylinderIOMiddle, 0);
                    bool bret_IO3 = _Card.WriteIO(CylinderIOOutSide, 0);
                    if (bret_IO1 || /*bret_IO2 ||*/ bret_IO3)
                    {
                        haveWafer = true;
                        return haveWafer;
                    }
                    else
                    {
                        mes += "写入IO口信息出现异常";
                        return false;
                    }
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }

        }

        bool SetCylinder_升降气缸载台(bool isOpen, int WaitTime, int waferSize, ref string mes, out bool haveWafer, bool onlyUpAndDown = true, bool onlyVacuum = true)
        {
            haveWafer = false;

            if (_Card == null) return false;

            int status = 0;
            bool b_rst;
            bool descenIO = false, ascenIO = false;

            if (isOpen)
            {
                Stopwatch stopw = new Stopwatch();

                if (onlyUpAndDown)
                {
                    if (onlyVacuum)
                    {
                        b_rst = _Card.WriteIO(BollardIO_1, 1);
                        if (!b_rst)
                        {
                            mes += "升降柱气缸打开失败";
                            b_rst = _Card.WriteIO(BollardIO_1, 0);
                            return false;
                        }
                    }



                    descenIO = _Card.WriteIO(DescendingCylinderIO, 1);
                    ascenIO = _Card.WriteIO(AscendingCylinderIO, 0);
                    if (descenIO && ascenIO)
                    {
                        int statusAscend = 0;
                        int statusDescend = 0;
                        stopw.Restart();
                        b_rst = false;
                        while (stopw.ElapsedMilliseconds < WaitTime)
                        {
                            _Card.ReadIO(Judge_AscendingCylinderIO, out statusAscend);
                            _Card.ReadIO(Judge_DescendingCylinder, out statusDescend);
                            if (statusAscend == 0 && statusDescend == 1) //代表吸合成功
                            {
                                b_rst = true;
                                break;
                            }
                        }
                        if (!b_rst)
                        {
                            mes += "升降气缸未到位,IO判断异常";
                            return false;
                        }
                    }

                }
                if (onlyVacuum)
                {
                    b_rst = _Card.WriteIO(BollardIO_1, 0);
                    bool bret_IO1 = false, bret_IO2 = false;
                    if (waferSize == 4)
                    {
                        bret_IO1 = _Card.WriteIO(CylinderIOIn_1, 1);
                    }
                    else if (waferSize == 6)
                    {
                        bret_IO2 = _Card.WriteIO(CylinderIOOutside_1, 1);
                    }
                    else
                    {
                        bret_IO1 = _Card.WriteIO(CylinderIOIn_1, 1);
                        bret_IO2 = _Card.WriteIO(CylinderIOOutside_1, 1);
                    }

                    //打开真空
                    if (bret_IO1 || bret_IO2)
                    {
                        stopw.Restart();
                        while (stopw.ElapsedMilliseconds < WaitTime)
                        {
                            int nRetSum = 0;
                            _Card.ReadIO(Judge_CylinderIOIn_1, out status); //判断是不是吸合完成
                            nRetSum += status;
                            _Card.ReadIO(Judge_CylinderIOOutside_1, out status);
                            nRetSum += status;
                            if (nRetSum >= 1) //代表吸合成功
                            {
                                haveWafer = true;
                                return true;
                            }
                        }
                        haveWafer = false;
                        return true;
                    }
                    else
                    {
                        haveWafer = false;
                        mes += "气缸打开失败";
                        return false;
                    }




                }
                return true;
            }
            else
            {
                Stopwatch stopw = new Stopwatch();

                if (onlyVacuum)
                {

                    bool bret_IO1 = _Card.WriteIO(CylinderIOIn_1, 0);
                    bool bret_IO2 = _Card.WriteIO(CylinderIOOutside_1, 0);
                    Thread.Sleep(150);
                    if (bret_IO1 || bret_IO2)
                    {
                        b_rst = false;
                        stopw.Restart();
                        while (stopw.ElapsedMilliseconds < WaitTime)
                        {
                            int nRetSum = 0;
                            _Card.ReadIO(Judge_CylinderIOIn_1, out status); //判断是不是吸合完成
                            nRetSum += status;
                            _Card.ReadIO(Judge_CylinderIOOutside_1, out status);
                            nRetSum += status;
                            if (nRetSum == 0)
                            {
                                b_rst = true;
                                break;
                            }

                        }
                        if (!b_rst)
                        {
                            haveWafer = false;
                            mes += "气缸f关闭失败";
                            return false;
                        }
                    }
                    else
                    {
                        haveWafer = false;
                        mes += "气缸f关闭失败";
                        return false;
                    }
                }

                if (onlyUpAndDown)
                {
                    b_rst = _Card.WriteIO(BollardIO_1, 1);
                    if (b_rst)
                    {
                        descenIO = _Card.WriteIO(DescendingCylinderIO, 0);
                        ascenIO = _Card.WriteIO(AscendingCylinderIO, 1);
                        if (descenIO && ascenIO)
                        {
                            int statusAscend = 0;
                            int statusDescend = 0;
                            stopw.Restart();
                            b_rst = false;
                            while (stopw.ElapsedMilliseconds < WaitTime)
                            {
                                _Card.ReadIO(Judge_AscendingCylinderIO, out statusAscend);
                                _Card.ReadIO(Judge_DescendingCylinder, out statusDescend);
                                if (statusAscend == 1 && statusDescend == 0) //代表吸合成功
                                {
                                    b_rst = true;
                                    break;
                                }
                            }
                            Thread.Sleep(500);
                            if (!b_rst)
                            {
                                b_rst = _Card.WriteIO(BollardIO_1, 0);
                                mes += "升降气缸未到位,IO判断异常";
                                return false;
                            }
                            else
                            {
                                b_rst = _Card.WriteIO(BollardIO_1, 0);
                                return true;
                            }
                        }
                        else
                        {
                            haveWafer = false;
                            mes += "升降气缸开启失败";
                            b_rst = _Card.WriteIO(BollardIO_1, 0);
                            return false;
                        }
                    }
                    else
                    {
                        mes += "升降柱气缸开启失败";
                        b_rst = _Card.WriteIO(BollardIO_1, 0);
                        return false;
                    }
                }

                return true;
            }
        }

        public bool SetCylinder(bool isOpen, int WaitTime)
        {
            if (_Card == null) return false;

            //WaitTime = 10000;
            bool re = false;
            int status = 0;

            if (isOpen)
            {
                //打开真空
                bool bret_IO1 = _Card.WriteIO(CylinderIO, 1);
                bool bret_IO2 = _Card.WriteIO(CylinderIOMiddle, 1);
                bool bret_IO3 = _Card.WriteIO(CylinderIOOutSide, 1);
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
                }
                else
                {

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
                        if (nRetSum == 0) //代表吸合成功
                        {
                            return true;
                        }

                    }
                }
                else
                {

                }
            }

            #region

            return false;
            #endregion
        }

        #region 预扫台相关
        public bool WaferPlatState(out bool have)
        {
            try
            {
                int status = 0;
                _Card.ReadIO(WaferPlatFormIO, out status); //
                if (status >= 1)
                {
                    have = true;
                }
                else
                {
                    have = false;
                }
                string mes = "";
                SetWaferPlatCylinderWork(false, 1000, ref mes);
                return true;
            }
            catch (Exception ex)
            {
                have = false;
                return false;
            }

        }


        public bool SetWaferPlatCylinderWork(bool isOpen, int WaitTime, ref string mes)
        {
            if (isOpen)
            {
                if (SetWaferPlatGripperCylinder(true, WaitTime, ref mes))
                {
                    if (SetWaferPlatGripperCylinder(false, WaitTime, ref mes))
                    {
                        if (SetWaferPlatCylinder(true, WaitTime, ref mes))
                        {
                            return true;
                        }
                    }

                }

            }
            else
            {
                if (SetWaferPlatGripperCylinder(false, WaitTime, ref mes))
                {
                    if (SetWaferPlatCylinder(false, WaitTime, ref mes))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public bool SetWaferPlatGripperCylinder(bool isOpen, int WaitTime, ref string mes)
        {
            try
            {
                if (_Card == null)
                {
                    mes += "采集卡对象为空!!";
                    return false;
                }
                //WaitTime = 10000;
                bool re = false;
                int status1 = 0;
                int status2 = 0;
                if (isOpen)
                {
                    _Card.WriteIO(WaferPlatGripperCylinderIO, 1);
                    _Card.WriteIO(WaferPlatOpeningCylinderIO, 0);
                    Stopwatch stopw = new Stopwatch();
                    stopw.Restart();
                    do
                    {
                        Thread.Sleep(100);

                        _Card.ReadIO(WaferPlatGripperStateIO, out status1);
                        _Card.ReadIO(WaferPlatOpenStateIO, out status2);
                        if (status1 == 1 && status2 == 0)
                        {
                            return true;
                        }
                    } while (stopw.ElapsedMilliseconds < WaitTime);
                }
                else
                {
                    _Card.WriteIO(WaferPlatGripperCylinderIO, 0);
                    _Card.WriteIO(WaferPlatOpeningCylinderIO, 1);
                    Stopwatch stopw = new Stopwatch();
                    stopw.Restart();
                    do
                    {
                        Thread.Sleep(100);

                        _Card.ReadIO(WaferPlatGripperStateIO, out status1);
                        _Card.ReadIO(WaferPlatOpenStateIO, out status2);
                        if (status1 == 0 && status2 == 1)
                        {
                            return true;
                        }
                    } while (stopw.ElapsedMilliseconds < WaitTime);
                }
                mes += "夹持与松开感应结果不正确,请查看感应器结果";
                return false;
            }
            catch (Exception ex)
            {
                mes += "预准台夹持气缸操作异常," + ex.Message;
                return false;
            }

        }
        public bool SetWaferPlatCylinder(bool isOpen, int WaitTime, ref string mes)
        {
            try
            {
                if (_Card == null)
                {
                    mes += "采集卡对象为空!!";
                    return false;
                }

                //WaitTime = 10000;
                bool re = false;
                int status1 = 0;
                int status2 = 0;
                if (isOpen)
                {
                    _Card.WriteIO(WaferPlatCylinderIO, 1);

                    Stopwatch stopw = new Stopwatch();
                    stopw.Restart();
                    do
                    {
                        Thread.Sleep(100);

                        _Card.ReadIO(WaferPlatCylinderStateIO, out status1);
                        if (status1 == 1)
                        {
                            return true;
                        }
                    } while (stopw.ElapsedMilliseconds < WaitTime);
                }
                else
                {
                    _Card.WriteIO(WaferPlatCylinderIO, 0);

                    Stopwatch stopw = new Stopwatch();
                    stopw.Restart();
                    do
                    {
                        Thread.Sleep(100);

                        _Card.ReadIO(WaferPlatCylinderStateIO, out status1);

                        if (status1 == 0)
                        {
                            return true;
                        }
                    } while (stopw.ElapsedMilliseconds < WaitTime);
                }
                mes += "预准台真空感应结果不正确,请查看感应器结果";
                return false;
            }
            catch (Exception ex)
            {
                mes += "预准台真空操作异常," + ex.Message;
                return false;
            }

        }
        #endregion
        #endregion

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





        #region 

        [CategoryAttribute("料盒判断配置"), DisplayName("感应器类型")]
        public CassetSensorType CasseSensorType { set; get; } = CassetSensorType.光电;
        [CategoryAttribute("料盒判断配置"), DisplayName("料盒感应启用")]
        public bool EnableCassetSensor { get; set; } = true;
        [CategoryAttribute("料盒判断配置"), DisplayName("料盒尺寸区分")]
        public bool EnableJudgeCassetSize { get; set; } = true;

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







        [CategoryAttribute("料盒IO"), DisplayName("料盒1_IO_Out_1")]
        public int Casse_1_IO_Out_1 { set; get; }

        [CategoryAttribute("料盒IO"), DisplayName("料盒2_IO_Out_1")]
        public int Casse_2_IO_Out_1 { set; get; }

        [CategoryAttribute("料盒IO"), DisplayName("料盒3_IO_Out_1")]
        public int Casse_3_IO_Out_1 { set; get; }

        [CategoryAttribute("料盒IO"), DisplayName("料盒4_IO_Out_1")]
        public int Casse_4_IO_Out_1 { set; get; }

        [CategoryAttribute("料盒IO"), DisplayName("料盒5_IO_Out_1")]
        public int Casse_5_IO_Out_1 { set; get; }

        [CategoryAttribute("料盒IO"), DisplayName("料盒6_IO_Out_1")]
        public int Casse_6_IO_Out_1 { set; get; }

        [CategoryAttribute("料盒IO"), DisplayName("料盒7_IO_Out_1")]
        public int Casse_7_IO_Out_1 { set; get; }
        [CategoryAttribute("料盒IO"), DisplayName("凸片感应使能")]
        public bool CasseBulge_OutEnable { set; get; } = false;

        /// <summary>
        /// 获取料盒当前的IO状态
        /// casseNo::料盒号1-7
        /// casseType::料片类型4-IO1/6-IO0&&1
        /// </summary>
        /// <param name="casseNo"></param>
        /// <param name="casseType"></param>
        /// <returns></returns>
        public bool GetCassteIOState(int casseNo, int casseType)
        {
            if (_Card == null)
                return false;
            bool bret = false;
            try
            {

                switch (casseNo)
                {
                    case 1:
                        bret = GetCassteIOState(Casse_1_IO_1, Casse_1_IO_2, casseType, Casse_1_IO_Out_1);
                        break;
                    case 2:
                        bret = GetCassteIOState(Casse_2_IO_1, Casse_2_IO_2, casseType, Casse_2_IO_Out_1);
                        break;
                    case 3:
                        bret = GetCassteIOState(Casse_3_IO_1, Casse_3_IO_2, casseType, Casse_3_IO_Out_1);
                        break;
                    case 4:
                        bret = GetCassteIOState(Casse_4_IO_1, Casse_4_IO_2, casseType, Casse_4_IO_Out_1);
                        break;
                    case 5:
                        bret = GetCassteIOState(Casse_5_IO_1, Casse_5_IO_2, casseType, Casse_5_IO_Out_1);
                        break;
                    case 6:
                        bret = GetCassteIOState(Casse_6_IO_1, Casse_6_IO_2, casseType, Casse_6_IO_Out_1);
                        break;
                    case 7:
                        bret = GetCassteIOState(Casse_7_IO_1, Casse_7_IO_2, casseType, Casse_7_IO_Out_1);
                        break;
                    default:
                        bret = false;
                        break;
                }


            }
            catch (Exception ex)
            {
                return false;
            }
            return bret;
        }
        private bool GetCassteIOState(int wafer_4IO, int wafer_6IO, int casseType, int bulgeIO)
        {
            if (_Card == null)
                return false;
            bool bret = false;
            try
            {
                if (EnableCassetSensor)
                {
                    int nSumState = 0;
                    int nState_4 = 0;
                    int nState_6 = 0;
                    switch ((CasseType)casseType)
                    {
                        case CasseType.Casse_4:
                            if (wafer_4IO != -1)
                            {
                                _Card.ReadIO(wafer_4IO, out nState_4);
                            }
                            if (wafer_6IO != -1)
                            {
                                _Card.ReadIO(wafer_6IO, out nState_6);
                            }

                            switch (CasseSensorType)
                            {
                                case CassetSensorType.光电:
                                    {
                                        if (EnableJudgeCassetSize)
                                        {
                                            if (nState_4 == 1 && nState_6 == 0)
                                            {
                                                bret = true;
                                            }
                                            else
                                            {
                                                bret = false;
                                            }
                                        }
                                        else
                                        {
                                            if (nState_4 == 1 || nState_6 == 1)
                                            {
                                                bret = true;
                                            }
                                            else
                                            {
                                                bret = false;
                                            }
                                        }
                                    }
                                    break;
                                case CassetSensorType.接触常闭:
                                    {
                                        if (EnableJudgeCassetSize)
                                        {
                                            if (nState_4 == 0 && nState_6 == 1)
                                            {
                                                bret = true;
                                            }
                                            else
                                            {
                                                bret = false;
                                            }
                                        }
                                        else
                                        {
                                            if (nState_4 == 0 || nState_6 == 0)
                                            {
                                                bret = true;
                                            }
                                            else
                                            {
                                                bret = false;
                                            }
                                        }

                                    }
                                    break;
                                default:
                                    break;
                            }


                            break;
                        case CasseType.Casse_6:
                            if (wafer_6IO != -1)
                            {
                                _Card.ReadIO(wafer_6IO, out nState_6);
                            }

                            switch (CasseSensorType)
                            {
                                case CassetSensorType.光电:
                                    {

                                        if (nState_6 == 1)
                                        {
                                            bret = true;
                                        }
                                        else
                                        {
                                            bret = false;
                                        }


                                    }
                                    break;
                                case CassetSensorType.接触常闭:
                                    {

                                        if (nState_6 == 0)
                                        {
                                            bret = true;
                                        }
                                        else
                                        {
                                            bret = false;
                                        }


                                    }
                                    break;
                                default:
                                    break;
                            }

                            break;
                        default:
                            if (wafer_4IO != -1)
                            {
                                _Card.ReadIO(wafer_4IO, out nState_4);
                            }

                            nSumState += nState_4;
                            if (wafer_6IO != -1)
                            {
                                _Card.ReadIO(wafer_6IO, out nState_6);
                            }

                            nSumState += nState_6;
                            switch (CasseSensorType)
                            {
                                case CassetSensorType.光电:
                                    {

                                        if (nSumState == 2)
                                        {
                                            bret = true;
                                        }
                                        else
                                        {
                                            bret = false;
                                        }


                                    }
                                    break;
                                case CassetSensorType.接触常闭:
                                    {
                                        if (nSumState == 0)
                                        {
                                            bret = true;
                                        }
                                        else
                                        {
                                            bret = false;
                                        }
                                    }
                                    break;
                                default:
                                    break;
                            }

                            break;

                    }
                }
                else
                {
                    bret = true;
                }

                if (CasseBulge_OutEnable && bret)
                {
                    int nSumState = 0;
                    _Card.ReadIO(bulgeIO, out nSumState);
                    bret = nSumState == 1 ? false : true;
                }

            }
            catch (Exception ex)
            {
                return false;
            }
            return bret;
        }

        #endregion




        [CategoryAttribute("系统参数"), DisplayName("位置移动误差范围")]
        public double MoveDiffArea { set; get; } = 0.5;

        [CategoryAttribute("料片平台IO"), DisplayName("有无IO")]
        public int WaferPlatFormIO { set; get; }
        [CategoryAttribute("料片平台IO"), DisplayName("气缸夹持IO")]
        public int WaferPlatGripperCylinderIO { set; get; }
        [CategoryAttribute("料片平台IO"), DisplayName("气缸松开IO")]
        public int WaferPlatOpeningCylinderIO { set; get; }
        [CategoryAttribute("料片平台IO"), DisplayName("夹持状态IO")]
        public int WaferPlatGripperStateIO { set; get; }
        [CategoryAttribute("料片平台IO"), DisplayName("松开状态IO")]
        public int WaferPlatOpenStateIO { set; get; }
        [CategoryAttribute("料片平台IO"), DisplayName("气缸真空IO")]
        public int WaferPlatCylinderIO { set; get; }
        [CategoryAttribute("料片平台IO"), DisplayName("气缸真空状态IO")]
        public int WaferPlatCylinderStateIO { set; get; }
        #endregion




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
        /// 更新信号灯状态 0:绿灯，1:黄灯 2:红灯
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void NoticeSingleLight(int mSingleLight, bool isBuzzer)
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
                        //JngSecs.m_pSecs.VariableSet(13005, "1");
                        break;
                    case (int)SingleLight.RedLight:
                        _Card.WriteIO(GreenLightIO, 0);
                        _Card.WriteIO(RedLightIO, 1);
                        _Card.WriteIO(YellowLightIO, 0);
                        SetBuzzer(isBuzzer);
                        //JngSecs.m_pSecs.VariableSet(13005, "2");
                        break;
                    case (int)SingleLight.YellowLight:
                        _Card.WriteIO(GreenLightIO, 0);
                        _Card.WriteIO(RedLightIO, 0);
                        _Card.WriteIO(YellowLightIO, 1);
                        SetBuzzer(isBuzzer);
                        //JngSecs.m_pSecs.VariableSet(13005, "0");
                        break;
                    default:
                        break;
                }
                //JngSecs.m_pSecs.EventPos(13005);//发送机台状态
            }

        }

        /// <summary>
        /// 更新信号灯状态 0:绿灯，1:黄灯 2:红灯
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void NoticeLightBeeWork(int redWork, int greenWork, int yellowWork, bool beeWork)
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
            if (OnOff)
            {
                StartBeeWork();
            }
            else
            {
                EndBeeWork();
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



        public void UpdatePos()
        {
            List<string> posList = new List<string>();

            if (UpdatePosAction != null)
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
            List<string> list_CurPos = new List<string>();
            for (int i = 0; i < config.AxisCount; i++)
            {
                double pos = 0;
                _Card.GetAxisPosition(i, ref pos);
                list_CurPos.Add(pos.ToString("#0.00"));
            }
            listPos = list_CurPos;
            return true;
        }
        //获取轴当前坐标位
        public bool GetLocaltionPos(out double rowAxis, out double colAxis, out double focusAxis, out double roataAxis)
        {
            rowAxis = 0;
            colAxis = 0;
            focusAxis = 0;
            roataAxis = 0;
            _Card.GetAxisPosition(ImageRowAxis, ref rowAxis);
            _Card.GetAxisPosition(ImageColumnAxis, ref rowAxis);
            _Card.GetAxisPosition(ImageRotateAxis, ref roataAxis);
            _Card.GetAxisPosition(ImageFocusAxis, ref focusAxis);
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
        public void TriggerCamera(int lightTimes, List<int> lightType)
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

        public bool GoHomeAxit(int axisIndex, double HomeShitValue, out string mes)
        {
            mes = "";
            if (config.AxisCount > axisIndex)
            {
                if (_Card is IHomeOperator)
                {
                    ((IHomeOperator)_Card).GoHomeAxisWithOutAsync(axisIndex, HomeShitValue);
                }
                else
                {
                    mes += "当前控制卡不支持直接单点回原！！";
                    return false;
                }
            }
            else
            {
                mes += "轴数量不对等:" + config.AxisCount + "||" + axisIndex;
                return false;
            }
            return true;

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
        public bool MoveToTakePutPosition(double fVel0, double fVel1, double fVel3, out string mes)
        {
            bool re = true;
            mes = "";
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

                Thread.Sleep(100);
                if (!CheckPosition(new int[] { 0, 1, 3 }, new double[] { positionx, positiony, positionr }, ref mes))
                {
                    mes += "未到达上料位置，请检查驱动器是否报警";
                    re = false;
                }

            }
            catch (Exception ex)
            {
                mes += "移动载台时异常" + ex.Message;
            }
            return re;

        }




        /// <summary>
        /// 判断料片是否在取料位,气缸是否关闭
        /// </summary>
        /// <returns></returns>
        public bool CheckTakePutPos(out string mes)
        {
            bool re = true;
            mes = "";
            try
            {
                //SetMoveRate(config.MoveRate * 0.5);//设置走流程时的速度
                double positionx = PutGetPositionAxis0;
                double positiony = PutGetPositionAxis1;
                double positionr = PutGetPositionAxis3;


                if (!CheckPosition(new int[] { 0, 1, 3 }, new double[] { positionx, positiony, positionr }, ref mes))
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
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
            string mes = "";
            try
            {
                //SetMoveRate(config.MoveRate * 0.5);//设置走流程时的速度
                double positionx = CenterPointAixs0;
                double positiony = CenterPointAixs1;
                double positionr = CenterPointAixs3;


                if (!CheckPosition(new int[] { 0, 1, 3 }, new double[] { positionx, positiony, positionr }, ref mes))
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                re = false;
            }
            return re;
        }
        /// <summary>
        /// 移动到拍照位置，然后关闭气缸
        /// </summary>
        public bool MoveToCentrePosition(double fVel0, double fVel1, double fVel3, double positionr)
        {
            bool re = true;
            string mes = "";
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

                if (!CheckPosition(new int[] { 0, 1, 3 }, new double[] { positionx, positiony, positionr }, ref mes))
                {
                    mes += "未到达拍照位置，请检查驱动器是否报警";
                    MessageBox.Show(mes);
                    re = false;
                }

            }
            catch (Exception ex)
            {

            }
            return re;

        }
        /// <summary>
        /// 移动到拍照位置，然后关闭气缸
        /// </summary>
        public bool MoveToCentrePosition(double fVel0, double fVel1, double fVel3)
        {
            bool re = true;
            string mes = "";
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

                if (!CheckPosition(new int[] { 0, 1, 3 }, new double[] { positionx, positiony, positionr }, ref mes))
                {
                    mes += "未到达拍照位置，请检查驱动器是否报警";
                    MessageBox.Show(mes);
                    re = false;
                }

            }
            catch (Exception ex)
            {
                //HW.Log.Exception(ex);
            }
            return re;

        }


        /// <summary>
        /// 移动到拍照位置，然后关闭气缸
        /// </summary>
        public bool MoveToBaseOnCenterPosition(double position0, double position1, double position3, double fVel0 = 100, double fVel1 = 100, double fVel3 = 100)
        {
            bool re = true;
            string mes = "";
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

                if (!CheckPosition(new int[] { 0, 1, 3 }, new double[] { positionx, positiony, position3 }, ref mes))
                {
                    mes += "未到达衬底边缘位置，请检查驱动器是否报警";
                    MessageBox.Show(mes);
                    re = false;
                }

            }
            catch (Exception ex)
            {
                //HW.Log.Exception(ex);
            }
            return re;

        }

        public bool CheckPosition(int[] axis_id, double[] end_pos, ref string mes)
        {
            double cur_pos = 0;
            bool ret = true;
            if (axis_id.Length != end_pos.Length || axis_id.Length == 0)
            {
                mes += "位置比较输入数量不对";
                return false;
            }
            double diff = 0;
            for (int i = 0; i < axis_id.Length; i++)
            {
                _Card.GetAxisPosition(axis_id[i], ref cur_pos);
                diff = Math.Abs(cur_pos - end_pos[i]);
                if (diff > MoveDiffArea)
                {

                    mes += "轴" + i + "位置差距过大:" + diff + "_实际位置:" + cur_pos + "_理论位置:" + end_pos[i] + "\r\n";
                    //Log.Error(mes);
                    Console.WriteLine(mes);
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
            catch (Exception ex)
            {
                return false;
            }
            return bret;
        }

    }
}
