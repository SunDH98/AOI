using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScannerFactory
{
    public partial class FormScanners : Form
    {
        public FormScanners(ScannerManager scannerManager)
        {
            InitializeComponent();
            this.scannerManager = scannerManager;
            Init();
        }
        public FormScanners()
        {
            InitializeComponent();
            this.scannerManager = new ScannerManager();
            Init();
        }
        private ScannerManager scannerManager;
        Scanner selectScanner;
        void Init()
        {
            cbx_scanType.DataSource = Enum.GetNames(typeof(ScanType));
            lbx_scanList.Items.Clear();
            foreach (var item in scannerManager.scanners)
            {
                ScanParam scanParam = item.GetScanParam();
                lbx_scanList.Items.Add(scanParam.Name);
            }
        }

        private void lbx_scanList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (selectScanner!=null)
            {
                selectScanner.DisposeScanResult(this.GetScanMes);
            }
            if (lbx_scanList.SelectedIndex!=-1)
            {
                selectScanner = scannerManager.scanners[lbx_scanList.SelectedIndex];
                ppgd_scanParam.SelectedObject = selectScanner.GetScanParam();
                lbl_curScanner.Text = selectScanner.GetScanParam().Name;
                selectScanner.RegisterScanResult(this.GetScanMes);
                btn_connect.Enabled = true;
                btn_init.Enabled = true;
                btn_disConnect.Enabled = true;
                btn_scan.Enabled = true;
            }
        }
        private void GetScanMes(List<string> mes)
        {
            string dispMes = "";
            foreach (var item in mes)
            {
                dispMes += item + "\r\n";
            }
            this.BeginInvoke(new Action(() => { txt_scanResult.Text = dispMes; }));
          
        }
        private void btn_init_Click(object sender, EventArgs e)
        {
            if (selectScanner != null)
            {
                string mes="";
                if (!selectScanner.Init(ref mes))
                {
                    MessageBox.Show("初始化失败" + mes);
                }
                else
                {
                    btn_init.Enabled = false;
                }
            }
            else
            {
                MessageBox.Show("未选择扫码枪对象");
            }
        }

        private void btn_connect_Click(object sender, EventArgs e)
        {
            if (selectScanner != null)
            {
                string mes = "";
                if (!selectScanner.Connect(ref mes))
                {
                    MessageBox.Show("连接失败" + mes);
                }
            }
            else
            {
                MessageBox.Show("未选择扫码枪对象");
            }
        }

        private void btn_disConnect_Click(object sender, EventArgs e)
        {
            if (selectScanner != null)
            {
                string mes = "";
                if (!selectScanner.Disconnect(ref mes))
                {
                    MessageBox.Show("断开失败" + mes);
                }
            }
            else
            {
                MessageBox.Show("未选择扫码枪对象");
            }

        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (cbx_scanType.SelectedItem != null && txt_newScanName.Text.Trim() != null)
            {
                ScanType scanType = (ScanType)Enum.Parse(typeof(ScanType), cbx_scanType.SelectedItem.ToString());
                scannerManager.AddNewScanner(scanType, txt_newScanName.Text.Trim());
                lbx_scanList.Items.Add(txt_newScanName.Text.Trim());
            }
            else
            {
                MessageBox.Show("未配置扫码枪类型及名称");
            }
        }

        private void btn_del_Click(object sender, EventArgs e)
        {
            if (lbx_scanList.SelectedIndex!=-1)
            {
                if (scannerManager.RemoveScanner(lbx_scanList.SelectedIndex))
                {
                    lbx_scanList.Items.RemoveAt(lbx_scanList.SelectedIndex);
                }
            } 
        }

        private void FormScanners_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (selectScanner!=null)
            {
                selectScanner.DisposeScanResult(this.GetScanMes);
            }
        }

        private void FormScanners_Load(object sender, EventArgs e)
        {

        }

        private void btn_scan_Click(object sender, EventArgs e)
        {
            string scanmes = "";
            string mes = "";
            if (scannerManager.ScanerWorking(out scanmes, out mes))
            {
                txt_scanResult.Text = scanmes;
            }
            else
            {
                MessageBox.Show(mes);
            }
           
        }
    }
}
