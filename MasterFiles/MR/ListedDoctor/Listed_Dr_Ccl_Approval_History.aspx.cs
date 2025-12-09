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

public partial class MasterFiles_Options_MR_Listed_Dr_Ccl_Approval_History : System.Web.UI.Page
{

    string pDoc_Sln_Ccl_No = string.Empty;
    string psf_code = string.Empty;
    string pdiv_code = string.Empty;
    SqlCommand cmd1;
    string str1 = "", psf = "", phsf_name = "", pappsf = "";
    SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);

    public string pdocnm,pdocaddr,pphno,pemail,pdob,pdow,pqua,pspec,pcat,pter, pclass, prem;

    public int prescnt=0;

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
        pappsf = Request.QueryString["appsf"];
   
        if (!Page.IsPostBack)
        {
            GetDivDetails();
            proproposhist();
        }
    }
    
    private void GetDivDetails()
    {
        if (conn.State == ConnectionState.Closed) conn.Open();
        str1 = "Select H.Sf_Code,H.Division_Code,(Select Doc_Name from Mas_Proposed_Doctor_Details_History where Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "' and Row_Max_Sln in (Select Max(Row_Max_Sln) from Mas_Proposed_Doctor_Details_History where Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "'))Doc_Name From Mas_Proposed_Doctor_Details H where Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "' and Act_Status=0 ";
        cmd1 = new SqlCommand(str1, conn);
        DataTable tbl1 = new DataTable();
        dsProduct = new DataSet();
        tbl1.Load(cmd1.ExecuteReader());
        dsProduct.Clear();
        dsProduct.Tables.Add(tbl1);
        conn.Close();
        if (dsProduct.Tables[0].Rows.Count > 0)
        {
            psf_code = dsProduct.Tables[0].Rows[0]["Sf_Code"].ToString();
            pdiv_code = dsProduct.Tables[0].Rows[0]["Division_Code"].ToString();
            pdocnm = dsProduct.Tables[0].Rows[0]["Doc_Name"].ToString();

        } else {
            Response.Write("<center><br><Br><Br><br>Record's Not Found.</center>");
            Response.End();
        }
    }
     
    protected void GetSf()
    {
        if (conn.State == ConnectionState.Closed) conn.Open();
        str1 = "Select Sf_Name,sf_Designation_Short_Name,Sf_HQ from Mas_Salesforce where Sf_Code='"+ psf +"'";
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
            
        }
        if (psf != null) { 
        if (psf.ToString() == "pmt") { phsf_name = "Pmt - Pmt - ";  }
        }
    }
      
    private void proproposhist()
    {
        if (conn.State == ConnectionState.Closed) conn.Open();
        str1 = "Select H.Doc_Sln_Ccl_No,H.Sf_Code,H.Row_Max_Sln,H.Sess_Id,H.Sess_Name,Doc_Name,Doc_Address,Doc_Phone,Doc_Email,replace(convert(varchar(10),Doc_DOB,126),'1900-01-01','')Doc_DOB_DDMMYYYY,replace(convert(varchar(10),Doc_DOW,126),'1900-01-01','')Doc_DOW_DDMMYYYY,H.Doc_Qual,H.Doc_Special_Code,H.Doc_Cat_Code,H.Territory_Code,H.Doc_Class_Code,Remarks,Doc_QuaName,Doc_Cat_Name,Doc_Special_Name,Territory_Name,Doc_ClsName,H.Remarks,H.Crdt,(Select count(Doc_Sln_Ccl_No_Promoted) from Mas_Proposed_Doctor_Details_Promoted where Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "' and Sess_Id=H.Sess_Id and Product_Checked=1 ) Promocnt,(Select count(Doc_Sln_Ccl_No_Prescribed) from Mas_Proposed_Doctor_Details_Prescribed where Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "' and Sess_Id=H.Sess_Id) Prescnt From Mas_Proposed_Doctor_Details_History H join Mas_Doc_Qualification Q on H.Doc_Qual=Q.Doc_QuaCode and H.Division_Code=Q.Division_Code join Mas_Doctor_Category C on H.Doc_Cat_Code=C.Doc_Cat_Code and H.Division_Code=C.Division_Code join Mas_Doctor_Speciality S on H.Doc_Special_Code=S.Doc_Special_Code and H.Division_Code=S.Division_Code join Mas_Territory_Creation T on H.Territory_Code=T.Territory_Code and H.Division_Code=T.Division_Code join Mas_Doc_Class MC on H.Doc_Class_Code=MC.Doc_ClsCode and H.Division_Code=MC.Division_Code and Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "' ";
        cmd1 = new SqlCommand(str1, conn);
        DataTable tbl = new DataTable();
        tbl.Load(cmd1.ExecuteReader());
        DataSet ds1 = new DataSet();
        ds1.Clear();
        ds1.Tables.Add(tbl);
        conn.Close();
        grdproposdochist.DataSource = null;
        grdproposdochist.DataBind();
        if (ds1.Tables[0].Rows.Count>1)
        { 
            grdproposdochist.DataSource = ds1;
            grdproposdochist.DataBind();
        }
    }
    protected void grdproposdochist_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover",
        "this.originalcolor=this.style.backgroundColor;" + " this.style.backgroundColor='#FDCB0A';");

            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=this.originalcolor;");

        }
    }
}