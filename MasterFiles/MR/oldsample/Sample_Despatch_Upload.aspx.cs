using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Collections;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Data.OleDb;
using System.Data.Sql;
using System.Data.SqlClient;
using System.IO;
using System.Configuration;
using System.Data.Common;
using System.ComponentModel.DataAnnotations;
//using System.Data.Entity;
using System.Data.Design;

using DBase_EReport;




public partial class MasterFiles_Options_Sample_Despatch_Upload : System.Web.UI.Page
{

    string div_code = string.Empty;
    DataSet dsSalesForce = new DataSet();
    DataSet dsproduct = new DataSet();
    string output = string.Empty;
    string sfCode = string.Empty;
    string Username = string.Empty;
    string Password = string.Empty;
    string Designation = string.Empty;
    string sf_type = string.Empty;
    string str_ProdCode = string.Empty;
    DataTable dtcopy = new DataTable();
    SampleDespatch objSample = new SampleDespatch();
    SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
    DataSet ds;
    DataTable Dt;
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        hHeading.InnerText = Page.Title;
        if (!Page.IsPostBack)
        {
            menu1.Title = this.Page.Title;
            // menu1.FindControl("btnBack").Visible = false;

            TourPlan tp = new TourPlan();
            DataSet dsTP = new DataSet();

            dsTP = tp.Get_TP_Edit_Year(div_code);
            if (dsTP.Tables[0].Rows.Count > 0)
            {
                for (int k = Convert.ToInt16(dsTP.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
                {
                    ddlYear.Items.Add(k.ToString());
                }

                ddlYear.Text = DateTime.Now.Year.ToString();
                ddlMonth.SelectedValue = DateTime.Now.Month.ToString();

            }

        }

    }
    //private void InsertData()
    //{
    //    // string sf_code = string.Empty;
    //    string sf_Username = string.Empty;
    //    string strsfcode = string.Empty;
    //    string Strtype = string.Empty;
    //    string Pool_Name = string.Empty;
    //    string Pool_NameNew = string.Empty;
    //    for (int i = 0; i < Dt.Rows.Count; i++)
    //    {
    //        DataRow row = Dt.Rows[i];
    //        int columnCount = Dt.Columns.Count;
    //        string[] columns = new string[columnCount];
    //        for (int j = 0; j < columnCount; j++)
    //        {
    //            columns[j] = row[j].ToString().Trim();

    //        }
    //        //Stockist objStock = new Stockist();
    //        //int Stockist_Code = objStock.GetStockistCode();
    //        SalesForce sf = new SalesForce();
    //        //dsSalesForce = sf.GetSFCode_Upload(columns[1]);
    //        //if (dsSalesForce.Tables[0].Rows.Count > 0)
    //        //{
    //        //    strsfcode = dsSalesForce.Tables[0].Rows[0][0].ToString();
    //        //}
    //        Username = "";
    //        string[] strDivSplit = columns[1].Split('/');
    //        foreach (string strdiv in strDivSplit)
    //        {
    //            if (strdiv != "")
    //            {
    //                dsSalesForce = sf.getEmp_code(strdiv, div_code);
    //                if (dsSalesForce.Tables[0].Rows.Count > 0)
    //                {
    //                    sf_Username = dsSalesForce.Tables[0].Rows[0][0].ToString();
    //                }
    //                Username += sf_Username + ',';
    //            }
    //        }
    //        string[] strEmp = Username.Split(',');
    //        foreach (string str in strEmp)
    //        {
    //            if (str != "")
    //            {
    //                int output1 = objSample.RecordExistSampleDespatchHead(str, div_code, ddlMonth.SelectedValue, ddlYear.SelectedValue);
    //                if (output1 == 0)
    //                {
    //                    output = objSample.RecordHeadAdd_Upl(str, div_code, ddlMonth.SelectedValue, ddlYear.SelectedValue);
    //                }
    //                else
    //                {
    //                    output = output1.ToString();
    //                }
    //                if (output != "0" || output != "")
    //                {
    //                    SampleDespatch sf1 = new SampleDespatch();
    //                    dsSalesForce = sf1.Get_product_SlNo(div_code, columns[3]);
    //                    if (dsSalesForce.Tables[0].Rows.Count > 0)
    //                    {
    //                        str_ProdCode = dsSalesForce.Tables[0].Rows[0][0].ToString();

    //                        objSample.RecordDetailsAddsampleinsert_Upl(output, str, columns[3], Convert.ToInt32(columns[6]), columns[4], str_ProdCode, columns[5].ToString());
    //                        Page.ClientScript.RegisterStartupScript(this.GetType(), "SuccessMsg", "alert('Sample Despatched Successfully!');", true);
    //                    }

    //                }

    //            }
    //        }
    //    }
    //}

    private void InsertData()
    {
        // string sf_code = string.Empty;
        string sf_Username = string.Empty;
        string strsfcode = string.Empty;
        string Strtype = string.Empty;
        string Pool_Name = string.Empty;
        string Pool_NameNew = string.Empty;
        Distance_calculation dcmas = new Distance_calculation();
        //Dt = dcmas.CHKEXCELDT();
        dtcopy = Dt.Clone();
        SalesForce sf = new SalesForce();
        dsSalesForce = sf.getEmp_code(div_code);
        DataTable sfemp = dsSalesForce.Tables[0];
        SampleDespatch sf1 = new SampleDespatch();
        dsproduct = sf1.Get_product_SlNo(div_code);
        DataTable procode = dsproduct.Tables[0];



        DataTable DT_tbl_FirstTable = new DataTable();
        DT_tbl_FirstTable.Columns.AddRange(new DataColumn[6]
        {
            //new DataColumn("Trans_sl_No", typeof(int)),
            new DataColumn("SF_Code", typeof(string)),
            new DataColumn("Trans_Month", typeof(string)),
            new DataColumn("Trans_Year",typeof(int)) ,
            new DataColumn("Division_Code", typeof(int)),
            new DataColumn("Created_Date", typeof(DateTime)),
            new DataColumn("Trans_month_year", typeof(DateTime)),
            //new DataColumn("Updated_Date", typeof(DateTime))
            
           
           
          
        }
        );

        DataTable DT_tbl_SecondTable = new DataTable();
        DT_tbl_SecondTable.Columns.AddRange(new DataColumn[10]
        {
            new DataColumn("SF_Code", typeof(string)),
            new DataColumn("Trans_Month", typeof(string)),
            new DataColumn("Trans_Year", typeof(int)),
            new DataColumn("Trans_sl_No", typeof(int)),
            new DataColumn("Division_Code", typeof(int)),
            new DataColumn("product_name", typeof(string)),
            new DataColumn("Product_Sale_Unit", typeof(string)),
            new DataColumn("Sample_rate",typeof(double)) ,
            new DataColumn("Despatch_Qty",typeof(int)) ,
            new DataColumn("productslno",typeof(int))





        }
        );


        DataTable DT_tbl_FirstUpdateTable = new DataTable();
        DT_tbl_FirstUpdateTable.Columns.AddRange(new DataColumn[7]
        {
            new DataColumn("Trans_sl_No", typeof(int)),
            new DataColumn("SF_Code", typeof(string)),
            new DataColumn("Trans_Month", typeof(string)),
            new DataColumn("Trans_Year",typeof(int)) ,
            new DataColumn("Division_Code", typeof(int)),
            new DataColumn("Created_Date", typeof(DateTime)),
            new DataColumn("Trans_month_year", typeof(DateTime)),
            //new DataColumn("Updated_Date", typeof(DateTime))
            
           
           
          
        }
        );

        DataTable masterDt = null;

        masterDt = dcmas.getsampleHead(ddlMonth.SelectedValue, ddlYear.SelectedValue, div_code);
        for (int i = 0; i < Dt.Rows.Count; i++)
        {
            DataRow row = Dt.Rows[i];
            int columnCount = Dt.Columns.Count;
            string[] columns = new string[columnCount];
            for (int j = 0; j < columnCount; j++)
            {
                columns[j] = row[j].ToString().Trim();

            }
            String filter = "sf_emp_id='" + columns[1] + "'";
            DataRow[] rows = sfemp.Select(filter);

            String filter1 = "sample_erp_code='" + columns[2] + "'";
            DataRow[] rows1 = procode.Select(filter1);

            String SFcode = "";
            String prodcodeslno = "";
            if (rows.Count() > 0)
            {
                foreach (DataRow r in rows)
                {
                    SFcode = r["Sf_Code"].ToString();
                }
            }
            else
            {



                foreach (DataRow dr in Dt.Rows)
                {
                    if (Dt.Rows[i] == dr)
                    {
                        // dr.columns[1] = "Not Matched";
                        dtcopy.Rows.Add(dr.ItemArray);
                    }
                }
            }

            if (rows1.Count() > 0)
            {
                foreach (DataRow r in rows1)
                {
                    prodcodeslno = r["Product_Code_SlNo"].ToString();
                }
            }
            else
            {



                foreach (DataRow dr in Dt.Rows)
                {
                    if (Dt.Rows[i] == dr)
                    {
                        // dr.columns[1] = "Not Matched";
                        dtcopy.Rows.Add(dr.ItemArray);
                    }
                }
            }
            string transslno = "";
            string filtermsdt = "sf_code='" + SFcode + "' ";
            DataRow[] masdt = masterDt.Select(filtermsdt);
            Dictionary<String, String> values = new Dictionary<String, String>();

            if (masdt.Count() > 0)
            {

                DT_tbl_FirstUpdateTable.Rows.Add(masdt[0]["Trans_sl_No"], SFcode, ddlMonth.SelectedValue, ddlYear.SelectedValue, div_code, System.DateTime.Now, System.DateTime.Now);
                DT_tbl_SecondTable.Rows.Add(SFcode, ddlMonth.SelectedValue, ddlYear.SelectedValue, masdt[0]["Trans_sl_No"], div_code, columns[3].ToString(), columns[4].ToString(), Convert.ToDouble(columns[5]), Convert.ToInt32(columns[6]), Convert.ToInt32(prodcodeslno));
                //foreach (string strslno in DT_tbl_FirstUpdateTable.Rows)
                //{
                //    if (strslno != "")
                //    {

                //      //  transslno += strslno[0]["Trans_sl_No"] + ',';
                //    }
                //}
            }
            else
            {
                DT_tbl_FirstTable.Rows.Add(SFcode, ddlMonth.SelectedValue, ddlYear.SelectedValue, div_code, System.DateTime.Now, System.DateTime.Now);
                DT_tbl_SecondTable.Rows.Add(SFcode, ddlMonth.SelectedValue, ddlYear.SelectedValue, 0, div_code, columns[3].ToString(), columns[4].ToString(), Convert.ToDouble(columns[5]), Convert.ToInt32(columns[6]), Convert.ToInt32(prodcodeslno));
            }


        }
        //DataTable master1=all data
        //DataTable master1=update
        //DataTable master2=DT_tbl_FirstTable
        //DT_tbl_FirstTable.Rows.Add("MR1286");
        //DT_tbl_FirstTable.Rows.Add("MR1287");
        //for (int i = 0; i < 1000; i++)
        //{
        //    if (i % 2 == 0)
        //    {
        //        DT_tbl_SecondTable.Rows.Add("MR1287", 0, "102", "1s");
        //    }
        //    else
        //    {
        //        DT_tbl_SecondTable.Rows.Add("MR1286", 0, "1012", "15s");
        //    }
        //}


        if (dtcopy.Rows.Count > 0)
        {
            pnlprimary.Visible = true;
            grdPrimary.DataSource = dtcopy;
            grdPrimary.DataBind();
            System.IO.StringWriter sw = new System.IO.StringWriter();
            System.Web.UI.HtmlTextWriter htw = new System.Web.UI.HtmlTextWriter(sw);

            // Render grid view control.
            grdPrimary.RenderControl(htw);
            //User objUser = new User();
            string filePath = Server.MapPath("~/Not_upl_sample/");
            //   string fileName = ("PrimaryBill_" + (System.DateTime.Now.Date).ToString() + "_" + div_code + ".xls");
            string fileName = ("Sampleupld_" + (System.DateTime.Now.Day).ToString() + '-' + (System.DateTime.Now.Month).ToString() + '-' + (System.DateTime.Now.Year).ToString() + "_" + div_code + ".xls");

            // Write the rendered content to a file.
            string renderedGridView = sw.ToString();
            System.IO.File.WriteAllText(filePath + fileName, renderedGridView);
        }
        else
        {
            bool IsSuccessSave = false;
            SqlTransaction transaction = null;
            String transslno = "";


            try
            {
                string constr = ConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(constr))
                {
                    {
                        connection.Open();
                        SqlCommand command = connection.CreateCommand();
                        using (transaction = connection.BeginTransaction())
                        {
                            command.Connection = connection;
                            command.Transaction = transaction;

                            //removeDuplicatesRows(DT_tbl_FirstTable);
                            RemoveDuplicateRows(DT_tbl_FirstTable, "SF_Code", ref transslno);
                            transslno = "";
                            RemoveDuplicateRows(DT_tbl_FirstUpdateTable, "SF_Code", ref transslno);
                            using (SqlBulkCopy bulkCopy_tbl_FirstTable = new SqlBulkCopy(connection, SqlBulkCopyOptions.KeepIdentity, transaction))
                            {
                                bulkCopy_tbl_FirstTable.BatchSize = 5000;
                                bulkCopy_tbl_FirstTable.DestinationTableName = "dbo.Trans_Sample_Despatch_head";
                                // bulkCopy_tbl_FirstTable.ColumnMappings.Add("Trans_sl_No", "Trans_sl_No");
                                bulkCopy_tbl_FirstTable.ColumnMappings.Add("Sf_Code", "Sf_Code");
                                bulkCopy_tbl_FirstTable.ColumnMappings.Add("Trans_Month", "Trans_Month");
                                bulkCopy_tbl_FirstTable.ColumnMappings.Add("Trans_Year", "Trans_Year");
                                bulkCopy_tbl_FirstTable.ColumnMappings.Add("Division_Code", "Division_Code");
                                bulkCopy_tbl_FirstTable.ColumnMappings.Add("Created_Date", "Created_Date");
                                // bulkCopy_tbl_FirstTable.ColumnMappings.Add("Updated_Date", "getdate()");
                                bulkCopy_tbl_FirstTable.ColumnMappings.Add("Trans_month_year", "Trans_month_year");
                                bulkCopy_tbl_FirstTable.WriteToServer(DT_tbl_FirstTable);
                            }


                            transaction.Commit();
                            //IsSuccessSave = true;
                        }
                        connection.Close();

                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully')", true);

                    }
                }
            }
            catch (Exception ex)
            {


                try
                {

                    transaction.Rollback();

                }

                catch (Exception ex2)
                {

                    Console.WriteLine("Rollback Exception Type: {0}", ex2.GetType());
                    Console.WriteLine("  Message: {0}", ex2.Message);

                }

                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Error Exists.');window.location='Sample_despath_Upload.aspx'</script>");



            }




            try
            {
                string constr = ConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(constr))
                {
                    {
                        connection.Open();
                        SqlCommand command = connection.CreateCommand();
                        using (transaction = connection.BeginTransaction())
                        {
                            command.Connection = connection;
                            command.Transaction = transaction;



                            //DataRow[] filterdr = null;
                            //for (int i = 0; i < Dt.Rows.Count; i++)
                            //{
                            //    DataRow row = Dt.Rows[i];
                            //    int columnCount = Dt.Columns.Count;
                            //    string[] columns = new string[columnCount];
                            //    for (int j = 0; j < columnCount; j++)
                            //    {
                            //        columns[j] = row[j].ToString().Trim();

                            //    }
                            //    String filter = "sf_emp_id='" + columns[1] + "'";
                            //    DataRow[] rows = sfemp.Select(filter);



                            //    String SFcode = "";

                            //    if (rows.Count() > 0)
                            //    {
                            //        foreach (DataRow r in rows)
                            //        {
                            //            SFcode = r["Sf_Code"].ToString();
                            //        }
                            //    }
                            //    else
                            //    {



                            //        foreach (DataRow dr in Dt.Rows)
                            //        {
                            //            if (Dt.Rows[i] == dr)
                            //            {
                            //                // dr.columns[1] = "Not Matched";
                            //                dtcopy.Rows.Add(dr.ItemArray);
                            //            }
                            //        }
                            //    }

                            //    string filtermsdt = "sf_code='" + SFcode + "' ";
                            //    DataRow[] masdt = masterDt.Select(filtermsdt);
                            //    filterdr = DT_tbl_SecondTable.Select(filter);

                            //    foreach (DataRow r in filterdr)
                            //    {
                            //        r["Trans_sl_No"] = masdt[0]["Trans_sl_No"].ToString();
                            //    }
                            //}


                            command.CommandText = "delete from Trans_Sample_Despatch_details where trans_Sl_no in(" + transslno + ") ";
                            command.ExecuteNonQuery();

                            masterDt = dcmas.getsampleHead(ddlMonth.SelectedValue, ddlYear.SelectedValue, div_code);
                            DataRow[] filterdr = null;

                            foreach (DataRow mr in masterDt.Rows)
                            {
                                string filter = "";
                                filter = "sf_code='" + mr["sf_code"] + "'";

                                filterdr = DT_tbl_SecondTable.Select(filter);

                                foreach (DataRow r in filterdr)
                                {
                                    r["Trans_sl_No"] = mr["Trans_sl_No"].ToString();
                                }
                            }

                            using (SqlBulkCopy bulkCopy_tbl_SecondTable = new SqlBulkCopy(connection, SqlBulkCopyOptions.KeepIdentity, transaction))
                            {


                                bulkCopy_tbl_SecondTable.BatchSize = 5000;
                                bulkCopy_tbl_SecondTable.DestinationTableName = "dbo.Trans_Sample_Despatch_details";
                                bulkCopy_tbl_SecondTable.ColumnMappings.Add("Trans_sl_No", "Trans_sl_No");
                                bulkCopy_tbl_SecondTable.ColumnMappings.Add("Division_Code", "Division_Code");
                                bulkCopy_tbl_SecondTable.ColumnMappings.Add("product_name", "Product_Code");
                                bulkCopy_tbl_SecondTable.ColumnMappings.Add("Product_Sale_Unit", "Product_Sale_Unit");
                                bulkCopy_tbl_SecondTable.ColumnMappings.Add("Sample_rate", "Sample_Price");
                                bulkCopy_tbl_SecondTable.ColumnMappings.Add("Despatch_Qty", "Despatch_Qty");
                                bulkCopy_tbl_SecondTable.ColumnMappings.Add("productslno", "productc");


                                bulkCopy_tbl_SecondTable.WriteToServer(DT_tbl_SecondTable);
                            }


                            transaction.Commit();
                            //IsSuccessSave = true;
                        }
                        connection.Close();
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Sample Uploaded Successfully');window.location='Sample_Despatch_Upload.aspx'</script>");
                    }
                }
            }
            catch (Exception ex)
            {
                if (transaction != null)
                    transaction.Rollback();
                //DataTable dtsamplehead = null;
                dcmas.deletesampleHead(ddlMonth.SelectedValue, ddlYear.SelectedValue, div_code);

                //remove master data
                if (ex.InnerException != null)
                {
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Error Exists in Details');</script>");
                }
            }

            // return IsSuccessSave;

        }
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Confirms that an HtmlForm control is rendered for the specified ASP.NET
           server control at run time. */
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
            string fileName = Server.MapPath("~\\Document\\Upl_Despatch_Master.xlsx");
            Response.AppendHeader("Content-Disposition", "attachment; filename=Upl_Despatch_Master.xlsx");
            Response.TransmitFile(fileName);
            Response.End();

        }


        catch (Exception ex)
        {

            // lblMessage.Text = ex.Message;

        }
    }

    protected void lnlnot_Click(object sender, EventArgs e)
    {
        try
        {
            Response.ContentType = "application/vnd.ms-excel";
            string fileName = Server.MapPath("..\\..\\Not_upl_sample\\" + "Sampleupld_" + (System.DateTime.Now.Date).ToString() + "_" + div_code + ".xls");
            //Server.MapPath("");
            if (!File.Exists(fileName))
            {
                Console.WriteLine("File Not exists.");
            }
            else
            {
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + "Sampleupld_" + (System.DateTime.Now.Date).ToString() + "_" + div_code + ".xls");
                Response.TransmitFile(fileName);
                Response.End();
            }
        }
        catch (Exception ex)
        {
            // lblMessage.Text = ex.Message;
            //
        }
    }

    public DataTable removeDuplicatesRows(DataTable dt)
    {
        DataTable uniqueCols = dt.DefaultView.ToTable(true, "sf_code");
        return uniqueCols;
    }
    public DataTable RemoveDuplicateRows(DataTable dTable, string colName, ref string existsslno)
    {
        Hashtable hTable = new Hashtable();
        ArrayList duplicateList = new ArrayList();

        //Add list of all the unique item value to hashtable, which stores combination of key, value pair.
        //And add duplicate item value in arraylist.
        foreach (DataRow drow in dTable.Rows)
        {
            if (hTable.Contains(drow[colName]))
                duplicateList.Add(drow);
            else
            {
                hTable.Add(drow[colName], string.Empty);

                if (existsslno == "")
                    existsslno = existsslno + drow["Trans_sl_No"];
                else
                    existsslno = existsslno + "," + drow["Trans_sl_No"];


            }
        }

        //Removing a list of duplicate items from datatable.
        foreach (DataRow dRow in duplicateList)
            dTable.Rows.Remove(dRow);

        //Datatable which contains unique records will be return as output.
        return dTable;
    }



}