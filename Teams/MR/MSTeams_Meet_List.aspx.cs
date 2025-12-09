using AjaxControlToolkit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using System.Web.Configuration;
using System.Configuration;
using System.Net.Mail;
using System.Net;

public partial class MasterFiles_MR_Bulk_Messaging : System.Web.UI.Page
{
    #region Declaration
    string sf_code = string.Empty;
    string div_code = string.Empty;
    string sf_type = string.Empty;
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        this.Page.Header.DataBind();
    }

    [WebMethod(EnableSession = true)]
    public static List<Meetings> GetMeetings(string obj_Meet)
    {
        List<Meetings> objField = new List<Meetings>();

        try
        {
            DataSet dsDB = new DataSet();
            using (SqlConnection con = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Allergan"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.CommandText = "EXEC MST_Meeting_List '" + obj_Meet.Split('^')[1] + "', '" + obj_Meet.Split('^')[0] + "', '" + obj_Meet.Split('^')[2] + "', '" + obj_Meet.Split('^')[3] + "', '" + obj_Meet.Split('^')[4] + "'";
                    cmd.CommandType = CommandType.Text;
                    cmd.Connection = con;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dsDB);
                    }
                }
            }

            if (dsDB.Tables[0].Rows.Count > 0)
            {
                objField = dsDB.Tables[0].AsEnumerable()
                            .Select(row => new Meetings
                            {
                                SLNO = row.Field<string>("SLNO").ToString(),
                                Meeting_Sub = row.Field<string>("Meeting_Sub").ToString(),
                                Sch_StartTime = row.Field<string>("Sch_StartTime").ToString(),
                                Sch_EndTime = row.Field<string>("Sch_EndTime").ToString(),
                                Mail_Content = row.Field<string>("Mail_Content").ToString(),
                                API_Meeting_ID = row.Field<string>("API_Meeting_ID").ToString(),
                                API_Meeting_Url = row.Field<string>("API_Meeting_Url").ToString(),
                                Participants = row.Field<Int32>("Participants").ToString(),
                                Doctor_Email = row.Field<string>("Doctor_Email").ToString(),
                                Cancel = row.Field<string>("Cancel").ToString(),
                                SF_Name = row.Field<string>("SF_Name").ToString(),
                                SF_Code = row.Field<string>("SF_Code").ToString(),
                                SF_Email = row.Field<string>("SF_Email").ToString()
                            }).ToList();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return objField;
    }

    [WebMethod(EnableSession = true)]
    public static List<Meetings> GetMeetingsCal(string obj_Meet)
    {
        List<Meetings> objField = new List<Meetings>();

        try
        {
            DataSet dsDB = new DataSet();
            using (SqlConnection con = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Allergan"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.CommandText = "EXEC MST_Meeting_List_Cal '" + obj_Meet.Split('^')[1] + "', '" + obj_Meet.Split('^')[0] + "', '" + obj_Meet.Split('^')[2] + "'";
                    cmd.CommandType = CommandType.Text;
                    cmd.Connection = con;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dsDB);
                    }
                }
            }

            if (dsDB.Tables[0].Rows.Count > 0)
            {
                objField = dsDB.Tables[0].AsEnumerable()
                            .Select(row => new Meetings
                            {
                                SLNO = row.Field<string>("SLNO").ToString(),
                                Meeting_Sub = row.Field<string>("Meeting_Sub").ToString(),
                                Sch_StartTime = row.Field<string>("Sch_StartTime").ToString(),
                                Sch_EndTime = row.Field<string>("Sch_EndTime").ToString(),
                                Mail_Content = row.Field<string>("Mail_Content").ToString(),
                                API_Meeting_ID = row.Field<string>("API_Meeting_ID").ToString(),
                                API_Meeting_Url = row.Field<string>("API_Meeting_Url").ToString(),
                                Participants = row.Field<Int32>("Participants").ToString(),
                                Doctor_Email = row.Field<string>("Doctor_Email").ToString(),
                                Cancel = row.Field<string>("Cancel").ToString(),
                                SF_Name = row.Field<string>("SF_Name").ToString(),
                                Color = row.Field<string>("Color").ToString(),
                                SF_Code = row.Field<string>("Sf_code").ToString(),
                                SF_Email = row.Field<string>("SF_Email").ToString()
                            }).ToList();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return objField;
    }

    [WebMethod(EnableSession = true)]
    public static List<Participants> GetParticipants(string obj_Meet)
    {
        List<Participants> objField = new List<Participants>();

        try
        {
            DataSet dsDB = new DataSet();
            using (SqlConnection con = new SqlConnection(WebConfigurationManager.ConnectionStrings["Allergan"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.CommandText = " SELECT '' SLNO, ID,Dr_code,d.Doctor_Name, 'Doctor' as Participant,CASE WHEN Response_Flag = 0 THEN 'None' WHEN Response_Flag = 1 THEN 'Yes' WHEN Response_Flag = 2 THEN 'May be' WHEN Response_Flag = 3 THEN 'No' WHEN Response_Flag = 4 THEN 'Attended' END as Response_Flag,Meeting_Flag,Meeting_Sub,Sch_StartTime,Sch_EndTime,Mail_Content,API_Meeting_ID,API_Meeting_Url, d.Doctor_Email " +
                          " FROM MST_Meeting m JOIN Doctor_Master d ON d.Doctor_Code = m.Dr_code  " +
                          " WHERE Participant_Type = 'D' AND m.Sf_code ='" + obj_Meet.Split('^')[7] + "' AND m.Division_Code ='" + obj_Meet.Split('^')[1] + "'" +
                          " AND Meeting_Sub = '" + obj_Meet.Split('^')[2] + "' AND API_Meeting_ID= '" + obj_Meet.Split('^')[3] + "' order by d.Doctor_Name ";
                    cmd.CommandType = CommandType.Text;
                    cmd.Connection = con;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dsDB);
                    }
                }
            }

            if (dsDB.Tables[0].Rows.Count > 0)
            {
                objField = dsDB.Tables[0].AsEnumerable()
                            .Select(row => new Participants
                            {
                                SLNO = row.Field<string>("SLNO").ToString(),
                                ID = row.Field<Int64>("ID").ToString(),
                                Dr_code = row.Field<string>("Dr_code").ToString(),
                                Doctor_Name = row.Field<string>("Doctor_Name").ToString(),
                                Participant = row.Field<string>("Participant").ToString(),
                                Response_Flag = row.Field<string>("Response_Flag").ToString(),
                                Meeting_Flag = row.Field<byte>("Meeting_Flag").ToString(),
                                Meeting_Sub = row.Field<string>("Meeting_Sub").ToString(),
                                Sch_StartTime = row.Field<DateTime>("Sch_StartTime").ToString(),
                                Sch_EndTime = row.Field<DateTime>("Sch_EndTime").ToString(),
                                Mail_Content = row.Field<string>("Mail_Content").ToString(),
                                API_Meeting_ID = row.Field<string>("API_Meeting_ID").ToString(),
                                API_Meeting_Url = row.Field<string>("API_Meeting_Url").ToString(),
                                Doctor_Email = row.Field<string>("Doctor_Email").ToString()
                            }).ToList();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return objField;
    }

    [WebMethod(EnableSession = true)]
    public static List<Participants> GetMGRParticipants(string obj_Meet)
    {
        List<Participants> objField = new List<Participants>();

        try
        {
            DataSet dsDB = new DataSet();
            using (SqlConnection con = new SqlConnection(WebConfigurationManager.ConnectionStrings["Allergan"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.CommandText = " SELECT (select SF_Code+'^'+SF_Email from SalesForce_Master where SF_Code=m.Dr_code) Dr_code" +
                          " FROM MST_Meeting m " +
                          " WHERE Participant_Type = 'M' AND Sf_code ='" + obj_Meet.Split('^')[0] + "' AND Division_Code ='" + obj_Meet.Split('^')[1] + "'" +
                          " AND Meeting_Sub = '" + obj_Meet.Split('^')[2] + "' AND API_Meeting_ID= '" + obj_Meet.Split('^')[3] + "' ";
                    cmd.CommandType = CommandType.Text;
                    cmd.Connection = con;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dsDB);
                    }
                }
            }

            if (dsDB.Tables[0].Rows.Count > 0)
            {
                objField = dsDB.Tables[0].AsEnumerable()
                            .Select(row => new Participants
                            {
                                Dr_code = row.Field<string>("Dr_code").ToString()
                            }).ToList();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return objField;
    }

    [WebMethod(EnableSession = true)]
    public static List<Participants> GetParticipantsCal(string obj_Meet)
    {
        List<Participants> objField = new List<Participants>();

        try
        {
            DataSet dsDB = new DataSet();
            using (SqlConnection con = new SqlConnection(WebConfigurationManager.ConnectionStrings["Allergan"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.CommandText = " SELECT '' SLNO, ID,Dr_code,d.Doctor_Name, 'Doctor' as Participant,CASE WHEN Response_Flag = 0 THEN 'None' WHEN Response_Flag = 1 THEN 'Yes' WHEN Response_Flag = 2 THEN 'May be' WHEN Response_Flag = 3 THEN 'No' WHEN Response_Flag = 4 THEN 'Attended' END as Response_Flag,Meeting_Flag,Meeting_Sub,Sch_StartTime,Sch_EndTime,Mail_Content,API_Meeting_ID,API_Meeting_Url " +
                          " FROM MST_Meeting m JOIN Doctor_Master d ON d.Doctor_Code = m.Dr_code  " +
                          " WHERE Participant_Type = 'D' AND m.Sf_code ='" + obj_Meet.Split('^')[0] + "' AND m.Division_Code ='" + obj_Meet.Split('^')[1] + "'" +
                          " AND Meeting_Sub = '" + obj_Meet.Split('^')[2] + "' AND API_Meeting_ID= '" + obj_Meet.Split('^')[3] + "' order by d.Doctor_Name ";
                    cmd.CommandType = CommandType.Text;
                    cmd.Connection = con;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dsDB);
                    }
                }
            }

            if (dsDB.Tables[0].Rows.Count > 0)
            {
                objField = dsDB.Tables[0].AsEnumerable()
                            .Select(row => new Participants
                            {
                                SLNO = row.Field<string>("SLNO").ToString(),
                                ID = row.Field<Int64>("ID").ToString(),
                                Dr_code = row.Field<string>("Dr_code").ToString(),
                                Doctor_Name = row.Field<string>("Doctor_Name").ToString(),
                                Participant = row.Field<string>("Participant").ToString(),
                                Response_Flag = row.Field<string>("Response_Flag").ToString(),
                                Meeting_Flag = row.Field<byte>("Meeting_Flag").ToString(),
                                Meeting_Sub = row.Field<string>("Meeting_Sub").ToString(),
                                Sch_StartTime = row.Field<DateTime>("Sch_StartTime").ToString(),
                                Sch_EndTime = row.Field<DateTime>("Sch_EndTime").ToString(),
                                Mail_Content = row.Field<string>("Mail_Content").ToString(),
                                API_Meeting_ID = row.Field<string>("API_Meeting_ID").ToString(),
                                API_Meeting_Url = row.Field<string>("API_Meeting_Url").ToString()
                            }).ToList();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return objField;
    }

    [WebMethod(EnableSession = true)]
    public static int DeleteMeeting(string obj_Meet, string obj_Reason)
    {
        int objField = -1;

        try
        {
            string constring = ConfigurationManager.ConnectionStrings["Allergan"].ConnectionString;

            string[] toMails = obj_Meet.Split('^')[7].Split('~');
            string subject = "Meeting Cancelled:" + obj_Meet.Split('^')[2];

            foreach (string toMail in toMails)
            {
                if (toMail != "")
                {
                    //string fromMail = "contact@agnenewvision.in";
                    //using (MailMessage mm = new MailMessage(fromMail, toMail))
                    //{
                    //mm.Subject = subject;
                    //mm.Body = obj_Reason + "<br /><br />" + obj_Meet.Split('^')[6];
                    //mm.IsBodyHtml = true;
                    //SmtpClient smtp = new SmtpClient();
                    //smtp.Host = "smtpout.secureserver.net";
                    //smtp.EnableSsl = true;
                    //NetworkCredential NetworkCred = new NetworkCredential(fromMail, "Pass@123");
                    //smtp.UseDefaultCredentials = true;
                    //smtp.Credentials = NetworkCred;
                    //smtp.Port = 25;
                    //smtp.Send(mm);

                    SqlConnection conn = new SqlConnection(constring);
                    SqlCommand cmd1 = new System.Data.SqlClient.SqlCommand("MST_Meeting_Mail", conn);
                    cmd1.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd1.Parameters.Add("@subject", SqlDbType.NVarChar).Value = subject;
                    cmd1.Parameters.Add("@bodyContent", SqlDbType.NVarChar).Value = obj_Reason + "<br /><br />" + obj_Meet.Split('^')[6];
                    cmd1.Parameters.Add("@mailto", SqlDbType.VarChar).Value = toMail;

                    conn.Open();
                    cmd1.ExecuteNonQuery();
                    conn.Close();
                    //}
                }
            }

            using (SqlConnection con = new SqlConnection(constring))
            {
                using (SqlCommand cmd = new SqlCommand("UPDATE MST_Meeting SET Meeting_Flag = 1 WHERE API_Meeting_ID = '" + obj_Meet.Split('^')[3] + "' AND Sf_code = '" + obj_Meet.Split('^')[8] + "' AND Division_Code = '" + obj_Meet.Split('^')[1] + "' AND Meeting_Sub='" + obj_Meet.Split('^')[2] + "'", con))
                {
                    cmd.CommandType = CommandType.Text;
                    con.Open();
                    objField = cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return objField;
    }

    public class Meetings
    {
        public string SLNO { get; set; }
        public string Meeting_Sub { get; set; }
        public string Sch_StartTime { get; set; }
        public string Sch_EndTime { get; set; }
        public string Mail_Content { get; set; }
        public string API_Meeting_ID { get; set; }
        public string API_Meeting_Url { get; set; }
        public string Participants { get; set; }
        public string Doctor_Email { get; set; }
        public string Cancel { get; set; }
        public string SF_Name { get; set; }
        public string Edit { get; set; }
        public string Color { get; set; }
        public string SF_Code { get; set; }
        public string SF_Email { get; set; }
    }

    public class Participants
    {
        public string SLNO { get; set; }
        public string ID { get; set; }
        public string Dr_code { get; set; }
        public string Doctor_Name { get; set; }
        public string Participant { get; set; }
        public string Response_Flag { get; set; }
        public string Meeting_Flag { get; set; }
        public string Meeting_Sub { get; set; }
        public string Sch_StartTime { get; set; }
        public string Sch_EndTime { get; set; }
        public string Mail_Content { get; set; }
        public string API_Meeting_ID { get; set; }
        public string API_Meeting_Url { get; set; }
        public string Doctor_Email { get; set; }
    }
}