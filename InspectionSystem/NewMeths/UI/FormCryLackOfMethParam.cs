using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HalconDotNet;

namespace InspectionSystem.UI
{
    public partial class FormCryLackOfMethParam : UserControl
    {
        public FormCryLackOfMethParam()
        {
            InitializeComponent();
        }

        public FormCryLackOfMethParam(InspectMeths.InspectParam inspectParam)
        {
            InitializeComponent();
            if (inspectParam is InspectMeths.CryStalLackOfInspectParam)
            {
                CryStalLackOfInspectParam = inspectParam as InspectMeths.CryStalLackOfInspectParam;
                SetParam();
            }

        }
        /// <summary>
        /// 检测参数
        /// </summary>
        InspectMeths.CryStalLackOfInspectParam CryStalLackOfInspectParam=new InspectMeths.CryStalLackOfInspectParam();

        /// <summary>
        /// 参数设置
        /// </summary>
        private void SetParam()
        {
            for (int i = 0; i < gbx_LackOfLookType.Controls.Count; i++)
            {
                RadioButton radioButton = (RadioButton)gbx_LackOfLookType.Controls[i];
                if (radioButton.TabIndex == CryStalLackOfInspectParam.LackOfLookType)
                {
                    radioButton.Checked = true;
                    break;
                }
            }
            ckb_useCryLackOf.Checked = (CryStalLackOfInspectParam.FutionMode & 0x01) != 0 ? true : false;
            txt_cryLackOfFilterSizeMin.Text = CryStalLackOfInspectParam.FilterSizeMin.ToString();
            txt_cryLackOfFilterSizeMax.Text = CryStalLackOfInspectParam.FilterSizeMax.ToString();
            txt_cryLackOfRa.Text = CryStalLackOfInspectParam.Ra.ToString();
            txt_cryLackOfRb.Text = CryStalLackOfInspectParam.Rb.ToString();
            txt_cryLackOfCompactness.Text = CryStalLackOfInspectParam.Compactness.ToString();
            txt_cryLackOfConvexity.Text = CryStalLackOfInspectParam.Convenity.ToString(); 
            txt_cryLackOfSigma.Text = CryStalLackOfInspectParam.Sigma.ToString();
            txt_cryLackOfHeight.Text = CryStalLackOfInspectParam.Height.ToString();
            txt_cryLackOfLow.Text = CryStalLackOfInspectParam.Low.ToString();
            nud_cryLackOfSizeMin.Value = Convert.ToDecimal(CryStalLackOfInspectParam.CrySizeMin);
            nud_cryLackOfSizeMax.Value = Convert.ToDecimal(CryStalLackOfInspectParam.CrySizeMax);
            nud_cryLackOfEro.Value = Convert.ToDecimal(CryStalLackOfInspectParam.EroSize);
            nud_cryLackOfTMin.Value = Convert.ToDecimal(CryStalLackOfInspectParam.TMin);
            nud_cryLackOfTMax.Value = Convert.ToDecimal(CryStalLackOfInspectParam.TMax);
            nud_cryLackOfDilaSize.Value = Convert.ToDecimal(CryStalLackOfInspectParam.DilaSize);
            cbx_getLineType.SelectedItem = CryStalLackOfInspectParam.GetLinePolarity;
        }

        /// <summary>
        /// 参数保存
        /// </summary>
        public void SaveParam()
        {
            for (int i = 0; i < gbx_LackOfLookType.Controls.Count; i++)
            {
                RadioButton radioButton = (RadioButton)gbx_LackOfLookType.Controls[i];
                if (radioButton.Checked)
                {
                    CryStalLackOfInspectParam.LackOfLookType = radioButton.TabIndex;
                }
            }
            CryStalLackOfInspectParam.FutionMode = ckb_useCryLackOf.Checked ? CryStalLackOfInspectParam.FutionMode | (0x01) : CryStalLackOfInspectParam.FutionMode & (0xFE);
            CryStalLackOfInspectParam.FilterSizeMin = Convert.ToDouble(txt_cryLackOfFilterSizeMin.Text);
            CryStalLackOfInspectParam.FilterSizeMax = Convert.ToDouble(txt_cryLackOfFilterSizeMax.Text);
            CryStalLackOfInspectParam.Ra= Convert.ToDouble(txt_cryLackOfRa.Text);
            CryStalLackOfInspectParam.Rb = Convert.ToDouble(txt_cryLackOfRb.Text);
            CryStalLackOfInspectParam.Compactness= Convert.ToDouble(txt_cryLackOfCompactness.Text);
            CryStalLackOfInspectParam.Convenity = Convert.ToDouble(txt_cryLackOfConvexity.Text);
            CryStalLackOfInspectParam.Sigma = Convert.ToDouble(txt_cryLackOfSigma.Text);
            CryStalLackOfInspectParam.Height= Convert.ToDouble(txt_cryLackOfHeight.Text);
            CryStalLackOfInspectParam.Low= Convert.ToDouble(txt_cryLackOfLow.Text);
            CryStalLackOfInspectParam.CrySizeMin = Convert.ToDouble(nud_cryLackOfSizeMin.Value);
            CryStalLackOfInspectParam.CrySizeMax = Convert.ToDouble(nud_cryLackOfSizeMax.Value);
            CryStalLackOfInspectParam.EroSize = Convert.ToDouble(nud_cryLackOfEro.Value);
            CryStalLackOfInspectParam.TMin = Convert.ToDouble(nud_cryLackOfTMin.Value);
            CryStalLackOfInspectParam.TMax = Convert.ToDouble(nud_cryLackOfTMax.Value);
            CryStalLackOfInspectParam.DilaSize = Convert.ToDouble(nud_cryLackOfDilaSize.Value);
            CryStalLackOfInspectParam.GetLinePolarity = cbx_getLineType.SelectedItem.ToString();
            //return CryStalLackOfInspectParam;

        }



        #region 参数设置
        public void SetLackOfLookType(int index)
        {
            for (int i = 0; i < gbx_LackOfLookType.Controls.Count; i++)
            {
                RadioButton radioButton = (RadioButton)gbx_LackOfLookType.Controls[i];
                if (radioButton.TabIndex == index)
                {
                    radioButton.Checked = true;
                    break;
                }
            }
        }

        public void SetUse(bool value)
        {
            ckb_useCryLackOf.Checked = value;
        }

        public void SetFilterSizeMin(string value)
        {
            txt_cryLackOfFilterSizeMin.Text = value;
        }
        public void SetFilterSizeMax(string value)
        {
            txt_cryLackOfFilterSizeMax.Text = value;
        }
        public void SetRa(string value)
        {
            txt_cryLackOfRa.Text = value;
        }
        public void SetRb(string value)
        {
            txt_cryLackOfRb.Text = value;
        }
        public void SetCompactness(string value)
        {
            txt_cryLackOfCompactness.Text = value;
        }
        public void SetConvexity(string value)
        {
            txt_cryLackOfConvexity.Text = value;
        }
        public void SetSigma(string value)
        {
            txt_cryLackOfSigma.Text = value;
        }
        public void SetHeight(string value)
        {
            txt_cryLackOfHeight.Text = value;
        }
        public void SetLow(string value)
        {
            txt_cryLackOfLow.Text = value;
        }
        public void SetSizeMin(string value)
        {
            nud_cryLackOfSizeMin.Value = Convert.ToDecimal(value);
        }
        public void SetSizeMax(string value)
        {
            nud_cryLackOfSizeMax.Value = Convert.ToDecimal(value);
        }
        public void SetEro(string value)
        {
            nud_cryLackOfEro.Value = Convert.ToDecimal(value);
        }
        public void SetTMin(string value)
        {
            nud_cryLackOfTMin.Value = Convert.ToDecimal(value);
        }
        public void SetTMax(string value)
        {
            nud_cryLackOfTMax.Value = Convert.ToDecimal(value);
        }
        public void SetDilaSize(string value)
        {
            nud_cryLackOfDilaSize.Value = Convert.ToDecimal(value);
        }

        #endregion

        #region 参数获取
        public int GetLackOfLookType()
        {
            for (int i = 0; i < gbx_LackOfLookType.Controls.Count; i++)
            {
                RadioButton radioButton = (RadioButton)gbx_LackOfLookType.Controls[i];
                if (radioButton.Checked)
                {
                    return radioButton.TabIndex;
                }
            }
            return 0;
        }
        public bool GetUse()
        {
            return ckb_useCryLackOf.Checked;
        }
        public string GetFilterSizeMin()
        {
            return txt_cryLackOfFilterSizeMin.Text;
        }
        public string GetFilterSizeMax()
        {
            return txt_cryLackOfFilterSizeMax.Text;
        }
        public string GetRa()
        {
            return txt_cryLackOfRa.Text;
        }
        public string GetRb()
        {
            return txt_cryLackOfRb.Text;
        }
        public string GetCompactness()
        {
            return txt_cryLackOfCompactness.Text;
        }
        public string GetConvexity()
        {
            return txt_cryLackOfConvexity.Text;
        }
        public string GetSigma()
        {
            return txt_cryLackOfSigma.Text;
        }
        public string GetHeight()
        {
            return txt_cryLackOfHeight.Text;
        }
        public string GetLow()
        {
            return txt_cryLackOfLow.Text;
        }

        public string GetSizeMin()
        {
           return nud_cryLackOfSizeMin.Value.ToString();
        }
        public string GetSizeMax()
        {
           return nud_cryLackOfSizeMax.Value.ToString();
        }
        public string GetEro()
        {
            return nud_cryLackOfEro.Value.ToString();
        }
        public string GetTMin()
        {
           return nud_cryLackOfTMin.Value.ToString();
        }
        public string GetTMax()
        {
            return nud_cryLackOfTMax.Value.ToString();
        }
        public string GetDilaSize()
        {
            return nud_cryLackOfDilaSize.Value.ToString();
        }
        #endregion

        private void btn_cal_Click(object sender, EventArgs e)
        {
            HTuple Low, Height, Sigma;
            calculate_lines_gauss_parameters(Convert.ToDouble(txt_CryMaxLength.Text), Convert.ToDouble(txt_CryContrast.Text), out Sigma, out Low, out Height);
            txt_cryLackOfSigma.Text = Sigma.ToString();
            txt_cryLackOfLow.Text = Low.ToString();
            txt_cryLackOfHeight.Text = Height.ToString();
        }

        public void calculate_lines_gauss_parameters(HTuple hv_MaxLineWidth, HTuple hv_Contrast,out HTuple hv_Sigma, out HTuple hv_Low, out HTuple hv_High)
        {
            // Local iconic variables 

            // Local control variables 

            HTuple hv_ContrastHigh = null, hv_ContrastLow = new HTuple();
            HTuple hv_HalfWidth = null, hv_Help = null;
            HTuple hv_MaxLineWidth_COPY_INP_TMP = hv_MaxLineWidth.Clone();

            // Initialize local and output iconic variables 
            //Check control parameters
            if ((int)(new HTuple((new HTuple(hv_MaxLineWidth_COPY_INP_TMP.TupleLength())).TupleNotEqual(
                1))) != 0)
            {
                throw new HalconException("Wrong number of values of control parameter: 1");
            }
            if ((int)(((hv_MaxLineWidth_COPY_INP_TMP.TupleIsNumber())).TupleNot()) != 0)
            {
                throw new HalconException("Wrong type of control parameter: 1");
            }
            if ((int)(new HTuple(hv_MaxLineWidth_COPY_INP_TMP.TupleLessEqual(0))) != 0)
            {
                throw new HalconException("Wrong value of control parameter: 1");
            }
            if ((int)((new HTuple((new HTuple(hv_Contrast.TupleLength())).TupleNotEqual(1))).TupleAnd(
                new HTuple((new HTuple(hv_Contrast.TupleLength())).TupleNotEqual(2)))) != 0)
            {
                throw new HalconException("Wrong number of values of control parameter: 2");
            }
            if ((int)(new HTuple(((((hv_Contrast.TupleIsNumber())).TupleMin())).TupleEqual(
                0))) != 0)
            {
                throw new HalconException("Wrong type of control parameter: 2");
            }
            //Set and check ContrastHigh
            hv_ContrastHigh = hv_Contrast[0];
            if ((int)(new HTuple(hv_ContrastHigh.TupleLess(0))) != 0)
            {
                throw new HalconException("Wrong value of control parameter: 2");
            }
            //Set or derive ContrastLow
            if ((int)(new HTuple((new HTuple(hv_Contrast.TupleLength())).TupleEqual(2))) != 0)
            {
                hv_ContrastLow = hv_Contrast[1];
            }
            else
            {
                hv_ContrastLow = hv_ContrastHigh / 3.0;
            }
            //Check ContrastLow
            if ((int)(new HTuple(hv_ContrastLow.TupleLess(0))) != 0)
            {
                throw new HalconException("Wrong value of control parameter: 2");
            }
            if ((int)(new HTuple(hv_ContrastLow.TupleGreater(hv_ContrastHigh))) != 0)
            {
                throw new HalconException("Wrong value of control parameter: 2");
            }
            //
            //Calculate the parameters Sigma, Low, and High for lines_gauss
            if ((int)(new HTuple(hv_MaxLineWidth_COPY_INP_TMP.TupleLess((new HTuple(3.0)).TupleSqrt()
                ))) != 0)
            {
                //Note that LineWidthMax < sqrt(3.0) would result in a Sigma < 0.5,
                //which does not make any sense, because the corresponding smoothing
                //filter mask would be of size 1x1.
                //To avoid this, LineWidthMax is restricted to values greater or equal
                //to sqrt(3.0) and the contrast values are adapted to reflect the fact
                //that lines that are thinner than sqrt(3.0) pixels have a lower contrast
                //in the smoothed image (compared to lines that are sqrt(3.0) pixels wide).
                hv_ContrastLow = (hv_ContrastLow * hv_MaxLineWidth_COPY_INP_TMP) / ((new HTuple(3.0)).TupleSqrt()
                    );
                hv_ContrastHigh = (hv_ContrastHigh * hv_MaxLineWidth_COPY_INP_TMP) / ((new HTuple(3.0)).TupleSqrt()
                    );
                hv_MaxLineWidth_COPY_INP_TMP = (new HTuple(3.0)).TupleSqrt();
            }
            //Convert LineWidthMax and the given contrast values into the input parameters
            //Sigma, Low, and High required by lines_gauss
            hv_HalfWidth = hv_MaxLineWidth_COPY_INP_TMP / 2.0;
            hv_Sigma = hv_HalfWidth / ((new HTuple(3.0)).TupleSqrt());
            hv_Help = ((-2.0 * hv_HalfWidth) / (((new HTuple(6.283185307178)).TupleSqrt()) * (hv_Sigma.TuplePow(
                3.0)))) * (((-0.5 * (((hv_HalfWidth / hv_Sigma)).TuplePow(2.0)))).TupleExp());
            hv_High = ((hv_ContrastHigh * hv_Help)).TupleFabs();
            hv_Low = ((hv_ContrastLow * hv_Help)).TupleFabs();

            return;
        }

        private void FormCryLackOfParam_Load(object sender, EventArgs e)
        {

        }
    }

}
