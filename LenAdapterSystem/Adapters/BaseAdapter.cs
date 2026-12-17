using LenAdapterSystem.Enums;
using LenAdapterSystem.Model;
using Mvotem.Melt.Communicate.Contract;
using Mvotem.Melt.Communicate.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace LenAdapterSystem.Adapters
{
    [XmlInclude(typeof(MvotemAdapter))]
    public abstract class BaseAdapter
    {
        [XmlIgnore]
        public Func<bool> A_SaveParam;

        public BaseAdapter() { }
        public BaseAdapter(string name, AdapterType adapterType, Func<bool> saveParam)
        {
            Name = name;
            AdapterType = adapterType;
            A_SaveParam = saveParam;
        }
        public string Name { get; set; }

        public AdapterType AdapterType { get; set; }

        protected bool IsConnected = false;
        protected bool IsInit = false;


        public abstract bool Init();
        public abstract bool Connect();
        public abstract bool Disconnect();

        /// <summary>
        /// 开启控制
        /// </summary>
        /// <returns></returns>
        public abstract bool Enable();
        /// <summary>
        /// 关闭控制
        /// </summary>
        /// <returns></returns>
        public abstract bool Disable();

        public abstract bool GetDeviceInfo(out AdapterDeviceInfo deviceInfo);
        /// <summary>
        /// 获取设备状态
        /// </summary>
        /// <param name="deviceState"></param>
        /// <returns></returns>
        public abstract bool GetDeviceState(out AdapterDeviceState deviceState);

        public abstract bool GetPositions(out double[] positions);
        public abstract bool GetPositions(out int[] positions);

        public abstract bool ABSMove(int position);
        public abstract bool RelativeMove(int position);

        public abstract bool SetHolePositions(int holeIndex, int position);

        public abstract bool ChangeToHole(int holeIndex, int replayCount = 2);
        public abstract bool MotorRest();

        public abstract AdapterParam GetParam();

        public abstract Form GetForm(bool ownerSelf);

        public abstract string GetLastErrorMes();

        public abstract bool JuagePos(int postion);

        public abstract void SaveParam();
        public abstract void RegisterSaveParam(Func<bool> meth);

        public abstract int GetAdapterHoleNum();

        public abstract void SetAdapterLenDifMes(List<AdapterLenDifMes> adapterLenDifMes);
     
    }

    [XmlInclude(typeof(MvotemAdapterParam))]
    public class AdapterParam
    {
        public string PortName { get; set; } = "COM1";
        public string BaudRate { get; set; } = "19200";

        public AdapterNumType AdapterNumType { get; set; } = AdapterNumType.ThreeHole;

        public List<int> HolePositions { get; private set; } = new List<int>();

        public List<AdapterLenDifMes> _AdapterLenDifs = new List<AdapterLenDifMes>();
    }

}
