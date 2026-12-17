using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OutReportManager.ProbeFile
{
    public class RecipeCombineFileParam
    {
     
        public bool EnableRecipeParam  = false;




        [Category("1.来源档配置")]
        [DisplayName("Bin值附带前缀")]
        public bool BinWithSymbol { get; set; } = false;

    }
}
