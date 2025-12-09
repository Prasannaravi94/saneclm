using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Drawing.Imaging;
public partial class MasterFiles_Options_STP_Reset : System.Web.UI.Page
{
    string div_code = string.Empty;
    DataSet dsSalesForce = null;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    string sf_code = string.Empty;
    int time;

    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        sf_code = Session["sf_code"].ToString();
        if (!Page.IsPostBack)
        {
           // FillMRManagers();
            grdvalue.Visible = false;
            btnreset.Visible = false;
            menu1.Title = this.Page.Title;
           // menu1.FindControl("btnBack").Visible = false;
            base.OnPreInit(e);
            fillgrid();

        }
    }

    protected override void OnLoadComplete(EventArgs e)
    {
        ServerEndTime = DateTime.Now;
        TrackPageTime();
    }

    public void TrackPageTime()
    {
        TimeSpan serverTimeDiff = ServerEndTime.Subtract(ServerStartTime);
        time = serverTimeDiff.Minutes;
    }

    //private void FillMRManagers()
    //{
    //    SalesForce sf = new SalesForce();
    //    dsSalesForce = sf.salesforceMROnly(div_code);
       
    //    if (dsSalesForce.Tables[0].Rows.Count > 0)
    //    {
    //        ddlFieldForce.DataTextField = "sf_name";
    //        ddlFieldForce.DataValueField = "sf_code";
    //        ddlFieldForce.DataSource = dsSalesForce;
    //        ddlFieldForce.DataBind();

    //        ddlSF.DataTextField = "Desig_Color";
    //        ddlSF.DataValueField = "sf_code";
    //        ddlSF.DataSource = dsSalesForce;
    //        ddlSF.DataBind();
    //    }
    //    FillColor();
    //}

    //private void FillColor()
    //{
    //    int j = 0;
    //    foreach (ListItem ColorItems in ddlSF.Items)
    //    {
    //        //ddlFieldForce.Items[j].Selected = true;
    //        string bcolor = "#" + ColorItems.Text;
    //        ddlFieldForce.Items[j].Attributes.Add("style", "background-color:" + bcolor);

    //        j = j + 1;
    //    }
    //}

    private void fillgrid()
    {
        SalesForce sf = new SalesForce();
        dsSalesForce = sf.AllFieldforce_STP_RESET(div_code, sf_code,rdostp.SelectedValue);
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            //btnreset.Visible = true;
            //grdreset.Visible = true;

            if (rdostp.SelectedValue == "1")
            {
                grdreset.Columns[7].Visible = false;
                grdreset.Columns[8].Visible = false;
                grdreset.Columns[9].Visible = false;
                grdreset.Columns[10].Visible = false;
            }
            else
            {
                grdreset.Columns[7].Visible = true;
                grdreset.Columns[8].Visible = true;
                grdreset.Columns[9].Visible = true;
                grdreset.Columns[10].Visible = true;
            }

            grdreset.DataSource = dsSalesForce;
            grdreset.DataBind();
        }
        else
        {
            grdreset.DataSource = dsSalesForce;
            grdreset.DataBind();
           // btnreset.Visible = false;
        }
    }

    //}
    //protected void btngo_click(object sender, EventArgs e)
    //{
    //    fillgrid();
    //}


    protected void btnreset_Click(object sender, EventArgs e)
    {
        int iReturn = -1;


        foreach (GridViewRow gridRow in grdreset.Rows)
        {
            Label lblsf_code = (Label)gridRow.Cells[0].FindControl("lblsf_code");
            string lblsfcode = lblsf_code.Text.ToString();
            CheckBox chkRelease = (CheckBox)gridRow.Cells[1].FindControl("chkRelease");
            bool bCheck = chkRelease.Checked;

            if (bCheck == true)
            {
                SalesForce sf = new SalesForce();
                iReturn = sf.update_Stp(div_code, lblsfcode);
            }
        }

       
        if (iReturn > 0)
        {
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('ReProcess STP successfully');</script>");
            fillgrid();
        }
        else
        {
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('No Record Found');</script>");
        }
    }

    protected void rdostp_indexchanged(object sender, EventArgs e)
    {
      

        grdvalue.Visible = true;
        btnreset.Visible = true;
        fillgrid();
    }
}