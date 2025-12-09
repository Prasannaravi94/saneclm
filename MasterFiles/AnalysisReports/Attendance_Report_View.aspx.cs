using System;
using System.Web.UI.HtmlControls;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Windows;
using System.IO;
using System.Data;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.xml.simpleparser;
using iTextSharp.text.xml;
using iTextSharp.text.io;
using Bus_EReport;
using DBase_EReport;
using System.Net;
using System.Data.SqlClient;

public partial class MasterFiles_AnalysisReports_Attendance_Report_View : System.Web.UI.Page
{
    string sf_code = string.Empty;
    string FMonth = string.Empty;
    string FYear = string.Empty;
    string TMonth = string.Empty;
    string TYear = string.Empty;
    string div_code = string.Empty;
    string strFieledForceName = string.Empty;
    DataSet dsDet = new DataSet();
    string sDate = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {

            div_code = Session["div_code"].ToString();
            sf_code = Request.QueryString["sf_code"].ToString();
            FMonth = Request.QueryString["FMonth"].ToString();
            FYear = Request.QueryString["Fyear"].ToString();
            sDate = FMonth + "-01-" + FYear;
            strFieledForceName = Request.QueryString["sf_name"].ToString();
            SalesForce sf = new SalesForce();
            string strFrmMonth = sf.getMonthName(FMonth);
            //string strToMonth = sf.getMonthName(TMonth);
            lblHead.Text = "Attendance Report for the Month of " + strFrmMonth + " " + FYear;

            dsDet = sf.GetMr_Det(div_code, sf_code);
            if (dsDet.Tables[0].Rows.Count > 0)
            {
                LblForceName.Text = " " + strFieledForceName;

                lblDesig.Text = " " + dsDet.Tables[0].Rows[0].ItemArray.GetValue(2).ToString();
                lblHQ.Text = " " + dsDet.Tables[0].Rows[0].ItemArray.GetValue(1).ToString();
                //lblEmp.Text = " " + dsDet.Tables[0].Rows[0].ItemArray.GetValue(3).ToString();
                //lblSt.Text = " " + dsDet.Tables[0].Rows[0].ItemArray.GetValue(5).ToString();
                //lblDiv.Text = " " + dsDet.Tables[0].Rows[0].ItemArray.GetValue(4).ToString();


            }
           
            FillList();
        }

    }
    private void FillList()
    {
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        string sProc_Name = "";

        sProc_Name = "Attenadance_Report";

        //string sqry = "EXEC visit_fixation_Cat " + Convert.ToInt32(div_code) + ",'" + ddlFieldForce.SelectedValue.ToString() + "',"+dtMnYr+"";
        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@div_code", div_code);
        cmd.Parameters.AddWithValue("@sf_code", sf_code);
        cmd.Parameters.AddWithValue("@cMnth", FMonth);
        cmd.Parameters.AddWithValue("@cYrs", FYear);
        cmd.CommandTimeout = 600;
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        dsts.Tables[0].Columns.RemoveAt(0);
        //dsts.Tables[0].Columns.RemoveAt(1);
        //dsts.Tables[0].Columns.RemoveAt(2);
        //dsts.Tables[0].Columns.RemoveAt(3);
        GrdAttenadance.DataSource = dsts;
        GrdAttenadance.DataBind();

    }

       
}