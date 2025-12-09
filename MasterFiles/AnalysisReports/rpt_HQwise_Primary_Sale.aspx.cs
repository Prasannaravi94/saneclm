
#region Assembly
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Windows;
using System.IO;
using System.Data;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.xml.simpleparser;
using iTextSharp.text.xml;
using iTextSharp.text.io;
using Bus_EReport;
using DBase_EReport;
using System.Net;
using System.Data;
using System.Data.SqlClient;

using System.ComponentModel;
#endregion

public partial class MasterFiles_AnalysisReports_rpt_HQwise_Primary_Sale : System.Web.UI.Page
{

    string FMonth = string.Empty;
    string FYear = string.Empty;
    string TMonth = string.Empty;
    string TYear = string.Empty;
    string div_code = string.Empty;
    string strQry = string.Empty;
    DB_EReporting db_ER = new DB_EReporting();
    DataSet dsWork = new DataSet();
    string sf_code = string.Empty;
    DataTable dtrowClr = new System.Data.DataTable();
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Request.QueryString["div_code"].ToString();
        string sf_name = Request.QueryString["sf_name"].ToString();
        sf_code = Request.QueryString["sf_code"].ToString();
        FMonth = Request.QueryString["FMonth"].ToString();
        FYear = Request.QueryString["Fyear"].ToString();
        SalesForce sf = new SalesForce();
        string strFrmMonth = sf.getMonthName(FMonth);
        // lblHead.Text = "Manager Analysis(HQ wise - Visit)  &nbsp;" + Convert.ToDateTime(FMonth).ToString("dd MMMM yyyy") + " &nbsp; to &nbsp;" + Convert.ToDateTime(FYear).ToString("dd MMMM yyyy");
        lblHead.Text = "HQ Wise Performance Data for the Month of " + strFrmMonth + " " + FYear;
        LblForceName.Text = "Field Force Name : " + sf_name;


        FillReport();
    }

    private void FillReport()
    {
        int months = (Convert.ToInt32(FYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(FMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
        int cmonth = Convert.ToInt32(FMonth);
        int cyear = Convert.ToInt32(FYear);

        int iMn = 0, iYr = 0;
        DataTable dtMnYr = new DataTable();
        dtMnYr.Columns.Add("INX", typeof(int)).AutoIncrement = true;
        dtMnYr.Columns.Add("MNTH", typeof(int));
        dtMnYr.Columns.Add("YR", typeof(int));
        //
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

        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        SqlCommand cmd = new SqlCommand("HQwise_Primary_Sale", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", div_code);
        cmd.Parameters.AddWithValue("@Msf_code", sf_code);
        cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);

        cmd.CommandTimeout = 800;
        SqlDataAdapter da = new SqlDataAdapter(cmd);

        DataSet ds = new DataSet();
        SalesForce sf = new SalesForce();
        da.Fill(ds);
        dtrowClr = ds.Tables[0].Copy();
        ds.Tables[0].Columns.Remove("HQ Code");
        ds.Tables[0].Columns.Remove("HQ_Count");
        ds.Tables[0].Columns.Remove("sf_cat_code");
        ds.Tables[0].Columns.Remove("Reporting_3_HQ");
        ds.Tables[0].Columns.Remove("Reporting_2_HQ");
        ds.Tables[0].Columns.Remove("Reporting_1_HQ");
        //ds.Tables[0].Columns.Remove("sf_hq");
        //ds.Tables[0].Columns.Remove("desig_clr");
        //ds.Tables[0].Columns.Remove("sf_code1");


        GrdFixationMode.DataSource = ds;
        GrdFixationMode.DataBind();
        con.Close();
    }

    protected void GrdFixationMode_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //
            #region Object
            //Creating a gridview object            
            GridView objGridView = (GridView)sender;


            //Creating a gridview row object
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell = new TableCell();

            #endregion
            //
            #region Merge cells


            AddMergedCells(objgridviewrow, objtablecell, 0, "#", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "ZONE NAME", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "REGION NAME", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "AREA NAME", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "HQ NAME", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Sanctioned No of MR", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Gross Sale", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Target ", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "SALEABLE RET", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "EXPIRY", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "NEAR EXPIRY", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "NET SALE", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Last Year Net Sale", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "% ACH", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "GROWTH", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "PCPM", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "DEFICIT", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "SECONDARY", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "CLOSING", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "INVENTORY DAYS", "#0097AC", true);

            AddMergedCells(objgridviewrow, objtablecell, 0, "YTD LYEAR SALE", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "YTD Target", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "YTD SALEABLE RET", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "YTD EXPIRY", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "YTD NEAR EXPIRY", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "YTD NET SALE", "#0097AC", true);

            AddMergedCells(objgridviewrow, objtablecell, 0, "% ACH", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "GROWTH", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "YTD PCPM", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "YTD DEFICIT", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "YTD SECONDARY", "#0097AC", true);
            //AddMergedCells(objgridviewrow, objtablecell, 0, "CLOSING", "#0097AC", true);

            //foreach (DataRow dtRow in dsWork.Tables[0].Rows)
            //{
            //    int iCnt = 0;
            //    //iColSpan = ((dsWork.Tables[0].Rows.Count));
            //    AddMergedCells(objgridviewrow, objtablecell, 0, dtRow["Worktype_Name_M"].ToString(), "#0097AC", false);

            //}
            //AddMergedCells(objgridviewrow, objtablecell, 0, "Work With (Days)", "#0097AC", true);



            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);




            //
            #endregion
            //
        }
    }
    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        objtablecell.ColumnSpan = colspan;
        if ((colspan == 0) && bRowspan)
        {
            objtablecell.RowSpan = 1;
        }
        //objtablecell.Style.Add("background-color", backcolor);
        //objtablecell.Style.Add("border-color", "black");
        //objtablecell.Style.Add("color", "white");
        //if (objgridviewrow.RowIndex == 1)
        //{
        //    objtablecell.Attributes.Add("class", "stickyFirstRow");
        //}
        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objgridviewrow.Cells.Add(objtablecell);
    }
    protected void GrdFixationMode_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;
            int k = e.Row.Cells.Count - 5;
            if (dtrowClr.Rows[indx][1].ToString() == "ZZTotal")
            {
                e.Row.Attributes.Add("style", "background-color:LightBlue;font-bold:true; font-size:14px; Color:Red; border-color:Black");
                e.Row.Cells[0].Text = "";
                e.Row.Cells[1].Text = "";
                e.Row.Cells[2].Text = "";
                e.Row.Cells[3].Text = "";
                e.Row.Cells[4].Text = "Total";
            }
        }
        e.Row.Cells[0].Wrap = false;
        e.Row.Cells[1].Wrap = false;
        e.Row.Cells[2].Wrap = false;
        e.Row.Cells[3].Wrap = false;
        e.Row.Cells[4].Wrap = false;
    }
}