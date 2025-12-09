using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;

public partial class MasterFiles_MR_Unique_Doc_Slno : System.Web.UI.Page
{
    string div_code = string.Empty;
    DataSet dsSalesForce = null;
    DataSet dsTP = null;
    string sfCode = string.Empty;
    TourPlan tp = new TourPlan();

    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        sfCode = Session["sf_code"].ToString();
        hHeading.InnerText = Page.Title;
        if (!Page.IsPostBack)
        {
            //FillColor();
            menu1.Title = this.Page.Title;
            //menu1.FindControl("btnBack").Visible = false;
            Unique_drcode_cnt();
        }
    }


    private void Unique_drcode_cnt()
    {
        dsSalesForce = tp.Unique_drcode_cnt(div_code);
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            lblDr_cnt.Text = dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
            lblNull_Dr.Text = dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(1).ToString();
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        int iReturn = -1;
        TourPlan tp = new TourPlan();
        iReturn = tp.Update_Unique_drcode_cnt(div_code, ddlMode.SelectedValue);

        //iReturn = tp.RecAddupd_Hqsname(sf_code, div_code, T_HQ_SName);
        if (iReturn > 0)
        {
            //Response.Write("TP has been deleted successfully");
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Update successfully');</script>");
            Unique_drcode_cnt();
        }
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        int iReturn = -1;
        TourPlan tp = new TourPlan();
        iReturn = tp.Reset_Unique_drcode_cnt(div_code);

        if (iReturn > 0)
        {
            //Response.Write("TP has been deleted successfully");
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Reset successfully');</script>");
            Unique_drcode_cnt();
        }
    }
}