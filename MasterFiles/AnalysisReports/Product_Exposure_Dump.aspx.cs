using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Drawing.Imaging;
using DBase_EReport;
using System.Net;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using System.Web.Services;
using System.Text;
//using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.xml.simpleparser;
using iTextSharp.text.xml;
using iTextSharp.text.io;
using System.IO;
using System.Data.Sql;
using DBase_EReport;
using ClosedXML;
public partial class MasterFiles_AnalysisReports_Product_Exposure_Dump : System.Web.UI.Page
{
    DataSet dsSalesForce = null;
    DataSet dsDivision = null;
    DataSet dsdiv = null;
    string div_code = string.Empty;
    string sf_code = string.Empty;
    string sf_type = string.Empty;
    DataTable dt = new DataTable();
    string strQry = string.Empty;
    DB_EReporting db_ER = new DB_EReporting();
    DataSet dsDes = new DataSet();
    protected void Page_Load(object sender, EventArgs e)
    {
        sf_code = Session["sf_code"].ToString();
        if (!Page.IsPostBack)
        {
            if (Session["sf_type"].ToString() == "1")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MR_Menu c1 =
               (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;

                FillMasterList();
                ddlFieldForce.SelectedValue = Session["sf_code"].ToString();
                ddlFieldForce.Enabled = false;
            }
            else if (Session["sf_type"].ToString() == "2")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MGR_Menu c1 =
               (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;
                FillManagers();
                //FillColor();
                 FillMRManagers1();
                //  BindDate();
            }
            else if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
            {
                div_code = Session["div_code"].ToString();
                if (div_code.Contains(','))
                {
                    div_code = div_code.Remove(div_code.Length - 1);
                }
                UserControl_MenuUserControl c1 =
               (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(c1);
                //c1.Title = Page.Title;
                //c1.FindControl("btnBack").Visible = false;
                FillColor();
                FillMRManagers();
            }
            Fill_Prod();
            BindDate();
        }
        else
        {
            if (Session["sf_type"].ToString() == "1")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MR_Menu c1 =
               (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;

            }

            else if (Session["sf_type"].ToString() == "2")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MGR_Menu c1 =
               (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;

            }
            else if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
            {
                div_code = Session["div_code"].ToString();
                if (div_code.Contains(','))
                {
                    div_code = div_code.Remove(div_code.Length - 1);
                }
                UserControl_MenuUserControl c1 =
               (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(c1);
                //c1.Title = Page.Title;
                //c1.FindControl("btnBack").Visible = false;

            }
        }
        FillColor();

    }

    private void FillManagers()
    {
        SalesForce sf = new SalesForce();
        DataSet dsmgrsf = new DataSet();
        SalesForce ds = new SalesForce();

        // Check if the manager has a team
        DataSet DsAudit = ds.SF_Hierarchy(div_code, sf_code);
        if (DsAudit.Tables[0].Rows.Count > 0)
        {
            //   dsSalesForce = sf.SalesForceListMgrGet(div_code, sf_code);
            dsSalesForce = sf.sp_UserList_Hierarchy_Active_MGR(div_code, sf_code);
        }
        else
        {
            // Fetch Managers Audit Team
            DataTable dt = ds.getAuditManagerTeam(div_code, sf_code, 0);
            dsmgrsf.Tables.Add(dt);
            dsSalesForce = dsmgrsf;
        }

        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();

            ddlSF.DataTextField = "Desig_Color";
            ddlSF.DataValueField = "sf_code";
            ddlSF.DataSource = dsSalesForce;
            ddlSF.DataBind();
        }
        FillColor();


    }

    private void FillMasterList()
    {
        SalesForce sf = new SalesForce();
        //dsSalesForce = sf.SalesForceListMgrGet(div_code, sf_code);
        dsSalesForce = sf.AllFieldforce_MR_Novacant(div_code, sf_code);

        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();
            ddlFieldForce.Items.Insert(0, new ListItem("--Select--", ""));
            FillColor();
        }
    }

    private void FillMRManagers()
    {
        SalesForce sf = new SalesForce();
        dsSalesForce = sf.UserList_Hierarchy(div_code, "admin");
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            //dsSalesForce.Tables[0].Rows[1].Delete();
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();

            ddlSF.DataTextField = "des_color";
            ddlSF.DataValueField = "sf_code";
            ddlSF.DataSource = dsSalesForce;
            ddlSF.DataBind();

        }

        FillColor();
    }
    private void FillColor()
    {
        int j = 0;


        foreach (System.Web.UI.WebControls.ListItem ColorItems in ddlSF.Items)
        {
            string bcolor = "#" + ColorItems.Text;
            ddlFieldForce.Items[j].Attributes.Add("style", "background-color:" + bcolor);
            j = j + 1;

        }
    }

    private void FillMRManagers1()
    {
        SalesForce sf = new SalesForce();

        DataSet dsmgrsf = new DataSet();
        SalesForce ds = new SalesForce();

        DataSet DsAudit = ds.SF_Hierarchy(div_code, sf_code);
        if (DsAudit.Tables[0].Rows.Count > 0)
        {
            dsSalesForce = sf.SalesForceListMgrGet(div_code, sf_code);
        }
        else
        {
            DataTable dt = ds.getAuditManagerTeam(div_code, sf_code, 0);
            dsmgrsf.Tables.Add(dt);
            dsSalesForce = dsmgrsf;
        }

       // dsSalesForce = sf.SalesForceListMgrGet_MgrOnly(div_code, sf_code);
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();

            ddlSF.DataTextField = "desig_color";
            ddlSF.DataValueField = "sf_code";
            ddlSF.DataSource = dsSalesForce;
            ddlSF.DataBind();
        }
        FillColor();


    }
    private void BindDate()
    {
        TourPlan tp = new TourPlan();
        DataSet dsTP = new DataSet();

        dsTP = tp.Get_TP_Edit_Year(div_code);
        if (dsTP.Tables[0].Rows.Count > 0)
        {
            for (int k = Convert.ToInt16(dsTP.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
            {
                ddlFrmYear.Items.Add(k.ToString());

            }

            ddlFrmYear.Text = DateTime.Now.Year.ToString();

            ddlFrmMonth.SelectedValue = DateTime.Now.Month.ToString();

        }
    }


    private void Fill_Prod() 
    {
        DataSet dsProd = new DataSet();
        strQry = "select Product_Code_SlNo,Product_Detail_Name from mas_product_detail where division_code='" + div_code + "' and Product_Active_Flag=0  " +
               " order by Product_Detail_Name ";
        dsProd = db_ER.Exec_DataSet(strQry);
        if (dsProd.Tables[0].Rows.Count > 0)
        {
            chk_Prodbind.DataSource = dsProd;
            chk_Prodbind.DataTextField = "Product_Detail_Name";
            chk_Prodbind.DataValueField = "Product_Code_SlNo";
            chk_Prodbind.DataBind();
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        //changes S by Preethi
        string drs_tag = string.Empty;
        string Prodbind = string.Empty;
        
        drs_tag = "1";
        if (chktagdrs.Checked)
        {
            drs_tag = "2";
        }

        for (int iIndex = 0; iIndex < chk_Prodbind.Items.Count; iIndex++)
        {
            if (chk_Prodbind.Items[iIndex].Selected == true)
            {
                Prodbind += chk_Prodbind.Items[iIndex].Value + ",";
            }
        } 

        DataSet dsPr = new DataSet();
        if (chkprod.Checked)
        {
            strQry = "select Product_Code_SlNo,Product_Detail_Name from mas_product_detail where division_code='" + div_code + "' and Product_Active_Flag=0  " +
               "and charindex(','+cast(Product_Code_SlNo as varchar)+',',','+ '" + Prodbind + "') >0 order by Product_Detail_Name ";
        }
        else if (!chkprod.Checked)
        {
            //strQry = "select Product_Code_SlNo,Product_Detail_Name from mas_product_detail where division_code='" + div_code + "' and Product_Active_Flag=0  " +
            //   " order by Product_Detail_Name ";
            strQry = "select Product_Code_SlNo,Product_Detail_Name from mas_product_detail where division_code='" + div_code + "' and Product_Active_Flag=0  " +
               "and charindex(','+cast(Product_Code_SlNo as varchar)+',',','+ '" + Prodbind + "') >0 order by Product_Detail_Name ";
        }
        //changes E by Preethi and Procedure

        dsPr = db_ER.Exec_DataSet(strQry);
        string pr_code = string.Empty;
        DataTable dtProd = new DataTable();
        dtProd.Columns.Add("INX", typeof(int)).AutoIncrement = true;
        dtProd.Columns["INX"].AutoIncrementStep = 1;
        dtProd.Columns["INX"].AutoIncrementSeed = 1;
        dtProd.Columns.Add("P_Code", typeof(int));

        if (dsPr.Tables[0].Rows.Count > 0)
        {
            for (int i = 0; i < dsPr.Tables[0].Rows.Count; i++)
            {
                dtProd.Rows.Add(null, dsPr.Tables[0].Rows[i]["Product_Code_SlNo"].ToString());
            }
        }

        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        SqlCommand cmd = new SqlCommand("Listeddr_Product_Exp_Dump_crn", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", div_code);
        cmd.Parameters.AddWithValue("@Msf_code", ddlFieldForce.SelectedValue);
        cmd.Parameters.AddWithValue("@cMnth", Convert.ToInt32(ddlFrmMonth.SelectedValue.Trim()));
        cmd.Parameters.AddWithValue("@cYr", Convert.ToInt32(ddlFrmYear.SelectedValue.Trim()));
        cmd.Parameters.AddWithValue("@Prod_Code", dtProd);
        cmd.Parameters.AddWithValue("@Mode", drs_tag);

        cmd.CommandTimeout = 8000;
        SqlDataAdapter da = new SqlDataAdapter(cmd);

        DataSet ds = new DataSet();
        SalesForce sf = new SalesForce();
        da.Fill(ds);
        ds.Tables[0].Columns.Remove("listeddrcode");
        ds.Tables[0].Columns.Remove("sf_code");
        ds.Tables[0].Columns.Remove("listeddrcode1");
        ds.Tables[0].Columns.Remove("Product_map");
        dt = ds.Tables[0];
        con.Close();
        int countRow = dt.Rows.Count;
        int countCol = dt.Columns.Count;

        for (int iCol = 0; iCol < countCol; iCol++)
        {
            DataColumn col = dt.Columns[iCol];
            if (col.ColumnName != "sno" && col.ColumnName != "sf_name" && col.ColumnName != "Designation" && col.ColumnName != "HQ" && col.ColumnName != "Country/State" && col.ColumnName != "ListedDr_Name" && col.ColumnName != "Cat" && col.ColumnName != "Spec" && col.ColumnName != "Dr Code" && col.ColumnName != "SubDivision_Name" && col.ColumnName != "Level 1 HQ" && col.ColumnName != "Level 2 HQ")
            {
                if (col.ColumnName == "_0_0_AAT")
                {
                    dt.Columns[iCol].ColumnName = "MR Visit Count";
                    dt.AcceptChanges();
                }
                else if (col.ColumnName == "_0_0_ABT")
                {
                    dt.Columns[iCol].ColumnName = "MR Visit Date";
                    dt.AcceptChanges();
                }
                else
                {

                    //  des_code = col.ColumnName.Split('_').Last();
                    DataSet dsp = new DataSet();
                    string[] Prd = col.ColumnName.Split('_');
                    pr_code = Prd[1].Trim().ToString();
                    Product prd = new Product();
                    dsp = prd.getProduct_Dump(div_code, pr_code);
                    Boolean columnExists = dt.Columns.Contains(dsp.Tables[0].Rows[0]["Product_Detail_Name"].ToString() + " Visit Count");
                    Boolean columnExists2 = dt.Columns.Contains(dsp.Tables[0].Rows[0]["Product_Detail_Name"].ToString() + " Visit Date");
                    Boolean columnExists3 = dt.Columns.Contains(dsp.Tables[0].Rows[0]["Product_Detail_Name"].ToString() + " Tagged");
                    if (columnExists == true && columnExists3 == false && columnExists2 == false)
                    {
                        dt.Columns[iCol].ColumnName = dsp.Tables[0].Rows[0]["Product_Detail_Name"].ToString() + " Visit Date";


                    }
                    else if (columnExists == true && columnExists2 == true)
                    {
                        dt.Columns[iCol].ColumnName = dsp.Tables[0].Rows[0]["Product_Detail_Name"].ToString() + " Tagged";
                    }
                    else
                    {
                        dt.Columns[iCol].ColumnName = dsp.Tables[0].Rows[0]["Product_Detail_Name"].ToString() + " Visit Count";
                    }
                    dt.AcceptChanges();
                }
            }
        }



        //Developed by JASMINE
        Response.ClearContent();
        Response.Buffer = true;
        Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "Exposure_Dump.xls"));
        Response.ContentType = "application/ms-excel";
        //DataTable dt = BindDatatable();
        string str = string.Empty;
        foreach (DataColumn dtcol in dt.Columns)
        {
            Response.Write(str + dtcol.ColumnName);
            str = "\t";
        }
        Response.Write("\n");
        foreach (DataRow dr in dt.Rows)
        {
            str = "";
            for (int j = 0; j < dt.Columns.Count; j++)
            {
                Response.Write(str + Convert.ToString(dr[j]));
                str = "\t";
            }
            Response.Write("\n");
        }
        Response.End();


        //ClosedXML.Excel.XLWorkbook wbook = new ClosedXML.Excel.XLWorkbook();
        //wbook.Worksheets.Add(dt, "tab1");
        //// Prepare the response
        //HttpResponse httpResponse = Response;
        //httpResponse.Clear();
        //httpResponse.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        ////Provide you file name here
        //httpResponse.AddHeader("content-disposition", "attachment;filename=\"Dump.xlsx\"");

        //// Flush the workbook to the Response.OutputStream
        //using (MemoryStream memoryStream = new MemoryStream())
        //{
        //    wbook.SaveAs(memoryStream);
        //    memoryStream.WriteTo(httpResponse.OutputStream);
        //    memoryStream.Close();
        //}
        //httpResponse.End();
    }
}