using Bus_EReport;
using DocumentFormat.OpenXml.VariantTypes;
using DocumentFormat.OpenXml.Wordprocessing;
//using iTextSharp.text.pdf.qrcode;
//using iTextSharp.tool.xml.html.head;
using Newtonsoft.Json;
//using Org.BouncyCastle.Bcpg;
using System;
//using System.Activities.Expressions;
//using System.Activities.Statements;
//using System.Collections.Generic;
using System.Data;
using System.Linq;
//using System.Runtime.InteropServices;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MasterFiles_Priorder_booking : System.Web.UI.Page
{
    public static string divcode = string.Empty;
    public static string sfcode = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        //sfcode = Convert.ToString(Session["Sf_code"]);
        sfcode = Request.QueryString["sfcode"];
        divcode = Request.QueryString["div_code"].ToString();
    }
    [WebMethod]
    public static string loadssdetail()
    {
        string msg = "";
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable("select * from Mas_SuperStockiest where Division_code='" + divcode + "' ");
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
        dcf = dcr.Exec_DataTable("SELECT COALESCE((SELECT Min_order_Value_pri FROM Order_fieldforcewise_setup where Division_Code = '" + divcode + "' and Sf_code='" + sfcode + "'), 1) AS Min_order_Value_pri");
        return JsonConvert.SerializeObject(dcf);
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
    public static string loadproduct(string sfcode)
    {
        string msg = "";
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable("exec Primaryprodrate '" + divcode + "','" + sfcode + "'");
        return JsonConvert.SerializeObject(dcf);
    }
    [WebMethod]
    public static string savepriorder(string sstk, string sstkname, string stkmodes, string ordate, string stk, string stkname, string checkedProducts, float Totorderval, float Totdiscper, float TotDiscval, float Totgrossval)
    {

        DataSet dcf = new DataSet();
        DataTable dt = (DataTable)JsonConvert.DeserializeObject(checkedProducts, typeof(DataTable));
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        var sml = "";

        sml = "<Root>";
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            sml += "<prods  code=\"" + dt.Rows[i]["code"].ToString() + "\" name=\"" + dt.Rows[i]["name"].ToString() + "\" odqty=\"" + dt.Rows[i]["odqty"].ToString() + "\" focqty=\"" + dt.Rows[i]["focqty"].ToString() + "\"  " +
                   "  pack=\"" + dt.Rows[i]["pack"].ToString() + "\"  rate=\"" + dt.Rows[i]["rate"].ToString() + "\" orderval=\"" + dt.Rows[i]["orderval"].ToString() + "\"  remarks=\"" + dt.Rows[i]["remarks"].ToString() + "\" />";
        }
        sml += "</Root>";
        dcf = dcr.Exec_DataSet(" exec  Saveord_booknew '" + sstk + "','" + sstkname + "','" + stkmodes + "','" + ordate + "','" + stk + "','" + stkname + "','" + sfcode + "','" + divcode + "','P','" + sml + "'," + Totorderval + "," + Totdiscper + "," + TotDiscval + "," + Totgrossval + " ");
        return JsonConvert.SerializeObject(dcf.Tables[0]);
    }
    [WebMethod]
    public static string updateattch(string trans_slno, string filename)
    {
        int ds = 0; string msg = "";
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        string strQrys = "update Trans_Order_Book_Head_Web set attachname='" + filename + "' where Division_code='" + divcode + "' and Trans_SlNo='" + trans_slno + "' ";
        try
        {
            ds = dcr.ExecQry(strQrys);
            if (ds > 0)
            { msg = "Success"; }
            else { msg = "error occured"; }
        }
        catch (Exception ex)
        {
            msg = ex.Message;
        }
        return msg;
    }
}