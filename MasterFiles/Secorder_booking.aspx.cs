using Newtonsoft.Json;
using System;
using System.Activities.Expressions;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MasterFiles_Secorder_booking : System.Web.UI.Page
{
    public static string divcode = string.Empty;
    public static string sfcode = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        //sfcode = Convert.ToString(Session["Sf_code"]);
        sfcode = Request.QueryString["sfcode"].ToString();
        divcode = Request.QueryString["div_code"].ToString();
    }
    [WebMethod]
    public static string loadstokist(string sfcode)
    {
        string msg = "";
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable("Select Stockist_Code,Stockist_Name,State_Code State_Code from Mas_Stockist ms left outer join mas_State st on st.StateName=ms.State where Division_code= '" + divcode + "' and CHARINDEX(','+'" + sfcode + "'+',',','+SF_Code+',')>0 and Stockist_Active_Flag=0");
        return JsonConvert.SerializeObject(dcf);
    }
    [WebMethod]
    public static string loadcustomer(string stkmode, string sfcode)
    {
        string msg = "";
        string query = "";
        if (stkmode == "1")
        {
            query = "Select  Chemists_Code code,Chemists_Name Name from Mas_Chemists with(nolock)  where Division_code= '" + divcode + "' and SF_Code = '" + sfcode + "'  and Chemists_Active_Flag=0";
        }
        else if (stkmode == "2")
        {
            query = "Select  Hospital_Code code,Hospital_Name Name from Mas_Hospital with(nolock) where Division_code= '" + divcode + "' and SF_Code = '" + sfcode + "'  and Hospital_Active_Flag=0";
        }
        else if (stkmode == "3")
        {
            query = "Select  ListedDrCode code,ListedDr_Name Name from mas_listeddr with(nolock) where Division_code= '" + divcode + "' and SF_Code = '" + sfcode + "'  and ListedDr_Active_Flag=0";
        }
        else if (stkmode == "4")
        {
            query = "Select  UnListedDrCode code,UnListedDr_Name Name from Mas_UnListedDr with(nolock) where Division_code= '" + divcode + "' and SF_Code = '" + sfcode + "'  and UnListedDr_Active_Flag=0";
        }
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable(query);
        return JsonConvert.SerializeObject(dcf);
    }
    [WebMethod]
    public static string loadfocned()
    {
        string msg = "";
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable("SELECT COALESCE((SELECT FOC_Needed FROM Order_fieldforcewise_setup where Division_Code = '" + divcode + "' and Sf_code='" + sfcode + "'), 1) AS FOC_Needed, " +
            "COALESCE((SELECT Attachment_Needed FROM Order_divisionwise_setup where Division_Code ='" + divcode + "' ), 1) AS Attachment_Needed, " +
            "COALESCE((SELECT Discount_Needed FROM Order_divisionwise_setup where Division_Code ='" + divcode + "' ), 1) AS Discount_Needed ");
        return JsonConvert.SerializeObject(dcf);
    }
    [WebMethod]
    public static string checkminorderval()
    {
        string msg = "";
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable("SELECT COALESCE((SELECT Min_order_Value_sec FROM Order_fieldforcewise_setup where Division_Code = '" + divcode + "' and Sf_code='" + sfcode + "'), 1) AS Min_order_Value_sec");
        return JsonConvert.SerializeObject(dcf);
    }
    [WebMethod]
    public static string loadproduct(string sfcode)
    {
        string msg = "";
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable("exec secondaryprodrate '" + divcode + "','" + sfcode + "'");
        return JsonConvert.SerializeObject(dcf);
    }
    [WebMethod]
    public static string loadffdetail()
    {
        string msg = "";
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable("Exec AllFieldforce_MR_Novacant '" + divcode + "','" + sfcode + "'");
        return JsonConvert.SerializeObject(dcf);
    }

    [WebMethod]
    public static string savesecorder(string sstk, string sstkname, string stkmodes, string ordate, string stk, string stkname, string checkedProducts, float Totorderval, float Totdiscper, float TotDiscval, float Totgrossval)
    {
        DataSet dcf = new DataSet();
        DataTable dt = (DataTable)JsonConvert.DeserializeObject(checkedProducts, typeof(DataTable));
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        var sml = "";
        sml = "<Root>";
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            sml += "<prods  code=\"" + dt.Rows[i]["code"].ToString() + "\" name=\"" + dt.Rows[i]["name"].ToString() + "\" odqty=\"" + dt.Rows[i]["odqty"].ToString() + "\"  focqty=\"" + dt.Rows[i]["focqty"].ToString() + "\"   " +
                   "  pack=\"" + dt.Rows[i]["pack"].ToString() + "\"  rate=\"" + dt.Rows[i]["rate"].ToString() + "\" orderval=\"" + dt.Rows[i]["orderval"].ToString() + "\"  remarks=\"" + dt.Rows[i]["remarks"].ToString() + "\" />";
        }
        sml += "</Root>";
        dcf = dcr.Exec_DataSet(" exec  Saveord_booknew '" + sstk + "','" + sstkname + "','" + stkmodes + "','" + ordate + "','" + stk + "','" + stkname + "','" + sfcode + "','" + divcode + "','S','" + sml + "'," + Totorderval + "," + Totdiscper + "," + TotDiscval + "," + Totgrossval + " ");
        return JsonConvert.SerializeObject(dcf.Tables[0]);
    }
}