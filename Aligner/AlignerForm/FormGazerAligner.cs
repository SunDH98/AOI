using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NetWorkHelper;

namespace Aligner.AlignerForm
{
    public partial class FormGazerAligner : UserControl
    {
        public FormGazerAligner(GazerAligner gazerAligner)
        {
            InitializeComponent();
            mGazerAligner = gazerAligner;
            Init();
        }

        public GazerAligner mGazerAligner;
        NetWorkHelper.TCP.ITcpClient tcpClient;
        AlignerParam _AlignerParam;
        void Init()
        {
            tcpClient = mGazerAligner.GetTCP();
            _AlignerParam = mGazerAligner.mAlignerParam;

            // 绑定失败？
            var bind = new Binding("BackColor", tcpClient, "IsConnect", true);
            bind.DataSourceUpdateMode = DataSourceUpdateMode.OnPropertyChanged;
            bind.Format += (sender, e) =>
            {
                if (e.Value is bool)
                {
                    bool result = (bool)e.Value;
                    if (result)
                    {
                        e.Value = Color.Green;
                    }
                    else
                    {
                        e.Value = Color.IndianRed;
                    }
                }
            };
            lbl_connectState.DataBindings.Add(bind);

            var bind1 = new Binding("BackColor", tcpClient, "IsStart", true);
            bind1.DataSourceUpdateMode = DataSourceUpdateMode.OnPropertyChanged;
            bind1.Format += (sender, e) =>
            {
                if (e.Value is bool)
                {
                    bool result = (bool)e.Value;
                    if (result)
                    {
                        e.Value = Color.Green;
                    }
                    else
                    {
                        e.Value = Color.IndianRed;
                    }
                }
            };
            button_Connect.DataBindings.Add(bind1);

            ppgt_tcp.SelectedObject = tcpClient;
            tcpClient.OnRecevice += FormGazerAligner_OnRecevice;

            string[] data = Enum.GetNames(typeof(WaferType));
            comboBox_Type.DataSource = data;
            data = Enum.GetNames(typeof(WaferSize));
            comboBox_Size.DataSource = data;

            comboBox_Type.Text = _AlignerParam.m_WaferType.ToString();
            comboBox_Size.Text = _AlignerParam.m_WaferSize.ToString();
            textBox_ROffset.Text = _AlignerParam.m_ROffset.ToString();

        }


        private void FormGazerAligner_OnRecevice(object sender, NetWorkHelper.ICommond.TcpClientReceviceEventArgs e)
        {
            string mes = Encoding.Default.GetString(e.Data) + "\n";
            try
            {
                this.BeginInvoke(new Action(() =>
                {

                    txt_Recive.Text += mes;
                }));
            }
            catch (Exception )
            {

               
            }
          
        }

        private void button_Connect_Click(object sender, EventArgs e)
        {
            tcpClient.StartConnect();
        }

        private void button_DisConnect_Click(object sender, EventArgs e)
        {
            tcpClient.StopConnect();
        }

        private void button_ClientSend_Click(object sender, EventArgs e)
        {
            string mes = textBox_Info.Text + "\r";
            tcpClient.SendData(mes, Encoding.Default);
        }

        private void button_Reset_Click(object sender, EventArgs e)
        {
            string mes = "";
            mGazerAligner.GoHome(ref mes);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            mGazerAligner.RestError();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            mGazerAligner.VacuumOperate(true);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            mGazerAligner.VacuumOperate(false);
        }

        private void btn_run_Click(object sender, EventArgs e)
        {
            mGazerAligner.Run();
        }

        private void button_WaferSet_Click(object sender, EventArgs e)
        {
            _AlignerParam.m_WaferType = (WaferType)Enum.Parse(typeof(WaferType), comboBox_Type.SelectedItem.ToString());
            _AlignerParam.m_WaferSize = (WaferSize)Enum.Parse(typeof(WaferSize), comboBox_Size.SelectedItem.ToString());
            _AlignerParam.m_ROffset = Convert.ToDouble(textBox_ROffset.Text);
            string mes;
            if (!mGazerAligner.SetParam(_AlignerParam, out mes))
            {
                MessageBox.Show(mes);
            }
        }

        private void btn_clearmes_Click(object sender, EventArgs e)
        {
            txt_Recive.Text = string.Empty;
        }
    }
}
