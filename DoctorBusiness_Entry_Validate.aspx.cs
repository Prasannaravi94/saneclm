using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Bus_EReport;
using System.Data;
using System.Data.SqlClient;

public partial class Bus_EReport_DoctorBusiness_Entry_Validate : System.Web.UI.Page
{

    string sfCode = string.Empty;
    string from_month = string.Empty;
    string to_month = string.Empty;
    string from_year = string.Empty;
    string to_year = string.Empty;
    DataSet dsAdmin = null;
    DataSet dsSalesForce = null;
    DataSet dsAdm = null;
    DataSet dsAdmNB = null;
    DataSet dsTP = null;
    int month;
    int year;
    int Count;
    int time;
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
    string RejectMonth = string.Empty;
    string RejectMGR = string.Empty;
    string RejectYear = string.Empty;
    string TwoMonth_back = string.Empty;
    string Twomnth_year = string.Empty;
    string OneMonth_back = string.Empty;
    string Onemnth_year = string.Empty;
    string DocMonth = string.Empty;
    string Docyear = string.Empty;
    string FrmRange = string.Empty;
    string ToRange = string.Empty;
    string exp = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            LblUser.Text = "Welcome " + Session["sf_name"] + " - " + Session["Designation_Short_Name"] + " - " + Session["Sf_HQ"];
            sfCode = Session["sf_code"].ToString();
            div_code = Session["div_code"].ToString();
            lbldiv_name.Text = Session["div_name"].ToString();
            //from_month = Request.QueryString["from_month"].ToString();
            // to_month = Request.QueryString["to_month"].ToString();
            DocMonth = Request.QueryString["Month"].ToString();
            Docyear = Request.QueryString["Year"].ToString();
            type = Request.QueryString["type"].ToString();
            //FrmRange = Request.QueryString["FrmRange"].ToString();
            //ToRange = Request.QueryString["ToRange"].ToString();
            exp = Request.QueryString["exp"].ToString();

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

            clicktp.Text = "Click here to Submit Your Doctor Business Entry for the Month of" + "<span style='color:red'> " + strlastmonth + " " + Yearr + "</span>";
        }
        catch (Exception ex)
        {
            Response.Redirect("https://www.saneclm.info//Index.aspx");
            Response.Write(ex.Message);
        }
    }

    private void BindImage()
    {
        SqlConnection con = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
        con.Open();
        SqlCommand cmd = new SqlCommand("select FilePath,subject from Mas_HomePage_Image where Division_Code = '" +div_code + "'", con);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);
        con.Close();
        //DataList1.DataSource = ds;
        //DataList1.DataBind();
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
             
            BindImage_FieldForce();
			BindImage1(); 

        }   
           
    }
    protected void btnLogout_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Index.aspx");
    }

    protected void btnHomepage_Click(object sender, EventArgs e)
    {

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

            if (Count != 0)
            {

                Response.Redirect("MasterFiles/Mails/Mail_Head.aspx");
            }
            else if (dsImage.Tables[0].Rows.Count > 0)
            {
                System.Threading.Thread.Sleep(time);
                Response.Redirect("HomePage_Image.aspx");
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

            if (Count != 0)
            {

                Response.Redirect("MasterFiles/Mails/Mail_Head.aspx");
            }
            else if (dsImage.Tables[0].Rows.Count > 0)
            {
                Response.Redirect("HomePage_Image.aspx");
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
                Server.Transfer("~/Default_MGR.aspx");
            }
        }


    }

    protected void clicktp_Click(object sender, EventArgs e)
    {
        type = Request.QueryString["type"].ToString();
        if (sfCode.Contains("MR"))//for base level 
        {
            if(type == "D")
            {
                Response.Redirect("MasterFiles/ActivityReports/DoctorProductBusinessEntry.aspx?type=" + "D" + "&Month=" + DocMonth + "&year=" + Docyear);
            }
            
        }     

    }
}
