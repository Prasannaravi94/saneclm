using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using Bus_EReport;
using DBase_EReport;

public partial class MasterFiles_Options_LeavePolicy_Setup : System.Web.UI.Page
{
    #region "Declaration"
    DataSet dsAdminSetup = null;
    DataSet dsLeave = null;
    string div_code = string.Empty;
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();

        if (!Page.IsPostBack)
        {
            Session["click"] = null;
            //menu1.Title = this.Page.Title;
            //menu1.FindControl("btnBack").Visible = false;
            FillLeavetype();
        }

    }

    private void FillLeavetype()
    {
        LeaveSetup adm = new LeaveSetup();
        dsAdminSetup = adm.FillLeave_Type(div_code);
        if (dsAdminSetup.Tables[0].Rows.Count > 0)
        {
            ddlLeaveType.DataTextField = "Leave_SName";
            ddlLeaveType.DataValueField = "Leave_code";
            ddlLeaveType.DataSource = dsAdminSetup;
            ddlLeaveType.DataBind();
        }
    }


    protected void btnGo_Click(object sender, EventArgs e)
    {
        //if (ddlLeaveType.SelectedItem.Value == "0")
        //{
        //    Pnltable.Visible = false;
        //    btnSubmit.Visible = false;
        //    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>createCustomAlert('Select Leave Type');</script>");

        //}
        if (ddlLeaveType.SelectedItem.Value == "0")
        {
            Pnltable.Visible = false;
            btnSubmit.Visible = false;
            Panel1.Visible = true;
            FillLeaveSerialNo();
            LeaveSetup dv = new LeaveSetup();
            DataSet dsCommom = dv.getLeave_Dynamic(div_code, "0");
            if (dsCommom.Tables[0].Rows.Count > 0)
            {
                if (dsCommom.Tables[0].Rows[0]["Leave_Sequencial_Deduction"].ToString() == "Y")
                {
                    rdodeduction.SelectedValue = "Y";
                }
                else
                {
                    rdodeduction.SelectedValue = "N";
                }
                if (dsCommom.Tables[0].Rows[0]["Calender_Year"].ToString() == "H")
                {
                    rdoCalenderYear.SelectedValue = "H";
                }
                else
                {
                    rdoCalenderYear.SelectedValue = "F";
                }

            }
        }
        else
        {
            Panel1.Visible = false;
            Pnltable.Visible = true;
            btnSubmit.Visible = true;
            Label7.Text = ddlLeaveType.SelectedItem.Text + " combination should not allowed";

            LeaveSetup adm = new LeaveSetup();
            dsAdminSetup = adm.FillLeave_Type(div_code);
            dsAdminSetup.Tables[0].Rows.RemoveAt(0);
            dsAdminSetup.AcceptChanges();

            if (dsAdminSetup.Tables[0].Rows.Count > 0)
            {

                for (int i = 0; i < dsAdminSetup.Tables[0].Rows.Count; i++)
                {
                    if (dsAdminSetup.Tables[0].Rows[i]["Leave_code"].ToString() == ddlLeaveType.SelectedValue)
                    {
                        dsAdminSetup.Tables[0].Rows.RemoveAt(i);
                        dsAdminSetup.AcceptChanges();
                    }
                }
                chkboxLeave.DataTextField = "Leave_SName";
                chkboxLeave.DataValueField = "Leave_code";
                chkboxLeave.DataSource = dsAdminSetup;
                chkboxLeave.DataBind();
            }



            LeaveSetup dv = new LeaveSetup();
            dsLeave = dv.getLeave_Dynamic(div_code, ddlLeaveType.SelectedItem.Value);
            if (dsLeave.Tables[0].Rows.Count > 0)
            {
                txtMaxContdays.Text = dsLeave.Tables[0].Rows[0]["Max_Continuous_Days"].ToString();
                txtMaxdaysMonth.Text = dsLeave.Tables[0].Rows[0]["Max_Days_Per_Month"].ToString();
                txtMinDays.Text = dsLeave.Tables[0].Rows[0]["No_of_Min_Days"].ToString();
                if (dsLeave.Tables[0].Rows[0]["Holiday_Sunday_Inbetween"].ToString() == "1")
                {
                    rdoHSInbetween.SelectedValue = "1";
                    rdoStartHoliday.Enabled = true;
                    rdoEndHoliday.Enabled = true;
                    rdoStartSunday.Enabled = true;
                    rdoEndSunday.Enabled = true;
                }
                else
                {
                    rdoHSInbetween.SelectedValue = "0";
                    rdoStartHoliday.Enabled = false;
                    rdoEndHoliday.Enabled = false;
                    rdoStartSunday.Enabled = false;
                    rdoEndSunday.Enabled = false;
                }
                if (dsLeave.Tables[0].Rows[0]["Start_On_Holiday"].ToString() == "1")
                {
                    rdoStartHoliday.SelectedValue = "1";
                }
                else
                {
                    rdoStartHoliday.SelectedValue = "0";
                }
                if (dsLeave.Tables[0].Rows[0]["End_On_Holiday"].ToString() == "1")
                {
                    rdoEndHoliday.SelectedValue = "1";
                }
                else
                {
                    rdoEndHoliday.SelectedValue = "0";
                }
                if (dsLeave.Tables[0].Rows[0]["Start_On_Sunday"].ToString() == "1")
                {
                    rdoStartSunday.SelectedValue = "1";
                }
                else
                {
                    rdoStartSunday.SelectedValue = "0";
                }
                if (dsLeave.Tables[0].Rows[0]["End_On_Sunday"].ToString() == "1")
                {
                    rdoEndSunday.SelectedValue = "1";
                }
                else
                {
                    rdoEndSunday.SelectedValue = "0";
                }
                if (dsLeave.Tables[0].Rows[0]["Leave_Exclude_Weekoff_Continuity"].ToString() == "1")
                {
                    rdoLeaveExConti.SelectedValue = "1";
                }
                else
                {
                    rdoLeaveExConti.SelectedValue = "0";
                }
                if (dsLeave.Tables[0].Rows[0]["National_Holiday_Inbetween"].ToString() == "1")
                {
                    rdoNationalHoliday.SelectedValue = "1";
                }
                else
                {
                    rdoNationalHoliday.SelectedValue = "0";
                }

                string str = dsLeave.Tables[0].Rows[0]["Leave_Code_Exclude"].ToString();
                string[] strLeave;
                strLeave = str.Split(',');
                foreach (string st in strLeave)
                {
                    for (int iIndex = 0; iIndex < chkboxLeave.Items.Count; iIndex++)
                    {
                        if (st == chkboxLeave.Items[iIndex].Value)
                        {
                            chkboxLeave.Items[iIndex].Selected = true;
                        }
                    }
                }
         
            txtTakenBefore.Text = dsLeave.Tables[0].Rows[0]["Leave_Taken_Before"].ToString();
            txtAttachment.Text = dsLeave.Tables[0].Rows[0]["Max_Days_Attachment"].ToString();
        }
            else
            {
                txtMaxContdays.Text = "";
                txtMaxdaysMonth.Text = "";
                txtMinDays.Text = "";
                txtTakenBefore.Text = "";
                txtAttachment.Text = "";
            }


        }
    }

    protected void ddlLeaveType_SelectedIndexChanged(object sender, EventArgs e)
    {
        Pnltable.Visible = false;
        btnSubmit.Visible = false;
        Panel1.Visible = false;
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string sChkLeave = string.Empty;
        for (int i = 0; i < chkboxLeave.Items.Count; i++)
        {
            if (chkboxLeave.Items[i].Selected)
            {
                sChkLeave = sChkLeave + chkboxLeave.Items[i].Value + ",";
            }
        }

        if (txtMaxContdays.Text == "")
        {
            txtMaxContdays.Text = "0";
        }
        if (txtMaxdaysMonth.Text == "")
        {
            txtMaxdaysMonth.Text = "0";
        }
        if (txtMinDays.Text == "")
        {
            txtMinDays.Text = "0";
        }
        if (txtTakenBefore.Text == "")
        {
            txtTakenBefore.Text = "0";
        }
        if (txtAttachment.Text == "")
        {
            txtAttachment.Text = "0";
        }

        LeaveSetup dv = new LeaveSetup();
        int iReturn = dv.Leave_Dynamic_Entry(div_code, ddlLeaveType.SelectedItem.Value, txtMaxContdays.Text.ToString(), txtMaxdaysMonth.Text.ToString(), txtMinDays.Text.ToString(),Convert.ToInt16( rdoHSInbetween.SelectedValue.ToString()), Convert.ToInt16(rdoStartHoliday.SelectedValue.ToString()), Convert.ToInt16(rdoEndHoliday.SelectedValue.ToString()), Convert.ToInt16(rdoStartSunday.SelectedValue.ToString()), Convert.ToInt16(rdoEndSunday.SelectedValue.ToString()), sChkLeave, txtTakenBefore.Text.ToString(), txtAttachment.Text.ToString(), Convert.ToInt16(rdoLeaveExConti.SelectedValue.ToString()), Convert.ToInt16(rdoNationalHoliday.SelectedValue.ToString()));
        if (iReturn > 0)
        {
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>createCustomAlert('Saved Successfully');</script>");
        }
    }

    protected void rdoHSInbetween_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rdoHSInbetween.SelectedValue == "0")
        {
            rdoStartHoliday.SelectedValue = "0";
            rdoEndHoliday.SelectedValue = "0";
            rdoStartSunday.SelectedValue = "0";
            rdoEndSunday.SelectedValue = "0";
            rdoStartHoliday.Enabled = false;
            rdoEndHoliday.Enabled = false;
            rdoStartSunday.Enabled = false;
            rdoEndSunday.Enabled = false;
        }
        else
        {
            rdoStartHoliday.Enabled = true;
            rdoEndHoliday.Enabled = true;
            rdoStartSunday.Enabled = true;
            rdoEndSunday.Enabled = true;
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {

        bool valid = true;
        LeaveSetup dv = new LeaveSetup();
        int Return = dv.Delete_Record(div_code);
        int ReturnValue = dv.Leave_Dynamic_Entry_For_Common(div_code, ddlLeaveType.SelectedItem.Value, rdodeduction.Text.ToString(), rdoCalenderYear.Text.ToString());
        if (ReturnValue > 0)
        {
            //Do Nothing
        }
        else
        {
            valid = false;
        }


        foreach (GridViewRow gridRow in grdLeave.Rows)
        {
            TextBox txtSNo = (TextBox)gridRow.Cells[2].FindControl("txtSlNo");
            Label Leave_Code = (Label)gridRow.Cells[1].FindControl("lblLeaveCode");


            int iReturn = dv.Leave_SerialNo_Generate(div_code, txtSNo.Text.ToString(), Leave_Code.Text.ToString());
            if (iReturn > 0)
            {
                //Do Nothing
            }
            else
            {
                valid = false;
                break;
            }
        }
        if (valid == true)
        {
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>createCustomAlert('Saved Successfully');</script>");
        }
        else
        {
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>createCustomAlert('Error Exist!');</script>");
        }
    }
    private void FillLeaveSerialNo()
    {
        LeaveSetup adm = new LeaveSetup();
        dsAdminSetup = adm.FillLeave_WithSerialNo(div_code);
        if (dsAdminSetup.Tables[0].Rows.Count > 0)
        {
            grdLeave.DataSource = dsAdminSetup;
            grdLeave.DataBind();
        }
    }
}

