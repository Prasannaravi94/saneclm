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

public partial class MasterFiles_Options_Upload_Pay_Slip : System.Web.UI.Page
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
            FillYear();
        }
        hHeading.InnerText = Page.Title;
        displbl.Text = "";
        errdiv.Visible = false;
        errstatus();
    }
    private void errstatus()
    {
        conn.Open();
        str1 = "Select ROW_NUMBER() OVER(ORDER BY Upl_Pay_Slip_Sln) row_num,sf_emp_id,Upl_Emp_Code,Upl_Emp_Name,IsNull(Emp_Code_Mas,'')Emp_Code_Mas,Upl_ID,Upl_Head_Qtr,case when IsNull(Error_Status,'')='' then '' else  Error_Status end  Error_Status,rwcnt,Trans_Month Month,Trans_Year Year  " +
            "from(" +
            "Select distinct IsNull(MS.sf_emp_id,'error')sf_emp_id,HU.Upl_Emp_Code,HU.Upl_Emp_Name,HU.Upl_Pay_Slip_Sln,Replace(IsNull(MH.Emp_Code,''),' ','') Emp_Code_Mas,Upl_ID,Upl_Head_Qtr,case when Replace(IsNull(MH.Emp_Code,''),' ','')<>'' then 'Already Exists' end  Error_Status,rwcnt=(Select count(distinct Upl_Pay_Slip_Sln) from Mas_Pay_Slip_Upload where Upl_Emp_Code=HU.Upl_Emp_Code and Trans_Month=HU.Trans_Month and Trans_Year=HU.Trans_Year),HU.Trans_Month,HU.Trans_Year from Mas_Pay_Slip_Upload HU left outer join Mas_Salesforce MS on HU.Upl_Emp_Code = MS.sf_emp_id and cast(HU.Division_Code as varchar)+','=MS.Division_Code left outer join Mas_Pay_Slip MH on MH.Emp_Code = HU.Upl_Emp_Code and MH.Pay_Active_Flag=0 and MH.Trans_Month=HU.Trans_Month and MH.Trans_Year=HU.Trans_Year where HU.Sess_Id = '" + sfall + "' and HU.Division_Code = '" + div_code + "' " +
            ") as p where(LTrim(RTrim(Upl_Emp_Name))='' or IsNull(Error_Status,'')<>'' or sf_emp_id = 'error' or Emp_Code_Mas!='' or rwcnt>1)";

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
        if (conn.State != ConnectionState.Open)
            conn.Open();
        if (idmode.SelectedValue == "Insert")
        {
            insdel = " or Emp_Code_Mas!=''";
        }
        if (idmode.SelectedValue == "Insert")
        {
            str1 = "Select ROW_NUMBER() OVER(ORDER BY Upl_Pay_Slip_Sln) row_num,sf_emp_id,Upl_Emp_Code,Upl_Emp_Name,IsNull(Emp_Code_Mas,'')Emp_Code_Mas,Upl_ID,Upl_Head_Qtr,case when IsNull(Error_Status,'')='' then '' else  Error_Status end  Error_Status,rwcnt,Trans_Month Month,Trans_Year Year  " +
            "from(" +
            "Select distinct IsNull(MS.sf_emp_id,'error')sf_emp_id,HU.Upl_Emp_Code,HU.Upl_Emp_Name,HU.Upl_Pay_Slip_Sln,Replace(IsNull(MH.Emp_Code,''),' ','') Emp_Code_Mas,Upl_ID,Upl_Head_Qtr,case when Replace(IsNull(MH.Emp_Code,''),' ','')<>'' then 'Already Exists' end  Error_Status," +
            "rwcnt=(Select count(distinct Upl_Pay_Slip_Sln) from Mas_Pay_Slip_Upload where Upl_Emp_Code=HU.Upl_Emp_Code and Trans_Month=HU.Trans_Month and Trans_Year=HU.Trans_Year),HU.Trans_Month,HU.Trans_Year from Mas_Pay_Slip_Upload HU left outer join Mas_Salesforce MS on HU.Upl_Emp_Code = MS.sf_emp_id " +
            "and cast(HU.Division_Code as varchar)+','=MS.Division_Code left outer join Mas_Pay_Slip MH on MH.Emp_Code = HU.Upl_Emp_Code " +
            "and MH.Trans_Month='" + ddlMonth.SelectedValue + "' and MH.Trans_Year='" + ddlYear.SelectedValue + "' and MH.Pay_Active_Flag=0 where HU.Sess_Id = '" + sfall + "' and HU.Division_Code = '" + div_code + "' and HU.Trans_Month='" + ddlMonth.SelectedValue + "' and HU.Trans_Year='" + ddlYear.SelectedValue + "' " +
            ") as p where(LTrim(RTrim(Upl_Emp_Name))='' or IsNull(Error_Status,'')<>'' or sf_emp_id = 'error' " + insdel + " or rwcnt>1)";
        }else if (idmode.SelectedValue == "Delete_Insert")
        {
            str1 = "Select ROW_NUMBER() OVER(ORDER BY Upl_Pay_Slip_Sln) row_num,sf_emp_id,Upl_Emp_Code,Upl_Emp_Name,IsNull(Emp_Code_Mas,'')Emp_Code_Mas,Upl_ID,Upl_Head_Qtr,case when IsNull(Error_Status,'')='' then '' else  Error_Status end  Error_Status,rwcnt,Trans_Month Month,Trans_Year Year  " +
            "from(" +
            "Select distinct IsNull(MS.sf_emp_id,'error')sf_emp_id,HU.Upl_Emp_Code,HU.Upl_Emp_Name,HU.Upl_Pay_Slip_Sln,'' Emp_Code_Mas,Upl_ID,Upl_Head_Qtr,'' Error_Status," +
            "rwcnt=(Select count(distinct Upl_Pay_Slip_Sln) from Mas_Pay_Slip_Upload where Upl_Emp_Code=HU.Upl_Emp_Code and Trans_Month=HU.Trans_Month and Trans_Year=HU.Trans_Year),HU.Trans_Month,HU.Trans_Year from Mas_Pay_Slip_Upload HU left outer join Mas_Salesforce MS on HU.Upl_Emp_Code = MS.sf_emp_id and cast(HU.Division_Code as varchar)+','=MS.Division_Code where HU.Sess_Id = '" + sfall + "' and HU.Division_Code = '" + div_code + "' and HU.Trans_Month='" + ddlMonth.SelectedValue + "' and HU.Trans_Year='" + ddlYear.SelectedValue + "' " +
            ") as p where(LTrim(RTrim(Upl_Emp_Name))='' or sf_emp_id = 'error' " + insdel + " or rwcnt>1)";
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
                    excelPath = excelPath + "~errPay_Slip~" + DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss").ToString().Replace(":", "-") + "~" + extension;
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
                            dspstr = "<Script language='javascript'>alert('Error!!!.Master Data Mismatch');window.location.href='Upload_Pay_Slip.aspx';</script>";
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
        //e.Row.Cells[7].Visible = false;
        if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.BackColor = System.Drawing.Color.Yellow;
            e.Row.Cells[0].Text = "Sl.No";
            e.Row.Cells[2].Text = "Emp_Code";
            e.Row.Cells[3].Text = "Emp_Name";
            e.Row.Cells[5].Text = "ID";
            e.Row.Cells[6].Text = "Head_Qtr";
            e.Row.Cells[8].Text = "Duplicate Row";
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.Cells[8].Text.ToString().Trim().Replace(" ", "").Replace("&nbsp;", "") != "")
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
            if (e.Row.Cells[4].Text.ToString() != "")
            {
                e.Row.Cells[7].BackColor = System.Drawing.Color.Red;

            }
           
            if (e.Row.Cells[8].Text.ToString() != "1")
            {
                e.Row.Cells[8].Text = "Repeated Row";
                e.Row.Cells[8].BackColor = System.Drawing.Color.LightBlue;
            }
            else { e.Row.Cells[8].Text = ""; }
        }
    }
    private void ImporttoDatatable()
    {
        try
        {
            int datacnt = 0;
            if (FlUploadcsv.HasFile)
            {
                string filename = "";
                string extension = Path.GetExtension(FlUploadcsv.PostedFile.FileName);
                string excelPath = Server.MapPath("~/Upload_Document/") + Path.GetFileName(FlUploadcsv.PostedFile.FileName);
                filename= FlUploadcsv.PostedFile.FileName;
                excelPath = excelPath.Replace(extension, "");
                excelPath = excelPath + "~" + DateTime.Now.ToString("dd-mm-yyyy HH:mm:ss").ToString().Replace(":", "-") + "~" + extension;
                filename= filename + "~" + DateTime.Now.ToString("dd-mm-yyyy HH:mm:ss").ToString().Replace(":", "-") + "~" + extension;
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

                    int month;
                    int year;
                    month = Convert.ToInt32(DateTime.Now.Month);
                    year  = Convert.ToInt32(DateTime.Now.Year);
                    int mon_pre = 0;
                    int yr_pre = 0;

                    if (month == 1)
                    {
                        mon_pre = 12;
                        yr_pre = year - 1;
                    }
                    else
                    {
                        mon_pre = month - 1;
                        yr_pre = year;
                    }

                    if (((Convert.ToInt32(ddlMonth.SelectedValue) < Convert.ToInt32(mon_pre)) && (Convert.ToInt32(ddlYear.SelectedValue) == Convert.ToInt32(yr_pre))) || Convert.ToInt32(ddlYear.SelectedValue) < Convert.ToInt32(yr_pre))
                    {
                        dspstr = "<Script language='javascript'>alert('Error!!!!!. Previous Month Not Possible');window.location.href='Upload_Pay_Slip.aspx';</script>";
                        ClientScript.RegisterStartupScript(GetType(), "Message", dspstr);
                        setstus = false;
                        //Response.Redirect("Upload_Pay_Slip.aspx");
                    }
                    

                        //Response.End();
                        //string sheet1 = "Pay_Slip_Details;
                    if (sheet1.ToString()!= "Pay_Slip_Details$")
                    {
                        dspstr = "<Script language='javascript'>alert('Wrong!!!!!. Excel Sheet Name');window.location.href='Upload_Pay_Slip.aspx';</script>";
                        ClientScript.RegisterStartupScript(GetType(), "Message", dspstr);
                        setstus = false;
                    }
                    if (setstus == true)
                    {
                        try
                        {
                            using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * from [" + sheet1 + "] where LTrim(RTrim(Emp_Code))<>'' and len(LTrim(RTrim(Emp_Code)))>0 and LTrim(RTrim(Emp_Name))<>'' and len(LTrim(RTrim(Emp_Name)))>0 ", excel_con))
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
                                tbl.Columns.Add(new DataColumn("Trans_Month", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Trans_Year", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Excel_Name", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Emp_Code", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Emp_Name", typeof(string)));
                                tbl.Columns.Add(new DataColumn("ID", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Head_Qtr", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Days_Worked", typeof(string)));

                                tbl.Columns.Add(new DataColumn("Holiday", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Earn_Leave_Enjoyed", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Sick_Leave_Enjoyed", typeof(string)));
                                tbl.Columns.Add(new DataColumn("CL_Enjoyed", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Earn_Leave", typeof(string)));

                                tbl.Columns.Add(new DataColumn("Sick_Leave", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Casual_Leave", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Basic_Salary", typeof(string)));
                                tbl.Columns.Add(new DataColumn("STIPEND", typeof(string)));
                                tbl.Columns.Add(new DataColumn("VDA", typeof(string)));

                                tbl.Columns.Add(new DataColumn("TA", typeof(string)));
                                tbl.Columns.Add(new DataColumn("HRA", typeof(string)));
                                tbl.Columns.Add(new DataColumn("SPL_PAY", typeof(string)));
                                tbl.Columns.Add(new DataColumn("SPL_ALL", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Gross_Salary", typeof(string)));

                                tbl.Columns.Add(new DataColumn("NET_SALARY", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Fair_Allow", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Postage", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Reward", typeof(string)));
                                tbl.Columns.Add(new DataColumn("BONUS", typeof(string)));

                                tbl.Columns.Add(new DataColumn("ARR_SALARY", typeof(string)));
                                tbl.Columns.Add(new DataColumn("ARR_EXP", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Advance_Paid", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Advance", typeof(string)));
                                tbl.Columns.Add(new DataColumn("PTAX", typeof(string)));

                                tbl.Columns.Add(new DataColumn("PFND", typeof(string)));
                                tbl.Columns.Add(new DataColumn("ESI", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Total_Deduction", typeof(string)));
                                tbl.Columns.Add(new DataColumn("ROUNDED", typeof(string)));
                                tbl.Columns.Add(new DataColumn("GRAND_PAY", typeof(string)));

                                datacnt = Dt.Rows.Count;
                                for (int i = 0; i < Dt.Rows.Count; i++)
                                {
                                    DataRow dr = tbl.NewRow();
                                    //dr["ID"] = i;
                                    //dr["isDeleted"] = DBNull.Value;
                                    //dr["Manual"] = DBNull.Value;
                                    //dr["source"] = "Test";
                                    string Days_Worked = Convert.ToString(Dt.Rows[i]["Days_Worked"].ToString());
                                    string Holiday = Convert.ToString(Dt.Rows[i]["Holiday"].ToString());
                                    string Earn_Leave_Enjoyed = Convert.ToString(Dt.Rows[i]["Earn_Leave_Enjoyed"].ToString());
                                    string Sick_Leave_Enjoyed = Convert.ToString(Dt.Rows[i]["Sick_Leave_Enjoyed"].ToString());
                                    string CL_Enjoyed = Convert.ToString(Dt.Rows[i]["CL_Enjoyed"].ToString());
                                    string Earn_Leave = Convert.ToString(Dt.Rows[i]["Earn_Leave"].ToString());
                                    string Sick_Leave = Convert.ToString(Dt.Rows[i]["Sick_Leave"].ToString());
                                    string Casual_Leave = Convert.ToString(Dt.Rows[i]["Casual_Leave"].ToString());
                                    string Basic_Salary = Convert.ToString(Dt.Rows[i]["Basic_Salary"].ToString());
                                    string STIPEND =  Convert.ToString(Dt.Rows[i]["STIPEND"].ToString());
                                    string VDA =  Convert.ToString(Dt.Rows[i]["VDA"].ToString());
                                    string TA =  Convert.ToString(Dt.Rows[i]["TA"].ToString());
                                    string HRA =  Convert.ToString(Dt.Rows[i]["HRA"].ToString());
                                    string SPL_PAY = Convert.ToString(Dt.Rows[i]["SPL_PAY"].ToString());
                                    string SPL_ALL = Convert.ToString(Dt.Rows[i]["SPL_ALL"].ToString());
                                    string Gross_Salary = Convert.ToString(Dt.Rows[i]["Gross_Salary"].ToString());
                                    string NET_SALARY = Convert.ToString(Dt.Rows[i]["NET_SALARY"].ToString());
                                    string Fair_Allow = Convert.ToString(Dt.Rows[i]["Fair_Allow"].ToString());
                                    string Postage = Convert.ToString(Dt.Rows[i]["Postage"].ToString());
                                    string Reward = Convert.ToString(Dt.Rows[i]["Reward"].ToString());
                                    string BONUS = Convert.ToString(Dt.Rows[i]["BONUS"].ToString());
                                    string ARR_SALARY = Convert.ToString(Dt.Rows[i]["ARR_SALARY"].ToString());
                                    string ARR_EXP = Convert.ToString(Dt.Rows[i]["ARR_EXP"].ToString());
                                    string Advance_Paid = Convert.ToString(Dt.Rows[i]["Advance_Paid"].ToString());
                                    string Advance = Convert.ToString(Dt.Rows[i]["Advance"].ToString());
                                    string PTAX = Convert.ToString(Dt.Rows[i]["PTAX"].ToString());
                                    string PFND = Convert.ToString(Dt.Rows[i]["PFND"].ToString());
                                    string ESI = Convert.ToString(Dt.Rows[i]["ESI"].ToString());
                                    string Total_Deduction = Convert.ToString(Dt.Rows[i]["Total_Deduction"].ToString());
                                    string ROUNDED =  Convert.ToString(Dt.Rows[i]["ROUNDED"].ToString());
                                    string GRAND_PAY = Convert.ToString(Dt.Rows[i]["GRAND_PAY"].ToString());

                                    if (Days_Worked == "") { Days_Worked = "0"; }
                                    if (Holiday == "") { Holiday = "0"; }
                                    if (Earn_Leave_Enjoyed == "") { Earn_Leave_Enjoyed = "0"; }
                                    if (Sick_Leave_Enjoyed == "") { Sick_Leave_Enjoyed = "0"; }
                                    if (CL_Enjoyed == "") { CL_Enjoyed = "0"; }
                                    if (Earn_Leave == "") { Earn_Leave = "0"; }
                                    if (Sick_Leave == "") { Sick_Leave = "0"; }
                                    if (Casual_Leave == "") { Casual_Leave = "0"; }
                                    if (Basic_Salary == "") { Basic_Salary = "0"; }
                                    if (STIPEND == "") { STIPEND = "0"; }
                                    if (VDA == "") { VDA = "0"; }
                                    if (TA == "") { TA = "0"; }
                                    if (HRA == "") { HRA = "0"; }
                                    if (SPL_PAY == "") { SPL_PAY = "0"; }
                                    if (SPL_ALL == "") { SPL_ALL = "0"; }
                                    if (Gross_Salary == "") { Gross_Salary = "0"; }
                                    if (NET_SALARY == "") { NET_SALARY = "0"; }
                                    if (Fair_Allow == "") { Fair_Allow = "0"; }
                                    if (Postage == "") { Postage = "0"; }
                                    if (Reward == "") { Reward = "0"; }
                                    if (BONUS == "") { BONUS = "0"; }
                                    if (ARR_SALARY == "") { ARR_SALARY = "0"; }
                                    if (ARR_EXP == "") { ARR_EXP = "0"; }
                                    if (Advance_Paid == "") { Advance_Paid = "0"; }
                                    if (Advance == "") { Advance = "0"; }
                                    if (PTAX == "") { PTAX = "0"; }
                                    if (PFND == "") { PFND = "0"; }
                                    if (ESI == "") { ESI = "0"; }
                                    if (Total_Deduction == "") { Total_Deduction = "0"; }
                                    if (ROUNDED == "") { ROUNDED = "0"; }
                                    if (GRAND_PAY == "") { GRAND_PAY = "0"; }

                                    dr["Division_Code"] = div_code;
                                    dr["Created_Date"] = Convert.ToDateTime(DateTime.Now.ToString());
                                    dr["Sess_Id"] = sfall.ToString();
                                    dr["Trans_Month"] = ddlMonth.SelectedValue.ToString();
                                    dr["Trans_Year"] = ddlYear.SelectedValue.ToString();
                                    dr["Excel_Name"] = filename.ToString();
                                    dr["Emp_Code"] = Convert.ToString(Dt.Rows[i]["Emp_Code"].ToString());
                                    dr["Emp_Name"] = Convert.ToString(Dt.Rows[i]["Emp_Name"].ToString());
                                    dr["ID"] = Convert.ToString(Dt.Rows[i]["ID"].ToString());
                                    dr["Head_Qtr"] = Convert.ToString(Dt.Rows[i]["Head_Qtr"].ToString());
                                    dr["Days_Worked"] = Days_Worked.ToString();

                                    dr["Holiday"] = Holiday.ToString();
                                    dr["Earn_Leave_Enjoyed"] = Earn_Leave_Enjoyed.ToString();
                                    dr["Sick_Leave_Enjoyed"] = Sick_Leave_Enjoyed.ToString();
                                    dr["CL_Enjoyed"] = CL_Enjoyed.ToString();
                                    dr["Earn_Leave"] = Earn_Leave.ToString();

                                    dr["Sick_Leave"] = Sick_Leave.ToString();
                                    dr["Casual_Leave"] = Casual_Leave.ToString();
                                    dr["Basic_Salary"] = Basic_Salary.ToString();
                                    dr["STIPEND"] = STIPEND.ToString();
                                    dr["VDA"] = VDA.ToString();

                                    dr["TA"] = TA.ToString();
                                    dr["HRA"] = HRA.ToString();
                                    dr["SPL_PAY"] = SPL_PAY.ToString();
                                    dr["SPL_ALL"] = SPL_ALL.ToString();
                                    dr["Gross_Salary"] = Gross_Salary.ToString();

                                    dr["NET_SALARY"] = NET_SALARY.ToString();
                                    dr["Fair_Allow"] = Fair_Allow.ToString();
                                    dr["Postage"] = Postage.ToString();
                                    dr["Reward"] = Reward.ToString();
                                    dr["BONUS"] = BONUS.ToString();

                                    dr["ARR_SALARY"] = ARR_SALARY.ToString();
                                    dr["ARR_EXP"] = ARR_EXP.ToString();
                                    dr["Advance_Paid"] = Advance_Paid.ToString();
                                    dr["Advance"] = Advance.ToString();
                                    dr["PTAX"] = PTAX.ToString();

                                    dr["PFND"] = PFND.ToString();
                                    dr["ESI"] = ESI.ToString();
                                    dr["Total_Deduction"] = Total_Deduction.ToString();
                                    dr["ROUNDED"] = ROUNDED.ToString();
                                    dr["GRAND_PAY"] = GRAND_PAY.ToString();

                                    tbl.Rows.Add(dr);
                                }

                                SqlBulkCopy objbulk = new SqlBulkCopy(conn);
                                objbulk.DestinationTableName = "Mas_Pay_Slip_Upload";
                                objbulk.ColumnMappings.Add("Division_Code", "Division_Code");
                                objbulk.ColumnMappings.Add("Created_Date", "Created_Date");
                                objbulk.ColumnMappings.Add("Sess_Id", "Sess_Id");
                                objbulk.ColumnMappings.Add("Trans_Month", "Trans_Month");
                                objbulk.ColumnMappings.Add("Trans_Year", "Trans_Year");
                                objbulk.ColumnMappings.Add("Excel_Name", "Upl_Excel_Name");
                                objbulk.ColumnMappings.Add("Emp_Code", "Upl_Emp_Code");
                                objbulk.ColumnMappings.Add("Emp_Name", "Upl_Emp_Name");
                                objbulk.ColumnMappings.Add("ID", "Upl_ID");
                                objbulk.ColumnMappings.Add("Head_Qtr", "Upl_Head_Qtr");
                                objbulk.ColumnMappings.Add("Days_Worked", "Upl_Days_Worked");

                                objbulk.ColumnMappings.Add("Holiday", "Upl_Holiday");
                                objbulk.ColumnMappings.Add("Earn_Leave_Enjoyed", "Upl_Earn_Leave_Enjoyed");
                                objbulk.ColumnMappings.Add("Sick_Leave_Enjoyed", "Upl_Sick_Leave_Enjoyed");
                                objbulk.ColumnMappings.Add("CL_Enjoyed", "Upl_CL_Enjoyed");
                                objbulk.ColumnMappings.Add("Earn_Leave", "Upl_Earn_Leave");

                                objbulk.ColumnMappings.Add("Sick_Leave", "Upl_Sick_Leave");
                                objbulk.ColumnMappings.Add("Casual_Leave", "Upl_Casual_Leave");
                                objbulk.ColumnMappings.Add("Basic_Salary", "Upl_Basic_Salary");
                                objbulk.ColumnMappings.Add("STIPEND", "Upl_STIPEND");
                                objbulk.ColumnMappings.Add("VDA", "Upl_VDA");

                                objbulk.ColumnMappings.Add("TA", "Upl_TA");
                                objbulk.ColumnMappings.Add("HRA", "Upl_HRA");
                                objbulk.ColumnMappings.Add("SPL_PAY", "Upl_SPL_PAY");
                                objbulk.ColumnMappings.Add("SPL_ALL", "Upl_SPL_ALL");
                                objbulk.ColumnMappings.Add("Gross_Salary", "Upl_Gross_Salary");

                                objbulk.ColumnMappings.Add("NET_SALARY", "Upl_NET_SALARY");
                                objbulk.ColumnMappings.Add("Fair_Allow", "Upl_Fair_Allow");
                                objbulk.ColumnMappings.Add("Postage", "Upl_Postage");
                                objbulk.ColumnMappings.Add("Reward", "Upl_Reward");
                                objbulk.ColumnMappings.Add("BONUS", "Upl_BONUS");

                                objbulk.ColumnMappings.Add("ARR_SALARY", "Upl_ARR_SALARY");
                                objbulk.ColumnMappings.Add("ARR_EXP", "Upl_ARR_EXP");
                                objbulk.ColumnMappings.Add("Advance_Paid", "Upl_Advance_Paid");
                                objbulk.ColumnMappings.Add("Advance", "Upl_Advance");
                                objbulk.ColumnMappings.Add("PTAX", "Upl_PTAX");

                                objbulk.ColumnMappings.Add("PFND", "Upl_PFND");
                                objbulk.ColumnMappings.Add("ESI", "Upl_ESI");
                                objbulk.ColumnMappings.Add("Total_Deduction", "Upl_Total_Deduction");
                                objbulk.ColumnMappings.Add("ROUNDED", "Upl_ROUNDED");
                                objbulk.ColumnMappings.Add("GRAND_PAY", "Upl_GRAND_PAY");

                                if (conn.State == ConnectionState.Closed) conn.Open();
                                objbulk.WriteToServer(tbl);
                                conn.Close();
                            }
                            if (datacnt == 0)
                            {
                                errupl = false;
                                dspstr = "<Script language='javascript'>alert('Excel Data Should not be Empty!!!!');window.location.href='Upload_Pay_Slip.aspx';</script>";
                                ClientScript.RegisterStartupScript(GetType(), "Message", dspstr);
                            }
                        }
                        catch (Exception ex)
                        {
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
            //Response.End();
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
            sql = "update Mas_Pay_Slip set Pay_Active_Flag=1,LastUpdt_Date=getdate() where Pay_Active_Flag=0 and Trans_Month='" + ddlMonth.SelectedValue + "' and Trans_Year='"+ ddlYear.SelectedValue + "' and Sf_Code in (Select Sf_Code from Mas_Salesforce where Division_Code = '" + div_code_str + "' and sf_emp_id in (Select Upl_Emp_Code from Mas_Pay_Slip_Upload where Sess_Id = '" + sfall + "'  and Division_Code = '" + div_code + "' and Trans_Month='" + ddlMonth.SelectedValue + "' and Trans_Year='" + ddlYear.SelectedValue + "'))";
            cmd = new SqlCommand(sql, conn);
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        conn.Open();
        sql = "INSERT INTO Mas_Pay_Slip(Sf_Code, Trans_Month, Trans_Year, Emp_Code, Emp_Name, ID, Head_Qtr,Days_Worked,Holiday,Earn_Leave_Enjoyed,Sick_Leave_Enjoyed,CL_Enjoyed,Earn_Leave,Sick_Leave,Casual_Leave,Basic_Salary,STIPEND,VDA,TA,HRA,SPL_PAY,SPL_ALL,Gross_Salary,NET_SALARY,Fair_Allow,Postage,Reward,BONUS,ARR_SALARY,ARR_EXP,Advance_Paid,Advance,PTAX,PFND,ESI,Total_Deduction,ROUNDED,GRAND_PAY,Sess_Id,Excel_Name, Pay_Active_Flag, Division_Code, Created_Date) " +
        " Select MS.Sf_Code,HU.Trans_Month,HU.Trans_Year,HU.Upl_Emp_Code,HU.Upl_Emp_Name,HU.Upl_ID,HU.Upl_Head_Qtr,HU.Upl_Days_Worked,HU.Upl_Holiday,HU.Upl_Earn_Leave_Enjoyed,HU.Upl_Sick_Leave_Enjoyed,HU.Upl_CL_Enjoyed,HU.Upl_Earn_Leave,HU.Upl_Sick_Leave,HU.Upl_Casual_Leave,HU.Upl_Basic_Salary,HU.Upl_STIPEND,HU.Upl_VDA,HU.Upl_TA,HU.Upl_HRA,HU.Upl_SPL_PAY,HU.Upl_SPL_ALL,HU.Upl_Gross_Salary,HU.Upl_NET_SALARY,HU.Upl_Fair_Allow,HU.Upl_Postage,HU.Upl_Reward,HU.Upl_BONUS,HU.Upl_ARR_SALARY,HU.Upl_ARR_EXP,HU.Upl_Advance_Paid,HU.Upl_Advance,HU.Upl_PTAX,HU.Upl_PFND,HU.Upl_ESI,HU.Upl_Total_Deduction,HU.Upl_ROUNDED,HU.Upl_GRAND_PAY,HU.Sess_Id,HU.Upl_Excel_Name,'0','" + div_code + "',getdate() " +
        " from Mas_Pay_Slip_Upload HU join Mas_Salesforce MS on HU.Upl_Emp_Code = MS.sf_emp_id and cast(HU.Division_Code as varchar)+','=MS.Division_Code and HU.Sess_Id = '" + sfall + "' and HU.Division_Code = '"+ div_code + "' and HU.Trans_Month='"+ ddlMonth.SelectedValue +"' and HU.Trans_Year='"+ ddlYear.SelectedValue +"' ";
        //Response.Write(sql);
        //Response.End();
        cmd = new SqlCommand(sql, conn);
        cmd.ExecuteNonQuery();
        conn.Close();
        //Response.End();
        bool prestus= DeleteUpl();
        if (prestus == true) {
            dspstr = "<Script language='javascript'>alert('Uploaded Successfully!!!!');window.location.href='Upload_Pay_Slip.aspx';</script>"; 
            //dspstr = "<Script language='javascript'>alert('Uploaded Successfully!!!!')";
        } else { dspstr = "<Script language='javascript'>alert('Error!!!.Master Data Mismatch');window.location.href='Upload_Pay_Slip.aspx';</script>"; }
        //if (prestus == true) { dspstr = "<Script language='javascript'>alert('Uploaded Successfully!!!!');</script>"; } else { dspstr = "<Script language='javascript'>alert('Error!!!.Master Data Mismatch');</script>"; }
        ClientScript.RegisterStartupScript(GetType(), "Message", dspstr);
        
    }
    protected bool DeleteUpl()
    {
        conn.Open();
        str1 = "Delete from Mas_Pay_Slip_Upload where Sess_Id='" + sfall + "' and Division_Code = '" + div_code + "' ";
        cmd1 = new SqlCommand(str1, conn);
        cmd1.ExecuteNonQuery();
        conn.Close();
        return true;
    }
    protected void btnUpload_Click(object sender, EventArgs e)
    {
        int cmon = DateTime.Now.Month;
        int cyr = DateTime.Now.Year;
        int mon_pre = 0;
        int yr_pre = 0;

        if (cmon == 1)
        {
            mon_pre = 12;
            yr_pre = cyr - 1;
        }
        else
        {
            mon_pre = cmon - 1;
            yr_pre = cyr;
        }

        displbl.Text = "";
        if(ddlMonth.SelectedValue=="" || ddlMonth.SelectedValue == "-1")
        {
            displbl.Text = "Select the Month";
        }
        else if (ddlYear.SelectedValue == "" || ddlYear.SelectedValue == "-1")
        {
            displbl.Text = "Select the Year";
        }
        else if (idmode.SelectedValue == "")
        {
            displbl.Text = "Select the Mode";
        }
        else if((cmon<Convert.ToInt32(ddlMonth.SelectedValue) && cyr==Convert.ToInt32(ddlYear.SelectedValue)) || cyr< Convert.ToInt32(ddlYear.SelectedValue))
        {
            displbl.Text = "Future Month Not Possible to Upload";
        } else if(((Convert.ToInt32(ddlMonth.SelectedValue) < Convert.ToInt32(mon_pre)) && (Convert.ToInt32(ddlYear.SelectedValue) == Convert.ToInt32(yr_pre))) || Convert.ToInt32(ddlYear.SelectedValue) < Convert.ToInt32(yr_pre)){

            displbl.Text = "Previous Month Not Possible to Upload";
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
            string fileName = Server.MapPath("~\\Document\\UPL_Pay_Slip_Details.xlsx");
            Response.AppendHeader("Content-Disposition", "attachment; filename=UPL_Pay_Slip_Details.xlsx");
            Response.TransmitFile(fileName);
            Response.End();

        }
        catch (Exception ex)
        {
            // lblMessage.Text = ex.Message;
        }
    }
    private void FillYear()
    {
        try
        {
            TourPlan tp = new TourPlan();
            DataSet dsYear = tp.Get_TP_Edit_Year(div_code); // Get the Year for the Division
            //ddlYear.Items.Insert(0, new ListItem("---Select---", "-1"));
            if (dsYear.Tables[0].Rows.Count > 0)
            {
                for (int k = Convert.ToInt16(dsYear.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
                {
                    int Year = k + 1;
                    string F_Year = k + "-" + Year;
                    ddlYear.Items.Add(k.ToString());
                }
            }
            string CurYear = DateTime.Now.Year.ToString() + "-" + (Convert.ToInt32(DateTime.Now.Year.ToString()) + 1);
            ddlYear.Items.FindByText(DateTime.Now.Year.ToString()).Selected = true;
            ddlMonth.SelectedValue = DateTime.Now.Month.ToString();

        }
        catch (Exception ex)
        {
            //ErrorLog err = new ErrorLog();
            // iErrReturn = err.LogError(Convert.ToInt32(div_code), ex.Message.ToString().Trim(), "Sec Sales Entry", "FillYear()");
            //ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Unknown error exists. Please contact customer care for support');</script>");
        }
    }
}
