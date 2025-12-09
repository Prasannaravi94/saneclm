using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Web.Configuration;
using System.Data;
using Bus_EReport;
public partial class UserControl_MR_Menu : System.Web.UI.UserControl
{
    string _isErr;
    string _sURL;
    string div_code = string.Empty;
    string sf_code = string.Empty;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    DataSet dsTerritory = null;
    DataSet dsdiv = null;
    string menu_name = string.Empty;
    int time;
    DataSet dsprim = new DataSet();
    protected void Page_Load(object sender, EventArgs e)
    {
        sf_code = Session["sf_code"].ToString();
        div_code = Session["div_code"].ToString();
        LblUser.Text = Session["sf_name"] + " - " + Session["Designation_Short_Name"] + " - " + Session["Sf_HQ"];
        //LblDiv.Text = Session["div_name"].ToString();
        lblHeading.Text = Session["div_name"].ToString();
        if (Session["div_name"] != null)
        {
            //LblDiv.Text = Session["div_name"].ToString();
        }
        if (!Page.IsPostBack)
        {

            //ServerStartTime = DateTime.Now;
            //base.OnPreRender(e);
            //Session["Reset"] = true;
            //Configuration conf = WebConfigurationManager.OpenWebConfiguration(System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath);

            //SessionStateSection section = (SessionStateSection)conf.GetSection("system.web/sessionState");
            //int timeout = (int)section.Timeout.TotalMinutes * 1000 * 60;
            //string script = "<script language='JavaScript'>SessionExpireAlert(" + timeout + ");</script>";
            //Page.RegisterStartupScript("myscript", script);
            Division div = new Division();
            dsdiv = div.getLogo(div_code);

            if (dsdiv.Tables[0].Rows.Count > 0)
            {
                img.Src = dsdiv.Tables[0].Rows[0]["div_logo"].ToString();
            }
            DataSet dsTerritory = new DataSet();
            Territory terr = new Territory();
            dsTerritory = terr.getWorkAreaName(div_code);
            if (dsTerritory.Tables[0].Rows.Count > 0)
            {
                //menu1.Title = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"] + " " + "List";
                lblTerritory.Text = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();
                lblTerritory1.Text = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();
            }
            DataSet ds = new DataSet();
            UserLogin ul = new UserLogin();
            ds = ul.MR_Menu_View_Div(Session["div_code"].ToString());
            if (ds.Tables[0].Rows.Count > 0)
            {
                menu_name = ds.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
            }
            string[] menu;

            menu = menu_name.Split(',');
            foreach (string st in menu)
            {

                validateMenuItem(ul_Inf, st);
                validateMenuItem(ul_Act, st);
                validateMenuItem(ul_Mis, st);
                validateMenuItem(ul_Opt, st);

                //if (LiDiv.ID == st)
                //{
                //    LiDiv.Visible = false;
                //}
            }
          //  ulliCamp.Visible = false;
            if (div_code == "28")
            {
                liStck.Visible = true;
            }
            if (div_code == "64")
            {
                LiSSHQ.Visible = true;
            }
            if (div_code == "65")
            {
                lib1sst.Visible = true;
                lib2ppt.Visible = true;
            }
            if (div_code == "94")
            {
                LiMR4.Visible = false;
                liMR5.Visible = false;
            }
            else
            {
                LiMR4.Visible = true;
                liMR5.Visible = true;
            }
           


            if (div_code == "15")
            {
                // lblChange.Visible = false;
                liMRIn14.Visible = true;
            }
            //if (div_code == "35" || div_code == "47" || div_code == "46")
            //{
            //    liaimil.Visible = true;
            //    liMrOpt8.Visible = false;

            //}
            if (div_code != "9")
            {
                ulliSamDes.Visible = false;
                ulliInDes.Visible = false;
            }

            //if (div_code == "17")
            //{
            //    listp.Visible = true;
            //    listptp.Visible = true;
            //    liMrAct5.Visible = false;
            //}
            //else
            {
                listp.Visible = false;
                listptp.Visible = false;
               // liMrAct5.Visible = true;
            }

            if (div_code != "5")
            {
                liMrAct5.Visible = true;
            }
           
            if (div_code == "5")
            {
                li119.Visible = true;
                lim22.Visible = true;
                Li110.Visible = true;
                li8.Visible = true;
                li122.Visible = true;
                ulliSales.Visible = true;
                li123.Visible = true;
                Li126.Visible = true;
            }  

            if (div_code == "25" || div_code == "26")
            {
                //LiSPS28.Visible = true;
            }
          //  LiMR4.Visible = false;
            if (div_code == "80" || div_code == "81" || div_code == "82" || div_code == "83" || div_code == "84" || div_code == "85" || div_code == "86" || div_code == "87" || div_code == "88" || div_code == "76" || div_code == "53")
            {
                
                ulliTarget.Visible = false;
                ulliorderbook.Visible = false;
                ulliBill.Visible = false;
            }
            //if (div_code == "1" || div_code == "36")
            //{

            //    liTpTerr.Visible = true;
            //    liMrAct5.Visible = false;
            //}
            //else
            //{
            //    liTpTerr.Visible = false;
            //}
            if(div_code == "2")
            {
                Li19.Visible = true;
                //Li54.Visible = false;
            }
            else
            {
                Li19.Visible = false;
               // Li54.Visible = false;
            }
            if (div_code == "6" || div_code == "7")
            {
                liMrStatusGalpha.Visible = true;
            }
            else
            {
                liMrAct10.Visible = true;
            }
            if (div_code == "8" || div_code == "9" || div_code == "14")
            {
                liMrAct15.Visible = false;
                limrdrbusaurobindo.Visible = true;
                liMrAct5.Visible = true;
                li8.Visible = false;
                liTpTerr.Visible = false;
                listptp.Visible = false;
                litp_auto.Visible = false;
            }

            if (div_code == "2" || div_code == "10" || div_code == "13" || div_code == "3" || div_code == "12" || div_code == "11" || div_code == "4")
            {
                liSSUpload.Visible = true;
            }

            if (div_code == "45") { Lilisteddr.Visible = true; }
            UserLogin uu = new UserLogin();
            DataSet dstp = new DataSet();
            dstp = uu.Tp_Auto_Setup_new(div_code);

            //if (dstp.Tables[0].Rows[0]["SingleDr_WithMultiplePlan_Required"].ToString() == "1")
            //{
            //    litp_auto.Visible = true;
            //}
            //else
            //{
            //    litp_auto.Visible = false;
            //}

            //if (div_code != "2")
            //{
            //    liunique.Visible = true;

            //}
            //if (div_code == "8" || div_code == "9" || div_code == "10")
            //{
            //    liMrAct8.Visible = false;
            //}
            //if (div_code != "2")
            //{
            //    ulliDoc.Visible = false;
            //}
            //else
            //{
            //    ulliDoc.Visible = true;
            //}
            //if (div_code != "43")
            //{

            //    lblpay.Visible = false;
            //    lipay.Visible = false;
            //}
            AdminSetup adm = new AdminSetup();
            dsprim = adm.getSetup_forTargetFix(div_code);
            if (dsprim.Tables[0].Rows.Count > 0)
            {
                if (dsprim.Tables[0].Rows[0]["Primary_Dashboard_Needed"].ToString() == "Y")
                {
                    lipdash.Visible = true;
                }
                if (dsprim.Tables[0].Rows[0]["stp_needed"].ToString() == "Y")
                {
                    Li5stp.Visible = true;
                    ulliTP7.Visible = true;
                }
            }
            DataTable DCExp = new DataTable();
            Distance_calculation Exp = new Distance_calculation();
            DCExp = Exp.osCalcRwwisestpCnt(div_code);
            DataTable DCExp1 = new DataTable();
            DCExp1 = Exp.osCalcRwwisestpCnt1(div_code);
            DataTable DCExp2 = new DataTable();
            DCExp2 = Exp.anthemDirectAmt(div_code);
            DataTable DCExp3 = new DataTable();
            DCExp3 = Exp.OSEXNormalLogic(div_code);
            if (div_code != "104")
            {
                //if (div_code == "35")
                //{
                //    liExpsita.Visible = true;
                //}
                //else if (div_code == "11")
                //{
                //    liExpLabalied.Visible = true;
                //}
               // else
                {
                    if ("1".Equals(DCExp2.Rows[0]["Anthem_direct_amt"].ToString()))
                    {
                        liMrAnthem.Visible = true;
                    }
                    else if ("1".Equals(DCExp3.Rows[0]["Normal_Expense_Logic"].ToString()))
                    {
                        liINDSWFT.Visible = true;
                        //liMRRwExp.Visible = true;
                    }
                    else
                    {
                        if ("1".Equals(DCExp1.Rows[0]["Row_wise_textbox"].ToString()) && "1".Equals(DCExp.Rows[0]["rwwise_calc"].ToString()))
                        {
                            liMRRwTxt.Visible = true; li15guts.Visible = false;
                        }
                        else if ("1".Equals(DCExp.Rows[0]["rwwise_calc"].ToString()))
                        {
                            liMRRwExp.Visible = true;
                        }
                        else
                        {
                            liMRRwExp.Visible = true;
                        }
                    }
                }
            }
            if (div_code == "8" || div_code == "9" || div_code == "14")
            {
                liExpAurobindo.Visible = true;
                liMRRwExp.Visible = false;
                liActEXpAuroBindo.Visible = true;
                liMrAct13.Visible = false;
                liMrAnthem.Visible = false;
                liMRRwTxt.Visible = false; li15guts.Visible = false;
                liINDSWFT.Visible = false;
                liExpsita.Visible = false;
                liExpLabalied.Visible = false;
                liMrAct13.Visible = false;
            }
            if (div_code == "18") { li15guts.Visible = true; liMRRwTxt.Visible = false; } 
            if (Session["sf_type"].ToString() == "1")
            {
                UserControl_MR_Menu c1 =
                    (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                c1.FindControl("btnBack").Visible = false;
            }
            else
            {
                UserControl_MR_Menu c1 =
                    (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                c1.FindControl("btnBack").Visible = true;
            }
            //DataSet stp_needed = new DataSet();
            //AdminSetup aa = new AdminSetup();
            //stp_needed = aa.GetStp_Setup(div_code);
            //if (stp_needed.Tables[0].Rows[0]["stp_needed"].ToString() == "Y")
            //{
            //    Li5stp.Visible = true;
            //    ulliTP7.Visible = true;
            //}
            Get_unique();
        }
        Get_CrmMgr_Status();
    }
    private void Get_CrmMgr_Status()
    {
        SecSale ss = new SecSale();
        DataSet dsCrm = ss.Get_CrmMgr_Status(div_code);
        if (dsCrm.Tables[0].Rows.Count > 0)
        {
            string Status = dsCrm.Tables[0].Rows[0]["Crm_Mgr"].ToString();

            if (Status == "Y" || Status == "N")
            {
                ulliCRM.Visible = true;

            }
            else if (Status == "A")
            {
                ulliCRM.Visible = false;

            }
            else
            {
                ulliCRM.Visible = false;
            }
        }
    }
    private void Get_unique()
    {
        AdminSetup adm = new AdminSetup();
        DataSet dsadmin = new DataSet();
        dsadmin = adm.getSetup_forTargetFix(div_code);
        if (dsadmin.Tables[0].Rows.Count > 0)
        {
            string Unique_dr = dsadmin.Tables[0].Rows[0]["Unique_DRs_Needed"].ToString();

            if (Unique_dr == "Y")
            {
                liunique.Visible = true;
                ulliDoc.Visible = false;
            }
            else
            {
                liunique.Visible = false;
                ulliDoc.Visible = true;
            }
        }
    }
    private void validateMenuItem(System.Web.UI.HtmlControls.HtmlGenericControl ulMenu, string menuId)
    {
        foreach (Control element in ulMenu.Controls)
        {
            //  list.Add(element);
            if (element.ID != null)
            {
                if (element.ID == menuId || element.ID.Contains("ulli"))
                {
                    if (element.ID == menuId)
                    {
                        element.Visible = false;
                        break;
                    }
                    else
                    {
                        foreach (Control ulliMenu in FindControl(element.ID).Controls)
                        {
                            if (ulliMenu.ID != null)
                            {
                                if (ulliMenu.ID == menuId || ulliMenu.ID.Contains("ulul"))
                                {
                                    if (ulliMenu.ID == menuId)
                                    {
                                        ulliMenu.Visible = false;
                                        break;
                                    }
                                    else
                                    {
                                        foreach (Control ululMenu in FindControl(ulliMenu.ID).Controls)
                                        {
                                            if (ululMenu.ID == menuId && ululMenu.ID != null)
                                            {
                                                ululMenu.Visible = false;
                                                break;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
    }
    string _title;
    public string Title
    {
        get
        {
            return this._title;
        }
        set
        {
            this._title = value;
            lblHeading.Text = Session["div_name"].ToString();
        }
    }

    string _status;
    public string Status
    {
        get
        {
            return this._status;
        }
        set
        {
            this._status = value;
            lblStatus.Text = value;
            if (_isErr == "error")
                lblStatus.ForeColor = System.Drawing.Color.Red;
        }
    }


    public string isERR
    {
        get
        {
            return this._isErr;
        }
        set
        {
            this._isErr = value;
        }
    }
  

    protected void Page_PreRender(object sender, EventArgs e)
    {

        ServerEndTime = DateTime.Now;
        TrackPageTime();//It will give you page load time  
    }
    public void TrackPageTime()
    {
        TimeSpan serverTimeDiff = ServerEndTime.Subtract(ServerStartTime);
        time = serverTimeDiff.Minutes;

    } 

    protected void btnBack_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        Response.Redirect(Session["backurl"].ToString());
    }
    protected void btnSend_Click(object sender, EventArgs e)
    {
        //AdminSetup adm = new AdminSetup();
        //int iReturn = adm.AddQuery(ddlProb.SelectedItem.Text, txtQuery.Text, div_code, Session["sf_code"].ToString());

        //if (iReturn > 0)
        //{    
           
   
            
        //}
        //ddlProb.SelectedIndex = -1;
        //txtQuery.Text = "";


    }

  
}