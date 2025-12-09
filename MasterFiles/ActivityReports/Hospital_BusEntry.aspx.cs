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
using System.Drawing;
using AjaxControlToolkit;
public partial class MasterFiles_ActivityReports_Hospital_BusEntry : System.Web.UI.Page
{
    #region Declaration
    string sfCode = string.Empty;
    string state_code = string.Empty;
    string trCode = string.Empty;
    string subDiv = string.Empty;
    string MRP_Price = string.Empty;
    string R_Price = string.Empty;
    string Distributor_Price = string.Empty;
    string Target_Price = string.Empty;
    string NSR_Price = string.Empty;
    string div_code = string.Empty;
    DCRBusinessEntry objDCRBusiness = new DCRBusinessEntry();
    DataSet dsSalesForce = null;
    DataSet dsAdminSetup = null;
    DataSet st = null;
    Hospital dr = new Hospital();
    Territory objTerritory = new Territory();
    DataSet dsHospital = null;
    DataSet dsHospitalAll = new DataSet();
    DataSet dsTrans_Bus = null;
    Hospital lstDR = new Hospital();
    DataSet dsTP = null;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    Hospital lst = new Hospital();
    Product objProduct = new Product();
    DataSet dsProducts = null;
    DataSet dsSub = null;
    SubDivision objSub = new SubDivision();
    int time;
    #endregion

    #region Page_Events
    protected void Page_Init(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        Page.Header.DataBind();

        sfCode = Session["sf_code"].ToString();
        if (Session["sf_code"] != null && Session["sf_code"].ToString() != "")
        {
            sfCode = Session["sf_code"].ToString();
        }
        if (!IsPostBack)
        {
            if (Session["sf_type"].ToString() == "1")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MR_Menu c1 =
               (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                ModalPopupExtender mpe = (ModalPopupExtender)c1.FindControl("mpeTimeout");
                c1.Controls.Remove(mpe);
                ToolkitScriptManager tsm = (ToolkitScriptManager)c1.FindControl("ToolkitScriptManager1");
                c1.Controls.Remove(tsm);
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;
                lblFieldForceName.Visible = false;
                ddlFieldForce.Visible = false;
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
                ModalPopupExtender mpe = (ModalPopupExtender)c1.FindControl("mpeTimeout");
                //c1.Controls.Remove(mpe);
                ToolkitScriptManager tsm = (ToolkitScriptManager)c1.FindControl("ToolkitScriptManager1");
                //c1.Controls.Remove(tsm);
                //Divid.Controls.Add(c1);
                //c1.Title = Page.Title;
                //c1.FindControl("btnBack").Visible = false;
                this.FillMasterList_adm();
            }

            TourPlan tp = new TourPlan();
            dsTP = tp.Get_TP_Edit_Year(div_code);
            if (dsTP.Tables[0].Rows.Count > 0)
            {
                for (int k = Convert.ToInt16(dsTP.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
                {
                    ddlYear.Items.Add(k.ToString());
                    ddlYear.SelectedValue = DateTime.Now.Year.ToString();
                }
            }
            ddlMonth.SelectedValue = (DateTime.Now.Month - 1).ToString();
        }
        else
        {
            if (Session["sf_type"].ToString() == "1")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MR_Menu c1 =
               (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                ModalPopupExtender mpe = (ModalPopupExtender)c1.FindControl("mpeTimeout");
                c1.Controls.Remove(mpe);
                ToolkitScriptManager tsm = (ToolkitScriptManager)c1.FindControl("ToolkitScriptManager1");
                c1.Controls.Remove(tsm);
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;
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
                ModalPopupExtender mpe = (ModalPopupExtender)c1.FindControl("mpeTimeout");
                //c1.Controls.Remove(mpe);
                ToolkitScriptManager tsm = (ToolkitScriptManager)c1.FindControl("ToolkitScriptManager1");
                //c1.Controls.Remove(tsm);
                //Divid.Controls.Add(c1);
                //c1.Title = Page.Title;
                //c1.FindControl("btnBack").Visible = false;
            }
        }

        AdminSetup ad = new AdminSetup();
        dsAdminSetup = ad.getOtherSetupfor_Drbus_Cal_Based(div_code);

        if (dsAdminSetup.Tables[0].Rows.Count > 0)
        {
            hdnBasedOn.Value = dsAdminSetup.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
        }

        SalesForce sff = new SalesForce();
        st = sff.CheckStatecode(sfCode);
        if (st.Tables[0].Rows.Count > 0)
        {
            state_code = st.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
        }
        if (div_code == "12")   //Primary care div
        {
            dsSub = objSub.getSub_sf(sfCode);
            if (dsSub.Tables[0].Rows.Count > 0)
            {
                subDiv = dsSub.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
            }

            dsProducts = objProduct.getSubDivProdBasedOn(div_code, state_code, hdnBasedOn.Value, subDiv);
        }
        else
        {
            dsProducts = objProduct.getProdstadoctorBasedOn(div_code, state_code, hdnBasedOn.Value);
        }
        
    }

 
    #endregion

    #region FillMasterList_adm
    private void FillMasterList_adm()
    {
        SalesForce sf = new SalesForce();
        Doctor objDoctor = new Doctor();

        dsSalesForce = sf.SalesForceList_New_GetMr(div_code, "admin");

        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();
            ddlFieldForce.Items.Insert(0, new ListItem("--Select--", ""));
        }
    }
    #endregion

    #region FIllTerr
    private void FIllTerr()
    {
        Hospital dr = new Hospital();
        dsHospital = dr.getHospTerrList(div_code, sfCode);

        if (dsHospital.Tables[0].Rows.Count > 0)
        {
            ddlTerr.DataSource = dsHospital;
            ddlTerr.DataTextField = "territory_Name";
            ddlTerr.DataValueField = "Territory_Code";
            ddlTerr.DataBind();

            ddlTerr.SelectedIndex = 0;
        }
    }
    #endregion

    #region FillGrd
    private void FillGrd()
    {

        if (Session["sf_type"].ToString() == "1")
        {
            dsHospital = dr.Trans_Hospital_Business_Productwise(div_code, sfCode, ddlMonth.SelectedValue, ddlYear.SelectedValue, ddlTerr.SelectedValue.ToString(), hdnBasedOn.Value);
        }
        else
        {
            dsHospital = dr.Trans_Hospital_Business_Productwise(div_code, ddlFieldForce.SelectedValue.ToString(), ddlMonth.SelectedValue, ddlYear.SelectedValue, ddlTerr.SelectedValue.ToString(), hdnBasedOn.Value);
        }

        if (dsHospital.Tables[0].Rows.Count > 0)
        {
            gvProductVal.DataSource = dsHospital;
            gvProductVal.DataBind();
        }
        else
        {
            gvProductVal.DataSource = dsHospital;
            gvProductVal.DataBind();
        }

    }
    #endregion

    #region gvProductVal_RowDataBound
    protected void gvProductVal_RowDataBound(object sender, GridViewRowEventArgs e)
    {
       
    }
    #endregion

    #region btnGo_Click
    protected void btnGo_Click(object sender, EventArgs e)
    {
        if (ddlFieldForce.SelectedIndex > -1)
        {
            ddlFieldForce.Enabled = false;
        }

        FIllTerr();
        tblTerr.Visible = true;

    }
    #endregion

    #region btnGoTerr_Click
    protected void btnGoTerr_Click(object sender, EventArgs e)
    {

        FillGrd();
        dvProduct.Visible = true;
    }
    #endregion

    #region btnClear_Click
    protected void btnClear_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsoluteUri);
    }
    #endregion

    #region btnSave_Click
    int i = 0;
    protected void btnSave_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);

        try
        {
            //
            #region Variable
            GridView gvProduct;
            Label lblHospital_Code;
            Label ddlHospital_Name;
            HiddenField hdnTrCode;
            Label lblProductName;
            HiddenField hdnProductCode;
            Label lblTrName;
            Label lblprd_sale;
            Label lblPrice;
            TextBox txtQty;
            TextBox txtValue;
            int iReturn = 0;
            #endregion
            //

            foreach (GridViewRow gridrow in gvProductVal.Rows)
            {
                gvProduct = (GridView)gridrow.FindControl("gvProduct");
                lblHospital_Code = (Label)gridrow.FindControl("lblHospital_Code");
                ddlHospital_Name = (Label)gridrow.FindControl("ddlHospital_Name");
                hdnTrCode = (HiddenField)gridrow.FindControl("hdnTrCode");
                lblTrName = (Label)gridrow.FindControl("lblTrName");

                int rowCount = gvProduct.Rows.Count;
                if (rowCount > 0)
                {
                    foreach (GridViewRow gvhildrow in gvProduct.Rows)
                    {
                        hdnProductCode = (HiddenField)gvhildrow.FindControl("hdnProductCode");
                        lblProductName = (Label)gvhildrow.FindControl("lblProductName");
                        lblprd_sale = (Label)gvhildrow.FindControl("lblprd_sale");
                        txtQty = (TextBox)gvhildrow.FindControl("txtQty");
                        lblPrice = (Label)gvhildrow.FindControl("lblPrice");
                        txtValue = (TextBox)gvhildrow.FindControl("txtValue");

                        iReturn = InsertHospitalBusEntry(sfCode, lblHospital_Code, ddlHospital_Name, hdnTrCode, lblTrName, ddlMonth, ddlYear, hdnProductCode, lblProductName, lblprd_sale, txtQty, lblPrice, txtValue);
                    }
                    i = 0;
                }
            }

            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Hospital Product Business Entry Updated Successfully'); window.location='Hospital_BusEntry.aspx'; </script>");

        }
        catch (Exception ex)
        {
            //Response.Write(ex.Message);
        }
    }
    #endregion
    //
    #region InsertHospitalBusEntry
    private int InsertHospitalBusEntry(string sf_Code, Label lblHospital_Code, Label ddlHospital_Name, HiddenField hdnTrCode, Label lblTrName, DropDownList ddlMonth,
        DropDownList ddlYear, HiddenField hdnProductCode, Label lblProductName, Label lblprd_sale, TextBox txtQty, Label lblPrice,
        TextBox txtValue)
    {
        int iReturn = -1;

        Hospital lst = new Hospital();

        double MRP_Value;
        double R_Value;
        double Distributor_Value;
        double Target_Value;
        double NSR_Value;

        if (txtQty.Text != string.Empty && txtQty.Text != "0" && txtValue.Text != "0" && lblPrice.Text != "0")
        {
            dsHospital = lst.Trans_Hosp_Bus_HeadExist(sfCode, lblHospital_Code.Text.ToString().Trim(), div_code, Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue), hdnBasedOn.Value);
            dsTrans_Bus = lst.Trans_Hosp_Bus_DetailExist(sfCode, lblHospital_Code.Text.ToString().Trim(), hdnProductCode.Value, div_code, Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue), hdnBasedOn.Value);

            if (dsTrans_Bus.Tables[0].Rows.Count == 0)
            {
                i++;
                if (i == 1)
                {
                    if (dsHospital.Tables[0].Rows.Count == 0)
                    {
                        iReturn = lst.RecordAddTrans_HospBus_Head(sfCode, Convert.ToInt32(ddlMonth.SelectedValue),
                            Convert.ToInt32(ddlYear.SelectedValue), Convert.ToInt32(div_code), null, Convert.ToInt32(lblHospital_Code.Text.ToString().Trim()),
                            ddlHospital_Name.Text.ToString().Trim());
                    }
                    else
                    {
                        iReturn = lst.RecordUpdTrans_HospDrBus_Head(sfCode, Convert.ToInt32(ddlMonth.SelectedValue),
                            Convert.ToInt32(ddlYear.SelectedValue), Convert.ToInt32(div_code), null, Convert.ToInt32(lblHospital_Code.Text.ToString().Trim()));
                    }
                }

                dsHospital = lst.Trans_Hosp_Bus_HeadSlNo(sfCode, lblHospital_Code.Text.ToString().Trim(), div_code, Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue));
                decimal Trans_sl_No = Convert.ToDecimal(dsHospital.Tables[0].Rows[0]["Trans_sl_No"]);

                if (dsProducts.Tables[0].Rows.Count > 0)
                {
                    var rsTr_Name = from row in dsProducts.Tables[0].AsEnumerable()
                                    where row.Field<string>("Product_Detail_Code") == hdnProductCode.Value
                                    select new
                                    {
                                        MRP_Price = row.Field<string>("MRP_Price"),
                                        R_Price = row.Field<string>("R_Price"),
                                        Distributor_Price = row.Field<string>("Distributor_Price"),
                                        Target_Price = row.Field<string>("Target_Price"),
                                        NSR_Price = row.Field<string>("NSR_Price")
                                    };

                    MRP_Price = rsTr_Name.FirstOrDefault().MRP_Price.ToString();
                    R_Price = rsTr_Name.FirstOrDefault().R_Price.ToString();
                    Distributor_Price = rsTr_Name.FirstOrDefault().Distributor_Price.ToString();
                    Target_Price = rsTr_Name.FirstOrDefault().Target_Price.ToString();
                    NSR_Price = rsTr_Name.FirstOrDefault().NSR_Price.ToString();

                }
                //Rate * Qty
                MRP_Value = Convert.ToDouble(txtQty.Text) * Convert.ToDouble(MRP_Price);
                R_Value = Convert.ToDouble(txtQty.Text) * Convert.ToDouble(R_Price);
                Distributor_Value = Convert.ToDouble(txtQty.Text) * Convert.ToDouble(Distributor_Price);
                Target_Value = Convert.ToDouble(txtQty.Text) * Convert.ToDouble(Target_Price);
                NSR_Value = Convert.ToDouble(txtQty.Text) * Convert.ToDouble(NSR_Price);

                iReturn = lst.RecordAddTrans_HospBus_Details(Trans_sl_No, sfCode, Convert.ToInt32(div_code), Convert.ToInt32(lblHospital_Code.Text.ToString().Trim()),
                        hdnProductCode.Value, lblProductName.Text, lblprd_sale.Text, hdnTrCode.Value.ToString().Trim(), lblTrName.Text.ToString().Trim(), Convert.ToInt32(txtQty.Text), Convert.ToDouble(MRP_Price), Convert.ToDouble(R_Price), Convert.ToDouble(Distributor_Price), Convert.ToDouble(NSR_Price), Convert.ToDouble(Target_Price), MRP_Value, R_Value, Distributor_Value, Target_Value, NSR_Value);
            }
            else
            {
                i++;
                if (i == 1)
                {
                    if (dsHospital.Tables[0].Rows.Count > 0)
                    {
                        iReturn = lst.RecordUpdTrans_HospBus_Head(sfCode, Convert.ToInt32(ddlMonth.SelectedValue),
                            Convert.ToInt32(ddlYear.SelectedValue), Convert.ToInt32(div_code), null, Convert.ToInt32(lblHospital_Code.Text.ToString().Trim()));
                    }
                }

                if (dsProducts.Tables[0].Rows.Count > 0)
                {
                    var rsTr_Name = from row in dsProducts.Tables[0].AsEnumerable()
                                    where row.Field<string>("Product_Detail_Code") == hdnProductCode.Value
                                    select new
                                    {
                                        MRP_Price = row.Field<string>("MRP_Price"),
                                        R_Price = row.Field<string>("R_Price"),
                                        Distributor_Price = row.Field<string>("Distributor_Price"),
                                        Target_Price = row.Field<string>("Target_Price"),
                                        NSR_Price = row.Field<string>("NSR_Price")
                                    };

                    MRP_Price = rsTr_Name.FirstOrDefault().MRP_Price.ToString();
                    R_Price = rsTr_Name.FirstOrDefault().R_Price.ToString();
                    Distributor_Price = rsTr_Name.FirstOrDefault().Distributor_Price.ToString();
                    Target_Price = rsTr_Name.FirstOrDefault().Target_Price.ToString();
                    NSR_Price = rsTr_Name.FirstOrDefault().NSR_Price.ToString();
                }

                //Rate * Qty
                MRP_Value = Convert.ToDouble(txtQty.Text) * Convert.ToDouble(MRP_Price);
                R_Value = Convert.ToDouble(txtQty.Text) * Convert.ToDouble(R_Price);
                Distributor_Value = Convert.ToDouble(txtQty.Text) * Convert.ToDouble(Distributor_Price);
                Target_Value = Convert.ToDouble(txtQty.Text) * Convert.ToDouble(Target_Price);
                NSR_Value = Convert.ToDouble(txtQty.Text) * Convert.ToDouble(NSR_Price);

                //iReturn = lst.RecordUpdTrans_HospBus_Details(sfCode, Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue),
                //        Convert.ToInt32(div_code), Convert.ToInt32(lblHospital_Code.Text.ToString().Trim()), hdnProductCode.Value, Convert.ToInt32(txtQty.Text), Convert.ToDouble(txtValue.Text));
               
                iReturn = lst.RecordUpdTrans_HospBus_Details(sfCode, Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue),
                        Convert.ToInt32(div_code), Convert.ToInt32(lblHospital_Code.Text.ToString().Trim()), hdnProductCode.Value, Convert.ToInt32(txtQty.Text), MRP_Value, R_Value, Distributor_Value, Target_Value, NSR_Value);
            }
        }
        else if (txtQty.Text == string.Empty || txtQty.Text == "0")
        {
            dsTrans_Bus = lst.Trans_Hosp_Bus_DetailExist(sfCode, lblHospital_Code.Text.ToString().Trim(), hdnProductCode.Value, div_code, Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue), hdnBasedOn.Value);

            if (dsTrans_Bus.Tables[0].Rows.Count > 0)
            {
                iReturn = lst.Delete_HospDetailsBusiness(sfCode, lblHospital_Code.Text.ToString().Trim(), hdnProductCode.Value, div_code, Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue));
            }
        }
        return iReturn;
    }
    #endregion

    #region btnCancel_Click
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Clear();
        dvProduct.Visible = false;
    }
    #endregion

    #region Clear
    private void Clear()
    {
        #region Variable
        GridView gvProduct;
        TextBox txtQty;
        TextBox txtValue;
        #endregion

        foreach (GridViewRow gridrow in gvProductVal.Rows)
        {
            gvProduct = (GridView)gridrow.FindControl("gvProduct");

            foreach (GridViewRow gvhildrow in gvProduct.Rows)
            {
                #region Variables
                txtQty = (TextBox)gvhildrow.FindControl("txtQty");
                txtValue = (TextBox)gvhildrow.FindControl("txtValue");
                #endregion

                txtQty.Text = string.Empty;
                txtValue.Text = string.Empty;
            }
        }
    }
    #endregion

    protected void imgdiv_Click(object sender, ImageClickEventArgs e)
    {
        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Hospital Product Business Entry Updated Successfully');</script>");
    }
    protected void btnLogout_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/BasicMaster.aspx");
    }
    protected void lblbtnEdit_Click(object sender, EventArgs e)
    {
        LinkButton lb = (LinkButton)sender;
        GridViewRow gvRow = (GridViewRow)lb.NamingContainer;
        int rowID = gvRow.RowIndex;
        //Label lblOPRate = (Label)gvProductVal.Rows[rowID].Cells[3].FindControl("lblOPRate");
        if (lb.CommandName == "Show")
        {
            //
            #region Variable
            HiddenField hdnProductCode;
            Label lblPrice;
            TextBox txtQty;
            TextBox txtValue;
            #endregion
            //

            GridView gvProduct = gvProductVal.Rows[rowID].Cells[4].FindControl("gvProduct") as GridView;
            Label lblHospital_Code = gvProductVal.Rows[rowID].Cells[2].FindControl("lblHospital_Code") as Label;
            //dsProducts = objProduct.getProdstadoctorBasedOn(div_code, state_code, hdnBasedOn.Value);

            if (dsProducts.Tables[0].Rows.Count > 0)
            {
                gvProduct.DataSource = dsProducts;
                gvProduct.DataBind();
                gvProduct.Visible = true;

                dsHospital = lst.HospBus_value(sfCode, lblHospital_Code.Text.ToString().Trim(), div_code, Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue), hdnBasedOn.Value);

                foreach (GridViewRow gridrow in gvProduct.Rows)
                {
                    hdnProductCode = (HiddenField)gridrow.FindControl("hdnProductCode");
                    txtQty = (TextBox)gridrow.FindControl("txtQty");
                    lblPrice = (Label)gridrow.FindControl("lblPrice");
                    txtValue = (TextBox)gridrow.FindControl("txtValue");

                    dsTrans_Bus = lst.Trans_Hosp_Bus_DetailExist(sfCode, lblHospital_Code.Text.ToString().Trim(), hdnProductCode.Value, div_code, Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue), hdnBasedOn.Value);

                    if (dsTrans_Bus.Tables[0].Rows.Count > 0)
                    {
                        txtQty.Text = dsTrans_Bus.Tables[0].Rows[0]["Product_Quantity"].ToString();
                        txtValue.Text = dsTrans_Bus.Tables[0].Rows[0]["value"].ToString();
                    }
                }
            }
            else
            {
                gvProduct.DataSource = dsProducts;
                gvProduct.DataBind();
            }
            lb.CommandName = "hide";
        }
        else
        {
            GridView gvProduct = gvProductVal.Rows[rowID].Cells[6].FindControl("gvProduct") as GridView;
            gvProduct.Visible = false;
            lb.CommandName = "Show";
        }

    }
}