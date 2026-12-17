/**********************************************

      类 名 称:DebugParam
      命名空间:D_COW.DataInfo
      创建时间:2021/6/4 15:44:37
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Xml.Serialization;

namespace D_AOISystem
{
    public class DebugParam
    {
        [DisplayName("是否显示单张检测时间")]
        public bool isShowSingalCheck { set; get; } = true;


        [DisplayName("是否自动转正")]
        public bool isRotateCorrect { set; get; } = false;

        [DisplayName("是否显示通讯发送数据")]
        public bool isShowTcpSendMsg { set; get; } = true;
        [DisplayName("是否显示通讯接收数据")]
        public bool isShowTcpRecMsg { set; get; } = true;

        [DisplayName("是否显示机器手通讯发送数据")]
        public bool isShowTcpRobotSendMsg { set; get; } = true;
        [DisplayName("是否显示机器手通讯接收数据")]
        public bool isShowTcpRobotRecMsg { set; get; } = true;
        [DisplayName("是否显示读图时间")]
        public bool isShowReadImageTime { set; get; } = true;

        [DisplayName("是否显示最终发送数目")]
        public bool isSendImageNum { set; get; } = true;

        [DisplayName("是否显示存图时间")]
        public bool isShowWriteImageTime { set; get; } = true;

        [DisplayName("是否显示写入检测结果时间")]
        public bool isShowWriteInspectReusltTime { set; get; } = true;


    }
}
