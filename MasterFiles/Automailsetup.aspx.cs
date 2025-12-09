using Newtonsoft.Json;
using System;
using System.Data;
using System.Collections.Generic;
using System.Web.Services;

//using DocumentFormat.OpenXml.Drawing.Charts;

public partial class MasterFiles_Automailsetup : System.Web.UI.Page
{
    string divcode = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        divcode = Convert.ToString(Session["div_code"]);
    }
    [WebMethod]
    public static string loaddata(string divcode)
    {
        string msg = "";
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable("Select sm.Sl_no,sm.Report_Name,sm.Starting_Date,sm.Mode,sm.Status,isnull(STRING_AGG(CASE WHEN Type = 'TO' then mail_id end,','),'') as toaddr, " +
                                "isnull(STRING_AGG(CASE WHEN Type = 'CC' then mail_id end, ','),'') as ccaddr from Mas_AutoMail sm left outer join " +
                                "mailid_Automail ma on ma.id = sm.Sl_no " +
                                "Where sm.Division_Code = '" + divcode + "' " +
                                "group by sm.Sl_no, sm.Report_Name, sm.Starting_Date, sm.Mode, sm.Status");
        return JsonConvert.SerializeObject(dcf);
    }
    [WebMethod]
    public static string savedata(string divcode, string data, string mgrdata)
    {
        string msg = "";
        int dcf = -1;
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        try
        {

            List<YourDataModel> dataList = JsonConvert.DeserializeObject<List<YourDataModel>>(data);
            List<mgrDataModel> mgrdataList = JsonConvert.DeserializeObject<List<mgrDataModel>>(mgrdata);
            foreach (var item in dataList)
            {
                string slNo = item.SlNo;
                string reportName = item.ReportName;
                string startingDate = item.StartingDate;
                string mode = item.Mode;
                string tomlid = item.tomlid;
                string ccmlid = item.ccmlid;
                string status = item.Status;
                var sml = ""; var sml1 = "";
                if (tomlid != "")
                {
                    string[] valsArray = tomlid.Split(',');
                    sml = "<Root>";
                    for (var a = 0; a < valsArray.Length; a++)
                    {
                        sml += "<Tomail  mailid=\"" + valsArray[a] + "\" />";
                    }
                    sml += "</Root>";
                }
                else
                {
                    sml = "<Root></Root>";
                }
                if (ccmlid != "")
                {
                    string[] ccvalsArray = ccmlid.Split(',');
                    sml1 = "<Root>";
                    for (var b = 0; b < ccvalsArray.Length; b++)
                    {
                        sml1 += "<Ccmail  mailid=\"" + ccvalsArray[b] + "\" />";
                    }
                    sml1 += "</Root>";
                }
                else
                {
                    sml1 = "<Root></Root>";
                }
                dcf = dcr.ExecQry(" exec Savejobs_automail '" + startingDate + "','" + mode + "','" + status + "','" + slNo + "','" + divcode + "','" + sml + "','" + sml1 + "' ");
                //dcf = dcr.ExecQry("Update Mas_AutoMail set Starting_Date='" + startingDate + "',Updated_Daate=getdate(),Mode='" + mode + "',Status='" + status + "' where Sl_no='" + slNo + "' and Division_Code='" + divcode + "'");
                if (dcf > -1)
                {
                    msg = "Success";
                }
            }
            foreach (var item in mgrdataList)
            {
                string slNo = item.SlNo;                
                string status = item.Status;
                msg=activechange(divcode, slNo, status);
            }
        }
        catch (Exception ex)
        {
            msg = "Error: " + ex.Message;
        }

        return msg;
    }
    public class YourDataModel
    {
        public string SlNo { get; set; }
        public string ReportName { get; set; }
        public string StartingDate { get; set; }
        public string Mode { get; set; }
        public string tomlid { get; set; }
        public string ccmlid { get; set; }
        public string Status { get; set; }
    }
    public class mgrDataModel
    {
        public string SlNo { get; set; }        
        public string Status { get; set; }
    }
    [WebMethod]
    public static string createdata(string divcode)
    {
        string msg = "";
        int dcf = -1;
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.ExecQry("exec creatmailrpt '" + divcode + "'");
        if (dcf > -1)
        {
            msg = "Success";
        }
        return msg;
    }
    [WebMethod]
    public static string loadrpts(string divcode)
    {
        string msg = "";
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable("Select Distinct Sl_no,Report_Name from Mas_AutoMail where Division_Code='" + divcode + "'");
        return JsonConvert.SerializeObject(dcf);
    }

    [WebMethod]
    public static string loadmgrs(string divcode,string subdiv)
    {
        DataTable dcf = new DataTable();
        divcode = divcode + ',';
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable("exec getffbysubdiv_amr '" + divcode + "','" + subdiv + "'");
        return JsonConvert.SerializeObject(dcf);
    }
    [WebMethod]
    public static string loadsubdiv(string divcode)
    {
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable("Select subdivision_code, subdivision_name from mas_Subdivision where Div_Code = '" + divcode + "' and SubDivision_Active_Flag = 0");
        return JsonConvert.SerializeObject(dcf);
    }
    [WebMethod]
    public static string loadstates(string divcode)
    {
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable("Select ms.State_Code,StateName from Mas_State ms inner join Mas_Division md on CHARINDEX(','+cast(ms.State_Code as varchar)+',',','+md.State_Code+',')>0 where State_Active_Flag=0 and Division_Code='" + divcode + "'");
        return JsonConvert.SerializeObject(dcf);
    }
    [WebMethod]
    public static string validatemgrrules(string divcode, string Rulid, string Reponame, string Sfcodes, string repeats)
    {
        int msgg = 0;
        string msg = "";
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        string[] Sfcode = Sfcodes.Split(',');
        string query = "";
        for (var i = 0; i < Sfcode.Length; i++)
        {
            if (Rulid == "") { query = "Select count(Trans_Sl_No) sno from Mas_Automail_Rule Where Division_code='" + divcode + "' and Mode_of_Mail='" + repeats + "' and Report_Name='" + Reponame + "' and Fieldforce like '%" + Sfcode[i] + "%' "; }
            else { query = "Select count(Trans_Sl_No) sno from Mas_Automail_Rule Where Division_code='" + divcode + "' and Mode_of_Mail='" + repeats + "' and Report_Name='" + Reponame + "' and Fieldforce like '%" + Sfcode[i] + "%' and Rule_No != '" + Rulid + "'"; }
            dcf = dcr.Exec_DataTable(query);
            msgg = int.Parse(dcf.Rows[0]["sno"].ToString());

            if (msgg > 0)
            {
                msg = "Alrady Exists";
                break;
            }
        }
        if (msgg == 0)
        {
            msg = "Sucesss";
        }
        return msg;
    }
    [WebMethod]
    public static string savemgrrules(string divcode, string Rulid, string Rulname, string Reponame, string subdiv, string states, string design, string Sfcodes, string startdate, string repeats, string moderepeats, string modefromdate, string modetodate, string graceperiod, string enddate, string mailsub, string mailbody)
    {
        string msg = "";
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable("exec Save_automailrule '" + divcode + "','" + Rulid + "','" + Rulname + "','" + Reponame + "','" + subdiv + "','" + states + "','" + design + "','" + Sfcodes + "','" + startdate + "','" + repeats + "','" + moderepeats + "','" + modefromdate + "','" + modetodate + "','" + graceperiod + "','" + enddate + "','" + mailsub + "','" + mailbody + "' ");
        msg = dcf.Rows[0]["msgs"].ToString();
        return msg;
    }
    [WebMethod]
    public static string loadmgrrepo(string divcode)
    {
        string msg = "";
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable("Select convert(varchar,Mail_Start_Date,103)Mail_Start_Date,convert(varchar,Mail_End_Date,103)Mail_End_Date,case when Mode_of_Mail='WE' then 'Weekly' when  Mode_of_Mail='DA' then 'Daily' when  Mode_of_Mail='PE' then 'Periodically' when  Mode_of_Mail='MO' then 'Monthly' else '' end as mode, * from Mas_Automail_Rule where Division_Code='" + divcode + "'");
        return JsonConvert.SerializeObject(dcf);
    }
    [WebMethod]
    public static string loadrulesetup(string divcode)
    {
        string msg = "";
        DataTable dcf = new DataTable();
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.Exec_DataTable("Select * from option_Automail_Setup where division_code='" + divcode + "'");
        return JsonConvert.SerializeObject(dcf);
    }
    [WebMethod]
    public static string activechange(string divcode, string idno, string stat)
    {
        string msg = "";
        int dcf = -1;
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.ExecQry("Update Mas_Automail_Rule set Active_Flag= '" + stat + "',Updated_date=getdate()  where Rule_no='" + idno + "'and Division_code='" + divcode + "'");
        if (dcf > -1)
        {
            msg = "Success";
        }
        return msg;
    }
    [WebMethod]
    public static string deleterule(string divcode, string Rulid)
    {
        string msg = "";
        int dcf = -1;
        DBase_EReport.DB_EReporting dcr = new DBase_EReport.DB_EReporting();
        dcf = dcr.ExecQry("delete from  Mas_Automail_Rule where Rule_no='" + Rulid + "'and Division_code='" + divcode + "'");
        if (dcf > -1)
        {
            msg = "Success";
        }
        return msg;
    }

}