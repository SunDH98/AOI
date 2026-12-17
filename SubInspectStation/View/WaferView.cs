using SubInspectStation.Param;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SubInspectStation.View
{

    public partial class WaferView : UserControl
    {
        // 晶圆参数
        private const int WAFER_MARGIN = 30;    // 边距


        private double WaferAxisSize = 10;    // 晶圆片物理尺寸
        private double SelectAreaAxisSize = 10;    // 晶圆片物理尺寸

        private int SQUARE_SIZE = 60;     // 屏幕方形有效区域
        private int WaferScreen_SIZE = 60;     // 屏幕圆有效区域
        private int Select_View_Size = 10;     //选择点位的区域高度
      

        private double TransPixel = 0.01;

        // 晶圆中心点
        private Point waferCenter;

        // 当前选中的方形区域位置
        private List<Point> SquareLocations = new List<Point>();
 
        private Point? selectedSquareLocation;

        public Action<Point,double> SelectedLocation;
       

        public WaferView(int waferInch,double selectArea)
        {
            InitializeComponent();
            this.DoubleBuffered = true; // 启用双缓冲减少闪烁
            this.Paint += MainForm_Paint;
            this.MouseClick += MainForm_MouseClick;
            this.Resize += MainForm_Resize;

          
            WaferAxisSize = waferInch * 25.4;//默认一寸=25.4,将位置乘10
            SelectAreaAxisSize = selectArea;
        }

        public void ShowSelectArea(double selectRow, double selectColumn)
        {
            if (TransPixel != 0)
            {
                selectedSquareLocation = null;
                SquareLocations.Clear();
                Point point=new Point();
                point.Y = Convert.ToInt32(selectRow / TransPixel)+waferCenter.Y;
                point.X = Convert.ToInt32(selectColumn / TransPixel) + waferCenter.X;
            
                SquareLocations.Add(point);
                this.Invalidate(); // 重绘界面
            }
        }
        public void ShowSelectsArea(List<double> selectRow, List<double> selectColumn)
        {
            if (TransPixel != 0)
            {
                selectedSquareLocation = null;
                SquareLocations.Clear();
                for (int i = 0; i < selectRow.Count; i++)
                {
                    Point point = new Point();
                    point.X = Convert.ToInt32(selectRow[i] / TransPixel) + waferCenter.X;
                    point.Y = Convert.ToInt32(selectColumn[i] / TransPixel) + waferCenter.Y;
                    SquareLocations.Add(point);
                }
                this.Invalidate(); // 重绘界面
            }
        }
        private void CalculateWaferCenter()
        {
            waferCenter = new Point(
                 (SQUARE_SIZE) / 2,
                 (SQUARE_SIZE) / 2
            );
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            if (this.Width > this.Height)
            {
                SQUARE_SIZE = this.Height;

            }
            else
            {
                SQUARE_SIZE = this.Width;
            }
            SquareLocations.Clear();
            selectedSquareLocation = null;
            this.Invalidate(); // 重绘界面
        }

        private void MainForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // 绘制晶圆
            DrawWafer(g);
          
            if (SquareLocations.Count>0)
            {
                foreach (var item in SquareLocations)
                {
                    DrawSquareRegion(g, item);
                }
                
            }
            if (selectedSquareLocation.HasValue)
            {
                DrawSquareRegion(g, selectedSquareLocation.Value);

            }

            // 绘制坐标信息
            DrawCoordinateInfo(g);
        }

        private void DrawWafer(Graphics g)
        {
            WaferScreen_SIZE = SQUARE_SIZE - WAFER_MARGIN - WAFER_MARGIN;
            // 绘制晶圆外圆
            Pen waferPen = new Pen(Color.Blue, 2);
            Rectangle waferRect = new Rectangle(
                WAFER_MARGIN,
                WAFER_MARGIN,
                WaferScreen_SIZE,
                WaferScreen_SIZE
            );

          
            TransPixel = WaferAxisSize / WaferScreen_SIZE;
            Select_View_Size = Convert.ToInt16(SelectAreaAxisSize / TransPixel);
            // 计算晶圆中心点
            CalculateWaferCenter();


            g.DrawEllipse(waferPen, waferRect);


            // 绘制中心点
            Brush centerBrush = new SolidBrush(Color.Red);
            g.FillEllipse(centerBrush,
                waferCenter.X - 3, waferCenter.Y - 3, 6, 6);
        }

        private void DrawSquareRegion(Graphics g, Point location)
        {

            Point squareLocation = new Point(
             location.X - Select_View_Size / 2,
             location.Y - Select_View_Size / 2
            );
            // 绘制方形区域
            Pen squarePen = new Pen(Color.Red, 2);
            Rectangle squareRect = new Rectangle(
                squareLocation.X, squareLocation.Y, Select_View_Size, Select_View_Size
            );
            g.DrawRectangle(squarePen, squareRect);

            // 填充半透明背景
            Brush squareBrush = new SolidBrush(Color.FromArgb(50, Color.Yellow));
            g.FillRectangle(squareBrush, squareRect);
        }

        private void DrawCoordinateInfo(Graphics g)
        {
            string info = "晶圆界面 - 点击任意位置选择方形区域";
            if (selectedSquareLocation.HasValue)
            {
                Point waferCoord = GetWaferCoordinate(selectedSquareLocation.Value);
                info = $"坐标: ({selectedSquareLocation.Value.X}, {selectedSquareLocation.Value.Y}) | " +
                       $"晶圆坐标: ({waferCoord.X}, {waferCoord.Y})";
            }

            Font infoFont = new Font("Arial", 10);
            Brush infoBrush = new SolidBrush(Color.Black);
            g.DrawString(info, infoFont, infoBrush, 10, 10);
        }

        private void MainForm_MouseClick(object sender, MouseEventArgs e)
        {
            // 检查点击是否在晶圆范围内
            if (IsPointInWafer(e.Location))
            {
                selectedSquareLocation = e.Location;

                if (SelectedLocation != null)
                {
                    Point point = new Point(e.Location.X - waferCenter.X, e.Location.Y - waferCenter.Y);
                    SelectedLocation(point, TransPixel);
                }
                SquareLocations.Clear();
                this.Invalidate(); // 触发重绘
            }
        }

        private bool IsPointInWafer(Point point)
        {
            // 计算点到晶圆中心的距离
            int dx = point.X - waferCenter.X;
            int dy = point.Y - waferCenter.Y;
            double distance = Math.Sqrt(dx * dx + dy * dy);

            // 检查是否在晶圆半径内
            return distance <= WaferScreen_SIZE / 2;
        }

        private Point GetWaferCoordinate(Point screenPoint)
        {
            // 将屏幕坐标转换为以晶圆中心为原点的坐标
            return new Point(
                screenPoint.X - waferCenter.X,
                screenPoint.Y - waferCenter.Y
            );
        }

       
    
    }
}
