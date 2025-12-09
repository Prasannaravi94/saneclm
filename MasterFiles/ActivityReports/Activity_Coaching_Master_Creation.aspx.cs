using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Web.Configuration;
using System.Data.SqlClient;

public partial class MasterFiles_ActivityReports_Activity_Coaching_Master_Creation : System.Web.UI.Page
{
    DataSet dsAct = new DataSet();
    string div_code = string.Empty;
    string Act_SName = string.Empty;
    string Act_Name = string.Empty;
    string Doc_Cat_Code = string.Empty;
    bool bIsValid = false;
    int iErrReturn = -1;
    string act_for = string.Empty;
    string act_type = string.Empty;
    string act_forName = string.Empty;

    SqlConnection con;
    DataSet ds;
    SqlDataAdapter da;
    SqlCommand cmd;
    string app_by = string.Empty;
    DataSet dsactCategory = new DataSet();
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();

        if (!Page.IsPostBack)
        {
            //menu1.Title = this.Page.Title;
            //menu1.FindControl("btnBack").Visible = false;
            FillActivity();

            FillDesignFor();
            //FillActivityCategory();
        }
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/BasicMaster.aspx");
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        int iRet = -1;
        string type = string.Empty;
        Act_Name = txtActName.Text.Trim();
        Act_SName = txtActSName.Text.Trim();
        string desig = string.Empty;
        bIsValid = true;
        DataSet ds = null;

        if (Act_SName.Length == 0)
        {
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Enter Short Name');</script>");
            bIsValid = false;
        }

        if (Act_Name.Length == 0)
        {
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Enter Name');</script>");
            bIsValid = false;
        }
        for (int i = 0; i < lstType.Items.Count; i++)
        {
            if (lstType.Items[i].Selected)
            {
                act_type += lstType.Items[i].Value + ",";
            }
        }

        for (int i = 0; i < lstFor.Items.Count; i++)
        {
            if (lstFor.Items[i].Selected)
            {
                act_for += lstFor.Items[i].Value + ",";
            }
        }

        for (int i = 0; i < lstFor.Items.Count; i++)
        {
            if (lstFor.Items[i].Selected)
            {
                act_forName += lstFor.Items[i].Text + ",";
            }
        }

        AdminSetup adm = new AdminSetup();
        if (bIsValid)
        {
            if (ViewState["hidActID"] == null)
            {
                bool bRecordExist = adm.ActivityCoachExist(Act_SName, Act_Name, div_code);
                if (bRecordExist == false)
                {
                    iRet = adm.ActivityCoach_RecordAdd_Detail_new(Act_Name, Act_SName, div_code, act_type, act_for, act_forName, ddlBasedOn.SelectedValue, rdoMandatory.SelectedValue);
                }
            }
            else
            {
                iRet = adm.ActivityCoach_RecordUpdate_Detail_new(Convert.ToInt32(ViewState["hidActID"].ToString().Trim()), Act_Name, Act_SName, div_code, act_type, act_for, act_forName, ddlBasedOn.SelectedValue, rdoMandatory.SelectedValue);
            }
            if (iRet > 0)
            {
                if (ViewState["hidActID"] != null)
                {
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Activity Coaching Master has been updated Successfully');</script>");
                    btnSubmit.Text = "Submit";
                    ViewState["hidActID"] = null;
                    hidActID.Value = "";
                }
                else
                {
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Activity Coaching Master has been created Successfully');</script>");

                }

                hidActID.Value = "";
                ClearAll();
                FillActivity();
            }
        }

    }

    private void ClearAll()
    {
        ViewState["hidActID"] = null;
        txtActName.Text = "";
        txtActSName.Text = "";
        ddlBasedOn.SelectedValue = "M";
        btnSubmit.Text = "Submit";
        lstFor.ClearSelection();
        lstType.ClearSelection();
        head.InnerHtml = "Activity List";

    }

    protected void grdActivity_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Edit")
        {
            int col_sno = Convert.ToInt16(e.CommandArgument);
            AdminSetup adm = new AdminSetup();
            ClearAll();
            dsAct = adm.getActivityCoach_ID(col_sno);
            string str = " - Edit";
            head.InnerHtml = "Activity List <span style='color:Red;'>" + str + "</span>";
            if (dsAct != null)
            {
                if (dsAct.Tables[0].Rows.Count > 0)
                {
                    txtActSName.Text = dsAct.Tables[0].Rows[0]["Activity_SName"].ToString();
                    txtActName.Text = dsAct.Tables[0].Rows[0]["Activity_Name"].ToString();
                    string Activity_For = dsAct.Tables[0].Rows[0]["Activity_For"].ToString();
                    string Activity_Type = dsAct.Tables[0].Rows[0]["Activity_Type"].ToString();
                    rdoMandatory.SelectedValue = dsAct.Tables[0].Rows[0]["Mandatory"].ToString();
                    ddlBasedOn.SelectedValue = dsAct.Tables[0].Rows[0]["Based_On"].ToString();
                    if (Activity_For != "0,")
                    {
                        string[] strSplit = Activity_For.Split(',');
                        foreach (string strf in strSplit)
                        {
                            for (int iIndex = 0; iIndex < lstFor.Items.Count; iIndex++)
                            {
                                if (strf.Trim() == lstFor.Items[iIndex].Value.Trim())
                                {
                                    lstFor.Items[iIndex].Selected = true;

                                }
                            }
                        }
                    }
                    //if (Activity_Type != "0,")
                    {
                        string[] strSplit = Activity_Type.Split(',');
                        foreach (string strf in strSplit)
                        {
                            for (int iIndex = 0; iIndex < lstType.Items.Count; iIndex++)
                            {
                                if (strf.Trim() == lstType.Items[iIndex].Value.Trim())
                                {
                                    lstType.Items[iIndex].Selected = true;

                                }
                            }
                        }
                    }
                   
                    btnSubmit.Text = "Update";
                    hidActID.Value = col_sno.ToString();
                    ViewState["hidActID"] = hidActID.Value;
                }
            }
        }
        if (e.CommandName == "Deactivate")
        {


            string constr = WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString;

            using (SqlConnection con = new SqlConnection(constr))
            {
                string[] arg = new string[2];
                arg = e.CommandArgument.ToString().Split(';');
                string col_sno = arg[0];
                string col_flag = arg[1];
                
                SqlCommand cmd = new SqlCommand();


                if (col_flag == "0")
                {
                    cmd.CommandText = "update Coaching_Activity_Master set Activity_flag=1 where  Activity_Sl_No=@col_sno ";
                    cmd.Connection = con;
                    cmd.Parameters.Add(new SqlParameter("@col_sno", col_sno));
                    con.Open();
                    cmd.ExecuteNonQuery();
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Deactivated Successfully');</script>");
                }
                else if (col_flag == "1")
                {
                    cmd.CommandText = "update Coaching_Activity_Master set Activity_flag=0 where  Activity_Sl_No=@col_sno ";
                    cmd.Connection = con;
                    cmd.Parameters.Add(new SqlParameter("@col_sno", col_sno));
                    con.Open();
                    cmd.ExecuteNonQuery();
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Reactivated Successfully');</script>");
                }

                FillActivity();
                con.Close();
            }
        }
    }

    private void FillActivity()
    {
        AdminSetup adm = new AdminSetup();
        dsAct = adm.getActivityCoach(div_code);
        if (dsAct.Tables[0].Rows.Count > 0)
        {
            grdActivity.DataSource = dsAct;
            grdActivity.DataBind();
        }
        else
        {
            grdActivity.DataSource = dsAct;
            grdActivity.DataBind();
        }
    }

    protected void grdActivity_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Font.Size = 10;
            e.Row.ForeColor = System.Drawing.Color.White;
            e.Row.Style.Add("background-color", "#7AA3CC");
            e.Row.Style.Add("border", "1px solid #99ADA5");
            e.Row.HorizontalAlign = HorizontalAlign.Center;
            e.Row.VerticalAlign = VerticalAlign.Middle;
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Style.Add("border", "1px solid #99ADA5");
            e.Row.Style.Add("border-style", "Solid");
            e.Row.Font.Size = 9;
            Label lblact = (Label)e.Row.FindControl("lblact");

            LinkButton lnkdeact = (LinkButton)e.Row.FindControl("lnkDeactivate");
            LinkButton lnkEdit = (LinkButton)e.Row.FindControl("lnkEdit");



            if (lblact.Text == "0")
            {
                lnkdeact.Text = "Deactivate";
                lnkdeact.Style.Add("color", "Red");
                lnkdeact.Style.Add("font-size", "8pt");
            }
            else if (lblact.Text == "1")
            {
                lnkdeact.Text = "Reactivate";
                lnkdeact.Style.Add("color", "Green");
                lnkdeact.Style.Add("font-size", "8pt");

                lnkEdit.Visible = false;
            }

        }


    }

    protected void grdActivity_RowEditing(object sender, GridViewEditEventArgs e)
    {
    }

    protected void grdActivity_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
    }

    protected void grdActivity_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
    }


    protected void btnReset_Click(object sender, EventArgs e)
    {
        ClearAll();
    }

    protected void btnscreen_Click(object sender, EventArgs e)
    {
        Response.Redirect("Activity_Coach_Screen_Creation.aspx");
    }
    protected void btnCustomized_Click(object sender, EventArgs e)
    {
        Response.Redirect("Activity_CoachTable_Creation.aspx");
    }

    

    private void FillDesignFor()
    {
        Designation ad = new Designation();
        DataTable dsactCategory = ad.getDesignation_DataTable(Session["div_code"].ToString());
        if (dsactCategory.Rows.Count > 0)
        {
            lstFor.DataTextField = "Designation_Short_Name";
            lstFor.DataValueField = "Designation_Code";
            lstFor.DataSource = dsactCategory;
            lstFor.DataBind();
        }
    }
}