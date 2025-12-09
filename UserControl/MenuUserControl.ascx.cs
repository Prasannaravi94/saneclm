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
public partial class UserControl_MenuUserControl : System.Web.UI.UserControl
{
    string _isErr;
    string _sURL;
    string div_code = string.Empty;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    int time;
    string menu_name = string.Empty;
    DataSet dsdiv = new DataSet();
    DataSet dsSub = new DataSet();
    string sub_id = string.Empty;
    DataSet dsHODivision = new DataSet();
    string Menu_Name2 = string.Empty;
    DataSet dsprim = new DataSet();
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        //LblUser.Text =  Session["Corporate"].ToString();
        if (Session["div_name"] != null)
        {
            lbldivision.Text = Session["div_name"].ToString();

        }
        if (!Page.IsPostBack)
        {
            liOp31.Visible = false;
            liOp32.Visible = false;
            //  ServerStartTime = DateTime.Now;
            //  base.OnPreRender(e);
            //Session["Reset"] = true;
            //ScriptManager.RegisterStartupScript(this, typeof(Page), "OnClientClicking", "noBack()", true);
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
                lblRoute.Text = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();
                lblTerr.Text = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString() + " - Listed Doctor";
            }
            DataSet ds = new DataSet();
            UserLogin ul = new UserLogin();
            ds = ul.Master_Menu_View(Session["HO_ID"].ToString());
            if (ds.Tables[0].Rows.Count > 0)
            {
                menu_name = ds.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
            }
            UserLogin dv = new UserLogin();
            dsSub = dv.Get_Sub_Id(Session["HO_ID"].ToString());
            if (dsSub.Tables[0].Rows.Count > 0)
            {
                sub_id = dsSub.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
            }
            if (sub_id != "0")
            {
                dsHODivision = dv.Master_Menu_View(sub_id);
                if (dsHODivision.Tables[0].Rows.Count > 0)
                {
                    Menu_Name2 = dsHODivision.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                }

            }
            menu_name = menu_name + Menu_Name2;
            string[] menu;

            menu = menu_name.Split(',');
            foreach (string st in menu)
            {
                validateMenuItem(ulMas, st);
                validateMenuItem(ulAct, st);
                validateMenuItem(ulActR, st);
                validateMenuItem(ulmis, st);
                validateMenuItem(ulopt, st);
            }
            if (div_code == "8" || div_code == "9" || div_code == "14")
            {
                lisalstus.Visible = true;
                li91.Visible = false;
            }
            if (div_code == "35" || div_code == "47" || div_code == "46")
            {

                liOp44.Visible = false;

            }
            //if (div_code == "2" || div_code == "3" || div_code == "4")
            //{
            //    ullidigirep.Visible = true;
            //}
            if (div_code == "45") { Lilisteddr.Visible = true; }
            

            li16.Visible = false;
            liAR10.Visible = false;
            li38.Visible = false;
            Li2.Visible = false;

            if (div_code == "5")
            {
                Li97.Visible = true;
                li123.Visible = true;
                li119.Visible = true;
                //li122.Visible = true;
                li124.Visible = true;
                Li110.Visible = true;
                Li120.Visible = true;
                Li116.Visible = true;
                Li99.Visible = true;
                Li101.Visible = true;
                Li103.Visible = true;
                Li105.Visible = true;
                Li114.Visible = true;
                Li112.Visible = true;
                li94.Visible = true;
                li95.Visible = true;
                li96.Visible = true;
                li127.Visible = true;
                li129.Visible = true;
                Li125.Visible = true;
            }
            

            if (div_code == "80" || div_code == "81" || div_code == "82" || div_code == "83" || div_code == "84" || div_code == "85" || div_code == "86" || div_code == "87" || div_code == "88" || div_code == "76" || div_code == "53")
            {

                ulliTask.Visible = false;

                ulliSFE.Visible = true;
                ululSFE.Visible = true;
                lisfeKPI.Visible = true;
            }
            if (div_code == "62")
            {
                ulliTask.Visible = false;
            }
            if(div_code == "10" || div_code == "2" || div_code == "3" || div_code == "11" || div_code == "4")
            {
                li63prd.Visible = false;
                li66cmp.Visible = false;
                li333doc.Visible = false;
            }
            if (div_code == "25" || div_code == "26")
            {
                LiSPS28.Visible = true;
            }
            if (div_code == "64")
            {
                LiSSHQ.Visible = true;
            }
            if (div_code == "28")
            {
                liStck.Visible = true;
            }

            if (div_code == "27" || div_code == "36")
            {
                LocFin.Visible = true;
            }
            if (div_code == "14")
            {
                ulliSamIn.Visible = true;
                ululSamIn.Visible = true;
                liMis25.Visible = true;
                liMis26.Visible = true;
            }

            if (div_code == "17")
            {
                liTown.Visible = true;
            }
            //if (div_code == "23")
            //{
            //    Liicar.Visible = true;
            //}
            //else if (div_code == "104")
            //{
            //    LiExpCib.Visible = true;
            //    Licibles.Visible = true;
            //}
            //else
            {
                Licom.Visible = true;
                LResig.Visible = true;
            }
            if (div_code == "19" || div_code == "20")
            {
                listarea.Visible = true;
            }
            else
            {
                listarea.Visible = true;
            }
            //if (div_code == "104")
            //{
            //    lisbill.Visible = true;
            //    liviwbillS.Visible = true;
            //   // LiExpCib.Visible = true;
            //}
            //else
            {
                lisbill.Visible = false;
                liviwbillS.Visible = false;
               // Licom.Visible = true;
            }
            if (div_code == "149")
            {
                li56.Visible = true;
            }
            if (div_code=="36")
            {
                terr_tag.Visible = true;
            }
            else
            {
                terr_tag.Visible = false;
            }
            //if(div_code == "2")
            //{
            //    Li54.Visible = true;
            //    li44.Visible = false;
            //    Li69.Visible = true;
            //}
            //else
            //{
            //    Li54.Visible = false;
            //    Li69.Visible = false;
            //}

            if (div_code == "6" || div_code == "7")
            {
                liStatusGalpha.Visible = true;
            }
            else
            {
                liAR7.Visible = true;
            }
                UserLogin uu = new UserLogin();
            DataSet dstp = new DataSet();
            dstp = uu.Tp_Auto_Setup_new(div_code);

            if (dstp.Tables[0].Rows.Count > 0)
            {

                if (dstp.Tables[0].Rows[0]["SingleDr_WithMultiplePlan_Required"].ToString() == "0")
                {
                    literrmapp.Visible = false;
                }
                else
                {
                    literrmapp.Visible = true;
                }
            }

            else
            {
                literrmapp.Visible = false;

            }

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
                    //Li84.Visible = true;
                    LiStpReset.Visible = true;
                    
                    ulliSDP.Visible = true;
                }
            }
            if(div_code=="1")
            {
                li83.Visible = true;

            }
            if(div_code == "8" || div_code == "9" || div_code == "14")
            {
                Licom.Visible = false;
                LiexpAurobindo.Visible = true;
                LResig.Visible = false;
                LiExpResigAuro.Visible = true;
                LiConsView.Visible = false;
                LiExpConAuro.Visible = true;
                liprdviewAuro.Visible = true;
                liTertypAuro.Visible = true;
                lipresdet.Visible = true;
                lidrAuro.Visible = true;
                lidrprdAuro.Visible = true;
                liA8.Visible = false;
                liModCnt.Visible = false;
                liModCntAuro.Visible = true;
                limishq.Visible = true;
                liMis1.Visible = false;
            }
            //DataSet stp_needed = new DataSet();
            //AdminSetup aa = new AdminSetup();
            //stp_needed = aa.GetStp_Setup(div_code);
            //if (stp_needed.Tables[0].Rows.Count > 0)
            //{
            //    if (stp_needed.Tables[0].Rows[0]["stp_needed"].ToString() == "Y")
            //    {
                   
            //        //ulliTP7.Visible = true;
            //    }
            //}
            Get_unique();
            //if (div_code != "2")
            //{
            //    liNewUni.Visible = true;
            //    liA1.Visible = false;
            //    liA2.Visible = false;
            //    liOp29.Visible = false;
            //    liOp30.Visible = false;
            //}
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
            string tar_val = dsadmin.Tables[0].Rows[0]["Target_Value"].ToString();

            if (Unique_dr == "Y")
            {
                li40.Visible = true;
                liA1.Visible = false;
                liA2.Visible = false;
                licdr.Visible = true;
                liOp29.Visible = false;
                liOp30.Visible = false;

            }
            else
            {
                li40.Visible = false;
                licdr.Visible = false;

            }
            if (tar_val == "Y")
            {
                TarvsSal.Visible = false;
                //tar_sal_val.Visible = true;
            }
            else
            {
                TarvsSal.Visible = true;
                //tar_sal_val.Visible = false;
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
            //lblHeading.Text = value;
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

    protected void Page_Init(object sender, EventArgs e)
    {
        if (Context.Session != null)
        {
            if (Session.IsNewSession)
            {
                HttpCookie newSessionIdCookie = Request.Cookies["ASP.NET_SessionId"];
                if (newSessionIdCookie != null)
                {
                    string newSessionIdCookieValue = newSessionIdCookie.Value;
                    if (newSessionIdCookieValue != string.Empty)
                    {
                        // This means Session was timed Out and New Session was started
                        Response.Redirect("~/Index.aspx");
                    }
                }
            }
        }
    }

}