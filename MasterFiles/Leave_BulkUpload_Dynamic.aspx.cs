using Bus_EReport;
using DBase_EReport;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class MasterFiles_Leave_BulkUpload_Dynamic : System.Web.UI.Page
{
    string div_code = string.Empty;
    DataSet dsSalesForce = new DataSet();
    string strSf_Code = string.Empty;
    DataTable dtListed = null;
    DataSet dsListedDR = null;
    string sfCode = string.Empty;

    SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
    DataSet ds = new DataSet();
    DataTable Dt = new DataTable();
    DataTable dst = new DataTable();
    DataTable dbset = new DataTable();
    DataTable dtcopy = new DataTable();
    DataTable dtc = new DataTable();
    DataSet dsSpec = new DataSet();
    DataSet dslstCat = new DataSet();

    DataSet dsDoctor = null;
    SalesForce objSample = new SalesForce();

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
                for (int k = Convert.ToInt16(dsTP.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
                {
                    ddlYear.Items.Add(k.ToString());
                }

                ddlYear.Text = DateTime.Now.Year.ToString();


            }
        }

        Doctor dr1 = new Doctor();
        dsDoctor = dr1.getDCR_Leave_Type(div_code);
    }

    private void ImporttoDatatable()
    {
        try
        {

            if (FlUploadcsv.HasFile)
            {

                string excelPath = Server.MapPath("~/Upload_Document/") + Path.GetFileName(FlUploadcsv.PostedFile.FileName);
                if (!excelPath.Contains(".xls"))
                {
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Format not Matched');window.location='Leave_BulkUpload_Dynamic.aspx'</script>");
                }
                else
                {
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
            }
            else
            {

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

                int dtcnt = 0;

                if (Dt == null)
                {
                    dtcnt = 0;
                }
                else
                {
                    dtcnt = Dt.Rows.Count;
                }
                if (dtcnt == 0)
                {

                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('No rows available in the Excel');window.location='Leave_BulkUpload_Dynamic.aspx'</script>");

                }

                else
                {
                    conn.Open();
                    SalesForce sf = new SalesForce();
                    dsSalesForce = sf.getEmp_code(div_code);
                    DataTable sfemp = dsSalesForce.Tables[0];

                    dtc = Dt.Copy();
                    dtc.Columns.Add("Excel_Row_No", typeof(int));
                    dtc.Columns.Add("Remarks", typeof(String));
                    dtcopy = Dt.Clone();
                    dtcopy.Columns.Add("Excel_Row_No", typeof(int));
                    dtcopy.Columns.Add("Remarks");
                    Dt.Columns.Add("remarks");

                    DataTable DtLeaveSName = dsDoctor.Tables[0];


                    for (int i = 0; i < Dt.Rows.Count; i++)
                    {
                        DataRow row = Dt.Rows[i];


                        int columnCount = Dt.Columns.Count;
                        string[] columns = new string[columnCount];
                        DB_EReporting db = new DB_EReporting();
                        DataRow ro = dtc.Rows[i];
                        string sfempid = string.Empty;
                        string LeaveCount = "";

                        //string floatnumber = @"^[0-9]*(?:\.[0-9]*)?$";
                        string number = @"^[0-9]+$";

                        string remarks = string.Empty;
                  
                        bool isnum1 = true;
                       
                        int rowno = i + 2;
                    

                        DataRow[] rows;
                        string SFcode = "";
                        DataRow[] rows1;

                        for (int j = 0; j < columnCount; j++)
                        {
                            columns[j] = row[j].ToString().Trim();

                            if (Dt.Columns[j].ColumnName == "sf_emp_id")
                            {
                                String filter = "sf_emp_id='" + columns[3] + "'";
                                rows = sfemp.Select(filter);
                                if (rows.Count() > 0)
                                {
                                    foreach (DataRow r in rows)
                                    {
                                        SFcode = r["Sf_Code"].ToString();
                                    }
                                }

                            }

                            String filter1 = "Leave_SName='" + Dt.Columns[j].ColumnName + "'";
                            rows1 = DtLeaveSName.Select(filter1);
                            if (rows1.Count() > 0)
                            {
                                if (columns[j].Trim() != "")
                                {
                                    isnum1 = Regex.IsMatch(columns[j].Trim(), number);
                                }
                            }



                        }
                      

                        if (SFcode == "" || isnum1 == false)
                        {
                            if (isnum1 == false)
                            {
                                LeaveCount = "Leave Balance Allowed Only Number" + '/';
                            }
                            else if (columns[6].Trim() == "")
                            {
                                LeaveCount = " Leave Balance is empty" + '/';
                            }
                            if (columns[3].Trim() == "")
                            {
                                sfempid = "Employee code Empty" + '/';
                            }
                            else if (SFcode == "")
                            {
                                sfempid = "Employee code Not Matched" + '/';
                            }

                            remarks = sfempid + LeaveCount;
                            ro[dtc.Columns.Count - 2] = rowno;
                            ro[dtc.Columns.Count - 1] = remarks.Remove(remarks.Length - 1);
                            //  }

                            foreach (DataRow dr in dtc.Rows)
                            {

                                if (dtc.Rows[i] == dr)
                                {

                                    dtcopy.Rows.Add(dr.ItemArray);

                                }
                            }
                        }


                    }
                    conn.Close();
                }
                if (dtcopy.Rows.Count > 0)
                {
                    pnlDr.Visible = true;
                    lnlnot.Focus();

                    GrdFixation.DataSource = dtcopy;
                    GrdFixation.DataBind();
                    System.IO.StringWriter sw = new System.IO.StringWriter();
                    System.Web.UI.HtmlTextWriter htw = new System.Web.UI.HtmlTextWriter(sw);

                    // Render grid view control.
                    GrdFixation.RenderControl(htw);
                    //User objUser = new User();
                    string filePath = Server.MapPath("~/Not_Uploaded_Leave/");
                    string fileName = ("LeaveUpld_" + div_code + ".xls");

                    // Write the rendered content to a file.
                    string renderedGridView = sw.ToString();
                    System.IO.File.WriteAllText(filePath + fileName, renderedGridView);
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Upload Not Successful. Kindly download the below link for Error Records.');</script>");
                    int countCol = Dt.Columns.Count;

                }
                else
                {
                    pnlDr.Visible = false;
                    bool product = false;

                    ListedDR lstDR = new ListedDR();

                    using (SqlConnection connection = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString))
                    {
                        connection.Open();

                        SqlCommand command = connection.CreateCommand();
                        SqlTransaction transaction;

                        // Start a local transaction.
                        transaction = connection.BeginTransaction("SampleTransaction");

                        // Must assign both transaction object and connection
                        // to Command object for a pending local transaction
                        command.Connection = connection;
                        command.Transaction = transaction;

                        try
                        {
                            conn.Open();
                       
                            for (int i = Dt.Rows.Count - 1; i >= 0; i--)
                            {
                                if (Dt.Rows[i][1] == DBNull.Value)
                                {
                                    Dt.Rows[i].Delete();
                                }
                            }
                            Dt.AcceptChanges();
                            foreach (DataRow dsrc in Dt.Rows)
                            {
                             

                                string sf_Code = dsrc["Sf_Code"].ToString();
                                string sf_emp_id = dsrc["sf_emp_id"].ToString();
                               
                                string output = "0";
                                int sl_no = -1;
                                DB_EReporting db = new DB_EReporting();
                                //string strQry1 = "update Trans_Leave_Entitle_Head set active_flag=1 where sf_code='" + sf_Code + "' and sf_emp_id='" + sf_emp_id + "' and active_flag=0 and Trans_Year <> '" + ddlYear.SelectedValue + "' and Division_code='" + div_code + "' ";
                                //SqlCommand cmd1 = new SqlCommand(strQry1, conn);
                                //cmd1.ExecuteNonQuery();

                                string strQry = "SELECT Sl_No FROM Trans_Leave_Entitle_Head where sf_code='" + sf_Code + "' and sf_emp_id='" + sf_emp_id + "' and active_flag=0 and Trans_Year='" + ddlYear.SelectedValue + "' and Division_code='" + div_code + "' ";
                                sl_no = db.Exec_Scalar(strQry);
                                if (sl_no == 0)
                                {
                                    output = objSample.RecordHeadAdd_Leave_Entitle(sf_Code, div_code, ddlYear.SelectedValue, sf_emp_id);
                                }

                                for (int i = 0; i < dsDoctor.Tables[0].Rows.Count; i++)
                                {
                                    string Leave_SName = dsDoctor.Tables[0].Rows[i]["Leave_SName"].ToString();
                                    string Leave_Code = dsDoctor.Tables[0].Rows[i]["Leave_code"].ToString();

                                    string Value = dsrc[6 + i].ToString();

                                    if (sl_no > 0)
                                    {
                                        objSample.BulkUpload_Leave_Entitle_Detail_Update(sl_no, sf_Code, Leave_SName, Value, div_code, Leave_Code);
                                    }
                                    else
                                    {
                                        if (output != "0")
                                        {
                                            objSample.BulkUpload_Leave_Entitle_Detail(output, sf_Code, Leave_SName, Value, div_code, Leave_Code);
                                        }

                                    }
                                }

                            }
                          

                            transaction.Commit();
                            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Uploaded Successfully');</script>");
                            conn.Close();

                        }

                        catch (Exception ex)
                        {
                            Console.WriteLine("Commit Exception Type: {0}", ex.GetType());
                            Console.WriteLine("  Message: {0}", ex.Message);

                            // Attempt to roll back the transaction.
                            try
                            {
                                transaction.Rollback();
                            }
                            catch (Exception ex2)
                            {
                                Console.WriteLine("Rollback Exception Type: {0}", ex2.GetType());
                                Console.WriteLine("  Message: {0}", ex2.Message);
                            }
                            var message = new JavaScriptSerializer().Serialize(ex.Message.ToString());
                            var script = string.Format("{0}", message);
                            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('" + script + "');</script>");
                        }
                        connection.Close();

                    }
                }
            }


        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
    }
    protected void btnUpload_Click(object sender, EventArgs e)
    {

        ImporttoDatatable();
        InsertData();
    }

    protected void lnkDownload_Click(object sender, EventArgs e)
    {
        try
        {
            //    Response.ContentType = "application/vnd.ms-excel";
            //    string fileName = Server.MapPath("~\\Document\\Leave_Upload.xlsx");
            //    Response.AppendHeader("Content-Disposition", "attachment; filename=Leave_Upload.xlsx");
            //    Response.TransmitFile(fileName);
            //    Response.End();
            DataTable dt = new DataTable();

            string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
            SqlConnection con = new SqlConnection(strConn);
            con.Open();
            SqlCommand cmd = new SqlCommand("FieldSummary_AllFieldforce_NoVacant_WithLeaveType", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Div_Code", div_code);
            cmd.Parameters.AddWithValue("@sf_code", "admin");


            cmd.CommandTimeout = 8000;
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataSet ds = new DataSet();
            SalesForce sf = new SalesForce();
            da.Fill(ds);
           
            for (int i = 0; i < dsDoctor.Tables[0].Rows.Count; i++)
            {
                ds.Tables[0].Columns.Add(dsDoctor.Tables[0].Rows[i]["Leave_SName"].ToString());
            }

            con.Close();
            dt = ds.Tables[0];
            ClosedXML.Excel.XLWorkbook wbook = new ClosedXML.Excel.XLWorkbook();
            wbook.Worksheets.Add(dt, "tab1");
            // Prepare the response
            HttpResponse httpResponse = Response;
            httpResponse.Clear();
            httpResponse.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            //Provide you file name here
            httpResponse.AddHeader("content-disposition", "attachment;filename=\"Leave_Upload.xlsx\"");

            // Flush the workbook to the Response.OutputStream
            using (MemoryStream memoryStream = new MemoryStream())
            {
                wbook.SaveAs(memoryStream);
                memoryStream.WriteTo(httpResponse.OutputStream);
                memoryStream.Close();
            }

            httpResponse.End();



        }


        catch (Exception ex)
        {

        }
    }

    protected void lnlnot_Click(object sender, EventArgs e)
    {
        try
        {
            Response.ContentType = "application/vnd.ms-excel";
            string fileName = Server.MapPath("~/Not_Uploaded_Leave/" + "LeaveUpld_" + div_code + ".xls");
            if (!File.Exists(fileName))
            {
                Console.WriteLine("File Not exists.");
            }
            else
            {
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + "LeaveUpld_" + div_code + ".xls");
                Response.TransmitFile(fileName);
                Response.End();
            }
        }
        catch (Exception ex)
        {
        }
    }

    public override void VerifyRenderingInServerForm(Control control)
    {

    }

}