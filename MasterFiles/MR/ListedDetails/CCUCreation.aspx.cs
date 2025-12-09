using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;

public partial class MasterFiles_MR_ListedDetails_CCUCreation : System.Web.UI.Page
{
    DataSet dsCCU = null;
    string sf_code = string.Empty;
    string Ccu_Name = string.Empty;
    string Ccu_Address1 = string.Empty;
    string Ccu_Contact = string.Empty;
    string Ccu_Phone = string.Empty;
    string Ccu_Terr = string.Empty;
    string Ccu_Cat = string.Empty;
    string div_code = string.Empty;
    int iCnt = -1;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    int time;
    Listedetails ccu = new Listedetails();
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        if (Session["sf_type"].ToString() == "1")
        {
            sf_code = Session["sf_code"].ToString();
            //  menu1.Visible = true;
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
            UserControl_MenuUserControl Usc_Menu =
         (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
            // menu1.Visible = false;
            Session["backurl"] = "CCUList.aspx";
            Divid.Controls.Add(Usc_Menu);
            Usc_Menu.Title = this.Page.Title;
            //btnBack.Visible = false;
            lblTerrritory.Text = "( " + "<span style='font-weight: bold;color:#696D6E;'>For " + Session["sfName"] + " </span>" + " - " +
                              "<span style='font-weight: bold;color:#696D6E;'> " + Session["sf_Designation_Short_Name"] + " </span>" + " - " +
                               "<span style='font-weight: bold;color:#696D6E;'>  " + Session["sf_HQ"] + "</span>" + " )";
        }
        //sf_code = Session["sf_code"].ToString();
        if (!Page.IsPostBack)
        {
            Session["backurl"] = "CCUList.aspx";
            // menu1.Title = this.Page.Title;
            FillCcu();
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
    protected void grdCCU_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover", "this.className='highlight_clr'");
            e.Row.Attributes.Add("onmouseout", "this.className='normal'");
        }
    }
    private void FillCcu()
    {
        iCnt = ccu.RecordCount(sf_code);
        ViewState["iCnt"] = iCnt.ToString();

        dsCCU = ccu.getEmptyCcu();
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
    protected DataSet FillTerritory()
    {
        ListedDR lstDR = new ListedDR();
        dsCCU = lstDR.FetchTerritory(sf_code);
        return dsCCU;
    }
    protected DataSet FillCategory()
    {
        dsCCU = ccu.FetchSpeciality(sf_code);
        return dsCCU;
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        int iReturn = -1;
        foreach (GridViewRow gridRow in grdCCU.Rows)
        {
            TextBox txt_Ccu_Name = (TextBox)gridRow.Cells[1].FindControl("CCU_Name");
            Ccu_Name = txt_Ccu_Name.Text.ToString();
            TextBox txt_ccu_address = (TextBox)gridRow.Cells[2].FindControl("Address");
            Ccu_Address1 = txt_ccu_address.Text.ToString();
            DropDownList ddl_Cat = (DropDownList)gridRow.Cells[3].FindControl("ddlspec");
            Ccu_Cat = ddl_Cat.SelectedValue.ToString();
            string Ccu_Cat_txt = ddl_Cat.SelectedItem.Text.ToString();
            DropDownList ddl_Terr = (DropDownList)gridRow.Cells[4].FindControl("ddlTerr");
            Ccu_Terr = ddl_Terr.SelectedValue.ToString();
            string Ccu_Terr_txt = ddl_Terr.SelectedItem.Text.ToString();

            DataSet dsCCU_Count = ccu.getCcu_Count(sf_code, div_code);

            //if (dsCCU_Count.Tables[0].Rows[0][0].ToString() == dsCCU_Admin.Tables[0].Rows[0][0].ToString())
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", " alert('Cannot enter more than " + dsCCU_Admin.Tables[0].Rows[0][0].ToString() + " Ccu');", true);
            //}
            //else
            //{
                if ((Ccu_Name.Trim().Length > 0) && (Ccu_Terr.Trim().Length > 0))
                {
                    // Add New Listed Doctor   
                    if (Session["sf_code_Temp"] != null)
                    {
                        sf_code = Session["sf_code_Temp"].ToString();
                    }
                    else if (Session["sf_code"] != null)
                    {
                        sf_code = Session["sf_code"].ToString();
                    }
                    iReturn = ccu.RecordAdd(Ccu_Name, Ccu_Address1, Ccu_Cat, Ccu_Cat_txt, Ccu_Terr, Ccu_Terr_txt, sf_code);
                }
                else
                {
                    //menu1.Status = "Enter all the values!!";
                    //ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Enter all the values');</script>");
                }
            //}

            if (iReturn > 0)
            {
                //menu1.Status = "Ccu Created Successfully!!";
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Created Successfully');</script>");
            }
            else if (iReturn == -2)
            {
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('CCU Name Already Exist');</script>");
            }
        }
        FillCcu();
    }
    protected void grdCCU_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblSNo = (Label)e.Row.FindControl("lblSNo");
            lblSNo.Text = Convert.ToString(Convert.ToInt32(lblSNo.Text) + Convert.ToInt32(ViewState["iCnt"].ToString()));
        }
        if (e.Row.RowType == DataControlRowType.Header)
        {
            Territory terr = new Territory();
            DataSet dsTerritory = new DataSet();
            dsTerritory = terr.getWorkAreaName(div_code);
            if (dsTerritory.Tables[0].Rows.Count > 0)
            {
                e.Row.Cells[4].Text = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();

            }
        }
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        FillCcu();
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        try
        {
            Response.Redirect("CCUList.aspx");
        }
        catch (Exception ex)
        {

        }
    }
   
}