using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Data.SqlClient;
using System.Configuration;
using System.Net;

public partial class MasterFiles_MR_ListedDoctor_Listeddr_Prod_Map_New : System.Web.UI.Page
{
    DataSet dsListedDR = null;
    DataSet dsProdDR = null;
    DataSet dsSalesForce = null;
    DataSet dsDivision = null;
    DataSet dsdiv = null;
    DataSet dsVisit = null;
    DataSet dsTerritory = null;
    DataSet dsDoctor = new DataSet();
    string sf_code = string.Empty;
    string div_code = string.Empty;
    DataSet dsDocSubCat = null;
    string state_code = string.Empty;
    DataSet dsCatgType = null;
    string Listed_DR_Code = string.Empty;
    string doctype = string.Empty;
    string chkCampaign = string.Empty;
    string Doc_SubCatCode = string.Empty;
    int iIndex = -1;
    string sCmd = string.Empty;
    int iReturn = -1;
    int time;

    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        sf_code = Session["sf_code"].ToString();

        //if (Session["sf_type"].ToString() == "1")
        //{
        //    sf_code = Session["sf_code"].ToString();
        //}
        //else
        //{
        //    sf_code = Request.QueryString["sf_code"].ToString();
        //}

        if (!Page.IsPostBack)
        {
            //menu1.Title = this.Page.Title;
            //menu1.FindControl("btnBack").Visible = false;

            DataSet dsPrd = new DataSet();
            ListedDR dr = new ListedDR();

            dsPrd = dr.getPrd_Priority(div_code);

            if (dsPrd.Tables[0].Rows.Count > 0)
            {
                hndpri_yesno.Value = dsPrd.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                hndprio.Value = dsPrd.Tables[0].Rows[0].ItemArray.GetValue(1).ToString();

            }


            if (Session["sf_type"].ToString() == "1")
            {
                // sfCode = Session["sf_code"].ToString();
                grddr.BackColor = System.Drawing.Color.White;

                UserControl_MR_Menu Usc_MR =
                (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(Usc_MR);
                Usc_MR.Title = this.Page.Title;
                Usc_MR.FindControl("btnBack").Visible = false;

                //FillDoc();

            }
            else if (Session["sf_type"].ToString() == "2")
            {
                // sfCode = Session["sf_code"].ToString();
                grddr.BackColor = System.Drawing.Color.White;

                UserControl_MGR_Menu Usc_MR =
                (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(Usc_MR);
                Usc_MR.Title = this.Page.Title;
                Usc_MR.FindControl("btnBack").Visible = false;

                //FillMRManagers();
                FillMRManagers1();
                BindDate();
            }
            else
            {
                // sf_code = Session["sf_code"].ToString();
                if (Session["sf_code_Temp"] != null)
                {
                    sf_code = Session["sf_code_Temp"].ToString();
                }
                grddr.BackColor = System.Drawing.Color.White;
                UserControl_MenuUserControl Usc_Menu =
                (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(Usc_Menu);

                Usc_Menu.Title = this.Page.Title;
                Session["backurl"] = "LstDoctorList.aspx";
                //Usc_Menu.FindControl("btnBack").Visible = false;
                //FillManagers();
                BindDate();
                getddlSF_Code();                
            }
        }
        else
        {
            if (Session["sf_type"].ToString() == "1")
            {
                UserControl_MR_Menu Usc_MR1 =
                        (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(Usc_MR1);
                Usc_MR1.Title = this.Page.Title;

            }
            else if (Session["sf_type"].ToString() == "2")
            {
                UserControl_MGR_Menu Usc_MR1 =
                        (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(Usc_MR1);
                Usc_MR1.Title = this.Page.Title;

            }
            else
            {
                UserControl_MenuUserControl Usc_Menu =
               (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(Usc_Menu);
                Session["backurl"] = "LstDoctorList.aspx";

            }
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
                ddlYear.Items.Add(k.ToString());
            }

            ddlYear.Text = DateTime.Now.Year.ToString();
            //ddlFrmMonth.SelectedValue = DateTime.Today.AddMonths(-1).Month.ToString();
            ddlMonth.SelectedValue = DateTime.Now.Month.ToString();

        }
    }

    private void FillMRManagers1()
    {
        //Territory sf = new Territory();
        //dsSalesForce = sf.User_getMR(div_code, sfCode);

        AdminSetup adm = new AdminSetup();
        dsSalesForce = adm.getMR_MGR_New(sf_code, div_code);
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.Items.Insert(0, new ListItem("--Select--", "0"));
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();

            //if (Session["sf_code"] == null || Session["sf_code"].ToString() == "admin")
            {
                ddlFieldForce.SelectedIndex = 1;
                sf_code = ddlFieldForce.SelectedValue.ToString();
                Session["sf_code_Temp"] = sf_code;
            }
        }
    }
    private void getddlSF_Code()
    {
        Territory terr = new Territory();
        dsTerritory = terr.getSFCode(div_code);
        if (dsTerritory.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "Sf_Name";
            ddlFieldForce.DataValueField = "Sf_Code";
            ddlFieldForce.Items.Insert(0, new ListItem("--Select--", "0"));
            ddlFieldForce.DataSource = dsTerritory;
            ddlFieldForce.DataBind();
            if (Session["sf_code"] == null || Session["sf_code"].ToString() == "admin")
            {
                ddlFieldForce.SelectedIndex = 1;
                sf_code = ddlFieldForce.SelectedValue.ToString();
                Session["sf_code_Temp"] = sf_code;
            }
        }
    }

    private void FillMRManagers()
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
            ddlFieldForce.Items.Insert(0, new ListItem("--Select--", "0"));
            ddlFieldForce.DataSource = dsSalesForce;            
            ddlFieldForce.DataBind();

            ddlSF.DataTextField = "Desig_Color";
            ddlSF.DataValueField = "sf_code";
            ddlSF.DataSource = dsSalesForce;
            ddlSF.DataBind();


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
            ddlFieldForce.Items.Insert(0, new ListItem("--Select--", "0"));
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();

            ddlSF.DataTextField = "des_color";
            ddlSF.DataValueField = "sf_code";
            ddlSF.DataSource = dsSalesForce;
            ddlSF.DataBind();

        }
    }
    protected void btnGo_Click(object sender, EventArgs e)
    {
        //chkprd.Visible = true;
        lblSelect.Visible = true;
        grddr.Visible = true;
        //DataList1.Visible = true;

        Fill_Order();
    }

    private void Fill_Order()
    {
        DCR dc = new DCR();
        dsDoctor = dc.get_dr_visit_Location(div_code, ddlFieldForce.SelectedValue, ddlMonth.SelectedValue, ddlYear.SelectedValue);

        if (dsDoctor.Tables[0].Rows.Count > 0)
        {
            grddr.DataSource = dsDoctor;
            grddr.DataBind();
            FillAddress();
        }
        else
        {
            grddr.DataSource = dsDoctor;
            grddr.DataBind();
        }

    }

    private void FillAddress()
    {
        Label lblvisit;
        //Label lblterritory;
        //Label lbldeviate;
        foreach (GridViewRow gridRowP in grddr.Rows)
        {
            Label latitude1 = (Label)gridRowP.Cells[11].Controls[1];
            Label longitude1 = (Label)gridRowP.Cells[12].Controls[1];
            if ((latitude1.Text != "") && (longitude1.Text != ""))
            {
                string url = "https://nominatim.openstreetmap.org/reverse?format=json&lon=" + longitude1.Text + "&lat=" + latitude1.Text;
                using (var webClient = new WebClient())
                {
                    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                    webClient.Headers.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/51.0.2704.103 Safari/537.36");
                    var response = webClient.DownloadString(url);
                    string urlText = response.Split('"')[23];
                    lblvisit = (Label)gridRowP.FindControl("visit1");
                    lblvisit.Text = urlText;
                }
            }
            Label latitude2 = (Label)gridRowP.Cells[14].Controls[1];
            Label longitude2 = (Label)gridRowP.Cells[15].Controls[1];
            if ((latitude2.Text != "") && (longitude2.Text != ""))
            {
                string url = "https://nominatim.openstreetmap.org/reverse?format=json&lon=" + longitude2.Text + "&lat=" + latitude2.Text;
                using (var webClient = new WebClient())
                {
                    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                    webClient.Headers.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/51.0.2704.103 Safari/537.36");
                    var response = webClient.DownloadString(url);
                    string urlText = response.Split('"')[23];
                    lblvisit = (Label)gridRowP.FindControl("visit2");
                    lblvisit.Text = urlText;
                }
            }
            Label latitude3 = (Label)gridRowP.Cells[17].Controls[1];
            Label longitude3 = (Label)gridRowP.Cells[18].Controls[1];
            if ((latitude3.Text != "") && (longitude3.Text != ""))
            {
                string url = "https://nominatim.openstreetmap.org/reverse?format=json&lon=" + longitude3.Text + "&lat=" + latitude3.Text;
                using (var webClient = new WebClient())
                {
                    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                    webClient.Headers.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/51.0.2704.103 Safari/537.36");
                    var response = webClient.DownloadString(url);
                    string urlText = response.Split('"')[23];
                    lblvisit = (Label)gridRowP.FindControl("visit3");
                    lblvisit.Text = urlText;
                }
            }
            Label latitude4 = (Label)gridRowP.Cells[20].Controls[1];
            Label longitude4 = (Label)gridRowP.Cells[21].Controls[1];
            if ((latitude4.Text != "") && (longitude4.Text != ""))
            {
                string url = "https://nominatim.openstreetmap.org/reverse?format=json&lon=" + longitude4.Text + "&lat=" + latitude4.Text;
                using (var webClient = new WebClient())
                {
                    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                    webClient.Headers.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/51.0.2704.103 Safari/537.36");
                    var response = webClient.DownloadString(url);
                    string urlText = response.Split('"')[23];
                    lblvisit = (Label)gridRowP.FindControl("visit4");
                    lblvisit.Text = urlText;
                }
            }
            Label latitude5 = (Label)gridRowP.Cells[23].Controls[1];
            Label longitude5 = (Label)gridRowP.Cells[24].Controls[1];
            if ((latitude5.Text != "") && (longitude5.Text != ""))
            {
                string url = "https://nominatim.openstreetmap.org/reverse?format=json&lon=" + longitude5.Text + "&lat=" + latitude5.Text;
                using (var webClient = new WebClient())
                {
                    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                    webClient.Headers.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/51.0.2704.103 Safari/537.36");
                    var response = webClient.DownloadString(url);
                    string urlText = response.Split('"')[23];
                    lblvisit = (Label)gridRowP.FindControl("visit5");
                    lblvisit.Text = urlText;
                }
            }
            Label lbldr_code = (Label)gridRowP.Cells[1].Controls[1]; //(Label)e.Row.FindControl("lbldr_code");
            Label lblvisitdt = (Label)gridRowP.Cells[9].Controls[1]; //(Label)e.Row.FindControl("lblvisitdt");
            DCR dc = new DCR();
            dsVisit = dc.DCR_dates(ddlFieldForce.SelectedValue, lbldr_code.Text.Trim(), ddlMonth.SelectedValue, ddlYear.SelectedValue, div_code);

            if (dsVisit.Tables[0].Rows.Count > 0)
            {
                lblvisitdt.Text = dsVisit.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
            }
        }
    }

    protected void grddr_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
        
        }
    }

    protected void grddr_RowCreated(object sender, GridViewRowEventArgs e)
    {        
        if (e.Row.RowType == DataControlRowType.Header)
        {

        }
    }

    
   
    protected void btnClear_Click(object sender, EventArgs e)
    {
        ddlFieldForce.SelectedIndex = 0;
        ddlMonth.SelectedValue = "0";
        ddlYear.SelectedValue = "0";
        grddr.Visible = false;
        lblSelect.Text = "Select Fieldforce Name";
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("LstDoctorList.aspx");
    }
}

