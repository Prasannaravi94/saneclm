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
using System.Web.UI.DataVisualization.Charting;
using System.Data.SqlClient;
using DBase_EReport;

public partial class MIS_Reports_Geo_Unlisted_Details : System.Web.UI.Page
{
    DataSet dsDoctor = null;
    string sf_code = string.Empty;
    string strFieledForceName = string.Empty;
    string hq = string.Empty;
    string desig = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        sf_code = Request.QueryString["sfcode"].ToString();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        string sProc_Name = "";
        DataTable dtrowClr = new DataTable();
        string strQry = string.Empty;
        if (!Page.IsPostBack)
        {
            sf_code = Request.QueryString["sfcode"].ToString();
            strFieledForceName = Request.QueryString["sf_name"].ToString();
            hq = Request.QueryString["sf_hq"].ToString();
            desig = Request.QueryString["sf_short"].ToString();

        }



        Doctor dc = new Doctor();
        //dsDoctor = dc.geodrsMap(sf_code);
        SqlConnection con = new SqlConnection(strConn);
        strQry = " select A.*,D.imge_name from geoUnlisteddrssts A left outer join map_GEO_UnlistCustomers D on convert(varchar,D.Cust_Code)=A.UnListedDrCode where A.sf_code='" + sf_code + "' order by sts,UnListedDr_Name ";
        dsDoctor = db.Exec_DataSet(strQry);

        if (dsDoctor.Tables[0].Rows.Count > 0)
        {
            grdDoctor.Visible = true;
            grdDoctor.DataSource = dsDoctor;
            grdDoctor.DataBind();

        }
        Exportbutton();
        LblForceName.Text = "Field Force Name : " + strFieledForceName;
    }
    protected void grdDoctor_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblDOB = (Label)e.Row.FindControl("lblDOB");
            Label lblSts = (Label)e.Row.FindControl("lblSts");
            Label lblimg = (Label)e.Row.FindControl("lblimg");
            HyperLink sts = new HyperLink();
            if (lblDOB.Text == "01/Jan/1900")
            {
                lblDOB.Text = "";
            }
            if (lblSts.Text == "0")
            {
                lblimg.Visible = true;
                lblSts.Visible = false;

            }
            else
            {
                lblSts.Text = "-";
            }
            Label lblTagimage = (Label)e.Row.FindControl("lblImgpath");
            CheckBox chkAppDel = (CheckBox)e.Row.FindControl("chkAppDel");
            if (lblTagimage.Text != "")
            {

                string url = lblTagimage.Text.ToString();
                string imagepath = "'Photos/" + url + "'";
                string path = (Server.MapPath("~/Photos/") + url);
                if (File.Exists(path))
                {
                    string imageval = lblTagimage.Text.ToString().Trim();
                    lblTagimage.Text = "<img src='../../Photos/" + imageval + "'>";
                    lblTagimage.Visible = true;
                    // lblVisiting_Card.Text = "<img src='../../Photos/" + path + "'>";
                }
                else
                {
                    lblTagimage.Text = "-";

                }
            }
            else
            {
                lblTagimage.Text = "-";

            }
        }

    }
    private void FillSalesForce()
    {
        //int tot_rows = 0;
        int tot_cols = 0;

        // Fetch the total columns for the table
        Doctor dr = new Doctor();
        if (dsDoctor.Tables[0].Rows.Count > 0)
        {
            //tot_cols = dsDoctor.Tables[0].Rows.Count;
            ViewState["dsDoctor"] = dsDoctor;
        }

        //CreateDynamicTable();
    }



    protected void btnPrint_Click(object sender, EventArgs e)
    {
        try
        {
            Session["ctrl"] = pnlContents;
            Control ctrl = (Control)Session["ctrl"];
            PrintWebControl(ctrl);
        }
        catch (Exception ex)
        {

        }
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

    private void Exportbutton()
    {
        btnExcel.Visible = true;
        btnPDF.Visible = false;
        btnPrint.Visible = true;
        btnClose.Visible = true;
    }
    protected void btnExcel_Click(object sender, EventArgs e)
    {
        try
        {
            string Export = Title;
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
        catch (Exception ex)
        {

        }
    }
    protected void btnPDF_Click(object sender, EventArgs e)
    {
        try
        {
            string strFileName = Title;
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
        catch (Exception ex)
        {

        }
    }
}