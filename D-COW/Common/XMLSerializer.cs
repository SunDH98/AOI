/**********************************************

      类 名 称:XMLSerializer
      命名空间:D_COW.Common
      创建时间:2021/4/30 16:04:04
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using InspectDataSummary;

namespace D_AOISystem
{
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

                //if (strFolder.Length > 0)
                //{
                //    if (File.Exists(flieName) == false)
                //    {
                //        File.Create(flieName);
                //        //Directory.CreateDirectory(strFolder);
                //    }
                //}
                //else
                //{
                //    return false;
                //    //strFolder = System.Windows.Forms.Application.StartupPath;
                //}
                XmlSerializer xs = new XmlSerializer(typeof(T));
                using (FileStream fs = new FileStream(flieName, FileMode.Create))
                {
                    xs.Serialize(fs, obj);
                    fs.Close ();
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("序列化保存时出错，出错原因为：" + ex.ToString());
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

                using (FileStream fs = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    obj = (T)xml.Deserialize(fs);
                    fs.Close();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("当前路径::" + fileName + "序列化读取时出错，出错原因为：" + ex.ToString());
                return default(T);
            }
            return obj;
        }

        public static T Clone(T target)
        {
            T obj = default (T);
            try
            {
                XmlSerializer xml = new XmlSerializer(typeof(T));
                using (MemoryStream ms = new MemoryStream())
                    {
                    xml.Serialize(ms, target);
                    ms.Seek(0, SeekOrigin.Begin);
                    obj = (T)xml.Deserialize(ms);
                    ms.Close();
                    }
                }
            catch (Exception ex)
            {
                MessageBox.Show ("拷贝时出错，出错原因为：" + ex.ToString ());
                return default (T);
            }
            return obj;
        }
    }
}
