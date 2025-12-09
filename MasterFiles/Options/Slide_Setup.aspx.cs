using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MasterFiles_Options_Slide_Setup : System.Web.UI.Page
{
    string div_code = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();

        if (!IsPostBack)
        {

            string connectionString = ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string selectQuery = "SELECT Slide_Memory_Allocated FROM Setup_Others WHERE Division_Code = @div_code";

                using (SqlCommand cmdSelect = new SqlCommand(selectQuery, conn))
                {
                    cmdSelect.Parameters.AddWithValue("@div_code", div_code);
                    conn.Open();
                    var result = cmdSelect.ExecuteScalar();

                    if (result != null)
                    {
                        SlideMemory.SelectedValue = result.ToString();
                    }
                    else
                    {
                        SlideMemory.SelectedIndex = 0;
                    }
                }
            }
        }
    }
    protected void Save_btn(object sender, EventArgs e)
    {

        string slideMemoryAllocated = SlideMemory.SelectedValue;


        string div_code = Session["div_code"].ToString();

        string connectionString = ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "UPDATE Setup_Others SET Slide_Memory_Allocated = @SlideMemory WHERE Division_Code = @div_code";


            using (SqlCommand cmd = new SqlCommand(query, conn))
            {

                cmd.Parameters.AddWithValue("@SlideMemory", slideMemoryAllocated);
                cmd.Parameters.AddWithValue("@div_code", div_code);
                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Memory Allocation updated successfully!');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No changes made. Please check the Division Code.');", true);
                }
            }
        }
        ClientScript.RegisterStartupScript(this.GetType(), "closeModal", "$('#exampleModal').modal('hide');", true);

    }


    protected void Close_btn(object sender, EventArgs e)
    {
        Response.Redirect("Other_Setup.aspx");
        ClientScript.RegisterStartupScript(this.GetType(), "closeModal", "$('#exampleModal').modal('hide');", true);
    }
}