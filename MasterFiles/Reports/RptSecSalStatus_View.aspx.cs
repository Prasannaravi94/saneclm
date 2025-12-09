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
using DBase_EReport;
using System.Net;
using System.Data.SqlClient;

public partial class MasterFiles_Reports_RptSecSalStatus_View : System.Web.UI.Page
{
    string sf_code = string.Empty;
    string FMonth = string.Empty;
    public string FYear = string.Empty;
    string TMonth = string.Empty;
    string TYear = string.Empty;
    string div_code = string.Empty;
    public string strFrmMonth = string.Empty;
    public string strFieledForceName = string.Empty;
    string StockCheck = string.Empty;
    string StockCheck1 = string.Empty;
    DataSet dsDet = new DataSet();
    string sDate = string.Empty;
    DB_EReporting db_ER = new DB_EReporting();
    DataSet dscom = new DataSet();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {

            div_code = Request.QueryString["div_code"].ToString();
            sf_code = Request.QueryString["sf_code"].ToString();
            FMonth = Request.QueryString["FMonth"].ToString();
            FYear = Request.QueryString["Fyear"].ToString();
            StockCheck1 = Request.QueryString["StockCheck1"].ToString();
            sDate = FMonth + "-01-" + FYear;
            strFieledForceName = Request.QueryString["sf_name"].ToString();
            SalesForce sf = new SalesForce();
            strFrmMonth = sf.getMonthName(FMonth);
            //string strToMonth = sf.getMonthName(TMonth);
            lblHead.Text = "Secondary Sales Status Report for the Month of " + strFrmMonth + " " + FYear;

            dsDet = sf.GetMr_Det(div_code, sf_code);
            if (dsDet.Tables[0].Rows.Count > 0)
            {
                LblForceName.Text = " " + strFieledForceName;

                lblDesig.Text = " " + dsDet.Tables[0].Rows[0].ItemArray.GetValue(2).ToString();
                lblHQ.Text = " " + dsDet.Tables[0].Rows[0].ItemArray.GetValue(1).ToString();
 
            }
            if (!string.IsNullOrEmpty(StockCheck1))
            {
                chkDetail.Checked = StockCheck1 == "1";
            }
            //ScriptManager.RegisterStartupScript(this, GetType(), "showLoading", "showLoading();", true);
            FillList();
            //ScriptManager.RegisterStartupScript(this, GetType(), "hideLoading", "hideLoading();", true);
        }

    }
    private void FillList()
    {
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();

        string sProc_Name = "";
        sProc_Name = "sp_get_sec_sales_status_Stock";
        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@div", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@sf", sf_code);
        cmd.Parameters.AddWithValue("@mon", FMonth);
        cmd.Parameters.AddWithValue("@yr", FYear);
        cmd.Parameters.AddWithValue("@checkstock", StockCheck1);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        //string strQry = "Select * from fn_get_sec_sales_status('" + FMonth + "','"+ FYear + "','"+ div_code + "','" + sf_code + "')";
        //dscom = db_ER.Exec_DataSet(strQry);
        DataSet dscom = new DataSet();
        da.Fill(dscom);
        if (dscom.Tables[0].Rows.Count>0)
        { 
            GetSecSalStus.DataSource = dscom;
            GetSecSalStus.DataBind();
        }
        else
        {
            GetSecSalStus.DataSource = null;
            GetSecSalStus.DataBind();
        }
    }
    protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
    {
        div_code = Request.QueryString["div_code"].ToString();
        sf_code = Request.QueryString["sf_code"].ToString();
        FMonth = Request.QueryString["FMonth"].ToString();
        FYear = Request.QueryString["Fyear"].ToString();
        strFieledForceName = Request.QueryString["sf_name"].ToString();
        // Get the current value of the checkbox
        bool isChecked = chkDetail.Checked;

        // Get the existing query string values

        // Set the StockCheck value based on the checkbox status
        string StockCheck = isChecked ? "1" : "0"; // Assuming 1 for checked and 0 for unchecked
        StockCheck1 = StockCheck;

        string tURL = "RptSecSalStatus_View.aspx?sf_code=" + sf_code +
                  "&sf_name=" + strFieledForceName +
                  "&div_code=" + div_code +
                  "&FMonth=" + FMonth +
                  "&Fyear=" + FYear +
                  "&StockCheck1=" + StockCheck1;
        Response.Redirect(tURL);

        //ScriptManager.RegisterStartupScript(this, GetType(), "showLoading", "showLoading();", true);

    }
    protected void Grd_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if(e.Row.RowType == DataControlRowType.Header)
        //{
        //    e.Row.Cells[0].Text = "S.No";
        //    e.Row.Cells[1].Text = "Fieldforce Name";
        //    e.Row.Cells[2].Text = "Joining Date";
        //    e.Row.Cells[3].Text = "Employee Code";
        //    e.Row.Cells[4].Text = "Designation";
        //    e.Row.Cells[5].Text = "HQ";
        //    e.Row.Cells[6].Text = "Reporting Manager";
        //    e.Row.Cells[7].Text = "Date of Dcr";
        //    e.Row.Cells[8].Text = "Day";
        //    e.Row.Cells[9].Text = "Start Time";
        //    e.Row.Cells[10].Text = "End Time";
        //}
    }

}