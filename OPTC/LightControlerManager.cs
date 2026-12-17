using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPTC
{
    public class LightControlerManager
    {

        public List<OPTController> LightControls = new List<OPTController>();


        public bool Init(ref string mes)
        {
            bool isOPEN = true;
            foreach (OPTController item in LightControls)
            {
                if (!item.OpenLightC())
                {
                    mes += item.Name + "光控打开失败\r\n";
                    isOPEN = false;
                }
               
            }
            if (isOPEN)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool AddNewLightControl(string name, out OPTController oPTController,out string mes)
        {
            mes = "";
            oPTController = null;
            if (name == string.Empty)
            {
                mes += "光控名不能为空";
                return false;
            }
            if (LightControls.FirstOrDefault(s => s.Name == name) != null)
            {
                mes += "已有同名光控对象！";
                return false;
            }
            oPTController = new OPTController(name);
            LightControls.Add(oPTController);
            return true;
        }

        public bool RemoveLightControl(string name,out string mes)
        {
            mes = "";
            if (name == string.Empty)
            {
                mes += "光控名不能为空";
                return false;
            }
            OPTController oPTController = LightControls.FirstOrDefault(s => s.Name == name);
            if (oPTController!=null)
            {
                LightControls.Remove(oPTController);
                return true;
            }
            else
            {
                return false;
            }
         
        }

        public OPTController GetLightControl(string name)
        {
            return LightControls.FirstOrDefault(s => s.Name == name);
        }
        public OPTController GetLightControl(int index)
        {
            if (LightControls.Count>index)
            {
                return LightControls[index];
            }
            return null;
        }
        public List<OPTController> GetLightControl()
        {
            return LightControls;
        }

        public void RecipeChange(OPTController oPTController)
        {
            OPTController tabPage = LightControls.FirstOrDefault(s => s.Name == oPTController.Name);
            if (tabPage != null)
            {
                tabPage.lightGroupParams = oPTController.lightGroupParams;
            }
         
        }

    }
}
