using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;

namespace InspectionSystem
{
    public partial class FormGetCryImg : Form
    {
        public FormGetCryImg(VisionInspectPlat plat,VisionInspectItem item, HObject img,int selectRow=-1,int selectColumn=-1)
        {
            InitializeComponent();

            foreach (var dietype in item.dieTypes)
            {
                cbx_dieTypes.Items.Add(dietype.DieTypeName);
            }
            globalPlat = plat;
            globalItem = item;

            HOperatorSet.GenEmptyObj(out DispRegion);
            HOperatorSet.GenEmptyObj(out MoveCryRectangle);

            hWindow_main.DispImage(img);

            plat.GetMatchModelLoca(item.inspectItemParam.FollowMatchName, out cryCenterRow, out cryCenterColumn, out cryCenterAngle);
            globalImage = img.Clone();
          

            HOperatorSet.GenRectangle1(out CryRectangle, 0, 0, item.inspectItemParam.CartImageHeight - 1, item.inspectItemParam.CartImageWidth - 1);
            if (selectColumn != -1 || selectRow != -1)
            {
                HObject tran;
                HOperatorSet.GenRectangle1(out tran, selectRow - item.inspectItemParam.CartImageHeight, selectColumn - item.inspectItemParam.CartImageWidth, selectRow + item.inspectItemParam.CartImageHeight, selectColumn + item.inspectItemParam.CartImageWidth);
                hWindow_main.DispObj(tran);
            }
          
        }



        VisionInspectPlat globalPlat;
        VisionInspectItem globalItem;
        VisionInspectDieType globalDieType;
        VisionInspectDie globalDie;

        HObject globalImage;
        HObject DispRegion;
        HObject CryRectangle;
        HObject MoveCryRectangle;

        HTuple hom2d = new HTuple();

        double cryCenterRow;
        double cryCenterColumn;
        double cryCenterAngle;

        int ClickCenterRow = 0;
        int ClickCenterColumn = 0;

        private void cbx_dieTypes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (globalItem != null && cbx_dieTypes.SelectedIndex != -1)
            {
                globalDie = null;
                cbx_dies.Items.Clear();
                cbx_dies.SelectedIndex = -1;
                globalDieType = globalItem.dieTypes[cbx_dieTypes.SelectedIndex];
 
                foreach (var item in globalDieType.Dies)
                {
                    cbx_dies.Items.Add(item.DieName);
                }

                DispRegion.Dispose();
                HOperatorSet.GenEmptyObj(out DispRegion);
            }

        }

        private void cbx_dies_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (globalDieType != null && cbx_dies.SelectedIndex != -1)
            {
                gbx_regions.Controls.Clear();
                globalDie = globalDieType.Dies[cbx_dies.SelectedIndex];

                int x = 10, y = 20, count = 0;

                foreach (var item in globalDie.regions)
                {
                    CheckBox cb_region = new CheckBox();
                    cb_region.Location = new Point(x, y + y * count);
                    cb_region.CheckedChanged += Cb_region_CheckedChanged;
                    cb_region.BackColor = item.regionParam.RegionColor;
                    cb_region.Text = item.RegionName;
                    gbx_regions.Controls.Add(cb_region);
                    count++;
                }
                DispRegion.Dispose();
                HOperatorSet.GenEmptyObj(out DispRegion);
            }
        }

        private void Cb_region_CheckedChanged(object sender, EventArgs e)
        {
            if (globalDie!=null)
            {
                CheckBox cbx_region = sender as CheckBox;
                CartoonRegion region = globalDie.GetRegionItem(cbx_region.Text);
                if (region==null)
                {
                    return;
                }
                if (cbx_region.Checked)
                {
                    HObject tran;
                    HOperatorSet.Union2(DispRegion, region.CartRegion, out tran);
                    DispRegion.Dispose();
                    DispRegion = tran;
                }
                else
                {
                    HObject tran;
                    HOperatorSet.Difference(DispRegion, region.CartRegion,out tran);
                    DispRegion.Dispose();
                    DispRegion = tran;
                }
            }
        }

        private void hWindow_main_SignalClick(object sender, HMouseEventArgs e)
        {
            try
            {
                ClickCenterRow = (int)e.Y;
                ClickCenterColumn = (int)e.X;
                MoveRectangle(ClickCenterRow, ClickCenterColumn);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }


        void MoveRectangle(int row,int column)
        {
            hom2d.Dispose();
            HOperatorSet.VectorAngleToRigid(cryCenterRow, cryCenterColumn, 0, row, column, 0, out hom2d);
            MoveCryRectangle.Dispose();
            HOperatorSet.AffineTransRegion(CryRectangle, out MoveCryRectangle, hom2d, "nearest_neighbor");
            hWindow_main.ClearROI();
            hWindow_main.DispObj(MoveCryRectangle);
        }

        private void RightMove_Click(object sender, EventArgs e)
        {
            ClickCenterColumn += (int)nud_moveDistance.Value;
            MoveRectangle(ClickCenterRow, ClickCenterColumn);
        }

        private void FowardMove_Click(object sender, EventArgs e)
        {
            ClickCenterRow -= (int)nud_moveDistance.Value;
            MoveRectangle(ClickCenterRow, ClickCenterColumn);
        }

        private void LeftMove_Click(object sender, EventArgs e)
        {
            ClickCenterColumn -= (int)nud_moveDistance.Value;
            MoveRectangle(ClickCenterRow, ClickCenterColumn);
        }

        private void BackMove_Click(object sender, EventArgs e)
        {
            ClickCenterRow += (int)nud_moveDistance.Value;
            MoveRectangle(ClickCenterRow, ClickCenterColumn);

        }

        private void btn_showArea_Click(object sender, EventArgs e)
        {
            HObject tran;
            HOperatorSet.AffineTransRegion(DispRegion, out tran, hom2d, "nearest_neighbor");
            hWindow_main.DispObj(tran);
        }

        private void btn_createMatch_Click(object sender, EventArgs e)
        {
            BindingList<PublicFuctionMeth.ImageInfo> ImageInfos = new BindingList<PublicFuctionMeth.ImageInfo>();
            HObject tran;
            HOperatorSet.ReduceDomain(globalImage, MoveCryRectangle, out tran);
            HObject tran1;
            HOperatorSet.CropDomain(tran, out tran1);
            ImageInfos.Add(new PublicFuctionMeth.ImageInfo("newOne", tran1));

            FormModelMatchManager mFormModelMatchManager = new InspectionSystem.FormModelMatchManager(globalPlat, ImageInfos);
            mFormModelMatchManager.ShowDialog();
        }
    }
}
