using Bus_EReport;
using DBase_EReport;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MasterFiles_AnalysisReports_rpt_PrimarySale_Multi_Mnth_StockistWise : System.Web.UI.Page
{
    DataSet dsDoctor = null;
    string sMode = string.Empty;
    string sf_code = string.Empty;
    string FMonth = string.Empty;
    string FYear = string.Empty;
    string TMonth = string.Empty;
    string TYear = string.Empty;
    string div_code = string.Empty;
    string sReturn = string.Empty;
    string Stok_code = string.Empty;
    string StName = string.Empty;
    double Value = 0.0;
    double Value_1 = 0.0;
    double Value_2 = 0.0;
    double Value_3 = 0.0;
    DataSet dsSalesForce = null;
    DataSet dsDoc = null;
    DataSet dsSal = new DataSet();
    string strFieledForceName = string.Empty;
    string sCurrentDate = string.Empty;
    DateTime dtCurrent;
    DataTable dtrowClr = new System.Data.DataTable();
    SalesForce dcrdoc = new SalesForce();
    string sub_code = string.Empty;
    string sHeading; int sReportType;
    string strCase = string.Empty;
    List<int> iLstVstCnt = new List<int>();
    List<int> iLstVstmnt = new List<int>();
    List<int> iLstVstyr = new List<int>();
    string tot = string.Empty;
    string Stockist_Code = string.Empty;
    Double total;
    DataSet dsSub = new DataSet();
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        //sMode = Request.QueryString["cMode"].ToString();
        sf_code = Request.QueryString["sf_code"].ToString();
        FMonth = Request.QueryString["Frm_Month"].ToString();
        FYear = Request.QueryString["Frm_year"].ToString();
        TMonth = Request.QueryString["To_Month"].ToString();
        TYear = Request.QueryString["To_year"].ToString();
        strFieledForceName = Request.QueryString["sf_name"].ToString();
        Stockist_Code = Request.QueryString["Stockist_Code"].ToString();
        //Stok_code = Request.QueryString["Stok_code"].ToString();
        //StName = Request.QueryString["sk_Name"].ToString();
        SalesForce sf = new SalesForce();
        string strFrmMonth = sf.getMonthName(FMonth.Trim());
        string strToMonth = sf.getMonthName(TMonth.Trim());
        lblHead.Text = "Target Vs Sales(Stockist Wise) Report From " + strFrmMonth + " " + FYear + " to " + " " + strToMonth + " " + " " + TYear;
        LblForceName.Text = "Field Force Name : &nbsp;&nbsp;&nbsp;" +
                      "<span style='color:magenta;'>" + strFieledForceName + "</span>";
        //lblstock.Text = "Stockist Name : " + "<span style='font-weight: bold;color:Red;'> " + StName + "</span>";
        SubDivision sb = new SubDivision();
        dsSub = sb.getSub_sf(sf_code);
        if (dsSub.Tables[0].Rows.Count > 0)
        {
            sub_code = dsSub.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

            if (sub_code != "")
            {
                sub_code = sub_code.Remove(sub_code.Length - 1);
            }
        }
        FillReport();
    }


    private void FillReport()
    {
        int months = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth);
        int cmonth = Convert.ToInt32(FMonth);
        int cyear = Convert.ToInt32(FYear);

        int iMn = 0, iYr = 0;
        DataTable dtMnYr = new DataTable();
        dtMnYr.Columns.Add("INX", typeof(int)).AutoIncrement = true;
        dtMnYr.Columns["INX"].AutoIncrementSeed = 1;
        dtMnYr.Columns["INX"].AutoIncrementStep = 1;
        dtMnYr.Columns.Add("MNTH", typeof(int));
        dtMnYr.Columns.Add("YR", typeof(int));

        while (months >= 0)
        {
            if (cmonth == 13)
            {
                cmonth = 01; iMn = cmonth; cyear = cyear + 1; iYr = cyear;
            }
            else
            {
                iMn = cmonth; iYr = cyear;
            }
            dtMnYr.Rows.Add(null, iMn, iYr);
            months--; cmonth++;
        }

        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        string sProc_Name = "";

        sProc_Name = "Target_Vs_Sale_Hq_New_Primary_StockistWiseNew";
        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@Msf_code", sf_code);
        cmd.Parameters.AddWithValue("@subdiv", sub_code);
        cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);
        cmd.Parameters.AddWithValue("@Stockist_Code", Stockist_Code);
        SqlDataAdapter da = new SqlDataAdapter(cmd);

        DataSet dsts = new DataSet();
        da.Fill(dsts);

        if (dsts.Tables.Count > 0)
        {
            DataTable dt = dsts.Tables[0]; 

            string[] columnsToRemove = { "slno",  "Prod_code", "Sale_Unit", "Stockist_Code", "Stockist_Name", "Stockist_Hq", "Product_code", "month_year" };
            foreach (string col in columnsToRemove)
            {
                if (dt.Columns.Contains(col))
                    dt.Columns.Remove(col);
            }

          
            if (!dt.Columns.Contains("sno"))
                dt.Columns.Add("sno", typeof(int));

          
            int counter = 1;
            foreach (DataRow row in dt.Rows)
            {
                row["sno"] = counter;
                counter++;
            }

        
            dt.Columns["sno"].SetOrdinal(0);

          
            GrdFixation.DataSource = dt;
            GrdFixation.DataBind();
        }
        else
        {
            GrdFixation.DataSource = null;
            GrdFixation.DataBind();
        }


    }


    protected void GrdFixation_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            #region Object
            GridView objGridView = (GridView)sender;
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell = new TableCell();

            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell2 = new TableCell();
            GridViewRow objgridviewrow3 = new GridViewRow(3, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell3 = new TableCell();
            #endregion

            #region Merge cells
            AddMergedCells(objgridviewrow, objtablecell, 3, 0, "#", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 3, 0, "Product Name", "#0097AC", true);

            int months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth);
            int cmonth1 = Convert.ToInt32(FMonth);
            int cyear1 = Convert.ToInt32(FYear);

            SalesForce sf = new SalesForce();

            // Create monthly columns (only Net Qty and Net Value for each month)
            for (int i = 0; i <= months1; i++)
            {
                string sTxt = "&nbsp;" + sf.getMonthName(cmonth1.ToString()) + "-" + cyear1;

                // Row 1 → Merge header with span of 2 columns for this month (only Net Qty and Net Value)
                AddMergedCells(objgridviewrow, objtablecell, 0, 2, sTxt, "#0097AC", true);

                // Row 3 → Only add Net Qty and Net Value for each month (NO Total columns here)
                AddMergedCells(objgridviewrow3, objtablecell3, 0, 0, "Net Qty", "#0097AC", false);
                AddMergedCells(objgridviewrow3, objtablecell3, 0, 0, "Net Value", "#0097AC", false);

                // Move to next month
                cmonth1++;
                if (cmonth1 == 13)
                {
                    cmonth1 = 1;
                    cyear1++;
                }
            }

            // AFTER all months, add ONE set of Total columns
            AddMergedCells(objgridviewrow, objtablecell, 0, 2, "Totals", "#0097AC", true);
            AddMergedCells(objgridviewrow3, objtablecell3, 0, 0, "Total Qty", "#0097AC", false);
            AddMergedCells(objgridviewrow3, objtablecell3, 0, 0, "Total Value", "#0097AC", false);

            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);
            objGridView.Controls[0].Controls.AddAt(1, objgridviewrow2);
            objGridView.Controls[0].Controls.AddAt(2, objgridviewrow3);
            #endregion
        }
    }

    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int rowSpan, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        objtablecell.ColumnSpan = colspan;
        objtablecell.RowSpan = rowSpan;
        //objtablecell.Font.Size = 10;
        //objtablecell.ForeColor = System.Drawing.Color.White;
        //objtablecell.Style.Add("background-color", backcolor);
        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objtablecell.VerticalAlign = VerticalAlign.Middle;
        objtablecell.Wrap = false;
        objgridviewrow.Cells.Add(objtablecell);
    }

    protected void GrdFixation_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;

            // Calculate column indices
            int monthsCount = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth) + 1;
            int monthlyColumnsCount = monthsCount * 2;
            int totalQtyIndex = 2 + monthlyColumnsCount;
            int totalValueIndex = totalQtyIndex + 1;

            // Apply formatting to all cells
            for (int l = 2; l < e.Row.Cells.Count; l++)
            {
                e.Row.Cells[l].Attributes.Add("align", "Right");

                if (l < totalQtyIndex)
                {
                    e.Row.Cells[l].BackColor = System.Drawing.Color.LightYellow;
                }
                else if (l == totalQtyIndex || l == totalValueIndex)
                {
                    e.Row.Cells[l].BackColor = System.Drawing.Color.LightGreen;
                }

                if (e.Row.Cells[l].Text == "0")
                {
                    e.Row.Cells[l].Text = "";
                }
            }

            // FIX FOR PRODUCT NAME COLUMN - Updated styling
            e.Row.Cells[1].Wrap = false; // Prevent wrapping
            e.Row.Cells[1].Style.Add("white-space", "nowrap"); // Prevent line breaks
            e.Row.Cells[1].Style.Add("overflow", "hidden"); // Hide overflow
            e.Row.Cells[1].Style.Add("text-overflow", "ellipsis"); // Show ellipsis for long text
            e.Row.Cells[1].Style.Add("width", "250px"); // Increased width
            e.Row.Cells[1].Style.Add("max-width", "250px"); // Maximum width
            e.Row.Cells[1].ToolTip = e.Row.Cells[1].Text; // Show full text on hover

            e.Row.Attributes["onmouseover"] = "javascript:SetMouseOver(this)";
            e.Row.Attributes["onmouseout"] = "javascript:SetMouseOut(this)";

            // Apply right alignment to all data cells
            for (int i = 0; i < e.Row.Cells.Count; i++)
            {
                e.Row.Cells[i].Attributes.Add("align", "Right");
            }

            // Left align the first two columns (SNo and Product Name)
            e.Row.Cells[0].Attributes.Add("align", "Left");
            e.Row.Cells[1].Attributes.Add("align", "Left");

            try
            {
                int j = Convert.ToInt32(e.Row.Cells[0].Text) - 1;
            }
            catch
            {
                e.Row.Attributes.Add("style", "background-color:#FFFFFF");
            }
        }
    }
}

