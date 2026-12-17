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

namespace Aligner
{
    public class CAlignerManage
    {


        public string FileName = "AlignerManageParam.xml";

        public string ParamFileDir = AppDomain.CurrentDomain.BaseDirectory + "Param\\";

        public string ParamFilePath;
        [XmlElement("Aligner")]
        public List<Aligner1> Aligners = new List<Aligner1>();

        public CAlignerManageParam cAlignerManageParam = new CAlignerManageParam();
        public bool Load()
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(CAlignerManage));
            ParamFilePath = ParamFileDir + FileName;
            if (File.Exists(ParamFilePath))
            {
                using (FileStream fs = new FileStream(ParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    CAlignerManage manager = xmlSerializer.Deserialize(fs) as CAlignerManage;
                    if (manager != null)
                    {
                        this.Aligners = manager.Aligners;
                        this.cAlignerManageParam = manager.cAlignerManageParam;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            else
            {
                return false;
            }
        }
        public bool Save()
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(CAlignerManage));
            if (!Directory.Exists(ParamFileDir))
            {
                // ParamFilePath = Directory.GetCurrentDirectory() + "\\AlignerManageParam.xml";
                Directory.CreateDirectory(ParamFileDir);
            }
            using (FileStream fs = new FileStream(ParamFilePath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                xmlSerializer.Serialize(fs, this);
                return true;
            }
        }
        public CAlignerManage() { }
        public Aligner1 GetAligner(int Index)
        {
            if (Aligners.Count > Index)
            {
                return Aligners[Index];
            }
            else
            {
                return null;
            }
        }
        public void AddAligner(AlignerType Type, string name)
        {
            Aligner1 baseAligner = null;

            switch (Type)
            {
                case AlignerType.HGAlgner:
                    {
                        baseAligner = new OldAligner(name);
                    }
                    break;
                case AlignerType.HansAlgner:
                    {
                        baseAligner = new HansAligner(name);
                    }
                    break;
                case AlignerType.GazerAligner:
                    {
                        baseAligner = new GazerAligner(name);
                    }
                    break;
                default:
                    break;
            }

            if (baseAligner != null)
            {
                Aligners.Add(baseAligner);
            }

        }


        public void RemoveAdapter(int index)
        {
            Aligners.RemoveAt(index);
        }


        public List<Aligner1> GetAligners()
        {
            return Aligners;
        }

        public void Init()
        {
            foreach (var item in Aligners)
            {
                item.Init();
            }
        }
        public bool SetParam(AlignerParam param, out string mes)
        {
            bool ret = true;
            mes = "";
            try
            {
                foreach (Aligner1 item in Aligners)
                {
                    if (!item.SetParam(param, out mes))
                    {
                        ret = false;
                    }

                }
            }
            catch (Exception )
            {
                ret = false;
            }
            return ret;
        }
        public bool SetInstance(object communicationTool)
        {
            bool ret = true;
            try
            {
                foreach (var item in Aligners)
                {
                    if (item is IAppendCommunicationTool)
                    {
                        ((IAppendCommunicationTool)item).SetCommunicationTool(communicationTool);
                    }
                }
            }
            catch (Exception )
            {
                ret = false;
            }
            return ret;
        }

        public bool Save(string path)
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(CAlignerManage));
            ParamFilePath = path;

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            using (FileStream fs = new FileStream(ParamFilePath + FileName, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                xmlSerializer.Serialize(fs, this);
                return true;
            }
        }

        //public void UpdateRecipeParam(AlignerParam alignParam)
        //{
        //    string mes;
        //    SetParam(alignParam, out mes);
        //}
        //public AlignerType GetAlignerType()
        //{
        //    AlignerType alignerType = AlignerType.HGAlgner;
        //    try
        //    {
        //        alignerType = m_AlignerType;
        //    }
        //    catch(Exception ex)
        //    {
        //    }
        //    return alignerType;
        //}
        //public bool InitObj(AlignerType type)
        //{
        //    bool ret = true;
        //    try
        //    {
        //        m_AlignerType = type;
        //        if (_Aligner == null)
        //        {
        //            switch (type)
        //            {
        //                case AlignerType.HGAlgner:
        //                    _Aligner = new OldAligner();
        //                    break;
        //                case AlignerType.HansAlgner:
        //                    _Aligner = new HansAligner();
        //                    break;
        //                case AlignerType.GazerAligner:
        //                    _Aligner = new GazerAligner();
        //                    break;
        //                default:
        //                    break;
        //            }
        //        }

        //    }
        //    catch(Exception ex)
        //    {
        //        ret = false;
        //    }
        //    return true;
        //}
        //public bool InitParam()
        //{
        //    bool ret = true;
        //    try
        //    {
        //        InitObj(m_AlignerType);
        //        if (_Aligner == null)
        //        {
        //            return false;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ret = false;
        //    }
        //    return ret;
        //}




        //public bool GoHome(ref string mes)
        //{
        //    if (_Aligner == null)
        //    {
        //        return false;
        //    }
        //    return _Aligner.GoHome(ref mes);
        //}
        //public bool Run()
        //{
        //    bool ret = true;
        //    try
        //    {
        //        if(_Aligner == null)
        //        {
        //            return false;
        //        }
        //        ret &= _Aligner.Run();
        //    }
        //    catch(Exception ex)
        //    {
        //        ret = false;
        //    }
        //    return ret;
        //}
        //public bool Run(string recipeName,AlignerParam param)
        //{
        //    bool ret = true;
        //    try
        //    {
        //        if (_Aligner == null)
        //        {
        //            return false;
        //        }
        //        ret &= _Aligner.Run(recipeName, param);
        //    }
        //    catch (Exception ex)
        //    {
        //        ret = false;
        //    }
        //    return ret;
        //}

        //public bool RestError()
        //{
        //    bool ret = true;
        //    try
        //    {
        //        if (_Aligner == null)
        //        {
        //            return false;
        //        }
        //        ret &= _Aligner.RestError();
        //    }
        //    catch (Exception ex)
        //    {
        //        ret = false;
        //    }
        //    return ret;
        //}
        //public bool GetWaferState()
        //{
        //    if (_Aligner == null) return false;
        //    return _Aligner.GetWaferState();
        //}
    }

    public class CAlignerManageParam
    {

    }
}
