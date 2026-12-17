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
using System.IO;
using DataStructure;

namespace InspectionSystem
{
    public partial class FormGoldenDie : Form
    {

        public FormGoldenDie(VisionInspectPlat plat, List<HObject> img)
        {
            InitializeComponent();
            globeInspectPlat = plat;
            foreach (HObject item in img)
            {
                DispImages.Add(item.Clone());
            }
            Init();
        }
        public FormGoldenDie(VisionInspectPlat plat, List<ChipInfo> chips)
        {
            InitializeComponent();
            globeInspectPlat = plat;
            waferList = chips;
            Init();
        }
        VisionInspectPlat globeInspectPlat;
        VisionInspectItem globeInspectItem;
        VariationModelMeth VariationModel;
        VaritionModelParam VariationParam;

        //BindingList<PublicFuctionMeth.ImageInfo> DispImages = new BindingList<PublicFuctionMeth.ImageInfo>();
        BindingList<PublicFuctionMeth.ImageInfo> newModelImage = new BindingList<PublicFuctionMeth.ImageInfo>();
        List<ChipInfo> waferList = new List<ChipInfo>();

        HObject ModelMatchImg = new HObject();
        HObject TranImgDie = new HObject();
        HObject ModelMeadImage = new HObject();
        HObject ModelVarImage = new HObject();



        public int DispIndex { get; set; } = -1;
        HObject DispImage = new HObject();
        List<HObject> DispImages = new List<HObject>();

        HTuple hv_VariationModelID;
        HTuple hv_VariationWidth = new HTuple();
        HTuple hv_VariationHeight = new HTuple();
        HTuple isEqual = new HTuple();

        HObject cryImage = new HObject();
        HObject FontArea = new HObject();
        HObject BackArea = new HObject();
        HObject emptyRegion = new HObject();

        private void Init()
        {
            cbx_inspectItem.Items.Clear();
            foreach (VisionInspectItem item in globeInspectPlat.InspectItems)
            {
                if (item.inspectItemParam.UseToInspect)
                {
                    cbx_inspectItem.Items.Add(item.InspectItemName);
                }
            }

            string[] strs = Enum.GetNames(typeof(ImageType));
            cbx_imgType.DataSource = strs;



            //lbx_imageList.DataSource = DispImages;
            //lbx_imageList.DisplayMember = "Name";

            lbx_dieLists.DataSource = newModelImage;
            lbx_dieLists.DisplayMember = "Name";

            HOperatorSet.GenEmptyObj(out TranImgDie);
            HOperatorSet.GenEmptyObj(out ModelMeadImage);
            HOperatorSet.GenEmptyObj(out ModelVarImage);
            HOperatorSet.GenEmptyObj(out ModelMatchImg);

            HOperatorSet.GenEmptyObj(out FontArea);
            HOperatorSet.GenEmptyObj(out BackArea);
            HOperatorSet.GenEmptyObj(out emptyRegion);

            imageList1.ImageSize = new Size(250, 250);


            wfg_waferMap.SelectedChipChanged += WaferDetailShow;
            WaferDisp.MapFormatSetting mapSet = new WaferDisp.MapFormatSetting();
            mapSet.IsContainColor = true;
            mapSet.IsCompressed = true;
            wfg_waferMap.SetMapConfig(mapSet);

            List<DataStructureBase.ChipInfoBase> baseChip = new List<DataStructureBase.ChipInfoBase>();
            foreach (ChipInfo item in waferList)
            {
                baseChip.Add(item);
            }
            wfg_waferMap.UpdateMap(baseChip);
        }
        void LoadParam()
        {

        }

        public void WaferDetailShow(DataStructureBase.TwoDIndex dIndex)
        {
            if (waferList.Count < 1 && globeInspectItem != null)
            {
                return;
            }
            if (VariationModel != null)
            {
                //获取晶粒信息
                ChipInfo chip = waferList.Find(s => s.m_waferrow == dIndex.row && s.m_wafercol == dIndex.col);
                if (chip == null)
                {
                    MessageBox.Show("未找到晶粒:" + dIndex.row + "|" + dIndex.col);
                    return;
                }


                int lightIndex = Convert.ToInt32(nud_lightIndex.Value);
                if (chip != null && File.Exists(chip.ImagePath))
                {
                    string imgdir = chip.ImagePath.Substring(0, chip.ImagePath.LastIndexOf("\\"));
                    string fileName = chip.ImagePath.Substring(chip.ImagePath.LastIndexOf("\\"));
                    string fileFix = fileName.Substring(fileName.LastIndexOf("."));
                    string filePath = imgdir + "\\" + chip.m_RowIndex.ToString() + "_" + chip.m_ColIndex.ToString() + "_" + 0 + "_" + lightIndex + fileFix;

                    if (fileFix != ".raw")
                    {
                        DispImage.Dispose();
                        HOperatorSet.ReadImage(out DispImage, filePath);
                    }
                    else
                    {
                        byte[] bytes = null;
                        int nLength = 0;
                        string errMsg = string.Empty;
                        bool isImageByteOK = ImageConvertCenter.ImageConvertHelper.Instance.ReadBytes(ref bytes, ref nLength, filePath, out errMsg);
                        if (!isImageByteOK)
                        {
                            MessageBox.Show("读取图像失败::" + errMsg);
                            return;
                        }
                        int width = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgWidth;
                        int height = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgHeight;
                        DispImage.Dispose();
                        isImageByteOK = ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(0, bytes, width, height, out DispImage, out errMsg);
                        if (!isImageByteOK)
                        {
                            MessageBox.Show("图像转码异常::" + errMsg);
                            return;
                        }

                    }
                    double row = chip.m_row_Image;
                    double col = chip.m_col_Image;
                    double angle = chip.AngleValue;

                    double matchLocaRow, matchLocalCol, matchLocalAngle;
                    globeInspectPlat.GetMatchModelLoca(globeInspectItem.inspectItemParam.FollowMatchName, out matchLocaRow, out matchLocalCol, out matchLocalAngle);
                    HTuple hv_HomMat;
                    HOperatorSet.VectorAngleToRigid(row, col, angle, matchLocaRow, matchLocalCol, matchLocalAngle, out hv_HomMat);
                    cryImage.Dispose();
                    VariationModel.GetVariationImage(DispImage, hv_HomMat, out cryImage);
                    wfg_waferMap.DisplayCellImage(cryImage, null);
                }
                else
                {
                    MessageBox.Show("图像文件不存在::" + chip.ImagePath);
                    return;
                }
            }
        }

        #region 设置模板区域方法
        private void FormGoldenDie_Load(object sender, EventArgs e)
        {


        }
        private void cbx_inspectItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_inspectItem.SelectedIndex != -1)
            {
                globeInspectItem = globeInspectPlat.InspectItems[cbx_inspectItem.SelectedIndex];


                lbx_variationModels.Items.Clear();
                foreach (string item in globeInspectItem.inspectItemParam.VariationModelNames)
                {
                    lbx_variationModels.Items.Add(item);
                }
                foreach (var item in newModelImage)
                {
                    item.Dispose();
                }
                newModelImage.Clear();
                imglsv_image.Items.Clear();


            }
        }

        #endregion
        #region 定位获取
        HTuple DieWidth;
        HTuple DieHeight;

        MatchMeths.MatchResultCol globalMatchResultCol;

        private void btn_mach_Click(object sender, EventArgs e)
        {
            HTuple num = 1;
            if (globeInspectItem == null)
            {
                MessageBox.Show("请选择检测项");
                return;
            }

            if (num > 0)
            {
                DieWidth = globeInspectItem.inspectItemParam.CartImageWidth;
                DieHeight = globeInspectItem.inspectItemParam.CartImageHeight;

                globalMatchResultCol?.DisposeData();
                globalMatchResultCol = new MatchMeths.MatchResultCol();
                string matchMes;
                if (DispImages.Count == globeInspectPlat.GetInspectItemCount())
                {
                    globeInspectPlat.StartMatch(DispImages, out globalMatchResultCol, out matchMes);
                }
                else
                {
                    globeInspectPlat.StartSingleImgMatch(DispImage, out globalMatchResultCol, out matchMes, globeInspectItem.inspectItemParam.FollowMatchName);
                }

                hw_matchTestView.ClearROI();
                CryMatchPoint cryMatchPoint;
                HTuple mat2d = new HTuple(), tranMat2d = new HTuple(), classType = new HTuple();
                HObject modelRegion = new HObject(), cryRegion = new HObject();
                int color;
                foreach (CryInspectPoint item in globalMatchResultCol.CryInspectPoints)
                {
                    cryMatchPoint = item.GetSelectMatchData(globeInspectItem.inspectItemParam.FollowMatchName);
                    mat2d.Dispose();
                    HOperatorSet.HomMat2dIdentity(out mat2d);
                    tranMat2d.Dispose();
                    HOperatorSet.HomMat2dRotate(mat2d, cryMatchPoint.Angle, 0, 0, out tranMat2d);
                    mat2d.Dispose();
                    HOperatorSet.HomMat2dTranslate(tranMat2d, cryMatchPoint.Row, cryMatchPoint.Col, out mat2d);
                    modelRegion.Dispose();
                    modelRegion = globeInspectPlat.GetMatchShapeModelContour(cryMatchPoint.Name, out color);
                    classType.Dispose();
                    HOperatorSet.GetObjClass(modelRegion, out classType);

                    if (classType == "region")
                    {
                        cryRegion.Dispose();
                        HOperatorSet.AffineTransRegion(modelRegion, out cryRegion, mat2d, "nearest_neighbor");
                    }
                    else
                    {
                        cryRegion.Dispose();
                        HOperatorSet.AffineTransContourXld(modelRegion, out cryRegion, mat2d);
                    }
                    hw_matchTestView.DispObj(cryRegion, Color.FromArgb(color));
                    hw_matchTestView.DispText(cryMatchPoint.Name, "image", "red", cryMatchPoint.Row, cryMatchPoint.Col, 10, "mono", "true", "false");

                }

            }
        }
        private void btn_getCry_Click(object sender, EventArgs e)
        {

            if (globalMatchResultCol != null && globalMatchResultCol.CryInspectPoints.Count > 0 && globeInspectItem != null)
            {

                HTuple hv_HomMat = new HTuple();

                HObject ModelImage = new HObject();
                HTuple deg = new HTuple();
                int num = 0;
                CryMatchPoint cryMatchPoint;
                foreach (var item in globalMatchResultCol.CryInspectPoints)
                {
                    cryMatchPoint = item.GetSelectMatchData(globeInspectItem.inspectItemParam.FollowMatchName);


                    hv_HomMat.Dispose();
                    HOperatorSet.VectorAngleToRigid(cryMatchPoint.Row, cryMatchPoint.Col, cryMatchPoint.Angle, cryMatchPoint.ModelLocalRow, cryMatchPoint.ModelLocalCol, cryMatchPoint.ModelLocalAngle, out hv_HomMat);

                    ModelImage.Dispose();
                    HOperatorSet.AffineTransImageSize(DispImage, out ModelImage, hv_HomMat, "constant", globeInspectItem.inspectItemParam.CartImageWidth, globeInspectItem.inspectItemParam.CartImageHeight);

                    HOperatorSet.GetImageSize(ModelImage, out hv_VariationWidth, out hv_VariationHeight);

                    string imgPath = "D:\\GoldenDieImage\\" + globeInspectPlat.InspectPlatName + "\\" + globeInspectItem.InspectItemName + "\\" + VariationModel.ModelName + "\\";
                    if (!Directory.Exists(imgPath))
                    {
                        Directory.CreateDirectory(imgPath);
                    }
                    string name = DateTime.Now.ToString("yyyyMMddHHmmss") + num + ".bmp";

                    HOperatorSet.WriteImage(ModelImage, "bmp", 0, imgPath + name);


                    ImageListViewDemo.ImageListViewItem viewItem = new ImageListViewDemo.ImageListViewItem(imgPath + name);
                    //viewItem.Text = Path.GetFileNameWithoutExtension(name);
                    imglsv_image.Items.Add(viewItem);
                    newModelImage.Add(new PublicFuctionMeth.ImageInfo(name, "", ModelImage));
                    num++;
                }

                hv_HomMat.Dispose();
                ModelImage.Dispose();
            }
            else
            {
                MessageBox.Show("未有定位结果");
            }
        }
        #endregion
        #region 设置模板
        private void lbx_dieLists_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbx_dieLists.SelectedIndex != -1)
            {
                PublicFuctionMeth.ImageInfo info = lbx_dieLists.SelectedItem as PublicFuctionMeth.ImageInfo;
                ImageListViewDemo.ImageListViewItem item = imglsv_image.Items.FirstOrDefault(s => s.Text == info.Name);

                imglsv_image.ClearSelection();
                item.Selected = true;
                item.Focused = true;
                this.imglsv_image.EnsureVisible(item.Index);

                hw_modelImageShow.DispImage(info.Image);

            }
        }
        private void btn_del_Click(object sender, EventArgs e)
        {
            if (lbx_dieLists.SelectedIndex != -1)
            {
                PublicFuctionMeth.ImageInfo info = lbx_dieLists.SelectedItem as PublicFuctionMeth.ImageInfo;

                ImageListViewDemo.ImageListViewItem item = imglsv_image.Items.FirstOrDefault(s => s.Text == info.Name);
                imglsv_image.Items.Remove(item);
                File.Delete(item.FileName);
                newModelImage.Remove(info);
                info.Dispose();
            }
        }
        private void btn_train_Click(object sender, EventArgs e)
        {

            if (newModelImage.Count > 0)
            {
                TranImgDie.Dispose();
                TranImgDie.GenEmptyObj();
                ImageType type = (ImageType)Enum.Parse(typeof(ImageType), cbx_imgType.SelectedItem.ToString());
                foreach (var item in newModelImage)
                {
                    HTuple imgChannel;
                    HOperatorSet.CountChannels(item.Image, out imgChannel);
                    if (imgChannel >= 3)
                    {
                        HObject img = null;
                        HObject imgR, imgG, imgB, imgGray;
                        VisionInspectPlat.RgbToGray(item.Image, out imgR, out imgG, out imgB, out imgGray);
                        switch (type)
                        {
                            case ImageType.原图:
                                img = item.Image.Clone();
                                break;
                            case ImageType.红:
                                img = imgR.Clone();
                                break;
                            case ImageType.绿:
                                img = imgG.Clone();
                                break;
                            case ImageType.蓝:
                                img = imgB.Clone();
                                break;
                            case ImageType.黑白:
                                img = imgGray.Clone();
                                break;
                            default:
                                break;
                        }
                        if (VariationParam.MedianSize > 0)
                        {
                            HObject tran1;
                            HOperatorSet.MedianImage(img, out tran1, "circle", VariationParam.MedianSize, "mirrored");
                            img.Dispose();
                            img = tran1;
                        }


                        HObject tran;
                        HOperatorSet.ConcatObj(TranImgDie, img, out tran);
                        TranImgDie.Dispose();
                        TranImgDie = tran;

                        imgR.Dispose();
                        imgG.Dispose();
                        imgB.Dispose();
                        imgGray.Dispose();
                    }
                    else
                    {

                        if (VariationParam.MedianSize > 0)
                        {
                            HObject tran1;
                            HOperatorSet.MedianImage(item.Image, out tran1, "circle", VariationParam.MedianSize, "mirrored");
                            HObject tran;
                            HOperatorSet.ConcatObj(TranImgDie, tran1, out tran);
                            TranImgDie.Dispose();
                            TranImgDie = tran;
                            tran1.Dispose();
                        }
                        else
                        {

                            HObject tran;
                            HOperatorSet.ConcatObj(TranImgDie, item.Image, out tran);
                            TranImgDie.Dispose();
                            TranImgDie = tran;
                        }

                    }
                    imgChannel.Dispose();

                }

                hv_VariationWidth.Dispose(); hv_VariationHeight.Dispose();
                HOperatorSet.GetImageSize(newModelImage.First().Image, out hv_VariationWidth, out hv_VariationHeight);
            }
            else
            {
                MessageBox.Show("未收集到晶粒图片");
            }

        }
        private void btn_train_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (hv_VariationModelID != null)
                {
                    hv_VariationModelID.Dispose();
                }
                string modeType = "";
                if (cbx_model_type.SelectedItem.ToString() == "标准型")
                {
                    modeType = "standard";
                }
                else if (cbx_model_type.SelectedItem.ToString() == "稳健型")
                {
                    modeType = "robust";
                }
                HOperatorSet.CreateVariationModel(hv_VariationWidth, hv_VariationHeight, "byte", modeType, out hv_VariationModelID);
                HOperatorSet.TrainVariationModel(TranImgDie, hv_VariationModelID);

                ModelMeadImage.Dispose(); ModelVarImage.Dispose();
                HOperatorSet.GetVariationModel(out ModelMeadImage, out ModelVarImage, hv_VariationModelID);

                if (VariationParam.UseScaleImage)
                {
                    isEqual.Dispose();
                    HOperatorSet.TestEqualObj(FontArea, emptyRegion, out isEqual);
                    if (isEqual.Length > 0 && isEqual != 1)
                    {
                        isEqual.Dispose();
                        HOperatorSet.TestEqualObj(BackArea, emptyRegion, out isEqual);
                        if (isEqual.Length > 0 && isEqual != 1)
                        {

                            VariationModelMeth.GetGrayRange(ModelMeadImage, FontArea, BackArea, out VariationParam.FontMeanVal, out VariationParam.BackMeanVal);
                        }
                        else
                        {
                            MessageBox.Show("绘制下背景区域");
                        }
                    }
                    else
                    {
                        MessageBox.Show("绘制下前景区域");
                    }
                }

                hw_modelMean.DispImage(ModelMeadImage);
                hw_modelVar.DispImage(ModelVarImage);
                hw_variaModelManager.DispImage(ModelMeadImage);
            }
            catch (Exception ex)
            {
                MessageBox.Show("训练异常,请检查是否添加图片");
            }

        }
        private void btn_saveModel_Click(object sender, EventArgs e)
        {
            if (globeInspectItem != null && VariationParam != null)
            {
                if (hv_VariationModelID != null)
                {
                    VariationParam.VaritionModelID = hv_VariationModelID;
                    VariationParam.comPareImgWidth = hv_VariationWidth.I;
                    VariationParam.comPareImgHeight = hv_VariationHeight.I;
                    VariationParam.comPareImgChannel = (ImageType)Enum.Parse(typeof(ImageType), cbx_imgType.SelectedItem.ToString());
                    VariationParam.mVariationModeType = (VariationModeType)Enum.Parse(typeof(VariationModeType), cbx_model_type.SelectedItem.ToString());
                    VariationParam.FontArea = FontArea.Clone();
                    VariationParam.BackArea = BackArea.Clone();
                    if (File.Exists(VariationModel.VaritionParamDir + "\\VariationModel.vam"))
                    {
                        File.Delete(VariationModel.VaritionParamDir + "\\VariationModel.vam");
                    }
                    HOperatorSet.WriteVariationModel(hv_VariationModelID, VariationModel.VaritionParamDir + "\\VariationModel.vam");

                    HOperatorSet.WriteImage(ModelMeadImage, "bmp", 0, VariationModel.VaritionParamDir + "\\VariationMeanImage.bmp");
                    VariationModel.PrepareModel();
                }
                foreach (var item in VariationModel.VaritionParam.VaritionItemModels)
                {
                    IEnumerable<VaritionItemParam> items = VariationModel.VaritionParam.VaritionItemModels.Where<VaritionItemParam>(s => s.ItemName == item.ItemName);
                    if (items.Count() > 1)
                    {
                        MessageBox.Show("存在多个重名的差异子模板,请修改其中的名称");
                        return;
                    }
                }
                VariationModel.SaveParam();
                globeInspectItem.SaveParam();
                MessageBox.Show("保存完成");
            }
        }
        #endregion
        #region 模板切换
        private void lbx_variationModels_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (globeInspectItem != null)
            {
                if (lbx_variationModels.SelectedIndex != -1)
                {
                    VariationModel = globeInspectItem.VaritionModels[lbx_variationModels.SelectedIndex];
                    VariationParam = VariationModel.VaritionParam;

                    cbx_imgType.SelectedIndex = (int)VariationParam.comPareImgChannel;
                    ppgt_param.SelectedObject = VariationParam;
                    cbx_model_type.SelectedIndex = (int)VariationParam.mVariationModeType;

                    LoadParam();
                    if (DispImages.Count > 0)
                    {
                        DispImage = DispImages[cbx_inspectItem.SelectedIndex];
                        hw_matchTestView.DispImage(DispImage);
                    }

                    if (VariationParam.VaritionModelID.Length > 0)
                    {
                        HObject imgMean;
                        HObject imgVar;
                        HOperatorSet.GetVariationModel(out imgMean, out imgVar, VariationParam.VaritionModelID);
                        hw_modelMean.DispImage(imgMean);
                        hw_modelVar.DispImage(imgVar);
                        hw_variaModelManager.DispImage(imgMean);
                        FontArea.Dispose();
                        FontArea = VariationParam.FontArea.Clone();
                        BackArea.Dispose();
                        BackArea = VariationParam.BackArea.Clone();

                        hw_variaModelManager.DispObj(VariationParam.FontArea, Color.Blue);
                        hw_variaModelManager.DispObj(VariationParam.BackArea, Color.Green);
                    }

                }
            }
            else
            {
                MessageBox.Show("未选择检测项");
            }

        }

        private void btn_addVariationModel_Click(object sender, EventArgs e)
        {
            if (globeInspectItem != null)
            {
                string name = txt_modelName.Text;
                if (name != string.Empty)
                {
                    foreach (var item in globeInspectItem.VaritionModels)
                    {
                        if (item.ModelName == name)
                        {
                            MessageBox.Show("已有同名模板，请重新命名");
                            return;
                        }

                    }


                    VariationModelMeth model = new VariationModelMeth(globeInspectItem.InspectItemPath, name, globeInspectItem.inspectItemParam.CartImageWidth, globeInspectItem.inspectItemParam.CartImageHeight);
                    globeInspectItem.inspectItemParam.VariationModelNames.Add(name);
                    globeInspectItem.VaritionModels.Add(model);
                    lbx_variationModels.Items.Add(model.ModelName);
                }
                else
                {
                    MessageBox.Show("名称不能为空");
                }
            }
            else
            {
                MessageBox.Show("未选择检测项");
            }

        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (globeInspectItem != null)
            {
                if (lbx_variationModels.SelectedIndex != -1)
                {
                    VariationModelMeth model = globeInspectItem.VaritionModels[lbx_variationModels.SelectedIndex];
                    if (DialogResult.Yes == MessageBox.Show("是否删除选择的模板" + model.ModelName + "??", "tips", MessageBoxButtons.YesNo))
                    {
                        globeInspectItem.inspectItemParam.VariationModelNames.Remove(model.ModelName);
                        globeInspectItem.VaritionModels.Remove(model);
                        lbx_variationModels.Items.Remove(model.ModelName);
                        model.DisposeData();
                    }
                }
                else
                {
                    MessageBox.Show("未选择需删除差异模板");
                }
            }
            else
            {
                MessageBox.Show("未选择检测项");
            }
        }

        #endregion
        private void FormGoldenDie_FormClosing(object sender, FormClosingEventArgs e)
        {

            foreach (var item in newModelImage)
            {
                item.Dispose();
            }
            DispImage.Dispose();
            ModelMatchImg.Dispose();
            TranImgDie.Dispose();
            ModelMeadImage.Dispose();
            ModelVarImage.Dispose();

            ImageList.ImageCollection col = imageList1.Images;
            for (int i = 0; i < col.Count; i++)
            {
                col[i].Dispose();
            }
            col.Clear();

            hv_VariationWidth.Dispose();
            hv_VariationHeight.Dispose();
        }
        private void hw_matchTestView_DragDrop(object sender, DragEventArgs e)
        {
            try
            {
                if (e.Data.GetDataPresent(DataFormats.FileDrop))
                {
                    if (globeInspectItem != null)
                    {
                        string[] strs = (string[])e.Data.GetData(DataFormats.FileDrop);

                        if (strs.Length > 0)
                        {
                            if (File.Exists(strs[0]))
                            {
                                string buf = strs[0].Substring(strs[0].LastIndexOf('.'));
                                if (buf == ".raw")
                                {
                                    //读图
                                    byte[] bytes = null;
                                    int nLength = 0;
                                    string errMsg = string.Empty;
                                    if (!ImageConvertCenter.ImageConvertHelper.Instance.ReadBytes(ref bytes, ref nLength, strs[0], out errMsg))
                                    {
                                        MessageBox.Show(errMsg);
                                        return;
                                    }
                                    int index = globeInspectItem.inspectItemParam.SubInspectItem ? 1 : 0;
                                    int ImgWidth = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(index).ImgWidth;
                                    int ImgHeight = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(index).ImgHeight;
                                    if (!ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(index, bytes, ImgWidth, ImgHeight, out DispImage, out errMsg))
                                    {
                                        MessageBox.Show(errMsg);
                                        return;
                                    }
                                }
                                else if (buf == ".bmp" || buf == ".hobj")
                                {
                                    HOperatorSet.ReadImage(out DispImage, strs[0]);
                                }
                            }
                            hw_matchTestView.DispImage(DispImage);
                        }
                    }
                }
            }
            catch (SystemException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btn_loadList_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "所有文件|AOIFontChipInfo.csv";
            ofd.InitialDirectory = "D:\\";
            if (DialogResult.OK == ofd.ShowDialog())
            {
                PublicFuctionMeth.PublicFuctionMeths.ReadChipInfoList(ofd.FileName, out waferList);
                wfg_waferMap.UpdateMap(waferList.Cast<DataStructureBase.ChipInfoBase>().ToList());
            }
        }
        private void btn_GetCryImg_Click(object sender, EventArgs e)
        {
            List<DataStructureBase.ChipInfoBase> selectChips = wfg_waferMap.GetSelectedChips();
            if (VariationModel != null && globeInspectItem != null)
            {
                using (PublicFuctionMeth.FormProcessShow form = new PublicFuctionMeth.FormProcessShow(selectChips.Count))
                {
                    try
                    {
                        string lastImagePath = "";
                        form.Show();
                        ChipInfo chip;
                        int value = 0;
                        HTuple hv_HomMat = new HTuple();
                        foreach (var item in selectChips)
                        {
                            if (item is ChipInfo)
                            {
                                chip = item as ChipInfo;
                                int lightIndex = Convert.ToInt32(nud_lightIndex.Value);
                                if (chip != null && File.Exists(chip.ImagePath))
                                {
                                    if (lastImagePath != chip.ImagePath)
                                    {
                                        lastImagePath = chip.ImagePath;
                                        string imgdir = chip.ImagePath.Substring(0, chip.ImagePath.LastIndexOf("\\"));
                                        string fileName = chip.ImagePath.Substring(chip.ImagePath.LastIndexOf("\\"));
                                        string fileFix = fileName.Substring(fileName.LastIndexOf("."));
                                        string filePath = imgdir + "\\" + chip.m_RowIndex.ToString() + "_" + chip.m_ColIndex.ToString() + "_" + 0 + "_" + lightIndex + fileFix;

                                        if (fileFix != ".raw")
                                        {
                                            DispImage.Dispose();
                                            HOperatorSet.ReadImage(out DispImage, filePath);
                                        }
                                        else
                                        {
                                            byte[] bytes = null;
                                            int nLength = 0;
                                            string errMsg = string.Empty;
                                            bool isImageByteOK = ImageConvertCenter.ImageConvertHelper.Instance.ReadBytes(ref bytes, ref nLength, filePath, out errMsg);
                                            if (!isImageByteOK)
                                            {
                                                Log.Error("读取图像失败::" + errMsg + "||" + filePath);
                                                continue;
                                            }
                                            int width = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgWidth;
                                            int height = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgHeight;
                                            DispImage.Dispose();
                                            isImageByteOK = ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(0, bytes, width, height, out DispImage, out errMsg);
                                            if (!isImageByteOK)
                                            {
                                                Log.Error("图像转码异常::" + errMsg + "||" + filePath);
                                                continue;
                                            }

                                        }
                                    }

                                    double row = chip.m_row_Image;
                                    double col = chip.m_col_Image;
                                    double angle = chip.AngleValue;

                                    double matchLocalRow;
                                    double matchLocalCol;
                                    double matchLocalAngle;
                                    globeInspectPlat.GetMatchModelLoca(globeInspectItem.inspectItemParam.FollowMatchName, out matchLocalRow, out matchLocalCol, out matchLocalAngle);

                                    hv_HomMat.Dispose();
                                    HOperatorSet.VectorAngleToRigid(row, col, angle, matchLocalRow, matchLocalCol, matchLocalAngle, out hv_HomMat);
                                    cryImage.Dispose();
                                    VariationModel.GetVariationImage(DispImage, hv_HomMat, out cryImage);
                                    string imgPath = "D:\\GoldenDieImage\\" + globeInspectPlat.InspectPlatName + "\\" + globeInspectItem.InspectItemName + "\\" + VariationModel.ModelName + "\\";
                                    if (!Directory.Exists(imgPath))
                                    {
                                        Directory.CreateDirectory(imgPath);
                                    }
                                    string name = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + value + "_" + ".bmp";

                                    HOperatorSet.WriteImage(cryImage, "bmp", 0, imgPath + name);
                                    //PublicFuctionMeth.PublicFuctionMeths.HobjectToBitMap(cryImage, out IMG);

                                    ImageListViewDemo.ImageListViewItem viewItem = new ImageListViewDemo.ImageListViewItem(imgPath + name);
                                    //viewItem.Text = Path.GetFileNameWithoutExtension(name);
                                    imglsv_image.Items.Add(viewItem);
                                    newModelImage.Add(new PublicFuctionMeth.ImageInfo(name, "", cryImage));
                                }
                                else
                                {
                                    Log.Error("图像文件不存在::" + chip.ImagePath);
                                    continue;
                                }
                            }
                            value++;
                            form.UpdateProgress(value);
                        }
                        hv_HomMat.Dispose();
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex.Message);
                        Log.Exception(ex);
                    }
                    form.Close();
                }
            }
            else
            {
                MessageBox.Show("请选择对应道次差异项后再继续！！");
            }
        }

        private void imglsv_image_ItemClick(object sender, ImageListViewDemo.ItemClickEventArgs e)
        {
            string text = e.Item.Text;
            this.imglsv_image.EnsureVisible(e.Item.Index);

            PublicFuctionMeth.ImageInfo info = newModelImage.FirstOrDefault(s => s.Name.Equals(text));
            if (info != null)
            {
                lbx_dieLists.SelectedItem = info;
                hw_modelImageShow.DispImage(info.Image);
            }

        }

        private void btn_loadLocalImg_Click(object sender, EventArgs e)
        {

            DirectoryInfo goldenImage = new DirectoryInfo("D:\\GoldenDieImage\\" + globeInspectPlat.InspectPlatName + "\\" + globeInspectItem.InspectItemName + "\\" + VariationModel.ModelName + "\\");
            if (goldenImage.Exists)
            {
                FileInfo[] files = goldenImage.GetFiles();
                using (PublicFuctionMeth.FormProcessShow form = new PublicFuctionMeth.FormProcessShow(files.Count()))
                {
                    form.Show();
                    int value = 0;
                    foreach (var item in newModelImage)
                    {
                        item.Dispose();
                    }
                    imglsv_image.Items.Clear();
                    foreach (FileInfo item in files)
                    {
                        HObject img;
                        HOperatorSet.ReadImage(out img, item.FullName);
                        newModelImage.Add(new PublicFuctionMeth.ImageInfo(item.Name, img));
                        ImageListViewDemo.ImageListViewItem vie = new ImageListViewDemo.ImageListViewItem(item.FullName);
                        vie.Text = item.Name;
                        imglsv_image.Items.Add(vie);
                        value++;
                        form.UpdateProgress(value);
                    }
                    form.Close();
                }

            }
        }

        private void btn_setMainRegion_Click(object sender, EventArgs e)
        {
            try
            {

                HTuple hwindow = hw_variaModelManager.HalconWindow;
                //使显示窗体获取焦点
                this.hw_variaModelManager.Focus();

                //hw_variaModelManager.DispImage(DispImage);

                HOperatorSet.SetColor(hwindow, "red");
                HOperatorSet.SetDraw(hwindow, "fill");


                HTuple row1, col1, row2, col2;
                //图像移动和缩放功能失效

                hw_variaModelManager.DrawModel = true;
                HOperatorSet.DrawRectangle1(hwindow, out row1, out col1, out row2, out col2);

                hw_variaModelManager.DrawModel = false;
                HObject itemArea;
                HOperatorSet.GenRectangle1(out itemArea, row1, col1, row2, col2);

                HObject tran;
                HOperatorSet.Union2(FontArea, itemArea, out tran);
                FontArea.Dispose();
                FontArea = tran;

                hw_variaModelManager.DispObj(FontArea, Color.Blue);

                row1.Dispose();
                col1.Dispose();
                row2.Dispose();
                col2.Dispose();
                itemArea.Dispose();


            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btn_clearMainRegion_Click(object sender, EventArgs e)
        {
            FontArea.Dispose();
            HOperatorSet.GenEmptyObj(out FontArea);
            BackArea.Dispose();
            HOperatorSet.GenEmptyObj(out BackArea);

            hw_variaModelManager.ClearROI();
        }

        private void btn_setBackRegion_Click(object sender, EventArgs e)
        {
            try
            {

                HTuple hwindow = hw_variaModelManager.HalconWindow;
                //使显示窗体获取焦点
                this.hw_variaModelManager.Focus();

                //hw_variaModelManager.DispImage(DispImage);

                HOperatorSet.SetColor(hwindow, "red");
                HOperatorSet.SetDraw(hwindow, "fill");


                HTuple row1, col1, row2, col2;
                //图像移动和缩放功能失效

                hw_variaModelManager.DrawModel = true;
                HOperatorSet.DrawRectangle1(hwindow, out row1, out col1, out row2, out col2);

                hw_variaModelManager.DrawModel = false;
                HObject itemArea;
                HOperatorSet.GenRectangle1(out itemArea, row1, col1, row2, col2);

                HObject tran;
                HOperatorSet.Union2(BackArea, itemArea, out tran);
                BackArea.Dispose();
                BackArea = tran;

                hw_variaModelManager.DispObj(BackArea, Color.Green);

                row1.Dispose();
                col1.Dispose();
                row2.Dispose();
                col2.Dispose();
                itemArea.Dispose();


            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
