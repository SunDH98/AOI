using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using  MainFlow;
using CommunicationSerial;
using System.Threading;
using System.Xml.Serialization;
using System.Diagnostics;
using System.Windows.Forms;

namespace Aligner
{
    public class  HansAligner:Aligner1,IAppendCommunicationTool
    {
        public HansAligner() { }
        public HansAligner(string name) : base(name) { }

        private Command cmd;

        [XmlIgnore]
        AlignerParam stateAlignParam = null;

      
        #region 继承方法
   
        //直接寻边
        public override bool Run()
        {
            int type = 0;
            switch (stateAlignParam.m_WaferType)
            {
                case WaferType.flat:
                    type = 1;
                    break;
                case WaferType.notch:
                    type = 2;
                    break;
                default:
                    break;
            }
            return OffLineAlign((int)stateAlignParam.m_WaferSize, type); ;
        }
        public override AlignerType GetAlignerType()
        {
            return AlignerType.HGAlgner;
        }
        public override bool GoHome(ref string mes)
        {
            bool ret = true;
            if (cmd == null)
            {
                mes += "通讯对象为null";

            }
            int type = 0;
            ret &= RestError();
            switch (stateAlignParam.m_WaferType)
            {
                case WaferType.flat:
                    type = 1;
                    break;
                case WaferType.notch:
                    type = 2;
                    break;
                default:
                    break;
            }
            switch (stateAlignParam.m_WaferSize)
            {
                case WaferSize.inch_4:
                    ret = LineAlignGoHome(4, type);
                    break;
                case WaferSize.inch_6:
                    ret = LineAlignGoHome(6, type);
                    break;
                default:
                    ret = false;
                    mes += "无效尺寸";
                    break;
            }
            if (!ret)
            {
                mes += "寻边器回零失败";
            }
            else
            {
                mes += "寻边器回零成功";
            }
            return ret;
        }
   
     
        public override object GetCommunicationInstance()
        {
            return cmd;
        }

        public override bool Init()
        {
            int type = 0;
            switch (stateAlignParam.m_WaferType)
            {
                case WaferType.flat:
                    type = 1;
                    break;
                case WaferType.notch:
                    type = 2;
                    break;
                default:
                    break;
            }
            return SaveAngle((int)stateAlignParam.m_WaferSize, (int)stateAlignParam.m_ROffset, type);
        }
       
        public override bool StopDecelerate()
        {
            return true;
        }
        public override bool RestError()
        {
            if (cmd == null) return false;
            uint timeOver = 3000;
            bool ret = true;
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            Task<bool> tRet = Task.Run(async () =>
            {
                List<string> rst = await cmd.SendCmdAsynch("#YREST");
                if (!cmd.IsOK())
                {
                    return false;
                }
                return true;
            });
            while (!tRet.IsCompleted)
            {
                if (stopwatch.ElapsedMilliseconds > timeOver)
                {
                    break;
                }
            }
            if (tRet.IsCompleted)
            {
                ret = tRet.Result;
            }
            else
            {
                ret = false;
                Log.Error("寻边器报警复位超时异常");
            }
            stopwatch.Stop();
            return ret;
        }

        public override bool GetWaferState()
        {
            Task<bool> rst = Task<bool>.Run(async () =>
            {
                List<string> strs = await cmd.SendCmdAsynch(string.Format("#YSENSOR"));
                if (!cmd.IsOK())
                {
                    return false;
                }
                else
                {
                    if (strs[0] == "ON")
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            });
            while (!rst.IsCompleted)
            {
                Thread.Sleep(50);
            }
            if (rst.IsFaulted)
            {
                return false;
            }
            if (rst.Result)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public override bool VacuumOperate(bool b)
        {
            return false;
        }

        public override string GetErrorStatus()
        {
            string str = "";
            if (cmd == null) return "通讯对象为null";
            string errorCode = "", errorMsg = "";
            cmd.GetErrorCode(out errorCode, out errorMsg);

            str = errorCode + errorMsg;
            return str;
        }

        public override bool AlignAndMoveSpecifyPositonInternal(int i = 1)
        {
            int type = 0;
            switch (stateAlignParam.m_WaferType)
            {
                case WaferType.flat:
                    type = 1;
                    break;
                case WaferType.notch:
                    type = 2;
                    break;
                default:
                    break;
            }
            return OffLineAlign((int)stateAlignParam.m_WaferSize, type);
        }

        public override bool GetAlignerWaferSize(out WaferSize waferSize)
        {
            waferSize = stateAlignParam.m_WaferSize;
            if (cmd == null) return false;
            uint timeOver = 60000;
            bool ret = false;
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            int Type = getWafetType();
            int Size = (int)stateAlignParam.m_WaferSize;
            Task<bool> tResult = Task.Run(async () =>
            {
                //执行寻边
                bool tRet = true;
                List<string> strs1 = await cmd.SendCmdAsynch("#YRECIPE");
                if (cmd.IsOK())
                {
                    if (strs1.Count >= 1)
                    {
                        int size = int.Parse(strs1[0]);
                        Size = size;
                        if (size != (int)stateAlignParam.m_WaferSize)
                        {
                            List<string> strs2 = await cmd.SendCmdAsynch(string.Format("#YORG {0},{1}", (int)stateAlignParam.m_WaferSize, Type));
                            if (cmd.IsOK())
                            {
                                Log.Info(string.Format("预准仪切换配方到 {0}", Size));
                                tRet = SaveAngle((int)stateAlignParam.m_WaferSize, (int)stateAlignParam.m_ROffset, Type);
                            }
                            else
                            {
                                tRet = false;
                            }
                        }
                    }
                    else
                    {
                        tRet = false;
                    }
                }
                else
                {
                    tRet = false;
                }
                return tRet;
            });

            while (!tResult.IsCompleted)
            {
                Thread.Sleep(500);
                if (stopwatch.ElapsedMilliseconds > timeOver)
                {
                    break;
                }
            }
            if (tResult.IsCompleted)
            {
                waferSize = (WaferSize)Size;
                ret = tResult.Result;
            }
            else
            {
                ret = false;
                Log.Error("寻边器获取配方超时异常");
            }
            stopwatch.Stop();
            return ret;
        }
   

        public override bool Run(string recipeName, AlignerParam param)
        {
            int type = 0;
            switch (stateAlignParam.m_WaferType)
            {
                case WaferType.flat:
                    type = 1;
                    break;
                case WaferType.notch:
                    type = 2;
                    break;
                default:
                    break;
            }
            return OffLineAlign((int)stateAlignParam.m_WaferSize, type); ;
        }
        public override bool SetParam(AlignerParam param, out string mes)
        {
            mes = "";
            if (stateAlignParam != null)
            {
                if (stateAlignParam.m_WaferType != param.m_WaferType || stateAlignParam.m_WaferSize != param.m_WaferSize)
                {
                 
                    if (SaveAngle((int)param.m_WaferSize, (int)param.m_ROffset, (int)param.m_WaferType))
                    {
                        stateAlignParam.m_WaferType = param.m_WaferType;
                        stateAlignParam.m_WaferSize = param.m_WaferSize;
                        stateAlignParam.m_ROffset = param.m_ROffset;
                        if (!GoHome(ref mes))
                        {
                            return false;
                        }
                    }

                }
                if (stateAlignParam.m_ROffset != param.m_ROffset)
                {
                  
                    if (!SaveAngle((int)stateAlignParam.m_WaferSize, (int)param.m_ROffset, (int)stateAlignParam.m_WaferType))
                    {
                     
                        return false;
                    }
                    stateAlignParam.m_ROffset = param.m_ROffset;
                }
                return true;
            }
            else
            {
                stateAlignParam = new AlignerParam();
                if (SaveAngle((int)param.m_WaferSize, (int)param.m_ROffset, (int)param.m_WaferType))
                {
                    stateAlignParam.SetSameParam(param);
                    if (!GoHome(ref mes))
                    {
                        return false;
                    }
                }
                else
                {
                    stateAlignParam = null;
                }
                return false;
            }

        }
        public override bool GetMotorSpeed(out int xSpeed, out int ySpeed, out int rSpeed, out int zSpeed)
        {
            xSpeed = 0;
            ySpeed = 0;
            rSpeed = 0;
            zSpeed = 0;
            return true;
        }
        #endregion
        //初始化
        public bool GoHome(WaferSize size)
        {
            int type = 0;
            switch (stateAlignParam.m_WaferType)
            {
                case WaferType.flat:
                    type = 1;
                    break;
                case WaferType.notch:
                    type = 2;
                    break;
                default:
                    break;
            }
            switch (size)
            {
                case WaferSize.inch_4:
                    LineAlignGoHome(4, type);
                    break;
                case WaferSize.inch_6:
                    LineAlignGoHome(6, type);
                    break;
                default:
                    Log.Debug(string.Format("无效尺寸:" + size.ToString()));
                    break;
            }
            return false;
        }
     
        //保存当前尺寸和角度
        private bool SaveAngle(int size, int angle, int type)
        {
            if (cmd == null) return false;
            uint timeOver = 10000;
            bool ret = true;
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            Task<bool> tRet = Task.Run(async () =>
            {
                List<string> rst = await cmd.SendCmdAsynch(string.Format("#YSAVEPOS {0},{1},{2}", size, angle,type), false);
               if(cmd.IsOK())
               {
                    return true;
               }
               return false ;
            });
            while(!tRet.IsCompleted)
            {
                if(stopwatch.ElapsedMilliseconds > timeOver)
                {
                    break;
                }
                Thread.Sleep(100);
            }
            if(tRet.IsCompleted)
            {
                ret = tRet.Result;
            }
            else
            {
                ret = false;
                Log.Error("寻边器回复超时异常");
            }
            stopwatch.Stop();
            return ret;
        }

        bool LineAlignGoHome(int Size, int Type)
        {
            if (cmd == null) return false;
            uint timeOver = 30000;
            bool ret = true;
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            Task<bool> tRet = Task.Run(async () =>
            {
                List<string> rst = await cmd.SendCmdAsynch(string.Format("#YORG {0},{1}", Size, Type));
                if (!cmd.IsOK())
                {
                    return false;
                }
                return true;
            });
            while(!tRet.IsCompleted )
            {
                Thread.Sleep(100);
                if(stopwatch.ElapsedMilliseconds > timeOver)
                {
                    ret = false;
                    Log.Error("寻边器回零超时退出");
                    break;
                }
            }
            if(tRet.IsCompleted)
            {
                ret = tRet.Result;
            }
            else
            {
                ret = false;
                Log.Error("寻边器超时异常");
            }
            stopwatch.Stop();
            return ret;
        }

        public  bool OffLineAlign(int Size, int Type)
        {
            if (cmd == null) return false;
            uint timeOver = 60000;
            bool ret = false;
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            Task<bool> tResult = Task.Run(async () =>
            {
                //执行寻边
                bool tRet = true;
                List<string> strs1 = await cmd.SendCmdAsynch("#YRECIPE");
                if (cmd.IsOK())
                {
                    if(strs1.Count >= 1)
                    {
                        int size = int.Parse(strs1[0]);
                        List<string> rst = await cmd.SendCmdAsynch(string.Format("#YALG {0},{1}", Size, Type), false);
                        if (cmd.IsOK())
                        {
                            tRet = true;
                        }
                        else
                        {
                            tRet = false;
                        }
                       
                    }
                    else
                    {
                        List<string> rst = await cmd.SendCmdAsynch(string.Format("#YALG {0},{1}", 0, 0), false);
                        if (cmd.IsOK())
                        {
                            tRet = true;
                        }
                        else
                        {
                            tRet = false;
                        }
                    }
                }
                else
                {
                    tRet =  false;
                }
                return tRet;
            });

            while ( !tResult.IsCompleted)
            {
                Thread.Sleep(500);
                if(stopwatch.ElapsedMilliseconds > timeOver)
                {
                    break;
                }
            }
            if(tResult.IsCompleted)
            {
                ret = tResult.Result;
            }
            else
            {
                ret = false;
                Log.Error("寻边器超时异常");
            }
            stopwatch.Stop();
            return ret;
        }
        int getWafetType()
        {
            int type = 1;
            switch (stateAlignParam.m_WaferType)
            {
                case WaferType.notch:
                    type = 2;
                    break;
                case WaferType.flat:
                    type = 1;
                    break;
                default:
                    type = 1;
                    break;
            }
            return type;
        }

        public override UserControl GetForm()
        {
            AlignerForm.FormHansAligner form = new AlignerForm.FormHansAligner(this);
            form.Dock = DockStyle.Fill;
            form.Show();
            return form;
        }

        public bool SetCommunicationTool(object communicationTool)
        {
            bool ret = true;
            if (communicationTool is Command)
            {
                cmd = (Command)communicationTool;
                ret = true;
            }
            else
            {
                ret = false;
            }
            return ret;
        }

        public override bool SetRecipeParam(AlignerParam alignerParam)
        {
            throw new NotImplementedException();
        }
    }
}
