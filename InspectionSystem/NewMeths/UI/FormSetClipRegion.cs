using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace InspectionSystem.UI
{
    public partial class FormSetClipRegion : UserControl
    {
        public FormSetClipRegion(VisionInspectPlat inspectPlat,VisionInspectItem inspectItem, VisionInspectDieType dieType, VisionInspectDie die, CartoonRegion region)
        {
            InitializeComponent();
            this.inspectPlat = inspectPlat;
            this.inspectItem = inspectItem;
            globalDieType = dieType;
            globalDie = die;
            this.inspectRegion = region;
            regionName = region.RegionName;
            Init();
        }
        VisionInspectPlat inspectPlat;
        VisionInspectItem inspectItem;
        VisionInspectDieType globalDieType;
        VisionInspectDie globalDie;
        CartoonRegion inspectRegion;
        public string regionName;
        private void Init()
        {
            foreach (var item in inspectPlat.InspectItems)
            {
                StringBuilder itemName = new StringBuilder();
                //表示在同一检测项上，在该检测项后面的不给予理会
                if (item.InspectItemName == inspectItem.InspectItemName)
                {
                    foreach (var dieType in item.dieTypes)
                    {
                        if (dieType.DieTypeName == globalDieType.DieTypeName)
                        {
                            foreach (var die in dieType.Dies)
                            {
                                foreach (var inspectRegion in die.regions)
                                {
                                    if (inspectRegion.RegionName != this.inspectRegion.RegionName)
                                    {
                                        if (inspectRegion is CartoonRegion)
                                        {
                                            CartoonRegion cartoonRegion = inspectRegion as CartoonRegion;
                                            foreach (var meth in cartoonRegion.InspectMeths)
                                            {
                                                if (meth is InspectMeths.Meth_RegionCilp)
                                                {
                                                    itemName.Append(item.InspectItemName + "$" + dieType.DieTypeName + "$" + die.DieName + "$" + cartoonRegion.RegionName + "$" + meth.GetBaseParam().MethName);
                                                    cbx_inspectItem.Items.Add(itemName.ToString());
                                                    itemName = new StringBuilder();
                                                }
                                            }
                                        }
                                    }
                                    break;
                                }
                            }
                        }
                    }
                    break;
                }

                foreach (var dieType in item.dieTypes)
                {
                    foreach (var die in dieType.Dies)
                    {
                        foreach (var inspectRegion in die.regions)
                        {
                            if (inspectRegion is CartoonRegion)
                            {
                                CartoonRegion cartoonRegion = inspectRegion as CartoonRegion;
                                foreach (var meth in cartoonRegion.InspectMeths)
                                {
                                    if (meth is InspectMeths.Meth_RegionCilp)
                                    {
                                        itemName.Append(item.InspectItemName + "$" + dieType.DieTypeName + "$" + die.DieName + "$" + cartoonRegion.RegionName + "$" + meth.GetBaseParam().MethName);
                                        cbx_inspectItem.Items.Add(itemName.ToString());
                                        itemName = new StringBuilder();
                                    }
                                }
                            }
                        }
                    }

                }
            }

            ckb_use.Checked = inspectRegion.regionParam.IsUseClipRegion;
            ckb_use.BackColor = inspectRegion.regionParam.RegionColor;
            cbx_inspectItem.SelectedItem = inspectRegion.regionParam.ClipInspectItemName + "$" + inspectRegion.regionParam.ClipInspectDieTypeName + "$" + inspectRegion.regionParam.ClipInspectDieName + "$" + inspectRegion.regionParam.ClipInspectRegionName + "$" + inspectRegion.regionParam.ClipInspectMethName;
        
        }

        #region
        public void SetUse(bool value)
        {
            ckb_use.Checked = value;
        }
        #endregion

        #region

        public bool GetUse()
        {
            return ckb_use.Checked;
        }
        public string GetClipInspectItem()
        {
            if (cbx_inspectItem.SelectedItem!=null)
            {
                return cbx_inspectItem.SelectedItem.ToString();
            }
            else
            {
                return "";
            }
        }
        #endregion
        public void DeleteInspectItem(string value)
        {
            if (cbx_inspectItem.Items.Contains(value))
            {
                cbx_inspectItem.Items.Remove(value);
            }
        }
        public void AddInspectItem(string value)
        {
            if (!cbx_inspectItem.Items.Contains(value))
            {
                cbx_inspectItem.Items.Add(value);
            }
        }

        private void FormSetClipRegion_Load(object sender, EventArgs e)
        {

        }
    }
}
