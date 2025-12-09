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
using DBase_EReport;

public partial class MasterFiles_Options_Upload_SDN_GDN_View_Detail : System.Web.UI.Page
{
    string dspstr = string.Empty;
    string div_code = string.Empty;
    DataSet dsSalesForce = new DataSet();
    bool errupl = true;
    string sfall = string.Empty;
    string pfld = string.Empty;
 
    public string pfldnm = string.Empty;
    public string pempid = string.Empty;
    public string pmon = string.Empty;
    public string pmonstr = string.Empty;
    public string pyr = string.Empty;
    DB_EReporting db_ER = new DB_EReporting();

    SqlCommand cmd1;
    string str1 = "";
     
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
            str1 = "Select Sf_Name,Sf_HQ,sf_emp_id From Mas_Salesforce where Sf_Code='" + pfld + "'  ";
            DataSet ds1 = db_ER.Exec_DataSet(str1);
            if (ds1.Tables[0].Rows.Count > 0)
            {
                pfldnm = ds1.Tables[0].Rows[0]["Sf_Name"].ToString() +" - " + ds1.Tables[0].Rows[0]["Sf_HQ"].ToString();
                pempid = ds1.Tables[0].Rows[0]["sf_emp_id"].ToString();
            }

            //pyr = "2016";
            string div = div_code + ",";
            /*str1 = "Select T.Upl_Emp_Code,T.Upl_Emp_Name,convert(varchar(10),T.Upl_Date,103)Upl_Date_ddmmyyyy,T.Upl_Despatch_No,T.Upl_Product_Gift_Erp_Code,T.Upl_Product_Gift_Name,T.Upl_Product_Gift_Unit,T.Upl_Despatch_Qty" +
                ",T.Upl_Removal_From_Depot,T.Upl_No_Of_Caseses,T.Upl_LR_Enclosed, T.Created_Date,T.Upl_Date from fn_Sf_Det('" + div + "','" + pfld + "') fn join Trans_SDN_GDN_Upload_Save T on fn.Sf_Code=T.Sf_Code and Month(Upl_Date)='" + pmon + "' and Year(Upl_Date)='" + pyr + "' and T.Act_Flag=0 " +
                "join Mas_Product_Detail P on T.Upl_Product_Gift_Erp_Code = P.Sample_Erp_Code and T.Division_Code = P.Division_Code and P.Product_Active_Flag = 0" +
                " join Trans_Sample_Despatch_Head H on T.Sf_Code = H.Sf_Code and Month(Upl_Date)= H.Trans_Month and Year(Upl_Date)= H.Trans_Year and T.Division_Code = H.Division_Code join Trans_Sample_Despatch_Details D on H.Trans_sl_No = D.Trans_sl_No  and D.productc = P.Product_Code_SlNo and D.Division_Code = P.Division_Code " +
                " Union all " +
                "Select T.Upl_Emp_Code,T.Upl_Emp_Name,convert(varchar(10),T.Upl_Date,103)Upl_Date_ddmmyyyy,T.Upl_Despatch_No,T.Upl_Product_Gift_Erp_Code,T.Upl_Product_Gift_Name,T.Upl_Product_Gift_Unit,T.Upl_Despatch_Qty" +
                ",T.Upl_Removal_From_Depot,T.Upl_No_Of_Caseses,T.Upl_LR_Enclosed, T.Created_Date,T.Upl_Date From fn_Sf_Det('" + div + "','" + pfld + "') fn join Trans_SDN_GDN_Upload_Save T on fn.Sf_Code=T.Sf_Code and Month(Upl_Date)='" + pmon + "' and Year(Upl_Date)='" + pyr + "' and T.Act_Flag=0 join Trans_Input_Despatch_Head H on T.Sf_Code=H.Sf_Code and Month(Upl_Date)=H.Trans_Month and Year(Upl_Date)=H.Trans_Year and T.Division_Code=H.Division_Code join Trans_Input_Despatch_Details D on H.Trans_sl_No=D.Trans_sl_No  join Mas_Gift P on T.Upl_Product_Gift_Erp_Code=P.Gift_SName and T.Division_Code=P.Division_Code and D.productc=P.Gift_Code  and P.Gift_Active_Flag=0 and T.Act_Flag=0 order by T.Created_Date,T.Upl_Date ";
            */

            str1 = "Select T.Upl_Emp_Code,T.Upl_Emp_Name,convert(varchar(10),T.Upl_Date,103)Upl_Date_ddmmyyyy,T.Upl_Despatch_No,T.Upl_Product_Gift_Erp_Code,T.Upl_Product_Gift_Name,T.Upl_Product_Gift_Unit,T.Upl_Despatch_Qty" +
                ",T.Upl_Removal_From_Depot,T.Upl_No_Of_Caseses,T.Upl_LR_Enclosed, T.Created_Date,T.Upl_Date from fn_Sf_Det('" + div + "','" + pfld + "') fn join Trans_SDN_GDN_Upload_Save T on fn.Sf_Code=T.Sf_Code and Month(Upl_Date)='" + pmon + "' and Year(Upl_Date)='" + pyr + "' and T.Act_Flag=0 " +
                "join Mas_Product_Detail P on T.Upl_Product_Gift_Erp_Code=P.Sample_Erp_Code and T.Division_Code=P.Division_Code " +
                " Union all " +
                "Select T.Upl_Emp_Code,T.Upl_Emp_Name,convert(varchar(10),T.Upl_Date,103)Upl_Date_ddmmyyyy,T.Upl_Despatch_No,T.Upl_Product_Gift_Erp_Code,T.Upl_Product_Gift_Name,T.Upl_Product_Gift_Unit,T.Upl_Despatch_Qty" +
                ",T.Upl_Removal_From_Depot,T.Upl_No_Of_Caseses,T.Upl_LR_Enclosed, T.Created_Date,T.Upl_Date From fn_Sf_Det('" + div + "','" + pfld + "') fn join Trans_SDN_GDN_Upload_Save T on fn.Sf_Code=T.Sf_Code and Month(Upl_Date)='" + pmon + "' and Year(Upl_Date)='" + pyr + "' and T.Act_Flag=0 join Mas_Gift P on T.Upl_Product_Gift_Erp_Code=P.Gift_SName and T.Division_Code=P.Division_Code order by T.Created_Date,T.Upl_Date ";

            ds1 = db_ER.Exec_DataSet(str1);
            grdvw.DataSource = ds1;
            grdvw.DataBind();
             
        }
  
    }
     
}
