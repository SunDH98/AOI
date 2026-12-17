using HalconDotNet;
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
    public partial class FormModelMatchManager : Form
    {

        public FormModelMatchManager(VisionInspectPlat inspectPlat)
        {
            InitializeComponent();
            this.globalInspectPlat = inspectPlat;

            string[] values = Enum.GetNames(typeof(MatchClassType));
            cbx_matchClassType.DataSource = values;
            LoadParam();
        }

        public FormModelMatchManager(VisionInspectPlat inspectPlat, BindingList<PublicFuctionMeth.ImageInfo> imageInfos, BindingList<PublicFuctionMeth.ImageInfo> cryReduceInfo)
        {
            InitializeComponent();
            this.globalInspectPlat = inspectPlat;

        
            CryReduceInfo = cryReduceInfo;
            ImageInfos = imageInfos;
            string[] values = Enum.GetNames(typeof(MatchClassType));
            cbx_matchClassType.DataSource = values;
            LoadParam();
        }


        public FormModelMatchManager(VisionInspectPlat inspectPlat, BindingList<PublicFuctionMeth.ImageInfo> cryReduceInfo)
        {
            InitializeComponent();
            this.globalInspectPlat = inspectPlat;

        
            CryReduceInfo = cryReduceInfo;
            string[] values = Enum.GetNames(typeof(MatchClassType));
            cbx_matchClassType.DataSource = values;
            LoadParam();
        }

        BindingList<PublicFuctionMeth.ImageInfo> ImageInfos = new BindingList<PublicFuctionMeth.ImageInfo>();
        BindingList<PublicFuctionMeth.ImageInfo> CryReduceInfo = new BindingList<PublicFuctionMeth.ImageInfo>();
        VisionInspectPlat globalInspectPlat;
     
        /// <summary>
        /// 更新参数
        /// </summary>
        Action A_UpdateMatchParam;

        private bool FinishWork { get; set; } = false;
        public bool GetWorkState()
        {
            return FinishWork;
        }
        public void ResetWorkState()
        {
            FinishWork = false;
        }
        void LoadParam()
        {
            
                lbx_MatchItems.Items.Clear();
                foreach (MatchItem item in globalInspectPlat.globalMatchMeths)
                {
                    lbx_MatchItems.Items.Add(item.Name);
                }
            
            ClearGBXForm();
        }



        private void FormModelMatchManager_Load(object sender, EventArgs e)
        {
         
        }

     

        private void btn_addSubMatch_Click(object sender, EventArgs e)
        {
            if (globalInspectPlat!=null)
            {
                if (txt_matchName.Text.Trim() != string.Empty && cbx_matchClassType.SelectedIndex != -1)
                {
                    if (globalInspectPlat.globalMatchMeths.FirstOrDefault(s => s.GetMatchParam().Color == btn_selectColor.BackColor.ToArgb())!=null)
                    {
                        MessageBox.Show("存在相同颜色的定位项,修改颜色后在继续");
                        return;
                    }
                    if (globalInspectPlat.globalMatchMeths.FirstOrDefault(s => s.Name == txt_matchName.Text.Trim()) != null)
                    {
                        MessageBox.Show("存在相同名称的定位项,修改名称后在继续");
                        return;
                    }

                    if (DialogResult.Yes == MessageBox.Show("是否添加新定位项:" + txt_matchName.Text.Trim() + "||" + cbx_matchClassType.SelectedItem.ToString(), "提示", MessageBoxButtons.YesNo))
                    {
                        MatchMeths.MatchItem matchItem = null;
                        MatchClassType matchClassType = (MatchClassType)Enum.Parse(typeof(MatchClassType), cbx_matchClassType.SelectedItem.ToString());

                        switch (matchClassType)
                        {
                            case MatchClassType.常规定位:
                                {
                                    matchItem = new MatchMeths.MatchMeth(globalInspectPlat.InspectPlatPath, txt_matchName.Text.Trim());
                                }
                                break;
                            case MatchClassType.模糊定位:
                                {
                                    matchItem = new MatchMeths.NCCMatchMeth(globalInspectPlat.InspectPlatPath, txt_matchName.Text.Trim());
                                }
                                break;
                            default:
                                break;
                        }
                        matchItem.GetMatchParam().Color = btn_selectColor.BackColor.ToArgb();
                        globalInspectPlat.inspectPlatParam.GlobalMatchs.Add(txt_matchName.Text.Trim());
                        globalInspectPlat.inspectPlatParam.GlobalMatchTypes.Add(matchClassType);
                        globalInspectPlat.globalMatchMeths.Add(matchItem);
                        lbx_MatchItems.Items.Add(txt_matchName.Text.Trim());

                    }
                }
                else
                {
                    MessageBox.Show("请输入定位模板名称");
                }
            }
            else
            {
                MessageBox.Show("未选择检测项");
            }

        }

        private void btn_delete_Click(object sender, EventArgs e)
        {

            if (lbx_MatchItems.SelectedIndex != -1)
            {
                if (DialogResult.Yes == MessageBox.Show("是否删除定位模板:" + lbx_MatchItems.SelectedItem.ToString(), "Tips", MessageBoxButtons.YesNo))
                {
                    MatchItem matchItem = globalInspectPlat.globalMatchMeths[lbx_MatchItems.SelectedIndex];


                    globalInspectPlat.inspectPlatParam.GlobalMatchs.RemoveAt(lbx_MatchItems.SelectedIndex);
                    globalInspectPlat.inspectPlatParam.GlobalMatchTypes.RemoveAt(lbx_MatchItems.SelectedIndex);

                    globalInspectPlat.globalMatchMeths.Remove(matchItem);

                    matchItem.DisposeData();
                    matchItem = null;
                    lbx_MatchItems.Items.Remove(lbx_MatchItems.SelectedItem.ToString());
                    
                    ClearGBXForm();
                }
            }

        }

        private void btn_testModel_Click(object sender, EventArgs e)
        {
            if (globalInspectPlat != null)
            {
                VisionInspectPlat plat = new VisionInspectPlat(globalInspectPlat.InspectPlatBasePath, globalInspectPlat.InspectPlatName, InspectPlatType.正检);
                string mes;
                if (!plat.IsInitFinish(out mes))
                {
                    MessageBox.Show(mes);
                }
                PlayBackTest pl1 = null;
                if (ImageInfos.Count > 0)
                {
                    pl1 = new PlayBackTest(plat, ImageInfos, null);
                }
                else
                {
                    pl1 = new PlayBackTest(plat);
                }
                pl1.ShowDialog();

                pl1.Dispose();
            }
        }

        private void Save_Button_Click(object sender, EventArgs e)
        {
            if (A_UpdateMatchParam != null)
            {
                A_UpdateMatchParam();
            }
            if (lbx_MatchItems.SelectedIndex!=-1)
            {
                globalInspectPlat.inspectPlatParam.CryImgWidth = globalInspectPlat.globalMatchMeths[lbx_MatchItems.SelectedIndex].GetMatchParam().CryWidth;
                globalInspectPlat.inspectPlatParam.CryImgHeight = globalInspectPlat.globalMatchMeths[lbx_MatchItems.SelectedIndex].GetMatchParam().CryHeight;
            }

            globalInspectPlat.SaveParam();
            FinishWork = true;
            MessageBox.Show("保存完成");
       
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

        private void lbx_subMatch_MouseDoubleClick(object sender, MouseEventArgs e)
        {

            if (lbx_MatchItems.SelectedIndex != -1)
            {
                ClearGBXForm();

                MatchItem matchItem = globalInspectPlat.globalMatchMeths.FirstOrDefault(s => s.Name.Equals(lbx_MatchItems.SelectedItem.ToString()));
                if (matchItem != null)
                {
                    switch (matchItem.mMatchClassType)
                    {
                        case MatchClassType.常规定位:
                            {
                                cbx_matchClassType.SelectedItem = MatchClassType.常规定位.ToString();
                                CreateModel createModel = new CreateModel(matchItem.matchParamDir, (MatchParam)matchItem.GetMatchParam(), CryReduceInfo);
                                createModel.Dock = DockStyle.Fill;
                                createModel.TopLevel = false;
                                createModel.Show();
                                A_UpdateMatchParam += createModel.SaveParam;
                                gbx_matchParam.Text = matchItem.Name;
                                gbx_matchParam.Controls.Add(createModel);
                            }
                            break;
                        case MatchClassType.模糊定位:
                            {
                                cbx_matchClassType.SelectedItem = MatchClassType.模糊定位.ToString();
                                FormCreateNCCModel createModel = new FormCreateNCCModel(matchItem.matchParamDir, matchItem.GetMatchParam(), CryReduceInfo);
                                createModel.Dock = DockStyle.Fill;
                                createModel.Show();
                                A_UpdateMatchParam += createModel.SaveParam;
                                gbx_matchParam.Text = matchItem.Name;
                                gbx_matchParam.Controls.Add(createModel);
                            }
                            break;
                        default:
                            break;
                    }


                }
            }
        }

        private void btn_selectColor_Click(object sender, EventArgs e)
        {
            ColorDialog ColorForm = new ColorDialog();
            if (ColorForm.ShowDialog() == DialogResult.OK)
            {
                Color GetColor = ColorForm.Color;
                //GetColor就是用户选择的颜色，接下来就可以使用该颜色了
                btn_selectColor.BackColor = GetColor;
            }
        }

        private void lbx_subMatch_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index != -1)
            {

                if (globalInspectPlat.globalMatchMeths.Count > e.Index)
                {
                    MatchItem cartoonRegion = globalInspectPlat.globalMatchMeths[e.Index];
                    if (cartoonRegion != null)
                    {
                        e.DrawBackground();
                        e.DrawFocusRectangle();
                        e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(cartoonRegion.GetMatchParam().Color)), e.Bounds);//绘制背景
                        e.Graphics.DrawString(cartoonRegion.Name, e.Font, new SolidBrush(e.ForeColor), e.Bounds);//绘制文字
                    }
                }

            }
        }
  
    }
}
