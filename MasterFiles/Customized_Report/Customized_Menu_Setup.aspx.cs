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
public partial class MasterFiles_Customized_Report_Customized_Menu_Setup : System.Web.UI.Page
{
    string div_code = string.Empty;
    DataSet dsSalesForce = new DataSet();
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
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Report Generation Setup already configured');window.location='Cusomized_Report_Name_Creation.aspx'</script>");
            }
            else
            {
                con.Open();
                string strQry1 = " INSERT INTO Customized_Main_Menu(Main_Menu_Name, Division_Code, Active_Flag, Main_Url_Name, Created_date) "+
                                 " VALUES ('Home', '"+div_code+ "', 0, '/../../Default.aspx', getdate()),('Custom Report Creation','" + div_code + "',0,'Cusomized_Report_Name_Creation.aspx',getdate())," +
                                 " ('Reports','" + div_code + "',0,'',getdate()) "; 
                SqlCommand cmd2 = new SqlCommand(strQry1, con);
                cmd2.ExecuteNonQuery();
                con.Close();
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Report Generation Setup Created Successfully');window.location='Cusomized_Report_Name_Creation.aspx'</script>");
            }
        }
    }
}