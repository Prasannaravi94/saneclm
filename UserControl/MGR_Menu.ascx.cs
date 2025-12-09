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
public partial class UserControl_MGR_Menu : System.Web.UI.UserControl
{
    string _isErr;
    string _sURL;
    string div_code = string.Empty;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    DataSet dsdiv = null;
    string menu_name = string.Empty;
    int time;
    DataSet dsprim = new DataSet();
    protected void Page_Load(object sender, EventArgs e)
    {
        LblUser.Text = Session["sf_name"] + " - " + Session["Designation_Short_Name"] + " - " + Session["Sf_HQ"];
        div_code = Session["div_code"].ToString();
        if (Session["div_name"] != null)
        {
            lblHeading.Text = Session["div_name"].ToString();
        }

        if (!Page.IsPostBack)
        {

            //ServerStartTime = DateTime.Now;
            //base.OnPreRender(e);
            //Session["Reset"] = true;
            ////Configuration config = WebConfigurationManager.AppSettings.Get("");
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
                // lblTerritory.Text = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();
                lblRoute.Text = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();
            }

            //if (div_code != "45")
            //{
            //    liOp43.Visible = false;
            //}


            DataSet ds = new DataSet();
            UserLogin ul = new UserLogin();
            ds = ul.MGR_Menu_View_Div(Session["div_code"].ToString());
            if (ds.Tables[0].Rows.Count > 0)
            {
                menu_name = ds.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
            }
            string[] menu;

            menu = menu_name.Split(',');
            foreach (string st in menu)
            {
                validateMenuItem(ul_MGRInf, st);
                validateMenuItem(ul_Act, st);
                validateMenuItem(ul_Mis, st);
                validateMenuItem(ul_Opt, st);

                //if (LiDiv.ID == st)
                //{
                //    LiDiv.Visible = false;
                //}
            }

            if (div_code == "28")
            {
                ulliBill.Visible = false;
                liStck.Visible = true;
            }
            
            if (div_code == "14")
            {
                Lispecial.Visible = true;
            }
            else
            {
                Lispecial.Visible = false;
            }
            if (div_code == "64")
            {
                LiSSHQ.Visible = true;
            }
            if (div_code == "65")
            {
                ulliBill.Visible = false;
                lib1sst.Visible = true;
                lib2ppt.Visible = true;
            }

            if (div_code == "43")
            {
                liOp43.Visible = true;
            }

            if (div_code == "35" || div_code == "47" || div_code == "46")
            {
                //liaimil.Visible = true;
                liMgrOpt8.Visible = false;
                //liaimil123.Visible = true;

            }
            if (div_code == "178" || div_code == "183")
            {
                Li600.Visible = false;
            }

            if (div_code == "5")
            {
                liMgrAct4.Visible = false;
                liMgrAct4_Sbpl.Visible = true;
                li119.Visible = true;
                ulliSales.Visible = true;
                li123.Visible = true;
                Li126.Visible = true;
                li127.Visible = true;
                li10.Visible = true;
            }
            else
            {
                liMgrAct4.Visible = true;
                liMgrAct4_Sbpl.Visible = false;
            }

            if (div_code == "6" || div_code == "7")
            {
                liMGRStatusGalpha.Visible = true;
                livisitdrs.Visible = true;
                ulliPob.Visible = true;
            }
            else
            {
                liMgrAct10.Visible = true;
            }

            if (div_code == "80" || div_code == "81" || div_code == "82" || div_code == "83" || div_code == "84" || div_code == "85" || div_code == "86" || div_code == "87" || div_code == "88" || div_code == "76" || div_code == "53")
            {
                ulliTarget.Visible = false;
                ulliMgrSS.Visible = false;
                ulliBill.Visible = false;
            }
            if (div_code == "8" || div_code == "9")
            {
                liA8.Visible = false;
                limrdrbusaurobindo.Visible = true;
                liMgrAct4.Visible = true;
                liMgrAct4_Sbpl.Visible = false;
                liIn9.Visible = false;
            }
            if (div_code == "45") { Lilisteddr.Visible = true; }
            //if (div_code != "2")
            //{
            //    liIn7.Visible = false;
            //    liIn8.Visible = false;
            //    //liMgrAct8.Visible = false;
            //}
            AdminSetup adm = new AdminSetup();
            dsprim = adm.getSetup_forTargetFix(div_code);
            if (dsprim.Tables[0].Rows.Count > 0)
            {
                if (dsprim.Tables[0].Rows[0]["Primary_Dashboard_Needed"].ToString() == "Y")
                {
                    lipdash.Visible = true;
                }
            }
            DataTable DCExp = new DataTable();
            Distance_calculation Exp = new Distance_calculation();
            DCExp = Exp.MGRstpCntMode(div_code, Session["Designation_Short_Name"].ToString());
            DataTable DCExp1 = new DataTable();
            DCExp1 = Exp.osCalcRwwisestpCnt1(div_code);
            if (div_code != "104")
            {
                //if (div_code == "35")
                //{
                //    limgrsita.Visible = true;
                //}
               // else
                //{
                    if (DCExp.Rows.Count > 0)
                    {
                        if ("1".Equals(DCExp1.Rows[0]["Row_wise_textbox"].ToString()) && "A".Equals(DCExp.Rows[0]["Designation_Mode"].ToString()))
                        {
                            liMGRRWTxt.Visible = true;
                        }
                        else if ("A".Equals(DCExp.Rows[0]["Designation_Mode"].ToString()))
                        {
                            liaimil123.Visible = true;
                        }
                        else if ("SA".Equals(DCExp.Rows[0]["Designation_Mode"].ToString()))
                        {
                            liSemiAuto.Visible = true;
                        }
                        else
                        {
                            lioths.Visible = true;
                        }
                    }
                    else
                    {
                        lioths.Visible = true;
                    }
               // }
            }
            if (div_code == "8" || div_code == "9")
            {
                liaimil123.Visible = false;
                li2.Visible = false;
                liExpMGRAuroBindo.Visible = false;
                liExpMGRAuroBindo2.Visible = true;
                liActEXpAuroBindo.Visible = true;
                liMGRRWTxt.Visible = false;
                liaimil123.Visible = false;
                limgrsita.Visible = false;
                liSemiAuto.Visible = false;
                lioths.Visible = false;
                li3.Visible = false;
            }


            Get_CrmMgr_Status();
        }
    }

    private void Get_CrmMgr_Status()
    {
        SecSale ss = new SecSale();
        DataSet dsCrm = ss.Get_CrmMgr_Status(div_code);
        if (dsCrm.Tables[0].Rows.Count > 0)
        {
            string Status = dsCrm.Tables[0].Rows[0]["Crm_Mgr"].ToString();

            if (Status == "Y" || Status == "M")
            {
                liDrCRMMgr.Visible = true;
                liIn101.Visible = true;
            }
            else if (Status == "A")
            {
                liIn101.Visible = false;
                liDrCRMMgr.Visible = false;
            }
            else
            {
                liDrCRMMgr.Visible = false;
                liIn101.Visible = true;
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
            lblHeading.Text = value;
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
        Response.Redirect(Session["backurl"].ToString());
    }
    protected void btnSend_Click(object sender, EventArgs e)
    {
        AdminSetup adm = new AdminSetup();
        //int iReturn = adm.AddQuery(ddlProb.SelectedItem.Text, txtQuery.Text, div_code, Session["sf_code"].ToString());
        //if (txtQuery.Text != "")
        //{
        //    if (iReturn > 0)
        //    {

        //        // ScriptManager.RegisterStartupScript(this.Page, typeof(System.Web.UI.Page), "ShowEmailPreview", "alert('Send Successfully');", true);

        //    }
        //}
        //ddlProb.SelectedIndex = -1;
        //txtQuery.Text = "";


    }
}