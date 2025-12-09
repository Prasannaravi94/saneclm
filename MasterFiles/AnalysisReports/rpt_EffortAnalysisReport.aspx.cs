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
using iTextSharp.text.xml.simpleparser;
using iTextSharp.text.xml;
using iTextSharp.text.io;
using Bus_EReport;
using System.Net;
using System.Drawing;
using DBase_EReport;
using System.Data;
using System.Data.SqlClient;

public partial class MasterFiles_AnalysisReports_rpt_EffortAnalysisReport : System.Web.UI.Page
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
    string sDay = string.Empty;
    string sCnt = string.Empty;
    string vMode = string.Empty;
    DataSet dsSalesForce = null;
    DataSet dsDocMet = null;
    DataSet dsCov = null;
    string strmode = string.Empty;
    string strFieledForceName = string.Empty;
    string sCurrentDate = string.Empty;
    DataSet dsFF = new DataSet();
    DataSet dsdoc = new DataSet();
    DataSet dsUndoc = new DataSet();
    DataSet dsFw = new DataSet();
    DataSet dsField = new DataSet();
    DataSet dsNoFW = new DataSet();
    DataSet dsleave = new DataSet();
    DataSet dsCall = new DataSet();
    DataSet dsworkday = new DataSet();
    DataSet dsJwMet = new DataSet();
    DataSet dsJwSeen = new DataSet();
    DataSet dsdocseen = new DataSet();
    SalesForce dcrdoc = new SalesForce();
    List<int> iLstVstCnt = new List<int>();
    DataSet dschem = new DataSet();
    DataTable dtrowClr = new System.Data.DataTable();
    int imissed_dr = 0;
    string screen_name = string.Empty;
    DataSet dsGridShowHideColumn = new DataSet();
    DataSet dsGridShowHideColumn1 = new DataSet();
    protected void Page_Load(object sender, EventArgs e)
    {



        div_code = Session["div_code"].ToString();
        //sMode = Request.QueryString["cMode"].ToString();
        sf_code = Request.QueryString["sf_code"].ToString();
        FMonth = Request.QueryString["FMonth"].ToString();
        FYear = Request.QueryString["Fyear"].ToString();

        ViewState["div_code"] = div_code;
        strFieledForceName = Request.QueryString["sf_name"].ToString();
        SalesForce sf = new SalesForce();
        string strFrmMonth = sf.getMonthName(FMonth);
        //string strToMonth = sf.getMonthName(TMonth);
        lblHead.Text = "Effort Analysis Report - " + strFrmMonth + " " + FYear;
        LblForceName.Text = "Field Force Name : " + strFieledForceName;
        screen_name = "rpt_EffortAnalysisReport";
        if (!Page.IsPostBack)
        {
            FillReport();
        }
    }
    private void FillReport()
    {
        // int months = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
        int cmonth = Convert.ToInt32(FMonth);
        int cyear = Convert.ToInt32(FYear);

        //int iMn = 0, iYr = 0;
        //DataTable dtMnYr = new DataTable();
        //dtMnYr.Columns.Add("INX", typeof(int)).AutoIncrement = true;
        //dtMnYr.Columns.Add("MNTH", typeof(int));
        //dtMnYr.Columns.Add("YR", typeof(int));
        ////
        //while (months >= 0)
        //{
        //    if (cmonth == 13)
        //    {
        //        cmonth = 01; iMn = cmonth; cyear = cyear + 1; iYr = cyear;
        //    }
        //    else
        //    {
        //        iMn = cmonth; iYr = cyear;
        //    }
        //    dtMnYr.Rows.Add(null, iMn, iYr);
        //    months--; cmonth++;
        //}
        //
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        string sProc_Name = "";

        // sProc_Name = "EffortAnlaysisReport";
        sProc_Name = "EffortAnlaysisReport_mgr";


        //string sqry = "EXEC visit_fixation_Cat " + Convert.ToInt32(div_code) + ",'" + ddlFieldForce.SelectedValue.ToString() + "',"+dtMnYr+"";
        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@Msf_code", sf_code);
        cmd.Parameters.AddWithValue("@cMnth", cmonth);
        cmd.Parameters.AddWithValue("@cYrs", cyear);
        cmd.CommandTimeout = 600;
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        con.Close();
        dtrowClr = dsts.Tables[0].Copy();
        dsts.Tables[0].Columns.RemoveAt(12);
        dsts.Tables[0].Columns.RemoveAt(11);
        dsts.Tables[0].Columns.RemoveAt(1);

        GrdFixation.DataSource = dsts;
        GrdFixation.DataBind();
    }
    protected void GrdFixation_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Creating a gridview object            
            GridView objGridView = (GridView)sender;

            //Creating a gridview row object
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);

            //Creating a table cell object
            TableCell objtablecell = new TableCell();

            #region Merge cells

            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "#", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "FieldForce Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "HQ", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Region", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Area", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "State Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Designation Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Emp.Code", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "First Level Manager", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Second Level Manager", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "FW Days", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Dr. Call Avg", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Chem Call Avg", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Coverage%", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "A,B,C Compliance", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Input utilisation %", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Sample utilisation %", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Average Exposure time", "#0097AC", true);
            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);



            #endregion
        }
    }
    protected void GrdFixation_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;
            int k = e.Row.Cells.Count - 5;
            for (int l = 10; l < e.Row.Cells.Count; l++)
            {
                e.Row.Cells[l].Attributes.Add("align", "center");
                if (e.Row.Cells[l].Text == "0" || e.Row.Cells[l].Text == "00:00:00")
                {
                    e.Row.Cells[l].Text = "";

                }
            }
            //    if (l == 12)
            //    {
            //        int iDys = (e.Row.Cells[l - 3].Text == "-" || e.Row.Cells[l - 3].Text == "&nbsp;") ? 0 : Convert.ToInt32(e.Row.Cells[l - 3].Text);
            //        int iDrs_Mt = (e.Row.Cells[l - 1].Text == "-" || e.Row.Cells[l - 1].Text == "&nbsp;") ? 0 : Convert.ToInt32(e.Row.Cells[l - 1].Text);

            //        if (iDys != 0)
            //            e.Row.Cells[l].Text = (Decimal.Divide(iDrs_Mt, iDys)).ToString("#.##");
            //    }
            //    if (l == 14)
            //    {
            //        int iDys = (e.Row.Cells[l - 5].Text == "-" || e.Row.Cells[l - 5].Text == "&nbsp;") ? 0 : Convert.ToInt32(e.Row.Cells[l - 5].Text);
            //        int iDrs_Mt = (e.Row.Cells[l - 1].Text == "-" || e.Row.Cells[l - 1].Text == "&nbsp;") ? 0 : Convert.ToInt32(e.Row.Cells[l - 1].Text);

            //        if (iDys != 0)
            //            e.Row.Cells[l].Text = (Decimal.Divide(iDrs_Mt, iDys)).ToString("#.##");
            //    }
            //    if (l == 15)
            //    {
            //        int iDystot = (e.Row.Cells[l - 6].Text == "-" || e.Row.Cells[l - 6].Text == "&nbsp;") ? 0 : Convert.ToInt32(e.Row.Cells[l - 6].Text);
            //        int iDrs_Cnt = (e.Row.Cells[l - 4].Text == "-" || e.Row.Cells[l - 4].Text == "&nbsp;") ? 0 : Convert.ToInt32(e.Row.Cells[l - 4].Text);
            //        int iUnDrs_Cnt = (e.Row.Cells[l - 2].Text == "-" || e.Row.Cells[l - 2].Text == "&nbsp;") ? 0 : Convert.ToInt32(e.Row.Cells[l - 2].Text);
            //        int itot = iDrs_Cnt + iUnDrs_Cnt;
            //        if (iDystot != 0)
            //            e.Row.Cells[l].Text = (Decimal.Divide(itot, iDystot)).ToString("#.##");
            //    }
            //}
            //HyperLink hLink = new HyperLink();
            //hLink.Text = e.Row.Cells[11].Text;
            //hLink.Attributes.Add("class", "btnDrSn");
            //hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + FMonth + "', '" + FYear + "', '" + TMonth + "', '" + TYear + "','" + "5" + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");
            //hLink.ToolTip = "Click here";
            //hLink.Font.Underline = true;
            //hLink.Attributes.Add("style", "cursor:pointer");
            //hLink.ForeColor = System.Drawing.Color.Blue;
            //e.Row.Cells[11].Controls.Add(hLink);
        }
        try
        {
            int j = Convert.ToInt32(e.Row.Cells[0].Text) - 1;
            e.Row.Attributes.Add("style", "background-color:" + "#" + Convert.ToString(dtrowClr.Rows[j][11].ToString()));
        }
        catch
        {
            e.Row.Attributes.Add("style", "background-color:" + "#FFFFFF");
        }


        //
        e.Row.Cells[1].Wrap = false;
        e.Row.Cells[2].Wrap = false;
        e.Row.Cells[3].Wrap = false;
        e.Row.Cells[4].Wrap = false;
        e.Row.Cells[5].Wrap = false;
        e.Row.Cells[6].Wrap = false;
        e.Row.Cells[7].Wrap = false;
        e.Row.Cells[8].Wrap = false;
        e.Row.Cells[9].Wrap = false;
        //e.Row.Cells[10].Wrap = false;
        //e.Row.Cells[11].Wrap = false;
        //e.Row.Cells[12].Wrap = false;
        //e.Row.Cells[13].Wrap = false;
        //e.Row.Cells[14].Wrap = false;
        //e.Row.Cells[15].Wrap = false;
        //e.Row.Cells[16].Wrap = false;
        //e.Row.Cells[17].Wrap = false;
        //e.Row.Cells[18].Wrap = false;
        //e.Row.Cells[19].Wrap = false;

        //e.Row.Cells[20].Wrap = false;
        //e.Row.Cells[21].Wrap = false;
        //e.Row.Cells[22].Wrap = false;
        //e.Row.Cells[23].Wrap = false;

    }
    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int rowSpan, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        objtablecell.ColumnSpan = colspan;
        objtablecell.RowSpan = rowSpan;
        //objtablecell.Font.Size = 10;
        //objtablecell.Style.Add("background-color", backcolor);
        //objtablecell.Style.Add("color", "white");
        //objtablecell.Style.Add("border-color", "black");
        if (objgridviewrow.RowIndex == 1)
        {
            objtablecell.Attributes.Add("class", "stickyFirstRow");
        }
        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objtablecell.VerticalAlign = VerticalAlign.Middle;
        objtablecell.Wrap = true;
        objgridviewrow.Cells.Add(objtablecell);

    }

}