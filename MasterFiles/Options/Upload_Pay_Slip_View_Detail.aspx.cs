using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Data.OleDb;
using System.Data.Sql;
using System.Data.SqlClient;
using System.IO;
using System.Configuration;
using System.Data.Common;
using System.Collections;
using System.Text;
using System.Globalization;

public partial class MasterFiles_Options_Upload_Pay_Slip_View_Detail : System.Web.UI.Page
{
    string dspstr = string.Empty;
    string div_code = string.Empty;
    DataSet dsSalesForce = new DataSet();
    bool errupl = true;
    string sfall = string.Empty;
    string pfld = string.Empty;

    public string pdaywrk = string.Empty;
    public string pholiday = string.Empty;
    public string pernleave = string.Empty;
    public string psickleave = string.Empty;
    public string pclleave = string.Empty;

    public string pfldnm = string.Empty;
    public string pempid = string.Empty;
    public string pmon = string.Empty;
    public string pmonstr = string.Empty;
    public string pyr = string.Empty;
    public string sfName = string.Empty;
    public string pbasic = string.Empty;
    public string ppf = string.Empty;
    public string pvda = string.Empty;
    public string ppt = string.Empty;
    public string phra = string.Empty;
    public string pesi = string.Empty;
    public string psppay = string.Empty;
    public string padv1 = string.Empty;
    public string pgrossearnings = string.Empty;
    public string pdet = string.Empty;
    public string pnet = string.Empty;
    public string padv2 = string.Empty;
    public string ptravl = string.Empty;
    public string ppost = string.Empty;
    public string prew = string.Empty;
    public string pbonus = string.Empty;
    public string parrearsalary = string.Empty;
    public string parrearexp = string.Empty;
    public string pcoinadjust = string.Empty;
    public string pgrandtot = string.Empty;
    SqlCommand cmd1;
    string str1 = "";
     
    SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
    DataSet ds;
    DataTable Dt;
    protected void Page_Load(object sender, EventArgs e)
    {
        sfall = Session["sf_code"].ToString();
        div_code = Session["div_code"].ToString();
        pfld = Request.QueryString["fld"];
        pmon = Request.QueryString["mon"];
        pyr = Request.QueryString["yr"];

        DateTimeFormatInfo mfi = new DateTimeFormatInfo();
        pmonstr = mfi.GetMonthName(Convert.ToInt32(pmon)).ToString();
        //pmonstr = pmonstr.Substring(0, 3);
 
        if (!Page.IsPostBack)
        {
            conn.Open();
            str1 = "Select Sf_Name,Sf_HQ,sf_emp_id From Mas_Salesforce where Sf_Code='" + pfld + "'  ";
            cmd1 = new SqlCommand(str1, conn);
            //Response.Write(str1);
            DataTable tbl1 = new DataTable();
            DataSet ds1 = new DataSet();
            tbl1.Load(cmd1.ExecuteReader());
            ds1.Clear();
            ds1.Tables.Add(tbl1);
            conn.Close();
            if (ds1.Tables[0].Rows.Count > 0)
            {
                pfldnm = ds1.Tables[0].Rows[0]["Sf_Name"].ToString() +" - " + ds1.Tables[0].Rows[0]["Sf_HQ"].ToString();
                pempid = ds1.Tables[0].Rows[0]["sf_emp_id"].ToString();
            }

            conn.Open();
            str1 = "Select * From Mas_Pay_Slip where Sf_Code='"+ pfld + "' and Trans_Month='"+ pmon + "' and Trans_Year='"+ pyr + "' and Pay_Active_Flag=0";
            cmd1 = new SqlCommand(str1, conn);
            //Response.Write(str1);
            tbl1 = new DataTable();
            ds1 = new DataSet();
            tbl1.Load(cmd1.ExecuteReader());
            ds1.Clear();
            ds1.Tables.Add(tbl1);
            conn.Close();
            if (ds1.Tables[0].Rows.Count > 0)
            {

                pdaywrk = ds1.Tables[0].Rows[0]["Days_Worked"].ToString();
                if (pdaywrk == "") { pdaywrk = "0"; }
                pdaywrk = Convert.ToDouble(pdaywrk.ToString()).ToString("N", CultureInfo.InvariantCulture);

                pholiday = ds1.Tables[0].Rows[0]["Holiday"].ToString();
                if (pholiday == "") { pholiday = "0"; }
                pholiday = Convert.ToDouble(pholiday.ToString()).ToString("N", CultureInfo.InvariantCulture);

                pernleave = ds1.Tables[0].Rows[0]["Earn_Leave_Enjoyed"].ToString();
                if (pernleave == "") { pernleave = "0"; }
                pernleave = Convert.ToDouble(pernleave.ToString()).ToString("N", CultureInfo.InvariantCulture);

                psickleave = ds1.Tables[0].Rows[0]["Sick_Leave_Enjoyed"].ToString();
                if (psickleave == "") { psickleave = "0"; }
                psickleave = Convert.ToDouble(psickleave.ToString()).ToString("N", CultureInfo.InvariantCulture);

                pclleave = ds1.Tables[0].Rows[0]["CL_Enjoyed"].ToString();
                if (pclleave == "") { pclleave = "0"; }
                pclleave = Convert.ToDouble(pclleave.ToString()).ToString("N", CultureInfo.InvariantCulture);


                pbasic = ds1.Tables[0].Rows[0]["Basic_Salary"].ToString();
                if (pbasic == "") { pbasic = "0"; }
                pbasic = Convert.ToDouble(pbasic.ToString()).ToString("N", CultureInfo.InvariantCulture);

                ppf = ds1.Tables[0].Rows[0]["PFND"].ToString();
                if (ppf == "") { ppf = "0"; }
                ppf = Convert.ToDouble(ppf.ToString()).ToString("N", CultureInfo.InvariantCulture);

                pvda = ds1.Tables[0].Rows[0]["VDA"].ToString();
                if (pvda == "") { pvda = "0"; }
                pvda = Convert.ToDouble(pvda.ToString()).ToString("N", CultureInfo.InvariantCulture);

                ppt = ds1.Tables[0].Rows[0]["PTAX"].ToString();
                if (ppt == "") { ppt = "0"; }
                ppt = Convert.ToDouble(ppt.ToString()).ToString("N", CultureInfo.InvariantCulture);

                phra = ds1.Tables[0].Rows[0]["HRA"].ToString();
                if (phra == "") { phra = "0"; }
                phra = Convert.ToDouble(phra.ToString()).ToString("N", CultureInfo.InvariantCulture);

                pesi = ds1.Tables[0].Rows[0]["ESI"].ToString();
                if (pesi == "") { pesi = "0"; }
                pesi = Convert.ToDouble(pesi.ToString()).ToString("N", CultureInfo.InvariantCulture);

                psppay = ds1.Tables[0].Rows[0]["SPL_PAY"].ToString();
                if (psppay == "") { psppay = "0"; }
                psppay = Convert.ToDouble(psppay.ToString()).ToString("N", CultureInfo.InvariantCulture);

                padv1 = ds1.Tables[0].Rows[0]["Advance_Paid"].ToString();
                if (padv1 == "") { padv1 = "0"; }
                padv1 = Convert.ToDouble(padv1.ToString()).ToString("N", CultureInfo.InvariantCulture);

                pgrossearnings = ds1.Tables[0].Rows[0]["Gross_Salary"].ToString();
                if (pgrossearnings == "") { pgrossearnings = "0"; }
                pgrossearnings = Convert.ToDouble(pgrossearnings.ToString()).ToString("N", CultureInfo.InvariantCulture);

                pdet = ds1.Tables[0].Rows[0]["Total_Deduction"].ToString();
                if (pdet == "") { pdet = "0"; }
                pdet = Convert.ToDouble(pdet.ToString()).ToString("N", CultureInfo.InvariantCulture);

                pnet = ds1.Tables[0].Rows[0]["NET_SALARY"].ToString();
                if (pnet == "") { pnet = "0"; }
                pnet = Convert.ToDouble(pnet.ToString()).ToString("N", CultureInfo.InvariantCulture);

                padv2 = ds1.Tables[0].Rows[0]["Advance"].ToString();
                if (padv2 == "") { padv2 = "0"; }
                padv2 = Convert.ToDouble(padv2.ToString()).ToString("N", CultureInfo.InvariantCulture);

                ptravl = ds1.Tables[0].Rows[0]["TA"].ToString();
                if (ptravl == "") { ptravl = "0"; }
                ptravl = Convert.ToDouble(ptravl.ToString()).ToString("N", CultureInfo.InvariantCulture);

                ppost = ds1.Tables[0].Rows[0]["Postage"].ToString();
                if (ppost == "") { ppost = "0"; }
                ppost = Convert.ToDouble(ppost.ToString()).ToString("N", CultureInfo.InvariantCulture);

                prew = ds1.Tables[0].Rows[0]["Reward"].ToString();
                if (prew == "") { prew = "0"; }
                prew = Convert.ToDouble(prew.ToString()).ToString("N", CultureInfo.InvariantCulture);

                pbonus = ds1.Tables[0].Rows[0]["BONUS"].ToString();
                if (pbonus == "") { pbonus = "0"; }
                pbonus = Convert.ToDouble(pbonus.ToString()).ToString("N", CultureInfo.InvariantCulture);

                parrearsalary = ds1.Tables[0].Rows[0]["ARR_SALARY"].ToString();
                if (parrearsalary == "") { parrearsalary = "0"; }
                parrearsalary = Convert.ToDouble(parrearsalary.ToString()).ToString("N", CultureInfo.InvariantCulture);

                parrearexp = ds1.Tables[0].Rows[0]["ARR_EXP"].ToString();
                if (parrearexp == "") { parrearexp = "0"; }
                parrearexp = Convert.ToDouble(parrearexp.ToString()).ToString("N", CultureInfo.InvariantCulture);

                pcoinadjust = ds1.Tables[0].Rows[0]["ROUNDED"].ToString();
                if (pcoinadjust == "") { pcoinadjust = "0"; }
                pcoinadjust = Convert.ToDouble(pcoinadjust.ToString()).ToString("N", CultureInfo.InvariantCulture);

                pgrandtot = ds1.Tables[0].Rows[0]["GRAND_PAY"].ToString();
                if (pgrandtot == "") { pgrandtot = "0"; }
                pgrandtot = Convert.ToDouble(pgrandtot.ToString()).ToString("N", CultureInfo.InvariantCulture);
            }
        }
        
    }

    
}
