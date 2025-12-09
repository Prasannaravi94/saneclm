using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using Bus_EReport;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Globalization;
using System.IO;
public partial class MasterFiles_Options_Delayed_Release : System.Web.UI.Page
{
    DataSet dsadmin = null;
    DataSet dsadm = null;
    DataSet dsTP = null;
    DataSet dsDCR = null;
    DataSet dsState = null;
    DataSet dsDivision = null;
    DataSet dsVisit = null;
    DataSet dsDCR_New = null;
    string sState = string.Empty;
    string fieldforce = string.Empty;
    string validate_terr = string.Empty;
    string search = string.Empty;
    string state_cd = string.Empty;
    string[] statecd;
    string div_code = string.Empty;
    string Sf_Code = string.Empty;
    string sf_code = string.Empty;
    int time;
    DCR dc = new DCR();
    DataSet dsAdminSetup = null;
    DataSet dsAdminSetup2 = null;
    string LockSystem = string.Empty;
    string LockSystem2 = string.Empty;
    DataSet dsLock = null;
    string strSf_Code = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        Sf_Code = Session["sf_code"].ToString();
        if (!Page.IsPostBack)
        {
            GetFieldforce();

            AdminSetup ad = new AdminSetup();
            dsAdminSetup = ad.getLockSystem_AdmMR(div_code);
            if (dsAdminSetup.Tables[0].Rows.Count > 0)
            {
                LockSystem = dsAdminSetup.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                ViewState["LockSystemm"] = LockSystem;
            }
            AdminSetup adm = new AdminSetup();
            dsAdminSetup2 = adm.getLockSystem_AdmMGR(div_code);
            if (dsAdminSetup2.Tables[0].Rows.Count > 0)
            {
                LockSystem2 = dsAdminSetup2.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                ViewState["LockSystemm2"] = LockSystem2;
            }


            //if (LockSystem == "1" && LockSystem2 == "1")
            //{
            //    ddlYear.Visible = false;
            //    ddlMonth.Visible = false;
            //    lblYear.Visible = false;
            //    lblMonth.Visible = false;
            //    Span1.Visible = false;
            //    //txtNew.Visible = false;
            //}
            //else
            //{

            //    ddlYear.Visible = true;
            //    ddlMonth.Visible = true;
            //}

            SearchBy.Visible = false;
            ddlFields.Visible = false;

            //GenerateMonth_year();

            //menu1.Title = this.Page.Title;
            //menu1.FindControl("btnBack").Visible = false;
            //TourPlan tp = new TourPlan();
            //dsTP = tp.Get_TP_Edit_Year(div_code);
            //if (dsTP.Tables[0].Rows.Count > 0)
            //{
            //    for (int k = Convert.ToInt16(dsTP.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
            //    {
            //        ddlYear.Items.Add(k.ToString());
            //        ddlYear.SelectedValue = DateTime.Now.Year.ToString();
            //        ddlMonth.SelectedValue = DateTime.Now.Month.ToString();
            //    }
            //}


            if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
            {
                UserControl_MenuUserControl c1 =
            (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                //c1.FindControl("btnBack").Visible = false;
                //if (LockSystem == "1" && LockSystem2 == "1")
                //{
                //    ddlFieldForce.Items.Insert(0, new ListItem("---All Fieldforce---", "-1"));
                //}

                //else
                //{

                    //dsDCR = dc.get_Release_Sf(div_code, DateTime.Now.Month.ToString(), DateTime.Now.Year.ToString());
                    //if (dsDCR.Tables[0].Rows.Count > 0)
                    //{
                    //    ddlFieldForce.DataTextField = "sf_name";
                    //    ddlFieldForce.DataValueField = "sf_code";
                    //    ddlFieldForce.DataSource = dsDCR;
                    //    ddlFieldForce.DataBind();
                    //}
                //}
            }

            else if (Session["sf_type"].ToString() == "2")
            {
                UserControl_MGR_Menu c1 =
               (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                //c1.FindControl("btnBack").Visible = false;
                //lnk.Enabled = false;
                //lnk.Visible = false;


                if (LockSystem == "1" && LockSystem2 == "1")
                {
                    //ddlFieldForce.Items.Insert(0, new ListItem("---All Fieldforce---", "-1"));

                    SalesForce sf = new SalesForce();
                    dsDCR = sf.SalesForceListMgrGet(div_code, Sf_Code);
                    if (dsDCR.Tables[0].Rows.Count > 0)
                    {
                        //dsDCR.Tables[0].Rows[0].Delete();

                        foreach (DataRow drFF in dsDCR.Tables[0].Rows)
                        {
                            string code = drFF["sf_code"].ToString();
                            if (!code.Contains(Sf_Code))
                            {
                                strSf_Code += "'" + drFF["sf_code"].ToString() + "'" + ",";
                            }
                        }

                        strSf_Code = strSf_Code.Substring(0, strSf_Code.Length - 1);


                        ViewState["strSf_Code"] = strSf_Code;
                    }
                }
                else
                {
                    //SalesForce sf = new SalesForce();
                    //dsDCR = sf.SalesForceListMgrGet(div_code, Sf_Code);

                    //if (dsDCR.Tables[0].Rows.Count > 0)
                    //{
                    //    dsDCR.Tables[0].Rows[0].Delete();
                    //    ddlFieldForce.DataTextField = "sf_name";
                    //    ddlFieldForce.DataValueField = "sf_code";
                    //    ddlFieldForce.DataSource = dsDCR;
                    //    ddlFieldForce.DataBind();


                    //}

                }
            }


        }

        else
        {

            if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
            {
                UserControl_MenuUserControl c1 =
               (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(c1);
                c1.Title = this.Page.Title;
                //c1.FindControl("btnBack").Visible = false;
            }
            if (Session["sf_type"].ToString() == "2")
            {
                UserControl_MGR_Menu c1 =
                      (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                //c1.FindControl("btnBack").Visible = false;
            }
        }
        
        fillcolor();
        btnSubmit.Visible = false;
        hHeading.InnerText = Page.Title;
    }

    private void GetFieldforce()
    {
        Territory terr = new Territory();
        dsDCR = terr.getSFCode(div_code);
        if (dsDCR.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "Sf_Name";
            ddlFieldForce.DataValueField = "Sf_Code";
            ddlFieldForce.DataSource = dsDCR;
            ddlFieldForce.DataBind();

            //if (Session["sf_code"] == null || Session["sf_code"].ToString() == "admin")
            //{
            //    ddlFieldForce.SelectedIndex = 1;
            //    sf_code = ddlFieldForce.SelectedValue.ToString();
            //    Session["sf_code_Temp"] = sf_code;
            //}

        }

    }
    protected void btnGo_Click(object sender, EventArgs e)
    {
        //if (ViewState["LockSystemm"].ToString() == "1" && ViewState["LockSystemm2"].ToString() == "1")
        //{
        //    Fill_Locksystem_sfcode();
        //}
        Search();

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        int iReturn = -1;
        DropDownList ddlTerritoryname;
        Label lbldrcode;
        Label lbltercode;
        sf_code = ddlFieldForce.SelectedValue.ToString();
        Session["sf_code_Temp"] = sf_code;
        //if (ViewState["LockSystemm"].ToString() == "1" && ViewState["LockSystemm2"].ToString() == "1")
        //{
        foreach (GridViewRow gridRow in grdRelease.Rows)
        {
            #region Variables
            ddlTerritoryname = (DropDownList)gridRow.FindControl("ddlTerritoryName");
            lbldrcode = (Label)gridRow.FindControl("lbldr_code");
            lbltercode = (Label)gridRow.FindControl("lblter_code");
            #endregion

            validate_terr = ddlTerritoryname.SelectedValue.ToString().Trim();

            if (ddlTerritoryname.SelectedValue != "-1")
            {
                DCR dcr = new DCR();
                iReturn = dcr.Update_Terr_tagging(lbldrcode.Text, lbltercode.Text, ddlTerritoryname.SelectedItem.Value, div_code);
            }

            if (iReturn > 0)
            {
                //Response.Write("DCR Edit Dates have been created successfully");
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Updated successfully');</script>");
                //Fill_Locksystem_sfcode();
                grdRelease.Visible = false;
                btnSubmit.Visible = false;

            }
        }
        for (int i = 1; i < ddlFieldForce.Items.Count; i++)
        {
            if (Session["sf_code_Temp"] != null)
            {
                sf_code = Session["sf_code_Temp"].ToString();
            }
            else
            {
                sf_code = Session["sf_code"].ToString();
            }
            //if (ddlFieldForce.Items[i].Value == sf_code)
            //{
            //    ddlFieldForce.SelectedIndex = i;

            //}
        }

        //}

        //else
        //{
        //    foreach (GridViewRow gridRow in grdRelease.Rows)
        //    {
        //        Label lblsf_code = (Label)gridRow.Cells[0].FindControl("lblsf_code");
        //        string lblsfcode = lblsf_code.Text.ToString();
        //        CheckBox chkRelease = (CheckBox)gridRow.Cells[1].FindControl("chkRelease");
        //        bool bCheck = chkRelease.Checked;
        //        Label lblDate = (Label)gridRow.Cells[2].FindControl("lblDate");
        //        Label lblMode = (Label)gridRow.Cells[2].FindControl("lblMode");

        //        if (ddlFieldForce.SelectedValue == "0" && (bCheck == true))
        //        {
        //            DCR dcr = new DCR();
        //            iReturn = dcr.Update_Delayed_Dates_ForAll(lblsf_code.Text, Convert.ToInt16(MonthVal.ToString()), Convert.ToInt16(YearVal.ToString()), div_code);
        //        }
        //        else
        //        {

        //            if ((lblsfcode.Trim().Length > 0) && (bCheck == true))
        //            {
        //                DCR dcr = new DCR();
        //                iReturn = dcr.Update_Delayed(lblsf_code.Text, Convert.ToDateTime(lblDate.Text), lblMode.Text, div_code);
        //            }
        //        }
        //        if (iReturn > 0)
        //        {
        //            //Response.Write("DCR Edit Dates have been created successfully");
        //            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Released Dates successfully');</script>");
        //            //GetRelease();

        //        }
        //    }
        //}
    }

    private void fillcolor()
    {

        foreach (ListItem item in ddlFieldForce.Items)
        {
            if (item.Value == "0")
            {
                item.Attributes.Add("style", "background-color:" + "yellow"); ;
            }

        }
    }
   
    protected void ddlFields_SelectedIndexChanged(object sender, EventArgs e)
    {
        search = ddlFields.SelectedValue.ToString();
        grdRelease.PageIndex = 0;
        

    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        Session["GetCmdArgChar"] = string.Empty;
        grdRelease.PageIndex = 0;
        Search();

    }

    private void Search()
    {

        DCR dc = new DCR();
        dsDCR_New = dc.get_territory_tagging(div_code, ddlFieldForce.SelectedValue);//done by resh in query
        if (dsDCR_New.Tables[0].Rows.Count > 0)
        {
            grdRelease.Visible = true;
            grdRelease.DataSource = dsDCR_New;
            grdRelease.DataBind();
            FillControls();
            FillAddress();
            btnSubmit.Visible = true;
        }
        else
        {
            grdRelease.DataSource = dsDCR_New;
            grdRelease.DataBind();
            btnSubmit.Visible = false;          
        }

    }
    private void FillAddress()
    {
        Label lbladdrs;
        Label lblterritory;
        Label lbldeviate;
        foreach (GridViewRow gridRowP in grdRelease.Rows)
        {
            Label latitude = (Label)gridRowP.Cells[6].Controls[1];
            Label longitude = (Label)gridRowP.Cells[7].Controls[1];
            if ((latitude.Text != "") && (longitude.Text != ""))
            {
                string url = "https://nominatim.openstreetmap.org/reverse?format=json&lon=" + longitude.Text + "&lat=" + latitude.Text;
               
                using (var webClient = new WebClient())
                {
                    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

                    webClient.Headers.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/51.0.2704.103 Safari/537.36");
                    var response = webClient.DownloadString(url);
                    //var test=response.Replace('"',' ');
                    string urlText = response.Split('"')[23];
                    //string urlText = response.Parse(Json);
                    lbladdrs = (Label)gridRowP.FindControl("lblmap_ter");
                    lbladdrs.Text = urlText;
                    //for deviation
                    lblterritory = (Label)gridRowP.Cells[4].Controls[1];
                    lbldeviate = (Label)gridRowP.FindControl("lblDevi");
                    var temp = lblterritory.Text;
                    if (urlText.ToLower().Contains(temp.ToLower()))
                    {
                        lbldeviate.Text = "No";
                        lbldeviate.ForeColor = System.Drawing.Color.Green;
                    }
                    else
                    {
                        lbldeviate.Text = "Yes";
                        lbldeviate.ForeColor = System.Drawing.Color.Red;
                    }
                }
            }
        }
    }
    private static bool ValidateRemoteCertificate(object sender, X509Certificate cert, X509Chain chain, SslPolicyErrors error)
    {
        // If the certificate is a valid, signed certificate, return true.
        if (error == System.Net.Security.SslPolicyErrors.None)
        {
            return true;
        }

        Console.WriteLine("X509Certificate [{0}] Policy Error: '{1}'",
            cert.Subject,
            error.ToString());

        return false;
    }

    private void FillControls()
    {
        Territory ter = new Territory();

        dsDivision = ter.getTerritory_fortagging(ddlFieldForce.SelectedValue, div_code);

        if (dsDivision.Tables[0].Rows.Count > 0)
        {
            DropDownList ddlTerritoryName;
            foreach (GridViewRow gridRowP in grdRelease.Rows)
            {

                ddlTerritoryName = (DropDownList)gridRowP.FindControl("ddlTerritoryName");
                ddlTerritoryName.DataSource = dsDivision;
                ddlTerritoryName.DataTextField = "Territory_Name";
                ddlTerritoryName.DataValueField = "Territory_Code";
                ddlTerritoryName.DataBind();
                //ddlTerritoryName.Items.Insert(0, new ListItem("---Select---", "0", true));

                //if (Request.Browser.Type.Contains("Chrome"))
                //{
                //    ddlTerritoryName.Attributes.Add("onchange", "showLoader('Search1')");
                //}
            }
        }
        for (int i = 1; i < ddlFieldForce.Items.Count; i++)
        {
            if (Session["sf_code_Temp"] != null)
            {
                sf_code = Session["sf_code_Temp"].ToString();
            }
            else
            {
                sf_code = Session["sf_code"].ToString();
            }
            //if (ddlFieldForce.Items[i].Value == sf_code)
            //{
            //    ddlFieldForce.SelectedIndex = i;

            //}
        }
    }

    protected void btnGo1_Click(object sender, EventArgs e)
    {
        //if (ViewState["LockSystemm"].ToString() == "1" && ViewState["LockSystemm2"].ToString() == "1")
        //{
        //    GetRelease_BackLockSystem();
        //}
        //else
        //{

        //}
    }
    

}