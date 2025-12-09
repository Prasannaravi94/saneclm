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
using System.Collections;
using DBase_EReport;
using System.Data;
using System.Data.SqlClient;
public partial class MasterFiles_ActivityReports_rpDoctorProductBusinessView_New2_AuroBindo : System.Web.UI.Page
{
    DataSet dsDoctor = null;
    DataSet dsdcr = null;
    DataSet dsdd = null;
    string search = string.Empty;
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
    string Join_Date = string.Empty;
    DataSet dsSalesForce = null;
    DataSet st = null;
    string strFieledForceName = string.Empty;
    string state_code = string.Empty;
    string mode = string.Empty;
    string Sf_CodeMGR = string.Empty;
    DataTable dtrowClr = new DataTable();
    DataTable dtrowClr2 = new DataTable();

    DataTable dtrowClr_Prod = new DataTable();
    DataTable dtrowClr_Drs = new DataTable();
    List<int> iLstMonth = new List<int>();
    List<int> iLstYear = new List<int>();
    int seen = 0;
    int Fw = 0;
    string basedOn = string.Empty;
    //string FilterType = string.Empty;
    //string FilterName = string.Empty;

    int Tot_Count = 0;

    DB_EReporting db = new DB_EReporting();
    string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();

    string sProc_Name = "";

    ArrayList Values = new ArrayList();

    protected void Page_Load(object sender, EventArgs e)
    {

        {
            div_code = Session["div_code"].ToString();
            FMonth = Request.QueryString["FMonth"].ToString();
            FYear = Request.QueryString["FYear"].ToString();
            TMonth = Request.QueryString["TMonth"].ToString();
            TYear = Request.QueryString["TYear"].ToString();
            strFieledForceName = Request.QueryString["sf_name"].ToString();
            sf_code = Request.QueryString["sf_code"].ToString();
            basedOn = Request.QueryString["basedOn"].ToString();

            SalesForce sf = new SalesForce();
            string strFrmMonth = sf.getMonthName(FMonth.Trim());
            string strToMonth = sf.getMonthName(TMonth.Trim());

            if (!Page.IsPostBack)
            {
                rbtnBased.SelectedValue = "1";
                st = sf.CheckStatecode(sf_code);
                if (st.Tables[0].Rows.Count > 0)
                {
                    state_code = st.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                }

                lblProd.Text = "Listed_Doctor_Productwise_Business_Entry_View_from_ " + "<span style='color:red'>" + strFrmMonth + " " + FYear + "</span>" + " " + "To" + " " + "<span style='color:red'>" + strToMonth + " " + TYear + "</span>";
                lblname.Text = strFieledForceName;


                if (rbtnBased.SelectedValue == "1")
                {
                    lblFilter.Visible = true;
                    ddlSrch.Visible = true;
                    ddlCodeGrp.Visible = false;
                    Btnsrc.Visible = false;
                    GrdFixation.Visible = true;
                    GrdFixation1.Visible = false;
                    GrdFixation2.Visible = false;
                    GrdFixation3.Visible = false;
                    FillReport();
                }
                else if (rbtnBased.SelectedValue == "2")
                {
                    lblFilter.Visible = false;
                    ddlSrch.Visible = false;
                    ddlCodeGrp.Visible = false;
                    Btnsrc.Visible = false;
                    GrdFixation.Visible = false;
                    GrdFixation1.Visible = true;
                    GrdFixation2.Visible = false;
                    GrdFixation3.Visible = false;
                    FillReport1();
                }
                else if (rbtnBased.SelectedValue == "3")
                {
                    lblFilter.Visible = false;
                    ddlSrch.Visible = false;
                    ddlCodeGrp.Visible = false;
                    Btnsrc.Visible = false;
                    GrdFixation.Visible = false;
                    GrdFixation1.Visible = false;
                    GrdFixation2.Visible = true;
                    GrdFixation3.Visible = false;
                    FillReport2();

                }
                else if (rbtnBased.SelectedValue == "4")
                {
                    lblFilter.Visible = false;
                    ddlSrch.Visible = false;
                    ddlCodeGrp.Visible = false;
                    Btnsrc.Visible = false;
                    GrdFixation.Visible = false;
                    GrdFixation1.Visible = false;
                    GrdFixation2.Visible = false;
                    GrdFixation3.Visible = true;
                    FillReport3();

                }

            }


        }
    }


    protected void LinkBtn_Click(object sender, EventArgs e)
    {
        //div_code = Session["div_code"].ToString();   
        //FMonth = Request.QueryString["FMnth"].ToString();
        //FYear = Request.QueryString["FYear"].ToString();
        //TMonth = Request.QueryString["TMonth"].ToString();
        //TYear = Request.QueryString["TYear"].ToString();
        //strFieledForceName = Request.QueryString["sf_name"].ToString();
        //mode = Request.QueryString["mode"].ToString();
        //Sf_CodeMGR = Request.QueryString["SfMGR"].ToString();


        //int months = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
        //int cmonth = Convert.ToInt32(FMonth);
        //int cyear = Convert.ToInt32(FYear);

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


        //SqlConnection con = new SqlConnection(strConn);
        //sProc_Name = "MGR_Covg_Analysis_Zoom"; 
        //SqlCommand cmd = new SqlCommand(sProc_Name, con);

        //if (dir1 == SortDirection.Ascending)
        //{
        //    dir1 = SortDirection.Descending;
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    cmd.Parameters.AddWithValue("@Order", "DSC");
        //}
        //else
        //{
        //    dir1 = SortDirection.Ascending;
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    cmd.Parameters.AddWithValue("@Order", "ASC");
        //}

        // cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
        //cmd.Parameters.AddWithValue("@Msf_code", Sf_CodeMGR);
        //cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);

        //if ((lblMonthExc.Text) == "Territory")
        //{
        //    cmd.Parameters.AddWithValue("@Field", "Territory");
        //}
        //if ((lblMonthExc.Text) == "Listed Dr Name")
        //{
        //    cmd.Parameters.AddWithValue("@Field", "Listed Dr Name");
        //}
        //if ((lblMonthExc.Text) == "Field Force Name with HQ")
        //{
        //    cmd.Parameters.AddWithValue("@Field", "FFName");
        //}
        //if ((lblMonthExc.Text) == "Territory Type")
        //{
        //    cmd.Parameters.AddWithValue("@Field", "Territory Type");
        //}
        //if ((lblMonthExc.Text) == "Category")
        //{
        //    cmd.Parameters.AddWithValue("@Field", "Category");
        //}
        //if ((lblMonthExc.Text) == "Speciality")
        //{
        //    cmd.Parameters.AddWithValue("@Field", "Speciality");
        //}

        //cmd.CommandTimeout = 600;
        //SqlDataAdapter da = new SqlDataAdapter(cmd);

        //da.Fill(dsts);
        //dtrowClr = dsts.Tables[0].Copy();

        //dsts.Tables[0].Columns.Remove("Sf_Code");
        //dsts.Tables[0].Columns.Remove("ListedDrCode");
        //dsts.Tables[0].Columns.Remove("ListedDrCode_srt");

        //GrdFixation.DataSource = dsts;
        //GrdFixation.DataBind();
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


    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int rowSpan, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        objtablecell.ColumnSpan = colspan;
        objtablecell.RowSpan = rowSpan;
        objtablecell.Font.Size = 10;
        objtablecell.Style.Add("background-color", backcolor);
        objtablecell.Style.Add("color", "white");
        objtablecell.Style.Add("border-color", "black");
        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objtablecell.VerticalAlign = VerticalAlign.Middle;
        objtablecell.Wrap = false;
        objgridviewrow.Cells.Add(objtablecell);
    }

    protected void AddMergedCellsLink(GridViewRow objgridviewrow, TableCell objtablecell, HyperLink hlink, int rowSpan, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        hlink = new HyperLink();
        objtablecell.Text = celltext;
        hlink.Text = celltext;
        objtablecell.ColumnSpan = colspan;
        objtablecell.RowSpan = rowSpan;
        objtablecell.Font.Size = 10;
        objtablecell.Style.Add("background-color", backcolor);
        hlink.Font.Underline = true;
        hlink.Attributes.Add("style", "cursor:pointer");
        hlink.Attributes.Add("onClick", "callServerButtonEvent('" + celltext + "','" + "" + "')");
        objtablecell.Style.Add("color", "white");
        objtablecell.Style.Add("border-color", "black");
        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objtablecell.VerticalAlign = VerticalAlign.Middle;
        objtablecell.Wrap = false;
        objtablecell.Controls.Add(hlink);
        objgridviewrow.Cells.Add(objtablecell);
    }



    #region GrdFixation
    private void FillReport()
    {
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
        //


        SqlConnection con = new SqlConnection(strConn);
        DataSet dsts = new DataSet();

        //sProc_Name = "spDocBusView_New";
        sProc_Name = "spDocBusView_New_AuroBindo";

        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@Msf_code", sf_code);
        cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);
        cmd.Parameters.AddWithValue("@basedOn", basedOn);
        cmd.Parameters.AddWithValue("@Type", ddlSrch.SelectedValue);
        cmd.Parameters.AddWithValue("@Code", ddlCodeGrp.SelectedValue);

        cmd.CommandTimeout = 600;
        SqlDataAdapter da = new SqlDataAdapter(cmd);

        da.Fill(dsts);
        dtrowClr = dsts.Tables[0].Copy();

        dsts.Tables[0].Columns.Remove("Sf_Code");
        dsts.Tables[0].Columns.Remove("ListedDrCode");
        dsts.Tables[0].Columns.Remove("ListedDrCode1");

        GrdFixation.DataSource = dsts;
        GrdFixation.DataBind();
    }


    protected void GrdFixation_RowCreated(object sender, GridViewRowEventArgs e)
    {
        SalesForce sf = new SalesForce();
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Creating a gridview object            
            GridView objGridView = (GridView)sender;

            //Creating a gridview row object
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);

            //Creating a table cell object
            TableCell objtablecell = new TableCell();
            HyperLink hlink = new HyperLink();

            #region Merge cells


            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "Employee ID", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "FieldForce Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "HQ", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "S.No", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "Listed Doctor Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "Category", "#0097AC", true);

            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "Speciality", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "Class", "#0097AC", true);
            //AddMergedCells(objgridviewrow, objtablecell, 1, 0, "Qualification", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "Subarea", "#0097AC", true);


            FMonth = Request.QueryString["FMonth"].ToString();
            FYear = Request.QueryString["FYear"].ToString();
            TMonth = Request.QueryString["TMonth"].ToString();
            TYear = Request.QueryString["TYear"].ToString();


            int months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
            int cmonth1 = Convert.ToInt32(FMonth);
            int cyear1 = Convert.ToInt32(FYear);
            //AddMergedCells(objgridviewrow, objtablecell, 0, months1 + 1, "Visit Date", "#0097AC", true);

            ViewState["months"] = months1;
            ViewState["cmonth"] = cmonth1;
            ViewState["cyear"] = cyear1;
            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            GridViewRow objgridviewrow3 = new GridViewRow(3, 0, DataControlRowType.Header, DataControlRowState.Insert);
            SecSale ss = new SecSale();
            TableCell objtablecell2 = new TableCell();
            TableCell objtablecell3 = new TableCell();
            if (months1 >= 0)
            {
                for (int j = 1; j <= months1 + 1; j++)
                {
                    AddMergedCells(objgridviewrow, objtablecell, 1, 0, sf.getMonthName(cmonth1.ToString()).Substring(0, 3) + " - " + cyear1, "#0097AC", true);
                    cmonth1 = cmonth1 + 1;
                    if (cmonth1 == 13)
                    {
                        cmonth1 = 1;
                        cyear1 = cyear1 + 1;
                    }
                }
            }
            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "Total", "#0097AC", true);
            //Lastly add the gridrow object to the gridview object at the 0th position
            //Because, the header row position is 0.

            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);
            //objGridView.Controls[0].Controls.AddAt(1, objgridviewrow2);

            #endregion
        }
    }

    protected void GrdFixation_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;
            int k = e.Row.Cells.Count - 5;
            int qty = 0;

            e.Row.Cells[3].Text = (indx + 1).ToString();

            #region Calculations
            int months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth);
            #endregion


            string a1 = e.Row.Cells[1].Text;
            if (a1 == "ZZZZ")
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[1].Visible = false;
                e.Row.Cells[2].Visible = false;
                e.Row.Cells[3].Visible = false;
                e.Row.Cells[4].Visible = false;
                e.Row.Cells[5].Visible = false;
                e.Row.Cells[6].Visible = false;
                e.Row.Cells[7].Visible = false;
                e.Row.Cells[8].ColumnSpan = 9;
                e.Row.Cells[8].Text = "Grand Total";
                for (int n = 0; n <= e.Row.Cells.Count - 1; n++)
                {
                    e.Row.Cells[n].HorizontalAlign = HorizontalAlign.Center;
                    e.Row.Cells[n].Height = 30;
                    e.Row.Cells[n].Attributes.Add("style", "font-weight:bold;");
                    e.Row.Cells[n].Style.Add("font-size", "12pt");
                    //e.Row.Cells[n].Style.Add("font-size", "12pt");

                    e.Row.Cells[n].Style.Add("color", "Red");
                    e.Row.Cells[n].Style.Add("border-color", "black");
                }
            }
            else
            {
                for (int i1 = 9; i1 < e.Row.Cells.Count; i1++)
                {
                    e.Row.Cells[i1].Attributes.Add("align", "center");
                    e.Row.Cells[i1].Style.Add("background-color", "White");
                    e.Row.Cells[i1].Style.Add("color", "black");
                    e.Row.Cells[i1].Style.Add("border-color", "black");
                    e.Row.Cells[i1].Attributes.Add("style", "font-weight:bold;");
                    e.Row.Cells[i1].Style.Add("font-size", "10pt");
                }
            }
            e.Row.Cells[0].Attributes.Add("align", "center");
            e.Row.Cells[3].Attributes.Add("align", "center");


            int RowSpan = 2;
            int RowSpan1 = 2;

            for (int i = GrdFixation.Rows.Count - 2; i >= 0; i--)
            {
                GridViewRow currRow = GrdFixation.Rows[i];
                GridViewRow prevRow = GrdFixation.Rows[i + 1];
                if (currRow.Cells[2].Text == prevRow.Cells[2].Text)
                {

                    // string val = prevRow.Cells[0].Text;
                    //slno1 += 1;

                    //currRow.Cells[0].Text = slno1.ToString();

                    currRow.Cells[0].RowSpan = RowSpan;
                    prevRow.Cells[0].Visible = false;
                    currRow.Cells[1].RowSpan = RowSpan;
                    prevRow.Cells[1].Visible = false;
                    currRow.Cells[2].RowSpan = RowSpan;
                    prevRow.Cells[2].Visible = false;
                    //currRow.Cells[3].RowSpan = RowSpan;
                    //prevRow.Cells[3].Visible = false;
                    RowSpan++;
                }
                else
                {
                    RowSpan = 2;
                    //slno1 += 1;
                    //currRow.Cells[0].Text = slno1.ToString();
                    // currRow.Cells[0].Text = currRow.Cells[0].Text;
                }
            }
        }
    }
    #endregion

    #region GrdFixation1_Prodwise

    private void FillReport1()
    {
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
        //
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DataSet dsts_Prod = new DataSet();

        SqlConnection con = new SqlConnection(strConn);

        sProc_Name = "spDocBus_Prodwise_View_New_AuroBindo";

        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@Msf_code", sf_code);
        cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);
        cmd.Parameters.AddWithValue("@basedOn", basedOn);
        cmd.Parameters.AddWithValue("@State_Code", state_code);
        cmd.CommandTimeout = 600;
        SqlDataAdapter da = new SqlDataAdapter(cmd);

        da.Fill(dsts_Prod);
        dtrowClr_Prod = dsts_Prod.Tables[0].Copy();

        dsts_Prod.Tables[0].Columns.Remove("product_Detail_Code");
        dsts_Prod.Tables[0].Columns.Remove("product_Detail_Code1");
        dsts_Prod.Tables[0].Columns.Remove("ListedDrCode");
        dsts_Prod.Tables[0].Columns.Remove("ListedDrCode1");

        GrdFixation1.DataSource = dsts_Prod;
        GrdFixation1.DataBind();
    }


    protected void GrdFixation1_RowCreated(object sender, GridViewRowEventArgs e)
    {
        SalesForce sf = new SalesForce();
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Creating a gridview object            
            GridView objGridView1 = (GridView)sender;

            //Creating a gridview row object
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);

            //Creating a table cell object
            TableCell objtablecell = new TableCell();
            HyperLink hlink = new HyperLink();

            #region Merge cells

            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "S.No", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Product Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Pack", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "ERP Code", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Doctor Name", "#0097AC", true);


            FMonth = Request.QueryString["FMonth"].ToString();
            FYear = Request.QueryString["FYear"].ToString();
            TMonth = Request.QueryString["TMonth"].ToString();
            TYear = Request.QueryString["TYear"].ToString();


            int months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
            int cmonth1 = Convert.ToInt32(FMonth);
            int cyear1 = Convert.ToInt32(FYear);


            ViewState["months"] = months1;
            ViewState["cmonth"] = cmonth1;
            ViewState["cyear"] = cyear1;
            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            GridViewRow objgridviewrow3 = new GridViewRow(3, 0, DataControlRowType.Header, DataControlRowState.Insert);
            SecSale ss = new SecSale();
            TableCell objtablecell2 = new TableCell();
            TableCell objtablecell3 = new TableCell();
            if (months1 >= 0)
            {
                for (int j = 1; j <= months1 + 1; j++)
                {
                    AddMergedCells(objgridviewrow, objtablecell, 1, 2, sf.getMonthName(cmonth1.ToString()).Substring(0, 3) + " - " + cyear1, "#0097AC", true);
                    AddMergedCells(objgridviewrow2, objtablecell2, 1, 1, "Qty", "#0097AC", true);
                    AddMergedCells(objgridviewrow2, objtablecell2, 1, 1, "Val", "#0097AC", true);
                    cmonth1 = cmonth1 + 1;
                    if (cmonth1 == 13)
                    {
                        cmonth1 = 1;
                        cyear1 = cyear1 + 1;
                    }
                }
            }
            AddMergedCells(objgridviewrow, objtablecell, 1, 2, "Total", "#0097AC", true);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Qty", "#0097AC", true);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Val", "#0097AC", true);
            //Lastly add the gridrow object to the gridview object at the 0th position
            //Because, the header row position is 0.

            objGridView1.Controls[0].Controls.AddAt(0, objgridviewrow);
            objGridView1.Controls[0].Controls.AddAt(1, objgridviewrow2);

            #endregion
        }
    }


    protected void GrdFixation1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;
            int k = e.Row.Cells.Count - 5;
            int qty = 0;

            //e.Row.Cells[0].Text = (indx + 1).ToString();

            #region Calculations
            int months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth);
            #endregion


            string a1 = e.Row.Cells[1].Text;
            if (a1 == "ZZZZ")
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[1].Visible = false;
                e.Row.Cells[2].Visible = false;
                e.Row.Cells[3].ColumnSpan = 4;
                e.Row.Cells[3].Text = "Grand Total";
                for (int n = 0; n <= e.Row.Cells.Count - 1; n++)
                {
                    e.Row.Cells[n].HorizontalAlign = HorizontalAlign.Center;
                    e.Row.Cells[n].Height = 30;
                    e.Row.Cells[n].Attributes.Add("style", "font-weight:bold;");
                    e.Row.Cells[n].Style.Add("font-size", "12pt");
                    //e.Row.Cells[n].Style.Add("font-size", "12pt");

                    e.Row.Cells[n].Style.Add("color", "Red");
                    e.Row.Cells[n].Style.Add("border-color", "black");
                }
            }
            else
            {
                for (int i1 = 5; i1 < e.Row.Cells.Count; i1++)
                {
                    e.Row.Cells[i1].Attributes.Add("align", "center");
                    e.Row.Cells[i1].Style.Add("background-color", "White");
                    e.Row.Cells[i1].Style.Add("color", "black");
                    e.Row.Cells[i1].Style.Add("border-color", "black");
                    e.Row.Cells[i1].Attributes.Add("style", "font-weight:bold;");
                    e.Row.Cells[i1].Style.Add("font-size", "10pt");
                }
            }
            e.Row.Cells[0].Attributes.Add("align", "center");
            e.Row.Cells[3].Attributes.Add("align", "center");


            int RowSpan = 2;
            int RowSpan1 = 2;

            for (int i = GrdFixation1.Rows.Count - 2; i >= 0; i--)
            {
                GridViewRow currRow = GrdFixation1.Rows[i];
                GridViewRow prevRow = GrdFixation1.Rows[i + 1];
                if (currRow.Cells[1].Text == prevRow.Cells[1].Text)
                {

                    // string val = prevRow.Cells[0].Text;
                    //slno1 += 1;

                    //currRow.Cells[0].Text = slno1.ToString();

                    currRow.Cells[0].RowSpan = RowSpan;
                    prevRow.Cells[0].Visible = false;
                    currRow.Cells[1].RowSpan = RowSpan;
                    prevRow.Cells[1].Visible = false;
                    currRow.Cells[2].RowSpan = RowSpan;
                    prevRow.Cells[2].Visible = false;
                    currRow.Cells[3].RowSpan = RowSpan;
                    prevRow.Cells[3].Visible = false;
                    RowSpan++;
                }
                else
                {
                    RowSpan = 2;
                    //slno1 += 1;
                    //currRow.Cells[0].Text = slno1.ToString();
                    // currRow.Cells[0].Text = currRow.Cells[0].Text;
                }
            }
        }
    }


    #endregion


    #region GrdFixation2_Drwise

    private void FillReport2()
    {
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
        //
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DataSet dsts_Drs = new DataSet();
        SqlConnection con = new SqlConnection(strConn);

        sProc_Name = "spDocBus_Drswise_View_New_AuroBindo";

        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@Msf_code", sf_code);
        cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);
        cmd.Parameters.AddWithValue("@basedOn", basedOn);
        cmd.Parameters.AddWithValue("@State_Code", state_code);
        cmd.CommandTimeout = 600;
        SqlDataAdapter da = new SqlDataAdapter(cmd);

        da.Fill(dsts_Drs);
        dtrowClr_Drs = dsts_Drs.Tables[0].Copy();

        dsts_Drs.Tables[0].Columns.Remove("product_Detail_Code");
        dsts_Drs.Tables[0].Columns.Remove("product_Detail_Code1");
        dsts_Drs.Tables[0].Columns.Remove("ListedDrCode");
        dsts_Drs.Tables[0].Columns.Remove("ListedDrCode1");

        GrdFixation2.DataSource = dsts_Drs;
        GrdFixation2.DataBind();
    }

    protected void GrdFixation2_RowCreated(object sender, GridViewRowEventArgs e)
    {
        SalesForce sf = new SalesForce();
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Creating a gridview object            
            GridView objGridView1 = (GridView)sender;

            //Creating a gridview row object
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);

            //Creating a table cell object
            TableCell objtablecell = new TableCell();
            HyperLink hlink = new HyperLink();

            #region Merge cells

            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "S.No", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Doctor Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Product Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Pack", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "ERP Code", "#0097AC", true);



            FMonth = Request.QueryString["FMonth"].ToString();
            FYear = Request.QueryString["FYear"].ToString();
            TMonth = Request.QueryString["TMonth"].ToString();
            TYear = Request.QueryString["TYear"].ToString();


            int months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
            int cmonth1 = Convert.ToInt32(FMonth);
            int cyear1 = Convert.ToInt32(FYear);


            ViewState["months"] = months1;
            ViewState["cmonth"] = cmonth1;
            ViewState["cyear"] = cyear1;
            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            GridViewRow objgridviewrow3 = new GridViewRow(3, 0, DataControlRowType.Header, DataControlRowState.Insert);
            SecSale ss = new SecSale();
            TableCell objtablecell2 = new TableCell();
            TableCell objtablecell3 = new TableCell();
            if (months1 >= 0)
            {
                for (int j = 1; j <= months1 + 1; j++)
                {
                    AddMergedCells(objgridviewrow, objtablecell, 1, 2, sf.getMonthName(cmonth1.ToString()).Substring(0, 3) + " - " + cyear1, "#0097AC", true);
                    AddMergedCells(objgridviewrow2, objtablecell2, 1, 1, "Qty", "#0097AC", true);
                    AddMergedCells(objgridviewrow2, objtablecell2, 1, 1, "Val", "#0097AC", true);
                    cmonth1 = cmonth1 + 1;
                    if (cmonth1 == 13)
                    {
                        cmonth1 = 1;
                        cyear1 = cyear1 + 1;
                    }
                }
            }
            AddMergedCells(objgridviewrow, objtablecell, 1, 2, "Total", "#0097AC", true);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Qty", "#0097AC", true);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Val", "#0097AC", true);
            //Lastly add the gridrow object to the gridview object at the 0th position
            //Because, the header row position is 0.

            objGridView1.Controls[0].Controls.AddAt(0, objgridviewrow);
            objGridView1.Controls[0].Controls.AddAt(1, objgridviewrow2);

            #endregion
        }
    }

    protected void GrdFixation2_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;
            int k = e.Row.Cells.Count - 5;
            int qty = 0;

            //e.Row.Cells[0].Text = (indx + 1).ToString();

            #region Calculations
            int months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth);
            #endregion


            string a1 = e.Row.Cells[1].Text;
            if (a1 == "ZZZZ")
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[1].Visible = false;
                e.Row.Cells[2].Visible = false;
                e.Row.Cells[3].Visible = false;
                e.Row.Cells[4].ColumnSpan = 5;
                e.Row.Cells[4].Text = "Grand Total";
                for (int n = 0; n <= e.Row.Cells.Count - 1; n++)
                {
                    e.Row.Cells[n].HorizontalAlign = HorizontalAlign.Center;
                    e.Row.Cells[n].Height = 30;
                    e.Row.Cells[n].Attributes.Add("style", "font-weight:bold;");
                    e.Row.Cells[n].Style.Add("font-size", "12pt");
                    //e.Row.Cells[n].Style.Add("font-size", "12pt");

                    e.Row.Cells[n].Style.Add("color", "Red");
                    e.Row.Cells[n].Style.Add("border-color", "black");
                }
            }
            else
            {
                for (int i1 = 5; i1 < e.Row.Cells.Count; i1++)
                {
                    e.Row.Cells[i1].Attributes.Add("align", "center");
                    e.Row.Cells[i1].Style.Add("background-color", "White");
                    e.Row.Cells[i1].Style.Add("color", "black");
                    e.Row.Cells[i1].Style.Add("border-color", "black");
                    e.Row.Cells[i1].Attributes.Add("style", "font-weight:bold;");
                    e.Row.Cells[i1].Style.Add("font-size", "10pt");
                }
            }
            e.Row.Cells[0].Attributes.Add("align", "center");
            e.Row.Cells[3].Attributes.Add("align", "center");


            int RowSpan = 2;
            int RowSpan1 = 2;

            for (int i = GrdFixation2.Rows.Count - 2; i >= 0; i--)
            {
                GridViewRow currRow = GrdFixation2.Rows[i];
                GridViewRow prevRow = GrdFixation2.Rows[i + 1];
                if (currRow.Cells[1].Text == prevRow.Cells[1].Text)
                {

                    // string val = prevRow.Cells[0].Text;
                    //slno1 += 1;

                    //currRow.Cells[0].Text = slno1.ToString();

                    currRow.Cells[0].RowSpan = RowSpan;
                    prevRow.Cells[0].Visible = false;
                    currRow.Cells[1].RowSpan = RowSpan;
                    prevRow.Cells[1].Visible = false;
                    //currRow.Cells[2].RowSpan = RowSpan;
                    //prevRow.Cells[2].Visible = false;
                    //currRow.Cells[3].RowSpan = RowSpan;
                    //prevRow.Cells[3].Visible = false;
                    RowSpan++;
                }
                else
                {
                    RowSpan = 2;
                    //slno1 += 1;
                    //currRow.Cells[0].Text = slno1.ToString();
                    // currRow.Cells[0].Text = currRow.Cells[0].Text;
                }
            }
        }
    }
    #endregion

    #region GrdFixation3_Drwise

    private void FillReport3()
    {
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
        //
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DataSet dsts_Drs = new DataSet();
        SqlConnection con = new SqlConnection(strConn);

        sProc_Name = "spDocBus_Territorywise_View_New_AuroBindo";

        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@Msf_code", sf_code);
        cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);
        cmd.Parameters.AddWithValue("@basedOn", basedOn);
        cmd.Parameters.AddWithValue("@State_Code", state_code);
        cmd.CommandTimeout = 600;
        SqlDataAdapter da = new SqlDataAdapter(cmd);

        da.Fill(dsts_Drs);
        dtrowClr_Drs = dsts_Drs.Tables[0].Copy();

        dsts_Drs.Tables[0].Columns.Remove("S_No");
        //dsts_Drs.Tables[0].Columns.Remove("product_Detail_Name");        
        //dsts_Drs.Tables[0].Columns.Remove("product_Detail_Code");
        dsts_Drs.Tables[0].Columns.Remove("TERRITORYCODE");
        dsts_Drs.Tables[0].Columns.Remove("TERRITORYCODE1");

        GrdFixation3.DataSource = dsts_Drs;
        GrdFixation3.DataBind();
    }

    protected void GrdFixation3_RowCreated(object sender, GridViewRowEventArgs e)
    {
        SalesForce sf = new SalesForce();
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Creating a gridview object            
            GridView objGridView1 = (GridView)sender;

            //Creating a gridview row object
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);

            //Creating a table cell object
            TableCell objtablecell = new TableCell();
            HyperLink hlink = new HyperLink();

            #region Merge cells

            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Emp Code", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Fieldforce Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Designation", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "HQ", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Territory Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Territory Type", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "No.of Drs Available (as per Active list)", "#0097AC", true);



            FMonth = Request.QueryString["FMonth"].ToString();
            FYear = Request.QueryString["FYear"].ToString();
            TMonth = Request.QueryString["TMonth"].ToString();
            TYear = Request.QueryString["TYear"].ToString();


            int months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
            int cmonth1 = Convert.ToInt32(FMonth);
            int cyear1 = Convert.ToInt32(FYear);


            ViewState["months"] = months1;
            ViewState["cmonth"] = cmonth1;
            ViewState["cyear"] = cyear1;
            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            GridViewRow objgridviewrow3 = new GridViewRow(3, 0, DataControlRowType.Header, DataControlRowState.Insert);
            SecSale ss = new SecSale();
            TableCell objtablecell2 = new TableCell();
            TableCell objtablecell3 = new TableCell();
            if (months1 >= 0)
            {
                for (int j = 1; j <= months1 + 1; j++)
                {
                    AddMergedCells(objgridviewrow, objtablecell, 1, 2, sf.getMonthName(cmonth1.ToString()).Substring(0, 3) + " - " + cyear1, "#0097AC", true);
                    AddMergedCells(objgridviewrow2, objtablecell2, 1, 1, "Qty", "#0097AC", true);
                    AddMergedCells(objgridviewrow2, objtablecell2, 1, 1, "Val", "#0097AC", true);
                    cmonth1 = cmonth1 + 1;
                    if (cmonth1 == 13)
                    {
                        cmonth1 = 1;
                        cyear1 = cyear1 + 1;
                    }
                }
            }
            AddMergedCells(objgridviewrow, objtablecell, 1, 2, "Total", "#0097AC", true);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Qty", "#0097AC", true);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Val", "#0097AC", true);
            //Lastly add the gridrow object to the gridview object at the 0th position
            //Because, the header row position is 0.

            objGridView1.Controls[0].Controls.AddAt(0, objgridviewrow);
            objGridView1.Controls[0].Controls.AddAt(1, objgridviewrow2);

            #endregion
        }
    }

    protected void GrdFixation3_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;
            int k = e.Row.Cells.Count - 5;
            int qty = 0;

            //e.Row.Cells[0].Text = (indx + 1).ToString();

            #region Calculations
            int months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth);
            #endregion


            string a1 = e.Row.Cells[1].Text;
            if (a1 == "ZZZZ")
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[1].Visible = false;
                e.Row.Cells[2].Visible = false;
                e.Row.Cells[3].Visible = false;
                e.Row.Cells[4].ColumnSpan = 5;
                e.Row.Cells[4].Text = "Grand Total";
                for (int n = 0; n <= e.Row.Cells.Count - 1; n++)
                {
                    e.Row.Cells[n].HorizontalAlign = HorizontalAlign.Center;
                    e.Row.Cells[n].Height = 30;
                    e.Row.Cells[n].Attributes.Add("style", "font-weight:bold;");
                    e.Row.Cells[n].Style.Add("font-size", "12pt");
                    //e.Row.Cells[n].Style.Add("font-size", "12pt");

                    e.Row.Cells[n].Style.Add("color", "Red");
                    e.Row.Cells[n].Style.Add("border-color", "black");
                }
            }
            else
            {
                for (int i1 = 5; i1 < e.Row.Cells.Count; i1++)
                {
                    e.Row.Cells[i1].Attributes.Add("align", "center");
                    e.Row.Cells[i1].Style.Add("background-color", "White");
                    e.Row.Cells[i1].Style.Add("color", "black");
                    e.Row.Cells[i1].Style.Add("border-color", "black");
                    e.Row.Cells[i1].Attributes.Add("style", "font-weight:bold;");
                    e.Row.Cells[i1].Style.Add("font-size", "10pt");
                }
            }
            e.Row.Cells[0].Attributes.Add("align", "center");
            e.Row.Cells[3].Attributes.Add("align", "center");


            int RowSpan = 2;
            int RowSpan1 = 2;

            for (int i = GrdFixation3.Rows.Count - 2; i >= 0; i--)
            {
                GridViewRow currRow = GrdFixation3.Rows[i];
                GridViewRow prevRow = GrdFixation3.Rows[i + 1];
                if (currRow.Cells[1].Text == prevRow.Cells[1].Text)
                {

                    // string val = prevRow.Cells[0].Text;
                    //slno1 += 1;

                    //currRow.Cells[0].Text = slno1.ToString();

                    currRow.Cells[0].RowSpan = RowSpan;
                    prevRow.Cells[0].Visible = false;
                    currRow.Cells[1].RowSpan = RowSpan;
                    prevRow.Cells[1].Visible = false;
                    //currRow.Cells[2].RowSpan = RowSpan;
                    //prevRow.Cells[2].Visible = false;
                    //currRow.Cells[3].RowSpan = RowSpan;
                    //prevRow.Cells[3].Visible = false;
                    RowSpan++;
                }
                else
                {
                    RowSpan = 2;
                    //slno1 += 1;
                    //currRow.Cells[0].Text = slno1.ToString();
                    // currRow.Cells[0].Text = currRow.Cells[0].Text;
                }
            }
        }
    }
    #endregion

    protected void btnPrint_Click(object sender, EventArgs e)
    {
        Session["ctrl"] = pnlContents;
        Control ctrl = (Control)Session["ctrl"];
        PrintWebControl(ctrl);
    }

    public SortDirection dir1
    {
        get
        {
            if (ViewState["dirState"] == null)
            {
                ViewState["dirState"] = SortDirection.Ascending;
            }
            return (SortDirection)ViewState["dirState"];
        }
        set
        {
            ViewState["dirState"] = value;
        }
    }
    protected void rbtnBased_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbtnBased.SelectedValue == "1")
        {
            lblFilter.Visible = true;
            ddlSrch.Visible = true;
            GrdFixation.Visible = true;
            GrdFixation1.Visible = false;
            GrdFixation2.Visible = false;
            GrdFixation3.Visible = false;
            FillReport();
        }
        else if (rbtnBased.SelectedValue == "2")
        {
            lblFilter.Visible = false;
            ddlSrch.Visible = false;
            ddlCodeGrp.Visible = false;
            Btnsrc.Visible = false;
            GrdFixation.Visible = false;
            GrdFixation1.Visible = true;
            GrdFixation2.Visible = false;
            GrdFixation3.Visible = false;
            FillReport1();
        }
        else if (rbtnBased.SelectedValue == "3")
        {
            lblFilter.Visible = false;
            ddlSrch.Visible = false;
            ddlCodeGrp.Visible = false;
            Btnsrc.Visible = false;
            GrdFixation.Visible = false;
            GrdFixation1.Visible = false;
            GrdFixation2.Visible = true;
            GrdFixation3.Visible = false;
            FillReport2();
        }
        else if (rbtnBased.SelectedValue == "4")
        {
            lblFilter.Visible = false;
            ddlSrch.Visible = false;
            ddlCodeGrp.Visible = false;
            Btnsrc.Visible = false;
            GrdFixation.Visible = false;
            GrdFixation1.Visible = false;
            GrdFixation2.Visible = false;
            GrdFixation3.Visible = true;
            FillReport3();
        }
    }


    protected void ddlSrch_SelectedIndexChanged(object sender, EventArgs e)
    {
        int search = Convert.ToInt32(ddlSrch.SelectedValue);
        ddlCodeGrp.Items.Clear();
        if (search == 0)
        {
            ddlCodeGrp.Visible = false;
            Btnsrc.Visible = false;
            FillReport();

        }
        if (search == 1)
        {
            ddlCodeGrp.Visible = true;
            Btnsrc.Visible = true;
            FillCategory();
        }
        if (search == 2)
        {
            ddlCodeGrp.Visible = true;
            Btnsrc.Visible = true;
            FillSpeciality();
        }
        if (search == 3)
        {
            ddlCodeGrp.Visible = true;
            Btnsrc.Visible = true;
            FillClass();
        }
    }

    private void FillCategory()
    {
        SalesForce sf = new SalesForce();
        dsDoctor = sf.getDoctorCategory(div_code);
        if (dsDoctor.Tables[0].Rows.Count > 0)
        {
            ddlCodeGrp.DataTextField = "Doc_Cat_SName";
            ddlCodeGrp.DataValueField = "Doc_Cat_Code";
            ddlCodeGrp.DataSource = dsDoctor;
            ddlCodeGrp.DataBind();
        }
    }

    private void FillSpeciality()
    {
        SalesForce sf = new SalesForce();
        dsDoctor = sf.getDoctorSpecs(div_code);
        if (dsDoctor.Tables[0].Rows.Count > 0)
        {
            ddlCodeGrp.DataTextField = "Doc_Special_SName";
            ddlCodeGrp.DataValueField = "Doc_Special_Code";
            ddlCodeGrp.DataSource = dsDoctor;
            ddlCodeGrp.DataBind();
        }
    }

    private void FillClass()
    {
        SalesForce sf = new SalesForce();
        dsDoctor = sf.getDoctorClass(div_code);
        if (dsDoctor.Tables[0].Rows.Count > 0)
        {
            ddlCodeGrp.DataTextField = "Doc_ClsSName";
            ddlCodeGrp.DataValueField = "Doc_ClsCode";
            ddlCodeGrp.DataSource = dsDoctor;
            ddlCodeGrp.DataBind();
        }
    }

    protected void Btnsrc_Click(object sender, EventArgs e)
    {
        if (rbtnBased.SelectedValue == "1")
        {
            GrdFixation.Visible = true;
            GrdFixation1.Visible = false;
            GrdFixation2.Visible = false;
            FillReport();
        }
    }
}
