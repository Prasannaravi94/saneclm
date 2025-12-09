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

public partial class MIS_Reports_rptSampleGift_details2 : System.Web.UI.Page
{
    DataSet dsProduct = null;
    DataSet dsDr = null;
    string sCmd = string.Empty;
    string div_code = string.Empty;
    string ProdBrdCode = string.Empty;
    string ProdCode = string.Empty;
    string ProdSaleUnit = string.Empty;
    string ProdName = string.Empty;
    string val = string.Empty;
    string search = string.Empty;
    string sf_code = string.Empty;
    string Year = string.Empty;
    string Month = string.Empty;
    string Prod_Name = string.Empty;
    string sf_name = string.Empty;
    string Gift_Code = string.Empty;
    string sCurrentDate = string.Empty;
    string Sf_Code_multiple = string.Empty;
    string MultiProd_Code = string.Empty;
    string tot_dr = string.Empty;
    int iCount = -1;
    DataSet dsDoc = null;
    string mode = string.Empty;
    string input_Mode = string.Empty;
    string MGRSf_Code = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {

        div_code = Session["div_code"].ToString();
        sf_code = Request.QueryString["sf_code"];
        Year = Request.QueryString["Year"];
        Month = Request.QueryString["Month"];
        Gift_Code = Request.QueryString["Gift_Code"];
        sf_name = Request.QueryString["Fieldforce_Name"];
        sCurrentDate = Request.QueryString["sCurrentDate"];
        mode = Request.QueryString["mode"];
        if (mode == "1")
        {
            input_Mode = Request.QueryString["input_Mode"];
            MGRSf_Code = Request.QueryString["MGRSf_Code"];
        }

        System.Globalization.DateTimeFormatInfo mfi = new System.Globalization.DateTimeFormatInfo();
        string strMonthName = mfi.GetMonthName(Convert.ToInt16(Month)).ToString().Substring(0, 3);
        sf_name = sf_name.TrimStart(',');


        if (!Page.IsPostBack)
        {
            FillDr();

            if (mode == "1")
            {
                this.grdDr.Columns[10].Visible = false;

                if (input_Mode == "1")
                {
                    lblProd.Text = "Sample Details for the Period of " + "<span style='color:red;'>" + strMonthName + " " + Year + "" + "</span>";
                }

                else if (input_Mode == "2")
                {
                    lblProd.Text = "Input Details for the Period of " + "<span style='color:red;'>" + strMonthName + " " + Year + "" + "</span>";
                }

            }
            else if (mode == "2")
            {
                this.grdDr.Columns[10].Visible = true;
                lblProd.Text = " Campaign Drs - Input Details for the Period of " + "<span style='color:red;'>" + strMonthName + " " + Year + "" + "</span>";

            }

            lblProd.Font.Bold = true;
            if (sf_code != "0")
            {
                lblname.Text = sf_name;
            }
            else
            {
                lblfieldname.Visible = false;
            }
        }
    }

   private void FillDr()
    {
        int tot = 0;
        Doctor dr = new Doctor();
        if (sf_code != "0")
        {
            if (input_Mode == "1")
            {
                dsDr = dr.getSample_prod_Doctor(div_code, sf_code, Convert.ToInt16(Year), Convert.ToInt16(Month), Convert.ToInt16(Gift_Code), sCurrentDate, mode);
            }
            else if (input_Mode == "2")
            {
                dsDr = dr.getInput_Sample_Doctor(div_code, sf_code, Convert.ToInt16(Year), Convert.ToInt16(Month), Convert.ToInt16(Gift_Code), sCurrentDate, mode);
            }
        }
        else
        {
            if (Request.QueryString["totalinput"] != null)
            {
                Sf_Code_multiple = Session["Sf_Code_multiple"].ToString();
                dsDr = dr.Input_Total(div_code, Sf_Code_multiple, Convert.ToInt16(Year), Convert.ToInt16(Month),mode);
            }
            else
            {
                Sf_Code_multiple = Session["Sf_Code_multiple"].ToString();
                if (input_Mode == "1")
                {
                    dsDr = dr.Sample_DrCountTotal(div_code, MGRSf_Code, Convert.ToInt16(Year), Convert.ToInt16(Month), Convert.ToInt16(Gift_Code));
                }
                else if (input_Mode == "2") 
                {
                    dsDr = dr.Input_DrCountTotal(div_code, Sf_Code_multiple, Convert.ToInt16(Year), Convert.ToInt16(Month), Convert.ToInt16(Gift_Code));
                }
            }
        }
        if (dsDr.Tables[0].Rows.Count > 0)
        {
            grdDr.Visible = true;
            grdDr.DataSource = dsDr;
            grdDr.DataBind();
        }
        else
        {
            grdDr.DataSource = dsDr;
            grdDr.DataBind();
        }
        //}
    }

    protected void btnPrint_Click(object sender, EventArgs e)
    {
        Session["ctrl"] = pnlContents;
        Control ctrl = (Control)Session["ctrl"];
        PrintWebControl(ctrl);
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
        string strFileName = Page.Title;
        string attachment = "attachment; filename='" + strFileName + "'.xls";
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
    protected void btnClose_Click(object sender, EventArgs e)
    {

    }

    protected void grdDr_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            
            if (input_Mode == "1")
            {
                e.Row.Cells[13].Visible = false;
            }
            else if (input_Mode == "2")
            {

            }
        }

        if (e.Row.RowType == DataControlRowType.Header)
        {
            Territory terr = new Territory();
            DataSet dsTerritory = new DataSet();
            dsTerritory = terr.getWorkAreaName(div_code);
            if (dsTerritory.Tables[0].Rows.Count > 0)
            {
                e.Row.Cells[11].Text = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();
            }

            if (input_Mode == "1")
            {
                e.Row.Cells[12].Text = "Sample Name";
                e.Row.Cells[13].Visible = false;
            }
            else if (input_Mode == "1")
            {
                e.Row.Cells[12].Text = "Input Name";
            }
        }
    }

}
