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
using ClosedXML.Excel;

public partial class MasterFiles_Reports_RptSecSalStatus : System.Web.UI.Page
{
    DataSet dsSalesForce = null;
    DataSet dsDivision = null;
    DataSet dsdiv = null;
    public string div_code = string.Empty;
    string sf_code = string.Empty;
    string sf_type = string.Empty;
    DataTable dt = new DataTable();
    DataSet dsSf = null;
    DB_EReporting db_rp = new DB_EReporting();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            
        }
        if (Session["sf_type"].ToString() == "2")
        {
            div_code = Session["div_code"].ToString();
            sf_code = Session["sf_code"].ToString();
            UserControl_MGR_Menu c1 =
           (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
            Divid.Controls.Add(c1);
            c1.Title = Page.Title;
            //c1.FindControl("btnBack").Visible = false;
            //c1.FindControl("lblHeading").Visible = false;
            FillMRManagers1();

            FillColor();
            BindDate();
        }
        else if (Session["sf_type"].ToString() == "1")
        {
            div_code = Session["div_code"].ToString();
            sf_code = Session["sf_code"].ToString();
            UserControl_MR_Menu c1 =
           (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
            Divid.Controls.Add(c1);
            c1.Title = Page.Title;
            //c1.FindControl("btnBack").Visible = false;
            //c1.FindControl("lblHeading").Visible = false;
            SalesForce sf = new SalesForce();
            dsSf = sf.getReportingTo(sf_code);
            if (dsSf.Tables[0].Rows.Count > 0)
            {
                sf_code = dsSf.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
            }

            if (!Page.IsPostBack)
            {
                FillMRManagers();
            }
            ddlFieldForce.SelectedValue = Session["sf_code"].ToString();
            ddlFieldForce.Enabled = false;
            // FillColor();
            BindDate();
        }
        else if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
        {
            div_code = Session["div_code"].ToString();
            sf_code = Session["sf_code"].ToString();
            if (div_code.Contains(','))
            {
                div_code = div_code.Remove(div_code.Length - 1);
            }
            UserControl_MenuUserControl c1 =
           (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
            Divid.Controls.Add(c1);
            c1.Title = Page.Title;
            //c1.FindControl("btnBack").Visible = false;
            //c1.FindControl("lblHeading").Visible = false;
            FillManagers();

            FillColor();
            BindDate();
        }


    }
    [WebMethod]
    //public static string GetSecSalStus()
    public static string GetSecSalStus(string sfcode, string mon, string yr, string div)
    {
        try { 
        //string connectionString = "Your_SQL_Server_Connection_String";
        string connectionString = System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString;
        string query = "Select* from fn_get_sec_sales_status('" + mon + "', '"+ yr + "', '"+ div + "', '" + sfcode + "')"; 

            // Create connection and command objects
            using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                // Create data adapter and data table
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    // Create Excel workbook and worksheet
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("Secondary_Sales_Status");

                        // Populate Excel worksheet with data
                        ws.Cell(1, 1).InsertTable(dataTable);

                        // Save the Excel file to a memory stream
                        using (MemoryStream stream = new MemoryStream())
                        {
                            wb.SaveAs(stream);
                            byte[] excelBytes = stream.ToArray();

                            // Convert byte array to base64 string
                            string base64String = Convert.ToBase64String(excelBytes);

                            return base64String;
                        }
                    }
                }
            }
        }
        }catch(Exception ex)
        {
            //return ex.Message;
            return "Error";
        }
        //return DateTime.Now.ToString("F");
    }
    private void FillMRManagers1()
    {
        SalesForce sf = new SalesForce();

        dsSalesForce = sf.SalesForceListMgrGet(div_code, sf_code);
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();

           
        }
        FillColor();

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
                ddlYear.Items.Add(k.ToString());
            }

            ddlYear.Text = DateTime.Now.Year.ToString();
            //ddlFrmMonth.SelectedValue = DateTime.Today.AddMonths(-1).Month.ToString();
            ddlMonth.SelectedValue = DateTime.Now.Month.ToString();

        }
    }
    private void FillMRManagers12()
    {
        SalesForce sf = new SalesForce();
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

        FillColor();
    }
    private void FillManagers1()
    {
        SalesForce sf = new SalesForce();
        dsSalesForce = sf.getFieldForce_Transfer(div_code);

        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();


        }
        FillColor();

    }
    private void FillColor()
    {
        int j = 0;


        foreach (System.Web.UI.WebControls.ListItem ColorItems in ddlSF.Items)
        {
            string bcolor = "#" + ColorItems.Text;
            ddlFieldForce.Items[j].Attributes.Add("style", "background-color:" + bcolor);
            j = j + 1;

        }
    }

    private void FillMRManagers3()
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
        FillColor();


    }
    private void FillManagers()
    {
        SalesForce sf = new SalesForce();


        dsSalesForce = sf.Hierarchy_Team(div_code, "admin");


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
        FillColor();
    }
    //private void BindDate()
    //{
    //    TourPlan tp = new TourPlan();
    //    DataSet dsTP = new DataSet();

    //    dsTP = tp.Get_TP_Edit_Year(div_code);
    //    if (dsTP.Tables[0].Rows.Count > 0)
    //    {
    //        for (int k = Convert.ToInt16(dsTP.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
    //        {
    //            //ddlYear.Items.Add(k.ToString());
    //        }

    //        //ddlYear.Text = DateTime.Now.Year.ToString();
    //        ////ddlFrmMonth.SelectedValue = DateTime.Today.AddMonths(-1).Month.ToString();
    //        //ddlMonth.SelectedValue = DateTime.Now.Month.ToString();
    //        DateTime FromMonth = DateTime.Now;
    //        txtMonthYear.Text = FromMonth.ToString("MMM") + "-" + DateTime.Now.Year.ToString();
    //    }
    //}
    private void FillMRManagers()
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

                ddlSF.DataTextField = "Desig_Color";
                ddlSF.DataValueField = "sf_code";
                ddlSF.DataSource = dsSalesForce;
                ddlSF.DataBind();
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

            ddlSF.DataTextField = "Des_Color";
            ddlSF.DataValueField = "sf_code";
            ddlSF.DataSource = dsTP;
            ddlSF.DataBind();
        }
        FillColor();
    }
    private void FillMRManagers2()
    {
        SalesForce sf = new SalesForce();
        DataSet dsmgrsf = new DataSet();
        SalesForce ds = new SalesForce();

        // Check if the manager has a team
        DataSet DsAudit = ds.SF_Hierarchy(div_code, sf_code);
        if (DsAudit.Tables[0].Rows.Count > 0)
        {

            dsSalesForce = sf.SalesForceListMgrGet(div_code, sf_code);
        }
        else
        {

            // Fetch Managers Audit Team
            DataTable dt = ds.getAuditManagerTeam(div_code, sf_code, 0);
            dsmgrsf.Tables.Add(dt);
            dsSalesForce = dsmgrsf;
        }


        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();

            ddlSF.DataTextField = "Desig_Color";
            ddlSF.DataValueField = "sf_code";
            ddlSF.DataSource = dsSalesForce;
            ddlSF.DataBind();


        }
        FillColor();


    }

    protected void btndownload_onclick(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = new DataTable();
            DataSet ds = new DataSet();
            string strQry = "Select * from fn_get_sec_sales_status('" + ddlMonth.SelectedValue + "','"+ ddlYear.SelectedValue + "','"+ div_code + "','"+ ddlFieldForce.SelectedValue + "')";
            ds = db_rp.Exec_DataSet(strQry);
            dt = ds.Tables[0];
            ClosedXML.Excel.XLWorkbook wbook = new ClosedXML.Excel.XLWorkbook();
            string filnamefull = "";
            string filname = "";
            if(ddlFieldForce.SelectedItem.Text.ToString().Length>20)
            {
                filname = ddlFieldForce.SelectedItem.Text.ToString().Substring(0, 20);
            }
            else
            {
                filname = ddlFieldForce.SelectedItem.Text.ToString();
            }
            filnamefull= ddlFieldForce.SelectedItem.Text.ToString() + "_" + ddlMonth.SelectedItem.Text.ToString().Substring(0, 3) + "_" + ddlYear.SelectedValue;
            //wbook.Worksheets.Add(dt, filname + "_" + ddlMonth.SelectedItem.Text.ToString().Substring(0,3)+ "_" + ddlYear.SelectedValue);
            wbook.Worksheets.Add(dt, "Secondary_Sales_Status");
            // Prepare the response
            HttpResponse httpResponse = Response;
            httpResponse.Clear();
            httpResponse.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            //Provide you file name here
            //httpResponse.AddHeader("content-disposition", "attachment;filename=\"Attendance_Report.xlsx\"");
            httpResponse.AddHeader("content-disposition", "attachment;filename=\""+ filnamefull + ".xlsx\"");
            Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFunction", "hidediv()", true);


            // Flush the workbook to the Response.OutputStream
            using (MemoryStream memoryStream = new MemoryStream())
            {
                wbook.SaveAs(memoryStream);
                memoryStream.WriteTo(httpResponse.OutputStream);
                memoryStream.Close();
            }
            testImg.Visible = false;
            ////httpResponse.End();
            //HttpContext.Current.Response.End();
            HttpContext.Current.Response.Flush(); // Sends all currently buffered output to the client.
            HttpContext.Current.Response.SuppressContent = true;  // Gets or sets a value indicating whether to send HTTP content to the client.
            HttpContext.Current.ApplicationInstance.CompleteRequest(); // Causes ASP.NET to bypass all events and filtering in the HTTP pipeline chain of execution and directly execute the EndRequest event.
        }
        catch(Exception ex)
        {
            //testImg.Visible = false;
            string str = ex.Message;
        }
        testImg.Visible = false;
    }

    
}