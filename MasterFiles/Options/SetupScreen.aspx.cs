using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Drawing.Imaging;
public partial class MasterFiles_Options_SetupScreen : System.Web.UI.Page
{

    DataSet dsSalesForce = null;
    string div_code = string.Empty;
    DataSet dsDivision = null;
    DataSet dsState = null;
    string sState = string.Empty;

    string[] statecd;
    string state_cd = string.Empty;

    int iDoctorAdd = 1;
    int iDoctorEdit = 1;
    int iDoctorDeAct = 1;
    int iDoctorView = 1;

    int iDoctorName = 1;

    int iLDAddagndeact = 1;

    int iNewDoctorAdd = 1;
    int iNewDoctorEdit = 1;
    int iNewDoctorDeAct = 1;
    int iNewDoctorView = 1;

    int iChemAdd = 1;
    int iChemEdit = 1;
    int iChemDeAct = 1;
    int iChemView = 1;

    int iTerrAdd = 1;
    int iTerrEdit = 1;    
    int iTerrDeAct = 1;
    int iTerrView = 1;

    int iClassAdd = 1;
    int iClassEdit = 1;
    int iClassDeAct = 1;
    int iClassView = 1;

    int iDoctorReAct = 1;
    int iNewDoctorReAct = 1;
    int iChemReAct = 1;
    int iClassReAct = 1;
    int iTerrReact = 1;

    int ichkCcuAdd = 1;
    int ichkCcuEdit = 1;
    int ichkCcuDeAct = 1;
    int ichkCcuView = 1;
    int ichkCcuReAct = 1;

    int ichkOncoAdd = 1;
    int ichkOncoEdit = 1;
    int ichkOncoDeAct = 1;
    int ichkOncoView = 1;
    int ichkOncoReAct = 1;

    int ichkPilesAdd = 1;
    int ichkPilesEdit = 1;
    int ichkPilesDeAct = 1;
    int ichkPilesView = 1;
    int ichkPilesReAct = 1;


    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        btnGo.Focus();
        if (!Page.IsPostBack)
        {
            FillManagers();
            FillColor();

            menu1.Title = this.Page.Title;
            //menu1.FindControl("btnBack").Visible = false;
        }
        FillColor();
        hHeading.InnerText = Page.Title;
    }

    private void FillColor()
    {
        int j = 0;


        foreach (ListItem ColorItems in ddlSF.Items)
        {
            //ddlFieldForce.Items[j].Selected = true;
            string bcolor = "#" + ColorItems.Text;
            ddlFieldForce.Items[j].Attributes.Add("style", "background-color:" + bcolor);
         
            j = j + 1;

        }
    }

  

    private void FillManagers()
    {
        SalesForce sf = new SalesForce();

        dsSalesForce = sf.UserList_Hierarchy(div_code, "admin");
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();

            ddlSF.DataTextField = "des_color";
            ddlSF.DataValueField = "sf_code";
            ddlSF.DataSource = dsSalesForce;
            ddlSF.DataBind();

        }
    }

  

    private void FillSalesForce()
    {
        AdminSetup adm = new AdminSetup();
        dsSalesForce = adm.getMR_MGR_New(ddlFieldForce.SelectedValue.ToString(), div_code);
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            btnSubmit.Visible = true;
            btnClear.Visible = true;
            grdSalesForce.Visible = true;
            grdSalesForce.DataSource = dsSalesForce;
            grdSalesForce.DataBind();
        }
        else
        {
            btnSubmit.Visible = false;
            btnClear.Visible = false;
            grdSalesForce.Visible = true;
            grdSalesForce.DataSource = null;
            grdSalesForce.DataBind();
         

        }
    }

    protected void ddlFFType_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillManagers();
        FillColor();
    }

    protected void grdSalesForce_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblsf_code = (Label)e.Row.FindControl("lblsf_code");
            CheckBox chkDoctorAdd = (CheckBox)e.Row.FindControl("chkDoctorAdd");
            CheckBox chkDoctorEdit = (CheckBox)e.Row.FindControl("chkDoctorEdit");            
            CheckBox chkDoctorDeAct = (CheckBox)e.Row.FindControl("chkDoctorDeAct");
            CheckBox chkDoctorView = (CheckBox)e.Row.FindControl("chkDoctorView");
            CheckBox chkDoctorName = (CheckBox)e.Row.FindControl("chkDoctorName");

            CheckBox chkLDAddagndeact = (CheckBox)e.Row.FindControl("chkLDAddagndeact");

            CheckBox chkNewDoctorAdd = (CheckBox)e.Row.FindControl("chkNewDoctorAdd");
            CheckBox chkNewDoctorEdit = (CheckBox)e.Row.FindControl("chkNewDoctorEdit");
            CheckBox chkNewDoctorDeAct = (CheckBox)e.Row.FindControl("chkNewDoctorDeAct");
            CheckBox chkNewDoctorView = (CheckBox)e.Row.FindControl("chkNewDoctorView");

            CheckBox chkChemAdd = (CheckBox)e.Row.FindControl("chkChemAdd");
            CheckBox chkChemEdit = (CheckBox)e.Row.FindControl("chkChemEdit");
            CheckBox chkChemDeAct = (CheckBox)e.Row.FindControl("chkChemDeAct");
            CheckBox chkChemView = (CheckBox)e.Row.FindControl("chkChemView");

            CheckBox chkTerrAdd = (CheckBox)e.Row.FindControl("chkTerrAdd");
            CheckBox chkTerrEdit = (CheckBox)e.Row.FindControl("chkTerrEdit");            
            CheckBox chkTerrDeAct = (CheckBox)e.Row.FindControl("chkTerrDeAct");
            CheckBox chkTerrView = (CheckBox)e.Row.FindControl("chkTerrView");
            CheckBox chkTerrReact = (CheckBox)e.Row.FindControl("chkTerrReact");

            CheckBox chkClassAdd = (CheckBox)e.Row.FindControl("chkClassAdd");
            CheckBox chkClassEdit = (CheckBox)e.Row.FindControl("chkClassEdit");
            CheckBox chkClassDeAct = (CheckBox)e.Row.FindControl("chkClassDeAct");
            CheckBox chkClassView = (CheckBox)e.Row.FindControl("chkClassView");

            CheckBox chkDoctorReAct=(CheckBox)e.Row.FindControl("chkDoctorReAct");
            CheckBox chkNewDoctorReAct=(CheckBox)e.Row.FindControl("chkNewDoctorReAct");
            CheckBox chkChemReAct = (CheckBox)e.Row.FindControl("chkChemReAct");
            CheckBox chkClassReAct = (CheckBox)e.Row.FindControl("chkClassReAct");

            CheckBox chkCcuAdd = (CheckBox)e.Row.FindControl("chkCcuAdd");
            CheckBox chkCcuEdit = (CheckBox)e.Row.FindControl("chkCcuEdit");
            CheckBox chkCcuDeAct = (CheckBox)e.Row.FindControl("chkCcuDeAct");
            CheckBox chkCcuView = (CheckBox)e.Row.FindControl("chkCcuView");
            CheckBox chkCcuReAct = (CheckBox)e.Row.FindControl("chkCcuReAct");

            CheckBox chkOncoAdd = (CheckBox)e.Row.FindControl("chkOncoAdd");
            CheckBox chkOncoEdit = (CheckBox)e.Row.FindControl("chkOncoEdit");
            CheckBox chkOncoDeAct = (CheckBox)e.Row.FindControl("chkOncoDeAct");
            CheckBox chkOncoView = (CheckBox)e.Row.FindControl("chkOncoView");
            CheckBox chkOncoReAct = (CheckBox)e.Row.FindControl("chkOncoReAct");

            CheckBox chkPilesAdd = (CheckBox)e.Row.FindControl("chkPilesAdd");
            CheckBox chkPilesEdit = (CheckBox)e.Row.FindControl("chkPilesEdit");
            CheckBox chkPilesDeAct = (CheckBox)e.Row.FindControl("chkPilesDeAct");
            CheckBox chkPilesView = (CheckBox)e.Row.FindControl("chkPilesView");
            CheckBox chkPilesReAct = (CheckBox)e.Row.FindControl("chkPilesReAct");

            AdminSetup adm = new AdminSetup();
            dsSalesForce = adm.Get_Admin_FieldForce_Setup_New(lblsf_code.Text,div_code);
            if (dsSalesForce.Tables[0].Rows.Count > 0)
            {
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(2).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(2).ToString() != null)
                {
                    iDoctorAdd = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(2).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(3).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(3).ToString() != null)
                {
                    iDoctorEdit = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(3).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(4).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(4).ToString() != null)
                {
                    iDoctorDeAct = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(4).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(5).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(5).ToString() != null)
                {
                    iDoctorView = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(5).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(26).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(26).ToString() != null)
                {
                    iDoctorName = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(26).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(43).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(43).ToString() != null)
                {
                    iLDAddagndeact = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(43).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(6).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(6).ToString() != null)
                {
                    iNewDoctorAdd = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(6).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(7).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(7).ToString() != null)
                {
                    iNewDoctorEdit = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(7).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(8).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(8).ToString() != null)
                {
                    iNewDoctorDeAct = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(8).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(9).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(9).ToString() != null)
                {
                    iNewDoctorView = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(9).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(10).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(10).ToString() != null)
                {
                    iChemAdd = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(10).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(11).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(11).ToString() != null)
                {
                    iChemEdit = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(11).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(12).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(12).ToString() != null)
                {
                    iChemDeAct = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(12).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(13).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(13).ToString() != null)
                {
                    iChemView = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(13).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(14).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(14).ToString() != null)
                {
                    iTerrAdd = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(14).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(15).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(15).ToString() != null)
                {
                    iTerrEdit = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(15).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(16).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(16).ToString() != null)
                {
                    iTerrDeAct = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(16).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(17).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(17).ToString() != null)
                {
                    iTerrView = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(17).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(18).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(18).ToString() != null)
                {
                    iClassAdd = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(18).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(19).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(19).ToString() != null)
                {
                    iClassEdit = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(19).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(20).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(20).ToString() != null)
                {
                    iClassDeAct = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(20).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(21).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(21).ToString() != null)
                {
                    iClassView = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(21).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(22).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(22).ToString() != null)
                {
                    iDoctorReAct = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(22).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(23).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(23).ToString() != null)
                {
                    iNewDoctorReAct = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(23).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(24).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(24).ToString() != null)
                {
                    iChemReAct = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(24).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(25).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(25).ToString() != null)
                {
                    iClassReAct = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(25).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(27).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(27).ToString() != null)
                {
                    iTerrReact = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(27).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(28).ToString()!="" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(28).ToString() != null)
                { 
                    ichkCcuAdd = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(28).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(29).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(29).ToString() != null)
                {
                    ichkCcuEdit = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(29).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(30).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(30).ToString() != null)
                {
                    ichkCcuDeAct = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(30).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(31).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(31).ToString() != null)
                {
                    ichkCcuView = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(31).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(32).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(32).ToString() != null)
                {
                    ichkCcuReAct = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(32).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(33).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(33).ToString() != null)
                {
                    ichkOncoAdd = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(33).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(34).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(34).ToString() != null)
                {
                    ichkOncoEdit = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(34).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(35).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(35).ToString() != null)
                {
                    ichkOncoDeAct = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(35).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(36).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(36).ToString() != null)
                {
                    ichkOncoView = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(36).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(37).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(37).ToString() != null)
                {
                    ichkOncoReAct = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(37).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(38).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(38).ToString() != null)
                {
                    ichkPilesAdd = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(38).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(39).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(39).ToString() != null)
                {
                    ichkPilesEdit = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(39).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(40).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(40).ToString() != null)
                {
                    ichkPilesDeAct = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(40).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(41).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(41).ToString() != null)
                {
                    ichkPilesView = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(41).ToString());
                }
                if (dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(42).ToString() != "" && dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(42).ToString() != null)
                {
                    ichkPilesReAct = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(42).ToString());
                }

                if (iDoctorAdd == 0) 
                    chkDoctorAdd.Checked = true;

                if (iDoctorEdit == 0)
                    chkDoctorEdit.Checked = true;
                
                if (iDoctorDeAct == 0)
                    chkDoctorDeAct.Checked = true;

                if (iDoctorView == 0)
                    chkDoctorView.Checked = true;

                if (iDoctorName == 0)
                    chkDoctorName.Checked = true;

                if (iLDAddagndeact == 0)
                    chkLDAddagndeact.Checked = true;

                if (iNewDoctorAdd == 0)
                    chkNewDoctorAdd.Checked = true;

                if (iNewDoctorEdit == 0)
                    chkNewDoctorEdit.Checked = true;

                if (iNewDoctorDeAct == 0)
                    chkNewDoctorDeAct.Checked = true;

                if (iNewDoctorView == 0)
                    chkNewDoctorView.Checked = true;

                if (iChemAdd  == 0)
                    chkChemAdd.Checked = true;

                if (iChemEdit  == 0)
                    chkChemEdit.Checked = true;

                if (iChemDeAct  == 0)
                    chkChemDeAct.Checked = true;

                if (iChemView == 0)
                    chkChemView.Checked = true;

                if (iTerrAdd == 0)
                    chkTerrAdd.Checked = true;

                if (iTerrEdit == 0)
                    chkTerrEdit.Checked = true;

                if (iTerrDeAct == 0)
                    chkTerrDeAct.Checked = true;

                if (iTerrView == 0)
                    chkTerrView.Checked = true;

                if (iClassAdd == 0)
                    chkClassAdd.Checked = true;

                if (iClassEdit == 0)
                    chkClassEdit.Checked = true;

                if (iClassDeAct == 0)
                    chkClassDeAct.Checked = true;

                if (iClassView == 0)
                    chkClassView.Checked = true;
                
                if (iDoctorReAct == 0)
                    chkDoctorReAct.Checked = true;

                if (iNewDoctorReAct == 0)
                    chkNewDoctorReAct.Checked = true;

                if (iChemReAct == 0)
                    chkChemReAct.Checked = true;

                if (iClassReAct == 0)
                    chkClassReAct.Checked = true;
                if (iTerrReact == 0)
                    chkTerrReact.Checked = true;

                if (ichkCcuAdd == 0)
                    chkCcuAdd.Checked = true;

                if (ichkCcuEdit == 0)
                    chkCcuEdit.Checked = true;

                if (ichkCcuDeAct == 0)
                    chkCcuDeAct.Checked = true;

                if (ichkCcuView == 0)
                    chkCcuView.Checked = true;

                if (ichkCcuReAct == 0)
                    chkCcuReAct.Checked = true;


                if (ichkOncoAdd == 0)
                    chkOncoAdd.Checked = true;

                if (ichkOncoEdit == 0)
                    chkOncoEdit.Checked = true;

                if (ichkOncoDeAct == 0)
                    chkOncoDeAct.Checked = true;

                if (ichkOncoView == 0)
                    chkOncoView.Checked = true;

                if (ichkOncoReAct == 0)
                    chkOncoReAct.Checked = true;


                if (ichkPilesAdd == 0)
                    chkPilesAdd.Checked = true;

                if (ichkPilesEdit == 0)
                    chkPilesEdit.Checked = true;

                if (ichkPilesDeAct == 0)
                    chkPilesDeAct.Checked = true;

                if (ichkPilesView == 0)
                    chkPilesView.Checked = true;

                if (ichkPilesReAct == 0)
                    chkPilesReAct.Checked = true;
            }
        }

        if (e.Row.RowType == DataControlRowType.Header)
        {
            
        }
    }

    protected void grdSalesForce_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Creating a gridview object            
            GridView objGridView = (GridView)sender;

            //Creating a gridview row object
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);

            //Creating a table cell object
            TableCell objtablecell = new TableCell();
            Territory terr = new Territory();
            DataSet dsTerritory = new DataSet();
            dsTerritory = terr.getWorkAreaName(div_code);
            if (dsTerritory.Tables[0].Rows.Count > 0)
            {
               // e.Row.Cells[7].Text = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();
                string terri = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();
            }
            #region Merge cells

            AddMergedCells(objgridviewrow, objtablecell, 0, "Field Force Name", System.Drawing.Color.Lavender.Name, true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Design", System.Drawing.Color.Lavender.Name, true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "HQ", System.Drawing.Color.Lavender.Name, true);
            AddMergedCells(objgridviewrow, objtablecell, 7, "Listed Doctor", System.Drawing.Color.Lavender.Name, true);
            AddMergedCells(objgridviewrow, objtablecell, 5, "UnListed Doctor", System.Drawing.Color.Lavender.Name, true);
            AddMergedCells(objgridviewrow, objtablecell, 5, "Chemist", System.Drawing.Color.Lavender.Name, true);
           // AddMergedCells(objgridviewrow, objtablecell, 4, "" + dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString() + "", System.Drawing.Color.Lavender.Name, true);
            AddMergedCells(objgridviewrow, objtablecell, 5, "Territory", System.Drawing.Color.Lavender.Name, true);
            AddMergedCells(objgridviewrow, objtablecell, 5, "Hospital", System.Drawing.Color.Lavender.Name, true);
            AddMergedCells(objgridviewrow, objtablecell, 5, "CCU", System.Drawing.Color.Lavender.Name, true);
            AddMergedCells(objgridviewrow, objtablecell, 5, "ONCO", System.Drawing.Color.Lavender.Name, true);
            AddMergedCells(objgridviewrow, objtablecell, 5, "PILES", System.Drawing.Color.Lavender.Name, true);
            //Lastly add the gridrow object to the gridview object at the 0th position
            //Because, the header row position is 0.
            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);

            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell2 = new TableCell();
           
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "LAdd", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "LEdit", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "LDeact.", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "LView", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "LReact.", System.Drawing.Color.Lavender.Name, false);

            AddMergedCells(objgridviewrow2, objtablecell2, 0, "LNameChg.", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "LDAddagndeact.", System.Drawing.Color.Lavender.Name, false);

            AddMergedCells(objgridviewrow2, objtablecell2, 0, "UAdd", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "UEdit", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "UDeact.", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "UView", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "UReact.", System.Drawing.Color.Lavender.Name, false);

            AddMergedCells(objgridviewrow2, objtablecell2, 0, "CAdd", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "CEdit", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "CDeact.", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "CView", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "CReact.", System.Drawing.Color.Lavender.Name, false);

            AddMergedCells(objgridviewrow2, objtablecell2, 0, "TAdd", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "TEdit", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "TDeact.", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "TView", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "TReact.", System.Drawing.Color.Lavender.Name, false);

            AddMergedCells(objgridviewrow2, objtablecell2, 0, "HAdd", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "HEdit", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "HDeact.", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "HView", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "HReact.", System.Drawing.Color.Lavender.Name, false);

            AddMergedCells(objgridviewrow2, objtablecell2, 0, "CcuAdd", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "CcuEdit", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "CcuDeact.", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "CcuView", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "CcuReact.", System.Drawing.Color.Lavender.Name, false);

            AddMergedCells(objgridviewrow2, objtablecell2, 0, "OncoAdd", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "OncoEdit", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "OncoDeact.", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "OncoView", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "OncoReact.", System.Drawing.Color.Lavender.Name, false);

            AddMergedCells(objgridviewrow2, objtablecell2, 0, "PilesAdd", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "PilesEdit", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "PilesDeact.", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "PilesView", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "PilesReact.", System.Drawing.Color.Lavender.Name, false);
            objGridView.Controls[0].Controls.AddAt(1, objgridviewrow2);
            #endregion
        }
    }

    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        if (celltext == "LAdd")
        {
            objtablecell.Text = "<input type=checkbox id='one' class=container onclick=SelectAllCheckboxes(this,'.firstcheck');><label for='one'>Add</label>";
        }
        if (celltext == "LEdit")
        {
            objtablecell.Text = "<input type=checkbox id='two' class='container'  onclick=SelectAllCheckboxes(this,'.second');><label for='two'>Edit</label>";
        }
        if (celltext == "LDeact.")
        {
            objtablecell.Text = "<input type=checkbox id='three' class='container'  onclick=SelectAllCheckboxes(this,'.third');><label for='three'>Deact.</label>" + "";
        }
        if (celltext == "LView")
        {
            objtablecell.Text = "<input type=checkbox id='four'  class='container'  onclick=SelectAllCheckboxes(this,'.fourth');><label for='four'>View</label>";
        }
        if (celltext == "LReact.")
        {
            objtablecell.Text = "<input type=checkbox id='five'  class='container' onclick=SelectAllCheckboxes(this,'.fifth');><label for='five'>React.</label>";
        }
        if (celltext == "LNameChg.")
        {
            objtablecell.Text = "<input type=checkbox id='six'  class='container' onclick=SelectAllCheckboxes(this,'.six');><label for='six'>NameChg</label>";
        }
        if (celltext == "LDAddagndeact.")
        {
            objtablecell.Text = "<input type=checkbox id='LDAddagndeact'  class='container' onclick=SelectAllCheckboxes(this,'.LDAddagndeact');><label for='LDAddagndeact'>Add Against Deact</label>";
        }

        if (celltext == "UAdd")
        {
            objtablecell.Text = "<input type=checkbox id='seven' class=container onclick=SelectAllCheckboxes(this,'.UA');><label for='seven'>Add</label>";
        }
        if (celltext == "UEdit")
        {
            objtablecell.Text = "<input type=checkbox id='eight' class='container'  onclick=SelectAllCheckboxes(this,'.UE');><label for='eight'>Edit</label>";
        }
        if (celltext == "UDeact.")
        {
            objtablecell.Text = "<input type=checkbox id='nine' class='container'  onclick=SelectAllCheckboxes(this,'.UD');><label for='nine'>Deact.</label>";
        }
        if (celltext == "UView")
        {
            objtablecell.Text = "<input type=checkbox id='ten'  class='container'  onclick=SelectAllCheckboxes(this,'.UV');><label for='ten'>View</label>";
        }
        if (celltext == "UReact.")
        {
            objtablecell.Text = "<input type=checkbox id='eleven'  class='container' onclick=SelectAllCheckboxes(this,'.UR');><label for='eleven'>React.</label>";
        }

        if (celltext == "CAdd")
        {
            objtablecell.Text = "<input type=checkbox id='twelve' class=container onclick=SelectAllCheckboxes(this,'.CA');><label for='twelve'>Add</label>";
        }
        if (celltext == "CEdit")
        {
            objtablecell.Text = "<input type=checkbox id='thirteen' class='container'  onclick=SelectAllCheckboxes(this,'.CE');><label for='thirteen'>Edit</label>";
        }
        if (celltext == "CDeact.")
        {
            objtablecell.Text = "<input type=checkbox id='fourteen' class='container'  onclick=SelectAllCheckboxes(this,'.CD');><label for='fourteen'>Deact.</label>";
        }
        if (celltext == "CView")
        {
            objtablecell.Text = "<input type=checkbox id='fifteen'  class='container'  onclick=SelectAllCheckboxes(this,'.CV');><label for='fifteen'>View</label>";
        }
        if (celltext == "CReact.")
        {
            objtablecell.Text = "<input type=checkbox id='sixteen'  class='container' onclick=SelectAllCheckboxes(this,'.CR');><label for='sixteen'>React.</label>";
        }

        if (celltext == "TAdd")
        {
            objtablecell.Text = "<input type=checkbox id='seventeen' class=container onclick=SelectAllCheckboxes(this,'.TA');><label for='seventeen'>Add</label>";
        }
        if (celltext == "TEdit")
        {
            objtablecell.Text = "<input type=checkbox id='eighteen' class='container'  onclick=SelectAllCheckboxes(this,'.TE');><label for='eighteen'>Edit</label>" + "";
        }
        if (celltext == "TDeact.")
        {
            objtablecell.Text = "<input type=checkbox id='nineteen' class='container'  onclick=SelectAllCheckboxes(this,'.TD');><label for='nineteen'>Deact.</label>";
        }
        if (celltext == "TView")
        {
            objtablecell.Text = "<input type=checkbox  id='twenty' class='container'  onclick=SelectAllCheckboxes(this,'.TV');><label for='twenty'>View</label>";
        }

        if (celltext == "TReact.")
        {
            objtablecell.Text = "<input type=checkbox id='twentyone'  class='container'  onclick=SelectAllCheckboxes(this,'.TR');><label for='twentyone'>React.</label>";
        }


        if (celltext == "HAdd")
        {
            objtablecell.Text = "<input type=checkbox id='twentytwo' class=container onclick=SelectAllCheckboxes(this,'.HA');><label for='twentytwo'>Add</label>";
        }
        if (celltext == "HEdit")
        {
            objtablecell.Text = "<input type=checkbox id='twentythree' class='container'  onclick=SelectAllCheckboxes(this,'.HE');><label for='twentythree'>Edit</label>";
        }
        if (celltext == "HDeact.")
        {
            objtablecell.Text = "<input type=checkbox id='twentyfour' class='container'  onclick=SelectAllCheckboxes(this,'.HD');><label for='twentyfour'>Deact.</label>";
        }
        if (celltext == "HView")
        {
            objtablecell.Text = "<input type=checkbox id='twentyfive'  class='container'  onclick=SelectAllCheckboxes(this,'.HV');><label for='twentyfive'>View</label>";
        }
        if (celltext == "HReact.")
        {
            objtablecell.Text = "<input type=checkbox id='twentysix'  class='container' onclick=SelectAllCheckboxes(this,'.HR');><label for='twentysix'>React.</label>";
        }


        if (celltext == "CcuAdd")
        {
            objtablecell.Text = "<input type=checkbox id='Ccuo' class=container onclick=SelectAllCheckboxes(this,'.CcuA');><label for='Ccuo'>Add</label>";
        }
        if (celltext == "CcuEdit")
        {
            objtablecell.Text = "<input type=checkbox id='Ccutw' class='container'  onclick=SelectAllCheckboxes(this,'.CcuE');><label for='Ccutw'>Edit</label>";
        }
        if (celltext == "CcuDeact.")
        {
            objtablecell.Text = "<input type=checkbox id='Ccuth' class='container'  onclick=SelectAllCheckboxes(this,'.CcuD');><label for='Ccuth'>Deact.</label>";
        }
        if (celltext == "CcuView")
        {
            objtablecell.Text = "<input type=checkbox id='Ccufo'  class='container'  onclick=SelectAllCheckboxes(this,'.CcuV');><label for='Ccufo'>View</label>";
        }
        if (celltext == "CcuReact.")
        {
            objtablecell.Text = "<input type=checkbox id='Ccufi'  class='container' onclick=SelectAllCheckboxes(this,'.CcuR');><label for='Ccufi'>React.</label>";
        }


        if (celltext == "OncoAdd")
        {
            objtablecell.Text = "<input type=checkbox id='Oncoo' class=container onclick=SelectAllCheckboxes(this,'.OncoA');><label for='Oncoo'>Add</label>";
        }
        if (celltext == "OncoEdit")
        {
            objtablecell.Text = "<input type=checkbox id='Oncotw' class='container'  onclick=SelectAllCheckboxes(this,'.OncoE');><label for='Oncotw'>Edit</label>";
        }
        if (celltext == "OncoDeact.")
        {
            objtablecell.Text = "<input type=checkbox id='Oncoth' class='container'  onclick=SelectAllCheckboxes(this,'.OncoD');><label for='Oncoth'>Deact.</label>";
        }
        if (celltext == "OncoView")
        {
            objtablecell.Text = "<input type=checkbox id='Oncofo'  class='container'  onclick=SelectAllCheckboxes(this,'.OncoV');><label for='Oncofo'>View</label>";
        }
        if (celltext == "OncoReact.")
        {
            objtablecell.Text = "<input type=checkbox id='Oncofi'  class='container' onclick=SelectAllCheckboxes(this,'.OncoR');><label for='Oncofi'>React.</label>";
        }


        if (celltext == "PilesAdd")
        {
            objtablecell.Text = "<input type=checkbox id='Pileso' class=container onclick=SelectAllCheckboxes(this,'.PilesA');><label for='Pileso'>Add</label>";
        }
        if (celltext == "PilesEdit")
        {
            objtablecell.Text = "<input type=checkbox id='Pilestw' class='container'  onclick=SelectAllCheckboxes(this,'.PilesE');><label for='Pilestw'>Edit</label>";
        }
        if (celltext == "PilesDeact.")
        {
            objtablecell.Text = "<input type=checkbox id='Pilesth' class='container'  onclick=SelectAllCheckboxes(this,'.PilesD');><label for='Pilesth'>Deact.</label>";
        }
        if (celltext == "PilesView")
        {
            objtablecell.Text = "<input type=checkbox id='Pilesfo'  class='container'  onclick=SelectAllCheckboxes(this,'.PilesV');><label for='Pilesfo'>View</label>";
        }
        if (celltext == "PilesReact.")
        {
            objtablecell.Text = "<input type=checkbox id='Pilesfi'  class='container' onclick=SelectAllCheckboxes(this,'.PilesR');><label for='Pilesfi'>React.</label>";
        }

        objtablecell.ColumnSpan = colspan;
        if ((colspan == 0) && bRowspan)
        {
            objtablecell.RowSpan = 2;
        }
        objtablecell.Style.Add("background-color", backcolor);
        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objgridviewrow.Cells.Add(objtablecell);
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string cur_sf_code = string.Empty;
        int iReturn = -1;

        foreach (GridViewRow gridRow in grdSalesForce.Rows)
        {
            Label lblsf_code = (Label)gridRow.Cells[0].FindControl("lblsf_code");
            cur_sf_code = lblsf_code.Text;

            iDoctorAdd = 1;
            iDoctorEdit = 1;            
            iDoctorDeAct = 1;
            iDoctorView = 1;
            iDoctorName = 1;

            iLDAddagndeact = 1;

            iNewDoctorAdd = 1;
            iNewDoctorEdit = 1;
            iNewDoctorDeAct = 1;
            iNewDoctorView = 1;
            iChemAdd = 1;
            iChemEdit = 1;
            iChemDeAct = 1;
            iChemView = 1;
            iTerrAdd = 1;
            iTerrEdit = 1;            
            iTerrDeAct = 1;
            iTerrView = 1;
            iClassAdd = 1;
            iClassEdit = 1;
            iClassDeAct = 1;
            iClassView = 1;
            iDoctorReAct = 1;
            iNewDoctorReAct = 1;
            iChemReAct = 1;
            iClassReAct = 1;
            iTerrReact = 1;
            ichkCcuAdd = 1;
            ichkCcuEdit = 1;
            ichkCcuDeAct = 1;
            ichkCcuView = 1;
            ichkCcuReAct = 1;

            ichkOncoAdd = 1;
            ichkOncoEdit = 1;
            ichkOncoDeAct = 1;
            ichkOncoView = 1;
            ichkOncoReAct = 1;

            ichkPilesAdd = 1;
            ichkPilesEdit = 1;
            ichkPilesDeAct = 1;
            ichkPilesView = 1;
            ichkPilesReAct = 1;


            CheckBox chkDoctorAdd = (CheckBox)gridRow.Cells[4].FindControl("chkDoctorAdd");
            CheckBox chkDoctorEdit = (CheckBox)gridRow.Cells[5].FindControl("chkDoctorEdit");            
            CheckBox chkDoctorDeAct = (CheckBox)gridRow.Cells[6].FindControl("chkDoctorDeAct");
            CheckBox chkDoctorView = (CheckBox)gridRow.Cells[7].FindControl("chkDoctorView");
            CheckBox chkDoctorReAct = (CheckBox)gridRow.Cells[8].FindControl("chkDoctorReAct");
            CheckBox chkDoctorName = (CheckBox)gridRow.Cells[9].FindControl("chkDoctorName");
            CheckBox chkLDAddagndeact = (CheckBox)gridRow.Cells[10].FindControl("chkLDAddagndeact");

            CheckBox chkNewDoctorAdd = (CheckBox)gridRow.Cells[11].FindControl("chkNewDoctorAdd");
            CheckBox chkNewDoctorEdit = (CheckBox)gridRow.Cells[12].FindControl("chkNewDoctorEdit");
            CheckBox chkNewDoctorDeAct = (CheckBox)gridRow.Cells[13].FindControl("chkNewDoctorDeAct");
            CheckBox chkNewDoctorView = (CheckBox)gridRow.Cells[14].FindControl("chkNewDoctorView");
            CheckBox chkNewDoctorReAct = (CheckBox)gridRow.Cells[15].FindControl("chkNewDoctorReAct");

            CheckBox chkChemAdd = (CheckBox)gridRow.Cells[16].FindControl("chkChemAdd");
            CheckBox chkChemEdit = (CheckBox)gridRow.Cells[17].FindControl("chkChemEdit");
            CheckBox chkChemDeAct = (CheckBox)gridRow.Cells[18].FindControl("chkChemDeAct");
            CheckBox chkChemView = (CheckBox)gridRow.Cells[19].FindControl("chkChemView");
            CheckBox chkChemReAct = (CheckBox)gridRow.Cells[20].FindControl("chkChemReAct");

            CheckBox chkTerrAdd = (CheckBox)gridRow.Cells[21].FindControl("chkTerrAdd");
            CheckBox chkTerrEdit = (CheckBox)gridRow.Cells[22].FindControl("chkTerrEdit");            
            CheckBox chkTerrDeAct = (CheckBox)gridRow.Cells[23].FindControl("chkTerrDeAct");
            CheckBox chkTerrView = (CheckBox)gridRow.Cells[24].FindControl("chkTerrView");
            CheckBox chkTerrReact = (CheckBox)gridRow.Cells[25].FindControl("chkTerrReact");

            CheckBox chkClassAdd = (CheckBox)gridRow.Cells[26].FindControl("chkClassAdd");
            CheckBox chkClassEdit = (CheckBox)gridRow.Cells[27].FindControl("chkClassEdit");
            CheckBox chkClassDeAct = (CheckBox)gridRow.Cells[28].FindControl("chkClassDeAct");
            CheckBox chkClassView = (CheckBox)gridRow.Cells[29].FindControl("chkClassView");
            CheckBox chkClassReAct = (CheckBox)gridRow.Cells[30].FindControl("chkClassReAct");

            CheckBox chkCcuAdd = (CheckBox)gridRow.Cells[31].FindControl("chkCcuAdd");
            CheckBox chkCcuEdit = (CheckBox)gridRow.Cells[32].FindControl("chkCcuEdit");
            CheckBox chkCcuDeAct = (CheckBox)gridRow.Cells[33].FindControl("chkCcuDeAct");
            CheckBox chkCcuView = (CheckBox)gridRow.Cells[34].FindControl("chkCcuView");
            CheckBox chkCcuReAct = (CheckBox)gridRow.Cells[35].FindControl("chkCcuReAct");

            CheckBox chkOncoAdd = (CheckBox)gridRow.Cells[36].FindControl("chkOncoAdd");
            CheckBox chkOncoEdit = (CheckBox)gridRow.Cells[37].FindControl("chkOncoEdit");
            CheckBox chkOncoDeAct = (CheckBox)gridRow.Cells[38].FindControl("chkOncoDeAct");
            CheckBox chkOncoView = (CheckBox)gridRow.Cells[39].FindControl("chkOncoView");
            CheckBox chkOncoReAct = (CheckBox)gridRow.Cells[40].FindControl("chkOncoReAct");

            CheckBox chkPilesAdd = (CheckBox)gridRow.Cells[41].FindControl("chkPilesAdd");
            CheckBox chkPilesEdit = (CheckBox)gridRow.Cells[42].FindControl("chkPilesEdit");
            CheckBox chkPilesDeAct = (CheckBox)gridRow.Cells[43].FindControl("chkPilesDeAct");
            CheckBox chkPilesView = (CheckBox)gridRow.Cells[44].FindControl("chkPilesView");
            CheckBox chkPilesReAct = (CheckBox)gridRow.Cells[45].FindControl("chkPilesReAct");

            if (cur_sf_code != "")
            {
                if (chkDoctorAdd.Checked)
                    iDoctorAdd = 0;

                if (chkDoctorEdit.Checked)
                    iDoctorEdit = 0;

                if (chkDoctorDeAct.Checked)
                    iDoctorDeAct = 0;

                if (chkDoctorView.Checked)
                    iDoctorView = 0;

                if (chkDoctorName.Checked)
                    iDoctorName = 0;

                if (chkLDAddagndeact.Checked)
                    iLDAddagndeact = 0;

                if (chkNewDoctorAdd.Checked)
                    iNewDoctorAdd = 0;

                if (chkNewDoctorEdit.Checked)
                    iNewDoctorEdit = 0;

                if (chkNewDoctorDeAct.Checked)
                    iNewDoctorDeAct  = 0;

                if (chkNewDoctorView.Checked)
                    iNewDoctorView = 0;

                if (chkChemAdd.Checked)
                    iChemAdd = 0;

                if (chkChemEdit.Checked)
                    iChemEdit = 0;

                if (chkChemDeAct.Checked)
                    iChemDeAct = 0;

                if (chkChemView.Checked)
                    iChemView = 0;

                if (chkTerrAdd.Checked)
                    iTerrAdd = 0;

                if (chkTerrEdit.Checked)
                    iTerrEdit = 0;

                if (chkTerrDeAct.Checked)
                    iTerrDeAct = 0;

                if (chkTerrView.Checked)
                    iTerrView = 0;

                if (chkClassAdd.Checked)
                    iClassAdd = 0;

                if (chkClassEdit.Checked)
                    iClassEdit = 0;

                if (chkClassDeAct.Checked)
                    iClassDeAct = 0;

                if (chkClassView.Checked)
                    iClassView = 0;

                if (chkDoctorReAct.Checked)
                    iDoctorReAct = 0;

                if (chkNewDoctorReAct.Checked)
                    iNewDoctorReAct = 0;

                if (chkChemReAct.Checked)
                    iChemReAct = 0;

                if (chkClassReAct.Checked)
                    iClassReAct = 0;
                if (chkTerrReact.Checked)
                    iTerrReact = 0;

                if (chkCcuAdd.Checked)
                    ichkCcuAdd = 0;

                if (chkCcuEdit.Checked)
                    ichkCcuEdit = 0;

                if (chkCcuDeAct.Checked)
                    ichkCcuDeAct = 0;

                if (chkCcuView.Checked)
                    ichkCcuView = 0;

                if (chkCcuReAct.Checked)
                    ichkCcuReAct = 0;


                if (chkOncoAdd.Checked)
                    ichkOncoAdd = 0;

                if (chkOncoEdit.Checked)
                    ichkOncoEdit = 0;

                if (chkOncoDeAct.Checked)
                    ichkOncoDeAct = 0;

                if (chkOncoView.Checked)
                    ichkOncoView = 0;

                if (chkOncoReAct.Checked)
                    ichkOncoReAct = 0;


                if (chkPilesAdd.Checked)
                    ichkPilesAdd = 0;

                if (chkPilesEdit.Checked)
                    ichkPilesEdit = 0;

                if (chkPilesDeAct.Checked)
                    ichkPilesDeAct = 0;

                if (chkPilesView.Checked)
                    ichkPilesView = 0;

                if (chkPilesReAct.Checked)
                    ichkPilesReAct = 0;

                AdminSetup adm = new AdminSetup();
                iReturn = adm.Add_Admin_FieldForce_Setup_New(cur_sf_code, div_code, iDoctorAdd, iDoctorEdit, iDoctorDeAct, iDoctorView, iNewDoctorAdd, iNewDoctorEdit, iNewDoctorDeAct, iNewDoctorView, iChemAdd, iChemEdit, iChemDeAct, iChemView, iTerrAdd, iTerrEdit, iTerrDeAct, iTerrView, iClassAdd, iClassEdit, iClassDeAct, iClassView, iDoctorReAct, iNewDoctorReAct, iChemReAct, iClassReAct, iDoctorName,iTerrReact, ichkCcuAdd, ichkCcuEdit, ichkCcuDeAct, ichkCcuView, ichkCcuReAct, ichkOncoAdd, ichkOncoEdit, ichkOncoDeAct, ichkOncoView, ichkOncoReAct, ichkPilesAdd, ichkPilesEdit, ichkPilesDeAct, ichkPilesView, ichkPilesReAct, iLDAddagndeact);
            }
        }
        if (iReturn > 0)
        {
            //menu1.Status = "Setup for Screen Access have been updated successfully";
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Setup for Screen Access have been updated successfully');</script>");
        }

    }
    protected void btnGo_Click(object sender, EventArgs e)
    {
        if (ddlFieldForce.SelectedValue.ToString().Trim().Length > 0)
        {
            FillSalesForce();
        }

    }


    protected void ddlFieldForce_SelectedIndexChanged(object sender, EventArgs e)
    {
        //if (ddlFieldForce.SelectedIndex > 0)
        //{
        //    FillSalesForce();
         
        //    menu1.Status = "";
        //}

    }
}