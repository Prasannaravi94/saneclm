using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
public partial class MasterFiles_MGR_Convert_Unlistto_Listeddr : System.Web.UI.Page
{
    string div_code = string.Empty;
    string sf_code = string.Empty;
    DataSet dsSalesforce = null;
    DataSet dsDoctor = null;
    DataSet dsadm = null;
    string MGR_Code = string.Empty;
    
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    int time;
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        sf_code = Session["sf_code"].ToString();
        if (!Page.IsPostBack)
        {
            if (Session["sf_type"].ToString() == "2")
            {
                FillManagers();
            }
            else if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
            {
                FillManagers1();
            }

        }
        if (Session["sf_type"].ToString() == "2")
        {
            UserControl_MGR_Menu c1 =
           (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
            Divid.Controls.Add(c1);
            c1.Title = Page.Title;
            //c1.FindControl("btnBack").Visible = false;           

        }
        else if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
        {
            UserControl_MenuUserControl c1 =
           (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
            Divid.Controls.Add(c1);
            c1.Title = Page.Title;
            //c1.FindControl("btnBack").Visible = false;

        }
        hHeading.InnerText = Page.Title;
    }

    private void FillManagers()
    {
        SalesForce sf = new SalesForce();

        DataSet dsmgrsf = new DataSet();
        SalesForce ds = new SalesForce();

        // Check if the manager has a team
        DataSet DsAudit = ds.SF_Hierarchy(div_code, sf_code);
        if (DsAudit.Tables[0].Rows.Count > 0)
        {
            dsSalesforce = sf.SalesForceList_New_GetMr(div_code, sf_code);
        }
        else
        {
            // Fetch Managers Audit Team
            DataTable dt = ds.getAuditManagerTeam_GetMR(div_code, sf_code, 0);
            dsmgrsf.Tables.Add(dt);
            dsSalesforce = dsmgrsf;
        }

        if (dsSalesforce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataValueField = "SF_Code";
            ddlFieldForce.DataTextField = "Sf_Name";
            ddlFieldForce.DataSource = dsSalesforce;
            ddlFieldForce.DataBind();

        }
    }
    private void FillManagers1()
    {
        SalesForce sf = new SalesForce();

        DataSet dsmgrsf = new DataSet();
        SalesForce ds = new SalesForce();

        // Check if the manager has a team
        DataSet DsAudit = ds.SF_Hierarchy(div_code, "admin");
        if (DsAudit.Tables[0].Rows.Count > 0)
        {
            dsSalesforce = sf.SalesForceList_New_GetMr(div_code, "admin");
        }
        else
        {
            // Fetch Managers Audit Team
            DataTable dt = ds.getAuditManagerTeam_GetMR(div_code, "admin", 0);
            dsmgrsf.Tables.Add(dt);
            dsSalesforce = dsmgrsf;
        }

        if (dsSalesforce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataValueField = "SF_Code";
            ddlFieldForce.DataTextField = "Sf_Name";
            ddlFieldForce.DataSource = dsSalesforce;
            ddlFieldForce.DataBind();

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
    protected void grdDoctor_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {

            Territory terr = new Territory();
            DataSet dsTerritory = new DataSet();
            dsTerritory = terr.getWorkAreaName(div_code);
            if (dsTerritory.Tables[0].Rows.Count > 0)
            {
                e.Row.Cells[9].Text = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();

            }
        }
    }
    protected void btnGo_Click(object sender, EventArgs e)
    {
        FillDoc();
    }

    private void FillDoc()
    {
        Doctor dc = new Doctor();
        dsDoctor = dc.getUnListDoctorMgr_list(ddlFieldForce.SelectedValue.ToString());

        if (dsDoctor.Tables[0].Rows.Count > 0)
        {
            grdDoctor.Visible = true;
            //btnConvert.Visible = true;
            grdDoctor.DataSource = dsDoctor;
            grdDoctor.DataBind();
            IsApprovalNeeded();
        }
        else
        {
            btnConvert.Visible = false;
            grdDoctor.DataSource = dsDoctor;
            grdDoctor.DataBind();
        }
    }

    private void IsApprovalNeeded()
    {
        int iflag = -1;
        if (Session["sf_type"].ToString() == "2")
        {
            ListedDR ListDrConversion = new ListedDR();
            dsadm = ListDrConversion.getDocConversionUnListedtoListNeeded(div_code);
            if (dsadm.Tables[0].Rows.Count > 0)
            {
                if (dsadm.Tables[0].Rows[0].ItemArray.GetValue(0).ToString() == "1")
                {
                    btnConvert.Visible = false;
                    btnConversionAppr.Visible = true;
                }
                else
                {
                    btnConvert.Visible = true;
                    btnConversionAppr.Visible = false;
                }
            }
        }
        else
        {
            btnConvert.Visible = true;
            btnConversionAppr.Visible = false;
        }
    }

    protected void btnConversionAppr_click(object sender, EventArgs e)
    {
        InsertUpdateRecord(1);
    }
    protected void btnConvert_Click(object sender, EventArgs e)
    {
        InsertUpdateRecord(0);
    }
    private void InsertUpdateRecord(int ConvApprovalNeed)
    {
        System.Threading.Thread.Sleep(time);
        int iReturn = -1;
        foreach (GridViewRow gridRow in grdDoctor.Rows)
        {
            CheckBox chkDR = (CheckBox)gridRow.Cells[0].FindControl("chkListedDR");
            bool bCheck = chkDR.Checked;
            Label lblDR = (Label)gridRow.Cells[2].FindControl("lblDocCode");
            string ListedDR = lblDR.Text.ToString();

            if ((ListedDR.Trim().Length > 0) && (bCheck == true))
            {
                ListedDR lstDR = new ListedDR();
                if (ConvApprovalNeed == 0)
                {

                  iReturn = lstDR.ConvertDoctors_New(ListedDR, ddlFieldForce.SelectedValue.ToString(), div_code);
                   // iReturn = lstDR.ConvertDoctors(ListedDR, ddlFieldForce.SelectedValue.ToString());
                }
                else
                {
                    int setFlag = 3, ActiveFlag = 0;//go to approval
                    // iReturn = lstDR.ConvertDoctorsApproval(ListedDR, ddlFieldForce.SelectedValue.ToString(), div_code, setFlag, ActiveFlag);
					MGR_Code = ",MGR_Code='" + sf_code + "' ";
                    iReturn = lstDR.ConvertDoctorsApproval(ListedDR, div_code, setFlag, ActiveFlag, MGR_Code);
                    btnConversionAppr.Visible = false;
                }
            }
            else
            {
                //menu1.Status = "Enter all the values!!";
            }
        }

        if (iReturn != -1)
        {
            if (ConvApprovalNeed == 0)
            {
                //FCMUtility.SendFCM_Msg(ddlFieldForce.SelectedValue.ToString(), "All_Master");
                FCMUtility.SendFCM_Msg(ddlFieldForce.SelectedValue.ToString(), "Doctor_Master");
            }
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Transfered Successfully');</script>");
            FillDoc();
        }
    }


}