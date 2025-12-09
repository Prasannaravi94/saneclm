using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Drawing.Imaging;
using System.Data.SqlClient;

public partial class MasterFiles_Options_MR_ListedDoctor_Listed_Dr_Ccl_Change_View_Detail : System.Web.UI.Page
{

    string pDoc_Sln_Ccl_No = string.Empty;
    string pexistccl = string.Empty;
    string psf_code = string.Empty;
    string pdiv_code = string.Empty;
    SqlCommand cmd1;
    string str1 = "", psf="";
    SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);

    public string pappstus,phsf_name, pdocnm1, pdocaddr1,pphno1,pemail1,pdob1,pdow1,pqua1,pspec1,pcat1,pter1, pclass1, prem1;
    public string pdocnm2, pdocaddr2, pphno2, pemail2, pdob2, pdow2, pqua2, pspec2, pcat2, pter2, pclass2, prem2;

    public int prescnt1=0;
    public int prescnt2 = 0;

    public int prolen = 0;
    public int pstate = 0;
    public int grdvwrnt = 0;
    DataSet dscom = null;
    DataSet dsFld = null;
    DataSet dsStockist = null;
    DataSet dsProduct = null;
    DataSet dsComData = null;
    string div_code = string.Empty;
    DataSet dsDivision = null;
    DataSet dsState = null;
    string sState = string.Empty;

    string[] statecd;
    string state_cd = string.Empty;

    List<string> Lst1 = new List<string>();
    List<string> Lst2 = new List<string>();
    SfDetails sfd = new SfDetails();

    protected void Page_Load(object sender, EventArgs e)
    {
        pDoc_Sln_Ccl_No = Request.QueryString["Doc_Sln_Ccl_No"];
        psf = Request.QueryString["sf"];
          
        if (!Page.IsPostBack)
        {
            LoadDetails();
        } 
       
    }
    protected void LoadDetails()
    {
        GetSf();
        GetDivDetails();
        FillDocDetails1();
        propromo1();
        proprescribe1();
        FillDocDetails2();
        propromo2();
        proprescribe2();
    }
    protected void GetSf()
    {
        if (conn.State == ConnectionState.Closed) conn.Open();
        str1 = "Select Sf_Name,sf_Designation_Short_Name,Sf_HQ from Mas_Salesforce where Sf_Code='" + psf + "'";
        cmd1 = new SqlCommand(str1, conn);
        DataTable tbl1 = new DataTable();
        dsProduct = new DataSet();
        tbl1.Load(cmd1.ExecuteReader());
        dsProduct.Clear();
        dsProduct.Tables.Add(tbl1);
        conn.Close();
        if (dsProduct.Tables[0].Rows.Count > 0)
        {
            phsf_name = dsProduct.Tables[0].Rows[0]["Sf_Name"].ToString() + " - " + dsProduct.Tables[0].Rows[0]["sf_Designation_Short_Name"].ToString() + " - " + dsProduct.Tables[0].Rows[0]["Sf_HQ"].ToString();
            hsf_name.Value = phsf_name;
        }
    }
    private void GetDivDetails()
    {
        if (conn.State == ConnectionState.Closed) conn.Open();
        str1 = "Select H.Exist_Doc_Sln_Ccl_No,H.Sf_Code,H.Division_Code,case Act_Status when 0 then 'Approval Pending' when 1 then 'Rejected' when 2 then 'Approved' end Status From Mas_Proposed_Doctor_Details H  where H.Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "' ";
        cmd1 = new SqlCommand(str1, conn);
        DataTable tbl1 = new DataTable();
        dsProduct = new DataSet();
        tbl1.Load(cmd1.ExecuteReader());
        dsProduct.Clear();
        dsProduct.Tables.Add(tbl1);
        conn.Close();
        if (dsProduct.Tables[0].Rows.Count > 0)
        {
            pexistccl = dsProduct.Tables[0].Rows[0]["Exist_Doc_Sln_Ccl_No"].ToString();
            psf_code = dsProduct.Tables[0].Rows[0]["Sf_Code"].ToString();
            pdiv_code = dsProduct.Tables[0].Rows[0]["Division_Code"].ToString();
            pappstus = dsProduct.Tables[0].Rows[0]["Status"].ToString();
            hsf.Value = psf_code;
            hdiv.Value = pdiv_code;
        } else {
            Response.Write("<center><br><Br><Br><br>Record's Not Found.</center>");
            Response.End();
        }
    }
    private void FillDocDetails1()
    {
        if (conn.State == ConnectionState.Closed) conn.Open();
        str1 = "Select Doc_Name,Doc_Address,Doc_Phone,Doc_Email,convert(varchar(10),Doc_DOB,126)Doc_DOB_DDMMYYYY,convert(varchar(10),Doc_DOW,126)Doc_DOW_DDMMYYYY,H.Doc_Qual,H.Doc_Special_Code,H.Doc_Cat_Code,H.Territory_Code,Remarks,Doc_QuaName,Doc_Cat_Name,Doc_Special_Name,Territory_Name,Doc_ClsName From Mas_Proposed_Doctor_Details_History H join Mas_Doc_Qualification Q on H.Doc_Qual=Q.Doc_QuaCode and H.Division_Code=Q.Division_Code join Mas_Doctor_Category C on H.Doc_Cat_Code=C.Doc_Cat_Code and H.Division_Code=C.Division_Code join Mas_Doctor_Speciality S on H.Doc_Special_Code=S.Doc_Special_Code and H.Division_Code=S.Division_Code join Mas_Territory_Creation T on H.Territory_Code=T.Territory_Code and H.Division_Code=T.Division_Code join Mas_Doc_Class MC on H.Doc_Class_Code=MC.Doc_ClsCode and H.Division_Code=MC.Division_Code and Doc_Sln_Ccl_No='" + pexistccl + "' and H.Row_Max_Sln in (Select Max(Row_Max_Sln) from Mas_Proposed_Doctor_Details_History where Doc_Sln_Ccl_No='" + pexistccl + "') ";

        cmd1 = new SqlCommand(str1, conn);
        DataTable tbl1 = new DataTable();
        dsProduct = new DataSet();
        tbl1.Load(cmd1.ExecuteReader());
        dsProduct.Clear();
        dsProduct.Tables.Add(tbl1);
        conn.Close();
        if (dsProduct.Tables[0].Rows.Count > 0)
        {
            for (int kv = 0; kv < dsProduct.Tables[0].Rows.Count; kv++)
            {
                pdocnm1 = dsProduct.Tables[0].Rows[kv]["Doc_Name"].ToString();
                pdocaddr1 = dsProduct.Tables[0].Rows[kv]["Doc_Address"].ToString();
                pphno1= dsProduct.Tables[0].Rows[kv]["Doc_Phone"].ToString();
                pemail1 = dsProduct.Tables[0].Rows[kv]["Doc_Email"].ToString();
                pdob1 = DateTime.Now.ToString(dsProduct.Tables[0].Rows[kv]["Doc_DOB_DDMMYYYY"].ToString());
                pdow1 = DateTime.Now.ToString(dsProduct.Tables[0].Rows[kv]["Doc_DOW_DDMMYYYY"].ToString());
                pqua1 = dsProduct.Tables[0].Rows[kv]["Doc_QuaName"].ToString();
                pspec1 = dsProduct.Tables[0].Rows[kv]["Doc_Special_Name"].ToString();
                pcat1 = dsProduct.Tables[0].Rows[kv]["Doc_Cat_Name"].ToString();
                pter1 = dsProduct.Tables[0].Rows[kv]["Territory_Name"].ToString();
                pclass1 = dsProduct.Tables[0].Rows[kv]["Doc_ClsName"].ToString();
                prem1 = dsProduct.Tables[0].Rows[kv]["Remarks"].ToString();
            }
        }
    }

    private void FillDocDetails2()
    {
        if (conn.State == ConnectionState.Closed) conn.Open();
        str1 = "Select Doc_Name,Doc_Address,Doc_Phone,Doc_Email,convert(varchar(10),Doc_DOB,126)Doc_DOB_DDMMYYYY,convert(varchar(10),Doc_DOW,126)Doc_DOW_DDMMYYYY,H.Doc_Qual,H.Doc_Special_Code,H.Doc_Cat_Code,H.Territory_Code,Remarks,Doc_QuaName,Doc_Cat_Name,Doc_Special_Name,Territory_Name,Doc_ClsName From Mas_Proposed_Doctor_Details_History H join Mas_Doc_Qualification Q on H.Doc_Qual=Q.Doc_QuaCode and H.Division_Code=Q.Division_Code join Mas_Doctor_Category C on H.Doc_Cat_Code=C.Doc_Cat_Code and H.Division_Code=C.Division_Code join Mas_Doctor_Speciality S on H.Doc_Special_Code=S.Doc_Special_Code and H.Division_Code=S.Division_Code join Mas_Territory_Creation T on H.Territory_Code=T.Territory_Code and H.Division_Code=T.Division_Code join Mas_Doc_Class MC on H.Doc_Class_Code=MC.Doc_ClsCode and H.Division_Code=MC.Division_Code and Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "' and H.Row_Max_Sln in (Select Max(Row_Max_Sln) from Mas_Proposed_Doctor_Details_History where Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "') ";

        cmd1 = new SqlCommand(str1, conn);
        DataTable tbl1 = new DataTable();
        dsProduct = new DataSet();
        tbl1.Load(cmd1.ExecuteReader());
        dsProduct.Clear();
        dsProduct.Tables.Add(tbl1);
        conn.Close();
        if (dsProduct.Tables[0].Rows.Count > 0)
        {
            for (int kv = 0; kv < dsProduct.Tables[0].Rows.Count; kv++)
            {
                pdocnm2 = dsProduct.Tables[0].Rows[kv]["Doc_Name"].ToString();
                pdocaddr2 = dsProduct.Tables[0].Rows[kv]["Doc_Address"].ToString();
                pphno2 = dsProduct.Tables[0].Rows[kv]["Doc_Phone"].ToString();
                pemail2 = dsProduct.Tables[0].Rows[kv]["Doc_Email"].ToString();
                pdob2 = DateTime.Now.ToString(dsProduct.Tables[0].Rows[kv]["Doc_DOB_DDMMYYYY"].ToString());
                pdow2 = DateTime.Now.ToString(dsProduct.Tables[0].Rows[kv]["Doc_DOW_DDMMYYYY"].ToString());
                pqua2 = dsProduct.Tables[0].Rows[kv]["Doc_QuaName"].ToString();
                pspec2 = dsProduct.Tables[0].Rows[kv]["Doc_Special_Name"].ToString();
                pcat2 = dsProduct.Tables[0].Rows[kv]["Doc_Cat_Name"].ToString();
                pter2 = dsProduct.Tables[0].Rows[kv]["Territory_Name"].ToString();
                pclass2 = dsProduct.Tables[0].Rows[kv]["Doc_ClsName"].ToString();
                prem2 = dsProduct.Tables[0].Rows[kv]["Remarks"].ToString();
            }
        }
    }
    protected void grdprodpromo1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover",
        "this.originalcolor=this.style.backgroundColor;" + " this.style.backgroundColor='#FDCB0A';");

            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=this.originalcolor;");

        }
    }
    protected void grdprodprescribe1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover",
        "this.originalcolor=this.style.backgroundColor;" + " this.style.backgroundColor='#FDCB0A';");

            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=this.originalcolor;");

        }
    }
    protected void grdprodpromo2_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover",
        "this.originalcolor=this.style.backgroundColor;" + " this.style.backgroundColor='#FDCB0A';");

            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=this.originalcolor;");

        }
    }
    protected void grdprodprescribe2_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover",
        "this.originalcolor=this.style.backgroundColor;" + " this.style.backgroundColor='#FDCB0A';");

            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=this.originalcolor;");

        }
    }
    private void propromo1()
    {
        if (conn.State == ConnectionState.Closed) conn.Open();
        str1 = "Select M.Product_Detail_Name,No_Of_Priority from  Mas_Proposed_Doctor_Details_Promoted P join Mas_Product_Detail M on P.Product_Detail_Code=M.Product_Detail_Code and P.Division_Code=M.Division_Code and M.Product_Active_Flag = 0 and P.Doc_Sln_Ccl_No='" + pexistccl + "' and Product_Checked=1 and P.Row_Max_Sln in (Select Max(Row_Max_Sln) from Mas_Proposed_Doctor_Details_Promoted where Doc_Sln_Ccl_No='" + pexistccl + "') ";
        cmd1 = new SqlCommand(str1, conn);
        DataTable tbl = new DataTable();
        tbl.Load(cmd1.ExecuteReader());
        DataSet ds1 = new DataSet();
        ds1.Clear();
        ds1.Tables.Add(tbl);
        conn.Close();
        grdprodpromo1.DataSource = ds1;
        grdprodpromo1.DataBind();
    }

    private void proprescribe1()
    {
        if (conn.State == ConnectionState.Closed) conn.Open();
        str1 = "Select M.Product_Detail_Name from Mas_Proposed_Doctor_Details_Prescribed P join Mas_Product_Detail M on P.Product_Detail_Code=M.Product_Detail_Code and P.Division_Code=M.Division_Code and P.Doc_Sln_Ccl_No='" + pexistccl + "' and P.Row_Max_Sln in (Select Max(Row_Max_Sln) from Mas_Proposed_Doctor_Details_Prescribed where Doc_Sln_Ccl_No='" + pexistccl + "')  ";
        cmd1 = new SqlCommand(str1, conn);
        DataTable tbl = new DataTable();
        tbl.Load(cmd1.ExecuteReader());
        DataSet ds1 = new DataSet();
        ds1.Clear();
        ds1.Tables.Add(tbl);
        conn.Close();
        grdprodprescribe1.DataSource = ds1;
        grdprodprescribe1.DataBind();
        prescnt1 = ds1.Tables[0].Rows.Count;
    }



    private void propromo2()
    {
        if (conn.State == ConnectionState.Closed) conn.Open();
        str1 = "Select M.Product_Detail_Name,No_Of_Priority from  Mas_Proposed_Doctor_Details_Promoted P join Mas_Product_Detail M on P.Product_Detail_Code=M.Product_Detail_Code and P.Division_Code=M.Division_Code and M.Product_Active_Flag = 0 and P.Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "' and Product_Checked=1 and P.Row_Max_Sln in (Select Max(Row_Max_Sln) from Mas_Proposed_Doctor_Details_Promoted where Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "') ";
        cmd1 = new SqlCommand(str1, conn);
        DataTable tbl = new DataTable();
        tbl.Load(cmd1.ExecuteReader());
        DataSet ds1 = new DataSet();
        ds1.Clear();
        ds1.Tables.Add(tbl);
        conn.Close();
        grdprodpromo2.DataSource = ds1;
        grdprodpromo2.DataBind();
    }

    private void proprescribe2()
    {
        if (conn.State == ConnectionState.Closed) conn.Open();
        str1 = "Select M.Product_Detail_Name from Mas_Proposed_Doctor_Details_Prescribed P join Mas_Product_Detail M on P.Product_Detail_Code=M.Product_Detail_Code and P.Division_Code=M.Division_Code and P.Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "' and P.Row_Max_Sln in (Select Max(Row_Max_Sln) from Mas_Proposed_Doctor_Details_Prescribed where Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "')  ";
        cmd1 = new SqlCommand(str1, conn);
        DataTable tbl = new DataTable();
        tbl.Load(cmd1.ExecuteReader());
        DataSet ds1 = new DataSet();
        ds1.Clear();
        ds1.Tables.Add(tbl);
        conn.Close();
        grdprodprescribe2.DataSource = ds1;
        grdprodprescribe2.DataBind();
        prescnt2 = ds1.Tables[0].Rows.Count;
    }




}