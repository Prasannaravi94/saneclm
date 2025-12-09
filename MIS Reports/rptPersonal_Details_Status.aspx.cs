using System;
using System.Web.UI.HtmlControls;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Windows;
using System.IO;
using System.Data;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using System.Text;
using Bus_EReport;
using System.Net;
using System.Data.SqlClient;
using DBase_EReport;
public partial class MIS_Reports_rptPersonal_Details_Status : System.Web.UI.Page
{
    string sf_code = string.Empty;
    string sf_name = string.Empty;
    string SName = string.Empty;
    DataSet dsCheck = null;
    string detail = string.Empty;
    string div_code = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {
        sf_code = Request.QueryString["sfcode"];
        sf_name = Request.QueryString["sf_name"];
        SName =Request.QueryString["SName"];
        detail = Request.QueryString["detail"];
        div_code = Session["div_code"].ToString();

        fillinfo();
        lblRegionName.Text = SName;

    }

    private void fillinfo()
    {

        string strQry = string.Empty;
        DB_EReporting db_ER = new DB_EReporting();

        if (detail == "0")
        {

            //strQry = "Select convert(varchar,Sf_Joining_Date,103) Sf_Joining_Date,sf_hq,sf_designation_short_name,sf_emp_id,state,Employee_ID,Trans_slno,Permanent_Addr,Present_Addr,case when SF_DOB='1900-01-01' then '' else convert(varchar,sf_Dob,103) end as SF_DOB ,case when sf_DOW='1900-01-01' then '' else convert(varchar,sf_DOW,103) end as sf_DOW,sf_email, " +
            //         " Mob_No,Residential_No,Emerg_Contact_No,PAN_No,Aadhar_No from salesforce_personal_info where sf_code='" + sf_code + "' and sf_name='" + sf_name.Trim() + "' ";

            strQry = " select convert(varchar,Sf_Joining_Date,103) Sf_Joining_Date,sf_hq,sf_designation_short_name,sf_emp_id,a.sf_code, Permanent_Address Permanent_Addr ," +
                     " address_communication Present_Addr,pan_card_no,aadhar_card_number,case when comm_mob_no!='' then comm_mob_no else sf_mobile end Mob_No ," +
                     " comm_tel_no Residential_No, state ,case when dob='1900-01-01' then '' else convert(varchar,dob,103) end as SF_DOB ," +
                     " case when date_of_wedding='1900-01-01' then '' else convert(varchar,date_of_wedding,103) end as sf_DOW ,sf_email,Nomini_Contact  as Emerg_Contact_No " +
                     " ,Bank_Name,Account_Num ,IFSC_code ,Branch_Name,gender ,Religion,Marital_Status,Blood_group, Mother_Tongue, " +
                     " lang_1,lang_under_1,lang_read_1,lang_write_1,lang_speak_1,lang_2,lang_under_2,lang_read_2,lang_write_2,lang_speak_2,lang_3,lang_under_3,lang_read_3,lang_write_3,lang_speak_3" +
                      "  ,Father_Name,Father_Age ,Father_DOB ,Father_Occupation, Mother_Name , Mother_Age , Mother_DOB , Mother_Occupation,Family_Address_1  " +
                   " , Spouse_Name,spouse_age,Spouse_DOB ,Spouse_occupation ,Child_Name ,Child_Age ,Child_DOB ,Child_Occupation ,Child_2_Name ,Child_2_Age ,Child_2_DOB ,Child_2_Occupation  " +
                   " , bro_Name,Bro_Age,Bro_DOB ,Bro_Occupation ,Bro_2_Name,Bro_2_Age ,Bro_2_DOB ,Bro_2_Occupation ,  Sis_Name,Sis_Age,Sis_DOB ,Sis_Occupation ,Sis_2_Name,Sis_2_Age ,Sis_2_2DOB ,Sis_2_Occupation ,Family_Address_2 " +
                     "  ,X_institude_Name,X_Board_university,X_From_Year,X_To_Year,X_Medium,X_Specialization,X_Mark   " +
                 ",Inter_inst_Name,Inter_Board_university,Inter_From_Year,Inter_To_Year,Inter_Medium,Inter_Specialization,Inter_Mark   " +
                 "  ,Grad_inst_Name,Grad_Board_university,Grad_From_Year,Grad_To_Year,Grad_Medium,Grad_Specialization,Grad_Mark   " +
                 "  ,PG_inst_Name,PG_Board_university,PG_From_Year,PG_To_Year,PG_Medium,PG_Specialization,PG_Mark   " +
                 "  ,Course_Name,Course_University_nme,Course_Duration,Course_Mode,Course_Comp_yr,Academic_achieve,Extra_Curricular " +
                 "  ,Others_inst_Name,Others_Board_university, Others_From_Year,Others_To_Year,Others_Medium,Others_Specialization,Others_Mark   " +
                " ,Work_organ_1,Work_organ_2,Work_organ_3,Wrk_from_yr_1,Wrk_from_yr_2,Wrk_from_yr_3,Wrk_To_yr_1,Wrk_To_yr_2,Wrk_To_yr_3,wrk_Duration_1, " +
                 "wrk_Duration_2,wrk_Duration_3, Full_part_1,Full_part_2,Full_part_3,Designation_1,Designation_2,Designation_3,Reason_for_leaving_1, " +
                    "Reason_for_leaving_2,Reason_for_leaving_3,last_drawn_salary_1,last_drawn_salary_2,last_drawn_salary_3 , Nomini_Name,Nomini_Address,Nomini_Relation,Nomini_Contact" +
                   " from mas_salesforce a, Trans_Personal_Data_Head b,Trans_Personal_Family_detail c ,Trans_Personal_Education_Detail d ,Trans_Personal_Working_detail e where b.division_code='" + Session["div_code"].ToString()+"' and a.sf_code='" + sf_code + "' and a.sf_code=b.sf_code and b.sl_no=c.sl_no and b.sl_no=d.sl_no and b.sl_no=e.sl_no";

            dsCheck = db_ER.Exec_DataSet(strQry);

            if (dsCheck.Tables[0].Rows.Count > 0)
            {
                txtEmpl_name.Text = sf_name;
                txtDOJ.Text = dsCheck.Tables[0].Rows[0]["Sf_Joining_Date"].ToString();
                txtHq.Text = dsCheck.Tables[0].Rows[0]["sf_hq"].ToString();
                txtdesig.Text = dsCheck.Tables[0].Rows[0]["sf_designation_short_name"].ToString();
                txtemp_code.Text = dsCheck.Tables[0].Rows[0]["sf_emp_id"].ToString();
                txtstate.Text = dsCheck.Tables[0].Rows[0]["state"].ToString();
                txtperm_addr.Text = dsCheck.Tables[0].Rows[0]["Permanent_Addr"].ToString();
                txtpres_addr.Text = dsCheck.Tables[0].Rows[0]["Present_Addr"].ToString();
                txtDOB.Text = dsCheck.Tables[0].Rows[0]["sf_DOB"].ToString();
                // txtDOW.Text = dsCheck.Tables[0].Rows[0]["sf_DOW"].ToString();
                txtemail.Text = dsCheck.Tables[0].Rows[0]["sf_email"].ToString();
                txtmob_no.Text = dsCheck.Tables[0].Rows[0]["Mob_No"].ToString();
                txtResi_No.Text = dsCheck.Tables[0].Rows[0]["Residential_No"].ToString();
                txtemerg_contact.Text = dsCheck.Tables[0].Rows[0]["Emerg_Contact_No"].ToString();
                //////////////////////////////////////
                txtpanno.Text = dsCheck.Tables[0].Rows[0]["PAN_card_No"].ToString();
                txtaadharno.Text = dsCheck.Tables[0].Rows[0]["Aadhar_card_Number"].ToString();
                txtbankacno.Text = dsCheck.Tables[0].Rows[0]["Account_Num"].ToString();
                txtbankname.Text = dsCheck.Tables[0].Rows[0]["Bank_Name"].ToString();
                txtifsccode.Text = dsCheck.Tables[0].Rows[0]["IFSC_code"].ToString();
                txtbranchname.Text = dsCheck.Tables[0].Rows[0]["Branch_Name"].ToString();
                txtgender.Text = dsCheck.Tables[0].Rows[0]["Gender"].ToString();
                txtReligion.Text = dsCheck.Tables[0].Rows[0]["Religion"].ToString();
                txtMaritalStatus.Text = dsCheck.Tables[0].Rows[0]["Marital_Status"].ToString();
                txtbloodgroup .Text = dsCheck.Tables[0].Rows[0]["Blood_group"].ToString();

                txtmothertongue.Text = dsCheck.Tables[0].Rows[0]["Mother_Tongue"].ToString();
                string lang1 = string.Empty;
                if (dsCheck.Tables[0].Rows[0]["lang_under_1"].ToString() == "YES")
                    lang1 = "CAN UNDERSTAND";
                if (dsCheck.Tables[0].Rows[0]["lang_read_1"].ToString() == "YES")
                    lang1 = lang1 + " / " + "READ";
                if (dsCheck.Tables[0].Rows[0]["lang_write_1"].ToString() == "YES")
                    lang1 = lang1 + " / " + "WRITE";
                if (dsCheck.Tables[0].Rows[0]["lang_speak_1"].ToString() == "YES")
                    lang1 = lang1 + " / " + "SPEAK";
                string lang2 = string.Empty;
                if (dsCheck.Tables[0].Rows[0]["lang_under_2"].ToString() == "YES")
                    lang2 = "CAN UNDERSTAND";
                if (dsCheck.Tables[0].Rows[0]["lang_read_2"].ToString() == "YES")
                    lang2 = lang2 + " / " + "READ";
                if (dsCheck.Tables[0].Rows[0]["lang_write_2"].ToString() == "YES")
                    lang2 = lang2 + " / " + "WRITE";
                if (dsCheck.Tables[0].Rows[0]["lang_speak_2"].ToString() == "YES")
                    lang2 = lang2 + " / " + "SPEAK";
                string lang3 = string.Empty;
                if (dsCheck.Tables[0].Rows[0]["lang_under_3"].ToString() == "YES")
                    lang3 = "CAN UNDERSTAND";
                if (dsCheck.Tables[0].Rows[0]["lang_read_3"].ToString() == "YES")
                    lang3 = lang3 + " / " + "READ";
                if (dsCheck.Tables[0].Rows[0]["lang_write_3"].ToString() == "YES")
                    lang3 = lang3 + " / " + "WRITE";
                if (dsCheck.Tables[0].Rows[0]["lang_speak_3"].ToString() == "YES")
                    lang3 = lang3 + "/ " + "SPEAK";
                txtLangKnown1.Text = dsCheck.Tables[0].Rows[0]["lang_1"].ToString() + " (" + lang1 + ")";
                txtLangKnown2.Text = dsCheck.Tables[0].Rows[0]["lang_2"].ToString() + " (" + lang2 + ")";
                txtLangKnown3.Text = dsCheck.Tables[0].Rows[0]["lang_3"].ToString() + " (" + lang3 + ")";

                ///////////////
                txtfathersname.Text = dsCheck.Tables[0].Rows[0]["Father_Name"].ToString();
                txtfathersage.Text = dsCheck.Tables[0].Rows[0]["Father_Age"].ToString();
                txtfathersdob.Text = dsCheck.Tables[0].Rows[0]["Father_DOB"].ToString();
                txtfathersoccupation.Text = dsCheck.Tables[0].Rows[0]["Father_Occupation"].ToString();

                txtMothersname.Text = dsCheck.Tables[0].Rows[0]["Mother_Name"].ToString();
                txtmothersage.Text = dsCheck.Tables[0].Rows[0]["Mother_Age"].ToString();
                txtmothersdob.Text = dsCheck.Tables[0].Rows[0]["Mother_DOB"].ToString();
                txtmothersoccu.Text = dsCheck.Tables[0].Rows[0]["Mother_Occupation"].ToString();

                txtSpousename.Text = dsCheck.Tables[0].Rows[0]["Spouse_Name"].ToString();
                txtSpouseage.Text = dsCheck.Tables[0].Rows[0]["spouse_age"].ToString();
                txtSpousedob.Text = dsCheck.Tables[0].Rows[0]["Spouse_DOB"].ToString();
                txtSpouseocc.Text = dsCheck.Tables[0].Rows[0]["Spouse_occupation"].ToString();

                txtchild1name.Text = dsCheck.Tables[0].Rows[0]["Child_Name"].ToString();
                txtchild1age.Text = dsCheck.Tables[0].Rows[0]["Child_Age"].ToString();
                txtchild1dob.Text = dsCheck.Tables[0].Rows[0]["Child_DOB"].ToString();
                txtchild1occu.Text = dsCheck.Tables[0].Rows[0]["Child_Occupation"].ToString();

                txtchild2name.Text = dsCheck.Tables[0].Rows[0]["Child_2_Name"].ToString();
                txtchild2age.Text = dsCheck.Tables[0].Rows[0]["Child_2_Age"].ToString();
                txtchild2dob.Text = dsCheck.Tables[0].Rows[0]["Child_2_DOB"].ToString();
                txtchild2occu.Text = dsCheck.Tables[0].Rows[0]["Child_2_Occupation"].ToString();
                //  ,, , ,, , ,
                txtbroname1.Text = dsCheck.Tables[0].Rows[0]["bro_Name"].ToString();
                txtbroage1.Text = dsCheck.Tables[0].Rows[0]["Bro_Age"].ToString();
                txtbrodob1.Text = dsCheck.Tables[0].Rows[0]["Bro_DOB"].ToString();
                txtbrooccu1.Text = dsCheck.Tables[0].Rows[0]["Bro_Occupation"].ToString();

                txtbro2name.Text = dsCheck.Tables[0].Rows[0]["Bro_2_Name"].ToString();
                txtbro2age.Text = dsCheck.Tables[0].Rows[0]["Bro_2_Age"].ToString();
                txtbro2dob.Text = dsCheck.Tables[0].Rows[0]["Bro_2_DOB"].ToString();
                txtbro2occu.Text = dsCheck.Tables[0].Rows[0]["Bro_2_Occupation"].ToString();

                txtsys1name.Text = dsCheck.Tables[0].Rows[0]["Sis_Name"].ToString();
                txtsys1age.Text = dsCheck.Tables[0].Rows[0]["Sis_Age"].ToString();
                txtsys1dob.Text = dsCheck.Tables[0].Rows[0]["Sis_DOB"].ToString();
                txtsys1occu.Text = dsCheck.Tables[0].Rows[0]["Sis_Occupation"].ToString();

                txtsys2name.Text = dsCheck.Tables[0].Rows[0]["Sis_2_Name"].ToString();
                txtsys2age.Text = dsCheck.Tables[0].Rows[0]["Sis_2_Age"].ToString();
                txtsys2dob.Text = dsCheck.Tables[0].Rows[0]["Sis_2_2DOB"].ToString();
                txtsys2occu.Text = dsCheck.Tables[0].Rows[0]["Sis_2_Occupation"].ToString();
                txtfathersaddress.Text = dsCheck.Tables[0].Rows[0]["Family_Address_1"].ToString();
              txtaddressbro2 .Text = dsCheck.Tables[0].Rows[0]["Family_Address_2"].ToString();

                ///////////////////                
                txtinstitution.Text = dsCheck.Tables[0].Rows[0]["X_institude_Name"].ToString();
                txtboard.Text = dsCheck.Tables[0].Rows[0]["X_Board_university"].ToString();
                txtyratndFrom.Text = dsCheck.Tables[0].Rows[0]["X_From_Year"].ToString();
                txtyratndto.Text = dsCheck.Tables[0].Rows[0]["X_To_Year"].ToString();
                txtmedium.Text = dsCheck.Tables[0].Rows[0]["X_Medium"].ToString();
                txtareaofspecial.Text = dsCheck.Tables[0].Rows[0]["X_Specialization"].ToString();
                txtmarks.Text = dsCheck.Tables[0].Rows[0]["X_Mark"].ToString();

                txtinterinsti.Text = dsCheck.Tables[0].Rows[0]["Inter_inst_Name"].ToString();
                txtinterboard.Text = dsCheck.Tables[0].Rows[0]["Inter_Board_university"].ToString();
                txtinterfrom.Text = dsCheck.Tables[0].Rows[0]["Inter_From_Year"].ToString();
                txtinterto.Text = dsCheck.Tables[0].Rows[0]["Inter_To_Year"].ToString();
                txtintermedium.Text = dsCheck.Tables[0].Rows[0]["Inter_Medium"].ToString();
                txtinterspecial.Text = dsCheck.Tables[0].Rows[0]["Inter_Specialization"].ToString();
                txtintermarks.Text = dsCheck.Tables[0].Rows[0]["Inter_Mark"].ToString();

                txtgradinstitution.Text = dsCheck.Tables[0].Rows[0]["Grad_inst_Name"].ToString();
                txtgradboard.Text = dsCheck.Tables[0].Rows[0]["Grad_Board_university"].ToString();
                txtgradyratndFrom.Text = dsCheck.Tables[0].Rows[0]["Grad_From_Year"].ToString();
                txtgradyratndto.Text = dsCheck.Tables[0].Rows[0]["Grad_To_Year"].ToString();
                txtgradmedium.Text = dsCheck.Tables[0].Rows[0]["Grad_Medium"].ToString();
                txtgradareaofspecial.Text = dsCheck.Tables[0].Rows[0]["Grad_Specialization"].ToString();
                txtgradmarks.Text = dsCheck.Tables[0].Rows[0]["Grad_Mark"].ToString();

                txtpostgrinsti.Text = dsCheck.Tables[0].Rows[0]["PG_inst_Name"].ToString();
                txtpostgrboard.Text = dsCheck.Tables[0].Rows[0]["PG_Board_university"].ToString();
                txtpostgrrfrom.Text = dsCheck.Tables[0].Rows[0]["PG_From_Year"].ToString();
                txtpostgrto.Text = dsCheck.Tables[0].Rows[0]["PG_To_Year"].ToString();
                txtpostgrmedium.Text = dsCheck.Tables[0].Rows[0]["PG_Medium"].ToString();
                txtpostgrspecial.Text = dsCheck.Tables[0].Rows[0]["Grad_Specialization"].ToString();
                txtpostgrmarks.Text = dsCheck.Tables[0].Rows[0]["PG_Mark"].ToString();

                txtotherinstiname.Text = dsCheck.Tables[0].Rows[0]["Others_inst_Name"].ToString();
                txtotherboard.Text = dsCheck.Tables[0].Rows[0]["Others_Board_university"].ToString();
                txtotheryratndfrom.Text = dsCheck.Tables[0].Rows[0]["Others_From_Year"].ToString();
                txtotheryratndto.Text = dsCheck.Tables[0].Rows[0]["Others_To_Year"].ToString();
                txtothermedium.Text = dsCheck.Tables[0].Rows[0]["Others_Medium"].ToString();
                txtotherspecial.Text = dsCheck.Tables[0].Rows[0]["Others_Specialization"].ToString();
                txtothermarks.Text = dsCheck.Tables[0].Rows[0]["Others_Mark"].ToString();

                txtorg.Text = dsCheck.Tables[0].Rows[0]["Work_organ_1"].ToString();
                txtprdfrom.Text = dsCheck.Tables[0].Rows[0]["Wrk_from_yr_1"].ToString();
                txtprdto.Text = dsCheck.Tables[0].Rows[0]["Wrk_To_yr_1"].ToString();
                txtprdDuration.Text = dsCheck.Tables[0].Rows[0]["wrk_Duration_1"].ToString();
                txtfullpartcontract.Text = dsCheck.Tables[0].Rows[0]["Full_part_1"].ToString();
                txtdesg.Text = dsCheck.Tables[0].Rows[0]["Designation_1"].ToString();
                txtreasonforleaving.Text = dsCheck.Tables[0].Rows[0]["Reason_for_leaving_1"].ToString();
                txtlastdrownsal.Text = dsCheck.Tables[0].Rows[0]["last_drawn_salary_1"].ToString();

                txtorg2.Text = dsCheck.Tables[0].Rows[0]["Work_organ_2"].ToString();
                txtperiod2from.Text = dsCheck.Tables[0].Rows[0]["Wrk_from_yr_2"].ToString();
                txtperiod2to.Text = dsCheck.Tables[0].Rows[0]["Wrk_To_yr_2"].ToString();
                txtperiod2duration.Text = dsCheck.Tables[0].Rows[0]["wrk_Duration_2"].ToString();
                txtfullpartcontract2.Text = dsCheck.Tables[0].Rows[0]["Full_part_2"].ToString();
                txtdesg2.Text = dsCheck.Tables[0].Rows[0]["Designation_2"].ToString();
                txtreasonforlvng2.Text = dsCheck.Tables[0].Rows[0]["Reason_for_leaving_2"].ToString();
                txtlastdrawnsal2.Text = dsCheck.Tables[0].Rows[0]["last_drawn_salary_2"].ToString();


                txtorg3.Text = dsCheck.Tables[0].Rows[0]["Work_organ_3"].ToString();
                txtperiodfrom3.Text = dsCheck.Tables[0].Rows[0]["Wrk_from_yr_3"].ToString();
                txtperiodto3.Text = dsCheck.Tables[0].Rows[0]["Wrk_To_yr_3"].ToString();
                txtperiodduration3.Text = dsCheck.Tables[0].Rows[0]["wrk_Duration_3"].ToString();
                txtfullpartcontract3.Text = dsCheck.Tables[0].Rows[0]["Full_part_3"].ToString();
                txtdesig3.Text = dsCheck.Tables[0].Rows[0]["Designation_3"].ToString();
                txtreasonforleaving3.Text = dsCheck.Tables[0].Rows[0]["Reason_for_leaving_3"].ToString();
                txtlastdrawnsal3.Text = dsCheck.Tables[0].Rows[0]["last_drawn_salary_3"].ToString();

                txtnomineename.Text = dsCheck.Tables[0].Rows[0]["Nomini_Name"].ToString();
                txtnomineeadress.Text = dsCheck.Tables[0].Rows[0]["Nomini_Address"].ToString();
                txtnomineeRelationship.Text = dsCheck.Tables[0].Rows[0]["Nomini_Relation"].ToString();
                txtnomineecontactno.Text = dsCheck.Tables[0].Rows[0]["Nomini_Contact"].ToString();


                txtextracurricularactivities.Text = dsCheck.Tables[0].Rows[0]["Extra_Curricular"].ToString();
                txtacademicachivements.Text = dsCheck.Tables[0].Rows[0]["Academic_achieve"].ToString();
                txtexpyrofcompletion.Text = dsCheck.Tables[0].Rows[0]["Course_Comp_yr"].ToString();
                txtmodeofcourse.Text = dsCheck.Tables[0].Rows[0]["Course_Mode"].ToString();
                txtduration.Text = dsCheck.Tables[0].Rows[0]["Course_Duration"].ToString();
                txtcourseuniversity.Text = dsCheck.Tables[0].Rows[0]["Course_University_nme"].ToString();
                txtcoursename.Text = dsCheck.Tables[0].Rows[0]["Course_Name"].ToString();

                // ViewState["Trans_slno"] = dsCheck.Tables[0].Rows[0]["Trans_slno"].ToString();
            }
            else
            {
                pnl2.Visible = false;
                lblnorecord.Visible = true;
                lblnorecord.Text = " No Personal Detail for" + " <span style=color:blue>" + sf_name + "</span>";


            }
        }

        else
        {
            pnl2.Visible = false;
            strQry = "EXEC Persal_detl_Status '" + div_code + "','" + sf_code + "'";
            dsCheck = db_ER.Exec_DataSet(strQry);

            if (dsCheck.Tables[0].Rows.Count > 0)
            {
                grdPersonal.Visible = true;
                grdPersonal.DataSource = dsCheck;
                grdPersonal.DataBind();
            }
            else
            {
                grdPersonal.DataSource = dsCheck;
                grdPersonal.DataBind();
            }
            FillgridColor();
        }
    }
    private void FillgridColor()
    {

        foreach (GridViewRow grid_row in grdPersonal.Rows)
        {

            Label lblBackColor = (Label)grid_row.FindControl("lblBackColor");
            string bcolor = "#" + lblBackColor.Text;
            //grid_row.BackColor = System.Drawing.Color.FromName(bcolor);
            grid_row.ForeColor = System.Drawing.Color.FromName(bcolor);


        }
    }


    protected void btnPrint_Click(object sender, EventArgs e)
    {
        Session["ctrl"] = pnl;
        Control ctrl = (Control)Session["ctrl"];
        PrintWebControl(ctrl);
    }
    public static void PrintWebControl(Control ControlToPrint)
    {
        StringWriter stringWrite = new StringWriter();
        System.Web.UI.HtmlTextWriter htmlWrite = new System.Web.UI.HtmlTextWriter(stringWrite);
        if (ControlToPrint is WebControl)
        {
            Unit w = new Unit(100, UnitType.Percentage);
            ((WebControl)ControlToPrint).Width = w;
        }
        Page pg = new Page();
        pg.EnableEventValidation = false;
        HtmlForm frm = new HtmlForm();
        pg.Controls.Add(frm);
        frm.Attributes.Add("runat", "server");
        frm.Controls.Add(ControlToPrint);
        pg.DesignerInitialize();
        pg.RenderControl(htmlWrite);
        string strHTML = stringWrite.ToString();
        HttpContext.Current.Response.Clear();
        HttpContext.Current.Response.Write(strHTML);
        HttpContext.Current.Response.Write("<script>window.print();</script>");
        HttpContext.Current.Response.End();

    }


    protected void btnClose_Click(object sender, EventArgs e)
    {

    }
}