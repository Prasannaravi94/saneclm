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

public partial class MasterFiles_Options_MR_Listed_Dr_Ccl_Approval_History_Detail : System.Web.UI.Page
{
    string pmaxsln = "", ptyp="";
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
        pmaxsln = Request.QueryString["maxsln"];
        ptyp = Request.QueryString["typ"];

        if (!Page.IsPostBack)
        {
            GetDivDetails();
            if(ptyp=="1")
            {
                propromote();
            }
            if (ptyp == "2")
            {
                propres();
            }
        }
    }
    
    private void GetDivDetails()
    {
        if (conn.State == ConnectionState.Closed) conn.Open();
        str1 = "Select H.Sf_Code,H.Division_Code,(Select Doc_Name from Mas_Proposed_Doctor_Details_History where Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "' and Row_Max_Sln ='" + pmaxsln + "')Doc_Name From Mas_Proposed_Doctor_Details H where Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "' and Act_Status=0 ";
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
      
    private void propromote()
    {
        if (conn.State == ConnectionState.Closed) conn.Open();
        str1 = "Select  Product_Detail_Name,No_Of_Priority From Mas_Proposed_Doctor_Details_Promoted H join Mas_Product_Detail P on H.Product_Detail_Code=P.Product_Detail_Code and H.Division_Code=P.Division_Code and Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "' and Product_Checked=1 and Row_Max_Sln='"+ pmaxsln  + "' ";
        cmd1 = new SqlCommand(str1, conn);
        DataTable tbl = new DataTable();
        tbl.Load(cmd1.ExecuteReader());
        DataSet ds1 = new DataSet();
        ds1.Clear();
        ds1.Tables.Add(tbl);
        conn.Close();
        grdpromote.Visible = true;
        grdpromote.DataSource = null;
        grdpromote.DataBind();
        if (ds1.Tables[0].Rows.Count>0)
        { 
            grdpromote.DataSource = ds1;
            grdpromote.DataBind();
        }
    }
    private void propres()
    {
        if (conn.State == ConnectionState.Closed) conn.Open();
        str1 = "Select  P.Product_Detail_Name From Mas_Proposed_Doctor_Details_Prescribed H join Mas_Product_Detail P on H.Product_Detail_Code=P.Product_Detail_Code and H.Division_Code=P.Division_Code and Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "' and Row_Max_Sln='" + pmaxsln + "' ";
        cmd1 = new SqlCommand(str1, conn);
        DataTable tbl = new DataTable();
        tbl.Load(cmd1.ExecuteReader());
        DataSet ds1 = new DataSet();
        ds1.Clear();
        ds1.Tables.Add(tbl);
        conn.Close();
        grdpres.Visible = true;
        grdpres.DataSource = null;
        grdpres.DataBind();
        if (ds1.Tables[0].Rows.Count > 0)
        {
            grdpres.DataSource = ds1;
            grdpres.DataBind();
        }
    }
    protected void grdpromote_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover",
        "this.originalcolor=this.style.backgroundColor;" + " this.style.backgroundColor='#FDCB0A';");

            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=this.originalcolor;");

        }
    }
    protected void grdpres_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover",
        "this.originalcolor=this.style.backgroundColor;" + " this.style.backgroundColor='#FDCB0A';");

            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=this.originalcolor;");

        }
    }
}