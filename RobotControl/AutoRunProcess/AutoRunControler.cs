using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainFlow.AutoRunProcess
{
    public class AutoRunControler
    {
        RobotControl robotControl = new RobotControl();

        InspectWorkStation inspectWorkStation = new InspectWorkStation();

        ProcessFuctionPlat processFuctionPlat = new ProcessFuctionPlat();


        public FuctionStation GetWaittingStation()
        {
            if (!processFuctionPlat.ExitWafer())
            {
                return FuctionStation.中转台;
            }
            else if (!inspectWorkStation.ExitWafer())
            {
                return FuctionStation.检测台;
            }
            else
            {
                return FuctionStation.无;
            }
        }


 

        public void ResolveState(ProcessState processState)
        {
            switch (processState)
            {
                case ProcessState.上手臂待料中:
                    break;
                case ProcessState.检测台等待料片中:
                    break;
                case ProcessState.检测台检测中:
                    break;
                case ProcessState.等待中:
                    break;
                default:
                    break;
            }
        }
    }



    //public class RobotControl : IGetDeviceCurState
    //{
    //    Robot UpRobot;
    //    Robot DownRobot;

    //    public ProcessState GetProcessState()
    //    {
    //        if (UpRobot.GetWafer() != null)
    //        {

    //        }
    //        else
    //        {
    //            return ProcessState.上手臂待料中;
    //        }


    //    }

    //    public class Robot
    //    {
    //        public int RobotIndex { get; set; }


    //        public WaferInfo wafer;

    //        public WaferInfo GetWafer()
    //        {
    //            return wafer;
    //        }
    //    }
    //}


    public class InspectWorkStation : IGetDeviceCurState
    {

        WaferInfo wafer;
        public bool ExitWafer()
        {
            if (wafer != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public ProcessState GetProcessState()
        {
            if (wafer != null)
            {
                return ProcessState.检测台检测中;
            }
            else
            {
                return ProcessState.检测台等待料片中;
            }

        }
    }

    public class ProcessFuctionPlat
    {
        WaferInfo Wafer;

        public bool ExitWafer()
        {
            if (Wafer!=null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    public enum FuctionStation
    {
        无,
        中转台,
        检测台,
    }

}
