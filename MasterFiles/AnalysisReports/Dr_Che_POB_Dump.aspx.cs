using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Data.SqlClient;
using System.IO;
using System.Drawing.Imaging;

public partial class MasterFiles_AnalysisReports_Mgr_Coverage : System.Web.UI.Page
{
    DataSet dsSalesForce = null;
    DataSet dsDivision = null;
    DataSet dsdiv = null;
    DataSet dsSf = null;
    DataTable dt = new DataTable();
    string div_code = string.Empty;
    string sf_code = string.Empty;
    string sf_type = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        sf_type = Session["sf_type"].ToString();
        sf_code = Session["sf_code"].ToString();
        
        if (!Page.IsPostBack)
        {
            if (Session["sf_type"].ToString() == "1")
            {
                UserControl_MR_Menu c1 =
                    (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.FindControl("btnBack").Visible = false;
                c1.Title = this.Page.Title;
                SalesForce sf = new SalesForce();
                dsSf = sf.getReportingTo(sf_code);
                if (dsSf.Tables[0].Rows.Count > 0)
                {
                    sf_code = dsSf.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                }
                FillMR();
                ddlFieldForce.SelectedValue = Session["sf_code"].ToString();
                ddlFieldForce.Enabled = false;
                BindDate();
            }
            else if (Session["sf_type"].ToString() == "2")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MGR_Menu c1 =
               (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;

                FillColor();
                FillMR();
                BindDate();
            }
            else if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
            {
                //div_code = Session["div_code"].ToString();
                //if (div_code.Contains(','))
                //{
                //    div_code = div_code.Remove(div_code.Length - 1);
                //}
                UserControl_MenuUserControl c1 =
               (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(c1);
                //c1.Title = Page.Title;
                //c1.FindControl("btnBack").Visible = false;

                FillColor();
                FillManagers();
                BindDate();
            }

            Session["GetCmdArgChar"] = "All";
            ddlmode.SelectedValue = "1";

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
                c1.FindControl("btnBack").Visible = false;

            }
            else if (Session["sf_type"].ToString() == "2")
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
                //div_code = Session["division_code"].ToString();
                //if (div_code.Contains(','))
                //{
                //    div_code = div_code.Remove(div_code.Length - 1);
                //}
                UserControl_MenuUserControl c1 =
               (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(c1);
                //c1.Title = Page.Title;
                //c1.FindControl("btnBack").Visible = false;

            }
        }

        FillColor();
    }
    private void FillMRManagers()
    {
        SalesForce sf = new SalesForce();
        dsSalesForce = sf.UserList_Hierarchy(div_code, "admin");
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
    
    private void FillMR()
    {
        SalesForce sf = new SalesForce();
        DataSet dsmgrsf = new DataSet();
        DataSet DsAudit = sf.SF_Hierarchy(div_code, sf_code);
        if (DsAudit.Tables[0].Rows.Count > 0 || Session["sf_type"].ToString() == "1")
        {
            dsSalesForce = sf.SalesForceListMgrGet(div_code, sf_code);
            if (dsSalesForce.Tables[0].Rows.Count > 0)
            {
                ddlFieldForce.DataTextField = "sf_name";
                ddlFieldForce.DataValueField = "sf_code";
                ddlFieldForce.DataSource = dsSalesForce;
                ddlFieldForce.DataBind();

                ddlSF.DataTextField = "Desig_Color";
                ddlSF.DataValueField = "sf_code";
                ddlSF.DataSource = dsSalesForce;
                ddlSF.DataBind();
            }
        }
        else
        {
            // Fetch Managers Audit Team
            DataTable dt = sf.getAuditManagerTeam(div_code, sf_code, 0);
            dsmgrsf.Tables.Add(dt);
            dsSalesForce = dsmgrsf;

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
        FillColor();
    }
    private void FillMRManagers1()
    {
        SalesForce sf = new SalesForce();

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

    private void FillManagers()
    {
        SalesForce sf = new SalesForce();
        dsSalesForce = sf.Hirarchy_UserList_All(div_code, "admin");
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
    private void BindDate()
    {
        TourPlan tp = new TourPlan();
        DataSet dsTP = new DataSet();

        dsTP = tp.Get_TP_Edit_Year(div_code);
        if (dsTP.Tables[0].Rows.Count > 0)
        {
            for (int k = Convert.ToInt16(dsTP.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
            {
                ddlFrmYear.Items.Add(k.ToString());
            }

            ddlFrmYear.Text = DateTime.Now.Year.ToString();

            ddlFrmMonth.SelectedValue = DateTime.Now.Month.ToString();
        }
    }
    //protected void btnSubmit_Click(object sender, EventArgs e)
    //{
    //    string sURL = "";

    //    sURL = "rptMgr_Coverage.aspx?sf_code=" + ddlFieldForce.SelectedValue.ToString() +
    //           "&Frm_year=" + ddlFrmYear.SelectedValue.ToString() + " &Frm_Month=" + ddlFrmMonth.SelectedValue.ToString() +
    //           "&To_year=" + ddlToYear.SelectedValue.ToString() + " &To_Month=" + ddlToMonth.SelectedValue.ToString() +
    //           "&sf_name=" + ddlFieldForce.SelectedItem.Text.ToString() +              
    //           "&div_Code=" + div_code + "";

    //    string newWin = "window.open('" + sURL + "',null,'resizable=yes,toolbar=no,scrollbars=yes,menubar=no,status=no,width=500,height=600,left=0,top=0');";
    //    ClientScript.RegisterStartupScript(this.GetType(), "pop", newWin, true);
    //}
    protected void btnClear_Click(object sender, EventArgs e)
    {

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        int cmonth = Convert.ToInt32(ddlFrmMonth.SelectedValue);
        int cyear = Convert.ToInt32(ddlFrmYear.SelectedValue);

        int iMn = 0, iYr = 0;
        DataTable dtMnYr = new DataTable();
        dtMnYr.Columns.Add("INX", typeof(int)).AutoIncrement = true;
        dtMnYr.Columns.Add("MNTH", typeof(int));
        dtMnYr.Columns.Add("YR", typeof(int));

        iMn = cmonth; iYr = cyear;

        dtMnYr.Rows.Add(null, iMn, iYr);
        var check="0";
        if(chkDetail.Checked)
        {
            check = "0";
        }
        else
        {
            check = "1";
        }
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        SqlCommand cmd = new SqlCommand("DR_Chem_POB_Dump_New_Mgr", con);
        //SqlCommand cmd = new SqlCommand("DR_Chem_POB_Dump_New", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", div_code);
        cmd.Parameters.AddWithValue("@Msf_code", ddlFieldForce.SelectedValue);
        cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);
        cmd.Parameters.AddWithValue("@vacant", check);
        cmd.Parameters.AddWithValue("@mode", ddlmode.SelectedValue);
        

        cmd.CommandTimeout = 8000;
        SqlDataAdapter da = new SqlDataAdapter(cmd);

        DataSet ds = new DataSet();
        SalesForce sf = new SalesForce();
        da.Fill(ds);
        ds.Tables[0].Columns.Remove("clr");
        ds.Tables[0].Columns.Remove("sf_code");
        ds.Tables[0].Columns.Remove("sf_code1");
        ds.Tables[0].Columns.Remove("listeddrcode");
        ds.Tables[0].Columns.Remove("sno");
        if (ddlmode.SelectedValue == "2")
            ds.Tables[0].Columns.Remove("Saneforce_Code");
        

        dt = ds.Tables[0];
        con.Close();

        //ClosedXML.Excel.XLWorkbook wbook = new ClosedXML.Excel.XLWorkbook();
        //var ws = wbook.Worksheets.Add(dt, "Dr_Che_POB");
        //ws.Row(1).InsertRowsAbove(1);
        //ws.Cell(1, 1).Value = "Dr_Che_POB Dump (  " + ddlFieldForce.SelectedItem.Text.Trim() + " )";
        //ws.Cell(1, 1).Style.Font.Bold = true;
        //ws.Cell(1, 1).Style.Font.FontSize = 15;
        ////  ws.Cell(1, 1).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightPink;
        //ws.Row(1).Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
        //ws.Range("A1:U1").Row(1).Merge();
        //// Prepare the response
        //HttpResponse httpResponse = Response;
        //httpResponse.Clear();
        //httpResponse.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        ////Provide you file name here
        //httpResponse.AddHeader("content-disposition", "attachment;filename=\"POB_Dump.xlsx\"");

        //// Flush the workbook to the Response.OutputStream
        //using (MemoryStream memoryStream = new MemoryStream())
        //{
        //    wbook.SaveAs(memoryStream);
        //    memoryStream.WriteTo(httpResponse.OutputStream);
        //    memoryStream.Close();
        //}

        //httpResponse.End();
        //string attachment = "attachment; filename=POB_Dump.xls";
        //Response.Charset = "";
        //Response.Clear();
        //Response.ClearContent();
        //Response.AddHeader("content-disposition", attachment);
        //Response.ContentType = "application/vnd.ms-excel";
        //Response.ContentType = "application/text";
        //string tab = "";
        //Response.Write("<table width = '100%' border='1'>");
        //Response.Write("<tr>");
        //foreach (DataColumn dc in dt.Columns)
        //{
        //    Response.Write("<th style='background-color:lightblue'>");
        //    Response.Write(tab + dc.ColumnName);
        //    Response.Write("</th>");
        //    tab = "\t";
        //}
        //Response.Write("\n");
        //Response.Write("</tr>");
        //int i;
        //foreach (DataRow dr in dt.Rows)
        //{
        //    tab = "";
        //    Response.Write("<tr>");
        //    for (i = 0; i < dt.Columns.Count; i++)
        //    {
        //        Response.Write("<td>");
        //        Response.Write(tab + dr[i].ToString());
        //        Response.Write("</td>");
        //        tab = "\t";
        //    }
        //    Response.Write("</tr>");
        //}

        //Response.Buffer = true;
        //Response.Flush();
        //Response.End();

        Response.ClearContent();
        Response.Buffer = true;
        Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "POB_Dump.xls"));
        Response.ContentType = "application/ms-excel";
        //DataTable dt = BindDatatable();
        string str = string.Empty;
        foreach (DataColumn dtcol in dt.Columns)
        {

            Response.Write(str + dtcol.ColumnName);
            str = "\t";
        }
        Response.Write("\n");
        foreach (DataRow dr in dt.Rows)
        {
            str = "";
            for (int j = 0; j < dt.Columns.Count; j++)
            {
                Response.Write(str + Convert.ToString(dr[j]).Replace("\n", " "));
                str = "\t";
            }
            Response.Write("\n");
        }
        Response.End();


    }
}