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

public partial class MasterFiles_Options_Reports_Hospital_Report : System.Web.UI.Page
{
    #region "Declaration"
    DataSet dsDiv = null;
    DataSet dsSalesForce = null;
    string sfall = string.Empty;
    public string sfdiv = string.Empty;
    string sf_username = string.Empty;
    string div_code = string.Empty;
    string sfCode = string.Empty;
    public string iddivstr = string.Empty;

    DateTime ServerStartTime;
    DateTime ServerEndTime;
    int time;
    int iCnt = -1;
    string sf_code = string.Empty;
    SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);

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
            Session["backurl"] = "Hospital_Report.aspx";
             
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
        div_code = ddldiv.SelectedValue;
        iddivstr = "";
    }
    protected void ddldiv_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        div_code = ddldiv.SelectedValue;
        FillMRManagers();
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
        try { }
        catch (Exception ex)
        {
            //ErrorLog err = new ErrorLog();
            // iErrReturn = err.LogError(Convert.ToInt32(div_code), ex.Message.ToString().Trim(), "Sec Sales Entry", "FillYear()");
            //ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Unknown error exists. Please contact customer care for support');</script>");
        }
    }
    
    private void FillDetails()
    {
        grd1.DataSource = null;
        grd1.DataBind();
        DataSet ds1 = new DataSet();
        DataTable dt1 = new DataTable();
        SqlCommand cmd1;
        dt1.Clear();
        string sqlstr = "";
        try
        {
            sqlstr = "Select ROW_NUMBER() Over(order by vs.Sortid)RowID, MS.Sf_Name,Hospital_Name,City,No_of_Drs_Available_in_HOSP,No_of_Drs_In_our_List,No_of_Beds_GEN,No_of_Beds_CCU,Name_of_attached_Chemists,Prods_Available_Use_Abbreviations,Supply_from_Name_of_Stockist,Supply_Frequency_Monthly_BI_Monthly,Remarks from Mas_Hospital MH join Mas_Salesforce MS on MH.Sf_Code = MS.Sf_Code and MH.Hospital_Active_Flag = 0 and MH.Division_Code = '" + div_code + "' join vw_Sf_Det vs on MS.Sf_Code = vs.Sf_Code and vs.Sortid like '%" + ddlFieldForce.SelectedValue + "%' order by vs.Sortid";
            cmd1 = new SqlCommand(sqlstr, conn);
            conn.Open();
            SqlDataReader dr = cmd1.ExecuteReader();
            if (dr.HasRows)
            {
                dt1 = new DataTable();
                dt1.Load(dr);
                ds1.Clear();
                ds1.Tables.Add(dt1);
                conn.Close();
                if (ds1.Tables[0].Rows.Count > 0)
                {
                    grd1.DataSource = ds1;
                    grd1.DataBind();
                }
            }
            else { iddivstr = iddivstr + "<br><br> No Record's Found"; }
        }
        catch (Exception ex)
        { //throw ex; 
            iddivstr = iddivstr + "<br><br> No Record's Found";
        }
        //finally { cmd1.Dispose(); conn.Close(); conn.Dispose(); }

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
        //e.Row.Cells[0].Visible = false;
        //e.Row.Cells[1].Visible = false;
        if (e.Row.RowType == DataControlRowType.Header)
        {
            
            e.Row.Cells[0].Text = "Sl.No";
            e.Row.Cells[1].Text = "FieldForce Name";
            e.Row.Cells[2].Text = "Name Of Hospital";
            e.Row.Cells[3].Text = "City / Town";
            e.Row.Cells[4].Text = "No of Drs .Available in HOSP";
            e.Row.Cells[5].Text = "No of Drs .In our List";
            e.Row.Cells[6].Text = "No of Beds GEN";
            e.Row.Cells[7].Text = "No of Beds CCU";
            e.Row.Cells[8].Text = "Name of attached Chemist/s";
            e.Row.Cells[9].Text = "Prod/s Available (Use Abbreviations)";
            e.Row.Cells[10].Text = "Supply from (Name of Stockist)";
            e.Row.Cells[11].Text = "Supply Frequency (Monthly / BI-Monthly)";
            e.Row.Cells[12].Text = "Remarks";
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
    protected void grdCess_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        
    }
    protected void btnGo_Click(object sender, EventArgs e)
    {
        
        iddivstr = "<font color=red size=4>Hospital List - Reports for (" + ddlFieldForce.SelectedItem.Text + ")</font>";
        //System.Threading.Thread.Sleep(time);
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