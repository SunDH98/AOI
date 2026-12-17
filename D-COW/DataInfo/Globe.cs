using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D_AOISystem
{
    public  enum AlignState
    {
        初始状态 = 0,
        是否寻边完成 = 1,
        是否存在料片 = 2,
    }
    public class Globe
    {
        public static bool isScanFinish = true;
        public static bool isAlignFinish = true;
        public static bool isOcrFinish = true;
        public static bool isScanerCodeFinish = true;
        public static bool isAllowAlign = false;
   
        public static bool isAutoProcessFinish = false;
        public static bool IsAutoProcessPause = false;
    }
}
