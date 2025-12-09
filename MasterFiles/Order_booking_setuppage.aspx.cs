using DocumentFormat.OpenXml.Wordprocessing;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MasterFiles_Order_booking_setuppage : System.Web.UI.Page
{
    public static string divcode = string.Empty;
    public static string sfcode = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        sfcode = Convert.ToString(Session["Sf_code"]);
        divcode = Convert.ToString(Session["div_code"]);
    }
    [WebMethod]
    public static string loadffdetail()
    {
        string msg = "";
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable("Exec sp_SalesForceMgrGet '" + divcode + "','" + sfcode + "'");
        return JsonConvert.SerializeObject(dcf);
    }
    [WebMethod]
    public static string loadsflist(string sfcode, string divcode)
    {
        string msg = "";
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable("Exec sp_SalesForce_wiout_adm '" + divcode + "','" + sfcode + "'");
        return JsonConvert.SerializeObject(dcf);
    }
    [WebMethod]
    public static string getffsetlist(string sfcode, string divcode)
    {
        string msg = "";
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable("select * from Order_fieldforcewise_setup where Division_code='" + divcode + "' ");
        return JsonConvert.SerializeObject(dcf);
    }
    [WebMethod]
    public static string getdivsetlist(string divcode)
    {
        string msg = "";
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable("select * from Order_Divisionwise_setup where Division_code='" + divcode + "' ");
        return JsonConvert.SerializeObject(dcf);
    }
    [WebMethod]
    public static string Saveordneed(string data, string div_code)
    {
        int ds = 0;
        string msg = "";
        DataSet dcf = new DataSet();
        DataTable dt = (DataTable)JsonConvert.DeserializeObject(data, typeof(DataTable));
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            string sfCode = dt.Rows[i]["sfCode"].ToString();
            string name = dt.Rows[i]["name"].ToString();
            string needStatus = dt.Rows[i]["needStatus"].ToString();
            string strQrys = " exec  Saveordneedstp '" + divcode + "','" + sfCode + "','" + name + "','" + needStatus + "' ";
            try
            {
                ds = dcr.ExecQry(strQrys);

                //ds = Convert.ToInt16(dcf);
                //msg = "Success";
                if (ds > 0)
                {
                    msg = "Success";
                }
                else
                {
                    msg = "error occured";
                }
            }
            catch (Exception ex)
            {
                msg = ex.Message;
            }
        }


        return msg;
    }
    [WebMethod]
    public static string Saveordtyp(string data, string div_code)
    {
        int ds = 0;
        string msg = "";
        DataSet dcf = new DataSet();
        DataTable dt = (DataTable)JsonConvert.DeserializeObject(data, typeof(DataTable));
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            string sfCode = dt.Rows[i]["sfCode"].ToString();
            string name = dt.Rows[i]["name"].ToString();
            string needStatus = dt.Rows[i]["needStatus"].ToString();
            string strQrys = " exec  Saveordtypstp '" + divcode + "','" + sfCode + "','" + name + "','" + needStatus + "' ";
            try
            {
                ds = dcr.ExecQry(strQrys);

                //ds = Convert.ToInt16(dcf);
                //msg = "Success";
                if (ds > 0)
                {
                    msg = "Success";
                }
                else
                {
                    msg = "error occured";
                }
            }
            catch (Exception ex)
            {
                msg = ex.Message;
            }
        }


        return msg;
    }
    [WebMethod]
    public static string Saveminfoc(string data, string div_code)
    {
        int ds = 0;
        string msg = "";
        DataSet dcf = new DataSet();
        DataTable dt = (DataTable)JsonConvert.DeserializeObject(data, typeof(DataTable));
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            string sfCode = dt.Rows[i]["sfCode"].ToString();
            string name = dt.Rows[i]["name"].ToString();
            string needStatus = dt.Rows[i]["needStatus"].ToString();
            string primonly = dt.Rows[i]["primin"].ToString();
            string secoonly = dt.Rows[i]["secmin"].ToString();
            string strQrys = " exec  Saveordminfocstp '" + divcode + "','" + sfCode + "','" + name + "','" + primonly + "','" + secoonly + "','" + needStatus + "' ";
            try
            {
                ds = dcr.ExecQry(strQrys);

                //ds = Convert.ToInt16(dcf);
                //msg = "Success";
                if (ds > 0)
                {
                    msg = "Success";
                }
                else
                {
                    msg = "error occured";
                }
            }
            catch (Exception ex)
            {
                msg = ex.Message;
            }
        }


        return msg;
    }
    [WebMethod]
    public static string Savecommon(string data, string div_code)
    {
        int ds = 0;
        string msg = "";
        DataSet dcf = new DataSet();
        DataTable dt = (DataTable)JsonConvert.DeserializeObject(data, typeof(DataTable));
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            string prirateval = dt.Rows[i]["prirateval"].ToString();
            string secrateval = dt.Rows[i]["secrateval"].ToString();
            string attachment = dt.Rows[i]["attachment"].ToString();
            string approval = dt.Rows[i]["approval"].ToString();
            string approvtype = dt.Rows[i]["approvtype"].ToString();
            string discned = dt.Rows[i]["discned"].ToString();
            string disctype = dt.Rows[i]["disctype"].ToString();
            string perctyps = dt.Rows[i]["perctyps"].ToString();
            string percval = dt.Rows[i]["percval"].ToString();
            string strQrys = " exec  Savecommonfac '" + div_code + "','" + prirateval + "','" + secrateval + "','" + attachment + "','" + approval + "','" + approvtype + "','" + discned + "', " +
                "'"+ disctype + "','"+ perctyps + "','"+ percval + "' ";
            try
            {
                ds = dcr.ExecQry(strQrys);

                //ds = Convert.ToInt16(dcf);
                //msg = "Success";
                if (ds > 0)
                {
                    msg = "Success";
                }
                else
                {
                    msg = "error occured";
                }
            }
            catch (Exception ex)
            {
                msg = ex.Message;
            }
        }


        return msg;
    }
}
