using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;

public partial class MasterFiles_MR_ListedDetails_ONCOList : System.Web.UI.Page
{
    #region "Declaration"
    DataSet dsOnco = null;
    DataSet dsListedDR = null;
    string div_code = string.Empty;
    string sfCode = string.Empty;
    string sf_code = string.Empty;
    int search = 0;
    string onconame = string.Empty;
    string sCmd = string.Empty;
    string oncoaddr = string.Empty;
    string speccde = string.Empty; 
    string terrcde = string.Empty;
    string oncono = string.Empty;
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
                Fillonco();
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
                Session["backurl"] = "ONCOList.aspx";
                //Usc_Menu.FindControl("btnBack").Visible = false;
                //   menu1.FindControl("btnBack").Visible = false;
                Fillonco();
            }

            Session["GetCmdArgChar"] = "All";
            Fillonco_Alpha();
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
                Session["backurl"] = "ONCOList.aspx";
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
    private void Fillonco()
    {
        OncoDetails onco = new OncoDetails();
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

        dsOnco = onco.getoncoDetails(sfCode);
        if (dsOnco.Tables[0].Rows.Count > 0)
        {
            dlAlpha.Visible = true;
            grdONCO.Visible = true;
            grdONCO.DataSource = dsOnco;
            grdONCO.DataBind();
        }
        else
        {
            dlAlpha.Visible = false;
            grdONCO.DataSource = dsOnco;
            grdONCO.DataBind();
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
        OncoDetails onco = new OncoDetails();
        sCmd = Session["GetCmdArgChar"].ToString();
        search = Convert.ToInt32(ddSrch.SelectedValue);
        if (sCmd == "All")
        {
            dtGrid = onco.getoncolist_DataTable(sfCode);
        }
        else if (sCmd != "")
        {
            dtGrid = onco.getoncoAlpha_DataTable(sfCode, sCmd);
        }
        else if (txtsearch.Text != "")
        {
            dtGrid = onco.getDTonco_Name(sfCode, txtsearch.Text);
        }
        else if (ddSrch.SelectedIndex != -1)
        {
            if (search == 1)
            {
                dtGrid = onco.getoncolist_DataTable(sfCode);
            }
            else if (search == 3)
            {
                dtGrid = onco.getDTTerr(sfCode, ddSrc2.SelectedValue);
            }

        }
        return dtGrid;
    }
    protected void grdONCO_Sorting(object sender, GridViewSortEventArgs e)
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
        grdONCO.DataSource = sortedView;
        grdONCO.DataBind();
    }
    protected void grdONCO_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Deactivate")
        {
            string ONCO_Sln = Convert.ToString(e.CommandArgument);

            //Deactivate
            OncoDetails onco = new OncoDetails();
            int iReturn = onco.DeActivate(ONCO_Sln);
            if (iReturn > 0)
            {
                // menu1.Status = "Onco has been Deactivated Successfully";
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Deactivated Successfully');</script>");
            }
            else
            {
                // menu1.Status = "Unable to Deactivate";
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Unable to Deactivate');</script>");
            }
            Fillonco();
        }
    }
    protected void grdONCO_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdONCO.PageIndex = e.NewPageIndex;
        sCmd = Session["GetCmdArgChar"].ToString();
        OncoDetails onco = new OncoDetails();
        if (sCmd == "All")
        {
            Fillonco();
        }
        else if (txtsearch.Text != "")
        {
            dsOnco = onco.getListedoncoforName(sfCode, txtsearch.Text);
            if (dsOnco.Tables[0].Rows.Count > 0)
            {
                dlAlpha.Visible = true;
                grdONCO.Visible = true;
                grdONCO.DataSource = dsOnco;
                grdONCO.DataBind();
            }
            else
            {
                grdONCO.DataSource = dsOnco;
                grdONCO.DataBind();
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
        Response.Redirect("ONCOCreation.aspx");
    }
    protected void btnDAdd_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        Response.Redirect("ListedDr_DetailAdd.aspx");
    }
    protected void btnEdit_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        Response.Redirect("BulkEdit_ONCO.aspx");
    }
    protected void btnDeAc_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        Response.Redirect("ONCO_DeActivate.aspx");
    }
    protected void btnReAc_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        Response.Redirect("ONCO_ReActivate.aspx");
    }
    private void Fillonco_Alpha()
    {
        OncoDetails onco = new OncoDetails();
        dsOnco = onco.getonco_Alphabet(sfCode);
        if (dsOnco.Tables[0].Rows.Count > 0)
        {
            dlAlpha.DataSource = dsOnco;
            dlAlpha.DataBind();
        }
    }
    private void Fillonco(string sAlpha)
    {
        OncoDetails onco = new OncoDetails();
        dsOnco = onco.getonco_Alphabet(sfCode, sAlpha);
        if (dsOnco.Tables[0].Rows.Count > 0)
        {
            grdONCO.Visible = true;
            grdONCO.DataSource = dsOnco;
            grdONCO.DataBind();
        }
    }
    protected void grdONCO_RowCreated(object sender, GridViewRowEventArgs e)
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
            grdONCO.PageIndex = 0;
            Fillonco();
        }
        else
        {
            grdONCO.PageIndex = 0;
            Fillonco(sCmd);
        }
    }
    protected void grdONCO_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        grdONCO.EditIndex = -1;
        sCmd = Session["GetCmdArgChar"].ToString();
        OncoDetails onco = new OncoDetails();
        if (sCmd == "All")
        {
            Fillonco();
        }
        else if (sCmd != "")
        {
            Fillonco(sCmd);
        }
        else if (txtsearch.Text != "")
        {
            dsOnco = onco.getListedoncoforName(sfCode, txtsearch.Text);
            if (dsOnco.Tables[0].Rows.Count > 0)
            {
                dlAlpha.Visible = true;
                grdONCO.Visible = true;
                grdONCO.DataSource = dsOnco;
                grdONCO.DataBind();
            }
            else
            {
                grdONCO.DataSource = dsOnco;
                grdONCO.DataBind();
                dlAlpha.Visible = false;
            }
        }
        else if (ddSrc2.SelectedIndex != -1)
        {
            Search();
        }
    }
    protected void grdONCO_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdONCO.EditIndex = e.NewEditIndex;
        sCmd = Session["GetCmdArgChar"].ToString();
        OncoDetails onco = new OncoDetails();
        if (sCmd == "All")
        {
            Fillonco();
        }
        else if (sCmd != "")
        {
            Fillonco(sCmd);
        }
        else if (txtsearch.Text != "")
        {
            dsOnco = onco.getListedoncoforName(sfCode, txtsearch.Text);
            if (dsOnco.Tables[0].Rows.Count > 0)
            {
                dlAlpha.Visible = true;
                grdONCO.Visible = true;
                grdONCO.DataSource = dsOnco;
                grdONCO.DataBind();
            }
            else
            {
                grdONCO.DataSource = dsOnco;
                grdONCO.DataBind();
                dlAlpha.Visible = false;
            }
        }
        else if (ddSrc2.SelectedIndex != -1)
        {
            Search();
        }

        //TextBox ctrl = (TextBox)grdONCO.Rows[e.NewEditIndex].Cells[2].FindControl("txoncoName");
        //ctrl.Focus();
    }
    protected void grdONCO_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        grdONCO.EditIndex = -1;
        int iIndex = e.RowIndex;
        UpdateOnco(iIndex);
        OncoDetails onco = new OncoDetails();
        sCmd = Session["GetCmdArgChar"].ToString();

        if (sCmd == "All")
        {
            Fillonco();
        }
        else if (sCmd != "")
        {
            Fillonco(sCmd);
        }
        else if (txtsearch.Text != "")
        {
            dsOnco = onco.getListedoncoforName(sfCode, txtsearch.Text);
            if (dsOnco.Tables[0].Rows.Count > 0)
            {
                dlAlpha.Visible = true;
                grdONCO.Visible = true;
                grdONCO.DataSource = dsOnco;
                grdONCO.DataBind();
            }
            else
            {
                grdONCO.DataSource = dsOnco;
                grdONCO.DataBind();
                dlAlpha.Visible = false;
            }
        }
        else if (ddSrc2.SelectedIndex != -1)
        {
            Search();
        }
    }
    private void UpdateOnco(int eIndex)
    {
        Label lbl_ONCO_Sln = (Label)grdONCO.Rows[eIndex].Cells[1].FindControl("ONCO_Sln");
        oncono = lbl_ONCO_Sln.Text;
        TextBox txoncoName = (TextBox)grdONCO.Rows[eIndex].Cells[2].FindControl("txoncoName");
        onconame = txoncoName.Text;
        TextBox txt_Contact = (TextBox)grdONCO.Rows[eIndex].Cells[3].FindControl("txtAddress");
        oncoaddr = txt_Contact.Text;
        DropDownList ddl_spec = (DropDownList)grdONCO.Rows[eIndex].Cells[4].FindControl("ddlspec");
        speccde = ddl_spec.SelectedValue.ToString();
        DropDownList ddl_terr = (DropDownList)grdONCO.Rows[eIndex].Cells[5].FindControl("ddlterr");
        terrcde = ddl_terr.SelectedValue.ToString();

        OncoDetails onco = new OncoDetails();

        int iReturn = -1;
        string dspstr = "";
        bool hoschk = true;

        if (onconame.Trim() == "")
        {
            dspstr = "<Script language='javascript'>alert('ONCO Name Should not be empty');window.location.href='ONCOList.aspx';</script>";
            ClientScript.RegisterStartupScript(GetType(), "Message", dspstr);
            hoschk = false;
        }
        if (hoschk == true)
        {
            iReturn = onco.BulkEdit_New(sfCode, oncono, onconame, div_code);
            if (iReturn >= 1)
            {
                dspstr = "<Script language='javascript'>alert('ONCO Name ( " + onconame + " ) already Exists');window.location.href='ONCOList.aspx';</script>";
                ClientScript.RegisterStartupScript(GetType(), "Message", dspstr);
                hoschk = false;
            }
        }
        if (hoschk == true)
        {
            iReturn = onco.RecordUpdate_onco(oncono, onconame, oncoaddr, speccde, terrcde, sfCode);
            if (iReturn > 0)
            {
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Updated Successfully');</script>");
            }
            else if (iReturn == -2)
            {
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('ONCO Name Already Exist');</script>");
            }
        }
    }
    protected DataSet FillSpeciality()
    {
        OncoDetails onco = new OncoDetails();
        dsOnco = onco.get_Speciality(sfCode);
        return dsOnco;
    }
    protected DataSet FillTerritory()
    {
        OncoDetails onco = new OncoDetails();
        dsOnco = onco.get_Territory(sfCode);
        return dsOnco;
    }
    protected void grdONCO_RowDataBound(object sender, GridViewRowEventArgs e)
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
            Fillonco();
            GetHQ();
            Fillonco_Alpha();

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
                    strAdd = dsSalesForce.Tables[0].Rows[0]["Onco_Add_Option"].ToString();
                    if (strAdd == "1")
                    {
                        btnQAdd.Visible = false;
                    }
                    strEdit = dsSalesForce.Tables[0].Rows[0]["Onco_Edit_Option"].ToString();
                    if (strEdit == "1")
                    {
                        btnEdit.Visible = false;
                        grdONCO.Columns[6].Visible = false;
                    }
                    strDeact = dsSalesForce.Tables[0].Rows[0]["Onco_Deactivate_Option"].ToString();
                    if (strDeact == "1")
                    {
                        btnDeAc.Visible = false;
                        grdONCO.Columns[8].Visible = false;
                    }

                    strView = dsSalesForce.Tables[0].Rows[0]["Onco_View_Option"].ToString();
                    if (strView == "1")
                    {
                        grdONCO.Columns[7].Visible = false;
                    }
                    strView = dsSalesForce.Tables[0].Rows[0]["Onco_React_Option"].ToString();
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
        grdONCO.PageIndex = 0;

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
            Fillonco();
        }
        if (search == 3)
        {
            FillTerr();
        }
    }
    private void FillTerr()
    {
        OncoDetails onco = new OncoDetails();
        dsOnco = onco.getTerritory(sfCode);
        if (dsOnco.Tables[0].Rows.Count > 0)
        {
            ddSrc2.DataTextField = "Territory_Name";
            ddSrc2.DataValueField = "Territory_Code";
            ddSrc2.DataSource = dsOnco;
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
        grdONCO.PageIndex = 0;
        Search();
    }
    private void Search()
    {
        OncoDetails onco = new OncoDetails();
        search = Convert.ToInt32(ddSrch.SelectedValue);
        if (search == 1)
        {

            Fillonco();
        }
        if (search == 2)
        {

            dsOnco = onco.getListedoncoforName(sfCode, txtsearch.Text);
            if (dsOnco.Tables[0].Rows.Count > 0)
            {
                dlAlpha.Visible = true;
                grdONCO.Visible = true;
                grdONCO.DataSource = dsOnco;
                grdONCO.DataBind();
            }
            else
            {
                grdONCO.DataSource = dsOnco;
                grdONCO.DataBind();
                dlAlpha.Visible = false;
            }

        }
        if (search == 3)
        {

            dsOnco = onco.getListedoncoforTerr(sfCode, ddSrc2.SelectedValue);
            if (dsOnco.Tables[0].Rows.Count > 0)
            {
                dlAlpha.Visible = true;
                grdONCO.Visible = true;
                grdONCO.DataSource = dsOnco;
                grdONCO.DataBind();
            }
            else
            {
                grdONCO.DataSource = dsOnco;
                grdONCO.DataBind();
                dlAlpha.Visible = false;
            }
        }
    }
}