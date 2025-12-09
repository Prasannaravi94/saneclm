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
using System.Web.Script.Services;
using Newtonsoft.Json;
using System.Net;
using System.IO;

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

        //if (!Page.IsPostBack)
        //{
        //    if (Session["sf_type"].ToString() == "1")
        //    {
        //        div_code = Session["div_code"].ToString();
        //        UserControl_MR_Menu c1 =
        //       (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
        //        //ModalPopupExtender mpe1 = (ModalPopupExtender)c1.FindControl("mpeTimeout'");
        //        //c1.Controls.Remove(mpe1);
        //        //ModalPopupExtender mpe2 = (ModalPopupExtender)c1.FindControl("ModalPopupExtender1");
        //        //c1.Controls.Remove(mpe2);
        //        //ToolkitScriptManager tsm = (ToolkitScriptManager)c1.FindControl("ToolkitScriptManager1");
        //        //c1.Controls.Remove(tsm);
        //        Divid.Controls.Add(c1);
        //        c1.Title = Page.Title;
        //        c1.FindControl("btnBack").Visible = false;
        //        cssMenu.Href = "../../css/MR.css";
        //    }
        //    else if (Session["sf_type"].ToString() == "2")
        //    {
        //        div_code = Session["div_code"].ToString();
        //        UserControl_MGR_Menu c1 =
        //       (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
        //        ModalPopupExtender mpe = (ModalPopupExtender)c1.FindControl("mpeTimeout");
        //        c1.Controls.Remove(mpe);
        //        ToolkitScriptManager tsm = (ToolkitScriptManager)c1.FindControl("ToolkitScriptManager1");
        //        c1.Controls.Remove(tsm);
        //        Divid.Controls.Add(c1);
        //        c1.Title = Page.Title;
        //        c1.FindControl("btnBack").Visible = false;
        //        cssMenu.Href = "../../css/MGR.css";
        //    }
        //    else if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
        //    {
        //        div_code = Session["div_code"].ToString();
        //        if (div_code.Contains(','))
        //        {
        //            div_code = div_code.Remove(div_code.Length - 1);
        //        }
        //        UserControl_MenuUserControl c1 =
        //       (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
        //        ModalPopupExtender mpe = (ModalPopupExtender)c1.FindControl("mpeTimeout");
        //        c1.Controls.Remove(mpe);
        //        ToolkitScriptManager tsm = (ToolkitScriptManager)c1.FindControl("ToolkitScriptManager1");
        //        c1.Controls.Remove(tsm);
        //        Divid.Controls.Add(c1);
        //        c1.Title = Page.Title;
        //        c1.FindControl("btnBack").Visible = false;
        //        cssMenu.Href = "../../css/Master.css";
        //    }
        //}
        //else
        //{
        //    if (Session["sf_type"].ToString() == "1")
        //    {
        //        div_code = Session["div_code"].ToString();
        //        UserControl_MR_Menu c1 =
        //       (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
        //        //ModalPopupExtender mpe1 = (ModalPopupExtender)c1.FindControl("mpeTimeout'");
        //        //c1.Controls.Remove(mpe1);
        //        //ModalPopupExtender mpe2 = (ModalPopupExtender)c1.FindControl("ModalPopupExtender1");
        //        //c1.Controls.Remove(mpe2);
        //        //ToolkitScriptManager tsm = (ToolkitScriptManager)c1.FindControl("ToolkitScriptManager1");
        //        //c1.Controls.Remove(tsm);
        //        Divid.Controls.Add(c1);
        //        c1.Title = Page.Title;
        //        c1.FindControl("btnBack").Visible = false;
        //        cssMenu.Href = "../../css/MR.css";
        //    }
        //    else if (Session["sf_type"].ToString() == "2")
        //    {
        //        div_code = Session["div_code"].ToString();
        //        UserControl_MGR_Menu c1 =
        //       (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
        //        ModalPopupExtender mpe = (ModalPopupExtender)c1.FindControl("mpeTimeout");
        //        c1.Controls.Remove(mpe);
        //        ToolkitScriptManager tsm = (ToolkitScriptManager)c1.FindControl("ToolkitScriptManager1");
        //        c1.Controls.Remove(tsm);
        //        Divid.Controls.Add(c1);
        //        c1.Title = Page.Title;
        //        c1.FindControl("btnBack").Visible = false;
        //        cssMenu.Href = "../../css/MGR.css";
        //    }
        //    else if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
        //    {
        //        div_code = Session["div_code"].ToString();
        //        if (div_code.Contains(','))
        //        {
        //            div_code = div_code.Remove(div_code.Length - 1);
        //        }
        //        UserControl_MenuUserControl c1 =
        //       (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
        //        ModalPopupExtender mpe = (ModalPopupExtender)c1.FindControl("mpeTimeout");
        //        c1.Controls.Remove(mpe);
        //        ToolkitScriptManager tsm = (ToolkitScriptManager)c1.FindControl("ToolkitScriptManager1");
        //        c1.Controls.Remove(tsm);
        //        Divid.Controls.Add(c1);
        //        c1.Title = Page.Title;
        //        c1.FindControl("btnBack").Visible = false;
        //        cssMenu.Href = "../../css/Master.css";
        //    }
        //}
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod]
    public static string GetSessions()
    {

        //string objField = string.Empty;
        string value = null;
        try
        {
            HttpContext context = HttpContext.Current;

            //String[] cookies = context.Request.Cookies.AllKeys;
            //for (int i = 0; i < cookies.Length; i++)
            //{
            //    HttpCookie cookie = context.Request.Cookies[cookies[i]];
            //    if (cookie.Name.StartsWith("ASPSESSION"))
            //    {
            //System.Uri uri = context.Request.Url;
            //HttpWebRequest request = (HttpWebRequest)WebRequest.Create(uri.Scheme + "://" + uri.Host + ":" + uri.Port.ToString() + "/Services/AspSession.asp?mode=get&name=Division_Code");
            //request.Headers.Add("Cookie: " + cookie.Name + "=" + cookie.Value);
            //HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            //Stream responseStream = response.GetResponseStream();
            //System.Text.Encoding encode = System.Text.Encoding.GetEncoding("utf-8");
            //StreamReader readStream = new StreamReader(responseStream, encode);
            //value = readStream.ReadToEnd();
            //response.Close();
            //readStream.Close();
            //break;
            //    }
            //}

            //string Division_Code = HttpContext.Current.Session["Division_Code"].ToString();
            //string Designation = HttpContext.Current.Session["Designation"].ToString();
            //string sf_Code = HttpContext.Current.Session["sf_Code"].ToString();

            //objField = Division_Code + "^" + Designation + "^" + sf_Code;

        }
        catch (Exception ex)
        {
            throw ex;
        }

        return value;
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod]
    public static List<Field_Name> GetFieldForceName(string obj_Session)
    {
        List<Field_Name> objField = new List<Field_Name>();
        string[] objSess = obj_Session.Split('^');

        try
        {
            SqlConnection conn = new SqlConnection("Data Source=146.0.255.98;Initial Catalog=Allergan;Persist Security Info=True;User ID=sa;Password=VC7uBZsuKjn5fpj");

            DataSet dsSalesforce = new DataSet();
            SqlCommand cmd = new SqlCommand("sp_get_Rep_DivCode_MGR", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@div_Code", SqlDbType.Int).Value = Convert.ToInt32(objSess[0]);
            cmd.Parameters.Add("@sf_code", SqlDbType.VarChar).Value = objSess[2];
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd;

            conn.Open();
            da.Fill(dsSalesforce);
            conn.Close();

            if (dsSalesforce.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in dsSalesforce.Tables[0].Rows)
                {
                    Field_Name objFFDet = new Field_Name();
                    objFFDet.Field_Sf_Code = dr["SF_Code"].ToString();
                    objFFDet.Field_Sf_Name = dr["Sf_Name"].ToString();
                    objFFDet.Field_SF_Email = dr["SF_Email"].ToString();
                    objField.Add(objFFDet);
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return objField;
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod]
    public static string GetMGR(string obj_Session)
    {
        string objField = string.Empty;

        try
        {
            SqlConnection conn = new SqlConnection("Data Source=146.0.255.98;Initial Catalog=Allergan;Persist Security Info=True;User ID=sa;Password=VC7uBZsuKjn5fpj");

            SqlDataAdapter da = new SqlDataAdapter();
            SqlCommand cmd = conn.CreateCommand();

            cmd.CommandText = "Declare @Sf_Code varchar(100), @Division tinyint " +
                                " SET @Sf_Code='" + obj_Session.Split('^')[2] + "' " +
                                " SET @Division= '" + obj_Session.Split('^')[0] + "' " +
                                " SELECT * FROM (select SF_Code,SF_Name, Desig_Code, SF_Email from salesforce_master  " +
                                " where sf_code in (select sf_reporting from salesforce_master where sf_code=@Sf_Code)  " +
                                " or sf_code in (select sf_reporting from salesforce_master where sf_code in  " +
                                " (select sf_reporting from salesforce_master where sf_code=@Sf_Code))  " +
                                " or sf_code in (select sf_reporting from salesforce_master where sf_code in  " +
                                " (select sf_reporting from salesforce_master where sf_code in  " +
                                " (select sf_reporting from salesforce_master where sf_code=@Sf_Code))) " +
                                " or sf_code in (select sf_reporting from salesforce_master where sf_code in  " +
                                " (select sf_reporting from salesforce_master where sf_code in  " +
                                " (select sf_reporting from salesforce_master where sf_code in  " +
                                " (select sf_reporting from salesforce_master where sf_code=@Sf_Code))))  " +
                                " or sf_code in (select sf_reporting from salesforce_master where sf_code in  " +
                                " (select sf_reporting from salesforce_master where sf_code in  " +
                                " (select sf_reporting from salesforce_master where sf_code in  " +
                                " (select sf_reporting from salesforce_master where sf_code in  " +
                                " (select sf_reporting from salesforce_master where sf_code=@Sf_Code))))) " +
                                " or desig_code in ('PM','DM') and division_code=@Division)TB " +
                                //" union select cast (Mas_AddUser_Id as varchar) Sf_Code,Mas_AddUser_Name Sf_Name,'M' Desig_Code, '' SF_Email  " +
                                //" from mas_additional_user_rights)TB "+
                                " order by REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(DESIG_CODE,'SM','A'),'PM','B'),'DM','C'),'SS','D'),'SZ','E'),'ZM','F'),'RM','G'),'AM','H'),'M','I')  ";

            da.SelectCommand = cmd;
            DataSet dsRep = new DataSet();
            conn.Open();
            da.Fill(dsRep);
            conn.Close();

            if (dsRep.Tables[0].Rows.Count > 0)
            {
                objField = JsonConvert.SerializeObject(dsRep.Tables[0]);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return objField;
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod]
    public static string GetFieldForceNameMR(string obj_Session)
    {
        string objField = string.Empty;

        try
        {
            SqlConnection conn = new SqlConnection("Data Source=146.0.255.98;Initial Catalog=Allergan;Persist Security Info=True;User ID=sa;Password=VC7uBZsuKjn5fpj");

            SqlDataAdapter da = new SqlDataAdapter();
            SqlCommand cmd = conn.CreateCommand();

            cmd.CommandText = "SELECT  Sf_Code, Territory_name + '(' + Sf_Name + ') | ' + (SELECT TOP 1 Sf_Name FROM SalesForce_Master where sf_reporting = s.sf_reporting) sf_Name, Desig_Code sf_type, Desig_Code, Territory_name ,sf_name+' - '+Desig_Code+' - '+ Territory_name+' - '+ SF_Contact_Address3 sf, SF_Reporting, SF_Email " +
                                    " FROM    SalesForce_Master s inner join hqlist h on h.sf_member_code=s.sf_code" +
                                    " WHERE Sf_Code='" + obj_Session.Split('^')[2] + "' " +
                                    " AND s.Division_Code = '" + obj_Session.Split('^')[0] + "'";

            da.SelectCommand = cmd;
            DataSet dsRep = new DataSet();
            conn.Open();
            da.Fill(dsRep);
            conn.Close();

            if (dsRep.Tables[0].Rows.Count > 0)
            {
                objField = JsonConvert.SerializeObject(dsRep.Tables[0]);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return objField;
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod]
    public static string GetConsentDoctors(string obj_Sf_Code)
    {

        string objField = string.Empty;
        try
        {
            SqlConnection conn = new SqlConnection("Data Source=146.0.255.98;Initial Catalog=Allergan;Persist Security Info=True;User ID=sa;Password=VC7uBZsuKjn5fpj");

            SqlDataAdapter da = new SqlDataAdapter();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT '', d.Doctor_Name [Listed Doctor Name], d.Doctor_category [Category], " +
                                    "	d.Doctor_Specialty [Speciality], d.Doctor_Deisg [Qualification], d.Visit_hours [Class],  " +
                                    "	(SELECT Town_Name FROM Town_Master " +
                                    "	WHERE Town_Code = d.Town_Code) [Territory], Doctor_Email Email, Doctor_Mobile Mobile, Doctor_Code as ListedDrCode " +
                                    "	FROM Doctor_Master d " +
                                    "	WHERE d.Sf_Code = '" + obj_Sf_Code + "' AND d.Doctor_Active_flag = 0 AND ccontact = 1 " +
                                    "	order by d.Doctor_Name";
            da.SelectCommand = cmd;
            DataSet dsRep = new DataSet();
            conn.Open();
            da.Fill(dsRep);
            conn.Close();

            if (dsRep.Tables[0].Rows.Count > 0)
            {
                objField = JsonConvert.SerializeObject(dsRep.Tables[0]);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return objField;
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod]
    public static string GetNonConsentDoctors(string obj_Sf_Code)
    {
        string objField = string.Empty;
        try
        {
            SqlConnection conn = new SqlConnection("Data Source=146.0.255.98;Initial Catalog=Allergan;Persist Security Info=True;User ID=sa;Password=VC7uBZsuKjn5fpj");

            SqlDataAdapter da = new SqlDataAdapter();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT '', d.Doctor_Name [Listed Doctor Name], d.Doctor_category [Category], " +
                                    "	d.Doctor_Specialty [Speciality], d.Doctor_Deisg [Qualification], d.Visit_hours [Class],  " +
                                    "	(SELECT Town_Name FROM Town_Master " +
                                    "	WHERE Town_Code = d.Town_Code) [Territory], Doctor_Email Email, Doctor_Mobile Mobile, Doctor_Code as ListedDrCode " +
                                    "	FROM Doctor_Master d " +
                                    "	WHERE d.Sf_Code = '" + obj_Sf_Code + "' AND d.Doctor_Active_flag = 0 AND ISNULL(ccontact, 0) = 0 " +
                                    "	order by d.Doctor_Name";
            da.SelectCommand = cmd;
            DataSet dsRep = new DataSet();
            conn.Open();
            da.Fill(dsRep);
            conn.Close();

            if (dsRep.Tables[0].Rows.Count > 0)
            {
                objField = JsonConvert.SerializeObject(dsRep.Tables[0]);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return objField;
    }

    //public static object Get(string name)
    //{
    //    HttpContext context = HttpContext.Current;
    //    object value = null;
    //    String[] cookies = context.Request.Cookies.AllKeys;
    //    for (int i = 0; i < cookies.Length; i++)
    //    {
    //        HttpCookie cookie = context.Request.Cookies[cookies[i]];
    //        if (cookie.Name.StartsWith("ASPSESSION"))
    //        {
    //            System.Uri uri = context.Request.Url;
    //            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(uri.Scheme + "://" + uri.Host + ":" + uri.Port.ToString() + "/Services/AspSession.asp?mode=get&name=" + name);
    //            request.Headers.Add("Cookie: " + cookie.Name + "=" + cookie.Value);
    //            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
    //            Stream responseStream = response.GetResponseStream();
    //            System.Text.Encoding encode = System.Text.Encoding.GetEncoding("utf-8");
    //            StreamReader readStream = new StreamReader(responseStream, encode);
    //            value = readStream.ReadToEnd();
    //            response.Close();
    //            readStream.Close();
    //            break;
    //        }
    //    }
    //    return value;
    //}
}

#region Parameters
public class Field_Name
{
    public string Field_Sf_Code { get; set; }
    public string Field_Sf_Name { get; set; }
    public string Field_SF_Email { get; set; }
}
#endregion 