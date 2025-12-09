using AjaxControlToolkit;
using Bus_EReport;
using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using DBase_EReport;

public partial class DoctorBusinessEntry : System.Web.UI.Page
{
    DB_EReporting db = new DB_EReporting();
    DataSet dscom = null;
    string strQry = "";
    #region Declaration
    string sfCode = string.Empty;
    string state_code = string.Empty;
    string trCode = string.Empty;
    String subDiv = string.Empty;
    string MRP_Price = string.Empty;
    string R_Price = string.Empty;
    string Distributor_Price = string.Empty;
    string Target_Price = string.Empty;
    string NSR_Price = string.Empty;
    string div_code = string.Empty;
    string DocMonth = string.Empty;
    string Docyear = string.Empty;
    string type = string.Empty;
    DCRBusinessEntry objDCRBusiness = new DCRBusinessEntry();
    DataSet dsSalesForce = null;
    DataSet dsAdminSetup = null;
    DataSet st = null;
    ListedDR dr = new ListedDR();
    Territory objTerritory = new Territory();
    DataSet dsListedDr = null;
    DataSet dsListedDrAll = new DataSet();
    DataSet dsTrans_Bus = null;
    ListedDR lstDR = new ListedDR();
    DataSet dsTP = null;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    ListedDR lst = new ListedDR();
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
            //ServerStartTime = DateTime.Now;
            //base.OnPreInit(e);
            if (Session["sf_type"].ToString() == "1")
            {
                div_code = Session["div_code"].ToString();
                string typeParameter = Request.QueryString["type"];
                if (typeParameter == null || typeParameter != "D")
                {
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
                else
                {
                     DocMonth = Request.QueryString["Month"].ToString();
                     Docyear = Request.QueryString["year"].ToString();
                    ddlMonth.Style["font-size"] = "12px";
                    ddlYear.Style["font-size"] = "12px";
                    btnLogout.Visible = true;
                    ddlMonth.SelectedValue = DocMonth;
                    ddlMonth.Enabled = false;
                    ddlYear.SelectedValue = Docyear;
                    ddlYear.Enabled = false;

                }
                 
              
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
                UserControl_MenuUserControl_TP c1 =
               (UserControl_MenuUserControl_TP)LoadControl("~/UserControl/MenuUserControl_TP.ascx");
                ModalPopupExtender mpe = (ModalPopupExtender)c1.FindControl("mpeTimeout");
                c1.Controls.Remove(mpe);
                ToolkitScriptManager tsm = (ToolkitScriptManager)c1.FindControl("ToolkitScriptManager1");
                c1.Controls.Remove(tsm);
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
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
                string typeParameter = Request.QueryString["type"];
                if (typeParameter == null || typeParameter != "D")
                {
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
            }
            else if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
            {
                sfCode = ddlFieldForce.SelectedValue;
                div_code = Session["div_code"].ToString();
                if (div_code.Contains(','))
                {
                    div_code = div_code.Remove(div_code.Length - 1);
                }
                UserControl_MenuUserControl_TP c1 =
               (UserControl_MenuUserControl_TP)LoadControl("~/UserControl/MenuUserControl_TP.ascx");
                ModalPopupExtender mpe = (ModalPopupExtender)c1.FindControl("mpeTimeout");
                c1.Controls.Remove(mpe);
                ToolkitScriptManager tsm = (ToolkitScriptManager)c1.FindControl("ToolkitScriptManager1");
                c1.Controls.Remove(tsm);
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                //c1.FindControl("btnBack").Visible = false;
            }
        }

        if (div_code == "8" || div_code == "9") { btnFinal.Visible = true; }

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

        //if (div_code == "12")   //Primary care div
        //{
        //    dsSub = objSub.getSub_sf(sfCode);
        //    if (dsSub.Tables[0].Rows.Count > 0)
        //    {
        //        subDiv = dsSub.Tables[0].Rows[0].ItemArray.GetValue(0).ToString().Trim(',');
        //    }
        //    String subDivOrder = String.Join(",", subDiv.Split(',').Select(x => int.Parse(x)).OrderByDescending(x => x));

        //    dsProducts = objProduct.getSubDivProdBasedOn(div_code, state_code, hdnBasedOn.Value, subDivOrder + ",");
        //}
        //else
        //{
            dsProducts = objProduct.getProdstadoctorBasedOn(div_code, state_code, hdnBasedOn.Value);
        //}
    }

    //protected override void OnLoadComplete(EventArgs e)
    //{
    //    ServerEndTime = DateTime.Now;
    //    TrackPageTime();//It will give you page load time 
    //}

    //public void TrackPageTime()
    //{
    //    TimeSpan serverTimeDiff = ServerEndTime.Subtract(ServerStartTime);
    //    time = serverTimeDiff.Minutes;
    //}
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
        ListedDR dr = new ListedDR();
        dsListedDr = dr.getListedDrTerrList(div_code, sfCode);

        if (dsListedDr.Tables[0].Rows.Count > 0)
        {
            ddlTerr.DataSource = dsListedDr;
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
        //#region Variable
        //Label ListedDr_Code;
        //Label ddlListedDr;
        //Label lblDrValue;
        //#endregion

        //DataTable dtListedDrSel = dsListedDrAll.Tables[0].AsEnumerable()
        //                    .Where(r => r.Field<string>("Territory_Code") == ddlTerr.SelectedValue.ToString())
        //                    .CopyToDataTable();

        if (Session["sf_type"].ToString() == "1")
        {
            dsListedDr = dr.Trans_Doctor_Business_Productwise(div_code, sfCode, ddlMonth.SelectedValue, ddlYear.SelectedValue, ddlTerr.SelectedValue.ToString(), hdnBasedOn.Value);
        }
        else
        {
            dsListedDr = dr.Trans_Doctor_Business_Productwise(div_code, ddlFieldForce.SelectedValue.ToString(), ddlMonth.SelectedValue, ddlYear.SelectedValue, ddlTerr.SelectedValue.ToString(), hdnBasedOn.Value);
        }

        if (dsListedDr.Tables[0].Rows.Count > 0)
        {
            gvProductVal.DataSource = dsListedDr;
            gvProductVal.DataBind();
        }
        else
        {
            gvProductVal.DataSource = dsListedDr;
            gvProductVal.DataBind();
        }

        //foreach (GridViewRow gridrow in gvProductVal.Rows)
        //{
        //    ListedDr_Code = (Label)gridrow.FindControl("lblListedDrCode");
        //    ddlListedDr = (Label)gridrow.FindControl("ddlListedDr");
        //    lblDrValue = (Label)gridrow.FindControl("lblDrValue");

        //    dsListedDr = dr.ListedDrBus_value(sfCode, ListedDr_Code.Text, div_code, Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue), hdnBasedOn.Value);

        //    if (dsListedDr.Tables[0].Rows.Count > 0)
        //    {
        //        lblDrValue.Text = dsListedDr.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
        //        if (lblDrValue.Text != "")
        //        {
        //            ddlListedDr.Attributes.Add("style", "background-color: yellow;");
        //        }
        //    }
        //}
    }
    #endregion

    #region gvProductVal_RowDataBound
    protected void gvProductVal_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    Label ListedDr_Code = (Label)e.Row.FindControl("lblListedDrCode");
        //    Label ddlListedDr = (Label)e.Row.FindControl("ddlListedDr");
        //    Label lblDrValue = (Label)e.Row.FindControl("lblDrValue");

        //    dsListedDr = dr.ListedDrBus_value(sfCode, ListedDr_Code.Text, div_code, Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue), hdnBasedOn.Value);

        //    if (dsListedDr.Tables[0].Rows.Count > 0)
        //    {
        //        lblDrValue.Text = dsListedDr.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
        //        if (lblDrValue.Text != "")
        //        {
        //            ddlListedDr.Attributes.Add("style", "background-color: yellow;");
        //        }
        //    }
        //}
        ////
        //#region Variable
        //HiddenField hdnProductCode;
        //Label lblPrice;
        //TextBox txtQty;
        //TextBox txtValue;
        //#endregion
        ////

        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    GridView gvProduct = e.Row.Cells[6].FindControl("gvProduct") as GridView;
        //    Label lblListedDrCode = e.Row.Cells[2].FindControl("lblListedDrCode") as Label;
        //    dsProducts = objProduct.getProdstadoctorBasedOn(div_code, state_code, hdnBasedOn.Value);

        //    if (dsProducts.Tables[0].Rows.Count > 0)
        //    {
        //        gvProduct.DataSource = dsProducts;
        //        gvProduct.DataBind();

        //        dsListedDr = lst.ListedDrBus_value(sfCode, lblListedDrCode.Text.ToString().Trim(), div_code, Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue), hdnBasedOn.Value);

        //        foreach (GridViewRow gridrow in gvProduct.Rows)
        //        {
        //            hdnProductCode = (HiddenField)gridrow.FindControl("hdnProductCode");
        //            txtQty = (TextBox)gridrow.FindControl("txtQty");
        //            lblPrice = (Label)gridrow.FindControl("lblPrice");
        //            txtValue = (TextBox)gridrow.FindControl("txtValue");

        //            dsTrans_Bus = lst.Trans_ListedDr_Bus_DetailExist(sfCode, lblListedDrCode.Text.ToString().Trim(), hdnProductCode.Value, div_code, Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue), hdnBasedOn.Value);

        //            if (dsTrans_Bus.Tables[0].Rows.Count > 0)
        //            {
        //                txtQty.Text = dsTrans_Bus.Tables[0].Rows[0]["Product_Quantity"].ToString();
        //                txtValue.Text = dsTrans_Bus.Tables[0].Rows[0]["value"].ToString();
        //            }
        //        }
        //    }
        //    else
        //    {
        //        gvProduct.DataSource = dsProducts;
        //        gvProduct.DataBind();
        //    }
        //}
    }
    #endregion

    #region btnGo_Click
    protected void btnGo_Click(object sender, EventArgs e)
    {
        iddiv.Visible = false;
        if (ddlFieldForce.SelectedIndex > -1)
        {
            ddlFieldForce.Enabled = false;
            ddlMonth.Enabled = false;
            ddlYear.Enabled = false;
        }
        int flagv = 0;
        strQry = "Select Head_Sl_No,IsNull(Flag,0)Flag from Trans_DCR_BusinessEntry where Sf_Code='" + sfCode + "' and Trans_Month='" + ddlMonth.SelectedValue + "' and Trans_Year='" + ddlYear.SelectedValue + "' and Division_Code='" + div_code + "'  ";
        dscom = db.Exec_DataSet(strQry);
        if (dscom.Tables[0].Rows.Count > 0)
        {
            if(dscom.Tables[0].Rows[0]["Flag"]!=null && dscom.Tables[0].Rows[0]["Flag"].ToString()!="" && dscom.Tables[0].Rows[0]["Flag"].ToString() != "&nbsp;")
            {
                flagv = Convert.ToInt32(dscom.Tables[0].Rows[0]["Flag"].ToString());
            }
        }
        if(flagv==1)
        {
            iddiv.Visible = true;
            iddiv.Text = "Edit option Restricted. Contact Admin";
        }
        else
        {
            FIllTerr();
            tblTerr.Visible = true;
        }

        //ListedDR gg = new ListedDR();
        //DataSet ff = new DataSet();
        //dsListedDrAll = gg.getListedDrDiv_new(div_code, sfCode);
        //ViewState["ListedDr"] = null;
        //ViewState["ListedDr"] = dsListedDrAll;
    }
    #endregion

    #region btnGoTerr_Click
    protected void btnGoTerr_Click(object sender, EventArgs e)
    {
        //dsListedDrAll = new DataSet();
        //ListedDR gg = new ListedDR();
        //DataSet ff = new DataSet();
        //dsListedDrAll = gg.getListedDrDiv_new(div_code, sfCode);
        //ViewState["ListedDr"] = null;
        //ViewState["ListedDr"] = dsListedDrAll;
        //dsListedDrAll = (DataSet)ViewState["ListedDr"];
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
            SaveRecord(0);
        }
        catch (Exception ex)
        {
            //Response.Write(ex.Message);
        }
    }
    protected void btnFinal_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);

        try
        {
           
            SaveRecord(1);
        }
        catch (Exception ex)
        {
            //Response.Write(ex.Message);
        }
    }
    #endregion
    protected void SaveRecord(int flag)
    {
        try
        {
            int retv = 0;
            strQry = "Select Head_Sl_No from Trans_DCR_BusinessEntry where Sf_Code='" + sfCode + "' and Trans_Month='" + ddlMonth.SelectedValue + "' and Trans_Year='" + ddlYear.SelectedValue + "' and Division_Code='" + div_code + "'  ";
            dscom = db.Exec_DataSet(strQry);
            if(dscom.Tables[0].Rows.Count==0)
            {
                strQry = "Insert into Trans_DCR_BusinessEntry (Sf_Code,Trans_Month,Trans_Year,Division_Code,Crdt,Flag) values('" + sfCode + "','" + ddlMonth.SelectedValue + "','" + ddlYear.SelectedValue + "','" +    div_code + "',getdate(),'" + flag + "')";
                retv = db.Exec_Scalar(strQry);
            }
            else
            {
                strQry = "Update Trans_DCR_BusinessEntry set Flag='" + flag + "' where Sf_Code='" + sfCode + "' and Trans_Month='" + ddlMonth.SelectedValue + "' and Trans_Year='" + ddlYear.SelectedValue + "' and Division_Code='" + div_code + "'";
                retv = db.Exec_Scalar(strQry);
            }
            //
            #region Variable
            GridView gvProduct;
            Label lblListedDrCode;
            Label lblListedDr;
            HiddenField hdnTrCode;
            Label lblProductName;
            HiddenField hdnProductCode;
            Label lblTrName;
            Label lblprd_sale;
            Label lblPrice;
            TextBox txtQty;
            TextBox txtPotentialQty;
            TextBox txtValue;
            int iReturn = 0;
            #endregion
            //

            foreach (GridViewRow gridrow in gvProductVal.Rows)
            {
                gvProduct = (GridView)gridrow.FindControl("gvProduct");
                lblListedDrCode = (Label)gridrow.FindControl("lblListedDrCode");
                lblListedDr = (Label)gridrow.FindControl("ddlListedDr");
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
                        txtPotentialQty = (TextBox)gvhildrow.FindControl("txtPotentialQty");
                        lblPrice = (Label)gvhildrow.FindControl("lblPrice");
                        txtValue = (TextBox)gvhildrow.FindControl("txtValue");

                        iReturn = InsertListedDrBusEntry(sfCode, lblListedDrCode, lblListedDr, hdnTrCode, lblTrName, ddlMonth, ddlYear, hdnProductCode, lblProductName, lblprd_sale, txtQty, txtPotentialQty, lblPrice, txtValue);
                    }
                    i = 0;
                }
            }

            string typeParameter = Request.QueryString["type"];
            if (typeParameter == null || typeParameter != "D")
            {
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('ListedDr Product Business Entry Updated Successfully'); window.location='DoctorProductBusinessEntry.aspx'; </script>");
            }
            else
            {
                ClientScript.RegisterStartupScript(GetType(), "Message", "<script language='javascript'>alert('ListedDr Product Business Entry Updated Successfully'); window.location='DoctorProductBusinessEntry.aspx?type=D&Month=" + DocMonth + "&year=" + Docyear + "';</script>");
            }
            //Clear();
            //dvProduct.Visible = false;
        }
        catch (Exception ex)
        {
            //Response.Write(ex.Message);
        }
    }
    //
    #region InsertListedDrBusEntry
    private int InsertListedDrBusEntry(string sf_Code, Label lblListedDrCode, Label lblListedDr, HiddenField hdnTrCode, Label lblTrName, DropDownList ddlMonth,
        DropDownList ddlYear, HiddenField hdnProductCode, Label lblProductName, Label lblprd_sale, TextBox txtQty, TextBox txtPotentialQty, Label lblPrice,
        TextBox txtValue)
    {
        int iReturn = -1;

        ListedDR lst = new ListedDR();

        if (txtQty.Text != string.Empty && txtQty.Text != "0" && txtValue.Text != "0" && lblPrice.Text != "0")
        {
            dsListedDr = lst.Trans_ListedDr_Bus_HeadExist(sfCode, lblListedDrCode.Text.ToString().Trim(), div_code, Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue), hdnBasedOn.Value);
            dsTrans_Bus = lst.Trans_ListedDr_Bus_DetailExist(sfCode, lblListedDrCode.Text.ToString().Trim(), hdnProductCode.Value, div_code, Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue), hdnBasedOn.Value);

            if (dsTrans_Bus.Tables[0].Rows.Count == 0)
            {
                i++;
                if (i == 1)
                {
                    if (dsListedDr.Tables[0].Rows.Count == 0)
                    {
                        iReturn = lst.RecordAddTrans_ListedDrBus_Head(sfCode, Convert.ToInt32(ddlMonth.SelectedValue),
                            Convert.ToInt32(ddlYear.SelectedValue), Convert.ToInt32(div_code), null, Convert.ToInt32(lblListedDrCode.Text.ToString().Trim()),
                            lblListedDr.Text.ToString().Trim());
                    }
                    else
                    {
                        iReturn = lst.RecordUpdTrans_ListedDrBus_Head(sfCode, Convert.ToInt32(ddlMonth.SelectedValue),
                            Convert.ToInt32(ddlYear.SelectedValue), Convert.ToInt32(div_code), null, Convert.ToInt32(lblListedDrCode.Text.ToString().Trim()));
                    }
                }

                dsListedDr = lst.Trans_ListedDr_Bus_HeadSlNo(sfCode, lblListedDrCode.Text.ToString().Trim(), div_code, Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue));
                decimal Trans_sl_No = Convert.ToDecimal(dsListedDr.Tables[0].Rows[0]["Trans_sl_No"]);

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

                iReturn = lst.RecordAddTrans_ListedDrBus_Details(Trans_sl_No, sfCode, Convert.ToInt32(div_code), Convert.ToInt32(lblListedDrCode.Text.ToString().Trim()),
                        hdnProductCode.Value, lblProductName.Text, lblprd_sale.Text, hdnTrCode.Value.ToString().Trim(), lblTrName.Text.ToString().Trim(), Convert.ToInt32(txtQty.Text),
                        Convert.ToDouble(MRP_Price), Convert.ToDouble(R_Price), Convert.ToDouble(Distributor_Price), Convert.ToDouble(NSR_Price), Convert.ToDouble(Target_Price),
                        Convert.ToDouble(txtValue.Text),txtPotentialQty.Text==""?0: Convert.ToInt32(txtPotentialQty.Text));
            }
            else
            {
                i++;
                if (i == 1)
                {
                    if (dsListedDr.Tables[0].Rows.Count > 0)
                    {
                        iReturn = lst.RecordUpdTrans_ListedDrBus_Head(sfCode, Convert.ToInt32(ddlMonth.SelectedValue),
                            Convert.ToInt32(ddlYear.SelectedValue), Convert.ToInt32(div_code), null, Convert.ToInt32(lblListedDrCode.Text.ToString().Trim()));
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

                iReturn = lst.RecordUpdTrans_ListedDrBus_DetailsNew(sfCode, Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue),
                        Convert.ToInt32(div_code), Convert.ToInt32(lblListedDrCode.Text.ToString().Trim()), hdnProductCode.Value, Convert.ToInt32(txtQty.Text),
                        Convert.ToDouble(MRP_Price), Convert.ToDouble(R_Price), Convert.ToDouble(Distributor_Price), Convert.ToDouble(NSR_Price), Convert.ToDouble(Target_Price), Convert.ToDouble(txtValue.Text), txtPotentialQty.Text == "" ? 0 : Convert.ToInt32(txtPotentialQty.Text));

            }
        }
        else if (txtQty.Text == string.Empty || txtQty.Text == "0")
        {
            dsTrans_Bus = lst.Trans_ListedDr_Bus_DetailExist(sfCode, lblListedDrCode.Text.ToString().Trim(), hdnProductCode.Value, div_code, Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue), hdnBasedOn.Value);

            if (dsTrans_Bus.Tables[0].Rows.Count > 0)
            {
                iReturn = lst.Delete_ListedDrProductDetailsBusiness(sfCode, lblListedDrCode.Text.ToString().Trim(), hdnProductCode.Value, div_code, Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue));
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
        TextBox txtPotentialQty;
        #endregion

        foreach (GridViewRow gridrow in gvProductVal.Rows)
        {
            gvProduct = (GridView)gridrow.FindControl("gvProduct");

            foreach (GridViewRow gvhildrow in gvProduct.Rows)
            {
                #region Variables
                txtQty = (TextBox)gvhildrow.FindControl("txtQty");
                txtPotentialQty = (TextBox)gvhildrow.FindControl("txtPotentialQty");
                txtValue = (TextBox)gvhildrow.FindControl("txtValue");
                #endregion

                txtQty.Text = string.Empty;
                txtPotentialQty.Text = string.Empty;
                txtValue.Text = string.Empty;
            }
        }
    }
    #endregion

    protected void imgdiv_Click(object sender, ImageClickEventArgs e)
    {
        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('ListedDr Product Business Entry Updated Successfully');</script>");
    }
    protected void btnLogout_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Index.aspx");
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
            TextBox txtPotentialQty;
            #endregion
            //

            GridView gvProduct = gvProductVal.Rows[rowID].Cells[6].FindControl("gvProduct") as GridView;
            Label lblListedDrCode = gvProductVal.Rows[rowID].Cells[2].FindControl("lblListedDrCode") as Label;
            //dsProducts = objProduct.getProdstadoctorBasedOn(div_code, state_code, hdnBasedOn.Value);

            if (dsProducts.Tables[0].Rows.Count > 0)
            {
                gvProduct.DataSource = dsProducts;
                gvProduct.DataBind();
                gvProduct.Visible = true;

                dsListedDr = lst.ListedDrBus_value(sfCode, lblListedDrCode.Text.ToString().Trim(), div_code, Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue), hdnBasedOn.Value);

                foreach (GridViewRow gridrow in gvProduct.Rows)
                {
                    hdnProductCode = (HiddenField)gridrow.FindControl("hdnProductCode");
                    txtQty = (TextBox)gridrow.FindControl("txtQty");
                    txtPotentialQty = (TextBox)gridrow.FindControl("txtPotentialQty");
                    lblPrice = (Label)gridrow.FindControl("lblPrice");
                    txtValue = (TextBox)gridrow.FindControl("txtValue");

                    dsTrans_Bus = lst.Trans_ListedDr_Bus_DetailExist(sfCode, lblListedDrCode.Text.ToString().Trim(), hdnProductCode.Value, div_code, Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue), hdnBasedOn.Value);

                    if (dsTrans_Bus.Tables[0].Rows.Count > 0)
                    {
                        txtQty.Text = dsTrans_Bus.Tables[0].Rows[0]["Product_Quantity"].ToString();
                        txtPotentialQty.Text = dsTrans_Bus.Tables[0].Rows[0]["potential_quantity"].ToString();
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