using Bus_EReport;
using DBase_EReport;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;

public partial class MasterFiles_AnalysisReports_My_Day_Plan_Dump : System.Web.UI.Page
{
    DataSet dsSalesForce = null;
    DataSet dsDivision = null;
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
        div_code = Session["div_code"].ToString();
        if (!Page.IsPostBack)
        {

            if (Session["sf_type"].ToString() == "2")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MGR_Menu c1 =
               (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;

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

                FillColor();
                FillMRManagers();
                //ddlStatus.Enabled = false;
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
                c1.FindControl("btnBack").Visible = false;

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

            }
        }
        FillColor();

    }
    private void FillMRManagers()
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
        FillColor();


    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string sDate = string.Empty;
        int TimeRangeChkBox;
        DateTime FromTime;
        DateTime ToTime;
        if (!string.IsNullOrEmpty(txtDate.Text.Trim()))
        {
            // CONVERT DATE FORMAT.
            sDate = DateTime.ParseExact(txtDate.Text, "dd/MM/yyyy", null).ToString("MM/dd/yyyy");
        }

        if (ChkTimeRange.Checked)
        {
            if (ddlMode.SelectedValue == "0")
            {
                TimeRangeChkBox = 1;
                FromTime = DateTime.Parse(txtFromTime.Text);
                ToTime = DateTime.Parse(txtToTime.Text);
            }
            else
            {
                TimeRangeChkBox = 1;
                FromTime = DateTime.Parse(txtFromTime.Text);
                ToTime = DateTime.Parse("12:00 AM");
            }
        }
        else
        {
            TimeRangeChkBox = 0;
            FromTime = DateTime.Parse("12:00 AM");
            ToTime = DateTime.Parse("11:59 PM");
        }
        DataSet ds = new DataSet();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        if (chkMonthRange.Checked)
        {
            string[] FromTxtDate = txtFromMonYr.Text.Split('-');
            string[] ToTxtDate = txtToMonYr.Text.Split('-');
            int FMonth = DateTime.ParseExact(FromTxtDate[0].ToString(), "MMM", System.Globalization.CultureInfo.CurrentCulture).Month;
            int FYear = Convert.ToInt32(FromTxtDate[1]);
            int TMonth = DateTime.ParseExact(ToTxtDate[0].ToString(), "MMM", System.Globalization.CultureInfo.CurrentCulture).Month;
            int TYear = Convert.ToInt32(ToTxtDate[1]);

            int months = (TYear - FYear) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth);
            int cmonth = Convert.ToInt32(FMonth);
            int cyear = Convert.ToInt32(FYear);

            int iMn = 0, iYr = 0;
            DataTable dtMnYr = new DataTable();
            dtMnYr.Columns.Add("INX", typeof(int)).AutoIncrement = true;
            dtMnYr.Columns["INX"].AutoIncrementSeed = 1;
            dtMnYr.Columns["INX"].AutoIncrementStep = 1;
            dtMnYr.Columns.Add("MNTH", typeof(int));
            dtMnYr.Columns.Add("YR", typeof(int));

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

            SqlCommand cmd = new SqlCommand("sp_my_day_planMonthWise", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Div_Code", div_code);
            cmd.Parameters.AddWithValue("@Msf_code", ddlFieldForce.SelectedValue.Trim());
            cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);
            cmd.Parameters.AddWithValue("@FromTime", FromTime.ToString("HH:mm"));
            cmd.Parameters.AddWithValue("@ToTime", ToTime.ToString("HH:mm"));
            cmd.Parameters.AddWithValue("@Mode", ddlMode.SelectedValue);
            cmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue);

            cmd.CommandTimeout = 8000;
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            da.Fill(ds);
        }
        else {
            SqlCommand cmd = new SqlCommand("sp_my_day_plan", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Div_Code", div_code);
            cmd.Parameters.AddWithValue("@Msf_code", ddlFieldForce.SelectedValue.Trim());
            cmd.Parameters.AddWithValue("@dtDate", sDate);
            cmd.Parameters.AddWithValue("@FromTime", FromTime.ToString("HH:mm"));
            cmd.Parameters.AddWithValue("@ToTime", ToTime.ToString("HH:mm"));
            cmd.Parameters.AddWithValue("@Mode", ddlMode.SelectedValue);
            cmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue);

            cmd.CommandTimeout = 8000;
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            da.Fill(ds);
        }

        ds.Tables[0].Columns.Remove("Sf_Code");

        dt = ds.Tables[0];
        con.Close();

        ClosedXML.Excel.XLWorkbook wbook = new ClosedXML.Excel.XLWorkbook();
        var ws = wbook.Worksheets.Add(dt, "Listeddr");
        ws.Row(1).InsertRowsAbove(1);
        ws.Cell(1, 1).Value = "My Day Plan - (  " + ddlFieldForce.SelectedItem.Text.Trim() + " - " + ddlStatus.SelectedItem.Text.Trim() + " Status )";
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 15;
        ws.Row(1).Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
        ws.Range("A1:S1").Row(1).Merge();
        // Prepare the response
        HttpResponse httpResponse = Response;
        httpResponse.Clear();
        httpResponse.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        //Provide you file name here
        httpResponse.AddHeader("content-disposition", "attachment;filename=\"MY DAY PLAN ( " + ddlStatus.SelectedItem.Text.Trim() + " ).xlsx\"");

        // Flush the workbook to the Response.OutputStream
        using (MemoryStream memoryStream = new MemoryStream())
        {
            wbook.SaveAs(memoryStream);
            memoryStream.WriteTo(httpResponse.OutputStream);
            memoryStream.Close();
        }

        httpResponse.End();

    }
}