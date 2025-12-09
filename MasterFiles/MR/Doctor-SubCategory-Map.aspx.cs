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
using DBase_EReport;

public partial class MasterFiles_MR_Doctor_SubCategory_Map : System.Web.UI.Page
{
    DataSet dsListedDR = null;
    string sf_code = string.Empty;
    string div_code = string.Empty;
    DataSet dsDocSubCat = null;
    bool bsrch = false;
    DataSet dsCatgType = null;
    string Listed_DR_Code = string.Empty;
    string doctype = string.Empty;
    string chkCampaign = string.Empty;
    string Doc_SubCatCode = string.Empty;
    DataSet dsDR = null;
    DataSet dsTerritory = null;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    DataSet dsDoc = null;
    string sCmd = string.Empty;
    int iReturn = -1;
    int time;
    int search = 0;
    int iIndex = -1;
    DataSet dsadm = new DataSet();
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        sf_code = Session["sf_code"].ToString();
        if (!Page.IsPostBack)
        {
            // menu1.Title = this.Page.Title;
            // menu1.FindControl("btnBack").Visible = false;

            if (Session["sf_type"].ToString() == "2")
            {
                Session["ff_code"] = "MGR";
                div_code = Session["div_code"].ToString();
                UserControl_MGR_Menu c1 =
               (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;
                // FillMRManagers();
                //FillColor();
                //BindDate();
                //btnDraft.Visible = false;
                FillMRManagers();
            }
            else if (Session["sf_type"].ToString() == "1")
            {
                Session["ff_code"] = "MR";
                div_code = Session["div_code"].ToString();
                UserControl_MR_Menu c1 =
               (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;

                lblFilter.Visible = false;               
                ddlFieldForce.Visible = false;
                //if (div_code == "6" || div_code == "7")
                //{
                //    btnDraft.Visible = false;
                //}
            }
            else if (Session["sf_type"].ToString() == "3")
            {
                Session["ff_code"] = "Admin";
                div_code = Session["div_code"].ToString();
                UserControl_MenuUserControl c1 =
                (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(c1);
                // c1.FindControl("btnBack").Visible = false;
                FillMRManagers();

            }

            AdminSetup adm = new AdminSetup();
            
            dsadm = adm.get_camp_lock(sf_code, div_code);
            if (dsadm.Tables[0].Rows.Count > 0)
            {
                if (dsadm.Tables[0].Rows[0].ItemArray.GetValue(0).ToString() == "0")
                {
                    FillDoc();
                    FillCampaign();
                    getWorkName();
                }
                else if (dsadm.Tables[0].Rows[0].ItemArray.GetValue(0).ToString() == "1")
                {
                    btnDraft.Visible = false;
                    btnSave.Visible = false;
                    btnSubmit.Visible = false;
                    lbllock.Visible = true;
                    ddlSrch.Visible = false;
                    lblType.Visible = false;
                    btnOk.Visible = false;
                }
            }
        }
        else
        {
            if (Session["sf_type"].ToString() == "2")
            {
                Session["ff_code"] = "MGR";
                div_code = Session["div_code"].ToString();
                UserControl_MGR_Menu c1 =
               (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;
            }
            else if (Session["sf_type"].ToString() == "1")
            {
                Session["ff_code"] = "MR";
                div_code = Session["div_code"].ToString();
                UserControl_MR_Menu c1 =
               (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;
            }
            else if (Session["sf_type"].ToString() == "3")
            {
                Session["ff_code"] = "Admin";
                div_code = Session["div_code"].ToString();
                UserControl_MenuUserControl c1 =
                (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                //  c1.FindControl("btnBack").Visible = false;
            }
        }
        if(div_code == "6" || div_code == "7")
        {
            btnSubmit.Visible = false;
            btnSave.Visible = false;
        }
        else
        {
            btnSubmit.Visible = true;
            btnSave.Visible = true;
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
        ListedDR LstDoc = new ListedDR();

        string FF_Code = string.Empty;
        if (Session["sf_type"].ToString() == "2")
        {
            FF_Code = ddlFieldForce.SelectedValue.ToString();
        }
        else if (Session["sf_type"].ToString() == "1")
        {
            FF_Code = Session["sf_code"].ToString();
        }
        dtGrid = LstDoc.getListedDoctorList_DataTable_camp(FF_Code);

        return dtGrid;
    }
    protected void grdDoctor_Sorting(object sender, GridViewSortEventArgs e)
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
        grdDoctor.DataSource = sortedView;
        grdDoctor.DataBind();
    }

    private void GetCampaign()
    {
        foreach (GridViewRow row in grdDoctor.Rows)
        {
            GridView grdCampaign = row.FindControl("grdCampaign") as GridView;
            foreach (GridViewRow grid in grdCampaign.Rows)
            {
                CheckBox chk = (CheckBox)grid.FindControl("chkCatName");
                Label hf = (Label)grid.FindControl("cbSubCat");

                if (chk.Checked == false)
                {
                    //sChkSalesforce = sChkSalesforce + hf.Value + ",";
                    chk.Checked = false;
                    chk.Style.Add("color", "Black");

                }



            }
        }
    }
    private void FillCampaign()
    {
        foreach (GridViewRow row in grdDoctor.Rows)
        {
            Label lblcode = (Label)row.FindControl("lblDrcode");
            GridView grdCampaign = row.FindControl("grdCampaign") as GridView;
            string str_CateCode = "";
            ListedDR LstDoc = new ListedDR();
            dsListedDR = LstDoc.get_Camp(lblcode.Text, div_code);
            if (dsListedDR.Tables[0].Rows.Count > 0)
            {
                str_CateCode = dsListedDR.Tables[0].Rows[0].ItemArray.GetValue(2).ToString();
            }

            foreach (GridViewRow grid in grdCampaign.Rows)
            {
                Label SubCatCode = (Label)grid.FindControl("cbSubCat");

                //ListedDR LstDoc = new ListedDR();
                //dsListedDR = LstDoc.get_Camp(lblcode.Text);
                //if (dsListedDR.Tables[0].Rows.Count > 0)
                //{
                //    SubCatCode.Text = dsDocSubCat.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                //}

                string[] Salesforce;
                if (str_CateCode != "")
                {
                    iIndex = -1;
                    Salesforce = str_CateCode.Split(',');
                    foreach (string sf in Salesforce)
                    {

                        CheckBox chk = (CheckBox)grid.FindControl("chkCatName");
                        Label hf = (Label)grid.FindControl("cbSubCat");

                        if (sf == hf.Text)
                        {
                            //sChkSalesforce = sChkSalesforce + hf.Value + ",";
                            chk.Checked = true;
                            chk.Attributes.Add("style", "Color: Red; font-weight:Bold; ");


                        }



                    }
                }

            }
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


    private void FillDoc()
    {
        string FF_Code = string.Empty;
        if (Session["sf_type"].ToString() == "2")
        {
            FF_Code = ddlFieldForce.SelectedValue.ToString();
        }
        else if (Session["sf_type"].ToString() == "1")
        {
            FF_Code = Session["sf_code"].ToString();
        }
        else if (Session["sf_type"].ToString() == "3")
        {
            FF_Code = ddlFieldForce.SelectedValue.ToString();
        }
        ListedDR LstDoc = new ListedDR();
        dsListedDR = LstDoc.getListedDr_Camp(FF_Code, div_code);
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {

            grdDoctor.Visible = true;
            grdDoctor.DataSource = dsListedDR;
            grdDoctor.DataBind();

        }
        else
        {
            grdDoctor.DataSource = dsListedDR;
            grdDoctor.DataBind();

        }
        foreach (DataRow drFF in dsListedDR.Tables[0].Rows)
        {
            foreach (GridViewRow grid_row in grdDoctor.Rows)
            {
                Label lblDrName = (Label)grid_row.FindControl("lblDrName");
                Label lblDrcode = (Label)grid_row.FindControl("lblDrcode");
                //HiddenField hdnExst_Rcrd = (HiddenField)grid_row.FindControl("hdnExistRcrd");
                if (drFF["ListedDrCode"].ToString() == lblDrcode.Text)
                {
                    if (drFF["Doc_SubCatName"].ToString().Length > 0)
                    {
                        lblDrName.ForeColor = System.Drawing.Color.White;
                        lblDrName.BackColor = System.Drawing.Color.BlueViolet;
                        // hdnExst_Rcrd.Value = "1";
                    }
                }
            }
        }
    }
    protected void ddlSrc2_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void ddlSrch_SelectedIndexChanged(object sender, EventArgs e)
    {
        search = Convert.ToInt32(ddlSrch.SelectedValue);
        if (search == 7)
        {
            txtsearch.Visible = true;

            ddlSrc2.Visible = false;
        }
        else
        {
            txtsearch.Visible = false;
            ddlSrc2.Visible = true;

        }

        if (search == 1)
        {
            ddlSrc2.Visible = false;
        }
        if (search == 2)
        {
            FillSpl();
        }
        if (search == 3)
        {
            FillCat();
        }
        if (search == 4)
        {
            FillQual();
        }
        if (search == 5)
        {
            FillCls();
        }
        if (search == 6)
        {
            FillTerr();
        }

    }
    private void FillCat()
    {
        ListedDR lstDR = new ListedDR();

        string FF_Code = string.Empty;
        if (Session["sf_type"].ToString() == "2")
        {
            FF_Code = ddlFieldForce.SelectedValue.ToString();
        }
        else if (Session["sf_type"].ToString() == "1")
        {
            FF_Code = Session["sf_code"].ToString();
        }
        else if (Session["sf_type"].ToString() == "3")
        {
            FF_Code = ddlFieldForce.SelectedValue.ToString();
        }
        dsDR = lstDR.FetchCategory(FF_Code);
        if (dsDR.Tables[0].Rows.Count > 0)
        {
            ddlSrc2.DataTextField = "Doc_Cat_Name";
            ddlSrc2.DataValueField = "Doc_Cat_Code";
            ddlSrc2.DataSource = dsDR;
            ddlSrc2.DataBind();
        }

    }
    private void FillSpl()
    {
        ListedDR lstDR = new ListedDR();

        string FF_Code = string.Empty;
        if (Session["sf_type"].ToString() == "2")
        {
            FF_Code = ddlFieldForce.SelectedValue.ToString();
        }
        else if (Session["sf_type"].ToString() == "1")
        {
            FF_Code = Session["sf_code"].ToString();
        }
        else if (Session["sf_type"].ToString() == "3")
        {
            FF_Code = ddlFieldForce.SelectedValue.ToString();
        }
        dsDR = lstDR.FetchSpeciality(FF_Code);
        if (dsDR.Tables[0].Rows.Count > 0)
        {
            ddlSrc2.DataTextField = "Doc_Special_Name";
            ddlSrc2.DataValueField = "Doc_Special_Code";
            ddlSrc2.DataSource = dsDR;
            ddlSrc2.DataBind();
        }

    }
    private void FillQual()
    {
        ListedDR lstDR = new ListedDR();

        string FF_Code = string.Empty;
        if (Session["sf_type"].ToString() == "2")
        {
            FF_Code = ddlFieldForce.SelectedValue.ToString();
        }
        else if (Session["sf_type"].ToString() == "1")
        {
            FF_Code = Session["sf_code"].ToString();
        }
        else if (Session["sf_type"].ToString() == "3")
        {
            FF_Code = ddlFieldForce.SelectedValue.ToString();
        }
        dsDR = lstDR.FetchQualification(FF_Code);
        if (dsDR.Tables[0].Rows.Count > 0)
        {
            ddlSrc2.DataTextField = "Doc_QuaName";
            ddlSrc2.DataValueField = "Doc_QuaCode";
            ddlSrc2.DataSource = dsDR;
            ddlSrc2.DataBind();
        }

    }
    private void FillCls()
    {
        string FF_Code = string.Empty;
        if (Session["sf_type"].ToString() == "2")
        {
            FF_Code = ddlFieldForce.SelectedValue.ToString();
        }
        else if (Session["sf_type"].ToString() == "1")
        {
            FF_Code = Session["sf_code"].ToString();
        }
        else if (Session["sf_type"].ToString() == "3")
        {
            FF_Code = ddlFieldForce.SelectedValue.ToString();
        }

        ListedDR lstDR = new ListedDR();
        dsDR = lstDR.FetchClass(FF_Code);
        if (dsDR.Tables[0].Rows.Count > 0)
        {
            ddlSrc2.DataTextField = "Doc_ClsName";
            ddlSrc2.DataValueField = "Doc_ClsCode";
            ddlSrc2.DataSource = dsDR;
            ddlSrc2.DataBind();
        }

    }
    private void FillTerr()
    {
        string FF_Code = string.Empty;
        if (Session["sf_type"].ToString() == "2")
        {
            FF_Code = ddlFieldForce.SelectedValue.ToString();
        }
        else if (Session["sf_type"].ToString() == "1")
        {
            FF_Code = Session["sf_code"].ToString();
        }
        else if (Session["sf_type"].ToString() == "3")
        {
            FF_Code = ddlFieldForce.SelectedValue.ToString();
        }
        ListedDR lstDR = new ListedDR();
        dsDR = lstDR.FetchTerritory(FF_Code);
        if (dsDR.Tables[0].Rows.Count > 0)
        {
            ddlSrc2.DataTextField = "Territory_Name";
            ddlSrc2.DataValueField = "Territory_Code";
            ddlSrc2.DataSource = dsDR;
            ddlSrc2.DataBind();
        }

    }


    protected void btnOk_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        ListedDR LstDoc = new ListedDR();
        search = Convert.ToInt32(ddlSrch.SelectedValue);
        if(div_code == "6" || div_code == "7")
        {
            btnSave.Visible = false;
        }
        else
        {
            btnSave.Visible = true;
        }
      

        string FF_Code = string.Empty;
        if (Session["sf_type"].ToString() == "2")
        {
            FF_Code = ddlFieldForce.SelectedValue.ToString();
        }
        else if (Session["sf_type"].ToString() == "1")
        {
            FF_Code = Session["sf_code"].ToString();
        }
        else if (Session["sf_type"].ToString() == "3")
        {
            FF_Code = ddlFieldForce.SelectedValue.ToString();
        }

        if (search == 1)
        {

            FillDoc();
        }
        if (search == 2)
        {
            dsDoc = LstDoc.getListedDrforSpl_Camp(FF_Code, ddlSrc2.SelectedValue);
            if (dsDoc.Tables[0].Rows.Count > 0)
            {
                grdDoctor.Visible = true;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
            else
            {
                btnSave.Visible = false;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
        }
        if (search == 3)
        {

            dsDoc = LstDoc.getListedDrforCat_Camp(FF_Code, ddlSrc2.SelectedValue);
            if (dsDoc.Tables[0].Rows.Count > 0)
            {
                grdDoctor.Visible = true;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
            else
            {
                btnSave.Visible = false;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
        }
        if (search == 4)
        {
            dsDoc = LstDoc.getListedDrforQual_Camp(FF_Code, ddlSrc2.SelectedValue);
            if (dsDoc.Tables[0].Rows.Count > 0)
            {
                grdDoctor.Visible = true;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
            else
            {
                btnSave.Visible = false;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
        }
        if (search == 5)
        {
            dsDoc = LstDoc.getListedDrforClass_Camp(FF_Code, ddlSrc2.SelectedValue);
            if (dsDoc.Tables[0].Rows.Count > 0)
            {
                grdDoctor.Visible = true;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
            else
            {
                btnSave.Visible = false;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
        }
        if (search == 6)
        {

            dsDoc = LstDoc.getListedDrforTerr_Camp(FF_Code, ddlSrc2.SelectedValue);
            if (dsDoc.Tables[0].Rows.Count > 0)
            {
                grdDoctor.Visible = true;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
            else
            {
                btnSave.Visible = false;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
        }
        if (search == 7)
        {

            dsDoc = LstDoc.getListedDrforName_Camp(FF_Code, txtsearch.Text);
            if (dsDoc.Tables[0].Rows.Count > 0)
            {
                grdDoctor.Visible = true;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
            else
            {
                btnSave.Visible = false;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }

        }
        FillCampaign();
    }
    protected void grdCampaign_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            e.Row.Attributes.Add("checked", Page.ClientScript.GetPostBackEventReference(sender as GridView, "Select$" + e.Row.RowIndex.ToString()));
        }

    }
    private void getWorkName()
    {
        Territory terr = new Territory();
        dsTerritory = terr.getWorkAreaName(div_code);
        if (dsTerritory.Tables[0].Rows.Count > 0)
        {
            string str = "Doctor " + dsTerritory.Tables[0].Rows[0]["wrk_area_Name"];
            ddlSrch.Items.Add(new ListItem(str, "6"));
        }
    }
    protected void OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            //e.Row.Attributes.Add("onclick", Page.ClientScript.GetPostBackEventReference(sender as GridView,"Select$" + e.Row.RowIndex.ToString()));

            GridView GCamp = (GridView)e.Row.FindControl("grdCampaign");

            Doctor dv = new Doctor();
            dsDocSubCat = dv.getDocSubCat(div_code);
            if (dsDocSubCat.Tables[0].Rows.Count > 0)
            {
                GCamp.Visible = true;
                GCamp.DataSource = dsDocSubCat;
                GCamp.DataBind();
            }
            else
            {
                GCamp.DataSource = dsDocSubCat;
                GCamp.DataBind();
            }

        }

        //else
        //{
        //    GCamp.DataSource = dsDocSubCat;
        //    GCamp.DataBind();
        //}
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DropDownList ddlType = (DropDownList)e.Row.FindControl("ddlType");
            if (ddlType != null)
            {
                DataRowView row = (DataRowView)e.Row.DataItem;
                ddlType.SelectedIndex = ddlType.Items.IndexOf(ddlType.Items.FindByText(row["Doc_Type"].ToString()));
            }
        }
        if (e.Row.RowType == DataControlRowType.Header)
        {
            Territory terr = new Territory();
            DataSet dsTerritory = new DataSet();
            dsTerritory = terr.getWorkAreaName(div_code);
            if (dsTerritory.Tables[0].Rows.Count > 0)
            {
                e.Row.Cells[7].Text = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();

            }
        }

    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        btnSubmit_Click(sender, e);
    }
    protected void chkCatName_OnCheckedChanged(object sender, EventArgs e)
    {
        string CampaignName = string.Empty;
        foreach (GridViewRow row in grdDoctor.Rows)
        {
            Label lblcode = (Label)row.FindControl("lblDrcode");
            Label lblCatName = (Label)row.FindControl("Doc_SubCatName");

            chkCampaign = "";
            CampaignName = "";
            GridView grdCampaign = row.FindControl("grdCampaign") as GridView;
            foreach (GridViewRow grid in grdCampaign.Rows)
            {

                CheckBox chk = (CheckBox)grid.FindControl("chkCatName");
                Label hf = (Label)grid.FindControl("cbSubCat");

                if (chk.Checked)
                {
                    // str = lblcode.Text;
                    //chkCampaign = chkCampaign + chk.Text + ",";

                    chkCampaign = chkCampaign + hf.Text + ",";
                    CampaignName = CampaignName + chk.Text + ",";
                }

            }
            lblCatName.Text = CampaignName;


        }
    }
    protected void Show_Hide_OrdersGrid(object sender, EventArgs e)
    {
        ImageButton imgShowHide = (sender as ImageButton);
        GridViewRow row = (imgShowHide.NamingContainer as GridViewRow);
        if (imgShowHide.CommandArgument == "Show")
        {
            row.FindControl("pnlOrders").Visible = true;
            imgShowHide.CommandArgument = "Hide";
            imgShowHide.ImageUrl = "~/images/minus.png";
            row.Focus();
        }
        else
        {
            row.FindControl("pnlOrders").Visible = false;
            imgShowHide.CommandArgument = "Show";
            imgShowHide.ImageUrl = "~/images/plus.png";

        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        string FF_Code = string.Empty;
        if (Session["sf_type"].ToString() == "2")
        {
            FF_Code = ddlFieldForce.SelectedValue.ToString();
        }
        else if (Session["sf_type"].ToString() == "1")
        {
            FF_Code = Session["sf_code"].ToString();
        }
        else if (Session["sf_type"].ToString() == "3")
        {
            FF_Code = ddlFieldForce.SelectedValue.ToString();
        }

        System.Threading.Thread.Sleep(time);
        foreach (GridViewRow row in grdDoctor.Rows)
        {
            Label lblcode = (Label)row.FindControl("lblDrcode");
            if (lblcode.Text != "-1")
            {
                //HiddenField hdnExst_Rcrd = (HiddenField)row.FindControl("hdnExistRcrd");
                Label lblSCat = (Label)row.FindControl("Doc_SubCatName");
                chkCampaign = "";
                string chkCamp = "";
                GridView grdCampaign = row.FindControl("grdCampaign") as GridView;
                foreach (GridViewRow grid in grdCampaign.Rows)
                {
                    CheckBox chk = (CheckBox)grid.FindControl("chkCatName");
                    Label hf = (Label)grid.FindControl("cbSubCat");
                    if (chk.Checked)
                    {
                        chkCampaign = chkCampaign + hf.Text + ",";
                    }

                }
                if (chkCampaign != "")
                {
                    chkCamp = chkCampaign;
                }
                else
                {
                    chkCamp = "";
                }
                //if (chkCampaign != "")
                //{
                ListedDR lst = new ListedDR();
                int iReturn = lst.Map_Campaign(chkCampaign, lblcode.Text, div_code, FF_Code);
                if (iReturn > 0)
                {
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Mapped Successfully');window.location='Doctor-SubCategory-Map.aspx'</script>");
                    //FillDoc();
                    //FillCampaign();
                }
                // }
            }
        }
      //  FillDoc();
      //  FillCampaign();
        AdminSetup adm2 = new AdminSetup();
        int iReturn2 = adm2.Campaign_Lock(FF_Code, div_code, "1");
    }

    protected void btnDraft_Click(object sender, EventArgs e)
    {

        string FF_Code = string.Empty;
        if (Session["sf_type"].ToString() == "2")
        {
            FF_Code = ddlFieldForce.SelectedValue.ToString();
        }
        else if (Session["sf_type"].ToString() == "1")
        {
            FF_Code = Session["sf_code"].ToString();
        }
        System.Threading.Thread.Sleep(time);
        foreach (GridViewRow row in grdDoctor.Rows)
        {
            Label lblcode = (Label)row.FindControl("lblDrcode");
            if (lblcode.Text != "-1")
            {
                //HiddenField hdnExst_Rcrd = (HiddenField)row.FindControl("hdnExistRcrd");
                Label lblSCat = (Label)row.FindControl("Doc_SubCatName");
                chkCampaign = "";
                string chkCamp = "";
                GridView grdCampaign = row.FindControl("grdCampaign") as GridView;
                foreach (GridViewRow grid in grdCampaign.Rows)
                {
                    CheckBox chk = (CheckBox)grid.FindControl("chkCatName");
                    Label hf = (Label)grid.FindControl("cbSubCat");
                    if (chk.Checked)
                    {
                        chkCampaign = chkCampaign + hf.Text + ",";
                    }

                }
                if (chkCampaign != "")
                {
                    chkCamp = chkCampaign;
                }
                else
                {
                    chkCamp = "";
                }
                //if (chkCampaign != "")
                //{
                ListedDR lst = new ListedDR();
                AdminSetup adm = new AdminSetup();
                int iReturn = lst.Map_Campaign(chkCampaign, lblcode.Text, div_code, FF_Code);

                if (iReturn > 0)
                {
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Mapped Successfully');</script>");
                    //FillDoc();
                    //FillCampaign();
                }
                // }
            }

        }
        AdminSetup adm2 = new AdminSetup();
        int iReturn2 = adm2.Campaign_Lock(FF_Code, div_code, "0");
        FillDoc();
        FillCampaign();

    }


    private void FillMRManagers()
    {
        SalesForce sf = new SalesForce();
        // Added by Sridevi - to Check for Audit Manager

        DataSet dsmgrsf = new DataSet();
        SalesForce ds = new SalesForce();
        DataSet dsSalesforce = null;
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
        //SalesForce sf = new SalesForce();
        ////ddlFFType.Visible = false;
        ////ddlAlpha.Visible = false;
        //DataSet dsmgrsf = new DataSet();
        //SalesForce ds = new SalesForce();

        //// Check if the manager has a team
        //DataSet DsAudit = ds.SF_Hierarchy(div_code, sf_code);
        //if (DsAudit.Tables[0].Rows.Count > 0)
        //{
        //    dsSalesForce = sf.UserList_getMR(div_code, sf_code);
        //}
        //else
        //{
        //    // Fetch Managers Audit Team
        //    DataTable dt = ds.getAuditManagerTeam_GetMR(div_code, sf_code, 0);
        //    dsmgrsf.Tables.Add(dt);
        //    dsSalesForce = dsmgrsf;
        //}



        // DB_EReporting db = new DB_EReporting();
        // string strQry = "";
        // strQry = "select sf_code,sf_name from mas_salesforce where  Reporting_To_SF='" + sf_code + "' and sf_code like '%MR%' ";   // It's Shows Line Manager's MR Only

        //DataSet dsSalesForce = db.Exec_DataSet(strQry);

        // if (dsSalesForce.Tables[0].Rows.Count > 0)
        // {
        //     ddlFieldForce.DataTextField = "sf_name";
        //     ddlFieldForce.DataValueField = "sf_code";
        //     ddlFieldForce.DataSource = dsSalesForce;
        //     ddlFieldForce.DataBind();

        //     //ddlSF.DataTextField = "Desig_Color";
        //     //ddlSF.DataValueField = "sf_code";
        //     //ddlSF.DataSource = dsSalesForce;
        //     //ddlSF.DataBind();
        // }
        //FillColor();
    }


    


}