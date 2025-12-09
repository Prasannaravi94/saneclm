using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;


public partial class MasterFiles_MR_ListedDoctor_AssociateLstDoctor : System.Web.UI.Page
{
    DataSet dsTerritory = null;
    DataSet dsListedDR = null;
    DataSet dsDoc = null;
    string div_code = string.Empty;
    string sfCode = string.Empty;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    DataSet dsSalesForce = null;
    int time;
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();

        if (Session["sf_code"] != null && Session["sf_code"].ToString() != "")
        {
            sfCode = Session["sf_code"].ToString();
        }

        if (Session["sf_code_Temp"] != null)
        {
            sfCode = Session["sf_code_Temp"].ToString();
        }
        Session["alpha"] = null;
        if (!Page.IsPostBack)
        {
            if (Session["sf_type"].ToString() == "1")
            {
                UserControl_MR_Menu Usc_MR1 = (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(Usc_MR1);
                Usc_MR1.Title = this.Page.Title;
                Usc_MR1.FindControl("btnBack").Visible = false;
                getddlSF_Code();
                ddlSFCode.SelectedValue = sfCode;
                ddlSFCode.Enabled = false;
                FillDoc_Alpha();
            }
            else if (Session["sf_type"].ToString() == "2")
            {
                UserControl_MGR_Menu Usc_MGR1 = (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(Usc_MGR1);
                Usc_MGR1.Title = this.Page.Title;
                Usc_MGR1.FindControl("btnBack").Visible = false;
                FillMRManagers1();


            }
            else
            {
                UserControl_MenuUserControl Usc_Menu = (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(Usc_Menu);
                Session["backurl"] = "AssociateLstDoctor.aspx";
                getddlSF_Code();
                FillDoc_Alpha();
            }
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
            }
        }
    }
    private void FillMRManagers1()
    {
        //Territory sf = new Territory();
        //dsSalesForce = sf.User_getMR(div_code, sfCode);

        AdminSetup adm = new AdminSetup();
        dsSalesForce = adm.getMR_MGR_New(sfCode, div_code);
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlSFCode.DataTextField = "sf_name";
            ddlSFCode.DataValueField = "sf_code";
            ddlSFCode.DataSource = dsSalesForce;
            ddlSFCode.DataBind();

            //if (Session["sf_code"] == null || Session["sf_code"].ToString() == "admin")
            {
                ddlSFCode.SelectedIndex = 1;
                sfCode = ddlSFCode.SelectedValue.ToString();
                Session["sf_code_Temp"] = sfCode;
            }
        }
    }
    private void FillDoc_Alpha()
    {
        ListedDR Lstdr = new ListedDR();
        dsListedDR = Lstdr.getDoctorlist_AlphabetAssociate(sfCode);
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            dlAlpha.DataSource = dsListedDR;
            dlAlpha.DataBind();
        }
    }

    private void FillDoc(string sAlpha)
    {
        ListedDR Lstdr = new ListedDR();
        dsListedDR = Lstdr.getDoctorlist_AlphabetAssociate(sfCode, sAlpha);
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            grdDoctor.Visible = true;
            grdDoctor.DataSource = dsListedDR;
            grdDoctor.DataBind();
        }
    }
    protected void dlAlpha_ItemCommand(object source, DataListCommandEventArgs e)
    {
        LinkButton lnk = (LinkButton)e.CommandSource;
        string sCmd = e.CommandArgument.ToString();
        Session["GetCmdArgChar"] = sCmd;

        if (sCmd == "All")
        {
            grdDoctor.PageIndex = 0;
            FillDoc();
        }
        else
        {
            grdDoctor.PageIndex = 0;
            FillDoc(sCmd);
        }
        Session["alpha"] = sCmd;
    }
    private void getddlSF_Code()
    {
        Territory terr = new Territory();
        dsTerritory = terr.getSFCode(div_code);
        if (dsTerritory.Tables[0].Rows.Count > 0)
        {
            ddlSFCode.DataTextField = "Sf_Name";
            ddlSFCode.DataValueField = "Sf_Code";
            ddlSFCode.DataSource = dsTerritory;
            ddlSFCode.DataBind();
            if (Session["sf_code"] == null || Session["sf_code"].ToString() == "admin")
            {
                ddlSFCode.SelectedIndex = 1;
                sfCode = ddlSFCode.SelectedValue.ToString();
                Session["sf_code_Temp"] = sfCode;
            }
        }
    }
    protected override void OnLoadComplete(EventArgs e)
    {
        ServerEndTime = DateTime.Now;
        TrackPageTime();
    }
    public void TrackPageTime()
    {
        TimeSpan serverTimeDiff = ServerEndTime.Subtract(ServerStartTime);
        time = serverTimeDiff.Minutes;
    }
    protected void btnQAdd_Click(object sender, EventArgs e) {
        System.Threading.Thread.Sleep(time);
        Response.Redirect("AddListeddr_Associate.aspx?sf_code=" + ddlSFCode.SelectedValue);
    }

    protected void btnDAdd_Click(object sender, EventArgs e) {
        System.Threading.Thread.Sleep(time);
        Response.Redirect("Listeddr_AssociateDetail.aspx?sf_code=" + ddlSFCode.SelectedValue);
    }
    protected void btnGo_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        try
        {
            sfCode = ddlSFCode.SelectedValue;
            Session["sf_code_Temp"] = sfCode;
            FillDoc();
            //ShowHideTerritory();
            //GetHQ();
            FillDoc_Alpha();
            Session["alpha"] = "All";
        }
        catch (Exception ex)
        {
            
        }
    }

    protected DataSet Doc_Territory()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchTerritory(sfCode);
        return dsListedDR;
    }

    protected DataSet Doc_Category()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchCategory(sfCode);
        return dsListedDR;
    }

    protected DataSet Doc_Speciality()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchSpeciality(sfCode);
        return dsListedDR;
    }

    protected DataSet Doc_Class()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchClass(sfCode);
        return dsListedDR;
    }
    protected DataSet Doc_Qualification()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchQualification(sfCode);
        return dsListedDR;
    }
    private void FillDoc()
    {
        ListedDR LstDoc = new ListedDR();
        for (int i = 1; i < ddlSFCode.Items.Count; i++)
        {
            if (Session["sf_code_Temp"] != null)
            {
                sfCode = Session["sf_code_Temp"].ToString();
            }
            else
            {
                sfCode = Session["sf_code"].ToString();
            }
            if (ddlSFCode.Items[i].Value == sfCode)
            {
                ddlSFCode.SelectedIndex = i;

            }
        }
        dsDoc = LstDoc.getListedDr_Multi_PlanAssociate(sfCode);
        if (dsDoc.Tables[0].Rows.Count > 0)
        {

            grdDoctor.Visible = true;
            dlAlpha.Visible = true;
            grdDoctor.DataSource = dsDoc;
            grdDoctor.DataBind();
        }
        else
        {
            dlAlpha.Visible = false;
            grdDoctor.DataSource = dsDoc;
            grdDoctor.DataBind();

        }
    }

    
    protected void grdDoctor_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover", "this.className='highlight'");
            e.Row.Attributes.Add("onmouseout", "this.className='normal'");
        }
    }
    protected void grdDoctor_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
    }
    protected void grdDoctor_RowEditing(object sender, GridViewEditEventArgs e)
    {
    }
    protected void grdDoctor_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
    }
    protected void grdDoctor_RowDataBound(object sender, GridViewRowEventArgs e)
    {
    }
    protected void grdDoctor_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        FillDoc();
        grdDoctor.PageIndex = e.NewPageIndex;
        grdDoctor.DataBind();
    }
    protected void grdDoctor_Sorting(object sender, GridViewSortEventArgs e)
    {

    }

}