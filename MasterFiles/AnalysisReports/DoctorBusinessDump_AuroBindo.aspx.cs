using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Data.SqlClient;
using System.IO;
using System.Globalization;
public partial class MasterFiles_AnalysisReports_DoctorBusinessDump_AuroBindo : System.Web.UI.Page
{
    string div_code = string.Empty;
    DataSet dsSalesForce = null;
    DataSet dsTP = null;
    DataSet dsmgrsf = new DataSet();
    string tot_dr = string.Empty;
    string tot_FWD = string.Empty;
    string tot_dcr_dr = string.Empty;
    string sCurrentDate = string.Empty;
    string sf_code = string.Empty;
    DataSet dsSf = null;
    string sf_type = string.Empty;
    string MultiSf_Code = string.Empty;
    int time;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    DataSet dsAdminSetup = null;
    DataTable dt = new DataTable();
    string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
    protected void Page_Load(object sender, EventArgs e)
    {
        sf_code = Session["sf_code"].ToString();
        sf_type = Session["sf_type"].ToString();

        hdnSfCode.Value = sf_type;

        if (sf_type == "3")
        {
            div_code = Session["div_code"].ToString();
        }
        else
        {
            div_code = Session["div_code"].ToString();
        }
        if (!Page.IsPostBack)
        {
            ServerStartTime = DateTime.Now;
            base.OnPreInit(e);

            if (Session["sf_type"].ToString() == "2")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MGR_Menu c1 =
               (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                //c1.FindControl("btnBack").Visible = false;

                SalesForce sf = new SalesForce();
                DataSet DsAudit = sf.SF_Hierarchy(div_code, sf_code);
                if (DsAudit.Tables[0].Rows.Count > 0)
                {
                    FillMRManagers1();
                }
                else
                {
                    DataTable dt = sf.getAuditManagerTeam_GetMGR(div_code, sf_code, 0);
                    dsmgrsf.Tables.Add(dt);
                    dsTP = dsmgrsf;

                    ddlFieldForce.DataTextField = "sf_name";
                    ddlFieldForce.DataValueField = "sf_code";
                    ddlFieldForce.DataSource = dsTP;
                    ddlFieldForce.DataBind();

                    ddlSF.DataTextField = "desig_Color";
                    ddlSF.DataValueField = "sf_code";
                    ddlSF.DataSource = dsTP;
                    ddlSF.DataBind();
                    //ddlFFType.Visible = false;
                }
                FillYear();
                FillColor();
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

                FillManagers();
                FillYear();
                
            }
            else if (Session["sf_type"].ToString() == "1")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MR_Menu c1 =
               (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;
                lblFF.Visible = false;
                ddlFieldForce.Visible = false;
                ddlSF.Visible = false;
                //txtNew.Visible = false;
                FillYear();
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
               // c1.FindControl("btnBack").Visible = false;

            }
            else if (Session["sf_type"].ToString() == "1")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MR_Menu c1 =
               (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
               // c1.FindControl("btnBack").Visible = false;
                lblFF.Visible = false;
                ddlFieldForce.Visible = false;
                ddlSF.Visible = false;
               // txtNew.Visible = false;

                FillYear();
            }
        }
        FillColor();

        AdminSetup ad = new AdminSetup();
        dsAdminSetup = ad.getOtherSetupfor_Drbus_Cal_Based(div_code);

        if (dsAdminSetup.Tables[0].Rows.Count > 0)
        {
            hdnBasedOn.Value = dsAdminSetup.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
        }
    }
    protected override void OnLoadComplete(EventArgs e)
    {
        ServerEndTime = DateTime.Now;
        TrackPageTime();//It will give you page load time 
    }
    public void TrackPageTime()
    {
        TimeSpan serverTimeDiff = ServerEndTime.Subtract(ServerStartTime);
        time = serverTimeDiff.Minutes;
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

    private void FillYear()
    {
        lblFMonth.Text = "Calendar Month-Year";
        ddlFMYear.Items.Clear();
        ddlFMYear.Items.Insert(0, new ListItem("", ""));
        int CurrentFM = Convert.ToInt32(DateTime.Now.Year) - 3;

        for (int k = CurrentFM; k <= DateTime.Now.Year; k++)
        {
            ddlFMYear.Items.Add("Jan " + k.ToString() + " - Dec " + k.ToString());
            ddlFMYear.SelectedValue = "Jan " + k.ToString() + " - Dec " + k.ToString();
        }
    }
    private void FillFinanicalYear()
    {
        lblFMonth.Text = "Financial Month-Year";
        ddlFMYear.Items.Clear();
        int CurrentFM = Convert.ToInt32(DateTime.Now.Year) - 3;

        for (int k = CurrentFM; k <= DateTime.Now.Year; k++)
        {
            int AddYear = Convert.ToInt32(k.ToString()) + 1;
            ddlFMYear.Items.Add("Apr " + k.ToString() + " - Mar " + AddYear.ToString());
            ddlFMYear.SelectedValue = "Apr " + k.ToString() + " - Mar " + AddYear.ToString();
        }
    }

    private void FillManagers()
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
    }

    private void FillColor()
    {
        int j = 0;


        foreach (ListItem ColorItems in ddlSF.Items)
        {
            string bcolor = "#" + ColorItems.Text;
            ddlFieldForce.Items[j].Attributes.Add("style", "background-color:" + bcolor);

            j = j + 1;

        }
    }
    protected void ddlFieldForce_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void txtNew_TextChanged(object sender, EventArgs e)
    {
        ddlFieldForce_SelectedIndexChanged(sender, e);
    }
    protected void btnExcel_Click(object sender, EventArgs e)
    {
        string[] calenderSplit = ddlFMYear.SelectedValue.Split('-');
        int FMonth = DateTime.ParseExact(calenderSplit[0].Trim().Substring(0, 3), "MMM", System.Globalization.CultureInfo.CurrentCulture).Month;
        int TMonth = DateTime.ParseExact(calenderSplit[1].Trim().Substring(0, 3), "MMM", System.Globalization.CultureInfo.CurrentCulture).Month;
        int FYear = Convert.ToInt32(calenderSplit[0].Trim().Substring(4, 4));
        int TYear = Convert.ToInt32(calenderSplit[1].Trim().Substring(4, 4));

        int months = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth);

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
        SqlConnection con = new SqlConnection(strConn);
        DataSet dsts = new DataSet();

        // string sProc_Name = "spDocBusDump_AuroBindo";

        string sProc_Name = "spDocBusDump_AuroBindo_AddDrc"; //Added done 5-05-2025


        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@Msf_code", ddlFieldForce.SelectedValue);
        cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);
        cmd.Parameters.AddWithValue("@basedOn", hdnBasedOn.Value);

        cmd.CommandTimeout = 600;
        SqlDataAdapter da = new SqlDataAdapter(cmd);

        da.Fill(dsts);
        dsts.Tables[0].Columns.Remove("ListedDrCode");
        dsts.Tables[0].Columns.Remove("ListedDrCode1");
        dsts.Tables[0].Columns.Remove("sf_Code");
        dsts.Tables[0].Columns.Remove("sNo");
        dt = dsts.Tables[0];
        con.Close();
        int countRow = dt.Rows.Count;
        int countCol = dt.Columns.Count;

        for (int iCol = 0; iCol < countCol; iCol++)
        {
            DataColumn col = dt.Columns[iCol];
            if (col.ColumnName != "Emp ID" && col.ColumnName != "Fieldforce name" && col.ColumnName != "HQ"
               && col.ColumnName != "Saneforce code" 
                && col.ColumnName != "Doctor Name" && col.ColumnName != "Qualification" && col.ColumnName != "Speciality" && col.ColumnName != "Category" && col.ColumnName != "Territory Name" && col.ColumnName != "State Name")
            {
                if (col.ColumnName == "DET")
                {
                    dt.Columns[iCol].ColumnName = "Total";
                    dt.AcceptChanges();
                }
                else
                {

                    //DateTime date = new DateTime(FYear, Convert.ToInt32(dtMnYr.Rows[iCol - 9]["MNTH"]), 1);
                    DateTime date = new DateTime(FYear, Convert.ToInt32(dtMnYr.Rows[iCol - 10]["MNTH"]), 1);
                    dt.Columns[iCol].ColumnName = date.ToString("MMM");

                    dt.AcceptChanges();
                }
            }
        }
        ClosedXML.Excel.XLWorkbook wbook = new ClosedXML.Excel.XLWorkbook();
        wbook.Worksheets.Add(dt, "tab1");
        // Prepare the response
        HttpResponse httpResponse = Response;
        httpResponse.Clear();
        httpResponse.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        //Provide you file name here
        httpResponse.AddHeader("content-disposition", "attachment;filename=\"DoctorBusiness_Dump("+FYear+").xlsx\"");

        // Flush the workbook to the Response.OutputStream
        using (MemoryStream memoryStream = new MemoryStream())
        {
            wbook.SaveAs(memoryStream);
            memoryStream.WriteTo(httpResponse.OutputStream);
            memoryStream.Close();
        }
        httpResponse.End();
    }
    protected void ddlModeOnSelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlMode.SelectedValue == "1")
        {
            
            FillYear();
        }
        else if(ddlMode.SelectedValue == "2")
        {
            
            FillFinanicalYear();
        }
    }
}
