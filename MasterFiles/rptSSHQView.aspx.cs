using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MasterFiles_rptSSHQView : System.Web.UI.Page
{
    string Div_Code = string.Empty;
    string Sf_Code = string.Empty;
    string FMonth = string.Empty;
    string FYear = string.Empty;
    string TMonth = string.Empty;
    string TYear = string.Empty;
    string Sf_Name = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            Div_Code = Session["div_code"].ToString();
            Sf_Code = Request.QueryString["sf_code"].ToString();
            Sf_Name = Request.QueryString["sf_name"].ToString();
            FMonth = Request.QueryString["Frm_Month"].ToString();
            FYear = Request.QueryString["Frm_year"].ToString();
            TMonth = Request.QueryString["To_Month"].ToString();
            TYear = Request.QueryString["To_year"].ToString();

            Session["sf_code"] = Sf_Code;
            Session["Frm_Month"] = FMonth;
            Session["Frm_year"] = FYear;
            Session["To_Month"] = TMonth;
            Session["To_year"] = TYear;
        }
    }
}