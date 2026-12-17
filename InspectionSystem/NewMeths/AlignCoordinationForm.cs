using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace InspectionSystem
{
    public partial class AlignCoordinationForm : Form
    {

        public AlignCoordinationForm(InspectionSystem.VisionInspectPlat inspectPlat)
        {
            InitializeComponent();
            InspectPlat = inspectPlat;
            Init();
        }

        VisionInspectPlat InspectPlat;
        VisionInspectItem InspectItem;
   

        private bool Init()
        {
            try
            {
                foreach (var item in InspectPlat.InspectItems)
                {
                    if (item.inspectItemParam.UseToMatch)
                    {
                        txt_matchItemName.Text = item.InspectItemName;
                        InspectItem = item;
                        break;
                    }
                }
                int num = 0;
                int locaX = 10;
                int locaY = 20;
                foreach (var item in InspectItem.matchMeth.GetMatchParam().MatchDiffs)
                {
                    RadioButton radioButton = new RadioButton();
                    radioButton.Width = 120;
                    radioButton.Text = item.InspectItemName;
                    radioButton.CheckedChanged += rbtn_InspectItem_CheckedChanged;
                    locaX = 10 + 130 * num;
                    radioButton.Location = new Point(locaX, locaY);
                    gbx_inspectItem.Controls.Add(radioButton);
                    num++;
                }

                txt_baseRow.Text = InspectItem.matchMeth.GetMatchParam().MatchBaseLocaRow.ToString();
                txt_baseColumn.Text = InspectItem.matchMeth.GetMatchParam().MatchBaseLocaCol.ToString();
                txt_baseAngle.Text = InspectItem.matchMeth.GetMatchParam().MatchBaseLocaPhi.ToString();

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        private void rbtn_InspectItem_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radioButton = (RadioButton)sender;
            if (radioButton.Checked)
            {
                foreach (var item in InspectItem.matchMeth.GetMatchParam().MatchDiffs)
                {
                    if (item.InspectItemName == radioButton.Text)
                    {
                        nud_rowDeviation.Value = (decimal)item.RowDiff;
                        nud_colDeviation.Value = (decimal)item.ColumnDiff;

                        double angleDevia = (item.AngleDiff * (180 / Math.PI));
                        nud_AngleRadDeviation.Value = (decimal)angleDevia;
                    }
                }

            }
          

        }

        private void AlignCoordinationForm_Load(object sender, EventArgs e)
        {
            tip_tip.IsBalloon = true;
            tip_tip.SetToolTip(nud_rowDeviation, "+值:卡通图向上偏移，-值:卡通图向下偏移，单位：Pixel(像素)");
            tip_tip.SetToolTip(nud_colDeviation, "+值:卡通图向左偏移，-值:卡通图向右偏移，单位：Pixel(像素)");
            tip_tip.SetToolTip(nud_AngleRadDeviation, "+值:卡通图顺时针偏移，-值:卡通图逆时针偏移，单位：°(角度)");
        }

        private void Save_Button_Click_1(object sender, EventArgs e)
        {
            if (cbx_SaveAllSame.Checked)
            {
                foreach (var item in InspectItem.matchMeth.GetMatchParam().MatchDiffs)
                {
                    item.RowDiff = Convert.ToDouble(nud_rowDeviation.Value);
                    item.ColumnDiff = Convert.ToDouble(nud_colDeviation.Value);
                    double angleDevia = ((double)nud_AngleRadDeviation.Value) * (Math.PI / 180);
                    item.AngleDiff = angleDevia;
                }
            }
            else
            {
                for (int i = 0; i < gbx_inspectItem.Controls.Count; i++)
                {
                    RadioButton radioButton = (RadioButton)gbx_inspectItem.Controls[i];
                    if (radioButton.Checked)
                    {
                        foreach (var item in InspectItem.matchMeth.GetMatchParam().MatchDiffs)
                        {
                            if (item.InspectItemName == radioButton.Text)
                            {
                                item.RowDiff = Convert.ToDouble(nud_rowDeviation.Value);
                                item.ColumnDiff = Convert.ToDouble(nud_colDeviation.Value);
                                double angleDevia = ((double)nud_AngleRadDeviation.Value) * (Math.PI / 180);
                                item.AngleDiff = angleDevia;
                                break;
                            }
                        }
                    }
                }
            }
            
            InspectItem.SaveParam();
        }

        private void cbx_SaveAllSame_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
