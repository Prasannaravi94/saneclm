using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Web.UI.HtmlControls;
using System.Web.Services;
using DBase_EReport;


public partial class MasterFiles_ActivityReports_Leave_Entitlement : System.Web.UI.Page
{
    string div_code = string.Empty;
    DataSet dsSalesForce = null;
    DataSet dsDoc = null;

    DataSet dsTP = null;
    string tot_dr = string.Empty;
    string tot_FWD = string.Empty;
    string tot_dcr_dr = string.Empty;
    string sCurrentDate = string.Empty;
    string sf_code = string.Empty;

    string sf_type = string.Empty;
    string MultiSf_Code = string.Empty;

    DateTime ServerStartTime;
    DateTime ServerEndTime;
    string sfCode = string.Empty;
    DCRBusinessEntry objDCRBusiness = new DCRBusinessEntry();
    LeaveSetup objSample = new LeaveSetup();
    DataSet dsdoc = null;

    Territory objTerritory = new Territory();

    ListedDR lstDR = new ListedDR();

    DataSet dsDoctor = null;

    protected void Page_Init(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        //menu1.FindControl("btnBack").Visible = false;

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        sf_code = Session["sf_code"].ToString();
        sf_type = Session["sf_type"].ToString();
        div_code = Session["div_code"].ToString();

        if (sf_type == "3")
        {
            div_code = Session["div_code"].ToString();
        }
        else
        {
            div_code = Session["div_code"].ToString();
        }

        LeaveSetup dr = new LeaveSetup();
        dsDoctor = dr.getDCR_Leave_Type(div_code);

        if (!Page.IsPostBack)
        {
            ServerStartTime = DateTime.Now;
            base.OnPreInit(e);
            submit1.Visible = false;

            if (Session["sf_type"].ToString() == "2")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MGR_Menu c1 =
               (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;
                //ddlFFType.Visible = false;


                FillMRManagers1();
                FillYear();
                FillColor();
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
                //c1.FindControl("btnBack").Visible = false;              

                FillManagers();
                FillYear();
            }
        }
        else
        {
            if (Session["sf_type"].ToString() == "2")
            {
                div_code = Session["div_code"].ToString();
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
                //c1.FindControl("btnBack").Visible = false;

            }

        }
        FillColor();
    }

    private void FillMRManagers1()
    {
        LeaveSetup sf = new LeaveSetup();

        dsSalesForce = sf.SalesForceListMgrGet_MgrOnly(div_code, sf_code);
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();

            ddlSF.DataTextField = "des_color";
            ddlSF.DataValueField = "sf_code";
            ddlSF.DataSource = dsSalesForce;
            ddlSF.DataBind();
        }
        FillColor();


    }

    private void FillYear()
    {
        LeaveSetup tp = new LeaveSetup();
        dsTP = tp.Get_TP_Edit_Year(div_code);
        if (dsTP.Tables[0].Rows.Count > 0)
        {
            for (int k = Convert.ToInt16(dsTP.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
            {
                ddlFYear.Items.Add(k.ToString());

                ddlFYear.SelectedValue = DateTime.Now.Year.ToString();

            }
        }


    }

    private void FillManagers()
    {
        LeaveSetup sf = new LeaveSetup();

        //if (ddlFFType.SelectedValue.ToString() == "1")
        //{
        //    ddlAlpha.Visible = false;
        dsSalesForce = sf.UserList_Hierarchy(div_code, "admin");
        //}
        //else if (ddlFFType.SelectedValue.ToString() == "0")
        //{
        //    FillSF_Alpha();


        //    ddlAlpha.Visible = true;
        //    dsSalesForce = sf.UserList_Alpha(div_code, "admin");
        //}

        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();

            ddlSF.DataTextField = "des_color";
            ddlSF.DataValueField = "sf_code";
            ddlSF.DataSource = dsSalesForce;
            ddlSF.DataBind();

        }
    }
    //private void FillSF_Alpha()
    //{
    //    SalesForce sf = new SalesForce();
    //    dsSalesForce = sf.getSalesForcelist_Alphabet(div_code);
    //    if (dsSalesForce.Tables[0].Rows.Count > 0)
    //    {
    //        ddlAlpha.DataTextField = "sf_name";
    //        ddlAlpha.DataValueField = "val";
    //        ddlAlpha.DataSource = dsSalesForce;
    //        ddlAlpha.DataBind();
    //        ddlAlpha.SelectedIndex = 0;
    //    }
    //}

    //protected void ddlAlpha_SelectedIndexChanged(object sender, EventArgs e)
    //{

    //    SalesForce sf = new SalesForce();
    //    dsSalesForce = sf.UserList_Alphasearch(div_code, "admin", ddlAlpha.SelectedValue);
    //    if (dsSalesForce.Tables[0].Rows.Count > 0)
    //    {
    //        ddlFieldForce.DataTextField = "sf_name";
    //        ddlFieldForce.DataValueField = "sf_code";
    //        ddlFieldForce.DataSource = dsSalesForce;
    //        ddlFieldForce.DataBind();

    //        ddlSF.DataTextField = "des_color";
    //        ddlSF.DataValueField = "sf_code";
    //        ddlSF.DataSource = dsSalesForce;
    //        ddlSF.DataBind();

    //    }
    //    FillColor();

    //}

    protected void ddlFFType_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblFF.Text = "Field Force";
        FillManagers();
        FillColor();
    }

    private void FillColor()
    {
        int j = 0;


        foreach (ListItem ColorItems in ddlSF.Items)
        {


            string bcolor = "#" + ColorItems.Text;
            ddlFieldForce.Items[j].Attributes.Add("style", "background-color:" + bcolor);

            j = j + 1;

        }
    }
    protected void BindGridd()
    {

        LeaveSetup sf = new LeaveSetup();

        DataSet ff = new DataSet();

        //ff = sf.sp_UserList_leave_Entitlement(div_code, ddlFieldForce.SelectedValue);

        ff = sf.sp_UserList_leave_Entitlement_New(div_code, ddlFieldForce.SelectedValue);



        if (ff.Tables.Count > 0)
        {
            if (ff.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < dsDoctor.Tables[0].Rows.Count; i++)
                {
                    string Leave_SName = dsDoctor.Tables[0].Rows[i]["Leave_SName"].ToString();
                    ff.Tables[0].Columns.Add(new DataColumn(Leave_SName + "count"));
                }

                grdLeave.DataSource = ff;
                grdLeave.DataBind();

                //DataList1.DataSource = ff;
                //DataList1.DataBind();


            }
        }


        foreach (GridViewRow item in grdLeave.Rows)
        {
            string scode = string.Empty;
            Label hd = (Label)item.FindControl("labelsf_code");
            scode = hd.Text;

            for (int i = 0; i < dsDoctor.Tables[0].Rows.Count; i++)
            {
                string Leave_SName = dsDoctor.Tables[0].Rows[i]["Leave_SName"].ToString();
                string Leave_code = dsDoctor.Tables[0].Rows[i]["Leave_code"].ToString();

                TextBox day = item.FindControl("count" + (i + 1)) as TextBox;
                HiddenField hidd = item.FindControl("hidd" + (i + 1)) as HiddenField;
                Label bal = item.FindControl("bal" + (i + 1)) as Label;

                dsdoc = objSample.get_Leave_days(scode, div_code, Convert.ToInt16(ddlFYear.SelectedValue), Leave_code);
                if (dsdoc.Tables[0].Rows.Count > 0)
                {
                    day.Text = dsdoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                    hidd.Value = dsdoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                    bal.Text = dsdoc.Tables[0].Rows[0]["Leave_Balance_Days"].ToString();
                }
            }

        }



        //foreach (GridViewRow item in grdLeave.Rows)
        //{
        //    string scode = string.Empty;
        //    Label hd = (Label)item.FindControl("labelsf_code");
        //    scode = hd.Text;
        //    TextBox clday = item.FindControl("clcount") as TextBox;
        //    TextBox plday = item.FindControl("plcount") as TextBox;
        //    TextBox slday = item.FindControl("slcount") as TextBox;
        //    TextBox lopday = item.FindControl("lopcount") as TextBox;
        //    TextBox tlday = item.FindControl("tlcount") as TextBox;

        //    HiddenField hiddCL = item.FindControl("hiddCL") as HiddenField;
        //    HiddenField hiddPL = item.FindControl("hiddPL") as HiddenField;
        //    HiddenField hiddSL = item.FindControl("hiddSL") as HiddenField;
        //    HiddenField hiddLOP = item.FindControl("hiddLOP") as HiddenField;
        //    HiddenField hiddTL = item.FindControl("hiddTL") as HiddenField;

        //    Label clbal = item.FindControl("clbal") as Label;
        //    Label plbal = item.FindControl("plbal") as Label;
        //    Label slbal = item.FindControl("slbal") as Label;
        //    Label lopbal = item.FindControl("lopbal") as Label;
        //    Label tlbal = item.FindControl("tlbal") as Label;


        //    dsdoc = objSample.get_cl_days(scode, div_code, Convert.ToInt16(ddlFYear.SelectedValue));
        //    if (dsdoc.Tables[0].Rows.Count > 0)
        //    {
        //        clday.Text = dsdoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
        //        hiddCL.Value = dsdoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
        //        clbal.Text = dsdoc.Tables[0].Rows[0]["Leave_Balance_Days"].ToString();

        //    }
        //    dsdoc = objSample.get_pl_days(scode, div_code, Convert.ToInt16(ddlFYear.SelectedValue));
        //    if (dsdoc.Tables[0].Rows.Count > 0)
        //    {

        //        plday.Text = dsdoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
        //        hiddPL.Value = dsdoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

        //        plbal.Text = dsdoc.Tables[0].Rows[0]["Leave_Balance_Days"].ToString();
        //    }
        //    dsdoc = objSample.get_sl_days(scode, div_code, Convert.ToInt16(ddlFYear.SelectedValue));
        //    if (dsdoc.Tables[0].Rows.Count > 0)
        //    {

        //        slday.Text = dsdoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
        //        hiddSL.Value = dsdoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
        //        slbal.Text = dsdoc.Tables[0].Rows[0]["Leave_Balance_Days"].ToString();
        //    }
        //    dsdoc = objSample.get_lop_days(scode, div_code, Convert.ToInt16(ddlFYear.SelectedValue));
        //    if (dsdoc.Tables[0].Rows.Count > 0)
        //    {

        //        lopday.Text = dsdoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
        //        hiddLOP.Value = dsdoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
        //        lopbal.Text = dsdoc.Tables[0].Rows[0]["Leave_Balance_Days"].ToString();
        //    }

        //    dsdoc = objSample.get_tl_days(scode, div_code, Convert.ToInt16(ddlFYear.SelectedValue));
        //    if (dsdoc.Tables[0].Rows.Count > 0)
        //    {

        //        tlday.Text = dsdoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
        //        hiddTL.Value = dsdoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
        //        tlbal.Text = dsdoc.Tables[0].Rows[0]["Leave_Balance_Days"].ToString();
        //    }
        //}
    }

    protected void btnGo_Click(object sender, EventArgs e)
    {

        LeaveSetup sf = new LeaveSetup();
        DataSet dsTP3 = sf.Get_Leave_Status(div_code);


        if (dsTP3.Tables[0].Rows.Count > 0)
        {

            BindGridd();
            string sURL = string.Empty;
            submit1.Visible = true;

        }
        else
        {

            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Balancing System Setup Not Enabled !');", true);
        }


        //string sURL = string.Empty;
        //BindGridd();
        //submit1.Visible = true;

    }

    protected void submit1_Click(object sender, EventArgs e)
    {

        string sfname = string.Empty;
        string type = string.Empty;
        string code = string.Empty;

        string sf_emp_id = string.Empty;
        string strQry = string.Empty;
        int sl_no = -1;
        bool err = false;
        double Value_Check;

        foreach (GridViewRow item in this.grdLeave.Rows)
        {
            sfname = (item.FindControl("feildforcename") as Label).Text;
            code = (item.FindControl("labelsf_code") as Label).Text;
            sf_emp_id = (item.FindControl("lblsf_emp_id") as Label).Text;

            for (int i = 0; i < dsDoctor.Tables[0].Rows.Count; i++)
            {
                string Leave_SName = dsDoctor.Tables[0].Rows[i]["Leave_SName"].ToString();

                TextBox day = item.FindControl("count" + (i + 1)) as TextBox;
                HiddenField hidd = item.FindControl("hidd" + (i + 1)) as HiddenField;
                Label bal = item.FindControl("bal" + (i + 1)) as Label;

                if (hidd.Value == "")
                {
                    hidd.Value = "0";
                }
                if (day.Text == "")
                {
                    day.Text = "0";
                }
                if (bal.Text == "")
                {
                    bal.Text = "0";
                }
                day.BackColor = System.Drawing.Color.White;

                if (day.Text.Length > 0)
                {

                    Value_Check = Convert.ToDouble(hidd.Value) - Convert.ToDouble(bal.Text);

                    if ((Convert.ToDouble(day.Text) < Value_Check) && (hidd.Value != day.Text) && (hidd.Value != bal.Text))
                    {
                        string msg = "Not able to Update " + Leave_SName;
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "SuccessMsg", "alert('" + msg + "');", true);
                        day.Focus();
                        day.BackColor = System.Drawing.Color.Orchid;
                        err = true;
                        break;

                    }
                }
            }
        }

        if (err == false)
        {

            foreach (GridViewRow item in this.grdLeave.Rows)
            {
                string output = "0";
                sfname = (item.FindControl("feildforcename") as Label).Text;
                code = (item.FindControl("labelsf_code") as Label).Text;
                sf_emp_id = (item.FindControl("lblsf_emp_id") as Label).Text;

                DB_EReporting db = new DB_EReporting();

                //string strQry1 = "update Trans_Leave_Entitle_Head set active_flag=1 where sf_code='" + code + "' and sf_emp_id='" + sf_emp_id + "' and active_flag=0 and Trans_Year <> '" + ddlFYear.SelectedValue + "' and Division_code='" + div_code + "' ";
                //db.ExecQry(strQry1);

                strQry = "SELECT Sl_No FROM Trans_Leave_Entitle_Head where sf_code='" + code + "' and sf_emp_id='" + sf_emp_id + "' and active_flag=0 and Trans_Year='" + ddlFYear.SelectedValue + "' and Division_code='" + div_code + "' ";
                sl_no = db.Exec_Scalar(strQry);
                if (sl_no == 0)
                {
                    output = objSample.RecordHeadAdd_Leave_Entitle(code, div_code, ddlFYear.SelectedValue, sf_emp_id);
                }

                for (int i = 0; i < dsDoctor.Tables[0].Rows.Count; i++)
                {
                    string Leave_SName = dsDoctor.Tables[0].Rows[i]["Leave_SName"].ToString();
                    string Leave_Code = dsDoctor.Tables[0].Rows[i]["Leave_code"].ToString();

                    TextBox day = item.FindControl("count" + (i + 1)) as TextBox;
                    HiddenField hidd = item.FindControl("hidd" + (i + 1)) as HiddenField;
                    Label bal = item.FindControl("bal" + (i + 1)) as Label;

                    if (hidd.Value == "")
                    {
                        hidd.Value = "0";
                    }
                    if (day.Text == "")
                    {
                        day.Text = "0";
                    }
                    if (bal.Text == "")
                    {
                        bal.Text = "0";
                    }
                    if (day.Text.Length > 0)
                    {
                        //DB_EReporting db = new DB_EReporting();
                        //strQry = "SELECT Sl_No FROM Trans_Leave_Entitle_Head where sf_code='" + code + "' and sf_emp_id='" + sf_emp_id + "' and active_flag=0 and Trans_Year='" + ddlFYear.SelectedValue + "' and Division_code='" + div_code + "' ";
                        //sl_no = db.Exec_Scalar(strQry);
                        if (sl_no > 0)
                        {
                            Value_Check = Convert.ToDouble(hidd.Value) - Convert.ToDouble(bal.Text);
                            if (day.Text.Length > 0)
                            {
                                objSample.RecordDetails_Leave_Entitle_Update_New(sl_no, code, Leave_SName, day.Text, div_code, "2", Value_Check, Leave_Code);

                            }
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "SuccessMsg", "alert('Saved Sucessfully!');", true);
                        }
                        else
                        {
                            //string output = objSample.RecordHeadAdd_Leave_Entitle(code, div_code, ddlFYear.SelectedValue, sf_emp_id);
                            if (output != "0")
                            {
                                if (day.Text.Length > 0)
                                {
                                    objSample.RecordDetailsAdd_Leave_Entitle_New(output, code, Leave_SName, day.Text, div_code, Leave_Code);
                                }

                                Page.ClientScript.RegisterStartupScript(this.GetType(), "SuccessMsg", "alert('Saved Sucessfully!');", true);
                            }

                        }
                    }
                }

            }
            BindGridd();
        }
    }


    protected void grdLeave_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            GridView objGridView = (GridView)sender;
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
            //Creating a table cell object
            TableCell objtablecell = new TableCell();

            GridViewRow objgridviewrow1 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            //Creating a table cell object
            TableCell objtablecell1 = new TableCell();


            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "#", "#F1F5F8", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Field Force Name", "#F1F5F8", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "HQ", "#F1F5F8", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Designation", "#F1F5F8", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Employee Code", "#F1F5F8", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Date of Joining", "#F1F5F8", true);

            //AddMergedCells(objgridviewrow, objtablecell, 5, "Leave Balance", "#F1F5F8", true);
            //AddMergedCells(objgridviewrow1, objtablecell1, 0, "CL", "#BEC8F0", false);
            //AddMergedCells(objgridviewrow1, objtablecell1, 0, "PL", "#BEC8F0", false);
            //AddMergedCells(objgridviewrow1, objtablecell1, 0, "SL", "#BEC8F0", false);
            //AddMergedCells(objgridviewrow1, objtablecell1, 0, "LOP", "#BEC8F0", false);
            //AddMergedCells(objgridviewrow1, objtablecell1, 0, "TL", "#BEC8F0", false);
            LeaveSetup dr = new LeaveSetup();
            dsDoctor = dr.getDCR_Leave_Type(div_code);
            if (dsDoctor.Tables[0].Rows.Count > 8)
            { AddMergedCells(objgridviewrow, objtablecell, 0, 8, "leave balance", "#F1F5F8", true); }
            else
            { AddMergedCells(objgridviewrow, objtablecell, 0, dsDoctor.Tables[0].Rows.Count, "leave balance", "#F1F5F8", true); }


            for (int f = 0; f < dsDoctor.Tables[0].Rows.Count && f < 8; f++)
            {

                AddMergedCells(objgridviewrow1, objtablecell1, 0, 0, dsDoctor.Tables[0].Rows[f]["leave_sname"].ToString(), "#BEC8F0", true);
            }

            //AddMergedCells(objgridviewrow, objtablecell, 5, "Leave Eligibility", "#F1F5F8", true);
            //AddMergedCells(objgridviewrow1, objtablecell1, 0, "CL", "#BEC8F0", false);
            //AddMergedCells(objgridviewrow1, objtablecell1, 0, "PL", "#BEC8F0", false);
            //AddMergedCells(objgridviewrow1, objtablecell1, 0, "SL", "#BEC8F0", false);
            //AddMergedCells(objgridviewrow1, objtablecell1, 0, "LOP", "#BEC8F0", false);
            //AddMergedCells(objgridviewrow1, objtablecell1, 0, "TL", "#BEC8F0", false);
            if (dsDoctor.Tables[0].Rows.Count > 8)
            {
                AddMergedCells(objgridviewrow, objtablecell, 0, 8, "leave eligibility", "#F1F5F8", true);
            }
            else
            {
                AddMergedCells(objgridviewrow, objtablecell, 0, dsDoctor.Tables[0].Rows.Count, "leave eligibility", "#F1F5F8", true);
            }

            for (int f = 0; f < dsDoctor.Tables[0].Rows.Count && f < 8; f++)
            {

                AddMergedCells(objgridviewrow1, objtablecell1, 0, 0, dsDoctor.Tables[0].Rows[f]["leave_sname"].ToString(), "#BEC8F0", true);
            }

            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);
            objGridView.Controls[0].Controls.AddAt(1, objgridviewrow1);
        }
    }

    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int rowSpan, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        objtablecell.ColumnSpan = colspan;
        //if ((colspan == 0) && bRowspan)
        //{
        //    objtablecell.RowSpan = 2;
        //}
        objtablecell.RowSpan = rowSpan;
        objtablecell.Style.Add("background-color", backcolor);
        objtablecell.Style.Add("color", "#636d73");
        objtablecell.Style.Add("font-weight", "401");
        //objtablecell.Style.Add("BorderWidth", "1px");
        // objtablecell.Style.Add("BorderStyle", "solid");
        // objtablecell.Style.Add("BorderColor", "Black");

        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objtablecell.Wrap = false;
        objgridviewrow.Cells.Add(objtablecell);
    }




    protected void grdLeave_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int iInx = e.Row.RowIndex;
            int colcount1 = 7 + dsDoctor.Tables[0].Rows.Count;
            int colcount2 = 15 + dsDoctor.Tables[0].Rows.Count;

            for (int i = colcount1; i <= 14; i++)
            {
                e.Row.Cells[i].Visible = false;
            }
            for (int i = colcount2; i <= 22; i++)
            {
                e.Row.Cells[i].Visible = false;
            }
        }
    }
}





