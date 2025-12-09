using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using DBase_EReport;
public partial class MasterFiles_Customized_Report_Customized_Report_Main_Screen : System.Web.UI.Page
{
    string div_code = string.Empty;
    DataSet dsmgrsf = new DataSet();
    DataSet dsSalesForce = null;
    DataSet dsTP = null;
    string sf_code = string.Empty;
    DataSet dsSf = null;
    string sf_type = string.Empty;
    int mode = -1;
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        if (!Page.IsPostBack)
        {
            DB_EReporting db = new DB_EReporting();
            string strQry = " SELECT Sl_No,Report_Name, len(Para_Name) - len(replace(Para_Name, '/', ''))  para_cnt FROM Custom_Report_Name WHERE Sl_No='" + Request.QueryString["Report_Id"].ToString().Trim() + "' " +
                         " and Active_Flag=0 AND Division_Code= '" + div_code + "'   ";
                         
            DataSet ds = db.Exec_DataSet(strQry);
            if(ds.Tables[0].Rows.Count > 0)
            {
                head.InnerText = ds.Tables[0].Rows[0][1].ToString();
                hdnreport.Value = Request.QueryString["Report_Id"].ToString().Trim();
                hdnpara.Value  = ds.Tables[0].Rows[0][2].ToString();
            }
            FillManagers();
        }
        FillColor();
    }
    private void FillColor()
    {
        int j = 0;


        foreach (ListItem ColorItems in ddlSF.Items)
        {
            //ddlFieldForce.Items[j].Selected = true;

            string bcolor = "#" + ColorItems.Text;
            ddlFieldForce.Items[j].Attributes.Add("style", "background-color:" + bcolor);

            j = j + 1;

        }
    }



    private void FillManagers()
    {
        if (Session["sf_type"].ToString() == "3")
        {
            SalesForce sf = new SalesForce();

            dsSalesForce = sf.UserList_Hierarchy(div_code, "admin");

            if (dsSalesForce.Tables[0].Rows.Count > 0)
            {
                ddlFieldForce.DataTextField = "sf_name";
                ddlFieldForce.DataValueField = "sf_code";
                ddlFieldForce.DataSource = dsSalesForce;
                ddlFieldForce.DataBind();

                ddlSF.DataTextField = "des_color";
                ddlSF.DataValueField = "sf_code";
                ddlSF.DataSource = dsSalesForce;
                ddlSF.DataBind();

            }
        }
        else if (Session["sf_type"].ToString() == "2")
        {
            DataSet dsmgrsf = new DataSet();
            SalesForce ds = new SalesForce();
            SalesForce sf = new SalesForce();

            // Check if the manager has a team
            DataSet DsAudit = ds.SF_Hierarchy(div_code, sf_code);
            if (DsAudit.Tables[0].Rows.Count > 0)
            {

                dsSalesForce = sf.SalesForceListMgrGet(div_code, Session["sf_code"].ToString());
            }
            else
            {

                // Fetch Managers Audit Team
                DataTable dt = ds.getAuditManagerTeam(div_code, Session["sf_code"].ToString(), 0);
                dsmgrsf.Tables.Add(dt);
                dsSalesForce = dsmgrsf;
            }


            if (dsSalesForce.Tables[0].Rows.Count > 0)
            {
                ddlFieldForce.DataTextField = "sf_name";
                ddlFieldForce.DataValueField = "sf_code";
                ddlFieldForce.DataSource = dsSalesForce;
                ddlFieldForce.DataBind();

                ddlSF.DataTextField = "Desig_Color";
                ddlSF.DataValueField = "sf_code";
                ddlSF.DataSource = dsSalesForce;
                ddlSF.DataBind();


            }
            FillColor();
        }
        else if (Session["sf_type"].ToString() == "1")
        {

        }
    }

    protected void lnkExcel_click(object sender, EventArgs e)
    {
        string[] spFromMonthYear = txtFromMonthYear.Value.Split('-');
        string[] spToMonthYear = txtToMonthYear.Value.Split('-');
        int FMonth = DateTime.ParseExact(spFromMonthYear[0].ToString(), "MMM", System.Globalization.CultureInfo.CurrentCulture).Month;
        int FYear = Convert.ToInt32(spFromMonthYear[1]);
        int TMonth = DateTime.ParseExact(spToMonthYear[0].ToString(), "MMM", System.Globalization.CultureInfo.CurrentCulture).Month;
        int TYear = Convert.ToInt32(spToMonthYear[1]);

        string host = Request.Url.Host;
        int port = Request.Url.Port;
        ifmRep.Attributes.Add("src", "http://" + host + ":" + port + "/MasterFiles/Customized_Report/rpt_Customized_Report_Main_Screen.aspx?sfcode=" + ddlFieldForce.SelectedValue + "&FMonth=" + FMonth + "&FYear=" + FYear + "&TMonth=" + TMonth + "&TYear=" + TYear + "&sf_name=" + ddlFieldForce.SelectedItem.Text + "&Report_Id=" + Request.QueryString["Report_Id"].ToString().Trim() + "&Parameter=" + hdnpara.Value + "&mode=" + ddlmode.SelectedValue + "&XlsDown=0 ");
    }
}