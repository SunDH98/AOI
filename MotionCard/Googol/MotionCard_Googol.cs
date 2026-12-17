/****************************************************************************/
/*  Department  :   AOI HansLaser                                           */
/*  File Name   :   MotionCard_Googol.cs                                    */
/*  Purpose     :   Motion card Module                                      */
/*  Date        :   2018/7/19                                               */
/*  Programmer  :   ZhouF	                                                */
/****************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace MotionCard
{
    public class MotionCard_Googol //: IMotionCard
    {
        public MotionCard_Googol(MotionCardConfig config)
        {
            _config = config;
        }
        bool _isOpen = false;
        int _status;
        public int Status { get { return _status; } }
        public bool IsOpen { get { return _isOpen; } }
        bool _isInitialed = false;
        public bool Initialized { get { return _isInitialed; } }
        //int _id;
        //int _totalAxisNum = 4;
        int _channels = 2;
        public int Channels { get { return _channels; } }
        //bool _configed = false;

        MotionCardConfig _config;
      
        
        public bool Open()
        {
            try
            {
                int ret = gts.mc.GT_Open(0, 1);
                _isOpen = ret == 0 ;
                System.Diagnostics.Debug.WriteLine("Open  card"); 

                return _isOpen;
            }
            catch (Exception)
            {
                return false ;
            }
        }

        public bool Close()
        {
            for (int i = 0; i < _config.AxisCount; i++)
            {
                AxisPower(_config.AxisParams[i].AxisID, false);
            }
            int ret = gts.mc.GT_Close();
            return ret == 0 ? true : false;    
        }

        public bool Initialize()
        {
            if (_isInitialed) 
                return true;

            if (!_isOpen)
            {
                if (!Open()) return false;
            }
            if (!LoadSystemFile(_config.CardProfilePath)) return false;
            int ret = gts.mc.GT_Reset();
            if (ret != 0) return false;
            bool suc = true;
            for (int i = 0; i < _config.AxisCount; i++)
            {
                gts.mc.GT_SetAxisBand((short)_config.AxisParams[i].AxisID, 1, 5);
                if (!AxisPower(_config.AxisParams[i].AxisID, true) || 
                    !SetAxisParameters(i, _config.AxisParams[i])) suc = false;
            }
            uint c; double val;
            ret = gts.mc.GT_GetAxisPrfVel(2, out val, 1, out c);

            _isInitialed = true; ;
            return _isInitialed;            
        }
      
        /// <param name="axis"></param> start from 1.
        /// <returns></returns>
        public bool AxisPower(int axis, bool onOrOff)
        {
            int ret = 0;
            if (onOrOff)
                ret = gts.mc.GT_AxisOn(Convert.ToInt16(axis));
            else
                ret = gts.mc.GT_AxisOff(Convert.ToInt16(axis));
            return ret == 0 ? true : false;
        }

        public bool LoadSystemFile(string path)
        {
            int ret = gts.mc.GT_LoadConfig(path);
            return ret == 0 ? true : false;    
        }

        public bool SetAxisParameters(int axis, AxisConfig cardparameter)
        {
            int ret = 0; 
            //Int16 axis = Convert.ToInt16(cardparameter.AxisID);
            gts.mc.TTrapPrm trap = new gts.mc.TTrapPrm();
            trap.acc = cardparameter.Acceleration /1000;        
            trap.dec = cardparameter.StopDeceleration / 1000;   
            trap.velStart = cardparameter.StartVelocity / 1000;

            ret = gts.mc.GT_SetTrapPrm(Convert.ToInt16(axis), ref trap);
            if (ret != 0)
                return false;
            
            ret = gts.mc.GT_SetVel(Convert.ToInt16(axis), cardparameter.MaxManualVelocity / 1000);
            if (ret != 0)
                return false;

            double spd;
            ret = gts.mc.GT_GetVel(Convert.ToInt16(axis),out spd);
            if (ret != 0)
                return false;

            /*
            if (ret == 0 && axis==2) { System.Windows.Forms.MessageBox.Show((cardparameter.MaxVelocity / 1000).ToString()
                + "-"+spd.ToString()); }
            */
            
            ret = gts.mc.GT_Update(1 << (axis - 1));
            if (ret != 0)
                return false;

            System.Diagnostics.Debug.WriteLine(cardparameter.ToString()); 

            return ret == 0 ;    
        }

        public bool GetAxisParameter(int Axis_ID, MotorParmeter cardparameter, ref double ParameterValue)
        {
            return true;
        }

        public bool GetAxisStatus(int Axis_ID, ref int status)
        {
            if (!_isInitialed) return false;
            int ret = 0, pStatus=0,pVal;
            uint val ;
            Int16 cnt = 1;
            ret = gts.mc.GT_GetSts(Convert.ToInt16(Axis_ID), out pStatus, cnt, out val);
            //int pVal;
            //ret = gts.mc.GT_GetDi(1, out pVal);
            if (ret != 0) return false;
            bool[] bools;

            //ParseStatusBits((int)pStatus, ref status);
            //ret = gts.mc.GT_GetDi(0, out pVal);
            //ParseBits(pVal, out bools);
            //status.PEL = bools[Axis_ID-1];
            //ret = gts.mc.GT_GetDi(1, out pVal);
            //ParseBits(pVal, out bools);
            //status.MEL = bools[Axis_ID - 1];
            //ret = gts.mc.GT_GetDi(2, out pVal);
            //ParseBits(pVal, out bools);
            //status.ALM = bools[Axis_ID - 1];
            //ret = gts.mc.GT_GetDi(3, out pVal);
            //ParseBits(pVal, out bools);
            //status.ORG = bools[Axis_ID-1];
            //ret = gts.mc.GT_GetDi(5, out pVal);
            //ParseBits(pVal, out bools);
            //status.INP = bools[Axis_ID - 1];



            return  true ;

        }

        private void ParseBits(int val, out bool[] sts)
        {
            int ret;
            sts = new bool[8];
            
            for (int i = 0; i < sts.Length; i++)
            {
                ret = val & (1<<i);
                sts[i] = ret != 0;
            }          
        }

        private void ParseStatusBits(int val, ref AxisSensorStatus status)
        {
            int ret;
            bool alarmFlag, motionErrFlag, PPosLimitFlag, NPosLimitFlag, 
                emergencyStopFlag, servoOnFlag, inMotionFlag;
            ret = val & 1;
            alarmFlag = ret!=0;
            if (alarmFlag) { status.ALM = true; }
            ret = val & 0x8;
            motionErrFlag = ret == 0;
            if (motionErrFlag) { status.ERR = true;  }
            ret = val & 0x10;
            PPosLimitFlag = ret == 0;
            if (PPosLimitFlag) { status.PEL = true; }
            ret = val & 0x20;
            NPosLimitFlag = ret == 0;
            if (NPosLimitFlag) { status.MEL = true; }
            ret = val & 0x80;
            //if () { status = true; }
            emergencyStopFlag = ret == 0;
            if (emergencyStopFlag) { status.EMG = true;}
            ret = val & 0x100;
            servoOnFlag = ret == 0;
            if (servoOnFlag) { status.SVON = true;  }
            ret = val & 0x200;
            inMotionFlag = ret == 0;
            if (inMotionFlag) { status.INP=true; }
                        ret = val & 0x400;
            bool isArrived = ret == 0;
            //if (isArrived) { status.INP=true; 

        }

        public bool IsMoving(int Axis_ID)
        {
            if (!_isInitialed) 
                return false;

            int ret = 0, pVal = 0;
            bool[] bools;

            //ret = gts.mc.GT_GetDi(5, out pVal);
            int sts;
            
                double val,realVal;
                uint clock = 0;
                gts.mc.GT_GetSts(Convert.ToInt16(Axis_ID), out sts, 1, out clock);
                //if ((0x800 != (sts & 0x800))) { MessageBox.Show(""); }
                return (0x800 == (sts & 0x800)) ;
            //gts.mc.GT_GetPrfPos(Convert.ToInt16(Axis_ID), out val, 1, out clock);
            //gts.mc.GT_GetEncPos(Convert.ToInt16(Axis_ID), out realVal, 1, out clock);

            //if (Math.Abs(val - realVal) < 2) 
            //    return false;
           
            //ParseBits(pVal, out bools);

            //return true;//bools[Axis_ID - 1];
        }

        public bool MoveAxisToAbsolute(int Axis_ID, double Position, double fVel)
        {
            if (!_isInitialed) 
                return false;

            gts.mc.TTrapPrm trap = new gts.mc.TTrapPrm();
            trap.acc = Convert.ToDouble("1");
            trap.dec = Convert.ToDouble("1");
            trap.smoothTime = Convert.ToInt16("0");
            trap.velStart = 0;

            int ret = 0;
            ret = gts.mc.GT_PrfTrap(Convert.ToInt16(Axis_ID));

            ret = gts.mc.GT_SetTrapPrm(Convert.ToInt16(Axis_ID), ref trap);//设置点位运动参数
            
            ret = gts.mc.GT_SetVel(Convert.ToInt16(Axis_ID), fVel);               //设置目标速度
            ret = gts.mc.GT_SetPos(Convert.ToInt16(Axis_ID), (int)Position);      //设置目标位置
            ret = gts.mc.GT_Update(1 << (Axis_ID-1));//更新轴运  

            return ret == 0; 
        }

        public bool MoveAxisToReletive(int Axis_ID, double Position, double fVel)
        {
            if (!_isInitialed) return false;

            int ret = 0;
            double  pPos;
            uint clk;
            ret = gts.mc.GT_PrfTrap(Convert.ToInt16(Axis_ID));
            ret = gts.mc.GT_GetAxisEncPos(Convert.ToInt16(Axis_ID),out pPos,1,out clk);
            if(ret==0)
            {
                return MoveAxisToAbsolute(Convert.ToInt16(Axis_ID), pPos + Position, fVel);
            }
            return false;
        }

        public bool MoveMultiAxisToAbsolute(int[] AxisArray, double[] Position, double fVel)
        {
            if (!_isInitialed) return false;

            bool ret=false;

            for (int i = 0; i < AxisArray.Length; i++)
            {
                ret = MoveAxisToAbsolute(AxisArray[i], Position[i], fVel);
            }
            return ret;
        }

        public bool StartJOGMove(int axis ,Direction dir, double fVel)
        {
            if (!_isInitialed) return false;
            gts.mc.GT_PrfJog(Convert.ToInt16(axis));
            gts.mc.TJogPrm jog = new gts.mc.TJogPrm();
            double vel = fVel;
            jog.acc =0.5;
            jog.dec = 0.5;
            gts.mc.GT_SetJogPrm(Convert.ToInt16(axis), ref jog);//设置jog运动参数
            if (dir== Direction.Negative)
                gts.mc.GT_SetVel(Convert.ToInt16(axis), -vel);//设置目标速度
            else
                gts.mc.GT_SetVel(Convert.ToInt16(axis), vel);//设置目标速度
            int ret = gts.mc.GT_Update(1 << (axis - 1));//更新轴运动
            return ret == 0; 
        }

        public bool StopJOGMove(int axis)
        {
            if (!_isInitialed) return false;

            int ret = gts.mc.GT_Stop(1 << (axis - 1), 0);
            ret = gts.mc.GT_PrfTrap(Convert.ToInt16(axis));
            return ret == 0; 
        }

        public bool MoveMultiAxisToReletive(int[] AxisArray, double[] Position, double fVel)
        {
            throw new NotImplementedException();
        }

        public int ManualTrigger(int channel)
        {
            throw new NotImplementedException();
        }

        public bool PosTriggerOn(int axis, double startPos, int times, double disInterval)
        {
            if (!_isInitialed) return false;
            int ret = 0;
            // 设置位置比较数据，启动位置比较输出
            ret += gts.mc.GT_CompareLinear(Convert.ToInt16(axis),                    
                                    1,                      
                                    (int)startPos,          
                                    times,                  
                                    (int)disInterval,       
                                    10,// pulse span, (us)
                                    1);
            // 启动Hsio 捕获 
            ret += gts.mc.GT_SetCaptureMode(Convert.ToInt16(axis), 6);
            return ret == 0; 
        }

        public bool PosTriggerOn(int axis, double[] positions)
        {
            if (!_isInitialed) return false;
            int ret = 0, cnt = positions.Length;
            int[] pos = new int[cnt];
            for (int i = 0; i < cnt; i++)
            {
                pos[i] = (int)positions[i];
            }

            //ret += gts.mc.GT_CompareData(Convert.ToInt16(axis),
            //                            1,
            //                            0,
            //                            0,
            //                            500,
            //                            pos[0],
            //                            Convert.ToInt16(cnt),
            //                            pos[0],
            //                            0);
            // 启动Hsio 捕获 
            ret += gts.mc.GT_SetCaptureMode(Convert.ToInt16(axis), 6);
            return ret == 0; 

        }

        public bool PosTriggerOff()
        {
            int ret = gts.mc.GT_CompareStop();
            return ret == 0; 

        }

        public bool Stop()
        {
            if (!_isInitialed) return false;
            int ret = 0;
            ret = gts.mc.GT_Stop(0x3FF, 0);
            return ret == 0; 
        }

        public bool EmegencyStop()
        {
            int ret = gts.mc.GT_Stop(0x3FF, 1);
            return ret == 0; 

        }

        public bool StopAxis(int Axis_ID)
        {
            return gts.mc.GT_Stop(1 << (Axis_ID - 1), 0) == 0;
        }

        public bool GoHome()
        {
            if (!_isInitialed) return false;
            int ret = gts.mc.GT_HomeInit();
            for (int i = 0; i < _config.AxisCount; i++)
            {
                Int16 axis = Convert.ToInt16(_config.AxisParams[i].AxisID);
                ret = gts.mc.GT_AxisOn(axis);
                int searchDis = _config.AxisParams[i].ReturnOrgDir == Direction.Negative ? -200000 : 200000;
                ret = gts.mc.GT_Home(axis, searchDis, 10, 0.5, 0);
            }
            return ret == 0;
        }

        public bool GoHomeAxis(int Axis_ID)
        {
            if (!_isInitialed)
                return false;

            int ret = gts.mc.GT_AxisOn(Convert.ToInt16(Axis_ID));

            var obj = _config.AxisParams.Find((x) => x.AxisID == Axis_ID);
            int searchDis;
            if (obj == null)
                searchDis = 400000;
            else if (obj.ReturnOrgDir == Direction.Negative)
                searchDis = -400000;
            else
                searchDis = 400000;
            bool suc = false;
            if (StartJOGMove(Axis_ID, Direction.Positive,200))
            {
                Thread.Sleep(200);
                suc = StopJOGMove(Axis_ID);
            }
            ushort a;

            ret = gts.mc.GT_HomeInit();
            ret = gts.mc.GT_Home(Convert.ToInt16(Axis_ID), searchDis, 50, 0.5, 0);
            
            var now = Environment.TickCount;
            do
            {
                ret = gts.mc.GT_HomeSts(Convert.ToInt16(Axis_ID), out a);
                Thread.Sleep(200);
                if (ret == 0)
                {
                    suc = a > 0;
                    if (suc) break;
                }

            } while (Environment.TickCount - now < 20000);

            Thread.Sleep(200);
            if (suc) 
			{
                SetAxisZero(Axis_ID);
				gts.mc.GT_ClrSts((short)Axis_ID, 1);
			}
			
            return suc;
        }

        public bool GoHomeSmart(int Axis_ID)
        {
            if (!_isInitialed)
                return false;

            gts.mc.THomePrm tHome;
            tHome.acc = 1000.0;
            tHome.dec = 1000.0;
            tHome.edge = 1;
            tHome.escapeStep = 200;
            tHome.homeOffset = 0;
            tHome.indexDir = 0;
            tHome.mode = 2;
            tHome.moveDir = 0;
            tHome.searchHomeDistance = 0;
            tHome.searchIndexDistance = 0;
            tHome.smoothTime = 10;
            tHome.triggerIndex = -1;
            tHome.velHigh = 10;
            tHome.velLow = 1;
            tHome.pad1_1 = 0;
            tHome.pad1_2 = 0;
            tHome.pad1_3 = 0;
            tHome.pad2_1 = 0;
            tHome.pad2_2 = 0;
            tHome.pad2_3 = 0;
            tHome.pad3_1 = 0;
            tHome.pad3_2 = 0;
            tHome.pad3_3 = 0;

            short ret = gts.mc.GT_GoHome((short)Axis_ID, ref tHome);

            if (ret == 0)
                return true;
            else
                return false;
           
        }

        public bool SetZero()
        {
            if (!_isInitialed) return false;

            int ret = 0;
            ret = gts.mc.GT_ZeroPos(1, 8);  
            return ret == 0 ? true : false;
        }

        public bool SetAxisZero(int Axis_ID)
        {
            if (!_isInitialed) return false;

            int ret = gts.mc.GT_ZeroPos(Convert.ToInt16(Axis_ID), 1);
			
            return ret == 0 ? true : false;
        }

        public bool GetAxisPosition(int Axis_ID, ref double Position)
        {
            if (!_isInitialed) return false;
            uint clk;
            int ret = gts.mc.GT_GetEncPos(Convert.ToInt16(Axis_ID), out Position,1, out clk);
            if(ret==0)
            {
                //if(_config.Unit == AxisUnit.MM)
                //{
                //    var obj = _config.AxiesParams.Find(x=>x.AxisID==Axis_ID);
                //    if(obj!=null)
                //        Position = obj.PulseToMM(Position);
                //    return true;
                //}
            }
            return ret == 0;
        }

        public bool WaitAxisStop(int Axis_ID, long WaitTime)
        {
            if (!_isInitialed) 
                return false;

            var now = Environment.TickCount;

            do
            {
                if (IsMoving(Axis_ID))
                {
                    return true;
                }
            } while (Environment.TickCount - now < WaitTime);

            return false;
        }

        public bool WaitStop()
        {
            if (!_isInitialed) return false;

            int count = 0;
            var now = Environment.TickCount;
            while (Environment.TickCount - now < _config.Timeout)
            {
                count = 0;
                for (int i = 0; i < _config.AxisCount; i++)
                {
                    int axis = _config.AxisParams[i].AxisID;
                    count += IsMoving(axis) ? 1 : 0;
                    Thread.Sleep(1);
                }
                if (count == 0) return true;
            }
            return false;
        }

        public bool ReadOutPutIO(int nBit, out int sts)
        {
            throw new NotImplementedException();
        }
        public bool ReadIO(int nBit, out int sts)
        {
            int ret = 0, rlt;
            sts = 0;
            ret = gts.mc.GT_GetDi(4, out rlt);
            if (ret==0)
            {
                sts = rlt & (1 << nBit);
            }
            return ret == 0;
        }

        public bool WriteIO(int nBit, int sts)
        {
            int ret = 0; 
            ret = gts.mc.GT_SetDoBit(12,Convert.ToInt16(nBit),  Convert.ToInt16(sts));
            return ret == 0;
        }

        public bool ResetAxisStatus(int axis)
        {
            int ret = 0;
            ret = gts.mc.GT_ClrSts(Convert.ToInt16(axis),1);
            return ret == 0;
        }

        public bool ResetStatus()
        {
            int ret = 0;
            ret = gts.mc.GT_ClrSts(Convert.ToInt16(1), 8);
            return ret == 0;
        }


        // 标准IO接口
        public bool ReadInPut(int stationNo, int portNo, int nBit, out int sts) { sts = 0; return false; }

        public bool ReadOutPut(int stationNo, int portNo, int nBit, out int sts) { sts = 0; return false; }

        public bool WriteOutPut(int stationNo, int portNo, int nBit, int sts) { sts = 0; return false; }
    }
}
