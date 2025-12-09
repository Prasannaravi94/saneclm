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
using System.Web.Services;
using DBase_EReport;
using System.Data;
using System.Data.SqlClient;
using System.Data.Sql;
using ClosedXML;
public partial class MasterFiles_AnalysisReports_rptMgr_Coverage : System.Web.UI.Page
{
    DataSet dsDoctor = null;
    DataSet dsdcr = null;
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
    string HQ = string.Empty;
    string Desg = string.Empty;
    string empid = string.Empty;
    string Join_Date = string.Empty;
    DataSet dsSalesForce = null;
    DataSet dsDoc = null;
    string tot_docSeen = "";
    string tot_Mor = "";
    string tot_Eve = "";
    string tot_Both = "";
    string tot_fldwrkDays = "";
    string strFieledForceName = string.Empty;
    string mode = string.Empty;
    DataTable dtrowClr = new DataTable();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            //div_code = Request.QueryString["div_Code"].ToString();
            div_code = Session["div_code"].ToString();
            //sMode = Request.QueryString["cMode"].ToString();
            sf_code = Request.QueryString["sf_code"].ToString();
            FMonth = Request.QueryString["Frm_Month"].ToString();
            FYear = Request.QueryString["Frm_year"].ToString();
            TMonth = Request.QueryString["To_Month"].ToString();
            TYear = Request.QueryString["To_year"].ToString();
            strFieledForceName = Request.QueryString["sf_name"].ToString();
            mode = Request.QueryString["mode"].ToString();
            SalesForce sf = new SalesForce();
            string strFrmMonth = sf.getMonthName(FMonth.Trim());
            string strToMonth = sf.getMonthName(TMonth.Trim());
            if(mode=="1")
            {
                lblHead.Text = "FieldForce Wise Listed Doctor POB Details From " + strFrmMonth + " " + FYear + " to " + " " + strToMonth + " " + " " + TYear;
            }
            else
            {
                lblHead.Text = "FieldForce Wise Chemists POB Details From " + strFrmMonth + " " + FYear + " to " + " " + strToMonth + " " + " " + TYear;
            }
            dsSalesForce = sf.GetJoiningdate(sf_code);
            if (dsSalesForce.Tables[0].Rows.Count > 0)
            {
                Join_Date = dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
            }
            LblForceName.Text = "Field Force Name : " + strFieledForceName + "<span style='font-weight: bold;color:Red;'> " + " (DOJ: " + Join_Date + ") " + "</span>";
          
            FillReport();
        }
    }
    private void FillReport()
    {
        int months = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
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
        //
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        string sProc_Name = "";
       
        sProc_Name = "Dr_Chem_Dump_details";
        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@Msf_code", sf_code);
        cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);
        cmd.Parameters.AddWithValue("@mode", mode);
        cmd.CommandTimeout = 600;
        // cmd.Parameters.AddWithValue("@stk_Code", Stok_code);
        SqlDataAdapter da = new SqlDataAdapter(cmd);

        DataSet dsts = new DataSet();
        da.Fill(dsts);
        dtrowClr = dsts.Tables[0].Copy();
        dsts.Tables[0].Columns.RemoveAt(6);
        dsts.Tables[0].Columns.RemoveAt(5);
        GrdFixation.DataSource = dsts.Tables[0];
        GrdFixation.DataBind();       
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
    //protected void btnExcel_Click(object sender, EventArgs e)
    //{
    //    string Export = this.Page.Title;
    //    string attachment = "attachment; filename=" + Export + ".xls";
    //    Response.ClearContent();
    //    Response.AddHeader("content-disposition", attachment);
    //    Response.ContentType = "application/ms-excel";
    //    StringWriter sw = new StringWriter();
    //    HtmlTextWriter htw = new HtmlTextWriter(sw);
    //    HtmlForm frm = new HtmlForm();
    //    pnlContents.Parent.Controls.Add(frm);
    //    frm.Attributes["runat"] = "server";
    //    frm.Controls.Add(pnlContents);
    //    frm.RenderControl(htw);
    //    Response.Write(sw.ToString());
    //    Response.End();
    //}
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

            #region Merge cells
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Sno", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Fieldforce Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "HQ", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Designation", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Emp Id", "#0097AC", true);
            
            //AddMergedCells(objgridviewrow, objtablecell, 0, "Pack", "#0097AC", true);
            //  AddMergedCells(objgridviewrow, objtablecell, 0, "Rate", "#0097AC", true);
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
                    AddMergedCells(objgridviewrow, objtablecell, 0, 2, sf.getMonthName(cmonth1.ToString()).Substring(0, 3) + " - " + cyear1, "#0097AC", true);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Qty", "#0097AC", false);
                    //AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Rate", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Value", "#0097AC", false);
                    cmonth1 = cmonth1 + 1;
                    if (cmonth1 == 13)
                    {
                        cmonth1 = 1;
                        cyear1 = cyear1 + 1;
                    }
                }                
            }
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Total", "#0097AC", true);

            //Lastly add the gridrow object to the gridview object at the 0th position
            //Because, the header row position is 0.          
            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);
            objGridView.Controls[0].Controls.AddAt(1, objgridviewrow2);
           
            #endregion
        }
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

    protected void GrdFixation_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;
            int k = e.Row.Cells.Count - 5;
            int cmonth = Convert.ToInt32(FMonth);
            int cyear = Convert.ToInt32(FYear);
            int iMn = 0, iYr = 0;
            var sfname="";
            #region Calculations
            e.Row.Cells[0].Text=(indx+1).ToString();
            string ff_code = dtrowClr.Rows[indx][0].ToString();

            for (int i = 0, j = 0; i < e.Row.Cells.Count; i++)
            {                
                if (ff_code.Contains("MGR"))
                {
                    e.Row.Cells[i].Attributes.Add("style", "background-color:#ffdab9");
                }
            }
            if (e.Row.Cells[1].Text == "admin")
            {
                e.Row.Cells[0].Text = "";
                e.Row.ForeColor = System.Drawing.Color.Red;
            }
            for (int i = 5; i < e.Row.Cells.Count;i++)
            {
                if (e.Row.Cells[i].Text == "0.00" || e.Row.Cells[i].Text == "0")
                {
                    e.Row.Cells[i].Text = "";
                }
            }

            //for loop
            //HyperLink hLink = new HyperLink();

            e.Row.Cells[(e.Row.Cells.Count - 1)].ForeColor = System.Drawing.Color.Red;
            if (e.Row.Cells[1].Text == "admin")
            {
                for (int i = 6; i < e.Row.Cells.Count; i++)
                {
                    if (cmonth == 13)
                    {
                        cmonth = 01; iMn = cmonth; cyear = cyear + 1; iYr = cyear;
                    }
                    else
                    {
                        iMn = cmonth; iYr = cyear;
                    }
                    if (e.Row.Cells[i].Text != "0.00" && e.Row.Cells[i].Text != "0")
                    {
                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("href", "javascript:showModalPopUp('" + sf_code + "', '" + div_code + "','" + mode + "','" + cmonth + "','" + strFieledForceName + "','" + cyear + "')");
                        hLink.ToolTip = "Click here";
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    i = i + 2;
                    cmonth = cmonth + 1;
                }
            }
            else {
                for (int i = 6; i < e.Row.Cells.Count; i++)
                {
                    if (cmonth == 13)
                    {
                        cmonth = 01; iMn = cmonth; cyear = cyear + 1; iYr = cyear;
                    }
                    else
                    {
                        iMn = cmonth; iYr = cyear;
                    }
                    if (e.Row.Cells[i].Text != "0.00" && e.Row.Cells[i].Text != "0" && (ff_code.Contains("MR")))
                    {
                        sfname = e.Row.Cells[1].Text + '-' + e.Row.Cells[2].Text + '-' + e.Row.Cells[3].Text + '-' + e.Row.Cells[4].Text;
                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("href", "javascript:showModalPopUp1('" + ff_code + "','" + cmonth + "','" + cyear + "', '" + cyear + "','" + cmonth + "','" + sfname + "','" + mode + "')");
                        hLink.ToolTip = "Click here";
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    i = i + 2;
                    cmonth = cmonth + 1;
                }
            }

            #endregion               
        }
    }
    protected void btnPrint_Click(object sender, EventArgs e)
    {
        Session["ctrl"] = pnlContents;
        Control ctrl = (Control)Session["ctrl"];
        PrintWebControl(ctrl);
    }

    [WebMethod]
    public static string ExcelDownload(string sfcode, string divcode, string mode, string month, string sf_name, string year) 
    
    
    {
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        SqlCommand cmd = new SqlCommand("Dr_Chem_Dump", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", divcode);
        cmd.Parameters.AddWithValue("@Msf_code", sfcode);
        cmd.Parameters.AddWithValue("@Month", month);
        cmd.Parameters.AddWithValue("@Year", year);
        cmd.Parameters.AddWithValue("@mode", mode);

        cmd.CommandTimeout = 8000;
        SqlDataAdapter da = new SqlDataAdapter(cmd);

        DataSet ds = new DataSet();
        DataTable dt = new DataTable();
        SalesForce sf = new SalesForce();
        da.Fill(ds);
        //ds.Tables[0].Columns.Remove("listeddrcode");
        //ds.Tables[0].Columns.Remove("sf_code");
        //ds.Tables[0].Columns.Remove("listeddrcode1");

        dt = ds.Tables[0];        
        con.Close();
        ClosedXML.Excel.XLWorkbook wbook = new ClosedXML.Excel.XLWorkbook();
        wbook.Worksheets.Add(dt, "tab1");
        // Prepare the response
        HttpResponse httpResponse = HttpContext.Current.Response;
        httpResponse.Clear();
        httpResponse.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        //Provide you file name here
        httpResponse.AddHeader("content-disposition", "attachment;filename=\"Dump.xlsx\"");

        // Flush the workbook to the Response.OutputStream
        using (MemoryStream memoryStream = new MemoryStream())
        {
            wbook.SaveAs(memoryStream);
            memoryStream.WriteTo(httpResponse.OutputStream);
            memoryStream.Close();
        }
        httpResponse.Flush();
        httpResponse.End();
        return "true";
    }

}