using DocumentFormat.OpenXml.Bibliography;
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

public partial class MasterFiles_Order_booking : System.Web.UI.Page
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
    public static string loadtable(string fdt,string tdt)
    {
        string msg = "";
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable("Select Trans_SlNo,Sf_code,Stockist_Name,DHP_Name,convert(varchar,Created_Date,103)Order_Date,Created_Date,case  when Order_type='S' then 'Sec-'+LEFT(Mode_of_Order, 10) when Order_type='P'then 'Primary' end as ordertype,approve_flag approve_flag " +
                                 "from Trans_Order_Book_Head_Web with(nolock)  where Division_Code = '"+ divcode + "' and  Convert(date, Created_Date) between '" + fdt+"' and '"+ tdt + "' and Sf_code='" + sfcode + "' order by 6 desc ");
        return JsonConvert.SerializeObject(dcf);
    }
    [WebMethod]
    public static string viewordlist(string Trans_SlNo) 
    {
        string msg = "";
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable("Select Stockist_Name,DHP_Name,oh.Trans_SlNo,case  when Order_type='S' then 'Sec-'+LEFT(Mode_of_Order, 10) when Order_type='P'then 'Primary' end as ordertype,convert(varchar,Order_date,103)order_date,sum(od.Order_Value)totOrder_Value,Product_Name,Order_Sal_Qty,od.Order_value,Entry_Mode acces,cast(Order_Month as varchar(10))+'-'+cast(Order_Year as varchar(25)) as subfold, "+
                                "Order_Rate, od.Discount, approve_flag, Order_Free_Qty, Remarks, ms.Sf_Name + '-' + ms.sf_Designation_Short_Name + '-' + ms.Sf_HQ access_name, isnull(reject_Reason, '')reject_Reason, isnull(oh.Order_Value, '') netval, isnull(oh.Discount, '') discper, isnull(oh.Disc_Value, '') disval, isnull(oh.Gross_Value, '') grsval, isnull(attachname, '')attachname "+
                                "from Trans_Order_Book_Head_Web oh inner join Trans_Order_Book_Detail_Web od on oh.trans_Slno = od.Trans_SlNo left Outer join Mas_Salesforce ms on ms.Sf_Code = Entry_Mode where oh.Division_Code = '" + divcode + "'  and oh.Trans_SlNo = '" + Trans_SlNo + "' "+
                                "group by oh.Trans_SlNo, convert(varchar, Order_date, 103), Product_Name, Order_Sal_Qty, od.Order_value, Order_Rate, od.Discount, Order_Free_Qty, Remarks, Stockist_Name, DHP_Name, Order_type, Mode_of_Order, Entry_Mode, ms.Sf_Name, ms.sf_Designation_Short_Name, ms.Sf_HQ, approve_flag, reject_Reason, oh.Order_Value, oh.Discount, oh.Disc_Value, oh.Gross_Value, attachname, cast(Order_Month as varchar(10)), cast(Order_Year as varchar(25))");
        return JsonConvert.SerializeObject(dcf);
    }
    [WebMethod]
    public static string loadaccess()
    {
        string msg = "";
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable("SELECT COALESCE((SELECT Order_Needed FROM Order_fieldforcewise_setup where Division_Code = '" + divcode + "' and Sf_code='" + sfcode + "'), 1) AS Order_Needed, "+
                                 "COALESCE((SELECT Pri_Sec_Needed FROM Order_fieldforcewise_setup where Division_Code = '" + divcode + "' and Sf_code='" + sfcode + "'), -1) AS Pri_Sec_Needed;");
        return JsonConvert.SerializeObject(dcf);
    }
}