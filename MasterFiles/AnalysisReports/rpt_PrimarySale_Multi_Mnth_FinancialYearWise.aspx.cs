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


public partial class MasterFiles_AnalysisReports_rpt_PrimarySale_Multi_Mnth_FinancialYearWise : System.Web.UI.Page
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
    string productcode = string.Empty;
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
        //productcode = Request.QueryString["productcode"].ToString();
        //Stok_code = Request.QueryString["Stok_code"].ToString();
        //StName = Request.QueryString["sk_Name"].ToString();
        SalesForce sf = new SalesForce();
        string strFrmMonth = sf.getMonthName(FMonth.Trim());
        string strToMonth = sf.getMonthName(TMonth.Trim());
        lblHead.Text = "Target Vs Sales(Primary Trend) Report From " + strFrmMonth + " " + FYear + " to " + " " + strToMonth + " " + " " + TYear;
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
        string sProc_Name = "Target_Vs_Sale_MultipleMonthWise";

        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@Msf_code", sf_code);
        cmd.Parameters.AddWithValue("@subdiv", sub_code);
        cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);

        dtrowClr = dsts.Tables[1].Copy();

        // ✅ Remove wrong SLNO column from DB
        dsts.Tables[1].Columns.RemoveAt(0);

        // ✅ Add correct serial number (skip Grand Total)
        DataTable dt = dsts.Tables[1];
        DataColumn col = new DataColumn("Slno", typeof(int));
        dt.Columns.Add(col);
        col.SetOrdinal(0); // Place it as first column

        int counter = 1;
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            string monthName = dt.Rows[i]["MonthName"].ToString().Trim().ToUpper();
            if (monthName != "GRAND TOTAL")
            {
                dt.Rows[i]["Slno"] = counter;
                counter++;
            }
            else
            {
                dt.Rows[i]["Slno"] = DBNull.Value; // blank for Grand Total
            }
        }

        GrdFixation.DataSource = dt;
        GrdFixation.DataBind();
    }


    protected void GrdFixation_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //
            #region Object
            GridView objGridView = (GridView)sender;

            // Create custom header rows
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell = new TableCell();

            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell2 = new TableCell();
            GridViewRow objgridviewrow3 = new GridViewRow(3, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell3 = new TableCell();
            #endregion

            #region Merge cells
            string cementColor = "#C0C0C0";
            string textColor = "#000000";

            AddMergedCells(objgridviewrow, objtablecell, 3, 0, "#", cementColor, true);
            AddMergedCells(objgridviewrow, objtablecell, 3, 0, "Month", cementColor, true);
            AddMergedCells(objgridviewrow, objtablecell, 3, 0, "Year", cementColor, true);

            AddMergedCells(objgridviewrow, objtablecell, 3, 0, "Target Value", cementColor, false);
            AddMergedCells(objgridviewrow, objtablecell, 3, 0, "Sale Value", cementColor, false);
            AddMergedCells(objgridviewrow, objtablecell, 3, 0, "% Ach", cementColor, false);
            AddMergedCells(objgridviewrow, objtablecell, 3, 0, "Exce/Defi", cementColor, false);

            // Apply sticky styles to custom header rows
            objgridviewrow.Style.Add("position", "sticky");
            objgridviewrow.Style.Add("top", "0");
            objgridviewrow.Style.Add("z-index", "100");

            objgridviewrow2.Style.Add("position", "sticky");
            objgridviewrow2.Style.Add("top", "25px"); // Adjust based on your row height
            objgridviewrow2.Style.Add("z-index", "100");

            objgridviewrow3.Style.Add("position", "sticky");
            objgridviewrow3.Style.Add("top", "50px"); // Adjust based on your row height
            objgridviewrow3.Style.Add("z-index", "100");

            // Apply colors
            foreach (TableCell cell in objgridviewrow.Cells)
            {
                cell.ForeColor = System.Drawing.ColorTranslator.FromHtml(textColor);
                cell.BackColor = System.Drawing.ColorTranslator.FromHtml(cementColor);
            }
            foreach (TableCell cell in objgridviewrow2.Cells)
            {
                cell.ForeColor = System.Drawing.ColorTranslator.FromHtml(textColor);
                cell.BackColor = System.Drawing.ColorTranslator.FromHtml(cementColor);
            }
            foreach (TableCell cell in objgridviewrow3.Cells)
            {
                cell.ForeColor = System.Drawing.ColorTranslator.FromHtml(textColor);
                cell.BackColor = System.Drawing.ColorTranslator.FromHtml(cementColor);
            }

            // Add custom header rows
            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);
            objGridView.Controls[0].Controls.AddAt(1, objgridviewrow2);
            objGridView.Controls[0].Controls.AddAt(2, objgridviewrow3);

            // Hide the original DB header
            e.Row.Visible = false;
            #endregion
        }
    }
    //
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
        DataRowView drv = (DataRowView)e.Row.DataItem;
        if (drv != null)
        {
            string monthName = drv["MonthName"].ToString().Trim().ToUpper();
            if (monthName == "GRAND TOTAL")
            {
                // Only make text red
                e.Row.ForeColor = System.Drawing.Color.Red;
                e.Row.Font.Bold = true;

                // Do NOT change alignment
            }
        }
    }
}


}

