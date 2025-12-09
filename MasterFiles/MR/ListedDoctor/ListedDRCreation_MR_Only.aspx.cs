using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;

public partial class MasterFiles_MR_ListedDoctor_ListedDRCreation_MR_Only : System.Web.UI.Page
{

    #region "Declaration"
    DataSet dsListedDR = null;
    DataSet ds = null;
    DataSet dsadm = null;
    DataSet dslst = null;
    string Listed_DR_Code = string.Empty;
    string Listed_DR_Name = string.Empty;
    string Listed_DR_Address = string.Empty;

    string ListedDr_Email = string.Empty;
    string ListedDr_Mobile = string.Empty;
    string ListedDr_Pin = string.Empty;


    string Listed_DR_Catg = string.Empty;
    string Listed_DR_Spec = string.Empty;
    string Listed_DR_Class = string.Empty;
    string Listed_DR_Qual = string.Empty;
    string Listed_DR_Terr = string.Empty;
    string Catg_Code = string.Empty;
    string Spec_Code = string.Empty;
    string Doc_ClsCode = string.Empty;
    string Qual_Code = string.Empty;
    string Terr_Code = string.Empty;
    string sf_code = string.Empty;
    string ListedDR_Name = string.Empty;
    string div_code = string.Empty;
    string DoCatSName = string.Empty;
    string DoSpecSName = string.Empty;
    string DocQuaName = string.Empty;
    string DoClaSName = string.Empty;
    int i;
    int iReturn = -1;
    int iCnt = -1;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    int time;
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        if (Session["sf_type"].ToString() == "1")
        {
            sf_code = Session["sf_code"].ToString();
            UserControl_MR_Menu Usc_MR =
            (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
            Divid.Controls.Add(Usc_MR);
            Usc_MR.Title = this.Page.Title;
            Usc_MR.FindControl("btnBack").Visible = false;
            lblTerrritory.Text = "( " + "<span style='font-weight: bold;color:Maroon;'>For " + Session["sfName"] + " </span>" + " - " +
                              "<span style='font-weight: bold;color:Maroon;'> " + Session["sf_Designation_Short_Name"] + " </span>" + " - " +
                               "<span style='font-weight: bold;color:Maroon;'>  " + Session["sf_HQ"] + "</span>" + " )";
            btnBack.Visible = true;
            Fillcount();
        }
        else if (Session["sf_type"].ToString() == "2")
        {
            sf_code = Session["sf_code"].ToString();
            if (Session["sf_code_Temp"] != null)
            {
                sf_code = Session["sf_code_Temp"].ToString();
            }
            UserControl_MGR_Menu Usc_MGR =
            (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
            Divid.Controls.Add(Usc_MGR);
            Usc_MGR.Title = this.Page.Title;
            Usc_MGR.FindControl("btnBack").Visible = false;
            lblTerrritory.Text = "( " + "<span style='font-weight: bold;color:Maroon;'>For " + Session["sfName"] + " </span>" + " - " +
                              "<span style='font-weight: bold;color:Maroon;'> " + Session["sf_Designation_Short_Name"] + " </span>" + " - " +
                               "<span style='font-weight: bold;color:Maroon;'>  " + Session["sf_HQ"] + "</span>" + " )";
            btnBack.Visible = true;
            Fillcount();

        }
        else
        {
            sf_code = Session["sf_code"].ToString();
            if (Session["sf_code_Temp"] != null)
            {
                sf_code = Session["sf_code_Temp"].ToString();
            }
            UserControl_MenuUserControl Admin =
            (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
            Divid.Controls.Add(Admin);
            //Admin.FindControl("btnBack").Visible = false;
            btnBack.Visible = true;
            Admin.Title = this.Page.Title;
            lblTerrritory.Text = "( " + "<span style='font-weight: bold;color:#696D6E;'>For " + Session["sfName"] + " </span>" + " - " +
                            "<span style='font-weight: bold;color:#696D6E;'> " + Session["sf_Designation_Short_Name"] + " </span>" + " - " +
                             "<span style='font-weight: bold;color:#696D6E;'>  " + Session["sf_HQ"] + "</span>" + " )";
            Fillcount();

        }

        if (!Page.IsPostBack)
        {
            FillListedDR();
            ServerStartTime = DateTime.Now;
            base.OnPreInit(e);
            // Fillcount();
        }

        ShowHideTerritory();
    }

    private void Fillcount()
    {
        ListedDR lstdr = new ListedDR();
        dsListedDR = lstdr.getListedDrCount_MR(div_code, sf_code);
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            lblDrcount.Text = dsListedDR.Tables[0].Rows[0][1].ToString();
            lblapp.Text = dsListedDR.Tables[0].Rows[0][2].ToString();
            lbldeact.Text = dsListedDR.Tables[0].Rows[0][3].ToString();
            lbladddeact.Text = dsListedDR.Tables[0].Rows[0][4].ToString();
        }
    }
    protected override void OnLoadComplete(EventArgs e)
    {

        ServerEndTime = DateTime.Now;
        TrackPageTime();//It will give you page load time  
    }
    public void TrackPageTime()
    {
        TimeSpan serverTimeDiff = ServerEndTime.Subtract(ServerStartTime);
        time = serverTimeDiff.Minutes;
    }
    private void FillListedDR()
    {
        ListedDR lstDR = new ListedDR();
        iCnt = lstDR.RecordCount(sf_code);
        ViewState["iCnt"] = iCnt.ToString();

      // dsListedDR = lstDR.getEmptyListedDR();

        dsListedDR = lstDR.getEmptyListedDR_New();

        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            grdListedDR.Visible = true;
            grdListedDR.DataSource = dsListedDR;
            grdListedDR.DataBind();
        }
        else
        {
            grdListedDR.DataSource = dsListedDR;
            grdListedDR.DataBind();
        }
    }

    private void ShowHideTerritory()
    {
        ListedDR lstDR = new ListedDR();
        iCnt = lstDR.Single_Multi_Select_Territory(div_code);
        ViewState["ShowHideTerritory"] = iCnt.ToString();
        if (iCnt == 1)
        {
            grdListedDR.Columns[11].Visible = false;
            grdListedDR.Columns[12].Visible = true;
        }
        else
        {
            grdListedDR.Columns[11].Visible = true;
            grdListedDR.Columns[12].Visible = false;
        }
    }

    protected DataSet FillTerritory()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchTerritory(sf_code);
        if (dsListedDR.Tables[0].Rows.Count <= 1)
        {
            Response.Redirect("../Territory/TerritoryCreation.aspx");
            // menu1.Status = "Territory must be created prior to Doctor creation";
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Territory must be created prior to Doctor creation');</script>");
        }
        return dsListedDR;
    }

    protected DataSet FillCategory()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchCategory(sf_code);
        return dsListedDR;
    }

    protected DataSet FillSpeciality()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchSpeciality(sf_code);
        return dsListedDR;
    }

    protected DataSet FillClass()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchClass_Select(sf_code);
        return dsListedDR;
    }
    protected DataSet FillQualification()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchQualification_Select(sf_code);
        return dsListedDR;
    }
    //protected void btnSave_Click(object sender, EventArgs e)
    //{
    //    System.Threading.Thread.Sleep(time);
    //    int iReturn = -1;
    //    int jReturn = -1;
    //    int iflag = -1;
    //    foreach (GridViewRow gridRow in grdListedDR.Rows)
    //    {
    //        TextBox txt_ListedDR_Name = (TextBox)gridRow.Cells[1].FindControl("ListedDR_Name");
    //        Listed_DR_Name = txt_ListedDR_Name.Text.ToString();

    //        TextBox txt_ListedDR_Address1 = (TextBox)gridRow.Cells[2].FindControl("ListedDR_Address1");
    //        Listed_DR_Address = txt_ListedDR_Address1.Text.ToString();

    //        TextBox txt_ListedDR_Mobile = (TextBox)gridRow.Cells[3].FindControl("ListedDr_Mobile");
    //        ListedDr_Mobile = txt_ListedDR_Mobile.Text.ToString();


    //        TextBox txt_ListedDr_Email = (TextBox)gridRow.Cells[4].FindControl("ListedDr_Email");
    //        ListedDr_Email = txt_ListedDr_Email.Text.ToString();

    //        TextBox txt_ListedDR_Pin = (TextBox)gridRow.Cells[5].FindControl("ListedDr_Pin");
    //        ListedDr_Pin = txt_ListedDR_Pin.Text.ToString();




    //        DropDownList ddl_Catg = (DropDownList)gridRow.Cells[6].FindControl("ddlCatg");
    //        Listed_DR_Catg = ddl_Catg.SelectedValue.ToString();

    //        DropDownList ddl_Spec = (DropDownList)gridRow.Cells[7].FindControl("ddlspcl");
    //        Listed_DR_Spec = ddl_Spec.SelectedValue.ToString();

    //        DropDownList ddl_Qual = (DropDownList)gridRow.Cells[8].FindControl("ddlQual");
    //        Listed_DR_Qual = ddl_Qual.SelectedValue.ToString();

    //        DropDownList ddl_Class = (DropDownList)gridRow.Cells[9].FindControl("ddlClass");
    //        Listed_DR_Class = ddl_Class.SelectedValue.ToString();


    //        Listed_DR_Terr = "";
    //        if (ViewState["ShowHideTerritory"].ToString() == "1")
    //        {
    //            HiddenField hdnStateId = (HiddenField)gridRow.Cells[12].FindControl("hdnTerritoryId");
    //            CheckBoxList chkst = (CheckBoxList)gridRow.Cells[12].FindControl("ChkTerritory");
    //            for (int i = 0; i < chkst.Items.Count; i++)
    //            {
    //                if (chkst.Items[i].Selected)
    //                {
    //                    if (chkst.Items[i].Text != "ALL")
    //                    {
    //                        Listed_DR_Terr += chkst.Items[i].Value + "~";
    //                    }
    //                }
    //            }

    //        }
    //        else
    //        {
    //            DropDownList ddl_Terr = (DropDownList)gridRow.Cells[10].FindControl("ddlTerr");
    //            Listed_DR_Terr = ddl_Terr.SelectedValue.ToString();
    //        }

    //        ListedDR LisDr = new ListedDR();
    //        DataSet dsListedDr_Admin = LisDr.getListDr_Allow_Admin(div_code);
    //        DataSet dsListDr_Count = LisDr.getListDr_Count(sf_code, div_code);

    //        if (Convert.ToInt32(dsListDr_Count.Tables[0].Rows[0][0].ToString()) >= Convert.ToInt32(dsListedDr_Admin.Tables[0].Rows[0][0].ToString()))
    //        {
    //            {

    //                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", " alert('Cannot enter more than " + dsListedDr_Admin.Tables[0].Rows[0][0].ToString() + " Listed Doctors');", true);

    //            }
    //        }

    //        else
    //        {
    //            //int iflag = -1;
    //            Doctor Docat = new Doctor();
    //            ds = Docat.getDoctorCat(ddl_Catg.SelectedValue, div_code);
    //            if (ds.Tables[0].Rows.Count > 0)
    //                DoCatSName = ds.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

    //            Doctor DocSpec = new Doctor();
    //            ds = DocSpec.getDoctorSpec(ddl_Spec.SelectedValue, div_code);
    //            if (ds.Tables[0].Rows.Count > 0)
    //                DoSpecSName = ds.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

    //            Doctor DocQua = new Doctor();
    //            ds = DocQua.getDoctorQua(ddl_Qual.SelectedValue, div_code);
    //            if (ds.Tables[0].Rows.Count > 0)
    //                DocQuaName = ds.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

    //            Doctor DoClass = new Doctor();
    //            ds = DoClass.getDoctorClass(ddl_Class.SelectedValue, div_code);
    //            if (ds.Tables[0].Rows.Count > 0)
    //                DoClaSName = ds.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
    //            if (Session["sf_type"].ToString() == "1")
    //            {

    //                ListedDR lisapp = new ListedDR();
    //                dsadm = lisapp.getListDr_allow_app(div_code);
    //                if (dsadm.Tables[0].Rows.Count > 0)
    //                {
    //                    if (dsadm.Tables[0].Rows[0].ItemArray.GetValue(0).ToString() == "0")
    //                    {
    //                        iflag = 0;
    //                    }
    //                    else
    //                    {
    //                        if (div_code == "62" || div_code == "63")
    //                        {
    //                            dslst = lisapp.Getlstddr(sf_code, div_code);
    //                            // if (dslst != null && dslst.ToString() != "" && dslst.ToString().Count() > 0)
    //                            if (dslst.Tables[0].Rows.Count > 0 && dslst.Tables[0].Rows[0]["lstdr_am1"].ToString() != null && dslst.Tables[0].Rows[0]["lstdr_am1"].ToString() != "")
    //                            {
    //                                iflag = 11;
    //                            }
    //                            else
    //                            {
    //                                iflag = 2;
    //                            }
    //                        }
    //                        else
    //                        {
    //                            iflag = 2;
    //                        }

    //                    }
    //                }
    //            }
    //            else
    //            {
    //                iflag = 0;
    //            }
    //            if ((Listed_DR_Name.Trim().Length > 0) && (Listed_DR_Address.Trim().Length > 0) && (ListedDr_Mobile.Trim().Length > 0) && (ListedDr_Email.Trim().Length > 0)
    //                && (ListedDr_Pin.Trim().Length > 0) &&
    //                (Listed_DR_Catg.Trim().Length > 0) && (Listed_DR_Spec.Trim().Length > 0) && (Listed_DR_Qual.Trim().Length > 0) && (Listed_DR_Class.Trim().Length > 0) && (Listed_DR_Terr.Trim().Length > 0))
    //            {
    //                // Add New Listed Doctor
    //                ListedDR lstDR = new ListedDR();
    //                if (Session["sf_code_Temp"] != null)
    //                {
    //                    sf_code = Session["sf_code_Temp"].ToString();
    //                }
    //                else if (Session["sf_code"] != null)
    //                {
    //                    sf_code = Session["sf_code"].ToString();
    //                }

    //                if (iflag == 0)
    //                {
    //                    // iReturn = lstDR.RecordAddLDr(Listed_DR_Name, Listed_DR_Address, Listed_DR_Catg, Listed_DR_Spec, Listed_DR_Qual, Listed_DR_Class, Listed_DR_Terr, sf_code, DoCatSName, DoSpecSName, DocQuaName, DoClaSName, iflag);



    //                    // iReturn = lstDR.RecordAddLDr_App(Listed_DR_Name, Listed_DR_Address, Listed_DR_Catg, Listed_DR_Spec, Listed_DR_Qual, Listed_DR_Class, Listed_DR_Terr, sf_code, DoCatSName, DoSpecSName, DocQuaName, DoClaSName, iflag); //comment 15-09-25

    //                    iReturn = lstDR.RecordAddLDr_App_New(Listed_DR_Name, Listed_DR_Address, ListedDr_Mobile, ListedDr_Email, ListedDr_Pin, Listed_DR_Catg, Listed_DR_Spec, Listed_DR_Qual, Listed_DR_Class, Listed_DR_Terr, sf_code, DoCatSName, DoSpecSName, DocQuaName, DoClaSName, iflag); //added 15-09-25


    //                }
    //                else
    //                {
    //                    /*iReturn = lstDR.RecordAddLDr_One(Listed_DR_Name, Listed_DR_Address, Listed_DR_Catg, Listed_DR_Spec, Listed_DR_Qual, Listed_DR_Class, Listed_DR_Terr, sf_code, DoCatSName, DoSpecSName,DocQuaName, DoClaSName, iflag);//comment 15-09-25*/

    //                    iReturn = lstDR.RecordAddLDr_One_New(Listed_DR_Name, Listed_DR_Address, ListedDr_Mobile, ListedDr_Email, ListedDr_Pin, Listed_DR_Catg, Listed_DR_Spec, Listed_DR_Qual, Listed_DR_Class, Listed_DR_Terr, sf_code, DoCatSName, DoSpecSName, DocQuaName, DoClaSName, iflag); //added 15-09-25


    //                }
    //                //ClientScript.RegisterStartupScript(GetType(), "Message","<script language='javascript'></script>");
    //            }
    //            else
    //            {
    //                string alertMessage = "";

    //                if (ListedDr_Mobile.Trim().Length == 0)
    //                {
    //                    alertMessage += "Please enter Mobile.\\n";
    //                }
    //                if (ListedDr_Email.Trim().Length == 0)
    //                {
    //                    alertMessage += "Please enter Email.\\n";
    //                }
    //                if (ListedDr_Pin.Trim().Length == 0)
    //                {
    //                    alertMessage += "Please enter PIN Code.\\n";
    //                }


    //            }
    //        }


    //        if (iReturn > 0)
    //        {
    //            jReturn = iReturn;
    //            //menu1.Status = "Listed Doctor Created Successfully!!";
    //            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Created Successfully');window.location='ListedDRCreation.aspx'</script>");
    //            FillListedDR();
    //        }
    //        else if (iReturn == -2)
    //        {
    //            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Doctor Name Already Exist');</script>");

    //        }
    //    }
    //    if (jReturn > 0)
    //    {
    //        if (iflag == 0)
    //        {

    //            FCMUtility.SendFCM_Msg(sf_code, "Doctor_Master");
    //            //System.Threading.Thread.Sleep(5000);
    //            //FCMUtility.SendFCM_Msg(sf_code, "Territory");


    //        }
    //    }
    //}
    protected void btnSave_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        int iReturn = -1;
        int jReturn = -1;
        int iflag = -1;

        foreach (GridViewRow gridRow in grdListedDR.Rows)
        {
            TextBox txt_ListedDR_Name = (TextBox)gridRow.Cells[1].FindControl("ListedDR_Name");
            string Listed_DR_Name = txt_ListedDR_Name.Text.Trim();

            TextBox txt_ListedDR_Address1 = (TextBox)gridRow.Cells[2].FindControl("ListedDR_Address1");
            string Listed_DR_Address = txt_ListedDR_Address1.Text.Trim();

            TextBox txt_ListedDR_Mobile = (TextBox)gridRow.Cells[3].FindControl("ListedDr_Mobile");
            string ListedDr_Mobile = txt_ListedDR_Mobile.Text.Trim();

            TextBox txt_ListedDr_Email = (TextBox)gridRow.Cells[4].FindControl("ListedDr_Email");
            string ListedDr_Email = txt_ListedDr_Email.Text.Trim();

            TextBox txt_ListedDR_Pin = (TextBox)gridRow.Cells[5].FindControl("ListedDr_Pin");
            string ListedDr_Pin = txt_ListedDR_Pin.Text.Trim();

            DropDownList ddl_Catg = (DropDownList)gridRow.Cells[6].FindControl("ddlCatg");
            string Listed_DR_Catg = ddl_Catg.SelectedValue.ToString();

            DropDownList ddl_Spec = (DropDownList)gridRow.Cells[7].FindControl("ddlspcl");
            string Listed_DR_Spec = ddl_Spec.SelectedValue.ToString();

            DropDownList ddl_Qual = (DropDownList)gridRow.Cells[8].FindControl("ddlQual");
            string Listed_DR_Qual = ddl_Qual.SelectedValue.ToString();

            DropDownList ddl_Class = (DropDownList)gridRow.Cells[9].FindControl("ddlClass");
            string Listed_DR_Class = ddl_Class.SelectedValue.ToString();

            string Listed_DR_Terr = "";
            if (ViewState["ShowHideTerritory"].ToString() == "1")
            {
                HiddenField hdnStateId = (HiddenField)gridRow.Cells[12].FindControl("hdnTerritoryId");
                CheckBoxList chkst = (CheckBoxList)gridRow.Cells[12].FindControl("ChkTerritory");
                for (int i = 0; i < chkst.Items.Count; i++)
                {
                    if (chkst.Items[i].Selected)
                    {
                        if (chkst.Items[i].Text != "ALL")
                        {
                            Listed_DR_Terr += chkst.Items[i].Value + "~";
                        }
                    }
                }
            }
            else
            {
                DropDownList ddl_Terr = (DropDownList)gridRow.Cells[10].FindControl("ddlTerr");
                Listed_DR_Terr = ddl_Terr.SelectedValue.ToString();
            }

            ListedDR LisDr = new ListedDR();
            DataSet dsListedDr_Admin = LisDr.getListDr_Allow_Admin(div_code);
            DataSet dsListDr_Count = LisDr.getListDr_Count(sf_code, div_code);

            if (Convert.ToInt32(dsListDr_Count.Tables[0].Rows[0][0].ToString()) >= Convert.ToInt32(dsListedDr_Admin.Tables[0].Rows[0][0].ToString()))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message",
                    "alert('Cannot enter more than " + dsListedDr_Admin.Tables[0].Rows[0][0].ToString() + " Listed Doctors');", true);
                return;
            }
            else
            {
                Doctor Docat = new Doctor();
                DataSet ds = Docat.getDoctorCat(ddl_Catg.SelectedValue, div_code);
                string DoCatSName = (ds.Tables[0].Rows.Count > 0) ? ds.Tables[0].Rows[0].ItemArray.GetValue(0).ToString() : "";

                Doctor DocSpec = new Doctor();
                ds = DocSpec.getDoctorSpec(ddl_Spec.SelectedValue, div_code);
                string DoSpecSName = (ds.Tables[0].Rows.Count > 0) ? ds.Tables[0].Rows[0].ItemArray.GetValue(0).ToString() : "";

                Doctor DocQua = new Doctor();
                ds = DocQua.getDoctorQua(ddl_Qual.SelectedValue, div_code);
                string DocQuaName = (ds.Tables[0].Rows.Count > 0) ? ds.Tables[0].Rows[0].ItemArray.GetValue(0).ToString() : "";

                Doctor DoClass = new Doctor();
                ds = DoClass.getDoctorClass(ddl_Class.SelectedValue, div_code);
                string DoClaSName = (ds.Tables[0].Rows.Count > 0) ? ds.Tables[0].Rows[0].ItemArray.GetValue(0).ToString() : "";

                if (Session["sf_type"].ToString() == "1")
                {
                    ListedDR lisapp = new ListedDR();
                    DataSet dsadm = lisapp.getListDr_allow_app(div_code);
                    if (dsadm.Tables[0].Rows.Count > 0)
                    {
                        if (dsadm.Tables[0].Rows[0].ItemArray.GetValue(0).ToString() == "0")
                        {
                            iflag = 0;
                        }
                        else
                        {
                            if (div_code == "62" || div_code == "63")
                            {
                                DataSet dslst = lisapp.Getlstddr(sf_code, div_code);
                                if (dslst.Tables[0].Rows.Count > 0 && dslst.Tables[0].Rows[0]["lstdr_am1"].ToString() != null && dslst.Tables[0].Rows[0]["lstdr_am1"].ToString() != "")
                                {
                                    iflag = 11;
                                }
                                else
                                {
                                    iflag = 2;
                                }
                            }
                            else
                            {
                                iflag = 2;
                            }
                        }
                    }
                }
                else
                {
                    iflag = 0;
                }

                // 🔴 Validation Start
                string alertMessage = "";
                
                if (string.IsNullOrEmpty(ListedDr_Mobile))
                    alertMessage += "Please enter Mobile Number.\\n";

                if (string.IsNullOrEmpty(ListedDr_Email))
                    alertMessage += "Please enter Email.\\n";

                if (string.IsNullOrEmpty(ListedDr_Pin))
                    alertMessage += "Please enter PIN Code.\\n";

                if (!string.IsNullOrEmpty(alertMessage))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(),
                        "ValidationAlert", "alert('" + alertMessage + "');", true);
                    return; // 🚫 Stop saving if validation fails
                }
                // 🔴 Validation End

                if ((Listed_DR_Name.Length > 0) && (Listed_DR_Address.Length > 0) &&
                    (ListedDr_Mobile.Length > 0) && (ListedDr_Email.Length > 0) &&
                    (ListedDr_Pin.Length > 0) && (Listed_DR_Catg.Length > 0) &&
                    (Listed_DR_Spec.Length > 0) && (Listed_DR_Qual.Length > 0) &&
                    (Listed_DR_Class.Length > 0) && (Listed_DR_Terr.Length > 0))
                {
                    ListedDR lstDR = new ListedDR();
                    if (Session["sf_code_Temp"] != null)
                    {
                        sf_code = Session["sf_code_Temp"].ToString();
                    }
                    else if (Session["sf_code"] != null)
                    {
                        sf_code = Session["sf_code"].ToString();
                    }

                    if (iflag == 0)
                    {
                        iReturn = lstDR.RecordAddLDr_App_New(Listed_DR_Name, Listed_DR_Address,
                            ListedDr_Mobile, ListedDr_Email, ListedDr_Pin,
                            Listed_DR_Catg, Listed_DR_Spec, Listed_DR_Qual,
                            Listed_DR_Class, Listed_DR_Terr, sf_code,
                            DoCatSName, DoSpecSName, DocQuaName, DoClaSName, iflag);
                    }
                    else
                    {
                        iReturn = lstDR.RecordAddLDr_One_New(Listed_DR_Name, Listed_DR_Address,
                            ListedDr_Mobile, ListedDr_Email, ListedDr_Pin,
                            Listed_DR_Catg, Listed_DR_Spec, Listed_DR_Qual,
                            Listed_DR_Class, Listed_DR_Terr, sf_code,
                            DoCatSName, DoSpecSName, DocQuaName, DoClaSName, iflag);
                    }
                }
            }

            if (iReturn > 0)
            {
                jReturn = iReturn;
                ClientScript.RegisterStartupScript(GetType(), "Message",
                    "<SCRIPT LANGUAGE='javascript'>alert('Created Successfully');window.location='ListedDRCreation.aspx'</script>");
                FillListedDR();
            }
            else if (iReturn == -2)
            {
                ClientScript.RegisterStartupScript(GetType(), "Message",
                    "<SCRIPT LANGUAGE='javascript'>alert('Doctor Name Already Exist');</script>");
            }
        }

        if (jReturn > 0)
        {
            if (iflag == 0)
            {
                FCMUtility.SendFCM_Msg(sf_code, "Doctor_Master");
            }
        }
    }


    protected void btnClear_Click(object sender, EventArgs e)
    {
        FillListedDR();
    }

    //Changes done by Priya
    protected void grdListedDR_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover", "this.className='highlight_clr'");
            e.Row.Attributes.Add("onmouseout", "this.className='normal'");
        }
    }
    protected void grdListedDR_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblSNo = (Label)e.Row.FindControl("lblSNo");
            lblSNo.Text = Convert.ToString(Convert.ToInt32(lblSNo.Text) + Convert.ToInt32(ViewState["iCnt"].ToString()));

            CheckBoxList chkst = (CheckBoxList)e.Row.FindControl("ChkTerritory");
            TextBox txtstate = (TextBox)e.Row.FindControl("txtTerritory");
            HiddenField hdnStateId = (HiddenField)e.Row.FindControl("hdnTerritoryId");

            ListedDR lstDR = new ListedDR();
            dsListedDR = lstDR.FetchTerritory(sf_code);

            if (dsListedDR.Tables[0].Rows.Count > 0)
            {
                chkst.DataTextField = "Territory_Name";
                chkst.DataValueField = "Territory_Code";
                chkst.DataSource = dsListedDR;
                chkst.DataBind();
            }

        }
        if (e.Row.RowType == DataControlRowType.Header)
        {
            Territory terr = new Territory();
            DataSet dsTerritory = new DataSet();
            dsTerritory = terr.getWorkAreaName(div_code);
            if (dsTerritory.Tables[0].Rows.Count > 0)
            {
                e.Row.Cells[11].Text = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();

            }
        }
    }


    protected void ChkTerritory_SelectedIndexChanged(object sender, EventArgs e)
    {
        string name1 = "";
        string id1 = "";
        GridViewRow gv1 = (GridViewRow)((Control)sender).NamingContainer;
        CheckBoxList chkst = (CheckBoxList)gv1.FindControl("ChkTerritory");
        TextBox txtstate = (TextBox)gv1.FindControl("txtTerritory");
        HiddenField hdnStateId = (HiddenField)gv1.FindControl("hdnTerritoryId");
        txtstate.Text = "";
        hdnStateId.Value = "";

        //if (chkst.Items[0].Selected == true)
        //{
        //    for (int i = 0; i < chkst.Items.Count; i++)
        //    {
        //        chkst.Items[i].Selected = true;
        //    }
        //}
        for (int i = 0; i < chkst.Items.Count; i++)
        {
            if (chkst.Items[i].Selected)
            {
                chkst.Items[i].Selected = true;
            }

        }

        //int countSelected = chkst.Items.Cast<ListItem>().Where(i => i.Selected).Count();
        //if (countSelected == chkst.Items.Count - 1)
        //{
        //    for (int i = 0; i < chkst.Items.Count; i++)
        //    {

        //        chkst.Items[i].Selected = false;
        //    }

        //}

        for (int i = 0; i < chkst.Items.Count; i++)
        {
            if (chkst.Items[i].Selected)
            {
                //if (chkst.Items[i].Text != "ALL")
                //{
                name1 += chkst.Items[i].Text + ",";
                id1 += chkst.Items[i].Value + ",";
                //}
            }
        }

        if (name1 == "")
        {
            name1 = "----Select----";
        }

        txtstate.Text = name1.TrimEnd(',');
        hdnStateId.Value = id1.TrimEnd(',');
        //chkst.Attributes.Add("onclick", "checkAll(this);");


    }
    protected void Check()
    {
        CheckBoxList chkst = (CheckBoxList)grdListedDR.Rows[0].FindControl("ChkTerritory");
        if (chkst.Items[0].Text == "ALL" && chkst.Items[0].Selected == true)
        {
            for (int i = 0; i < chkst.Items.Count; i++)
            {

                chkst.Items[i].Selected = true;
                //chkst.Items[i].Selected = true;            

            }
        }
    }

    protected void UnCheck()
    {
        CheckBoxList chkst = (CheckBoxList)grdListedDR.Rows[0].FindControl("ChkTerritory");
        int countSelected = chkst.Items.Cast<ListItem>().Where(i => i.Selected).Count();
        if (countSelected == 13)
        {
            for (int i = 0; i < chkst.Items.Count; i++)
            {

                chkst.Items[i].Selected = false;
                //chkst.Items[i].Selected = true; 
            }

        }

    }


    protected void grdListedDR_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdListedDR.PageIndex = e.NewPageIndex;
        FillListedDR();

    }
}