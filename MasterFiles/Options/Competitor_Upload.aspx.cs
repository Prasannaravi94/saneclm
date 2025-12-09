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

public partial class MasterFiles_Options_Competitor_Upload : System.Web.UI.Page
{
    string div_code = string.Empty;
    DataSet dsSalesForce = new DataSet();
    DataSet dsListedDR = null;
    string sfCode = string.Empty;

    SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
    DataSet ds;
    DataTable Dt;
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        sfCode = Session["sf_code"].ToString();
        if (!Page.IsPostBack)
        {
            menu1.Title = this.Page.Title;
            // menu1.FindControl("btnBack").Visible = false;
        }
        hHeading.InnerText = Page.Title;
    }

    private void ImportData()
    {
        try
        {
            if (FlUploadcsv.HasFile)
            {
                string FileName = FlUploadcsv.FileName;
                string path = string.Concat(Server.MapPath("~/Upload_Document/" + FlUploadcsv.FileName));
                OleDbConnection OleDbcon = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Extended Properties=Excel 12.0;");

                OleDbCommand cmd = new OleDbCommand("SELECT * FROM [Sheet1$]", OleDbcon);
                OleDbDataAdapter objAdapter1 = new OleDbDataAdapter(cmd);
                ds = new DataSet();
                objAdapter1.Fill(ds);
                Dt = ds.Tables[0];
            }
        }
        catch (Exception ex)
        {

        }
    }
    //private void Deactivate()
    //{
    //    if (chkDeact.Checked == true)
    //    {
    //        conn.Open();
    //        string sql = "update Mas_Chemists set Chemists_Active_Flag = 1 where Chemists_Active_Flag =0 and Division_Code = '" + div_code + "' and SF_Code = '" + ddlFilter.SelectedValue + "'";
    //        SqlCommand cmd = new SqlCommand(sql, conn);
    //        cmd.ExecuteNonQuery();
    //        conn.Close();
    //    }

    //}
    protected void btnUpload_Click(object sender, EventArgs e)
    {
        ImporttoDatatable();
        InsertData();
    }

    private void ImporttoDatatable()
    {
        try
        {
            if (FlUploadcsv.HasFile)
            {
                string excelPath = Server.MapPath("~/Upload_Document/") + Path.GetFileName(FlUploadcsv.PostedFile.FileName);
                FlUploadcsv.SaveAs(excelPath);

                string conString = string.Empty;
                string extension = Path.GetExtension(FlUploadcsv.PostedFile.FileName);
                switch (extension)
                {
                    case ".xls": //Excel 97-03
                        conString = ConfigurationManager.ConnectionStrings["Excel03ConString"].ConnectionString;
                        break;
                    case ".xlsx": //Excel 07 or higher
                        conString = ConfigurationManager.ConnectionStrings["Excel07+ConString"].ConnectionString;
                        break;

                }

                conString = string.Format(conString, excelPath);
                using (OleDbConnection excel_con = new OleDbConnection(conString))
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();

                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * from [" + sheet1 + "]", excel_con))
                    {
                        ds = new DataSet();
                        oda.Fill(ds);
                        Dt = ds.Tables[0];
                        //objAdapter1.Fill(ds);
                        //Dt = ds.Tables[0];
                    }
                    excel_con.Close();
                }
            }
        }
        catch (Exception ex)
        {

        }
    }

    private void InsertData()
    {
        string StrCompProSlno_Set = string.Empty;
        string StrCompPro_code = string.Empty;
        string StrComp_Code = string.Empty;
        string StrComp_Exist = string.Empty;

        try
        {
            for (int i = 0; i < Dt.Rows.Count; i++)
            {
                DataRow row = Dt.Rows[i];
                int columnCount = Dt.Columns.Count;
                string[] columns = new string[columnCount];
                for (int j = 0; j < columnCount; j++)
                {
                    columns[j] = row[j].ToString();
                }


                //Product pro = new Product();
                //int compslno = pro.GetCompCode();


                conn.Open();

                SqlCommand commandComp = conn.CreateCommand();
                commandComp.CommandText = "select count(Comp_Name) from Mas_Competitor where Comp_Name='" + columns[1].Trim() + "' and division_code='" + div_code + "'";
                SqlDataAdapter da_comm = new SqlDataAdapter(commandComp);
                DataTable dt_comm = new DataTable();
                da_comm.Fill(dt_comm);
                StrComp_Exist = dt_comm.Rows[0][0].ToString();
                if (StrComp_Exist == "0")
                {

                    string sql = "insert into Mas_Competitor (Comp_Name,Division_Code,Active_Flag,Created_Date ) " +
                         " VALUES( '" + columns[1].Trim() + "', '" + div_code + "', '0', getdate())";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.ExecuteNonQuery();

                    string[] product_set = columns[2].Split('/');
                    foreach (string prdlst in product_set)
                    {
                        string strQry = "insert into Mas_Competitor_Product (Comp_Prd_Name,Division_Code,Active_Flag,Created_Date ) " +
                        " VALUES(  '" + prdlst.Trim() + "', '" + div_code + "', '0', getdate())";
                        SqlCommand cmd1 = new SqlCommand(strQry, conn);
                        cmd1.ExecuteNonQuery();

                        SqlCommand command = conn.CreateCommand();
                        command.CommandText = "select Comp_Prd_Sl_No from Mas_Competitor_Product where Comp_Prd_Name='" + prdlst.Trim() + "' and division_code='" + div_code + "'";
                        SqlDataAdapter da = new SqlDataAdapter(command);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        StrCompPro_code = dt.Rows[0][0].ToString();
                        StrCompProSlno_Set += StrCompPro_code + "/";
                    }


                    SqlCommand command2 = conn.CreateCommand();
                    command2.CommandText = "select Comp_Sl_No from Mas_Competitor where Comp_Name='" + columns[1].Trim() + "' and division_code='" + div_code + "'";
                    SqlDataAdapter da2 = new SqlDataAdapter(command2);
                    DataTable dt2 = new DataTable();
                    da2.Fill(dt2);
                    StrComp_Code = dt2.Rows[0][0].ToString();



                    string strQry2 = " insert into Map_Competitor_Product (Comp_Sl_No,Comp_Name,Comp_Prd_Sl_No,Comp_Prd_name,Created_Date,Division_Code,Active_Flag ) " +
                                     " VALUES(  '" + StrComp_Code.Trim() + "', '" + columns[1].Trim() + "','" + StrCompProSlno_Set.Trim() + "','" + columns[2].Trim() + "' ," +
                                     " getdate(),'" + div_code + "',0)";
                    SqlCommand cmd2 = new SqlCommand(strQry2, conn);
                    cmd2.ExecuteNonQuery();
                    StrCompProSlno_Set = string.Empty;

                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Competitor info Uploaded Successfully...!');window.location='Competitor_Upload.aspx'</script>");

                }
                else
                {
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Competitor name Exists...!');window.location='Competitor_Upload.aspx'</script>");

                }
                conn.Close();
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine("Commit Exception Type: {0}", ex.GetType());
            Console.WriteLine("Message: {0}", ex.Message);
            try
            {

            }
            catch (Exception ex2)
            {
                Console.WriteLine("Rollback Exception Type: {0}", ex2.GetType());
                Console.WriteLine("  Message: {0}", ex2.Message);
            }
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Eror Exist .Kindly resubmit again');window.location='Competitor_Upload.aspx'</script>");
        }
    }
    protected void lnkDownload_Click(object sender, EventArgs e)
    {
        try
        {

            Response.ContentType = "application/vnd.ms-excel";
            string fileName = Server.MapPath("~\\Document\\UPL_Competitor_Bulk.xlsx");
            Response.AppendHeader("Content-Disposition", "attachment; filename=UPL_Competitor_Bulk.xlsx");
            Response.TransmitFile(fileName);
            Response.End();

        }

        catch (Exception ex)
        {

            // lblMessage.Text = ex.Message;

        }

    }
    //private void FillTerr()
    //{
    //    ListedDR lstDR = new ListedDR();
    //    dsListedDR = lstDR.Terr_doc(ddlFilter.SelectedValue.ToString(), div_code);
    //    if (dsListedDR.Tables[0].Rows.Count > 0)
    //    {
    //        rptTerr.DataSource = dsListedDR;
    //        rptTerr.DataBind();

    //    }

    //    else
    //    {
    //        rptTerr.DataSource = dsListedDR;
    //        rptTerr.DataBind();

    //    }
    //}
    protected void btnSubmit_Click(object sender, EventArgs e)
    {

    }

}