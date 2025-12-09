using System;
using System.Web.UI.HtmlControls;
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
using System.Text;
using Bus_EReport;
using System.Net;
using System.Drawing;
using DBase_EReport;

public partial class MasterFiles_MR_Leave_Status_Type : System.Web.UI.Page
{

    string sfCode = string.Empty;
    string sfname = string.Empty;
    string divcode = string.Empty;
    string Month = string.Empty;
    string Year = string.Empty;
    DataSet dsDoctor = new DataSet();
    DB_EReporting db_ER = new DB_EReporting();
    string stockist_code = string.Empty;
    string stockist_name = string.Empty;
    string FMonth = string.Empty;
    string FYear = string.Empty;
    string type = string.Empty;
    string typecode = string.Empty;
    string typename = string.Empty;
    string div_code = string.Empty;
    string sf_code = string.Empty;
    DataSet dsTP = null;
    DataSet dsSalesForce = new DataSet();
    string test = string.Empty;
    int count = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        FMonth = Request.QueryString["FMonth"].ToString();
        FYear = Request.QueryString["FYear"].ToString();
        sf_code = Request.QueryString["sf_code"].ToString();
        typecode = Request.QueryString["typecode"].ToString();
        typename = Request.QueryString["typename"].ToString();
        sfname = Request.QueryString["sf_name"].ToString();

        if (!Page.IsPostBack)
        {
            FillLeaveStatusGrid();
        }
        System.Globalization.DateTimeFormatInfo mfi = new System.Globalization.DateTimeFormatInfo();
        string strFMonthName = mfi.GetMonthName(Convert.ToInt16(FMonth)).ToString().Substring(0, 3);
        hHeading.Text = "Leave Status for the Month of " + strFMonthName + "-" + FYear.ToString();
        lblName.Text = sfname;
    }


    protected void FillLeaveStatusGrid()
    {
        AdminSetup adm = new AdminSetup();
        dsTP = adm.GetStatus_MGR_Type(div_code, sf_code, FMonth.ToString(), FYear.ToString(), FMonth.ToString(), FYear.ToString(), typecode.ToString(), typename.ToString());
        if (dsTP.Tables[0].Rows.Count > 0)
        {
            grdLeave.Visible = true;
            grdLeave.DataSource = dsTP;
            grdLeave.DataBind();
        }
        else
        {
            grdLeave.DataSource = dsTP;
            grdLeave.DataBind();

        }
    }
    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        objtablecell.ColumnSpan = colspan;
        if ((colspan == 0) && bRowspan)
        {
            objtablecell.RowSpan = 2;
        }
        if (objgridviewrow.RowIndex == 1)
        {
            objtablecell.Attributes.Add("class", "stickyFirstRow");
        }
        else
        {
            objtablecell.Attributes.Add("class", "stickySecondRow");
        }
        //objtablecell.Style.Add("background-color", backcolor);
        //objtablecell.Style.Add("color", "black");
        //objtablecell.Style.Add("font-weight", "bold");

        //objtablecell.Style.Add("BorderWidth", "1px");
        // objtablecell.Style.Add("BorderStyle", "solid");
        // objtablecell.Style.Add("BorderColor", "Black");

        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        //objtablecell.Wrap = false;
        objgridviewrow.Cells.Add(objtablecell);
    }
    protected void grdLeave_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            GridView objGridView = (GridView)sender;
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
            //Creating a table cell object
            TableCell objtablecell = new TableCell();

            GridViewRow objgridviewrow1 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            //Creating a table cell object
            TableCell objtablecell1 = new TableCell();


            AddMergedCells(objgridviewrow, objtablecell, 0, "#", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Field Force Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Designation", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "HQ", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Employee Code", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "From Date", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "To Date", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "No: of Days", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Type", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Status", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Applied Date", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Approved By", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Approved Date", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Reason", "#0097AC", true);

             



            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);
            objGridView.Controls[0].Controls.AddAt(1, objgridviewrow1);
        }
    }
    protected void grdLeave_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        //int index = e.Row.RowIndex;

        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{

        //    Label lblsf_name = (Label)e.Row.Cells[1].FindControl("lblSFName");
        //    Label lblSNo = (Label)e.Row.FindControl("lblSNo");

        //    if (test == lblsf_name.Text)
        //    {
        //        lblsf_name.Text = "";
        //        lblSNo.Text = "";
        //    }
        //    else
        //    {
        //        e.Row.BackColor = Color.FromArgb(0xB5C7DE);
        //        count += 1;
        //        lblSNo.Text = Convert.ToString(count);
        //        test = lblsf_name.Text;
        //        //lblsf_name.Text = test;
        //    }

        //}
    }
}