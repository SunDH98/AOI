using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MainFlow
{
    public enum RobotWorkPoint
    {
        四寸镭刻码位=5,
        六寸镭刻码位=6,

        一号工位取料点下示教位 = 11,
        一号工位取料点上示教位 = 12,
        一号工位Mapping下示教位 = 16,
        一号工位Mapping上示教位 = 17,

        二号工位取料点下示教位 = 21,
        二号工位取料点上示教位 = 22,
        二号工位Mapping下示教位 = 26,
        二号工位Mapping上示教位 = 27,

        三号工位取料点下示教位 = 31,
        三号工位取料点上示教位 = 32,
        三号工位Mapping下示教位 = 36,
        三号工位Mapping上示教位 = 37,

        四号工位取料点下示教位 = 41,
        四号工位取料点上示教位 = 42,
        四号工位Mapping下示教位 = 46,
        四号工位Mapping上示教位 = 47,

        五号工位取料点下示教位 = 51,
        五号工位取料点上示教位 = 52,
        五号工位Mapping下示教位 = 56,
        五号工位Mapping上示教位 = 57,

        六号工位取料点下示教位 = 61,
        六号工位取料点上示教位 = 62,
        六号工位Mapping下示教位 = 66,
        六号工位Mapping上示教位 = 67,

        七号工位取料点下示教位 = 71,
        七号工位取料点上示教位 = 72,
        七号工位Mapping下示教位 = 76,
        七号工位Mapping上示教位 = 77,

        寻边器点位=81,

        载台工作位=91
    }
    public partial class RobotParamForm : Form
    {
        public RobotParamForm()
        {
            InitializeComponent();
        }
        public RobotParamForm(Command command)
        {
            InitializeComponent();
            this.cmd = command;
            cbx_workPoints.DataSource = Enum.GetNames(typeof(RobotWorkPoint));
            cbx_workPoints.SelectedIndexChanged += cbx_workPoints_SelectedIndexChanged;
            //cbx_workPoints.DataBindings.Add(new Binding("Text", this, "WorkPoint"));
            //cbx_stations.DataBindings.Add(new Binding("Text", this, "stationNum"));
        }
     
        Command cmd;

        public int stationNum { set; get; }
        public RobotWorkPoint WorkPoint { set; get; }
        private async void cbx_stations_SelectedIndexChanged(object sender, EventArgs e)
        {
            //异步调用

            //获取工位取放料偏差量
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#ROFF {0}", stationNum));
            foreach (string item in rst)
            {
                if (item.Contains("V01"))
                {
                    txt_takeOffsetR.Text = item.Split('=').Last();
                }
                else if (item.Contains("V02"))
                {
                    txt_putOffsetR.Text = item.Split('=').Last();
                }
            }

            //获取工位取料偏差量Z
            rst = await cmd.SendCmdAsynch(string.Format("#RSUS {0}", stationNum));
            foreach (string item in rst)
            {
                if (item.Contains("V01"))
                {
                    txt_takeDownOffsetZ.Text = item.Split('=').Last();
                }
                else if (item.Contains("V02"))
                {
                    txt_takeUpOffsetZ.Text = item.Split('=').Last();
                }
            }

            //获取工位放料偏差量Z
            rst = await cmd.SendCmdAsynch(string.Format("#RSDS {0}", stationNum));
            foreach (string item in rst)
            {
                if (item.Contains("V01"))
                {
                    txt_putDownOffsetZ.Text = item.Split('=').Last();
                }
                else if (item.Contains("V02"))
                {
                    txt_putUpOffsetZ.Text = item.Split('=').Last();
                }
            }
        }
    
        private async void btn_setOffset_Click(object sender, EventArgs e)
        {
            //异步调用
            double value1 = Convert.ToDouble(txt_takeOffsetR.Text);
            double value2 = Convert.ToDouble(txt_putOffsetR.Text);
            //设置工位取放料偏差量
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#WOFF {0},{1},{2}", stationNum, value1, value2));


            value1 = Convert.ToDouble(txt_takeDownOffsetZ.Text);
            value2 = Convert.ToDouble(txt_takeUpOffsetZ.Text);
            //设置工位取料偏差量Z
            rst = await cmd.SendCmdAsynch(string.Format("#WSUS {0},{1},{2}", stationNum, value1, value2));

            value1 = Convert.ToDouble(txt_putDownOffsetZ.Text);
            value2 = Convert.ToDouble(txt_putUpOffsetZ.Text);
            //设置工位放料偏差量Z
            rst = await cmd.SendCmdAsynch(string.Format("#WSDS {0},{1},{2}", stationNum, value1, value2));

            MessageBox.Show("保存完成");
        }

        private async void btn_getAxisLoca_Click(object sender, EventArgs e)
        {
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#APS"));
            foreach (string item in rst)
            {
                if (item.Contains("V01"))
                {
                    txt_locaR1.Text = item.Split('=').Last();
                }
                else if (item.Contains("V02"))
                {
                    txt_locaR2.Text = item.Split('=').Last();
                }
                else if (item.Contains("V03"))
                {
                    txt_locaZ.Text = item.Split('=').Last();
                }
                else if (item.Contains("V04"))
                {
                    txt_locaT.Text = item.Split('=').Last();
                }
            }
        }

        private async void btn_getSpeed_Click(object sender, EventArgs e)
        {
            //回零速度
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#RHMS"));
            foreach (string item in rst)
            {
                if (item.Contains("V0"))
                {
                    txt_homeSpeedRate.Text = item.Split('=').Last();
                }
            }

            //带片速度
            rst = await cmd.SendCmdAsynch(string.Format("#RHIS"));
            foreach (string item in rst)
            {
                if (item.Contains("V0"))
                {
                    txt_haveSpeedRate.Text = item.Split('=').Last();
                }
            }

            //无片速度
            rst = await cmd.SendCmdAsynch(string.Format("#RLOS"));
            foreach (string item in rst)
            {
                if (item.Contains("V0"))
                {
                    txt_NoneSpeedRate.Text = item.Split('=').Last();
                }
            }

            //Z轴取放料速度
            rst = await cmd.SendCmdAsynch(string.Format("#RZSP"));
            foreach (string item in rst)
            {
                if (item.Contains("V01"))
                {
                    txt_takeSpeedRateZ.Text = item.Split('=').Last();
                }
                else if (item.Contains("V02"))
                {
                    txt_putSpeedRateZ.Text = item.Split('=').Last();
                }
            }

            //整体速度
            rst = await cmd.SendCmdAsynch(string.Format("#RSPD"));
            foreach (string item in rst)
            {
                if (item.Contains("V0"))
                {
                    txt_allSpeedRate.Text = item.Split('=').Last();
                }
            }
            //点动速度
            rst = await cmd.SendCmdAsynch(string.Format("#RJSS"));
            foreach (string item in rst)
            {
                if (item.Contains("V0"))
                {
                    txt_jogSpeedRate.Text = item.Split('=').Last();
                }
            }
            //最大定位速度
            rst = await cmd.SendCmdAsynch(string.Format("#RMSO {0}", 0));
            foreach (string item in rst)
            {
                if (item.Contains("V01"))
                {
                    txt_maxSpeedR1.Text = item.Split('=').Last();
                }
                else if (item.Contains("V02"))
                {
                    txt_maxSpeedR2.Text = item.Split('=').Last();
                }
                else if (item.Contains("V03"))
                {
                    txt_maxSpeedZ.Text = item.Split('=').Last();
                }
                else if (item.Contains("V04"))
                {
                    txt_maxSpeedT.Text = item.Split('=').Last();
                }

            }
        }

        private async void btn_setSpeed_Click_1(object sender, EventArgs e)
        {
            //设置回零速度
            double value1 = Convert.ToDouble(txt_homeSpeedRate.Text);
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#WHMS {0}", value1));

            //设置带片速度
            value1 = Convert.ToDouble(txt_haveSpeedRate.Text);
            rst = await cmd.SendCmdAsynch(string.Format("#WHIS {0}", value1));

            //设置无片速度
            value1 = Convert.ToDouble(txt_NoneSpeedRate.Text);
            rst = await cmd.SendCmdAsynch(string.Format("#WHIS {0}", value1));

            //设置Z轴取放速度
            value1 = Convert.ToDouble(txt_takeSpeedRateZ.Text);
            double value2 = Convert.ToDouble(txt_putSpeedRateZ.Text);
            rst = await cmd.SendCmdAsynch(string.Format("#WZSP {0},{1}", value1, value2));

            //设置整体速度
            value1 = Convert.ToDouble(txt_allSpeedRate.Text);
            rst = await cmd.SendCmdAsynch(string.Format("#WSPD {0}", value1));

            //设置点动速度
            value1 = Convert.ToDouble(txt_jogSpeedRate.Text);
            rst = await cmd.SendCmdAsynch(string.Format("#WJSS {0}", value1));


            //设置点动速度
            value1 = Convert.ToDouble(txt_maxSpeedR1.Text);
            value2 = Convert.ToDouble(txt_maxSpeedR2.Text);
            double value3 = Convert.ToDouble(txt_maxSpeedZ.Text);
            double value4 = Convert.ToDouble(txt_maxSpeedT.Text);
            rst = await cmd.SendCmdAsynch(string.Format("#WMSO {0},{1},{2},{3}", value1, value2, value3, value4));

            MessageBox.Show("保存完成");
        }

        private async void cbx_workPoints_SelectedIndexChanged(object sender, EventArgs e)
        {
            WorkPoint = (RobotWorkPoint)Enum.Parse(typeof(RobotWorkPoint), cbx_workPoints.SelectedItem.ToString());
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#NPOR {0}", (int)WorkPoint));
            foreach (string item in rst)
            {
                if (item.Contains("V01"))
                {
                    txt_curPointR1.Text = item.Split('=').Last();
                }
                else if (item.Contains("V02"))
                {
                    txt_curPointR2.Text = item.Split('=').Last();
                }
                else if (item.Contains("V03"))
                {
                    txt_curPointZ.Text = item.Split('=').Last();
                }
                else if (item.Contains("V04"))
                {
                    txt_curPointT.Text = item.Split('=').Last();
                }

            }
        }

        private async void btn_setWorkPoint_Click(object sender, EventArgs e)
        {
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#WPOR {0}", (int)WorkPoint));
        }

    }
}
