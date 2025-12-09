using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using Bus_EReport;
public partial class MasterFiles_Subdivision_Brandwise : System.Web.UI.Page
{
    #region "Declaration"
    DataSet dsSubDivision = null;
    DataSet dsSubDivBrand = null;
    int subdivcode = 0;
    int subdivision_code = 0;
    string divcode = string.Empty;
    string subdiv_sname = string.Empty;
    string subdiv_name = string.Empty;
    string test = string.Empty;
    //string count = string.Empty;
    int count = 0;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    int time;
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        divcode = Convert.ToString(Session["div_code"]);
        if (!Page.IsPostBack)
        {
            ServerStartTime = DateTime.Now;
            base.OnPreInit(e);

            FillSubdiv(divcode);
            ddlProduct.Focus();
        }

    }
    private void FillSubdiv(string divcode)
    {
        SubDivision dv = new SubDivision();
        dsSubDivBrand = dv.getSubdiv_brand(divcode);
        if (dsSubDivBrand.Tables[0].Rows.Count > 0)
        {
            ddlProduct.DataTextField = "subdivision_name";
            ddlProduct.DataValueField = "subdivision_code";
            ddlProduct.DataSource = dsSubDivBrand;
            ddlProduct.DataBind();
        }
    }
    protected void btnProduct_Click(object sender, EventArgs e)
    {
        SubDivision dv = new SubDivision();
        dsSubDivBrand = dv.getSubdiv_Prodbrand(divcode, ddlProduct.SelectedValue.ToString());
        if (dsSubDivBrand.Tables[0].Rows.Count > 0)
        {
            pnlprint.Visible = true;
            grdProduct.Visible = true;
            grdProduct.DataSource = dsSubDivBrand;
            grdProduct.DataBind();

        }
        else
        {
            grdProduct.DataSource = dsSubDivBrand;
            grdProduct.DataBind();
        }
    }
    protected void grdproduct_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        int index = e.Row.RowIndex;

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblProBraName = (Label)e.Row.FindControl("lblProBraName");
            Label lblSNo = (Label)e.Row.FindControl("lblSNo");
            Label lblProName = (Label)e.Row.FindControl("lblProName");



            if (test == lblProBraName.Text && index != 0)
            {
                lblProBraName.Text = "";
                lblSNo.Text = "";


            }
            else
            {
                count += 1;
                lblSNo.Text = Convert.ToString(count);
                test = lblProBraName.Text;

            }

        }


    }

}