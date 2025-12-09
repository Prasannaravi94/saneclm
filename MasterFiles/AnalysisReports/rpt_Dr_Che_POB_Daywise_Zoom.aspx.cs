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
public partial class MasterFiles_AnalysisReports_rptMgr_Coverage : System.Web.UI.Page
{
    DataSet dsDoctor = null;
    DataSet dsdcr = null;
    string sf_code = string.Empty;
    string Month = string.Empty;
    string Year = string.Empty;
    string div_code = string.Empty;
    string sReturn = string.Empty;
    string sDay = string.Empty;
    string sCnt = string.Empty;
    string HQ = string.Empty;
    string Desg = string.Empty;
    string empid = string.Empty;
    string Join_Date = string.Empty;
    string prdvalue = string.Empty;
    string prdname = string.Empty;
    DataSet dsSalesForce = null;
    DataSet dsDoc = null;
    string tot_docSeen = "";
    string tot_Mor = "";
    string tot_Eve = "";
    string tot_Both = "";
    string tot_fldwrkDays = "";
    string strFieledForceName = string.Empty;
    DataTable dtrowClr = new DataTable();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            //div_code = Request.QueryString["div_Code"].ToString();
            div_code = Session["div_code"].ToString();
            //sMode = Request.QueryString["cMode"].ToString();
            sf_code = Request.QueryString["sf_code"].ToString();
            Month = Request.QueryString["Month"].ToString();
            Year = Request.QueryString["year"].ToString();
            prdvalue = Request.QueryString["prdvalue"].ToString();
            prdname = Request.QueryString["prdname"].ToString();  
            strFieledForceName = Request.QueryString["sf_name"].ToString();
            SalesForce sf = new SalesForce();
            string strFrmMonth = sf.getMonthName(Month.Trim());
           
            lblHead.Text = "Listed Dr/Chem wise POB Details For " + strFrmMonth + " " + Year ;
            
            dsSalesForce = sf.GetJoiningdate(sf_code);
            if (dsSalesForce.Tables[0].Rows.Count > 0)
            {
                Join_Date = dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
            }
            LblForceName.Text = "Field Force Name : " + strFieledForceName + "<span style='font-weight: bold;color:Red;'> " + " (DOJ: " + Join_Date + ") " + "</span>";
          
            //dsSalesForce = sf.getsfcodedetails(sf_code);
            //if (dsSalesForce.Tables[0].Rows.Count > 0)
            //{
            //    HQ = dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
            //    Desg = dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(1).ToString();
            //    empid = dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(2).ToString();
            //    Join_Date = dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(3).ToString();
            //}
            ////LblForceName.Text = "Field Force Name : " + strFieledForceName + "<span style='font-weight: bold;color:Red;'> " + " (DOJ: " + Join_Date + ") " + "</span>";
            //LblForceName.Text = "Field Force Name : " + strFieledForceName + " <span style='padding-right:5%' </span>";
            //lblhq.Text = "HQ: " + HQ;
            //lbldesg.Text = "Designation: " + Desg;
            //lblempid.Text = "Emp id: " + empid;
            //lbldoj.Text = "DOJ: " + Join_Date;
           
            FillReport();
        }
    }
    private void FillReport()
    {
        //
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        string sProc_Name = "";
       
        //sProc_Name = "Dr_Chem_POB_Daywise_Zoom";
        sProc_Name = "Dr_Chem_POB_Daywise_Zoom_dev";
        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@Msf_code", sf_code);
        cmd.Parameters.AddWithValue("@Month", Month);
        cmd.Parameters.AddWithValue("@Year", Year);
        cmd.Parameters.AddWithValue("@prdvalue", prdvalue);
        cmd.CommandTimeout = 600;
        // cmd.Parameters.AddWithValue("@stk_Code", Stok_code);
        SqlDataAdapter da = new SqlDataAdapter(cmd);

        DataSet dsts = new DataSet();
        da.Fill(dsts);
        dtrowClr = dsts.Tables[0].Copy();
        dsts.Tables[0].Columns.RemoveAt(8);
        dsts.Tables[0].Columns.RemoveAt(2);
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
            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            GridViewRow objgridviewrow3 = new GridViewRow(3, 0, DataControlRowType.Header, DataControlRowState.Insert);

            //Creating a table cell object
            TableCell objtablecell = new TableCell();
            TableCell objtablecell2 = new TableCell();
            TableCell objtablecell3 = new TableCell();

            #region Merge cells
            AddMergedCells(objgridviewrow, objtablecell, 3, 0, "Sno", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 3, 0, "Listed Dr Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 3, 0, "Chemist Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 3, 0, "Speciality", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 3, 0, "Category", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 3, 0, "Territory", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 3, 0, "Visit Dt", "#0097AC", false);

            string[] prdlist = prdname.Split(',');
            for (int i = 0; i < prdlist.Length; i++)
            {
                prdlist[i] = prdlist[i].Trim();
                AddMergedCells(objgridviewrow, objtablecell, 0, 2, prdlist[i].ToString(), "#0097AC", true);
                AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Qty", "#0097AC", false);
                AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Val", "#0097AC", false);
            }
            AddMergedCells(objgridviewrow, objtablecell, 0, 2, "Total", "#0097AC", true);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Qty", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Val", "#0097AC", false);

            //Lastly add the gridrow object to the gridview object at the 0th position
            //Because, the header row position is 0.          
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
            int a = e.Row.Cells.Count - 1;
            decimal total=0;
            #region Calculations
            e.Row.Cells[0].Text=(indx+1).ToString();
            if (e.Row.Cells[1].Text == "Total")
            {
                e.Row.Cells[0].Text = "";
                e.Row.Cells[1].Text = "Total";
                e.Row.ForeColor = System.Drawing.Color.Red;
            }
            //for (int i = 7; i < e.Row.Cells.Count; i++)
            //{
            //    if (e.Row.Cells[i].Text == "&nbsp;")
            //    {
            //        e.Row.Cells[i].Text = "0";
            //    }
            //    total = total + Convert.ToDecimal(e.Row.Cells[i].Text);
            //    i = i + 2;
            //}
            //e.Row.Cells[(e.Row.Cells.Count - 1)].Text = total.ToString();
            //e.Row.Cells[(e.Row.Cells.Count - 1)].ForeColor = System.Drawing.Color.Red;
            for (int i = 7; i < e.Row.Cells.Count;i++)
            {
                if (e.Row.Cells[i].Text == "0.00" || e.Row.Cells[i].Text == "0")
                {
                    e.Row.Cells[i].Text = "";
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
}