using InspectionSystem.MatchMeths;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InspectionSystem
{
    public partial class FormSimpleMatchForm : Form
    {
        public FormSimpleMatchForm(string path , MatchMeths.MatchItem match, MatchClassType matchClassType)
        {
            InitializeComponent();
            globalMatch = match;
            ItemPath = path;
      
            globalMatchClassType = matchClassType;
            string[] values = Enum.GetNames(typeof(MatchClassType));
            cbx_matchClassType.DataSource = values;
            cbx_matchClassType.SelectedItem = matchClassType.ToString();
        }
        MatchMeths.MatchItem globalMatch;
        string ItemPath;
        /// <summary>
        /// 更新参数
        /// </summary>
        Action A_UpdateMatchParam;

        /// <summary>
        /// 更新定位类型改变
        /// </summary>
        public Action<MatchItem,MatchClassType> A_UpdateMatchClassType;

        MatchClassType globalMatchClassType;
        private void Save_Button_Click(object sender, EventArgs e)
        {
            if (A_UpdateMatchParam != null)
            {
                A_UpdateMatchParam();
            }
            globalMatch.SaveParam();

            if (A_UpdateMatchClassType!=null)
            {
                A_UpdateMatchClassType(globalMatch,globalMatchClassType);
            }
            MessageBox.Show("保存完成");
        }

        private void btn_configMatch_Click(object sender, EventArgs e)
        {
            ClearGBXForm();
            switch (globalMatchClassType)
            {
                case MatchClassType.常规定位:
                    {
                        if (!(globalMatch is MatchMeths.MatchMeth))
                        {
                            globalMatch.DisposeData();
                            globalMatch = new MatchMeths.MatchMeth(ItemPath,"定位1");
                        }
                        CreateModel createModel = new CreateModel( ItemPath, (MatchParam)globalMatch.GetMatchParam(), new BindingList<PublicFuctionMeth.ImageInfo>());
                        createModel.Dock = DockStyle.Fill;
                        createModel.TopLevel = false;
                        createModel.Show();
                        A_UpdateMatchParam += createModel.SaveParam;
                        gbx_matchParam.Text = globalMatch.Name;
                        gbx_matchParam.Controls.Add(createModel);
                    }
                    break;
                case MatchClassType.模糊定位:
                    {
                        if (!(globalMatch is MatchMeths.NCCMatchMeth))
                        {
                            globalMatch.DisposeData();
                            globalMatch = new MatchMeths.NCCMatchMeth(ItemPath,"定位");
                        }
                        FormCreateNCCModel createModel = new FormCreateNCCModel( ItemPath, (NCCMatchParam)globalMatch.GetMatchParam(), new BindingList<PublicFuctionMeth.ImageInfo>());
                        createModel.Dock = DockStyle.Fill;
                        createModel.Show();
                        A_UpdateMatchParam += createModel.SaveParam;
                        gbx_matchParam.Text = globalMatch.Name;
                        gbx_matchParam.Controls.Add(createModel);
                    }
                    break;
                default:
                    break;
            }

        }
        public void ClearGBXForm()
        {
            for (int i = 0; i < gbx_matchParam.Controls.Count; i++)
            {
                gbx_matchParam.Controls[i].Dispose();
            }
            gbx_matchParam.Controls.Clear();
            A_UpdateMatchParam = null;
        }
        private void cbx_matchClassType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_matchClassType.SelectedIndex != -1)
            {
                globalMatchClassType = (MatchClassType)Enum.Parse(typeof(MatchClassType), cbx_matchClassType.SelectedItem.ToString());
            }
        }
    }
}
