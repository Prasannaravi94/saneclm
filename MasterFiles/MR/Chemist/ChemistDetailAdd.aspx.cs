using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;

public partial class MasterFiles_MR_Chemist_ChemistDetailAdd : System.Web.UI.Page
{

    DataSet dschemstk = new DataSet();
    string sf_code = string.Empty;
    string chem_code = string.Empty;
    string div_code = string.Empty;
    DataSet dsChemists = null;
    DataSet dsTerritory = null;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    DataSet dsListedDR = null;
    int iCnt = -1;
    int time;
    string name1 = "";
    string id1 = "";
    private string DR_Terr;
    int request_type = -1;
    string request_Chemists = string.Empty;
    private string chemist;
    private int iReturn;

    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        //sf_code = Session["sf_code"].ToString();
        chem_code = Convert.ToString(Request.QueryString["Chemists_Code"]); ;
        if (Session["sf_type"].ToString() == "1")
        {
            sf_code = Session["sf_code"].ToString();
            UserControl_MR_Menu Usc_MR =
      (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
            Divid.Controls.Add(Usc_MR);
            Usc_MR.Title = this.Page.Title;
            lblTerrritory.Text = "( " + "<span style='font-weight: bold;color:Maroon;'>For " + Session["sfName"] + " </span>" + " - " +
                              "<span style='font-weight: bold;color:Maroon;'> " + Session["sf_Designation_Short_Name"] + " </span>" + " - " +
                               "<span style='font-weight: bold;color:Maroon;'>  " + Session["sf_HQ"] + "</span>" + " )";
            btnUpdate.Visible = true;

        }
        else
        {
            sf_code = Session["sf_code"].ToString();
            if (Session["sf_code_Temp"] != null)
            {
                sf_code = Session["sf_code_Temp"].ToString();
            }
            UserControl_MenuUserControl Usc_Menu =
             (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
            Divid.Controls.Add(Usc_Menu);
            //Divid.FindControl("btnBack").Visible = false;
            Usc_Menu.Title = this.Page.Title;
            //menu1.Visible = false;
            Session["backurl"] = "ChemistList.aspx";
            lblTerrritory.Text = "( " + "<span style='font-weight: bold;color:Maroon;'>For " + Session["sfName"] + " </span>" + " - " +
                              "<span style='font-weight: bold;color:Maroon;'> " + Session["sf_Designation_Short_Name"] + " </span>" + " - " +
                               "<span style='font-weight: bold;color:Maroon;'>  " + Session["sf_HQ"] + "</span>" + " )";
            btnUpdate.Visible = true;
        }
        if (!Page.IsPostBack)
        {
            Session["backurl"] = "ChemistList.aspx";
            //menu1.Title = this.Page.Title;

            ServerStartTime = DateTime.Now;
            base.OnPreInit(e);
            GetWorkName();
            ShowHideTerritory();
            FillTerritory();

            FillClass();
            FillCategory();
            Call_Date();
            //  FillChemists();
            if (Request.QueryString["type"] != null)
            {
                if ((Request.QueryString["type"].ToString() == "1") || (Request.QueryString["type"].ToString() == "2"))
                {
                    request_Chemists = Convert.ToString(Request.QueryString["Chemists_Code"]);
                    request_type = Convert.ToInt16(Request.QueryString["type"]);
                    LoadChemists(request_type, request_Chemists);
                }
            }
            //SalesForce sales = new SalesForce();
            //dschemstk = sales.getchmstk(div_code);
            //if (dschemstk.Tables[0].Rows.Count > 0)
            //{
            //    chemist = dschemstk.Tables[0].Rows[0]["C_N"].ToString();
            //    if (chemist == "Y")
            //    {
            //        lblName.Text = dschemstk.Tables[0].Rows[0]["C_Name"].ToString();
            //    }
            //}

        }
        if (chem_code == "" || chem_code == null)
        {
            txtName.Enabled = true;
            txtAddress.Enabled = true;
        }
        else
        {
            txtName.Enabled = false;
            txtAddress.Enabled = true;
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

    private void GetWorkName()
    {
        Territory terr = new Territory();
        dsTerritory = terr.getWorkAreaName(div_code);
        if (dsTerritory.Tables[0].Rows.Count > 0)
        {
            lblTerritory.Text = "<span style=\"color: Red; padding - left:5px; \">*</span>" + dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();
        }
    }

    private void LoadChemists(int request_type, string request_Chemists)
    {
        Chemist chem = new Chemist();
        dsChemists = chem.getChemists_New(sf_code, request_Chemists);
        if (dsChemists.Tables[0].Rows.Count > 0)

        {
            txtName.Text = dsChemists.Tables[0].Rows[0]["Chemists_Name"].ToString();
            txtContact.Text = dsChemists.Tables[0].Rows[0]["Chemists_Contact"].ToString();
            txtAddress.Text = dsChemists.Tables[0].Rows[0]["Chemists_Address1"].ToString();

            txtplace.Text = dsChemists.Tables[0].Rows[0]["Chemists_Fax"].ToString();
            txtPhone.Text = dsChemists.Tables[0].Rows[0]["Chemists_Phone"].ToString();
            txtEmail.Text = dsChemists.Tables[0].Rows[0]["Chemists_Email"].ToString();
            txtMobile.Text = dsChemists.Tables[0].Rows[0]["Chemists_Mobile"].ToString();
            txtchemERP.Text = dsChemists.Tables[0].Rows[0]["Chemist_ERP_Code"].ToString();
            // txtUTC.Text = dsChemists.Tables[0].Rows[0]["UTC"].ToString();
            ddlClass.SelectedValue = dsChemists.Tables[0].Rows[0].ItemArray.GetValue(2).ToString();
            ddlCat.SelectedValue = dsChemists.Tables[0].Rows[0].ItemArray.GetValue(3).ToString();

            //  DrpPham.SelectedValue = dsChemists.Tables[0].Rows[0].ItemArray.GetValue(5).ToString();
            ddlMr.SelectedValue = dsChemists.Tables[0].Rows[0]["Chemists_Title"].ToString();
            GetDOB();
            GetDOW();


            ListedDR lstDR = new ListedDR();
            iCnt = lstDR.Single_Multi_Select_Territory(div_code);
            ViewState["ShowHideTerritory"] = iCnt.ToString();
            if (ViewState["ShowHideTerritory"].ToString() != "1")
            {
                ddlTerritory.SelectedValue = dsChemists.Tables[0].Rows[0].ItemArray.GetValue(13).ToString();
                ddlTerritory.SelectedItem.Text = dsChemists.Tables[0].Rows[0].ItemArray.GetValue(12).ToString();
            }
            else
            {
                string value = dsChemists.Tables[0].Rows[0].ItemArray.GetValue(13).ToString();
                txtTerritory.Text = dsChemists.Tables[0].Rows[0].ItemArray.GetValue(12).ToString();
                string[] strStateSplit = value.Split('~');
                foreach (string strstate in strStateSplit)
                {

                    string[] strchkstate;
                    strchkstate = txtTerritory.Text.Split('~');
                    foreach (string chkst in strchkstate)
                    {
                        for (int iIndex = 0; iIndex < ChkTerritory.Items.Count; iIndex++)
                        {
                            if (chkst.Trim() == ChkTerritory.Items[iIndex].Text.Trim())
                            {
                                ChkTerritory.Items[iIndex].Selected = true;

                            }
                        }
                    }
                }
            }

        }

    }
    //private void FillChemists()
    //{
    //    Chemist chem = new Chemist();
    //    dsChemists = chem.getChemists_New(sf_code, chem_code);
    //    if (dsChemists.Tables[0].Rows.Count > 0)


    //    {
    //        txtName.Text = dsChemists.Tables[0].Rows[0]["Chemists_Name"].ToString();
    //        txtContact.Text = dsChemists.Tables[0].Rows[0]["Chemists_Contact"].ToString();
    //        txtAddress.Text = dsChemists.Tables[0].Rows[0]["Chemists_Address1"].ToString();

    //        txtplace.Text = dsChemists.Tables[0].Rows[0]["Chemists_Fax"].ToString();
    //        txtPhone.Text = dsChemists.Tables[0].Rows[0]["Chemists_Phone"].ToString();
    //        txtEmail.Text = dsChemists.Tables[0].Rows[0]["Chemists_Email"].ToString();
    //        txtMobile.Text = dsChemists.Tables[0].Rows[0]["Chemists_Mobile"].ToString();
    //        txtchemERP.Text = dsChemists.Tables[0].Rows[0]["Chemist_ERP_Code"].ToString();
    //        //txtUTC.Text = dsChemists.Tables[0].Rows[0]["UTC"].ToString();
    //        ddlClass.SelectedValue = dsChemists.Tables[0].Rows[0].ItemArray.GetValue(2).ToString();
    //        ddlCat.SelectedValue = dsChemists.Tables[0].Rows[0].ItemArray.GetValue(3).ToString();

    //        //DrpPham.SelectedValue = dsChemists.Tables[0].Rows[0].ItemArray.GetValue(5).ToString();
    //        ddlMr.SelectedValue = dsChemists.Tables[0].Rows[0].ItemArray.GetValue(8).ToString();
    //        GetDOB();
    //        GetDOW();


    //        ListedDR lstDR = new ListedDR();
    //        iCnt = lstDR.Single_Multi_Select_Territory(div_code);
    //        ViewState["ShowHideTerritory"] = iCnt.ToString();
    //        if (ViewState["ShowHideTerritory"].ToString() != "1")
    //        {
    //            ddlTerritory.SelectedValue = dsChemists.Tables[0].Rows[0].ItemArray.GetValue(13).ToString();
    //            ddlTerritory.SelectedItem.Text = dsChemists.Tables[0].Rows[0].ItemArray.GetValue(12).ToString();
    //        }
    //        else
    //        {
    //            string value = dsChemists.Tables[0].Rows[0].ItemArray.GetValue(13).ToString();
    //            txtTerritory.Text = dsChemists.Tables[0].Rows[0].ItemArray.GetValue(12).ToString();
    //            string[] strStateSplit = value.Split('~');
    //            foreach (string strstate in strStateSplit)
    //            {

    //                string[] strchkstate;
    //                strchkstate = txtTerritory.Text.Split('~');
    //                foreach (string chkst in strchkstate)
    //                {
    //                    for (int iIndex = 0; iIndex < ChkTerritory.Items.Count; iIndex++)
    //                    {
    //                        if (chkst.Trim() == ChkTerritory.Items[iIndex].Text.Trim())
    //                        {
    //                            ChkTerritory.Items[iIndex].Selected = true;

    //                        }
    //                    }
    //                }
    //            }
    //        }

    //    }
    //}
    private void FillTerritory()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchTerritory(sf_code);
        ddlTerritory.DataTextField = "Territory_Name";
        ddlTerritory.DataValueField = "Territory_Code";
        ddlTerritory.DataSource = dsListedDR;
        ddlTerritory.DataBind();
    }

    protected void ChkTerritory_SelectedIndexChanged(object sender, EventArgs e)
    {

        txtTerritory.Text = "";
        hdnTerritoryId.Value = "";


        for (int i = 0; i < ChkTerritory.Items.Count; i++)
        {
            if (ChkTerritory.Items[i].Selected)
            {
                ChkTerritory.Items[i].Selected = true;
            }
        }

        for (int i = 0; i < ChkTerritory.Items.Count; i++)
        {
            if (ChkTerritory.Items[i].Selected)
            {

                name1 += ChkTerritory.Items[i].Text + ",";
                id1 += ChkTerritory.Items[i].Value + ",";

            }
        }

        if (name1 == "")
        {
            name1 = "----Select----";
        }

        txtTerritory.Text = name1.TrimEnd(',');
        hdnTerritoryId.Value = id1.TrimEnd(',');


    }
    private void ShowHideTerritory()
    {
        ListedDR lstDR = new ListedDR();
        iCnt = lstDR.Single_Multi_Select_Territory(div_code);
        ViewState["ShowHideTerritory"] = iCnt.ToString();
        if (iCnt == 1)
        {
            //   grdListedDR.Columns[8].Visible = false;
            //  grdListedDR.Columns[9].Visible = true;
            ddlTerritory.Visible = false;
            txtTerritory.Visible = true;
            txtTerritory.Text = "----Select----";
            ListedDR lst = new ListedDR();
            dsListedDR = lst.FetchTerritory(sf_code);

            if (dsListedDR.Tables[0].Rows.Count > 0)
            {
                ChkTerritory.DataTextField = "Territory_Name";
                ChkTerritory.DataValueField = "Territory_Code";
                ChkTerritory.DataSource = dsListedDR;
                ChkTerritory.DataBind();
            }
        }
        else
        {
            ddlTerritory.Visible = true;
            txtTerritory.Visible = false;

        }
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        try
        {
            Server.Transfer("ChemistList.aspx");
        }
        catch (Exception ex)
        {

        }
    }

    private void GetDOB()
    {

        Chemist lst = new Chemist();
        string strDate = dsChemists.Tables[0].Rows[0]["Chemists_DOB"].ToString();
        if (strDate != "")
        {
            for (int i = 0; i < ddlDobDate.Items.Count; i++)
            {
                if (ddlDobDate.Items[i].Text == strDate.ToString().Substring(0, 2))
                {
                    ddlDobDate.SelectedValue = i.ToString();
                }
            }


            for (int i = 0; i < ddlDobMonth.Items.Count; i++)
            {
                if (ddlDobMonth.Items[i].Text == strDate.ToString().Substring(3, 3))
                {
                    ddlDobMonth.SelectedValue = i.ToString();
                }
            }


            for (int i = 0; i < ddlDobYear.Items.Count; i++)
            {
                if (ddlDobYear.Items[i].Value == strDate.ToString().Substring(6, 5).Trim())
                {
                    ddlDobYear.SelectedValue = strDate.ToString().Substring(6, 5).Trim();
                }
            }
        }
        if (strDate == "01 Jan 1900")
        {
            ddlDobDate.SelectedValue = "01";
            ddlDobMonth.SelectedValue = "01";
        }

    }

    private void GetDOW()
    {
        Chemist lst = new Chemist();
        dsListedDR = lst.ViewChemists(chem_code);
        string strDate = dsChemists.Tables[0].Rows[0]["Chemists_DOA"].ToString();
        if (strDate != "")
        {
            for (int i = 0; i < ddlDowDate.Items.Count; i++)
            {
                if (ddlDowDate.Items[i].Text == strDate.ToString().Substring(0, 2))
                {
                    ddlDowDate.SelectedValue = i.ToString(); ;
                }

            }

            for (int i = 0; i < ddlDowMonth.Items.Count; i++)
            {
                if (ddlDowMonth.Items[i].Text == strDate.ToString().Substring(3, 3))
                {
                    ddlDowMonth.SelectedValue = i.ToString();
                }
            }

            for (int i = 0; i < ddlDowYear.Items.Count; i++)
            {
                if (ddlDowYear.Items[i].Value == strDate.ToString().Substring(6, 5).Trim())
                {
                    ddlDowYear.SelectedValue = strDate.ToString().Substring(6, 5).Trim();
                }
            }
        }

        if (strDate == "01 Jan 1900")
        {
            ddlDowDate.SelectedValue = "01";
            ddlDowMonth.SelectedValue = "01";
        }

    }

    protected void Call_Date()
    {
        //for (int i = 1; i <= 31; i++)
        //{
        //    ddlDobDate.Items.Add(i.ToString());
        //}

        //for (int i = 1; i <= 31; i++)
        //{
        //    ddlDowDate.Items.Add(i.ToString());
        //}

        for (int k = DateTime.Now.Year - 90; k <= DateTime.Now.Year; k++)
        {
            ddlDobYear.Items.Add(k.ToString());
        }
        for (int k = DateTime.Now.Year - 90; k <= DateTime.Now.Year; k++)
        {
            ddlDowYear.Items.Add(k.ToString());
        }
    }
    //protected void btnUpdate_Click(object sender, EventArgs e)
    //{
    //    int iflag = -1;

    //    string DR_DOB = ddlDobMonth.SelectedValue + "-" + ddlDobDate.SelectedValue + "-" + ddlDobYear.SelectedValue;

    //    string DR_DOW = ddlDowMonth.SelectedValue + "-" + ddlDowDate.SelectedValue + "-" + ddlDowYear.SelectedValue;
    //    Chemist chemi = new Chemist();
    //    DataSet dschemist_Admin = chemi.getChemist_Allow_Admin(div_code);
    //    if (dschemist_Admin.Tables[0].Rows.Count > 0)
    //    {

    //        if (dschemist_Admin.Tables[0].Rows[0]["Chemistsapp_needed"].ToString() == "1")
    //        {

    //            iflag = 2;

    //        }


    //        else
    //        {
    //            iflag = 0;

    //        }
    //    }
    //    if (Session["sf_code_Temp"] != null)
    //    {
    //        sf_code = Session["sf_code_Temp"].ToString();
    //    }
    //    else if (Session["sf_code"] != null)
    //    {
    //        sf_code = Session["sf_code"].ToString();
    //    }

    //    DR_Terr = ddlTerritory.SelectedValue;




    //    int iReturn = -1;
    //    if (ViewState["ShowHideTerritory"].ToString() != "1")
    //    {
    //        DR_Terr = ddlTerritory.SelectedValue;
    //    }
    //    DR_Terr = id1;
    //    if (iflag == 0)
    //    {
    //        Chemist chem = new Chemist();
    //        iReturn = chem.Detailadd(txtName.Text, txtContact.Text, txtAddress.Text, txtplace.Text, txtPhone.Text, txtEmail.Text, txtMobile.Text, txtchemERP.Text,
    //    ddlClass.SelectedValue, ddlCat.SelectedValue,ddlMr.SelectedValue, ddlTerritory.SelectedValue, DR_DOB, DR_DOW, sf_code);

    //    }
    //    else
    //    {
    //        Chemist chem = new Chemist();
    //        iReturn = chem.Detailadd_One(txtName.Text, txtContact.Text, txtAddress.Text, txtplace.Text, txtPhone.Text, txtEmail.Text, txtMobile.Text, txtchemERP.Text,
    //    ddlClass.SelectedValue, ddlCat.SelectedValue, ddlMr.SelectedValue, ddlTerritory.SelectedValue, DR_DOB, DR_DOW, sf_code);

    //    }

    //    if (iReturn > 0)
    //    {
    //        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Inserted Successfully');</script>");
    //        clear();
    //    }






    //}
    protected void btnUpdate_Click(object sender, EventArgs e)
    {


        string DR_DOB = ddlDobMonth.SelectedValue + "-" + ddlDobDate.SelectedValue + "-" + ddlDobYear.SelectedValue;

        string DR_DOW = ddlDowMonth.SelectedValue + "-" + ddlDowDate.SelectedValue + "-" + ddlDowYear.SelectedValue;

        request_Chemists = Convert.ToString(Request.QueryString["Chemists_Code"]);

        if (Session["sf_code_Temp"] != null)
        {
            sf_code = Session["sf_code_Temp"].ToString();
        }
        else if (Session["sf_code"] != null)
        {
            sf_code = Session["sf_code"].ToString();
        }

        DR_Terr = ddlTerritory.SelectedValue;




        int iReturn = -1;
        if (ViewState["ShowHideTerritory"].ToString() != "1")
        {
            DR_Terr = ddlTerritory.SelectedValue;
        }
        DR_Terr = id1;
        if (chem_code == null)
        {
            Chemist chem = new Chemist();
            iReturn = chem.RecordIns_Chem(txtName.Text.Trim(), sf_code);
            if(iReturn!=1)
            { 
                    iReturn = chem.Detailadd(txtName.Text, txtContact.Text, txtAddress.Text, txtplace.Text, txtPhone.Text, txtEmail.Text, txtMobile.Text, txtchemERP.Text,
                ddlClass.SelectedValue, ddlCat.SelectedValue, ddlMr.SelectedValue, ddlTerritory.SelectedValue, DR_DOB, DR_DOW, sf_code);
                    if (iReturn > 0)
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Inserted Successfully');</script>");
                        clear();
                    }
            } else
            {
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Chemist Name Already Exist');</script>");
                clear();
            }
        }
        else
        {
            Chemist chem = new Chemist();
            iReturn = chem.RecordUpdate(txtName.Text, txtContact.Text, txtAddress.Text, txtplace.Text, txtPhone.Text, txtEmail.Text, txtMobile.Text, txtchemERP.Text,
        ddlClass.SelectedValue, ddlCat.SelectedValue, ddlMr.SelectedValue, ddlTerritory.SelectedValue, DR_DOB, DR_DOW, sf_code, chem_code);
            if (iReturn > 0)
            {
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Updated Successfully');</script>");
            }

        }

    }
    public void clear()
    {
        txtName.Text = "";
        txtContact.Text = "";
        txtAddress.Text = "";
        txtplace.Text = "";
        txtPhone.Text = "";
        txtEmail.Text = "";
        txtMobile.Text = "";
        txtchemERP.Text = "";
        // txtUTC.Text = "";
        txtTerritory.Text = "";
        // DrpPham.SelectedIndex = -1;
        ddlMr.SelectedIndex = -1;
        ddlDobDate.SelectedIndex = -1;
        ddlDobMonth.SelectedIndex = -1;
        ddlCat.SelectedIndex = -1;
        ddlClass.SelectedIndex = -1;
        ddlTerritory.SelectedIndex = -1;
        ddlDowDate.SelectedIndex = -1;
        ddlDowMonth.SelectedIndex = -1;
        ddlDowYear.SelectedIndex = -1;

    }
    //public void clear()
    //{
    //    txtName.Text = "";
    //    txtContact.Text = "";
    //    txtAddress.Text = "";
    //    txtplace.Text = "";
    //    txtPhone.Text = "";
    //    txtEmail.Text = "";
    //    txtMobile.Text = "";
    //    txtchemERP.Text = "";
    //    txtUTC.Text = "";
    //    txtTerritory.Text = "";


    //}


    private void FillCategory()
    {
        Chemist chem = new Chemist();
        DataSet dsChemist2 = chem.FetchCategory(sf_code);


        ddlCat.DataTextField = "Chem_Cat_SName";
        ddlCat.DataValueField = "Cat_Code";
        ddlCat.DataSource = dsChemist2;
        ddlCat.DataBind();

    }

    private void FillClass()
    {
        Chemist chem = new Chemist();
        DataSet dsChemist1 = chem.FetchClass(sf_code);
        ddlClass.DataTextField = "Chem_Class_SName";
        ddlClass.DataValueField = "Class_Code";
        ddlClass.DataSource = dsChemist1;
        ddlClass.DataBind();
    }







}