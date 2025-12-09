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


public partial class MasterFiles_Options_Target_Upload : System.Web.UI.Page
{
    string div_code = string.Empty;
    DataSet dsSalesForce = new DataSet();
    string output = string.Empty;
    string sfCode = string.Empty;
    string Username = string.Empty;
    string Password = string.Empty;
    string Designation = string.Empty;
    string sf_type = string.Empty;
    string str_ProdCode = string.Empty;
    string str_ProdName = string.Empty;
    string str_Prod_SlNO = string.Empty;
    int year;
    SampleDespatch objSample = new SampleDespatch();
    SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
    DataSet ds;
    DataTable Dt;
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        if (!Page.IsPostBack)
        {
            menu1.Title = this.Page.Title;
            // menu1.FindControl("btnBack").Visible = false;

            TourPlan tp = new TourPlan();
            DataSet dsTP = new DataSet();
            dsTP = tp.Get_TP_Edit_Year(div_code);
            if (dsTP.Tables[0].Rows.Count > 0)
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("Value", typeof(int));
                dt.Columns.Add("Text", typeof(string));

                for (int k = Convert.ToInt16(dsTP.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
                {
                    int m = k;
                    m++;
                    // ddlYear.Items.Add(k.ToString() + " - " + m.ToString());
                    //ddlTYear.Items.Add(k.ToString());

                    dt.Rows.Add(k, k.ToString() + " - " + m.ToString());
                    // ddlTYear.SelectedValue = DateTime.Now.Year.ToString();
                }
                ddlYear.DataValueField = "Value";
                ddlYear.DataTextField = "Text";
                ddlYear.DataSource = dt;
                ddlYear.DataBind();
                ddlYear.SelectedValue = DateTime.Now.Year.ToString();
            }
        }
    }
    private void InsertData()
    {
        // string sf_code = string.Empty;
        string sf_Username = string.Empty;
        string strsfcode = string.Empty;
        string Strtype = string.Empty;
        string Pool_Name = string.Empty;
        string Pool_NameNew = string.Empty;
        string slNO = string.Empty;
        SqlConnection con = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);

        string ChkReord = "select * from Trans_TargetFixation_Product_Head where Financial_Year='" + ddlYear.SelectedValue + "' AND Division_code='" + div_code + "' ";
        SqlCommand cmd;
        cmd = new SqlCommand(ChkReord, con);
        con.Open();
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dtR = new DataTable();
        da.Fill(dtR);

        if (dtR.Rows.Count > 0)
        {
            foreach (DataRow dtRow in dtR.Rows)
            {
                slNO += dtRow["Trans_sl_No"].ToString() + ",";
            }
            slNO = slNO.Remove(slNO.Length - 1);
            string Qry = "delete from Trans_TargetFixation_Product_Details where Trans_sl_No in (" + slNO + ") AND Division_code='" + div_code + "' ";
            cmd = new SqlCommand(Qry, con);
            // con.Open();
            int _res1 = cmd.ExecuteNonQuery();


            string Qry2 = "delete from Trans_TargetFixation_Product_Head where Financial_Year='" + ddlYear.SelectedValue + "' AND Division_code='" + div_code + "' ";
            cmd = new SqlCommand(Qry2, con);
            // con.Open();
            int _res2 = cmd.ExecuteNonQuery();
        }
        for (int i = 0; i < Dt.Rows.Count; i++)
        {
            DataRow row = Dt.Rows[i];
            int columnCount = Dt.Columns.Count;
            string[] columns = new string[columnCount];
            for (int j = 0; j < columnCount; j++)
            {
                columns[j] = row[j].ToString().Trim();

            }

            SalesForce sf = new SalesForce();
            TargetFixation tar = new TargetFixation();
            dsSalesForce = sf.GetHq_Code_Target(div_code, columns[1].Trim());
            if (dsSalesForce.Tables[0].Rows.Count > 0)
            {

                string str = columns[1].Trim();
                if (str != "")
                {
                    String stok = (String)Dt.Rows[i][1];

                    if (str == stok)
                    {
                        int output1 = tar.RecordExistTargetHead(str, div_code, ddlYear.SelectedValue);
                        if (output1 == 0)
                        {
                            output = tar.RecordHeadAdd_Target_UPL(div_code, ddlYear.SelectedValue, str);
                        }
                        else
                        {
                            output = Convert.ToString(tar.RecordExistTargetHead(str, div_code, ddlYear.SelectedValue));
                        }

                    }
                    if (output != "0" || output != "")
                    {
                        Stockist prod = new Stockist();
                        ds = prod.Get_Product_Code_Primary(div_code, columns[3].Trim());
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            str_Prod_SlNO = ds.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                            str_ProdName = ds.Tables[0].Rows[0].ItemArray.GetValue(1).ToString();
                            str_ProdCode = ds.Tables[0].Rows[0].ItemArray.GetValue(2).ToString();

                            if (columns[5].Trim() == "1" || columns[5].Trim() == "2" || columns[5].Trim() == "3")
                            {
                                year = Convert.ToInt32(ddlYear.SelectedValue) + 1;
                            }
                            else
                            {
                                year = Convert.ToInt32(ddlYear.SelectedValue);
                            }
                            tar.RecordDetailsAdd_Target_UPL(output, columns[1].Trim(), columns[2].Trim(), str_ProdCode, columns[5].Trim(), columns[6].Trim(), columns[7].Trim(), columns[8].Trim(), div_code, str_Prod_SlNO, str_ProdName, year);
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "SuccessMsg", "alert('Target Uploaded Successfully!');", true);
                        }
                    }
                }

            }
            else
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "SuccessMsg", "alert('Unable to Upload!');", true);
            }
        }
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
            else
            {

            }
        }
        catch (Exception ex)
        {

        }
    }
    protected void btnUpload_Click(object sender, EventArgs e)
    {

        ImporttoDatatable();
        InsertData();
    }
    //protected void chkDeact_CheckedChanged(object sender, EventArgs e)
    //{

    //}
    protected void lnkDownload_Click(object sender, EventArgs e)
    {
        try
        {
            Response.ContentType = "application/vnd.ms-excel";
            string fileName = Server.MapPath("~\\Document\\Upl_Target_Master.xlsx");
            Response.AppendHeader("Content-Disposition", "attachment; filename=Upl_Target_Master.xlsx");
            Response.TransmitFile(fileName);
            Response.End();

        }


        catch (Exception ex)
        {

            // lblMessage.Text = ex.Message;

        }
    }
}