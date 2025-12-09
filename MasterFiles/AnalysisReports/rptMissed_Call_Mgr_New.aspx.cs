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
using DBase_EReport;
using System.Data;
using System.Data.SqlClient;

public partial class MasterFiles_AnalysisReports_rptMissed_Call_Mgr_New : System.Web.UI.Page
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
    DataSet dsSalesForce = null;
    DataSet dsDoc = null;
    DataSet dsSal = new DataSet();
    string strFieledForceName = string.Empty;
    string sCurrentDate = string.Empty;
    DateTime dtCurrent;
    DataTable dtrowClr = new System.Data.DataTable();
    SalesForce dcrdoc = new SalesForce();

    string sHeading; int sReportType;
    string strCase = string.Empty;
    List<int> iLstVstCnt = new List<int>();
    List<int> iLstVstmnt = new List<int>();
    List<int> iLstVstyr = new List<int>();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            div_code = Session["div_code"].ToString();
            //sMode = Request.QueryString["cMode"].ToString();
            sf_code = Request.QueryString["sf_code"].ToString();
            FMonth = Request.QueryString["Frm_Month"].ToString();
            FYear = Request.QueryString["Frm_year"].ToString();
            TMonth = Request.QueryString["To_Month"].ToString();
            TYear = Request.QueryString["To_year"].ToString();
            strFieledForceName = Request.QueryString["sf_name"].ToString();
            SalesForce sf = new SalesForce();
            string strFrmMonth = sf.getMonthName(FMonth.Trim());
            string strToMonth = sf.getMonthName(TMonth.Trim());
            lblHead.Text = "Missed Call Report From " + strFrmMonth + " " + FYear + " to " + " " + strToMonth + " " + " " + TYear;
            LblForceName.Text = "Field Force Name : " + strFieledForceName;
            FillReport();
        }

    }
    private void FillReport()
    {
        //int months = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(DateTime.ParseExact(FMonth, "MMM", null).ToString("MM"));
        int months = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
        int cmonth = Convert.ToInt32(FMonth);
        int cyear = Convert.ToInt32(FYear);

        int iMn = 0, iYr = 0;
        DataTable dtMnYr = new DataTable();
        dtMnYr.Columns.Add("INX", typeof(int)).AutoIncrement = true;
        dtMnYr.Columns["INX"].AutoIncrementSeed = 1;
        dtMnYr.Columns["INX"].AutoIncrementStep = 1;
        dtMnYr.Columns.Add("MNTH", typeof(int));
        dtMnYr.Columns.Add("YR", typeof(int));
        //dtMnYr.Rows.Add(null, Convert.ToInt32(Request.QueryString["FMonth"].ToString()), Convert.ToInt32(Request.QueryString["Fyear"].ToString()));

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
        //
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        string sProc_Name = "";

        //sProc_Name = "MissedCall";
        //sProc_Name = "MissedCall_Mgr";
        sProc_Name = "MissedCall_Mgr_cnt_Unique_New";


        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@Msf_code", sf_code);
        cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);
        cmd.CommandTimeout = 6000;
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        dtrowClr = dsts.Tables[0].Copy();
        dsts.Tables[0].Columns.Remove("sf_code");
        dsts.Tables[0].Columns.Remove("sf_code1");
        dsts.Tables[0].Columns.Remove("clr");
        //dsts.Tables[0].Columns.RemoveAt(6);
        //dsts.Tables[0].Columns.RemoveAt(5);
        //dsts.Tables[0].Columns.RemoveAt(1);
        //dsts.Tables[0].Columns["hq"].SetOrdinal(2);
        GrdFixation.DataSource = dsts;
        GrdFixation.DataBind();
    }
    protected void GrdFixation_RowCreated(object sender, GridViewRowEventArgs e)
    {

        FMonth = Request.QueryString["Frm_Month"].ToString();
        FYear = Request.QueryString["Frm_year"].ToString();
        TMonth = Request.QueryString["To_Month"].ToString();
        TYear = Request.QueryString["To_year"].ToString();
        SalesForce sf = new SalesForce();
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Creating a gridview object            
            GridView objGridView = (GridView)sender;

            //Creating a gridview row object
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);

            //Creating a table cell object
            TableCell objtablecell = new TableCell();

            #region Merge cells

            AddMergedCells(objgridviewrow, objtablecell, 0, "#", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "FieldForce Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Design Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "HQ", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Emp Code", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "DOJ", "#0097AC", true);
            //AddMergedCells(objgridviewrow, objtablecell, 0, "Total Drs", "#0097AC", true);


            int months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
            int cmonth1 = Convert.ToInt32(FMonth);
            int cyear1 = Convert.ToInt32(FYear);

            ViewState["months"] = months1;
            ViewState["cmonth"] = cmonth1;
            ViewState["cyear"] = cyear1;
            TableCell objtablecell3 = new TableCell();
            TableCell objtablecell2 = new TableCell();
            GridViewRow objgridviewrow3 = new GridViewRow(3, 0, DataControlRowType.Header, DataControlRowState.Insert);
            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            if (months1 >= 0)
            {

                for (int j = 1; j <= months1 + 1; j++)
                {
                    AddMergedCells(objgridviewrow, objtablecell, 6, sf.getMonthName(cmonth1.ToString()).Substring(0, 3) + " - " + cyear1, "#0097AC", true);

                   
                    //AddMergedCells(objgridviewrow2, objtablecell2, 0, "Listed DR", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, "FW Days", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, "List", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, "Met", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, "Seen", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, "Added Drs", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, "Deactivated Drs", "#0097AC", false);

                    iLstVstmnt.Add(cmonth1);
                    iLstVstyr.Add(cyear1);

                    cmonth1 = cmonth1 + 1;
                    if (cmonth1 == 13)
                    {
                        cmonth1 = 1;
                        cyear1 = cyear1 + 1;
                    }
                    
                    
                }
                //AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Total", "#0097AC", false);
                // AddMergedCells(objgridviewrow2, objtablecell, 0, "Total", "#0097AC", false);
                AddMergedCells(objgridviewrow, objtablecell, 4, "Total", "#0097AC", true);
                AddMergedCells(objgridviewrow2, objtablecell2, 0, "Active List Drs", "#0097AC", false);
                AddMergedCells(objgridviewrow2, objtablecell2, 0, "Drs Met", "#0097AC", false);
                AddMergedCells(objgridviewrow2, objtablecell2, 0, "Drs Seen", "#0097AC", false);
                AddMergedCells(objgridviewrow2, objtablecell2, 0, "Drs Missed", "#0097AC", false);


            }


            //Lastly add the gridrow object to the gridview object at the 0th position
            //Because, the header row position is 0.
            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);


            objGridView.Controls[0].Controls.AddAt(1, objgridviewrow2);

            #endregion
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
        //objtablecell.Style.Add("color", "white");
        //objtablecell.Style.Add("border-color", "black");
        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objgridviewrow.Cells.Add(objtablecell);
    }

    protected void GrdFixation_RowDataBound(object sender, GridViewRowEventArgs e)
    {


        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;
            int k = e.Row.Cells.Count - 5;
            int approved = 0;
            int applied = 0;

            ////int Lstdrcnt = Convert.ToInt32(e.Row.Cells[4].Text);
            //int Lstdrcnt = (e.Row.Cells[4].Text == "") || (e.Row.Cells[4].Text == "&nbsp;") || (e.Row.Cells[4].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[4].Text);

            //for (int l = 7, j = 0; l < e.Row.Cells.Count ; l = l + 3)
            //{

            //    // int Lstdrcnt = (e.Row.Cells[l + 1].Text == "") || (e.Row.Cells[l + 1].Text == "&nbsp;") || (e.Row.Cells[l + 1].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[l + 1].Text);
            //    //int appr = (e.Row.Cells[l + 4].Text == "") || (e.Row.Cells[l + 4].Text == "&nbsp;") || (e.Row.Cells[l + 4].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[l + 4].Text);

            //    int appr = (e.Row.Cells[l].Text == "") || (e.Row.Cells[l].Text == "&nbsp;") || (e.Row.Cells[l].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[l].Text);

            //    approved = approved + appr;

            //    j++;

            //}
            //e.Row.Cells[e.Row.Cells.Count - 1].Text =(Lstdrcnt- Convert.ToInt32(approved.ToString())).ToString();
            //HyperLink hLink2 = new HyperLink();
            //hLink2.Text = e.Row.Cells[e.Row.Cells.Count - 1].Text;
            //string sSf_code = dtrowClr.Rows[indx][1].ToString();


            //hLink2.Attributes.Add("href", "javascript:showMissedDR('" + sSf_code + "','" + div_code + "','" + FMonth + "', '" + FYear + "','" + TMonth + "','" + TYear + "','" + sf_code + "')");
            //hLink2.Style.Add("text-decoration", "none");

            //hLink2.Style.Add("cursor", "hand");
            //e.Row.Cells[e.Row.Cells.Count - 1].Controls.Add(hLink2);

        }


        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    int indx = e.Row.RowIndex;
        //    int k = e.Row.Cells.Count - 5;
        //    int approved = 0;
        //    int applied = 0;
        //    for (int l = 5, j = 0; l < e.Row.Cells.Count; l++)
        //    {
        //        if ((l + 1) < e.Row.Cells.Count)
        //        {
        //            int appr = (e.Row.Cells[l + 1].Text == "") || (e.Row.Cells[l + 1].Text == "&nbsp;") || (e.Row.Cells[l + 1].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[l + 1].Text);

        //            approved = approved + appr;
        //        }
        //        j++;

        //    }
        //    e.Row.Cells[e.Row.Cells.Count - 1].Text = approved.ToString();

        //}



        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    int indx = e.Row.RowIndex;
        //    int k = e.Row.Cells.Count - 5;
        //    //
        //    #region Calculations

        //    if (dtrowClr.Rows[indx][1].ToString().Substring(0, 3) == "MGR" || dtrowClr.Rows[indx][1].ToString().ToLower().Trim() == "admin")
        //    {
        //    }

        //    for (int l = 4, j = 0; l < e.Row.Cells.Count; l++)
        //    {

        //        int iTtl_Drs = (e.Row.Cells[l].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[l].Text);
        //        e.Row.Cells[l].Text = iTtl_Drs.ToString();



        //        int iDrs_Mt = (e.Row.Cells[l + 1].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[l + 1].Text);
        //        e.Row.Cells[l + 1].Text = iDrs_Mt.ToString();


        //        int iDrs_Msd = (e.Row.Cells[l + 2].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[l + 2].Text);
        //        e.Row.Cells[l + 2].Text = iDrs_Msd.ToString();

        //        //int iDrs_Msd = iTtl_Drs - iDrs_Mt;
        //        //e.Row.Cells[l + 2].Text = iDrs_Msd.ToString();
        //        int cMnth = iLstVstmnt[j];
        //        int cYr = iLstVstyr[j];


        //        if (e.Row.Cells[l].Text != "&nbsp;" && e.Row.Cells[l].Text != "0" && e.Row.Cells[l].Text != "-")
        //        {
        //            HyperLink hLink = new HyperLink();
        //            hLink.Text = e.Row.Cells[l].Text;
        //            string sSf_code = dtrowClr.Rows[indx][1].ToString();
        //            if (cMnth == 12)
        //            {
        //                sCurrentDate = "01-01-" + (cYr + 1).ToString();
        //            }
        //            else
        //            {
        //                sCurrentDate = (cMnth + 1).ToString() + "-01-" + cYr.ToString();
        //            }
        //            hLink.Attributes.Add("href", "javascript:showListedDR('" + sSf_code + "','" + dtrowClr.Rows[indx][2].ToString() + "','" + cMnth + "', '" + cYr + "','-1',1,4,'','" + iTtl_Drs.ToString() + "')");
        //            hLink.Style.Add("text-decoration", "none");

        //            hLink.Style.Add("cursor", "hand");
        //            e.Row.Cells[l].Controls.Add(hLink);
        //        }
        //        if (e.Row.Cells[l + 1].Text != "&nbsp;" && e.Row.Cells[l + 1].Text != "0" && e.Row.Cells[l + 1].Text != "-")
        //        {
        //            HyperLink hLink1 = new HyperLink();
        //            hLink1.Text = e.Row.Cells[l + 1].Text;
        //            string sSf_code = dtrowClr.Rows[indx][1].ToString();

        //            if (cMnth == 12)
        //            {
        //                sCurrentDate = "01-01-" + (cYr + 1).ToString();
        //            }
        //            else
        //            {
        //                sCurrentDate = (cMnth + 1).ToString() + "-01-" + cYr.ToString();
        //            }
        //            hLink1.Attributes.Add("href", "javascript:showListedDRMet('" + sSf_code + "','" + dtrowClr.Rows[indx][2].ToString() + "','" + cMnth + "', '" + cYr + "','-1',3,4,'','" + iDrs_Mt.ToString() + "')");
        //            hLink1.Style.Add("text-decoration", "none");

        //            hLink1.Style.Add("cursor", "hand");
        //            e.Row.Cells[l + 1].Controls.Add(hLink1);
        //        }
        //        if (e.Row.Cells[l].Text != "0")
        //        {
        //            HyperLink hLink2 = new HyperLink();
        //            hLink2.Text = e.Row.Cells[l + 2].Text;
        //            string sSf_code = dtrowClr.Rows[indx][1].ToString();

        //            if (cMnth == 12)
        //            {
        //                sCurrentDate = "01-01-" + (cYr + 1).ToString();
        //            }
        //            else
        //            {
        //                sCurrentDate = (cMnth + 1).ToString() + "-01-" + cYr.ToString();
        //            }
        //            hLink2.Attributes.Add("href", "javascript:showMissedDR('" + sSf_code + "','" + div_code + "','" + cMnth + "', '" + cYr + "',1,'','" + iDrs_Msd.ToString() + "')");
        //            hLink2.Style.Add("text-decoration", "none");

        //            hLink2.Style.Add("cursor", "hand");
        //            e.Row.Cells[l + 2].Controls.Add(hLink2);

        //        }

        //        l += 2;

        //        j++;
        //    }

        //    for (int i = 4, j = 0; i < e.Row.Cells.Count; i++)
        //    {

        //        if (e.Row.Cells[i].Text != "0" && e.Row.Cells[i].Text != "-")
        //        {/*
        //            HyperLink hLnk = new HyperLink();
        //            hLnk.Text = e.Row.Cells[i].Text;
        //            hLnk.NavigateUrl = "#";
        //            hLnk.ForeColor = System.Drawing.Color.Black;
        //            hLnk.Font.Underline = false;
        //            hLnk.ToolTip = "Click to View Details";
        //            e.Row.Cells[i].Controls.Add(hLnk);*/
        //        }
        //        else if (e.Row.Cells[i].Text == "0")
        //        {
        //            if (e.Row.Cells[i].Text == "0")
        //            {
        //                e.Row.Cells[i].Text = "-";
        //                e.Row.Cells[i].Attributes.Add("style", "color:black;font-weight:normal;");
        //            }
        //        }
        //        e.Row.Cells[i].Attributes.Add("align", "center");
        //    }
        //    try
        //    {
        //        int j = Convert.ToInt32(e.Row.Cells[0].Text) - 1;
        //        e.Row.Attributes.Add("style", "background-color:" + "#" + Convert.ToString(dtrowClr.Rows[j][5].ToString()));
        //    }
        //    catch
        //    {
        //        e.Row.Attributes.Add("style", "background-color:" + "#FFFFFF");
        //    }

        //    #endregion
        //    //
        //    //e.Row.Cells[1].Wrap = false;
        //    //e.Row.Cells[2].Wrap = false;
        //    //e.Row.Cells[3].Wrap = false;
        //}
    }
    protected void btnPDF_Click(object sender, EventArgs e)
    {
        string strFileName = "rptTPView";
        Response.ContentType = "application/pdf";
        Response.AddHeader("content-disposition", "attachment;filename=" + strFileName + ".pdf");
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        StringWriter sw = new StringWriter();
        HtmlTextWriter hw = new HtmlTextWriter(sw);
        HtmlForm frm = new HtmlForm();
        pnlContents.Parent.Controls.Add(frm);
        frm.Attributes["runat"] = "server";
        frm.Controls.Add(pnlContents);
        frm.RenderControl(hw);
        StringReader sr = new StringReader(sw.ToString());
        Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 10f, 4f);
        iTextSharp.text.html.simpleparser.HTMLWorker htmlparser = new iTextSharp.text.html.simpleparser.HTMLWorker(pdfDoc);
        PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
        pdfDoc.Open();
        htmlparser.Parse(sr);
        pdfDoc.Close();
        Response.Write(pdfDoc);
        Response.End();


    }


    public override void VerifyRenderingInServerForm(Control txt_salutaion)
    {
        /* Verifies that the control is rendered */
    }

    public static void PrintWebControl(Control ControlToPrint)
    {
        StringWriter stringWrite = new StringWriter();
        System.Web.UI.HtmlTextWriter htmlWrite = new System.Web.UI.HtmlTextWriter(stringWrite);
        if (ControlToPrint is WebControl)
        {
            Unit w = new Unit(100, UnitType.Percentage);
            ((WebControl)ControlToPrint).Width = w;
        }
        Page pg = new Page();
        pg.EnableEventValidation = false;
        HtmlForm frm = new HtmlForm();
        pg.Controls.Add(frm);
        frm.Attributes.Add("runat", "server");
        frm.Controls.Add(ControlToPrint);
        pg.DesignerInitialize();
        pg.RenderControl(htmlWrite);
        string strHTML = stringWrite.ToString();
        HttpContext.Current.Response.Clear();
        HttpContext.Current.Response.Write(strHTML);
        HttpContext.Current.Response.Write("<script>window.print();</script>");
        HttpContext.Current.Response.End();

    }
    protected void btnExcel_Click(object sender, EventArgs e)
    {
        string Export = this.Page.Title;
        string attachment = "attachment; filename=" + Export + ".xls";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        Response.ContentType = "application/ms-excel";
        StringWriter sw = new StringWriter();
        HtmlTextWriter htw = new HtmlTextWriter(sw);
        HtmlForm frm = new HtmlForm();
        pnlContents.Parent.Controls.Add(frm);
        frm.Attributes["runat"] = "server";
        frm.Controls.Add(pnlContents);
        frm.RenderControl(htw);
        Response.Write(sw.ToString());
        Response.End();


    }
    protected void btnPrint_Click(object sender, EventArgs e)
    {
        Session["ctrl"] = pnlContents;
        Control ctrl = (Control)Session["ctrl"];
        PrintWebControl(ctrl);
    }

}