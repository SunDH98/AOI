using InspectDataSummary;
using SubInspectStation.Param;
using SubInspectStation.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace SubInspectStation.Station
{
    [XmlInclude(typeof(DirectMeasureStation))]
    [XmlInclude(typeof(MeasureStation))]
    [XmlInclude(typeof(ReviewStation))]
    public abstract class Station
    {
        public Station() { }
        public Station(string name)
        {
            Name= name; 
        }
        public string Name { get; set; }

        public Enums.StationType Type { get; set; }
        [XmlIgnore]
        protected Models.DevicesCol _DevicesCol;
        [XmlIgnore]
        public AutoFocusSystem.Focuser Focuser = new AutoFocusSystem.Focuser();
        [XmlIgnore]
        public StationSystemParam _StationSystemParam = new StationSystemParam();
        public StationParam _StationParam { get; set; } = new StationParam();
     
        public abstract void SetDeviceCol(Models.DevicesCol DeviceCol);
        public abstract Models.DevicesCol GetDeviceCol();

        public abstract bool Run(WaferStatue waferStatue, WorkerParam workParam,Models.RunProcessData runProcessData, out WorkedResult resultdata,out string mes);

        public abstract WorkerParam GetWorkParam();

        public abstract UserControl GetStationForm();

        public abstract WorkerParam LoadWorkParam(string paramDir, string recipeName);

        public abstract void SetWorkParam(string paramDir, string recipeName);

        public bool MoveToLocation(double row, double col, double focus, out string mes)
        {
            mes = "";
            if (_DevicesCol != null)
            {
                _DevicesCol.mCard._Card.MoveAxisToAbsolute(_StationParam.RowAxisIndex, row, _StationParam.RowVel);
                _DevicesCol.mCard._Card.MoveAxisToAbsolute(_StationParam.ColAxisIndex, col, _StationParam.ColVel);
                _DevicesCol.mCard._Card.MoveAxisToAbsolute(_StationParam.FocusAxisIndex, focus, _StationParam.FocusVel);

                _DevicesCol.mCard._Card.WaitAllAxisStop(20000);
                Thread.Sleep(100);
                if (!_DevicesCol.mCard.CheckPosition(new int[] { _StationParam.RowAxisIndex, _StationParam.ColAxisIndex, _StationParam.FocusAxisIndex }, new double[] { row, col , focus }, ref mes))
                {
                    mes += ("未到达指定位置，请检查驱动器是否报警" + mes);
                    return false;
                }
            }

            return true;
        }

        public override string ToString()
        {
            return Name + "||" + Type.ToString();
        }

    }
    
}
