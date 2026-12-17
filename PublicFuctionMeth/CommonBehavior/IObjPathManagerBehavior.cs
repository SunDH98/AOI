using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PublicFuctionMeth.CommonBehavior
{
    public interface IObjPathSettingBehavior
    {
        ObjPathSettingData GetPathSetting();

    }

    public class ObjPathSettingData
    {
        public string Name { get; set; }


        public List<PathDescrible> PathDescribles { get; set; } 

        public class PathDescrible
        {
            public string Text { get; set; }
            
            public string Path { get; set; }
        
        }
    }
}
