using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Data.OleDb;
using System.Data.Sql;
using System.Data.SqlClient;
using System.IO;
using System.Configuration;
using System.Data.Common;
using System.Collections;
using System.Text;
using DBase_EReport;

public partial class MasterFiles_Options_Upload_SDN_Sample_Delete : System.Web.UI.Page
{
    string dspstr = string.Empty;
    string div_code = string.Empty;
    DataSet dsSalesForce = new DataSet();
    bool errupl = true;
    string sfall = string.Empty;
    string sfCode = string.Empty;
    string Username = string.Empty;
    SqlCommand cmd1;
    string str1 = "";
    DB_EReporting db = new DB_EReporting();

    DataSet ds;
    DataTable Dt;
    protected void Page_Load(object sender, EventArgs e)
    {
        sfall = Session["sf_code"].ToString();
        div_code = Session["div_code"].ToString();
        //  sfCode = Session["sf_code"].ToString();
        if (!Page.IsPostBack)
        {
            menu1.Title = this.Page.Title;
            //menu1.FindControl("btnBack").Visible = false;
            //FillReporting();  
            FillMRManagers();
            FillYear();
        }
        
    }
    private void FillMRManagers()
    {
        SalesForce sf = new SalesForce();
        dsSalesForce = sf.SalesForceListMgrGet(div_code, sfall);
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();
        }
    }
    private void FillYear()
    {
        try
        {
            TourPlan tp = new TourPlan();
            DataSet dsYear = tp.Get_TP_Edit_Year(div_code); // Get the Year for the Division
            //ddlYear.Items.Insert(0, new ListItem("---Select---", "-1"));
            if (dsYear.Tables[0].Rows.Count > 0)
            {
                for (int k = Convert.ToInt16(dsYear.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
                {
                    int Year = k + 1;
                    string F_Year = k + "-" + Year;
                    ddlYear.Items.Add(k.ToString());
                }
            }
            string CurYear = DateTime.Now.Year.ToString() + "-" + (Convert.ToInt32(DateTime.Now.Year.ToString()) + 1);
            ddlYear.Items.FindByText(DateTime.Now.Year.ToString()).Selected = true;
            ddlMonth.SelectedValue = DateTime.Now.Month.ToString();

        }
        catch (Exception ex)
        {
            //ErrorLog err = new ErrorLog();
            // iErrReturn = err.LogError(Convert.ToInt32(div_code), ex.Message.ToString().Trim(), "Sec Sales Entry", "FillYear()");
            //ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Unknown error exists. Please contact customer care for support');</script>");
        }
    }
    protected void delete_btndel(object sender, EventArgs e)
    {
        string div = div_code.ToString() + ",";
        string sf = "";
        if (Session["sf_name"]!=null)
        {
            sf = sf + Session["sf_name"] + " - ";
        }
        if (Session["Designation_Short_Name"] != null)
        {
            sf = sf + Session["Designation_Short_Name"] + " - ";
        }
        if (Session["Sf_HQ"] != null)
        {
            sf = sf + Session["Sf_HQ"];
        }

        try {

            //string str1 = "update Trans_SDN_GDN_Upload_Save set Act_Flag=1,DeAct_Dt=getdate() where Upl_SDN_GDN_Sln in (Select T.Upl_SDN_GDN_Sln from fn_Sf_Det('" + div + "', '" + ddlFieldForce.SelectedValue + "') fn join Trans_Sample_Despatch_Head H on fn.Sf_Code=H.Sf_Code and H.Division_Code='" + div_code + "' and H.Trans_Month='" + ddlMonth.SelectedValue + "' and H.Trans_Year='" + ddlYear.SelectedValue + "' join Trans_Sample_Despatch_Details D on H.Trans_sl_No=D.Trans_sl_No join Trans_SDN_GDN_Upload_Save T on T.Sf_Code=H.Sf_Code and Month(Upl_Date)=H.Trans_Month and Year(Upl_Date)=H.Trans_Year and T.Division_Code=H.Division_Code join Mas_Product_Detail P on T.Upl_Product_Gift_Erp_Code=P.Sample_Erp_Code and T.Division_Code=P.Division_Code and P.Product_Code_SlNo = D.productc)";
            string str1 = "update Trans_SDN_GDN_Upload_Save set Act_Flag=1,DeAct_Dt=getdate() where Act_Flag=0 and Upl_SDN_GDN_Sln in (Select T.Upl_SDN_GDN_Sln from fn_Sf_Det('" + div + "', '" + ddlFieldForce.SelectedValue + "') fn join Trans_SDN_GDN_Upload_Save T on T.Sf_Code=fn.Sf_Code and Month(Upl_Date)='" + ddlMonth.SelectedValue + "' and Year(Upl_Date)='" + ddlYear.SelectedValue + "' and T.Division_Code='" + div_code + "' join Mas_Product_Detail P on T.Upl_Product_Gift_Erp_Code=P.Sample_Erp_Code and T.Division_Code=P.Division_Code)";
            int retval = db.ExecQry(str1);


            str1 = "delete from Trans_Sample_Despatch_Details where Trans_sl_No in (Select Trans_sl_No from fn_Sf_Det('" + div + "', '" + ddlFieldForce.SelectedValue + "') fn join Trans_Sample_Despatch_Head H on fn.Sf_Code=H.Sf_Code and H.Division_Code='" + div_code +"' and H.Trans_Month='"+ ddlMonth.SelectedValue + "' and H.Trans_Year='"+ ddlYear.SelectedValue + "')";
            retval = db.ExecQry(str1);


            str1 = "Insert into Trans_Input_Sample_Upload_Delete_Details Select '" + sfall + "' ,'" + sf + "','" + ddlFieldForce.SelectedValue + "','" + ddlMonth.SelectedValue + "','" + ddlYear.SelectedValue + "','Sample',getdate(),'" + div_code + "' ";
            retval = db.ExecQry(str1);

            if(retval>0)
            { 
                dspstr = "<Script language='javascript'>alert('Sample Deleted!!!!!. ');window.location.href='Upload_SDN_Sample_Delete.aspx';</script>";
                ClientScript.RegisterStartupScript(GetType(), "Message", dspstr);
            }
        }catch (Exception ex)
        { }
    }
}
