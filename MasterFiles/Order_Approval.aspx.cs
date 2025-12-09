using DocumentFormat.OpenXml.VariantTypes;
using DocumentFormat.OpenXml.Wordprocessing;
using iTextSharp.tool.xml.html.head;
using Newtonsoft.Json;
using Org.BouncyCastle.Bcpg;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MasterFiles_Order_Approval : System.Web.UI.Page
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
    public static string loadffdetail()
    {
        string msg = "";
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable("Exec AllFieldforce_Novacant '" + divcode + "','" + sfcode + "'");
        dcf.Rows[0].Delete();
        dcf.AcceptChanges();
        return JsonConvert.SerializeObject(dcf);
    }
    [WebMethod]
    public static string loadtable(string fdt, string tdt, string sfcode)
    {
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable("Select Trans_SlNo,th.Sf_code,ms.Sf_Name+'-'+ms.sf_Designation_Short_Name+'-'+Sf_HQ sfname,Stockist_Name,DHP_Name,convert(varchar,th.Created_Date,103)Order_Date,th.Created_Date,case  when Order_type='S' then 'Sec-'+LEFT(Mode_of_Order, 10) when Order_type='P'then 'Primary' end as ordertype,approve_flag approve_flag " +
                                 "from Trans_Order_Book_Head_Web th with(nolock)  inner join Mas_Salesforce ms on ms.Sf_Code=th.Sf_Code  where th.Division_Code = '" + divcode + "' and  Convert(date, th.Created_Date) between '" + fdt + "' and '" + tdt + "' and th.Sf_code='" + sfcode + "' order by 6 desc ");
        return JsonConvert.SerializeObject(dcf);
    }
    [WebMethod]
    public static string loadpndlist(string fdt, string tdt)
    {
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable("Select Trans_SlNo,th.Sf_code,ms.Sf_Name+'-'+ms.sf_Designation_Short_Name+'-'+Sf_HQ sfname,Stockist_Name,DHP_Name,convert(varchar,th.Created_Date,103)Order_Date,th.Created_Date,case  when Order_type='S' then 'Sec-'+LEFT(Mode_of_Order, 10) when Order_type='P'then 'Primary' end as ordertype,approve_flag approve_flag " +
                                 "from Trans_Order_Book_Head_Web th with(nolock)  inner join Mas_Salesforce ms on ms.Sf_Code=th.Sf_Code  where th.Division_Code = '" + divcode + "' and  Convert(date, th.Created_Date) between '" + fdt + "' and '" + tdt + "'  and Entry_Mode='" + sfcode + "' and  approve_flag in(0,1,2,3) order by 6 desc ");
        return JsonConvert.SerializeObject(dcf);
    }
    [WebMethod]
    public static string viewordlist(string Trans_SlNo, string sfcode)
    {
        string msg = "";
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable("Select Stockist_Name,DHP_Name,oh.Trans_SlNo,case  when Order_type='S' then 'Sec-'+LEFT(Mode_of_Order, 10) when Order_type='P'then 'Primary' end as ordertype,convert(varchar,Order_date,103)order_date,sum(od.Order_Value)totOrder_Value,Product_Name,Order_Sal_Qty,od.Order_value,Entry_Mode acces,cast(Order_Month as varchar(10))+'-'+cast(Order_Year as varchar(25)) as subfold, " +
                                 " Order_Rate,od.Discount,approve_flag,Order_Free_Qty,Remarks,ms.Sf_Name+'-'+ms.sf_Designation_Short_Name+'-'+ms.Sf_HQ access_name,isnull(reject_Reason,'')reject_Reason,isnull(oh.Order_Value,'') netval,isnull(oh.Discount,'') discper,isnull(oh.Disc_Value,'') disval,isnull(oh.Gross_Value,'') grsval,isnull(attachname,'')attachname " +
                                 "from Trans_Order_Book_Head_Web oh inner join Trans_Order_Book_Detail_Web od on oh.trans_Slno=od.Trans_SlNo left Outer join Mas_Salesforce ms on ms.Sf_Code=Entry_Mode where oh.Division_Code='" + divcode + "'  and oh.Trans_SlNo= '" + Trans_SlNo + "'  " +
                                 "group by oh.Trans_SlNo,convert(varchar,Order_date,103),Product_Name,Order_Sal_Qty,od.Order_value,Order_Rate,od.Discount,Order_Free_Qty,Remarks,Stockist_Name,DHP_Name,Order_type,Mode_of_Order,Entry_Mode,ms.Sf_Name,ms.sf_Designation_Short_Name,ms.Sf_HQ,approve_flag,reject_Reason ,oh.Order_Value,oh.Discount,oh.Disc_Value,oh.Gross_Value,attachname,cast(Order_Month as varchar(10)),cast(Order_Year as varchar(25))");
        //" + and oh.Sf_code = '" + sfcode + "'
        return JsonConvert.SerializeObject(dcf);
    }

    [WebMethod]

    public static string savereject(string Trans_SlNo, string reason)
    {
        int ds = 0;string msg = "";
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        string strQrys = "update Trans_Order_Book_Head_Web set Updated_Date=getdate(),approve_flag=-1,reject_Reason='"+ reason + "' where Trans_SlNo='"+ Trans_SlNo + "'  and Division_Code= '" + divcode + "'";
        try
        {
            ds = dcr.ExecQry(strQrys);
            if (ds > 0)
            {msg = "Success";}
            else{msg = "error occured";}
        }
        catch (Exception ex)
        {
            msg = ex.Message;
        }
        return msg;
    }
    [WebMethod]

    public static string saveapprov(string Trans_SlNo)
    {
        DataSet dcf = new DataSet();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataSet(" exec  Saveord_approve'" + divcode + "','"+ Trans_SlNo + "'");
        return JsonConvert.SerializeObject(dcf.Tables[0]);
    }
}