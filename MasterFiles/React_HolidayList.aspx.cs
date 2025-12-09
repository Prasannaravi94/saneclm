using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using Bus_EReport;

public partial class MasterFiles_React_HolidayList : System.Web.UI.Page
{
    #region "Declaration"
    DataSet dsHolidays = null;
    int Holiday_Id = 0;
    string divcode = string.Empty;
    string HolidayName = string.Empty;
    int time;
    string sf_type = string.Empty;

    DataSet dsdiv = null;
    DataSet dsDivision = null;
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        sf_type = Session["sf_type"].ToString();
        if (sf_type == "3")
        {
            divcode = Session["division_code"].ToString();
        }
        else
        {
            divcode = Session["div_code"].ToString();
        }
        Session["backurl"] = "Holiday_List.aspx";
        if (!Page.IsPostBack)
        {
            Filldiv();
            FillHoliday();
            menu1.Title = this.Page.Title;

        }
    }
    private void Filldiv()
    {
        Division dv = new Division();
        if (sf_type == "3")
        {
            string[] strDivSplit = divcode.Split(',');
            foreach (string strdiv in strDivSplit)
            {
                if (strdiv != "")
                {
                    dsdiv = dv.getDivisionHO(strdiv);
                    ListItem liTerr = new ListItem();
                    liTerr.Value = dsdiv.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                    liTerr.Text = dsdiv.Tables[0].Rows[0].ItemArray.GetValue(1).ToString();
                    ddlDivision.Items.Add(liTerr);
                }
            }
        }
        else
        {
            dsDivision = dv.getDivision_Name();
            if (dsDivision.Tables[0].Rows.Count > 0)
            {
                ddlDivision.DataTextField = "Division_Name";
                ddlDivision.DataValueField = "Division_Code";
                ddlDivision.DataSource = dsDivision;
                ddlDivision.DataBind();
            }
        }
    }
    private void FillHoliday()
    {
        Holiday dv = new Holiday();
        dsHolidays = dv.get_ReactHolidays(ddlDivision.SelectedValue.ToString());
        if (dsHolidays.Tables[0].Rows.Count > 0)
        {
            grdHoliday.Visible = true;
            grdHoliday.DataSource = dsHolidays;
            grdHoliday.DataBind();
        }
        else
        {

            grdHoliday.DataSource = null;
            grdHoliday.DataBind();
        }
    }
    protected void grdHoliday_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Reactivate")
        {
            Holiday_Id = Convert.ToInt16(e.CommandArgument);

            //Deactivate
            Holiday dv = new Holiday();
            int iReturn = dv.ReActivate(Holiday_Id);
            if (iReturn > 0)
            {
                //menu1.Status = "Doctor Category has been Reactivated Successfully";
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Reactivated Successfully');</script>");
            }
            else
            {
                // menu1.Status = "Unable to Reactivate";
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Unable to Reactivate');</script>");
            }
            FillHoliday();
        }
    }
    protected void grdHoliday_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdHoliday.PageIndex = e.NewPageIndex;
        FillHoliday();
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        Response.Redirect("Holiday_List.aspx");
    }
    protected void ddlDivision_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillHoliday();
    }
}