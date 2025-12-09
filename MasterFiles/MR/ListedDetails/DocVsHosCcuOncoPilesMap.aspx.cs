using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using DBase_EReport;

public partial class MasterFiles_MR_ListedDetails_DocVsHosCcuOncoPilesMap : System.Web.UI.Page
{
    #region "Declaration"
    DataSet dsHos = new DataSet();
    DataSet dsCcu = new DataSet();
    DataSet dsOnco = new DataSet();
    DataSet dsPiles = new DataSet();
    DataSet dsComdata = new DataSet(); 
    DataSet dsTerritory = null;
    string div_code = string.Empty;
    string Doc_Code = string.Empty;
    string Terr_Code = string.Empty;
    string sf_code = string.Empty;
    string sfCode = string.Empty;
    int i;
    int iReturn = -1;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    int time;
    Listedetails lstd = new Listedetails();
    DB_EReporting db_ER = new DB_EReporting();
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        //sf_code = Session["sf_code"].ToString();
        div_code = Session["div_code"].ToString();
        sf_code = Session["sf_code"].ToString();
        if (!Page.IsPostBack)
        {
            Session["backurl"] = "DocVsHosCcuOncoPilesMap.aspx";
            //menu1.Title = this.Page.Title;
            ServerStartTime = DateTime.Now;
            base.OnPreInit(e);
            //getWorkName();
            getddlSF_Code();
            if (Session["sf_type"].ToString() == "1")
            {
                ddlSFCode_OnSelectedIndexChanged(null, null);
            }
        }
        if (Session["sf_type"].ToString() == "1")
        {
            UserControl_MR_Menu c1 =
                (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
            Divid.Controls.Add(c1);
            c1.FindControl("btnBack").Visible = false;
            c1.Title = this.Page.Title;

            
            //ddlFieldForce.SelectedValue = Session["sf_code"].ToString();
            // ddlFieldForce.Enabled = false;
        }
        else if (Session["sf_type"].ToString() == "2")
        {
            UserControl_MGR_Menu c1 =
            (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
            Divid.Controls.Add(c1);
            c1.FindControl("btnBack").Visible = false;
            c1.Title = this.Page.Title;
            Session["backurl"] = "DocVsHosCcuOncoPilesMap.aspx";

            // Fill_MGR_Rpt();
        }
        else
        {
            if (Session["div_code"] != null)
            {
                UserControl_MenuUserControl c1 =
            (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(c1);
                //c1.FindControl("btnBack").Visible = true;
                c1.Title = this.Page.Title;
            }
            else if (Session["div_code"] == null)
            {
                UserControl_pnlMenu c1 =
            (UserControl_pnlMenu)LoadControl("~/UserControl/pnlMenu.ascx");
                Divid.Controls.Add(c1);
                //c1.FindControl("btnBack").Visible = true;
                c1.Title = this.Page.Title;
            }
        }
    }
    private void getWorkName()
    {
        Territory terr = new Territory();
        dsTerritory = terr.getWorkAreaName(div_code);
        if (dsTerritory.Tables[0].Rows.Count > 0)
        {
            //grdCCU.Columns[5].HeaderText = "Speciality";
            //CblCcuCode.Items.Add(new ListItem("Speciality", "Hos_Code", true));
            //grdCCU.Columns[6].HeaderText = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();
            //CblCcuCode.Items.Add(new ListItem(" " + dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString(), "CCU_Code", true));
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
    protected void grdCCU_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            Territory terr = new Territory();
            DataSet dsTerritory = new DataSet();
            dsTerritory = terr.getWorkAreaName(div_code);
            if (dsTerritory.Tables[0].Rows.Count > 0)
            {
                //e.Row.Cells[5].Text = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();
                //  CblCcuCode.Items.Add(new ListItem(dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString(), "CCU_Code", true));
            }
        }
    }    
    private void FillDetails()
    {
        grdCCU.DataSource = null;
        grdCCU.DataBind();
        btnSave.Visible = false;
        btnUpdate.Visible = false;
        if(ddlterr.SelectedValue.ToString() == "0" || ddlterr.SelectedValue.ToString() == "")
        {
            lbl_dsp.Text = "Select the Territory Name";
        }
        if (ddlSFCode.SelectedValue.ToString()!="0" && ddlterr.SelectedValue.ToString() != "0" && ddlSFCode.SelectedValue.ToString() != "" && ddlterr.SelectedValue.ToString() != "")
        { 
            dsComdata = lstd.getLstDetails(ddlSFCode.SelectedValue, ddlterr.SelectedValue);

            if (dsComdata.Tables[0].Rows.Count > 0)
            {
                lbl_dsp.Text = "";
                //btnSave.Visible = true;
                //btnUpdate.Visible = true;
                btnSave.Visible = true;
                btnUpdate.Visible = true;
                grdCCU.Visible = true;
                grdCCU.DataSource = dsComdata;
                grdCCU.DataBind();

                foreach (GridViewRow gridRow in grdCCU.Rows)
                {
                    DropDownList ddlhos = (DropDownList)gridRow.Cells[5].FindControl("Hos_Code");
                    DropDownList ddlccu = (DropDownList)gridRow.Cells[6].FindControl("CCU_Code");
                    DropDownList ddlonco = (DropDownList)gridRow.Cells[7].FindControl("ONCO_Code");
                    DropDownList ddlpiles = (DropDownList)gridRow.Cells[8].FindControl("Piles_Clinic_Code");

                    Label lblDoc_Code = (Label)gridRow.Cells[1].FindControl("Doctor_Code");
                    Doc_Code = lblDoc_Code.Text.ToString();

                    HiddenField hhos = (HiddenField)gridRow.Cells[1].FindControl("hhos");
                    string hhos1 = hhos.Value.ToString();

                    HiddenField hccu = (HiddenField)gridRow.Cells[1].FindControl("hccu");
                    string hccu1 = hccu.Value.ToString();

                    HiddenField honco = (HiddenField)gridRow.Cells[1].FindControl("honco");
                    string honco1 = honco.Value.ToString();

                    HiddenField hpiles = (HiddenField)gridRow.Cells[1].FindControl("hpiles");
                    string hpiles1 = hpiles.Value.ToString();

                    ddlhos.SelectedValue = hhos1.ToString();
                    ddlccu.SelectedValue = hccu1.ToString();
                    ddlonco.SelectedValue = honco1.ToString();
                    ddlpiles.SelectedValue = hpiles1.ToString();

                    //DataSet dsTerr = lstd.getTerritory_CCU(Doc_Code, sf_code);
                    //if (dsTerr.Tables[0].Rows.Count > 0)
                    //{
                    //   ddlhos.SelectedValue = dsTerr.Tables[0].Rows[0].ItemArray.GetValue(1).ToString();
                    //    ddlccu.SelectedValue = dsTerr.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                    //    ddlonco.SelectedValue = dsTerr.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                    //   ddlpiles.SelectedValue = dsTerr.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                    //}
                }
            }
            else
            {
                btnSave.Visible = false;
                btnUpdate.Visible = false;
                grdCCU.DataSource = dsComdata;
                grdCCU.DataBind();
            }
        }
    }
    protected DataSet FillTerritory()
    {
        ListedDR lstDR = new ListedDR();
        dsCcu = lstDR.FetchTerritory(ddlSFCode.SelectedValue);
        return dsCcu;
    }
    protected DataSet FillHos()
    {
        return dsHos;
    }
    protected DataSet FillCcu()
    {
        return dsCcu;
    }
    protected DataSet FillOnco()
    {
        return dsOnco;
    }
    protected DataSet FillPiles()
    {
        return dsPiles;
    }
    protected void getDetails()
    {
        dsHos = lstd.FetchHospital(ddlSFCode.SelectedValue, ddlterr.SelectedValue, div_code, "");
        dsCcu = lstd.FetchCcu(ddlSFCode.SelectedValue, ddlterr.SelectedValue, div_code, "");
        dsOnco = lstd.FetchOnco(ddlSFCode.SelectedValue, ddlterr.SelectedValue, div_code, "");
        dsPiles = lstd.FetchPilesClinic(ddlSFCode.SelectedValue, ddlterr.SelectedValue, div_code, "");
    }
    protected void btnOk_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        //btnSave.Visible = true;
        tblDoctor.Visible = true;
        FillDetails();
    }
    protected void btnClr_Click(object sender, EventArgs e)
    {
        btnSave.Visible = false;
        btnUpdate.Visible = false;
        grdCCU.DataSource = null;
        grdCCU.DataBind();
        tblDoctor.Visible = false;
    }
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        string cntrl = string.Empty;
        string prod_code = string.Empty;
        string strTextBox = string.Empty;

        string hoscde = "";
        string ccucde = "";
        string oncocde = "";
        string pilescliniccde = "";

        //iReturn = lstd.BulkEdit_Map_DHCOP_Del(ddlSFCode.SelectedValue, div_code, ddlterr.SelectedValue);

        foreach (GridViewRow gridRow in grdCCU.Rows)
        {
            DropDownList sDDL = (DropDownList)gridRow.Cells[5].FindControl("Hos_Code");
            hoscde = sDDL.SelectedValue.ToString();
            sDDL = (DropDownList)gridRow.Cells[6].FindControl("CCU_Code");
            ccucde = sDDL.SelectedValue.ToString();
            sDDL = (DropDownList)gridRow.Cells[7].FindControl("ONCO_Code");
            oncocde = sDDL.SelectedValue.ToString();
            sDDL = (DropDownList)gridRow.Cells[8].FindControl("Piles_Clinic_Code");
            pilescliniccde = sDDL.SelectedValue.ToString();
            Label lblDoc_Code = (Label)gridRow.Cells[1].FindControl("Doctor_Code");
            Doc_Code = lblDoc_Code.Text.ToString();
            if (hoscde.ToString() == "") { hoscde = "0"; }
            if (ccucde.ToString() == "") { ccucde = "0"; }
            if (oncocde.ToString() == "") { oncocde = "0"; }
            if (pilescliniccde.ToString() == "") { pilescliniccde = "0"; }
            if (Doc_Code.ToString() == "") { Doc_Code = "0"; }
            iReturn = lstd.BulkEdit_Map_DHCOP(ddlSFCode.SelectedValue,div_code, hoscde, ccucde, oncocde, pilescliniccde, Doc_Code);
            //if (strTextBox.Trim().Length > 0)
            //{
            //    //strTextBox = strTextBox.Substring(0, strTextBox.Length - 1);
            //    strTextBox = strTextBox + " LastUpdt_Date = getdate() ";
            //    Listedetails ccu = new Listedetails();
            //    //iReturn = ccu.BulkEdit(strTextBox, Doc_Code);
            //    strTextBox = "";
            //}
        }
        if (iReturn > 0)
        {
            //menu1.Status = "ccu detail(s) have been updated Successfully";
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Updated Successfully');</script>");
            ddlSFCode.SelectedValue = "";
            ddlSFCode_OnSelectedIndexChanged(null, null);
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        btnUpdate_Click(sender, e);
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        try
        {
            Server.Transfer("DocVsHosCcuOncoPilesMap.aspx");
        }
        catch (Exception ex)
        {

        }
    }
    protected void buttonBack_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        Response.Redirect("DocVsHosCcuOncoPilesMap.aspx");
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        try
        {
            System.Threading.Thread.Sleep(time);
            tblDoctor.Visible = true;
            getDetails();
            FillDetails();
        }
        catch (Exception ex)
        {

        }
    }
    private void getddlSF_Code()
    {
        ////Territory terr = new Territory();
        ////dsTerritory = terr.getSFCode(div_code);
        //AdminSetup adm = new AdminSetup();
        //dsTerritory = adm.getMR_MGR_New(sf_code, div_code);
        //if (dsTerritory.Tables[0].Rows.Count > 0)
        //{
        //    ddlSFCode.DataTextField = "Sf_Name";
        //    ddlSFCode.DataValueField = "Sf_Code";
        //    ddlSFCode.DataSource = dsTerritory;
        //    ddlSFCode.DataBind();

        //    {
        //        ddlSFCode.SelectedIndex = 1;
        //        sfCode = ddlSFCode.SelectedValue.ToString();
        //        Session["sf_code_Temp"] = sfCode;
        //    }
        //}
        string str1 = "";
        string div = div_code.ToString() + ",";
        str1 = "select '' Sf_Code,'---select---' sf_desig_hq union select sf_code,sf_desig_hq from fn_Sf_Det('" + div + "', '" + sf_code + "') where sf_type=1";
        dsTerritory = db_ER.Exec_DataSet(str1);
        ddlSFCode.DataValueField = "Sf_Code";
        ddlSFCode.DataTextField = "sf_desig_hq";
        ddlSFCode.DataSource = dsTerritory;
        ddlSFCode.DataBind();
    }
    protected void ddlSFCode_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        ListedDR lstDR = new ListedDR();
        dsComdata = lstDR.FetchTerritory(ddlSFCode.SelectedValue);
        ddlterr.DataTextField = "Territory_Name";
        ddlterr.DataValueField = "Territory_Code";
        ddlterr.DataSource = dsComdata;
        ddlterr.DataBind();
        FillDetails();
    }
}