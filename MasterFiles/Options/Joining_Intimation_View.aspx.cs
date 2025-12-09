using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data;
using Bus_EReport;
using System.Configuration;
using System.Data.SqlClient;
using System.Text;
using System.Xml;
using System.IO;
using System.Web.Services;
using System.Web.Script.Services;
using System.Xml.Linq;
using System.Collections;
using System.Security.Cryptography;
using System.Drawing.Imaging;

public partial class MasterFiles_Options_Joining_Intimation_View : System.Web.UI.Page
{
    #region "Declaration"
    DataSet dsDoc = null;
    DataSet dsDiv = null;
    DataSet dsSalesForce = null;
    DataSet dsGetrptdet = null;
    string sfall = string.Empty;
    public string sfdiv = string.Empty;
    string sf_username = string.Empty;
    int Quiz_Range = 0;
    string surveyid = string.Empty;
    string mon = string.Empty;
    string yr = string.Empty;
    string div_code = string.Empty;
    string sfCode = string.Empty;
    string firstdate = string.Empty;
    string lastdate = string.Empty;
    string FMonth = string.Empty;
    string FYear = string.Empty;
    string TMonth = string.Empty;
    string TYear = string.Empty;
 
    int search = 0;
      
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    int time;
    int iCnt = -1;
    string sf_code = string.Empty;
  
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        sfall = Session["Sf_Code"].ToString();
        sf_username = Session["sf_username"].ToString();
        btndivback.Visible = false;

        if (Session["sf_code"] != null && Session["sf_code"].ToString() != "")
        {
            sfCode = Session["sf_code"].ToString();
        }
        sfCode = ddlFieldForce.SelectedValue;
        if (!Page.IsPostBack)
        {
            if (Session["div_code"] != null)
            {
                div_code = Session["div_code"].ToString();
                sfdiv = Session["div_code"].ToString();
                hsfdiv.Value = sfdiv;
                clsdiv.Visible = false;
                btndivback.Visible = false;
            }
            getddlDiv();
            FillYear();
            FillMRManagers();
        }
        sfdiv = hsfdiv.Value;
        if (sfdiv == "" || sfdiv == null)
        {
            btndivback.Visible = true;
        }
        if (Session["sf_type"].ToString() == "1")
        {
            UserControl_MR_Menu c1 =
                (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
            Divid.Controls.Add(c1);
            c1.FindControl("btnBack").Visible = false;
            c1.Title = this.Page.Title;

         
            ddlFieldForce.SelectedValue = Session["sf_code"].ToString();
            ddlFieldForce.Enabled = false;
        }
        else if (Session["sf_type"].ToString() == "2")
        {
            UserControl_MGR_Menu c1 =
            (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
            Divid.Controls.Add(c1);
            c1.FindControl("btnBack").Visible = false;
            c1.Title = this.Page.Title;
            Session["backurl"] = "Online_Test_Results.aspx";
             
            // Fill_MGR_Rpt();
        }
        else
        {
            if (Session["div_code"] != null)
            {
                UserControl_MenuUserControl c1 =
            (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(c1);
                //c1.FindControl("btnBack").Visible = true;
                c1.Title = this.Page.Title;
            } else if (Session["div_code"] == null)
            {
                UserControl_pnlMenu c1 =
            (UserControl_pnlMenu)LoadControl("~/UserControl/pnlMenu.ascx");
                Divid.Controls.Add(c1);
                //c1.FindControl("btnBack").Visible = true;
                c1.Title = this.Page.Title;
            }
        }
        FMonth = ddlFMonth.SelectedValue.ToString();
        FYear = ddlFYear.SelectedValue.ToString();
        TMonth = ddlTMonth.SelectedValue.ToString();
        TYear = ddlTYear.SelectedValue.ToString();
        firstdate = FMonth + "/01/" + FYear;
        DateTime d = new DateTime(Convert.ToInt32(TYear.ToString()), Convert.ToInt32(TMonth), 1);
        lastdate = LastDayOfMonth(d).ToString("MM/dd/yyyy");
        iddiv.Text = "";
        
        
    }
    protected void ddldiv_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        div_code = ddldiv.SelectedValue;
        FillMRManagers();
    }
    public static DateTime LastDayOfMonth(DateTime dt)
    {
        DateTime ss = new DateTime(dt.Year, dt.Month, 1);
        return ss.AddMonths(1).AddDays(-1);
    }
    private void getddlDiv()
    {
        SfDetails sfd = new SfDetails();
        dsDiv = sfd.Sf_Div_Details(sf_username, sfdiv);
        if(dsDiv.Tables[0].Rows.Count>0)
        {
            ddldiv.DataTextField = "Division_Name";
            ddldiv.DataValueField = "Division_Code";
            ddldiv.DataSource = dsDiv;
            ddldiv.DataBind();
        }
        if(div_code=="" || div_code==null)
        {
            ddldiv.SelectedIndex = 0;
            div_code = ddldiv.SelectedValue;
        }
    }
    private void FillMRManagers()
    {
        SalesForce sf = new SalesForce();
        dsSalesForce = sf.SalesForceListMgrGet(ddldiv.SelectedValue, sfall);
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();
        }
    }
    //Populate the Year dropdown
    private void FillYear()
    {
        try
        {
            TourPlan tp = new TourPlan();
            DataSet dsYear = tp.Get_TP_Edit_Year(div_code); // Get the Year for the Division
            //ddlFYear.Items.Insert(0, new ListItem("---Select---", "-1"));
            if (dsYear.Tables[0].Rows.Count > 0)
            {
                for (int k = Convert.ToInt16(dsYear.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
                {
                    int Year = k + 1;
                    string F_Year = k + "-" + Year;
                    ddlFinancial.Items.Add(F_Year);
                    ddlFYear.Items.Add(k.ToString());
                    ddlTYear.Items.Add(k.ToString());
                }
            }
            string CurYear = DateTime.Now.Year.ToString() + "-" + (Convert.ToInt32(DateTime.Now.Year.ToString()) + 1);
            ddlFinancial.Items.FindByText(CurYear).Selected = true;
            ddlFYear.Items.FindByText(DateTime.Now.Year.ToString()).Selected = true;
            ddlTYear.Items.FindByText(DateTime.Now.Year.ToString()).Selected = true;
            //ddlTMonth.Items.FindByText(DateTime.Now.Month.ToString()).Selected = true;
            ddlFMonth.SelectedValue = DateTime.Now.Month.ToString();
            ddlTMonth.SelectedValue = DateTime.Now.Month.ToString();

        }
        catch (Exception ex)
        {
            //ErrorLog err = new ErrorLog();
            // iErrReturn = err.LogError(Convert.ToInt32(div_code), ex.Message.ToString().Trim(), "Sec Sales Entry", "FillYear()");
            //ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Unknown error exists. Please contact customer care for support');</script>");
        }
    }
    private void FillDetails()
    {
        
        using (SqlConnection connection = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString))
        {
            //Click here to Prepare Your Tour Plan for the Month of December 2023
            if (connection.State == ConnectionState.Closed) connection.Open();
            SqlCommand command = connection.CreateCommand();
            SqlDataAdapter da = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            //command.CommandText = "select JI.*,CONVERT(char(10), Trans_Date,126)dt1,CONVERT(char(10), Joined_On,126)dt2 from Joining_Intimation JI where Sf_Code = '" + ddlFieldForce.SelectedValue + "' and Division_Code='" + div_code + "' ";
            string div = ddldiv.SelectedValue + ",";
            if(chkid.Checked==true)
            {
                command.CommandText = "Select fn.*,convert(varchar, T.Crdt,103) +' ' + convert(varchar, T.Crdt,114) Subdatetime From  fn_Sf_Det('" + div + "', '" + ddlFieldForce.SelectedValue + "') fn join Joining_Intimation T on fn.Sf_Code = T.Sf_Code and Joined_On between '"+ firstdate+"' and '"+lastdate +"'";
            } else { 
            command.CommandText = "Select fn.*,convert(varchar, T.Crdt,103) +' ' + convert(varchar, T.Crdt,114) Subdatetime From  fn_Sf_Det('" + div + "', '"+ ddlFieldForce.SelectedValue + "') fn left outer join Joining_Intimation T on fn.Sf_Code = T.Sf_Code";
            }
            da = new SqlDataAdapter(command);
            dt = new DataTable();
            da.Fill(dt);
            DataSet ds1 = new DataSet();
            ds1.Tables.Add(dt);
            grdJoin.Visible = true;
            grdJoin.DataSource = ds1;
            grdJoin.DataBind();
        }
    }
    protected void btndivback_OnClick(Object sender,EventArgs e)
    {
        Response.Redirect("~/Default.aspx");
        Response.End();
    }
    void gv_PageIndexChanging(Object sender, GridViewPageEventArgs e)
    {
    }
    protected void Gv_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        e.Row.Cells[0].Visible = false;
        e.Row.Cells[1].Visible = false;
        e.Row.Cells[7].Visible = false;
        if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Cells[0].RowSpan = 2;
            e.Row.Cells[1].RowSpan = 2;
            e.Row.Cells[2].RowSpan = 2;
            e.Row.Cells[3].RowSpan = 2;
            e.Row.Cells[4].RowSpan = 2;
            e.Row.Cells[5].RowSpan = 2;
            e.Row.Cells[6].RowSpan = 2;
            e.Row.Cells[7].RowSpan = 2;
            e.Row.Cells[2].Text = "Sl.No";
            e.Row.Cells[3].Text = "FieldForce Name";
            e.Row.Cells[4].Text = "HQ";
            e.Row.Cells[5].Text = "Test Name";
            e.Row.Cells[6].Text = "Total No of Question";
            e.Row.Cells[7].Text = "Attend";
            string[] strarr = { "", "1st Attempt", "2nd Attempt", "3rd Attempt", "4th Attempt", "5th Attempt", "6th Attempt", "7th Attempt", "8th Attempt", "9th Attempt", "10th Attempt", "11th Attempt", "12th Attempt", "13th Attempt", "14th Attempt", "15th Attempt", "16th Attempt", "17th Attempt", "18th Attempt", "19th Attempt", "20th Attempt", "21st Attempt", "22nd Attempt", "23rd Attempt", "24th Attempt", "25th Attempt", "26th Attempt", "27th Attempt", "28th Attempt", "29th Attempt", "30th Attempt", "31st Attempt" };
            int kl = 8;
            for (int jv = 1; jv <= Quiz_Range; jv++)
            {
                e.Row.Cells[kl].Visible = false;
                e.Row.Cells[kl + 1].ColumnSpan = 2;
                e.Row.Cells[kl + 1].HorizontalAlign = HorizontalAlign.Center;
                e.Row.Cells[kl + 1].VerticalAlign = VerticalAlign.Middle;
                e.Row.Cells[kl + 1].Text = strarr[jv];
                kl = kl + 2;
            }
            /*e.Row.Cells[4].Visible = false;
            e.Row.Cells[5].Visible = false;
            e.Row.Cells[6].Visible = false;
            e.Row.Cells[7].Visible = false;
            e.Row.Cells[8].Visible = false;
            TableCell tbc1 = e.Row.Cells[4];
            tbc1.Text = "test123";
            tbc1.ColumnSpan = 2;
            */
            GridView Gv1 = (GridView)sender;
            //ProductGrid.DeleteRow(0);
            //ProductGrid.Rows[0].Visible = false;
            GridViewRow HeaderRow = new GridViewRow(0, 0,
               DataControlRowType.Header, DataControlRowState.Insert);
            for (int jv = 1; jv <= Quiz_Range; jv++)
            {
                TableCell HeaderCell = new TableCell();
                HeaderCell.Text = "No of Correct Answer";
                HeaderCell.HorizontalAlign = HorizontalAlign.Center;
                HeaderCell.VerticalAlign = VerticalAlign.Middle;
                HeaderCell.ColumnSpan = 1;
                HeaderCell.CssClass = "mGridTd";
                HeaderRow.Cells.Add(HeaderCell);
                Gv1.Controls[0].Controls.AddAt(1, HeaderRow);
                HeaderCell = new TableCell();
                HeaderCell.Text = "Marks in(%)";
                HeaderCell.HorizontalAlign = HorizontalAlign.Center;
                HeaderCell.VerticalAlign = VerticalAlign.Middle;
                HeaderCell.ColumnSpan = 1;
                HeaderCell.CssClass = "mGridTd";
                HeaderRow.Cells.Add(HeaderCell);
            }
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.Cells[7].Text == "0") { e.Row.BackColor=System.Drawing.ColorTranslator.FromHtml("#fffff"); }
            int kl = 8;
            for (int jv = 1; jv <= Quiz_Range; jv++)
            {
                HyperLink myLink = new HyperLink();
                //string url = "<a href='Online_Test_Result_Detail.aspx?surveyid=" + surveyid + "' target='_blank'>" + e.Row.Cells[kl].Text + "</a>";
                //string url = "<a href='#' OnClick='Window.open('Online_Test_Result_Detail.aspx?surveyid=" + surveyid + "','_blank')>" + e.Row.Cells[kl].Text + "</a>";
                //string url = "<a href='#' OnClick='Javascript:Window.open('test.aspx')'>" + e.Row.Cells[kl].Text + "</a>";
                string url = "<a href=" + "javascript:showresult('Online_Test_Result_Detail.aspx?rngid="+ jv + "&surveyid=" + surveyid + "&sf=" + e.Row.Cells[0].Text + "&mon=" + mon + "&yr=" + yr + "&div="+ div_code + "')>" + e.Row.Cells[kl].Text + "</a>";

                myLink.Text = url;
                e.Row.Cells[kl].Controls.Add(myLink);
                string EstimateID = "1";
                string VersionNo = "123";
                //myLink.NavigateUrl = "Estimation.aspx?EstimateID=" + EstimateID + "&VersionNo=" + VersionNo;
                kl = kl + 2;
            }
        }
    }
    public SortDirection dir
    {
        get
        {
            if (ViewState["dirState"] == null)
            {
                ViewState["dirState"] = SortDirection.Ascending;
            }
            return (SortDirection)ViewState["dirState"];
        }
        set
        {
            ViewState["dirState"] = value;
        }
    }
    protected void _gridview1_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover", "this.className='highlight'");
            e.Row.Attributes.Add("onmouseout", "this.className='normal'");
        }
    }
    protected void grdJoin_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        
    }
    protected void grdJoin_RowCreated(object sender, GridViewRowEventArgs e)
    {

    }
    protected void btnGo_Click(object sender, EventArgs e)
    {
        mon = ddlFMonth.SelectedValue;
        yr = ddlFYear.SelectedValue;
        iddiv.Text = "Joining Intimation for (" + ddlFieldForce.SelectedItem.Text + ") for the Period of " + ddlFMonth.SelectedItem.Text + " ' " + ddlFYear.SelectedValue + " to " + ddlTMonth.SelectedItem.Text + " ' " + ddlTYear.SelectedValue;
        System.Threading.Thread.Sleep(time);
        try
        { 
            FillDetails();
        }
        catch (Exception ex)
        {
        }
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        ddlFieldForce.SelectedIndex = -1;
        ddlFinancial.SelectedIndex = -1;
        //grdOnlineTest.Visible = false;
        
        ddlFYear.SelectedValue = DateTime.Now.Year.ToString();
        ddlTYear.SelectedValue = DateTime.Now.Year.ToString();
        ddlFMonth.SelectedValue = DateTime.Now.Month.ToString();
        ddlTMonth.SelectedValue = DateTime.Now.Month.ToString();
    }
    public static string Encrypt(string inputText)
    {
        string encryptionkey = "SAUW193BX628TD57";
        byte[] keybytes = Encoding.ASCII.GetBytes(encryptionkey.Length.ToString());
        RijndaelManaged rijndaelCipher = new RijndaelManaged();
        byte[] plainText = Encoding.Unicode.GetBytes(inputText);
        PasswordDeriveBytes pwdbytes = new PasswordDeriveBytes(encryptionkey, keybytes);
        using (ICryptoTransform encryptrans = rijndaelCipher.CreateEncryptor(pwdbytes.GetBytes(32), pwdbytes.GetBytes(16)))
        {
            using (MemoryStream mstrm = new MemoryStream())
            {
                using (CryptoStream cryptstm = new CryptoStream(mstrm, encryptrans, CryptoStreamMode.Write))
                {
                    cryptstm.Write(plainText, 0, plainText.Length);
                    cryptstm.Close();
                    return Convert.ToBase64String(mstrm.ToArray());
                }
            }
        }
    }
}