using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Web.Services;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.Script.Services;
using System.Globalization;

public partial class TpValidate : System.Web.UI.Page
{
    string sftype;
    string div_code;
    string sf_code;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    int time;
    int lvl = 0;
    string pn = "";
    DateTimeFormatInfo mfi = new DateTimeFormatInfo();
    protected void Page_Load(object sender, EventArgs e)
    {
        // menu1.FindControl("btnHome").Visible = false;
        //  menu1.FindControl("pnlQueries").Visible = true;
        pn = Request.QueryString["n"];
        LblUser.Text = "Welcome " + Session["sf_name"] + " - " + Session["Designation_Short_Name"] + " - " + Session["Sf_HQ"];
        div_code = Session["div_code"].ToString();
        sf_code = Session["sf_code"].ToString();
        lbldiv_name.Text = Session["div_name"].ToString();
        sftype = Session["sf_type"].ToString();
        ServerStartTime = DateTime.Now;
        if (!Page.IsPostBack)
        {

            using (SqlConnection connection = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString))
            {
                //Click here to Prepare Your Tour Plan for the Month of December 2023
                if (connection.State == ConnectionState.Closed) connection.Open();
                SqlCommand command = connection.CreateCommand();
                SqlTransaction transaction;
                transaction = connection.BeginTransaction();
                command.Connection = connection;
                command.Transaction = transaction;

                //command.CommandText = "Select lvl from (Select count(Sf_Code)sf,0 lvl from Mas_Salesforce where Sf_Code = '" + sf_code + "' and sf_type = 1 union Select count(Sf_Code)sf,1 lvl from Mas_Salesforce where sf_type = 1 and Reporting_To_SF in (Select Sf_Code from Mas_Salesforce where Sf_Code = '" + sf_code + "' and sf_type = 2) union Select count(Sf_Code)sf,2 lvl from Mas_Salesforce where sf_type = 1 and Reporting_To_SF in (Select Sf_Code from Mas_Salesforce where sf_type = 2 and Reporting_To_SF in (Select Sf_Code from Mas_Salesforce where Sf_Code = '" + sf_code + "' and sf_type = 2))) as q where sf> 0";
                command.CommandText = "Select Report_Level,Type from mas_sf_designation where Division_Code = '" + div_code + "' and Designation_Short_Name in (Select sf_Designation_Short_Name from Mas_Salesforce where Sf_Code = '" + sf_code + "')";
                SqlDataAdapter da = new SqlDataAdapter(command);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    if(dt.Rows[0][1].ToString() == "1")
                    {
                        lvl = 0;
                        hlvl.Value = "0";
                    }
                    else
                    { 
                        if (dt.Rows[0][0] != DBNull.Value)
                        {
                            lvl = Convert.ToInt32(dt.Rows[0][0]);
                            hlvl.Value = lvl.ToString();
                        }
                        else
                        {
                            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Designation Level Not Fixed');</script>");
                            Response.Redirect("~/Index.aspx");
                            Response.End();
                        }
                    }
                }
                
                //if(hlvl.Value=="0")
                //{
                //    disp_mr.Visible = true;
                //    disp_mgr.Visible = false;
                //}
                //else
                //{
                //    disp_mr.Visible = false;
                //    disp_mgr.Visible = true;
                //}

                int cmon = DateTime.Now.Month;
                int cyr = DateTime.Now.Year;
                int dy = DateTime.Now.Day;
                int mon_pre = 0;
                int yr_pre = 0;
                int mon_nxt = 0;
                int yr_nxt = 0;
                int mon_nxt_two = 0;
                int yr_nxt_two = 0;

                //if (cmon == 12)
                //{
                //    mon_nxt = 1;
                //    mon_nxt_two = 2;
                //    yr_nxt = cyr + 1;
                //    yr_nxt_two = cyr + 1;
                //}
                //else
                //{
                //    if (cmon == 11)
                //    {
                //        mon_nxt = cmon + 1;
                //        yr_nxt = cyr;

                //        mon_nxt_two = 1;
                //        yr_nxt_two = cyr + 1;
                //    }
                //    else
                //    {
                //        mon_nxt = cmon + 1;
                //        yr_nxt = cyr;
                //        mon_nxt_two = cmon + 2;
                //        yr_nxt_two = cyr;
                //    }
                //}
                //if (cmon == 1)
                //{
                //    mon_pre = 12;
                //    yr_pre = cyr - 1;
                //}
                //else
                //{
                //    mon_pre = cmon - 1;
                //    yr_pre = cyr;
                //}

                command.CommandText = "SELECT Month(DATEADD(month, -1, GETDATE())),Year(DATEADD(month, -1, GETDATE())),Month(DATEADD(month, 0, GETDATE())),Year(DATEADD(month, 0, GETDATE())),Month(DATEADD(month, 1, GETDATE())),Year(DATEADD(month, 1, GETDATE())),Month(DATEADD(month, 2, GETDATE())),Year(DATEADD(month, 2, GETDATE())) ";
                da = new SqlDataAdapter(command);
                dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    mon_pre = Convert.ToInt32(dt.Rows[0][0]);
                    yr_pre = Convert.ToInt32(dt.Rows[0][1]);
                    cmon = Convert.ToInt32(dt.Rows[0][2]);
                    cyr = Convert.ToInt32(dt.Rows[0][3]);
                    mon_nxt = Convert.ToInt32(dt.Rows[0][4]);
                    yr_nxt = Convert.ToInt32(dt.Rows[0][5]);
                    mon_nxt_two = Convert.ToInt32(dt.Rows[0][6]);
                    yr_nxt_two = Convert.ToInt32(dt.Rows[0][7]);
                }

                int tmn = 0;
                int tyr = 0;
                bool appstus = false;
                command.CommandText = "select mon,yr from ( select Month(Max(Tour_Date))mon,Year(Max(Tour_Date))yr from trans_tp where SF_Code = '" + sf_code + "') as q where mon is not null and  yr is not null  ";
                da = new SqlDataAdapter(command);
                dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    tmn = Convert.ToInt32(dt.Rows[0][0]);
                    tyr = Convert.ToInt32(dt.Rows[0][1]);
                }
                else
                {
                    Redirect();
                }

                if (hlvl.Value == "0")
                {
                    if ((tyr == yr_nxt_two && tmn == mon_nxt_two) || ((tyr == yr_nxt && tmn == mon_nxt) && (dy == 1 || dy == 2)))
                    {
                        Redirect();
                    }
                    else if ((tyr == yr_nxt && tmn == mon_nxt) && (dy >= 3 && dy <= 25))
                    {
                        Redirect();
                    }
                    else if ((tyr == yr_nxt && tmn == mon_nxt) && (dy >= 26))
                    {
                        disp_mr.Visible = true;
                        btnHome.Visible = true;
                    }
                    else if ((dy == 1 || dy == 2) && (tyr == cyr && tmn == cmon))
                    {
                        //Response.Write(cmon);
                        //Response.Write(cyr);
                        //Response.End();
                        disp_mr.Visible = true;
                        btnHome.Visible = true;
                    }
                    else if ((dy >= 26 || dy == 1 || dy == 2) && (tyr == cyr && tmn == cmon))
                    {
                        //Response.Write(cmon);
                        //Response.Write(cyr);
                        //Response.End();
                        disp_mr.Visible = true;
                        btnHome.Visible = false;
                    }
                    else
                    {
                        disp_mr.Visible = true;
                        btnHome.Visible = false;
                    }
                }
                else if (hlvl.Value == "1")
                {
                    if ((tyr == yr_nxt && tmn == mon_nxt) || (tyr == yr_nxt_two && tmn == mon_nxt_two))
                    {
                        Redirect();
                    }
                    else if ((dy < 3) && (tyr == cyr && tmn == cmon))
                    {
                        Redirect();
                    }
                    else if ((dy >= 3 && dy <= 7) && (tyr == cyr && tmn == cmon))
                    {
                        disp_mgr.Visible = true;
                        btnHome.Visible = true;
                        //
                        if (pn == "h"){
                            Redirect();
                        }
                    }
                    else
                    {
                        disp_mgr.Visible = true;
                        btnHome.Visible = false;
                        //
                        if (pn != "h"){
                            Redirect();
                        }
                    }
                }
                else if (hlvl.Value == "2" || hlvl.Value == "3")
                {
                    if ((tyr == yr_nxt && tmn == mon_nxt) || (tyr == yr_nxt_two && tmn == mon_nxt_two))
                    {
                        Redirect();
                    }
                    else if ((dy < 8) && (tyr == cyr && tmn == cmon))
                    {
                        Redirect();
                    }
                    else if ((dy >= 8 && dy <= 12) && (tyr == cyr && tmn == cmon))
                    {
                        disp_mgr.Visible = true;
                        btnHome.Visible = true ;
                        //
                        if (pn == "h"){
                            Redirect();
                        }
                    }
                    else
                    {
                        disp_mgr.Visible = true;
                        btnHome.Visible = false;
                        //
                        if(pn!= "h") { 
                        Redirect();
                        }
                    }
                }
                else
                {
                    Redirect();
                }
                 
                //        //command.CommandText = "select Sf_Code from Screen_Lock_TP_Release_Status where SF_Code = '" + sf_code + "' and Tp_Release_Month='"+ mon_nxt + "' and Tp_Release_Year='"+ yr_nxt + "' and RFlag=1 ";
                //        command.CommandText = "select Sf_Code from Screen_Lock_TP_Release_Status where SF_Code = '" + sf_code + "' and Tp_Release_Month='" + mon_nxt + "' and Tp_Release_Year='" + yr_nxt + "' ";
                //        da = new SqlDataAdapter(command);
                //        dt = new DataTable();
                //        da.Fill(dt);
                //        if (dt.Rows.Count > 0)
                //        {
                //            Redirect();
                //        }
                //        else {
                //            //tplock(1,2012);
                //        }
                // 
                transaction.Commit();
                connection.Close();
            }
        }
    }
    private void tplock(int mon,int yr)
    {
        using (SqlConnection connection = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString))
        {
            //Click here to Prepare Your Tour Plan for the Month of December 2023
            if (connection.State == ConnectionState.Closed) connection.Open();
            SqlCommand command = connection.CreateCommand();
            SqlTransaction transaction;
            transaction = connection.BeginTransaction();
            command.Connection = connection;
            command.Transaction = transaction;

            command.CommandText = " insert into Screen_Lock_TP_Release_Status (Sf_Code,Tp_Release_Month,Tp_Release_Year,Division_Code,RFlag,Crdt) values('" + sf_code + "','" + mon + "','" + yr + "','" + div_code + "',0,getdate()) ";
            command.ExecuteNonQuery();

            command.CommandText = " update Screen_Lock set TP_Lock='1' where SF_Code='" + sf_code + "' ";
            command.ExecuteNonQuery();

            lbldisp.Visible = true;
            lbldisp.Text = "<font size=4>" + mfi.GetMonthName(Convert.ToInt32(mon)).ToString() + "-" + yr + "   TP has Been Locked Kindly Contact Admin &nbsp;&nbsp;&nbsp;&nbsp;<a href='MasterFiles/Mails/Mail_Head.aspx?MailTp=Mail'>Mail</a></font>";

            transaction.Commit();
            connection.Close();
        }
    }
    private void Redirect()
    {
        if (sftype == "1")
        {
            Server.Transfer("~/Default_MR.aspx");
        }
        else {
            //from mgr_index.aspx.cs
            if(pn== "h")
            {
                Server.Transfer("~/MGR_Dashboard.aspx");
                
            }
            else
            {
                Server.Transfer("~/Default_MGR.aspx");
            }
        }
        Response.End();
    }
    protected override void OnLoadComplete(EventArgs e)
    {
        ServerEndTime = DateTime.Now;
        TrackPageTime();//It will give you page load time  
    }

    public void TrackPageTime()
    {
        TimeSpan serverTimeDiff = ServerEndTime.Subtract(ServerStartTime);
        time = serverTimeDiff.Minutes;
    }
    protected void btnHome_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        //Response.Redirect(Session["backurl"].ToString());
        if (hlvl.Value == "0")
        {
            Server.Transfer("~/Default_MR.aspx");
        } else
        {
            Server.Transfer("~/Default_MGR.aspx");
        }
    }
    protected void btnLogout_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        Response.Redirect("~/Index.aspx");
    }
}
