using LenAdapterSystem.Adapters;
using System;
using System.Windows.Forms;

namespace LenAdapterSystem
{
    public partial class MainForm : Form
    {
        public MainForm(LenAdapterManager lenAdapterManager)
        {
            InitializeComponent();
            mLenAdapterManager = lenAdapterManager;
            Init();
        }
        public MainForm()
        {
            InitializeComponent();
            mLenAdapterManager =  LenAdapterManager.Instance;
            Init();
        }
        LenAdapterManager mLenAdapterManager;


        public void Init()
        {
            foreach (BaseAdapter item in mLenAdapterManager.GetAdapters())
            {
                lbx_lenAdapters.Items.Add(item.Name);
            }

            string[] types = Enum.GetNames(typeof(Enums.AdapterType));

            cbx_adapterType.DataSource = types;

        }

      

        private void lbx_lenAdapters_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbx_lenAdapters.SelectedIndex != -1)
            {
                if (gbx_adapterForm.Controls.Count > 0)
                {
                    for (int i = 0; i < gbx_adapterForm.Controls.Count; i++)
                    {
                        gbx_adapterForm.Controls[i].Dispose();
                    }
                }
                gbx_adapterForm.Controls.Clear();

                gbx_adapterForm.Controls.Add(mLenAdapterManager.GetAdapters()[lbx_lenAdapters.SelectedIndex].GetForm(false));
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (cbx_adapterType.SelectedIndex != -1 && txt_name.Text != string.Empty)
            {
                mLenAdapterManager.AddAdapter((Enums.AdapterType)cbx_adapterType.SelectedIndex, txt_name.Text);
                lbx_lenAdapters.Items.Add(txt_name.Text);
            }
        }

    
        private void button1_Click(object sender, EventArgs e)
        {
            mLenAdapterManager.Save();
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (cbx_adapterType.SelectedIndex != -1)
            {
                mLenAdapterManager.RemoveAdapter(cbx_adapterType.SelectedIndex);
                lbx_lenAdapters.Items.RemoveAt(cbx_adapterType.SelectedIndex);
            }
        }
    }
}
