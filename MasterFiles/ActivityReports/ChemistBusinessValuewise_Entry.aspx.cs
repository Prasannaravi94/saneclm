using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Bus_EReport;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.Services;
using System.Globalization;

public partial class MasterFiles_ActivityReports_ChemistBusinessValuewise_Entry : System.Web.UI.Page
{
 
    string sfCode = string.Empty;
    DCRBusinessEntry objDCRBusiness = new DCRBusinessEntry();

    Territory objTerritory = new Territory();
    DataSet dsChem = null;
    DataSet dsTrans_Bus = null;
    ListedDR lstDR = new ListedDR();
    DataSet dsTP = null;
    DataSet dsTerritory = null;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    int time;

    string div_code = string.Empty;

    protected void Page_Init(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        sfCode = Session["sf_code"].ToString();
        if (Session["sf_code"] != null && Session["sf_code"].ToString() != "")
        {
            sfCode = Session["sf_code"].ToString();
        }
        if (!Page.IsPostBack)
        {
            ServerStartTime = DateTime.Now;
            base.OnPreInit(e);
            if (Session["sf_type"].ToString() == "1")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MR_Menu c1 =
               (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                // c1.FindControl("btnBack").Visible = false;
                //linkcheck.Visible = false;
                //lblFF.Visible = false;
                ddlFieldForce.Visible = false;
                lblFieldForceName.Visible = false;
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
                c1.Title = Page.Title;
                // c1.FindControl("btnBack").Visible = false;
                this.getddlSF_Code();
            }

            TourPlan tp = new TourPlan();
            dsTP = tp.Get_TP_Edit_Year(div_code);
            if (dsTP.Tables[0].Rows.Count > 0)
            {
                for (int k = Convert.ToInt16(dsTP.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
                {
                    //ddlYear.Items.Add(k.ToString());
                    //ddlYear.SelectedValue = DateTime.Now.Year.ToString();
                }
            }
            DateTime FromMonth = DateTime.Now;
            txtMonthYear.Value = FromMonth.ToString("MMM") + "-" + DateTime.Now.Year.ToString();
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
                // c1.FindControl("btnBack").Visible = false;
            }
            else if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
            {
                sfCode = ddlFieldForce.SelectedValue;
                div_code = Session["div_code"].ToString();
                if (div_code.Contains(','))
                {
                    div_code = div_code.Remove(div_code.Length - 1);
                }
                UserControl_MenuUserControl c1 =
               (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                // c1.FindControl("btnBack").Visible = false;
            }
        }
    }
    protected override void OnLoadComplete(EventArgs e)
    {
        ServerEndTime = DateTime.Now;
        TrackPageTime();//It will give you page load time 
    }
    public void TrackPageTime()
    {
        TimeSpan serverTimeDiff = ServerEndTime.Subtract(ServerStartTime);
        time = serverTimeDiff.Minutes;
    }
    private void FillChem()
    {
        Chemist DsChem = new Chemist();

        dsChem = DsChem.getChemist_new(sfCode,div_code);

        //DataTable dt = new DataTable();
        //dt = dsChem.Tables[0].AsEnumerable().OrderBy(r => (r.Field<string>("Chem_Cat_ShortName")))
        //         .CopyToDataTable();
        int MonthVal = Convert.ToInt32(Convert.ToDateTime(txtMonthYear.Value).Month);
        int YearVal = Convert.ToInt32(Convert.ToDateTime(txtMonthYear.Value).Year);

        if (dsChem.Tables[0].Rows.Count > 0)
        {
            gvChemBusiness.DataSource = dsChem;
            gvChemBusiness.DataBind();

            foreach (GridViewRow row in gvChemBusiness.Rows)
            {
                HiddenField hdnChem;
                Label lblChem;
                TextBox txtChemBusVal;
                int iReturn = 0;

                hdnChem = (HiddenField)row.FindControl("hdnChem");
                lblChem = (Label)row.FindControl("lblChem");
                txtChemBusVal = (TextBox)row.FindControl("txtChemBusVal");

                Chemist chem = new Chemist();
                dsTrans_Bus = chem.Trans_ChemBus_Valuewise_RecordExist(hdnChem.Value, sfCode, div_code, MonthVal, YearVal);

                if (dsTrans_Bus.Tables[0].Rows.Count > 0)
                {
                    txtChemBusVal.Text = dsTrans_Bus.Tables[0].Rows[0]["Business_Value"].ToString();
                }
            }
        }
        else
        {
            gvChemBusiness.DataSource = dsChem;
            gvChemBusiness.DataBind();
        }
    }
    private void getddlSF_Code()
    {
        Territory terr = new Territory();
        dsTerritory = terr.getSFCode(div_code);

        if (dsTerritory.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "Sf_Name";
            ddlFieldForce.DataValueField = "Sf_Code";
            ddlFieldForce.DataSource = dsTerritory;
            ddlFieldForce.DataBind();
            if (Session["sf_code"] == null || Session["sf_code"].ToString() == "admin")
            {
                ddlFieldForce.SelectedIndex = 1;
                sfCode = ddlFieldForce.SelectedValue.ToString();
                Session["sf_code"] = sfCode;
            }
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        try
        {
            //
            #region Variable
            HiddenField hdnChem;
            Label lblChem;
            TextBox txtChemBusVal;
            int iReturn = 0;
            #endregion
            //
            int MonthVal = Convert.ToInt32(Convert.ToDateTime(txtMonthYear.Value).Month);
            int YearVal = Convert.ToInt32(Convert.ToDateTime(txtMonthYear.Value).Year);

            foreach (GridViewRow gridrow in gvChemBusiness.Rows)
            {
                #region Variables
                hdnChem = (HiddenField)gridrow.FindControl("hdnChem");
                lblChem = (Label)gridrow.FindControl("lblChem");
                txtChemBusVal = (TextBox)gridrow.FindControl("txtChemBusVal");
                #endregion

                if (hdnChem.Value != "" && lblChem.Text != "")
                {
                    if (Session["sf_type"].ToString() == "1")
                    {
                        sfCode = Session["sf_code"].ToString();
                    }

                    iReturn = InsertChemBusEntry(sfCode, MonthVal.ToString(), YearVal.ToString(), hdnChem, lblChem, txtChemBusVal);
                }
            }

            if (iReturn < 0)
            {
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Chemist Business Valuewise Entry Updated Successfully');window.location ='" + Request.Url.AbsoluteUri + "';</script>");
            }
        }
        catch (Exception ex)
        {
            //Response.Write(ex.Message);
        }
    }
    //
    #region InsertChemBusEntry

    private int InsertChemBusEntry(string sfCode, string ddlMonth, string ddlYear, HiddenField hdnChem, Label lblChem, TextBox txtChemBusVal)
    {
        int iReturn = -1;

        Chemist lst = new Chemist();

        if (txtChemBusVal.Text != string.Empty)
        {
            dsTrans_Bus = lst.Trans_ChemBus_Valuewise_RecordExist(hdnChem.Value, sfCode, div_code, Convert.ToInt32(ddlMonth), Convert.ToInt32(ddlYear));

            if (dsTrans_Bus.Tables[0].Rows.Count == 0)
            {
                iReturn = lst.RecordAddTrans_ChemBus_Valuewise(sfCode, Convert.ToInt32(ddlMonth), Convert.ToInt32(ddlYear), Convert.ToInt32(div_code), Convert.ToInt32(hdnChem.Value), lblChem.Text, Convert.ToSingle(txtChemBusVal.Text));
            }
            else
            {
                iReturn = lst.RecordUpdateTrans_ChemBus_Valuewise(sfCode, Convert.ToInt32(ddlMonth), Convert.ToInt32(ddlYear), Convert.ToInt32(div_code), Convert.ToInt32(hdnChem.Value), Convert.ToSingle(txtChemBusVal.Text));
            }
        }
        else if (txtChemBusVal.Text == string.Empty)
        {
            dsTrans_Bus = lst.Trans_ChemBus_Valuewise_RecordExist(hdnChem.Value, sfCode, div_code, Convert.ToInt32(ddlMonth), Convert.ToInt32(ddlYear));

             if (dsTrans_Bus.Tables[0].Rows.Count > 0)
             {
                 iReturn = lst.RecordDelTrans_ChemBus_Valuewise(sfCode, Convert.ToInt32(ddlMonth), Convert.ToInt32(ddlYear), Convert.ToInt32(div_code), Convert.ToInt32(hdnChem.Value));
             }
        }
        return iReturn;
    }
    #endregion

    protected void btnGo_Click(object sender, EventArgs e)
    {
       System.Threading.Thread.Sleep(time);
        try
        {
            btnSave.Visible = true;
            FillChem();
        }
        catch (Exception ex)
        {

        }
    }

    protected void ddlFieldForce_SelectedIndexChanged(object sender, EventArgs e)
    {
  
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsoluteUri);
    }
}