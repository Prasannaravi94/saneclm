using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;

public partial class MasterFiles_ActivityReports_DoctorProductBusinessView_AuroBindo : System.Web.UI.Page
{
    string div_code = string.Empty;
    DataSet dsSalesForce = null;
    DataSet dsTP = null;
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

            /*if (Session["sf_type"].ToString() == "1")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MR_Menu c1 =
               (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                // c1.FindControl("btnBack").Visible = false;
                ddlFieldForce.Enabled = false;
                //this.FillMasterList();
                lbltomon.Visible = false;
                txtToMonthYear.Visible = false;
                lbltomon.Text = "Month-Year";
                FillYear();
                FillColor();
            }*/
            if (Session["sf_type"].ToString() == "1")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MR_Menu c1 =
               (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;
                SalesForce sf = new SalesForce();
                ViewState["sf_type"] = "";

                dsSf = sf.getReportingTo(sf_code);
                if (dsSf.Tables[0].Rows.Count > 0)
                {
                    //sf_code = dsSf.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                }
                if (!Page.IsPostBack)
                {
                    FillMasterList();
                }

                //ddlFieldForce.Visible = true;
                //ddlFieldForce.Enabled = false;
                //ddlFFType.Visible = false;
                //lbltomon.Visible = false;
                //txtToMonthYear.Visible = false;
                //lbltomon.Text = "Month-Year";
                FillYear();
                FillColor();

                



                //ddlFFType.Visible = false;
                //FillMRManagers();
                //ddlFieldForce.SelectedValue = Session["sf_code"].ToString();
                //ddlFieldForce.Enabled = false;
                //FillManagers();
                //FillMRManagers1();
                //FillYear();
                //FillColor();
            }


            else if (Session["sf_type"].ToString() == "2")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MGR_Menu c1 =
               (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                // c1.FindControl("btnBack").Visible = false;

                //FillMRManagers1();
                FillMRManagers();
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
                // c1.FindControl("btnBack").Visible = false;

                FillManagers();
                FillYear();
            }
            //else if (Session["sf_type"].ToString() == "1")
            //{
            //    div_code = Session["div_code"].ToString();
            //    UserControl_MR_Menu c1 =
            //   (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
            //    Divid.Controls.Add(c1);
            //    c1.Title = Page.Title;
            //    // c1.FindControl("btnBack").Visible = false;
            //    lblFF.Visible = false;
            //    //ddlFieldForce.Visible = false;
            //    ddlSF.Visible = false;
            //    //txtNew.Visible = false;
            //    //lblTMonth.Style.Add("display", "none");
            //    //lblTYear.Style.Add("display", "none");
            //    //ddlTMonth.Style.Add("display", "none");
            //    //ddlTYear.Style.Add("display", "none");
            //    //lblFMonth.Text = "Month";
            //    //lblFYear.Text = "Year";
            //    this.FillMasterList();
            //    FillYear();
            //    FillColor();
            //    //lbltomon.Visible = false;
            //    //txtToMonthYear.Visible = false;
            //    //lbltomon.Text = "Month-Year";

                
            //}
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
                // c1.FindControl("btnBack").Visible = false;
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
              //lblFF.Visible = false;
              //ddlFieldForce.Visible = false;
              //ddlSF.Visible = false;
                //txtNew.Visible = false;
                //lblTMonth.Style.Add("display", "none");
                //lblTYear.Style.Add("display", "none");
                //ddlTMonth.Style.Add("display", "none");
                //ddlTYear.Style.Add("display", "none");
                //lblFMonth.Text = "Month";
                //lblFYear.Text = "Year";
             //lbltomon.Visible = false;
             //txtToMonthYear.Visible = false;
             //lbltomon.Text = "Month-Year";

             //FillYear();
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
    private void FillMRManagers()
    {
        SalesForce sf = new SalesForce();
        // ddlFFType.Visible = false;
        // ddlAlpha.Visible = false;
        DataSet dsmgrsf = new DataSet();
        SalesForce ds = new SalesForce();

        DataSet DsAudit = ds.SF_Hierarchy(div_code, sf_code);
        if (DsAudit.Tables[0].Rows.Count > 0)
        {
            dsSalesForce = sf.SalesForceListMgrGet(div_code, sf_code);
        }
        else
        {
            DataTable dt = ds.getAuditManagerTeam(div_code, sf_code, 0);
            dsmgrsf.Tables.Add(dt);
            dsSalesForce = dsmgrsf;
            DataRow[] rowsToDelete = dsSalesForce.Tables[0].Select("sf_code = '"+Session["Sf_Code"].ToString()+"'");

            // Check if any rows were found
            if (rowsToDelete.Length > 0)
            {
                // Delete the first row found (assuming there is only one)
                rowsToDelete[0].Delete();
            }

            // Accept changes to confirm deletion
            dsSalesForce.Tables[0].AcceptChanges();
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
        TourPlan tp = new TourPlan();
        dsTP = tp.Get_TP_Edit_Year(div_code);
        if (dsTP.Tables[0].Rows.Count > 0)
        {
            for (int k = Convert.ToInt16(dsTP.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
            {
                ddlFYear.Items.Add(k.ToString());
                ddlTYear.Items.Add(k.ToString());
                ddlFYear.SelectedValue = DateTime.Now.Year.ToString();
                ddlTYear.SelectedValue = DateTime.Now.Year.ToString();
            }
        }

        ddlFMonth.SelectedValue = DateTime.Now.Month.ToString();
        ddlTMonth.SelectedValue = DateTime.Now.Month.ToString();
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
    private void FillMasterList()
    {
        //dsSalesForce = sf.UserList_getMR(div_code, sfCode);
        //if (dsSalesForce.Tables[0].Rows.Count > 0)
        //{
        //    ddlFieldForce.DataTextField = "sf_name";
        //    ddlFieldForce.DataValueField = "sf_code";
        //    ddlFieldForce.DataSource = dsSalesForce;
        //    ddlFieldForce.DataBind();
        //    ddlFieldForce.Items.Insert(0, new ListItem("--Select--", ""));
        //}

        //if (Session["sf_type"].ToString() == "1")
        //{

        SalesForce sf = new SalesForce();
        dsSalesForce = sf.SalesForceListMgrGet(div_code, sf_code);
        //}

        // else //if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
        //{
        //    dsSalesForce = sf.SalesForceList_New_GetMr(div_code, sfCode);
        //}
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();
            ddlFieldForce.Items.Insert(0, new ListItem("--Select--", ""));
        }
    }
    protected void ddlFieldForce_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    //protected void txtNew_TextChanged(object sender, EventArgs e)
    //{
    //    ddlFieldForce_SelectedIndexChanged(sender, e);
    //}
    protected void btnGo_Click(object sender, EventArgs e)
    {

    }
}
