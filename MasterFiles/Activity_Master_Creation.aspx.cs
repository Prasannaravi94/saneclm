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
public partial class MasterFiles_Activity_Master_Creation : System.Web.UI.Page
{
    DataSet dsAct = new DataSet();
    string div_code = string.Empty;
    string Act_SName = string.Empty;
    string Act_Name = string.Empty;
    string Doc_Cat_Code = string.Empty;
    bool bIsValid = false;
    int iErrReturn = -1;
    string act_for = string.Empty;
    SqlConnection con;
    DataSet ds;
    SqlDataAdapter da;
    SqlCommand cmd;
    string app_by = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        if (!Page.IsPostBack)
        {
            //menu1.Title = this.Page.Title;
            //menu1.FindControl("btnBack").Visible = false;
            FillActivity();
            for (int index = 1; index <= 15; index++)
            {
                ddlorder.Items.Add(index.ToString());
            }
            ddlorder.Items.Insert(0, "--Select--");
        }
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {

        //Session["sf_code"] = null;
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
        for (int i = 0; i < lstfor.Items.Count; i++)
        {
            if (lstfor.Items[i].Selected)
            {
                act_for += lstfor.Items[i].Value + ",";
                //}
            }
        }
        //if (act_for == "")
        //{
        //    act_for = "0,";
        //}
        AdminSetup adm = new AdminSetup();
        if (bIsValid)
        {
            if (ddlDesType.SelectedValue == "1")
            {
                type = "B";
            }
            else if (ddlDesType.SelectedValue == "2")
            {
                type = "M";

            }
            else if (ddlDesType.SelectedValue == "3")
            {
                type = "B,M";
            }
            DataSet ds = adm.getdesig_Mode(div_code, ddlDesType.SelectedValue);
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    desig = ds.Tables[0].Rows[0]["Designation_Short_Name"].ToString();
                }
            }
            if (ViewState["hidActID"] == null)
            {
                bool bRecordExist = adm.ActivityExist(Act_SName, Act_Name, div_code);
                if (bRecordExist == false)
                {
                    if (rdoact.SelectedValue == "O" || rdoact.SelectedValue == "M")
                    {
                        if (rdoappby.SelectedValue == "0")
                        {
                            app_by = "LM";
                        }
                        else if (rdoappby.SelectedValue == "1")
                        {
                            app_by = "Admin";
                        }
                        iRet = adm.Activity_RecordAdd_Detail(Act_Name, Act_SName, div_code, type, desig, act_for, rdoact.SelectedValue, txtOther.Text.Trim(), ddlact.SelectedValue, rdoapp.SelectedValue, app_by, rdoTrans.SelectedValue, rdoEdit.SelectedValue);
                    }
                    else
                    {
                        iRet = adm.Activity_RecordAdd(Act_Name, Act_SName, div_code, type, desig, act_for);
                    }
                }
            }
            else
            {
                if (rdoact.SelectedValue == "O" || rdoact.SelectedValue == "M")
                {
                    if (rdoappby.SelectedValue == "0")
                    {
                        app_by = "LM";
                    }
                    else if (rdoappby.SelectedValue == "1")
                    {
                        app_by = "Admin";
                    }
                    iRet = adm.Activity_RecordUpdate_Detail(Convert.ToInt32(ViewState["hidActID"].ToString().Trim()), Act_Name, Act_SName, div_code, type, desig, act_for, rdoact.SelectedValue, txtOther.Text.Trim(), ddlact.SelectedValue, rdoapp.SelectedValue, app_by, rdoTrans.SelectedValue, rdoEdit.SelectedValue);
                }
                else
                {
                    iRet = adm.Activity_RecordUpdate(Convert.ToInt32(ViewState["hidActID"].ToString().Trim()), Act_Name, Act_SName, div_code, type, desig, act_for);
                }
            }
            if (iRet > 0)
            {
                if (ViewState["hidActID"] != null)
                {
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Activity Master has been updated Successfully');</script>");
                    btnSubmit.Text = "Submit";
                    ViewState["hidActID"] = null;
                    hidActID.Value = "";
                }
                else
                {
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Activity Master has been created Successfully');</script>");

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
        ddlDesType.SelectedValue = "1";
        btnSubmit.Text = "Submit";
        head.InnerHtml = "Activity List";
        lstfor.ClearSelection();
        rdoact.SelectedIndex = -1;
        rdoapp.SelectedIndex = -1;
        rdoappby.SelectedIndex = -1;
        rdoEdit.SelectedIndex = -1;
        rdoavail.SelectedIndex = -1;
        rdoappby.SelectedIndex = -1;
        rdoTrans.SelectedIndex = -1;
        txtOther.Text = "";
        ddlact.SelectedIndex = -1;
        pnlact.Visible = false;
        //  FillAct();

        lblord.Visible = false;
        ddlorder.Visible = false;
    }

    protected void grdActivity_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Edit")
        {
            int col_sno = Convert.ToInt16(e.CommandArgument);
            AdminSetup adm = new AdminSetup();
            ClearAll();
            dsAct = adm.getActivity_ID(col_sno);
            string str = " - Edit";
            head.InnerHtml = "Activity List <span style='color:Red;'>" + str + "</span>";
            if (dsAct != null)
            {
                if (dsAct.Tables[0].Rows.Count > 0)
                {
                    txtActSName.Text = dsAct.Tables[0].Rows[0]["Activity_SName"].ToString();
                    txtActName.Text = dsAct.Tables[0].Rows[0]["Activity_Name"].ToString();
                    if (dsAct.Tables[0].Rows[0]["Activity_Mode"].ToString() == "B")
                    {
                        ddlDesType.SelectedValue = "1";
                    }
                    else if (dsAct.Tables[0].Rows[0]["Activity_Mode"].ToString() == "M")
                    {
                        ddlDesType.SelectedValue = "2";

                    }
                    else
                    {
                        ddlDesType.SelectedValue = "3";
                    }
                    string value = dsAct.Tables[0].Rows[0]["Activity_For"].ToString();

                    //if (value != "0,")
                    //{
                    string[] strSplit = value.Split(',');
                    foreach (string strf in strSplit)
                    {

                        for (int iIndex = 0; iIndex < lstfor.Items.Count; iIndex++)
                        {
                            if (strf.Trim() == lstfor.Items[iIndex].Value.Trim())
                            {
                                lstfor.Items[iIndex].Selected = true;

                            }
                        }

                    }
                    // }
                    if (dsAct.Tables[0].Rows[0]["Activity_Available"].ToString() == "O" || dsAct.Tables[0].Rows[0]["Activity_Available"].ToString() == "M")
                    {
                        pnlact.Visible = true;
                        rdoact.SelectedValue = dsAct.Tables[0].Rows[0]["Activity_Available"].ToString();
                        rdoapp.SelectedValue = dsAct.Tables[0].Rows[0]["Approval_Needed"].ToString();
                        //  rdoappby.SelectedValue = dsAct.Tables[0].Rows[0]["Approved_By"].ToString();
                        rdoTrans.SelectedValue = dsAct.Tables[0].Rows[0]["Transaction_Involved"].ToString();
                        rdoEdit.SelectedValue = dsAct.Tables[0].Rows[0]["Editable"].ToString();
                        rdoavail.SelectedValue = "1";

                        txtOther.Text = dsAct.Tables[0].Rows[0]["Other_Multi_Activity_Name"].ToString();
                        FillAct();
                        ddlact.SelectedValue = dsAct.Tables[0].Rows[0]["Related_Activity_SlNo"].ToString();
                        if (dsAct.Tables[0].Rows[0]["Approved_By"].ToString() == "LM")
                        {
                            rdoappby.SelectedValue = "0";
                        }
                        else if (dsAct.Tables[0].Rows[0]["Approved_By"].ToString() == "Admin")
                        {
                            rdoappby.SelectedValue = "1";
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

                //string col_sno = e.CommandArgument.ToString();

                string[] arg = new string[2];
                arg = e.CommandArgument.ToString().Split(';');
                string col_sno = arg[0];
                string col_flag = arg[1];


                SqlCommand cmd = new SqlCommand();


                if (col_flag == "0")
                {
                    cmd.CommandText = "update Mas_Activity set Active_Flag=1 where  Activity_SlNo=@col_sno ";
                    cmd.Connection = con;
                    cmd.Parameters.Add(new SqlParameter("@col_sno", col_sno));
                    con.Open();
                    cmd.ExecuteNonQuery();
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Deactivated Successfully');</script>");
                }
                else if (col_flag == "1")
                {
                    cmd.CommandText = "update Mas_Activity set Active_Flag=0 where  Activity_SlNo=@col_sno ";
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
        dsAct = adm.getActivity(div_code);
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
            //objtablecell.Style.Add("border-style", "Solid");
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
                // e.Row.Attributes.CssStyle.Value = "color: Red";
                lnkdeact.Style.Add("color", "Red");
                lnkdeact.Style.Add("font-size", "8pt");
                //lnkdeact.Style.Add("font-weight", "Bold");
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
        Response.Redirect("Activity_Screen_Creation.aspx");
    }
    protected void btnCustomized_Click(object sender, EventArgs e)
    {
        Response.Redirect("Activity_Table_Creation.aspx");
    }

    protected void rdoact_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rdoact.SelectedValue == "O")
        {
            rdoapp.SelectedIndex = -1;
            rdoappby.SelectedIndex = -1;
            rdoEdit.SelectedIndex = -1;
            rdoavail.SelectedIndex = -1;
            rdoappby.SelectedIndex = -1;
            rdoTrans.SelectedIndex = -1;
            txtOther.Text = "";
            ddlact.SelectedIndex = -1;
            pnlact.Visible = true;
            FillAct();

            lblord.Visible = false;
            ddlorder.Visible = false;
        }
        else if (rdoact.SelectedValue == "M")
        {
            rdoapp.SelectedIndex = -1;
            rdoappby.SelectedIndex = -1;
            rdoavail.SelectedIndex = -1;
            rdoEdit.SelectedIndex = -1;
            rdoappby.SelectedIndex = -1;
            rdoTrans.SelectedIndex = -1;
            txtOther.Text = "";
            ddlact.SelectedIndex = -1;
            pnlact.Visible = true;
            FillAct();

            lblord.Visible = false;
            ddlorder.Visible = false;
        }
    }
    private void FillAct()
    {
        con = new SqlConnection(WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
        cmd = new SqlCommand("select Activity_SlNo,Activity_Mode,Activity_Desig,Activity_SName,Activity_Name from Mas_Activity where Division_code='" + div_code + "' and Active_Flag=0 ", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            ddlact.DataSource = ds;
            ddlact.DataValueField = ds.Tables[0].Columns["Activity_SlNo"].ColumnName;
            ddlact.DataTextField = ds.Tables[0].Columns["Activity_Name"].ColumnName;
            ddlact.DataBind();
            ListItem li = new ListItem();
            li.Text = "--Select Activity--";
            li.Value = "0";
            ddlact.Items.Insert(0, li);
        }
    }
}