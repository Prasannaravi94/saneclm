using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Drawing.Imaging;
using DBase_EReport;
using System.Net;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using System.Web.Services;
using System.Text;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.xml.simpleparser;
using iTextSharp.text.xml;
using iTextSharp.text.io;
using System.IO;
using System.Data.Sql;
using DBase_EReport;
using ClosedXML;

public partial class MasterFiles_AnalysisReports_RCPA_Dump : System.Web.UI.Page
{
    DataSet dsSalesForce = null;
    DataSet dsDivision = null;
    DataSet dsSubDivision = null;
    
    DataSet dsdiv = null;
    string div_code = string.Empty;
    string sf_code = string.Empty;
    string sf_type = string.Empty;
    DataTable dt = new DataTable();
    string strQry = string.Empty;
    DB_EReporting db_ER = new DB_EReporting();
    DataSet dsDes = new DataSet();
    protected void Page_Load(object sender, EventArgs e)
    {
        sf_code = Session["sf_code"].ToString();
        if (!Page.IsPostBack)
        {

            if (Session["sf_type"].ToString() == "2")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MGR_Menu c1 =
               (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                //c1.FindControl("btnBack").Visible = false;

                //FillColor();
                // FillMRManagers1();
                //FillSubDiv();
                //getSub_MR_MGR();
                //ddlSubDiv.Enabled = false;
                FillMRManagers1();
                //getSub_MR_MGR();
                BindDate();
            }
            else if (Session["sf_type"].ToString() == "1")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MR_Menu c1 =
               (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                //c1.FindControl("btnBack").Visible = false;

                //FillColor();
                //FillSubDiv();
                //getSub_MR_MGR();
               // AdminFF();
                //AdminFF();
                //ddlSubDiv.Enabled = false;
                
                ddlFieldForce.SelectedValue = sf_code;
                FillMRManager();
                ddlFieldForce.Enabled = false;
                //FillMRManagers1();
                BindDate();
            }
            else if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
            {
                div_code = Session["div_code"].ToString();
                if (div_code.Contains(','))
                {
                    div_code = div_code.Remove(div_code.Length - 1);
                }
                UserControl_MenuUserControl c1 =
               (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                //c1.FindControl("btnBack").Visible = false;
                //FillSubDiv();
                //FillMRManagers();
                BindDate();
                FillManagers();
            }
        }
        else
        {
            if (Session["sf_type"].ToString() == "2")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MGR_Menu c1 =
               (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                //c1.FindControl("btnBack").Visible = false;

            }
            else if (Session["sf_type"].ToString() == "1")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MR_Menu c1 =
               (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                //c1.FindControl("btnBack").Visible = false;
            }
            else if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
            {
                div_code = Session["div_code"].ToString();
                if (div_code.Contains(','))
                {
                    div_code = div_code.Remove(div_code.Length - 1);
                }
                UserControl_MenuUserControl c1 =
               (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                //c1.FindControl("btnBack").Visible = false;

            }
        }

    }
    private void FillManagers()
    {
        SalesForce sf = new SalesForce();
       // ddlAlpha.Visible = false;
        dsSalesForce = sf.UserList_Hierarchy(div_code, "admin");
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();

            ddlSF.DataTextField = "des_color";
            ddlSF.DataValueField = "sf_code";
            ddlSF.DataSource = dsSalesForce;
            ddlSF.DataBind();

        }
    }
    //private void getSub_MR_MGR()
    //{
    //    SubDivision sf = new SubDivision();
    //    sf_code = Session["sf_code"].ToString();
    //    dsSubDivision = sf.getSub_sf(sf_code);
    //    if (dsSubDivision.Tables[0].Rows.Count > 0)
    //    {
    //        ddlSubDiv.SelectedValue = dsSubDivision.Tables[0].Rows[0]["subdivision_code"].ToString().TrimEnd(',');

    //    }
    //}
    //protected void ddlSubDivOnSelectedIndexChanged(object sender, EventArgs e)
    //{
    //    AdminFF();
    //}
    //private void AdminFF() {
    //    SubDivision dv = new SubDivision();
    //    dsSalesForce = dv.getSubdiv_FFWise(div_code, ddlSubDiv.SelectedValue.ToString());
    //    dsSalesForce.Tables[0].Rows.RemoveAt(2);
    //    if (dsSalesForce.Tables[0].Rows.Count > 0)
    //    {
    //        ddlFieldForce.DataTextField = "sf_name";
    //        ddlFieldForce.DataValueField = "sf_code";
    //        ddlFieldForce.DataSource = dsSalesForce;
    //        ddlFieldForce.DataBind();
    //    }
    //}
    //private void FillSubDiv() {
    //    SubDivision sf = new SubDivision();

    //    dsSubDivision = sf.getSubdivision(div_code);
    //    if (dsSubDivision.Tables[0].Rows.Count > 0)
    //    {
    //        ddlSubDiv.DataTextField = "subdivision_name";
    //        ddlSubDiv.DataValueField = "subdivision_code";
    //        ddlSubDiv.DataSource = dsSubDivision;
    //        ddlSubDiv.DataBind();
    //    }
    //}
    private void FillMRManagers()
    {
        SalesForce sf = new SalesForce();
        dsSalesForce = sf.UserList_Hierarchy(div_code, "admin");
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            //dsSalesForce.Tables[0].Rows[1].Delete();
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();

            ddlSF.DataTextField = "des_color";
            ddlSF.DataValueField = "sf_code";
            ddlSF.DataSource = dsSalesForce;
            ddlSF.DataBind();

        }
    }
    private void FillMRManager()
    {
        SalesForce sf = new SalesForce();

        DataSet DsAudit = sf.SF_Hierarchy(div_code, sf_code);
        if (DsAudit.Tables[0].Rows.Count > 0 || Session["sf_type"].ToString() == "1")
        {
            dsSalesForce = sf.SalesForceListMgrGet(div_code, sf_code);
            if (dsSalesForce.Tables[0].Rows.Count > 0)
            {
                ddlFieldForce.DataTextField = "sf_name";
                ddlFieldForce.DataValueField = "sf_code";
                ddlFieldForce.DataSource = dsSalesForce;
                ddlFieldForce.DataBind();

            }
        }
        else
        {
            // Fetch Managers Audit Team
            DataSet dsmgrsf = new DataSet();
            DataSet dsTP = new DataSet();
            DataTable dt = sf.getAuditManagerTeam(div_code, sf_code, 0);
            dsmgrsf.Tables.Add(dt);
            dsTP = dsmgrsf;

            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsTP;
            ddlFieldForce.DataBind();
        }
    }
    private void FillMRManagers1()
    {
        SalesForce sf = new SalesForce();

        dsSalesForce = sf.SalesForceListMgrGet_MgrOnly(div_code, sf_code);
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();

            ddlSF.DataTextField = "des_color";
            ddlSF.DataValueField = "sf_code";
            ddlSF.DataSource = dsSalesForce;
            ddlSF.DataBind();
        }
    }
    private void BindDate()
    {
        TourPlan tp = new TourPlan();
        DataSet dsTP = new DataSet();

        dsTP = tp.Get_TP_Edit_Year(div_code);
        if (dsTP.Tables[0].Rows.Count > 0)
        {
            for (int k = Convert.ToInt16(dsTP.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
            {
                ddlFrmYear.Items.Add(k.ToString());

            }

            ddlFrmYear.Text = DateTime.Now.Year.ToString();

            ddlFrmMonth.SelectedValue = DateTime.Now.Month.ToString();

        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
      // SqlCommand cmd = new SqlCommand("RCPA_Dump_test", con);
       SqlCommand cmd = new SqlCommand("RCPA_Dump_test_Level_NEW", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", div_code);
        cmd.Parameters.AddWithValue("@Msf_code", ddlFieldForce.SelectedValue.Trim());
        cmd.Parameters.AddWithValue("@cMnth", Convert.ToInt32(ddlFrmMonth.SelectedValue.Trim()));
        cmd.Parameters.AddWithValue("@cYr", Convert.ToInt32(ddlFrmYear.SelectedValue.Trim()));
        //cmd.Parameters.AddWithValue("@subdiv_code", Convert.ToInt32(ddlSubDiv.SelectedValue.Trim()));
        cmd.CommandTimeout = 8000;
        SqlDataAdapter da = new SqlDataAdapter(cmd);

        DataSet ds = new DataSet();
        SalesForce sf = new SalesForce();
        da.Fill(ds);
        //ds.Tables[0].Columns.Remove("DOJ");
        dt = ds.Tables[0];
        con.Close();
        int countRow = dt.Rows.Count;
        int countCol = dt.Columns.Count;

        string attachment = "attachment; filename=RCPA.xls";
        Response.Charset = "";
        Response.Clear();
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        //Response.ContentType = "application/vnd.ms-excel";
        Response.ContentType = "application/text";
        string tab = "";
        Response.Write("<table width = '100%' border='1'>");
        Response.Write("<tr>");
        foreach (DataColumn dc in dt.Columns)
        {
            Response.Write("<th style='background-color:lightblue'>");
            Response.Write(tab + dc.ColumnName);
            Response.Write("</th>");
            // tab = "\t";
        }
        //Response.Write("\n");
        Response.Write("</tr>");
        int i;
        foreach (DataRow dr in dt.Rows)
        {
            tab = "";
            Response.Write("<tr>");
            for (i = 0; i < dt.Columns.Count; i++)
            {
                Response.Write("<td>");
                Response.Write(tab + dr[i].ToString());
                Response.Write("</td>");
                //tab = "\t";
            }
            Response.Write("</tr>");
        }

        Response.Buffer = true;
        //Response.Flush();
        Response.End();
        //string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        //SqlConnection con = new SqlConnection(strConn);
        //con.Open();
        //SqlCommand cmd = new SqlCommand("RCPA_Dump_test", con);
        //cmd.CommandType = CommandType.StoredProcedure;
        //cmd.Parameters.AddWithValue("@Div_Code", div_code);
        //cmd.Parameters.AddWithValue("@Msf_code", ddlFieldForce.SelectedValue.Trim());
        //cmd.Parameters.AddWithValue("@cMnth", Convert.ToInt32(ddlFrmMonth.SelectedValue.Trim()));
        //cmd.Parameters.AddWithValue("@cYr", Convert.ToInt32(ddlFrmYear.SelectedValue.Trim()));
        //cmd.Parameters.AddWithValue("@subdiv_code", Convert.ToInt32(ddlSubDiv.SelectedValue.Trim()));
        //cmd.CommandTimeout = 8000;
        //SqlDataAdapter da = new SqlDataAdapter(cmd);

        //DataSet ds = new DataSet();
        //SalesForce sf = new SalesForce();
        //da.Fill(ds);
        //ds.Tables[0].Columns.Remove("DOJ");
        //dt = ds.Tables[0];
        //con.Close();
        //int countRow = dt.Rows.Count;
        //int countCol = dt.Columns.Count;

        //ClosedXML.Excel.XLWorkbook wbook = new ClosedXML.Excel.XLWorkbook();
        //wbook.Worksheets.Add(dt, "tab1");
        //// Prepare the response
        //HttpResponse httpResponse = Response;
        //httpResponse.Clear();
        //httpResponse.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        ////Provide you file name here
        //httpResponse.AddHeader("content-disposition", "attachment;filename=\"RCPA Details.xlsx\"");

        //// Flush the workbook to the Response.OutputStream
        //using (MemoryStream memoryStream = new MemoryStream())
        //{
        //    wbook.SaveAs(memoryStream);
        //    memoryStream.WriteTo(httpResponse.OutputStream);
        //    memoryStream.Close();
        //}

        //httpResponse.End();
    }

    protected void btnCSV_Click(object sender, EventArgs e)
    {
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
       //SqlCommand cmd = new SqlCommand("RCPA_Dump_test", con);
       SqlCommand cmd = new SqlCommand("RCPA_Dump_test_Level_NEW", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", div_code);
        cmd.Parameters.AddWithValue("@Msf_code", ddlFieldForce.SelectedValue.Trim());
        cmd.Parameters.AddWithValue("@cMnth", Convert.ToInt32(ddlFrmMonth.SelectedValue.Trim()));
        cmd.Parameters.AddWithValue("@cYr", Convert.ToInt32(ddlFrmYear.SelectedValue.Trim()));
        //cmd.Parameters.AddWithValue("@subdiv_code", Convert.ToInt32(ddlSubDiv.SelectedValue.Trim()));
        cmd.CommandTimeout = 8000;
        SqlDataAdapter da = new SqlDataAdapter(cmd);

        DataSet ds = new DataSet();
        SalesForce sf = new SalesForce();
        da.Fill(ds);
        dt = ds.Tables[0];
        con.Close();
        Response.Clear();
        Response.Buffer = true;
        Response.AddHeader("content-disposition", "attachment;filename=RCPA.csv");
        Response.Charset = "";
        string csv = string.Empty;

        foreach (DataColumn column in dt.Columns)
        {
            //Add the Header row for CSV file.
            //csv += column.ColumnName + ',';
            Response.Write(column.ColumnName + ',');
        }

        //Add new line.
        //csv += "\r\n";
        Response.Write("\r\n");
        foreach (DataRow row in dt.Rows)
        {
            foreach (DataColumn column in dt.Columns)
            {
                //Add the Data rows.
                //csv += row[column.ColumnName].ToString().Replace(",", ";") + ',';
                Response.Write(row[column.ColumnName].ToString().Replace(",", ";") + ',');
            }

            //Add new line.
            //csv += "\r\n";
            Response.Write("\r\n");
        }
        Response.Write("\r\n");
        //string style = @"<style> .textmode { mso-number-format:\@; } </style>";
        //Response.Write(style);
        Response.ContentType = "application/text";
        //Response.Output.Write(csv);
        Response.Flush();
        Response.End();

    }
}