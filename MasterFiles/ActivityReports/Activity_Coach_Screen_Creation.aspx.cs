using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using Bus_EReport;
using System.Web.Services;
using System.Web.Script.Services;
using System.Collections.Generic;


public partial class MasterFiles_ActivityReports_Activity_Coach_Screen_Creation : System.Web.UI.Page
{
    string div_code = string.Empty;
    SqlConnection con;
    DataSet ds;
    SqlDataAdapter da;
    SqlCommand cmd;
    bool bIsValid = false;
    int iErrReturn = -1;
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        if (!Page.IsPostBack)
        {
            //menu1.Title = this.Page.Title;
            //menu1.FindControl("btnBack").Visible = false;
            FillActivity();
            FillControl();
            Filltable();
            
            for (int index = 1; index <= 50; index++)
            {
                ddlorder.Items.Add(index.ToString());
            }
            ddlorder.Items.Insert(0, "--Select--");
        }
    }
    private void FillActivity()
    {
        con = new SqlConnection(WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
        cmd = new SqlCommand("SELECT Activity_sl_no,Activity_Name FROM Coaching_Activity_Master where Division_code='" + div_code + "' and Activity_flag=0", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            ddlact.DataSource = ds;
            ddlact.DataValueField = ds.Tables[0].Columns["Activity_sl_no"].ColumnName;
            ddlact.DataTextField = ds.Tables[0].Columns["Activity_Name"].ColumnName;
            ddlact.DataBind();
            ListItem li = new ListItem();
            li.Text = "--Select Activity--";
            li.Value = "0";
            ddlact.Items.Insert(0, li);

            foreach (ListItem item in ddlact.Items)
            {
                if (item.Text.ToString().Contains("(MA)") || item.Text.ToString().Contains("(OA)"))
                {
                    item.Attributes.Add("style", "background-color:#3399FF;color:Red;font-weight:bold;");
                }
            }

        }
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/BasicMaster.aspx");
    }
    private void FillControl()
    {
        con = new SqlConnection(WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
        cmd = new SqlCommand("select Control_Id,Control_Name from Coaching_mas_control ", con);//where Control_Id not in (6,7,10,11,14,15,16,17,18) 
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            ddlControl.DataSource = ds;
            ddlControl.DataValueField = ds.Tables[0].Columns["Control_Id"].ColumnName;
            ddlControl.DataTextField = ds.Tables[0].Columns["Control_Name"].ColumnName;
            ddlControl.DataBind();
        }
    }

    private void Filltable()
    {
        ddltab.Items.Clear();
        con = new SqlConnection(WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
        cmd = new SqlCommand("select Sl_No,Name_Table from coaching_mas_customized_table_name where Active_Flag=0 and Division_Code ='" + div_code + "'  ", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            ddltab.DataSource = ds;
            ddltab.DataValueField = ds.Tables[0].Columns["Sl_No"].ColumnName;
            ddltab.DataTextField = ds.Tables[0].Columns["Name_Table"].ColumnName;
            ddltab.DataBind();
            ListItem li = new ListItem();
            li.Text = "--Select Table--";
            li.Value = "0";
            ddltab.Items.Insert(0, li);
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        int iRet = -1;
        string type = string.Empty;
        string Act_id = ddlact.SelectedValue;
        string Act_Name = ddlact.SelectedItem.Text.Trim();
        string Type = ddlType.SelectedValue;
        string Cap_Name = txtCap.Text.Trim();
        string Cont_Name = ddlControl.SelectedItem.Text;
        string Cont_Id = ddlControl.SelectedValue;
        string para = string.Empty;
        string tab = string.Empty;
        string table = ddltable.Items[ddltable.SelectedIndex].Value;
        if (ddltab.SelectedValue != "")
        {
            tab = ddltab.Items[ddltab.SelectedIndex].Text;
        }

        AdminSetup adm = new AdminSetup();
        string code = string.Empty;
        string name = string.Empty;
        if (Cont_Id == "0")
        {
            para = "0";
        }
        else if (Cont_Id == "1" || Cont_Id == "2" || Cont_Id == "3")
        {
            para = txtMax.Text;
        }
        else if (Cont_Id == "4" || Cont_Id == "5")
        {
            para = "C";
        }

        else if (Cont_Id == "6" || Cont_Id == "7")
        {
            if (table == "1")
            {
                para = "Mas_Product_Brand";
                code = "Product_Brd_Code";
                name = "Product_Brd_Name";
            }
            else if (table == "2")
            {
                para = "Mas_Product_Detail";
                code = "Product_Detail_Code";
                name = "Product_Detail_Name";
            }
            else if (table == "3")
            {
                para = "Mas_ListedDr";
                code = "ListedDrCode";
                name = "ListedDr_Name";
            }
            else if (table == "4")
            {
                para = "Mas_Chemists";
                code = "Chemists_Code";
                name = "Chemists_Name";
            }
            else if (table == "5")
            {
                para = "Mas_Stockist";
                code = "Stockist_Code";
                name = "Stockist_Name";
            }
            else if (table == "6")
            {
                para = "Mas_Gift";
                code = "Gift_Code";
                name = "Gift_Name";
            }
            else if (table == "7")
            {
                para = "mas_subdivision";
                code = "subdivision_code";
                name = "subdivision_name";
            }
            else if (table == "8")
            {
                para = "Mas_Doc_SubCategory";
                code = "Doc_SubCatCode";
                name = "Doc_SubCatName";
            }
            else if (table == "9")
            {
                para = "Mas_UnListedDr";
                code = "UnListedDrCode";
                name = "UnListedDr_Name";
            }
            else if (table == "10")
            {
                para = "Mas_salesforce";
                code = "Sf_Code";
                name = "Sf_Name";
            }
        }

        else if (Cont_Id == "8" || Cont_Id == "9")
        {
            para = tab;
            code = "Mas_Sl_No";
            name = "Customized_Name";
        }

        if (ViewState["hidCreateID"] == null)
        {
            iRet = adm.Activity_CoachScreen_RecordAdd_Detail(Act_id, Cap_Name, Cont_Id, Cont_Name, para, Type, div_code, Act_Name, Convert.ToInt32(ddlorder.SelectedValue), code, name, rdoman.SelectedValue);
        }
        else
        {
            iRet = adm.Activity_CoachScreen_RecordUpdate_Detail(Convert.ToInt32(ViewState["hidCreateID"].ToString().Trim()), Act_id, Cap_Name, Cont_Id, Cont_Name, para, Type, div_code, Act_Name, Convert.ToInt32(ddlorder.SelectedValue), code, name, rdoman.SelectedValue);
        }

        if (iRet > 0)
        {
            if (ViewState["hidCreateID"] != null)
            {
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Activity Screen has been updated Successfully');</script>");
                btnSubmit.Text = "Submit";
                ViewState["hidCreateID"] = null;
                hidCreateID.Value = "";
            }
            else
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Activity Screen has been created Successfully');</script>");


            hidCreateID.Value = "";
            ClearAll2();
            FillActivityScreen();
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
    private void ClearAll()
    {
        txtCap.Text = "";
        txtMax.Text = "";
        ddlorder.SelectedIndex = 0;
        ddltable.SelectedIndex = 0;
        ddlType.SelectedIndex = 0;
        txtMax.CssClass = "none";
        lblMax.CssClass = "none";
        chkCal.CssClass = "none";
        lblsingle.CssClass = "none";

        lbldoll.CssClass = "none";
        lbltab.CssClass = "none";
        ddltable.Attributes.Add("style", "display:none");
        ddltab.Attributes.Add("style", "display:none");
        ddlact.SelectedValue = "0";
        ddlControl.SelectedIndex = -1;
        btnSubmit.Text = "Submit";
        head.InnerText = "";
        FillActivityScreen();

    }
    private void ClearAll2()
    {
        txtCap.Text = "";
        txtMax.Text = "";
        ddlorder.SelectedIndex = 0;
        ddltable.SelectedIndex = 0;
        ddlType.SelectedIndex = 0;
        txtMax.CssClass = "none";
        lblMax.CssClass = "none";
        chkCal.CssClass = "none";
        lblsingle.CssClass = "none";
        lbltab.CssClass = "none";
        lbldoll.CssClass = "none";
        ddltable.Attributes.Add("style", "display:none");
        ddltab.Attributes.Add("style", "display:none");
        ddlControl.SelectedIndex = -1;
        btnSubmit.Text = "Submit";
        head.InnerText = ddlact.SelectedItem.Text.Trim();
        FillActivityScreen();
    }
    protected void grdActivity_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Edit")
        {
            string str = " - Edit";
            head.InnerHtml = ddlact.SelectedItem.Text + "<span style='color:Red;'>" + str + "</span>";
            ddltable.SelectedIndex = 0;
            DataSet dsAct = new DataSet();
            int col_sno = Convert.ToInt16(e.CommandArgument);

            AdminSetup adm = new AdminSetup();
            dsAct = adm.getActivity_CoachScreen_ID(col_sno);
            if (dsAct != null)
            {
                if (dsAct.Tables[0].Rows.Count > 0)
                {
                    txtCap.Text = dsAct.Tables[0].Rows[0]["Caption_Name"].ToString();
                    ddlorder.SelectedValue = dsAct.Tables[0].Rows[0]["Orderby"].ToString();
                    rdoman.SelectedValue= dsAct.Tables[0].Rows[0]["Mandatory"].ToString();
                    ddlType.SelectedValue = dsAct.Tables[0].Rows[0]["Type"].ToString();
                    ddlControl.SelectedValue = dsAct.Tables[0].Rows[0]["Control_Id"].ToString();
                    
                    if (ddlControl.SelectedValue == "1" || ddlControl.SelectedValue == "2" || ddlControl.SelectedValue == "3")
                    {

                        txtMax.CssClass = "visible";
                        lblMax.CssClass = "visible";
                        chkCal.CssClass = "none";
                        lblsingle.CssClass = "none";
                        lbldoll.CssClass = "none";
                        ddltable.Attributes.Add("style", "display:none");
                        lbltab.CssClass = "none";
                        ddltab.Attributes.Add("style", "display:none");
                        txtMax.Text = dsAct.Tables[0].Rows[0]["Control_Para"].ToString();
                    }
                    else if (ddlControl.SelectedValue == "4" || ddlControl.SelectedValue == "5")
                    {
                        chkCal.CssClass = "visible";
                        txtMax.CssClass = "none";
                        lblMax.CssClass = "none";
                        lblsingle.CssClass = "none";
                        ddltable.Attributes.Add("style", "display:none");
                        lbldoll.CssClass = "none";
                        lbltab.CssClass = "none";
                        ddltab.Attributes.Add("style", "display:none");
                    }
                  
                    else if (ddlControl.SelectedValue == "6" || ddlControl.SelectedValue == "7")
                    {
                        lblsingle.CssClass = "visible";
                        chkCal.CssClass = "none";
                        txtMax.CssClass = "none";
                        lblMax.CssClass = "none";
                        ddltable.Attributes.Add("style", "display:block");
                        lbldoll.CssClass = "none";
                        lbltab.CssClass = "none";
                        ddltab.Attributes.Add("style", "display:none");
                        string para_Name = dsAct.Tables[0].Rows[0]["Control_Para"].ToString().Trim();
                        if (para_Name == "Mas_Product_Brand")
                        {
                            ddltable.SelectedValue = "1";
                        }
                        else if (para_Name == "Mas_Product_Detail")
                        {
                            ddltable.SelectedValue = "2";
                        }
                        else if (para_Name == "Mas_ListedDr")
                        {
                            ddltable.SelectedValue = "3";
                        }
                        else if (para_Name == "Mas_Chemists")
                        {
                            ddltable.SelectedValue = "4";
                        }
                        else if (para_Name == "Mas_Stockist")
                        {
                            ddltable.SelectedValue = "5";
                        }
                        else if (para_Name == "Mas_Gift")
                        {
                            ddltable.SelectedValue = "6";
                        }
                        else if (para_Name == "mas_subdivision")
                        {
                            ddltable.SelectedValue = "7";
                        }
                        else if (para_Name == "Mas_Doc_SubCategory")
                        {
                            ddltable.SelectedValue = "8";
                        }
                        else if (para_Name == "Mas_UnListedDr")
                        {
                            ddltable.SelectedValue = "9";
                        }
                        else if (para_Name == "Mas_salesforce")
                        {
                            ddltable.SelectedValue = "10";
                        }
                    }
                 
                    else if (ddlControl.SelectedValue == "8" || ddlControl.SelectedValue == "9")
                    {
                        lbldoll.CssClass = "none";
                        chkCal.CssClass = "none";
                        txtMax.CssClass = "none";
                        lblMax.CssClass = "none";
                        lblsingle.CssClass = "none";
                        ddltable.Attributes.Add("style", "display:none");
                        ddltab.Attributes.Add("style", "display:block");
                        lbltab.CssClass = "visible";
                        ddltab.SelectedIndex = ddltab.Items.IndexOf(ddltab.Items.FindByText(dsAct.Tables[0].Rows[0]["Control_Para"].ToString()));
                    }
                    
                    btnSubmit.Text = "Update";
                    hidCreateID.Value = col_sno.ToString();
                    ViewState["hidCreateID"] = hidCreateID.Value;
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
                    cmd.CommandText = "update Coaching_Dynamic_Screen_Creation set Active_Flag=1 where  Creation_Id=@col_sno ";
                    cmd.Connection = con;
                    cmd.Parameters.Add(new SqlParameter("@col_sno", col_sno));
                    con.Open();
                    cmd.ExecuteNonQuery();
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Deactivated Successfully');</script>");
                }
                else if (col_flag == "1")
                {
                    cmd.CommandText = "update Coaching_Dynamic_Screen_Creation set Active_Flag=0 where  Creation_Id=@col_sno ";
                    cmd.Connection = con;
                    cmd.Parameters.Add(new SqlParameter("@col_sno", col_sno));
                    con.Open();
                    cmd.ExecuteNonQuery();
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Reactivated Successfully');</script>");
                }
                FillActivityScreen();
                con.Close();
            }

        }
    }

    private void FillActivityScreen()
    {
        AdminSetup adm = new AdminSetup();
        DataSet dsAct = new DataSet();
        dsAct = adm.getActivity_Coachscreen_ALL(div_code, ddlact.SelectedValue);
        if (dsAct.Tables[0].Rows.Count > 0)
        {
            btnGen.Visible = true;
            btnClear.Visible = true;
            grdActivity.DataSource = dsAct;
            grdActivity.DataBind();
        }
        else
        {
            btnGen.Visible = false;
            btnClear.Visible = false;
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
            Label lblact = (Label)e.Row.FindControl("lblact");

            LinkButton lnkdeact = (LinkButton)e.Row.FindControl("lnkDeactivate");
            LinkButton lnkEdit = (LinkButton)e.Row.FindControl("lnkEdit");
            TextBox txtSlNo = (TextBox)e.Row.FindControl("txtSlNo");

            Label lblfor = (Label)e.Row.FindControl("lblfor");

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
                txtSlNo.Visible = false;
                lnkEdit.Visible = false;
            }

        }
    }
    protected void ddlact_SelectedIndexChanged(object sender, EventArgs e)
    {
        
        hidCreateID.Value = "";
        
        txtMax.Text = "";
       
        ddltable.SelectedIndex = 0;
        txtMax.CssClass = "none";
        lblMax.CssClass = "none";
        chkCal.CssClass = "none";
        lblsingle.CssClass = "none";

        ddltable.Attributes.Add("style", "display:none");

        lbldoll.CssClass = "none";
        ddlorder.SelectedIndex = 0;
        txtCap.Text = "";
        ddlControl.SelectedIndex = -1;
        btnSubmit.Text = "Submit";
        head.InnerText = ddlact.SelectedItem.Text;
        btnGen.Visible = true;
        btnClear.Visible = true;
        FillActivityScreen();
    }

    protected void BtnCreate_Click(object sender, EventArgs e)
    {
        Response.Redirect("Activity_Coaching_Master_Creation.aspx");
    }
    protected void btnCustomized_Click(object sender, EventArgs e)
    {
        Response.Redirect("Activity_CoachTable_Creation.aspx");
    }

    protected void btnGen_Click(object sender, EventArgs e)
    {
        bool isError = false;

        if (btnGen.Text == "Generate - Sl No")
        {
            int i = 1;
            int iVal = 1;
            string sVal = string.Empty;
            sVal = ",";

            foreach (GridViewRow gridRow in grdActivity.Rows)
            {
                TextBox txtSNo = (TextBox)gridRow.Cells[1].FindControl("txtSlNo");
                LinkButton lnkdeact = (LinkButton)gridRow.Cells[1].FindControl("lnkDeactivate");
                if (txtSNo.Text.Length > 0)
                {
                    if (lnkdeact.Text != "Reactivate")
                    {
                        if (grdActivity.Rows.Count >= Convert.ToInt16(txtSNo.Text.Trim()))
                        {
                            sVal = sVal + txtSNo.Text + ',';
                        }
                        else
                        {
                            isError = true;
                            break;
                        }
                    }
                }
                i++;
            }
            if (isError == false)
            {

                if (sVal == "")
                {
                    foreach (GridViewRow gridRow in grdActivity.Rows)
                    {
                        Label lblSNo = (Label)gridRow.Cells[1].FindControl("lblSNo");
                        TextBox txtSNo = (TextBox)gridRow.Cells[1].FindControl("txtSlNo");
                        LinkButton lnkdeact = (LinkButton)gridRow.Cells[1].FindControl("lnkDeactivate");
                        if (lnkdeact.Text != "Reactivate")
                        {
                            txtSNo.Text = lblSNo.Text;
                        }
                    }
                }
                else
                {
                    iVal = 1;

                    foreach (GridViewRow gridRow in grdActivity.Rows)
                    {

                        TextBox txtSNo = (TextBox)gridRow.Cells[1].FindControl("txtSlNo");
                        LinkButton lnkdeact = (LinkButton)gridRow.Cells[1].FindControl("lnkDeactivate");
                        if (txtSNo.Text.Length <= 0)
                        {
                            if (lnkdeact.Text != "Reactivate")
                            {
                                for (iVal = 1; iVal <= i; iVal++)
                                {
                                    string schk = ',' + iVal.ToString() + ',';
                                    if (sVal.IndexOf(schk) != -1)
                                    {
                                        //Do Nothing
                                    }
                                    else
                                    {
                                        sVal = sVal + iVal.ToString() + ',';
                                        break;
                                    }
                                }

                                txtSNo.Text = iVal.ToString();
                            }
                        }

                    }
                }
                btnGen.Focus();
                btnGen.Text = "Save";
            }
            else if (isError == true)
            {
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Enter Valid Number');</script>");
            }
        }
        else
        {

            // Save
            foreach (GridViewRow gridRow in grdActivity.Rows)
            {
                TextBox txtSNo = (TextBox)gridRow.Cells[1].FindControl("txtSlNo");
                //   txtSlNo = txtSNo.Text;
                Label lblCreate = (Label)gridRow.Cells[0].FindControl("lblCreate");

                // Update Division
                AdminSetup dv = new AdminSetup();
                int iReturn = dv.Update_CoachSno(lblCreate.Text.Trim(), txtSNo.Text.Trim());
                if (iReturn > 0)
                {
                    // menu1.Status = "Sl No Updated Successfully ";
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Sl No Updated Successfully');</script>");
                    FillActivityScreen();
                }
                else if (iReturn == -2)
                {
                    //menu1.Status = "SlNo could not be updated!!";
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('SlNo could not be updated');</script>");
                }
            }

        }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        btnGen.Text = "Generate - Sl No";
        foreach (GridViewRow gridRow in grdActivity.Rows)
        {
            TextBox txtSNo = (TextBox)gridRow.Cells[1].FindControl("txtSlNo");
            txtSNo.Text = "";
        }
    }
}