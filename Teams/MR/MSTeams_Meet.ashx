<%@ WebHandler Language="C#" Class="BulkMsg" %>

using System;
using System.Web;
using System.IO;
using System.Text.RegularExpressions;
using System.Net;
//using System.Net.Http;
using System.Net.Mail;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public class BulkMsg : IHttpHandler, System.Web.SessionState.IRequiresSessionState
{
    public void ProcessRequest(HttpContext context)
    {
        string objDivCode = "";

        string objSf_Code = "";
        objSf_Code = HttpContext.Current.Request.Form["sfData"].ToString();
        int iReturn = 0;
        try
        {
            var subject = HttpContext.Current.Request.Form["subjectData"].ToString();
            var schedule = HttpContext.Current.Request.Form["scheduleData"].ToString();
            var content = HttpContext.Current.Request.Form["contentData"].ToString();
            var contentMGR = content;
            var contentMR = content;
            var contentCopy = content;
            var recipient = HttpContext.Current.Request.Form["recipientData"].ToString();
            var recipientMGR = HttpContext.Current.Request.Form["recipientMGRData"].ToString();
            var recipientMR = HttpContext.Current.Request.Form["recipientMRData"].ToString();
            var Joint_Work_Flag = HttpContext.Current.Request.Form["Joint_Work_Flag"].ToString();
            var mode = HttpContext.Current.Request.Form["modeData"].ToString();
            objDivCode = HttpContext.Current.Request.Form["divData"].ToString();

            var host = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority);
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["Allergan"].ConnectionString);
            SqlDataAdapter da = new SqlDataAdapter();
            
            string[] toMails = recipient.Split('^');

            if (mode == "0")
            {
                foreach (string toMail in toMails)
                {
                    string toMailID = toMail.Split('~')[0].ToString();
                    if (toMailID != "")
                    {
                        if (IsValid(toMail))
                        {
                            //string fromMail = "contact@agnenewvision.in";
                            //using (MailMessage mm = new MailMessage(fromMail, toMailID))
                            //{
                                string docUrl_Yes = host + "/Meetings.aspx?sf_code=" + objSf_Code + "&div_code=" + objDivCode + "&d_code=" + toMail.Split('~')[1].ToString() + "&flag=1&link=" + schedule.Split('^')[3].ToString() + "&id=" + schedule.Split('^')[2].ToString();
                                string docUrl_MB = host + "/Meetings.aspx?sf_code=" + objSf_Code + "&div_code=" + objDivCode + "&d_code=" + toMail.Split('~')[1].ToString() + "&flag=2&link=" + schedule.Split('^')[3].ToString() + "&id=" + schedule.Split('^')[2].ToString();
                                string docUrl_No = host + "/Meetings.aspx?sf_code=" + objSf_Code + "&div_code=" + objDivCode + "&d_code=" + toMail.Split('~')[1].ToString() + "&flag=3&link=" + schedule.Split('^')[3].ToString() + "&id=" + schedule.Split('^')[2].ToString();
                                string docUrl_Att = host + "/Meetings.aspx?sf_code=" + objSf_Code + "&div_code=" + objDivCode + "&d_code=" + toMail.Split('~')[1].ToString() + "&flag=4&link=" + schedule.Split('^')[3].ToString() + "&id=" + schedule.Split('^')[2].ToString();

                                //mm.Subject = subject;
                                //mm.Body = content.Replace("#joinWebUrl", docUrl_Att) + "<div style='margin-top: 0px; margin-bottom: 0px; font-weight: bold;'><div style='font-size: 12px;'>&nbsp;</div><span style='font-size: 14px; color: #252424;'>Click on the appropriate response</span> <a class='me-email-headline' style='font-size: 14px; font-family: Segoe UI Semibold,Segoe UI,Helvetica Neue,Helvetica,Arial,sans-serif; text-decoration: underline; color: #6264a7;' href='" + docUrl_Yes + "' target='_blank' rel='noreferrer noopener'>Yes</a> | <a class='me-email-headline' style='font-size: 14px; font-family: Segoe UI Semibold,Segoe UI,Helvetica Neue,Helvetica,Arial,sans-serif; text-decoration: underline; color: #6264a7;' href='" + docUrl_MB + "' target='_blank' rel='noreferrer noopener'>Maybe</a> | <a class='me-email-headline' style='font-size: 14px; font-family: Segoe UI Semibold,Segoe UI,Helvetica Neue,Helvetica,Arial,sans-serif; text-decoration: underline; color: #6264a7;' href='" + docUrl_No + "' target='_blank' rel='noreferrer noopener'>No</a></div>";
                                //mm.IsBodyHtml = true;
                                //SmtpClient smtp = new SmtpClient();
                                //smtp.Host = "smtpout.secureserver.net";
                                //smtp.EnableSsl = true;
                                //NetworkCredential NetworkCred = new NetworkCredential(fromMail, "Pass@123");
                                //smtp.UseDefaultCredentials = true;
                                //smtp.Credentials = NetworkCred;
                                //smtp.Port = 25;
                                //smtp.Send(mm);

                                SqlCommand cmd1 = new System.Data.SqlClient.SqlCommand("MST_Meeting_Mail", conn);
                                cmd1.CommandType = System.Data.CommandType.StoredProcedure;
                                cmd1.Parameters.Add("@subject", SqlDbType.NVarChar).Value = subject;
                                cmd1.Parameters.Add("@bodyContent", SqlDbType.NVarChar).Value = content.Replace("#joinWebUrl", docUrl_Att) + "<div style='margin-top: 0px; margin-bottom: 0px; font-weight: bold;'><div style='font-size: 12px;'>&nbsp;</div><span style='font-size: 14px; color: #252424;'>Click on the appropriate response</span> <a class='me-email-headline' style='font-size: 14px; font-family: Segoe UI Semibold,Segoe UI,Helvetica Neue,Helvetica,Arial,sans-serif; text-decoration: underline; color: #6264a7;' href='" + docUrl_Yes + "' target='_blank' rel='noreferrer noopener'>Yes</a> | <a class='me-email-headline' style='font-size: 14px; font-family: Segoe UI Semibold,Segoe UI,Helvetica Neue,Helvetica,Arial,sans-serif; text-decoration: underline; color: #6264a7;' href='" + docUrl_MB + "' target='_blank' rel='noreferrer noopener'>Maybe</a> | <a class='me-email-headline' style='font-size: 14px; font-family: Segoe UI Semibold,Segoe UI,Helvetica Neue,Helvetica,Arial,sans-serif; text-decoration: underline; color: #6264a7;' href='" + docUrl_No + "' target='_blank' rel='noreferrer noopener'>No</a></div>";
                                cmd1.Parameters.Add("@mailto", SqlDbType.VarChar).Value = toMailID;

                                conn.Open();
                                cmd1.ExecuteNonQuery();
                                conn.Close();
                            //}
                        }
                    }
                }

                SqlCommand cmd = new System.Data.SqlClient.SqlCommand("MST_Meeting_Upd", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add("@Div_Code", SqlDbType.VarChar).Value = objDivCode;
                cmd.Parameters.Add("@Sf_Code", SqlDbType.VarChar).Value = objSf_Code;
                cmd.Parameters.Add("@subject", SqlDbType.VarChar).Value = subject;
                cmd.Parameters.Add("@schedule", SqlDbType.NVarChar).Value = schedule;
                cmd.Parameters.Add("@content", SqlDbType.VarChar).Value = contentCopy;
                cmd.Parameters.Add("@recipient", SqlDbType.VarChar).Value = recipient;
                cmd.Parameters.Add("@Participant_Type", SqlDbType.VarChar).Value = "D";
                cmd.Parameters.Add("@Joint_Work_Flag", SqlDbType.TinyInt).Value = Convert.ToInt32(Joint_Work_Flag);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                if (Joint_Work_Flag == "1")
                {
                    string[] toMailsMGR = recipientMGR.Split('^');
                    foreach (string toMailMGR in toMailsMGR)
                    {
                        string toMailID = toMailMGR.Split('~')[0].ToString();
                        if (toMailID != "")
                        {
                            if (IsValid(toMailMGR))
                            {
                                //string fromMail = "contact@agnenewvision.in";
                                //using (MailMessage mm1 = new MailMessage(fromMail, toMailID))
                                //{
                                    string docUrl_Att = host + "/Meetings.aspx?sf_code=" + objSf_Code + "&div_code=" + objDivCode + "&d_code=" + toMailMGR.Split('~')[1].ToString() + "&flag=4&link=" + schedule.Split('^')[3].ToString() + "&id=" + schedule.Split('^')[2].ToString();

                                    //mm1.Subject = subject;
                                    //mm1.Body = contentMGR.Replace("#joinWebUrl", docUrl_Att);
                                    ////+ "<div style='margin-top: 0px; margin-bottom: 0px; font-weight: bold;'><div style='font-size: 12px;'>&nbsp;</div><span style='font-size: 14px; color: #252424;'>Click on the appropriate response</span> <a class='me-email-headline' style='font-size: 14px; font-family: Segoe UI Semibold,Segoe UI,Helvetica Neue,Helvetica,Arial,sans-serif; text-decoration: underline; color: #6264a7;' href='" + docUrl_Yes + "' target='_blank' rel='noreferrer noopener'>Yes</a> | <a class='me-email-headline' style='font-size: 14px; font-family: Segoe UI Semibold,Segoe UI,Helvetica Neue,Helvetica,Arial,sans-serif; text-decoration: underline; color: #6264a7;' href='" + docUrl_MB + "' target='_blank' rel='noreferrer noopener'>Maybe</a> | <a class='me-email-headline' style='font-size: 14px; font-family: Segoe UI Semibold,Segoe UI,Helvetica Neue,Helvetica,Arial,sans-serif; text-decoration: underline; color: #6264a7;' href='" + docUrl_No + "' target='_blank' rel='noreferrer noopener'>No</a></div>";
                                    //mm1.IsBodyHtml = true;
                                    //SmtpClient smtp = new SmtpClient();
                                    //smtp.Host = "smtpout.secureserver.net";
                                    //smtp.EnableSsl = true;
                                    //NetworkCredential NetworkCred = new NetworkCredential(fromMail, "Pass@123");
                                    //smtp.UseDefaultCredentials = true;
                                    //smtp.Credentials = NetworkCred;
                                    //smtp.Port = 25;
                                    //smtp.Send(mm1);
                                //}

                                    SqlCommand cmd3 = new System.Data.SqlClient.SqlCommand("MST_Meeting_Mail", conn);
                                    cmd3.CommandType = System.Data.CommandType.StoredProcedure;
                                    cmd3.Parameters.Add("@subject", SqlDbType.NVarChar).Value = subject;
                                    cmd3.Parameters.Add("@bodyContent", SqlDbType.NVarChar).Value = contentMGR.Replace("#joinWebUrl", docUrl_Att);
                                    cmd3.Parameters.Add("@mailto", SqlDbType.VarChar).Value = toMailMGR;

                                    conn.Open();
                                    cmd3.ExecuteNonQuery();
                                    conn.Close();
                            }
                        }

                        SqlCommand cmd2 = new System.Data.SqlClient.SqlCommand("MST_Meeting_Upd", conn);
                        cmd2.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd2.Parameters.Add("@Div_Code", SqlDbType.VarChar).Value = objDivCode;
                        cmd2.Parameters.Add("@Sf_Code", SqlDbType.VarChar).Value = objSf_Code;
                        cmd2.Parameters.Add("@subject", SqlDbType.VarChar).Value = subject;
                        cmd2.Parameters.Add("@schedule", SqlDbType.VarChar).Value = schedule;
                        cmd2.Parameters.Add("@content", SqlDbType.VarChar).Value = contentCopy;
                        cmd2.Parameters.Add("@recipient", SqlDbType.VarChar).Value = recipientMGR;
                        cmd2.Parameters.Add("@Participant_Type", SqlDbType.VarChar).Value = "M";
                        cmd2.Parameters.Add("@Joint_Work_Flag", SqlDbType.TinyInt).Value = Convert.ToInt32(Joint_Work_Flag);

                        conn.Open();
                        cmd2.ExecuteNonQuery();
                        conn.Close();
                    }
                }

                string toMailIDMR = recipientMR.Split('~')[0].ToString();
                if (toMailIDMR != "")
                {
                    if (IsValid(toMailIDMR))
                    {
                        //string fromMail = "contact@agnenewvision.in";
                        //using (MailMessage mm2 = new MailMessage(fromMail, toMailIDMR))
                        //{
                            string docUrl_Att = host + "/Meetings.aspx?sf_code=" + objSf_Code + "&div_code=" + objDivCode + "&d_code=" + objSf_Code + "&flag=0&link=" + schedule.Split('^')[3].ToString() + "&id=" + schedule.Split('^')[2].ToString();

                            //mm2.Subject = subject;
                            //mm2.Body = contentMR.Replace("#joinWebUrl", docUrl_Att);
                            //mm2.IsBodyHtml = true;
                            //SmtpClient smtp = new SmtpClient();
                            //smtp.Host = "smtpout.secureserver.net";
                            //smtp.EnableSsl = true;
                            //NetworkCredential NetworkCred = new NetworkCredential(fromMail, "Pass@123");
                            //smtp.UseDefaultCredentials = true;
                            //smtp.Credentials = NetworkCred;
                            //smtp.Port = 25;
                            //smtp.Send(mm2);
                            
                            SqlCommand cmd4 = new System.Data.SqlClient.SqlCommand("MST_Meeting_Mail", conn);
                            cmd4.CommandType = System.Data.CommandType.StoredProcedure;
                            cmd4.Parameters.Add("@subject", SqlDbType.NVarChar).Value = subject;
                            cmd4.Parameters.Add("@bodyContent", SqlDbType.NVarChar).Value = contentMR.Replace("#joinWebUrl", docUrl_Att);
                            cmd4.Parameters.Add("@mailto", SqlDbType.VarChar).Value = toMailIDMR;

                            conn.Open();
                            cmd4.ExecuteNonQuery();
                            conn.Close();
                            
                        //}
                    }
                }
            }
            else
            {
                foreach (string toMail in toMails)
                {
                    string toMailID = toMail.Split('~')[0].ToString();
                    if (toMailID != "")
                    {
                        if (IsValid(toMail))
                        {
                            //string fromMail = "contact@agnenewvision.in";
                            //using (MailMessage mm = new MailMessage(fromMail, toMailID))
                            //{
                            //    mm.Subject = subject;
                            //    mm.Body = content.Replace("d_codeVal", toMail.Split('~')[1].ToString());
                            //    mm.IsBodyHtml = true;
                            //    SmtpClient smtp = new SmtpClient();
                            //    smtp.Host = "smtpout.secureserver.net";
                            //    smtp.EnableSsl = true;
                            //    NetworkCredential NetworkCred = new NetworkCredential(fromMail, "Pass@123");
                            //    smtp.UseDefaultCredentials = true;
                            //    smtp.Credentials = NetworkCred;
                            //    smtp.Port = 25;
                            //    smtp.Send(mm);

                                SqlCommand cmd5 = new System.Data.SqlClient.SqlCommand("MST_Meeting_MailConstant", conn);
                                cmd5.CommandType = System.Data.CommandType.StoredProcedure;
                                cmd5.Parameters.Add("@subject", SqlDbType.NVarChar).Value = subject;
                                cmd5.Parameters.Add("@bodyContent", SqlDbType.NVarChar).Value = content.Replace("d_codeVal", toMail.Split('~')[1].ToString());
                                cmd5.Parameters.Add("@mailto", SqlDbType.VarChar).Value = toMail.Split('~')[0].ToString();
                                cmd5.Parameters.Add("@drcd", SqlDbType.VarChar).Value = toMail.Split('~')[1].ToString();

                                conn.Open();
                                cmd5.ExecuteNonQuery();
                                conn.Close();
                            //}
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public bool IsValid(string emailaddress)
    {
        try
        {
            MailAddress m = new MailAddress(emailaddress);

            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
}