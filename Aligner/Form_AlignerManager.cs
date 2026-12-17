using Aligner.AlignerForm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Aligner
{
    public partial class Form_AlignerManager : Form
    {
        public Form_AlignerManager(CAlignerManage cAlignerManage)
        {
            InitializeComponent();
            btn_save.Visible = false;
            this.cAlignerManage = cAlignerManage;
            Init();
        }
        public Form_AlignerManager()
        {
            InitializeComponent();
            this.cAlignerManage = new CAlignerManage();
            cAlignerManage.Load();
            cAlignerManage.Init();
            Init();
        }
        public CAlignerManage cAlignerManage = new CAlignerManage();
        public void Init()
        {
            foreach (Aligner1 item in cAlignerManage.GetAligners())
            {
                lbx_alignerList.Items.Add(item.Name);
            }

            string[] types = Enum.GetNames(typeof(AlignerType));

            cbx_alignerType.DataSource = types;

        }

        private void lbx_alignerList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbx_alignerList.SelectedIndex != -1)
            {
                if (lbx_alignerList.Controls.Count > 0)
                {
                    for (int i = 0; i < gbx_aligner.Controls.Count; i++)
                    {
                        gbx_aligner.Controls[i].Dispose();
                    }
                }
                gbx_aligner.Controls.Clear();
                cAlignerManage.GetAligner(lbx_alignerList.SelectedIndex).Init();
                gbx_aligner.Controls.Add(cAlignerManage.GetAligner(lbx_alignerList.SelectedIndex).GetForm());
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (cbx_alignerType.SelectedIndex != -1 && txt_name.Text != string.Empty)
            {
                cAlignerManage.AddAligner((AlignerType)cbx_alignerType.SelectedIndex, txt_name.Text);
                lbx_alignerList.Items.Add(txt_name.Text);
            }
        }

        private void btn_del_Click(object sender, EventArgs e)
        {
            if (lbx_alignerList.SelectedIndex != -1)
            {
                cAlignerManage.RemoveAdapter(lbx_alignerList.SelectedIndex);
                lbx_alignerList.Items.RemoveAt(lbx_alignerList.SelectedIndex);
            }
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            cAlignerManage.Save();
        }
    }
}
