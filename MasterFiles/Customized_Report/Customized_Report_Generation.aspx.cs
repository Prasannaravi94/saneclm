using DBase_EReport;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Script.Serialization;
using System.Web.UI;
public partial class MasterFiles_Customized_Report_Customized_Report_Generation : System.Web.UI.Page
{
    string div_code = string.Empty;
    DataSet dsSalesForce = new DataSet();
    string strSf_Code = string.Empty;
    DataTable dtListed = null;
    DataSet dsListedDR = null;
    string sfCode = string.Empty;
    SqlConnection con = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();

        if (!Page.IsPostBack)
        {
            // FillName();

            head2.InnerText = "Customized Report - " + Request.QueryString["Report_Name"].ToString();
            FillCatIn();
            FillCat();
            Fillvisit();
            Filladh();
            FillCls();
            FillFeed();
            FillCamp();
            FillSpecA();
            FillExp();
            FillBrand();

            FillLeave();
            FillcheckboxLst();
        }
    }
    //private void FillName()
    //{
    //    DB_EReporting db = new DB_EReporting();
    //    string strQry = " SELECT Sl_No,Report_Name FROM  Custom_Report_Name " +
    //                 " WHERE Active_Flag=0 AND Division_Code= '" + div_code + "' " +
    //                 " ORDER BY Report_Name";
    //    DataSet ds = db.Exec_DataSet(strQry);
    //    if (ds.Tables[0].Rows.Count > 0)
    //    {
    //        ddlName.DataValueField = "Sl_No";
    //        ddlName.DataTextField = "Report_Name";
    //        ddlName.DataSource = ds;
    //        ddlName.DataBind();
    //        ddlName.Items.Insert(0, new ListItem("---Select---", "0"));
    //    }


    //}
    private void FillcheckboxLst()
    {
        DB_EReporting db = new DB_EReporting();
        string strQry = " SELECT Sl_No,Custom_Report_Name,Sub_Head_Parameter_Code,Main_Head_Sl_No,Sub_Head_parameter_Name FROM Custom_Report_Generation WHERE custom_Report_Name_Sl_No='" + Request.QueryString["Sl_No"].ToString().Trim() + "' " +
                     " and  Division_Code= '" + div_code + "'   ";

        DataSet ds = db.Exec_DataSet(strQry);
        if (ds.Tables[0].Rows.Count > 0)
        {
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                if ("1".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {

                    string[] head1;

                    if (ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString() != "")
                    {
                        int iIndex = -1;
                        head1 = ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString().Split('/');
                        foreach (string st in head1)
                        {
                            for (iIndex = 0; iIndex < chkWork.Items.Count; iIndex++)
                            {
                                if (st == chkWork.Items[iIndex].Value)
                                {
                                    chkWork.Items[iIndex].Selected = true;
                                    chkWork.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    // chkNil.Checked = false;

                                }
                            }
                        }

                    }

                }

                else if ("2".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {


                    string[] head2;

                    if (ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString() != "")
                    {
                        int iIndex = -1;
                        head2 = ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString().Split('/');
                        foreach (string st in head2)
                        {
                            for (iIndex = 0; iIndex < chkMaster.Items.Count; iIndex++)
                            {
                                if (st == chkMaster.Items[iIndex].Value)
                                {
                                    chkMaster.Items[iIndex].Selected = true;
                                    chkMaster.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    // chkNil.Checked = false;

                                }
                            }
                        }

                    }
                }
                else if ("3".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {
                    string[] head3;

                    if (ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString() != "")
                    {
                        int iIndex = -1;
                        head3 = ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString().Split('/');
                        foreach (string st in head3)
                        {
                            for (iIndex = 0; iIndex < chklst.Items.Count; iIndex++)
                            {
                                if (st == chklst.Items[iIndex].Value)
                                {
                                    chklst.Items[iIndex].Selected = true;
                                    chklst.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    // chkNil.Checked = false;

                                }
                            }
                        }

                    }
                }
                else if ("4".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {
                    string[] head3;

                    if (ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString() != "")
                    {
                        int iIndex = -1;
                        head3 = ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString().Split('/');
                        foreach (string st in head3)
                        {
                            for (iIndex = 0; iIndex < chkchem.Items.Count; iIndex++)
                            {
                                if (st == chkchem.Items[iIndex].Value)
                                {
                                    chkchem.Items[iIndex].Selected = true;
                                    chkchem.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    // chkNil.Checked = false;

                                }
                            }
                        }

                    }
                }
                else if ("5".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {
                    string[] head3;

                    if (ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString() != "")
                    {
                        int iIndex = -1;
                        head3 = ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString().Split('/');
                        foreach (string st in head3)
                        {
                            for (iIndex = 0; iIndex < chkUnlst.Items.Count; iIndex++)
                            {
                                if (st == chkUnlst.Items[iIndex].Value)
                                {
                                    chkUnlst.Items[iIndex].Selected = true;
                                    chkUnlst.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    // chkNil.Checked = false;

                                }
                            }
                        }

                    }
                }
                else if ("6".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {
                    string[] head3;

                    if (ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString() != "")
                    {
                        int iIndex = -1;
                        head3 = ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString().Split('/');
                        foreach (string st in head3)
                        {
                            for (iIndex = 0; iIndex < chklstun.Items.Count; iIndex++)
                            {
                                if (st == chklstun.Items[iIndex].Value)
                                {
                                    chklstun.Items[iIndex].Selected = true;
                                    chklstun.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    // chkNil.Checked = false;

                                }
                            }
                        }

                    }
                }
                else if ("7".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {
                    string[] head3;

                    if (ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString() != "")
                    {
                        int iIndex = -1;
                        head3 = ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString().Split('/');
                        foreach (string st in head3)
                        {
                            for (iIndex = 0; iIndex < chkJoint.Items.Count; iIndex++)
                            {
                                if (st == chkJoint.Items[iIndex].Value)
                                {
                                    chkJoint.Items[iIndex].Selected = true;
                                    chkJoint.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    // chkNil.Checked = false;

                                }
                            }
                        }

                    }
                }
                else if ("8".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {
                    string[] head3;

                    if (ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString() != "")
                    {
                        int iIndex = -1;
                        head3 = ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString().Split('/');
                        foreach (string st in head3)
                        {
                            for (iIndex = 0; iIndex < chkCat.Items.Count; iIndex++)
                            {
                                if (st == chkCat.Items[iIndex].Value)
                                {
                                    chkCat.Items[iIndex].Selected = true;
                                    chkCat.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    // chkNil.Checked = false;

                                }
                            }
                        }

                    }
                }
                else if ("9".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {
                    string[] head3;

                    if (ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString() != "")
                    {
                        int iIndex = -1;
                        head3 = ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString().Split('/');
                        foreach (string st in head3)
                        {
                            for (iIndex = 0; iIndex < chkvisit.Items.Count; iIndex++)
                            {
                                if (st == chkvisit.Items[iIndex].Value)
                                {
                                    chkvisit.Items[iIndex].Selected = true;
                                    chkvisit.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    // chkNil.Checked = false;

                                }
                            }
                        }

                    }
                }
                else if ("10".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {
                    string[] head3;

                    if (ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString() != "")
                    {
                        int iIndex = -1;
                        head3 = ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString().Split('/');
                        foreach (string st in head3)
                        {
                            for (iIndex = 0; iIndex < chkcatin.Items.Count; iIndex++)
                            {
                                if (st == chkcatin.Items[iIndex].Value)
                                {
                                    chkcatin.Items[iIndex].Selected = true;
                                    chkcatin.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    // chkNil.Checked = false;

                                }
                            }
                        }

                    }
                }
                else if ("11".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()) || "12".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {
                    string[] head3;

                    if (ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString() != "")
                    {
                        int iIndex = -1;
                        head3 = ds.Tables[0].Rows[i]["Sub_Head_parameter_Name"].ToString().Split('/');
                        foreach (string st in head3)
                        {
                            for (iIndex = 0; iIndex < chkcatvisit.Items.Count; iIndex++)
                            {
                                if (st + " <img src='../../Images/12_eye.png'  width='20px'/>" == chkcatvisit.Items[iIndex].Text)
                                {
                                    chkcatvisit.Items[iIndex].Selected = true;
                                    chkcatvisit.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    // chkNil.Checked = false;

                                }
                            }
                        }

                    }
                }
                else if ("13".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()) || "14".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()) || "15".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {
                    string[] head3;

                    if (ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString() != "")
                    {
                        int iIndex = -1;
                        head3 = ds.Tables[0].Rows[i]["Sub_Head_parameter_Name"].ToString().Split('/');
                        foreach (string st in head3)
                        {
                            for (iIndex = 0; iIndex < chkadh.Items.Count; iIndex++)
                            {
                                if (st == chkadh.Items[iIndex].Text)
                                {
                                    chkadh.Items[iIndex].Selected = true;
                                    chkadh.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    // chkNil.Checked = false;

                                }
                            }
                        }

                    }
                }
                else if ("16".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {
                    string[] head3;

                    if (ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString() != "")
                    {
                        int iIndex = -1;
                        head3 = ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString().Split('/');
                        foreach (string st in head3)
                        {
                            for (iIndex = 0; iIndex < ChkCall.Items.Count; iIndex++)
                            {
                                if (st == ChkCall.Items[iIndex].Value)
                                {
                                    ChkCall.Items[iIndex].Selected = true;
                                    ChkCall.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");


                                }
                            }
                        }

                    }
                }
                else if ("17".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()) || "18".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()) || "19".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()) || "20".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {
                    string[] head3;

                    if (ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString() != "")
                    {
                        int iIndex = -1;
                        head3 = ds.Tables[0].Rows[i]["Sub_Head_parameter_Name"].ToString().Split('/');
                        foreach (string st in head3)
                        {
                            for (iIndex = 0; iIndex < chkCls.Items.Count; iIndex++)
                            {
                                if (st + " <img src='../../Images/12_eye.png'  width='20px'/>" == chkCls.Items[iIndex].Text)
                                {
                                    chkCls.Items[iIndex].Selected = true;
                                    chkCls.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");


                                }
                            }
                        }

                    }
                }
                else if ("21".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()) || "22".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()) || "23".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()) || "24".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()) || "25".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {
                    string[] head3;
                    string[] spe;
                    if (ds.Tables[0].Rows[i]["Sub_Head_parameter_Name"].ToString() != "")
                    {
                        int iIndex = -1;
                        head3 = ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString().Split('/');
                        spe = ds.Tables[0].Rows[i]["Sub_Head_parameter_Name"].ToString().Split('/');
                        foreach (string d in head3)
                        {
                            for (iIndex = 0; iIndex < lstSpecA.Items.Count; iIndex++)
                            {
                                if (d == lstSpecA.Items[iIndex].Value)
                                {
                                    lstSpecA.Items[iIndex].Selected = true;
                                    //   chkCls.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");


                                }
                            }
                        }
                        foreach (string st in spe)
                        {
                           
                            for (iIndex = 0; iIndex < ChkSpecA.Items.Count; iIndex++)
                            {
                                if (st.Contains("List"))
                                {
                                    if ("List <img src='../../Images/12_eye.png'  width='20px'/>" == ChkSpecA.Items[iIndex].Text)
                                    {
                                        ChkSpecA.Items[iIndex].Selected = true;
                                        ChkSpecA.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    }
                                }
                                else if (st.Contains("Met"))
                                {
                                    if ("Met <img src='../../Images/12_eye.png'  width='20px'/>" == ChkSpecA.Items[iIndex].Text)
                                    {
                                        ChkSpecA.Items[iIndex].Selected = true;
                                        ChkSpecA.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    }
                                }
                                else if (st.Contains("Seen"))
                                {
                                    if ("Seen <img src='../../Images/12_eye.png'  width='20px'/>" == ChkSpecA.Items[iIndex].Text)
                                    {
                                        ChkSpecA.Items[iIndex].Selected = true;
                                        ChkSpecA.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    }
                                }
                                else if (st.Contains("Missed"))
                                {
                                    if ("Missed" == ChkSpecA.Items[iIndex].Text)
                                    {
                                        ChkSpecA.Items[iIndex].Selected = true;
                                        ChkSpecA.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    }
                                }
                                else if (st.Contains("Coverage(%)"))
                                {
                                    if ("Coverage(%)" == ChkSpecA.Items[iIndex].Text)
                                    {
                                        ChkSpecA.Items[iIndex].Selected = true;
                                        ChkSpecA.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    }
                                }
                            }
                        }
                    }


                }
                else if ("26".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()) || "27".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()) || "28".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()) || "29".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()) || "30".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {
                    string[] head3;
                    string[] camp;
                    if (ds.Tables[0].Rows[i]["Sub_Head_parameter_Name"].ToString() != "")
                    {
                        int iIndex = -1;
                        head3 = ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString().Split('/');
                        camp = ds.Tables[0].Rows[i]["Sub_Head_parameter_Name"].ToString().Split('/');
                        foreach (string d in head3)
                        {
                            for (iIndex = 0; iIndex < lstcamp.Items.Count; iIndex++)
                            {
                                if (d == lstcamp.Items[iIndex].Value)
                                {
                                    lstcamp.Items[iIndex].Selected = true;
                                    //   chkCls.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");


                                }
                            }
                        }
                        foreach (string st in camp)
                        {
                            for (iIndex = 0; iIndex < Chkcamp.Items.Count; iIndex++)
                            {
                                if (st.Contains("List"))
                                {
                                    if ("List <img src='../../Images/12_eye.png'  width='20px'/>" == Chkcamp.Items[iIndex].Text)
                                    {
                                        Chkcamp.Items[iIndex].Selected = true;
                                        Chkcamp.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    }
                                }
                                else if (st.Contains("Met"))
                                {
                                    if ("Met <img src='../../Images/12_eye.png'  width='20px'/>" == Chkcamp.Items[iIndex].Text)
                                    {
                                        Chkcamp.Items[iIndex].Selected = true;
                                        Chkcamp.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    }
                                }
                                else if (st.Contains("Seen"))
                                {
                                    if ("Seen <img src='../../Images/12_eye.png'  width='20px'/>" == Chkcamp.Items[iIndex].Text)
                                    {
                                        Chkcamp.Items[iIndex].Selected = true;
                                        Chkcamp.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    }
                                }
                                else if (st.Contains("Missed"))
                                {
                                    if ("Missed" == Chkcamp.Items[iIndex].Text)
                                    {
                                        Chkcamp.Items[iIndex].Selected = true;
                                        Chkcamp.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    }
                                }
                                else if (st.Contains("Coverage(%)"))
                                {
                                    if ("Coverage(%)" == Chkcamp.Items[iIndex].Text)
                                    {
                                        Chkcamp.Items[iIndex].Selected = true;
                                        Chkcamp.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    }
                                }
                            }
                        }
                    }


                }
                else if ("31".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()) || "32".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()) )
                {
                    string[] head3;
                    string[] Exposure;
                    if (ds.Tables[0].Rows[i]["Sub_Head_parameter_Name"].ToString() != "")
                    {
                        int iIndex = -1;
                        head3 = ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString().Split('/');
                        Exposure = ds.Tables[0].Rows[i]["Sub_Head_parameter_Name"].ToString().Split('/');
                        foreach (string d in head3)
                        {
                            for (iIndex = 0; iIndex < lstExp.Items.Count; iIndex++)
                            {
                                if (d == lstExp.Items[iIndex].Value)
                                {
                                    lstExp.Items[iIndex].Selected = true;
                                    //   chkCls.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");


                                }
                            }
                        }
                        foreach (string st in Exposure)
                        {
                            for (iIndex = 0; iIndex < ChkExposure.Items.Count; iIndex++)
                            {
                                if (st.Contains("Detailing Drs"))
                                {
                                    if ("No. of Detailing Drs <img src='../../Images/12_eye.png'  width='20px'/>" == ChkExposure.Items[iIndex].Text)
                                    {
                                        ChkExposure.Items[iIndex].Selected = true;
                                        ChkExposure.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    }
                                }
                                else if (st.Contains("Rx Drs"))
                                {
                                    if ("No. of Rx Drs" == ChkExposure.Items[iIndex].Text)
                                    {
                                        ChkExposure.Items[iIndex].Selected = true;
                                        ChkExposure.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    }
                                }
                              
                            }
                        }
                    }


                }
                else if ("33".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {
                    string[] head3;

                    if (ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString() != "")
                    {
                        int iIndex = -1;
                        head3 = ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString().Split('/');
                        foreach (string st in head3)
                        {
                            for (iIndex = 0; iIndex < lstBrand.Items.Count; iIndex++)
                            {
                                if (st == lstBrand.Items[iIndex].Value)
                                {
                                    lstBrand.Items[iIndex].Selected = true;
                                    lstBrand.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    // chkNil.Checked = false;

                                }
                            }
                        }

                    }

                }
                else if ("34".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {
                    string[] head3;

                    if (ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString() != "")
                    {
                        int iIndex = -1;
                        head3 = ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString().Split('/');
                        foreach (string st in head3)
                        {
                            for (iIndex = 0; iIndex < ChkCore.Items.Count; iIndex++)
                            {
                                if (st == ChkCore.Items[iIndex].Value)
                                {
                                    ChkCore.Items[iIndex].Selected = true;
                                    ChkCore.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    // chkNil.Checked = false;

                                }
                            }
                        }

                    }

                }
                else if ("35".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {
                    string[] head3;

                    if (ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString() != "")
                    {
                        int iIndex = -1;
                        head3 = ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString().Split('/');
                        foreach (string st in head3)
                        {
                            for (iIndex = 0; iIndex < lstFeed.Items.Count; iIndex++)
                            {
                                if (st == lstFeed.Items[iIndex].Value)
                                {
                                    lstFeed.Items[iIndex].Selected = true;
                                    lstFeed.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    // chkNil.Checked = false;

                                }
                            }
                        }

                    }

                }
                else if ("36".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {
                    string[] head3;

                    if (ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString() != "")
                    {
                        int iIndex = -1;
                        head3 = ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString().Split('/');
                        foreach (string st in head3)
                        {
                            for (iIndex = 0; iIndex < chkSample.Items.Count; iIndex++)
                            {
                                if (st == chkSample.Items[iIndex].Value)
                                {
                                    chkSample.Items[iIndex].Selected = true;
                                    chkSample.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    // chkNil.Checked = false;

                                }
                            }
                        }

                    }

                }
                
                else if ("37".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {
                    string[] head3;

                    if (ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString() != "")
                    {
                        int iIndex = -1;
                        head3 = ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString().Split('/');
                        foreach (string st in head3)
                        {
                            for (iIndex = 0; iIndex < chktp.Items.Count; iIndex++)
                            {
                                if (st == chktp.Items[iIndex].Value)
                                {
                                    chktp.Items[iIndex].Selected = true;
                                    chktp.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    // chkNil.Checked = false;

                                }
                            }
                        }

                    }

                }
                else if ("38".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {
                    string[] head3;

                    if (ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString() != "")
                    {
                        int iIndex = -1;
                        head3 = ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString().Split('/');
                        foreach (string st in head3)
                        {
                            for (iIndex = 0; iIndex < chkexp.Items.Count; iIndex++)
                            {
                                if (st == chkexp.Items[iIndex].Value)
                                {
                                    chkexp.Items[iIndex].Selected = true;
                                    chkexp.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    // chkNil.Checked = false;

                                }
                            }
                        }

                    }

                }
                else if ("39".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()) || "40".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {
                    string[] head3;

                    if (ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString() != "")
                    {
                        int iIndex = -1;
                        head3 = ds.Tables[0].Rows[i]["Sub_Head_parameter_Name"].ToString().Split('/');
                        foreach (string st in head3)
                        {
                            for (iIndex = 0; iIndex < ChkLeave.Items.Count; iIndex++)
                            {
                                //if (st == ChkLeave.Items[iIndex].Text)
                                //{
                                //    ChkLeave.Items[iIndex].Selected = true;
                                //    ChkLeave.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                  
                                //}
                                if (st.Contains("Eligibility"))
                                {
                                    if (st == ChkLeave.Items[iIndex].Text)
                                    {
                                        ChkLeave.Items[iIndex].Selected = true;
                                        ChkLeave.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    }
                                }
                                else if (st.Contains("Taken"))
                                {
                                    if (st + " <img src='../../Images/12_eye.png'  width='20px'/>" == ChkLeave.Items[iIndex].Text)
                                    {
                                        ChkLeave.Items[iIndex].Selected = true;
                                        ChkLeave.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                    }
                                }

                            }
                        }

                    }
                }
                else if ("41".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {
                    string[] head3;

                    if (ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString() != "")
                    {
                        int iIndex = -1;
                        head3 = ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString().Split('/');
                        foreach (string st in head3)
                        {
                            for (iIndex = 0; iIndex < ChkTarget.Items.Count; iIndex++)
                            {
                                if (st == ChkTarget.Items[iIndex].Value)
                                {
                                    ChkTarget.Items[iIndex].Selected = true;
                                    ChkTarget.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");
                                  
                                }
                            }
                        }

                    }

                }
                else if ("42".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {
                    string[] head3;

                    if (ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString() != "")
                    {
                        int iIndex = -1;
                        head3 = ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString().Split('/');
                        foreach (string st in head3)
                        {
                            for (iIndex = 0; iIndex < chkmiss.Items.Count; iIndex++)
                            {
                                if (st == chkmiss.Items[iIndex].Value)
                                {
                                    chkmiss.Items[iIndex].Selected = true;
                                    chkmiss.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");

                                }
                            }
                        }

                    }

                }
                else if ("43".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {
                    string[] head3;

                    if (ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString() != "")
                    {
                        int iIndex = -1;
                        head3 = ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString().Split('/');
                        foreach (string st in head3)
                        {
                            for (iIndex = 0; iIndex < ChkRCPA.Items.Count; iIndex++)
                            {
                                if (st == ChkRCPA.Items[iIndex].Value)
                                {
                                    ChkRCPA.Items[iIndex].Selected = true;
                                    ChkRCPA.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");

                                }
                            }
                        }

                    }

                }
                else if ("44".Equals(ds.Tables[0].Rows[i]["Main_Head_Sl_No"].ToString()))
                {
                    string[] head3;

                    if (ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString() != "")
                    {
                        int iIndex = -1;
                        head3 = ds.Tables[0].Rows[i]["Sub_Head_Parameter_Code"].ToString().Split('/');
                        foreach (string st in head3)
                        {
                            for (iIndex = 0; iIndex < ChkQuiz.Items.Count; iIndex++)
                            {
                                if (st == ChkQuiz.Items[iIndex].Value)
                                {
                                    ChkQuiz.Items[iIndex].Selected = true;
                                    ChkQuiz.Items[iIndex].Attributes.Add("style", "background-color: lightcyan; font-weight:Bold");

                                }
                            }
                        }

                    }

                }
            }
        }
    }
    private void FillCat()
    {
        DB_EReporting db = new DB_EReporting();
        string strQry = " SELECT cast(Doc_Cat_Code as varchar) Doc_Cat_Code,Doc_Cat_Name + ' Coverage(%)' as Doc_Cat_Name,No_of_visit FROM  Mas_Doctor_Category " +
                     " WHERE Doc_Cat_Active_Flag=0 AND Division_Code= '" + div_code + "' " +
                     " ORDER BY Doc_Cat_Code";
        DataSet dscat = db.Exec_DataSet(strQry);
        if (dscat.Tables[0].Rows.Count > 0)
        {
            chkCat.DataValueField = "Doc_Cat_Code";
            chkCat.DataTextField = "Doc_Cat_Name";
            chkCat.DataSource = dscat;
            chkCat.DataBind();
        }

    }
    private void FillCatIn()
    {
        DB_EReporting db = new DB_EReporting();
        string strQry = " SELECT cast(Doc_Cat_Code as varchar) Doc_Cat_Code,Doc_Cat_Name + ' List <img src=''../../Images/12_eye.png''  width=''20px''/>' as Doc_Cat_Name,No_of_visit FROM  Mas_Doctor_Category " +
                     " WHERE Doc_Cat_Active_Flag=0 AND Division_Code= '" + div_code + "' " +
                     " ORDER BY Doc_Cat_Code";
        DataSet dscati = db.Exec_DataSet(strQry);
        if (dscati.Tables[0].Rows.Count > 0)
        {
            chkcatin.DataValueField = "Doc_Cat_Code";
            chkcatin.DataTextField = "Doc_Cat_Name";
            chkcatin.DataSource = dscati;
            chkcatin.DataBind();
        }

    }
    private void Fillvisit()
    {
        DB_EReporting db = new DB_EReporting();
        string strQry = " SELECT cast(Doc_Cat_Code as varchar) Doc_Cat_Code,Doc_Cat_Name + ' Met <img src=''../../Images/12_eye.png''  width=''20px''/>' as Doc_Cat_Name,No_of_visit,'1' as a FROM  Mas_Doctor_Category " +
                     " WHERE Doc_Cat_Active_Flag=0 AND Division_Code= '" + div_code + "' " +
                     " union all" +
                     " SELECT cast(Doc_Cat_Code as varchar) Doc_Cat_Code,Doc_Cat_Name + ' Seen <img src=''../../Images/12_eye.png''  width=''20px''/>' as Doc_Cat_Name,No_of_visit,'2' as a FROM  Mas_Doctor_Category " +
                     " WHERE Doc_Cat_Active_Flag=0 AND Division_Code= '" + div_code + "' " +
                      " ORDER BY Doc_Cat_Code,a";
        DataSet dscatv = db.Exec_DataSet(strQry);
        if (dscatv.Tables[0].Rows.Count > 0)
        {
            chkcatvisit.DataValueField = "Doc_Cat_Code";
            chkcatvisit.DataTextField = "Doc_Cat_Name";
            chkcatvisit.DataSource = dscatv;
            chkcatvisit.DataBind();
        }

    }
    private void Filladh()
    {
        DB_EReporting db = new DB_EReporting();
        string strQry = " SELECT cast(Doc_Cat_Code as varchar) Doc_Cat_Code,Doc_Cat_Name + ' Met ('+ cast(No_of_visit as varchar)+ ' times )'  as Doc_Cat_Name,No_of_visit,'1' as a FROM  Mas_Doctor_Category " +
                     " WHERE Doc_Cat_Active_Flag=0 AND Division_Code= '" + div_code + "' " +
                     " union all" +
                     " SELECT cast(Doc_Cat_Code as varchar) Doc_Cat_Code,Doc_Cat_Name + ' Coverage' as Doc_Cat_Name,No_of_visit,'2' as a FROM  Mas_Doctor_Category " +
                     " WHERE Doc_Cat_Active_Flag=0 AND Division_Code= '" + div_code + "' " +
                   " union all" +
                 " SELECT cast(Doc_Cat_Code as varchar) Doc_Cat_Code,Doc_Cat_Name + ' Missed' as Doc_Cat_Name,No_of_visit,'3' as a FROM  Mas_Doctor_Category " +
                 " WHERE Doc_Cat_Active_Flag=0 AND Division_Code= '" + div_code + "' order by  Doc_Cat_Code,a ";
        DataSet dscata = db.Exec_DataSet(strQry);
        if (dscata.Tables[0].Rows.Count > 0)
        {
            chkadh.DataValueField = "Doc_Cat_Code";
            chkadh.DataTextField = "Doc_Cat_Name";
            chkadh.DataSource = dscata;
            chkadh.DataBind();
        }

    }
    private void FillCls()
    {
        DB_EReporting db = new DB_EReporting();
        string strQry = " SELECT cast(Doc_ClsCode as varchar)  Doc_ClsCode,Doc_ClsName + ' List <img src=''../../Images/12_eye.png''  width=''20px''/>' as Doc_ClsName,No_of_visit,'1' as a FROM  Mas_Doc_Class " +
                     " WHERE Doc_Cls_ActiveFlag=0 AND Division_Code= '" + div_code + "' " +
                       " union all" +
                     " SELECT cast(Doc_ClsCode as varchar) Doc_ClsCode,Doc_ClsName + ' Met <img src=''../../Images/12_eye.png''  width=''20px''/>' as Doc_ClsName,No_of_visit,'2' as a FROM  Mas_Doc_Class " +
                     " WHERE Doc_Cls_ActiveFlag=0 AND Division_Code= '" + div_code + "'" +
                       " union all" +
                     " SELECT cast(Doc_ClsCode as varchar) Doc_ClsCode,Doc_ClsName + ' Seen <img src=''../../Images/12_eye.png''  width=''20px''/>' as Doc_ClsName,No_of_visit,'3' as a FROM  Mas_Doc_Class " +
                     " WHERE Doc_Cls_ActiveFlag=0 AND Division_Code= '" + div_code + "'" +
                     " union all" +
                     " SELECT cast(Doc_ClsCode as varchar) Doc_ClsCode,Doc_ClsName + ' Coverage' as Doc_ClsName,No_of_visit,'4' as a FROM  Mas_Doc_Class " +
                     " WHERE Doc_Cls_ActiveFlag=0 AND Division_Code= '" + div_code + "' order by  Doc_ClsCode,a";
        DataSet dscls = db.Exec_DataSet(strQry);
        if (dscls.Tables[0].Rows.Count > 0)
        {
            chkCls.DataValueField = "Doc_ClsCode";
            chkCls.DataTextField = "Doc_ClsName";
            chkCls.DataSource = dscls;
            chkCls.DataBind();
        }

    }
    private void FillFeed()
    {
        DB_EReporting db = new DB_EReporting();
        string strQry = " select cast(Feedback_Id as varchar) Feedback_Id,Feedback_Content,Division_Code,Act_Flag from Mas_App_CallFeedback " +
                        " where Division_Code='" + div_code + "' and Act_Flag=0 order by Feedback_Id";
        DataSet dsFeed = db.Exec_DataSet(strQry);
        if (dsFeed.Tables[0].Rows.Count > 0)
        {
            lstFeed.DataValueField = "Feedback_Id";
            lstFeed.DataTextField = "Feedback_Content";
            lstFeed.DataSource = dsFeed;
            lstFeed.DataBind();
        }

    }
    private void FillCamp()
    {
        DB_EReporting db = new DB_EReporting();
        string strQry = " select cast(Doc_SubCatCode as varchar) Doc_SubCatCode,Doc_SubCatName,Division_Code from Mas_Doc_SubCategory " +
                        " where Division_Code='" + div_code + "' and Doc_SubCat_ActiveFlag=0 order by Doc_SubCatCode";
        DataSet dscamp = db.Exec_DataSet(strQry);
        if (dscamp.Tables[0].Rows.Count > 0)
        {
            lstcamp.DataValueField = "Doc_SubCatCode";
            lstcamp.DataTextField = "Doc_SubCatName";
            lstcamp.DataSource = dscamp;
            lstcamp.DataBind();
        }

    }
    private void FillSpecA()
    {
        DB_EReporting db = new DB_EReporting();
        string strQry = " select cast(Doc_Special_Code as varchar) Doc_Special_Code,Doc_Special_SName,Division_Code from Mas_Doctor_Speciality " +
                        " where Division_Code='" + div_code + "' and Doc_Special_Active_Flag=0 order by Doc_Special_Code";
        DataSet dsspec = db.Exec_DataSet(strQry);
        if (dsspec.Tables[0].Rows.Count > 0)
        {
            lstSpecA.DataValueField = "Doc_Special_Code";
            lstSpecA.DataTextField = "Doc_Special_SName";
            lstSpecA.DataSource = dsspec;
            lstSpecA.DataBind();
        }

    }
    private void FillExp()
    {
        DB_EReporting db = new DB_EReporting();
        string strQry = " select cast(Product_Code_SlNo as varchar) Product_Code_SlNo,Product_Detail_Name,Division_Code from Mas_Product_Detail " +
                         " where Division_Code='" + div_code + "' and Product_Active_Flag=0 order by Product_Code_SlNo";
        DataSet dss = db.Exec_DataSet(strQry);
        if (dss.Tables[0].Rows.Count > 0)
        {
            lstExp.DataValueField = "Product_Code_SlNo";
            lstExp.DataTextField = "Product_Detail_Name";
            lstExp.DataSource = dss;
            lstExp.DataBind();
        }

    }
    private void FillBrand()
    {
        DB_EReporting db = new DB_EReporting();
        string strQry = " select cast(Product_Brd_Code as varchar) Product_Brd_Code,Product_Brd_Name,Division_Code from Mas_Product_Brand " +
                        " where Division_Code='" + div_code + "' and Product_Brd_Active_Flag=0 order by Product_Brd_Code";
        DataSet dss = db.Exec_DataSet(strQry);
        if (dss.Tables[0].Rows.Count > 0)
        {
            lstBrand.DataValueField = "Product_Brd_Code";
            lstBrand.DataTextField = "Product_Brd_Name";
            lstBrand.DataSource = dss;
            lstBrand.DataBind();
        }

    }
    private void FillLeave()
    {
        DB_EReporting db = new DB_EReporting();
        string strQry = " SELECT cast(Leave_code  as varchar) Leave_code,Leave_SName + ' Eligibility'  as Leave_SName,'1' as 'ord' FROM  mas_Leave_Type " +
                     " WHERE Active_Flag=0 AND Division_Code= '" + div_code + "' " +
                     " union all" +
                     " SELECT cast(Leave_code  as varchar) Leave_code,Leave_SName + ' Taken <img src=''../../Images/12_eye.png''  width=''20px''/>' as Leave_SName,'2' as 'ord' FROM  mas_Leave_Type " +
                     " WHERE Active_Flag=0 AND Division_Code= '" + div_code + "' order by ord,Leave_code";
        DataSet dsLeave = db.Exec_DataSet(strQry);
        if (dsLeave.Tables[0].Rows.Count > 0)
        {
            ChkLeave.DataValueField = "Leave_code";
            ChkLeave.DataTextField = "Leave_SName";
            ChkLeave.DataSource = dsLeave;
            ChkLeave.DataBind();
        }

    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        string work_names = string.Empty;
        string work_code = string.Empty;
        string mas_names = string.Empty;
        string mas_code = string.Empty;
        string lst_names = string.Empty;
        string lst_code = string.Empty;
        string chem_names = string.Empty;
        string chem_code = string.Empty;
        string unlst_names = string.Empty;
        string unlst_code = string.Empty;
        string lstunlst_names = string.Empty;
        string lstunlst_code = string.Empty;

        string jw_names = string.Empty;
        string jw_code = string.Empty;
        string cati_names = string.Empty;
        string cati_code = string.Empty;
        string cat_names = string.Empty;
        string cat_code = string.Empty;
        string visit_code = string.Empty;
        string visit_names = string.Empty;
        string visitc_code = string.Empty;
        string visitc_names = string.Empty;
        string catv_code = string.Empty;
        string catv_names = string.Empty;
        string adh_names = string.Empty;
        string adh_code = string.Empty;
        string Report_id = string.Empty;
        string url = string.Empty;
        string menu_id = string.Empty;

        string cats_code = string.Empty;
        string cats_names = string.Empty;
        string catc_code = string.Empty;
        string catc_names = string.Empty;
        string adh_Cov = string.Empty;
        string adh_Cov_code = string.Empty;
        string adh_miss = string.Empty;
        string adh_miss_code = string.Empty;

        string call_type_code = string.Empty;
        string call_type_name = string.Empty;
        string cls_lst_code = string.Empty;
        string cls_lst_name = string.Empty;
        string cls_met_code = string.Empty;
        string cls_met_name = string.Empty;
        string cls_seen_code = string.Empty;
        string cls_seen_name = string.Empty;
        string cls_cov_code = string.Empty;
        string cls_cov_name = string.Empty;

        string SpecA_Code = string.Empty;
        string SpecA_Name = string.Empty;

        string core_lst_code = string.Empty;
        string core_lst_name = string.Empty;
        string core_met_code = string.Empty;
        string core_met_name = string.Empty;
        string core_seen_code = string.Empty;
        string core_seen_name = string.Empty;
        string core_cov_code = string.Empty;
        string core_cov_name = string.Empty;

        string core_miss_code = string.Empty;
        string core_miss_name = string.Empty;

        string sample_code = string.Empty;
        string sample_name = string.Empty;
        string tp_code = string.Empty;
        string tp_name = string.Empty;
        string exp_code = string.Empty;
        string exp_name = string.Empty;
        string leave_eli_code = string.Empty;
        string leave_eli_name = string.Empty;
        string leave_tak_code = string.Empty;
        string leave_tak_name = string.Empty;
        string target_code = string.Empty;
        string target_name = string.Empty;
        string miss_code = string.Empty;
        string miss_name = string.Empty;
        string rcpa_code = string.Empty;
        string rcpa_name = string.Empty;
        string quiz_code = string.Empty;
        string quiz_name = string.Empty;
        using (SqlConnection connection = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString))
        {
            connection.Open();

            SqlCommand command = connection.CreateCommand();
            SqlTransaction transaction;

            // Start a local transaction.
            transaction = connection.BeginTransaction("SampleTransaction");


            command.Connection = connection;
            command.Transaction = transaction;

            try
            {
                command.CommandText = " Delete from Custom_Report_Generation where Custom_Report_Name_Sl_No='" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "'";
                command.ExecuteNonQuery();

               
                for (int i = 0; i < chkWork.Items.Count; i++)
                {
                    if (chkWork.Items[i].Selected == true)
                    {

                        work_names += chkWork.Items[i].ToString().Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                        work_code += chkWork.Items[i].Value + '/';
                    }

                }
                if (work_names != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                          " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Working Info',1,'" + work_code + "','" + work_names + "',1)";
                    command.ExecuteNonQuery();
                }
                for (int i = 0; i < chkMaster.Items.Count; i++)
                {
                    if (chkMaster.Items[i].Selected == true)
                    {

                        mas_names += chkMaster.Items[i].ToString().Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                        mas_code += chkMaster.Items[i].Value + '/';
                    }

                }
                if (mas_names != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                           " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Master Info',2,'" + mas_code + "','" + mas_names + "',2)";
                    command.ExecuteNonQuery();
                }
                for (int i = 0; i < chklst.Items.Count; i++)
                {
                    if (chklst.Items[i].Selected == true)
                    {

                        lst_names += chklst.Items[i].ToString().Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                        lst_code += chklst.Items[i].Value + '/';
                    }

                }
                if (lst_names != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                           " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Listed Dr Info',3,'" + lst_code + "','" + lst_names + "',3)";
                    command.ExecuteNonQuery();
                }
                for (int i = 0; i < chkchem.Items.Count; i++)
                {
                    if (chkchem.Items[i].Selected == true)
                    {

                        chem_names += chkchem.Items[i].ToString().Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                        chem_code += chkchem.Items[i].Value + '/';
                    }

                }
                if (chem_names != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                           " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Chemists Info',4,'" + chem_code + "','" + chem_names + "',4)";
                    command.ExecuteNonQuery();
                }

                for (int i = 0; i < chkUnlst.Items.Count; i++)
                {
                    if (chkUnlst.Items[i].Selected == true)
                    {

                        unlst_names += chkUnlst.Items[i].ToString().Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                        unlst_code += chkUnlst.Items[i].Value + '/';
                    }

                }
                if (unlst_names != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                           " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Unlisted Drs Info',5,'" + unlst_code + "','" + unlst_names + "',5)";
                    command.ExecuteNonQuery();
                }

                for (int i = 0; i < chklstun.Items.Count; i++)
                {
                    if (chklstun.Items[i].Selected == true)
                    {

                        lstunlst_names += chklstun.Items[i].ToString() + '/';
                        lstunlst_code += chklstun.Items[i].Value + '/';
                    }

                }
                if (lstunlst_names != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                           " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Listed Drs + Unlisted Drs',6,'" + lstunlst_code + "','" + lstunlst_names + "',6)";
                    command.ExecuteNonQuery();
                }

                for (int i = 0; i < chkJoint.Items.Count; i++)
                {
                    if (chkJoint.Items[i].Selected == true)
                    {

                        jw_names += chkJoint.Items[i].ToString().Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                        jw_code += chkJoint.Items[i].Value + '/';
                    }

                }
                if (jw_names != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                           " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Join Work Info',7,'" + jw_code + "','" + jw_names + "',7)";
                    command.ExecuteNonQuery();
                }
                for (int i = 0; i < chkCat.Items.Count; i++)
                {
                    if (chkCat.Items[i].Selected == true)
                    {

                        cat_names += chkCat.Items[i].ToString().Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                        cat_code += chkCat.Items[i].Value + '/';
                    }

                }
                if (cat_names != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                           " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Category Coverage',8,'" + cat_code + "','" + cat_names + "',8)";
                    command.ExecuteNonQuery();
                }
                for (int i = 0; i < chkvisit.Items.Count; i++)
                {
                    if (chkvisit.Items[i].Selected == true)
                    {

                        visit_names += chkvisit.Items[i].ToString().Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                        visit_code += chkvisit.Items[i].Value + '/';
                    }

                }
                if (visit_names != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                           " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Drs Visit',9,'" + visit_code + "','" + visit_names + "',9)";
                    command.ExecuteNonQuery();
                }

                //for (int i = 0; i < chkvcov.Items.Count; i++)
                //{
                //    if (chkvcov.Items[i].Selected == true)
                //    {

                //        visitc_names += chkvcov.Items[i].ToString() + '/';
                //        visitc_code += chkvcov.Items[i].Value + '/';
                //    }

                //}
                //if (visitc_names != "")
                //{
                //    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name) " +
                //                           " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Drs Visit Coverage(%)',10,'" + visitc_code + "','" + visitc_names + "')";
                //    command.ExecuteNonQuery();
                //}
                for (int i = 0; i < chkcatin.Items.Count; i++)
                {
                    if (chkcatin.Items[i].Selected == true)
                    {

                        cati_names += chkcatin.Items[i].ToString().Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                        cati_code += chkcatin.Items[i].Value + '/';
                    }

                }
                if (cati_names != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                           " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Doctor Category Info',10,'" + cati_code + "','" + cati_names + "',10)";
                    command.ExecuteNonQuery();
                }
                for (int i = 0; i < chkcatvisit.Items.Count; i++)
                {
                    if (chkcatvisit.Items[i].Selected == true)
                    {
                        if (chkcatvisit.Items[i].ToString().Contains("Met"))
                        {
                            catv_names += chkcatvisit.Items[i].ToString().Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                            catv_code += chkcatvisit.Items[i].Value + '/';
                        }
                        else if (chkcatvisit.Items[i].ToString().Contains("Seen"))
                        {
                            cats_names += chkcatvisit.Items[i].ToString().Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                            cats_code += chkcatvisit.Items[i].Value + '/';
                        }

                    }

                }
                if (catv_names != "")
                {


                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                           " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Doctor Category Visit Info',11,'" + catv_code + "','" + catv_names + "',11)";
                    command.ExecuteNonQuery();
                }
                if (cats_names != "")
                {


                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                           " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Doctor Category Visit Info',12,'" + cats_code + "','" + cats_names + "',11)";
                    command.ExecuteNonQuery();
                }
                for (int i = 0; i < chkadh.Items.Count; i++)
                {
                    if (chkadh.Items[i].Selected == true)
                    {
                        if (chkadh.Items[i].ToString().Contains("Met"))
                        {
                            adh_names += chkadh.Items[i].ToString().Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                            adh_code += chkadh.Items[i].Value + '/';
                        }
                        else if (chkadh.Items[i].ToString().Contains("Coverage"))
                        {
                            adh_Cov += chkadh.Items[i].ToString() + '/';
                            adh_Cov_code += chkadh.Items[i].Value + '/';
                        }
                        else if (chkadh.Items[i].ToString().Contains("Missed"))
                        {
                            adh_miss += chkadh.Items[i].ToString() + '/';
                            adh_miss_code += chkadh.Items[i].Value + '/';
                        }
                    }

                }
                if (adh_names != "")
                {

                    //  string tempa = string.Join("/", adh_code.Split('/').Distinct().ToArray());
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                           " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Doctor Category Call Adherance',13,'" + adh_code + "','" + adh_names + "',12)";
                    command.ExecuteNonQuery();
                }
                if (adh_Cov != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                           " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Doctor Category Call Adherance',14,'" + adh_Cov_code + "','" + adh_Cov + "',12)";
                    command.ExecuteNonQuery();
                }
                if (adh_miss != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                           " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Doctor Category Call Adherance',15,'" + adh_miss_code + "','" + adh_miss + "',12)";
                    command.ExecuteNonQuery();
                }

                for (int i = 0; i < ChkCall.Items.Count; i++)
                {
                    if (ChkCall.Items[i].Selected == true)
                    {

                        call_type_name += ChkCall.Items[i].ToString().Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                        call_type_code += ChkCall.Items[i].Value + '/';
                    }

                }
                if (call_type_name != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                          " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Call Type',16,'" + call_type_code + "','" + call_type_name + "',13)";
                    command.ExecuteNonQuery();
                }
                for (int i = 0; i < chkCls.Items.Count; i++)
                {
                    if (chkCls.Items[i].Selected == true)
                    {
                        if (chkCls.Items[i].ToString().Contains("List"))
                        {
                            cls_lst_name += chkCls.Items[i].ToString().Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                            cls_lst_code += chkCls.Items[i].Value + '/';
                        }
                        else if (chkCls.Items[i].ToString().Contains("Met"))
                        {
                            cls_met_name += chkCls.Items[i].ToString().Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                            cls_met_code += chkCls.Items[i].Value + '/';
                        }
                        else if (chkCls.Items[i].ToString().Contains("Seen"))
                        {
                            cls_seen_name += chkCls.Items[i].ToString().Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                            cls_seen_code += chkCls.Items[i].Value + '/';
                        }
                        else if (chkCls.Items[i].ToString().Contains("Coverage"))
                        {
                            cls_cov_name += chkCls.Items[i].ToString() + '/';
                            cls_cov_code += chkCls.Items[i].Value + '/';
                        }

                    }

                }
                if (cls_lst_name != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                          " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Class wise',17,'" + cls_lst_code + "','" + cls_lst_name + "',14)";
                    command.ExecuteNonQuery();
                }
                if (cls_met_name != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                          " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Class wise',18,'" + cls_met_code + "','" + cls_met_name + "',14)";
                    command.ExecuteNonQuery();
                }
                if (cls_seen_name != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                          " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Class wise',19,'" + cls_seen_code + "','" + cls_seen_name + "',14)";
                    command.ExecuteNonQuery();
                }
                if (cls_cov_name != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                          " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Class wise',20,'" + cls_cov_code + "','" + cls_cov_name + "',14)";
                    command.ExecuteNonQuery();
                }

                for (int i = 0; i < ChkSpecA.Items.Count; i++)
                {
                    if (ChkSpecA.Items[i].Selected == true)
                    {
                        if (ChkSpecA.Items[i].ToString().Contains("List"))
                        {
                            SpecA_Code = "";
                            SpecA_Name = "";
                            foreach (System.Web.UI.WebControls.ListItem item in lstSpecA.Items)
                            {
                                if (item.Selected)
                                {
                                    SpecA_Code += item.Value + '/';
                                    SpecA_Name += item.Text + " " + " List".Replace("<img src='../../Images/12_eye.png'  width='20px'/>", " ").Trim() + '/';
                                }
                            }
                            if (SpecA_Code != "")
                            {
                                command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                              " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Speciality Analysis',21,'" + SpecA_Code + "','" + SpecA_Name + "',15)";
                                command.ExecuteNonQuery();
                            }
                        }
                        else if (ChkSpecA.Items[i].ToString().Contains("Met"))
                        {
                            SpecA_Code = "";
                            SpecA_Name = "";
                            foreach (System.Web.UI.WebControls.ListItem item in lstSpecA.Items)
                            {
                                if (item.Selected)
                                {
                                    SpecA_Code += item.Value + '/';
                                    SpecA_Name += item.Text + " " + " Met".Replace("<img src='../../Images/12_eye.png'  width='20px'/>", " ").Trim() + '/';
                                }
                            }
                            if (SpecA_Code != "")
                            {
                                command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                              " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Speciality Analysis',22,'" + SpecA_Code + "','" + SpecA_Name + "',15)";
                                command.ExecuteNonQuery();
                            }
                        }
                        else if (ChkSpecA.Items[i].ToString().Contains("Seen"))
                        {
                            SpecA_Code = "";
                            SpecA_Name = "";
                            foreach (System.Web.UI.WebControls.ListItem item in lstSpecA.Items)
                            {
                                if (item.Selected)
                                {
                                    SpecA_Code += item.Value + '/';
                                    SpecA_Name += item.Text +" " + " Seen".Replace("<img src='../../Images/12_eye.png'  width='20px'/>", " ").Trim() + '/';
                                }
                            }
                            if (SpecA_Code != "")
                            {
                                command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                              " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Speciality Analysis',23,'" + SpecA_Code + "','" + SpecA_Name + "',15)";
                                command.ExecuteNonQuery();
                            }
                        }
                        else if (ChkSpecA.Items[i].ToString().Contains("Missed"))
                        {
                            SpecA_Code = "";
                            SpecA_Name = "";
                            foreach (System.Web.UI.WebControls.ListItem item in lstSpecA.Items)
                            {
                                if (item.Selected)
                                {
                                    SpecA_Code += item.Value + '/';
                                    SpecA_Name += item.Text + " Missed" + '/';
                                }
                            }
                            if (SpecA_Code != "")
                            {
                                command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                              " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Speciality Analysis',24,'" + SpecA_Code + "','" + SpecA_Name + "',15)";
                                command.ExecuteNonQuery();
                            }
                        }
                        else if (ChkSpecA.Items[i].ToString().Contains("Coverage(%)"))
                        {
                            SpecA_Code = "";
                            SpecA_Name = "";
                            foreach (System.Web.UI.WebControls.ListItem item in lstSpecA.Items)
                            {
                                if (item.Selected)
                                {
                                    SpecA_Code += item.Value + '/';
                                    SpecA_Name += item.Text + " Coverage(%)" + '/';
                                }
                            }
                            if (SpecA_Code != "")
                            {
                                command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                              " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Speciality Analysis',25,'" + SpecA_Code + "','" + SpecA_Name + "',15)";
                                command.ExecuteNonQuery();
                            }
                        }

                    }

                }
                for (int i = 0; i < Chkcamp.Items.Count; i++)
                {
                    if (Chkcamp.Items[i].Selected == true)
                    {
                        if (Chkcamp.Items[i].ToString().Contains("List"))
                        {
                            string CampA_Code = "";
                            string CampA_Name = "";
                            foreach (System.Web.UI.WebControls.ListItem item in lstcamp.Items)
                            {
                                if (item.Selected)
                                {
                                    CampA_Code += item.Value + '/';
                                    CampA_Name += item.Text + " " + " List".Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                                }
                            }
                            if (CampA_Code != "")
                            {
                                command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                              " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Campaign Info',26,'" + CampA_Code + "','" + CampA_Name + "',16)";
                                command.ExecuteNonQuery();
                            }
                        }
                        else if (Chkcamp.Items[i].ToString().Contains("Met"))
                        {
                            string CampA_Code = "";
                            string CampA_Name = "";
                            foreach (System.Web.UI.WebControls.ListItem item in lstcamp.Items)
                            {
                                if (item.Selected)
                                {
                                    CampA_Code += item.Value + " " + '/';
                                    CampA_Name += item.Text + " " + " Met".Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                                }
                            }
                            if (CampA_Code != "")
                            {
                                command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                              " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Campaign Info',27,'" + CampA_Code + "','" + CampA_Name + "',16)";
                                command.ExecuteNonQuery();
                            }
                        }
                        else if (Chkcamp.Items[i].ToString().Contains("Seen"))
                        {
                            string CampA_Code = "";
                            string CampA_Name = "";
                            foreach (System.Web.UI.WebControls.ListItem item in lstcamp.Items)
                            {
                                if (item.Selected)
                                {
                                    CampA_Code += item.Value + " " + '/';
                                    CampA_Name += item.Text + " " + " Seen".Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                                }
                            }
                            if (CampA_Code != "")
                            {
                                command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                              " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Campaign Info',28,'" + CampA_Code + "','" + CampA_Name + "',16)";
                                command.ExecuteNonQuery();
                            }
                        }
                        else if (Chkcamp.Items[i].ToString().Contains("Missed"))
                        {
                            string CampA_Code = "";
                            string CampA_Name = "";
                            foreach (System.Web.UI.WebControls.ListItem item in lstcamp.Items)
                            {
                                if (item.Selected)
                                {
                                    CampA_Code += item.Value + '/';
                                    CampA_Name += item.Text + " Missed" + '/';
                                }
                            }
                            if (CampA_Code != "")
                            {
                                command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                              " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Campaign Info',29,'" + CampA_Code + "','" + CampA_Name + "',16)";
                                command.ExecuteNonQuery();
                            }
                        }
                        else if (Chkcamp.Items[i].ToString().Contains("Coverage(%)"))
                        {
                            string CampA_Code = "";
                            string CampA_Name = "";
                            foreach (System.Web.UI.WebControls.ListItem item in lstcamp.Items)
                            {
                                if (item.Selected)
                                {
                                    CampA_Code += item.Value + '/';
                                    CampA_Name += item.Text + " Coverage(%)" + '/';
                                }
                            }
                            if (CampA_Code != "")
                            {
                                command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                              " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Campaign Info',30,'" + CampA_Code + "','" + CampA_Name + "',16)";
                                command.ExecuteNonQuery();
                            }
                        }
                    }
                }
                for (int i = 0; i < ChkExposure.Items.Count; i++)
                {
                    if (ChkExposure.Items[i].Selected == true)
                    {
                        if (ChkExposure.Items[i].ToString().Contains("Detailing Drs"))
                        {
                            string Detail_Code = "";
                            string Detail_Name = "";
                            foreach (System.Web.UI.WebControls.ListItem item in lstExp.Items)
                            {
                                if (item.Selected)
                                {
                                    Detail_Code += item.Value + '/';
                                    Detail_Name += item.Text + " " + " Detailing Drs".Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                                }
                            }
                            if (Detail_Code != "")
                            {
                                command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                              " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Product Exposure',31,'" + Detail_Code + "','" + Detail_Name + "',17)";
                                command.ExecuteNonQuery();
                            }
                        }
                        else if (ChkExposure.Items[i].ToString().Contains("Rx Drs"))
                        {
                            string Rx_Code = "";
                            string Rx_Name = "";
                            foreach (System.Web.UI.WebControls.ListItem item in lstExp.Items)
                            {
                                if (item.Selected)
                                {
                                    Rx_Code += item.Value + '/';
                                    Rx_Name += item.Text + " " + " Rx Drs".Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                                }
                            }
                            if (Rx_Code != "")
                            {
                                command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                              " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Product Exposure',32,'" + Rx_Code + "','" + Rx_Name + "',17)";
                                command.ExecuteNonQuery();
                            }
                        }
                    }
                }

                string Brand_Code = "";
                string Brand_Name = "";
                foreach (System.Web.UI.WebControls.ListItem item in lstBrand.Items)
                {
                    if (item.Selected)
                    {
                        Brand_Code += item.Value + '/';
                        Brand_Name += item.Text + '/';
                    }
                }
                if (Brand_Code != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                  " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Brand Exposure',33,'" + Brand_Code + "','" + Brand_Name + "',18)";
                    command.ExecuteNonQuery();
                }

                for (int i = 0; i < ChkCore.Items.Count; i++)
                {
                    if (ChkCore.Items[i].Selected == true)
                    {

                        core_lst_name += ChkCore.Items[i].ToString().Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                        core_lst_code += ChkCore.Items[i].Value + '/';
                    }

                }
                if (core_lst_code != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                           " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Core Drs Info',34,'" + core_lst_code + "','" + core_lst_name + "',19)";
                    command.ExecuteNonQuery();
                }
                string Feed_Code = "";
                string Feed_Name = "";
                foreach (System.Web.UI.WebControls.ListItem item in lstFeed.Items)
                {
                    if (item.Selected)
                    {
                        Feed_Code += item.Value + '/';
                        Feed_Name += item.Text.Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                    }
                }
                if (Feed_Code != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                  " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Call Feedback',35,'" + Feed_Code + "','" + Feed_Name + "',20)";
                    command.ExecuteNonQuery();
                }

                for (int i = 0; i < chkSample.Items.Count; i++)
                {
                    if (chkSample.Items[i].Selected == true)
                    {

                        sample_name += chkSample.Items[i].ToString().Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                        sample_code += chkSample.Items[i].Value + '/';
                    }

                }
                if (sample_code != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                          " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Sample/Input Info',36,'" + sample_code + "','" + sample_name + "',21)";
                    command.ExecuteNonQuery();
                }

                for (int i = 0; i < chktp.Items.Count; i++)
                {
                    if (chktp.Items[i].Selected == true)
                    {

                        tp_name += chktp.Items[i].ToString().Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                        tp_code += chktp.Items[i].Value + '/';
                    }

                }
                if (tp_code != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                          " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Tour Plan Info',37,'" + tp_code + "','" + tp_name + "',22)";
                    command.ExecuteNonQuery();
                }
                for (int i = 0; i < chkexp.Items.Count; i++)
                {
                    if (chkexp.Items[i].Selected == true)
                    {

                        exp_name += chkexp.Items[i].ToString().Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                        exp_code += chkexp.Items[i].Value + '/';
                    }

                }
                if (exp_code != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                          " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Expense Info',38,'" + exp_code + "','" + exp_name + "',23)";
                    command.ExecuteNonQuery();
                }
                for (int i = 0; i < ChkLeave.Items.Count; i++)
                {
                    if (ChkLeave.Items[i].Selected == true)
                    {

                        if (ChkLeave.Items[i].ToString().Contains("Eligibility"))
                        {
                            leave_eli_name += ChkLeave.Items[i].ToString().Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                            leave_eli_code += ChkLeave.Items[i].Value + '/';
                        }
                        else if (ChkLeave.Items[i].ToString().Contains("Taken"))
                        {
                            leave_tak_name += ChkLeave.Items[i].ToString().Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                            leave_tak_code += ChkLeave.Items[i].Value + '/';
                        }
                    }

                }
                if (leave_eli_code != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                          " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Leave Info',39,'" + leave_eli_code + "','" + leave_eli_name + "',24)";
                    command.ExecuteNonQuery();
                }
                if (leave_tak_code != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                          " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Leave Info',40,'" + leave_tak_code + "','" + leave_tak_name + "',24)";
                    command.ExecuteNonQuery();
                }
                for (int i = 0; i < ChkTarget.Items.Count; i++)
                {
                    if (ChkTarget.Items[i].Selected == true)
                    {

                        target_name += ChkTarget.Items[i].ToString().Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                        target_code += ChkTarget.Items[i].Value + '/';
                    }

                }
                if (target_code != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                          " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Target Info',41,'" + target_code + "','" + target_name + "',25)";
                    command.ExecuteNonQuery();
                }
                for (int i = 0; i < chkmiss.Items.Count; i++)
                {
                    if (chkmiss.Items[i].Selected == true)
                    {

                        miss_name += chkmiss.Items[i].ToString().Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                        miss_code += chkmiss.Items[i].Value + '/';
                    }

                }
                if (miss_code != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                          " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Missed Date Info',42,'" + miss_code + "','" + miss_name + "',26)";
                    command.ExecuteNonQuery();
                }
                for (int i = 0; i < ChkRCPA.Items.Count; i++)
                {
                    if (ChkRCPA.Items[i].Selected == true)
                    {

                        rcpa_name += ChkRCPA.Items[i].ToString().Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                        rcpa_code += ChkRCPA.Items[i].Value + '/';
                    }

                }
                if (rcpa_code != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                          " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'RCPA',43,'" + rcpa_code + "','" + rcpa_name + "',28)";
                    command.ExecuteNonQuery();
                }
                for (int i = 0; i < ChkQuiz.Items.Count; i++)
                {
                    if (ChkQuiz.Items[i].Selected == true)
                    {

                        quiz_name += ChkQuiz.Items[i].ToString().Replace("<img src='../../Images/12_eye.png'  width='20px'/>", "").Trim() + '/';
                        quiz_code += ChkQuiz.Items[i].Value + '/';
                    }

                }
                if (quiz_code != "")
                {
                    command.CommandText = " insert into Custom_Report_Generation(Division_Code,Custom_Report_Name_Sl_No,Custom_Report_Name,Created_Date,Main_Head_Name,Main_Head_Sl_No,Sub_Head_Parameter_Code,Sub_Head_parameter_Name,Unique_No) " +
                                          " values ('" + div_code + "','" + Convert.ToInt32(Request.QueryString["Sl_No"]) + "','" + Request.QueryString["Report_Name"] + "',getdate(),'Online Quiz',44,'" + quiz_code + "','" + quiz_name + "',29)";
                    command.ExecuteNonQuery();
                }
                transaction.Commit();
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Generated Successfully');window.location='Cusomized_Report_Name_Creation.aspx'</script>");

            }

            catch (Exception ex)
            {
                Console.WriteLine("Commit Exception Type: {0}", ex.GetType());
                Console.WriteLine("  Message: {0}", ex.Message);

                // Attempt to roll back the transaction.
                try
                {
                    transaction.Rollback();
                }
                catch (Exception ex2)
                {
                    Console.WriteLine("Rollback Exception Type: {0}", ex2.GetType());
                    Console.WriteLine("  Message: {0}", ex2.Message);
                }
                var message = new JavaScriptSerializer().Serialize(ex.Message.ToString());
                var script = string.Format("{0}", message);
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('" + script + "');</script>");
            }
            connection.Close();
            // ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Error Exists!');</script>");

        }



        // ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Doctor Uploaded Sucessfully');</script>");



    }
}