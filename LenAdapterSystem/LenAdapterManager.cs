using LenAdapterSystem.Adapters;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace LenAdapterSystem
{
    public class LenAdapterManager
    {
        public static string FileName  = "LenAdapterManagerParam.xml";

        public static string ParamFileDir  = AppDomain.CurrentDomain.BaseDirectory + "\\Param\\";

        public static string ParamFilePath;

        private LenAdapterManager() { }
        static LenAdapterManager instance;
        public static LenAdapterManager Instance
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


        [XmlElement("Adapter")]
        public List<BaseAdapter> Adapters=new List<BaseAdapter>();
        public LenAdapterManagerParam Param = new LenAdapterManagerParam();
    

        public static LenAdapterManager Load()
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(LenAdapterManager));
            ParamFilePath = ParamFileDir + FileName;
            if (File.Exists(ParamFilePath))
            {
                using (FileStream fs = new FileStream(ParamFilePath, FileMode.Open,FileAccess.Read,FileShare.Read))
                {
                    LenAdapterManager manager = xmlSerializer.Deserialize(fs) as LenAdapterManager;
                    if (manager != null)
                    {
                        foreach (BaseAdapter item in manager.Adapters)
                        {
                            item.RegisterSaveParam(manager.Save);
                        }
                        foreach (BaseAdapter item in manager.Adapters)
                        {
                            item.Init();
                        }
                        return manager;
                    }
                    else
                    {
                        return manager =new LenAdapterManager();
                    }
                }
            }
            else
            {
                return new LenAdapterManager();
            }
        }
        public bool Save()
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(LenAdapterManager));
            if (!Directory.Exists(ParamFileDir))
            {
                Directory.CreateDirectory(ParamFileDir);
            }
            using (FileStream fs = new FileStream(ParamFilePath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                xmlSerializer.Serialize(fs, this);
                return true;
            }
        }

        public BaseAdapter GetAdapters(int Index)
        {
            if (Adapters.Count>Index)
            {
                return Adapters[Index];
            }
            else
            {
                return null;
            }
        }
        public void AddAdapter(Enums.AdapterType adapterType,string name)
        {
            BaseAdapter baseAdapter = null;
            switch (adapterType)
            {
                case Enums.AdapterType.MvotemAdapter:
                    baseAdapter = new MvotemAdapter(name, Enums.AdapterType.MvotemAdapter,Save);
                    break;
                default:
                    break;
            }
            if (baseAdapter!=null)
            {
                Adapters.Add(baseAdapter);
            }
        
        }


        public void RemoveAdapter(int index)
        {
            Adapters.RemoveAt(index);
        }


        public List<BaseAdapter> GetAdapters()
        {
            return Adapters;
        }
    }


    public class LenAdapterManagerParam
    {

    }
}
