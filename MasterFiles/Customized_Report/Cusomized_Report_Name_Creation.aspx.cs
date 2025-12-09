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
using ClosedXML.Excel;
using System.Text;
using DBase_EReport;
using System.Data;
using System.Text.RegularExpressions;
using ClosedXML;

public partial class MasterFiles_Customized_Report_Cusomized_Report_Name_Creation : System.Web.UI.Page
{
    string div_code = string.Empty;
    DataSet dsSalesForce = new DataSet();
    string strSf_Code = string.Empty;
    DataTable dtListed = null;
    DataSet dsListedDR = null;
    string sfCode = string.Empty;
    SqlConnection con = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
      
        if (!Page.IsPostBack)
        {
            DB_EReporting db = new DB_EReporting();
            string strQry = " SELECT Main_Menu_Name FROM Customized_Main_Menu WHERE  " +
                         "  Division_Code= '" + div_code + "'   ";

            DataSet ds = db.Exec_DataSet(strQry);
            if (ds.Tables[0].Rows.Count > 0)
            {
             //   ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Report Generation Setup already configured');window.location='Cusomized_Report_Name_Creation.aspx'</script>");
            }
            else
            {
                con.Open();
                string strQry1 = " INSERT INTO Customized_Main_Menu(Main_Menu_Name, Division_Code, Active_Flag, Main_Url_Name, Created_date) " +
                          " VALUES ('Home', '" + div_code + "', 0, '/../../Default.aspx', getdate()),('Custom Report Creation','" + div_code + "',0,'Cusomized_Report_Name_Creation.aspx',getdate())," +
                          " ('Reports','" + div_code + "',0,'',getdate()),('Logout', '" + div_code + "', 0, '/../../Index.aspx', getdate()) ";
                SqlCommand cmd2 = new SqlCommand(strQry1, con);
                cmd2.ExecuteNonQuery();
                con.Close();
             //   ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Report Generation Setup Created Successfully');window.location='Cusomized_Report_Name_Creation.aspx'</script>");
            }
            getDefault();
            getReport();
            foreach (ListItem item in chkdefault.Items)
            {
             
                    
                    for(int i=0;i < 5;i++)
                    {
                        chkdefault.Items[i].Selected = true;
                        chkdefault.Items[i].Enabled = false;
                    chkdefault.Items[i].Attributes.Add("class", "border1");
                }
                  
                
            }
        }
    }
    private void getDefault()
    {
        DB_EReporting db = new DB_EReporting();
        string strQry = "SELECT Para_Code,Para_Name from Custom_Default_Parameter where  Active_Flag=0";

        DataSet ds = db.Exec_DataSet(strQry);
        if (ds.Tables[0].Rows.Count > 0)
        {
            chkdefault.DataValueField = "Para_Code";
            chkdefault.DataTextField = "Para_Name";
            chkdefault.DataSource = ds;
            chkdefault.DataBind();
        }

    }
    private void getReport()
    {
        DB_EReporting db = new DB_EReporting();
        string strQry = " SELECT a.Sl_No,Report_Name,Para_Name,SUM(len(Sub_Head_Parameter_Code) - len(replace(Sub_Head_Parameter_Code, '/', '')))cnt " +
                        " from Custom_Report_Name a left outer join Custom_Report_Generation b on Custom_Report_Name_Sl_No = a.Sl_No  where a.Division_code = '" + div_code + "' " +
                        " and a.Active_Flag = 0 group by a.Sl_No,Report_Name,Para_Name";

        DataSet dsR = db.Exec_DataSet(strQry);
        if (dsR.Tables[0].Rows.Count > 0)
        {
            grdReport.Visible = true;
            grdReport.DataSource = dsR;
            grdReport.DataBind();
        }
        else{
            grdReport.DataSource = dsR;
            grdReport.DataBind();
        }

    }
    protected void grdReport_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Deactivate")
        {
            DB_EReporting db = new DB_EReporting();
           string slno = Convert.ToString(e.CommandArgument);
           string  strQry = "UPDATE Custom_Report_Name " +
                          " SET Active_Flag=1 , " +
                          " LastUpdt_Date = getdate() " +
                          " WHERE division_code = '" + div_code + "' and Sl_No='"+ slno + "' and Active_Flag=0 ";

            int iReturn = db.ExecQry(strQry);

            string strQry2 = "update  b set b.active_flag=1  from Custom_Report_Name a,Customized_Sub_Menu b  where a.active_flag=1 "+
                             " and sl_no = sub_menu_id and b.active_flag = 0   and sub_menu_id='" + slno + "'";

            int iReturn2 = db.ExecQry(strQry2);

            if (iReturn > 0)
            {
                // menu1.Status ="Division has been Deactivated Successfully";
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Deleted Successfully');window.location='Cusomized_Report_Name_Creation.aspx'</script>");
            }
            else
            {
                // menu1.Status ="Unable to Deactivate";
                ClientScript.RegisterStartupScript(GetType(), "TestAlert", "alert(\'Unable to Delete.\');", true);
            }
            getReport();
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        
        string para_names = string.Empty;
        string para_code = string.Empty;
        string Report_id = string.Empty;
        string url = string.Empty;
        string menu_id = string.Empty;
        for (int i = 0; i < chkdefault.Items.Count; i++)
        {
            if (chkdefault.Items[i].Selected == true)
            {

                para_names += chkdefault.Items[i].ToString() + '/';
                para_code += chkdefault.Items[i].Value + '/';
            }

        }
        con.Open();
        DB_EReporting db = new DB_EReporting();
        string strQry5 = "SELECT count(Sl_No) cnt from Custom_Report_Name where Division_code='" + div_code + "' and Active_Flag=0 ";

        DataSet dscnt = db.Exec_DataSet(strQry5);

        if (Convert.ToInt32(dscnt.Tables[0].Rows[0]["cnt"]) >= 3)
        {
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Not Possible to Generate more than three Reports');window.location='Cusomized_Report_Name_Creation.aspx'</script>");
        }
        else
        {

            string strQry1 = "INSERT INTO Custom_Report_Name(Report_Name,Division_Code,Created_Date,Para_Code,Para_Name,Active_Flag,IP_Address)" +
                                                        "values('" + txtname.Text.Trim() + "','" + div_code + "', getdate() , '" + para_code + "','" + para_names + "' ,0, '" + Request.ServerVariables["REMOTE_ADDR"].ToString() + "')";
            SqlCommand cmd2 = new SqlCommand(strQry1, con);
            cmd2.ExecuteNonQuery();


            string strQry = "SELECT Sl_No,Report_Name from Custom_Report_Name where Division_code='" + div_code + "' and Active_Flag=0 and Report_Name='" + txtname.Text.Trim() + "'";

            DataSet ds = db.Exec_DataSet(strQry);
            if (ds.Tables[0].Rows.Count > 0)
            {
                Report_id = ds.Tables[0].Rows[0]["Sl_No"].ToString();
            }
            url = "Customized_Report_Main_Screen.aspx?Report_Id=" + Report_id;

            string strQry2 = "SELECT Main_Menu_Id,Main_Menu_Name from Customized_main_menu where Division_code='" + div_code + "' and Active_Flag=0 and Main_Menu_Name='Reports'";

            DataSet dsmenu = db.Exec_DataSet(strQry2);
            if (dsmenu.Tables[0].Rows.Count > 0)
            {
                menu_id = dsmenu.Tables[0].Rows[0]["Main_Menu_Id"].ToString();
            }

            string strQry3 = "INSERT INTO Customized_Sub_Menu(Sub_Menu_Name,Division_Code,Active_Flag,Sub_Url_Name,Main_Menu_Id,Created_date)" +
                                                       "values('" + txtname.Text.Trim() + "','" + div_code + "',0, '" + url + "','" + menu_id + "' ,getdate())";
            SqlCommand cmd = new SqlCommand(strQry3, con);
            cmd.ExecuteNonQuery();
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Created Successfully');window.location='Cusomized_Report_Name_Creation.aspx'</script>");
           
       }
        con.Close();
    }
}