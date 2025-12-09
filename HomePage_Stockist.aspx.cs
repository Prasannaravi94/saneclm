using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Bus_EReport;
using System.Data;
using System.Data.SqlClient;

public partial class HomePage_Stockist : System.Web.UI.Page
{
    string sfCode = string.Empty;
    string from_month = string.Empty;
    string to_month = string.Empty;
    DataSet dsAdmin = null;
    DataSet dsSalesForce = null;
    DataSet dsAdm = null;
    DataSet dsAdmNB = null;
    DataSet dsTP = null;
    int month;
    int year;
    int Count;
    int tp_mon;
    string from_yr = string.Empty;
    int from_yr2;
    string type = string.Empty;
    string next_year = string.Empty;
    int next_year2;
    int next_month;
    DataSet dsImage_FF = new DataSet();
    string div_code = string.Empty;
    string enddate = string.Empty;
    string div_name = string.Empty;
    DataSet dsImage = new DataSet();
    string exp = string.Empty;
    DataSet dsTp = null;
    DataSet dsDesig = null;
    DataSet dsTp2 = null;
    int time;
    int tp_month4;
    string from_year = string.Empty;
    int from_year2;
    int next_month4;
    int to_year2;
    string to_year = string.Empty;
    DataSet dsLogin = null;
    string txtUserName = string.Empty;
    string txtPassWord = string.Empty;
    string Month = string.Empty;
    string Year = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            LblUser.Text = "Welcome " + Session["sf_name"] + " - " + Session["Designation_Short_Name"] + " - " + Session["Sf_HQ"];
            sfCode = Session["sf_code"].ToString();
            div_code = Session["div_code"].ToString();
            lbldiv_name.Text = Session["div_name"].ToString();
            exp = Request.QueryString["exp"].ToString();
            //txtUserName = Request.QueryString["txtUserName"].ToString();
            //txtPassWord = Request.QueryString["txtPassWord"].ToString();
            Month = Request.QueryString["Month"].ToString();
            Year = Request.QueryString["Year"].ToString();

            if (!Page.IsPostBack)
            {
                //BindImage();
                BindImage1();
                BindImage_FieldForce();
            }


            DateTime dat = DateTime.Now;
            dat = dat.AddMonths(-1);
            int last_month = dat.Month;
            int Yearr = dat.Year;
            if (exp == "1")
            {
                DateTime dt = DateTime.Now;
                int day = dt.Day;
                enddate = Request.QueryString["enddate"].ToString();
                if (day == Convert.ToInt16(enddate))
                {
                    lblblink.Visible = true;
                    lblalert.Visible = true;
                }


                btnNext.Visible = true;
            }
            else
            {
                btnNext.Visible = false;
            }


            System.Globalization.DateTimeFormatInfo mfi = new
            System.Globalization.DateTimeFormatInfo();
            string strlastmonth = mfi.GetMonthName(last_month).ToString();

            clicktp.Text = "Click here to Submit Your Secondary Sale Entry for the Month of" + "<span style='color:red'> " + strlastmonth + " " + Yearr + "</span>";
        }
        catch (Exception ex)
        {
            Response.Redirect("https://www.saneclm.info//Index.aspx");
            Response.Write(ex.Message);
        }
    }

    private void BindImage1()
    {
        div_code = Session["div_code"].ToString();

        if (div_code.Contains(','))
        {
            div_code = div_code.Remove(div_code.Length - 1);
        }
        SqlConnection con = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
        con.Open();
        SqlCommand cmd = new SqlCommand("select FilePath,subject from Mas_HomePage_Image where Division_Code = '" + div_code + "'", con);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        //  DataSet dsImage = new DataSet();
        da.Fill(dsImage);
        con.Close();

    }



    private void BindImage()
    {
        SqlConnection con = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
        con.Open();
        SqlCommand cmd = new SqlCommand("select FilePath,subject from Mas_HomePage_Image where Division_Code = '" + div_code + "'", con);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);
        con.Close();
        //DataList1.DataSource = ds;
        //DataList1.DataBind();
    }

    private void BindImage_FieldForce()
    {
        SqlConnection con = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
        con.Open();
        SqlCommand cmd = new SqlCommand("select FilePath from Mas_HomeImage_FieldForce where Sf_Code='" + sfCode + "' ", con);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        da.Fill(dsImage_FF);
        con.Close();
    }

    protected void btnHome_Click(object sender, EventArgs e)
    {
        //Response.Redirect("");
        if (Session["sf_type"].ToString() == "1") // MR Login
        {
            AdminSetup adm = new AdminSetup();
            dsAdmin = adm.Get_Quote_Home(Session["div_code"].ToString());
            AdminSetup admin = new AdminSetup();
            dsAdm = admin.Get_Flash_News_Home(Session["div_code"].ToString());
            AdminSetup adm_Nb = new AdminSetup();
            dsAdmNB = adm_Nb.Get_Notice_Home(Session["div_code"].ToString());
            SalesForce sf = new SalesForce();
            dsSalesForce = sf.getFieldForce_Birth(Session["sf_code"].ToString(), Session["div_code"].ToString());
            BindImage_FieldForce();
            BindImage1();

            int Count;

            Count = admin.get_Mail_MR_MGR_Count(Session["sf_code"].ToString());

            /*    TP_New tpp = new TP_New();
                DataSet dsExp = tpp.get_tpdcrstartdate_forexpense(sfCode);

                DateTime tpdcr_startdate = Convert.ToDateTime(dsExp.Tables[0].Rows[0][0].ToString());
                string sMonthName3 = tpdcr_startdate.ToString();

                string tpdcr_start = tpdcr_startdate.ToString("MMM");

                string tpdcr_start2 = tpdcr_startdate.ToString();

                string[] tpdcr_start3 = tpdcr_start2.Split('/');

                tp_month4 = Convert.ToInt32(tpdcr_start3[1]);
                from_year = tpdcr_start3[2];
                from_year2 = Convert.ToInt16(from_year.Substring(0, 4));

                DateTime date = DateTime.Now;
                int dayy = date.Day;
                int curr_mon = date.Month;
                int curr_yr = date.Year;

                if (tp_month4 == curr_mon && from_year2 == curr_yr)
                {

                }
                else
                {
                    TP_New tp_new2 = new TP_New();
                    DataSet dsExpense = new DataSet();
                    dsExpense = tp_new2.get_Expense_Range(div_code);

                    if (dsExpense.Tables[0].Rows.Count > 0)
                    {
                        if (dsExpense.Tables[0].Rows[0][0].ToString() != "")
                        {
                            DateTime dt = DateTime.Now;
                            int day = dt.Day;
                            int curr_month = dt.Month;
                            int curr_year = dt.Year;

                            var now = DateTime.Now;
                            var startOfMonth = new DateTime(now.Year, now.Month, 1);
                            var DaysInMonth = DateTime.DaysInMonth(now.Year, now.Month);
                            var lastDay_curr_mon = new DateTime(now.Year, now.Month, DaysInMonth);


                            int exp_start = Convert.ToInt16(dsExpense.Tables[0].Rows[0].ItemArray.GetValue(0).ToString());
                            int exp_end = Convert.ToInt16(dsExpense.Tables[0].Rows[0].ItemArray.GetValue(1).ToString());

                            if (exp_start != 0 && exp_end != 0)
                            {
                                if (exp_start <= day && exp_end >= day)
                                {
                                    DateTime dat = DateTime.Now;
                                    dat = dat.AddMonths(-1);
                                    int last_month = dat.Month;
                                    int Yearr = dat.Year;

                                    TP_New tt = new TP_New();
                                    bool isExp = false;
                                    isExp = tt.IsExpChk_lastMonth(sfCode, div_code, last_month, Yearr);//chk current month tp

                                    if (isExp == false)
                                    {
                                        //ViewState["txtUserName"] = txtUserName.Text;
                                        //ViewState["txtPassWord"] = txtPassWord.Text;
                                        Response.Redirect("~/HomePage_Expense.aspx?exp=" + "1" + "&txtUserName=" + txtUserName + "&txtPassWord=" + txtPassWord+ "&enddate=" + exp_end);
                                    }
                                }
                                else if (exp_end <= DaysInMonth && exp_end <= day)
                                {
                                    DateTime dat = DateTime.Now;
                                    dat = dat.AddMonths(-1);
                                    int last_month = dat.Month;
                                    int Yearr = dat.Year;

                                    TP_New tt = new TP_New();
                                    bool isExp = false;
                                    isExp = tt.IsExpChk_lastMonth(sfCode, div_code, last_month, Yearr);//chk current month tp

                                    if (isExp == false)
                                    {
                                        Response.Redirect("~/HomePage_Expense.aspx?exp=" + "2" + "&txtUserName=" + txtUserName + "&txtPassWord=" + txtPassWord);
                                    }
                                }
                            }
                        }
                    }


                }
                */


            DateTime dtDate = new DateTime(Convert.ToInt16(2016), Convert.ToInt16(DateTime.Now.Month.ToString()), 2);
            string sMonthName = dtDate.ToString("MMM");
            TP_New tp = new TP_New();
            DataSet dsTP = new DataSet();
            // dsTP = tp.get_TP_Active_Date_New_Index(sf_code);

            dsTP = tp.get_lastTPdate_forTpValida(sfCode, div_code);



            DateTime dtDate1 = Convert.ToDateTime(dsTP.Tables[0].Rows[0][0].ToString());
            string sMonthName1 = dtDate1.ToString();

            string tp_month = dtDate1.ToString("MMM");

            string tp_month1 = dtDate1.ToString();

            string[] tp_month3 = tp_month1.Split('/');

            tp_month4 = Convert.ToInt32(tp_month3[1]);
            from_year = tp_month3[2];
            from_year2 = Convert.ToInt16(from_year.Substring(0, 4));


            string next_month1 = DateTime.Now.AddMonths(1).ToString();

            string[] next_month2 = next_month1.Split('/');

            next_month4 = Convert.ToInt32(next_month2[1]);
            to_year = next_month2[2];
            to_year2 = Convert.ToInt16(to_year.Substring(0, 4));

            string Current_month = DateTime.Now.Month.ToString("MMM");
            string next_month = DateTime.Now.AddMonths(1).ToString("MMM");


            dsTp = adm.chk_tpbasedsystem_MR(div_code);

            //if (dsTp.Tables[0].Rows.Count > 0)
            //{
            if (dsTp.Tables[0].Rows[0]["TpBased"].ToString() == "0")
            {
                UserLogin ul = new UserLogin();
                dsLogin = ul.Process_Login(txtUserName, txtPassWord);

                if (dsLogin.Tables[0].Rows.Count > 0)
                {

                    AdminSetup ad = new AdminSetup();
                    dsDesig = ad.chkRange_tpbased(div_code, Convert.ToInt16(dsLogin.Tables[0].Rows[0]["Designation_Code"].ToString()));
                    if (dsDesig.Tables[0].Rows.Count > 0)
                    {

                        if (dsDesig.Tables[0].Rows[0][0].ToString() != "")
                        {
                            int startdate = Convert.ToInt16(dsDesig.Tables[0].Rows[0].ItemArray.GetValue(0).ToString());
                            int enddate = Convert.ToInt16(dsDesig.Tables[0].Rows[0].ItemArray.GetValue(1).ToString());

                            DateTime dt = DateTime.Now;
                            int day = dt.Day;
                            int curr_month = dt.Month;
                            int curr_year = dt.Year;

                            if (startdate != 0 && enddate != 0 && startdate != -1 && enddate != -1)
                            {

                                var now = DateTime.Now;
                                var startOfMonth = new DateTime(now.Year, now.Month, 1);
                                var DaysInMonth = DateTime.DaysInMonth(now.Year, now.Month);
                                var lastDay_curr_mon = new DateTime(now.Year, now.Month, DaysInMonth);


                                if (startdate <= day && enddate >= day)
                                {
                                    int iReturn = -1; TP_New tp_new = new TP_New();
                                    bool isRepSt = false;
                                    DataSet dsReject = new DataSet();


                                    if (tp_month4 == curr_month && from_year2 == curr_year)
                                    {
                                        dsReject = tp_new.IsTpChk_Rejection(sfCode, div_code);//chk rejection


                                        if (dsReject.Tables[0].Rows.Count > 0)
                                        {
                                            Response.Redirect("~/Homepage_TpValidate.aspx?type=" + "4" + "&RejectMonth=" + dsReject.Tables[0].Rows[0]["tour_Month"].ToString() + "&RejectYear=" + dsReject.Tables[0].Rows[0]["Tour_Year"].ToString() + "&RejectMGR=" + dsReject.Tables[0].Rows[0]["Tp_Approval_MGR"].ToString());

                                        }
                                        else
                                        {

                                            isRepSt = tp_new.IsTpChk_NextMonth(sfCode, div_code, curr_month, curr_year);//chk current month tp

                                            if (isRepSt == false)
                                            {
                                                Response.Redirect("~/Homepage_TpValidate.aspx?type=3");
                                            }
                                            else
                                            {
                                                isRepSt = tp_new.IsTpChk_NextMonth(sfCode, div_code, next_month4, to_year2);

                                                if (isRepSt == false)
                                                {
                                                    string tp_date = "1" + "-" + next_month4.ToString() + "-" + to_year2.ToString();



                                                    iReturn = tp.insertDelete_tpdate_tpvalidation(sfCode, div_code, Convert.ToDateTime(lastDay_curr_mon));

                                                    iReturn = tp.update_tpdate_tpvalidation(sfCode, Convert.ToDateTime(tp_date));
                                                    if (iReturn > 0)
                                                    {
                                                        //Response.Redirect("MasterFiles/MR/TourPlan.aspx");
                                                        Response.Redirect("~/Homepage_TpValidate.aspx?type=" + "1" + "&enddate=" + enddate);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {


                                        dsReject = tp_new.IsTpChk_Rejection(sfCode, div_code);//chk rejection


                                        if (dsReject.Tables[0].Rows.Count > 0)
                                        {
                                            Response.Redirect("~/Homepage_TpValidate.aspx?type=" + "4" + "&RejectMonth=" + dsReject.Tables[0].Rows[0]["tour_Month"].ToString() + "&RejectYear=" + dsReject.Tables[0].Rows[0]["Tour_Year"].ToString() + "&RejectMGR=" + dsReject.Tables[0].Rows[0]["Tp_Approval_MGR"].ToString());
                                        }
                                        else
                                        {
                                            isRepSt = tp_new.IsTpChk_NextMonth(sfCode, div_code, next_month4, to_year2);

                                            if (isRepSt == false)
                                            {
                                                string tp_date = "1" + "-" + next_month4.ToString() + "-" + to_year2.ToString();



                                                iReturn = tp.insertDelete_tpdate_tpvalidation(sfCode, div_code, Convert.ToDateTime(lastDay_curr_mon));

                                                iReturn = tp.update_tpdate_tpvalidation(sfCode, Convert.ToDateTime(tp_date));
                                                if (iReturn > 0)
                                                {
                                                    //Response.Redirect("MasterFiles/MR/TourPlan.aspx");
                                                    Response.Redirect("~/Homepage_TpValidate.aspx?type=" + "1" + "&enddate=" + enddate);
                                                }
                                            }
                                        }
                                    }
                                }
                                else if (enddate <= DaysInMonth && enddate <= day)
                                {
                                    int iReturn = -1; TP_New tp_new = new TP_New();
                                    bool isRepSt = false;
                                    DataSet dsReject = new DataSet();

                                    if (tp_month4 == curr_month && from_year2 == curr_year)
                                    {
                                        dsReject = tp_new.IsTpChk_Rejection(sfCode, div_code);//chk rejection


                                        if (dsReject.Tables[0].Rows.Count > 0)
                                        {
                                            Response.Redirect("~/Homepage_TpValidate.aspx?type=" + "4" + "&RejectMonth=" + dsReject.Tables[0].Rows[0]["tour_Month"].ToString() + "&RejectYear=" + dsReject.Tables[0].Rows[0]["Tour_Year"].ToString() + "&RejectMGR=" + dsReject.Tables[0].Rows[0]["Tp_Approval_MGR"].ToString());
                                        }
                                        else
                                        {

                                            isRepSt = tp_new.IsTpChk_NextMonth(sfCode, div_code, curr_month, curr_year);//chk current month tp

                                            if (isRepSt == false)
                                            {
                                                Response.Redirect("~/Homepage_TpValidate.aspx?type=3");
                                            }
                                            else
                                            {
                                                isRepSt = tp_new.IsTpChk_NextMonth(sfCode, div_code, next_month4, to_year2);//chk next month tp

                                                if (isRepSt == false)
                                                {
                                                    string tp_date = "1" + "-" + next_month4.ToString() + "-" + to_year2.ToString();

                                                    string current_month = DaysInMonth + "-" + curr_month.ToString() + "-" + curr_year.ToString();

                                                    iReturn = tp.insertDelete_tpdate_tpvalidation(sfCode, div_code, Convert.ToDateTime(current_month));

                                                    iReturn = tp.update_tpdate_tpvalidation(sfCode, Convert.ToDateTime(tp_date));
                                                    if (iReturn > 0)
                                                    {
                                                        //Response.Redirect("MasterFiles/MR/TourPlan.aspx?Index=8");
                                                        Response.Redirect("~/Homepage_TpValidate.aspx?type=2");
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {

                                        dsReject = tp_new.IsTpChk_Rejection(sfCode, div_code);//chk rejection


                                        if (dsReject.Tables[0].Rows.Count > 0)
                                        {
                                            Response.Redirect("~/Homepage_TpValidate.aspx?type=" + "4" + "&RejectMonth=" + dsReject.Tables[0].Rows[0]["tour_Month"].ToString() + "&RejectYear=" + dsReject.Tables[0].Rows[0]["Tour_Year"].ToString() + "&RejectMGR=" + dsReject.Tables[0].Rows[0]["Tp_Approval_MGR"].ToString());
                                        }
                                        else
                                        {

                                            isRepSt = tp_new.IsTpChk_NextMonth(sfCode, div_code, next_month4, to_year2);//chk next month tp

                                            if (isRepSt == false)
                                            {
                                                string tp_date = "1" + "-" + next_month4.ToString() + "-" + to_year2.ToString();

                                                string current_month = DaysInMonth + "-" + curr_month.ToString() + "-" + curr_year.ToString();

                                                iReturn = tp.insertDelete_tpdate_tpvalidation(sfCode, div_code, Convert.ToDateTime(current_month));

                                                iReturn = tp.update_tpdate_tpvalidation(sfCode, Convert.ToDateTime(tp_date));
                                                if (iReturn > 0)
                                                {
                                                    //Response.Redirect("MasterFiles/MR/TourPlan.aspx?Index=8");
                                                    Response.Redirect("~/Homepage_TpValidate.aspx?type=2");
                                                }
                                            }
                                        }

                                    }
                                }
                                else
                                {

                                    var today = DateTime.Today;
                                    var month = new DateTime(today.Year, today.Month, 1);
                                    var first = month.AddMonths(-1);
                                    var last_month_date = month.AddDays(-1);

                                    int iReturn = -1; TP_New tp_new = new TP_New();
                                    bool isRepSt = false;
                                    DataSet dsReject = new DataSet();

                                    dsReject = tp_new.IsTpChk_Rejection(sfCode, div_code);//chk rejection


                                    if (dsReject.Tables[0].Rows.Count > 0)
                                    {
                                        Response.Redirect("~/Homepage_TpValidate.aspx?type=" + "4" + "&RejectMonth=" + dsReject.Tables[0].Rows[0]["tour_Month"].ToString() + "&RejectYear=" + dsReject.Tables[0].Rows[0]["Tour_Year"].ToString() + "&RejectMGR=" + dsReject.Tables[0].Rows[0]["Tp_Approval_MGR"].ToString());
                                    }

                                    else
                                    {
                                        isRepSt = tp_new.IsTpChk_NextMonth(sfCode, div_code, curr_month, curr_year);//chk current month tp

                                        if (isRepSt == false)
                                        {

                                            iReturn = tp.insertDelete_tpdate_tpvalidation(sfCode, div_code, Convert.ToDateTime(last_month_date));//delete up to last month record

                                            if (tp_month4 == curr_month && from_year2 == curr_year)
                                            {
                                                // Response.Redirect("MasterFiles/MR/TourPlan.aspx?Index=8");
                                                Response.Redirect("~/Homepage_TpValidate.aspx?type=3");
                                            }
                                            else
                                            {
                                                string tp_date = "1" + "-" + curr_month.ToString() + "-" + curr_year.ToString();
                                                iReturn = tp.update_tpdate_tpvalidation(sfCode, Convert.ToDateTime(tp_date));
                                                if (iReturn > 0)
                                                {
                                                    //Response.Redirect("MasterFiles/MR/TourPlan.aspx?Index=8");
                                                    Response.Redirect("~/Homepage_TpValidate.aspx?type=3");
                                                }
                                            }
                                        }
                                    }

                                }


                            }

                        }



                    }


                }
            }



            if (dsImage.Tables[0].Rows.Count > 0)
            {
                System.Threading.Thread.Sleep(time);
                Response.Redirect("HomePage_Image.aspx");
            }
            else if (Count != 0)
            {

                Response.Redirect("MasterFiles/Mails/Mail_Head.aspx");
            }

            else if (dsImage_FF.Tables[0].Rows.Count > 0)
            {
                Server.Transfer("HomePage_FieldForcewise.aspx");
            }
            else if (dsAdmin.Tables[0].Rows.Count > 0)
            {
                Server.Transfer("Quote_Design.aspx");

            }
            else if (dsAdmNB.Tables[0].Rows.Count > 0)
            {
                Server.Transfer("NoticeBoard_design.aspx");

            }
            else if (dsAdm.Tables[0].Rows.Count > 0)
            {
                Server.Transfer("FlashNews_Design.aspx");
            }
            else if (dsSalesForce.Tables[0].Rows.Count > 0)
            {
                Response.Redirect("Birthday_Wish.aspx");
            }


            else
            {
                Server.Transfer("~/Default_MR.aspx");
            }
        }
        else if (Session["sf_type"].ToString() == "2") // MGR Login
        {


            AdminSetup adm = new AdminSetup();
            dsAdmin = adm.Get_Quote_Home(Session["div_code"].ToString());
            AdminSetup admin = new AdminSetup();
            dsAdm = admin.Get_Flash_News_Home(Session["div_code"].ToString());
            AdminSetup adm_Nb = new AdminSetup();
            dsAdmNB = adm_Nb.Get_Notice_Home(Session["div_code"].ToString());
            SalesForce sf = new SalesForce();
            dsSalesForce = sf.getFieldForce_Birth(Session["sf_code"].ToString(), Session["div_code"].ToString());
            BindImage_FieldForce();

            int Count;

            Count = admin.get_Mail_MR_MGR_Count(Session["sf_code"].ToString());



            /*  TP_New tpp = new TP_New();
              DataSet dsExp = tpp.get_tpdcrstartdate_forexpense(sfCode);

              DateTime tpdcr_startdate = Convert.ToDateTime(dsExp.Tables[0].Rows[0][0].ToString());
              string sMonthName3 = tpdcr_startdate.ToString();

              string tpdcr_start = tpdcr_startdate.ToString("MMM");

              string tpdcr_start2 = tpdcr_startdate.ToString();

              string[] tpdcr_start3 = tpdcr_start2.Split('/');

              tp_month4 = Convert.ToInt32(tpdcr_start3[1]);
              from_year = tpdcr_start3[2];
              from_year2 = Convert.ToInt16(from_year.Substring(0, 4));

              DateTime date = DateTime.Now;
              int dayy = date.Day;
              int curr_mon = date.Month;
              int curr_yr = date.Year;

              if (tp_month4 == curr_mon && from_year2 == curr_yr)
              {

              }
              else
              {

                  TP_New tp_new2 = new TP_New();
                  DataSet dsExpense = new DataSet();
                  dsExpense = tp_new2.get_Expense_Range(div_code);

                  if (dsExpense.Tables[0].Rows.Count > 0)
                  {

                      if (dsExpense.Tables[0].Rows[0][0].ToString() != "")
                      {
                          DateTime dt = DateTime.Now;
                          int day = dt.Day;
                          int curr_month = dt.Month;
                          int curr_year = dt.Year;

                          var now = DateTime.Now;
                          var startOfMonth = new DateTime(now.Year, now.Month, 1);
                          var DaysInMonth = DateTime.DaysInMonth(now.Year, now.Month);
                          var lastDay_curr_mon = new DateTime(now.Year, now.Month, DaysInMonth);


                          int exp_start = Convert.ToInt16(dsExpense.Tables[0].Rows[0].ItemArray.GetValue(0).ToString());
                          int exp_end = Convert.ToInt16(dsExpense.Tables[0].Rows[0].ItemArray.GetValue(1).ToString());

                          if (exp_start != 0 && exp_end != 0)
                          {
                              if (exp_start <= day && exp_end >= day)
                              {
                                  DateTime dat = DateTime.Now;
                                  dat = dat.AddMonths(-1);
                                  int last_month = dat.Month;
                                  int Yearr = dat.Year;

                                  TP_New tt = new TP_New();
                                  bool isExp = false;
                                  isExp = tt.IsExpChk_lastMonth(sfCode, div_code, last_month, Yearr);//chk current month tp

                                  if (isExp == false)
                                  {
                                      //ViewState["txtUserName"] = txtUserName.Text;
                                      //ViewState["txtPassWord"] = txtPassWord.Text;
                                      Response.Redirect("~/HomePage_Expense.aspx?exp=" + "1" + "&txtUserName=" + txtUserName + "&txtPassWord=" + txtPassWord + "&enddate=" + exp_end);
                                  }
                              }
                              else if (exp_end <= DaysInMonth && exp_end <= day)
                              {
                                  DateTime dat = DateTime.Now;
                                  dat = dat.AddMonths(-1);
                                  int last_month = dat.Month;
                                  int Yearr = dat.Year;

                                  TP_New tt = new TP_New();
                                  bool isExp = false;
                                  isExp = tt.IsExpChk_lastMonth(sfCode, div_code, last_month, Yearr);//chk current month tp

                                  if (isExp == false)
                                  {
                                      Response.Redirect("~/HomePage_Expense.aspx?exp=" + "2" + "&txtUserName=" + txtUserName+ "&txtPassWord=" + txtPassWord);
                                  }
                              }
                          }
                      }
                  }


              }*/

            TP_New tp = new TP_New();
            DataSet dsTP = new DataSet();

            dsTP = tp.get_lastTPdate_forTpValida(sfCode, div_code);

            DateTime dtDate1 = Convert.ToDateTime(dsTP.Tables[0].Rows[0][0].ToString());
            string sMonthName1 = dtDate1.ToString();

            string tp_month = dtDate1.ToString("MMM");

            string tp_month1 = dtDate1.ToString();

            string[] tp_month3 = tp_month1.Split('/');

            tp_month4 = Convert.ToInt32(tp_month3[1]);
            from_year = tp_month3[2];
            from_year2 = Convert.ToInt16(from_year.Substring(0, 4));


            string next_month1 = DateTime.Now.AddMonths(1).ToString();

            string[] next_month2 = next_month1.Split('/');

            next_month4 = Convert.ToInt32(next_month2[1]);
            to_year = next_month2[2];
            to_year2 = Convert.ToInt16(to_year.Substring(0, 4));

            string Current_month = DateTime.Now.Month.ToString("MMM");
            string next_month = DateTime.Now.AddMonths(1).ToString("MMM");


            dsTp = adm.chk_tpbasedsystem_MGR(div_code);

            //if (dsTp.Tables[0].Rows.Count > 0)
            //{
            if (dsTp.Tables[0].Rows[0]["TpBased"].ToString() == "0")
            {
                UserLogin ul = new UserLogin();
                dsLogin = ul.Process_Login(txtUserName, txtPassWord);

                if (dsLogin.Tables[0].Rows.Count > 0)
                {

                    AdminSetup ad = new AdminSetup();
                    dsDesig = ad.chkRange_tpbased(div_code, Convert.ToInt16(dsLogin.Tables[0].Rows[0]["Designation_Code"].ToString()));
                    if (dsDesig.Tables[0].Rows.Count > 0)
                    {

                        if (dsDesig.Tables[0].Rows[0][0].ToString() != "")
                        {
                            int startdate = Convert.ToInt16(dsDesig.Tables[0].Rows[0].ItemArray.GetValue(0).ToString());
                            int enddate = Convert.ToInt16(dsDesig.Tables[0].Rows[0].ItemArray.GetValue(1).ToString());

                            DateTime dt = DateTime.Now;
                            int day = dt.Day;
                            int curr_month = dt.Month;
                            int curr_year = dt.Year;

                            if (startdate != 0 && enddate != 0 && startdate != -1 && enddate != -1)
                            {

                                var now = DateTime.Now;
                                var startOfMonth = new DateTime(now.Year, now.Month, 1);
                                var DaysInMonth = DateTime.DaysInMonth(now.Year, now.Month);
                                var lastDay_curr_mon = new DateTime(now.Year, now.Month, DaysInMonth);


                                if (startdate <= day && enddate >= day)
                                {
                                    int iReturn = -1; TP_New tp_new = new TP_New();
                                    bool isRepSt = false;
                                    DataSet dsReject = new DataSet();

                                    if (tp_month4 == curr_month && from_year2 == curr_year)
                                    {
                                        dsReject = tp_new.IsTpChk_Rejection(sfCode, div_code);//chk rejection


                                        if (dsReject.Tables[0].Rows.Count > 0)
                                        {
                                            Response.Redirect("~/Homepage_TpValidate.aspx?type=" + "4" + "&RejectMonth=" + dsReject.Tables[0].Rows[0]["tour_Month"].ToString() + "&RejectYear=" + dsReject.Tables[0].Rows[0]["Tour_Year"].ToString() + "&RejectMGR=" + dsReject.Tables[0].Rows[0]["Tp_Approval_MGR"].ToString());
                                        }
                                        else
                                        {

                                            isRepSt = tp_new.IsTpChk_NextMonth(sfCode, div_code, curr_month, curr_year);//chk current month tp

                                            if (isRepSt == false)
                                            {
                                                Response.Redirect("~/Homepage_TpValidate.aspx?type=3");
                                            }
                                            else
                                            {
                                                isRepSt = tp_new.IsTpChk_NextMonth(sfCode, div_code, next_month4, to_year2);

                                                if (isRepSt == false)
                                                {
                                                    string tp_date = "1" + "-" + next_month4.ToString() + "-" + to_year2.ToString();

                                                    //string current_month = DaysInMonth + "-" + curr_month.ToString() + "-" + curr_year.ToString();

                                                    iReturn = tp.insertDelete_tpdate_tpvalidation(sfCode, div_code, Convert.ToDateTime(lastDay_curr_mon));

                                                    iReturn = tp.update_tpdate_tpvalidation(sfCode, Convert.ToDateTime(tp_date));
                                                    if (iReturn > 0)
                                                    {
                                                        //Response.Redirect("MasterFiles/MR/TourPlan.aspx");
                                                        Response.Redirect("~/Homepage_TpValidate.aspx?type=" + "1" + "&enddate=" + enddate);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {

                                        dsReject = tp_new.IsTpChk_Rejection(sfCode, div_code);//chk rejection


                                        if (dsReject.Tables[0].Rows.Count > 0)
                                        {
                                            Response.Redirect("~/Homepage_TpValidate.aspx?type=" + "4" + "&RejectMonth=" + dsReject.Tables[0].Rows[0]["tour_Month"].ToString() + "&RejectYear=" + dsReject.Tables[0].Rows[0]["Tour_Year"].ToString() + "&RejectMGR=" + dsReject.Tables[0].Rows[0]["Tp_Approval_MGR"].ToString());
                                        }
                                        else
                                        {

                                            isRepSt = tp_new.IsTpChk_NextMonth(sfCode, div_code, next_month4, to_year2);

                                            if (isRepSt == false)
                                            {
                                                string tp_date = "1" + "-" + next_month4.ToString() + "-" + to_year2.ToString();

                                                //string current_month = DaysInMonth + "-" + curr_month.ToString() + "-" + curr_year.ToString();

                                                iReturn = tp.insertDelete_tpdate_tpvalidation(sfCode, div_code, Convert.ToDateTime(lastDay_curr_mon));

                                                iReturn = tp.update_tpdate_tpvalidation(sfCode, Convert.ToDateTime(tp_date));
                                                if (iReturn > 0)
                                                {
                                                    //Response.Redirect("MasterFiles/MR/TourPlan.aspx");
                                                    Response.Redirect("~/Homepage_TpValidate.aspx?type=" + "1" + "&enddate=" + enddate);
                                                }
                                            }

                                        }
                                    }
                                }
                                else if (enddate <= DaysInMonth && enddate <= day)
                                {
                                    int iReturn = -1; TP_New tp_new = new TP_New();
                                    bool isRepSt = false;
                                    DataSet dsReject = new DataSet();

                                    if (tp_month4 == curr_month && from_year2 == curr_year)
                                    {
                                        dsReject = tp_new.IsTpChk_Rejection(sfCode, div_code);//chk rejection


                                        if (dsReject.Tables[0].Rows.Count > 0)
                                        {
                                            Response.Redirect("~/Homepage_TpValidate.aspx?type=" + "4" + "&RejectMonth=" + dsReject.Tables[0].Rows[0]["tour_Month"].ToString() + "&RejectYear=" + dsReject.Tables[0].Rows[0]["Tour_Year"].ToString() + "&RejectMGR=" + dsReject.Tables[0].Rows[0]["Tp_Approval_MGR"].ToString());
                                        }
                                        else
                                        {

                                            isRepSt = tp_new.IsTpChk_NextMonth(sfCode, div_code, curr_month, curr_year);//chk current month tp

                                            if (isRepSt == false)
                                            {
                                                Response.Redirect("~/Homepage_TpValidate.aspx?type=3");
                                            }
                                            else
                                            {
                                                isRepSt = tp_new.IsTpChk_NextMonth(sfCode, div_code, next_month4, to_year2);//chk next month tp

                                                if (isRepSt == false)
                                                {
                                                    string tp_date = "1" + "-" + next_month4.ToString() + "-" + to_year2.ToString();

                                                    string current_month = DaysInMonth + "-" + curr_month.ToString() + "-" + curr_year.ToString();

                                                    iReturn = tp.insertDelete_tpdate_tpvalidation(sfCode, div_code, Convert.ToDateTime(current_month));

                                                    iReturn = tp.update_tpdate_tpvalidation(sfCode, Convert.ToDateTime(tp_date));
                                                    if (iReturn > 0)
                                                    {
                                                        //Response.Redirect("MasterFiles/MR/TourPlan.aspx?Index=8");
                                                        Response.Redirect("~/Homepage_TpValidate.aspx?type=2");
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        dsReject = tp_new.IsTpChk_Rejection(sfCode, div_code);//chk rejection


                                        if (dsReject.Tables[0].Rows.Count > 0)
                                        {
                                            Response.Redirect("~/Homepage_TpValidate.aspx?type=" + "4" + "&RejectMonth=" + dsReject.Tables[0].Rows[0]["tour_Month"].ToString() + "&RejectYear=" + dsReject.Tables[0].Rows[0]["Tour_Year"].ToString() + "&RejectMGR=" + dsReject.Tables[0].Rows[0]["Tp_Approval_MGR"].ToString());
                                        }
                                        else
                                        {

                                            isRepSt = tp_new.IsTpChk_NextMonth(sfCode, div_code, next_month4, to_year2);//chk next month tp

                                            if (isRepSt == false)
                                            {
                                                string tp_date = "1" + "-" + next_month4.ToString() + "-" + to_year2.ToString();

                                                string current_month = DaysInMonth + "-" + curr_month.ToString() + "-" + curr_year.ToString();

                                                iReturn = tp.insertDelete_tpdate_tpvalidation(sfCode, div_code, Convert.ToDateTime(current_month));

                                                iReturn = tp.update_tpdate_tpvalidation(sfCode, Convert.ToDateTime(tp_date));
                                                if (iReturn > 0)
                                                {
                                                    //Response.Redirect("MasterFiles/MR/TourPlan.aspx?Index=8");
                                                    Response.Redirect("~/Homepage_TpValidate.aspx?type=2");
                                                }
                                            }
                                        }

                                    }
                                }
                                else
                                {

                                    var today = DateTime.Today;
                                    var month = new DateTime(today.Year, today.Month, 1);
                                    var first = month.AddMonths(-1);
                                    var last_month_date = month.AddDays(-1);

                                    int iReturn = -1; TP_New tp_new = new TP_New();
                                    bool isRepSt = false;
                                    DataSet dsReject = new DataSet();

                                    dsReject = tp_new.IsTpChk_Rejection(sfCode, div_code);//chk rejection


                                    if (dsReject.Tables[0].Rows.Count > 0)
                                    {
                                        Response.Redirect("~/Homepage_TpValidate.aspx?type=" + "4" + "&RejectMonth=" + dsReject.Tables[0].Rows[0]["tour_Month"].ToString() + "&RejectYear=" + dsReject.Tables[0].Rows[0]["Tour_Year"].ToString() + "&RejectMGR=" + dsReject.Tables[0].Rows[0]["Tp_Approval_MGR"].ToString());
                                    }
                                    else
                                    {

                                        isRepSt = tp_new.IsTpChk_NextMonth(sfCode, div_code, curr_month, curr_year);//chk current month tp

                                        if (isRepSt == false)
                                        {

                                            iReturn = tp.insertDelete_tpdate_tpvalidation(sfCode, div_code, Convert.ToDateTime(last_month_date));//delete up to last month record

                                            if (tp_month4 == curr_month && from_year2 == curr_year)
                                            {
                                                // Response.Redirect("MasterFiles/MR/TourPlan.aspx?Index=8");
                                                Response.Redirect("~/Homepage_TpValidate.aspx?type=3");
                                            }
                                            else
                                            {
                                                string tp_date = "1" + "-" + curr_month.ToString() + "-" + curr_year.ToString();
                                                iReturn = tp.update_tpdate_tpvalidation(sfCode, Convert.ToDateTime(tp_date));
                                                if (iReturn > 0)
                                                {
                                                    //Response.Redirect("MasterFiles/MR/TourPlan.aspx?Index=8");
                                                    Response.Redirect("~/Homepage_TpValidate.aspx?type=3");
                                                }
                                            }
                                        }

                                    }
                                }


                            }

                        }


                    }


                }
            }


            if (dsImage_FF.Tables[0].Rows.Count > 0)
            {
                Server.Transfer("HomePage_FieldForcewise.aspx");
            }


            else if (dsAdmin.Tables[0].Rows.Count > 0)
            {
                Server.Transfer("Quote_Design.aspx");

            }
            else if (dsAdmNB.Tables[0].Rows.Count > 0)
            {
                Server.Transfer("NoticeBoard_design.aspx");

            }
            else if (dsAdm.Tables[0].Rows.Count > 0)
            {
                Server.Transfer("FlashNews_Design.aspx");
            }
            else if (dsSalesForce.Tables[0].Rows.Count > 0)
            {
                Response.Redirect("Birthday_Wish.aspx");
            }
            else if (Count != 0)
            {
                Response.Redirect("MasterFiles/Mails/Mail_Head.aspx");
            }

            else
            {
                Server.Transfer("~/Default_MGR.aspx");
            }
        }


    }
    protected void btnLogout_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Index.aspx");
    }

    protected void btnHomepage_Click(object sender, EventArgs e)
    {
        if (Session["sf_type"].ToString() == "2") // MGR Login
        {
            if (Count != 0)
            {
                Response.Redirect("MasterFiles/Mails/Mail_Head.aspx");
            }
            else
            {
                Server.Transfer("~/Default_MGR.aspx");
            }
        }
        else
        {

            if (Count != 0)
            {
                Response.Redirect("MasterFiles/Mails/Mail_Head.aspx");
            }
            else
            {
                Server.Transfer("~/Default_MR.aspx");
            }
        }

    }

    protected void clicktp_Click(object sender, EventArgs e)
    {
        if (sfCode.Contains("MR"))//for base level 
        {
            Response.Redirect("MasterFiles/MR/SecSales/SecSalesEntry_New.aspx?home=" + "SS" + "&Month=" + Month + "&Year=" + Year);

        }
        else if (sfCode.Contains("MGR")) //for manager
        {
            //Response.Redirect("MasterFiles/MGR/RptAutoExpense_MGR.aspx?home=1");
        }


    }

}