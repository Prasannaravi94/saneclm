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
public partial class MasterFiles_Options_CommonDr_Upload : System.Web.UI.Page
{
    string div_code = string.Empty;
    DataSet dsSalesForce = new DataSet();
    string strSf_Code = string.Empty;
    DataTable dtListed = null;
    DataSet dsListedDR = null;
    string sfCode = string.Empty;
    string Terr_Cat = string.Empty;
    SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
    DataSet ds = new DataSet();
    DataTable Dt = new DataTable();
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        sfCode = Session["sf_code"].ToString();
        if (!Page.IsPostBack)
        {
            menu1.Title = this.Page.Title;
           // menu1.FindControl("btnBack").Visible = false;
            //FillReporting();
            FillSpl();
            FillCat();
            FillCls();
        }
    }
    private void ImporttoDatatable()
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
                int CommonDrCode;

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

                    //dsSalesForce = sf.getSfCode_Upload(columns[1].Trim(),div_code);
                    //if (dsSalesForce.Tables[0].Rows.Count > 0)
                    //{
                    //    strUsername = dsSalesForce.Tables[0].Rows[0][0].ToString();
                    //}

                    //DataSet dslstDR = new DataSet();
                    //dslstDR = lstDR.GetTerritory_Upload(columns[12].Trim(), strUsername, div_code);

                    //if (dslstDR.Tables[0].Rows.Count > 0)
                    //{
                    //    StrTerritory_Code = dslstDR.Tables[0].Rows[0][0].ToString();
                    //}
                    //DataSet dslstCat = new DataSet();
                    //dslstCat = lstDR.GetDoc_Cat_Code(columns[15].Trim(), div_code);
                    //if (dslstCat.Tables[0].Rows.Count > 0)
                    //{
                    //    StrCat_Code = dslstCat.Tables[0].Rows[0][0].ToString();
                    //}

                    //DataSet dsSpec = new DataSet();
                    //dsSpec = lstDR.GetCategory_Special_Code(columns[14].Trim(), div_code);
                    //if (dsSpec.Tables[0].Rows.Count > 0)
                    //{
                    //    StrSpec_Code = dsSpec.Tables[0].Rows[0][0].ToString();
                    //}

                    //DataSet dslstCls = new DataSet();
                    //dslstCls = lstDR.GetClass_Code(columns[16].Trim(), div_code);
                    //if (dslstCls.Tables[0].Rows.Count > 0)
                    //{
                    //    StrCls_Code = dslstCls.Tables[0].Rows[0][0].ToString();
                    //}
                    //conn.Open();
                    //Territory terr = new Territory();
                    //int terrcode = terr.GetterrCode();
                    //if (dslstDR.Tables[0].Rows.Count == 0)
                    //{
                    //    if (columns[12].Trim() != "")
                    //    {
                    //        int number = 0;
                    //        if (int.TryParse(columns[13].ToString().Trim(), out number))
                    //        {
                    //            Terr_Cat = columns[13].ToString().Trim();
                    //        }
                    //        else
                    //        {
                    //            Terr_Cat = "1";
                    //        }
                    //        string strQry = "insert into Mas_Territory_Creation (Territory_Code,Territory_Name,Territory_Cat,Territory_Sname,division_code, " +
                    //            " SF_Code,Territory_Active_Flag,Created_date,Alias_Name) " +
                    //            " VALUES('" + terrcode + "', '" + columns[12].Replace(",", "/").ToString().Trim() + "' , '" + Terr_Cat + "' , null, " +
                    //            " '" + div_code + "', '" + strUsername + "', 0, getdate(),'" + columns[26].Trim() + "')";
                    //        SqlCommand cmd1 = new SqlCommand(strQry, conn);
                    //        cmd1.CommandTimeout = 600;
                    //        cmd1.ExecuteNonQuery();
                    //    }
                    //}

                    //DataSet dsTerritory = new DataSet();
                    //string strTerritoryName = "";
                    //dsTerritory = lstDR.getListedDr_TerritoryName(columns[12].Trim(), strUsername);
                    //if (dsTerritory.Tables[0].Rows.Count > 0)
                    //{
                    //    strTerritoryName = dsTerritory.Tables[0].Rows[0][0].ToString();
                    //}

                    //if (chkDeact.Checked == true)
                    //{
                    //    conn.Open();
                    //    string sql = "update Mas_ListedDr set ListedDr_Active_Flag = 1,listeddr_deactivate_date = getdate() where ListedDr_Active_Flag =0 and Division_Code = '" + div_code + "' and SF_Code = '" + strUsername + "' ";
                    //    SqlCommand cmd = new SqlCommand(sql, conn);
                    //    cmd.ExecuteNonQuery();
                    //    conn.Close();
                    //}

                    //dsGetLstDocName = doc.getDocLstName(columns[2], div_code, columns[3], strUsername, strTerritoryName, columns[9].Trim(), StrSpec_Code, StrCat_Code, StrCls_Code);
                    //if (dsGetLstDocName.Tables[0].Rows.Count == 0 && columns[1] != "" && columns[1] != "0")
                    //{


                    //  DataSet dslstSpec = new DataSet();
                    //  dslstSpec = lstDR.GetCategory_Special_Code(columns[14], div_code);
                    //  if (dslstSpec.Tables[0].Rows.Count > 0)
                    //  {
                    //      StrSpec_Code = dslstSpec.Tables[0].Rows[0][0].ToString();
                    //      StrSpec_SName = dslstSpec.Tables[0].Rows[0][1].ToString();
                    //  }
                    ////  DataSet dslstCat = new DataSet();
                    //  dslstCat = lstDR.GetDoc_Cat_Code(columns[15], div_code);
                    //  if (dslstCat.Tables[0].Rows.Count > 0)
                    //  {
                    //      StrCat_Code = dslstCat.Tables[0].Rows[0][0].ToString();
                    //      StrCat_SName = dslstCat.Tables[0].Rows[0][1].ToString();
                    //  }


                    // // DataSet dslstCls = new DataSet();
                    //  dslstCls = lstDR.GetClass_Code(columns[16], div_code);
                    //  if (dslstCls.Tables[0].Rows.Count > 0)
                    //  {
                    //      StrCls_Code = dslstCls.Tables[0].Rows[0][0].ToString();
                    //      StrCls_SName = dslstCls.Tables[0].Rows[0][1].ToString();
                    //  }
                    conn.Open();
                    DataSet dslstQua = new DataSet();
                    dslstQua = lstDR.GetQua_Upload(columns[4].Trim(), div_code);
                    if (dslstQua.Tables[0].Rows.Count > 0)
                    {
                        StrQua_Code = dslstQua.Tables[0].Rows[0][0].ToString();
                        StrQua_SName = dslstQua.Tables[0].Rows[0][1].ToString();
                    }



                    //if ((dsSalesForce.Tables[0].Rows.Count > 0) && (dslstSpec.Tables[0].Rows.Count > 0) && (dslstCat.Tables[0].Rows.Count > 0) && (dslstCls.Tables[0].Rows.Count > 0) )
                    //{

                    if (dslstQua.Tables[0].Rows.Count == 0)
                    {
                        ListedDR objQua = new ListedDR();
                        int Doc_QuaCode = objQua.GetQua_code();
                        if (columns[4].Trim() != "")
                        {
                            string strQry1 = "INSERT INTO Mas_Doc_Qualification(Doc_QuaCode,Division_Code,Doc_QuaSName,Doc_QuaName,Doc_Qua_ActiveFlag,Created_Date,LastUpdt_Date)" +
                                         "values('" + Doc_QuaCode + "','" + div_code + "', '" + columns[4].Trim() + "' , '" + columns[4].Trim() + "' ,0,getdate(),getdate())";
                            SqlCommand cmd2 = new SqlCommand(strQry1, conn);

                            cmd2.CommandTimeout = 600;
                            cmd2.ExecuteNonQuery();
                        }
                    }
                    dslstQua = lstDR.GetQua_Upload(columns[4].Trim(), div_code);
                    if (dslstQua.Tables[0].Rows.Count > 0)
                    {
                        StrQua_Code = dslstQua.Tables[0].Rows[0][0].ToString();
                        StrQua_SName = dslstQua.Tables[0].Rows[0][1].ToString();
                    }



                    //dslstDR = lstDR.GetTerritory_Upload(columns[12], strUsername, div_code);
                    //if (dslstDR.Tables[0].Rows.Count > 0)
                    //{
                    //    StrTerritory_Code = dslstDR.Tables[0].Rows[0][0].ToString();
                    //}
                    //// columns[2] = columns[2].Replace("  ", " ");
                    // DateTime dtDob =new DateTime();
                    //string dtDocDow ="";
                    //string dtDocDob="";

                    // if (columns[6].Trim() != "")
                    // {
                    //     dtDob = Convert.ToDateTime(columns[6].Trim());
                    //      dtDocDob= dtDob.Month + "-" + dtDob.Day + "-" + dtDob.Year;
                    // }
                    // if (columns[7].Trim() != "")
                    // {
                    //     DateTime dtDow = new DateTime();
                    //     dtDow = Convert.ToDateTime(columns[7].Trim());
                    //     dtDocDow = dtDow.Month + "-" + dtDow.Day + "-" + dtDow.Year;
                    // }
                    //if (dsTerritory.Tables[0].Rows.Count > 0)
                    //{

                    ListedDR objListedDR = new ListedDR();
                    CommonDrCode = objListedDR.GetCommonDrCode();

                    string sql = "insert into mas_common_drs (C_Doctor_Code,C_Doctor_Name,C_Doctor_Address,C_Doctor_Mobile,C_Doctor_Qual_Name,Qual_Short_Name,C_Doctor_Cls_Name,C_Doctor_Spl_Name,Speciality_Short_Name,C_Doctor_Cat_Name,C_Doctor_HQ,Email_ID,Drs_City,State,Drs_Registration_No,Pincode,Remarks_1,Remarks_2,Remarks_3,C_Active_Flag,C_Created_Date,C_Approved_Date,C_Div_Code,Ref_No,Allocated_IDs) ";
                    sql += "VALUES('" + CommonDrCode + "', '" + columns[1].Trim() + "', '" + columns[2].Trim() + "', '" + columns[3].Trim() + "','" + StrQua_SName.Trim() + "','" + StrQua_SName.Trim() + "','" + columns[5].Trim() + "','" + columns[6].Trim() + "','" + columns[6].Trim() + "','" + columns[7].Trim() + "','" + columns[8].Trim() + "','" + columns[9].Trim() + "','" + columns[10].Trim() + "','" + columns[11].Trim() + "', '" + columns[12].Trim() + "', '" + columns[13].Trim() + "','" + columns[14].Trim() + "', '" + columns[15].Trim() + "', '" + columns[16].Trim() + "', 0, getdate(), getdate(),'" + div_code + "','" + CommonDrCode + "','')";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.CommandTimeout = 600;
                    cmd.ExecuteNonQuery();

                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Doctor Uploaded Sucessfully');</script>");
                    conn.Close();
                    //}
                    //else
                    //{
                    //    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Unable to Upload');</script>");
                    //    conn.Close();
                    //}

                    //}
                    //else
                    //{


                    //    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Doctor List Invalid');</script>");

                    //    strUploadMessage = "Doctor List Invalid";
                    //    conn.Close();
                    //    break;
                    //}


                    // }


                }
                //  ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Doctor Uploaded Sucessfully');</script>");
            }

        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
    }
    //protected void chkDeact_CheckedChanged(object sender, EventArgs e)
    //{

    //}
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
            string fileName = Server.MapPath("~\\Document\\UPL_Common_Doctor.xls");
            Response.AppendHeader("Content-Disposition", "attachment; filename=UPL_Common_Doctor.xls");
            Response.TransmitFile(fileName);
            Response.End();

        }

        catch (Exception ex)
        {

            // lblMessage.Text = ex.Message;

        }
    }


    private void FillSpl()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.Speciality_doc(div_code);
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            rptSpec.DataSource = dsListedDR;
            rptSpec.DataBind();
        }
        else
        {
            rptSpec.DataSource = dsListedDR;
            rptSpec.DataBind();
        }

    }
    private void FillCls()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.Class_doc(div_code);
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            rptcls.DataSource = dsListedDR;
            rptcls.DataBind();
        }
        else
        {
            rptcls.DataSource = dsListedDR;
            rptcls.DataBind();
        }

    }

    private void FillCat()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.Category_doc(div_code);
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            rptCat.DataSource = dsListedDR;
            rptCat.DataBind();
        }

    }
}