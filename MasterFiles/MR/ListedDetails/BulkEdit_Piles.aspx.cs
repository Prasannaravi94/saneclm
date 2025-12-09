using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;

public partial class MasterFiles_MR_ListedDetails_BulkEdit_Piles : System.Web.UI.Page
{
    #region "Declaration"
    DataSet dsCcu = null;
    DataSet dsTerritory = null;
    string div_code = string.Empty;
    string CCU_Code = string.Empty;
    string Terr_Code = string.Empty;
    string sf_code = string.Empty;
    int i;
    int iReturn = -1;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    int time;
    PilesDetails piles = new PilesDetails();
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        //sf_code = Session["sf_code"].ToString();
        div_code = Session["div_code"].ToString();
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
            btnBack.Visible = false;
        }
        else
        {
            sf_code = Session["sf_code"].ToString();
            if (Session["sf_code_Temp"] != null)
            {
                sf_code = Session["sf_code_Temp"].ToString();
            }
            UserControl_MenuUserControl c1 =
             (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
            Divid.Controls.Add(c1);
            c1.Title = this.Page.Title;
            btnBack.Visible = false;
            //menu1.Visible = false;
            Session["backurl"] = "PilesList.aspx";
            lblTerrritory.Text = "( " + "<span style='font-weight: bold;color:#696D6E;'>For " + Session["sfName"] + " </span>" + " - " +
                              "<span style='font-weight: bold;color:#696D6E;'> " + Session["sf_Designation_Short_Name"] + " </span>" + " - " +
                               "<span style='font-weight: bold;color:#696D6E;'>  " + Session["sf_HQ"] + "</span>" + " )";
        }
        if (!Page.IsPostBack)
        {
            Session["backurl"] = "PilesList.aspx";
            //menu1.Title = this.Page.Title;
            ServerStartTime = DateTime.Now;
            base.OnPreInit(e);
            getWorkName();
        }
    }
    private void getWorkName()
    {
        Territory terr = new Territory();
        dsTerritory = terr.getWorkAreaName(div_code);
        if (dsTerritory.Tables[0].Rows.Count > 0)
        {
            //grdPiles.Columns[5].HeaderText = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();
            //CblCcuCode.Items.Add(new ListItem(" " + dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString(), "Territory_Code", true));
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
                //CblCcuCode.Items.Add(new ListItem(dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString(), "Territory_Code", true));
            }
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover",
        "this.originalcolor=this.style.backgroundColor;" + " this.style.backgroundColor='#FDCB0A';");

            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=this.originalcolor;");

        }
    }    
    private void FillCcu()
    {        
        
        dsCcu = piles.getpilesDetails(sf_code);

        if (dsCcu.Tables[0].Rows.Count > 0)
        {
            btnSave.Visible = true;
            btnUpdate.Visible = true;
            grdPiles.Visible = true;
            grdPiles.DataSource = dsCcu;
            grdPiles.DataBind();

            foreach (GridViewRow gridRow in grdPiles.Rows)
            {
                DropDownList ddlTerr = (DropDownList)gridRow.Cells[5].FindControl("Territory_Code");

                Label lblCCU_Code = (Label)gridRow.Cells[1].FindControl("Piles_Clinic_Sln");
                CCU_Code = lblCCU_Code.Text.ToString();

                DataSet dsTerr = piles.getTerritory_piles(CCU_Code, sf_code);
                if (dsTerr.Tables[0].Rows.Count > 0)
                {
                    ddlTerr.SelectedValue = dsTerr.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                }
            }
        }
        else
        {
            btnSave.Visible = false;
            btnUpdate.Visible = false;
            grdPiles.DataSource = dsCcu;
            grdPiles.DataBind();
        }
    }
    protected DataSet FillTerritory()
    {
        ListedDR lstDR = new ListedDR();
        dsCcu = lstDR.FetchTerritory(sf_code);
        return dsCcu;
    }
    protected DataSet FillSpeciality()
    {
        ListedDR lstDR = new ListedDR();
        dsCcu = lstDR.FetchSpeciality(sf_code);
        return dsCcu;
    }
    protected void btnOk_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        btnSave.Visible = true;
        tblDoctor.Visible = true;
        FillCcu();
        CblCcuCode.Enabled = false;
        for (i = 2; i < ((grdPiles.Columns.Count)); i++)
        {
            grdPiles.Columns[i].Visible = false;
        }
        for (int j = 0; j < CblCcuCode.Items.Count; j++)
        {
            for (i = 2; i < grdPiles.Columns.Count; i++)
            {
                if (CblCcuCode.Items[j].Selected == true)
                {
                    if (grdPiles.Columns[i].HeaderText.Trim() == CblCcuCode.Items[j].Text.Trim())
                    {
                        grdPiles.Columns[i].Visible = true;
                    }
                }              
            }
        }
        if (CblCcuCode.Items[0].Selected == false)
        {
            grdPiles.Columns[2].Visible = true;
        }
        else
        {
            grdPiles.Columns[2].Visible = false;
        }
        //if (CblCcuCode.Items[1].Selected == false)
        //{
        //    grdCCUs.Columns[3].Visible = true;
        //}
        //else
        //{
        //    grdCCUs.Columns[3].Visible = false;
        //}
    }
    protected void btnClr_Click(object sender, EventArgs e)
    {
        for (i = 0; i < CblCcuCode.Items.Count; i++)
        {
            CblCcuCode.Items[i].Enabled = true;
            CblCcuCode.Items[i].Selected = false;
        }
        CblCcuCode.Enabled = true;
        btnSave.Visible = false;
        btnUpdate.Visible = false;
        grdPiles.DataSource = null;
        grdPiles.DataBind();
        tblDoctor.Visible = false;
    }
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        string cntrl = string.Empty;
        string prod_code = string.Empty;
        string strTextBox = string.Empty;

        string Piles_Code = string.Empty;
        string Piles_name = string.Empty;
        string dspstr = "";
        bool pileschk = true;

        foreach (GridViewRow gridRow in grdPiles.Rows)
        {
            Label lblPiles_Code = (Label)gridRow.Cells[1].FindControl("Piles_Clinic_Sln");
            Piles_Code = lblPiles_Code.Text.ToString();

            TextBox txtPilesname = (TextBox)gridRow.Cells[1].FindControl("Piles_Clinic_Name");
            Piles_name = txtPilesname.Text.ToString();

            if (Piles_name.Trim() == "")
            {
                dspstr = "<Script language='javascript'>alert('Piles Name Should not be empty');window.location.href='BulkEdit_Piles.aspx';</script>";
                ClientScript.RegisterStartupScript(GetType(), "Message", dspstr);
                pileschk = false;
            }
            if (pileschk == true)
            {
                iReturn = piles.BulkEdit_New(sf_code, Piles_Code, Piles_name, div_code);
                if (iReturn >= 1)
                {
                    dspstr = "<Script language='javascript'>alert('Piles Name ( " + Piles_name + " ) already Exists');window.location.href='BulkEdit_Piles.aspx';</script>";
                    ClientScript.RegisterStartupScript(GetType(), "Message", dspstr);
                    pileschk = false;
                }
            }
        }
        if (pileschk == true)
        {
            foreach (GridViewRow gridRow in grdPiles.Rows)
            {
                for (i = 0; i < CblCcuCode.Items.Count; i++)
                {
                    if (CblCcuCode.Items[i].Selected == true)
                    {
                        cntrl = CblCcuCode.Items[i].Value.ToString();

                        if (i != 2)
                        {
                            TextBox sTextBox = (TextBox)gridRow.Cells[1].FindControl(cntrl);
                            string stxt = sTextBox.Text.ToString();
                            Label lblCCU_Code = (Label)gridRow.Cells[1].FindControl("Piles_Clinic_Sln");
                            CCU_Code = lblCCU_Code.Text.ToString();
                            strTextBox = strTextBox + CblCcuCode.Items[i].Value + "= '" + stxt + "',";
                        }
                        else
                        {
                            DropDownList sDDL = (DropDownList)gridRow.Cells[1].FindControl(cntrl);
                            string stxt = sDDL.SelectedValue.ToString();
                            Label lblCCU_Code = (Label)gridRow.Cells[1].FindControl("Piles_Clinic_Sln");
                            CCU_Code = lblCCU_Code.Text.ToString();
                            strTextBox = strTextBox + CblCcuCode.Items[i].Value + "= '" + stxt + "',";
                        }
                    }
                }

                if (strTextBox.Trim().Length > 0)
                {
                    //strTextBox = strTextBox.Substring(0, strTextBox.Length - 1);
                    strTextBox = strTextBox + " LastUpdt_Date = getdate() ";
                    iReturn = piles.BulkEdit(strTextBox, CCU_Code);
                    strTextBox = "";
                }
            }
        }
        if (iReturn > 0)
        {
            //menu1.Status = "ccu detail(s) have been updated Successfully";
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Updated Successfully');</script>");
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
            Server.Transfer("PilesList.aspx");
        }
        catch (Exception ex)
        {

        }
    }
    protected void buttonBack_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        Response.Redirect("PilesList.aspx");
    }
}