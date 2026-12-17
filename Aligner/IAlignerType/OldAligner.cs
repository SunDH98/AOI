using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunicationSerial;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Serialization;
using System.IO;
using DataStructure;
using MainFlow;


namespace Aligner
{
    public class OldAligner : Aligner1
    {
        public OldAligner() { }
        public OldAligner(string name) : base(name) { }
        [XmlIgnore]
        AlignerParam stateAlignParam = new AlignerParam();


        [XmlIgnore]
        private static bool isGoHome = false;
        private string ToolNmae = "Aligner";
        private string EndCode = "\r\n";
        //串口对象
        //[XmlIgnore]
        public CSerialManage m_serialManage = new CSerialManage();

        #region 继承方法
        public override AlignerType GetAlignerType()
        {
            return AlignerType.HGAlgner;
        }
        /// <summary>
        /// 初始化
        /// </summary>
        /// <returns></returns>
        public override bool Init()
        {
            if (m_serialManage.GetSerialPortSatae() != true)
            {
                m_serialManage.OpenSerial();
            }
            //清除报警
            bool ret = RestError();
            ret &= SetWaferSize(stateAlignParam.m_WaferSize);
            ret &= SetWaferType(stateAlignParam.m_WaferType);
            ret &= SetOffsetParammeter(stateAlignParam.m_OffsetPositionNum, stateAlignParam.m_XOffset, stateAlignParam.m_YOffset, stateAlignParam.m_ROffset);
            if (stateAlignParam.isSetSpeed)
            {
                ret &= SetMotorSpeed(stateAlignParam.m_XSpeed, stateAlignParam.m_YSpeed, stateAlignParam.m_RSpeed, stateAlignParam.m_ZSpeed);
            }
            return ret;
        }
        public override object GetCommunicationInstance()
        {
            return m_serialManage;
        }



        public override bool Run()
        {
            try
            {
                if (isGoHome != true)
                {
                    Log.Error("Aligner::寻边器未回零");
                    return false;
                }
                bool bret = false;
                int nretSum = 0;

                bret = RestError();

                bret = AlignAndMoveSpecifyPositonInternal(stateAlignParam.m_OffsetPositionNum);
                nretSum += bret == true ? 0 : 1;

                //nretSum += bret == true ? 0 : 1;
                if (nretSum == 0)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                return false;
            }


        }
        /// <summary>
        /// 寻边后移动到内部设置的位置，1-10个位置
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public override bool AlignAndMoveSpecifyPositonInternal(int num = 1)
        {
            if (m_serialManage == null)
            {
                Log.Error("Aligner::寻边器串口对象为NULL");
                return false;
            }

            if (m_serialManage.GetSerialPortSatae() != true)
            {
                Log.Error("Aligner::寻边器串口未连接");
                return false;
            }

            string Command = CommandInstruction.ALS.ToString() + num.ToString() + "\r\n";

            m_serialManage.SendData(Command);

            string strRevData = "";
            int OverTime = 30000; //设置10s超时

            strRevData = RecieveOverTime(OverTime, 4, EndCode);
            if ("ALS\r\n" != strRevData)
            {
                Log.Error("Aligner::寻边器寻边失败::接收信息为::" + strRevData);
                return false;
            }

            return true;
        }



        public override bool Run(string recipeName, AlignerParam param)
        {
            try
            {
                if (isGoHome != true)
                {
                    Log.Error("Aligner::寻边器未回零");
                }
                bool bret = false;
                int nretSum = 0;

                //清除报警
                bret = RestError();

                bret = AlignAndMoveSpecifyPositonInternal(stateAlignParam.m_OffsetPositionNum);
                nretSum += bret == true ? 0 : 1;

                if (nretSum == 0)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                return false;
            }

        }
        /// <summary>
        /// 回零
        /// </summary>
        /// <returns></returns>
        public override bool GoHome(ref string mes)
        {
            if (m_serialManage == null)
            {
                Log.Error("Aligner::串口对象为NULL");
                mes += "Aligner::串口对象为NULL\r\n";
                return false;
            }

            if (m_serialManage.GetSerialPortSatae() != true)
            {
                Log.Error("Aligner::串口未打开");
                mes += "Aligner::串口未打开\r\n";
                return false;
            }

            bool bret = false;
            int nRetSum = 0;
            RestError();
            string Command = CommandInstruction.ORG.ToString() + "\r\n";

            bret = m_serialManage.SendData(Command);

            string strRevData = "";
            int OverTime = 40000; //设置10s超时

            strRevData = RecieveOverTime(OverTime, 4, EndCode);
            if (strRevData != Command)
            {
                //回零失败
                string strErrorNo = GetErrorStatus();
                if (ParseErrorTableNo(ErrorTableNo.No_217) == strErrorNo)
                {
                    Log.Error("Aligner::寻边器回零失败,设备内还存在wafer,错误码::" + strErrorNo);
                    mes += "Aligner::寻边器回零失败,设备内还存在wafer,错误码::" + strErrorNo + "\r\n";
                    isGoHome = false;
                    return false;
                }
                else
                {

                    Log.Error("Aligner::寻边器回零失败,接收信息为::" + strRevData);
                    mes += "Aligner::寻边器回零失败,接收信息为::" + strRevData + "\r\n";
                    isGoHome = false;
                    return false;
                }
            }
            isGoHome = true;
            //复位
            bret = RestError();
            if (bret != true)
            {
                string strErrorNo = GetErrorStatus();
                //MessageBox.Show("寻边器回准备位失败，错误码状态为::" + strErrorNo);
                mes += "Aligner::寻边器回准备位失败，错误码状态为::" + strErrorNo + "\r\n";
            }
            else
            {
                Log.Info("Aligner::寻边器回零成功");
            }
            return bret;
        }
        /// <summary>
        /// 获取wafet的状态,true为存在，false为不存在
        /// </summary>
        /// <returns></returns>
        public override bool GetWaferState()
        {
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae() != true)
                return false;

            string Command = CommandInstruction.WCH.ToString() + " " + "VR1" + "\r\n";
            //m_serialManage.ClearReceiveData();
            m_serialManage.SendData(Command);
            //Thread.Sleep (200);
            string strRevData = "";
            strRevData = RecieveOverTime(3000, 9, EndCode);
            //m_serialManage.ReceiveData (out strRevData);
            if (strRevData.Length > 9)
            {
                string strStatus = strRevData.Substring(9, 1);
                if (strStatus == "1")
                    return true;
                else
                    return false;
            }
            else
            {
                return false;
            }

        }
        /// <summary>
        /// 清空错误内容
        /// </summary>
        /// <returns></returns>
        public override bool RestError()
        {
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae() != true)
                return false;

            string Command = CommandInstruction.DRT.ToString() + "\r\n";
            m_serialManage.SendData(Command);
            string strRevData = "";
            strRevData = RecieveOverTime(3000, 4, EndCode);
            if (Command != strRevData)
                return false;


            Command = CommandInstruction.RST.ToString() + "\r\n";
            m_serialManage.SendData(Command);
            strRevData = RecieveOverTime(3000, 4, EndCode);
            if (Command != strRevData)
            {
                return false;
            }
            return true;

        }
        public bool ClearError()
        {
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae() != true)
                return false;

            string Command = CommandInstruction.DRT.ToString() + "\r\n";
            return true;
        }



        /// <summary>
        /// 获取错误状态码
        /// </summary>
        /// <returns></returns>
        public override string GetErrorStatus()
        {

            string strNoData = ParseErrorTableNo(ErrorTableNo.No_NoData);
            if (m_serialManage == null)
                return strNoData;
            if (m_serialManage.GetSerialPortSatae() != true)
                return strNoData;

            string strErrorNo = "";

            string Command = CommandInstruction.ERR.ToString() + "\r\n";
            //m_serialManage.ClearReceiveData();
            m_serialManage.SendData(Command);
            //Thread.Sleep (100);
            string strRevData = "";
            //m_serialManage.ReceiveData (out strRevData);
            strRevData = RecieveOverTime(3500, 8, EndCode);
            if (strRevData.Length >= 8)
            {
                string strErrorData = strRevData.Substring(4, strRevData.Length - 6);
                strErrorNo = strErrorData;
            }
            else
            {
                strErrorNo = strNoData;
            }
            return strErrorNo;
        }

        public override bool GetMotorSpeed(out int xSpeed, out int ySpeed, out int rSpeed, out int zSpeed)
        {
            xSpeed = 0; ySpeed = 0; rSpeed = 0; zSpeed = 0;
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae() != true)
                return false;
            string Command = CommandInstruction.VSO.ToString() + "\r\n";
            //m_serialManage.ClearReceiveData();
            m_serialManage.SendData(Command);
            //Thread.Sleep (100);
            string strRevData = "";
            strRevData = RecieveOverTime(3000, 5, EndCode);
            //m_serialManage.ReceiveData (out strRevData);
            if (strRevData.Length > 5)
            {
                string strspeed = strRevData.Replace(EndCode, "");
                strspeed = strspeed.Substring(4, strspeed.Length - 4);
                string[] speed = strspeed.Split(',');
                for (int i = 0; i < speed.Length; i++)
                {
                    string item = speed[i];
                    int value = 0;
                    int.TryParse(item, out value);
                    if (i == 0)
                    {
                        xSpeed = value;
                        ySpeed = value;
                    }
                    if (i == 1)
                    {
                        rSpeed = value;
                    }
                    if (i == 2)
                    {
                        zSpeed = value;
                    }
                }
            }
            else
            {
                return false;
            }
            return true;
        }
        #endregion


        /// <summary>
        /// 获取错误枚举类型的错误码
        /// </summary>
        /// <param name="erTable"></param>
        /// <returns></returns>
        private string ParseErrorTableNo(ErrorTableNo erTable)
        {
            string strErTable = erTable.ToString();
            string strErrorNo = strErTable.Substring(3, strErTable.Length - 3);
            return strErrorNo;
        }
        private string RecieveOverTime(int overtime, int dataLenght, string EndCode = "\r\n")
        {
            string strRevData = "";
            bool bret = false;
            int OverTime = overtime; //设置10s超时
            System.Diagnostics.Stopwatch stopwatch = new System.Diagnostics.Stopwatch();
            stopwatch.Start();
            Task<string> rst = Task.Run(() =>
            {
                //if (m_log != null)
                //{
                //    m_log.WriteInfo("Aligner::开始记录寻边器接收数据");
                //}
                int cnt = 0;//记录查找次数
                string revData = "";
                for (int i = 0; i < 300; i++)
                {
                    //Thread.Sleep(500);
                    Task.Delay(250).Wait();
                    cnt++;
                    string data = "";
                    bret = m_serialManage.ReceiveData(out data);
                    if (data != "")
                    {
                        revData += data;
                    }
                    if (revData.Contains(EndCode))
                    {
                        stopwatch.Stop();
                        int index = revData.IndexOf(EndCode);
                        revData = revData.Substring(0, index + 2);
                        break;
                    }
                    long curTime = stopwatch.ElapsedMilliseconds;
                    if (curTime >= OverTime)
                    {
                        stopwatch.Stop();
                        //超时跳出
                        //if (m_log != null)
                        //{
                        //    m_log.WriteError("Aligner::记录次数:"+ cnt + "寻边器接收数据超时：" + revData);
                        //}
                        break;
                    }
                }
                strRevData = revData;
                return revData;
            });
            while (!rst.IsCompleted)
            {
                Thread.Sleep(500);
            }
            return strRevData;
        }


        public override bool GetAlignerWaferSize(out WaferSize waferSize)
        {
            waferSize = stateAlignParam.m_WaferSize;
            return true;
        }



        public bool GetRecipeSize()
        {
            return false;
        }



        /// <summary>
        /// 减速停止
        /// </summary>
        /// <returns></returns>
        public override bool StopDecelerate()
        {
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae() != true)
                return false;

            string Command = CommandInstruction.ASS.ToString() + "\r\n";
            //m_serialManage.ClearReceiveData();
            m_serialManage.SendData(Command);
            //Thread.Sleep (100);
            string strRevData = "";
            strRevData = RecieveOverTime(3000, 4, EndCode);
            //m_serialManage.ReceiveData (out strRevData);
            if (Command != strRevData)
                return false;
            return true;
        }
        /// <summary>
        /// 急停
        /// </summary>
        /// <returns></returns>
        public bool StopEmergency()
        {
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae() != true)
                return false;

            string Command = CommandInstruction.AES.ToString() + "\r\n";
            //m_serialManage.ClearReceiveData();
            m_serialManage.SendData(Command);
            //Thread.Sleep (100);
            string strRevData = "";
            strRevData = RecieveOverTime(3000, 4, EndCode);
            //m_serialManage.ReceiveData (out strRevData);
            if (Command != strRevData)
                return false;
            return true;
        }
        /// <summary>
        /// 真空开关
        /// </summary>
        /// <param name="onOff"></param>
        /// <returns></returns>
        public override bool VacuumOperate(bool onOff)
        {
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae() != true)
                return false;

            string Command;
            if (onOff == true)
                Command = CommandInstruction.VVN.ToString() + "\r\n";
            else
                Command = CommandInstruction.VVF.ToString() + "\r\n";
            //m_serialManage.ClearReceiveData();

            m_serialManage.SendData(Command);
            //Thread.Sleep (100);
            string strRevData = "";
            strRevData = RecieveOverTime(3000, 4, EndCode);
            //m_serialManage.ReceiveData (out strRevData);
            if (Command != strRevData)
                return false;
            return true;
        }




        //检查控制器的状态, 16hex 
        //bit0: run , bit1: stop, bit2: check origin status, bit4: error status, bit5: bit6: vacuum on
        public void CheckAlignStatus()
        {
            if (m_serialManage == null)
                return;
            if (m_serialManage.GetSerialPortSatae() != true)
                return;
            string Command = CommandInstruction.IDO.ToString() + " 1" + "\r\n";
            return;
        }


        public override bool SetParam(AlignerParam param, out string mes)
        {
            mes = "";
            if (stateAlignParam != null)
            {
                if (stateAlignParam.m_WaferType != param.m_WaferType)
                {
                    stateAlignParam.m_WaferType = param.m_WaferType;
                    if (!SetWaferType(stateAlignParam.m_WaferType))
                    {
                        mes += "设置预准仪类型失败!";
                        return false;
                    }
                }
                if (stateAlignParam.m_WaferSize != param.m_WaferSize)
                {
                    stateAlignParam.m_WaferSize = param.m_WaferSize;
                    if (!SetWaferSize(stateAlignParam.m_WaferSize))
                    {
                        mes += "设置预准仪尺寸大小失败!";
                        return false;
                    }
                }
                if (stateAlignParam.m_ROffset != param.m_ROffset || stateAlignParam.m_XOffset != param.m_XOffset || stateAlignParam.m_YOffset != param.m_YOffset || stateAlignParam.m_OffsetPositionNum != param.m_OffsetPositionNum)
                {
                    stateAlignParam.m_ROffset = param.m_ROffset;
                    stateAlignParam.m_XOffset = param.m_XOffset;
                    stateAlignParam.m_YOffset = param.m_YOffset;
                    stateAlignParam.m_OffsetPositionNum = param.m_OffsetPositionNum;
                    if (!SetOffsetParammeter(stateAlignParam.m_OffsetPositionNum, stateAlignParam.m_XOffset, stateAlignParam.m_YOffset, stateAlignParam.m_ROffset))
                    {
                        mes += "设置预准仪偏移距离失败!";
                        return false;
                    }
                }
                if (stateAlignParam.isSetSpeed != param.isSetSpeed)
                {
                    stateAlignParam.isSetSpeed = param.isSetSpeed;
                }
                if (stateAlignParam.isSetSpeed)
                {
                    if (stateAlignParam.m_RSpeed != param.m_RSpeed || stateAlignParam.m_XSpeed != param.m_XSpeed || stateAlignParam.m_YSpeed != param.m_YSpeed || stateAlignParam.m_ZSpeed != param.m_ZSpeed)
                    {
                        stateAlignParam.m_RSpeed = param.m_RSpeed;
                        stateAlignParam.m_XSpeed = param.m_XSpeed;
                        stateAlignParam.m_YSpeed = param.m_YSpeed;
                        stateAlignParam.m_ZSpeed = param.m_ZSpeed;
                        if (!SetMotorSpeed(stateAlignParam.m_XSpeed, stateAlignParam.m_YSpeed, stateAlignParam.m_RSpeed, stateAlignParam.m_ZSpeed))
                        {
                            mes += "设置预准仪轴速度失败!";
                            return false;
                        }
                    }
                }
                return true;
            }
            else
            {
                stateAlignParam = param;
                bool ret = SetWaferSize(stateAlignParam.m_WaferSize);
                ret &= SetWaferType(stateAlignParam.m_WaferType);
                ret &= SetOffsetParammeter(stateAlignParam.m_OffsetPositionNum, stateAlignParam.m_XOffset, stateAlignParam.m_YOffset, stateAlignParam.m_ROffset);
                if (stateAlignParam.isSetSpeed)
                {
                    ret &= SetMotorSpeed(stateAlignParam.m_XSpeed, stateAlignParam.m_YSpeed, stateAlignParam.m_RSpeed, stateAlignParam.m_ZSpeed);
                }
                return ret;
            }
        }

        /// <summary>
        /// 设置片大小
        /// </summary>
        /// <param name="wafersize"></param>
        /// <returns></returns>
        bool SetWaferSize(WaferSize wafersize)
        {
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae() != true)
                return false;
            try
            {
                stateAlignParam.m_WaferSize = wafersize;
                string Command = CommandInstruction.WFS.ToString() + " " + ((int)wafersize).ToString() + "\r\n";

                m_serialManage.SendData(Command);

                string strRevData = "";
                strRevData = RecieveOverTime(3000, 4, EndCode);

                if ("WFS\r\n" != strRevData)
                    return false;
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        bool SetWaferType(WaferType wafertype)
        {
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae() != true)
                return false;
            try
            {
                stateAlignParam.m_WaferType = wafertype;
                string Command = CommandInstruction.WFT.ToString() + " " + ((int)wafertype).ToString() + "\r\n";
                m_serialManage.SendData(Command);
                string strRevData = "";
                strRevData = RecieveOverTime(3000, 4, EndCode);
                if ("WFT\r\n" != strRevData)
                    return false;
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        bool SetOffsetParammeter(int num = 1, double x = 0, double y = 0, double r = 0)
        {
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae() != true)
                return false;
            try
            {
                string Command = CommandInstruction.DWL.ToString() + " " + num.ToString() + "," + x.ToString() + "," + y.ToString() + "," + r.ToString() + "\r\n";
                m_serialManage.SendData(Command);
                string strRevData = "";
                strRevData = RecieveOverTime(3000, 4, EndCode);
                //m_serialManage.ReceiveData (out strRevData);
                if ("DWL\r\n" != strRevData)
                    return false;
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        bool SetMotorSpeed(int xSpeed, int ySpeed, int rSpeed, int zSpeed)
        {
            //xSpeed = 0; ySpeed = 0; rSpeed = 0; zSpeed = 0;
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae() != true)
                return false;
            try
            {
                stateAlignParam.m_XSpeed = xSpeed;
                stateAlignParam.m_YSpeed = ySpeed;
                stateAlignParam.m_RSpeed = rSpeed;
                stateAlignParam.m_ZSpeed = zSpeed;
                string split = ",";
                string Command = CommandInstruction.VSO.ToString() + " " + rSpeed + split + xSpeed + split + zSpeed + EndCode;
                //m_serialManage.ClearReceiveData();
                m_serialManage.SendData(Command);
                //Thread.Sleep (100);
                string strRevData = "";
                strRevData = RecieveOverTime(3000, 4, EndCode);
                //m_serialManage.ReceiveData (out strRevData);
                if ("VSO\r\n" != strRevData)
                    return false;
            }
            catch (Exception ex)
            {
                return false;
            }

            return true;
        }
        /// <summary>
        /// Led开关
        /// </summary>
        /// <param name="onOff"></param>
        /// <returns></returns>
        public bool LedOperate(bool onOff)
        {
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae() != true)
                return false;

            string Command;
            if (onOff == true)
                Command = CommandInstruction.LON.ToString() + "\r\n";
            else
                Command = CommandInstruction.LOF.ToString() + "\r\n";
            //m_serialManage.ClearReceiveData();
            m_serialManage.SendData(Command);
            //Thread.Sleep (100);
            string strRevData = "";
            strRevData = RecieveOverTime(3000, 4, EndCode);
            //m_serialManage.ReceiveData (out strRevData);
            if (Command != strRevData)
                return false;
            return true;
        }

        /// <summary>
        /// 获取片大小
        /// </summary>
        /// <param name="wafersize"></param>
        /// <returns></returns>
        public bool GetWaferSize(out WaferSize wafersize)
        {
            wafersize = WaferSize.inch_0;
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae() != true)
                return false;

            string Command = CommandInstruction.WFS.ToString() + "\r\n";
            //m_serialManage.ClearReceiveData();
            m_serialManage.SendData(Command);
            //Thread.Sleep (100);
            string strRevData = "";
            strRevData = RecieveOverTime(3000, 9, EndCode);
            //m_serialManage.ReceiveData (out strRevData);
            if (strRevData.Length > 9)
            {
                string strSize = strRevData.Substring(9, strRevData.Length - 10);
                int size = int.Parse(strSize);
                if (size < 10)
                {
                    wafersize = (WaferSize)size;
                }
                else
                {
                    if (size == 50)
                        wafersize = WaferSize.inch_2;
                    else if (size == 100)
                        wafersize = WaferSize.inch_4;
                    else if (size == 150)
                        wafersize = WaferSize.inch_6;
                    else
                        wafersize = WaferSize.inch_8;
                }
            }
            else
            {
                return false;
            }

            return true;
        }
        public bool GetWaferType(out WaferType wafertype)
        {
            wafertype = WaferType.None;
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae() != true)
                return false;

            string Command = CommandInstruction.WFT.ToString() + "\r\n";
            //m_serialManage.ClearReceiveData();
            m_serialManage.SendData(Command);
            //Thread.Sleep (100);
            string strRevData = "";
            strRevData = RecieveOverTime(3000, 5, EndCode);
            //m_serialManage.ReceiveData (out strRevData);
            if (strRevData.Length > 5)
            {
                string strSize = strRevData.Substring(3, strRevData.Length - 5);
                int size = int.Parse(strSize);
                if (size == (int)WaferType.notch)
                {
                    wafertype = WaferType.notch;
                }
                else if (size == (int)WaferType.flat)
                {
                    wafertype = WaferType.flat;
                }
                else
                {
                    wafertype = WaferType.None;
                }
            }
            else
            {
                return false;
            }

            return true;
        }

        public override UserControl GetForm()
        {
            AlignerForm.FormHGAligner form = new AlignerForm.FormHGAligner(this);
            form.Dock = DockStyle.Fill;
            form.Show();
            return form;
        }

        public override bool SetRecipeParam(AlignerParam alignerParam)
        {
            this.mAlignerParam = alignerParam;
            return true;
        }
    }
}
