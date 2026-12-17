using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HalconDotNet;
//using HOperatorSet_EX;
using System.Windows.Forms;



namespace OcrNS
{
    [Serializable]
    class ImageTool
    {
        [NonSerialized]
        public HWindow hwin;
        [NonSerialized]
        public HObject image;
        [NonSerialized]
        public bool issetting = false;
        [NonSerialized]
        public Panel pannel;
        [NonSerialized]
        public UserControl con1;
        [NonSerialized]
        public List<ImageTool> temp;
     

        
     
       
        // [NonSerialized]
        //public string path = Application.StartupPath + @"\mode.shm";
  
        public virtual void draw()
        { }
        public virtual void redraw()
        { }
        public virtual void init()
        { }
        public virtual void method()
        { }
        public virtual void dispresult()
        { }
        public virtual void afterdraw()
        { }
        public virtual void recon()
        { }
        public virtual void StopCamera()
        { }
        public virtual void Train_ocr()
        { }
    }
 
}
