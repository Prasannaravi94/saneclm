using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Web.Script.Services;
using Bus_EReport;
using System.IO;
using System.Data.SqlClient;
using System.Web.Configuration;
using Ionic.Zip;

public partial class MasterFiles_DD_Slide_Upload_View : System.Web.UI.Page
{
    #region "Declaration"
    Division dv = new Division();
    DataSet dsDv = new DataSet();
    DataSet dsImg = new DataSet();
    string divcode = string.Empty;
    string sf_code = string.Empty;
    string[] statecd;
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        divcode = Session["div_code"].ToString();
        if (!Page.IsPostBack)
        {
            menu1.Title = this.Page.Title;
           // menu1.FindControl("btnBack").Visible = false;
        }

        dsDv = dv.getDivision(divcode);
        Session["Division_SName"] = dsDv.Tables[0].Rows[0]["Division_SName"];
    }
    protected void DownloadLink_Click(object sender, EventArgs e)
    {
         
        if (string.IsNullOrEmpty(divcode))
        {
            Response.Write("Division code is missing.");
            return;
        }
        string connectionString = WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString;
        string divisionName = string.Empty;
        string query = "SELECT Division_SName FROM Mas_Division WHERE Division_Code = '" + divcode + "'";
        using (SqlConnection con = new SqlConnection(connectionString))
        {
            SqlCommand cmd = new SqlCommand(query, con);

            try
            {
                con.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    divisionName = result.ToString();
                }
            }
            catch (Exception ex)
            {

                Response.Write("Error querying the database: " + ex.Message);
                return;
            }
        }
        if (string.IsNullOrEmpty(divisionName))
        {
            Response.Write("Division code not found.");
            return;
        }

        string folderPath = Server.MapPath("~/Edetailing_files/" + divisionName + "/download/");
        string zipPath = Server.MapPath("~/Edetailing_files/" + divisionName + "/download.zip");

        // Ensure the folder exists
        if (!Directory.Exists(folderPath))
        {
            Response.Write("The directory does not exist: " + folderPath);
            return;
        }

        try
        {

            using (ZipFile zip = new ZipFile())
            {

                zip.AddDirectory(folderPath);


                zip.Save(zipPath);
            }


            Response.ContentType = "application/zip";
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + divisionName + "_download.zip");
            Response.TransmitFile(zipPath);
            Context.ApplicationInstance.CompleteRequest();
        }
        catch (Exception ex)
        {
            Response.Write("An error occurred while zipping the folder: " + ex.Message);
        }
    }
}
 
