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

public partial class MasterFiles_Options_Upload_SDN_GDN : System.Web.UI.Page
{
    string dspstr = string.Empty;
    string div_code = string.Empty;
    DataSet ds1 = new DataSet();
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
            displbl.Text = "";
            errdiv.Visible = false;
            errstatus();
        }
        hHeading.InnerText = Page.Title;
        
    }
    private void errstatus()
    {
        ds1 = chkerr();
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
        ds1 = chkerr();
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
                    excelPath = excelPath + "~errSDN_GDN~" + DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss").ToString().Replace(":", "-") + "~" + extension;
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
                                    if (headerRow.Cells[iv].Text.ToString() != "&nbsp;")
                                    {
                                        columnNames += headerRow.Cells[iv].Text.ToString() + ",";
                                    }
                                    else { columnNames += ","; }
                                    //displbl.Text = columnNames;
                                }
                                outputCsv[0] += columnNames;

                                for (int iv = 1; (iv - 1) < grd1.Rows.Count; iv++)
                                {
                                    for (int j = 0; j < columnCount; j++)
                                    {
                                        if (grd1.Rows[iv - 1].Cells[j].Text.ToString() != "&nbsp;")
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
                    dspstr = "<Script language='javascript'>alert('Error!!!.Master Data Mismatch');window.location.href='Upload_SDN_GDN.aspx';</script>";
                    //dspstr = "<Script language='javascript'>alert('Error!!!.Master Data Mismatch');</script>";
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
        e.Row.Cells[5].Visible = false;
        e.Row.Cells[12].Visible = false;
        if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.BackColor = System.Drawing.Color.Yellow;
            e.Row.Cells[0].Text = "Sl.No";
            e.Row.Cells[2].Text = "Emp_Code";
            e.Row.Cells[3].Text = "Emp_Name";
            e.Row.Cells[6].Text = "Date";
            e.Row.Cells[7].Text = "Despatch No";
            e.Row.Cells[8].Text = "PRODUCT GIFT ERP CODE";
            e.Row.Cells[9].Text = "PRODUCT GIFT NAME";
            e.Row.Cells[10].Text = "PRODUCT GIFT UNIT";
            e.Row.Cells[11].Text = "Duplicate Row";
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.Cells[11].Text.ToString().Trim().Replace(" ", "").Replace("&nbsp;", "") != "1")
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
            if (e.Row.Cells[4].Text.ToString().Trim().Replace(" ", "").Replace("&nbsp;", "") == "")
            {
                e.Row.Cells[5].BackColor = System.Drawing.Color.Red;

            }

            //if (e.Row.Cells[12].Text.ToString() == "error")
            //{
            if (e.Row.Cells[4].Text.ToString().Trim().Replace(" ", "").Replace("&nbsp;", "") == "" && e.Row.Cells[5].Text.ToString().Trim().Replace(" ", "").Replace("&nbsp;", "") == "")
            {
                e.Row.Cells[8].BackColor = System.Drawing.Color.Red;
            }
            //}

            if (e.Row.Cells[11].Text.ToString() != "1")
            {
                e.Row.Cells[11].Text = "Repeated Row";
                e.Row.Cells[11].BackColor = System.Drawing.Color.LightBlue;
            }
            else { e.Row.Cells[11].Text = ""; }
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
                filename = FlUploadcsv.PostedFile.FileName;
                excelPath = excelPath.Replace(extension, "");
                excelPath = excelPath + "~" + DateTime.Now.ToString("dd-mm-yyyy HH:mm:ss").ToString().Replace(":", "-") + "~" + extension;
                filename = filename + "~" + DateTime.Now.ToString("dd-mm-yyyy HH:mm:ss").ToString().Replace(":", "-") + "~" + extension;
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
                    //string sheet1 = "SDN_GDN_Details;
                    if (sheet1.ToString() != "SDN_GDN_Details$")
                    {
                        dspstr = "<Script language='javascript'>alert('Wrong!!!!!. Excel Sheet Name');window.location.href='Upload_SDN_GDN.aspx';</script>";
                        ClientScript.RegisterStartupScript(GetType(), "Message", dspstr);
                        setstus = false;
                    }
                    if (setstus == true)
                    {
                        try
                        {
                            using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * from [" + sheet1 + "] where LTrim(RTrim(Sno))<>'' and LTrim(RTrim(EMPLOYEE_CODE))<>'' and len(LTrim(RTrim(EMPLOYEE_CODE)))>0 and LTrim(RTrim(EMPLOYEE_NAME))<>'' and len(LTrim(RTrim(EMPLOYEE_NAME)))>0 ", excel_con))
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
                                tbl.Columns.Add(new DataColumn("SDN_GDN_Type", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Excel_Name", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Sl_No", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Emp_Code", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Emp_Name", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Date", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Despatch_No", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Product_Gift_Erp_Code", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Product_Gift_Name", typeof(string)));

                                tbl.Columns.Add(new DataColumn("Product_Gift_Unit", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Despatch_Qty", typeof(string)));
                                tbl.Columns.Add(new DataColumn("Removal_From_Depot", typeof(string)));
                                tbl.Columns.Add(new DataColumn("No_Of_Caseses", typeof(string)));
                                tbl.Columns.Add(new DataColumn("LR_Enclosed", typeof(string)));
     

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
                                    dr["SDN_GDN_Type"] = idtype.SelectedValue.ToString();
                                    dr["Excel_Name"] = filename.ToString();
                                    dr["Sl_No"] = Convert.ToString(Dt.Rows[i]["Sno"].ToString()).Trim();
                                    dr["Emp_Code"] = Convert.ToString(Dt.Rows[i]["EMPLOYEE_CODE"].ToString()).Trim();
                                    dr["Emp_Name"] = Convert.ToString(Dt.Rows[i]["EMPLOYEE_NAME"].ToString()).Trim();
                                    dr["Date"] = Convert.ToString(Dt.Rows[i]["DATE"].ToString()).Trim();
                                    dr["Despatch_No"] = Convert.ToString(Dt.Rows[i]["DESPATCH_No"].ToString()).Trim();

                                    dr["Product_Gift_Erp_Code"] = Convert.ToString(Dt.Rows[i]["PRODUCT_GIFT_ERP_CODE"].ToString()).Trim();
                                    dr["Product_Gift_Name"] = Convert.ToString(Dt.Rows[i]["PRODUCT_GIFT_NAME"].ToString()).Trim();
                                    dr["Product_Gift_Unit"] = Convert.ToString(Dt.Rows[i]["PRODUCT_GIFT_UNIT"].ToString()).Trim();
                                    dr["Despatch_Qty"] = Convert.ToString(Dt.Rows[i]["DESPATCH_QTY"].ToString()).Trim();
                                    dr["Removal_From_Depot"] = Convert.ToString(Dt.Rows[i]["REMOVAL_FROM_DEPOT"].ToString()).Trim();

                                    dr["No_Of_Caseses"] = Convert.ToString(Dt.Rows[i]["NO_OF_CASESES"].ToString()).Trim();
                                    dr["LR_Enclosed"] = Convert.ToString(Dt.Rows[i]["LR_ENCLOSED"].ToString()).Trim();


                                    tbl.Rows.Add(dr);
                                }

                                SqlBulkCopy objbulk = new SqlBulkCopy(conn);
                                objbulk.DestinationTableName = "Trans_SDN_GDN_Upload";
                                objbulk.ColumnMappings.Add("Division_Code", "Division_Code");
                                objbulk.ColumnMappings.Add("Created_Date", "Created_Date");
                                objbulk.ColumnMappings.Add("Sess_Id", "Sess_Id");
                                objbulk.ColumnMappings.Add("SDN_GDN_Type", "SDN_GDN_Type");
                                objbulk.ColumnMappings.Add("Excel_Name", "Upl_Excel_Name");
                                objbulk.ColumnMappings.Add("Sl_No", "Upl_Sl_No");
                                objbulk.ColumnMappings.Add("Emp_Code", "Upl_Emp_Code");
                                objbulk.ColumnMappings.Add("Emp_Name", "Upl_Emp_Name");
                                objbulk.ColumnMappings.Add("Date", "Upl_Date");
                                objbulk.ColumnMappings.Add("Despatch_No", "Upl_Despatch_No");

                                objbulk.ColumnMappings.Add("Product_Gift_Erp_Code", "Upl_Product_Gift_Erp_Code");
                                objbulk.ColumnMappings.Add("Product_Gift_Name", "Upl_Product_Gift_Name");
                                objbulk.ColumnMappings.Add("Product_Gift_Unit", "Upl_Product_Gift_Unit");
                                objbulk.ColumnMappings.Add("Despatch_Qty", "Upl_Despatch_Qty");
                                objbulk.ColumnMappings.Add("Removal_From_Depot", "Upl_Removal_From_Depot");

                                objbulk.ColumnMappings.Add("No_Of_Caseses", "Upl_No_Of_Caseses");
                                objbulk.ColumnMappings.Add("LR_Enclosed", "Upl_LR_Enclosed");

                                if (conn.State == ConnectionState.Closed) conn.Open();
                                objbulk.WriteToServer(tbl);
                                conn.Close();
                            }
                            if (datacnt == 0)
                            {
                                errupl = false;
                                dspstr = "<Script language='javascript'>alert('Excel Data Should not be Empty!!!!');window.location.href='Upload_SDN_GDN.aspx';</script>";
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
            SqlCommand cmd;
            string sql = "";
            if (idmode.SelectedValue == "Delete_Insert")
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                sql = "delete from Trans_Sample_Despatch_Head where Sf_Code in (Select Sf_Code from Mas_Salesforce where Division_Code = '" + div_code + "' and sf_emp_id in (Select Upl_Emp_Code from Trans_SDN_GDN_Upload where Sess_Id = '" + sfall + "'  and Division_Code = '" + div_code + "' and Month(Upl_Date)=0 and Year(Upl_Date)=0))";
                cmd = new SqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
                conn.Close();
            }
        
            if (conn.State == ConnectionState.Closed) conn.Open();
            sql = "INSERT INTO Trans_Sample_Despatch_Head(Sf_Code, Division_Code, Trans_Month, Trans_Year, Created_Date, Updated_Date, Trans_month_year) " +
            "Select Sf_Code,Division_Code,Mn,Yr,getdate(),'',getdate() from (" +
            "Select Sf_Code_Mas,Sf_Code,Division_Code,Mn,Yr from (" +
            " Select distinct IsNull(TD.Sf_Code,'') Sf_Code_Mas,MS.Sf_Code,HU.Division_Code,Month(HU.Upl_Date)Mn,Year(HU.Upl_Date)Yr " +
            "from Trans_SDN_GDN_Upload HU join Mas_Salesforce MS on HU.Upl_Emp_Code = MS.sf_emp_id and cast(HU.Division_Code as varchar)+','=MS.Division_Code join Mas_PRoduct_Detail PR on HU.Upl_Product_Gift_Erp_Code = PR.Sample_Erp_Code and HU.Division_Code = PR.Division_Code left outer join Trans_Sample_Despatch_Head TD on MS.Sf_Code=TD.Sf_Code and Trans_Month=Month(HU.Upl_Date)and Trans_Year=Year(HU.Upl_Date) where HU.Sess_Id = '" + sfall + "' and HU.Division_Code = '" + div_code + "' ) as p where Sf_Code_Mas='') as q   ";
            cmd = new SqlCommand(sql, conn);
            cmd.ExecuteNonQuery();
            //conn.Close();
            //if (conn.State == ConnectionState.Closed) conn.Open();
            str1 = "INSERT INTO Trans_Sample_Despatch_Details(Trans_sl_No,Division_Code,Product_Code,Product_Sale_Unit,Despatch_Qty,productc,Productsaleunit,MRP_Price,Retailor_Price,Distributor_Price,NSR_Price,Sample_Price,Received_Flag,Despatch_Actual_qty)" +
                "Select TH.Trans_sl_No,SG.Division_Code,Upl_Product_Gift_Name,Upl_Product_Gift_Unit,Upl_Despatch_Qty,PR.Product_Code_SlNo,'','','','','',MR.Sample_Price,'','' from Trans_SDN_GDN_Upload SG join Mas_Salesforce MS on SG.Upl_Emp_Code = MS.sf_emp_id and cast(SG.Division_Code as varchar) + ',' = MS.Division_Code join Trans_Sample_Despatch_Head TH on TH.Sf_Code = MS.Sf_Code  and TH.Trans_Month = Month(SG.Upl_Date) and TH.Trans_Year = Year(SG.Upl_Date) " +
                " join Mas_PRoduct_Detail PR on SG.Upl_Product_Gift_Erp_Code = PR.Sample_Erp_Code and SG.Division_Code = PR.Division_Code " +
                " join Mas_Product_State_Rates MR on MR.State_Code = MS.State_Code and MR.Product_Detail_Code = PR.Product_Detail_Code and  " +
                " MR.Division_Code = PR.Division_Code where SG.Sess_Id = '" + sfall + "' and SG.Division_Code = '" + div_code + "' ";
            cmd1 = new SqlCommand(str1, conn);
            cmd1.ExecuteNonQuery();
            conn.Close();
         
            if (conn.State == ConnectionState.Closed) conn.Open();
            sql = "INSERT INTO Trans_Input_Despatch_Head(Sf_Code, Division_Code, Trans_Month, Trans_Year, Created_Date, Updated_Date, Trans_month_year) " +
            "Select Sf_Code,Division_Code,Mn,Yr,getdate(),'',getdate() from (" +
            "Select Sf_Code_Mas,Sf_Code,Division_Code,Mn,Yr from (" +
            " Select distinct IsNull(TD.Sf_Code,'') Sf_Code_Mas,MS.Sf_Code,HU.Division_Code,Month(HU.Upl_Date)Mn,Year(HU.Upl_Date)Yr " +
            "from Trans_SDN_GDN_Upload HU join Mas_Salesforce MS on HU.Upl_Emp_Code = MS.sf_emp_id and cast(HU.Division_Code as varchar)+','=MS.Division_Code join Mas_Gift PR on HU.Upl_Product_Gift_Erp_Code = PR.Gift_SName and HU.Division_Code = PR.Division_Code left outer join Trans_Input_Despatch_Head TD on MS.Sf_Code=TD.Sf_Code and Trans_Month=Month(HU.Upl_Date)and Trans_Year=Year(HU.Upl_Date) where HU.Sess_Id = '" + sfall + "' and HU.Division_Code = '" + div_code + "') as p where Sf_Code_Mas='') as q   ";
            cmd = new SqlCommand(sql, conn);
            cmd.ExecuteNonQuery();
            //conn.Close();
            //if (conn.State == ConnectionState.Closed) conn.Open();
            str1 = "INSERT INTO Trans_Input_Despatch_Details(Trans_sl_No,Division_Code,Gift_Name,Despatch_Qty,productc,MRP_Price,Retailor_Price,Distributor_Price,Sample_Price,Gift_Name_Code,Pack,Received_Flag,Despatch_Actual_qty)" +
                "Select TH.Trans_sl_No,SG.Division_Code,Upl_Product_Gift_Name,Upl_Despatch_Qty,PR.Gift_Code,'','','',0 Sample_Price,Upl_Product_Gift_Erp_Code,Upl_Product_Gift_Unit,'','' from Trans_SDN_GDN_Upload SG join Mas_Salesforce MS on SG.Upl_Emp_Code = MS.sf_emp_id and cast(SG.Division_Code as varchar) + ',' = MS.Division_Code join Trans_Input_Despatch_Head TH on TH.Sf_Code = MS.Sf_Code  and TH.Trans_Month = Month(SG.Upl_Date) and TH.Trans_Year = Year(SG.Upl_Date) " +
              " join Mas_Gift PR on SG.Upl_Product_Gift_Erp_Code = PR.Gift_SName and SG.Division_Code = PR.Division_Code " +
              " where SG.Sess_Id = '" + sfall + "' and SG.Division_Code = '" + div_code + "' ";
            cmd1 = new SqlCommand(str1, conn);
            cmd1.ExecuteNonQuery();
            conn.Close();

        if (conn.State == ConnectionState.Closed) conn.Open();
        str1 = "Insert into Trans_SDN_GDN_Upload_Save (Sf_Code,Division_Code,Created_Date,Sess_Id,SDN_GDN_Type,Upl_Excel_Name,Upl_Sl_No,Upl_Emp_Code,Upl_Emp_Name,Upl_Date,Upl_Despatch_No,Upl_Product_Gift_Erp_Code,Upl_Product_Gift_Name,Upl_Product_Gift_Unit,Upl_Despatch_Qty,Upl_Removal_From_Depot,Upl_No_Of_Caseses,Upl_LR_Enclosed,Act_Flag) Select MS.Sf_Code, HU.Division_Code, HU.Created_Date, Sess_Id, SDN_GDN_Type, Upl_Excel_Name," +
            " Upl_Sl_No, Upl_Emp_Code,Upl_Emp_Name,Upl_Date,Upl_Despatch_No,Upl_Product_Gift_Erp_Code,Upl_Product_Gift_Name," +
            "Upl_Product_Gift_Unit,Upl_Despatch_Qty,Upl_Removal_From_Depot,Upl_No_Of_Caseses,Upl_LR_Enclosed,0 from  Trans_SDN_GDN_Upload HU join Mas_Salesforce MS on HU.Upl_Emp_Code = MS.sf_emp_id and cast(HU.Division_Code as varchar)+','=MS.Division_Code  where Sess_Id='" + sfall + "' and HU.Division_Code = '" + div_code + "' ";
        cmd1 = new SqlCommand(str1, conn);
        cmd1.ExecuteNonQuery();
        conn.Close();

        //Response.End();
        bool prestus = DeleteUpl();
        if (prestus == true) { dspstr = "<Script language='javascript'>alert('Uploaded Successfully!!!!');window.location.href='Upload_SDN_GDN.aspx';</script>"; } else { dspstr = "<Script language='javascript'>alert('Error!!!.Master Data Mismatch');window.location.href='Upload_SDN_GDN.aspx';</script>"; }
        //if (prestus == true) { dspstr = "<Script language='javascript'>alert('Uploaded Successfully!!!!');</script>"; } else { dspstr = "<Script language='javascript'>alert('Error!!!.Master Data Mismatch');</script>"; }
        ClientScript.RegisterStartupScript(GetType(), "Message", dspstr);

    }
    protected bool DeleteUpl()
    {
        if (conn.State == ConnectionState.Closed) conn.Open();
        str1 = "Delete from Trans_SDN_GDN_Upload where Sess_Id='" + sfall + "' and Division_Code = '" + div_code + "' ";
        cmd1 = new SqlCommand(str1, conn);
        cmd1.ExecuteNonQuery();
        conn.Close();
        return true;
    }
    protected void btnUpload_Click(object sender, EventArgs e)
    {
        displbl.Text = "";
        if (idtype.SelectedValue == "")
        {
            displbl.Text = "Select the Type";
        }
        else if (idmode.SelectedValue == "")
        {
            displbl.Text = "Select the Mode";
        }
        else
        {
            if (FlUploadcsv.HasFile == true)
            {
                errupl = true;
                bool prestus = DeleteUpl();
                if (prestus == true)
                {
                    ImporttoDatatable();
                    chkuplstatus();
                    if (errupl == true) { InsertData(); }
                }
            }
            else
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
            string fileName = Server.MapPath("~\\Document\\UPL_SDN_GDN_Details.xlsx");
            Response.AppendHeader("Content-Disposition", "attachment; filename=UPL_SDN_GDN_Details.xlsx");
            Response.TransmitFile(fileName);
            Response.End();

        }
        catch (Exception ex)
        {
            // lblMessage.Text = ex.Message;
        }
    }
    protected DataSet chkerr()
    {
        if (conn.State == ConnectionState.Closed) conn.Open();
        str1 = "Select Upl_Sl_No,sf_emp_id,Upl_Emp_Code,Upl_Emp_Name,IsNull(Gift_Name_Mas,'')Gift_Name_Mas,IsNull(Product_Detail_Name_Mas,'')Product_Detail_Name_Mas,left(Upl_Date,10),Upl_Despatch_No,Upl_Product_Gift_Erp_Code," +
        "Upl_Product_Gift_Name,Upl_Product_Gift_Unit,rwcnt,SDN_GDN_Type from(Select distinct Upl_Sl_No," +
        "IsNull(MS.sf_emp_id,'error')sf_emp_id,HU.Upl_Emp_Code,HU.Upl_Emp_Name,HU.Upl_SDN_GDN_Sln," +
        "Replace(IsNull(MH.Gift_Name,''),' ','') Gift_Name_Mas,Replace(IsNull(MP.Product_Detail_Name,''),' ','') Product_Detail_Name_Mas," +
        "Upl_Date,Upl_Despatch_No," +
        "Upl_Product_Gift_Erp_Code,Upl_Product_Gift_Name,Upl_Product_Gift_Unit," +
        "rwcnt=(Select count(distinct Upl_SDN_GDN_Sln) from Trans_SDN_GDN_Upload where Upl_Emp_Code=HU.Upl_Emp_Code and Upl_Date=HU.Upl_Date and Upl_Product_Gift_Erp_Code=HU.Upl_Product_Gift_Erp_Code  and Division_Code='" + div_code + "'),SDN_GDN_Type from Trans_SDN_GDN_Upload HU left outer join Mas_Salesforce MS on HU.Upl_Emp_Code = MS.sf_emp_id and cast(HU.Division_Code as varchar)+','=MS.Division_Code left outer join Mas_Gift MH on MH.Gift_SName = HU.Upl_Product_Gift_Erp_Code and MH.Division_Code=HU.Division_Code left outer join Mas_Product_Detail MP on MP.Sample_Erp_Code = HU.Upl_Product_Gift_Erp_Code and MP.Division_Code=HU.Division_Code where HU.Sess_Id = '" + sfall + "' and HU.Division_Code = '" + div_code + "' " +
        ") as p where(LTrim(RTrim(Upl_Emp_Name))='' or sf_emp_id = 'error' or (IsNull(Gift_Name_Mas,'')='' and IsNull(Product_Detail_Name_Mas,'')='') or rwcnt>1)";

        cmd1 = new SqlCommand(str1, conn);
        //Response.Write(str1);
        DataTable tbl1 = new DataTable();
        tbl1.Load(cmd1.ExecuteReader());
        ds1.Clear();
        ds1.Tables.Add(tbl1);
        conn.Close();
        return ds1;
    }
}