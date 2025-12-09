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
using System.Collections;
using System.Text;

public partial class MasterFiles_Options_Upload_Hospital : System.Web.UI.Page
{
    string dspstr = string.Empty;
    string div_code = string.Empty;
    DataSet dsSalesForce = new DataSet();
    bool errupl = true;
    string sfall = string.Empty;
    string sfCode = string.Empty;
    string Username = string.Empty;
    SqlCommand cmd1;
    string str1 = "";
     
    SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
    DataSet ds;
    DataTable Dt;
    protected void Page_Load(object sender, EventArgs e)
    {
        sfall = Session["sf_code"].ToString();
        div_code = Session["div_code"].ToString();
        //  sfCode = Session["sf_code"].ToString();
        if (!Page.IsPostBack)
        {
            menu1.Title = this.Page.Title;
            //menu1.FindControl("btnBack").Visible = false;
            //FillReporting();  
        }
        hHeading.InnerText = Page.Title;
        displbl.Text = "";
        errdiv.Visible = false;
        errstatus();
    }
    private void errstatus()
    {
        conn.Open();
        str1 = "Select ROW_NUMBER() OVER(ORDER BY Hospital_Code_Upl) row_num,UsrDfd_UserName,UserName,Hospital_Name,Territory_Name,City,No_of_Drs_Available_in_HOSP_Err,No_of_Drs_Available_in_HOSP,No_of_Drs_In_our_List_Err,No_of_Drs_In_our_List,No_of_Beds_GEN_Err,No_of_Beds_GEN,No_of_Beds_CCU_Err,No_of_Beds_CCU,IsNull(Hospital_Name_Mas,'')Hospital_Name_Mas,case when IsNull(Error_Status,'')='' then 'error' else  Error_Status end  Error_Status,rwcnt from(Select distinct IsNull(MS.UsrDfd_UserName,'error')UsrDfd_UserName,IsNull(TR.Territory_Name, 'error')Territory_Name,case when HU.No_of_Drs_Available_in_HOSP = '' then '0' else case when ISNUMERIC(HU.No_of_Drs_Available_in_HOSP)= 0 then 'error' else cast(HU.No_of_Drs_Available_in_HOSP as varchar) end end No_of_Drs_Available_in_HOSP_Err,HU.No_of_Drs_Available_in_HOSP ,case when HU.No_of_Drs_In_our_List = '' then '0' else case when ISNUMERIC(HU.No_of_Drs_In_our_List)= 0 then 'error' else cast(HU.No_of_Drs_In_our_List as varchar) end end No_of_Drs_In_our_List_Err,HU.No_of_Drs_In_our_List ,case when HU.No_of_Beds_GEN = '' then '0' else case when ISNUMERIC(HU.No_of_Beds_GEN)= 0 then 'error' else cast(HU.No_of_Beds_GEN as varchar) end end No_of_Beds_GEN_Err,HU.No_of_Beds_GEN ,case when HU.No_of_Beds_CCU = '' then '0' else case when ISNUMERIC(HU.No_of_Beds_CCU)= 0 then 'error' else cast(HU.No_of_Beds_CCU as varchar) end end No_of_Beds_CCU_Err, HU.No_of_Beds_CCU,HU.UserName,HU.Hospital_Name,HU.City,HU.Hospital_Code_Upl,Replace(IsNull(MH.Hospital_Name,''),' ','') Hospital_Name_Mas,case when Replace(IsNull(MH.Hospital_Name,''),' ','')<>'' then 'Already Exists' end  Error_Status,rwcnt=(Select count(distinct Hospital_Code_Upl) from Mas_Hospital_Upload where UserName=HU.UserName and City=HU.City and Hospital_Name=HU.Hospital_Name) from Mas_Hospital_Upload HU left outer join Mas_Salesforce MS on HU.UserName = MS.UsrDfd_UserName left outer join Mas_Territory_Creation TR on TR.Territory_Name = HU.City  and TR.Division_Code=HU.Division_Code and TR.SF_Code=MS.Sf_Code left outer join Mas_Hospital MH on MH.Hospital_Name = HU.Hospital_Name and MH.City = TR.Territory_Name and MH.sf_code = MS.Sf_Code and MH.Hospital_Active_Flag=0 where HU.Sess_Id = '" + sfall + "' and HU.Division_Code = '" + div_code + "' ) as p where(Ltrim(Rtrim(Hospital_Name))='' or UsrDfd_UserName = 'error' or Territory_Name = 'error' or No_of_Drs_Available_in_HOSP = 'error' or No_of_Drs_In_our_List = 'error' or No_of_Beds_GEN = 'error' or No_of_Beds_CCU = 'error' or Hospital_Name_Mas!='' or rwcnt>1)";
        cmd1 = new SqlCommand(str1, conn);
        //Response.Write(str1);
        DataTable tbl1 = new DataTable();
        DataSet ds1 = new DataSet();
        tbl1.Load(cmd1.ExecuteReader());
        ds1.Clear();
        ds1.Tables.Add(tbl1);
        conn.Close();
        if (ds1.Tables[0].Rows.Count > 0)
        {
            grd1.DataSource = ds1;
            grd1.DataBind();
            errupl = false;
            errdiv.Visible = true;
            displbl.Text = "Upload Error!!! Check Error List";
        }

    }
    private void chkuplstatus()
    {
        string insdel = "";
        conn.Open();
        if (idmode.SelectedValue == "Insert")
        {
            insdel = " or Hospital_Name_Mas!=''";
        }
        if (idmode.SelectedValue == "Insert")
        {
            str1 = "Select ROW_NUMBER() OVER(ORDER BY Hospital_Code_Upl) row_num,UsrDfd_UserName,UserName,Hospital_Name,Territory_Name,City,No_of_Drs_Available_in_HOSP_Err,No_of_Drs_Available_in_HOSP,No_of_Drs_In_our_List_Err,No_of_Drs_In_our_List,No_of_Beds_GEN_Err,No_of_Beds_GEN,No_of_Beds_CCU_Err,No_of_Beds_CCU,IsNull(Hospital_Name_Mas,'')Hospital_Name_Mas," +
                "case when IsNull(Error_Status,'')='' then 'error' else  Error_Status end  Error_Status,rwcnt from(Select distinct IsNull(MS.UsrDfd_UserName,'error')UsrDfd_UserName,IsNull(TR.Territory_Name, 'error')Territory_Name," +
                "case when HU.No_of_Drs_Available_in_HOSP = '' then '0' else case when ISNUMERIC(HU.No_of_Drs_Available_in_HOSP)= 0 then 'error' " +
                "else cast(HU.No_of_Drs_Available_in_HOSP as varchar) end end No_of_Drs_Available_in_HOSP_Err,HU.No_of_Drs_Available_in_HOSP ,case when HU.No_of_Drs_In_our_List = '' then '0' else case when ISNUMERIC(HU.No_of_Drs_In_our_List)= 0 then 'error' else cast(HU.No_of_Drs_In_our_List as varchar) end end No_of_Drs_In_our_List_Err,HU.No_of_Drs_In_our_List ," +
                "case when HU.No_of_Beds_GEN = '' then '0' else case when ISNUMERIC(HU.No_of_Beds_GEN)= 0 then 'error' else cast(HU.No_of_Beds_GEN as varchar) end end No_of_Beds_GEN_Err,HU.No_of_Beds_GEN ,case when HU.No_of_Beds_CCU = '' then '0' else case when ISNUMERIC(HU.No_of_Beds_CCU)= 0 then 'error' else " +
                "cast(HU.No_of_Beds_CCU as varchar) end end No_of_Beds_CCU_Err, HU.No_of_Beds_CCU,HU.UserName,HU.Hospital_Name,HU.City,HU.Hospital_Code_Upl,Replace(IsNull(MH.Hospital_Name,''),' ','') Hospital_Name_Mas,case when Replace(IsNull(MH.Hospital_Name,''),' ','')<>'' then 'Already Exists' end  Error_Status," +
                "rwcnt=(Select count(distinct Hospital_Code_Upl) from Mas_Hospital_Upload where UserName=HU.UserName and City=HU.City and Hospital_Name=HU.Hospital_Name) from Mas_Hospital_Upload HU left outer join Mas_Salesforce MS on HU.UserName = MS.UsrDfd_UserName left outer join Mas_Territory_Creation TR on " +
                "TR.Territory_Name = HU.City  and TR.Division_Code=HU.Division_Code and TR.SF_Code=MS.Sf_Code left outer join Mas_Hospital MH on MH.Hospital_Name = HU.Hospital_Name " +
                "and MH.City = TR.Territory_Name and MH.sf_code = MS.Sf_Code and MH.Hospital_Active_Flag=0 where HU.Sess_Id = '" + sfall + "' and HU.Division_Code = '" + div_code + "' ) as p where(Ltrim(Rtrim(Hospital_Name))='' or UsrDfd_UserName = 'error' or Territory_Name = 'error' or No_of_Drs_Available_in_HOSP = 'error' or No_of_Drs_In_our_List = 'error' or No_of_Beds_GEN = 'error' or No_of_Beds_CCU = 'error' " + insdel + " or rwcnt>1)";
        }
        else if (idmode.SelectedValue == "Delete_Insert")
        {
            str1 = "Select ROW_NUMBER() OVER(ORDER BY Hospital_Code_Upl) row_num,UsrDfd_UserName,UserName,Hospital_Name,Territory_Name,City,No_of_Drs_Available_in_HOSP_Err,No_of_Drs_Available_in_HOSP,No_of_Drs_In_our_List_Err,No_of_Drs_In_our_List,No_of_Beds_GEN_Err,No_of_Beds_GEN,No_of_Beds_CCU_Err,No_of_Beds_CCU,IsNull(Hospital_Name_Mas,'')Hospital_Name_Mas," +
                "case when IsNull(Error_Status,'')='' then 'error' else  Error_Status end  Error_Status,rwcnt from(Select distinct IsNull(MS.UsrDfd_UserName,'error')UsrDfd_UserName,IsNull(TR.Territory_Name, 'error')Territory_Name,case when HU.No_of_Drs_Available_in_HOSP = '' then '0' else case when ISNUMERIC(HU.No_of_Drs_Available_in_HOSP)= 0 then 'error' else cast(HU.No_of_Drs_Available_in_HOSP as varchar) end end No_of_Drs_Available_in_HOSP_Err,HU.No_of_Drs_Available_in_HOSP ,case when HU.No_of_Drs_In_our_List = '' then '0' else " +
                "case when ISNUMERIC(HU.No_of_Drs_In_our_List)= 0 then 'error' else cast(HU.No_of_Drs_In_our_List as varchar) end end No_of_Drs_In_our_List_Err,HU.No_of_Drs_In_our_List ,case when HU.No_of_Beds_GEN = '' then '0' else " +
                "case when ISNUMERIC(HU.No_of_Beds_GEN)= 0 then 'error' else cast(HU.No_of_Beds_GEN as varchar) end end No_of_Beds_GEN_Err,HU.No_of_Beds_GEN ," +
                "case when HU.No_of_Beds_CCU = '' then '0' else case when ISNUMERIC(HU.No_of_Beds_CCU)= 0 then 'error' else cast(HU.No_of_Beds_CCU as varchar) end end No_of_Beds_CCU_Err, HU.No_of_Beds_CCU,HU.UserName,HU.Hospital_Name,HU.City,HU.Hospital_Code_Upl,'' Hospital_Name_Mas,'' Error_Status," +
                "rwcnt=(Select count(distinct Hospital_Code_Upl) from Mas_Hospital_Upload where UserName=HU.UserName and City=HU.City and Hospital_Name=HU.Hospital_Name) from Mas_Hospital_Upload HU left outer join Mas_Salesforce MS on HU.UserName = MS.UsrDfd_UserName left outer join Mas_Territory_Creation TR on " +
                "TR.Territory_Name = HU.City  and TR.Division_Code=HU.Division_Code and TR.SF_Code=MS.Sf_Code where HU.Sess_Id = '" + sfall + "' and HU.Division_Code = '" + div_code + "' ) as p where(Ltrim(Rtrim(Hospital_Name))='' or UsrDfd_UserName = 'error' or Territory_Name = 'error' or No_of_Drs_Available_in_HOSP = 'error' or No_of_Drs_In_our_List = 'error' or No_of_Beds_GEN = 'error' or No_of_Beds_CCU = 'error' " + insdel + " or rwcnt>1)";
        }
        cmd1 = new SqlCommand(str1, conn);
        DataTable tbl1 = new DataTable();
        DataSet ds1 = new DataSet();
        tbl1.Load(cmd1.ExecuteReader());
        ds1.Clear();
        ds1.Tables.Add(tbl1);
        conn.Close();
        if (ds1.Tables[0].Rows.Count > 0)
        {
            grd1.DataSource = ds1;
            grd1.DataBind();
            errupl = false;
            errdiv.Visible = true;
            displbl.Text = "Upload Error!!! Check Error List";
            try
            {
                if (FlUploadcsv.HasFile)
                {
                    string extension = Path.GetExtension(FlUploadcsv.PostedFile.FileName);
                    string excelPath = Server.MapPath("~/Not_Upl_Document/") + Path.GetFileName(FlUploadcsv.PostedFile.FileName);
                    excelPath = excelPath.Replace(extension, "");
                    extension = ".xls";
                    excelPath = excelPath + "~errhospital~" + DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss").ToString().Replace(":", "-") + "~" + extension;
                    FlUploadcsv.SaveAs(excelPath);
                    if (grd1.Rows.Count > 0)
                    {
                        System.Windows.Forms.SaveFileDialog sfd = new System.Windows.Forms.SaveFileDialog();
                        sfd.Filter = "CSV (*.csv)|*.csv";
                        sfd.FileName = "Output.csv";
                        bool fileError = false;
                        //Response.Write(sfd.ShowDialog() == System.Windows.Forms.DialogResult.OK);
                        /*if (sfd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                        {
                           */
                        if (File.Exists(excelPath))
                            {
                            try
                                {
                                    //File.Delete(sfd.FileName);
                                }
                                catch (IOException ex)
                                {
                                    fileError = true;
                                    //System.Windows.Forms.MessageBox.Show("It wasn't possible to write the data to the disk." + ex.Message);
                                }
                            }
                            if (!fileError)
                            {
                           
                            try
                                {

                                GridViewRow headerRow = grd1.HeaderRow;
                                TableCell hCell = headerRow.Cells[0];
                                hCell.Attributes["style"] = "border-right:0";

                                int columnCount = grd1.Rows[0].Cells.Count;
                                    string columnNames = "";
                                    string[] outputCsv = new string[grd1.Rows.Count + 1];
                                    for (int iv = 0; iv < columnCount; iv++)
                                    {
                                    //if(grd1.Rows[0].Cells[iv].Text.ToString()!= "&nbsp;") { 
                                    //columnNames += grd1.Rows[0].Cells[iv].Text.ToString() + ",";
                                    //}
                                    //else { columnNames += ","; }
                                    //displbl.Text = columnNames;
                                    if(headerRow.Cells[iv].Text.ToString()!= "&nbsp;")
                                    {
                                        columnNames += headerRow.Cells[iv].Text.ToString() + ",";
                                    }else { columnNames += ","; }
                                    //displbl.Text = columnNames;
                                    }
                                    outputCsv[0] += columnNames;

                                    for (int iv = 1; (iv - 1) < grd1.Rows.Count; iv++)
                                    {
                                        for (int j = 0; j < columnCount; j++)
                                        {
                                            if(grd1.Rows[iv - 1].Cells[j].Text.ToString()!= "&nbsp;")
                                            { outputCsv[iv] += grd1.Rows[iv - 1].Cells[j].Text.ToString() + ","; }
                                            else { outputCsv[iv] += ","; }
                                            
                                        }
                                    }
                                //File.WriteAllLines(excelPath, outputCsv, Encoding.UTF8);
                                //System.Windows.Forms.MessageBox.Show("Data Exported Successfully !!!", "Info");
                            }
                                catch (Exception ex)
                                {
                                    //System.Windows.Forms.MessageBox.Show("Error :" + ex.Message);
                                }
                            }
                        //}
                    }
                    //else
                    // {
                    //    System.Windows.Forms.MessageBox.Show("No Record To Export !!!", "Info");
                    //}
                    System.IO.StringWriter sw = new System.IO.StringWriter();
                    System.Web.UI.HtmlTextWriter htw = new System.Web.UI.HtmlTextWriter(sw);
                    // Render grid view control.
                    grd1.RenderControl(htw);
                    // Write the rendered content to a file.
                    string renderedGridView = sw.ToString();
                    //File.WriteAllText(@"E:\Websites\pmcsoftlimited\saneclm.info\E-Report_DotNet\Not_Upl_Document\ExportedFile.xls", renderedGridView);
                    File.WriteAllText(excelPath, renderedGridView);
                    //UpdateFormat(path);
                    dspstr = "<Script language='javascript'>alert('Error!!!.Master Data Mismatch');window.location.href='Upload_Hospital.aspx';</script>";
                    //dspstr = "<Script language='javascript'>alert('Error!!!.Master Data Mismatch');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "Message", dspstr);
                }
            }
            catch (Exception ex)
            {
            }
        }
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Verifies that the control is rendered */
    }
    protected void Gv_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        e.Row.Cells[1].Visible = false;
        e.Row.Cells[4].Visible = false;
        e.Row.Cells[6].Visible = false;
        e.Row.Cells[8].Visible = false;
        e.Row.Cells[10].Visible = false;
        e.Row.Cells[12].Visible = false;
        e.Row.Cells[14].Visible = false;
        if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.BackColor = System.Drawing.Color.Yellow;
            e.Row.Cells[0].Text = "Sl.No";
            e.Row.Cells[2].Text = "UserName";
            e.Row.Cells[3].Text = "Name Of Hospital";
            e.Row.Cells[5].Text = "City / Town";
            e.Row.Cells[7].Text = "No of Drs . Available in HOSP";
            e.Row.Cells[9].Text = "No of Drs . In our List";
            e.Row.Cells[11].Text = "No of Beds GEN";
            e.Row.Cells[13].Text = "No of Beds CCU";
            e.Row.Cells[16].Text = "Duplicate Row";
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.Cells[14].Text.ToString().Trim().Replace(" ","").Replace("&nbsp;", "") != "")
            {
                e.Row.Cells[0].BackColor = System.Drawing.Color.Red;
            }
            if (e.Row.Cells[1].Text.ToString() == "error")
            {
                e.Row.Cells[2].BackColor = System.Drawing.Color.Red;
                 
            }
            if (e.Row.Cells[3].Text.ToString().Trim().Replace(" ", "").Replace("&nbsp;", "") == "")
            {
                e.Row.Cells[3].BackColor = System.Drawing.Color.Red;

            }
            if (e.Row.Cells[4].Text.ToString() == "error")
            {
                 e.Row.Cells[5].BackColor = System.Drawing.Color.Red;
                 
            }
            if (e.Row.Cells[6].Text.ToString() == "error")
            {
               
                e.Row.Cells[7].BackColor = System.Drawing.Color.Red;
            }
            if (e.Row.Cells[8].Text.ToString() == "error")
            {

                e.Row.Cells[9].BackColor = System.Drawing.Color.Red;
            }
            if (e.Row.Cells[10].Text.ToString() == "error")
            {

                e.Row.Cells[11].BackColor = System.Drawing.Color.Red;
            }
            if (e.Row.Cells[12].Text.ToString() == "error")
            {

                e.Row.Cells[13].BackColor = System.Drawing.Color.Red;
            }
            if (e.Row.Cells[16].Text.ToString() != "1")
            {
                e.Row.Cells[16].Text = "Repeated Row";
                e.Row.Cells[16].BackColor = System.Drawing.Color.LightBlue;
            }
            else { e.Row.Cells[16].Text = ""; }
        }

    }
    private void ImporttoDatatable()
    {
        try
        {
            int datacnt = 0;
            if (FlUploadcsv.HasFile)
            {
                string extension = Path.GetExtension(FlUploadcsv.PostedFile.FileName);
                string excelPath = Server.MapPath("~/Upload_Document/") + Path.GetFileName(FlUploadcsv.PostedFile.FileName);
                excelPath = excelPath.Replace(extension, "");
                excelPath = excelPath + "~" + DateTime.Now.ToString("dd-mm-yyyy HH:mm:ss").ToString().Replace(":", "-") + "~" + extension;
                FlUploadcsv.SaveAs(excelPath);

                string conString = string.Empty;
                //string extension = Path.GetExtension(FlUploadcsv.PostedFile.FileName);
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
                bool setstus = true;
                using (OleDbConnection excel_con = new OleDbConnection(conString))
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();

                    //Response.End();
                    //string sheet1 = "Hospital_Details";
                    if (sheet1.ToString() != "Hospital_Details$")
                    {
                        dspstr = "<Script language='javascript'>alert('Wrong!!!!!. Excel Sheet Name');window.location.href='Upload_Hospital.aspx';</script>";
                        ClientScript.RegisterStartupScript(GetType(), "Message", dspstr);
                        setstus = false;
                    }
                    if (setstus == true)
                    {
                        try
                        {
                            using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * from [" + sheet1 + "]", excel_con))
                            {
                                ds = new DataSet();
                                oda.Fill(ds);
                                Dt = ds.Tables[0];
                                //objAdapter1.Fill(ds);
                                //Dt = ds.Tables[0];
                                //conn.Open();

                                DataTable tbl = new DataTable();
                                tbl.Columns.Add(new DataColumn("Division_Code", typeof(int)));
                                tbl.Columns.Add(new DataColumn("Created_Date", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Sess_Id", typeof(string)));
                                tbl.Columns.Add(new DataColumn("UserName", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Hospital_Name", typeof(string)));
                                tbl.Columns.Add(new DataColumn("City", typeof(string)));
                                tbl.Columns.Add(new DataColumn("No_of_Drs_Available_in_HOSP", typeof(string)));
                                tbl.Columns.Add(new DataColumn("No_of_Drs_In_our_List", typeof(string)));
                                tbl.Columns.Add(new DataColumn("No_of_Beds_GEN", typeof(string)));
                                tbl.Columns.Add(new DataColumn("No_of_Beds_CCU", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Name_of_attached_Chemists", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Prods_Available_Use_Abbreviations", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Supply_from_Name_of_Stockist", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Supply_Frequency_Monthly_BI_Monthly", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Remarks", typeof(string)));
                                datacnt = Dt.Rows.Count;
                                for (int i = 0; i < Dt.Rows.Count; i++)
                                {
                                    DataRow dr = tbl.NewRow();
                                    //dr["ID"] = i;
                                    //dr["isDeleted"] = DBNull.Value;
                                    //dr["Manual"] = DBNull.Value;
                                    //dr["source"] = "Test";
                                    dr["Division_Code"] = div_code;
                                    dr["Created_Date"] = Convert.ToDateTime(DateTime.Now.ToString());
                                    dr["Sess_Id"] = sfall.ToString();
                                    dr["UserName"] = Convert.ToString(Dt.Rows[i]["UserName"].ToString());
                                    dr["Hospital_Name"] = Convert.ToString(Dt.Rows[i][1].ToString());
                                    dr["City"] = Convert.ToString(Dt.Rows[i][2].ToString());
                                    dr["No_of_Drs_Available_in_HOSP"] = Convert.ToString(Dt.Rows[i][3].ToString());
                                    dr["No_of_Drs_In_our_List"] = Convert.ToString(Dt.Rows[i][4].ToString());
                                    dr["No_of_Beds_GEN"] = Convert.ToString(Dt.Rows[i][5].ToString());
                                    dr["No_of_Beds_CCU"] = Convert.ToString(Dt.Rows[i][6].ToString());
                                    dr["Name_of_attached_Chemists"] = Convert.ToString(Dt.Rows[i][7].ToString());
                                    dr["Prods_Available_Use_Abbreviations"] = Convert.ToString(Dt.Rows[i][8].ToString());
                                    dr["Supply_from_Name_of_Stockist"] = Convert.ToString(Dt.Rows[i][9].ToString());
                                    dr["Supply_Frequency_Monthly_BI_Monthly"] = Convert.ToString(Dt.Rows[i][10].ToString());
                                    dr["Remarks"] = Convert.ToString(Dt.Rows[i][11].ToString());
                                    tbl.Rows.Add(dr);
                                }

                                SqlBulkCopy objbulk = new SqlBulkCopy(conn);
                                objbulk.DestinationTableName = "Mas_Hospital_Upload";
                                objbulk.ColumnMappings.Add("Division_Code", "Division_Code");
                                objbulk.ColumnMappings.Add("Created_Date", "Created_Date");
                                objbulk.ColumnMappings.Add("Sess_Id", "Sess_Id");
                                objbulk.ColumnMappings.Add("UserName", "UserName");
                                objbulk.ColumnMappings.Add("Hospital_Name", "Hospital_Name");
                                objbulk.ColumnMappings.Add("City", "City");
                                objbulk.ColumnMappings.Add("No_of_Drs_Available_in_HOSP", "No_of_Drs_Available_in_HOSP");
                                objbulk.ColumnMappings.Add("No_of_Drs_In_our_List", "No_of_Drs_In_our_List");
                                objbulk.ColumnMappings.Add("No_of_Beds_GEN", "No_of_Beds_GEN");
                                objbulk.ColumnMappings.Add("No_of_Beds_CCU", "No_of_Beds_CCU");
                                objbulk.ColumnMappings.Add("Name_of_attached_Chemists", "Name_of_attached_Chemists");
                                objbulk.ColumnMappings.Add("Prods_Available_Use_Abbreviations", "Prods_Available_Use_Abbreviations");
                                objbulk.ColumnMappings.Add("Supply_from_Name_of_Stockist", "Supply_from_Name_of_Stockist");
                                objbulk.ColumnMappings.Add("Supply_Frequency_Monthly_BI_Monthly", "Supply_Frequency_Monthly_BI_Monthly");
                                objbulk.ColumnMappings.Add("Remarks", "Remarks");
                                if (conn.State == ConnectionState.Closed) conn.Open();
                                objbulk.WriteToServer(tbl);
                                conn.Close();

                                //conn.Open();

                                //str1 = "";
                                //for (int i = 0; i < Dt.Rows.Count; i++)
                                //{
                                //    DataRow row = Dt.Rows[i];
                                //    div_code = Session["div_code"].ToString();
                                //    str1 = "Insert into Mas_Hospital_Upload values('"+ div_code + "',getdate(),'" + sfall + "','" + row[0].ToString() + "','" + row[1].ToString() + "','" + row[2].ToString() + "','" + row[3].ToString() + "','" + row[4].ToString() + "','" + row[5].ToString() + "','" + row[6].ToString() + "','" + row[7].ToString() + "','" + row[8].ToString() + "','" + row[9].ToString() + "','" + row[10].ToString() + "','" + row[11].ToString() + "')";
                                //    cmd1 = new SqlCommand(str1, conn);
                                //    cmd1.ExecuteNonQuery();
                                //}
                                //conn.Close();

                            }
                            if (datacnt == 0)
                            {
                                errupl = false;
                                dspstr = "<Script language='javascript'>alert('Excel Data Should not be Empty!!!!');window.location.href='Upload_Hospital.aspx';</script>";
                                ClientScript.RegisterStartupScript(GetType(), "Message", dspstr);
                            }
                        }
                        catch (Exception ex)
                        {
                            //throw ex;
                            displbl.Text = ex.ToString();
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
            //Response.Write(ex);
        }
    }
    protected void InsertData()
    {
        string div_code_str = div_code + ",";
        SqlCommand cmd;
        string sql = "";
        if (idmode.SelectedValue== "Delete_Insert")
        {
            conn.Open();
            sql = "update Mas_Hospital set Hospital_Active_Flag=1,LastUpdt_Date=getdate() where Hospital_Active_Flag=0 and Sf_Code in (Select Sf_Code from Mas_Salesforce where Division_Code = '" + div_code_str + "' and  UsrDfd_UserName in (Select USERNAME from Mas_Hospital_Upload where Sess_Id = '" + sfall + "'  and Division_Code = '" + div_code + "'))";
            cmd = new SqlCommand(sql, conn);
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        conn.Open();
        //string sql = "INSERT INTO Mas_Hospital(Hospital_Name,Hospital_Address1, Territory_Code, Division_Code, Hospital_Active_Flag, sf_code, Created_Date,City,UserName,No_of_Drs_Available_in_HOSP, No_of_Drs_In_our_List,No_of_Beds_GEN, No_of_Beds_CCU, Name_of_attached_Chemists,Prods_Available_Use_Abbreviations,Supply_from_Name_of_Stockist,Supply_Frequency_Monthly_BI_Monthly,Remarks) " +
        //          " values('" + columns[1] + "','-','0', '" + div_code + "','0','" + strsfcode + "',getdate(),'" + columns[2] + "','" + columns[0] + "','" + columns[3] + "', '" + columns[4] + "','" + columns[5] + "', '" + columns[6] + "', '" + columns[7] + "', '" + columns[8] + "','" + columns[9] + "','" + columns[10].Trim() + "','" + columns[11].Trim() + "' )";
        sql = "INSERT INTO Mas_Hospital(Hospital_Name, Hospital_Address1, Territory_Code, Division_Code, Hospital_Active_Flag, sf_code, Created_Date, City, UserName, No_of_Drs_Available_in_HOSP, No_of_Drs_In_our_List, No_of_Beds_GEN, No_of_Beds_CCU, Name_of_attached_Chemists, Prods_Available_Use_Abbreviations, Supply_from_Name_of_Stockist, Supply_Frequency_Monthly_BI_Monthly, Remarks) " +
        " Select HU.Hospital_Name,'-',TR.Territory_Code,HU.Division_Code,'0',MS.Sf_Code,getdate(),HU.City,HU.UserName,HU.No_of_Drs_Available_in_HOSP, " +
        " HU.No_of_Drs_In_our_List,HU.No_of_Beds_GEN, HU.No_of_Beds_CCU, HU.Name_of_attached_Chemists,HU.Prods_Available_Use_Abbreviations,HU.Supply_from_Name_of_Stockist,HU.Supply_Frequency_Monthly_BI_Monthly,HU.Remarks " +
        " from Mas_Hospital_Upload HU   join Mas_Salesforce MS on  HU.UserName = MS.UsrDfd_UserName " +
        " join Mas_Territory_Creation TR on TR.Territory_Name = HU.City and TR.Division_Code=HU.Division_Code and TR.SF_Code=MS.Sf_Code and HU.Sess_Id = '" + sfall + "'  and HU.Division_Code = '"+ div_code + "' and MS.Sf_Code=TR.Sf_Code";

        cmd = new SqlCommand(sql, conn);
        cmd.ExecuteNonQuery();
        conn.Close();
        //Response.End();
        bool prestus= DeleteUpl();
        if (prestus == true) { dspstr = "<Script language='javascript'>alert('Uploaded Successfully!!!!');window.location.href='Upload_Hospital.aspx';</script>"; } else { dspstr = "<Script language='javascript'>alert('Error!!!.Master Data Mismatch');window.location.href='Upload_Hospital.aspx';</script>"; }
        //if (prestus == true) { dspstr = "<Script language='javascript'>alert('Uploaded Successfully!!!!');</script>"; } else { dspstr = "<Script language='javascript'>alert('Error!!!.Master Data Mismatch');</script>"; }
        ClientScript.RegisterStartupScript(GetType(), "Message", dspstr);
        
    }
    protected bool DeleteUpl()
    {
        conn.Open();
        str1 = "Delete from Mas_Hospital_Upload where Sess_Id='" + sfall + "' and Division_Code = '" + div_code + "' ";
        cmd1 = new SqlCommand(str1, conn);
        cmd1.ExecuteNonQuery();
        conn.Close();
        return true;
    }
    protected void btnUpload_Click(object sender, EventArgs e)
    {
        displbl.Text = "";
        if(idmode.SelectedValue=="")
        {
            displbl.Text = "Select the Mode";
        }
        else { 
        if(FlUploadcsv.HasFile==true)
        { 
            errupl = true;
            bool prestus = DeleteUpl();
            if(prestus==true)
            { 
                ImporttoDatatable();
                chkuplstatus();
                if (errupl == true) { InsertData(); }
            }
        } else
        {
            displbl.Text = "Select the File Name";
        }
        }
    }
    protected void lnkDownload_Click(object sender, EventArgs e)
    {
        try
        {
            Response.ContentType = "application/vnd.ms-excel";
            string fileName = Server.MapPath("~\\Document\\UPL_Hospital_Details.xlsx");
            Response.AppendHeader("Content-Disposition", "attachment; filename=UPL_Hospital_Details.xlsx");
            Response.TransmitFile(fileName);
            Response.End();

        }
        catch (Exception ex)
        {
            // lblMessage.Text = ex.Message;
        }
    }
}