using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecsGemSystem
{
    public class SecsControler
    {
        private SecsControler() { }

        static SecsControler instance;
        public static SecsControler Instance
        {
            get
            {
                if (instance == null)
                {

                }
                return instance;
            }
        }
        
        public void Load()
        {

        }

    }

    public class SecsControlParam
    {

    }
}
