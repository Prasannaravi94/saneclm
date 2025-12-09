using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;

public partial class MasterFiles_MR_ListedDetails_CCU_DeActivate : System.Web.UI.Page
{
    #region "Declaration"
    DataSet dsCcu = null;
    DataSet dsCCU = null;
    string div_code = string.Empty;
    string sfCode = string.Empty;
    int search = 0;
    string sCmd = string.Empty;
    DataSet dsTerritory = null;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    int time;
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        //sfCode = Session["sf_code"].ToString();
        if (Session["sf_type"].ToString() == "1")
        {
            sfCode = Session["sf_code"].ToString();
            UserControl_MR_Menu Usc_MR =
       (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
            Divid.Controls.Add(Usc_MR);
            Usc_MR.Title = this.Page.Title;
            lblTerrritory.Text = "( " + "<span style='font-weight: bold;color:Maroon;'>For " + Session["sfName"] + " </span>" + " - " +
                              "<span style='font-weight: bold;color:Maroon;'> " + Session["sf_Designation_Short_Name"] + " </span>" + " - " +
                               "<span style='font-weight: bold;color:Maroon;'>  " + Session["sf_HQ"] + "</span>" + " )";
            btnBack.Visible = false;

        }
        else
        {
            sfCode = Session["sf_code"].ToString();
            if (Session["sf_code_Temp"] != null)
            {
                sfCode = Session["sf_code_Temp"].ToString();
            }
            UserControl_MenuUserControl c1 =
          (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
            Divid.Controls.Add(c1);
            c1.Title = this.Page.Title;
            btnBack.Visible = false;
            //menu1.Visible = false;
            Session["backurl"] = "CCUList.aspx";
            lblTerrritory.Text = "( " + "<span style='font-weight: bold;color:#696D6E;'>For " + Session["sfName"] + " </span>" + " - " +
                             "<span style='font-weight: bold;color:#696D6E;'> " + Session["sf_Designation_Short_Name"] + " </span>" + " - " +
                              "<span style='font-weight: bold;color:#696D6E;'>  " + Session["sf_HQ"] + "</span>" + " )";
        }
        if (!Page.IsPostBack)
        {
            FillCcu();
            getWorkName();
            //menu1.Title = this.Page.Title;
            Session["backurl"] = "CCUList.aspx";
            ServerStartTime = DateTime.Now;
            base.OnPreInit(e);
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
    protected void grdCcu_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            Territory terr = new Territory();
            DataSet dsTerritory = new DataSet();
            dsTerritory = terr.getWorkAreaName(div_code);
            if (dsTerritory.Tables[0].Rows.Count > 0)
            {
                //   e.Row .Cells [4].Text =dsTerritory .Tables [0].Rows [0]["wrk_area_Name"].ToString ();
                LinkButton LnkHeaderText = e.Row.Cells[6].Controls[0] as LinkButton;
                LnkHeaderText.Text = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();
            }

        }

    }
    private void FillCcu()
    {
        Listedetails ccu = new Listedetails();
        dsCcu = ccu.getCCU(sfCode);
        if (dsCcu.Tables[0].Rows.Count > 0)
        {
            btnSave.Visible = true;
            grdCCU.Visible = true;
            grdCCU.DataSource = dsCcu;
            grdCCU.DataBind();
        }
        else
        {
            grdCCU.DataSource = dsCcu;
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
    protected void grdCcu_Sorting(object sender, GridViewSortEventArgs e)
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
    protected void btnSave_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        int iReturn = -1;
        foreach (GridViewRow gridRow in grdCCU.Rows)
        {
            CheckBox chkDR = (CheckBox)gridRow.Cells[0].FindControl("chkCcu");
            bool bCheck = chkDR.Checked;
            Label lblCcu_Code = (Label)gridRow.Cells[2].FindControl("lblCcuCode");
            string Ccu_Code = lblCcu_Code.Text.ToString();

            if ((Ccu_Code.Trim().Length > 0) && (bCheck == true))
            {
                // De-Activate CCU                
                Listedetails ccu = new Listedetails();
                iReturn = ccu.DeActivate(Ccu_Code);
            }
            else
            {
                //menu1.Status = "Enter all the values!!";
            }
        }

        if (iReturn != -1)
        {
            //  menu1.Status = "CCU De-Activated Successfully!!";
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('De-Activated Successfully');</script>");
            FillCcu();
        }

    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        try
        {
            Server.Transfer("CCUList.aspx");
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
        Listedetails ch = new Listedetails();
        dsCCU = ch.getTerritory(sfCode);
        if (dsCCU.Tables[0].Rows.Count > 0)
        {
            ddSrc2.DataTextField = "Territory_Name";
            ddSrc2.DataValueField = "Territory_Code";
            ddSrc2.DataSource = dsCCU;
            ddSrc2.DataBind();

        }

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

            dsCCU = ccu.getListedCcuforName(sfCode, txtsearch.Text);
            if (dsCCU.Tables[0].Rows.Count > 0)
            {

                grdCCU.Visible = true;
                grdCCU.DataSource = dsCCU;
                grdCCU.DataBind();
            }
            else
            {
                grdCCU.DataSource = dsCCU;
                grdCCU.DataBind();

            }

        }
        if (search == 3)
        {

            dsCCU = ccu.getListedCcuforTerr(sfCode, ddSrc2.SelectedValue);
            if (dsCCU.Tables[0].Rows.Count > 0)
            {

                grdCCU.Visible = true;
                grdCCU.DataSource = dsCCU;
                grdCCU.DataBind();
            }
            else
            {
                grdCCU.DataSource = dsCCU;
                grdCCU.DataBind();

            }
        }

    }

    protected void Btnsrc_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        Session["GetcmdArgChar"] = string.Empty;
        grdCCU.PageIndex = 0;
        Search();
    }
    protected void ddSrc2_SelectedIndexChanged(object sender, EventArgs e)
    {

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


    protected void buttonBack_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        Response.Redirect("CCUList.aspx");
    }

}