using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using System.Drawing;

namespace PublicFuctionMeth
{
    public class ImageInfo
    {
        public ImageInfo(string name, string filePath, HObject image)
        {
            Name = name;
            FilePath = filePath;
            Image = image.Clone();
            HaveSave = true;
        }
        public ImageInfo(string name, string filePath, HObject image,Bitmap bimg)
        {
            Name = name;
            FilePath = filePath;
            Image = image.Clone();
            b_Image = (Bitmap)bimg.Clone();
        }
        public ImageInfo(string name, HObject image)
        {
            Name = name;
            Image = image.Clone();
        }
        public string Name { get; set; }
        public string FilePath { get; set; }
        public HObject Image { get; set; }
        public bool HaveSave { get; set; } = false;
        public Bitmap b_Image { get; set; } = null;



        public void SetPath(string path,bool isSave=false, string name = "")
        {
            FilePath = path;
            if (name != string.Empty)
            {
                Name = name;
            }
            HaveSave = isSave;
        }
        public string GetDirectory()
        {
            return FilePath.Substring(0, FilePath.LastIndexOf('\\') + 1);
        }
        public void Dispose()
        {
            if (Image!=null)
            {
                Image.Dispose();
            }
            if (b_Image!=null)
            {
                b_Image.Dispose();
            }
        }
    }
}
