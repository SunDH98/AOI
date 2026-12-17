using PublicFuctionMeth;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace OCRSystem
{
    public class OCRManager
    {
        public static string FileName = "OCRManager.xml";

        public static string ParamFileDir = AppDomain.CurrentDomain.BaseDirectory + "\\Param\\";

        public static string ParamFilePath;
        public static OCRManager Load()
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(OCRManager));
            ParamFilePath = ParamFileDir + FileName;
            if (File.Exists(ParamFilePath))
            {
                OCRManager helper = null;
                using (FileStream fs = new FileStream(ParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    helper = xmlSerializer.Deserialize(fs) as OCRManager;
                }
                return helper;
            }
            else
            {
                return new OCRManager();
            }
        }
        public bool Save()
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(OCRManager));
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
}
