using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace OCRSystem.Models
{
    public class OCRInspectItem
    {
        #region 硬件
        [XmlIgnore]
        public CameraFactory.CameraBase CameraBase = null;

        public CameraWorkOperator.CameraWorkOperator CameraWorkOperator = null;
        public OcrNS.Ocr m_OcrObj { set; get; } = new OcrNS.Ocr();
        #endregion
    }
}
