using InspectionSystem.InspectParamForm;
using InspectionSystem.MatchMeths;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace InspectionSystem
{
    public partial class FormMatchParam : Form
    {
        public FormMatchParam()
        {
            InitializeComponent();
        }
     
        public FormMatchParam(List<MatchItem> MatchMeths)
        {
            InitializeComponent();
            tbc_matchParam.DrawMode = TabDrawMode.OwnerDrawFixed;
            tbc_matchParam.Alignment = TabAlignment.Left;
            tbc_matchParam.SizeMode = TabSizeMode.Fixed;
            Size size = new Size(35, 100);
            tbc_matchParam.ItemSize = size;
            globalMatchMeths = MatchMeths;
        }
       
        List<MatchItem> globalMatchMeths;
        MatchMeths.MatchItem globalMatchMeth;
        MatchItemParam globalMatchItemParam;
        /// <summary>
        /// 更新参数
        /// </summary>
        Action A_UpdateMatchParam;
        private void FormMatchParam_Load(object sender, EventArgs e)
        {
            Init();
         
        }

        private void Init()
        {
            tbc_matchParam.TabPages.Clear();


            foreach (MatchItem item in globalMatchMeths)
            {
                TabPage tabPage1 = new TabPage(item.Name);
                FormMatchInspectParam formMatchInspectParam1 = new FormMatchInspectParam(item);
                formMatchInspectParam1.Dock = DockStyle.Fill;
                formMatchInspectParam1.Show();
                A_UpdateMatchParam += formMatchInspectParam1.SaveParam;
                tabPage1.Controls.Add(formMatchInspectParam1);
                tbc_matchParam.TabPages.Add(tabPage1);
            }

        }
   

        private void btn_saveParam_Click(object sender, EventArgs e)
        {
            if (A_UpdateMatchParam!=null)
            {
                A_UpdateMatchParam();
            }
            foreach (MatchItem item in globalMatchMeths)
            {
                item.SaveParam();
            }
            MessageBox.Show("保存成功");
        }

     

        private void FormMatchParam_FormClosing(object sender, FormClosingEventArgs e)
        {
            for (int i = 0; i < tbc_matchParam.TabPages.Count; i++)
            {
                tbc_matchParam.TabPages[i].Controls[0].Dispose();
                tbc_matchParam.TabPages[i].Dispose();
            }
            tbc_matchParam.TabPages.Clear();
            A_UpdateMatchParam = null;
        }


        private void tbc_matchParam_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabControl tabControl = sender as TabControl;

            for (int i = 0; i < tabControl.TabPages.Count; i++)
            {
                MatchItemParam param = globalMatchMeths[i].GetMatchParam();
                SolidBrush sb_backColor;
                if (param!=null)
                {
                    //标签背景填充颜色
                    sb_backColor = new SolidBrush(Color.FromArgb(param.Color));
                
                }
                else
                {
                    sb_backColor = new SolidBrush(Color.ForestGreen);
                }
                //选中时候背景颜色
                SolidBrush sb_selectBackColor = new SolidBrush(Color.Black);
                //标签文字填充颜色
                SolidBrush sb_fontColor = new SolidBrush(Color.Black);

                StringFormat StringF = new StringFormat();
                //设置文字对齐方式        
                StringF.Alignment = StringAlignment.Center;
                StringF.LineAlignment = StringAlignment.Center;

                Rectangle rectangle = tabControl.GetTabRect(i);

                if (tabControl.SelectedTab == tabControl.TabPages[i])
                {
                    //绘制标签头背景颜色、边框 ->存在的问题，3D效果默认生成的边框，无法覆盖。
                    e.Graphics.FillRectangle(sb_backColor, rectangle);
                    Pen pen = new Pen(Color.Black);
                    e.Graphics.DrawRectangle(pen, rectangle);
                    e.Graphics.DrawLine(new Pen(sb_fontColor), new Point(rectangle.X, rectangle.Y + rectangle.Height + 1), new Point(rectangle.X + rectangle.Width, rectangle.Y + rectangle.Height + 1)); //额外画一条线，遮挡选中项的控件的下边框。
                }
                else
                {
                    e.Graphics.FillRectangle(sb_backColor, rectangle);
                }
                //绘制标签头文字
                e.Graphics.DrawString(tabControl.TabPages[i].Text, new Font("宋体", 10), sb_fontColor, rectangle, StringF);
            }
        }
    }
}
