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

public partial class MasterFiles_Options_CandACreations : System.Web.UI.Page
{
    #region "Declaration"
    DataSet dsDoc = null;
    DataSet dsState = null;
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
    string pCA_Sl_No = string.Empty;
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
            if (Request.QueryString["csln"] != null)
            {
                hpCA_Sl_No.Value = Request.QueryString["csln"];
                lbldsp.Text = "C&A MASTER - EIDT";
                loaddata();
            }
            getddlDiv();
        }
        sfdiv = hsfdiv.Value;
        if (sfdiv == "" || sfdiv == null)
        {
            //btndivback.Visible = true;
        }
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
        if (Request.QueryString["csln"] != null)
        {
            lbldsp.Text = "C&A MASTER - EIDT";
        }
    }
    private void loaddata()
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
            SqlDataAdapter da = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            command.CommandText = "select * from CA_Creation where CA_Sl_No = '" + hpCA_Sl_No.Value + "' ";
            da = new SqlDataAdapter(command);
            dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count >0)
            {
                txtcaname.Text = dt.Rows[0]["CA_Name"].ToString();
                txtcode.Text = dt.Rows[0]["CA_Code"].ToString();
                txtaddr1.Text = dt.Rows[0]["Address1"].ToString();
                txtaddr2.Text = dt.Rows[0]["Address2"].ToString();
                txtcity.Text = dt.Rows[0]["City"].ToString();
                ddlstate.SelectedValue = dt.Rows[0]["State"].ToString();
                ddltype.SelectedValue = dt.Rows[0]["Type"].ToString();
                txtpincode.Text = dt.Rows[0]["Pincode"].ToString();
                txtfax.Text = dt.Rows[0]["FaxNo"].ToString();
                txtphno.Text = dt.Rows[0]["Phone"].ToString();
                txtmob.Text = dt.Rows[0]["Mobile"].ToString();
            }
        }
    }
    public static DateTime LastDayOfMonth(DateTime dt)
    {
        DateTime ss = new DateTime(dt.Year, dt.Month, 1);
        return ss.AddMonths(1).AddDays(-1);
    }
    private void getddlDiv()
    {
        SfDetails sfd = new SfDetails();
        dsState = sfd.State_Details(sfdiv);
        if (dsState.Tables[0].Rows.Count>0)
        {
            ddlstate.DataTextField = "StateName";
            ddlstate.DataValueField = "State_Code";
            ddlstate.DataSource = dsState;
            ddlstate.DataBind();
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
    protected void grdCA_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        
    }
    protected void grdCA_RowCreated(object sender, GridViewRowEventArgs e)
    {
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            string ptxtcaname, ptxtcode, ptxtaddr1, ptxtaddr2, ptxtcity, pddlstate, pddltype, ptxtpincode, ptxtfax, ptxtphno, ptxtmob;
            ptxtcaname = txtcaname.Text.Trim();
            ptxtcode = txtcode.Text.Trim();
            ptxtaddr1 = txtaddr1.Text.Trim();
            ptxtaddr2 = txtaddr2.Text.Trim();
            ptxtcity = txtcity.Text.Trim();
            pddlstate = ddlstate.SelectedValue;
            pddltype = ddltype.SelectedValue;
            ptxtpincode = txtpincode.Text.Trim();
            ptxtfax = txtfax.Text.Trim();
            ptxtphno = txtphno.Text.Trim();
            ptxtmob = txtmob.Text.Trim();
           

            using (SqlConnection connection = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString))
            {
                //Click here to Prepare Your Tour Plan for the Month of December 2023
                if (connection.State == ConnectionState.Closed) connection.Open();
                SqlCommand command = connection.CreateCommand();
                SqlTransaction transaction;
                transaction = connection.BeginTransaction();
                command.Connection = connection;
                command.Transaction = transaction;
                if (hpCA_Sl_No.Value == "")
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    command.CommandText = "select CA_Sl_No from CA_Creation where CA_Name = '" + ptxtcaname + "' ";
                    da = new SqlDataAdapter(command);
                    dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count == 0)
                    {
                        command.CommandText = " insert into CA_Creation " +
                              "( CA_Name,CA_Code,Address1 ,Address2,City ,State,Type ,Pincode,FaxNo ,Phone " +
                              ",Mobile,Division_Code,Act_Status,Crdt ) values " +
                            "( '" + ptxtcaname + "','" + ptxtcode + "','" + ptxtaddr1 + "','" + ptxtaddr2 + "','" + ptxtcity + "','" + pddlstate + "','" + pddltype + "','" + ptxtpincode + "','" + ptxtfax + "','" + ptxtphno + "','" + ptxtmob + "','" + Session["div_code"].ToString() + "',0,getdate()) ";
                        command.ExecuteNonQuery();
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('C&A has been Saved Successfully');window.location.href='CandACreations.aspx'</script>");

                    }
                    else
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('C&A Exists!!!!!!!')</script>");
                    }
                }
                if(hpCA_Sl_No.Value!="")
                {

                    SqlDataAdapter da = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    command.CommandText = "select CA_Sl_No from CA_Creation where CA_Name = '" + ptxtcaname + "' and CA_Sl_No<>'"+ hpCA_Sl_No.Value + "' ";
                    da = new SqlDataAdapter(command);
                    dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('C&A Exists!!!!!!!')</script>");
                    }
                    else { 

                            command.CommandText = "update CA_Creation set CA_Name='" + ptxtcaname.ToString() + "',CA_Code='" + ptxtcode.ToString() + "',Address1='" + ptxtaddr1.ToString() + "',Address2='" + ptxtaddr2.ToString() + "',City='" + ptxtcity.ToString() + "',State='" + pddlstate.ToString() + "',Type='" + pddltype.ToString() + "',Pincode='" + ptxtpincode.ToString() + "',FaxNo='" + ptxtfax.ToString() + "',Phone='" + ptxtphno.ToString() + "',Mobile='" + ptxtmob.ToString() + "' ,Updt=getdate()  where CA_Sl_No='" + hpCA_Sl_No.Value + "' ";
                        command.ExecuteNonQuery();
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('C&A has been Updated Successfully');window.location.href='CandAView.aspx'</script>");
                    }
                }
                transaction.Commit();
                connection.Close();
            }
        }
        catch (Exception ex)
        {
        }
    }
  
    protected void btnView_Click(object sender, EventArgs e)
    {
        Response.Redirect("CandAView.aspx");
        Response.End();
    }
    protected void btnClear_Click(object sender, EventArgs e)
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