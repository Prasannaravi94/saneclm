using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Data.SqlClient;
public partial class MasterFiles_UniqueDR_Add_App_admin : System.Web.UI.Page
{
    #region "Declaration"
    DataSet dsDoc = null;
    DataSet dsListedDR = null;
    string sfCode = string.Empty;
    string sf_code = string.Empty;
    string ListedDrCode = string.Empty;
    string div_code = string.Empty;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    int time;
    string sQryStr = string.Empty;
    string sfcode = string.Empty;
    string mode = string.Empty;
    int ListerDrCodeNew;
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        sfCode = Session["sf_code"].ToString();
        sQryStr = Request.QueryString["sfcode"].ToString();
        mode = Request.QueryString["mode"].ToString();
        hdnSfCode.Value = Request.QueryString["sfcode"].ToString();
        hdnMode.Value = Request.QueryString["mode"].ToString();
        // MR_Code = sQryStr.Substring(0, sQryStr.IndexOf('-'));
        if (!Page.IsPostBack)
        {

            Session["FF_Code"] = hdnSfCode.Value;


            //  menumas.Title = this.Page.Title;
            //  menumas.FindControl("btnBack").Visible = false;
            if (mode.Trim() == "New")
            {
                //  menumas.Title = "New Unique Dr - Approval";
                FillDoc();
            }
            else if (mode.Trim() == "Existing")
            {
                //menumas.Title = "Existing Unique Dr - Approval";
                FillDoc_Ex();
            }

        }
        //if (mode.Trim() == "New")
        //{
        //    //  menumas.Title = "New Unique Dr - Approval";
        //    FillDoc();
        //}
        //else if (mode.Trim() == "Existing")
        //{
        //    // menumas.Title = "Existing Unique Dr - Approval";
        //    FillDoc_Ex();
        //}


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
    private void FillDoc()
    {
        if (sfCode.Contains("MGR"))
        {
            ListedDR LstDoc = new ListedDR();
            dsDoc = LstDoc.getNew_dr_mgr_List(sQryStr, div_code);
            if (dsDoc.Tables[0].Rows.Count > 0)
            {
                grdDoctor.Visible = true;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
            else
            {
                btnApprove.Visible = false;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
        }
        else if (sfCode.Contains("admin"))
        {
            ListedDR LstDoc = new ListedDR();
            dsDoc = LstDoc.getNew_dr_admin_List(sQryStr, div_code);
            if (dsDoc.Tables[0].Rows.Count > 0)
            {
                grdDoctor.Visible = true;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
            else
            {
                btnApprove.Visible = false;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
        }
    }
    private void FillDoc_Ex()
    {
        if (sfCode.Contains("MGR"))
        {
            ListedDR LstDoc = new ListedDR();
            dsDoc = LstDoc.getNew_dr_mgr_List_Ex(sQryStr, div_code);
            if (dsDoc.Tables[0].Rows.Count > 0)
            {
                grdDoctor.Visible = true;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
            else
            {
                btnApprove.Visible = false;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
        }
        else if (sfCode.Contains("admin"))
        {
            ListedDR LstDoc = new ListedDR();
            dsDoc = LstDoc.getNew_dr_admin_List_Ex(sQryStr, div_code);
            if (dsDoc.Tables[0].Rows.Count > 0)
            {
                grdDoctor.Visible = true;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
            else
            {
                btnApprove.Visible = false;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
        }
    }


    protected void grdDoctor_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {

            Territory terr = new Territory();
            DataSet dsTerritory = new DataSet();
            dsTerritory = terr.getWorkAreaName(div_code);
            if (dsTerritory.Tables[0].Rows.Count > 0)
            {
                e.Row.Cells[10].Text = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();

            }
        }
    }
    // Sorting 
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
    private DataTable BindGridView()
    {
        DataTable dtGrid = new DataTable();
        ListedDR LstDoc = new ListedDR();
        dtGrid = LstDoc.getListedDoctorList_DataTable_React(sfCode);
        return dtGrid;
    }
    protected void grdDoctor_Sorting(object sender, GridViewSortEventArgs e)
    {
        string sortingDirection = string.Empty;
        if (dir == SortDirection.Ascending)
        {
            dir = SortDirection.Descending;
            sortingDirection = "Desc";
        }
        else
        {
            dir = SortDirection.Ascending;
            sortingDirection = "Asc";
        }
        DataView sortedView = new DataView(BindGridView());
        sortedView.Sort = e.SortExpression + " " + sortingDirection;
        grdDoctor.DataSource = sortedView;
        grdDoctor.DataBind();
    }
    protected void grdDoctor_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover", "this.ClassName='highlight'");
            e.Row.Attributes.Add("onmouseout", "this.ClassName='Normal'");
        }
    }




    protected void btnBack_Click(object sender, EventArgs e)
    {
        if (sfCode.Contains("MGR"))
        {
            Response.Redirect("~/Default_MGR.aspx");
        }
        else if (sfCode.Contains("admin"))
        {
            System.Threading.Thread.Sleep(time);
            Response.Redirect("Unique_dr_app_admin.aspx");
        }
    }
    protected void btnApprove_Click(object sender, EventArgs e)
    {
        SqlConnection con4 = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
        con4.Open();
        string max = "SELECT isnull(Max(ListedDrCode)+1,'1') ListedDrCode from Mas_ListedDr";
        SqlCommand cmdmax;
        cmdmax = new SqlCommand(max, con4);

        SqlDataAdapter dam = new SqlDataAdapter(cmdmax);
        DataSet dsmaxSlno = new DataSet();
        dam.Fill(dsmaxSlno);
        con4.Close();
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

                ListedDR LstDoc = new ListedDR();
                int i = 0;
                foreach (GridViewRow gridRow in grdDoctor.Rows)
                {
                    CheckBox chkDR = (CheckBox)gridRow.Cells[1].FindControl("chkAppDCR");
                    bool bCheck = chkDR.Checked;

                    Label lblDocCode = (Label)gridRow.Cells[2].FindControl("lblDocCode");
                    string doccode = lblDocCode.Text.ToString();

                    Label lblCommon = (Label)gridRow.Cells[2].FindControl("lblCommon");
                    string c_doctor = lblCommon.Text.ToString();
                    if (mode.Trim() == "New")
                    {
                        if (sfCode.Contains("MGR"))
                        {
                            if ((bCheck == true))
                            {
                                command.CommandText = " update Mas_ListedDr_One set ListedDr_Active_Flag=5 where ListedDrCode='" + doccode + "' and sf_code='" + Request.QueryString["sfcode"].ToString() + "' ";
                                command.ExecuteNonQuery();
                            }
                        }
                        else if (sfCode.Contains("admin"))
                        {
                            if ((bCheck == true))
                            {
                                // ListerDrCodeNew = LstDoc.GetListedDrCode();

                                if (dsmaxSlno.Tables[0].Rows.Count > 0)
                                {
                                    ListerDrCodeNew = Convert.ToInt32(dsmaxSlno.Tables[0].Rows[0][0].ToString());
                                }
                                ListerDrCodeNew = Convert.ToInt32(ListerDrCodeNew) + i;
                                command.CommandText = " Insert into Mas_ListedDr(ListedDrCode,SF_Code,ListedDr_Name,ListedDr_Address1,ListedDr_Phone, " +
                                                      " ListedDr_Mobile,ListedDr_Email,ListedDr_DOB,ListedDr_DOW,Doc_Special_Code,Doc_Cat_Code,Territory_Code, " +
                                                      " Doc_QuaCode,ListedDr_Active_Flag,ListedDr_Created_Date,ListedDr_Deactivate_Date,  " +
                                                      " ListedDr_Sl_No,ListedDr_Special_No,Division_Code,SLVNo,Doc_ClsCode,LastUpdt_Date,visit_days,Visit_Hours,Doc_Cat_ShortName,Doc_Spec_ShortName,Doc_Class_ShortName,Doc_Qua_Name,Listeddr_App_Mgr,ListedDr_RegNo,City,Visiting_Card,ListedDr_Hospital,Hospital_Address,C_Doctor_Code,ListedDr_PinCode) " +
                                                      " Select '" + ListerDrCodeNew + "' as ListedDrCode,  '" + Request.QueryString["sfcode"].ToString() + "' as sf_code,ListedDr_Name,ListedDr_Address1,ListedDr_Phone, " +
                                                      " ListedDr_Mobile,ListedDr_Email,ListedDr_DOB,ListedDr_DOW,Doc_Special_Code,Doc_Cat_Code,  " +
                                                      " Territory_Code,  Doc_QuaCode,'0' as ListedDr_Active_Flag, ListedDr_Created_Date,ListedDr_Deactivate_Date,  " +
                                                      " '" + ListerDrCodeNew + "'  as ListedDr_Sl_No,ListedDr_Special_No,Division_Code,'" + ListerDrCodeNew + "'  as SLVNo,Doc_ClsCode,LastUpdt_Date,visit_days,Visit_Hours,Doc_Cat_ShortName,Doc_Spec_ShortName,Doc_Class_ShortName,Doc_Qua_Name, '' as Listeddr_App_Mgr,ListedDr_RegNo,City,Visiting_Card,ListedDr_Hospital,Hospital_Address,C_Doctor_Code,ListedDr_PinCode " +
                                                      " from Mas_ListedDr_One a where  Sf_Code=  '" + Request.QueryString["sfcode"].ToString() + "' and  ListedDr_Active_Flag=5 and ListedDrCode='" + doccode + "' ";

                                command.ExecuteNonQuery();

                                command.CommandText = " Insert into Mas_ListedDr_App(ListedDrCode,SF_Code,ListedDr_Name,ListedDr_Address1,ListedDr_Phone, " +
                                                    " ListedDr_Mobile,ListedDr_Email,ListedDr_DOB,ListedDr_DOW,Doc_Special_Code,Doc_Cat_Code,Territory_Code, " +
                                                    " Doc_QuaCode,ListedDr_Active_Flag,ListedDr_Created_Date,ListedDr_Deactivate_Date,  " +
                                                    " ListedDr_Sl_No,ListedDr_Special_No,Division_Code,SLVNo,Doc_ClsCode,LastUpdt_Date,visit_days,Visit_Hours,Doc_Cat_ShortName,Doc_Spec_ShortName,Doc_Class_ShortName,Doc_Qua_Name,Listeddr_App_Mgr,ListedDr_RegNo,City,Visiting_Card,ListedDr_Hospital,Hospital_Address,C_Doctor_Code,ListedDr_PinCode) " +
                                                    " Select '" + ListerDrCodeNew + "' as ListedDrCode,  '" + Request.QueryString["sfcode"].ToString() + "' as sf_code,ListedDr_Name,ListedDr_Address1,ListedDr_Phone, " +
                                                    " ListedDr_Mobile,ListedDr_Email,ListedDr_DOB,ListedDr_DOW,Doc_Special_Code,Doc_Cat_Code,  " +
                                                    " Territory_Code,  Doc_QuaCode,'0' as ListedDr_Active_Flag, ListedDr_Created_Date,ListedDr_Deactivate_Date,  " +
                                                    " '" + ListerDrCodeNew + "'  as ListedDr_Sl_No,ListedDr_Special_No,Division_Code,'" + ListerDrCodeNew + "'  as SLVNo,Doc_ClsCode,LastUpdt_Date,visit_days,Visit_Hours,Doc_Cat_ShortName,Doc_Spec_ShortName,Doc_Class_ShortName,Doc_Qua_Name, '' as Listeddr_App_Mgr,ListedDr_RegNo,City,Visiting_Card,ListedDr_Hospital,Hospital_Address,C_Doctor_Code,ListedDr_PinCode " +
                                                    " from Mas_ListedDr_One a where  Sf_Code=  '" + Request.QueryString["sfcode"].ToString() + "' and  ListedDr_Active_Flag=5 and ListedDrCode='" + doccode + "' ";

                                command.ExecuteNonQuery();

                                command.CommandText = "DELETE from Mas_ListedDr_One where Sf_Code = '" + Request.QueryString["sfcode"].ToString() + "'  and ListedDrCode = '" + doccode + "' and  ListedDr_Active_Flag=5 ";
                                command.ExecuteNonQuery();

                                command.CommandText = "update Mas_Common_Drs set C_Active_Flag=0 where c_doctor_code='" + c_doctor + "' ";
                                command.ExecuteNonQuery();
                                i++;
                            }
                        }
                    }
                    else if (mode.Trim() == "Existing")
                    {
                        if (sfCode.Contains("MGR"))
                        {
                            if ((bCheck == true))
                            {
                                command.CommandText = "UPDATE Mas_ListedDr " +
                            " SET listeddr_active_flag= 5 , " +
                            " lastupdt_date = getdate(), Listeddr_App_Mgr = '" + Session["sf_name"].ToString() + "'  " +
                            " WHERE sf_code = '" + Request.QueryString["sfcode"].ToString() + "' and listeddrcode = '" + doccode + "' and listeddr_active_flag = 2 ";
                                command.ExecuteNonQuery();

                                command.CommandText = "UPDATE Mas_ListedDr_App " +
                           " SET listeddr_active_flag= 5 , " +
                           " lastupdt_date = getdate(), Listeddr_App_Mgr = '" + Session["sf_name"].ToString() + "'  " +
                           " WHERE sf_code = '" + Request.QueryString["sfcode"].ToString() + "' and listeddrcode = '" + doccode + "' and listeddr_active_flag = 2 ";
                                command.ExecuteNonQuery();
                            }
                        }
                        else if (sfCode.Contains("admin"))
                        {
                            if ((bCheck == true))
                            {
                                command.CommandText = "UPDATE Mas_ListedDr " +
                            " SET listeddr_active_flag= 0 , " +
                            " lastupdt_date = getdate(),ListedDr_Created_Date = getdate()  " +
                            " WHERE sf_code = '" + Request.QueryString["sfcode"].ToString() + "' and listeddrcode = '" + doccode + "' and listeddr_active_flag = 5 ";
                                command.ExecuteNonQuery();

                                command.CommandText = "UPDATE Mas_ListedDr_App " +
                          " SET listeddr_active_flag= 0 , " +
                          " lastupdt_date = getdate(),ListedDr_Created_Date = getdate()  " +
                          " WHERE sf_code = '" + Request.QueryString["sfcode"].ToString() + "' and listeddrcode = '" + doccode + "' and listeddr_active_flag = 5 ";
                                command.ExecuteNonQuery();
                            }
                        }
                    }
                }
                transaction.Commit();
                connection.Close();
                if (mode.Trim() == "New")
                {
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Approved Successfully');</script>");
                    FillDoc();
                }
                else if (mode.Trim() == "Existing")
                {
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Approved Successfully');</script>");
                    FillDoc_Ex();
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

}