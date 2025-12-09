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
public partial class MasterFiles_Options_Territory_Upload : System.Web.UI.Page
{
    string div_code = string.Empty;
    DataSet dsSalesForce = new DataSet();
    string strSf_Code = string.Empty;
    DataTable dtListed = null;
    DataSet dsListedDR = null;
    string sfCode = string.Empty;
   
    SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
    DataSet ds=new DataSet();
    DataTable Dt=new DataTable();
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        sfCode = Session["sf_code"].ToString();
        if (!Page.IsPostBack)
        {
            menu1.Title = this.Page.Title;
            //menu1.FindControl("btnBack").Visible = false;
            //FillReporting();
          
        }
    }
    private void ImporttoDatatable()
    {
        try
        {


            string connectionString = "";
            if (FlUploadcsv.HasFile)
            {
                string fileName = Path.GetFileName(FlUploadcsv.PostedFile.FileName);
                string fileExtension = Path.GetExtension(FlUploadcsv.PostedFile.FileName);
                string fileLocation = Server.MapPath("~/Upload_Document/" + fileName);
                FlUploadcsv.SaveAs(fileLocation);

                //Check whether file extension is xls or xslx 

                if (fileExtension == ".xls")
                {
                    connectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + fileLocation + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=2\"";
                }
                else if (fileExtension == ".xlsx")
                {
                    connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + fileLocation + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                }

                //Create OleDB Connection and OleDb Command 

                OleDbConnection con = new OleDbConnection(connectionString);
                OleDbCommand cmd = new OleDbCommand();
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Connection = con;
                OleDbDataAdapter dAdapter = new OleDbDataAdapter(cmd);
                DataSet dtExcelRecords = new DataSet();
                con.Open();
                DataTable dtExcelSheetName = con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                string getExcelSheetName = dtExcelSheetName.Rows[0]["Table_Name"].ToString();
                cmd.CommandText = "SELECT * FROM [" + getExcelSheetName + "]";
                dAdapter.SelectCommand = cmd;
                dAdapter.Fill(dtExcelRecords);
                Dt = dtExcelRecords.Tables[0];
                con.Close();
                //GridView1.DataSource = dtExcelRecords;
                //GridView1.DataBind();



            }
        }
        catch (Exception ex)
        {

        }
    }
    private void InsertData()
    {
        try
        {
            if (FlUploadcsv.HasFile)
            {
                string StrSpec_Code = string.Empty;
                string StrTerritory_Code = string.Empty;
         
                string strUsername = string.Empty;
                string Doc_Type = string.Empty;
          
                int ListerDrCode;

                for (int i = 0; i < Dt.Rows.Count; i++)
                {
                    DataRow row = Dt.Rows[i];
                    int columnCount = Dt.Columns.Count;
                    string[] columns = new string[columnCount];
                 //   strSf_Code=columns[2].Trim();
                    for (int j = 0; j < columnCount; j++)
                    {
                        columns[j] = row[j].ToString().Trim();
                    }
                
                 
                    SalesForce sf = new SalesForce();

                    DataSet dsGetLstDocName = new DataSet();
                    Doctor doc = new Doctor();
                    ListedDR lstDR = new ListedDR();

                    dsSalesForce = sf.getSfCode_Upload(columns[1].Trim(),div_code);
                    if (dsSalesForce.Tables[0].Rows.Count > 0)
                    {
                        strUsername = dsSalesForce.Tables[0].Rows[0][0].ToString();
                    }
                    conn.Open();
                    DataSet dslstDR = new DataSet();
                    dslstDR = lstDR.GetTerritory_Upload_Upl(columns[2].Trim(), strUsername, div_code);

                    if (dslstDR.Tables[0].Rows.Count > 0)
                    {
                       StrTerritory_Code = dslstDR.Tables[0].Rows[0][0].ToString();
                        if (dslstDR.Tables[0].Rows[0]["Territory_Active_Flag"].ToString() == "1")
                        {


                            string strQry1 = "UPDATE Mas_Territory_Creation set Territory_Active_Flag=0,Created_date=getdate(),Territory_Deactive_Date=null WHERE sf_code='" + strUsername + "' and Territory_Code='" + StrTerritory_Code + "' and  Territory_Active_Flag=1 ";
                            SqlCommand cmd2 = new SqlCommand(strQry1, conn);
                            cmd2.ExecuteNonQuery();
                           
                        }
                    }
                    
                    
                    Territory terr = new Territory();
                    int terrcode = terr.GetterrCode();
                    int number = 0;
                    string Terr_Cat = string.Empty;
                    if (int.TryParse(columns[4].ToString().Trim(), out number))
                    {
                        Terr_Cat = columns[4].ToString().Trim();
                    }
                    else
                    {
                        Terr_Cat = "1";
                    }
                    if (dslstDR.Tables[0].Rows.Count == 0)
                    {
                        if (columns[2].Trim() != "")
                        {
                            string strQry = "insert into Mas_Territory_Creation (Territory_Code,Territory_Name,Territory_Cat,Territory_Sname,division_code, " +
                                " SF_Code,Territory_Active_Flag,Created_date,Alias_Name) " +
                                " VALUES('" + terrcode + "', '" + columns[2].Trim() + "' , '" + Terr_Cat + "' , null, " +
                                " '" + div_code + "', '" + strUsername + "', 0, getdate(),'" + columns[3].Trim() + "')";
                            SqlCommand cmd1 = new SqlCommand(strQry, conn);
                            cmd1.CommandTimeout = 600;
                            cmd1.ExecuteNonQuery();
                        }
                    }

                   


                       // DataSet dslstCls = new DataSet();
                      
                            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Cluster Uploaded Sucessfully');</script>");
                            conn.Close();
                        


                   
                  

                }
              //  ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Doctor Uploaded Sucessfully');</script>");
            }
            
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
    }
    protected void chkDeact_CheckedChanged(object sender, EventArgs e)
    {

    }
    protected void btnUpload_Click(object sender, EventArgs e)
    {
        
        ImporttoDatatable();
        InsertData();
        //if (chkDeact.Checked == true)
        //{
        //    Deactivate();
        //}
      
    }
    //private void Deactivate()
    //{
    //    if (chkDeact.Checked == true)
    //    {
    //        conn.Open();
    //        string sql = "update Mas_ListedDr set ListedDr_Active_Flag = 1,listeddr_deactivate_date = getdate() where ListedDr_Active_Flag =0 and Division_Code = '" + div_code + "' and SF_Code = '" + strSf_Code + "' ";
    //        SqlCommand cmd = new SqlCommand(sql, conn);
    //        cmd.ExecuteNonQuery();
    //        conn.Close();
    //    }
    //}
    protected void lnkDownload_Click(object sender, EventArgs e)
    {
        try
        {

            Response.ContentType = "application/vnd.ms-excel";
            string fileName = Server.MapPath("~\\Document\\UPL_Territory_Bulk.xls");
            Response.AppendHeader("Content-Disposition", "attachment; filename=UPL_Territory_Bulk.xls");
            Response.TransmitFile(fileName);
            Response.End();

        }

        catch (Exception ex)
        {

            // lblMessage.Text = ex.Message;

        }
    }

  
}