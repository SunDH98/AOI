using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CameraFactory;
using System.Threading;
using OPTC;
using HalconDotNet;
using MotionCard;
using DataStructure;
using InspectDataSummary;
using WaferDisp;
using RecipeLibrary;
using System.ComponentModel;
using System.Xml.Serialization;
using System.IO;
using DataStructureBase;
using SubInspectStation.Param;
using SubInspectStation.Enums;
using System.Runtime.InteropServices.WindowsRuntime;

namespace SubInspectStation
{
    public class SubStationHelper
    {
        public static string FileName = "SubStationHelperParam.xml";

        public static string ParamFileDir = AppDomain.CurrentDomain.BaseDirectory + "\\Param\\";

        public static string ParamFilePath;

        private SubStationHelper() { }
        static SubStationHelper instance;
        public  static SubStationHelper Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = Load();
                }
                return instance;
            }

        }

        [XmlIgnore]
        public bool IsInit { get; set; } = false;

        [XmlIgnore]
        Models.DevicesCol _DevicesCol;

        [XmlIgnore]
        public string RecipeDir { get; set; }
        [XmlIgnore]
        public string RecipeName { get; set; }

        /// <summary>
        /// 工作台
        /// </summary>
        public List<Station.Station> Stations = new List<Station.Station>();

        public SubStationHelperParam HelperParam = new SubStationHelperParam();

     
        
        public bool Init(Models.DevicesCol devicesCol)
        {
            _DevicesCol = devicesCol;
            foreach (var item in Stations)
            {
                item.SetDeviceCol(_DevicesCol);
            }

            IsInit = true;
            return true;
        }
        public void SetWorkParam(string filePath,string recipe)
        {
            RecipeDir = filePath;
            RecipeName = recipe;
            foreach (Station.Station item in Stations)
            {
                item.SetWorkParam(filePath, recipe);
            }
        }
        public bool AddStation(StationType type,string name)
        {
            Station.Station station = null;
            switch (type)
            {
                case StationType.定位量测:
                    station = new Station.MeasureStation(name);
                    break;
                case StationType.直接量测:
                    station = new Station.DirectMeasureStation(name);
                    break;
                case StationType.复检回拍:
                    station = new Station.ReviewStation(name);
                    break;
                default:
                    break;
            }
            if (station != null)
            {
                station.SetDeviceCol(_DevicesCol);
                station._StationParam.MainWorkAxisRow = _DevicesCol.mCard.CenterPointAixs0;
                station._StationParam.MainWorkAxisCol = _DevicesCol.mCard.CenterPointAixs1;
            }
            station.SetWorkParam(RecipeDir, RecipeName);
            Stations.Add(station);
            return true;
        }
        public bool RemoveStation(int index)
        {
            if (Stations.Count>index)
            {
                Stations.RemoveAt(index);
            }
            return true;
        }
        public Models.DevicesCol GetDevicesCol()
        {
            return _DevicesCol;
        }
        public bool GetStation(int  index,out Station.Station station)
        {
           
            if (Stations.Count>index)
            {
                station = Stations[index];
                return true;
            }
            else
            {
                station = null;
                return false;
            }
        }

        public static SubStationHelper Load()
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(SubStationHelper));
            ParamFilePath = ParamFileDir + FileName;
            if (File.Exists(ParamFilePath))
            {
                SubStationHelper helper = null;
                using (FileStream fs = new FileStream(ParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                     helper = xmlSerializer.Deserialize(fs) as SubStationHelper;
                }
               return helper;
            }
            else
            {
                return new SubStationHelper();
            }
        }
        public bool Save()
        {

            XmlSerializer xmlSerializer = new XmlSerializer(typeof(SubStationHelper));
            if (!Directory.Exists(ParamFileDir))
            {
                Directory.CreateDirectory(ParamFileDir);
            }
            using (FileStream fs = new FileStream(ParamFilePath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                xmlSerializer.Serialize(fs, this);
               
            }

            return true;
        }

    }
   

    public class SubStationHelperParam
    {
        public string RecipeParamPath { get; set; }
        public string ResultImagePath { get; set; }



    }
}
