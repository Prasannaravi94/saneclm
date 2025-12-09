using Bus_EReport;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MasterFiles_MR_ListedDoctor_AddListeddr_Associate : System.Web.UI.Page
{
    DataSet dsListedDR = null;
    string sf_code = string.Empty;
    int iCnt = -1;
    string div_code = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {
        string sf_code = string.Empty;
        div_code = Session["div_code"].ToString();

        if (!Page.IsPostBack)
        {
            if (Session["sf_type"].ToString() == "1")
            {
                UserControl_MR_Menu Usc_MR1 = (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(Usc_MR1);
                Usc_MR1.Title = this.Page.Title;
                Usc_MR1.FindControl("btnBack").Visible = false;

            }
            else if (Session["sf_type"].ToString() == "2")
            {
                UserControl_MGR_Menu Usc_MGR1 = (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(Usc_MGR1);
                Usc_MGR1.Title = this.Page.Title;
                Usc_MGR1.FindControl("btnBack").Visible = false;
            }
            else
            {
                sf_code = Request.QueryString["sf_code"];
                UserControl_MenuUserControl Usc_Menu = (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(Usc_Menu);
                Session["backurl"] = "AssociateLstDoctor.aspx";

            }

            if (Request.QueryString["type"] != null)
            {
                sf_code = Request.QueryString["sf_code"];
                lblDr.Visible = false;
                ddldr.Visible = false;
                btnGo.Visible = false;
                btnclr.Visible = false;
                btnSave.Visible = true;
                btnSave.Text = "Update";
                btnClear.Visible = false;
                RetriveAssociateDr(Session["alpha"].ToString());
                lbltitle.Text = "Associate Listed Doctor Updation";
            }
            else { lbltitle.Text = "Associate Listed Doctor Creation"; }
            GetHQ();
            FillDoc();
        }
        else
        {
            if (Session["sf_type"].ToString() == "1")
            {
                UserControl_MR_Menu Usc_MR1 = (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(Usc_MR1);
                Usc_MR1.Title = this.Page.Title;
                Usc_MR1.FindControl("btnBack").Visible = false;
            }
            else if (Session["sf_type"].ToString() == "2")
            {
                UserControl_MGR_Menu Usc_MGR1 = (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(Usc_MGR1);
                Usc_MGR1.Title = this.Page.Title;
                Usc_MGR1.FindControl("btnBack").Visible = false;
            }
            else
            {
                UserControl_MenuUserControl Usc_Menu = (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(Usc_Menu);
                Session["backurl"] = "AssociateLstDoctor.aspx";
                GetHQ();
            }
            if (Request.QueryString["type"] != null)
            {
                lblDr.Visible = false;
                ddldr.Visible = false;
                btnGo.Visible = false;
                btnclr.Visible = false;
            }
        }


    }

    private void RetriveAssociateDr(string alpha)
    {
        sf_code = Request.QueryString["sf_code"];
        ListedDR LstDoc = new ListedDR();
        dsListedDR = LstDoc.getDoctorlistAssociate(sf_code, alpha);

        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            grdListedDR.Visible = true;
            grdListedDR.DataSource = dsListedDR;
            grdListedDR.DataBind();
        }
        else
        {
            grdListedDR.DataSource = dsListedDR;
            grdListedDR.DataBind();
        }
    }

    private void GetHQ()
    {
        sf_code = Request.QueryString["sf_code"];
        Territory terr = new Territory();
        DataSet dsTerritory = terr.getTerrritoryView(sf_code);
        if (dsTerritory.Tables[0].Rows.Count > 0)
        {
            lblTerrritory.Text = "( " + "<span style='font-weight: bold;color:#696D6E;;'>For " + dsTerritory.Tables[0].Rows[0]["Sf_HQ"].ToString() + " </span>" + " - " +
                             "<span style='font-weight: bold;color:#696D6E;;'> " + dsTerritory.Tables[0].Rows[0]["sfName"].ToString() + " </span>" + " - " +
                              "<span style='font-weight: bold;color:#696D6E;;'>  " + dsTerritory.Tables[0].Rows[0]["sf_Designation_Short_Name"].ToString() + "</span>" + " )";

        }
    }
    protected DataSet FillTerritory()
    {
        sf_code = Request.QueryString["sf_code"];
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchTerritory(sf_code);

        return dsListedDR;
    }

    protected DataSet FillCategory()
    {
        sf_code = Request.QueryString["sf_code"];
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchCategory(sf_code);
        return dsListedDR;
    }

    protected DataSet FillSpeciality()
    {
        sf_code = Request.QueryString["sf_code"];
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchSpeciality(sf_code);
        return dsListedDR;
    }

    protected DataSet FillClass()
    {
        sf_code = Request.QueryString["sf_code"];
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchClass_SelectAssoicate(sf_code);
        return dsListedDR;
    }
    protected DataSet FillQualification()
    {
        sf_code = Request.QueryString["sf_code"];
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchQualification_SelectAssociate(sf_code);
        return dsListedDR;
    }
    protected void grdListedDR_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover", "this.className='highlight_clr'");
            e.Row.Attributes.Add("onmouseout", "this.className='normal'");
        }
    }

    protected void grdListedDR_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        { }
    }
    protected void grdListedDR_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdListedDR.PageIndex = e.NewPageIndex;

    }

    private void FillDoc()
    {
        sf_code = Request.QueryString["sf_code"];
        ListedDR LstDoc = new ListedDR();
        dsListedDR = LstDoc.getListedDr_for_Mapp(sf_code, div_code);
        ViewState["DrCode"] = dsListedDR;
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            ddldr.DataTextField = "ListedDr_Name";
            ddldr.DataValueField = "ListedDrCode";
            ddldr.DataSource = dsListedDR;
            ddldr.DataBind();
        }
        else
        {
            ddldr.DataSource = dsListedDR;
            ddldr.DataBind();
        }
    }
    protected void btnGo_Click(object sender, EventArgs e)
    {
        grdListedDR.Visible = true;
        btnSave.Visible = true;
        btnClear.Visible = true;
        FillListedDR();
    }
    private void FillListedDR()
    {
        ListedDR lstDR = new ListedDR();
        iCnt = lstDR.RecordCount(sf_code);
        ViewState["iCnt"] = iCnt.ToString();

        dsListedDR = lstDR.getEmptyListedDRAssociate();
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            grdListedDR.Visible = true;
            grdListedDR.DataSource = dsListedDR;
            grdListedDR.DataBind();
        }
        else
        {
            grdListedDR.DataSource = dsListedDR;
            grdListedDR.DataBind();
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        DataSet ds = null;
        DataSet dsadm = null;
        string Listed_DR_Code = string.Empty;
        string Listed_DR_Name = string.Empty;
        string Listed_DR_Mobile = string.Empty;
        string Listed_DR_Email = string.Empty;
        string Listed_DR_Catg = string.Empty;
        string Listed_DR_Spec = string.Empty;
        string Listed_DR_Class = string.Empty;
        string Listed_DR_Qual = string.Empty;
        string Listed_DR_Terr = string.Empty;
        string Listed_DR_Designation = string.Empty;
        string DoCatSName = string.Empty;
        string DoSpecSName = string.Empty;
        string DocQuaName = string.Empty;
        string DoClaSName = string.Empty;

        int iReturn = -1;
        foreach (GridViewRow gridRow in grdListedDR.Rows)
        {
            HiddenField hdnListedDrCode = (HiddenField)gridRow.Cells[1].FindControl("hdnListedDrCode");
            Listed_DR_Code = hdnListedDrCode.Value.ToString();
            TextBox txt_ListedDR_Name = (TextBox)gridRow.Cells[1].FindControl("ListedDR_Name");
            Listed_DR_Name = txt_ListedDR_Name.Text.ToString();
            TextBox ListedDr_Mobile = (TextBox)gridRow.Cells[2].FindControl("ListedDr_Mobile");
            Listed_DR_Mobile = ListedDr_Mobile.Text.ToString();
            TextBox ListedDr_Email = (TextBox)gridRow.Cells[3].FindControl("ListedDr_Email");
            Listed_DR_Email = ListedDr_Email.Text.ToString();
            DropDownList ddl_Designation = (DropDownList)gridRow.Cells[4].FindControl("ddlDesignation");
            Listed_DR_Designation = ddl_Designation.SelectedValue.ToString();
            DropDownList ddl_Catg = (DropDownList)gridRow.Cells[5].FindControl("ddlCatg");
            Listed_DR_Catg = ddl_Catg.SelectedValue.ToString();
            DropDownList ddl_Spec = (DropDownList)gridRow.Cells[6].FindControl("ddlspcl");
            Listed_DR_Spec = ddl_Spec.SelectedValue.ToString();
            DropDownList ddl_Qual = (DropDownList)gridRow.Cells[7].FindControl("ddlQual");
            Listed_DR_Qual = ddl_Qual.SelectedValue.ToString();
            DropDownList ddl_Class = (DropDownList)gridRow.Cells[8].FindControl("ddlClass");
            Listed_DR_Class = ddl_Class.SelectedValue.ToString();
            DropDownList ddl_Terr = (DropDownList)gridRow.Cells[9].FindControl("ddlTerr");
            Listed_DR_Terr = ddl_Terr.SelectedValue.ToString();


            ListedDR LisDr = new ListedDR();
            DataSet dsListedDr_Admin = LisDr.getListDr_Allow_Admin(div_code);
            DataSet dsListDr_Count = LisDr.getListDr_Count(sf_code, div_code);

            if (Convert.ToInt32(dsListDr_Count.Tables[0].Rows[0][0].ToString()) >= Convert.ToInt32(dsListedDr_Admin.Tables[0].Rows[0][0].ToString()))
            {
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", " alert('Cannot enter more than " + dsListedDr_Admin.Tables[0].Rows[0][0].ToString() + " Listed Doctors');", true);
                }
            }

            else
            {
                int iflag = -1;
                Doctor Docat = new Doctor();
                ds = Docat.getDoctorCat(ddl_Catg.SelectedValue, div_code);
                if (ds.Tables[0].Rows.Count > 0)
                    DoCatSName = ds.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                Doctor DocSpec = new Doctor();
                ds = DocSpec.getDoctorSpec(ddl_Spec.SelectedValue, div_code);
                if (ds.Tables[0].Rows.Count > 0)
                    DoSpecSName = ds.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                Doctor DocQua = new Doctor();
                ds = DocQua.getDoctorQua(ddl_Qual.SelectedValue, div_code);
                if (ds.Tables[0].Rows.Count > 0)
                    DocQuaName = ds.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                Doctor DoClass = new Doctor();
                ds = DoClass.getDoctorClass(ddl_Class.SelectedValue, div_code);
                if (ds.Tables[0].Rows.Count > 0)
                    DoClaSName = ds.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                //iflag = 0;
                if ((Listed_DR_Name.Trim().Length > 0) &&
                    (Listed_DR_Designation.Trim().Length > 0) && (Listed_DR_Catg.Trim().Length > 0) && (Listed_DR_Spec.Trim().Length > 0) &&
                    (Listed_DR_Qual.Trim().Length > 0) && (Listed_DR_Class.Trim().Length > 0) && (Listed_DR_Terr.Trim().Length > 0))
                {
					if (Session["sf_type"].ToString() == "1")
                    {

                        ListedDR lisapp = new ListedDR();
                        dsadm = lisapp.getListDr_allow_app(div_code);
                        if (dsadm.Tables[0].Rows.Count > 0)
                        {
                            if (dsadm.Tables[0].Rows[0].ItemArray.GetValue(0).ToString() == "0")
                            {
                                iflag = 0;
                            }
                            else
                            {
                                iflag = 2;
                            }
                        }
                    }
                    else
                    {
                        iflag = 0;
                    }
                    ListedDR lstDR = new ListedDR();
                    if (Request.QueryString["sf_code"] != "")
                    {
                        sf_code = Request.QueryString["sf_code"];
                    }
                    else if (Session["sf_code"] != null)
                    {
                        sf_code = Session["sf_code"].ToString();
                    }
                    if (Request.QueryString["type"] == null)
                    {
                        // Add New associate Listed Doctor
                       // iReturn = lstDR.RecordAddLDrAssociate(Listed_DR_Name, Listed_DR_Mobile, Listed_DR_Email, Listed_DR_Designation, Listed_DR_Catg, Listed_DR_Spec, Listed_DR_Qual, Listed_DR_Class, Listed_DR_Terr, sf_code, DoCatSName, DoSpecSName, DocQuaName, DoClaSName, iflag, ddldr.SelectedValue.ToString());

                       iReturn = lstDR.RecordAddLDrAssociate_App(Listed_DR_Name, Listed_DR_Mobile, Listed_DR_Email, Listed_DR_Designation, Listed_DR_Catg, Listed_DR_Spec, Listed_DR_Qual, Listed_DR_Class, Listed_DR_Terr, sf_code, DoCatSName, DoSpecSName, DocQuaName, DoClaSName, iflag, ddldr.SelectedValue.ToString());
                    }
                    else
                    {
                        // Update associate
                      //  iReturn = lstDR.RecordUpdateLDrAssociate(Listed_DR_Code, Listed_DR_Name, Listed_DR_Mobile, Listed_DR_Email, Listed_DR_Designation, Listed_DR_Catg, Listed_DR_Spec, Listed_DR_Qual, Listed_DR_Class, Listed_DR_Terr, sf_code, DoCatSName, DoSpecSName, DocQuaName, DoClaSName);
                        iReturn = lstDR.RecordUpdateLDrAssociate_App(Listed_DR_Code, Listed_DR_Name, Listed_DR_Mobile, Listed_DR_Email, Listed_DR_Designation, Listed_DR_Catg, Listed_DR_Spec, Listed_DR_Qual, Listed_DR_Class, Listed_DR_Terr, sf_code, DoCatSName, DoSpecSName, DocQuaName, DoClaSName);
                    }
                }
            }


            if (iReturn > 0)
            {
                if (Request.QueryString["type"] == null)
                {
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Created Successfully');window.location.href = '/MasterFiles/MR/ListedDoctor/AssociateLstDoctor.aspx';</script>");
                    //FillListedDR();
                }
                else
                {
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Updated Successfully');window.location.href = '/MasterFiles/MR/ListedDoctor/AssociateLstDoctor.aspx';</script>");
                }
            }
            else if (iReturn == -2)
            {
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Doctor Name Already Exist');</script>");
            }
        }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        FillListedDR();
    }
}