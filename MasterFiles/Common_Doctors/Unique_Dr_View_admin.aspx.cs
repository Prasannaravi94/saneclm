using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.IO;
using System.Data.SqlClient;
public partial class MasterFiles_Common_Doctors_Unique_Dr_View_admin : System.Web.UI.Page
{
    #region "Declaration"
    DataSet dsDoc = null;
    DataSet dsListedDR = null;
    DataSet dsSalesForce = null;
    DataSet dsadm = null;
    DataSet dsPro1 = new DataSet();
    DataSet dsPro2 = new DataSet();
    DataSet dsPro3 = new DataSet();
    DataSet dsPro4 = new DataSet();
    DataSet dsPro5 = new DataSet();
    string div_code = string.Empty;
    string sfCode = string.Empty;
    int search = 0;
    string Listed_DR_Code = string.Empty;
    string Listed_DR_Name = string.Empty;
    string Listed_DR_Address = string.Empty;
    string Listed_DR_Catg = string.Empty;
    string Listed_DR_Spec = string.Empty;
    string Listed_DR_Class = string.Empty;
    string Listed_DR_Qual = string.Empty;
    string Listed_DR_Terr = string.Empty;
    string Territory = string.Empty;
    string Activity_Date = string.Empty;
    string Category = string.Empty;
    string Spec = string.Empty;
    string Qual = string.Empty;
    string Class = string.Empty;
    string sf_type = string.Empty;
    int iCnt = -1;
    string sf_code = string.Empty;
    string Find = string.Empty;
    DataSet dsTerritory = null;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    int time;
    int i = 0;
    string state_cd = string.Empty;
    string sState = string.Empty;
    string[] statecd;
    DataSet dsDivision = new DataSet();
    DataSet dslstCls = new DataSet();
    string Visiting_card = string.Empty;
    string MrCode = string.Empty;
    int request_doctor;
    string Listeddrcode = string.Empty;
    string Common_DR_Code = string.Empty;
    string typedr = string.Empty;
    string Product_Map = string.Empty;
    DataSet dsProd = new DataSet();
    DataSet dsSpec = new DataSet();
    string sf_name = string.Empty;
    string Spec_SName = string.Empty;
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {

        sf_type = Session["sf_type"].ToString();
        sf_code = Session["sf_code"].ToString();
        sf_name = Session["sf_name"].ToString();
        MrCode = Request.QueryString["mrcode"].ToString();
        request_doctor = Convert.ToInt32(Request.QueryString["C_Doctor_Code"]);
        Listeddrcode = Request.QueryString["ListedDrCode"];
        typedr = Request.QueryString["type"].ToString();
        if (sf_type == "3")
        {
            div_code = Session["div_code"].ToString();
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
        if (!Page.IsPostBack)
        {
            FillQualification();
            //FillState();
            FillSpeciality();
            FillTerritory();
            FillCategory();
            FillArea();
            Call_Date();

            FillDoc();
            FindSalesForce(txtName.Text, ddlarea.SelectedItem.Text.Trim(), txtMobile.Text, ddlGen.SelectedItem.Text.Trim(), ddlSpec.SelectedItem.Text.Trim(), ddlQual.SelectedItem.Text.Trim());

        }
    }
    private void FindSalesForce(string Doc_Name, string areaName, string mob, string gender, string Spec, string Qua)
    {

        string sFind = string.Empty;
        string sFind1 = string.Empty;

        //  sFind = "  (C_Doctor_Name like '%" + Doc_Name + "%' and C_Doctor_Cat_Name like '% " + Cat + "%' and C_Doctor_HQ like '% " + Hq + "%' and C_Doctor_Qual_Name like '% " + Qual + "%' ) AND Division_Code in ('" + div_code + "') ";


        if (!string.IsNullOrWhiteSpace(Doc_Name))
        {
            sFind += " and ([C_Doctor_Name] like '%" + Doc_Name.Trim() + "%')";
        }


        //if (!string.IsNullOrWhiteSpace(Qual))
        //{
        //    sFind += " and ([C_Doctor_Qual_Name] like '%" + Qual.Trim() + "%')";
        //}
        //if (!string.IsNullOrWhiteSpace(Spec))
        //{
        //    sFind += " and ([C_Doctor_Spl_Name] like '%" + Spec.Trim() + "%')";
        //}
        //if (!string.IsNullOrWhiteSpace(gender))
        //{
        //    sFind += " and ([State] like '%" + gender.Trim() + "%')";
        //}

        if (!string.IsNullOrWhiteSpace(areaName))
        {
            sFind += " and ([Drs_City] like '%" + areaName.Trim() + "%')";
        }
        //if (!string.IsNullOrWhiteSpace(mob))
        //{
        //    sFind += " and ([C_Doctor_Mobile] like '%" + mob.Trim() + "%')";
        //}


        if (sFind != "")
        {

            ListedDR sf = new ListedDR();
            dsSalesForce = sf.FindCommonDr_ALL(sFind, sf_code);
            if (dsSalesForce.Tables[0].Rows.Count > 0)
            {
                grdDoctor.Visible = true;
                grdDoctor.DataSource = dsSalesForce;
                grdDoctor.DataBind();
            }
            else
            {
                grdDoctor.DataSource = dsSalesForce;
                grdDoctor.DataBind();
            }
        }





    }
    private void FillArea()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.GetCity(div_code);
        ddlarea.DataTextField = "Drs_City";
        ddlarea.DataValueField = "Drs_City";
        ddlarea.DataSource = dsListedDR;
        ddlarea.DataBind();
        ddlarea.Items.Insert(0, "---Select---");

    }
    protected void Call_Date()
    {
        //for (int i = 1; i <= 31; i++)
        //{
        //    ddlDobDate.Items.Add(i.ToString());
        //}

        //for (int i = 1; i <= 31; i++)
        //{
        //    ddlDowDate.Items.Add(i.ToString());
        //}

        for (int k = DateTime.Now.Year - 90; k <= DateTime.Now.Year; k++)
        {
            ddlDobYear.Items.Add(k.ToString());
        }
        for (int k = DateTime.Now.Year - 90; k <= DateTime.Now.Year; k++)
        {
            ddlDowYear.Items.Add(k.ToString());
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


    private void FillTerritory()
    {
        Territory terr = new Territory();
        dsTerritory = terr.getTerritory_Transfer(MrCode);
        if (dsTerritory.Tables[0].Rows.Count > 0)
        {
            ddlterr.DataTextField = "Territory_Name";
            ddlterr.DataValueField = "Territory_Code";
            ddlterr.DataSource = dsTerritory;
            ddlterr.DataBind();
        }
    }
    //private void FillState()
    //{
    //    ListedDR lst = new ListedDR();
    //    string divcode = Convert.ToString(lst.Div_Code(MrCode));
    //    Division dv = new Division();
    //    dsDivision = dv.getStatePerDivision(divcode);
    //    if (dsDivision.Tables[0].Rows.Count > 0)
    //    {
    //        int i = 0;
    //        state_cd = string.Empty;
    //        sState = dsDivision.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
    //        statecd = sState.Split(',');
    //        foreach (string st_cd in statecd)
    //        {
    //            if (i == 0)
    //            {
    //                state_cd = state_cd + st_cd;
    //            }
    //            else
    //            {
    //                if (st_cd.Trim().Length > 0)
    //                {
    //                    state_cd = state_cd + "," + st_cd;
    //                }
    //            }
    //            i++;
    //        }

    //        State st = new State();
    //        dsListedDR = st.getState(state_cd);
    //        ddlState.DataTextField = "statename";
    //        ddlState.DataValueField = "state_code";
    //        ddlState.DataSource = dsListedDR;
    //        ddlState.DataBind();
    //    }
    //}
    private void FillSpeciality()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchSpeciality(MrCode);
        ddlSpec.DataTextField = "Doc_Special_SName";
        ddlSpec.DataValueField = "Doc_Special_Code";
        ddlSpec.DataSource = dsListedDR;
        ddlSpec.DataBind();
    }

    private void FillQualification()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchQualification(MrCode);
        ddlQual.DataTextField = "Doc_QuaName";
        ddlQual.DataValueField = "Doc_QuaCode";
        ddlQual.DataSource = dsListedDR;
        ddlQual.DataBind();
    }
    private void FillDoc()
    {

        ListedDR lst2 = new ListedDR();
        if (sf_code.Contains("MGR"))
        {
            dsListedDR = lst2.getNew_dr_mgr_View(MrCode, div_code, Listeddrcode);
        }
        else if (sf_code.Contains("admin"))
        {
            dsListedDR = lst2.getNew_dr_admin_View(MrCode, div_code, Listeddrcode);
        }
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            //  Common_DR_Code = dsListedDR.Tables[0].Rows[0]["C_Doctor_Code"].ToString();
            txtName.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Name"].ToString();
            txtAddress1.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Address1"].ToString();
            txtHosAddress.Text = dsListedDR.Tables[0].Rows[0]["Hospital_Address"].ToString();
            txtHospital.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Hospital"].ToString();
            txtMobile.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Mobile"].ToString();
            ddlQual.SelectedValue = dsListedDR.Tables[0].Rows[0]["Doc_QuaCode"].ToString();
            ddlQual.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["Doc_QuaName"].ToString();


            ddlGen.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Sex"].ToString();
            ddlCatg.SelectedValue = dsListedDR.Tables[0].Rows[0]["Doc_Cat_Code"].ToString();
            ddlCatg.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["Doc_Cat_Name"].ToString();

            ddlterr.SelectedValue = dsListedDR.Tables[0].Rows[0]["territory_code"].ToString();
            ddlterr.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["territory_Name"].ToString();

            //   ddlQual.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["Qual_Short_Name"].ToString();

            ddlSpec.SelectedValue = dsListedDR.Tables[0].Rows[0]["Doc_Special_Code"].ToString();
            // ddlSpec.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["Doc_Special_Name"].ToString();
            Doctor dc = new Doctor();
            dsSpec = dc.getDocSpe(div_code, ddlSpec.SelectedValue);
            if (dsSpec.Tables[0].Rows.Count > 0)
            {
                Spec_SName = dsSpec.Tables[0].Rows[0]["Doc_Special_Name"].ToString();
            }
            ddlSpec.SelectedItem.Text = Spec_SName.Trim();

            ddlarea.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["City"].ToString();
            //  strsf_code = dsListedDR.Tables[0].Rows[0].ItemArray.GetValue(15).ToString();
            //  str_terrcode = dsListedDR.Tables[0].Rows[0].ItemArray.GetValue(17).ToString();
            //  lblHQ.Text = dsListedDR.Tables[0].Rows[0]["MR_HQ_Name"].ToString();
            txtMail.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Email"].ToString();


            GetDOB();
            GetDOW();
            //if (typedr == "1")
            //{
            //    txtName.Enabled = false;
            //    txtpin.Enabled = false;
            //    txtRegNo.Enabled = false;
            //    txtAddress1.Enabled = false;
            //    txtHosAddress.Enabled = false;
            //    txtHospital.Enabled = false;
            //    txtland.Enabled = false;
            //    txtMobile.Enabled = false;
            //    txtMail.Enabled = false;
            //    lblState.Enabled = false;
            //    lblCity.Enabled = false;
            //    ddlDobMonth.Enabled = false;
            //    ddlDobYear.Enabled = false;
            //    ddlDobDate.Enabled = false;
            //    ddlDowDate.Enabled = false;
            //    ddlDowMonth.Enabled = false;
            //    ddlDowYear.Enabled = false;


            //    FilUpImage.Enabled = false;
            //    ddlterr.Enabled = false;
            //    ddlQual.Enabled = false;
            //    ddlSpec.Enabled = false;
            //    ddlCatg.Enabled = false;
            //    ddlCls.Enabled = false;
            //    ddlProd1.Enabled = false;
            //    ddlProd2.Enabled = false;
            //    ddlProd3.Enabled = false;
            //    ddlProd4.Enabled = false;
            //    ddlProd5.Enabled = false;
            //}
        }
    }

    private void GetDOB()
    {
        ListedDR lst = new ListedDR();

        dsListedDR = lst.ViewListedDr_New(Listeddrcode, div_code);

        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            string strDate = dsListedDR.Tables[0].Rows[0]["ListedDr_DOB"].ToString();
            if (strDate != "")
            {
                for (int i = 0; i < ddlDobDate.Items.Count; i++)
                {
                    if (ddlDobDate.Items[i].Text == strDate.ToString().Substring(0, 2))
                    {
                        ddlDobDate.SelectedValue = i.ToString();
                    }
                }


                for (int i = 0; i < ddlDobMonth.Items.Count; i++)
                {
                    if (ddlDobMonth.Items[i].Text == strDate.ToString().Substring(3, 3))
                    {
                        ddlDobMonth.SelectedValue = i.ToString();
                    }
                }


                for (int i = 0; i < ddlDobYear.Items.Count; i++)
                {
                    if (ddlDobYear.Items[i].Value == strDate.ToString().Substring(6, 5).Trim())
                    {
                        ddlDobYear.SelectedValue = strDate.ToString().Substring(6, 5).Trim();
                    }
                }
            }
            if (strDate == "01 Jan 1900")
            {
                ddlDobDate.SelectedValue = "01";
                ddlDobMonth.SelectedValue = "01";
            }
        }

    }

    private void GetDOW()
    {
        ListedDR lst = new ListedDR();

        dsListedDR = lst.ViewListedDr_New(Listeddrcode, div_code);

        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            string strDate = dsListedDR.Tables[0].Rows[0]["ListedDr_DOW"].ToString();
            if (strDate != "")
            {
                for (int i = 0; i < ddlDowDate.Items.Count; i++)
                {
                    if (ddlDowDate.Items[i].Text == strDate.ToString().Substring(0, 2))
                    {
                        ddlDowDate.SelectedValue = i.ToString(); ;
                    }

                }

                for (int i = 0; i < ddlDowMonth.Items.Count; i++)
                {
                    if (ddlDowMonth.Items[i].Text == strDate.ToString().Substring(3, 3))
                    {
                        ddlDowMonth.SelectedValue = i.ToString();
                    }
                }

                for (int i = 0; i < ddlDowYear.Items.Count; i++)
                {
                    if (ddlDowYear.Items[i].Value == strDate.ToString().Substring(6, 5).Trim())
                    {
                        ddlDowYear.SelectedValue = strDate.ToString().Substring(6, 5).Trim();
                    }
                }
            }

            if (strDate == "01 Jan 1900")
            {
                ddlDowDate.SelectedValue = "01";
                ddlDowMonth.SelectedValue = "01";
            }
        }

    }
    protected void btnApprove_Click(object sender, EventArgs e)
    {


        string DR_Mobile = txtMobile.Text.Trim();
        if (DR_Mobile.Trim() == "")
        {
            DR_Mobile = "0";
        }
        string DR_Addr = txtAddress1.Text.Replace("'", "");
        string DR_Hospital = txtHospital.Text.Replace("'", "");
        string DR_Hos_Addr = txtHosAddress.Text.Replace("'", "");
        string DR_DOB = ddlDobMonth.SelectedValue + "-" + ddlDobDate.SelectedValue + "-" + ddlDobYear.SelectedValue;
        string DR_DOW = ddlDowMonth.SelectedValue + "-" + ddlDowDate.SelectedValue + "-" + ddlDowYear.SelectedValue;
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
                int iReturn = -1;
                int ListerDrCodeNew;
                ListedDR LstDoc = new ListedDR();
                Product pro = new Product();
                //  int iRet = LstDoc.Final_App_FDC_New(MrCode, Listeddrcode, 0, 5, "", "", Request.QueryString["C_Doctor_Code"]);
                if (sf_code.Contains("MGR"))
                {
                    command.CommandText = " update Mas_ListedDr_One " +
                                       " set ListedDr_Name='" + txtName.Text + "',Territory_Code='" + ddlterr.SelectedValue + "'," +
                                       " Doc_Cat_Code='" + ddlCatg.SelectedValue + "', Doc_Special_Code='" + ddlSpec.SelectedValue + "', Doc_QuaCode='" + ddlQual.SelectedValue + "', " +
                                       " Doc_Cat_ShortName = '" + ddlCatg.SelectedItem.Text.Trim() + "', Doc_Spec_ShortName = '" + ddlSpec.SelectedItem.Text.Trim() + "',  Doc_Qua_Name = '" + ddlQual.SelectedItem.Text.Trim() + "', " +
                                       " ListedDr_PinCode='',ListedDr_RegNo='',ListedDr_DOB='" + DR_DOB + "',ListedDr_DOW='" + DR_DOW + "', " +
                                       " City='" + ddlarea.SelectedItem.Text.Trim() + "',ListedDr_Phone='',ListedDr_Mobile='" + txtMobile.Text + "'," +
                                       " ListedDr_Address1='" + DR_Addr + "',ListedDr_Hospital='" + DR_Hospital + "',Hospital_Address='" + DR_Hos_Addr + "', " +
                                       " ListedDr_Email ='" + txtMail.Text.Trim() + "',Visiting_Card='" + Visiting_card + "',ListedDr_Active_Flag=5 " +
                                       " where ListedDrCode='" + Listeddrcode + "' and sf_code='" + MrCode + "' ";

                    command.ExecuteNonQuery();



                    command.CommandText = "update Mas_Common_Drs set C_Doctor_Name='" + txtName.Text.Trim() + "', C_Doctor_Address='" + DR_Addr + "', " +
                                          " C_Doctor_Cat_Code='" + ddlCatg.SelectedValue + "',C_Doctor_Cat_Name = '" + ddlCatg.SelectedItem.Text.Trim() + "', " +
                                          " C_Doctor_Qual_Code='" + ddlQual.SelectedValue + "',C_Doctor_Qual_Name='" + ddlQual.SelectedItem.Text.Trim() + "',C_Doctor_Spl_Code='" + ddlSpec.SelectedValue + "',C_Doctor_Spl_Name='" + ddlSpec.SelectedItem.Text.Trim() + "', " +

                                          " C_Doctor_Hos_Addr='" + DR_Hos_Addr + "',C_Doctor_Mobile='" + DR_Mobile + "', " +
                                          " Drs_Landline_No='',Drs_Registration_No='',C_Territory_Name='" + ddlarea.SelectedItem.Text.Trim() + "',Drs_City='" + ddlarea.SelectedItem.Text.Trim() + "',Pincode='', " +
                                          " DOB ='" + DR_DOB + "', DOW='" + DR_DOW + "',C_Doc_Hospital='" + DR_Hospital + "',C_Visiting_Card='" + Visiting_card + "' " +
                                          " where c_doctor_code='" + Request.QueryString["C_Doctor_Code"] + "' ";
                    command.ExecuteNonQuery();
                }
                else if (sf_code.Contains("admin"))
                {
                    command.CommandText = " update Mas_ListedDr_One " +
                                        " set ListedDr_Name='" + txtName.Text + "',Territory_Code='" + ddlterr.SelectedValue + "'," +
                                        " Doc_Cat_Code='" + ddlCatg.SelectedValue + "', Doc_Special_Code='" + ddlSpec.SelectedValue + "', Doc_QuaCode='" + ddlQual.SelectedValue + "', " +
                                        " Doc_Cat_ShortName = '" + ddlCatg.SelectedItem.Text.Trim() + "', Doc_Spec_ShortName = '" + ddlSpec.SelectedItem.Text.Trim() + "',  Doc_Qua_Name = '" + ddlQual.SelectedItem.Text.Trim() + "', " +
                                        " ListedDr_PinCode='',ListedDr_RegNo='',ListedDr_DOB='" + DR_DOB + "',ListedDr_DOW='" + DR_DOW + "', " +
                                        " City='" + ddlarea.SelectedItem.Text.Trim() + "',ListedDr_Phone='',ListedDr_Mobile='" + txtMobile.Text + "'," +
                                        " ListedDr_Address1='" + DR_Addr + "',ListedDr_Hospital='" + DR_Hospital + "',Hospital_Address='" + DR_Hos_Addr + "', " +
                                        " ListedDr_Email ='" + txtMail.Text.Trim() + "',Visiting_Card='" + Visiting_card + "' " +
                                        " where ListedDrCode='" + Listeddrcode + "' and sf_code='" + MrCode + "' ";

                    command.ExecuteNonQuery();

                    ListerDrCodeNew = LstDoc.GetListedDrCode();

                    command.CommandText = " Insert into Mas_ListedDr(ListedDrCode,SF_Code,ListedDr_Name,ListedDr_Address1,ListedDr_Phone, " +
                                          " ListedDr_Mobile,ListedDr_Email,ListedDr_DOB,ListedDr_DOW,Doc_Special_Code,Doc_Cat_Code,Territory_Code, " +
                                          " Doc_QuaCode,ListedDr_Active_Flag,ListedDr_Created_Date,ListedDr_Deactivate_Date,  " +
                                          " ListedDr_Sl_No,ListedDr_Special_No,Division_Code,SLVNo,Doc_ClsCode,LastUpdt_Date,visit_days,Visit_Hours,Doc_Cat_ShortName,Doc_Spec_ShortName,Doc_Class_ShortName,Doc_Qua_Name,Listeddr_App_Mgr,ListedDr_RegNo,City,Visiting_Card,ListedDr_Hospital,Hospital_Address,C_Doctor_Code,ListedDr_PinCode) " +
                                          " Select '" + ListerDrCodeNew + "' as ListedDrCode,  '" + MrCode + "' as sf_code,ListedDr_Name,ListedDr_Address1,ListedDr_Phone, " +
                                          " ListedDr_Mobile,ListedDr_Email,ListedDr_DOB,ListedDr_DOW,Doc_Special_Code,Doc_Cat_Code,  " +
                                          " Territory_Code,  Doc_QuaCode,'0' as ListedDr_Active_Flag, ListedDr_Created_Date,ListedDr_Deactivate_Date,  " +
                                          " '" + ListerDrCodeNew + "'  as ListedDr_Sl_No,ListedDr_Special_No,Division_Code,'" + ListerDrCodeNew + "'  as SLVNo,Doc_ClsCode,LastUpdt_Date,visit_days,Visit_Hours,Doc_Cat_ShortName,Doc_Spec_ShortName,Doc_Class_ShortName,Doc_Qua_Name, '' as Listeddr_App_Mgr,ListedDr_RegNo,City,Visiting_Card,ListedDr_Hospital,Hospital_Address,C_Doctor_Code,ListedDr_PinCode " +
                                          " from Mas_ListedDr_One a where  Sf_Code=  '" + MrCode + "' and  ListedDr_Active_Flag=5 and ListedDrCode='" + Listeddrcode + "' ";

                    command.ExecuteNonQuery();


                    command.CommandText = " Insert into Mas_ListedDr_App(ListedDrCode,SF_Code,ListedDr_Name,ListedDr_Address1,ListedDr_Phone, " +
                                         " ListedDr_Mobile,ListedDr_Email,ListedDr_DOB,ListedDr_DOW,Doc_Special_Code,Doc_Cat_Code,Territory_Code, " +
                                         " Doc_QuaCode,ListedDr_Active_Flag,ListedDr_Created_Date,ListedDr_Deactivate_Date,  " +
                                         " ListedDr_Sl_No,ListedDr_Special_No,Division_Code,SLVNo,Doc_ClsCode,LastUpdt_Date,visit_days,Visit_Hours,Doc_Cat_ShortName,Doc_Spec_ShortName,Doc_Class_ShortName,Doc_Qua_Name,Listeddr_App_Mgr,ListedDr_RegNo,City,Visiting_Card,ListedDr_Hospital,Hospital_Address,C_Doctor_Code,ListedDr_PinCode) " +
                                         " Select '" + ListerDrCodeNew + "' as ListedDrCode,  '" + MrCode + "' as sf_code,ListedDr_Name,ListedDr_Address1,ListedDr_Phone, " +
                                         " ListedDr_Mobile,ListedDr_Email,ListedDr_DOB,ListedDr_DOW,Doc_Special_Code,Doc_Cat_Code,  " +
                                         " Territory_Code,  Doc_QuaCode,'0' as ListedDr_Active_Flag, ListedDr_Created_Date,ListedDr_Deactivate_Date,  " +
                                         " '" + ListerDrCodeNew + "'  as ListedDr_Sl_No,ListedDr_Special_No,Division_Code,'" + ListerDrCodeNew + "'  as SLVNo,Doc_ClsCode,LastUpdt_Date,visit_days,Visit_Hours,Doc_Cat_ShortName,Doc_Spec_ShortName,Doc_Class_ShortName,Doc_Qua_Name, '' as Listeddr_App_Mgr,ListedDr_RegNo,City,Visiting_Card,ListedDr_Hospital,Hospital_Address,C_Doctor_Code,ListedDr_PinCode " +
                                         " from Mas_ListedDr_One a where  Sf_Code=  '" + MrCode + "' and  ListedDr_Active_Flag=5 and ListedDrCode='" + Listeddrcode + "' ";

                    command.ExecuteNonQuery();

                    command.CommandText = "DELETE from Mas_ListedDr_One where Sf_Code = '" + MrCode + "'  and ListedDrCode = '" + Listeddrcode + "' and  ListedDr_Active_Flag=5 ";
                    command.ExecuteNonQuery();

                    command.CommandText = "update Mas_Common_Drs set C_Active_Flag=0,C_Doctor_Name='" + txtName.Text.Trim() + "', C_Doctor_Address='" + DR_Addr + "', " +
                                          " C_Doctor_Cat_Code='" + ddlCatg.SelectedValue + "',C_Doctor_Cat_Name = '" + ddlCatg.SelectedItem.Text.Trim() + "', " +
                                          " C_Doctor_Qual_Code='" + ddlQual.SelectedValue + "',C_Doctor_Qual_Name='" + ddlQual.SelectedItem.Text.Trim() + "',C_Doctor_Spl_Code='" + ddlSpec.SelectedValue + "',C_Doctor_Spl_Name='" + ddlSpec.SelectedItem.Text.Trim() + "', " +

                                          " C_Doctor_Hos_Addr='" + DR_Hos_Addr + "',C_Doctor_Mobile='" + DR_Mobile + "', " +
                                          " Drs_Landline_No='',Drs_Registration_No='',C_Territory_Name='" + ddlarea.SelectedItem.Text.Trim() + "',Drs_City='" + ddlarea.SelectedItem.Text.Trim() + "',Pincode='', " +
                                          " DOB ='" + DR_DOB + "', DOW='" + DR_DOW + "',C_Doc_Hospital='" + DR_Hospital + "',C_Visiting_Card='" + Visiting_card + "' " +
                                          " where c_doctor_code='" + Request.QueryString["C_Doctor_Code"] + "' ";
                    command.ExecuteNonQuery();

                }

                transaction.Commit();
                connection.Close();

                ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Unique Doctor has been Approved Successfully');window.close();</script>");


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
    protected void btnReject_Click(object sender, EventArgs e)
    {
        try
        {
            btnApprove.Visible = false;
            txtreject.Visible = true;
            btnSubmit.Visible = true;
            btnReject.Visible = false;
            lblRejectReason.Visible = true;
            txtreject.Focus();
        }
        catch (Exception ex)
        {

        }
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        //System.Threading.Thread.Sleep(time);
        //Response.Redirect("../MGR/MGR_Index.aspx");
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        int iReturn = -1;

        ListedDR LstDoc = new ListedDR();

        iReturn = LstDoc.Reject_New_Unique_Reason(MrCode, Listeddrcode, 1, 5, "admin", Request.QueryString["C_Doctor_Code"], txtreject.Text.Trim());

        if (iReturn > 0)
        {
            // menu1.Status = "Listed Doctor has been Approved Successfully";
            //ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Rejected Successfully');</script>");
            ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Rejected Successfully');window.close();</script>");
        }
        if (iReturn != -1)
        {
            ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Rejected Successfully');window.close();</script>");
            FillDoc();
            txtreject.Visible = false;
            lblRejectReason.Visible = false;
            btnSubmit.Visible = false;
            btnApprove.Visible = true;
        }
    }

}