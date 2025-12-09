using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data;
using System.Collections;
using System.Configuration;
using Bus_EReport;
using System.Data.SqlClient;
using System.Web.Script.Services;
using System.Web.Services;
using DBase_EReport;

public partial class MasterFiles_DoctorBusinessEdit : System.Web.UI.Page
{
    DataSet dsdoctor = null;
    DataSet dsfieldforce = null;
    DataSet dsevent = null;
    DataSet dsvalues = null;
    string divcode = string.Empty;
    string sf_code = string.Empty;
    DataTable dt = new DataTable();
    DataRow dr;
    DB_EReporting db = new DB_EReporting();
    DataSet dscomdata = null;
    string str1 = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        
        divcode = Session["div_code"].ToString();
        sf_code = Session["sf_code"].ToString();
         
        if (!Page.IsPostBack)
        {
            Session["Data"] = null;
            GetMyMonthList();
            bind_year_ddl();
            FillManagers();
             
            if (Session["sf_type"].ToString() == "2")
            {
                divcode = Session["div_code"].ToString();
                sf_code = Session["sf_code"].ToString();
                UserControl_MGR_Menu c1 =
               (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;
                //FillMRManagers1();

                // FillColor();
                //BindDate();
            }
            else if (Session["sf_type"].ToString() == "1")
            {
                divcode = Session["div_code"].ToString();
                sf_code = Session["sf_code"].ToString();
                UserControl_MR_Menu c1 =
               (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;
                SalesForce sf = new SalesForce();
                //dsSf = sf.getReportingTo(sf_code);
                //if (dsSf.Tables[0].Rows.Count > 0)
                //{
                //    sf_code = dsSf.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                //}

                //if (!Page.IsPostBack)
                //{
                //    FillMRManagers();
                //}
                //ddlFieldForce.SelectedValue = Session["sf_code"].ToString();
                //ddlFieldForce.Enabled = false;
                //// FillColor();
                //BindDate();
            }
            else if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
            {
                divcode = Session["div_code"].ToString();
                sf_code = Session["sf_code"].ToString();
                if (divcode.Contains(','))
                {
                    divcode = divcode.Remove(divcode.Length - 1);
                }
                UserControl_MenuUserControl c1 =
               (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(c1);
                //loadfieldforce();
                //loadfieldforce();
                //loadevent();
                //GetMyMonthList();
                //bind_year_ddl();
                //this.BindGrid();
                //c1.Title = Page.Title;
                //c1.FindControl("btnBack").Visible = false;
                //FillManagers();

                //FillColor();
                //BindDate();
            }

           
          

        }
        else
        {
            if (Session["sf_type"].ToString() == "2")
            {
                divcode = Session["div_code"].ToString();
                sf_code = Session["sf_code"].ToString();
                UserControl_MGR_Menu c1 =
               (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;

            }
            else if (Session["sf_type"].ToString() == "1")
            {
                divcode = Session["div_code"].ToString();
                UserControl_MR_Menu c1 =
               (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;

            }
            else if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
            {
                divcode = Session["div_code"].ToString();
                sf_code = Session["sf_code"].ToString();
                if (divcode.Contains(','))
                {
                    divcode = divcode.Remove(divcode.Length - 1);
                }
                UserControl_MenuUserControl c1 =
               (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(c1);
            }
           
        }
       

    }
     
    private void GetMyMonthList()
    {
        DateTime month = Convert.ToDateTime("1/1/2012");
        for (int i = 0; i < 12; i++)
        {
            DateTime nextMonth = month.AddMonths(i);
            ListItem list = new ListItem();
            list.Text = nextMonth.ToString("MMMM");
            list.Value = nextMonth.Month.ToString();
            ddlmon.Items.Add(list);
        }
        ddlmon.Items.Insert(0, new ListItem("  Select Month  ", "0"));
    }

    private void bind_year_ddl()
    {
        //int year = (System.DateTime.Now.Year);
        //for (int intCount = 2022; intCount <= year + 2; intCount++)
        //{
        //    ddlyr.Items.Add(intCount.ToString());
        //}
        //ddlyr.Items.Insert(0, new ListItem("  Select Year  ", "0"));
        try
        {
            TourPlan tp = new TourPlan();
            DataSet dsYear = tp.Get_TP_Edit_Year(divcode); // Get the Year for the Division
            //ddlFYear.Items.Insert(0, new ListItem("---Select---", "-1"));
            if (dsYear.Tables[0].Rows.Count > 0)
            {
                for (int k = Convert.ToInt16(dsYear.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
                {
                    int Year = k + 1;
                    string F_Year = k + "-" + Year;

                    ddlyr.Items.Add(k.ToString());

                }
            }
            string CurYear = DateTime.Now.Year.ToString() + "-" + (Convert.ToInt32(DateTime.Now.Year.ToString()) + 1);

            //ddlyr.Items.FindByText(DateTime.Now.Year.ToString()).Selected = true;
            //ddlmon.SelectedValue = DateTime.Now.Month.ToString();
            ddlyr.Items.Insert(0, new ListItem("  Select Year  ", "0"));
        }
        catch (Exception ex)
        {
            //ErrorLog err = new ErrorLog();
            // iErrReturn = err.LogError(Convert.ToInt32(div_code), ex.Message.ToString().Trim(), "Sec Sales Entry", "FillYear()");
            //ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Unknown error exists. Please contact customer care for support');</script>");
        }
    }
 
    
    private void FillManagers()
    {
        DataSet dsFld = null;
        str1 = "";
        string div = divcode.ToString() + ",";
        str1 = "select '' Sf_Code,'---Select Fieldforce---' sf_desig_hq union select sf_code,sf_desig_hq from fn_Sf_Det('" + div + "', '"+ sf_code + "') where sf_type in (2) and Sf_Code not in ('admin')";
        dsFld = db.Exec_DataSet(str1);
        ddlmgr.DataValueField = "Sf_Code";
        ddlmgr.DataTextField = "sf_desig_hq";
        ddlmgr.DataSource = dsFld;
        ddlmgr.DataBind();
    }
    protected void ddlmgr_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        ddlfld.DataSource = null;
        ddlfld.DataBind();
        DataSet dsFld = null;
        str1 = "";
        string div = divcode.ToString() + ",";
        str1 = "select '' Sf_Code,'---Select Fieldforce---' sf_desig_hq union select sf_code,sf_desig_hq from fn_Sf_Det('" + div + "', '" + ddlmgr.SelectedValue + "') where sf_type in (1,2)";
        dsFld = db.Exec_DataSet(str1);
        ddlfld.DataValueField = "Sf_Code";
        ddlfld.DataTextField = "sf_desig_hq";
        ddlfld.DataSource = dsFld;
        ddlfld.DataBind();
    }
    protected void Btngo_One_Click(object sender, EventArgs e)
    {
        FillGrd();
    }
    private void FillGrd()
    {
        lbldisp.Text = "";
        lbldisp.Visible = false;
        btnedit.Visible = false;
        gvDoctor.DataSource = null;
        gvDoctor.DataBind();

        string divstr = divcode.ToString() + ",";
        string strqry = "Select th.Head_Sl_No,fn.Sf_Code,fn.Sf_Name,fn.Sf_Designation_Short_Name,fn.Sf_HQ,left(DATENAME(MONTH, DATEADD(MONTH, 0, cast((cast(Trans_Month as varchar) + '/05/' + cast(Trans_Year as varchar)) as date))), 3) + ' - ' + cast(Trans_Year as varchar) Dt, case th.flag when 1 then 'Submitted' when 2 then 'Approved' end Status  from fn_Sf_Det('" + divstr + "','" + ddlfld.SelectedValue + "') fn join Trans_DCR_BusinessEntry th on fn.sf_code=th.sf_code and th.flag in (1) and th.Trans_Month='" + ddlmon.SelectedValue+ "' and th.Trans_Year='" + ddlyr.SelectedValue + "' order by Trans_Year,Trans_Month,fn.Sf_Name";
        dscomdata = db.Exec_DataSet(strqry);

        if (dscomdata.Tables[0].Rows.Count > 0)
        {
            gvDoctor.DataSource = dscomdata;
            gvDoctor.DataBind();
            btnedit.Visible = true;
        }
        else {
            lbldisp.Text = "No Record's found";
            lbldisp.Visible = true;
        }


    }
    
    #region gvDoctor_RowDataBound
    protected void gvDoctor_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblstus = (Label)e.Row.FindControl("lblstus");
            CheckBox chkid = (CheckBox)e.Row.FindControl("idchk");
            if (lblstus.Text== "Approval Pending")
            {
                chkid.Visible = false;
            }
        }

    }
    #endregion
    protected void Btn_Delete(object sender, EventArgs e)
    {
        string strqry = "";
        foreach (GridViewRow gridrow in gvDoctor.Rows)
        {
            
            HiddenField hTrans_sl_No = (HiddenField)gridrow.Cells[0].FindControl("hTrans_sl_No");
            CheckBox chkid = (CheckBox)gridrow.Cells[3].FindControl("idchk");
            if(chkid.Checked==true)
            {
                strqry = "Update Trans_DCR_BusinessEntry set Flag=0,Edit_Date=getdate() where Head_Sl_No='" + hTrans_sl_No.Value + "' ";
                int retv = db.ExecQry(strqry);
            }
        }
        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Back To Fieldforce Successfully');window.location='DoctorBusinessEdit.aspx';</script>");

    }
}