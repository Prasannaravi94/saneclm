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

public partial class MasterFiles_DD_Slide_Upload : System.Web.UI.Page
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
        if (!IsPostBack)
        {
            divcode = Session["div_code"].ToString();

            StorageUsage usage = GetStorageUsage();

            double allocatedWithExtra = usage.AllocatedInGB * 1.02;
            double remainingMemoryInGB = allocatedWithExtra - usage.ConsumedInGB;

            lblConsumed.Text = string.Format("{0:F2}GB Consumed", usage.ConsumedInGB);
            lblAllocated.Text = string.Format("{0}GB Allocated (Extra 2% Will Allow)", usage.AllocatedInGB);
            //lblRemaining.Text = string.Format("{0:F2} GB Remaining", remainingMemoryInGB);
            lblRemaining.Text = string.Format("{0:0.00} GB Remaining", remainingMemoryInGB);

            double percentageUsed = (usage.ConsumedInGB / allocatedWithExtra) * 100;

            statusBar.Style["width"] = usage.PercentageUsed.ToString("F2") + "%";
            statusBar.InnerText = usage.PercentageUsed.ToString("F2") + "%";
            if (usage.PercentageUsed <= 50)
            {
                statusBar.Style["background-color"] = "#28a745"; // Green
            }
            else if (usage.PercentageUsed <= 70)
            {
                statusBar.Style["background-color"] = "#e0d769"; // Pale Yellow
            }
            else if (usage.PercentageUsed <= 85)
            {
                statusBar.Style["background-color"] = "#ffc107"; // Yellow
            }
            else if (usage.PercentageUsed <= 95)
            {
                statusBar.Style["background-color"] = "#fd7e14"; // Orange
            }
            else
            {
                statusBar.Style["background-color"] = "#ed1717"; // Red
            }
        }
        if (!Page.IsPostBack)
        {
            //menu1.Title = this.Page.Title;
            // menu1.FindControl("btnBack").Visible = false;
        }

        dsDv = dv.getDivision(divcode);
        Session["Division_SName"] = dsDv.Tables[0].Rows[0]["Division_SName"];
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Admin_Dashboard.aspx");
    }


    public class StorageUsage
    {
        public double ConsumedInGB { get; set; }
        public double AllocatedInGB { get; set; }
        public double PercentageUsed { get; set; }
    }

    public StorageUsage GetStorageUsage()
    {
        StorageUsage usage = new StorageUsage();


        string allocatedQuery = "SELECT Slide_Memory_Allocated FROM Setup_Others WHERE Division_Code = @divCode";

        using (SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString()))
        {
            using (SqlCommand cmd = new SqlCommand(allocatedQuery, conn))
            {

                cmd.Parameters.AddWithValue("@divCode", divcode);

                conn.Open();

                object allocatedValue = cmd.ExecuteScalar();

                if (allocatedValue != DBNull.Value)
                {
                    usage.AllocatedInGB = Convert.ToDouble(allocatedValue);
                }
                else
                {

                    usage.AllocatedInGB = 5;
                }
            }
        }

        string query = "SELECT File_Size FROM Product_Image_List WHERE Division_Code = @divCode AND Flag = 0";

        using (SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString()))
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@divCode", divcode);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    double totalFileSizeInMB = 0;

                    while (reader.Read())
                    {
                        if (reader["File_Size"] != DBNull.Value)
                        {
                            string fileSizeValue = reader["File_Size"].ToString().Trim();

                            string sanitizedValue = System.Text.RegularExpressions.Regex.Replace(fileSizeValue, "[^0-9.]", "");


                            double fileSizeInMB;
                            if (double.TryParse(sanitizedValue, System.Globalization.NumberStyles.Any,
                                                System.Globalization.CultureInfo.InvariantCulture, out fileSizeInMB))
                            {
                                totalFileSizeInMB += fileSizeInMB;
                            }
                            else
                            {
                                Console.WriteLine("Invalid File_Size value: " + fileSizeValue);
                            }
                        }
                    }
                    usage.ConsumedInGB = totalFileSizeInMB / 1024;
                    usage.PercentageUsed = (usage.ConsumedInGB / usage.AllocatedInGB) * 100;
                }
            }
        }

        return usage;
    }
}
