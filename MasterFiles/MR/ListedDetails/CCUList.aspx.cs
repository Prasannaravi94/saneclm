using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;

public partial class MasterFiles_MR_ListedDetails_CCUList : System.Web.UI.Page
{
    #region "Declaration"
    DataSet dsCCU = null;
    DataSet dsListedDR = null;
    string div_code = string.Empty;
    string sfCode = string.Empty;
    string sf_code = string.Empty;
    DataSet dsCcu = null;
    int search = 0;
    string ccuname = string.Empty;
    string sCmd = string.Empty;
    string ccuaddr = string.Empty;
    string speccde = string.Empty; 
    string terrcde = string.Empty;
    string ccuno = string.Empty;
    DataSet dsTerritory = null;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    DataSet dsSalesForce = null;
    string strAdd = string.Empty;
    string strEdit = string.Empty;
    string strView = string.Empty;
    string strDeact = string.Empty;
    int time;
    #endregion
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
        if (!Page.IsPostBack)
        {
            ServerStartTime = DateTime.Now;
            base.OnPreInit(e);
            btnQAdd.Focus();
            if (Session["sf_type"].ToString() == "1")
            {
                sfCode = Session["sf_code"].ToString();
                // menu1.Visible = true;
                // menu1.Title = this.Page.Title;
                UserControl_MR_Menu Usc_MR =
                (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(Usc_MR);
                Usc_MR.Title = this.Page.Title;
                pnlAdmin.Visible = false;
                Usc_MR.FindControl("btnBack").Visible = false;
                // menu1.FindControl("btnBack").Visible = false;
                btnBack.Visible = false;
                FillCcu();
            }
            else
            {

                getddlSF_Code();
                pnlAdmin.Visible = true;
                UserControl_MenuUserControl Usc_Menu =
                (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(Usc_Menu);
                Usc_Menu.Title = this.Page.Title;
                btnBack.Visible = false;
                //  menu1.Visible = false;
                Session["backurl"] = "CCUList.aspx";
                //Usc_Menu.FindControl("btnBack").Visible = false;
                //   menu1.FindControl("btnBack").Visible = false;
                FillCcu();
            }

            Session["GetCmdArgChar"] = "All";
            FillCcu_Alpha();
            FillSpeciality();
            FillTerritory();
            ButtonDisable();
            GetHQ();
            getWorkName();
        }
        else
        {
            if (Session["sf_type"].ToString() == "1")
            {
                UserControl_MR_Menu Usc_MR1 =
                        (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(Usc_MR1);
                Usc_MR1.Title = this.Page.Title;
                Usc_MR1.FindControl("btnBack").Visible = false;
                btnBack.Visible = false;
            }
            else
            {
                UserControl_MenuUserControl Usc_Menu =
               (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(Usc_Menu);
                Usc_Menu.Title = this.Page.Title;
                Session["backurl"] = "CCUList.aspx";
                //Usc_Menu.FindControl("btnBack").Visible = false;
                btnBack.Visible = false;
            }
        }
    }
    private void getWorkName()
    {
        Territory terr = new Territory();
        dsTerritory = terr.getWorkAreaName(div_code);
        if (dsTerritory.Tables[0].Rows.Count > 0)
        {
            string str = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();
            ddSrch.Items.Add(new ListItem(str, "3"));
        }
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
    //protected void Alpha_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    string ddlvar = Alpha.SelectedItem.ToString();
    //    ListedDR Lstdr = new ListedDR();
    //    if (ddlvar == "---ALL---")
    //    {
    //        getddlSF_Code();
    //    }
    //    else
    //    {
    //        dsListedDR = Lstdr.getListeddr_Alphabet(ddlvar, div_code);
    //    }
    //    if (dsListedDR != null)
    //    {
    //        if (dsListedDR.Tables[0].Rows.Count > 0)
    //        {

    //            ddlSFCode.Visible = true;
    //            ddlSFCode.DataSource = dsListedDR;
    //            ddlSFCode.DataBind();
    //        }
    //    }

    //}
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
    private void FillCcu()
    {
        Listedetails ccu = new Listedetails();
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

        dsCCU = ccu.getCCU(sfCode);
        if (dsCCU.Tables[0].Rows.Count > 0)
        {
            dlAlpha.Visible = true;
            grdCCU.Visible = true;
            grdCCU.DataSource = dsCCU;
            grdCCU.DataBind();
        }
        else
        {
            dlAlpha.Visible = false;
            grdCCU.DataSource = dsCCU;
            grdCCU.DataBind();
        }
    }
    // Sorting 
    public SortDirection dir
    {
        get
        {
            if (ViewState["dirState"] == null)
            {
                ViewState["dirState"] = SortDirection.Ascending;
            }
            return (SortDirection)ViewState["dirState"];
        }
        set
        {
            ViewState["dirState"] = value;
        }
    }
    private DataTable BindGridView()
    {
        DataTable dtGrid = new DataTable();
        Listedetails ccu = new Listedetails();
        sCmd = Session["GetCmdArgChar"].ToString();
        search = Convert.ToInt32(ddSrch.SelectedValue);
        if (sCmd == "All")
        {
            dtGrid = ccu.getCculist_DataTable(sfCode);
        }
        else if (sCmd != "")
        {
            dtGrid = ccu.getCcuAlpha_DataTable(sfCode, sCmd);
        }
        else if (txtsearch.Text != "")
        {
            dtGrid = ccu.getDTCcu_Name(sfCode, txtsearch.Text);
        }
        else if (ddSrch.SelectedIndex != -1)
        {
            if (search == 1)
            {
                dtGrid = ccu.getCculist_DataTable(sfCode);
            }
            else if (search == 3)
            {
                dtGrid = ccu.getDTTerr(sfCode, ddSrc2.SelectedValue);
            }

        }
        return dtGrid;
    }
    protected void grdCCU_Sorting(object sender, GridViewSortEventArgs e)
    {
        string sortingDirection = string.Empty;
        if (dir == SortDirection.Ascending)
        {
            dir = SortDirection.Descending;
            sortingDirection = "Desc";
        }
        else
        {
            dir = SortDirection.Ascending;
            sortingDirection = "Asc";
        }
        DataView sortedView = new DataView(BindGridView());
        sortedView.Sort = e.SortExpression + " " + sortingDirection;
        grdCCU.DataSource = sortedView;
        grdCCU.DataBind();
    }
    protected void grdCCU_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Deactivate")
        {
            string CCU_Sln = Convert.ToString(e.CommandArgument);

            //Deactivate
            Listedetails ccu = new Listedetails();
            int iReturn = ccu.DeActivate(CCU_Sln);
            if (iReturn > 0)
            {
                // menu1.Status = "Ccu has been Deactivated Successfully";
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Deactivated Successfully');</script>");
            }
            else
            {
                // menu1.Status = "Unable to Deactivate";
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Unable to Deactivate');</script>");
            }
            FillCcu();
        }
    }
    protected void grdCCU_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdCCU.PageIndex = e.NewPageIndex;
        sCmd = Session["GetCmdArgChar"].ToString();
        Listedetails ccu = new Listedetails();
        if (sCmd == "All")
        {
            FillCcu();
        }
        else if (txtsearch.Text != "")
        {
            dsCcu = ccu.getListedCcuforName(sfCode, txtsearch.Text);
            if (dsCcu.Tables[0].Rows.Count > 0)
            {
                dlAlpha.Visible = true;
                grdCCU.Visible = true;
                grdCCU.DataSource = dsCcu;
                grdCCU.DataBind();
            }
            else
            {
                grdCCU.DataSource = dsCcu;
                grdCCU.DataBind();
                dlAlpha.Visible = false;
            }
        }
        else if (ddSrc2.SelectedIndex != -1)
        {
            Search();
        }
    }
    protected void btnQAdd_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        Response.Redirect("CCUCreation.aspx");
    }
    protected void btnDAdd_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        Response.Redirect("ListedDr_DetailAdd.aspx");
    }
    protected void btnEdit_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        Response.Redirect("BulkEdit_CCU.aspx");
    }
    protected void btnDeAc_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        Response.Redirect("CCU_DeActivate.aspx");
    }
    protected void btnReAc_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        Response.Redirect("CCU_ReActivate.aspx");
    }
    private void FillCcu_Alpha()
    {
        Listedetails ccu = new Listedetails();
        dsCcu = ccu.getCcu_Alphabet(sfCode);
        if (dsCcu.Tables[0].Rows.Count > 0)
        {
            dlAlpha.DataSource = dsCcu;
            dlAlpha.DataBind();
        }
    }
    private void FillCcu(string sAlpha)
    {
        Listedetails ccu = new Listedetails();
        dsCcu = ccu.getCcu_Alphabet(sfCode, sAlpha);
        if (dsCcu.Tables[0].Rows.Count > 0)
        {
            grdCCU.Visible = true;
            grdCCU.DataSource = dsCcu;
            grdCCU.DataBind();
        }
    }
    protected void grdCCU_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover", "this.className='highlight'");
            e.Row.Attributes.Add("onmouseout", "this.className='normal'");
        }
    }
    protected void dlAlpha_ItemCommand(object source, DataListCommandEventArgs e)
    {
        LinkButton lnk = (LinkButton)e.CommandSource;
        sCmd = e.CommandArgument.ToString();
        Session["GetCmdArgChar"] = sCmd;

        if (sCmd == "All")
        {
            grdCCU.PageIndex = 0;
            FillCcu();
        }
        else
        {
            grdCCU.PageIndex = 0;
            FillCcu(sCmd);
        }
    }
    protected void grdCCU_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        grdCCU.EditIndex = -1;
        sCmd = Session["GetCmdArgChar"].ToString();
        Listedetails ccu = new Listedetails();
        if (sCmd == "All")
        {
            FillCcu();
        }
        else if (sCmd != "")
        {
            FillCcu(sCmd);
        }
        else if (txtsearch.Text != "")
        {
            dsCcu = ccu.getListedCcuforName(sfCode, txtsearch.Text);
            if (dsCcu.Tables[0].Rows.Count > 0)
            {
                dlAlpha.Visible = true;
                grdCCU.Visible = true;
                grdCCU.DataSource = dsCcu;
                grdCCU.DataBind();
            }
            else
            {
                grdCCU.DataSource = dsCcu;
                grdCCU.DataBind();
                dlAlpha.Visible = false;
            }
        }
        else if (ddSrc2.SelectedIndex != -1)
        {
            Search();
        }
    }
    protected void grdCCU_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdCCU.EditIndex = e.NewEditIndex;
        sCmd = Session["GetCmdArgChar"].ToString();
        Listedetails ccu = new Listedetails();
        if (sCmd == "All")
        {
            FillCcu();
        }
        else if (sCmd != "")
        {
            FillCcu(sCmd);
        }
        else if (txtsearch.Text != "")
        {
            dsCcu = ccu.getListedCcuforName(sfCode, txtsearch.Text);
            if (dsCcu.Tables[0].Rows.Count > 0)
            {
                dlAlpha.Visible = true;
                grdCCU.Visible = true;
                grdCCU.DataSource = dsCcu;
                grdCCU.DataBind();
            }
            else
            {
                grdCCU.DataSource = dsCcu;
                grdCCU.DataBind();
                dlAlpha.Visible = false;
            }
        }
        else if (ddSrc2.SelectedIndex != -1)
        {
            Search();
        }

        //TextBox ctrl = (TextBox)grdCCU.Rows[e.NewEditIndex].Cells[2].FindControl("txccuName");
        //ctrl.Focus();
    }
    protected void grdCCU_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        grdCCU.EditIndex = -1;
        int iIndex = e.RowIndex;
        UpdateCcu(iIndex);
        Listedetails ccu = new Listedetails();
        sCmd = Session["GetCmdArgChar"].ToString();

        if (sCmd == "All")
        {
            FillCcu();
        }
        else if (sCmd != "")
        {
            FillCcu(sCmd);
        }
        else if (txtsearch.Text != "")
        {
            dsCcu = ccu.getListedCcuforName(sfCode, txtsearch.Text);
            if (dsCcu.Tables[0].Rows.Count > 0)
            {
                dlAlpha.Visible = true;
                grdCCU.Visible = true;
                grdCCU.DataSource = dsCcu;
                grdCCU.DataBind();
            }
            else
            {
                grdCCU.DataSource = dsCcu;
                grdCCU.DataBind();
                dlAlpha.Visible = false;
            }
        }
        else if (ddSrc2.SelectedIndex != -1)
        {
            Search();
        }
    }
    private void UpdateCcu(int eIndex)
    {
        Label lbl_CCU_Sln = (Label)grdCCU.Rows[eIndex].Cells[1].FindControl("CCU_Sln");
        ccuno = lbl_CCU_Sln.Text;
        TextBox txccuName = (TextBox)grdCCU.Rows[eIndex].Cells[2].FindControl("txccuName");
        ccuname = txccuName.Text;
        TextBox txt_Contact = (TextBox)grdCCU.Rows[eIndex].Cells[3].FindControl("txtAddress");
        ccuaddr = txt_Contact.Text;
        DropDownList ddl_spec = (DropDownList)grdCCU.Rows[eIndex].Cells[4].FindControl("ddlspec");
        speccde = ddl_spec.SelectedValue.ToString();
        DropDownList ddl_terr = (DropDownList)grdCCU.Rows[eIndex].Cells[5].FindControl("ddlterr");
        terrcde = ddl_terr.SelectedValue.ToString();

        Listedetails ccu = new Listedetails();

        int iReturn = -1;
        string dspstr = "";
        bool hoschk = true;

        if (ccuname.Trim() == "")
        {
            dspstr = "<Script language='javascript'>alert('CCU Name Should not be empty');window.location.href='CCUList.aspx';</script>";
            ClientScript.RegisterStartupScript(GetType(), "Message", dspstr);
            hoschk = false;
        }
        if (hoschk == true)
        {
            iReturn = ccu.BulkEdit_New(sfCode, ccuno, ccuname, div_code);
            if (iReturn >= 1)
            {
                dspstr = "<Script language='javascript'>alert('CCU Name ( " + ccuname + " ) already Exists');window.location.href='CCUList.aspx';</script>";
                ClientScript.RegisterStartupScript(GetType(), "Message", dspstr);
                hoschk = false;
            }
        }
        if (hoschk == true)
        {
            iReturn = ccu.RecordUpdate_CCU(ccuno, ccuname, ccuaddr, speccde, terrcde, sfCode);
            if (iReturn > 0)
            {
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Updated Successfully');</script>");
            }
            else if (iReturn == -2)
            {
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('CCU Name Already Exist');</script>");
            }
        }
    }
    protected DataSet FillSpeciality()
    {
        Listedetails ccu = new Listedetails();
        dsCcu = ccu.get_Speciality(sfCode);
        return dsCcu;
    }
    protected DataSet FillTerritory()
    {
        Listedetails ccu = new Listedetails();
        dsCcu = ccu.get_Territory(sfCode);
        return dsCcu;
    }
    protected void grdCCU_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DropDownList Speciality = (DropDownList)e.Row.FindControl("ddlspec");
            if (Speciality != null)
            {
                DataRowView row = (DataRowView)e.Row.DataItem;
                Speciality.SelectedIndex = Speciality.Items.IndexOf(Speciality.Items.FindByText(row["Doc_Special_Name"].ToString()));
            }

            DropDownList Territory = (DropDownList)e.Row.FindControl("ddlterr");
            if (Territory != null)
            {
                DataRowView row = (DataRowView)e.Row.DataItem;
                Territory.SelectedIndex = Territory.Items.IndexOf(Territory.Items.FindByText(row["Territory_Name"].ToString()));
            }
        }

        if (e.Row.RowType == DataControlRowType.Header)
        {
            /*Territory terr = new Territory();
            DataSet dsTerritory = new DataSet();
            dsTerritory = terr.getWorkAreaName(div_code);
            if (dsTerritory.Tables[0].Rows.Count > 0)
            {
                //   e.Row .Cells [4].Text =dsTerritory .Tables [0].Rows [0]["wrk_area_Name"].ToString ();
                LinkButton LnkHeaderText = e.Row.Cells[4].Controls[0] as LinkButton;
                LnkHeaderText.Text = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();
            }*/
        }
    }
    private void GetHQ()
    {
        Territory terr = new Territory();
        dsTerritory = terr.getTerrritoryView(sfCode);
        if (dsTerritory.Tables[0].Rows.Count > 0)
        {
            //lblTerrritory.Text = "<span style='font-weight: bold;color:Blue;font-names:verdana'>HQ :</span>" +
            //    "<span style='font-weight: bold;color:Red'>  " + dsTerritory.Tables[0].Rows[0]["Sf_HQ"].ToString() + "</span>";

            Session["sf_HQ"] = dsTerritory.Tables[0].Rows[0]["Sf_HQ"].ToString();
            Session["sfName"] = dsTerritory.Tables[0].Rows[0]["sfName"].ToString();
            Session["sf_Designation_Short_Name"] = dsTerritory.Tables[0].Rows[0]["sf_Designation_Short_Name"].ToString();
        }
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        Session["sf_code"] = null;
        Response.Redirect("~/BasicMaster.aspx");
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        try
        {
            sfCode = ddlSFCode.SelectedValue;
            Session["sf_code_Temp"] = sfCode;
            FillCcu();
            GetHQ();
            FillCcu_Alpha();

        }
        catch (Exception ex)
        {

        }
    }
    protected void ButtonDisable()
    {
        try
        {
            if (Session["sf_type"].ToString() == "1")
            {
                AdminSetup adm = new AdminSetup();
                dsSalesForce = adm.Get_Admin_FieldForce_Setup(sfCode, div_code);
                if (dsSalesForce.Tables[0].Rows.Count > 0)
                {
                    strAdd = dsSalesForce.Tables[0].Rows[0]["Ccu_Add_Option"].ToString();
                    if (strAdd == "1")
                    {
                        btnQAdd.Visible = false;
                    }
                    strEdit = dsSalesForce.Tables[0].Rows[0]["Ccu_Edit_Option"].ToString();
                    if (strEdit == "1")
                    {
                        btnEdit.Visible = false;
                        grdCCU.Columns[6].Visible = false;
                    }
                    strDeact = dsSalesForce.Tables[0].Rows[0]["Ccu_Deactivate_Option"].ToString();
                    if (strDeact == "1")
                    {
                        btnDeAc.Visible = false;
                        grdCCU.Columns[8].Visible = false;
                    }

                    strView = dsSalesForce.Tables[0].Rows[0]["Ccu_View_Option"].ToString();
                    if (strView == "1")
                    {
                        grdCCU.Columns[7].Visible = false;
                    }
                    strView = dsSalesForce.Tables[0].Rows[0]["ccu_React_Option"].ToString();
                    if (strView == "1")
                    {
                        btnReAc.Visible = false;
                    }
                }
            }
        }
        catch (Exception ex)
        {

        }
    }
    protected void ddSrch_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        search = Convert.ToInt32(ddSrch.SelectedValue);
        txtsearch.Text = string.Empty;
        grdCCU.PageIndex = 0;

        if (search == 2)
        {
            txtsearch.Visible = true;
            Btnsrc.Visible = true;
            ddSrc2.Visible = false;
        }
        else
        {
            txtsearch.Visible = false;
            ddSrc2.Visible = true;
            Btnsrc.Visible = true;
        }
        if (search == 1)
        {
            txtsearch.Visible = false;
            ddSrc2.Visible = false;
            Btnsrc.Visible = false;
            FillCcu();
        }
        if (search == 3)
        {
            FillTerr();
        }
    }
    private void FillTerr()
    {
        Listedetails ccu = new Listedetails();
        dsCcu = ccu.getTerritory(sfCode);
        if (dsCcu.Tables[0].Rows.Count > 0)
        {
            ddSrc2.DataTextField = "Territory_Name";
            ddSrc2.DataValueField = "Territory_Code";
            ddSrc2.DataSource = dsCcu;
            ddSrc2.DataBind();
        }
    }
    protected void ddSrc2_SelectedIndexChanged(object sender, EventArgs e)
    {
    }
    protected void Btnsrc_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        Session["GetcmdArgChar"] = string.Empty;
        grdCCU.PageIndex = 0;
        Search();
    }
    private void Search()
    {
        Listedetails ccu = new Listedetails();
        search = Convert.ToInt32(ddSrch.SelectedValue);
        if (search == 1)
        {

            FillCcu();
        }
        if (search == 2)
        {

            dsCcu = ccu.getListedCcuforName(sfCode, txtsearch.Text);
            if (dsCcu.Tables[0].Rows.Count > 0)
            {
                dlAlpha.Visible = true;
                grdCCU.Visible = true;
                grdCCU.DataSource = dsCcu;
                grdCCU.DataBind();
            }
            else
            {
                grdCCU.DataSource = dsCcu;
                grdCCU.DataBind();
                dlAlpha.Visible = false;
            }

        }
        if (search == 3)
        {

            dsCcu = ccu.getListedCcuforTerr(sfCode, ddSrc2.SelectedValue);
            if (dsCcu.Tables[0].Rows.Count > 0)
            {
                dlAlpha.Visible = true;
                grdCCU.Visible = true;
                grdCCU.DataSource = dsCcu;
                grdCCU.DataBind();
            }
            else
            {
                grdCCU.DataSource = dsCcu;
                grdCCU.DataBind();
                dlAlpha.Visible = false;
            }
        }
    }
}