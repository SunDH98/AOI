/**********************************************

      类 名 称:Global
      命名空间:WindowsFormsApplication2
      创建时间:2021/8/11 18:56:34
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainFlow
{
    /// <summary>
    /// 机器手全局变量信息
    /// </summary>
    public class RobotGlobal
    {

        private static RobotGlobal instance;

        public static RobotGlobal Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new RobotGlobal();
                }
                return instance;
            }
        }




        private RobotGlobal()
        {


        }

        public int overTime = 300000;//通讯超时

        public string sendCmd;

        public string revCmd;

        public bool isFinist = true;

        public bool isOk = false;

        public WaferInfo Wafer = null;

        public List<string> RstList = new List<string>();

        public bool isOutlineSend = false;//是否是流程离线的通讯
        public bool isCallOverError = false;//是否已经通知超时报警
    }
}
