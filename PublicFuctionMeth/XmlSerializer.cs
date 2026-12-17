using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace PublicFuctionMeth
{
    public class XmlSerializer<T>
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
          
                XmlSerializer xs = new XmlSerializer(typeof(T));
                using (FileStream fs = new FileStream(flieName, FileMode.Create))
                {
                    xs.Serialize(fs, obj);
                    fs.Close();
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
            T obj = default(T);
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
                MessageBox.Show("拷贝时出错，出错原因为：" + ex.ToString());
                return default(T);
            }
            return obj;
        }

        public static bool LoadTextNodeFromXml<T>(string filePath,out T obj,out string mes)
        {
            mes = "";
            obj = default(T);
            try
            {
                var serializer = new XmlSerializer(typeof(T));
                using (var reader = new StreamReader(filePath))
                {
                    obj = (T)serializer.Deserialize(reader);

                }
                return true;
            }
            catch (FileNotFoundException ex)
            {
                mes += $"文件未找到: " + ex.Message;
                return false;
            }
            catch (InvalidOperationException ex)
            {
                mes += $"文件未找到: " + ex.Message;
                return false;
            }
            return true;
        }
    }
}
