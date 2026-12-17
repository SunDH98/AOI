using DataStructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WaferDisp;

namespace OutReportManager
{
    public partial class FormCombineCheckSet : Form
    {
        public FormCombineCheckSet(CombineCheckParamCol combineCheckParamCol,List<MapFormatSetting> mapFormatSettings)
        {
            InitializeComponent();
            string[] datas = Enum.GetNames(typeof(OutReportManager.CombinecCheckType));
            cbx_checkType.DataSource = datas;
            datas = Enum.GetNames(typeof(OutReportManager.空洞位置自检类型));
            cbx_emptyCheckType.DataSource = datas;

            this.mapFormatSettings = mapFormatSettings;
            mCombineCheckParamCol = combineCheckParamCol;
            btn_save.Visible = true;
            CombineCheckParams = combineCheckParamCol.combineCheckParams;
            Init();
        }
        CombineCheckParamCol mCombineCheckParamCol;
        List<CombineCheckParam> CombineCheckParams;
        CombineCheckParam selectCombineCheckParam;
        CheckHoleArea selectCheckHole;
        List<MapFormatSetting> mapFormatSettings;
        public void UpdateForm(CombineCheckParamCol combineCheckParams)
        {
            try
            {
                CombineCheckParams = combineCheckParams.combineCheckParams;
                Init();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        public void Init()
        {
            gbx_holeCheckParam.Visible = false;
            gbx_holeLockParam.Visible = false;
            lbx_checkParams.Items.Clear();
            lbx_holeCols.DataSource = null;
            gbx_holeCheckParam.Dock = DockStyle.Fill;
            gbx_holeCheckParam.Visible = false;
            gbx_holeLockParam.Dock = DockStyle.Fill;
            gbx_holeLockParam.Visible = false;
            gbx_overlapCheckParam.Dock = DockStyle.Fill;
            gbx_overlapCheckParam.Visible = false;

            cbx_checkType.SelectedText = null;

            foreach (CombineCheckParam item in CombineCheckParams)
            {
                lbx_checkParams.Items.Add(item.Name);
            }
            waferGrid.SelectedChipChanged += WaferDetailShow;
        }
        public void WaferDetailShow(DataStructureBase.TwoDIndex dIndex)
        {

            txt_x.Text = dIndex.row.ToString();
            txt_y.Text = dIndex.col.ToString();
        }
        private void btn_add_Click(object sender, EventArgs e)
        {
            string name = "第" + (CombineCheckParams.Count + 1) + "项";
            CombineCheckParams.Add(new CombineCheckParam(name));
            lbx_checkParams.Items.Add(name);
        }

        private void btn_del_Click(object sender, EventArgs e)
        {
            if (lbx_checkParams.SelectedIndex != -1)
            {
                CombineCheckParams.RemoveAt(lbx_checkParams.SelectedIndex);
                lbx_checkParams.Items.RemoveAt(lbx_checkParams.SelectedIndex);
             
            }
        }

        private void lbx_checkParams_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbx_checkParams.SelectedIndex != -1)
            {
                selectCombineCheckParam = CombineCheckParams[lbx_checkParams.SelectedIndex];

                int num = lbx_checkParams.SelectedIndex - mapFormatSettings.Count;
                for (int i = 0; i < num + 1; i++)
                {
                    mapFormatSettings.Add(new MapFormatSetting());
                }
                waferGrid.SetMapConfig(mapFormatSettings[lbx_checkParams.SelectedIndex]);

                cbx_enable.Checked = selectCombineCheckParam.Enable;



                cbx_checkType.SelectedItem = null;
              
                cbx_checkType.SelectedText = selectCombineCheckParam.CombinecCheckType.ToString();
                cbx_checkType.SelectedItem = selectCombineCheckParam.CombinecCheckType.ToString();



                cbx_emptyCheckType.SelectedItem = null;
                cbx_emptyCheckType.SelectedText = selectCombineCheckParam.emptyHoleCheckType.ToString();
                cbx_emptyCheckType.SelectedItem = selectCombineCheckParam.emptyHoleCheckType.ToString();

                cbx_localMarkJudgeType.SelectedItem = null;
                cbx_localMarkJudgeType.SelectedText = selectCombineCheckParam.固定空洞判断方式.ToString();
                cbx_localMarkJudgeType.SelectedItem = selectCombineCheckParam.固定空洞判断方式.ToString();


                nud_startJudgeNum.Value = selectCombineCheckParam.CombineCheckNum;


                lbx_holeCols.DataSource = selectCombineCheckParam.checkHoleAreas;
                lbx_holeCols.DisplayMember = "Name";


                nud_binIndex.Value = selectCombineCheckParam.BinIndex;
                nud_rowIndex.Value = selectCombineCheckParam.RowIndex;
                nud_colIndex.Value = selectCombineCheckParam.ColIndex;
                nud_startIndex.Value = selectCombineCheckParam.StartIndex;


                nud_borderSize.Value = selectCombineCheckParam.BorderRemove;
                nud_holeNum.Value = selectCombineCheckParam.MarkArea;
              
                cbx_SetNGWhenEmptyless.Checked = selectCombineCheckParam.SetEmptyWhenEmptyless;
                nud_cryRation.Value = Convert.ToDecimal(selectCombineCheckParam.NumRation);


                nud_overlap.Value = (decimal)selectCombineCheckParam.AllowOverLap;

                gbx_param.Visible = true;
                cbx_checkType_SelectedIndexChanged(null, null);
            }
        }

        private void lbx_holeCols_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbx_holeCols.SelectedIndex != -1 && selectCombineCheckParam != null)
            {
                selectCheckHole = selectCombineCheckParam.checkHoleAreas[lbx_holeCols.SelectedIndex];
                dtgv_points.Rows.Clear();
                foreach (var item in selectCheckHole.checkChipPoints)
                {
                    dtgv_points.Rows.Add(new object[] { item.Row, item.Col });
                }

                List<RegionPoint> regionPoints = GetShowRegionPoint(new BindingList<CheckHoleArea>() { selectCheckHole });
                waferGrid.SetMarkData(regionPoints);
                waferGrid.UpdateMap();
            }
        }

        private void btn_getHoleAreas_Click(object sender, EventArgs e)
        {
            if (selectCombineCheckParam != null)
            {
                List<List<DataStructureBase.ChipInfoBase>> holes = MapProcess.GetHoleNumEx(waferGrid.Wafer_chipdata, Convert.ToInt32(nud_filterHoleArea.Value), 3);
                selectCombineCheckParam.checkHoleAreas.Clear();
                int index = 1;
                foreach (var item in holes)
                {
                    CheckHoleArea checkHoleArea = new CheckHoleArea(index.ToString());
                    foreach (var data in item)
                    {
                        checkHoleArea.checkChipPoints.Add(new CheckChipPoint() {  Row = data.m_waferrow, Col = data.m_wafercol });
                    }
                    selectCombineCheckParam.checkHoleAreas.Add(checkHoleArea);
                    index++;
                }


                List<RegionPoint> regionPoints = GetShowRegionPoint(selectCombineCheckParam.checkHoleAreas);
                waferGrid.SetMarkData(regionPoints);
                waferGrid.UpdateMap();
            }

        }
        public List<RegionPoint> GetShowRegionPoint(BindingList<CheckHoleArea> checkHoleAreas)
        {
            List<RegionPoint> regionPoints = new List<RegionPoint>();
            for (int i = 0; i < checkHoleAreas.Count; i++)
            {
                int startRow = checkHoleAreas[i].checkChipPoints.Min(s => s.Row);
                int startCol = checkHoleAreas[i].checkChipPoints.Min(s => s.Col);
                int endRow = checkHoleAreas[i].checkChipPoints.Max(s => s.Row);
                int endCol = checkHoleAreas[i].checkChipPoints.Max(s => s.Col);

                RegionPoint region = new RegionPoint()
                {
                    startCell = new DataStructureBase.TwoDIndex(startRow, startCol),
                    endCell = new DataStructureBase.TwoDIndex(endRow, endCol)
                };
                regionPoints.Add(region);
            }
            return regionPoints;
        }

        private void cbx_checkType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (selectCombineCheckParam!=null&& cbx_checkType.SelectedItem!=null)
            {
                if(cbx_checkType.SelectedItem.ToString() == CombinecCheckType.固定空洞位检测.ToString())
                {
                    selectCombineCheckParam.CombinecCheckType = CombinecCheckType.固定空洞位检测;
                    gbx_holeCheckParam.Visible = false;
                    gbx_holeLockParam.Visible = true;
                    gbx_overlapCheckParam.Visible = false;
                }
                else if (cbx_checkType.SelectedItem.ToString() == CombinecCheckType.空洞位置自检.ToString())
                {
                    selectCombineCheckParam.CombinecCheckType = CombinecCheckType.空洞位置自检;
                    gbx_holeCheckParam.Visible = true;
                    gbx_holeLockParam.Visible = false;
                    gbx_overlapCheckParam.Visible = false;
                }
                else if (cbx_checkType.SelectedItem.ToString() == CombinecCheckType.Map重合度检测.ToString())
                {
                    selectCombineCheckParam.CombinecCheckType = CombinecCheckType.Map重合度检测;
                    gbx_holeCheckParam.Visible = false;
                    gbx_holeLockParam.Visible = false;
                    gbx_overlapCheckParam.Visible = true;
                }
            }
  
        }

        private void btn_delHole_Click(object sender, EventArgs e)
        {
            if (lbx_holeCols.SelectedIndex != -1 && selectCheckHole != null)
            {
                selectCombineCheckParam.checkHoleAreas.Remove(selectCheckHole);
            }
        }

        private void btn_loadFile_Click(object sender, EventArgs e)
        {

            List<ChipInfo> chipInfos = new List<ChipInfo>();
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "txt|*.txt|csv|*.csv";
            openFileDialog.FilterIndex = 2;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string path = openFileDialog.FileName;

                if (File.Exists(path))
                {
                    using (StreamReader sr = new StreamReader(path))
                    {
                        string text;
                        int rowIndex = 0;
                        while (!sr.EndOfStream)
                        {
                            int x;
                            int y;
                            string bin = "0";
                            text = sr.ReadLine();

                            string[] strArray = text.Split(',');

                            //到了读取点测档的晶粒数据的地方
                            if ((rowIndex >= nud_startIndex.Value) && (text != ""))
                            {

                                if ((strArray.Length != 0) && (strArray.Length >= 3)) //要读取X，Y，Bin的值，所以大于3
                                {

                                    x = Convert.ToInt32(strArray[Convert.ToInt32(nud_rowIndex.Value)]); //行值
                                    y = Convert.ToInt32(strArray[Convert.ToInt32(nud_colIndex.Value)]); //列值
                                    bin = strArray[Convert.ToInt32(nud_binIndex.Value)]; //Bin值


                                    bin = new string(bin.Where(char.IsDigit).ToArray());

                                
                                    ChipInfo chip = new ChipInfo(x, y);
                                    chip.m_Bin = Convert.ToInt32(bin);

                                    chipInfos.Add(chip);

                                }
                               
                            }
                            rowIndex++;
                        }

                    }

                    waferGrid.UpdateMap(chipInfos.Cast<DataStructureBase.ChipInfoBase>().ToList());
                }
            }
        }

        private void nud_rowIndex_ValueChanged(object sender, EventArgs e)
        {
            if (selectCombineCheckParam!=null)
            {
                selectCombineCheckParam.RowIndex = Convert.ToInt32(nud_rowIndex.Value.ToString());
            }
        }

        private void nud_colIndex_ValueChanged(object sender, EventArgs e)
        {
            if (selectCombineCheckParam != null)
            {
                selectCombineCheckParam.ColIndex = Convert.ToInt32(nud_colIndex.Value.ToString());
            }
        }

        private void nud_binIndex_ValueChanged(object sender, EventArgs e)
        {
            if (selectCombineCheckParam != null)
            {
                selectCombineCheckParam.BinIndex = Convert.ToInt32(nud_binIndex.Value.ToString());
            }
        }

        private void nud_startIndex_ValueChanged(object sender, EventArgs e)
        {
            if (selectCombineCheckParam != null)
            {
                selectCombineCheckParam.StartIndex = Convert.ToInt32(nud_startIndex.Value.ToString());
            }

        }

        private void cbx_enable_CheckedChanged(object sender, EventArgs e)
        {
            if (selectCombineCheckParam!=null)
            {
                selectCombineCheckParam.Enable = cbx_enable.Checked;
            }
        }

       

        private void nud_holeNum_ValueChanged(object sender, EventArgs e)
        {
            if (selectCombineCheckParam!=null)
            {
                selectCombineCheckParam.MarkArea = Convert.ToInt32(nud_holeNum.Value);
            }
        }

        private void nud_borderSize_ValueChanged(object sender, EventArgs e)
        {
            if (selectCombineCheckParam != null)
            {
                selectCombineCheckParam.BorderRemove = Convert.ToInt32(nud_borderSize.Value);
            }
        }

      

        private void nud_startJudgeNum_ValueChanged(object sender, EventArgs e)
        {
            if (selectCombineCheckParam!=null)
            {
                selectCombineCheckParam.CombineCheckNum = Convert.ToInt64(nud_startJudgeNum.Value);
            }
        }

        private void cbx_SetNGWhenEmptyless_CheckedChanged(object sender, EventArgs e)
        {
            if (selectCombineCheckParam != null)
            {
                selectCombineCheckParam.SetEmptyWhenEmptyless = cbx_SetNGWhenEmptyless.Checked;
            }
        }

        private void nud_overlap_ValueChanged(object sender, EventArgs e)
        {
            if (selectCombineCheckParam != null)
            {
                selectCombineCheckParam.AllowOverLap = Convert.ToDouble(nud_overlap.Value);
            }
        }

        private void nud_judgeNum_ValueChanged(object sender, EventArgs e)
        {
            if (selectCombineCheckParam != null)
            {
                selectCombineCheckParam.JudgeHoleNum = Convert.ToInt32(nud_judgeNum.Value);
            }
        }

        private void btn_setholePoint_Click(object sender, EventArgs e)
        {
            if (selectCombineCheckParam != null)
            {
                if (lbx_holeCols.SelectedIndex != -1)
                {
                    if (txt_x.Text != string.Empty && txt_y.Text != string.Empty)
                    {
                        int index = lbx_holeCols.SelectedIndex;
                        CheckHoleArea checkHoleArea = selectCombineCheckParam.checkHoleAreas[index];
                        int row = 0;
                        int col = 0;

                        try
                        {
                            row = Convert.ToInt32(txt_x.Text);
                            col = Convert.ToInt32(txt_y.Text);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("请检查输入坐标是否有误！！" + ex.Message);
                            return;
                        }
                        checkHoleArea.checkChipPoints.Add(new CheckChipPoint() { Row = row, Col = col });
                        lbx_holeCols.SelectedIndex = 0;
                        lbx_holeCols.SelectedIndex = index;

                    }
                }
                else
                {
                    MessageBox.Show("未选择要加入的空洞区");
                }
            }
        }

        private void cbx_emptyCheckType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (selectCombineCheckParam != null && cbx_emptyCheckType.SelectedItem != null)
            {
                if (cbx_emptyCheckType.SelectedItem.ToString() == 空洞位置自检类型.合档后空洞区宽高.ToString())
                {
                    selectCombineCheckParam.emptyHoleCheckType = 空洞位置自检类型.合档后空洞区宽高;

                }
                else if (cbx_emptyCheckType.SelectedItem.ToString() == 空洞位置自检类型.合档后多余晶粒数目占比.ToString())
                {
                    selectCombineCheckParam.emptyHoleCheckType = 空洞位置自检类型.合档后多余晶粒数目占比;
                }

            }
        }

        private void nud_cryRation_ValueChanged(object sender, EventArgs e)
        {
            if (selectCombineCheckParam != null)
            {
                selectCombineCheckParam.NumRation = Convert.ToDouble(nud_cryRation.Value);
            }
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (mCombineCheckParamCol.SaveParamSelf())
            {
                MessageBox.Show("合档自检参数保存完成!!");
            }
            else
            {
                MessageBox.Show("合档自检参数保存失败");
            }
        }

        private void btn_addHoleArea_Click(object sender, EventArgs e)
        {
            var regions = waferGrid.GetSelectRegion();
            if (regions.Count>0)
            {
               
                foreach (var region in regions)
                {

                    CheckHoleArea checkHoleArea = new CheckHoleArea((selectCombineCheckParam.checkHoleAreas.Count + 1).ToString());

                    for (int i = region.startCell.row; i < region.endCell.row+1; i++)
                    {
                        for (int j = region.startCell.col; j < region.endCell.col+1; j++)
                        {
                            checkHoleArea.checkChipPoints.Add(new CheckChipPoint() { Row = i, Col = j });
                        }
                    }

                    selectCombineCheckParam.checkHoleAreas.Add(checkHoleArea);

                }
                
            }
            else
            {
                MessageBox.Show("未获取到区域");
            }
        }

        private void nud_borderSizeFilter_ValueChanged(object sender, EventArgs e)
        {
            if (selectCombineCheckParam != null)
            {
                selectCombineCheckParam.BorderSizeFilter = Convert.ToInt32(nud_borderSizeFilter.Value);
            }
        }

        private void nud_errorMarkRation_ValueChanged(object sender, EventArgs e)
        {
            if (selectCombineCheckParam != null)
            {
                selectCombineCheckParam.ErrorMarkRation = Convert.ToDouble(nud_errorMarkRation.Value);
            }
        }
    }
}
