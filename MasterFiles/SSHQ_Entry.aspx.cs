using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AjaxControlToolkit;
using Bus_EReport;
using System.Data;
public partial class MasterFiles_SSHQ_Entry : System.Web.UI.Page
{
    #region "Declaration"
    string div_code = string.Empty;
    string sf_Code = string.Empty;
    string sf_type = string.Empty;
    string Division_Code = string.Empty;
    string state_code = string.Empty;
    string sub_code = string.Empty;
    Product prd = new Product();
    DataSet dsdiv = new DataSet();
    DataSet dsState = new DataSet();
    DataSet dsSalesForce = null;
    DataSet dsTP = null;
    DataSet dsSF = null;
    DataSet st = null;
    DataSet dsSub = null;
    DataSet dsSSHQEntry = null;
    DataSet dsSSHQEntryDetail = null;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    int time;
    #endregion

    #region PageEvents
    protected void Page_Init(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        Page.Header.DataBind();

        sf_Code = Session["sf_code"].ToString();
        if (Session["sf_code"] != null && Session["sf_code"].ToString() != "")
        {
            sf_Code = Session["sf_code"].ToString();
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
                ModalPopupExtender mpe = (ModalPopupExtender)c1.FindControl("mpeTimeout");
                c1.Controls.Remove(mpe);
                ToolkitScriptManager tsm = (ToolkitScriptManager)c1.FindControl("ToolkitScriptManager1");
                c1.Controls.Remove(tsm);
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;
            }
            //else if (Session["sf_type"].ToString() == "2")
            //{
            //    div_code = Session["div_code"].ToString();
            //    UserControl_MGR_Menu c1 =
            //   (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
            //    ModalPopupExtender mpe = (ModalPopupExtender)c1.FindControl("mpeTimeout");
            //    c1.Controls.Remove(mpe);
            //    ToolkitScriptManager tsm = (ToolkitScriptManager)c1.FindControl("ToolkitScriptManager1");
            //    c1.Controls.Remove(tsm);
            //    Divid.Controls.Add(c1);
            //    c1.Title = Page.Title;
            //    c1.FindControl("btnBack").Visible = false;
            //}
            //else if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
            //{
            //    div_code = Session["div_code"].ToString();
            //    if (div_code.Contains(','))
            //    {
            //        div_code = div_code.Remove(div_code.Length - 1);
            //    }
            //    UserControl_MenuUserControl c1 =
            //   (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
            //    ModalPopupExtender mpe = (ModalPopupExtender)c1.FindControl("mpeTimeout");
            //    c1.Controls.Remove(mpe);
            //    ToolkitScriptManager tsm = (ToolkitScriptManager)c1.FindControl("ToolkitScriptManager1");
            //    c1.Controls.Remove(tsm);
            //    Divid.Controls.Add(c1);
            //    c1.Title = Page.Title;
            //    c1.FindControl("btnBack").Visible = false;
            //}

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
            //else if (Session["sf_type"].ToString() == "2")
            //{
            //    div_code = Session["div_code"].ToString();
            //    UserControl_MGR_Menu c1 =
            //   (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
            //    ModalPopupExtender mpe = (ModalPopupExtender)c1.FindControl("mpeTimeout");
            //    c1.Controls.Remove(mpe);
            //    ToolkitScriptManager tsm = (ToolkitScriptManager)c1.FindControl("ToolkitScriptManager1");
            //    c1.Controls.Remove(tsm);
            //    Divid.Controls.Add(c1);
            //    c1.Title = Page.Title;
            //    c1.FindControl("btnBack").Visible = false;
            //}
            //else if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
            //{
            //    div_code = Session["div_code"].ToString();
            //    if (div_code.Contains(','))
            //    {
            //        div_code = div_code.Remove(div_code.Length - 1);
            //    }
            //    UserControl_MenuUserControl c1 =
            //   (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
            //    ModalPopupExtender mpe = (ModalPopupExtender)c1.FindControl("mpeTimeout");
            //    c1.Controls.Remove(mpe);
            //    ToolkitScriptManager tsm = (ToolkitScriptManager)c1.FindControl("ToolkitScriptManager1");
            //    c1.Controls.Remove(tsm);
            //    Divid.Controls.Add(c1);
            //    c1.Title = Page.Title;
            //    c1.FindControl("btnBack").Visible = false;
            //}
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
    #endregion

    private void FillPrd()
    {
        dvSSBFS.Visible = true;

        UnListedDR LstDR = new UnListedDR();

        dsState = LstDR.getState(sf_Code);
        if (dsState.Tables[0].Rows.Count > 0)
        {
            state_code = dsState.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
        }

        SubDivision sb = new SubDivision();
        dsSub = sb.getSub_sf(sf_Code);
        if (dsSub.Tables[0].Rows.Count > 0)
        {
            sub_code = dsSub.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
        }
        Product dv = new Product();

        dsSF = dv.getProductRate_sf(sf_Code, div_code, state_code, sub_code);

        if (dsSF.Tables[0].Rows.Count > 0)
        {
            gvProduct.DataSource = dsSF;
            gvProduct.DataBind();
        }
        else
        {
            gvProduct.DataSource = dsSF;
            gvProduct.DataBind();
        }

        FillSaleQty();
    }

    #region FillSaleQty
    private void FillSaleQty()
    {
        SecSale sal = new SecSale();
        DataSet dsSaleQty = new DataSet();

        dsSaleQty = sal.Trans_SSHQ_Entry_Val(sf_Code, div_code,
            Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue));

        #region Variables
        HiddenField lblProduct_Detail_Code;
        Label lblDistributor_Price;
        TextBox txtHQSales;

        TextBox txtTotalSales;
        double HQSales = 0;
        double TotalSales = 0;

        #endregion

        foreach (GridViewRow rpHead in gvProduct.Rows)
        {
            lblProduct_Detail_Code = (HiddenField)rpHead.FindControl("hdnProductCode");
            lblDistributor_Price = (Label)rpHead.FindControl("lblDistributor_Price");
            txtHQSales = (TextBox)rpHead.FindControl("txtHQSales");
            txtTotalSales = (TextBox)rpHead.FindControl("txtTotalSales");

            var rsTr_Name = from row in dsSaleQty.Tables[0].AsEnumerable()
                            where row.Field<string>("Product_Code") == lblProduct_Detail_Code.Value.Trim()
                            select new
                            {
                                Sec_Sale = row.Field<double>("Sec_Sale"),
                                Tot_Value = row.Field<double>("Tot_Value")
                            };

            if (rsTr_Name.Any())
            {
                txtHQSales.Text = rsTr_Name.FirstOrDefault().Sec_Sale.ToString();
                txtTotalSales.Text = rsTr_Name.FirstOrDefault().Tot_Value.ToString();

                HQSales += Convert.ToDouble(rsTr_Name.FirstOrDefault().Sec_Sale) * Convert.ToDouble(lblDistributor_Price.Text.Trim());
                TotalSales += Convert.ToDouble(rsTr_Name.FirstOrDefault().Tot_Value);
            }
            else
            {
                txtHQSales.Text = string.Empty;
                txtTotalSales.Text = string.Empty;
            }
        }

        txtTHQSales.Text = HQSales.ToString();
        txttGTotal.Text = TotalSales.ToString();
    }
    #endregion

    #region ClickEvents
    protected void btnGo_Click(object sender, EventArgs e)
    {
        SecSale lst = new SecSale();
        dsSSHQEntry = lst.Trans_SSHQ_HeadExist(sf_Code, Convert.ToInt32(div_code), Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue));
        string SSHQEditFlag = string.Empty;

        if (dsSSHQEntry.Tables[0].Rows.Count > 0)
        {
            SSHQEditFlag = dsSSHQEntry.Tables[0].Rows[0]["SSHQEditFlag"].ToString();
            //if (SSHQEditFlag == "0" || SSHQEditFlag == "")
            //{
            //    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Edit Restricted! Contact Admin');</script>");
            //}
            //else
            //{
                FillPrd();
                dvSSBFS.Visible = true;
            //}
        }
        else
        {
            FillPrd();
            dvSSBFS.Visible = true;
        }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsoluteUri);
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            //
            #region Variable
            HiddenField hdnProductCode;
            Label lblMRP_Price;
            Label lblRetailor_Price;
            Label lblDistributor_Price;
            Label lblNSR_Price;
            Label lblTarget_Price;
            TextBox txtHQSales;
            TextBox txtTotalSales;
            int iReturn = 0;
            #endregion
            //

            foreach (GridViewRow gridrow in gvProduct.Rows)
            {
                #region Variables
                hdnProductCode = (HiddenField)gridrow.FindControl("hdnProductCode");
                lblMRP_Price = (Label)gridrow.FindControl("lblMRP_Price");
                lblRetailor_Price = (Label)gridrow.FindControl("lblRetailor_Price");
                lblDistributor_Price = (Label)gridrow.FindControl("lblDistributor_Price");
                lblNSR_Price = (Label)gridrow.FindControl("lblNSR_Price");
                lblTarget_Price = (Label)gridrow.FindControl("lblTarget_Price");
                txtHQSales = (TextBox)gridrow.FindControl("txtHQSales");
                txtTotalSales = (TextBox)gridrow.FindControl("txtTotalSales");
                #endregion

                iReturn = InsertSSHQ_Entry(sf_Code, ddlMonth, ddlYear, hdnProductCode, lblMRP_Price, lblRetailor_Price,
                    lblDistributor_Price, lblNSR_Price, lblTarget_Price, txtHQSales, txtTotalSales);
            }

            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Updated Successfully');</script>");

            Clear();
        }
        catch (Exception ex)
        {
            //Response.Write(ex.Message);
        }
    }
    #endregion

    #region Clear
    private void Clear()
    {
        gvProduct.DataSource = null;
        gvProduct.DataBind();

        dvSSBFS.Visible = false;
    }
    #endregion

    int i = 0;
    #region InsertListedDrBusEntry
    private int InsertSSHQ_Entry(string sf_Code, DropDownList ddlMonth, DropDownList ddlYear, HiddenField hdnProductCode, Label lblMRP_Price, Label lblRetailor_Price,
                    Label lblDistributor_Price, Label lblNSR_Price, Label lblTarget_Price, TextBox txtHQSales, TextBox txtTotalSales)
    {
        int iReturn = -1;

        SecSale lst = new SecSale();
        dsSSHQEntry = lst.Trans_SSHQ_HeadExist(sf_Code, Convert.ToInt32(div_code), Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue));
        dsSSHQEntryDetail = lst.Trans_SSHQ_DetailExist(sf_Code, Convert.ToInt32(div_code), Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue), hdnProductCode.Value);

        if (txtHQSales.Text != string.Empty && txtHQSales.Text != "0"
            || txtTotalSales.Text != string.Empty && txtTotalSales.Text != "0")
        {
            if (dsSSHQEntryDetail.Tables[0].Rows.Count == 0)
            {
                i++;
                if (i == 1)
                {
                    if (dsSSHQEntry.Tables[0].Rows.Count == 0)
                    {
                        iReturn = lst.RecordAddTrans_SSHQ_Head(sf_Code, Convert.ToInt32(ddlMonth.SelectedValue),
                            Convert.ToInt32(ddlYear.SelectedValue), Convert.ToInt32(div_code));
                    }
                    else
                    {
                        iReturn = lst.RecordUpdTrans_SSHQ_Head(sf_Code, Convert.ToInt32(ddlMonth.SelectedValue),
                            Convert.ToInt32(ddlYear.SelectedValue), Convert.ToInt32(div_code));
                    }
                }

                dsSSHQEntry = lst.Trans_SSHQ_HeadSlNo(sf_Code, div_code, Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue));
                decimal Trans_sl_No = Convert.ToDecimal(dsSSHQEntry.Tables[0].Rows[0]["Trans_sl_No"]);

                iReturn = lst.RecordAddTrans_SSHQ_Details(Trans_sl_No, sf_Code, Convert.ToInt32(div_code),
                        hdnProductCode.Value, Convert.ToDouble(string.IsNullOrEmpty(txtHQSales.Text) ? "0" : txtHQSales.Text),
                        Convert.ToDouble(string.IsNullOrEmpty(txtTotalSales.Text) ? "0" : txtTotalSales.Text),
                        Convert.ToDouble(lblMRP_Price.Text.Trim()), Convert.ToDouble(lblRetailor_Price.Text.Trim()), Convert.ToDouble(lblDistributor_Price.Text.Trim()),
                        Convert.ToDouble(lblNSR_Price.Text.Trim()), Convert.ToDouble(lblTarget_Price.Text.Trim()));
            }
            else
            {
                i++;
                if (i == 1)
                {
                    if (dsSSHQEntry.Tables[0].Rows.Count > 0)
                    {
                        iReturn = lst.RecordUpdTrans_SSHQ_Head(sf_Code, Convert.ToInt32(ddlMonth.SelectedValue),
                            Convert.ToInt32(ddlYear.SelectedValue), Convert.ToInt32(div_code));
                    }
                }

                iReturn = lst.RecordUpdTrans_SSHQ_Details(sf_Code, Convert.ToInt32(div_code), hdnProductCode.Value,
                    Convert.ToDouble(string.IsNullOrEmpty(txtHQSales.Text) ? "0" : txtHQSales.Text),
                        Convert.ToDouble(string.IsNullOrEmpty(txtTotalSales.Text) ? "0" : txtTotalSales.Text),
                        Convert.ToDouble(lblMRP_Price.Text.Trim()), Convert.ToDouble(lblRetailor_Price.Text.Trim()), Convert.ToDouble(lblDistributor_Price.Text.Trim()),
                        Convert.ToDouble(lblNSR_Price.Text.Trim()), Convert.ToDouble(lblTarget_Price.Text.Trim()),
                    Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue));
            }
        }
        else if (txtHQSales.Text == string.Empty || txtHQSales.Text == "0"
            && txtTotalSales.Text == string.Empty || txtTotalSales.Text == "0")
        {
            if (dsSSHQEntryDetail.Tables[0].Rows.Count > 0)
            {
                iReturn = lst.Delete_Trans_SSHQ_Details(sf_Code, hdnProductCode.Value, div_code, Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue));
            }
        }
        return iReturn;
    }
    #endregion

    protected void gvProduct_DataBound(object sender, EventArgs e)
    {
        if (gvProduct.Rows.Count > 0)
        {
            gvProduct.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
    }
}
