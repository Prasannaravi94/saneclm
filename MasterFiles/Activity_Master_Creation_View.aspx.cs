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
using DBase_EReport;
using System.Data.SqlClient;
using System.Collections;
using DBase_EReport;
//visit_details_Chmst_ProductWise_Sale
//GetDcrDetailView_MGR_New
//GetDcrDetailView_New 


//Created by Preethi
public partial class MasterFiles_Activity_Master_Creation_View : System.Web.UI.Page
{
    string sfCode = string.Empty;
    DCRBusinessEntry objDCRBusiness = new DCRBusinessEntry();

    Territory objTerritory = new Territory();
    DataSet dsDoc = null;
    DataSet dsTrans_Bus = null;
    ListedDR lstDR = new ListedDR();
    DataSet dsTP = null;
    DataSet dsTerritory = null;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    int time;
    string div_code = string.Empty;
    string sf_type = string.Empty;
    string a_Span = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            sfCode = Session["sf_code"].ToString();
            sf_type = Session["sf_type"].ToString();

            div_code = Session["div_code"].ToString();

            if (div_code.Contains(','))
            {
                div_code = div_code.Remove(div_code.Length - 1);
            }
            if (!Page.IsPostBack)
            {
                ServerStartTime = DateTime.Now;
                base.OnPreInit(e);
                if (Session["sf_type"].ToString() == "1")
                {
                    UserControl_MR_Menu c1 =
                   (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                    Divid.Controls.Add(c1);
                    c1.Title = Page.Title;
                    c1.FindControl("btnBack").Visible = false;

                }
                else if (Session["sf_type"].ToString() == "2")
                {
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
                    c1.Title = Page.Title;
                    c1.FindControl("btnBack").Visible = false;

                    FillMRManager();
                }
                Fill_Activity();
            }
            else
            {
                if (Session["sf_type"].ToString() == "1")
                {
                    UserControl_MR_Menu c1 =
                   (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                    Divid.Controls.Add(c1);
                    c1.Title = Page.Title;
                    c1.FindControl("btnBack").Visible = false;
                }
                else if (Session["sf_type"].ToString() == "2")
                {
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
                    c1.Title = Page.Title;
                    c1.FindControl("btnBack").Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            Response.Redirect(ex.Message);
        }
    }

    private void FillMRManager()
    {
        SalesForce sf = new SalesForce();
        Doctor objDoctor = new Doctor();

        //DataSet dsSalesForce = sf.SalesForceList_New_GetMr(div_code, sfCode);
        DataSet dsSalesForce = sf.getSalesForcelist_New(div_code);
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();
            ddlFieldForce.Items.Insert(0, new ListItem("--Select--", ""));
        }
    }

    private void Fill_Activity()
    {
        AdminSetup Ads = new AdminSetup();
        DataSet dsAct = Ads.Bind_DCRActivity_Name(div_code);

        if (dsAct.Tables[0].Rows.Count > 0)
        {
            ddlActivity.DataTextField = "Activity_Name";
            ddlActivity.DataValueField = "Activity_SlNo";
            ddlActivity.DataSource = dsAct;
            ddlActivity.DataBind();
            ddlActivity.Items.Insert(0, new ListItem("--Select--", ""));
        }
    }

    protected void btnGo_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        try
        {
            FillDoc();

            //ddlFieldForce.Enabled = false;
            //ddlActivity.Enabled = false;
            //txt_Todate.Enabled = false;
            //txt_date.Enabled = false;
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsoluteUri);

        //ddlMonth.Enabled = true;
        //ddlYear.Enabled = true;
        ddlFieldForce.Enabled = true;
        lblAct_Head.Visible = false;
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


    private void FillDoc()
    {
        AdminSetup Ads = new AdminSetup();
        try
        {
            //dsDoc = dv.getDivision_Hoadmin(Session["division_code"].ToString());
            DataSet dsDoc = Ads.Bind_DCRField(div_code, ddlFieldForce.SelectedValue.ToString(), ddlActivity.SelectedValue.ToString(), txt_date.Text, txt_Todate.Text);// dsDoc.Table;

            BoundField boundField = null;
            string bfd = "";


            int grdcount = grdDivision.Columns.Count;

            for (int i = 0; i < grdcount; i++)
            {
                //String header = grdDivision.Columns[(grdDivision.Columns.Count) - 1].ToString();

                grdDivision.Columns.RemoveAt((grdDivision.Columns.Count)-1);
            }

            foreach (DataRow Row in dsDoc.Tables[2].Rows)
            {
                boundField = new BoundField();
                boundField.DataField = Row["Header"].ToString();
                boundField.HeaderText = Row["Header"].ToString();
                // boundField.DataField = col.ColumnName;
                grdDivision.Columns.Add(boundField);
            }

            //foreach (DataColumn col in dtProducts.Columns)
            foreach (DataRow Row in dsDoc.Tables[1].Rows)
            {
                boundField = new BoundField();
                boundField.DataField = Row["Field_Name"].ToString();
                boundField.HeaderText = Row["Field_Name"].ToString();
                // boundField.DataField = col.ColumnName;
                grdDivision.Columns.Add(boundField);
            }

            if (dsDoc.Tables[0].Rows.Count > 0)
            {

                //lblAct_Head.Text = "Activity Details For " + ddlActivity.SelectedItem.ToString() + " From " + txt_date.Text + " to " + txt_Todate.Text;

                var span2 = new HtmlGenericControl("span2");
                span2.InnerHtml = "Activity Details For ";
                span2.Style.Add("color", "#8A2EE6");
                
                lblAct_Head.Controls.Add(span2);

                var span1 = new HtmlGenericControl("span2");
                span1.InnerHtml = ddlActivity.SelectedItem.ToString();
                span1.Style.Add("color", "Red");
                //span1.Attributes.Add("style", "background-color:Red");
                lblAct_Head.Controls.Add(span1);

                var span3 = new HtmlGenericControl("span2");
                span3.InnerHtml = " From ";
                span3.Style.Add("color", "#8A2EE6");
                //span1.Attributes.Add("style", "background-color:Red");
                lblAct_Head.Controls.Add(span3);

                var span = new HtmlGenericControl("span1");
                span.InnerHtml = txt_date.Text + "  to  " + txt_Todate.Text ;
                span.Style.Add("color", "Red");
                lblAct_Head.Controls.Add(span);
                //lblAct_Head.Attributes.Add("style", "Underline:true");
               

                grdDivision.Visible = true;
                grdDivision.DataSource = dsDoc.Tables[0];
                grdDivision.DataBind();
            }
            else
            {
                grdDivision.DataSource = null;
                grdDivision.DataBind();
                grdDivision.Visible = true;
            }
            lblAct_Head.Visible = true;
        }
        catch (Exception ex)
        {

        }
    }


    protected void grdDivision_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            for (int i = 0, j = 0; i < e.Row.Cells.Count; i++)
            {
                if (i >= 5)
                {
                    e.Row.Cells[i].Attributes.Add("style", "background-color:#0097AC");
                }
                e.Row.Cells[i].Wrap = false;
            }
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;

            if (e.Row.Cells[1].Text == a_Span)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[1].Visible = false;
                e.Row.Cells[2].Visible = false;
                e.Row.Cells[3].Visible = false;

                e.Row.Cells[4].ColumnSpan = 5;

                e.Row.Cells[4].Text = "";
                //e.Row.Cells[0].Text = "";
                //e.Row.Cells[1].Text = "";
                //e.Row.Cells[2].Text = "";
                //e.Row.Cells[3].Text = "";
                //e.Row.Cells[4].Text = "";
            }


            a_Span = e.Row.Cells[1].Text;

          

            for (int i = 0, j = 0; i < e.Row.Cells.Count; i++)
            {
                e.Row.Cells[i].Wrap = false;
            }
        }
    }

    protected void grdDivision_RowCreated(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.Header)
        {

        }

    }


    //private void FillSalesForce()
    //{
    //    string sURL = string.Empty;

    //    tbl.Rows.Clear();
    //    //doctor_total = 0;
    //    DB_EReporting db_ER = new DB_EReporting();
    //    string strQry = string.Empty;


    //    SalesForce sf = new SalesForce();
    //    DataSet dsSalesForce = sf.SalesForceListMgrGet_MgrOnly(ddlDivision.SelectedValue.ToString(), ddlFieldForce.SelectedValue.ToString());

    //    if (dsSalesForce.Tables[0].Rows.Count > 0)
    //    {
    //        TableRow tr_header = new TableRow();
    //        tr_header.BorderStyle = BorderStyle.Solid;
    //        tr_header.BorderWidth = 1;

    //        tr_header.BackColor = System.Drawing.Color.FromName("#0097AC");
    //        tr_header.Style.Add("Color", "White");
    //        tr_header.BorderColor = System.Drawing.Color.Black;


    //        //Added by Preethi
    //        TableRow tr_det1 = new TableRow();
    //        tr_det1.BorderStyle = BorderStyle.Solid;
    //        tr_det1.BorderWidth = 1;
    //        tr_det1.BackColor = System.Drawing.Color.FromName("#0097AC");
    //        tr_det1.Style.Add("Color", "White");
    //        tr_det1.BorderColor = System.Drawing.Color.Black;
    //        //E RP

    //        TableCell tc_SNo = new TableCell();
    //        tc_SNo.BorderStyle = BorderStyle.Solid;
    //        tc_SNo.BorderWidth = 1;
    //        tc_SNo.Width = 50;
    //        tc_SNo.RowSpan = 2;
    //        Literal lit_SNo = new Literal();
    //        lit_SNo.Text = "<center>S.No</center>";
    //        tc_SNo.BorderColor = System.Drawing.Color.Black;
    //        tc_SNo.Controls.Add(lit_SNo);
    //        tc_SNo.Style.Add("font-family", "Calibri");
    //        tc_SNo.Style.Add("font-size", "10pt");
    //        tc_SNo.Attributes.Add("Class", "rptCellBorder");
    //        tr_header.Cells.Add(tc_SNo);

    //        TableCell tc_DR_Code = new TableCell();
    //        tc_DR_Code.BorderStyle = BorderStyle.Solid;
    //        tc_DR_Code.BorderWidth = 1;
    //        tc_DR_Code.Width = 400;
    //        tc_DR_Code.RowSpan = 2;
    //        Literal lit_DR_Code = new Literal();
    //        lit_DR_Code.Text = "<center>SF Code</center>";
    //        tc_DR_Code.Controls.Add(lit_DR_Code);
    //        tc_DR_Code.Style.Add("font-family", "Calibri");
    //        tc_DR_Code.Style.Add("font-size", "10pt");
    //        tc_DR_Code.Attributes.Add("Class", "rptCellBorder");
    //        tc_DR_Code.BorderColor = System.Drawing.Color.Black;
    //        tc_DR_Code.Visible = false;
    //        tr_header.Cells.Add(tc_DR_Code);

    //        TableCell tc_DR_Name = new TableCell();
    //        tc_DR_Name.BorderStyle = BorderStyle.Solid;
    //        tc_DR_Name.BorderWidth = 1;
    //        tc_DR_Name.Width = 200;
    //        tc_DR_Name.RowSpan = 2;
    //        Literal lit_DR_Name = new Literal();
    //        lit_DR_Name.Text = "<center>Fieldforce&nbspName</center>";
    //        tc_DR_Name.BorderColor = System.Drawing.Color.Black;
    //        tc_DR_Name.Style.Add("font-family", "Calibri");
    //        tc_DR_Name.Style.Add("font-size", "10pt");
    //        tc_DR_Name.Attributes.Add("Class", "rptCellBorder");
    //        tc_DR_Name.Controls.Add(lit_DR_Name);
    //        tr_header.Cells.Add(tc_DR_Name);


    //        TableCell tc_DR_HQ = new TableCell();
    //        tc_DR_HQ.BorderStyle = BorderStyle.Solid;
    //        tc_DR_HQ.BorderWidth = 1;
    //        tc_DR_HQ.Width = 100;
    //        tc_DR_HQ.RowSpan = 2;
    //        Literal lit_DR_HQ = new Literal();
    //        lit_DR_HQ.Text = "<center>HQ</center>";
    //        tc_DR_HQ.BorderColor = System.Drawing.Color.Black;
    //        tc_DR_HQ.Style.Add("font-family", "Calibri");
    //        tc_DR_HQ.Style.Add("font-size", "10pt");
    //        tc_DR_HQ.Attributes.Add("Class", "rptCellBorder");
    //        tc_DR_HQ.Controls.Add(lit_DR_HQ);
    //        tr_header.Cells.Add(tc_DR_HQ);


    //        TableCell tc_DR_Des = new TableCell();
    //        tc_DR_Des.BorderStyle = BorderStyle.Solid;
    //        tc_DR_Des.BorderWidth = 1;
    //        tc_DR_Des.Width = 80;
    //        tc_DR_Des.RowSpan = 2;
    //        Literal lit_DR_Des = new Literal();
    //        lit_DR_Des.Text = "<center>Designation</center>";
    //        tc_DR_Des.BorderColor = System.Drawing.Color.Black;
    //        tc_DR_Des.Style.Add("font-family", "Calibri");
    //        tc_DR_Des.Style.Add("font-size", "10pt");
    //        tc_DR_Des.Attributes.Add("Class", "rptCellBorder");
    //        tc_DR_Des.Controls.Add(lit_DR_Des);
    //        tr_header.Cells.Add(tc_DR_Des);

    //        TableCell tc_status = new TableCell();
    //        tc_status.BorderStyle = BorderStyle.Solid;
    //        tc_status.BorderWidth = 1;
    //        tc_status.Width = 80;
    //        tc_status.RowSpan = 2;
    //        Literal lit_status = new Literal();

    //        lit_status.Text = "<center>Status</center>";
    //        tc_status.BorderColor = System.Drawing.Color.Black;
    //        tc_status.Attributes.Add("Class", "rptCellBorder");
    //        tc_status.Style.Add("font-family", "Calibri");
    //        tc_status.Style.Add("font-size", "10pt");
    //        tc_status.Controls.Add(lit_status);
    //        tr_header.Cells.Add(tc_status);


    //        tbl.Rows.Add(tr_header);
    //        tbl.Rows.Add(tr_det1);

    //        if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
    //        {
    //            tr_header.BackColor = System.Drawing.Color.FromName("#336277");
    //            tr_det1.BackColor = System.Drawing.Color.FromName("#336277");
    //        }

    //        if (dsSalesForce.Tables[0].Rows.Count > 0)
    //            ViewState["dsSalesForce"] = dsSalesForce;


    //        int iCount = 0;
    //        int iTotLstCount = 0;
    //        dsSalesForce = (DataSet)ViewState["dsSalesForce"];

    //        foreach (DataRow drFF in dsSalesForce.Tables[0].Rows)
    //        {
    //            TableRow tr_det = new TableRow();
    //            iCount += 1;
    //            strSf_Code += "'" + drFF["sf_code"].ToString() + "'" + ",";


    //            //S.No
    //            TableCell tc_det_SNo = new TableCell();
    //            Literal lit_det_SNo = new Literal();
    //            lit_det_SNo.Text = "<center>" + iCount.ToString() + "</center>";
    //            tc_det_SNo.BorderStyle = BorderStyle.Solid;
    //            tc_det_SNo.BorderWidth = 1;
    //            tc_det_SNo.Style.Add("font-family", "Calibri");
    //            tc_det_SNo.Style.Add("font-size", "10pt");
    //            tc_det_SNo.Style.Add("text-align", "left");
    //            tc_det_SNo.Attributes.Add("Class", "rptCellBorder");
    //            tc_det_SNo.Controls.Add(lit_det_SNo);
    //            tr_det.Cells.Add(tc_det_SNo);
    //            tr_det.BackColor = System.Drawing.Color.White;

    //            //SF_code
    //            TableCell tc_det_usr = new TableCell();
    //            Literal lit_det_usr = new Literal();
    //            lit_det_usr.Text = "&nbsp;" + drFF["Sf_Code"].ToString();
    //            tc_det_usr.BorderStyle = BorderStyle.Solid;
    //            tc_det_usr.BorderWidth = 1;
    //            tc_det_usr.Visible = false;
    //            tc_det_usr.Style.Add("font-family", "Calibri");
    //            tc_det_usr.Style.Add("font-size", "10pt");
    //            tc_det_usr.Style.Add("text-align", "left");
    //            tc_det_usr.Attributes.Add("Class", "rptCellBorder");
    //            tc_det_usr.Controls.Add(lit_det_usr);
    //            tr_det.Cells.Add(tc_det_usr);

    //            //SF Name
    //            TableCell tc_det_FF = new TableCell();
    //            Literal lit_det_FF = new Literal();
    //            lit_det_FF.Text = "&nbsp;" + drFF["sf_name"].ToString();
    //            tc_det_FF.BorderStyle = BorderStyle.Solid;
    //            tc_det_FF.BorderWidth = 1;
    //            tc_det_FF.Style.Add("font-family", "Calibri");
    //            tc_det_FF.Style.Add("font-size", "10pt");
    //            tc_det_FF.Style.Add("text-align", "left");
    //            tc_det_FF.Attributes.Add("Class", "rptCellBorder");
    //            tc_det_FF.Controls.Add(lit_det_FF);
    //            tr_det.Cells.Add(tc_det_FF);

    //            //hq
    //            TableCell tc_det_hq = new TableCell();
    //            Literal lit_det_hq = new Literal();
    //            lit_det_hq.Text = "&nbsp;" + drFF["sf_hq"].ToString();
    //            tc_det_hq.BorderStyle = BorderStyle.Solid;
    //            tc_det_hq.BorderWidth = 1;
    //            tc_det_hq.Style.Add("font-family", "Calibri");
    //            tc_det_hq.Style.Add("font-size", "10pt");
    //            tc_det_hq.Style.Add("text-align", "left");
    //            tc_det_hq.Attributes.Add("Class", "rptCellBorder");
    //            tc_det_hq.Controls.Add(lit_det_hq);
    //            tr_det.Cells.Add(tc_det_hq);

    //            //SF Designation Short Name
    //            TableCell tc_det_Designation = new TableCell();
    //            Literal lit_det_Designation = new Literal();
    //            if (ddlmode.SelectedValue == "3")
    //            {
    //                lit_det_Designation.Text = "&nbsp;" + drFF["Designation_Short_Name"].ToString();
    //            }
    //            else
    //            {
    //                lit_det_Designation.Text = "&nbsp;" + drFF["sf_Designation_Short_Name"].ToString();
    //            }
    //            tc_det_Designation.BorderStyle = BorderStyle.Solid;
    //            tc_det_Designation.BorderWidth = 1;
    //            tc_det_Designation.Style.Add("font-family", "Calibri");
    //            tc_det_Designation.Style.Add("font-size", "10pt");
    //            tc_det_Designation.Style.Add("text-align", "left");
    //            tc_det_Designation.Controls.Add(lit_det_Designation);
    //            tc_det_Designation.Attributes.Add("Class", "rptCellBorder");
    //            tr_det.Cells.Add(tc_det_Designation);


    //            TableCell tc_tot_month = new TableCell();
    //            HyperLink hyp_month = new HyperLink();
    //            iTotLstCount = 0;


    //            //if (ddlmode.SelectedValue == "1")
    //            //{

    //            dsDoc = sf.getDrprdMap_Status(drFF["sf_code"].ToString(), ddlDivision.SelectedValue.ToString(), ddlmode.SelectedValue);
    //            TableCell tc_lst_month = new TableCell();
    //            HyperLink hyp_lst_month = new HyperLink();
    //            if (ddlmode.SelectedValue == "4")
    //            {
    //                if (dsDoc.Tables[0].Rows.Count > 0)
    //                    sfcsts = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(1).ToString();
    //                if (sfcsts == "*")
    //                {
    //                    hyp_lst_month.ImageUrl = "../Images/correct.png";
    //                }
    //                else
    //                {
    //                    hyp_lst_month.Text = "-";
    //                }
    //            }

    //            else if (ddlmode.SelectedValue == "3")
    //            {
    //                if (dsDoc.Tables[0].Rows.Count > 0)
    //                {
    //                    tot_dr = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
    //                }

    //                if (dsDoc.Tables[0].Rows.Count > 0)
    //                {
    //                    hyp_lst_month.Text = tot_dr;
    //                    sURL = "&sf_code=" + drFF["Sf_Code"] + "&sf_name=" + drFF["sf_name"] + "";

    //                    hyp_lst_month.Attributes.Add("href", "javascript:showModalPopUp1('" + drFF["sf_code"].ToString() + "','" + drFF["sf_name"] + "')");
    //                    hyp_lst_month.Attributes["onclick"] = "javascript:showModalPopUp1('" + sURL + "')";
    //                    hyp_lst_month.NavigateUrl = "#";
    //                    hyp_lst_month.BackColor = System.Drawing.Color.Yellow;
    //                    //hyp_lst_month.Width = 50;
    //                }

    //                else
    //                {
    //                    hyp_lst_month.Text = "-";
    //                }
    //            }
    //            else if (ddlmode.SelectedValue == "7")
    //            {
    //                if (dsDoc.Tables[0].Rows.Count > 0)
    //                    tot_dr = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

    //                if (tot_dr != "0")
    //                {

    //                    hyp_lst_month.Text = tot_dr;
    //                    sURL = "&sf_code=" + drFF["Sf_Code"] + "&sf_name=" + drFF["sf_name"] + "";

    //                    hyp_lst_month.Attributes.Add("href", "javascript:showModalPopUp2('" + drFF["sf_code"].ToString() + "','" + drFF["sf_name"] + "')");
    //                    hyp_lst_month.Attributes["onclick"] = "javascript:showModalPopUp2('" + sURL + "')";
    //                    hyp_lst_month.NavigateUrl = "#";
    //                    hyp_lst_month.BackColor = System.Drawing.Color.Yellow;
    //                    //hyp_lst_month.Width = 50;
    //                }

    //                else
    //                {
    //                    hyp_lst_month.Text = "-";
    //                }
    //            }
    //            else if (ddlmode.SelectedValue == "8")
    //            {
    //                if (dsDoc.Tables[0].Rows.Count > 0)
    //                {
    //                    hyp_lst_month.Text = "Yes";
    //                    hyp_lst_month.BackColor = System.Drawing.Color.Yellow;
    //                }
    //                else
    //                {
    //                    hyp_lst_month.Text = "-";
    //                }
    //            }
    //            else if (ddlmode.SelectedValue == "9")
    //            {
    //                if (dsDoc.Tables[0].Rows.Count > 0)
    //                {
    //                    hyp_lst_month.Text = "Yes";
    //                    hyp_lst_month.BackColor = System.Drawing.Color.Yellow;
    //                }
    //                else
    //                {
    //                    hyp_lst_month.Text = "-";
    //                }
    //            }
    //            else
    //            {
    //                if (ddlmode.SelectedValue == "5")
    //                {
    //                    if (dsDoc.Tables[0].Rows.Count > 0)
    //                        tot_dr = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
    //                }
    //                else
    //                {
    //                    if (dsDoc.Tables[0].Rows.Count > 0)
    //                        tot_dr = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
    //                    total_doc = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(1).ToString();
    //                    //}
    //                }
    //                if (tot_dr != "0")
    //                {
    //                    //iTotLstCount += Convert.ToInt16(tot_dr);
    //                    if (ddlmode.SelectedValue == "5")
    //                    {
    //                        hyp_lst_month.Text = tot_dr;
    //                    }
    //                    else
    //                    {
    //                        hyp_lst_month.Text = tot_dr + "/" + total_doc;
    //                        if (ddlmode.SelectedValue == "1" || ddlmode.SelectedValue == "6" || ddlmode.SelectedValue == "10")
    //                        {
    //                            sURL = "&sf_code=" + drFF["Sf_Code"] + "&sf_name=" + drFF["sf_name"] + "&sf_short=" + drFF["sf_Designation_Short_Name"] + "&sf_hq=" + drFF["Sf_HQ"] + "";
    //                            if (ddlmode.SelectedValue == "1")
    //                            {
    //                                hyp_lst_month.Attributes.Add("href", "javascript:showModalPopUp('" + drFF["sf_code"].ToString() + "', '" + drFF["sf_name"] + "','" + drFF["sf_Designation_Short_Name"] + "','" + drFF["Sf_HQ"] + "')");
    //                                hyp_lst_month.Attributes["onclick"] = "javascript:showModalPopUp('" + sURL + "')";
    //                            }
    //                            else if (ddlmode.SelectedValue == "10")
    //                            {
    //                                hyp_lst_month.Attributes.Add("href", "javascript:showModalPopUp_VC('" + drFF["sf_code"].ToString() + "', '" + drFF["sf_name"] + "','" + drFF["sf_Designation_Short_Name"] + "','" + drFF["Sf_HQ"] + "','" + ddlDivision.SelectedValue + "')");
    //                                hyp_lst_month.Attributes["onclick"] = "javascript:showModalPopUp_VC('" + sURL + "')";
    //                            }
    //                            else
    //                            {
    //                                hyp_lst_month.Attributes.Add("href", "javascript:showModalPopUp5('" + drFF["sf_code"].ToString() + "', '" + drFF["sf_name"] + "','" + drFF["sf_Designation_Short_Name"] + "','" + drFF["Sf_HQ"] + "')");
    //                                hyp_lst_month.Attributes["onclick"] = "javascript:showModalPopUp5('" + sURL + "')";
    //                            }
    //                            hyp_lst_month.NavigateUrl = "#";
    //                            hyp_lst_month.BackColor = System.Drawing.Color.Yellow;
    //                        }
    //                    }
    //                    if (ddlmode.SelectedValue == "5")
    //                    {
    //                        sURL = "&sf_code=" + drFF["Sf_Code"] + "&sf_name=" + drFF["sf_name"] + "&sf_short=" + drFF["sf_Designation_Short_Name"] + "&sf_hq=" + drFF["Sf_HQ"] + "";

    //                        hyp_lst_month.Attributes.Add("href", "javascript:showModalPopUp3('" + drFF["sf_code"].ToString() + "', '" + drFF["sf_name"] + "','" + drFF["sf_Designation_Short_Name"] + "','" + drFF["Sf_HQ"] + "')");
    //                        hyp_lst_month.Attributes["onclick"] = "javascript:showModalPopUp3('" + sURL + "')";
    //                        hyp_lst_month.NavigateUrl = "#";
    //                        hyp_lst_month.BackColor = System.Drawing.Color.White;
    //                    }
    //                    else
    //                    {
    //                        hyp_lst_month.BackColor = System.Drawing.Color.Yellow;
    //                    }
    //                }
    //                else
    //                {
    //                    hyp_lst_month.Text = "-";
    //                }
    //            }

    //            tc_lst_month.BorderStyle = BorderStyle.Solid;
    //            tc_lst_month.BorderWidth = 1;
    //            tc_lst_month.BackColor = System.Drawing.Color.White;
    //            tc_lst_month.Width = 200;
    //            tc_lst_month.HorizontalAlign = HorizontalAlign.Center;
    //            tc_lst_month.VerticalAlign = VerticalAlign.Middle;
    //            tc_lst_month.Controls.Add(hyp_lst_month);
    //            tc_lst_month.Style.Add("font-family", "Calibri");
    //            tc_lst_month.Style.Add("font-size", "10pt");
    //            tc_lst_month.Style.Add("text-align", "center");
    //            tc_lst_month.Attributes.Add("Class", "rptCellBorder");
    //            tr_det.Cells.Add(tc_lst_month);
    //            if (ddlmode.SelectedValue == "5")
    //            {
    //                dsDoc1 = sf.getDrgeoMap_Status(drFF["sf_code"].ToString(), ddlDivision.SelectedValue.ToString(), ddlmode.SelectedValue);


    //                //Added Preethi
    //                TableCell tc_lst_month_Sngl = new TableCell();
    //                HyperLink hyp_lst_month_Sngl = new HyperLink();
    //                if (dsDoc1.Tables[0].Rows.Count > 0)

    //                    tot_dr1 = dsDoc1.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

    //                if (tot_dr1 != "0")
    //                {
    //                    //iTotLstCount += Convert.ToInt16(tot_dr);
    //                    hyp_lst_month_Sngl.Text = tot_dr1;
    //                    sURL = "&sf_code=" + drFF["Sf_Code"] + "&sf_name=" + drFF["sf_name"] + "&sf_short=" + drFF["sf_Designation_Short_Name"] + "&sf_hq=" + drFF["Sf_HQ"] + ",'" + div_code + "'";

    //                    hyp_lst_month_Sngl.Attributes.Add("href", "javascript:showModalPopUp_Tagdrnew('" + drFF["sf_code"].ToString() + "', '" + drFF["sf_name"] + "','" + drFF["sf_Designation_Short_Name"] + "','" + drFF["Sf_HQ"] + "','" + div_code + "')");
    //                    hyp_lst_month_Sngl.Attributes["onclick"] = "javascript:showModalPopUp_Tagdrnew('" + sURL + "')";
    //                    hyp_lst_month_Sngl.NavigateUrl = "#";
    //                    hyp_lst_month_Sngl.BackColor = System.Drawing.Color.White;
    //                }
    //                else
    //                {
    //                    hyp_lst_month_Sngl.Text = "-";
    //                }
    //                tc_lst_month_Sngl.BorderStyle = BorderStyle.Solid;
    //                tc_lst_month_Sngl.BorderWidth = 1;
    //                tc_lst_month_Sngl.BackColor = System.Drawing.Color.White;
    //                tc_lst_month_Sngl.Width = 200;
    //                tc_lst_month_Sngl.HorizontalAlign = HorizontalAlign.Center;
    //                tc_lst_month_Sngl.VerticalAlign = VerticalAlign.Middle;
    //                tc_lst_month_Sngl.Controls.Add(hyp_lst_month_Sngl);
    //                tc_lst_month_Sngl.Style.Add("font-family", "Calibri");
    //                tc_lst_month_Sngl.Style.Add("font-size", "10pt");
    //                tc_lst_month_Sngl.Style.Add("text-align", "center");
    //                tc_lst_month_Sngl.Attributes.Add("Class", "rptCellBorder");
    //                tr_det.Cells.Add(tc_lst_month_Sngl);
    //                //Added E Preethi

    //                TableCell tc_lst_month1 = new TableCell();
    //                HyperLink hyp_lst_month1 = new HyperLink();
    //                if (dsDoc1.Tables[0].Rows.Count > 0)


    //                    tot_dr1 = dsDoc1.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

    //                if (tot_dr1 != "0")
    //                {
    //                    //iTotLstCount += Convert.ToInt16(tot_dr);
    //                    hyp_lst_month1.Text = tot_dr1;
    //                    sURL = "&sf_code=" + drFF["Sf_Code"] + "";
    //                    sURL = "Geo_ShowMap.aspx?sfcode=" + drFF["sf_code"].ToString() + " ";
    //                    hyp_lst_month1.Attributes["onclick"] = "javascript:window.open('" + sURL + "','_blank','PopUp',0,'resizable=yes,toolbar=no,menubar=no,status=no,width=1000,height=600,left=0,top=0');";
    //                    hyp_lst_month1.NavigateUrl = "#";
    //                }

    //                else
    //                {
    //                    hyp_lst_month1.Text = "-";
    //                }

    //                tc_lst_month1.BorderStyle = BorderStyle.Solid;
    //                tc_lst_month1.BorderWidth = 1;
    //                tc_lst_month1.BackColor = System.Drawing.Color.White;
    //                tc_lst_month1.Width = 200;
    //                tc_lst_month1.HorizontalAlign = HorizontalAlign.Center;
    //                tc_lst_month1.VerticalAlign = VerticalAlign.Middle;
    //                tc_lst_month1.Controls.Add(hyp_lst_month1);
    //                tc_lst_month1.Style.Add("font-family", "Calibri");
    //                tc_lst_month1.Style.Add("font-size", "10pt");
    //                tc_lst_month1.Style.Add("text-align", "center");
    //                tc_lst_month1.Attributes.Add("Class", "rptCellBorder");
    //                tr_det.Cells.Add(tc_lst_month1);

    //                dsDoc2 = sf.getUnDrgeoMap_Status(drFF["sf_code"].ToString(), ddlDivision.SelectedValue.ToString(), ddlmode.SelectedValue);
    //                TableCell tc_lst_month2 = new TableCell();
    //                HyperLink hyp_lst_month2 = new HyperLink();
    //                if (dsDoc2.Tables[0].Rows.Count > 0)
    //                    tot_dr2 = dsDoc2.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
    //                if (tot_dr2 != "0")
    //                {
    //                    //iTotLstCount += Convert.ToInt16(tot_dr);
    //                    hyp_lst_month2.Text = tot_dr2;
    //                    sURL = "&sf_code=" + drFF["Sf_Code"] + "";
    //                    //hyp_lst_month1.Attributes.Add("href", "javascript:showModalPopUp4('" + drFF["sf_code"].ToString() + "')");
    //                    //hyp_lst_month1.Attributes["onclick"] = "javascript:showModalPopUp4('" + sURL + "')";
    //                    //hyp_lst_month1.NavigateUrl = "#";
    //                    //sURL = "GeoUnList_ShowMap.aspx?sfcode=" + drFF["sf_code"].ToString() + " ";
    //                    //hyp_lst_month2.Attributes["onclick"] = "javascript:window.open('" + sURL + "','_blank','PopUp',0,'resizable=yes,toolbar=no,menubar=no,status=no,width=1000,height=600,left=0,top=0');";
    //                    //hyp_lst_month2.NavigateUrl = "#";
    //                    sURL = "&sf_code=" + drFF["Sf_Code"] + "&sf_name=" + drFF["sf_name"] + "&sf_short=" + drFF["sf_Designation_Short_Name"] + "&sf_hq=" + drFF["Sf_HQ"] + "";

    //                    hyp_lst_month2.Attributes.Add("href", "javascript:showModalPopUpUN('" + drFF["sf_code"].ToString() + "', '" + drFF["sf_name"] + "','" + drFF["sf_Designation_Short_Name"] + "','" + drFF["Sf_HQ"] + "')");
    //                    hyp_lst_month2.Attributes["onclick"] = "javascript:showModalPopUpUN('" + sURL + "')";
    //                    hyp_lst_month2.NavigateUrl = "#";
    //                    hyp_lst_month2.BackColor = System.Drawing.Color.White;
    //                }

    //                else
    //                {
    //                    hyp_lst_month2.Text = "-";
    //                }

    //                tc_lst_month2.BorderStyle = BorderStyle.Solid;
    //                tc_lst_month2.BorderWidth = 1;
    //                tc_lst_month2.BackColor = System.Drawing.Color.White;
    //                tc_lst_month2.Width = 200;
    //                tc_lst_month2.HorizontalAlign = HorizontalAlign.Center;
    //                tc_lst_month2.VerticalAlign = VerticalAlign.Middle;
    //                tc_lst_month2.Controls.Add(hyp_lst_month2);
    //                tc_lst_month2.Style.Add("font-family", "Calibri");
    //                tc_lst_month2.Style.Add("font-size", "10pt");
    //                tc_lst_month2.Style.Add("text-align", "center");
    //                tc_lst_month2.Attributes.Add("Class", "rptCellBorder");
    //                tr_det.Cells.Add(tc_lst_month2);
    //            }
    //            tbl.Rows.Add(tr_det);
    //        }
    //    }
    //    else
    //    {
    //        TableRow tr_det_sno = new TableRow();
    //        TableCell tc_det_SNo = new TableCell();
    //        Literal lit_det_SNo = new Literal();
    //        lit_det_SNo.Text = "No Record Found";
    //        tc_det_SNo.BorderStyle = BorderStyle.Solid;
    //        tc_det_SNo.Attributes.Add("Class", "NoRecord");

    //        tc_det_SNo.HorizontalAlign = HorizontalAlign.Center;
    //        tc_det_SNo.BorderWidth = 1;
    //        tc_det_SNo.BorderStyle = BorderStyle.None;
    //        tc_det_SNo.Controls.Add(lit_det_SNo);
    //        tr_det_sno.Cells.Add(tc_det_SNo);

    //        tbl.Rows.Add(tr_det_sno);
    //    }
    //}





}