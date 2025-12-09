using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.IO;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

public partial class MasterFiles_Common_Doctor_Updation_FDC : System.Web.UI.Page
{
    DataSet dsListedDR = null;
    DataSet dsDoctor = new DataSet();
    DataSet dsdiv = null;
    string sf_code = string.Empty;
    string div_code = string.Empty;
    string strdiv_code = string.Empty;
    string sf_type = string.Empty;
    string Common_DR_Code = string.Empty;
    string strsf_code = string.Empty;
    string strFieledForceName = string.Empty;
    string str_terrcode = string.Empty;
    string AllocateIds = string.Empty;
    string Allocate = string.Empty;
    DataSet dsSpec = new DataSet();
    string Spec_SName = string.Empty;
    ListItem liTerr = new ListItem();
    DataTable dtDoctor;
    DataTable dtCatg = new DataTable();
    DataTable dtDoctor1;
    DataTable dtDoctor2;
    DataTable dtDoctor3;
    DataTable dtDoctor4;
    DataTable dtDoctor5;
    DataTable dtDoctor6;
    DataSet dsTP = null;
    string[] sfCode;
    string[] terrCode;
    int maxrows = 0;
    int currow = 0;
    int i = 0;
    int request_type = -1;
    int iIndex;
    int iIndexterr;
    int request_doctor = -1;
    DataSet dsTerr = new DataSet();
    DataSet dsTerritory = new DataSet();
    DataSet dslstSpec = new DataSet();
    DataSet dslstCat = new DataSet();
    DataSet dslstCls = new DataSet();
    DataSet dsProd = new DataSet();
    string MrCode = string.Empty;
    string mode = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        sf_type = Session["sf_type"].ToString();
        sf_code = Session["sf_code"].ToString();
        if (sf_type == "3")
        {
            div_code = Session["division_code"].ToString();
        }
        else
        {
            div_code = Session["div_code"].ToString();
        }

        if (div_code.Contains(','))
        {
            div_code = div_code.Remove(div_code.Length - 1);
        }
        hdndivCode.Value = div_code;
        MrCode = Request.QueryString["mrcode"].ToString();
        mode = Request.QueryString["mode"].ToString();

        //    div_code = Session["div_code"].ToString();
        Division dv = new Division();
        // menu1.FindControl("btnBack").Visible = false;
        // menu1.Title = Page.Title;
        Session["backurl"] = "Common_Doctor_List_FDC.aspx";


        if (!Page.IsPostBack)
        {
            SalesForce sf = new SalesForce();
            dsdiv = sf.getSfName_Mr(MrCode);
            if (dsdiv.Tables[0].Rows.Count > 0)
            {
                strFieledForceName = dsdiv.Tables[0].Rows[0]["Sf_Name"].ToString();
                LblForceName.Text = "Field Force Name : " + strFieledForceName;
            }
            //if (Request.QueryString["type"] != null)
            //{
            //    if ((Request.QueryString["type"].ToString() == "1"))
            //    {
            FillCategory();

            FillTerritory();


            request_doctor = Convert.ToInt32(Request.QueryString["C_Doctor_Code"]);
            request_type = Convert.ToInt16(Request.QueryString["type"]);


            LoadDoctor(request_type, request_doctor);


            //}

            //}
        }
    }
    private void FillTerritory()
    {
        Territory terr = new Territory();
        dsTerritory = terr.getTerritory_Transfer(sf_code);
        if (dsTerritory.Tables[0].Rows.Count > 0)
        {
            ddlterr.DataTextField = "Territory_Name";
            ddlterr.DataValueField = "Territory_Code";
            ddlterr.DataSource = dsTerritory;
            ddlterr.DataBind();
        }
    }

    private void FillCategory()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.Common_Category(div_code);
        ddlCatg.DataTextField = "Doc_Cat_SName";
        ddlCatg.DataValueField = "Doc_Cat_Code";
        ddlCatg.DataSource = dsListedDR;
        ddlCatg.DataBind();
    }


    private void LoadDoctor(int request_type, int request_doctor)
    {
        if (request_type == 1)
        {
            btnsubmit.Visible = true;
            btnApprove.Visible = false;
            btnReject.Visible = false;
            ListedDR lst = new ListedDR();
            dsListedDR = lst.getCommonDr_List_Edit_Fdc(request_doctor);
            if (dsListedDR.Tables[0].Rows.Count > 0)
            {
                Common_DR_Code = dsListedDR.Tables[0].Rows[0]["C_Doctor_Code"].ToString();
                lbldr.Text = dsListedDR.Tables[0].Rows[0]["C_Doctor_Name"].ToString();
                lblRAddr.Text = dsListedDR.Tables[0].Rows[0]["C_Doctor_Address"].ToString();
                lblCliAddr.Text = dsListedDR.Tables[0].Rows[0]["C_Doctor_Hos_Addr"].ToString();
                lblMob.Text = dsListedDR.Tables[0].Rows[0]["C_Doctor_Mobile"].ToString();
                lblHosp.Text = dsListedDR.Tables[0].Rows[0]["C_Doc_Hospital"].ToString();
                //    ddlQual.SelectedValue = dsListedDR.Tables[0].Rows[0].ItemArray.GetValue(5).ToString();
                lblQua.Text = dsListedDR.Tables[0].Rows[0]["Qual_Short_Name"].ToString();

                lblgender.Text = dsListedDR.Tables[0].Rows[0]["state"].ToString();

                lblSpe.Text = dsListedDR.Tables[0].Rows[0]["Speciality_Short_Name"].ToString();

                lblareaName.Text = dsListedDR.Tables[0].Rows[0]["Drs_City"].ToString();

                //  strsf_code = dsListedDR.Tables[0].Rows[0].ItemArray.GetValue(15).ToString();
                //  str_terrcode = dsListedDR.Tables[0].Rows[0].ItemArray.GetValue(17).ToString();
                //lblHQ.Text = dsListedDR.Tables[0].Rows[0]["MR_HQ_Name"].ToString();
                lblMail.Text = dsListedDR.Tables[0].Rows[0]["Email_ID"].ToString();

            }
        }
        else if (mode == "Existing")
        {
            btnsubmit.Visible = false;
            ListedDR lst = new ListedDR();
            if (sf_code.Contains("MGR"))
            {
                dsListedDR = lst.getExisting_dr_Ex_mgr(MrCode, Convert.ToString(request_doctor), Request.QueryString["ListedDrCode"]);
            }
            else if (sf_code.Contains("admin"))
            {
                dsListedDR = lst.getExisting_dr_Ex(MrCode, Convert.ToString(request_doctor), Request.QueryString["ListedDrCode"]);
            }
            if (dsListedDR.Tables[0].Rows.Count > 0)
            {
                Common_DR_Code = dsListedDR.Tables[0].Rows[0]["C_Doctor_Code"].ToString();
                lbldr.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Name"].ToString();
                lblRAddr.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Address1"].ToString();
                lblCliAddr.Text = dsListedDR.Tables[0].Rows[0]["Hospital_Address"].ToString();
                lblHosp.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Hospital"].ToString();
                lblMob.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Mobile"].ToString();

                lblgender.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Sex"].ToString();
                lblareaName.Text = dsListedDR.Tables[0].Rows[0]["City"].ToString();
                //lblQua.Text = dsListedDR.Tables[0].Rows[0]["Qual_Short_Name"].ToString();
                // lblSpe.Text = dsListedDR.Tables[0].Rows[0]["Speciality_Short_Name"].ToString();
                lblQua.Visible = false;
                lblSpe.Visible = false;
                lblqum.Visible = false;
                lblS.Visible = false;
                lblcol.Visible = false;
                lblcolQ.Visible = false;

                ddlCatg.SelectedValue = dsListedDR.Tables[0].Rows[0]["Doc_Cat_Code"].ToString();
                ddlCatg.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["Doc_Cat_Name"].ToString();

                ddlterr.SelectedValue = dsListedDR.Tables[0].Rows[0]["territory_code"].ToString();
                ddlterr.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["territory_Name"].ToString();

                //   ddlQual.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["Qual_Short_Name"].ToString();

                // lblReg.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_RegNo"].ToString();

                //  strsf_code = dsListedDR.Tables[0].Rows[0].ItemArray.GetValue(15).ToString();
                //  str_terrcode = dsListedDR.Tables[0].Rows[0].ItemArray.GetValue(17).ToString();
                //  lblHQ.Text = dsListedDR.Tables[0].Rows[0]["MR_HQ_Name"].ToString();
                lblMail.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Email"].ToString();
                ddlterr.Enabled = false;


                ddlCatg.Enabled = false;





            }


        }
        else if (mode == "New")
        {
            btnsubmit.Visible = false;
            ListedDR lst2 = new ListedDR();
            dsListedDR = lst2.getNew_dr(MrCode, Convert.ToString(request_doctor));
            if (dsListedDR.Tables[0].Rows.Count > 0)
            {
                Common_DR_Code = dsListedDR.Tables[0].Rows[0]["C_Doctor_Code"].ToString();
                lbldr.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Name"].ToString();
                lblRAddr.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Address1"].ToString();
                lblCliAddr.Text = dsListedDR.Tables[0].Rows[0]["Hospital_Address"].ToString();
                lblMob.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Mobile"].ToString();


                ddlCatg.SelectedValue = dsListedDR.Tables[0].Rows[0]["Doc_Cat_Code"].ToString();
                ddlCatg.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["Doc_Cat_Name"].ToString();

                ddlterr.SelectedValue = dsListedDR.Tables[0].Rows[0]["territory_code"].ToString();
                ddlterr.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["territory_Name"].ToString();

                //   ddlQual.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["Qual_Short_Name"].ToString();


                //  strsf_code = dsListedDR.Tables[0].Rows[0].ItemArray.GetValue(15).ToString();
                //  str_terrcode = dsListedDR.Tables[0].Rows[0].ItemArray.GetValue(17).ToString();
                //  lblHQ.Text = dsListedDR.Tables[0].Rows[0]["MR_HQ_Name"].ToString();
                lblMail.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Email"].ToString();
                ddlterr.Enabled = false;


                ddlCatg.Enabled = false;


            }
        }
    }

    private void FillDiv()
    {

        for (int j = 0; j < dsdiv.Tables[0].Rows.Count; j++)
        {
            GridView gv = new GridView();
            gv.CssClass = "aclass";
            gv.Attributes.Add("class", "aclass");

            Label lbl = new Label();
            lbl.CssClass = "lbl";
            lbl.Attributes.Add("class", "lbl");

            if (dsdiv.Tables[0].Rows.Count > 0)
            {
                lbl.Text = dsdiv.Tables[0].Rows[j]["Division_Name"].ToString();
                // state_code = dsdiv.Tables[0].Rows[j]["State_Code"].ToString();
            }

            gv.DataSource = dsdiv;
            gv.DataBind();
            if (dsdiv.Tables[0].Rows.Count > 0)
            {
                lbl.Attributes.Add("align", "center");
                pnl.Controls.Add(lbl);
                pnl.Controls.Add(gv);

            }
        }
    }




    protected void btnsubmit_Click(object sender, EventArgs e)
    {
        string Spec_Short_Name = string.Empty;
        string StrSpec_Code = string.Empty;
        string StrTerritory_Code = string.Empty;
        string StrCat_Code = string.Empty;
        string StrCls_Code = string.Empty;
        string strUsername = string.Empty;
        string Doc_Type = string.Empty;
        string StrQua_Code = string.Empty;
        string StrSpec_SName = string.Empty;
        string StrCat_SName = string.Empty;
        string StrCls_SName = string.Empty;
        string StrQua_SName = string.Empty;
        int ListerDrCode;

        string DR_Name = lbldr.Text.Trim();


        string DR_Mobile = lblMob.Text.ToString();
        string DR_Address = lblRAddr.Text.ToString();
        string DR_Clinic = lblHosp.Text.Trim();
        string Hosp_Address = lblCliAddr.Text.Trim();
        // string DR_Hq = lblHQ.Text.Trim();



        string DR_Email = lblMail.Text.Trim();
        //   string DR_Reg = lblReg.Text.Trim();
        //  string DR_Area = lblArea.Text.Trim();
        SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
        conn.Open();
        DataSet dslstQua = new DataSet();
        ListedDR lstDR = new ListedDR();

        dslstQua = lstDR.GetQua_Upload(lblQua.Text.Trim(), div_code);
        if (dslstQua.Tables[0].Rows.Count > 0)
        {
            StrQua_Code = dslstQua.Tables[0].Rows[0][0].ToString();
            StrQua_SName = dslstQua.Tables[0].Rows[0][1].ToString();
        }
        Doctor dcc = new Doctor();
        dslstSpec = dcc.getDocspec_Div(div_code, lblSpe.Text.Trim());
        if (dslstSpec.Tables[0].Rows.Count > 0)
        {
            StrSpec_Code = dslstSpec.Tables[0].Rows[0][0].ToString();
            StrSpec_SName = dslstSpec.Tables[0].Rows[0][1].ToString();

        }

        //dslstCat = lstDR.GetDoc_Cat_Code(ddlCatg.SelectedItem.Text.Trim(),div_code);
        //if (dslstCat.Tables[0].Rows.Count > 0)
        //{
        //    StrCat_Code = dslstCat.Tables[0].Rows[0][0].ToString();
        //    StrCat_SName = dslstCat.Tables[0].Rows[0][1].ToString();
        //}
        Doctor dc = new Doctor();
        ListedDR ls = new ListedDR();
        dslstCls = ls.GetClass_Code("Nil", div_code);
        if (dslstCls.Tables[0].Rows.Count > 0)
        {
            StrCls_Code = dslstCls.Tables[0].Rows[0]["Doc_ClsCode"].ToString();
            StrCls_SName = dslstCls.Tables[0].Rows[0]["Doc_ClsSName"].ToString();
        }

        //Territory terr = new Territory();
        //int terrcode = terr.GetterrCode();
        //dsTerr = lstDR.GetTerritory_Upload(ddlterr.SelectedItem.Text.Trim(), sf_code, div_code);
        //if (dsTerr.Tables[0].Rows.Count > 0)
        //{
        //    StrTerritory_Code = dsTerr.Tables[0].Rows[0][0].ToString();
        //}
        //if (dsTerr.Tables[0].Rows.Count == 0)
        //{
        //    string strQry = "insert into Mas_Territory_Creation (Territory_Code,Territory_Name,Territory_Cat,Territory_Sname,division_code, " +
        //        " SF_Code,Territory_Active_Flag,Created_date,Alias_Name) " +
        //        " VALUES('" + terrcode + "', '" + DR_Hq + "' , 1 , null, " +
        //        " '" + div_code + "', '" + sf_code + "', 0, getdate(),'"+lblCity.Text.Trim()+"')";
        //    SqlCommand cmd1 = new SqlCommand(strQry, conn);
        //    cmd1.ExecuteNonQuery();
        //}
        //dsTerr = lstDR.GetTerritory_Upload(DR_Hq, sf_code, div_code);
        //if (dsTerr.Tables[0].Rows.Count > 0)
        //{
        //    StrTerritory_Code = dsTerr.Tables[0].Rows[0][0].ToString();
        //}
        using (SqlConnection connection = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString))
        {

            connection.Open();
            SqlCommand command = connection.CreateCommand();
            SqlTransaction transaction;

            transaction = connection.BeginTransaction();

            command.Connection = connection;

            command.Transaction = transaction;



            try
            {

                SqlConnection con1 = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);

                string ChkHead = "select C_Doctor_Code from mas_common_drs where C_Doctor_Code ='" + Request.QueryString["C_Doctor_Code"] + "' and  Allocated_IDs like '%" + sf_code + "%' ";
                SqlCommand cmd1;
                cmd1 = new SqlCommand(ChkHead, con1);
                con1.Open();
                SqlDataAdapter da1 = new SqlDataAdapter(cmd1);

                da1.Fill(dsDoctor);
                con1.Close();
                //    dsSecHead = ss.Get_Head_Slno_Tran(ddlDivision.SelectedValue, strSf_Code);
                if (dsDoctor.Tables[0].Rows.Count > 0)
                {
                    //  command.CommandText = "select count(C_Doctor_Code) from Mas_ListedDr where C_Doctor_Code =" + Request.QueryString["C_Doctor_Code"] + " and sf_code = '" + sf_code + "' and ListedDr_Active_Flag=0 ";
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Already Exist');window.close();window.opener.location.reload();</script>");
                }
                else
                {

                    ListedDR objListedDR = new ListedDR();
                    ListerDrCode = objListedDR.GetListedDrCode();
                    command.CommandText = "insert into Mas_ListedDr (ListedDrCode,SF_Code,ListedDr_Name,ListedDr_Address1,ListedDr_Hospital,Hospital_Address,ListedDr_Email,Doc_QuaCode,ListedDr_Phone,ListedDr_Mobile,Territory_Code,Doc_Special_Code,Doc_Cat_Code,Doc_ClsCode, ListedDr_Active_Flag, ListedDr_Created_Date, division_code,Visit_Hours,visit_days,ListedDr_Sl_No,SLVNo,LastUpdt_Date, Doc_Type,Doc_Cat_ShortName,Doc_Spec_ShortName,Doc_Qua_Name,Doc_Class_ShortName,C_Doctor_Code,ListedDr_Sex,Visiting_Card,City) " +
                     " VALUES('" + ListerDrCode + "', '" + sf_code + "', '" + DR_Name + "', '" + DR_Address + "','" + DR_Clinic + "','" + Hosp_Address + "','" + DR_Email + "','" + StrQua_Code + "','','" + DR_Mobile + "', '" + ddlterr.SelectedValue + "', '" + StrSpec_Code + "','" + ddlCatg.SelectedValue + "', '" + StrCls_Code.Trim() + "', 2, getdate(),'" + div_code + "', '','','" + ListerDrCode + "' ,'" + ListerDrCode + "',getdate(), '','" + ddlCatg.SelectedItem.Text.Trim() + "','" + StrSpec_SName.Trim() + "','" + StrQua_SName.Trim() + "','" + StrCls_SName.Trim() + "','" + Request.QueryString["C_Doctor_Code"] + "','" + lblgender.Text.Trim() + "','','" + lblareaName.Text.Trim() + "')";


                    command.ExecuteNonQuery();

                    command.CommandText = "insert into Mas_ListedDr_App (ListedDrCode,SF_Code,ListedDr_Name,ListedDr_Address1,ListedDr_Hospital,Hospital_Address,ListedDr_Email,Doc_QuaCode,ListedDr_Phone,ListedDr_Mobile,Territory_Code,Doc_Special_Code,Doc_Cat_Code,Doc_ClsCode, ListedDr_Active_Flag, ListedDr_Created_Date, division_code,Visit_Hours,visit_days,ListedDr_Sl_No,SLVNo,LastUpdt_Date, Doc_Type,Doc_Cat_ShortName,Doc_Spec_ShortName,Doc_Qua_Name,Doc_Class_ShortName,C_Doctor_Code,ListedDr_Sex,Visiting_Card,City) " +
                    " VALUES('" + ListerDrCode + "', '" + sf_code + "', '" + DR_Name + "', '" + DR_Address + "','" + DR_Clinic + "','" + Hosp_Address + "','" + DR_Email + "','" + StrQua_Code + "','','" + DR_Mobile + "', '" + ddlterr.SelectedValue + "', '" + StrSpec_Code + "','" + ddlCatg.SelectedValue + "', '" + StrCls_Code.Trim() + "', 2, getdate(),'" + div_code + "', '','','" + ListerDrCode + "' ,'" + ListerDrCode + "',getdate(), '','" + ddlCatg.SelectedItem.Text.Trim() + "','" + StrSpec_SName.Trim() + "','" + StrQua_SName.Trim() + "','" + StrCls_SName.Trim() + "','" + Request.QueryString["C_Doctor_Code"] + "','" + lblgender.Text.Trim() + "','','" + lblareaName.Text.Trim() + "')";


                    command.ExecuteNonQuery();

                    command.CommandText = "update mas_common_drs set Allocated_IDs =Allocated_IDs+'" + sf_code + "'+','  where C_Doctor_Code= '" + Request.QueryString["C_Doctor_Code"] + "' ";

                    command.ExecuteNonQuery();


                    transaction.Commit();
                    connection.Close();
                    //  ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Created Successfully'); { self.close() };</script>");
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Submitted Successfully');window.close();window.opener.location.reload();</script>");
                }





            }


            catch (Exception ex)
            {

                Console.WriteLine("Commit Exception Type: {0}", ex.GetType());

                Console.WriteLine("Message: {0}", ex.Message);


                // Attempt to roll back the transaction.
                try
                {

                    transaction.Rollback();

                }

                catch (Exception ex2)
                {

                    // This catch block will handle any errors that may have occurred
                    // on the server that would cause the rollback to fail, such as
                    // a closed connection.
                    Console.WriteLine("Rollback Exception Type: {0}", ex2.GetType());

                    Console.WriteLine("  Message: {0}", ex2.Message);

                }
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Error Exists!');</script>");

            }
        }
    }
    protected void btnApprove_Click(object sender, EventArgs e)
    {
        int iReturn = -1;


        if (mode == "Existing")
        {
            if (sf_code.Contains("MGR"))
            {
                ListedDR LstDoc = new ListedDR();
                //  iReturn = LstDoc.Approve(sQryStr, ListedDR, 1, 3);
               // iReturn = LstDoc.ApproveAdd_FDC_mgr(MrCode, Request.QueryString["ListedDrCode"], 5, 2, Session["sf_name"].ToString(), Request.QueryString["C_Doctor_Code"].ToString());
                iReturn = LstDoc.ApproveAdd_FDC_mgr(MrCode, Request.QueryString["ListedDrCode"], 5, 2, Session["sf_name"].ToString(), Request.QueryString["C_Doctor_Code"].ToString(),div_code);

                if (iReturn > 0)
                {
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Approved Successfully');window.close();window.opener.location.reload();</script>");
                }
            }
            else if (sf_code.Contains("admin"))
            {
                ListedDR LstDoc = new ListedDR();
                //  iReturn = LstDoc.Approve(sQryStr, ListedDR, 1, 3);
               // iReturn = LstDoc.ApproveAdd_FDC_admin(MrCode, Request.QueryString["ListedDrCode"], 0, 5, "admin", Request.QueryString["C_Doctor_Code"].ToString());
                iReturn = LstDoc.ApproveAdd_FDC_admin(MrCode, Request.QueryString["ListedDrCode"], 0, 5, "admin", Request.QueryString["C_Doctor_Code"].ToString(),div_code);
                if (iReturn > 0)
                {
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Approved Successfully');window.close();window.opener.location.reload();</script>");
                }

            }

        }





    }
    protected void btnReject_Click(object sender, EventArgs e)
    {
        try
        {
            btnApprove.Visible = false;
            txtreject.Visible = true;
            btnConfirmRej.Visible = true;
            btnReject.Visible = false;
            lblRejectReason.Visible = true;
            txtreject.Focus();
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnConfirmRej_Click(object sender, EventArgs e)
    {
        int iReturn = -1;

        // De-Activate Listed Doctor
        ListedDR LstDoc = new ListedDR();
        iReturn = LstDoc.Reject_Approve_Temp_FDC(MrCode, Request.QueryString["ListedDrCode"], 4, 5, "admin", txtreject.Text.Trim(), Request.QueryString["C_Doctor_Code"].ToString());


        if (iReturn != -1)
        {
            ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Rejected Successfully');window.close();window.opener.location.reload();</script>");

        }
    }
}
