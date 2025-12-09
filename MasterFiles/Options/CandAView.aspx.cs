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

public partial class MasterFiles_Options_CandAView : System.Web.UI.Page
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
  

        if (Session["sf_code"] != null && Session["sf_code"].ToString() != "")
        {
            sfCode = Session["sf_code"].ToString();
        }
         
        if (!Page.IsPostBack)
        {
            if (Session["div_code"] != null)
            {
                div_code = Session["div_code"].ToString();
                sfdiv = Session["div_code"].ToString();
                hsfdiv.Value = sfdiv;
                 
            }
  
            FillDetails();
        }
        sfdiv = hsfdiv.Value;
        
        if (Session["sf_type"].ToString() == "1")
        {
            UserControl_MR_Menu c1 =
                (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
            Divid.Controls.Add(c1);
            c1.FindControl("btnBack").Visible = false;
            c1.Title = this.Page.Title;
  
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
        iddiv.Text = "";
    }

    public static DateTime LastDayOfMonth(DateTime dt)
    {
        DateTime ss = new DateTime(dt.Year, dt.Month, 1);
        return ss.AddMonths(1).AddDays(-1);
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
 
            command.CommandText = "Select CA_Sl_No,CA_Name,CA_Code,Address1,Address2,City,State,StateName,Type,Pincode,FaxNo,Phone" +
                ",Mobile from CA_Creation CA join Mas_State MS on CA.State=MS.State_Code and CA.Division_Code='" + sfdiv + "' order by CA_Name";
            da = new SqlDataAdapter(command);
            dt = new DataTable();
            da.Fill(dt);
            DataSet ds1 = new DataSet();
            ds1.Tables.Add(dt);
            grdCA.Visible = true;
            grdCA.DataSource = ds1;
            grdCA.DataBind();
        }
    }
    void gv_PageIndexChanging(Object sender, GridViewPageEventArgs e)
    {
    }
    protected void Gv_RowDataBound(object sender, GridViewRowEventArgs e)
    {
         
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
    protected void grdCA_RowDataBound(object sender, GridViewRowEventArgs e)
    {
    }
    protected void grdCA_RowCreated(object sender, GridViewRowEventArgs e)
    {
    }
    protected void btnNew_Click(object sender, EventArgs e)
    {
        Response.Redirect("CandACreations.aspx");
        Response.End();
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