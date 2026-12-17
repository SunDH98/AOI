using CameraFactory;
using HalconDotNet;
using MotionCard;
using OPTC;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using ViewWindow;
using WaferDisp;
using static System.Windows.Forms.AxHost;

namespace DualCameraCalibration
{
    public partial class FormMulitLenJudge : Form
    {
        public FormMulitLenJudge(CameraWorkOperator.CameraWorkOperator camera1, MotionCardDevice motionCard, OPTController lightControl,LenAdapterSystem.Adapters.BaseAdapter baseAdapter)
        {
            InitializeComponent();

            _MainCameraWorkOperator = camera1;
            Camera1 = _MainCameraWorkOperator.GetCamera();
            _MainCameraWorkOperator.SubscribeDisplay(DispImage1);
         
            MotionCard = motionCard;
            LightControl = lightControl;

            RowAxis = MotionCard.ImageRowAxis;
            ColAxis = MotionCard.ImageColumnAxis;
            RowImageAxisDir = (int)MotionCard.RowAxisImageDirection;
            ColumnImageAxisDir = (int)MotionCard.ColumnAxisImageDirection;

            singleLightConfig = new FormSingleLightConfig(lightControl, new LightConfig());
            singleLightConfig.TopLevel = false;
            singleLightConfig.FormBorderStyle = FormBorderStyle.None;
            singleLightConfig.Dock = DockStyle.Fill;
            pnl_lightForm.Controls.Add(singleLightConfig);
            singleLightConfig.Show();

            dtgv_lensDif.DataSource = LenAdapters;

            FormMove formMove = new FormMove();
            formMove.SetCardObj(motionCard);
            formMove.Dock = DockStyle.Fill;
            formMove.Show();
            pnl_move.Controls.Add(formMove);

            _Adapter = baseAdapter;
            LenAdapters.Clear();
            int num = _Adapter.GetAdapterHoleNum();
            cbx_baseAdapterIndex.Items.Clear();
            for (int i = 0; i < num; i++)
            {
                LenAdapters.Add(new LenAdapterMes(i + 1));
                cbx_baseAdapterIndex.Items.Add(i + 1);
            }

        }
        CameraFactory.CameraBase Camera1;
        CameraWorkOperator.CameraWorkOperator _MainCameraWorkOperator;

     
        OPTController LightControl;
        MotionCardDevice MotionCard;
        FormSingleLightConfig singleLightConfig;

        List<LenAdapterMes> LenAdapters = new List<LenAdapterMes>();
        LenAdapterSystem.Adapters.BaseAdapter _Adapter;
        int RowAxis = 0;
        int ColAxis = 0;
        int RowImageAxisDir = 1;
        int ColumnImageAxisDir = -1;
      
        public void DispImage1(HObject img)
        {
            hWindow_win2.DispImage(img);
        }

        private void btn_continue2_Click(object sender, EventArgs e)
        {
            if (_MainCameraWorkOperator != null)
            {
                if (btn_continue2.Text == "连续采图")
                {
                    if (_MainCameraWorkOperator.CameraContinueShotControl(true))
                    {
                        btn_continue2.Text = "采图中";
                    }
                    else
                    {
                        btn_continue2.Text = "连续采图";
                    }
                }
                else
                {
                    if (_MainCameraWorkOperator.CameraContinueShotControl(false))
                    {
                        btn_continue2.Text = "采图中";
                    }
                    else
                    {
                        btn_continue2.Text = "连续采图";
                    }
                }
            }

        }
        bool moveing = false;
        private void hWindow_win2_SignalClick(object sender, HMouseEventArgs e)
        {
            //Y row, X col
            Point clickPos = new Point((int)e.Y, (int)e.X);
            HTuple width = new HTuple();
            HTuple height = new HTuple();
            if (!moveing)
            {
                moveing = true;
                this.BeginInvoke(new Action(() =>
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        try
                        {
                            width.Dispose(); height.Dispose();
                            hWindow_win2.Image.GetImageSize(out width, out height);
                            double distX, distY;
                            distX = clickPos.X - (height / 2);
                            distY = clickPos.Y - (width / 2);


                            double pixelSize = Camera1.config.PixelRate;
                            MotionCard._Card.MoveAxisToReletive(RowAxis, -RowImageAxisDir * distX * pixelSize, 20);
                            MotionCard._Card.MoveAxisToReletive(ColAxis, -ColumnImageAxisDir * distY * pixelSize, 20);
                            MotionCard._Card.WaitAllAxisStop(100000);

                            Thread.Sleep(100);
                            moveing = false;
                        }
                        catch
                        {
                            moveing = false;
                        }
                    }
                    moveing = false;
                }));
            }
            width.Dispose();
            height.Dispose();
        }

        private void FormDoubleCameraJudge_FormClosing(object sender, FormClosingEventArgs e)
        {
            _MainCameraWorkOperator.CameraContinueShotControl(false);
            _MainCameraWorkOperator.UnsubscribeDisplay(DispImage1);
            Thread.Sleep(100);
        }

        private void btn_getLocal_Click(object sender, EventArgs e)
        {
            if (MotionCard.GetLocaltionPos(out double row,out double col,out double focus,out double rotate))
            {
                int index = Convert.ToInt32(nud_adapterIndex.Value);

                LenAdapterMes item = LenAdapters.FirstOrDefault(s => s.AdapterIndex == index);
                item.SetAdapterMes(row, col, focus, rotate);
            }
        }

        private void btn_changeHole_Click(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(nud_adapterIndex.Value);
            if (index!=-1)
            {
                if (!_Adapter.ChangeToHole(index))
                {
                    MessageBox.Show("切换物镜切换器失败！！");
                } 
            }
          
        }

        private void btn_openAdapterForm_Click(object sender, EventArgs e)
        {
            _Adapter.GetForm(true);
        }

        private void btn_calLenDif_Click(object sender, EventArgs e)
        {
            LenAdapterMes lenAdapterMes = LenAdapters.FirstOrDefault(s => s.GetLocation == false || s.GetPixelValue == false);
            if (lenAdapterMes != null)
            {
                MessageBox.Show("镜头" + lenAdapterMes.AdapterIndex + "未设定坐标,无法计算镜头差值");
                return;
            }

            int baseIndex = cbx_baseAdapterIndex.SelectedIndex;
            LenAdapterMes baseAdapter = LenAdapters[baseIndex];

            List<LenAdapterSystem.Model.AdapterLenDifMes> _AdapterLenDifs = new List<LenAdapterSystem.Model.AdapterLenDifMes>();

            foreach (LenAdapterMes item in LenAdapters)
            {
                LenAdapterSystem.Model.AdapterLenDifMes adapterLenDifMes = new LenAdapterSystem.Model.AdapterLenDifMes();
                adapterLenDifMes.RowDif = baseAdapter.Row - item.Row;
                adapterLenDifMes.ColDif = baseAdapter.Col - item.Col;
                adapterLenDifMes.FocusDif = baseAdapter.Focus - item.Focus;
                adapterLenDifMes.PhiDif = baseAdapter.Rotate - item.Rotate;
                if (baseAdapter == item)
                {
                    adapterLenDifMes.BaseLen = true;
                }

                _AdapterLenDifs.Add(adapterLenDifMes);
            }
            _Adapter.SetAdapterLenDifMes(_AdapterLenDifs);
            _Adapter.SaveParam();
        }

        private void btn_setPixel_Click(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(nud_adapterIndex.Value);

            LenAdapterMes item = LenAdapters.FirstOrDefault(s => s.AdapterIndex == index);
            item.SetAdapterMes(Convert.ToDouble(txt_pixel.Text));
        }
    }

    public class LenAdapterMes
    {
        public LenAdapterMes(int index, double row, double col, double focus, double rotate)
        {
            AdapterIndex = index;
            Row = row;
            Col = col;
            Focus = focus;
            Rotate = rotate;
        }
        public LenAdapterMes(int index)
        {
            AdapterIndex = index;
           
        }
        [DisplayName("转镜索引")]
        public int AdapterIndex { get; set; } = -1;
        [DisplayName("行坐标")]
        public double Row { get; set; } = 0;
        [DisplayName("列坐标")]
        public double Col { get; set; } = 0;
        [DisplayName("高度")]
        public double Focus { get; set; } = 0;
        [DisplayName("角度")]
        public double Rotate { get; set; } = 0;
        [DisplayName("像素大小")]
        public double PixelValue { get; set; } = 0;
        [DisplayName("获取坐标")]
        public bool GetLocation { get; set; } = false;
        [DisplayName("获取像素大小")]
        public bool GetPixelValue { get; set; } = false;

        public void SetAdapterMes(double row, double col, double focus, double rotate)
        {
            Row = row;
            Col = col;
            Focus = focus;
            Rotate = rotate;
            GetLocation = true;
        }

        public void SetAdapterMes(double pixelValue)
        {
            PixelValue = pixelValue;
            GetPixelValue = true;
        }
    }
}
