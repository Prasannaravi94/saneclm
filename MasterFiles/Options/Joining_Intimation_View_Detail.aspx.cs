using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Data.OleDb;
using System.Data.Sql;
using System.Data.SqlClient;
using System.IO;
using System.Configuration;
using System.Data.Common;
using System.Collections;
using System.Text;

public partial class MasterFiles_Options_Joining_Intimation_View_Detail : System.Web.UI.Page
{
    string dspstr = string.Empty;
    string div_code = string.Empty;
    DataSet dsSalesForce = new DataSet();
    bool errupl = true;
    string sfall = string.Empty;
    string sfCode = string.Empty;
    string Username = string.Empty;
    SqlCommand cmd1;
    string str1 = "";
    string pFrom, pTo, pdate, pname, pdesig, phq, pjoin, pinpresenceof, pmaillingaddress, pmob, ppf, puan, psigwithdate;
    string pname_off, pacNo_off,pbranchcode_off,pbranchname;
    string ptyp;


    SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
    DataSet ds;
    DataTable Dt;
    protected void Page_Load(object sender, EventArgs e)
    {
        sfall = Request.QueryString["jngcode"].ToString();
        div_code = Request.QueryString["div"].ToString();
        ptyp = Request.QueryString["typ"].ToString();
        //  sfCode = Session["sf_code"].ToString();
        if (!Page.IsPostBack)
        {
            //menu1.Title = this.Page.Title;
            //menu1.FindControl("btnBack").Visible = false;
            //FillReporting();  
            FillMRManagers();
            ddlFieldForce.SelectedValue = sfall;
            lblFieldForce.Text = " Fieldforce Name " + ddlFieldForce.SelectedItem.Text;
            Loaddata();
        }
        ddlFieldForce.Visible = false;
        if (ptyp == "view")
        {
            btnsave.Visible = false;
            DPC_date1.Enabled = false;
            DPC_date2.Enabled = false;

            TxtName.Enabled = false;
            TxtDesig.Enabled = false;
            TxtHq.Enabled = false;
            Txtpre.Enabled = false;
            TxtMail.Enabled = false;
            TxtmOB.Enabled = false;
            TxtpF.Enabled = false;
            TxtUAn.Enabled = false;
            TxtSig.Enabled = false;
            TxtOfName.Enabled = false;
            TxtOfAcc.Enabled = false;
            TxtOfBraC.Enabled = false;
            TxtOfBraN.Enabled = false;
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

    private void Loaddata()
    {
        string sf = "";
        if (Session["sf_name"] != null)
        {
            sf = sf + Session["sf_name"] + " - ";
        }
        if (Session["Designation_Short_Name"] != null)
        {
            sf = sf + Session["Designation_Short_Name"] + " - ";
        }
        if (Session["Sf_HQ"] != null)
        {
            sf = sf + Session["Sf_HQ"];
        }
        pFrom = sf;
        pTo = "The Sales Admn. Dept.";
        fromid.InnerText = pFrom;
        toid.InnerText = pTo;
        using (SqlConnection connection = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString))
        {
            //Click here to Prepare Your Tour Plan for the Month of December 2023
            if (connection.State == ConnectionState.Closed) connection.Open();
            SqlCommand command = connection.CreateCommand();
            SqlDataAdapter da = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            command.CommandText = "select JI.*,CONVERT(char(10), Trans_Date,126)dt1,CONVERT(char(10), Joined_On,126)dt2 from Joining_Intimation JI where Sf_Code = '" + ddlFieldForce.SelectedValue + "' and Division_Code='" + div_code + "' ";
            da = new SqlDataAdapter(command);
            dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                fromid.InnerText = dt.Rows[0]["From_Dept"].ToString();
                toid.InnerText = dt.Rows[0]["To_Dept"].ToString();
                //DPC_date1.Text = dt.Rows[0]["dt1"].ToString();
                DPC_date1.Text = DateTime.Now.ToString(dt.Rows[0]["dt1"].ToString());
                TxtName.Text = dt.Rows[0]["Name"].ToString();
                TxtDesig.Text = dt.Rows[0]["Designation"].ToString();
                TxtHq.Text = dt.Rows[0]["Headquarter"].ToString();
                DPC_date2.Text = DateTime.Now.ToString(dt.Rows[0]["dt2"].ToString());
                Txtpre.Text = dt.Rows[0]["In_presence_of"].ToString();
                TxtMail.Text = dt.Rows[0]["Mailling_Address"].ToString();
                TxtmOB.Text = dt.Rows[0]["Mobile_No"].ToString();
                TxtpF.Text = dt.Rows[0]["PF_No"].ToString();
                TxtUAn.Text = dt.Rows[0]["UAN_No"].ToString();
                TxtSig.Text = dt.Rows[0]["Signature_in_full_with_date"].ToString();
                TxtOfName.Text = dt.Rows[0]["Name_Off"].ToString();
                TxtOfAcc.Text = dt.Rows[0]["AC_No_Off"].ToString();
                TxtOfBraC.Text = dt.Rows[0]["Branch_Code_Off"].ToString();
                TxtOfBraN.Text = dt.Rows[0]["Branch_Name_Off"].ToString();
            }
        }
    }
    protected void btnsave_OnClick(object sender, EventArgs e)
    {
        //pFrom = "Admin -";
        pTo = "The Sales Admn. Dept.";
        pFrom =fromid.InnerText;
        pTo = toid.InnerText;
        pdate = DPC_date1.Text;
        pname = TxtName.Text;
        pdesig = TxtDesig.Text;
        phq = TxtHq.Text;
        pjoin = DPC_date2.Text;
        pinpresenceof = Txtpre.Text;
        pmaillingaddress = TxtMail.Text;
        pmob = TxtmOB.Text;
        ppf = TxtpF.Text;
        puan = TxtUAn.Text;
        psigwithdate = TxtSig.Text;
        pname_off = TxtOfName.Text;
        pacNo_off = TxtOfAcc.Text;
        pbranchcode_off = TxtOfBraC.Text;
        pbranchname = TxtOfBraN.Text;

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
            command.CommandText = "select * from Joining_Intimation where Sf_Code = '" + ddlFieldForce.SelectedValue +"' ";
            da = new SqlDataAdapter(command);
            dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count == 0)
            {
                command.CommandText = " insert into Joining_Intimation " +
                      "( SessId,SessName,Sf_Code ,From_Dept,To_Dept ,Trans_Date,Name ,Designation,Headquarter ,Joined_On " +
                      ",In_presence_of,Mailling_Address,Mobile_No,PF_No,UAN_No,Signature_in_full_with_date,Name_Off" +
                    ",AC_No_Off  , Branch_Code_Off ,Branch_Name_Off ,Division_Code  ,Act_Status ,Crdt) values " +
                    "( '" + Session["sf_code"].ToString() + "','" + Session["sf_name"].ToString() + "','" + ddlFieldForce.SelectedValue + "','" + pFrom + "','" + pTo + "','" + pdate + "','" + pname + "','" + pdesig + "','" + phq + "','" + pjoin + "','" + pinpresenceof + "','" + pmaillingaddress + "','" + pmob + "','" + ppf + "','" + puan + "','" + psigwithdate + "','" + pname_off + "','" + pacNo_off + "','" + pbranchcode_off + "','" + pbranchname + "','" + div_code.ToString() + "',0,getdate()) ";
                command.ExecuteNonQuery();
                string dsp = "<SCRIPT LANGUAGE='javascript'>alert('Joining Intimation has beeen Saved Successfully');window.location.href='Joining_Intimation_View_Detail.aspx?jngcode=" + sfall + "&div=" + div_code + "&typ=" + ptyp + "&det='</script>";
                ClientScript.RegisterStartupScript(GetType(), "Message", dsp);
               
            } else
            {
                command.CommandText = "update Joining_Intimation set Modify_App_Id='" + Session["sf_code"].ToString() + "',Modify_App_Name='" + Session["sf_name"].ToString() + "',Trans_Date='" + pdate.ToString() + "',Name='" + pname.ToString() + "',Designation='" + pdesig.ToString() + "',Headquarter='" + phq.ToString() + "',Joined_On='" + pjoin.ToString() + "',In_presence_of='" + pinpresenceof.ToString() + "',Mailling_Address='" + pmaillingaddress.ToString() + "',Mobile_No='" + pmob.ToString() + "',PF_No='" + ppf.ToString() + "',UAN_No='" + puan.ToString() + "',Signature_in_full_with_date='" + psigwithdate.ToString() + "',Name_Off='" + pname_off.ToString() + "',AC_No_Off='" + pacNo_off.ToString() + "',Branch_Code_Off='" + pbranchcode_off.ToString() + "',Branch_Name_Off='" + pbranchname.ToString() + "',Updt=getdate() where Sf_Code='" + ddlFieldForce.SelectedValue + "' and Division_Code='"+ div_code  + "' ";
                command.ExecuteNonQuery();
                string dsp = "<SCRIPT LANGUAGE='javascript'>alert('Joining Intimation has beeen Updated Successfully');window.location.href='Joining_Intimation_View_Detail.aspx?jngcode=" + sfall + "&div=" + div_code + "&typ=" + ptyp + "&det='</script>";
                ClientScript.RegisterStartupScript(GetType(), "Message", dsp);
            }
            transaction.Commit();
            connection.Close();
        }
    }
    protected void ddlFieldForce_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        Clear();
        Loaddata();
    }
    private void Clear()
    {
        DPC_date1.Text = "";
        TxtName.Text = "";
        TxtDesig.Text = "";
        TxtHq.Text = "";
        DPC_date2.Text = "";
        Txtpre.Text = "";
        TxtMail.Text = "";
        TxtmOB.Text = "";
        TxtpF.Text = "";
        TxtUAn.Text = "";
        TxtSig.Text = "";
        TxtOfName.Text = "";
        TxtOfAcc.Text = "";
        TxtOfBraC.Text = "";
        TxtOfBraN.Text = "";
    }

}
