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
public partial class MasterFiles_Options_Listeddr_BulkUpload_Dynamic : System.Web.UI.Page
{
    string div_code = string.Empty;
    DataSet dsSalesForce = new DataSet();
    string strSf_Code = string.Empty;
    DataTable dtListed = null;
    DataSet dsListedDR = null;
    string sfCode = string.Empty;
    DataTable dbset = new DataTable();
    SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
    DataSet ds = new DataSet();
    DataTable Dt = new DataTable();
    DataTable dst = new DataTable();
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        sfCode = Session["sf_code"].ToString();
        if (!Page.IsPostBack)
        {
            menu1.Title = this.Page.Title;
            //menu1.FindControl("btnBack").Visible = false;
            //FillReporting();

            getFile();
            foreach (ListItem item in CblDoctorCode.Items)
            {
                if ((item.Value) == "Sl_No" || (item.Value) == "ListedDr_Name" || (item.Value) == "Sf_Code" || (item.Value) == "Territory_Code" || (item.Value) == "Cluster_Name" || (item.Value) == "Doc_Special_Code" || (item.Value) == "Doc_Cat_Code")
                {
                    item.Attributes.Add("class", "border1");
                }
            }
        }
        hHeading.InnerText = Page.Title;
    }
    private void getFile()
    {
        DB_EReporting db = new DB_EReporting();
        string strQry = "SELECT Trans_Sl_No,Column_Name from Mas_Listeddoctor_Upload where Division_code='"+div_code+ "' and Active_Flag=0";

        DataSet ds = db.Exec_DataSet(strQry);

        if(ds.Tables[0].Rows.Count > 0)
        {
            btnGen.Enabled = false;
            lnkDelete.Enabled = true;
            string col_name = ds.Tables[0].Rows[0]["Column_Name"].ToString();
            string[] col;

            if (col_name != "")
            {
                int iIndex = -1;
                col = col_name.Split(',');
                foreach (string st in col)
                {
                    for (iIndex = 0; iIndex < CblDoctorCode.Items.Count; iIndex++)
                    {
                        if (st == CblDoctorCode.Items[iIndex].Text)
                        {
                            CblDoctorCode.Items[iIndex].Selected = true;
                            CblDoctorCode.Items[iIndex].Attributes.Add("style", "Color: Red; font-weight:Bold;");
                            CblDoctorCode.Enabled = false;
                      //      CblDoctorCode.CssClass = "curser";
                            

                        }
                    }
                }

            }

        }
        else
        {
            lnkDelete.Enabled = false;
            btnGen.Enabled = true;
        }
        
    }
    private void ImporttoDatatable()
    {
        try
        {
            if (FlUploadcsv.HasFile)
            {

                string excelPath = Server.MapPath("~/Upload_Document/") + Path.GetFileName(FlUploadcsv.PostedFile.FileName);

                // if (!System.IO.File.Exists(excelPath))
                //  {
                FlUploadcsv.SaveAs(excelPath);
                //  }
                //  else
                //  {
                // ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>createCustomAlert('Selected File is Already Exists')</script>");
                // }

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

                //string connStr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + excelPath + ";Extended Properties=Excel 12.0;";

                string connStr = "";

                if (Path.GetExtension(excelPath) == ".xls")
                {
                    connStr = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + excelPath + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=2\"";
                }
                else if (Path.GetExtension(excelPath) == ".xlsx")
                {
                    connStr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + excelPath + ";Extended Properties='Excel 12.0;HDR=YES;IMEX=1;';";
                }


                using (OleDbConnection excel_con = new OleDbConnection(connStr))
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();

                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * from [" + sheet1 + "]", excel_con))
                    {
                        ds = new DataSet();
                        oda.Fill(ds);
                        Dt = ds.Tables[0];

                      
                       // Dt.AcceptChanges();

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
        try
        {
            if (FlUploadcsv.HasFile)
            {
                string StrSpec_Code = string.Empty;
                string StrTerritory_Code = string.Empty;
                string StrCat_Code = string.Empty;
                string StrCls_Code = string.Empty;
                string strUsername = string.Empty;
                string Doc_Type = string.Empty;
                string StrQua_Code = string.Empty;
                string StrSpec_SName = string.Empty;
                string StrCat_SName = string.Empty;
                string StrCls_SName = string.Empty;
                string StrQua_SName = string.Empty;
                string strUploadMessage = string.Empty;
                int ListerDrCode;
                int selectedCount = CblDoctorCode.Items.Cast<ListItem>().Count(li => li.Selected);
                string Terr_Cat = string.Empty;
                if (Dt.Columns.Count != selectedCount)
                {
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Excel Format is Not Matched');</script>");
                }
                else
                {
                    for (int i = 0; i < Dt.Rows.Count; i++)
                    {
                        DataRow row = Dt.Rows[i];
                        string[] columnNames = Dt.Columns.Cast<DataColumn>()
                                .Select(x => x.ColumnName)
                                .ToArray();

                        var ValuetoReturn = (from Rows in Dt.AsEnumerable()
                                             select Rows[columnNames[0]]).Distinct().ToList();

                        int columnCount = Dt.Columns.Count;
                        string[] columns = new string[columnCount];
                        DB_EReporting db = new DB_EReporting();
                        SalesForce sf = new SalesForce();

                        //   strSf_Code=columns[2].Trim();
                        for (int j = 0; j < columnCount; j++)
                        {
                            columns[j] = row[j].ToString().Trim();
                            DataColumn col = Dt.Columns[j];
                            string strQry = "select Column_Db from Upload_Excel_ColumnNames where Column_Name ='" + col.ColumnName.Trim() + "'";
                            DataSet dtd = db.Exec_DataSet(strQry);
                            if (dtd.Tables[0].Rows.Count > 0)
                            {
                                Dt.Columns[j].ColumnName = dtd.Tables[0].Rows[0]["Column_Db"].ToString();

                                DataSet dsGetLstDocName = new DataSet();
                                Doctor doc = new Doctor();
                                ListedDR lstDR = new ListedDR();
                                if (Dt.Columns[j].ColumnName == "Sf_Code")
                                {
                                    dsSalesForce = sf.getSfCode_Upload(columns[j].Trim(), div_code);
                                    if (dsSalesForce.Tables[0].Rows.Count > 0)
                                    {
                                        strUsername = dsSalesForce.Tables[0].Rows[0][0].ToString();
                                    }

                                }
                                else if (Dt.Columns[j].ColumnName == "Territory_Code")
                                {
                                    DataSet dslstDR = new DataSet();
                                    dslstDR = lstDR.GetTerritory_Upload(columns[j].Trim(), strUsername, div_code);

                                    if (dslstDR.Tables[0].Rows.Count > 0)
                                    {
                                        StrTerritory_Code = dslstDR.Tables[0].Rows[0][0].ToString();
                                    }
                                }
                                else if (Dt.Columns[j].ColumnName == "Doc_Cat_Code")
                                {
                                    DataSet dslstCat = new DataSet();
                                    dslstCat = lstDR.GetDoc_Cat_Code(columns[j].Trim(), div_code);
                                    if (dslstCat.Tables[0].Rows.Count > 0)
                                    {
                                        StrCat_Code = dslstCat.Tables[0].Rows[0][0].ToString();
                                    }
                                }
                                else if (Dt.Columns[j].ColumnName == "Doc_Special_Code")
                                {
                                    DataSet dsSpec = new DataSet();
                                    dsSpec = lstDR.GetCategory_Special_Code(columns[j].Trim(), div_code);
                                    if (dsSpec.Tables[0].Rows.Count > 0)
                                    {
                                        StrSpec_Code = dsSpec.Tables[0].Rows[0][0].ToString();
                                    }
                                }
                            }
                        }






                        int countCol = Dt.Columns.Count;
                        for (int iCol = 0; iCol < countCol; iCol++)
                        {
                            DataColumn col = Dt.Columns[iCol];
                            string strQry = "select Column_Db from Upload_Excel_ColumnNames where Column_Name ='" + col.ColumnName + "'";
                            DataSet dtd = db.Exec_DataSet(strQry);
                            if (dtd.Tables[0].Rows.Count > 0)
                            {
                                Dt.Columns[iCol].ColumnName = dtd.Tables[0].Rows[0]["Column_Db"].ToString();
                            }
                            for (int j = 0; j < Dt.Rows.Count; j++)
                            {

                            }
                        }
                        foreach (DataRow dsrc in Dt.Rows)
                        {

                            string insertcommand = "insert into dbo.Mas_Listeddr" + dbset.TableName + " ";
                            string cols = "";
                            string vals = "";

                            DataRow dr = dbset.NewRow();
                            foreach (DataColumn clm in Dt.Columns)
                            {
                                //dr[clm.ColumnName] = dsrc[clm.ColumnName].ToString();
                                if (cols.Length > 0)
                                {
                                    cols += ",[" + clm.ColumnName + "]";
                                }
                                else
                                {
                                    cols = "[" + clm.ColumnName + "]";
                                }
                                if (vals.Length > 0)
                                {

                                    vals += "," + "'" + dsrc[clm.ColumnName].ToString() + "'";

                                    // vals += "," + "'" + dsrc[clm.ColumnName].ToString() + "'";
                                }
                                else
                                {
                                    vals = "'" + dsrc[clm.ColumnName].ToString() + "'";

                                    //  vals += "," + "'" + Value + "'";

                                    //vals = "'" + dsrc[clm.ColumnName].ToString() + "'";
                                }

                            }


                            //insertcommand += "(Paymonth,Payyear," + cols + ") values(" + ddlMonth.SelectedValue + "," + ddlYear.SelectedValue + "," + vals + ")";
                            //// SqlConnection con = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
                            //cmd = new SqlCommand(insertcommand, con);

                            //// con.Open();
                            //int _res = cmd.ExecuteNonQuery();
                            //ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Uploaded Successfully');</script>");
                            //// con.Close();
                            ////cmdinsert.CommandText = insertcommand;
                            ////cmdinsert.ExecuteNonQuery();
                            //insertcommand = "";

                        }
                        /**
                        DataSet dslstCls = new DataSet();
                        dslstCls = lstDR.GetClass_Code(columns[16].Trim(), div_code);
                        if (dslstCls.Tables[0].Rows.Count > 0)
                        {
                            StrCls_Code = dslstCls.Tables[0].Rows[0][0].ToString();
                        }
                        conn.Open();

                        Territory terr = new Territory();
                        int terrcode = terr.GetterrCode();
                        if (dslstDR.Tables[0].Rows.Count == 0)
                        {
                            int number = 0;
                            if (int.TryParse(columns[13].ToString().Trim(), out number))
                            {
                                Terr_Cat = columns[13].ToString().Trim();
                            }
                            else
                            {
                                Terr_Cat = "1";
                            }
                            //string strQry = "insert into Mas_Territory_Creation (Territory_Code,Territory_Name,Territory_Cat,Territory_Sname,division_code, " +
                            //    " SF_Code,Territory_Active_Flag,Created_date) " +
                            //    " VALUES('" + terrcode + "', '" + columns[12].Trim() + "' , '" + Terr_Cat + "' , null, " +
                            //    " '" + div_code + "', '" + strUsername + "', 0, getdate())";
                            //SqlCommand cmd1 = new SqlCommand(strQry, conn);
                            //cmd1.ExecuteNonQuery();
                        }

                        DataSet dsTerritory = new DataSet();
                        string strTerritoryName = "";
                        dsTerritory = lstDR.getListedDr_TerritoryName(columns[12].Trim(), strUsername);
                        if (dsTerritory.Tables[0].Rows.Count > 0)
                        {
                            strTerritoryName = dsTerritory.Tables[0].Rows[0][0].ToString();
                        }

                        //if (chkDeact.Checked == true)
                        //{
                        //    conn.Open();
                        //    string sql = "update Mas_ListedDr set ListedDr_Active_Flag = 1,listeddr_deactivate_date = getdate() where ListedDr_Active_Flag =0 and Division_Code = '" + div_code + "' and SF_Code = '" + strUsername + "' ";
                        //    SqlCommand cmd = new SqlCommand(sql, conn);
                        //    cmd.ExecuteNonQuery();
                        //    conn.Close();
                        //}

                        dsGetLstDocName = doc.getDocLstName(columns[2].Trim(), div_code, columns[3], strUsername, strTerritoryName, columns[9].Trim(), StrSpec_Code, StrCat_Code, StrCls_Code);
                        if (dsGetLstDocName.Tables[0].Rows.Count == 0 && columns[1] != "" && columns[1] != "0")
                        {


                            DataSet dslstSpec = new DataSet();
                            dslstSpec = lstDR.GetCategory_Special_Code(columns[14].Trim(), div_code);
                            if (dslstSpec.Tables[0].Rows.Count > 0)
                            {
                                StrSpec_Code = dslstSpec.Tables[0].Rows[0][0].ToString();
                                StrSpec_SName = dslstSpec.Tables[0].Rows[0][1].ToString();
                            }
                            //  DataSet dslstCat = new DataSet();
                            dslstCat = lstDR.GetDoc_Cat_Code(columns[15].Trim(), div_code);
                            if (dslstCat.Tables[0].Rows.Count > 0)
                            {
                                StrCat_Code = dslstCat.Tables[0].Rows[0][0].ToString();
                                StrCat_SName = dslstCat.Tables[0].Rows[0][1].ToString();
                            }


                            // DataSet dslstCls = new DataSet();
                            dslstCls = lstDR.GetClass_Code(columns[16].Trim(), div_code);
                            if (dslstCls.Tables[0].Rows.Count > 0)
                            {
                                StrCls_Code = dslstCls.Tables[0].Rows[0][0].ToString();
                                StrCls_SName = dslstCls.Tables[0].Rows[0][1].ToString();
                            }

                            DataSet dslstQua = new DataSet();
                            dslstQua = lstDR.GetQua_Upload(columns[9].Trim(), div_code);
                            if (dslstQua.Tables[0].Rows.Count > 0)
                            {
                                StrQua_Code = dslstQua.Tables[0].Rows[0][0].ToString();
                                StrQua_SName = dslstQua.Tables[0].Rows[0][1].ToString();
                            }



                            if ((dsSalesForce.Tables[0].Rows.Count > 0) && (dslstSpec.Tables[0].Rows.Count > 0) && (dslstCat.Tables[0].Rows.Count > 0) && (dslstCls.Tables[0].Rows.Count > 0))
                            {
                                if (dslstQua.Tables[0].Rows.Count == 0)
                                {
                                    ListedDR objQua = new ListedDR();
                                    int Doc_QuaCode = objQua.GetQua_code();


                                    //string strQry1 = "INSERT INTO Mas_Doc_Qualification(Doc_QuaCode,Division_Code,Doc_QuaSName,Doc_QuaName,Doc_Qua_ActiveFlag,Created_Date,LastUpdt_Date)" +
                                    //         "values('" + Doc_QuaCode + "','" + div_code + "', '" + columns[9].Trim() + "' , '" + columns[9].Trim() + "' ,0,getdate(),getdate())";
                                    //SqlCommand cmd2 = new SqlCommand(strQry1, conn);
                                    //cmd2.ExecuteNonQuery();

                                }
                                dslstQua = lstDR.GetQua_Upload(columns[9].Trim(), div_code);
                                if (dslstQua.Tables[0].Rows.Count > 0)
                                {
                                    StrQua_Code = dslstQua.Tables[0].Rows[0][0].ToString();
                                    StrQua_SName = dslstQua.Tables[0].Rows[0][1].ToString();
                                }



                                dslstDR = lstDR.GetTerritory_Upload(columns[12].Trim(), strUsername, div_code);
                                if (dslstDR.Tables[0].Rows.Count > 0)
                                {
                                    StrTerritory_Code = dslstDR.Tables[0].Rows[0][0].ToString();
                                }
                                //columns[2] = columns[2].Replace("  ", " ");
                                DateTime dtDob = new DateTime();
                                string dtDocDow = "";
                                string dtDocDob = "";

                                if (columns[6].Trim() != "")
                                {
                                    dtDob = Convert.ToDateTime(columns[6].Trim());
                                    dtDocDob = dtDob.Month + "-" + dtDob.Day + "-" + dtDob.Year;
                                }
                                if (columns[7].Trim() != "")
                                {
                                    DateTime dtDow = new DateTime();
                                    dtDow = Convert.ToDateTime(columns[7].Trim());
                                    dtDocDow = dtDow.Month + "-" + dtDow.Day + "-" + dtDow.Year;
                                }
                                ListedDR objListedDR = new ListedDR();
                                //ListerDrCode = objListedDR.GetListedDrCode();
                                //string sql = "insert into Mas_ListedDr (ListedDrCode,SF_Code,ListedDr_Name,ListedDr_Address1,ListedDr_Hospital,Hospital_Address,ListedDr_DOB,ListedDr_DOW, ListedDr_Email,Doc_QuaCode,ListedDr_Phone,ListedDr_Mobile,Territory_Code,Doc_Special_Code,Doc_Cat_Code,Doc_ClsCode, ListedDr_Active_Flag, ListedDr_Created_Date, division_code,Visit_Hours,visit_days,ListedDr_Sl_No,SLVNo,LastUpdt_Date, Doc_Type,Doc_Cat_ShortName,Doc_Spec_ShortName,Doc_Qua_Name,Doc_Class_ShortName, Doctor_POB, ListedDr_Sex, No_of_Visit, State_Code, visit_Session,Visit_Freq, ListedDr_Fax,ListedDr_website ) ";
                                //sql += "VALUES('" + ListerDrCode + "', '" + strUsername + "', '" + columns[2].Trim() + "', '" + columns[3].Trim() + "','" + columns[4] + "','" + columns[5] + "','" + dtDocDob + "','" + dtDocDow + "','" + columns[8] + "','" + StrQua_Code + "','" + columns[10] + "','" + columns[11] + "', '" + StrTerritory_Code + "', '" + StrSpec_Code + "','" + StrCat_Code + "', '" + StrCls_Code + "', 0, getdate(),'" + div_code + "', '','','" + ListerDrCode + "' ,'" + ListerDrCode + "',getdate(), '','" + StrCat_SName.Trim() + "','" + StrSpec_SName.Trim() + "','" + StrQua_SName.Trim() + "','" + StrCls_SName.Trim() + "', '" + columns[17] + "', '" + columns[18] + "', '" + columns[19] + "', '" + columns[20] + "', '" + columns[21] + "', '" + columns[22] + "', '" + columns[23] + "', '" + columns[24] + "')";
                                //SqlCommand cmd = new SqlCommand(sql, conn);
                                //cmd.ExecuteNonQuery();

                                //strUploadMessage = "Doctor Uploaded Sucessfully";
                                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Doctor Uploaded Sucessfully');</script>");
                                conn.Close();
                            }
                            else
                            {


                                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Doctor List Invalid');</script>");

                                strUploadMessage = "Doctor List Invalid";
                                conn.Close();
                                break;
                            }

   
                        }
                        conn.Close();
     **/
                    }
                }
                // ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Doctor Uploaded Sucessfully');</script>");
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
                string fileName = Server.MapPath("~\\Document\\Listeddr_Bulk_" + div_code + ".xlsx");
                Response.AppendHeader("Content-Disposition", "attachment; filename=Listeddr_Bulk_" + div_code + ".xlsx");
                Response.TransmitFile(fileName);
                Response.End();
           
        }

        catch (Exception ex)
        {

            // lblMessage.Text = ex.Message;

        }
    }



    protected void btnGen_Click(object sender, EventArgs e)
    {
        btnGen.Enabled = false;
        CblDoctorCode.Enabled = false;
        int number = CblDoctorCode.Items.Count;
        int iReturn = -1;
        StringBuilder sw = new StringBuilder();
        string col_names = string.Empty;
        string col_db = string.Empty;
        string slno=string.Empty;
        SqlConnection con = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
        con.Open();
        for (int i = 0; i < number; i++)
        {
            if (CblDoctorCode.Items[i].Selected == true)
            {
                dst.Columns.Add(CblDoctorCode.Items[i].ToString());
                col_names += CblDoctorCode.Items[i].ToString() + ',';
                col_db += CblDoctorCode.Items[i].Value + ',';
            }

        }
        DB_EReporting db = new DB_EReporting();

        string strQry = "SELECT isnull(Max(Trans_Sl_No)+1,'1') Trans_Sl_No from Mas_Listeddoctor_Upload";

        DataSet ds = db.Exec_DataSet(strQry);

        slno = ds.Tables[0].Rows[0][0].ToString();

        string file=" Listeddr_Bulk_" + div_code + ".xlsx";
        string strQry2 = "insert into Mas_Listeddoctor_Upload (Trans_Sl_No,Division_Code,Upload_File_Name,Created_Date,Active_Flag,Column_Name,Column_Db) " +
                         " VALUES('" + slno + "', '" + div_code + "' , '"+ file + "', getdate(),0, " +
                         " '" + col_names + "','" + col_db + "')";
        SqlCommand cmd1 = new SqlCommand(strQry2, con);
        cmd1.ExecuteNonQuery();

        con.Close();
        System.IO.StringWriter tw = new System.IO.StringWriter();
        System.Web.UI.HtmlTextWriter hw = new System.Web.UI.HtmlTextWriter(tw);
        DataGrid dgGrid = new DataGrid();

        dgGrid.BorderWidth = Unit.Pixel(1);
        dgGrid.BorderColor = System.Drawing.Color.Black;
        dgGrid.BackColor = System.Drawing.Color.LightBlue;
        dgGrid.GridLines = GridLines.Both;
        dgGrid.CellPadding = 1;


        //ds.Columns.Add("PayS_Month");
        //ds.Columns.Add("PayS_Year");

        dgGrid.DataSource = dst;

        dgGrid.DataBind();


        hw.Write("<html xmlns:o=\"urn:schemas-microsoft-com:office:office\" ");
        hw.Write("xmlns:x=\"urn:schemas-microsoft-com:office:excel\" ");
        hw.Write("xmlns=\"http://www.w3.org/TR/REC-html40\"> ");
        hw.Write("<head> ");
        hw.Write("<!--[if gte mso 9]><xml> ");
        hw.Write("<x:ExcelWorkbook> ");
        hw.Write("<x:ExcelWorksheets> ");
        hw.Write("<x:ExcelWorksheet> ");
        hw.Write("<x:Name>Sheet1</x:Name> ");
        hw.Write("<x:WorksheetOptions> ");
        hw.Write("<x:Selected/> ");
        hw.Write("<x:ProtectContents>False</x:ProtectContents> ");
        hw.Write("<x:ProtectObjects>False</x:ProtectObjects> ");
        hw.Write("<x:ProtectScenarios>False</x:ProtectScenarios> ");
        hw.Write("</x:WorksheetOptions> ");
        hw.Write("</x:ExcelWorksheet> ");
        hw.Write("</x:ExcelWorksheets> ");
        hw.Write("</x:ExcelWorkbook> ");
        hw.Write("</xml><![endif]--> ");
        hw.Write("</head>");
        hw.WriteLine("");

        StringBuilder sb = new StringBuilder();
        dgGrid.RenderControl(hw);
        //string FileName = Server.MapPath("~/Upload_Document/PaySlip_" + div_code + ".xlsx");
        //Request.Files["xlsFile"].SaveAs(FileName);
        // string path = Server.MapPath("~/Document/");
        // System.IO.FileInfo objFileInfo = new System.IO.FileInfo(path);
        //  objFileInfo.IsReadOnly = false;
        //if (!Directory.Exists(path))

        // {           
        //    Directory.CreateDirectory(path);       
        //}
        //if (File.Exists(@"~/Document/PaySlip_" + div_code + ".xlsx"))
        //{
        //    string file_Path = @"~/Document/PaySlip_" + div_code + ".xlsx";
        //    File.Delete(file_Path);
        //}
        //using (StringWriter sw1 = new StringWriter(sb))       
        //{           
        //    using (HtmlTextWriter hw1 = new HtmlTextWriter(sw1))           
        //    {
        //        StreamWriter writer = File.AppendText(path + "PaySlip_" + div_code + ".xlsx");

        //        hw1.BeginRender();                             
        //        string html = sb.ToString();           
        //        writer.WriteLine(html);
        //    }     
        //}


        //  Response.ContentType = "application/vnd.ms-excel";
        //Response.ContentType = "application/application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

        //  Response.AppendHeader("Content-Disposition",
        //                        "attachment; filename= PaySlip_" + div_code + ".xls");
        //  System.IO.FileInfo objFileInfo1 = new System.IO.FileInfo(path);
        //  objFileInfo1.IsReadOnly = false;
     
        using (XLWorkbook wb = new XLWorkbook())
        {
            wb.Worksheets.Add(dst, "Sheet1");
            Response.Clear();
            Response.Buffer = true;
            Response.Charset = "";
            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            Response.AddHeader("content-disposition", "attachment;filename=" + "Listeddr_Bulk_" + div_code + ".xlsx");
            string filePath =  "Listeddr_Bulk_" + div_code + ".xlsx";
           
            //add your destination folder
           
            using (MemoryStream MyMemoryStream = new MemoryStream())
            {
                wb.SaveAs(MyMemoryStream);
                FileStream fileStream = new FileStream(Server.MapPath("~/Document/Listeddr_Bulk_" + div_code + ".xlsx"), FileMode.Create, FileAccess.Write, FileShare.Write);
                
                //MyMemoryStream.WriteTo(Response.OutputStream);
                //Response.Flush();
                //Response.End();

                MyMemoryStream.WriteTo(fileStream);
                fileStream.Close();
                MyMemoryStream.WriteTo(Response.OutputStream);
                MyMemoryStream.Close();
            
               Response.Flush();
                Response.End();
            }
            //System.IO.FileInfo objFileInfo1 = new System.IO.FileInfo(path);
            //objFileInfo1.IsReadOnly = false;
        }


        //      this.EnableViewState = false;

        Response.Write(tw.ToString());
        Response.End();
        //ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Excel Genereated Successfully');window.location='Listeddr_BulkUpload_Dynamic.aspx'</script>");
        //  getFile();
    }

    protected void lnkDelete_Click(object sender, EventArgs e)
    {
        
        string path = Server.MapPath("~/Document/Listeddr_Bulk_" + div_code + ".xlsx");
        FileInfo file = new FileInfo(path);
        if (file.Exists)//check file exsit or not  
        {
            file.Delete();
          
        }
        else
        {
           
        }
        SqlConnection con = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
        con.Open();
        string strQry2 = "Update Mas_Listeddoctor_Upload set Active_Flag=1,Updated_Date =getdate()  where Division_code='" + div_code + "' and Active_Flag=0";
        SqlCommand cmd1 = new SqlCommand(strQry2, con);
        cmd1.ExecuteNonQuery();


        //CblDoctorCode.ClearSelection();
        //foreach (ListItem item in CblDoctorCode.Items)
        //{
        //    if ((item.Value) == "ListedDr_Name" || (item.Value) == "Sf_Code" || (item.Value) == "Territory_Code" || (item.Value) == "Cluster_Name" || (item.Value) == "Doc_Special_Code" || (item.Value) == "Doc_Cat_Code")
        //    {
        //        item.Selected = true;
        //        item.Enabled = false;
        //        item.Attributes.Add("class", "border1");
        //    }
        //    else
        //    {
        //        item.Enabled = true;
        //    }
        //}
        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Excel Deleted Successfully');window.location='Listeddr_BulkUpload_Dynamic.aspx'</script>");
        con.Close();
        lnkDelete.Enabled = false;
    }
}