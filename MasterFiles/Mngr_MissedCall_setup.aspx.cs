using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data;
using Bus_EReport;
using System.Configuration;
using System.Data.SqlClient;
using System.Text;
using System.Xml;
using System.IO;
using System.Web.Services;
using System.Web.Script.Services;
using System.Xml.Linq;
using System.Collections;
using Newtonsoft.Json;
using DBase_EReport;

public partial class MasterFiles_MGR_Mngr_MissedCall_setup : System.Web.UI.Page
{
    #region "Declaration"
    DataSet dsTP = null;
    DataSet dsSalesForce = null;
    string sfCode = string.Empty;
    string strTPView = string.Empty;
    string sf_code = string.Empty;
    string div_Code = string.Empty;
    string divcode = string.Empty;
    string SF_Code = string.Empty;
    int iReturn;
    int j;
    string strQry;
    DataSet dsvacant = null;
    DataTable dt = new DataTable();
    DB_EReporting db = new DB_EReporting();
    DataTable dtrowClr = new System.Data.DataTable();
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        sfCode = Session["sf_code"].ToString();
        div_Code = Session["div_code"].ToString();
        if (!Page.IsPostBack)
        {
            Fillmissedcallsetup();
        }
       
    }

    private void Fillmissedcallsetup()
    {
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        SqlCommand cmd = new SqlCommand("select_mngr_missedcall_setup", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_Code));
        cmd.Parameters.AddWithValue("@sf_code", sfCode);
        cmd.CommandTimeout = 150;
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        con.Close();
        grdTP_Calander.DataSource = dsts;
        grdTP_Calander.DataBind();
        Filltagg();
    }
    public void Filltagg()
    {
        foreach (GridViewRow gridRow in grdTP_Calander.Rows)
        {
            DropDownList ddlRequired = (DropDownList)gridRow.Cells[4].FindControl("Sf_Code");
            Label lblSFCode = (Label)gridRow.Cells[5].FindControl("lblsf_code");
            SF_Code = lblSFCode.Text.ToString();
            strQry = "select mr_sf_code,mr_sf_name  from Mas_Salesforce_MR_Tagging where mngr_sf_code='" + SF_Code + "' and division_code ='" + div_Code + "'";
            DataSet mr_sf = db.Exec_DataSet(strQry);
            if (mr_sf.Tables[0].Rows.Count > 0)
            {
                ddlRequired.SelectedValue = mr_sf.Tables[0].Rows[0][0].ToString(); // +"-" + mr_sf.Tables[0].Rows[0][0].ToString();
            }
            else
                ddlRequired.SelectedValue = "---Select---";
        }
    }
    protected DataSet Filltagging()
    {
        SalesForce sf = new SalesForce();
        string div_code1 = div_Code + ",";
        dsSalesForce = sf.getmissedcall_vacant1(div_code1);
        return dsSalesForce;
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            string mngr_sfname = null;
            string mngr_sfcode, mngr_sfhq, mngr_sfdesti, mrsfcode, mrsfname;
            string createddate, updateddate, divcode, sl_no;
            for (int i = 0; i <= grdTP_Calander.Rows.Count - 1; i++)
            {
                Label slno = (Label)grdTP_Calander.Rows[i].Cells[0].FindControl("lblSNo");
                sl_no = slno.Text;

                Label mngr_sfcode1 = (Label)grdTP_Calander.Rows[i].Cells[5].FindControl("lblsf_code");
                mngr_sfcode = mngr_sfcode1.Text;

                Label mngr_sfname1 = (Label)grdTP_Calander.Rows[i].Cells[1].FindControl("lblSF_Name");
                mngr_sfname = mngr_sfname1.Text.Trim().TrimEnd().TrimStart();
                string[] splitVal = mngr_sfname.Split('-');
                mngr_sfname = splitVal[0].ToString().TrimEnd().TrimStart();// mngr_sfname.Split('-').ToString();

                Label mngr_sfdesti1 = (Label)grdTP_Calander.Rows[i].Cells[3].FindControl("lblDG");
                mngr_sfdesti = mngr_sfdesti1.Text;

                DropDownList mrsfname1 = (DropDownList)grdTP_Calander.Rows[i].Cells[4].FindControl("Sf_code");// (DropDownList)grdTP_Calander.FindControl("Sf_Code");
                mrsfname = mrsfname1.SelectedItem.Text;
                mrsfcode = mrsfname1.SelectedValue;

                divcode = div_Code = Session["div_code"].ToString();
                Label mngr_sfhq1 = (Label)grdTP_Calander.Rows[i].Cells[2].FindControl("lblSF_HQ");
                mngr_sfhq = mngr_sfhq1.Text;

                createddate = DateTime.Now.ToString("MM/dd/yyyy");
                updateddate = DateTime.Now.ToString("MM/dd/yyyy");
                AdminSetup adm = new AdminSetup();
                iReturn= adm.missedcallsetup_insert(sl_no, mngr_sfcode, mngr_sfname, mngr_sfhq, mngr_sfdesti, mrsfname, mrsfcode, divcode, createddate, updateddate);
            }
            ////if (j > 0)
            ////{
            //ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Saved Successfully');window.location='Mngr_MissedCall_setup.aspx'; </script>");
            //Filltagg();
            ////}
            if (iReturn > 0)
            {
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Saved Successfully');window.location='Mngr_MissedCall_setup.aspx'; </script>");
                Filltagg();
            }
        }
        catch (Exception)
        {

        }
    }

    public void missedcallsetup_insert1(string sl_no, string mngr_sfcode, string mngr_sfname, string mngr_sfhq, string mngr_sfdesti, string mrsfcode, string divcode, string createddate, string updateddate)
    {
        int iReturn = -1;
        DataSet mrtg = new DataSet();
        ListedDR lstDR = new ListedDR();
        using (SqlConnection connection = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString))
        {
            connection.Open();
            SqlCommand command = connection.CreateCommand();
            SqlTransaction transaction;
            transaction = connection.BeginTransaction();
            command.Connection = connection;
            command.Transaction = transaction;
            try
            {
                DB_EReporting db = new DB_EReporting();
                strQry = "select * from Mas_Salesforce_MR_Tagging where  mngr_sf_code='" + mngr_sfcode + "'and  mngr_sf_name='" + mngr_sfname + "'and mngr_sf_hq='" + mngr_sfhq + "'and mngr_sf_destination='" + mngr_sfdesti + "' and mr_sf_code  ='" + mrsfcode + "' and division_code='" + divcode + "'  ";
                mrtg = db.Exec_DataSet(strQry);
                if (mrtg.Tables[0].Rows.Count == 0)
                {
                    command.CommandText = "insert into Mas_Salesforce_MR_Tagging(sl_no, mngr_sf_code, mngr_sf_name,mngr_sf_hq,mngr_sf_destination,mr_sf_code,division_code,created_date,updated_date) values " +
                "('" + sl_no + "', '" + mngr_sfcode + "', '" + mngr_sfname + "', '" + mngr_sfhq + "', '" + mngr_sfdesti + "', '" + mrsfcode + "', '" + divcode + "', '" + createddate + "', '" + updateddate + "')";

                    transaction.Commit();
                    connection.Close();
                }
                else if (mrtg.Tables[0].Rows.Count > 0)
                {
                    command.CommandText = "update   Mas_Salesforce_MR_Tagging set sl_no='" + sl_no + "', mngr_sf_code='" + mngr_sfcode + "', mngr_sf_name= " +
                        "'" + mngr_sfname + "',mngr_sf_hq='" + mngr_sfhq + "',mngr_sf_destination='" + mngr_sfdesti + "',mr_sf_code='" + mrsfcode + "',division_code=" +
                        "'" + divcode + "',created_date='" + createddate + "',updated_date= '" + updateddate + "'  where  mngr_sf_code=" +
                        "'" + mngr_sfcode + "'and  mngr_sf_name='" + mngr_sfname + "'and mngr_sf_hq='" + mngr_sfhq + "'and mngr_sf_destination='" + mngr_sfdesti + "'" +
                        "and mr_sf_code = '" + mrsfcode + "' and division_code='" + divcode + "' ";
                    transaction.Commit();
                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Commit Exception Type: {0}", ex.GetType());
                Console.WriteLine("Message: {0}", ex.Message);
                try
                {
                    transaction.Rollback();
                }
                catch (Exception ex2)
                {
                    Console.WriteLine("Rollback Exception Type: {0}", ex2.GetType());
                    Console.WriteLine("  Message: {0}", ex2.Message);
                }
            }
        }
    }

}