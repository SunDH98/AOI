using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace MotionCard
{
    [Serializable]
    public class MotionCardConfig 
    {
        public MotionCardConfig()
        {
            _axisParams = new List<AxisConfig>();
            _cardProfilePath = Path.Combine(Environment.CurrentDirectory, "cardparmeter.xml");
        }


        [CategoryAttribute("控制卡设置"), DisplayName("控制卡类型")]
        [Description("凌华、固高、安川,安川总线")]
        public MCardType Type { get; set; }
        

        public int timeout;
        [CategoryAttribute("控制卡设置"), DisplayName("超时")]
        public int Timeout { get { return timeout; } set { timeout = value; } }

        private string _cardProfilePath;
        [EditorAttribute(typeof(FilePathSelector),typeof(System.Drawing.Design.UITypeEditor))]
        [CategoryAttribute("控制卡设置"), DisplayName("配置文件")]
        public string CardProfilePath { get { return _cardProfilePath; } set { _cardProfilePath = value; } }

        [ReadOnly(true)]
        [CategoryAttribute("控制卡设置"), DisplayName("轴个数")]
        public int AxisCount { get { return _axisParams.Count; } }

        private List<AxisConfig> _axisParams;
        [Browsable(true)]
        [EditorBrowsable(EditorBrowsableState.Always)]
        [CategoryAttribute("Axis parameters"), DisplayName("轴数组")]
        [Description("Motors that connected to the motion card.")]
        public List<AxisConfig> AxisParams
        {
            get { return _axisParams; }
            set { _axisParams = value; }
        }

        //private int startStationIO;
        [CategoryAttribute("控制卡设置"), DisplayName("起始IO站号")]
        [Description("起始IO卡的站号")]
        public int StartStationIO { set; get; }

    }


    public class FilePathSelector : UITypeEditor
    {
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
        {
            return UITypeEditorEditStyle.Modal;
        }
        public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
        {
            var obj = provider.GetService(typeof(IWindowsFormsEditorService));
            if(obj!=null)
            {
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.AddExtension = false;
                if(dialog.ShowDialog().Equals(DialogResult.OK))
                {
                    return dialog.FileName;
                }
            }
            return value;
        }
    }

    public class XMLSerializer<T>
    {
        public static bool Save(T obj, string flieName)
        {
            string dir = Path.GetDirectoryName(flieName);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);
            try
            {
                if (flieName.Trim().Length == 0)
                    return false;
                string strFolder = Path.GetDirectoryName(flieName);

                if (strFolder.Length > 0)
                {
                    if (File.Exists(flieName) == false)
                    {
                        File.Create(flieName);
                        //Directory.CreateDirectory(strFolder);
                    }
                }
                else
                {
                    return false;
                    strFolder = System.Windows.Forms.Application.StartupPath;
                }
                XmlSerializer xs = new XmlSerializer(typeof(T));
                using (FileStream fs = new FileStream(flieName, FileMode.Create))
                {
                    xs.Serialize(fs, obj);
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static T Load(string fileName)
        {
            if (File.Exists(fileName) == false)
            {
                return default(T);
            }

            T obj = default(T);
            try
            {
                XmlSerializer xml = new XmlSerializer(typeof(T));
                using (FileStream fs = new FileStream(fileName, FileMode.Open))
                {
                    obj = (T)xml.Deserialize(fs);
                }
            }
            catch (Exception)
            {
                return default(T);
            }
            return obj;
        }
    }

}
