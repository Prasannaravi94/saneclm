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

public partial class MasterFiles_MIS_Reports_RptHos_CCU_ONCO_Piles_Wise : System.Web.UI.Page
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
    DataSet dsHos, dsCcu, dsOnco, dsPiles;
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
        if (!Page.IsPostBack)
        {
            if(Session["div_code"]!=null)
            {
                div_code = Session["div_code"].ToString();
                sfdiv = Session["div_code"].ToString();
                hsfdiv.Value = sfdiv;
                clsdiv.Visible = false;
                btndivback.Visible = false;
            }
            getddlDiv();
            FillMRManagers();
            Filldetails();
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
        //FMonth = ddlFMonth.SelectedValue.ToString();
        //FYear = ddlFYear.SelectedValue.ToString();
        //TMonth = FMonth.ToString();
        //TYear = FYear.ToString();
        //firstdate = FMonth + "/01/" + FYear;
        //DateTime d = new DateTime(Convert.ToInt32(TYear.ToString()), Convert.ToInt32(TMonth), 1);
        //lastdate = LastDayOfMonth(d).ToString("MM/dd/yyyy");
        firstdate = txtfrmdt.Text;
        lastdate = txttodt.Text;
        iddiv.Text = "";
    }
    protected void Filldetails()
    {
        Listedetails lstd = new Listedetails();
        dsHos = lstd.FetchHospital(ddlFieldForce.SelectedValue, "", sfdiv, "All");
        ddlhos.DataTextField = "Hospital_Name";
        ddlhos.DataValueField = "Hospital_Code";
        ddlhos.DataSource = dsHos;
        ddlhos.DataBind();
        dsCcu = lstd.FetchCcu(ddlFieldForce.SelectedValue, "", sfdiv, "All");
        ddlccu.DataTextField = "CCU_Name";
        ddlccu.DataValueField = "CCU_Sln";
        ddlccu.DataSource = dsCcu;
        ddlccu.DataBind();
        dsOnco = lstd.FetchOnco(ddlFieldForce.SelectedValue, "", sfdiv, "All");
        ddlonco.DataTextField = "ONCO_Name";
        ddlonco.DataValueField = "ONCO_Sln";
        ddlonco.DataSource = dsOnco;
        ddlonco.DataBind();
        dsPiles = lstd.FetchPilesClinic(ddlFieldForce.SelectedValue, "", sfdiv, "All");
        ddlpilesclinic.DataTextField = "Piles_Clinic_Name";
        ddlpilesclinic.DataValueField = "Piles_Clinic_Sln";
        ddlpilesclinic.DataSource = dsPiles;
        ddlpilesclinic.DataBind();
    }
    protected void ddldiv_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        div_code = ddldiv.SelectedValue;
        hsfdiv.Value= ddldiv.SelectedValue;
        sfdiv = hsfdiv.Value;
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
        dsSalesForce = sf.SalesForceListMgrGet(div_code, sfall);
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();
        }
    }
    protected void btndivback_OnClick(Object sender,EventArgs e)
    {
        Response.Redirect("~/Default.aspx");
        Response.End();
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
    protected void ddlFieldForce_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        Filldetails();
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        ddlFieldForce.SelectedIndex = -1;
        ddlFinancial.SelectedIndex = -1;
        //grdOnlineTest.Visible = false;
        
        //ddlFYear.SelectedValue = DateTime.Now.Year.ToString();
        //ddlTYear.SelectedValue = DateTime.Now.Year.ToString();
        //ddlFMonth.SelectedValue = DateTime.Now.Month.ToString();
        //ddlTMonth.SelectedValue = DateTime.Now.Month.ToString();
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