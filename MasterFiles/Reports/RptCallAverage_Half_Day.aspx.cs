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
public partial class MasterFiles_Reports_RptCallAverage_Half_Day : System.Web.UI.Page
{
    string sfCode = string.Empty;
    string sfname = string.Empty;
    string divcode = string.Empty;
    int iMonth = -1;
    int iYear = -1;
    DataSet dsDoctor = null;
    string sMode = string.Empty;
    string FMonth = string.Empty;
    string FYear = string.Empty;
    string TMonth = string.Empty;
    string TYear = string.Empty;
    string strMode = string.Empty;
    string sReturn = string.Empty;
    string sDay = string.Empty;
    string sCnt = string.Empty;
    string vMode = string.Empty;
    SalesForce sf = new SalesForce();
    DCR dcc = new DCR();
    DataSet dsSalesForce = null;
    DataSet dsSalesForcenew = null;
    DataSet dsDoc = new DataSet();
    decimal fldwrk_total = 0;
    int doctor_total = 0;
    int Chemist_total = 0;
    int Stock_toatal = 0;
    int Stock_calls_Seen_Total = 0;
    int ChemistPOB_total = 0;
    int UnListDoc = 0;
    int doc_met_total = 0;
    int doc_calls_seen_total = 0;
    int CSH_calls_seen_total = 0;
    int Dcr_Sub_days = 0;
    int Dcr_Leave = 0;
    double dblCoverage = 0.00;
    int UnLstdoc_calls_seen_total = 0;
    double dblaverage = 0.00;
    DateTime dtCurrent;
    string tot_fldwrk = string.Empty;
    string ChemistPOB_visit = string.Empty;

    string tot_Sub_days = string.Empty;
    string tot_dr = string.Empty;
    string Chemist_visit = string.Empty;
    string Stock_Visit = string.Empty;
    string tot_Stock_Calls_Seen = string.Empty;
    string tot_Dcr_Leave = string.Empty;
    string UnlistVisit = string.Empty;
    string tot_dcr_dr = string.Empty;
    string tot_doc_met = string.Empty;
    string chkMgr = string.Empty;
    DataSet dsTotalQuery = new DataSet();
    DataSet dsChemist = new DataSet();
    DataSet dsUnListDoc = new DataSet();
    DataSet dsStock = new DataSet();
    string chkVacant = string.Empty;
    string strFMonthName = string.Empty;
    string strTMonthName = string.Empty;
    DateTime dtFrmDate;
    DateTime dtToDate;
    string tot_doc_calls_seen = string.Empty;
    string tot_doc_Unlstcalls_seen = string.Empty;
    string tot_CSH_calls_seen = string.Empty;


    string no_half_day = string.Empty;

    int hafday_total = 0;


    string sCurrentDate = string.Empty;
    private DataSet dsSalesForceNew;

    protected void Page_Load(object sender, EventArgs e)
    {
        //try
        //{
        divcode = Request.QueryString["div_Code"].ToString();
        sfCode = Request.QueryString["sf_code"].ToString();
        sfname = Request.QueryString["sf_name"].ToString();
        strMode = Request.QueryString["Mode"].ToString();
        chkMgr = Request.QueryString["chkMgr"].ToString();
        chkVacant = Request.QueryString["chkVacant"].ToString();

        if (Session["sf_type"].ToString() == "1")
        {
            sfCode = Session["sf_code"].ToString();
            sfname = Session["sf_name"].ToString();
        }

        lblRegionName.Text = sfname;
        System.Globalization.DateTimeFormatInfo mfi = new System.Globalization.DateTimeFormatInfo();

        //if (!Page.IsPostBack)
        //{
        //BindGrid();
        if (strMode == "MonthWise")
        {
            iMonth = Convert.ToInt32(Request.QueryString["frm_month"].ToString());
            iYear = Convert.ToInt32(Request.QueryString["frm_year"].ToString());
            FillSF();

            string strMonthName = mfi.GetMonthName(iMonth).ToString();
            lblMonth.Text = strMonthName;
            lblYear.Text = iYear.ToString();
        }
        else if (strMode == "Periodically")
        {
            FYear = Request.QueryString["frm_year"].ToString();
            FMonth = Request.QueryString["frm_month"].ToString();
            TYear = Request.QueryString["To_Year"].ToString();
            TMonth = Request.QueryString["To_Month"].ToString();
            FillPeriodically();

            string strFMonthName = mfi.GetMonthName(Convert.ToInt16(FMonth)).ToString().Substring(0, 3);
            string strTMonthName = mfi.GetMonthName(Convert.ToInt16(TMonth)).ToString().Substring(0, 3);

            lblHead.Text = "Listed Doctor Call Average " + strFMonthName + " " + FYear + " " + "To" + " " + strTMonthName + " " + TYear;
            lblIDMonth.Visible = false;
            lblIDYear.Visible = false;
        }
        else if (strMode == "Periodically All Field Force")
        {
            FYear = Request.QueryString["frm_year"].ToString();
            FMonth = Request.QueryString["frm_month"].ToString();
            TYear = Request.QueryString["To_Year"].ToString();
            TMonth = Request.QueryString["To_Month"].ToString();
            FillPeriodically_FieldForce();
            string strFMonthName = mfi.GetMonthName(Convert.ToInt16(FMonth)).ToString().Substring(0, 3);
            string strTMonthName = mfi.GetMonthName(Convert.ToInt16(TMonth)).ToString().Substring(0, 3);

            lblHead.Text = "Listed Doctor Call Average " + strFMonthName + " " + FYear + " " + "To" + " " + strTMonthName + " " + TYear;
            lblIDMonth.Visible = false;
            lblIDYear.Visible = false;
        }
        else if (strMode == "Periodically Active-Resign Fieldforce")
        {
            FYear = Request.QueryString["frm_year"].ToString();
            FMonth = Request.QueryString["frm_month"].ToString();
            TYear = Request.QueryString["To_Year"].ToString();
            TMonth = Request.QueryString["To_Month"].ToString();
            FillPeriodically_FieldForceARF();
            string strFMonthName = mfi.GetMonthName(Convert.ToInt16(FMonth)).ToString().Substring(0, 3);
            string strTMonthName = mfi.GetMonthName(Convert.ToInt16(TMonth)).ToString().Substring(0, 3);

            lblHead.Text = "Listed Doctor Call Average " + strFMonthName + " " + FYear + " " + "To" + " " + strTMonthName + " " + TYear;
            lblIDMonth.Visible = false;
            lblIDYear.Visible = false;
        }
        else if (strMode == "Date Wise")
        {
            dtFrmDate = Convert.ToDateTime(Request.QueryString["frm_month"].ToString());
            dtToDate = Convert.ToDateTime(Request.QueryString["frm_year"].ToString());
            lblIDMonth.Visible = false;
            lblIDYear.Visible = false;
            lblHead.Text = lblHead.Text + " between " + dtFrmDate.ToString().Substring(0, 10) + " and " + dtToDate.ToString().Substring(0, 10);
            FillDateWise();
        }
        else if (strMode == "Date Wise(for App Approval)")
        {
            dtFrmDate = Convert.ToDateTime(Request.QueryString["frm_month"].ToString());
            dtToDate = Convert.ToDateTime(Request.QueryString["frm_year"].ToString());
            lblIDMonth.Visible = false;
            lblIDYear.Visible = false;
            lblHead.Text = lblHead.Text + " between " + dtFrmDate.ToString().Substring(0, 10) + " and " + dtToDate.ToString().Substring(0, 10);
            FillDateWise_WithOut_Approval();
        }



        //ExportButton();

        //}

        //}
        //catch (Exception ex)
        //{
        //    Response.Redirect(ex.Message);
        //}
    }

    private void FillPeriodically_FieldForceARF()
    {
        tbl.Rows.Clear();
        doctor_total = 0;

        DataView dvCall = new DataView();

        dsSalesForce = sf.UserList_get_SelfMailNewSTARF(divcode, sfCode);

        if (chkMgr == "0" && Session["sf_type"].ToString() != "1")
        {
            dsSalesForce.Tables[0].DefaultView.RowFilter = "sf_Type=2 ";
            dvCall = dsSalesForce.Tables[0].DefaultView;
            DataTable dt = dvCall.Table.DefaultView.ToTable();
            dsSalesForce.Clear();
            dsSalesForce.Merge(dt);
            lblHead.Text = "Listed Doctor Manager Call Average " + strFMonthName + " " + FYear + " " + "To" + " " + strTMonthName + " " + TYear;
        }


        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            TableRow tr_header = new TableRow();
            tr_header.BorderStyle = BorderStyle.Solid;
            tr_header.BorderWidth = 1;

            TableCell tc_SNo = new TableCell();
            tc_SNo.BorderStyle = BorderStyle.Solid;
            tc_SNo.BorderWidth = 1;
            tc_SNo.Width = 1;
            Literal lit_SNo = new Literal();
            lit_SNo.Text = "Status";
            tc_SNo.Controls.Add(lit_SNo);
            tc_SNo.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_SNo.Style.Add("color", "white");
            tc_SNo.Style.Add("font-size", "11px");
            tc_SNo.Style.Add("font-weight", "bold");
            tc_SNo.Width = 50;
            tr_header.Cells.Add(tc_SNo);

            TableCell tc_DR_UserName = new TableCell();
            tc_DR_UserName.BorderStyle = BorderStyle.Solid;
            tc_DR_UserName.BorderWidth = 1;
            tc_DR_UserName.Width = 100;
            Literal lit_DR_UserName = new Literal();
            lit_DR_UserName.Text = "<center>User Name</center>";
            tc_DR_UserName.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_UserName.Style.Add("border-color", "Black");
            tc_DR_UserName.Style.Add("color", "white");
            tc_DR_UserName.Style.Add("font-weight", "bold");
            tc_DR_UserName.Controls.Add(lit_DR_UserName);
            tr_header.Cells.Add(tc_DR_UserName);

            TableCell tc_DR_code = new TableCell();
            tc_DR_code.BorderStyle = BorderStyle.Solid;
            tc_DR_code.BorderWidth = 1;
            tc_DR_code.Width = 100;
            Literal lit_DR_code = new Literal();
            lit_DR_code.Text = "<center>Sf Code</center>";
            tc_DR_code.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_code.Style.Add("border-color", "Black");
            tc_DR_code.Style.Add("color", "white");
            tc_DR_code.Style.Add("font-weight", "bold");
            tc_DR_code.Controls.Add(lit_DR_code);
            tr_header.Cells.Add(tc_DR_code);

            TableCell tc_DR_Name = new TableCell();
            tc_DR_Name.BorderStyle = BorderStyle.Solid;
            tc_DR_Name.BorderWidth = 1;
            tc_DR_Name.Width = 200;
            Literal lit_DR_Name = new Literal();
            lit_DR_Name.Text = "<center>Field Force</center>";
            tc_DR_Name.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_Name.Style.Add("border-color", "Black");
            tc_DR_Name.Style.Add("color", "white");
            tc_DR_Name.Style.Add("font-weight", "bold");
            tc_DR_Name.Controls.Add(lit_DR_Name);
            tr_header.Cells.Add(tc_DR_Name);


            TableCell tc_DR_Designation = new TableCell();
            tc_DR_Designation.BorderStyle = BorderStyle.Solid;
            tc_DR_Designation.BorderWidth = 1;
            tc_DR_Designation.Width = 100;
            Literal lit_DR_Designation = new Literal();
            lit_DR_Designation.Text = "<center>Designation</center>";
            tc_DR_Designation.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_Designation.Style.Add("border-color", "Black");
            tc_DR_Designation.Style.Add("color", "white");
            tc_DR_Designation.Style.Add("font-weight", "bold");
            tc_DR_Designation.Controls.Add(lit_DR_Designation);
            tr_header.Cells.Add(tc_DR_Designation);

            TableCell tc_DR_country = new TableCell();
            tc_DR_country.BorderStyle = BorderStyle.Solid;
            tc_DR_country.BorderWidth = 1;
            tc_DR_country.Width = 100;
            Literal lit_DR_country = new Literal();
            lit_DR_country.Text = "<center>AREA</center>";
            tc_DR_country.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_country.Style.Add("border-color", "Black");
            tc_DR_country.Style.Add("color", "white");
            tc_DR_country.Style.Add("font-weight", "bold");
            tc_DR_country.Controls.Add(lit_DR_country);
            tr_header.Cells.Add(tc_DR_country);


            int months = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
            int cmonth = Convert.ToInt32(FMonth);
            int cyear = Convert.ToInt32(FYear);
            int iCount = 0;
            ViewState["months"] = months;
            ViewState["cmonth"] = cmonth;
            ViewState["cyear"] = cyear;

            for (int j = 1; j <= months + 1; j++)
            {
                TableRow tr_det = new TableRow();
                if (months >= 0)
                {

                    ListedDR lstDR = new ListedDR();
                    TableCell tc_month = new TableCell();
                    Literal lit_month = new Literal();
                    lit_month.Text = "&nbsp;" + sf.getMonthName(cmonth.ToString()).Substring(0, 3);
                    tc_month.BorderStyle = BorderStyle.Solid;
                    tc_month.BorderWidth = 1;
                    tc_month.Width = 50;
                    tc_month.HorizontalAlign = HorizontalAlign.Center;
                    tc_month.VerticalAlign = VerticalAlign.Middle;
                    tc_month.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
                    tc_month.Style.Add("color", "white");
                    tc_month.Style.Add("font-weight", "bold");
                    tc_month.Style.Add("border-color", "Black");
                    tc_month.Controls.Add(lit_month);
                    tr_header.Cells.Add(tc_month);
                    cmonth = cmonth + 1;
                    if (cmonth == 13)
                    {
                        cmonth = 1;
                        cyear = cyear + 1;
                    }
                }
            }


            Doctor dr = new Doctor();
            dsDoctor = dr.getDocCat(divcode);
            tbl.Rows.Add(tr_header);
            //Sub Header
            months = Convert.ToInt16(ViewState["months"].ToString());
            // Details Section
            string sURL = string.Empty;

            int iCnt = 0;
            int imonth = 0;
            int iyear = 0;
            DCR dcs = new DCR();

            foreach (DataRow drFF in dsSalesForce.Tables[0].Rows)
            {
                ListedDR lstDR = new ListedDR();
                iCnt = lstDR.RecordCount(drFF["sf_code"].ToString());

                TableRow tr_det = new TableRow();
                iCount += 1;
                TableCell tc_det_SNo = new TableCell();
                Literal lit_det_SNo = new Literal();
                lit_det_SNo.Text = "<center>" + iCount.ToString() + "</center>";
                tc_det_SNo.BorderStyle = BorderStyle.Solid;
                tc_det_SNo.BorderWidth = 1;
                tc_det_SNo.Width = 50;
                tc_det_SNo.Controls.Add(lit_det_SNo);
                tr_det.Cells.Add(tc_det_SNo);

                TableCell tc_det_UserName = new TableCell();
                HyperLink lit_det_UserName = new HyperLink();
                lit_det_UserName.Text = "&nbsp;" + drFF["UsrDfd_UserName"].ToString();
                tc_det_UserName.BorderStyle = BorderStyle.Solid;
                tc_det_UserName.HorizontalAlign = HorizontalAlign.Left;
                tc_det_UserName.BorderWidth = 1;
                tc_det_UserName.Width = 100;
                tc_det_UserName.Controls.Add(lit_det_UserName);
                tr_det.Cells.Add(tc_det_UserName);

                TableCell tc_det_code = new TableCell();
                HyperLink lit_det_code = new HyperLink();
                lit_det_code.Text = "&nbsp;" + drFF["Sf_Code"].ToString();
                tc_det_code.BorderStyle = BorderStyle.Solid;
                tc_det_code.HorizontalAlign = HorizontalAlign.Left;
                tc_det_code.BorderWidth = 1;
                tc_det_code.Width = 100;
                tc_det_code.Controls.Add(lit_det_code);
                tr_det.Cells.Add(tc_det_code);



                TableCell tc_det_doc_name = new TableCell();
                HyperLink lit_det_doc_name = new HyperLink();
                lit_det_doc_name.Text = "&nbsp;" + drFF["SF_Name"].ToString();
                tc_det_doc_name.BorderStyle = BorderStyle.Solid;
                tc_det_doc_name.HorizontalAlign = HorizontalAlign.Left;
                tc_det_doc_name.BorderWidth = 1;
                tc_det_doc_name.Width = 200;
                tc_det_doc_name.Controls.Add(lit_det_doc_name);
                tr_det.Cells.Add(tc_det_doc_name);




                TableCell tc_det_Desgn = new TableCell();
                HyperLink lit_det_Desgn = new HyperLink();
                lit_det_Desgn.Text = "&nbsp;" + drFF["Designation_Short_Name"].ToString();
                tc_det_Desgn.BorderStyle = BorderStyle.Solid;
                tc_det_Desgn.HorizontalAlign = HorizontalAlign.Left;
                tc_det_Desgn.BorderWidth = 1;
                tc_det_Desgn.Width = 100;
                tc_det_Desgn.Controls.Add(lit_det_Desgn);
                tr_det.Cells.Add(tc_det_Desgn);


                TableCell tc_det_Cntry = new TableCell();
                Literal lit_det_Cntry = new Literal();
                lit_det_Cntry.Text = "&nbsp;" + drFF["Sf_HQ"].ToString();
                tc_det_Cntry.BorderStyle = BorderStyle.Solid;
                tc_det_Cntry.HorizontalAlign = HorizontalAlign.Left;
                tc_det_Cntry.BorderWidth = 1;
                tc_det_Cntry.Width = 100;
                tc_det_Cntry.Controls.Add(lit_det_Cntry);
                tr_det.Cells.Add(tc_det_Cntry);


                months = Convert.ToInt16(ViewState["months"].ToString());

                if (months >= 0)
                {
                    int months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
                    int cmonth1 = Convert.ToInt32(FMonth);
                    int cyear1 = Convert.ToInt32(FYear);
                    //int iCount = 0;

                    ViewState["months"] = months;
                    ViewState["cmonth"] = cmonth;
                    ViewState["cyear"] = cyear;
                    // Total Doctors
                    for (int j = 1; j <= months1 + 1; j++)
                    {
                        doctor_total = 0;
                        //TableRow tr_det = new TableRow();
                        if (months >= 0)
                        {
                            tot_fldwrk = "";
                            tot_dr = "";
                            tot_doc_met = "";
                            tot_doc_calls_seen = "";

                            fldwrk_total = 0;
                            doctor_total = 0;
                            Chemist_total = 0;
                            Stock_toatal = 0;
                            UnListDoc = 0;
                            Dcr_Sub_days = 0;
                            doc_met_total = 0;
                            doc_calls_seen_total = 0;
                            dblCoverage = 0.00;
                            dblaverage = 0.00;

                            // Field Work
                            //dsDoc = dcs.DCR_TotalFLDWRKQuery(drFF["sf_code"].ToString(), divcode, cmonth1, cyear1);

                            if (drFF["sf_code"].ToString().Contains("MR"))
                            {
                                dsDoc = dcs.DCR_TotalFLDWRKQueryARF(drFF["sf_code"].ToString(), drFF["SF_Name"].ToString(), divcode, cmonth1, cyear1);
                            }
                            else
                            {
                                dsDoc = dcs.DCR_TotalFLDWRKQuery_MGRARF(drFF["sf_code"].ToString(), drFF["SF_Name"].ToString(), divcode, cmonth1, cyear1);
                            }

                            if (dsDoc.Tables[0].Rows.Count > 0)
                                tot_fldwrk = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                            fldwrk_total = Convert.ToInt16(tot_fldwrk);

                            TableCell tc_det_sf_FLDWRK = new TableCell();
                            Literal lit_det_sf_FLDWRK = new Literal();
                            lit_det_sf_FLDWRK.Text = "&nbsp;" + fldwrk_total.ToString();
                            tc_det_sf_FLDWRK.BorderStyle = BorderStyle.Solid;
                            tc_det_sf_FLDWRK.Visible = false;
                            tc_det_sf_FLDWRK.BorderWidth = 1;
                            tc_det_sf_FLDWRK.HorizontalAlign = HorizontalAlign.Center;
                            tc_det_sf_FLDWRK.VerticalAlign = VerticalAlign.Middle;
                            tc_det_sf_FLDWRK.Controls.Add(lit_det_sf_FLDWRK);
                            tr_det.Cells.Add(tc_det_sf_FLDWRK);



                            // Field Work 
                            sCurrentDate = cmonth + "-01-" + cyear;
                            dtCurrent = Convert.ToDateTime(sCurrentDate);
                            dsDoc = dcs.New_DCR_Visit_TotalDocQueryARF(drFF["sf_code"].ToString(), divcode, cmonth1, cyear1);
                            if (dsDoc.Tables[0].Rows.Count > 0)
                                tot_dr = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                            doctor_total = doctor_total + Convert.ToInt16(tot_dr);

                            // Total Doctors    
                            // Drs Calls
                            // dsDoc = dcs.DCR_Doc_Calls_Seen(drFF["sf_code"].ToString(), divcode, cmonth1, cyear1);
                            //if (dsDoc.Tables[0].Rows.Count > 0)
                            //    tot_doc_calls_seen = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                            //doc_calls_seen_total = doc_calls_seen_total + Convert.ToInt16(tot_doc_calls_seen);

                            TableCell tc_det_sf_tot_doc = new TableCell();
                            Literal lit_det_sf_tot_doc = new Literal();
                            //lit_det_sf_tot_doc.Text = "&nbsp;" + doc_calls_seen_total.ToString();
                            lit_det_sf_tot_doc.Text = "&nbsp;" + doctor_total.ToString();
                            tc_det_sf_tot_doc.BorderStyle = BorderStyle.Solid;
                            tc_det_sf_tot_doc.Visible = false;
                            tc_det_sf_tot_doc.Width = 5;
                            tc_det_sf_tot_doc.BorderWidth = 1;
                            tc_det_sf_tot_doc.HorizontalAlign = HorizontalAlign.Center;
                            tc_det_sf_tot_doc.VerticalAlign = VerticalAlign.Middle;
                            tc_det_sf_tot_doc.Controls.Add(lit_det_sf_tot_doc);
                            tr_det.Cells.Add(tc_det_sf_tot_doc);

                            // Drs Calls
                            //Call Average
                            decimal decDocAvg = new decimal();

                            if (fldwrk_total > 0)
                            {
                                //dblaverage = Convert.ToDouble((Convert.ToDecimal(doc_calls_seen_total) / Convert.ToDecimal(fldwrk_total)));
                                dblaverage = Convert.ToDouble((Convert.ToDecimal(doctor_total) / Convert.ToDecimal(fldwrk_total)));
                                decDocAvg = Math.Round((decimal)dblaverage, 2);
                            }
                            else
                            {
                                dblaverage = 0;
                            }
                            if (dblaverage != 0.0)
                            {
                                TableCell tc_det_average = new TableCell();
                                Literal lit_det_average = new Literal();
                                lit_det_average.Text = "&nbsp;" + decDocAvg;
                                tc_det_average.BorderStyle = BorderStyle.Solid;
                                tc_det_average.Width = 50;
                                tc_det_average.BorderWidth = 1;
                                tc_det_average.HorizontalAlign = HorizontalAlign.Center;
                                tc_det_average.VerticalAlign = VerticalAlign.Middle;
                                tc_det_average.Controls.Add(lit_det_average);
                                tr_det.Cells.Add(tc_det_average);
                            }
                            else
                            {
                                TableCell tc_det_average = new TableCell();
                                Literal lit_det_average = new Literal();
                                lit_det_average.Text = "&nbsp;" + "0.0";
                                tc_det_average.BorderStyle = BorderStyle.Solid;
                                tc_det_average.Width = 50;
                                tc_det_average.BorderWidth = 1;
                                tc_det_average.HorizontalAlign = HorizontalAlign.Center;
                                tc_det_average.VerticalAlign = VerticalAlign.Middle;
                                tc_det_average.Controls.Add(lit_det_average);
                                tr_det.Cells.Add(tc_det_average);
                            }
                        }
                        cmonth1 = cmonth1 + 1;
                        if (cmonth1 == 13)
                        {
                            cmonth1 = 1;
                            cyear1 = cyear1 + 1;
                        }
                    }
                }
                tbl.Rows.Add(tr_det);
            }
        }

        dsSalesForceNew = sf.UserList_get_SelfMailNewSTResignARF(divcode, sfCode);
        if (dsSalesForceNew.Tables[0].Rows.Count > 0)
        {
            TableRow tr_header = new TableRow();
            tr_header.BorderStyle = BorderStyle.Solid;
            tr_header.BorderWidth = 1;

            TableCell tc_SNo = new TableCell();
            tc_SNo.BorderStyle = BorderStyle.Solid;
            tc_SNo.BorderWidth = 1;
            tc_SNo.Width = 1;
            Literal lit_SNo = new Literal();
            lit_SNo.Text = "Resign";
            tc_SNo.Controls.Add(lit_SNo);
            tc_SNo.Style.Add("font-size", "14px");
            tc_SNo.Style.Add("font-weight", "bold");
            tc_SNo.Style.Add("color", "Blue");
            tc_SNo.Style.Add("text-decoration", "underline");
            tc_SNo.Style.Add("border-color", "Black");
            tc_SNo.Width = 50;
            tr_header.Cells.Add(tc_SNo);

            TableCell tc_DR_code = new TableCell();
            tc_DR_code.BorderStyle = BorderStyle.Solid;
            tc_DR_code.BorderWidth = 1;
            tc_DR_code.Width = 100;
            Literal lit_DR_code = new Literal();
            tc_DR_code.Style.Add("border-color", "Black");
            tc_DR_code.Style.Add("color", "white");
            tc_DR_code.Style.Add("font-weight", "bold");
            tc_DR_code.Controls.Add(lit_DR_code);
            tr_header.Cells.Add(tc_DR_code);


            TableCell tc_DR_Name = new TableCell();
            tc_DR_Name.BorderStyle = BorderStyle.Solid;
            tc_DR_Name.BorderWidth = 1;
            tc_DR_Name.Width = 200;
            Literal lit_DR_Name = new Literal();
            tc_DR_Name.Style.Add("border-color", "Black");
            tc_DR_Name.Style.Add("color", "white");
            tc_DR_Name.Style.Add("font-weight", "bold");
            tc_DR_Name.Controls.Add(lit_DR_Name);
            tr_header.Cells.Add(tc_DR_Name);

            TableCell tc_DR_Designation = new TableCell();
            tc_DR_Designation.BorderStyle = BorderStyle.Solid;
            tc_DR_Designation.BorderWidth = 1;
            tc_DR_Designation.Width = 100;
            Literal lit_DR_Designation = new Literal();
            tc_DR_Designation.Style.Add("border-color", "Black");
            tc_DR_Designation.Style.Add("color", "white");
            tc_DR_Designation.Style.Add("font-weight", "bold");
            tc_DR_Designation.Controls.Add(lit_DR_Designation);
            tr_header.Cells.Add(tc_DR_Designation);


            TableCell tc_DR_country = new TableCell();
            tc_DR_country.BorderStyle = BorderStyle.Solid;
            tc_DR_country.BorderWidth = 1;
            tc_DR_country.Width = 100;
            Literal lit_DR_country = new Literal();
            tc_DR_country.Style.Add("border-color", "Black");
            tc_DR_country.Style.Add("color", "white");
            tc_DR_country.Style.Add("font-weight", "bold");
            tc_DR_country.Controls.Add(lit_DR_country);
            tr_header.Cells.Add(tc_DR_country);


            int months = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
            int cmonth = Convert.ToInt32(FMonth);
            int cyear = Convert.ToInt32(FYear);
            int iCount = 0;

            ViewState["months"] = months;
            ViewState["cmonth"] = cmonth;
            ViewState["cyear"] = cyear;

            for (int j = 1; j <= months + 1; j++)
            {
                TableRow tr_det = new TableRow();
                if (months >= 0)
                {

                    ListedDR lstDR = new ListedDR();

                    TableCell tc_month = new TableCell();
                    Literal lit_month = new Literal();
                    tc_month.BorderStyle = BorderStyle.Solid;
                    tc_month.BorderWidth = 1;
                    tc_month.Width = 50;
                    tc_month.HorizontalAlign = HorizontalAlign.Center;
                    tc_month.VerticalAlign = VerticalAlign.Middle;
                    tc_month.Style.Add("color", "white");
                    tc_month.Style.Add("font-weight", "bold");
                    tc_month.Style.Add("border-color", "Black");
                    tc_month.Controls.Add(lit_month);
                    tr_header.Cells.Add(tc_month);
                    cmonth = cmonth + 1;
                    if (cmonth == 13)
                    {
                        cmonth = 1;
                        cyear = cyear + 1;
                    }

                }
            }

            Doctor dr = new Doctor();
            dsDoctor = dr.getDocCat(divcode);
            tbl.Rows.Add(tr_header);
            months = Convert.ToInt16(ViewState["months"].ToString());
            string sURL = string.Empty;

            int iCnt = 0;
            int imonth = 0;
            int iyear = 0;
            DCR dcs = new DCR();

            foreach (DataRow drFF1 in dsSalesForceNew.Tables[0].Rows)
            {
                ListedDR lstDR = new ListedDR();
                iCnt = lstDR.RecordCount(drFF1["sf_code"].ToString());

                TableRow tr_det = new TableRow();
                iCount += 1;
                TableCell tc_det_SNo = new TableCell();
                Literal lit_det_SNo = new Literal();
                lit_det_SNo.Text = "<center>" + iCount.ToString() + "</center>";
                tc_det_SNo.BorderStyle = BorderStyle.Solid;
                tc_det_SNo.BorderWidth = 1;
                tc_det_SNo.Width = 50;
                tc_det_SNo.Controls.Add(lit_det_SNo);
                tr_det.Cells.Add(tc_det_SNo);

                TableCell tc_det_code = new TableCell();
                HyperLink lit_det_code = new HyperLink();
                lit_det_code.Text = "&nbsp;" + drFF1["Sf_Code"].ToString();
                tc_det_code.BorderStyle = BorderStyle.Solid;
                tc_det_code.HorizontalAlign = HorizontalAlign.Left;
                tc_det_code.BorderWidth = 1;
                tc_det_code.Width = 100;
                tc_det_code.Controls.Add(lit_det_code);
                tr_det.Cells.Add(tc_det_code);

                TableCell tc_det_doc_name = new TableCell();
                HyperLink lit_det_doc_name = new HyperLink();
                lit_det_doc_name.Text = "&nbsp;" + drFF1["SF_Name"].ToString();
                tc_det_doc_name.BorderStyle = BorderStyle.Solid;
                tc_det_doc_name.HorizontalAlign = HorizontalAlign.Left;
                tc_det_doc_name.BorderWidth = 1;
                tc_det_doc_name.Width = 200;
                tc_det_doc_name.Controls.Add(lit_det_doc_name);
                tr_det.Cells.Add(tc_det_doc_name);

                TableCell tc_det_Desgn = new TableCell();
                HyperLink lit_det_Desgn = new HyperLink();
                lit_det_Desgn.Text = "&nbsp;" + drFF1["Designation_Short_Name"].ToString();
                tc_det_Desgn.BorderStyle = BorderStyle.Solid;
                tc_det_Desgn.HorizontalAlign = HorizontalAlign.Left;
                tc_det_Desgn.BorderWidth = 1;
                tc_det_Desgn.Width = 100;
                tc_det_Desgn.Controls.Add(lit_det_Desgn);
                tr_det.Cells.Add(tc_det_Desgn);

                TableCell tc_det_Cntry = new TableCell();
                Literal lit_det_Cntry = new Literal();
                lit_det_Cntry.Text = "&nbsp;" + drFF1["Sf_HQ"].ToString();
                tc_det_Cntry.BorderStyle = BorderStyle.Solid;
                tc_det_Cntry.HorizontalAlign = HorizontalAlign.Left;
                tc_det_Cntry.BorderWidth = 1;
                tc_det_Cntry.Width = 100;
                tc_det_Cntry.Controls.Add(lit_det_Cntry);
                tr_det.Cells.Add(tc_det_Cntry);


                months = Convert.ToInt16(ViewState["months"].ToString());
                if (months >= 0)
                {
                    int months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
                    int cmonth1 = Convert.ToInt32(FMonth);
                    int cyear1 = Convert.ToInt32(FYear);
                    ViewState["months"] = months;
                    ViewState["cmonth"] = cmonth;
                    ViewState["cyear"] = cyear;
                    for (int j = 1; j <= months1 + 1; j++)
                    {
                        doctor_total = 0;
                        if (months >= 0)
                        {
                            tot_fldwrk = "";
                            tot_dr = "";
                            tot_doc_met = "";
                            tot_doc_calls_seen = "";

                            fldwrk_total = 0;
                            doctor_total = 0;
                            Chemist_total = 0;
                            Stock_toatal = 0;
                            UnListDoc = 0;
                            Dcr_Sub_days = 0;
                            doc_met_total = 0;
                            doc_calls_seen_total = 0;
                            dblCoverage = 0.00;
                            dblaverage = 0.00;

                            if (drFF1["sf_code"].ToString().Contains("MR"))
                            {
                                dsDoc = dcs.DCR_TotalFLDWRKQueryARF(drFF1["sf_code"].ToString(), drFF1["SF_Name"].ToString(), divcode, cmonth1, cyear1);
                            }
                            else
                            {
                                dsDoc = dcs.DCR_TotalFLDWRKQuery_MGRARF(drFF1["sf_code"].ToString(), drFF1["SF_Name"].ToString(), divcode, cmonth1, cyear1);
                            }
                            if (dsDoc.Tables[0].Rows.Count > 0)
                                tot_fldwrk = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                            fldwrk_total = Convert.ToInt16(tot_fldwrk);
                            TableCell tc_det_sf_FLDWRK = new TableCell();
                            Literal lit_det_sf_FLDWRK = new Literal();
                            lit_det_sf_FLDWRK.Text = "&nbsp;" + fldwrk_total.ToString();
                            tc_det_sf_FLDWRK.BorderStyle = BorderStyle.Solid;
                            tc_det_sf_FLDWRK.Visible = false;
                            tc_det_sf_FLDWRK.BorderWidth = 1;
                            tc_det_sf_FLDWRK.HorizontalAlign = HorizontalAlign.Center;
                            tc_det_sf_FLDWRK.VerticalAlign = VerticalAlign.Middle;
                            tc_det_sf_FLDWRK.Controls.Add(lit_det_sf_FLDWRK);
                            tr_det.Cells.Add(tc_det_sf_FLDWRK);

                            // Field Work 
                            sCurrentDate = cmonth + "-01-" + cyear;
                            dtCurrent = Convert.ToDateTime(sCurrentDate);
                            dsDoc = dcs.New_DCR_Visit_TotalDocQueryResignARF(drFF1["sf_code"].ToString(), drFF1["SF_Name"].ToString(), divcode, cmonth1, cyear1);
                            if (dsDoc.Tables[0].Rows.Count > 0)
                                tot_dr = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                            if (tot_dr == "")
                            {
                                tot_dr = "0";
                                doctor_total = doctor_total + Convert.ToInt16(tot_dr);
                            }
                            else
                            {
                                doctor_total = doctor_total + Convert.ToInt16(tot_dr);
                            }

                            TableCell tc_det_sf_tot_doc = new TableCell();
                            Literal lit_det_sf_tot_doc = new Literal();
                            //lit_det_sf_tot_doc.Text = "&nbsp;" + doc_calls_seen_total.ToString();
                            lit_det_sf_tot_doc.Text = "&nbsp;" + doctor_total.ToString();
                            tc_det_sf_tot_doc.BorderStyle = BorderStyle.Solid;
                            tc_det_sf_tot_doc.Visible = false;
                            tc_det_sf_tot_doc.Width = 5;
                            tc_det_sf_tot_doc.BorderWidth = 1;
                            tc_det_sf_tot_doc.HorizontalAlign = HorizontalAlign.Center;
                            tc_det_sf_tot_doc.VerticalAlign = VerticalAlign.Middle;
                            tc_det_sf_tot_doc.Controls.Add(lit_det_sf_tot_doc);
                            tr_det.Cells.Add(tc_det_sf_tot_doc);

                            // Drs Calls
                            //Call Average
                            decimal decDocAvg = new decimal();

                            if (fldwrk_total > 0)
                            {
                                //dblaverage = Convert.ToDouble((Convert.ToDecimal(doc_calls_seen_total) / Convert.ToDecimal(fldwrk_total)));
                                dblaverage = Convert.ToDouble((Convert.ToDecimal(doctor_total) / Convert.ToDecimal(fldwrk_total)));
                                decDocAvg = Math.Round((decimal)dblaverage, 2);
                            }
                            else
                            {
                                dblaverage = 0;
                            }

                            if (dblaverage != 0.0)
                            {
                                TableCell tc_det_average = new TableCell();
                                Literal lit_det_average = new Literal();
                                lit_det_average.Text = "&nbsp;" + decDocAvg;
                                tc_det_average.BorderStyle = BorderStyle.Solid;
                                tc_det_average.Width = 50;
                                tc_det_average.BorderWidth = 1;
                                tc_det_average.HorizontalAlign = HorizontalAlign.Center;
                                tc_det_average.VerticalAlign = VerticalAlign.Middle;
                                tc_det_average.Controls.Add(lit_det_average);
                                tr_det.Cells.Add(tc_det_average);
                            }
                            else
                            {
                                TableCell tc_det_average = new TableCell();
                                Literal lit_det_average = new Literal();
                                lit_det_average.Text = "&nbsp;" + "0.0";
                                tc_det_average.BorderStyle = BorderStyle.Solid;
                                tc_det_average.Width = 50;
                                tc_det_average.BorderWidth = 1;
                                tc_det_average.HorizontalAlign = HorizontalAlign.Center;
                                tc_det_average.VerticalAlign = VerticalAlign.Middle;
                                tc_det_average.Controls.Add(lit_det_average);
                                tr_det.Cells.Add(tc_det_average);
                            }
                        }

                        cmonth1 = cmonth1 + 1;
                        if (cmonth1 == 13)
                        {
                            cmonth1 = 1;
                            cyear1 = cyear1 + 1;
                        }
                    }
                    // Call Average   
                }

                tbl.Rows.Add(tr_det);
            }
        }
    }

    private void ExportButton()
    {
        btnPDF.Visible = false;
    }

    private void BindSf_Code()
    {
        try
        {
            if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
            {
                DataSet dsmgrsf = new DataSet();
                SalesForce ds = new SalesForce();
                DataSet DsAudit = ds.SF_Hierarchy(divcode, sfCode);
                if (DsAudit.Tables[0].Rows.Count > 0)
                {
                    //DataTable dt = sf.getUserListReportingTo(divcode, sfCode, 0);
                    //dsmgrsf.Tables.Add(dt);
                    //dsSalesForce = dsmgrsf;
                    /*dsSalesForce = sf.CallAvergeVacant(divcode, sfCode, chkVacant);*/
                    dsSalesForce = sf.CallAvergeVacantNewST(divcode, sfCode, chkVacant);
                }
                else
                {
                    DataTable dt = ds.getAuditManagerTeam(divcode, sfCode, 0);
                    dsmgrsf.Tables.Add(dt);
                    dsSalesForce = dsmgrsf;
                }
            }
            else if (Session["sf_type"].ToString() == "2")
            {
                divcode = Session["div_code"].ToString();

                DataSet dsmgrsf = new DataSet();
                SalesForce ds = new SalesForce();
                DataSet DsAudit = ds.SF_Hierarchy(divcode, sfCode);
                if (DsAudit.Tables[0].Rows.Count > 0)
                {
                    //DataTable dt = sf.getUserListReportingTo(divcode, sfCode, 0);
                    //dsmgrsf.Tables.Add(dt);
                    //dsSalesForce = dsmgrsf;
                    //dsSalesForce = sf.CallAvergeVacant(divcode, sfCode, chkVacant);
                    dsSalesForce = sf.CallAvergeVacantNewST(divcode, sfCode, chkVacant);
                }
                else
                {
                    DataTable dt = ds.getAuditManagerTeam(divcode, sfCode, 0);
                    dsmgrsf.Tables.Add(dt);
                    dsSalesForce = dsmgrsf;
                }
            }

            else if (Session["sf_type"].ToString() == "1")
            {
                divcode = Session["div_code"].ToString();
                //dsSalesForce = sf.sp_UserMRLogin(divcode, sfCode);
                dsSalesForce = sf.sp_UserMRLoginNewST(divcode, sfCode);
            }
        }
        catch (Exception ex)
        {

        }
    }

    private void FillSF()
    {
        tbl.Rows.Clear();
        doctor_total = 0;
        BindSf_Code();

        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            TableRow tr_header = new TableRow();
            tr_header.BorderStyle = BorderStyle.Solid;
            tr_header.BorderWidth = 1;

            TableCell tc_SNo = new TableCell();
            tc_SNo.BorderStyle = BorderStyle.Solid;
            tc_SNo.BorderWidth = 1;
            tc_SNo.Width = 50;
            tc_SNo.RowSpan = 2;
            Literal lit_SNo = new Literal();
            lit_SNo.Text = "S.No";
            tc_SNo.Controls.Add(lit_SNo);
            tc_SNo.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_SNo.Style.Add("color", "white");
            tc_SNo.Style.Add("font-weight", "bold");
            tc_SNo.Style.Add("border-color", "Black");
            tc_SNo.HorizontalAlign = HorizontalAlign.Center;
            tc_SNo.Style.Add("font-family", "Calibri");
            tr_header.Cells.Add(tc_SNo);
            //tr_header.BackColor = System.Drawing.Color.FromName("#A6A6D2");

            TableCell tc_DR_UserName = new TableCell();
            tc_DR_UserName.BorderStyle = BorderStyle.Solid;
            tc_DR_UserName.BorderWidth = 1;
            tc_DR_UserName.Width = 40;
            tc_DR_UserName.RowSpan = 2;
            Literal lit_DR_UserName = new Literal();
            lit_DR_UserName.Text = "<center>User Name</center>";
            tc_DR_UserName.Controls.Add(lit_DR_UserName);
            tc_DR_UserName.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_UserName.Style.Add("color", "white");
            tc_DR_UserName.Style.Add("font-weight", "bold");
            tc_DR_UserName.Style.Add("font-family", "Calibri");
            tc_DR_UserName.Style.Add("border-color", "Black");
            //tc_DR_UserName.Visible = false;
            tr_header.Cells.Add(tc_DR_UserName);

            TableCell tc_DR_Code = new TableCell();
            tc_DR_Code.BorderStyle = BorderStyle.Solid;
            tc_DR_Code.BorderWidth = 1;
            tc_DR_Code.Width = 40;
            tc_DR_Code.RowSpan = 2;
            Literal lit_DR_Code = new Literal();
            lit_DR_Code.Text = "<center>SF Code</center>";
            tc_DR_Code.Controls.Add(lit_DR_Code);
            tc_DR_Code.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_Code.Style.Add("color", "white");
            tc_DR_Code.Style.Add("font-weight", "bold");
            tc_DR_Code.Style.Add("font-family", "Calibri");
            tc_DR_Code.Style.Add("border-color", "Black");
            tc_DR_Code.Visible = false;
            tr_header.Cells.Add(tc_DR_Code);


            TableCell tc_DR_Name = new TableCell();
            tc_DR_Name.BorderStyle = BorderStyle.Solid;
            tc_DR_Name.BorderWidth = 1;
            tc_DR_Name.Width = 200;
            tc_DR_Name.RowSpan = 2;
            Literal lit_DR_Name = new Literal();
            lit_DR_Name.Text = "<center>Field Force</center>";
            tc_DR_Name.Controls.Add(lit_DR_Name);
            tc_DR_Name.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_Name.Style.Add("color", "white");
            tc_DR_Name.Style.Add("font-weight", "bold");
            tc_DR_Name.Style.Add("font-family", "Calibri");
            tc_DR_Name.Style.Add("border-color", "Black");
            tr_header.Cells.Add(tc_DR_Name);


            TableCell tc_DR_State_Name = new TableCell();
            tc_DR_State_Name.BorderStyle = BorderStyle.Solid;
            tc_DR_State_Name.BorderWidth = 1;
            tc_DR_State_Name.Width = 100;
            tc_DR_State_Name.RowSpan = 2;
            Literal lit_DR_State_Name = new Literal();
            lit_DR_State_Name.Text = "<center>State Name</center>";
            tc_DR_State_Name.Controls.Add(lit_DR_State_Name);
            tc_DR_State_Name.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_State_Name.Style.Add("color", "white");
            tc_DR_State_Name.Style.Add("font-weight", "bold");
            tc_DR_State_Name.Style.Add("font-family", "Calibri");
            tc_DR_State_Name.Style.Add("border-color", "Black");
            tr_header.Cells.Add(tc_DR_State_Name);

            //TableCell tc_DR_HQ = new TableCell();
            //tc_DR_HQ.BorderStyle = BorderStyle.Solid;
            //tc_DR_HQ.BorderWidth = 1;
            //tc_DR_HQ.Width = 50;
            //tc_DR_HQ.RowSpan = 2;
            //Literal lit_DR_HQ = new Literal();
            //lit_DR_HQ.Text = "<center>HQ</center>";
            //tc_DR_HQ.Controls.Add(lit_DR_HQ);
            //tc_DR_HQ.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            //tc_DR_HQ.Style.Add("color", "white");
            //tc_DR_HQ.Style.Add("font-weight", "bold");
            //tc_DR_HQ.Style.Add("font-family", "Calibri");
            //tc_DR_HQ.Style.Add("border-color", "Black");
            //tr_header.Cells.Add(tc_DR_HQ);

            //TableCell tc_DR_Des = new TableCell();
            //tc_DR_Des.BorderStyle = BorderStyle.Solid;
            //tc_DR_Des.BorderWidth = 1;
            //tc_DR_Des.Width = 50;
            //tc_DR_Des.RowSpan = 2;
            //Literal lit_DR_Des = new Literal();
            //lit_DR_Des.Text = "<center>Designation</center>";
            //tc_DR_Des.HorizontalAlign = HorizontalAlign.Center;
            //tc_DR_Des.Controls.Add(lit_DR_Des);
            //tc_DR_Des.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            //tc_DR_Des.Style.Add("color", "white");
            //tc_DR_Des.Style.Add("font-weight", "bold");
            //tc_DR_Des.Style.Add("font-family", "Calibri");
            //tc_DR_Des.Style.Add("border-color", "Black");
            //tr_header.Cells.Add(tc_DR_Des);

            TableCell tc_DR_DOJ = new TableCell();
            tc_DR_DOJ.BorderStyle = BorderStyle.Solid;
            tc_DR_DOJ.BorderWidth = 1;
            tc_DR_DOJ.Width = 100;
            tc_DR_DOJ.RowSpan = 2;
            Literal lit_DR_DOJ = new Literal();
            lit_DR_DOJ.Text = "<center>DOJ</center>";
            tc_DR_DOJ.Controls.Add(lit_DR_DOJ);
            tc_DR_DOJ.HorizontalAlign = HorizontalAlign.Center;
            tc_DR_DOJ.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_DOJ.Style.Add("color", "white");
            tc_DR_DOJ.Style.Add("font-weight", "bold");
            tc_DR_DOJ.Style.Add("font-family", "Calibri");
            tc_DR_DOJ.Style.Add("border-color", "Black");
            tr_header.Cells.Add(tc_DR_DOJ);

            TableCell tc_DR_LastDCRDate = new TableCell();
            tc_DR_LastDCRDate.BorderStyle = BorderStyle.Solid;
            tc_DR_LastDCRDate.BorderWidth = 1;
            tc_DR_LastDCRDate.Width = 100;
            tc_DR_LastDCRDate.RowSpan = 2;
            Literal lit_DR_LastDCRDate = new Literal();
            lit_DR_LastDCRDate.Text = "<center>Last DCR Date</center>";
            tc_DR_LastDCRDate.Controls.Add(lit_DR_LastDCRDate);
            tc_DR_LastDCRDate.HorizontalAlign = HorizontalAlign.Center;
            tc_DR_LastDCRDate.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_LastDCRDate.Style.Add("color", "white");
            tc_DR_LastDCRDate.Style.Add("font-weight", "bold");
            tc_DR_LastDCRDate.Style.Add("font-family", "Calibri");
            tc_DR_LastDCRDate.Style.Add("border-color", "Black");
            tr_header.Cells.Add(tc_DR_LastDCRDate);

            int months = Convert.ToInt32(iMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;


            ViewState["months"] = months;


            Doctor dr = new Doctor();
            dsDoctor = dr.getDocCat(divcode);


            tbl.Rows.Add(tr_header);

            //Sub Header
            months = Convert.ToInt16(ViewState["months"].ToString());

            if (months > 0)
            {
                TableRow tr_lst_det = new TableRow();

                TableCell tc_DR_DCR_SubDays = new TableCell();
                tc_DR_DCR_SubDays.BorderStyle = BorderStyle.Solid;
                tc_DR_DCR_SubDays.BorderWidth = 1;
                tc_DR_DCR_SubDays.Width = 50;

                Literal lit_DR_DCR_SubDays = new Literal();
                lit_DR_DCR_SubDays.Text = "<center>Dcr Sub.Days</center>";
                tc_DR_DCR_SubDays.Controls.Add(lit_DR_DCR_SubDays);
                tc_DR_DCR_SubDays.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
                tc_DR_DCR_SubDays.Style.Add("color", "white");
                tc_DR_DCR_SubDays.Style.Add("font-weight", "bold");
                tc_DR_DCR_SubDays.Style.Add("font-family", "Calibri");
                tc_DR_DCR_SubDays.Style.Add("border-color", "Black");
                tr_lst_det.Cells.Add(tc_DR_DCR_SubDays);

                TableCell tc_DR_FldWrk = new TableCell();
                tc_DR_FldWrk.BorderStyle = BorderStyle.Solid;
                tc_DR_FldWrk.BorderWidth = 1;
                //tc_DR_FldWrk.BackColor = System.Drawing.Color.LavenderBlush;
                tc_DR_FldWrk.Width = 50;
                Literal lit_DR_FldWrk = new Literal();
                lit_DR_FldWrk.Text = "<center>No.of FWD</center>";
                tc_DR_FldWrk.Controls.Add(lit_DR_FldWrk);
                tc_DR_FldWrk.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
                tc_DR_FldWrk.Style.Add("color", "white");
                tc_DR_FldWrk.Style.Add("font-weight", "bold");
                tc_DR_FldWrk.Style.Add("font-family", "Calibri");
                tc_DR_FldWrk.Style.Add("border-color", "Black");
                tr_lst_det.Cells.Add(tc_DR_FldWrk);


                TableCell tc_DR_half = new TableCell();
                tc_DR_half.BorderStyle = BorderStyle.Solid;
                tc_DR_half.BorderWidth = 1;
                //tc_DR_FldWrk.BackColor = System.Drawing.Color.LavenderBlush;
                tc_DR_half.Width = 50;
                Literal lit_DR_half = new Literal();
                lit_DR_half.Text = "<center>No.of Half day</center>";
                tc_DR_half.Controls.Add(lit_DR_half);
                tc_DR_half.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
                tc_DR_half.Style.Add("color", "white");
                tc_DR_half.Style.Add("font-weight", "bold");
                tc_DR_half.Style.Add("font-family", "Calibri");
                tc_DR_half.Style.Add("border-color", "Black");
                tr_lst_det.Cells.Add(tc_DR_half);

                TableCell tc_DR_Leave = new TableCell();
                tc_DR_Leave.BorderStyle = BorderStyle.Solid;
                tc_DR_Leave.BorderWidth = 1;
                //tc_DR_Leave.BackColor = System.Drawing.Color.LavenderBlush;
                tc_DR_Leave.Width = 50;
                Literal lit_DR_Leave = new Literal();
                lit_DR_Leave.Text = "<center>Leave</center>";
                tc_DR_Leave.Controls.Add(lit_DR_Leave);
                tc_DR_Leave.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
                tc_DR_Leave.Style.Add("color", "white");
                tc_DR_Leave.Style.Add("font-weight", "bold");
                tc_DR_Leave.Style.Add("font-family", "Calibri");
                tc_DR_Leave.Style.Add("border-color", "Black");
                tr_lst_det.Cells.Add(tc_DR_Leave);

                TableCell tc_DR_Total = new TableCell();
                tc_DR_Total.BorderStyle = BorderStyle.Solid;
                tc_DR_Total.BorderWidth = 1;
                tc_DR_Total.Width = 50;
                Literal lit_DR_Total = new Literal();
                lit_DR_Total.Text = "<center>LDrs Seen</center>";
                tc_DR_Total.Controls.Add(lit_DR_Total);
                tc_DR_Total.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
                tc_DR_Total.Style.Add("color", "white");
                tc_DR_Total.Style.Add("font-weight", "bold");
                tc_DR_Total.Style.Add("font-family", "Calibri");
                tc_DR_Total.Style.Add("border-color", "Black");
                tr_lst_det.Cells.Add(tc_DR_Total);

                TableCell tc_average = new TableCell();
                tc_average.BorderStyle = BorderStyle.Solid;
                tc_average.BorderWidth = 1;
                tc_average.Width = 50;
                Literal lit_average = new Literal();
                lit_average.Text = "<center>Call Average </center>";
                tc_average.Controls.Add(lit_average);
                tc_average.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
                tc_average.Style.Add("color", "white");
                tc_average.Style.Add("font-weight", "bold");
                tc_average.Style.Add("font-family", "Calibri");
                tc_average.Style.Add("border-color", "Black");
                tr_lst_det.Cells.Add(tc_average);

                TableCell tc_Docs_chemmet = new TableCell();
                tc_Docs_chemmet.BorderStyle = BorderStyle.Solid;
                tc_Docs_chemmet.BorderWidth = 1;
                tc_Docs_chemmet.Width = 50;
                Literal lit_Docs_Chemmet = new Literal();
                lit_Docs_Chemmet.Text = "<center>Chmist Seen</center>";
                tc_Docs_chemmet.Controls.Add(lit_Docs_Chemmet);
                tc_Docs_chemmet.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
                tc_Docs_chemmet.Style.Add("color", "white");
                tc_Docs_chemmet.Style.Add("font-weight", "bold");
                tc_Docs_chemmet.Style.Add("font-family", "Calibri");
                tc_Docs_chemmet.Style.Add("border-color", "Black");
                tr_lst_det.Cells.Add(tc_Docs_chemmet);

                TableCell tc_Docs_CallAvg = new TableCell();
                tc_Docs_CallAvg.BorderStyle = BorderStyle.Solid;
                tc_Docs_CallAvg.BorderWidth = 1;
                tc_Docs_CallAvg.Width = 50;
                Literal lit_Docs_CallAvg = new Literal();
                lit_Docs_CallAvg.Text = "<center>Call Avg</center>";
                tc_Docs_CallAvg.Controls.Add(lit_Docs_CallAvg);
                tc_Docs_CallAvg.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
                tc_Docs_CallAvg.Style.Add("color", "white");
                tc_Docs_CallAvg.Style.Add("font-weight", "bold");
                tc_Docs_CallAvg.Style.Add("font-family", "Calibri");
                tc_Docs_CallAvg.Style.Add("border-color", "Black");
                tr_lst_det.Cells.Add(tc_Docs_CallAvg);

                TableCell tc_Docs_ChemPOB = new TableCell();
                tc_Docs_ChemPOB.BorderStyle = BorderStyle.Solid;
                tc_Docs_ChemPOB.BorderWidth = 1;
                tc_Docs_ChemPOB.Width = 50;
                Literal lit_Docs_ChemPOB = new Literal();
                lit_Docs_ChemPOB.Text = "<center>Chem.POB</center>";
                tc_Docs_ChemPOB.Visible = false;
                tc_Docs_ChemPOB.Controls.Add(lit_Docs_ChemPOB);
                tc_Docs_ChemPOB.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
                tc_Docs_ChemPOB.Style.Add("color", "white");
                tc_Docs_ChemPOB.Style.Add("font-weight", "bold");
                tc_Docs_ChemPOB.Style.Add("font-family", "Calibri");
                tc_Docs_ChemPOB.Style.Add("border-color", "Black");
                tr_lst_det.Cells.Add(tc_Docs_ChemPOB);

                TableCell tc_Docs_Stockmet = new TableCell();
                tc_Docs_Stockmet.BorderStyle = BorderStyle.Solid;
                tc_Docs_Stockmet.BorderWidth = 1;
                tc_Docs_Stockmet.Width = 50;
                Literal lit_Docs_Stockmet = new Literal();
                lit_Docs_Stockmet.Text = "<center>Stockist Seen</center>";
                tc_Docs_Stockmet.Controls.Add(lit_Docs_Stockmet);
                tc_Docs_Stockmet.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
                tc_Docs_Stockmet.Style.Add("color", "white");
                tc_Docs_Stockmet.Style.Add("font-weight", "bold");
                tc_Docs_Stockmet.Style.Add("font-family", "Calibri");
                tc_Docs_Stockmet.Style.Add("border-color", "Black");
                tr_lst_det.Cells.Add(tc_Docs_Stockmet);

                TableCell tc_Docs_Stock_CallAvg = new TableCell();
                tc_Docs_Stock_CallAvg.BorderStyle = BorderStyle.Solid;
                tc_Docs_Stock_CallAvg.BorderWidth = 1;
                tc_Docs_Stock_CallAvg.Width = 50;
                Literal lit_Docs_Stock_CallAvg = new Literal();
                lit_Docs_Stock_CallAvg.Text = "<center>Call Avg</center>";
                tc_Docs_Stock_CallAvg.Controls.Add(lit_Docs_Stock_CallAvg);
                tc_Docs_Stock_CallAvg.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
                tc_Docs_Stock_CallAvg.Style.Add("color", "white");
                tc_Docs_Stock_CallAvg.Style.Add("font-weight", "bold");
                tc_Docs_Stock_CallAvg.Style.Add("font-family", "Calibri");
                tc_Docs_Stock_CallAvg.Style.Add("border-color", "Black");
                tr_lst_det.Cells.Add(tc_Docs_Stock_CallAvg);

                TableCell tc_Docs_New_Drs_met = new TableCell();
                tc_Docs_New_Drs_met.BorderStyle = BorderStyle.Solid;
                tc_Docs_New_Drs_met.BorderWidth = 1;
                tc_Docs_New_Drs_met.Width = 50;
                Literal lit_Docs_New_Drs_met = new Literal();
                lit_Docs_New_Drs_met.Text = "<center>UnLDrs Seen</center>";
                tc_Docs_New_Drs_met.Controls.Add(lit_Docs_New_Drs_met);
                tc_Docs_New_Drs_met.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
                tc_Docs_New_Drs_met.Style.Add("color", "white");
                tc_Docs_New_Drs_met.Style.Add("font-weight", "bold");
                tc_Docs_New_Drs_met.Style.Add("font-family", "Calibri");
                tc_Docs_New_Drs_met.Style.Add("border-color", "Black");
                tr_lst_det.Cells.Add(tc_Docs_New_Drs_met);

                TableCell tc_Docs_New_Call_Avg = new TableCell();
                tc_Docs_New_Call_Avg.BorderStyle = BorderStyle.Solid;
                tc_Docs_New_Call_Avg.BorderWidth = 1;
                tc_Docs_New_Call_Avg.Width = 50;
                Literal lit_Docs_New_Call_Avg = new Literal();
                lit_Docs_New_Call_Avg.Text = "<center>Call Avg</center>";
                tc_Docs_New_Call_Avg.Controls.Add(lit_Docs_New_Call_Avg);
                tc_Docs_New_Call_Avg.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
                tc_Docs_New_Call_Avg.Style.Add("color", "white");
                tc_Docs_New_Call_Avg.Style.Add("font-weight", "bold");
                tc_Docs_New_Call_Avg.Style.Add("font-family", "Calibri");
                tc_Docs_New_Call_Avg.Style.Add("border-color", "Black");
                tr_lst_det.Cells.Add(tc_Docs_New_Call_Avg);

                TableCell tc_Docs_Remarks = new TableCell();
                tc_Docs_Remarks.BorderStyle = BorderStyle.Solid;
                tc_Docs_Remarks.BorderWidth = 1;
                tc_Docs_Remarks.Width = 50;
                Literal lit_Docs_Remarks = new Literal();
                lit_Docs_Remarks.Text = "<center>Remarks</center>";
                tc_Docs_Remarks.Controls.Add(lit_Docs_Remarks);
                tc_Docs_Remarks.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
                tc_Docs_Remarks.Style.Add("color", "white");
                tc_Docs_Remarks.Style.Add("font-weight", "bold");
                tc_Docs_Remarks.Style.Add("font-family", "Calibri");
                tc_Docs_Remarks.Style.Add("border-color", "Black");
                tr_lst_det.Cells.Add(tc_Docs_Remarks);

                tbl.Rows.Add(tr_lst_det);
            }


            // Details Section
            string sURL = string.Empty;
            int iCount = 0;
            int iCnt = 0;
            int imonth = 0;
            int iyear = 0;
            DCR dcs = new DCR();

            foreach (DataRow drFF in dsSalesForce.Tables[0].Rows)
            {
                //ListedDR lstDR = new ListedDR();
                //iCnt = lstDR.RecordCount(drFF["sf_code"].ToString());

                TableRow tr_det = new TableRow();
                if (Session["sf_type"].ToString() == "1")
                {
                    tr_det.Attributes.Add("style", "background-color:" + "#" + drFF["Des_Color"].ToString());
                }
                else
                {
                    tr_det.Attributes.Add("style", "background-color:" + "#" + drFF["Desig_Color"].ToString());
                }

                iCount += 1;
                TableCell tc_det_SNo = new TableCell();
                Literal lit_det_SNo = new Literal();
                lit_det_SNo.Text = "<center>" + iCount.ToString() + "</center>";
                tc_det_SNo.BorderStyle = BorderStyle.Solid;
                tc_det_SNo.BorderWidth = 1;
                tc_det_SNo.Width = 50;
                tc_det_SNo.Controls.Add(lit_det_SNo);
                tr_det.Cells.Add(tc_det_SNo);

                TableCell tc_det_UserName = new TableCell();
                Literal lit_det_UserName = new Literal();
                lit_det_UserName.Text = "&nbsp;" + drFF["UsrDfd_UserName"].ToString();
                tc_det_UserName.BorderStyle = BorderStyle.Solid;
                tc_det_UserName.BorderWidth = 1;
                tc_det_UserName.Controls.Add(lit_det_UserName);
                //tc_det_UserName.Visible = false;
                tr_det.Cells.Add(tc_det_UserName);

                TableCell tc_det_doc_code = new TableCell();
                Literal lit_det_doc_code = new Literal();
                lit_det_doc_code.Text = "&nbsp;" + drFF["sf_code"].ToString();
                tc_det_doc_code.BorderStyle = BorderStyle.Solid;
                tc_det_doc_code.BorderWidth = 1;
                tc_det_doc_code.Controls.Add(lit_det_doc_code);
                tc_det_doc_code.Visible = false;
                tr_det.Cells.Add(tc_det_doc_code);

                TableCell tc_det_doc_name = new TableCell();
                HyperLink lit_det_doc_name = new HyperLink();
                //lit_det_doc_name.Text = "&nbsp;" + drFF["SF_Name"].ToString();

                DataSet dsSf = new DataSet();
                SalesForce sf1 = new SalesForce();
                //dsSf = sf1.CheckSFNameVacant(drFF["sf_code"].ToString(), iMonth, iYear);
                //if (dsSf.Tables[0].Rows.Count > 0)
                //{
                //    string[] strVacant = dsSf.Tables[0].Rows[0].ItemArray.GetValue(0).ToString().Split(',');

                //    if (strVacant.Count() >= 2)
                //    {
                //        if ("( " + strVacant[0].Trim() + " )" != strVacant[1].Trim())
                //        {
                //            lit_det_doc_name.Text = strVacant[0] + "<span style='color: red;'>" + strVacant[1] + "</span>" + "<span style='color: red;'>" + dsSf.Tables[0].Rows[0].ItemArray.GetValue(1).ToString() + "</span>";
                //        }
                //        else
                //        {
                //            lit_det_doc_name.Text = strVacant[0];
                //        }
                //    }
                //    else
                //    {
                //        lit_det_doc_name.Text = dsSf.Tables[0].Rows[0].ItemArray.GetValue(0) + "<span style='color: red;'>" + dsSf.Tables[0].Rows[0].ItemArray.GetValue(1).ToString() + "</span>";
                //    }
                //}
                //else
                //{
                lit_det_doc_name.Text = "&nbsp;" + drFF["SF_Name"].ToString();// +'-' + drFF["Designation_Short_Name"].ToString() + '-' + drFF["sf_hq"].ToString();
                //}

                tc_det_doc_name.HorizontalAlign = HorizontalAlign.Left;
                tc_det_doc_name.BorderStyle = BorderStyle.Solid;
                tc_det_doc_name.Style.Add("font-family", "Calibri");
                tc_det_doc_name.BorderWidth = 1;
                tc_det_doc_name.Width = 200;
                tc_det_doc_name.Controls.Add(lit_det_doc_name);
                tr_det.Cells.Add(tc_det_doc_name);

                //TableCell tc_det_sf_HQ = new TableCell();
                //Literal lit_det_sf_hq = new Literal();
                //lit_det_sf_hq.Text = "&nbsp;" + drFF["Sf_HQ"].ToString();
                //tc_det_sf_HQ.Style.Add("font-family", "Calibri");
                //tc_det_sf_HQ.Width = 50;
                //tc_det_sf_HQ.BorderStyle = BorderStyle.Solid;
                //tc_det_sf_HQ.BorderWidth = 1;
                //tc_det_sf_HQ.HorizontalAlign = HorizontalAlign.Left;
                //tc_det_sf_HQ.Controls.Add(lit_det_sf_hq);
                ////tc_det_sf_HQ.Visible = false;
                //tr_det.Cells.Add(tc_det_sf_HQ);


                //TableCell tc_det_sf_des = new TableCell();
                //Literal lit_det_sf_des = new Literal();
                ////lit_det_sf_des.Text = "&nbsp;" + drFF["Designation_Short_Name"].ToString();
                //if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "2" || Session["sf_type"].ToString() == "3")
                //{
                //    lit_det_sf_des.Text = "&nbsp;" + drFF["Designation_Short_Name"].ToString();
                //}
                //else
                //{
                //    lit_det_sf_des.Text = "&nbsp;" + drFF["sf_Designation_Short_Name"].ToString();
                //}
                //tc_det_sf_des.BorderStyle = BorderStyle.Solid;
                //tc_det_sf_des.BorderWidth = 1;
                //tc_det_sf_des.Style.Add("font-family", "Calibri");
                //tc_det_sf_des.Width = 50;
                //tc_det_sf_des.HorizontalAlign = HorizontalAlign.Center;
                //tc_det_sf_des.Controls.Add(lit_det_sf_des);
                ////tc_det_sf_HQ.Visible = false;
                //tr_det.Cells.Add(tc_det_sf_des);
                Doctor Doc = new Doctor();

                string state_name = string.Empty;
                DataSet dsFF = Doc.Get_State_Name(drFF["sf_code"].ToString());
                if (dsFF.Tables[0].Rows.Count > 0)
                {
                    state_name = dsFF.Tables[0].Rows[0]["StateName"].ToString();
                }

                TableCell tc_det_Stae_Name = new TableCell();
                Literal lit_det_Stae_Name = new Literal();
                lit_det_Stae_Name.Text = "&nbsp;" + state_name;
                tc_det_Stae_Name.BorderStyle = BorderStyle.Solid;
                tc_det_Stae_Name.BorderWidth = 1;
                tc_det_Stae_Name.Style.Add("font-family", "Calibri");
                tc_det_Stae_Name.HorizontalAlign = HorizontalAlign.Left;
                tc_det_Stae_Name.Controls.Add(lit_det_Stae_Name);
                tc_det_Stae_Name.Width = 100;
                //tc_det_sf_HQ.Visible = false;
                tr_det.Cells.Add(tc_det_Stae_Name);

                TableCell tc_det_sf_doj = new TableCell();
                Literal lit_det_sf_doj = new Literal();
                lit_det_sf_doj.Text = "&nbsp;" + drFF["Sf_Joining_Date"].ToString();
                tc_det_sf_doj.BorderStyle = BorderStyle.Solid;
                tc_det_sf_doj.BorderWidth = 1;
                tc_det_sf_doj.Style.Add("font-family", "Calibri");
                tc_det_sf_doj.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_doj.Controls.Add(lit_det_sf_doj);
                tc_det_sf_doj.Width = 100;
                //tc_det_sf_HQ.Visible = false;
                tr_det.Cells.Add(tc_det_sf_doj);

                TableCell tc_det_sf_LastDCRDate = new TableCell();
                Literal lit_det_sf_LastDCRDate = new Literal();
                lit_det_sf_LastDCRDate.Text = "&nbsp;" + drFF["last_DCR_Date"].ToString();
                tc_det_sf_LastDCRDate.BorderStyle = BorderStyle.Solid;
                tc_det_sf_LastDCRDate.BorderWidth = 1;
                tc_det_sf_LastDCRDate.Style.Add("font-family", "Calibri");
                tc_det_sf_LastDCRDate.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_LastDCRDate.Controls.Add(lit_det_sf_LastDCRDate);
                tc_det_sf_LastDCRDate.Width = 100;
                //tc_det_sf_HQ.Visible = false;
                tr_det.Cells.Add(tc_det_sf_LastDCRDate);

                months = Convert.ToInt16(ViewState["months"].ToString());

                if (months > 0)
                {

                    tot_fldwrk = "";
                    tot_dr = "";
                    tot_doc_met = "";
                    tot_doc_calls_seen = "";
                    tot_CSH_calls_seen = "";
                    tot_Stock_Calls_Seen = "";
                    fldwrk_total = 0;
                    doctor_total = 0;
                    Chemist_total = 0;
                    Stock_toatal = 0;
                    Stock_calls_Seen_Total = 0;
                    Dcr_Leave = 0;
                    UnListDoc = 0;
                    Dcr_Sub_days = 0;
                    doc_met_total = 0;
                    UnLstdoc_calls_seen_total = 0;
                    doc_calls_seen_total = 0;
                    CSH_calls_seen_total = 0;
                    dblCoverage = 0.00;
                    dblaverage = 0.00;
                    no_half_day = "";
                    hafday_total = 0;

                    // DCR_Sub_Days
                    // DCR_TotalSubDaysQuery   
                    dsDoc = dcs.DCR_TotalSubDaysQuery(drFF["sf_code"].ToString(), divcode, iMonth, iYear);

                    if (dsDoc.Tables[0].Rows.Count > 0)
                        tot_Sub_days = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                    Dcr_Sub_days = Dcr_Sub_days + Convert.ToInt16(tot_Sub_days);

                    TableCell tc_det_sf_dsd = new TableCell();
                    Literal lit_det_sf_dsd = new Literal();
                    lit_det_sf_dsd.Text = Dcr_Sub_days.ToString();
                    tc_det_sf_dsd.BorderStyle = BorderStyle.Solid;
                    tc_det_sf_dsd.BorderWidth = 1;
                    tc_det_sf_dsd.Style.Add("font-family", "Calibri");
                    tc_det_sf_dsd.HorizontalAlign = HorizontalAlign.Center;
                    tc_det_sf_dsd.Controls.Add(lit_det_sf_dsd);
                    //tc_det_sf_HQ.Visible = false;
                    tr_det.Cells.Add(tc_det_sf_dsd);

                    // DCR_Sub_Days

                    // Field Work
                    if (drFF["sf_code"].ToString().Contains("MR"))
                    {
                        dsDoc = dcs.DCR_TotalFLDWRKQueryHF(drFF["sf_code"].ToString(), divcode, iMonth, iYear);
                    }
                    else
                    {
                        dsDoc = dcs.DCR_TotalFLDWRKQuery_MGRHF(drFF["sf_code"].ToString(), divcode, iMonth, iYear);
                    }

                    if (dsDoc.Tables[0].Rows.Count > 0)
                        tot_fldwrk = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                    no_half_day = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(1).ToString();

                    fldwrk_total = Convert.ToDecimal(fldwrk_total) + Convert.ToDecimal(tot_fldwrk);


                    hafday_total = hafday_total + Convert.ToInt16(no_half_day);

                    TableCell tc_det_sf_FLDWRK = new TableCell();
                    Literal lit_det_sf_FLDWRK = new Literal();
                    lit_det_sf_FLDWRK.Text = fldwrk_total.ToString();
                    tc_det_sf_FLDWRK.BorderStyle = BorderStyle.Solid;
                    tc_det_sf_FLDWRK.BorderWidth = 1;
                    tc_det_sf_FLDWRK.Style.Add("font-family", "Calibri");
                    tc_det_sf_FLDWRK.HorizontalAlign = HorizontalAlign.Center;
                    tc_det_sf_FLDWRK.VerticalAlign = VerticalAlign.Middle;
                    tc_det_sf_FLDWRK.Controls.Add(lit_det_sf_FLDWRK);
                    tr_det.Cells.Add(tc_det_sf_FLDWRK);




                    // half day




                    TableCell tc_det_sf_halfday = new TableCell();
                    Literal lit_det_sf_halfday = new Literal();
                    lit_det_sf_halfday.Text = hafday_total.ToString();
                    tc_det_sf_halfday.BorderStyle = BorderStyle.Solid;
                    tc_det_sf_halfday.BorderWidth = 1;
                    tc_det_sf_halfday.Style.Add("font-family", "Calibri");
                    tc_det_sf_halfday.HorizontalAlign = HorizontalAlign.Center;
                    tc_det_sf_halfday.VerticalAlign = VerticalAlign.Middle;
                    tc_det_sf_halfday.Controls.Add(lit_det_sf_halfday);
                    tr_det.Cells.Add(tc_det_sf_halfday);

                    // Leave

                    dsDoc = dcs.DCR_TotalLeaveQuery(drFF["sf_code"].ToString(), divcode, iMonth, iYear);

                    if (dsDoc.Tables[0].Rows.Count > 0)
                        tot_Dcr_Leave = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                    Dcr_Leave = Convert.ToInt16(tot_Dcr_Leave);

                    TableCell tc_det_sf_Leave = new TableCell();
                    Literal lit_det_sf_Leave = new Literal();
                    lit_det_sf_Leave.Text = Dcr_Leave.ToString();
                    tc_det_sf_Leave.BorderStyle = BorderStyle.Solid;
                    tc_det_sf_Leave.Style.Add("font-family", "Calibri");
                    tc_det_sf_Leave.BorderWidth = 1;
                    tc_det_sf_Leave.HorizontalAlign = HorizontalAlign.Center;
                    tc_det_sf_Leave.Controls.Add(lit_det_sf_Leave);
                    //tc_det_sf_HQ.Visible = false;
                    tr_det.Cells.Add(tc_det_sf_Leave);

                    // Leave

                    // Total Doctors
                    sCurrentDate = months + "-01-" + iYear;
                    dtCurrent = Convert.ToDateTime(sCurrentDate);

                    dsDoc = dcs.New_DCR_Visit_TotalDocQuery(drFF["sf_code"].ToString(), divcode, iMonth, iYear);

                    if (dsDoc.Tables[0].Rows.Count > 0)
                        tot_dr = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                    doctor_total = doctor_total + Convert.ToInt32(tot_dr);

                    // Total Doctors

                    ////DRs Calls Seen

                    //dsDoc = dcs.DCR_Doc_Calls_Seen(drFF["sf_code"].ToString(), divcode, iMonth, iYear);

                    //if (dsDoc.Tables[0].Rows.Count > 0)
                    //    tot_doc_calls_seen = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                    //doc_calls_seen_total = doc_calls_seen_total + Convert.ToInt16(tot_doc_calls_seen);

                    TableCell tc_det_sf_tot_doc = new TableCell();
                    Literal lit_det_sf_tot_doc = new Literal();
                    //  lit_det_sf_tot_doc.Text = "&nbsp;" + doc_calls_seen_total.ToString();
                    lit_det_sf_tot_doc.Text = doctor_total.ToString();
                    tc_det_sf_tot_doc.BorderStyle = BorderStyle.Solid;
                    tc_det_sf_tot_doc.BorderWidth = 1;
                    tc_det_sf_tot_doc.Style.Add("font-family", "Calibri");
                    tc_det_sf_tot_doc.HorizontalAlign = HorizontalAlign.Center;
                    tc_det_sf_tot_doc.VerticalAlign = VerticalAlign.Middle;
                    tc_det_sf_tot_doc.Controls.Add(lit_det_sf_tot_doc);
                    tr_det.Cells.Add(tc_det_sf_tot_doc);

                    //DRs Calls Seen

                    //Call Average

                    decimal RoundLstCallAvg = new decimal();
                    if (fldwrk_total > 0)
                    {
                        //dblaverage = Convert.ToDouble((Convert.ToDecimal(doc_calls_seen_total) / Convert.ToDecimal(fldwrk_total)));
                        dblaverage = Convert.ToDouble((Convert.ToDecimal(doctor_total) / Convert.ToDecimal(fldwrk_total)));
                        RoundLstCallAvg = Math.Round((decimal)dblaverage, 2);
                    }
                    else
                    {
                        dblaverage = 0;
                    }

                    if (dblaverage != 0.0)
                    {
                        TableCell tc_det_average = new TableCell();
                        Literal lit_det_average = new Literal();
                        lit_det_average.Text = RoundLstCallAvg.ToString();
                        tc_det_average.BorderStyle = BorderStyle.Solid;
                        tc_det_average.BorderWidth = 1;
                        tc_det_average.Style.Add("font-family", "Calibri");
                        tc_det_average.HorizontalAlign = HorizontalAlign.Center;
                        tc_det_average.VerticalAlign = VerticalAlign.Middle;
                        tc_det_average.Controls.Add(lit_det_average);
                        tr_det.Cells.Add(tc_det_average);
                    }
                    else
                    {
                        TableCell tc_det_average = new TableCell();
                        Literal lit_det_average = new Literal();
                        lit_det_average.Text = "0.0";
                        tc_det_average.BorderStyle = BorderStyle.Solid;
                        tc_det_average.BorderWidth = 1;
                        tc_det_average.Style.Add("font-family", "Calibri");
                        tc_det_average.HorizontalAlign = HorizontalAlign.Center;
                        tc_det_average.VerticalAlign = VerticalAlign.Middle;
                        tc_det_average.Controls.Add(lit_det_average);
                        tr_det.Cells.Add(tc_det_average);
                    }

                    // Call Average

                    // Chemist tot

                    dsDoc = dcs.New_DCR_TotalChemistQuery(drFF["sf_code"].ToString(), divcode, iMonth, iYear);

                    if (dsDoc.Tables[0].Rows.Count > 0)
                        Chemist_visit = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                    Chemist_total = Chemist_total + Convert.ToInt16(Chemist_visit);



                    // Chemist tot

                    //Chemist Seen

                    //dsDoc = dcs.DCR_CSH_Calls_Seen(drFF["sf_code"].ToString(), divcode, iMonth, iYear);

                    //if (dsDoc.Tables[0].Rows.Count > 0)
                    //    tot_CSH_calls_seen = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                    //CSH_calls_seen_total = CSH_calls_seen_total + Convert.ToInt16(tot_CSH_calls_seen);

                    TableCell tc_det_sf_tot_Chemist = new TableCell();
                    Literal lit_det_sf_tot_Chemist = new Literal();
                    //lit_det_sf_tot_Chemist.Text = "&nbsp;" + CSH_calls_seen_total.ToString();
                    lit_det_sf_tot_Chemist.Text = Chemist_total.ToString();

                    tc_det_sf_tot_Chemist.BorderStyle = BorderStyle.Solid;
                    tc_det_sf_tot_Chemist.BorderWidth = 1;
                    tc_det_sf_tot_Chemist.Style.Add("font-family", "Calibri");
                    tc_det_sf_tot_Chemist.HorizontalAlign = HorizontalAlign.Center;
                    tc_det_sf_tot_Chemist.VerticalAlign = VerticalAlign.Middle;
                    tc_det_sf_tot_Chemist.Controls.Add(lit_det_sf_tot_Chemist);
                    tr_det.Cells.Add(tc_det_sf_tot_Chemist);
                    //Chemist Seen

                    // Chemist Call Average    
                    decimal RoundChemCallAvg = new decimal();
                    if (fldwrk_total > 0)
                    {
                        //dblaverage = Convert.ToDouble((Convert.ToDecimal(CSH_calls_seen_total) / Convert.ToDecimal(fldwrk_total)));
                        dblaverage = Convert.ToDouble((Convert.ToDecimal(Chemist_total) / Convert.ToDecimal(fldwrk_total)));
                        RoundChemCallAvg = Math.Round((decimal)dblaverage, 2);
                    }
                    else
                    {
                        dblaverage = 0;
                    }

                    if (dblaverage != 0.0)
                    {
                        TableCell tc_det_average = new TableCell();
                        Literal lit_det_average = new Literal();
                        lit_det_average.Text = RoundChemCallAvg.ToString();
                        tc_det_average.BorderStyle = BorderStyle.Solid;
                        tc_det_average.BorderWidth = 1;
                        tc_det_average.Style.Add("font-family", "Calibri");
                        tc_det_average.HorizontalAlign = HorizontalAlign.Center;
                        tc_det_average.VerticalAlign = VerticalAlign.Middle;
                        tc_det_average.Controls.Add(lit_det_average);
                        tr_det.Cells.Add(tc_det_average);
                    }
                    else
                    {
                        TableCell tc_det_average = new TableCell();
                        Literal lit_det_average = new Literal();
                        lit_det_average.Text = "0.0";
                        tc_det_average.BorderStyle = BorderStyle.Solid;
                        tc_det_average.BorderWidth = 1;
                        tc_det_sf_Leave.Style.Add("font-family", "Calibri");
                        tc_det_average.HorizontalAlign = HorizontalAlign.Center;
                        tc_det_average.VerticalAlign = VerticalAlign.Middle;
                        tc_det_average.Controls.Add(lit_det_average);
                        tr_det.Cells.Add(tc_det_average);
                    }

                    // Chemist Call Average

                    // Chemist POB

                    //dsDoc = dcs.Get_Call_Total_Chemist_Visit_Report(drFF["sf_code"].ToString(), divcode);

                    //if (dsDoc.Tables[0].Rows.Count > 0)
                    //    ChemistPOB_visit = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                    //ChemistPOB_total = ChemistPOB_total + Convert.ToInt16(ChemistPOB_visit);

                    TableCell tc_det_sf_Chemist_POB = new TableCell();
                    Literal lit_det_sf_tot_POB = new Literal();
                    lit_det_sf_tot_POB.Text = "0";
                    tc_det_sf_Chemist_POB.BorderStyle = BorderStyle.Solid;
                    tc_det_sf_Chemist_POB.BorderWidth = 1;
                    tc_det_sf_Chemist_POB.Style.Add("font-family", "Calibri");
                    tc_det_sf_Chemist_POB.Visible = false;
                    tc_det_sf_Chemist_POB.HorizontalAlign = HorizontalAlign.Center;
                    tc_det_sf_Chemist_POB.VerticalAlign = VerticalAlign.Middle;
                    tc_det_sf_Chemist_POB.Controls.Add(lit_det_sf_tot_POB);
                    tr_det.Cells.Add(tc_det_sf_Chemist_POB);

                    // Chemist POB

                    // Stock tot

                    dsDoc = dcs.New_DCR_TotalStockistQuery(drFF["sf_code"].ToString(), divcode, iMonth, iYear);

                    if (dsDoc.Tables[0].Rows.Count > 0)
                        Stock_Visit = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                    Stock_toatal = Stock_toatal + Convert.ToInt16(Stock_Visit);


                    // Stock tot

                    //Stock Calls Seen                   


                    //dsDoc = dcs.DCR_Stock_Calls_Seen(drFF["sf_code"].ToString(), divcode, iMonth, iYear);

                    //if (dsDoc.Tables[0].Rows.Count > 0)
                    //    tot_Stock_Calls_Seen = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                    //Stock_calls_Seen_Total = Stock_calls_Seen_Total + Convert.ToInt16(tot_Stock_Calls_Seen);

                    TableCell tc_det_sf_tot_Stock = new TableCell();
                    Literal lit_det_sf_tot_Stock = new Literal();
                    // lit_det_sf_tot_Stock.Text = "&nbsp;" + Stock_calls_Seen_Total.ToString();
                    lit_det_sf_tot_Stock.Text = Stock_toatal.ToString();
                    tc_det_sf_tot_Stock.BorderStyle = BorderStyle.Solid;
                    tc_det_sf_tot_Stock.BorderWidth = 1;
                    tc_det_sf_tot_Stock.HorizontalAlign = HorizontalAlign.Center;
                    tc_det_sf_tot_Stock.VerticalAlign = VerticalAlign.Middle;
                    tc_det_sf_tot_Stock.Controls.Add(lit_det_sf_tot_Stock);
                    tr_det.Cells.Add(tc_det_sf_tot_Stock);

                    //Stock Calls Seen

                    // Call Avg Stock

                    //dsDoc = dcs.Get_Call_Total_Stock_Visit_Report(drFF["sf_code"].ToString(), divcode);

                    //if (dsDoc.Tables[0].Rows.Count > 0)
                    //    Stock_Visit = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                    //Stock_toatal = Stock_toatal + Convert.ToInt16(Stock_Visit);

                    decimal RoundStockCallAvg = new decimal();
                    if (fldwrk_total > 0)
                    {
                        //dblaverage = Convert.ToDouble((Convert.ToDecimal(Stock_calls_Seen_Total) / Convert.ToDecimal(fldwrk_total)));

                        dblaverage = Convert.ToDouble((Convert.ToDecimal(Stock_toatal) / Convert.ToDecimal(fldwrk_total)));
                        RoundStockCallAvg = Math.Round((decimal)dblaverage, 2);

                    }
                    else
                    {
                        dblaverage = 0;
                    }

                    if (dblaverage != 0.0)
                    {
                        TableCell tc_det_sf_Call_Avg_Stock = new TableCell();
                        Literal lit_det_sf_Call_Avg_Stock = new Literal();
                        lit_det_sf_Call_Avg_Stock.Text = RoundStockCallAvg.ToString();
                        tc_det_sf_Call_Avg_Stock.Style.Add("font-family", "Calibri");
                        tc_det_sf_Call_Avg_Stock.BorderStyle = BorderStyle.Solid;
                        tc_det_sf_Call_Avg_Stock.BorderWidth = 1;
                        tc_det_sf_Call_Avg_Stock.HorizontalAlign = HorizontalAlign.Center;
                        tc_det_sf_Call_Avg_Stock.VerticalAlign = VerticalAlign.Middle;
                        tc_det_sf_Call_Avg_Stock.Controls.Add(lit_det_sf_Call_Avg_Stock);
                        tr_det.Cells.Add(tc_det_sf_Call_Avg_Stock);
                    }
                    else
                    {
                        TableCell tc_det_sf_Call_Avg_Stock = new TableCell();
                        Literal lit_det_sf_Call_Avg_Stock = new Literal();
                        lit_det_sf_Call_Avg_Stock.Text = "0.0";
                        tc_det_sf_Call_Avg_Stock.BorderStyle = BorderStyle.Solid;
                        tc_det_sf_Call_Avg_Stock.Style.Add("font-family", "Calibri");
                        tc_det_sf_Call_Avg_Stock.BorderWidth = 1;
                        tc_det_sf_Call_Avg_Stock.HorizontalAlign = HorizontalAlign.Center;
                        tc_det_sf_Call_Avg_Stock.VerticalAlign = VerticalAlign.Middle;
                        tc_det_sf_Call_Avg_Stock.Controls.Add(lit_det_sf_Call_Avg_Stock);
                        tr_det.Cells.Add(tc_det_sf_Call_Avg_Stock);
                    }

                    // Call Avg Stock

                    // Unlist Doc tot

                    dsDoc = dcs.New_DCR_TotalUnlstDocQuery(drFF["sf_code"].ToString(), divcode, iMonth, iYear);

                    if (dsDoc.Tables[0].Rows.Count > 0)
                        UnlistVisit = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                    UnListDoc = UnListDoc + Convert.ToInt16(UnlistVisit);

                    // Unlist Doc tot

                    // UnLstDRs Calls Seen

                    //dsDoc = dcs.DCR_Unlst_Doc_Calls_Seen(drFF["sf_code"].ToString(), divcode, iMonth, iYear);

                    //if (dsDoc.Tables[0].Rows.Count > 0)
                    //    tot_doc_Unlstcalls_seen = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                    //UnLstdoc_calls_seen_total = UnLstdoc_calls_seen_total + Convert.ToInt16(tot_doc_Unlstcalls_seen);

                    TableCell tc_det_sf_UnList_tot_Stock = new TableCell();
                    Literal lit_det_sf_UnList_tot_Stock = new Literal();
                    //lit_det_sf_UnList_tot_Stock.Text = "&nbsp;" + UnLstdoc_calls_seen_total.ToString();
                    lit_det_sf_UnList_tot_Stock.Text = UnListDoc.ToString();
                    tc_det_sf_UnList_tot_Stock.BorderStyle = BorderStyle.Solid;
                    tc_det_sf_UnList_tot_Stock.Style.Add("font-family", "Calibri");
                    tc_det_sf_UnList_tot_Stock.BorderWidth = 1;
                    tc_det_sf_UnList_tot_Stock.HorizontalAlign = HorizontalAlign.Center;
                    tc_det_sf_UnList_tot_Stock.VerticalAlign = VerticalAlign.Middle;
                    tc_det_sf_UnList_tot_Stock.Controls.Add(lit_det_sf_UnList_tot_Stock);
                    tr_det.Cells.Add(tc_det_sf_UnList_tot_Stock);

                    // UnLstDRs Calls Seen

                    //Call Average
                    decimal RoundUnLstCallAvg = new decimal();
                    if (fldwrk_total > 0)
                    {
                        //dblaverage = Convert.ToDouble((Convert.ToDecimal(UnLstdoc_calls_seen_total) / Convert.ToDecimal(fldwrk_total)));
                        dblaverage = Convert.ToDouble((Convert.ToDecimal(UnListDoc) / Convert.ToDecimal(fldwrk_total)));
                        RoundUnLstCallAvg = Math.Round((decimal)dblaverage, 2);
                    }
                    else
                    {
                        dblaverage = 0;
                    }

                    if (dblaverage != 0.0 && dblaverage != 0)
                    {
                        TableCell tc_det_average = new TableCell();
                        Literal lit_det_average = new Literal();
                        lit_det_average.Text = RoundUnLstCallAvg.ToString();
                        tc_det_average.Style.Add("font-family", "Calibri");
                        tc_det_average.BorderStyle = BorderStyle.Solid;
                        tc_det_average.BorderWidth = 1;
                        tc_det_average.HorizontalAlign = HorizontalAlign.Center;
                        tc_det_average.VerticalAlign = VerticalAlign.Middle;
                        tc_det_average.Controls.Add(lit_det_average);
                        tr_det.Cells.Add(tc_det_average);
                    }
                    else
                    {
                        TableCell tc_det_average = new TableCell();
                        Literal lit_det_average = new Literal();
                        lit_det_average.Text = "0.0";
                        tc_det_average.Style.Add("font-family", "Calibri");
                        tc_det_average.BorderStyle = BorderStyle.Solid;
                        tc_det_average.BorderWidth = 1;
                        tc_det_average.HorizontalAlign = HorizontalAlign.Center;
                        tc_det_average.VerticalAlign = VerticalAlign.Middle;
                        tc_det_average.Controls.Add(lit_det_average);
                        tr_det.Cells.Add(tc_det_average);
                    }

                    // Call Average 

                    // Remarks

                    TableCell tc_det_doc_Remarks = new TableCell();
                    HyperLink lit_det_doc_Remarks = new HyperLink();
                    lit_det_doc_Remarks.Text = "&nbsp;" + "Click here";
                    sURL = "rptRemarks.aspx?sf_Name=" + drFF["SF_Name"].ToString() + "&sf_code=" + drFF["sf_code"].ToString() + "&Year=" + iYear + "&Month=" + iMonth + "";

                    lit_det_doc_Remarks.Attributes["onclick"] = "javascript:window.open('" + sURL + "' ,'','resizable=yes,toolbar=no,menubar=no,scrollbars=1,status=no,width=500,height=600,left=0,top=0');";
                    lit_det_doc_Remarks.NavigateUrl = "#";

                    tc_det_doc_Remarks.BorderStyle = BorderStyle.Solid;
                    tc_det_doc_Remarks.Style.Add("font-family", "Calibri");
                    tc_det_doc_Remarks.BorderWidth = 1;
                    tc_det_doc_Remarks.Width = 50;

                    tc_det_doc_Remarks.Controls.Add(lit_det_doc_Remarks);
                    tr_det.Cells.Add(tc_det_doc_Remarks);
                    // Remarks
                }
                tbl.Rows.Add(tr_det);
            }
        }
    }

    private void FillPeriodically()
    {
        tbl.Rows.Clear();
        doctor_total = 0;
        BindSf_Code();

        TableRow tr_lst_det = new TableRow();

        TableCell tc_SNo = new TableCell();
        tc_SNo.BorderStyle = BorderStyle.Solid;
        tc_SNo.BorderWidth = 1;
        tc_SNo.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
        tc_SNo.Style.Add("color", "white");
        tc_SNo.Style.Add("font-weight", "bold");
        tc_SNo.Style.Add("border-color", "Black");
        tc_SNo.Width = 50;
        Literal lit_SNo = new Literal();
        lit_SNo.Text = "S.No";
        tc_SNo.Controls.Add(lit_SNo);
        tr_lst_det.Cells.Add(tc_SNo);

        TableCell tc_DR_DCR_Month = new TableCell();
        tc_DR_DCR_Month.BorderStyle = BorderStyle.Solid;
        tc_DR_DCR_Month.BorderWidth = 1;
        //tc_DR_DCR_Month.BackColor = System.Drawing.Color.LightSteelBlue;
        tc_DR_DCR_Month.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
        tc_DR_DCR_Month.Style.Add("color", "white");
        tc_DR_DCR_Month.Style.Add("font-weight", "bold");
        tc_DR_DCR_Month.Style.Add("border-color", "Black");
        tc_DR_DCR_Month.Style.Add("border-color", "Black");
        tc_DR_DCR_Month.Width = 500;
        Literal lit_DR_DCR_Month = new Literal();
        lit_DR_DCR_Month.Text = "<center>Month</center>";
        tc_DR_DCR_Month.Controls.Add(lit_DR_DCR_Month);
        tr_lst_det.Cells.Add(tc_DR_DCR_Month);

        TableCell tc_DR_DCR_SubDays = new TableCell();
        tc_DR_DCR_SubDays.BorderStyle = BorderStyle.Solid;
        tc_DR_DCR_SubDays.BorderWidth = 1;
        tc_DR_DCR_SubDays.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
        tc_DR_DCR_SubDays.Width = 500;
        tc_DR_DCR_SubDays.Style.Add("color", "white");
        tc_DR_DCR_SubDays.Style.Add("font-weight", "bold");
        tc_DR_DCR_SubDays.Style.Add("border-color", "Black");
        Literal lit_DR_DCR_SubDays = new Literal();
        lit_DR_DCR_SubDays.Text = "<center>Dcr Sub.Days</center>";
        tc_DR_DCR_SubDays.Controls.Add(lit_DR_DCR_SubDays);
        tr_lst_det.Cells.Add(tc_DR_DCR_SubDays);

        TableCell tc_DR_FldWrk = new TableCell();
        tc_DR_FldWrk.BorderStyle = BorderStyle.Solid;
        tc_DR_FldWrk.BorderWidth = 1;
        tc_DR_FldWrk.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
        tc_DR_FldWrk.Style.Add("color", "white");
        tc_DR_FldWrk.Style.Add("font-weight", "bold");
        tc_DR_FldWrk.Style.Add("border-color", "Black");
        tc_DR_FldWrk.Width = 500;
        Literal lit_DR_FldWrk = new Literal();
        lit_DR_FldWrk.Text = "<center>No.of FWD</center>";
        tc_DR_FldWrk.Controls.Add(lit_DR_FldWrk);
        tr_lst_det.Cells.Add(tc_DR_FldWrk);

        TableCell tc_DR_Leave = new TableCell();
        tc_DR_Leave.BorderStyle = BorderStyle.Solid;
        tc_DR_Leave.BorderWidth = 1;
        tc_DR_Leave.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
        tc_DR_Leave.Style.Add("color", "white");
        tc_DR_Leave.Style.Add("font-weight", "bold");
        tc_DR_Leave.Style.Add("border-color", "Black");
        tc_DR_Leave.Width = 500;
        Literal lit_DR_Leave = new Literal();
        lit_DR_Leave.Text = "<center>Leave</center>";
        tc_DR_Leave.Controls.Add(lit_DR_Leave);
        tr_lst_det.Cells.Add(tc_DR_Leave);

        TableCell tc_DR_Total = new TableCell();
        tc_DR_Total.BorderStyle = BorderStyle.Solid;
        tc_DR_Total.BorderWidth = 1;
        tc_DR_Total.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
        tc_DR_Total.Style.Add("color", "white");
        tc_DR_Total.Style.Add("font-weight", "bold");
        tc_DR_Total.Style.Add("border-color", "Black");
        tc_DR_Total.Width = 500;
        Literal lit_DR_Total = new Literal();
        lit_DR_Total.Text = "<center>LDrs Seen</center>";
        tc_DR_Total.Controls.Add(lit_DR_Total);
        tr_lst_det.Cells.Add(tc_DR_Total);

        TableCell tc_average = new TableCell();
        tc_average.BorderStyle = BorderStyle.Solid;
        tc_average.BorderWidth = 1;
        tc_average.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
        tc_average.Style.Add("color", "white");
        tc_average.Style.Add("font-weight", "bold");
        tc_average.Style.Add("border-color", "Black");
        tc_average.Width = 500;
        Literal lit_average = new Literal();
        lit_average.Text = "<center>Call Avg </center>";
        tc_average.Controls.Add(lit_average);
        tr_lst_det.Cells.Add(tc_average);

        TableCell tc_Docs_chemmet = new TableCell();
        tc_Docs_chemmet.BorderStyle = BorderStyle.Solid;
        tc_Docs_chemmet.BorderWidth = 1;
        tc_Docs_chemmet.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
        tc_Docs_chemmet.Style.Add("color", "white");
        tc_Docs_chemmet.Style.Add("font-weight", "bold");
        tc_Docs_chemmet.Style.Add("border-color", "Black");
        tc_Docs_chemmet.Width = 500;
        Literal lit_Docs_Chemmet = new Literal();
        lit_Docs_Chemmet.Text = "<center>Chmist Seen</center>";
        tc_Docs_chemmet.Controls.Add(lit_Docs_Chemmet);
        tr_lst_det.Cells.Add(tc_Docs_chemmet);

        TableCell tc_Docs_CallAvg = new TableCell();
        tc_Docs_CallAvg.BorderStyle = BorderStyle.Solid;
        tc_Docs_CallAvg.BorderWidth = 1;
        tc_Docs_CallAvg.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
        tc_Docs_CallAvg.Style.Add("color", "white");
        tc_Docs_CallAvg.Style.Add("font-weight", "bold");
        tc_Docs_CallAvg.Style.Add("border-color", "Black");
        tc_Docs_CallAvg.Width = 500;
        Literal lit_Docs_CallAvg = new Literal();
        lit_Docs_CallAvg.Text = "<center>Call Avg</center>";
        tc_Docs_CallAvg.Controls.Add(lit_Docs_CallAvg);
        tr_lst_det.Cells.Add(tc_Docs_CallAvg);

        TableCell tc_Docs_ChemPOB = new TableCell();
        tc_Docs_ChemPOB.BorderStyle = BorderStyle.Solid;
        tc_Docs_ChemPOB.BorderWidth = 1;
        tc_Docs_ChemPOB.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
        tc_Docs_ChemPOB.Style.Add("color", "white");
        tc_Docs_ChemPOB.Style.Add("font-weight", "bold");
        tc_Docs_ChemPOB.Style.Add("border-color", "Black");
        tc_Docs_ChemPOB.Width = 500;
        Literal lit_Docs_ChemPOB = new Literal();
        lit_Docs_ChemPOB.Text = "<center>Chem.POB</center>";
        tc_Docs_ChemPOB.Visible = false;
        tc_Docs_ChemPOB.Controls.Add(lit_Docs_ChemPOB);
        tr_lst_det.Cells.Add(tc_Docs_ChemPOB);

        TableCell tc_Docs_Stockmet = new TableCell();
        tc_Docs_Stockmet.BorderStyle = BorderStyle.Solid;
        tc_Docs_Stockmet.BorderWidth = 1;
        tc_Docs_Stockmet.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
        tc_Docs_Stockmet.Style.Add("color", "white");
        tc_Docs_Stockmet.Style.Add("font-weight", "bold");
        tc_Docs_Stockmet.Style.Add("border-color", "Black");
        tc_Docs_Stockmet.Width = 500;
        Literal lit_Docs_Stockmet = new Literal();
        lit_Docs_Stockmet.Text = "<center>Stockist Seen</center>";
        tc_Docs_Stockmet.Controls.Add(lit_Docs_Stockmet);
        tr_lst_det.Cells.Add(tc_Docs_Stockmet);

        TableCell tc_Docs_Stock_CallAvg = new TableCell();
        tc_Docs_Stock_CallAvg.BorderStyle = BorderStyle.Solid;
        tc_Docs_Stock_CallAvg.BorderWidth = 1;
        tc_Docs_Stock_CallAvg.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
        tc_Docs_Stock_CallAvg.Style.Add("color", "white");
        tc_Docs_Stock_CallAvg.Style.Add("font-weight", "bold");
        tc_Docs_Stock_CallAvg.Style.Add("border-color", "Black");
        tc_Docs_Stock_CallAvg.Width = 500;
        Literal lit_Docs_Stock_CallAvg = new Literal();
        lit_Docs_Stock_CallAvg.Text = "<center>Call Avg</center>";
        tc_Docs_Stock_CallAvg.Controls.Add(lit_Docs_Stock_CallAvg);
        tr_lst_det.Cells.Add(tc_Docs_Stock_CallAvg);

        TableCell tc_Docs_New_Drs_met = new TableCell();
        tc_Docs_New_Drs_met.BorderStyle = BorderStyle.Solid;
        tc_Docs_New_Drs_met.BorderWidth = 1;
        tc_Docs_New_Drs_met.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
        tc_Docs_New_Drs_met.Style.Add("color", "white");
        tc_Docs_New_Drs_met.Style.Add("font-weight", "bold");
        tc_Docs_New_Drs_met.Style.Add("border-color", "Black");
        tc_Docs_New_Drs_met.Width = 500;
        Literal lit_Docs_New_Drs_met = new Literal();
        lit_Docs_New_Drs_met.Text = "<center>UnLDrs Seen</center>";
        tc_Docs_New_Drs_met.Controls.Add(lit_Docs_New_Drs_met);
        tr_lst_det.Cells.Add(tc_Docs_New_Drs_met);

        TableCell tc_Docs_New_Call_Avg = new TableCell();
        tc_Docs_New_Call_Avg.BorderStyle = BorderStyle.Solid;
        tc_Docs_New_Call_Avg.BorderWidth = 1;
        tc_Docs_New_Call_Avg.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
        tc_Docs_New_Call_Avg.Style.Add("color", "white");
        tc_Docs_New_Call_Avg.Style.Add("font-weight", "bold");
        tc_Docs_New_Call_Avg.Style.Add("border-color", "Black");
        tc_Docs_New_Call_Avg.Width = 500;
        Literal lit_Docs_New_Call_Avg = new Literal();
        lit_Docs_New_Call_Avg.Text = "<center>Call Avg</center>";
        tc_Docs_New_Call_Avg.Controls.Add(lit_Docs_New_Call_Avg);
        tr_lst_det.Cells.Add(tc_Docs_New_Call_Avg);

        TableCell tc_Docs_Remarks = new TableCell();
        tc_Docs_Remarks.BorderStyle = BorderStyle.Solid;
        tc_Docs_Remarks.BorderWidth = 1;
        tc_Docs_Remarks.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
        tc_Docs_Remarks.Style.Add("color", "white");
        tc_Docs_Remarks.Style.Add("font-weight", "bold");
        tc_Docs_Remarks.Style.Add("border-color", "Black");
        tc_Docs_Remarks.Width = 500;
        Literal lit_Docs_Remarks = new Literal();
        lit_Docs_Remarks.Text = "<center>Remarks</center>";
        tc_Docs_Remarks.Controls.Add(lit_Docs_Remarks);
        tr_lst_det.Cells.Add(tc_Docs_Remarks);

        tbl.Rows.Add(tr_lst_det);

        // Details Section
        string sURL = string.Empty;
        int iCount = 0;
        int iCnt = 0;
        int imonth = 0;
        int iyear = 0;
        DCR dcs = new DCR();

        int months = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
        int cmonth = Convert.ToInt32(FMonth);
        int cyear = Convert.ToInt32(FYear);

        ViewState["months"] = months;
        ViewState["cmonth"] = cmonth;
        ViewState["cyear"] = cyear;


        int iTotCal = 0;
        int iTotLeave = 0;
        Dcr_Leave = 0;
        int iSumLeave = 0;
        double itotDocavg = 0;
        double itotChemavg = 0;
        int itotStockist = 0;
        double itotStockistavg = 0;
        int itotUnLstDoc = 0;
        double itotUnLstDocavg = 0;
        int iTotChem = 0;
        int iSumChem = 0;
        double iSumDocavg = 0;
        double iSumChemavg = 0;
        int iSumStock = 0;
        double iSumStockavg = 0;
        int iSumUnLst = 0;
        double iSumUnLstavg = 0;
        int isum = 0;


        for (int j = 1; j <= months + 1; j++)
        {

            TableRow tr_det = new TableRow();

            if (months >= 0)
            {
                //Sub Header


                ListedDR lstDR = new ListedDR();

                iCount += 1;
                TableCell tc_det_SNo = new TableCell();
                Literal lit_det_SNo = new Literal();
                lit_det_SNo.Text = "<center>" + iCount.ToString() + "</center>";
                tc_det_SNo.BorderStyle = BorderStyle.Solid;
                tc_det_SNo.BorderWidth = 1;
                tc_det_SNo.Width = 50;
                tc_det_SNo.Controls.Add(lit_det_SNo);
                tr_det.Cells.Add(tc_det_SNo);

                TableCell tc_month = new TableCell();
                Literal lit_month = new Literal();
                lit_month.Text = "&nbsp;" + sf.getMonthName(cmonth.ToString()).Substring(0, 3);
                tc_month.BorderStyle = BorderStyle.Solid;
                tc_month.BorderWidth = 1;
                tc_month.HorizontalAlign = HorizontalAlign.Center;
                tc_month.Controls.Add(lit_month);
                tr_det.Cells.Add(tc_month);



                //months = Convert.ToInt16(ViewState["months"].ToString());
                //cmonth = Convert.ToInt16(ViewState["cmonth"].ToString());
                //cyear = Convert.ToInt16(ViewState["cyear"].ToString());

                // months = Convert.ToInt16(ViewState["months"].ToString());

                tot_fldwrk = "";
                tot_dr = "";
                tot_doc_met = "";
                tot_doc_calls_seen = "";
                tot_Dcr_Leave = "";
                Chemist_visit = "";
                Stock_Visit = "";
                UnlistVisit = "";
                tot_doc_Unlstcalls_seen = "";
                tot_CSH_calls_seen = "";
                tot_Stock_Calls_Seen = "";

                fldwrk_total = 0;
                doctor_total = 0;
                Chemist_total = 0;
                Stock_toatal = 0;
                UnListDoc = 0;
                Dcr_Sub_days = 0;
                doc_met_total = 0;
                doc_calls_seen_total = 0;
                CSH_calls_seen_total = 0;
                Stock_calls_Seen_Total = 0;
                dblCoverage = 0.00;
                dblaverage = 0.00;
                tot_Sub_days = "";

                // DCR_Sub_Days

                dsDoc = dcs.DCR_TotalSubDaysQuery(sfCode, divcode, cmonth, cyear);

                if (dsDoc.Tables[0].Rows.Count > 0)
                    tot_Sub_days = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                Dcr_Sub_days = Dcr_Sub_days + Convert.ToInt16(tot_Sub_days);

                TableCell tc_det_sf_dsd = new TableCell();
                Literal lit_det_sf_dsd = new Literal();
                lit_det_sf_dsd.Text = "&nbsp;" + Dcr_Sub_days.ToString();
                tc_det_sf_dsd.BorderStyle = BorderStyle.Solid;
                tc_det_sf_dsd.BorderWidth = 1;
                tc_det_sf_dsd.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_dsd.Controls.Add(lit_det_sf_dsd);
                //tc_det_sf_HQ.Visible = false;
                tr_det.Cells.Add(tc_det_sf_dsd);

                // DCR_Sub_Days

                // Field Work

                //dsDoc = dcs.DCR_TotalFLDWRKQuery(sfCode, divcode, cmonth, cyear);

                if (sfCode.Contains("MR"))
                {
                    dsDoc = dcs.DCR_TotalFLDWRKQuery(sfCode, divcode, cmonth, cyear);
                }
                else
                {
                    dsDoc = dcs.DCR_TotalFLDWRKQuery_MGR(sfCode, divcode, cmonth, cyear);
                }

                if (dsDoc.Tables[0].Rows.Count > 0)
                    tot_fldwrk = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                fldwrk_total = fldwrk_total + Convert.ToInt16(tot_fldwrk);

                TableCell tc_det_sf_FLDWRK = new TableCell();
                Literal lit_det_sf_FLDWRK = new Literal();
                lit_det_sf_FLDWRK.Text = "&nbsp;" + fldwrk_total.ToString();
                tc_det_sf_FLDWRK.BorderStyle = BorderStyle.Solid;
                tc_det_sf_FLDWRK.BorderWidth = 1;
                tc_det_sf_FLDWRK.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_FLDWRK.VerticalAlign = VerticalAlign.Middle;
                tc_det_sf_FLDWRK.Controls.Add(lit_det_sf_FLDWRK);
                tr_det.Cells.Add(tc_det_sf_FLDWRK);

                // Field Work 

                // Leave
                dsDoc = dcs.DCR_TotalLeaveQuery(sfCode, divcode, cmonth, cyear);

                if (dsDoc.Tables[0].Rows.Count > 0)
                    tot_Dcr_Leave = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                Dcr_Leave = Convert.ToInt16(tot_Dcr_Leave);
                iTotLeave += Dcr_Leave;

                TableCell tc_det_sf_Leave = new TableCell();
                Literal lit_det_sf_Leave = new Literal();
                lit_det_sf_Leave.Text = "&nbsp;" + Dcr_Leave.ToString();
                tc_det_sf_Leave.BorderStyle = BorderStyle.Solid;
                tc_det_sf_Leave.BorderWidth = 1;
                tc_det_sf_Leave.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_Leave.Controls.Add(lit_det_sf_Leave);
                //tc_det_sf_HQ.Visible = false;
                tr_det.Cells.Add(tc_det_sf_Leave);

                // Leave

                // Total Doctors

                sCurrentDate = cmonth + "-01-" + cyear;
                dtCurrent = Convert.ToDateTime(sCurrentDate);
                dsDoc = dcs.New_DCR_Visit_TotalDocQuery(sfCode, divcode, cmonth, cyear);

                if (dsDoc.Tables[0].Rows.Count > 0)
                    tot_dr = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                doctor_total = Convert.ToInt16(tot_dr);




                // Total Doctors

                //DRs Calls Seen

                //dsDoc = dcs.DCR_Doc_Calls_Seen(sfCode, divcode, cmonth, cyear);

                //if (dsDoc.Tables[0].Rows.Count > 0)
                //    tot_doc_calls_seen = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                //doc_calls_seen_total = doc_calls_seen_total + Convert.ToInt16(tot_doc_calls_seen);
                //iTotCal += doc_calls_seen_total;

                TableCell tc_det_sf_tot_doc = new TableCell();
                Literal lit_det_sf_tot_doc = new Literal();
                //lit_det_sf_tot_doc.Text = doc_calls_seen_total.ToString();
                lit_det_sf_tot_doc.Text = doctor_total.ToString();
                tc_det_sf_tot_doc.BorderStyle = BorderStyle.Solid;
                tc_det_sf_tot_doc.BorderWidth = 1;
                tc_det_sf_tot_doc.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_tot_doc.VerticalAlign = VerticalAlign.Middle;
                tc_det_sf_tot_doc.Controls.Add(lit_det_sf_tot_doc);
                tr_det.Cells.Add(tc_det_sf_tot_doc);

                //DRs Calls Seen

                //Call Average

                decimal RoundLstCallAvg = new decimal();
                if (fldwrk_total > 0)
                {
                    //dblaverage = Convert.ToDouble((Convert.ToDecimal(doctor_total) / Convert.ToDecimal(doc_calls_seen_total)));
                    //dblaverage = Convert.ToDouble((Convert.ToDecimal(doc_calls_seen_total) / Convert.ToDecimal(fldwrk_total)));
                    dblaverage = Convert.ToDouble((Convert.ToDecimal(doctor_total) / Convert.ToDecimal(fldwrk_total)));
                    RoundLstCallAvg = Math.Round((decimal)dblaverage, 2);
                    itotDocavg += Convert.ToDouble(RoundLstCallAvg);
                }
                else
                {
                    dblaverage = 0;
                }

                if (dblaverage != 0.0)
                {
                    TableCell tc_det_average = new TableCell();
                    Literal lit_det_average = new Literal();
                    lit_det_average.Text = "&nbsp;" + RoundLstCallAvg.ToString();
                    tc_det_average.BorderStyle = BorderStyle.Solid;
                    tc_det_average.BorderWidth = 1;
                    tc_det_average.HorizontalAlign = HorizontalAlign.Center;
                    tc_det_average.VerticalAlign = VerticalAlign.Middle;
                    tc_det_average.Controls.Add(lit_det_average);
                    tr_det.Cells.Add(tc_det_average);
                }
                else
                {
                    TableCell tc_det_average = new TableCell();
                    Literal lit_det_average = new Literal();
                    lit_det_average.Text = "&nbsp;" + "0.0";
                    tc_det_average.BorderStyle = BorderStyle.Solid;
                    tc_det_average.BorderWidth = 1;
                    tc_det_average.HorizontalAlign = HorizontalAlign.Center;
                    tc_det_average.VerticalAlign = VerticalAlign.Middle;
                    tc_det_average.Controls.Add(lit_det_average);
                    tr_det.Cells.Add(tc_det_average);
                }

                // Call Average

                // Chemist tot

                dsDoc = dcs.New_DCR_TotalChemistQuery(sfCode, divcode, cmonth, cyear);

                if (dsDoc.Tables[0].Rows.Count > 0)
                    Chemist_visit = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                Chemist_total = Chemist_total + Convert.ToInt16(Chemist_visit);


                // Chemist tot

                //Chemist Seen

                //dsDoc = dcs.DCR_CSH_Calls_Seen(sfCode, divcode, cmonth, cyear);

                //if (dsDoc.Tables[0].Rows.Count > 0)
                //    tot_CSH_calls_seen = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                //CSH_calls_seen_total = CSH_calls_seen_total + Convert.ToInt16(tot_CSH_calls_seen);
                //iTotChem += CSH_calls_seen_total; 

                TableCell tc_det_sf_tot_Chemist = new TableCell();
                Literal lit_det_sf_tot_Chemist = new Literal();
                //lit_det_sf_tot_Chemist.Text = "&nbsp;" + CSH_calls_seen_total.ToString();
                lit_det_sf_tot_Chemist.Text = "&nbsp;" + Chemist_total.ToString();
                tc_det_sf_tot_Chemist.BorderStyle = BorderStyle.Solid;
                tc_det_sf_tot_Chemist.BorderWidth = 1;
                tc_det_sf_tot_Chemist.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_tot_Chemist.VerticalAlign = VerticalAlign.Middle;
                tc_det_sf_tot_Chemist.Controls.Add(lit_det_sf_tot_Chemist);
                tr_det.Cells.Add(tc_det_sf_tot_Chemist);

                //Chemist Seen

                // Chemist Call Average    
                decimal RoundChemavg = new decimal();
                if (fldwrk_total > 0)
                {
                    //dblaverage = Convert.ToDouble((Convert.ToDecimal(CSH_calls_seen_total) / Convert.ToDecimal(fldwrk_total)));
                    dblaverage = Convert.ToDouble((Convert.ToDecimal(Chemist_total) / Convert.ToDecimal(fldwrk_total)));
                    RoundChemavg = Math.Round((decimal)dblaverage, 2);
                    itotChemavg += Convert.ToDouble(RoundChemavg);
                }
                else
                {
                    dblaverage = 0;
                }

                if (dblaverage != 0.0)
                {
                    TableCell tc_det_average = new TableCell();
                    Literal lit_det_average = new Literal();
                    lit_det_average.Text = "&nbsp;" + RoundChemavg.ToString();
                    tc_det_average.BorderStyle = BorderStyle.Solid;
                    tc_det_average.BorderWidth = 1;
                    tc_det_average.HorizontalAlign = HorizontalAlign.Center;
                    tc_det_average.VerticalAlign = VerticalAlign.Middle;
                    tc_det_average.Controls.Add(lit_det_average);
                    tr_det.Cells.Add(tc_det_average);
                }
                else
                {
                    TableCell tc_det_average = new TableCell();
                    Literal lit_det_average = new Literal();
                    lit_det_average.Text = "&nbsp;" + "0.0";
                    tc_det_average.BorderStyle = BorderStyle.Solid;
                    tc_det_average.BorderWidth = 1;
                    tc_det_average.HorizontalAlign = HorizontalAlign.Center;
                    tc_det_average.VerticalAlign = VerticalAlign.Middle;
                    tc_det_average.Controls.Add(lit_det_average);
                    tr_det.Cells.Add(tc_det_average);
                }

                // Chemist Call Average

                // Chemist POB

                //dsDoc = dcs.Get_Call_Total_Chemist_Visit_Report(sfCode, divcode);

                //if (dsDoc.Tables[0].Rows.Count > 0)
                //    ChemistPOB_visit = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                //ChemistPOB_total = ChemistPOB_total + Convert.ToInt16(ChemistPOB_visit);                        

                TableCell tc_det_sf_Chemist_POB = new TableCell();
                Literal lit_det_sf_tot_POB = new Literal();
                lit_det_sf_tot_POB.Text = "&nbsp;" + 0;
                tc_det_sf_Chemist_POB.BorderStyle = BorderStyle.Solid;
                tc_det_sf_Chemist_POB.BorderWidth = 1;
                tc_det_sf_Chemist_POB.Visible = false;
                tc_det_sf_Chemist_POB.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_Chemist_POB.VerticalAlign = VerticalAlign.Middle;
                tc_det_sf_Chemist_POB.Controls.Add(lit_det_sf_tot_POB);
                tr_det.Cells.Add(tc_det_sf_Chemist_POB);

                // Chemist POB


                // Stock tot

                dsDoc = dcs.New_DCR_TotalStockistQuery(sfCode, divcode, cmonth, cyear);

                if (dsDoc.Tables[0].Rows.Count > 0)
                    Stock_Visit = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                Stock_toatal = Stock_toatal + Convert.ToInt16(Stock_Visit);
                itotStockist = Stock_toatal;

                // Stock tot

                // Stock Calls Seen

                //dsDoc = dcs.DCR_Stock_Calls_Seen(sfCode, divcode, cmonth, cyear);

                //if (dsDoc.Tables[0].Rows.Count > 0)
                //    tot_Stock_Calls_Seen = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                //Stock_calls_Seen_Total = Stock_calls_Seen_Total + Convert.ToInt16(tot_Stock_Calls_Seen);
                //itotStockist += Stock_calls_Seen_Total;

                TableCell tc_det_sf_tot_Stock = new TableCell();
                Literal lit_det_sf_tot_Stock = new Literal();
                //lit_det_sf_tot_Stock.Text = "&nbsp;" + Stock_calls_Seen_Total.ToString();
                lit_det_sf_tot_Stock.Text = "&nbsp;" + Stock_toatal.ToString();
                tc_det_sf_tot_Stock.BorderStyle = BorderStyle.Solid;
                tc_det_sf_tot_Stock.BorderWidth = 1;
                tc_det_sf_tot_Stock.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_tot_Stock.VerticalAlign = VerticalAlign.Middle;
                tc_det_sf_tot_Stock.Controls.Add(lit_det_sf_tot_Stock);
                tr_det.Cells.Add(tc_det_sf_tot_Stock);

                // Stock Calls Seen

                // Call Avg Stock

                decimal RoundStockistavg = new decimal();
                if (fldwrk_total > 0)
                {
                    //dblaverage = Convert.ToDouble((Convert.ToDecimal(Stock_calls_Seen_Total) / Convert.ToDecimal(fldwrk_total)));
                    dblaverage = Convert.ToDouble((Convert.ToDecimal(Stock_toatal) / Convert.ToDecimal(fldwrk_total)));
                    RoundStockistavg += Math.Round((decimal)dblaverage, 2);
                    itotStockistavg += Convert.ToDouble(RoundStockistavg);
                }
                else
                {
                    dblaverage = 0;
                }

                if (dblaverage != 0.0)
                {
                    TableCell tc_det_sf_Call_Avg_Stock = new TableCell();
                    Literal lit_det_sf_Call_Avg_Stock = new Literal();
                    lit_det_sf_Call_Avg_Stock.Text = "&nbsp;" + RoundStockistavg.ToString();
                    tc_det_sf_Call_Avg_Stock.BorderStyle = BorderStyle.Solid;
                    tc_det_sf_Call_Avg_Stock.BorderWidth = 1;
                    tc_det_sf_Call_Avg_Stock.HorizontalAlign = HorizontalAlign.Center;
                    tc_det_sf_Call_Avg_Stock.VerticalAlign = VerticalAlign.Middle;
                    tc_det_sf_Call_Avg_Stock.Controls.Add(lit_det_sf_Call_Avg_Stock);
                    tr_det.Cells.Add(tc_det_sf_Call_Avg_Stock);
                }
                else
                {
                    TableCell tc_det_sf_Call_Avg_Stock = new TableCell();
                    Literal lit_det_sf_Call_Avg_Stock = new Literal();
                    lit_det_sf_Call_Avg_Stock.Text = "&nbsp;" + "0.0";
                    tc_det_sf_Call_Avg_Stock.BorderStyle = BorderStyle.Solid;
                    tc_det_sf_Call_Avg_Stock.BorderWidth = 1;
                    tc_det_sf_Call_Avg_Stock.HorizontalAlign = HorizontalAlign.Center;
                    tc_det_sf_Call_Avg_Stock.VerticalAlign = VerticalAlign.Middle;
                    tc_det_sf_Call_Avg_Stock.Controls.Add(lit_det_sf_Call_Avg_Stock);
                    tr_det.Cells.Add(tc_det_sf_Call_Avg_Stock);
                }

                // Call Avg Stock

                // Unlist Doc tot

                dsDoc = dcs.New_DCR_TotalUnlstDocQuery(sfCode, divcode, cmonth, cyear);

                if (dsDoc.Tables[0].Rows.Count > 0)
                    UnlistVisit = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                UnListDoc = UnListDoc + Convert.ToInt16(UnlistVisit);


                // Unlist Doc tot

                // UnLstDRs Calls Seen

                //dsDoc = dcs.DCR_Unlst_Doc_Calls_Seen(sfCode, divcode, cmonth, cyear);

                //if (dsDoc.Tables[0].Rows.Count > 0)
                //    tot_doc_Unlstcalls_seen = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                //UnLstdoc_calls_seen_total = UnLstdoc_calls_seen_total + Convert.ToInt16(tot_doc_Unlstcalls_seen);

                //itotUnLstDoc += itotUnLstDoc + Convert.ToInt16(UnLstdoc_calls_seen_total);

                TableCell tc_det_sf_UnList_tot_Stock = new TableCell();
                Literal lit_det_sf_UnList_tot_Stock = new Literal();
                //lit_det_sf_UnList_tot_Stock.Text = "&nbsp;" + UnLstdoc_calls_seen_total.ToString();
                lit_det_sf_UnList_tot_Stock.Text = "&nbsp;" + UnListDoc.ToString();
                tc_det_sf_UnList_tot_Stock.BorderStyle = BorderStyle.Solid;
                tc_det_sf_UnList_tot_Stock.BorderWidth = 1;
                tc_det_sf_UnList_tot_Stock.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_UnList_tot_Stock.VerticalAlign = VerticalAlign.Middle;
                tc_det_sf_UnList_tot_Stock.Controls.Add(lit_det_sf_UnList_tot_Stock);
                tr_det.Cells.Add(tc_det_sf_UnList_tot_Stock);

                // UnLstDRs Calls Seen

                //Call Average
                decimal RoundUnLstavg = new decimal();
                if (fldwrk_total > 0)
                {
                    //  dblaverage = Convert.ToDouble((Convert.ToDecimal(UnLstdoc_calls_seen_total) / Convert.ToDecimal(fldwrk_total)));

                    dblaverage = Convert.ToDouble((Convert.ToDecimal(UnListDoc) / Convert.ToDecimal(fldwrk_total)));

                    RoundUnLstavg += Math.Round((decimal)dblaverage, 2);
                    itotUnLstDocavg += Convert.ToDouble(RoundUnLstavg);
                }
                else
                {
                    dblaverage = 0;
                }

                if (dblaverage != 0.0)
                {
                    TableCell tc_det_average = new TableCell();
                    Literal lit_det_average = new Literal();
                    lit_det_average.Text = "&nbsp;" + RoundUnLstavg.ToString();
                    tc_det_average.BorderStyle = BorderStyle.Solid;
                    tc_det_average.BorderWidth = 1;
                    tc_det_average.HorizontalAlign = HorizontalAlign.Center;
                    tc_det_average.VerticalAlign = VerticalAlign.Middle;
                    tc_det_average.Controls.Add(lit_det_average);
                    tr_det.Cells.Add(tc_det_average);
                }
                else
                {
                    TableCell tc_det_average = new TableCell();
                    Literal lit_det_average = new Literal();
                    lit_det_average.Text = "&nbsp;" + "0.0";
                    tc_det_average.BorderStyle = BorderStyle.Solid;
                    tc_det_average.BorderWidth = 1;
                    tc_det_average.HorizontalAlign = HorizontalAlign.Center;
                    tc_det_average.VerticalAlign = VerticalAlign.Middle;
                    tc_det_average.Controls.Add(lit_det_average);
                    tr_det.Cells.Add(tc_det_average);
                }

                // Call Average 


                // Remarks

                TableCell tc_det_doc_Remarks = new TableCell();
                HyperLink lit_det_doc_Remarks = new HyperLink();
                lit_det_doc_Remarks.Text = "&nbsp;" + "Click here";
                sURL = "rptRemarks.aspx?sf_Name=" + "&sf_code=" + sfCode + "&Year=" + cyear + "&Month=" + cmonth + "";
                // sURL = "rptRemarks.aspx?&sf_code=" + sf_code+"";
                //if (fldwrk_total > 0)
                //{
                lit_det_doc_Remarks.Attributes["onclick"] = "javascript:window.open('" + sURL + "',null,'resizable=yes,toolbar=no,menubar=no,status=no,width=800,height=600,left=0,top=0');";

                lit_det_doc_Remarks.NavigateUrl = "#";
                //}
                tc_det_doc_Remarks.BorderStyle = BorderStyle.Solid;
                tc_det_doc_Remarks.BorderWidth = 1;
                tc_det_doc_Remarks.Width = 500;
                tc_det_doc_Remarks.Controls.Add(lit_det_doc_Remarks);
                tr_det.Cells.Add(tc_det_doc_Remarks);


                // Remarks

                cmonth = cmonth + 1;
                if (cmonth == 13)
                {
                    cmonth = 1;
                    cyear = cyear + 1;
                }

            }

            tbl.Rows.Add(tr_det);



        }

        TableRow tr_catg_total = new TableRow();

        TableCell tc_catg_Total = new TableCell();
        tc_catg_Total.BorderStyle = BorderStyle.Solid;
        tc_catg_Total.BorderWidth = 1;
        //tc_catg_Total.Width = 25;
        Literal lit_catg_Total = new Literal();
        lit_catg_Total.Text = "<center>Total</center>";
        tc_catg_Total.Controls.Add(lit_catg_Total);
        tc_catg_Total.Font.Bold.ToString();
        tc_catg_Total.BackColor = System.Drawing.Color.White;
        tc_catg_Total.ColumnSpan = 4;
        tc_catg_Total.Style.Add("text-align", "left");
        tc_catg_Total.Style.Add("font-family", "Calibri");
        tc_catg_Total.Style.Add("font-size", "10pt");
        tr_catg_total.Cells.Add(tc_catg_Total);

        //TableCell tc_Call_Total_FWD = new TableCell();
        //tc_Call_Total_FWD.BorderStyle = BorderStyle.Solid;
        //tc_Call_Total_FWD.BorderWidth = 1;
        ////tc_Call_Total_FWD.Width = 25;
        //Literal lit_Call_Total_FWD = new Literal();
        //lit_Call_Total_FWD.Text = "";
        //tc_Call_Total_FWD.HorizontalAlign = HorizontalAlign.Center;
        //tc_Call_Total_FWD.Controls.Add(lit_Call_Total_FWD);
        //tc_Call_Total_FWD.BackColor = System.Drawing.Color.White;
        //tc_Call_Total_FWD.ColumnSpan = 2;  
        //tc_Call_Total_FWD.Style.Add("text-align", "left");
        //tc_Call_Total_FWD.Style.Add("font-family", "Calibri");
        //tc_Call_Total_FWD.Style.Add("font-size", "10pt");
        //tr_catg_total.Cells.Add(tc_Call_Total_FWD);

        int[] arrLeave = new int[] { iTotLeave };

        for (int i = 0; i < arrLeave.Length; i++)
        {
            iSumLeave += arrLeave[i];
        }


        TableCell tc_Call_Total_Leave = new TableCell();
        tc_Call_Total_Leave.BorderStyle = BorderStyle.Solid;
        tc_Call_Total_Leave.BorderWidth = 1;
        //tc_Call_Total_Leave.Width = 25;
        Literal lit_Call_Total_Leave = new Literal();
        lit_Call_Total_Leave.Text = iSumLeave.ToString();
        tc_Call_Total_Leave.HorizontalAlign = HorizontalAlign.Center;
        tc_Call_Total_Leave.Controls.Add(lit_Call_Total_Leave);
        tc_Call_Total_Leave.BackColor = System.Drawing.Color.White;

        tr_catg_total.Cells.Add(tc_Call_Total_Leave);

        int[] arrTotDoc = new int[] { doctor_total };

        for (int i = 0; i < arrTotDoc.Length; i++)
        {
            isum += arrTotDoc[i];
        }

        TableCell tc_Call_Total_LDrs = new TableCell();
        tc_Call_Total_LDrs.BorderStyle = BorderStyle.Solid;
        tc_Call_Total_LDrs.BorderWidth = 1;
        Literal lit_Call_Total_LDrs = new Literal();
        lit_Call_Total_LDrs.Text = Convert.ToString(isum);
        tc_Call_Total_LDrs.HorizontalAlign = HorizontalAlign.Center;
        tc_Call_Total_LDrs.VerticalAlign = VerticalAlign.Middle;
        tc_Call_Total_LDrs.Controls.Add(lit_Call_Total_LDrs);
        tc_Call_Total_LDrs.BackColor = System.Drawing.Color.White;
        tr_catg_total.Cells.Add(tc_Call_Total_LDrs);

        double[] arrDocavg = new double[] { itotDocavg };

        for (int i = 0; i < arrDocavg.Length; i++)
        {
            iSumDocavg += arrDocavg[i];
        }

        iSumDocavg = iSumDocavg / iCount;

        decimal decDocAvg = Math.Round((decimal)iSumDocavg, 2);

        TableCell tc_Call_Total_LDrs_CallAvg = new TableCell();
        tc_Call_Total_LDrs_CallAvg.BorderStyle = BorderStyle.Solid;
        tc_Call_Total_LDrs_CallAvg.BorderWidth = 1;
        //tc_Call_Total_LDrs_CallAvg.Width = 25;
        Literal lit_Call_Total_LDrs_CallAvg = new Literal();
        lit_Call_Total_LDrs_CallAvg.Text = Convert.ToString(decDocAvg);
        tc_Call_Total_LDrs_CallAvg.HorizontalAlign = HorizontalAlign.Center;
        tc_Call_Total_LDrs_CallAvg.VerticalAlign = VerticalAlign.Middle;
        tc_Call_Total_LDrs_CallAvg.Controls.Add(lit_Call_Total_LDrs_CallAvg);
        tc_Call_Total_LDrs_CallAvg.BackColor = System.Drawing.Color.White;
        //tc_Call_Total_LDrs_CallAvg.Style.Add("text-align", "left");
        //tc_Call_Total_LDrs_CallAvg.Style.Add("font-family", "Calibri");
        //tc_Call_Total_LDrs_CallAvg.Style.Add("font-size", "10pt");
        tr_catg_total.Cells.Add(tc_Call_Total_LDrs_CallAvg);

        int[] arrChem = new int[] { Chemist_total };

        for (int i = 0; i < arrChem.Length; i++)
        {
            iSumChem += arrChem[i];
        }

        TableCell tc_Call_Total_Chemist = new TableCell();
        tc_Call_Total_Chemist.BorderStyle = BorderStyle.Solid;
        tc_Call_Total_Chemist.BorderWidth = 1;
        //tc_Call_Total_Chemist.Width = 25;
        Literal lit_Call_Total_Chemist = new Literal();
        lit_Call_Total_Chemist.Text = Convert.ToString(iSumChem);
        tc_Call_Total_Chemist.HorizontalAlign = HorizontalAlign.Center;
        tc_Call_Total_Chemist.Controls.Add(lit_Call_Total_Chemist);
        tc_Call_Total_Chemist.BackColor = System.Drawing.Color.White;
        tr_catg_total.Cells.Add(tc_Call_Total_Chemist);

        double[] arrChemavg = new double[] { itotChemavg };

        for (int i = 0; i < arrChemavg.Length; i++)
        {
            iSumChemavg += arrChemavg[i];
        }
        iSumChemavg = iSumChemavg / iCount;
        decimal decimalValue = Math.Round((decimal)iSumChemavg, 2);

        TableCell tc_Call_Total_Chemist_CallAvg = new TableCell();
        tc_Call_Total_Chemist_CallAvg.BorderStyle = BorderStyle.Solid;
        tc_Call_Total_Chemist_CallAvg.BorderWidth = 1;
        //tc_Call_Total_Chemist_CallAvg.Width = 25;
        Literal lit_Call_Total_Chemist_CallAvg = new Literal();
        lit_Call_Total_Chemist_CallAvg.Text = decimalValue.ToString();
        tc_Call_Total_Chemist_CallAvg.HorizontalAlign = HorizontalAlign.Center;
        tc_Call_Total_Chemist_CallAvg.Controls.Add(lit_Call_Total_Chemist_CallAvg);
        tc_Call_Total_Chemist_CallAvg.BackColor = System.Drawing.Color.White;
        tr_catg_total.Cells.Add(tc_Call_Total_Chemist_CallAvg);

        int[] arrStockist = new int[] { Stock_toatal };

        for (int i = 0; i < arrStockist.Length; i++)
        {
            iSumStock += arrStockist[i];
        }


        TableCell tc_Call_Total_Stockist = new TableCell();
        tc_Call_Total_Stockist.BorderStyle = BorderStyle.Solid;
        tc_Call_Total_Stockist.BorderWidth = 1;
        //tc_Call_Total_Stockist.Width = 25;
        Literal lit_Call_Total_Stockist = new Literal();
        lit_Call_Total_Stockist.Text = iSumStock.ToString();
        tc_Call_Total_Stockist.HorizontalAlign = HorizontalAlign.Center;
        tc_Call_Total_Stockist.Controls.Add(lit_Call_Total_Stockist);
        tc_Call_Total_Stockist.BackColor = System.Drawing.Color.White;

        tr_catg_total.Cells.Add(tc_Call_Total_Stockist);

        double[] arrStockavg = new double[] { itotStockistavg };

        for (int i = 0; i < arrStockavg.Length; i++)
        {
            iSumStockavg += arrStockavg[i];
        }
        iSumStockavg = iSumStockavg / iCount;

        decimal DecSumStockavg = Math.Round((decimal)iSumStockavg, 2);

        TableCell tc_Call_Total_Stockist_CallAvg = new TableCell();
        tc_Call_Total_Stockist_CallAvg.BorderStyle = BorderStyle.Solid;
        tc_Call_Total_Stockist_CallAvg.BorderWidth = 1;
        //tc_Call_Total_Stockist_CallAvg.Width = 25;
        Literal lit_Call_Total_Stockist_CallAvg = new Literal();
        lit_Call_Total_Stockist_CallAvg.Text = DecSumStockavg.ToString();
        tc_Call_Total_Stockist_CallAvg.HorizontalAlign = HorizontalAlign.Center;
        tc_Call_Total_Stockist_CallAvg.Controls.Add(lit_Call_Total_Stockist_CallAvg);
        tc_Call_Total_Stockist_CallAvg.BackColor = System.Drawing.Color.White;
        tr_catg_total.Cells.Add(tc_Call_Total_Stockist_CallAvg);

        int[] arrUnDoc = new int[] { UnListDoc };

        for (int i = 0; i < arrUnDoc.Length; i++)
        {
            iSumUnLst += arrUnDoc[i];
        }

        TableCell tc_Call_Total_UnDrs = new TableCell();
        tc_Call_Total_UnDrs.BorderStyle = BorderStyle.Solid;
        tc_Call_Total_UnDrs.BorderWidth = 1;
        //tc_Call_Total_UnDrs.Width = 25;
        Literal lit_Call_Total_UnDrs = new Literal();
        lit_Call_Total_UnDrs.Text = iSumUnLst.ToString();
        tc_Call_Total_UnDrs.Controls.Add(lit_Call_Total_UnDrs);
        tc_Call_Total_UnDrs.HorizontalAlign = HorizontalAlign.Center;
        tc_Call_Total_UnDrs.BackColor = System.Drawing.Color.White;
        tr_catg_total.Cells.Add(tc_Call_Total_UnDrs);

        double[] arrUnLstavg = new double[] { itotUnLstDocavg };

        for (int i = 0; i < arrUnLstavg.Length; i++)
        {
            iSumUnLstavg += arrUnLstavg[i];
        }
        iSumUnLstavg = iSumUnLstavg / iCount;
        decimal decSumUnLstavg = Math.Round((decimal)iSumUnLstavg, 2);

        TableCell tc_Call_Total_UnDrs_CallAvg = new TableCell();
        tc_Call_Total_UnDrs_CallAvg.BorderStyle = BorderStyle.Solid;
        tc_Call_Total_UnDrs_CallAvg.BorderWidth = 1;
        //tc_Call_Total_UnDrs_CallAvg.Width = 25;
        Literal lit_Call_Total_UnDrs_CallAvg = new Literal();
        lit_Call_Total_UnDrs_CallAvg.Text = decSumUnLstavg.ToString();
        tc_Call_Total_UnDrs_CallAvg.Controls.Add(lit_Call_Total_UnDrs_CallAvg);
        tc_Call_Total_UnDrs_CallAvg.HorizontalAlign = HorizontalAlign.Center;
        tc_Call_Total_UnDrs_CallAvg.BackColor = System.Drawing.Color.White;

        tr_catg_total.Cells.Add(tc_Call_Total_UnDrs_CallAvg);

        TableCell tc_Call_Total_Remarks = new TableCell();
        tc_Call_Total_Remarks.BorderStyle = BorderStyle.Solid;
        tc_Call_Total_Remarks.BorderWidth = 1;
        //tc_Call_Total_UnDrs_CallAvg.Width = 25;
        Literal lit_Call_Total_UnDrs_Remarks = new Literal();
        lit_Call_Total_UnDrs_Remarks.Text = "";
        tc_Call_Total_Remarks.Controls.Add(lit_Call_Total_UnDrs_Remarks);
        tc_Call_Total_Remarks.HorizontalAlign = HorizontalAlign.Center;
        tc_Call_Total_Remarks.BackColor = System.Drawing.Color.White;

        tr_catg_total.Cells.Add(tc_Call_Total_Remarks);

        tbl.Rows.Add(tr_catg_total);

    }

    private void FillPeriodically_FieldForce()
    {
        tbl.Rows.Clear();
        doctor_total = 0;

        DataView dvCall = new DataView();

        // dsSalesForce = sf.UserList_get_SelfMail(divcode, sfCode);

        dsSalesForce = sf.UserList_get_SelfMailNewST(divcode, sfCode);

        //BindSf_Code();

        if (chkMgr == "0" && Session["sf_type"].ToString() != "1")
        {
            //dsSalesForce.Clear();
            dsSalesForce.Tables[0].DefaultView.RowFilter = "sf_Type=2 ";
            dvCall = dsSalesForce.Tables[0].DefaultView;

            DataTable dt = dvCall.Table.DefaultView.ToTable();
            dsSalesForce.Clear();
            dsSalesForce.Merge(dt);
            lblHead.Text = "Listed Doctor Manager Call Average " + strFMonthName + " " + FYear + " " + "To" + " " + strTMonthName + " " + TYear;
        }

        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            TableRow tr_header = new TableRow();
            tr_header.BorderStyle = BorderStyle.Solid;
            tr_header.BorderWidth = 1;

            TableCell tc_SNo = new TableCell();
            tc_SNo.BorderStyle = BorderStyle.Solid;
            tc_SNo.BorderWidth = 1;
            tc_SNo.Width = 1;
            Literal lit_SNo = new Literal();
            lit_SNo.Text = "S.No";
            tc_SNo.Controls.Add(lit_SNo);
            tc_SNo.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_SNo.Style.Add("color", "white");
            tc_SNo.Style.Add("font-weight", "bold");
            tc_SNo.Style.Add("border-color", "Black");
            tc_SNo.Width = 50;
            tr_header.Cells.Add(tc_SNo);
            //tr_header.BackColor = System.Drawing.Color.FromName("#A6A6D2");

            TableCell tc_DR_UserName1 = new TableCell();
            tc_DR_UserName1.BorderStyle = BorderStyle.Solid;
            tc_DR_UserName1.BorderWidth = 1;
            tc_DR_UserName1.Width = 200;
            Literal lit_DR_UserName = new Literal();
            lit_DR_UserName.Text = "<center>User Name</center>";
            tc_DR_UserName1.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_UserName1.Style.Add("border-color", "Black");
            tc_DR_UserName1.Style.Add("color", "white");
            tc_DR_UserName1.Style.Add("font-weight", "bold");
            tc_DR_UserName1.Controls.Add(lit_DR_UserName);
            tr_header.Cells.Add(tc_DR_UserName1);

            TableCell tc_DR_Name = new TableCell();
            tc_DR_Name.BorderStyle = BorderStyle.Solid;
            tc_DR_Name.BorderWidth = 1;
            tc_DR_Name.Width = 200;
            Literal lit_DR_Name = new Literal();
            lit_DR_Name.Text = "<center>Field Force</center>";
            tc_DR_Name.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_Name.Style.Add("border-color", "Black");
            tc_DR_Name.Style.Add("color", "white");
            tc_DR_Name.Style.Add("font-weight", "bold");
            tc_DR_Name.Controls.Add(lit_DR_Name);
            tr_header.Cells.Add(tc_DR_Name);

            TableCell tc_DR_State = new TableCell();
            tc_DR_State.BorderStyle = BorderStyle.Solid;
            tc_DR_State.BorderWidth = 1;
            tc_DR_State.Width = 100;
            Literal lit_DR_State = new Literal();
            lit_DR_State.Text = "<center>State Name</center>";
            tc_DR_State.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_State.Style.Add("border-color", "Black");
            tc_DR_State.Style.Add("color", "white");
            tc_DR_State.Style.Add("font-weight", "bold");
            tc_DR_State.Controls.Add(lit_DR_State);
            tr_header.Cells.Add(tc_DR_State);



            TableCell tc_DR_Designation = new TableCell();
            tc_DR_Designation.BorderStyle = BorderStyle.Solid;
            tc_DR_Designation.BorderWidth = 1;
            tc_DR_Designation.Width = 100;
            Literal lit_DR_Designation = new Literal();
            lit_DR_Designation.Text = "<center>Designation</center>";
            tc_DR_Designation.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_Designation.Style.Add("border-color", "Black");
            tc_DR_Designation.Style.Add("color", "white");
            tc_DR_Designation.Style.Add("font-weight", "bold");
            tc_DR_Designation.Controls.Add(lit_DR_Designation);
            tr_header.Cells.Add(tc_DR_Designation);

            TableCell tc_DR_country = new TableCell();
            tc_DR_country.BorderStyle = BorderStyle.Solid;
            tc_DR_country.BorderWidth = 1;
            tc_DR_country.Width = 100;
            Literal lit_DR_country = new Literal();
            lit_DR_country.Text = "<center>AREA</center>";
            tc_DR_country.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_country.Style.Add("border-color", "Black");
            tc_DR_country.Style.Add("color", "white");
            tc_DR_country.Style.Add("font-weight", "bold");
            tc_DR_country.Controls.Add(lit_DR_country);
            tr_header.Cells.Add(tc_DR_country);


            int months = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
            int cmonth = Convert.ToInt32(FMonth);
            int cyear = Convert.ToInt32(FYear);
            int iCount = 0;

            ViewState["months"] = months;
            ViewState["cmonth"] = cmonth;
            ViewState["cyear"] = cyear;

            for (int j = 1; j <= months + 1; j++)
            {
                TableRow tr_det = new TableRow();
                if (months >= 0)
                {
                    //Sub Header
                    ListedDR lstDR = new ListedDR();

                    TableCell tc_month = new TableCell();
                    Literal lit_month = new Literal();
                    lit_month.Text = "&nbsp;" + sf.getMonthName(cmonth.ToString()).Substring(0, 3);
                    tc_month.BorderStyle = BorderStyle.Solid;
                    tc_month.BorderWidth = 1;
                    tc_month.Width = 50;
                    tc_month.HorizontalAlign = HorizontalAlign.Center;
                    tc_month.VerticalAlign = VerticalAlign.Middle;
                    tc_month.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
                    tc_month.Style.Add("color", "white");
                    tc_month.Style.Add("font-weight", "bold");
                    tc_month.Style.Add("border-color", "Black");
                    tc_month.Controls.Add(lit_month);
                    tr_header.Cells.Add(tc_month);
                    cmonth = cmonth + 1;
                    if (cmonth == 13)
                    {
                        cmonth = 1;
                        cyear = cyear + 1;
                    }

                }
            }

            Doctor dr = new Doctor();
            dsDoctor = dr.getDocCat(divcode);
            tbl.Rows.Add(tr_header);
            //Sub Header
            months = Convert.ToInt16(ViewState["months"].ToString());
            // Details Section
            string sURL = string.Empty;

            int iCnt = 0;
            int imonth = 0;
            int iyear = 0;
            DCR dcs = new DCR();

            foreach (DataRow drFF in dsSalesForce.Tables[0].Rows)
            {
                ListedDR lstDR = new ListedDR();
                iCnt = lstDR.RecordCount(drFF["sf_code"].ToString());

                TableRow tr_det = new TableRow();
                iCount += 1;
                TableCell tc_det_SNo = new TableCell();
                Literal lit_det_SNo = new Literal();
                lit_det_SNo.Text = "<center>" + iCount.ToString() + "</center>";
                tc_det_SNo.BorderStyle = BorderStyle.Solid;
                tc_det_SNo.BorderWidth = 1;
                tc_det_SNo.Width = 50;
                tc_det_SNo.Controls.Add(lit_det_SNo);
                tr_det.Cells.Add(tc_det_SNo);

                TableCell tc_det_Username = new TableCell();
                HyperLink lit_det_Username = new HyperLink();
                lit_det_Username.Text = "&nbsp;" + drFF["UsrDfd_UserName"].ToString();
                tc_det_Username.BorderStyle = BorderStyle.Solid;
                tc_det_Username.HorizontalAlign = HorizontalAlign.Left;
                tc_det_Username.BorderWidth = 1;
                tc_det_Username.Width = 200;
                tc_det_Username.Controls.Add(lit_det_Username);
                tr_det.Cells.Add(tc_det_Username);

                TableCell tc_det_doc_name = new TableCell();
                HyperLink lit_det_doc_name = new HyperLink();
                lit_det_doc_name.Text = "&nbsp;" + drFF["SF_Name"].ToString();
                tc_det_doc_name.BorderStyle = BorderStyle.Solid;
                tc_det_doc_name.HorizontalAlign = HorizontalAlign.Left;
                tc_det_doc_name.BorderWidth = 1;
                tc_det_doc_name.Width = 200;
                tc_det_doc_name.Controls.Add(lit_det_doc_name);
                tr_det.Cells.Add(tc_det_doc_name);

                Doctor Doc = new Doctor();
                string state_name = string.Empty;
                DataSet dsFF = Doc.Get_State_Name(drFF["sf_code"].ToString());
                if (dsFF.Tables[0].Rows.Count > 0)
                {
                    state_name = dsFF.Tables[0].Rows[0]["StateName"].ToString();
                }

                TableCell tc_det_State = new TableCell();
                HyperLink lit_det_State = new HyperLink();
                lit_det_State.Text = "&nbsp;" + state_name.ToString();
                tc_det_State.BorderStyle = BorderStyle.Solid;
                tc_det_State.HorizontalAlign = HorizontalAlign.Left;
                tc_det_State.BorderWidth = 1;
                tc_det_State.Width = 100;
                tc_det_State.Controls.Add(lit_det_State);
                tr_det.Cells.Add(tc_det_State);


                TableCell tc_det_Desgn = new TableCell();
                HyperLink lit_det_Desgn = new HyperLink();
                lit_det_Desgn.Text = "&nbsp;" + drFF["Designation_Short_Name"].ToString();
                tc_det_Desgn.BorderStyle = BorderStyle.Solid;
                tc_det_Desgn.HorizontalAlign = HorizontalAlign.Left;
                tc_det_Desgn.BorderWidth = 1;
                tc_det_Desgn.Width = 100;
                tc_det_Desgn.Controls.Add(lit_det_Desgn);
                tr_det.Cells.Add(tc_det_Desgn);


                TableCell tc_det_Cntry = new TableCell();
                Literal lit_det_Cntry = new Literal();
                lit_det_Cntry.Text = "&nbsp;" + drFF["Sf_HQ"].ToString();
                tc_det_Cntry.BorderStyle = BorderStyle.Solid;
                tc_det_Cntry.HorizontalAlign = HorizontalAlign.Left;
                tc_det_Cntry.BorderWidth = 1;
                tc_det_Cntry.Width = 100;
                tc_det_Cntry.Controls.Add(lit_det_Cntry);
                tr_det.Cells.Add(tc_det_Cntry);


                months = Convert.ToInt16(ViewState["months"].ToString());

                if (months >= 0)
                {


                    int months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
                    int cmonth1 = Convert.ToInt32(FMonth);
                    int cyear1 = Convert.ToInt32(FYear);
                    //int iCount = 0;

                    ViewState["months"] = months;
                    ViewState["cmonth"] = cmonth;
                    ViewState["cyear"] = cyear;
                    // Total Doctors
                    for (int j = 1; j <= months1 + 1; j++)
                    {
                        doctor_total = 0;
                        //TableRow tr_det = new TableRow();
                        if (months >= 0)
                        {

                            tot_fldwrk = "";
                            tot_dr = "";
                            tot_doc_met = "";
                            tot_doc_calls_seen = "";

                            fldwrk_total = 0;
                            doctor_total = 0;
                            Chemist_total = 0;
                            Stock_toatal = 0;
                            UnListDoc = 0;
                            Dcr_Sub_days = 0;
                            doc_met_total = 0;
                            doc_calls_seen_total = 0;
                            dblCoverage = 0.00;
                            dblaverage = 0.00;

                            // Field Work
                            //dsDoc = dcs.DCR_TotalFLDWRKQuery(drFF["sf_code"].ToString(), divcode, cmonth1, cyear1);

                            if (drFF["sf_code"].ToString().Contains("MR"))
                            {
                                dsDoc = dcs.DCR_TotalFLDWRKQuery(drFF["sf_code"].ToString(), divcode, cmonth1, cyear1);
                            }
                            else
                            {
                                dsDoc = dcs.DCR_TotalFLDWRKQuery_MGR(drFF["sf_code"].ToString(), divcode, cmonth1, cyear1);
                            }

                            if (dsDoc.Tables[0].Rows.Count > 0)
                                tot_fldwrk = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                            fldwrk_total = Convert.ToInt16(tot_fldwrk);

                            TableCell tc_det_sf_FLDWRK = new TableCell();
                            Literal lit_det_sf_FLDWRK = new Literal();
                            lit_det_sf_FLDWRK.Text = "&nbsp;" + fldwrk_total.ToString();
                            tc_det_sf_FLDWRK.BorderStyle = BorderStyle.Solid;
                            tc_det_sf_FLDWRK.Visible = false;
                            tc_det_sf_FLDWRK.BorderWidth = 1;
                            tc_det_sf_FLDWRK.HorizontalAlign = HorizontalAlign.Center;
                            tc_det_sf_FLDWRK.VerticalAlign = VerticalAlign.Middle;
                            tc_det_sf_FLDWRK.Controls.Add(lit_det_sf_FLDWRK);
                            tr_det.Cells.Add(tc_det_sf_FLDWRK);



                            // Field Work 

                            sCurrentDate = cmonth + "-01-" + cyear;
                            dtCurrent = Convert.ToDateTime(sCurrentDate);
                            dsDoc = dcs.New_DCR_Visit_TotalDocQuery(drFF["sf_code"].ToString(), divcode, cmonth1, cyear1);

                            if (dsDoc.Tables[0].Rows.Count > 0)
                                tot_dr = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                            doctor_total = doctor_total + Convert.ToInt16(tot_dr);

                            // Total Doctors    

                            // Drs Calls

                            //dsDoc = dcs.DCR_Doc_Calls_Seen(drFF["sf_code"].ToString(), divcode, cmonth1, cyear1);

                            //if (dsDoc.Tables[0].Rows.Count > 0)
                            //    tot_doc_calls_seen = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                            //doc_calls_seen_total = doc_calls_seen_total + Convert.ToInt16(tot_doc_calls_seen);

                            TableCell tc_det_sf_tot_doc = new TableCell();
                            Literal lit_det_sf_tot_doc = new Literal();
                            //lit_det_sf_tot_doc.Text = "&nbsp;" + doc_calls_seen_total.ToString();
                            lit_det_sf_tot_doc.Text = "&nbsp;" + doctor_total.ToString();
                            tc_det_sf_tot_doc.BorderStyle = BorderStyle.Solid;
                            tc_det_sf_tot_doc.Visible = false;
                            tc_det_sf_tot_doc.Width = 5;
                            tc_det_sf_tot_doc.BorderWidth = 1;
                            tc_det_sf_tot_doc.HorizontalAlign = HorizontalAlign.Center;
                            tc_det_sf_tot_doc.VerticalAlign = VerticalAlign.Middle;
                            tc_det_sf_tot_doc.Controls.Add(lit_det_sf_tot_doc);
                            tr_det.Cells.Add(tc_det_sf_tot_doc);

                            // Drs Calls

                            //Call Average
                            decimal decDocAvg = new decimal();

                            if (fldwrk_total > 0)
                            {
                                //dblaverage = Convert.ToDouble((Convert.ToDecimal(doc_calls_seen_total) / Convert.ToDecimal(fldwrk_total)));
                                dblaverage = Convert.ToDouble((Convert.ToDecimal(doctor_total) / Convert.ToDecimal(fldwrk_total)));
                                decDocAvg = Math.Round((decimal)dblaverage, 2);
                            }
                            else
                            {
                                dblaverage = 0;
                            }

                            if (dblaverage != 0.0)
                            {
                                TableCell tc_det_average = new TableCell();
                                Literal lit_det_average = new Literal();
                                lit_det_average.Text = "&nbsp;" + decDocAvg;
                                tc_det_average.BorderStyle = BorderStyle.Solid;
                                tc_det_average.Width = 50;
                                tc_det_average.BorderWidth = 1;
                                tc_det_average.HorizontalAlign = HorizontalAlign.Center;
                                tc_det_average.VerticalAlign = VerticalAlign.Middle;
                                tc_det_average.Controls.Add(lit_det_average);
                                tr_det.Cells.Add(tc_det_average);
                            }
                            else
                            {
                                TableCell tc_det_average = new TableCell();
                                Literal lit_det_average = new Literal();
                                lit_det_average.Text = "&nbsp;" + "0.0";
                                tc_det_average.BorderStyle = BorderStyle.Solid;
                                tc_det_average.Width = 50;
                                tc_det_average.BorderWidth = 1;
                                tc_det_average.HorizontalAlign = HorizontalAlign.Center;
                                tc_det_average.VerticalAlign = VerticalAlign.Middle;
                                tc_det_average.Controls.Add(lit_det_average);
                                tr_det.Cells.Add(tc_det_average);
                            }
                        }

                        cmonth1 = cmonth1 + 1;
                        if (cmonth1 == 13)
                        {
                            cmonth1 = 1;
                            cyear1 = cyear1 + 1;
                        }
                    }

                    // Call Average   

                }

                tbl.Rows.Add(tr_det);

            }
        }
    }

    private void FillDateWise()
    {
        tbl.Rows.Clear();
        doctor_total = 0;
        BindSf_Code();

        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            TableRow tr_header = new TableRow();
            tr_header.BorderStyle = BorderStyle.Solid;
            tr_header.BorderWidth = 1;

            TableCell tc_SNo = new TableCell();
            tc_SNo.BorderStyle = BorderStyle.Solid;
            tc_SNo.BorderWidth = 1;
            tc_SNo.Width = 50;
            tc_SNo.RowSpan = 2;
            Literal lit_SNo = new Literal();
            lit_SNo.Text = "S.No";
            tc_SNo.Controls.Add(lit_SNo);
            tc_SNo.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_SNo.Style.Add("color", "white");
            tc_SNo.Style.Add("font-weight", "bold");
            tc_SNo.Style.Add("border-color", "Black");
            tc_SNo.HorizontalAlign = HorizontalAlign.Center;
            tc_SNo.Style.Add("font-family", "Calibri");
            tr_header.Cells.Add(tc_SNo);
            //tr_header.BackColor = System.Drawing.Color.FromName("#A6A6D2");

            TableCell tc_DR_Code = new TableCell();
            tc_DR_Code.BorderStyle = BorderStyle.Solid;
            tc_DR_Code.BorderWidth = 1;
            tc_DR_Code.Width = 40;
            tc_DR_Code.RowSpan = 2;
            Literal lit_DR_Code = new Literal();
            lit_DR_Code.Text = "<center>SF Code</center>";
            tc_DR_Code.Controls.Add(lit_DR_Code);
            tc_DR_Code.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_Code.Style.Add("color", "white");
            tc_DR_Code.Style.Add("font-weight", "bold");
            tc_DR_Code.Style.Add("font-family", "Calibri");
            tc_DR_Code.Style.Add("border-color", "Black");
            tc_DR_Code.Visible = false;
            tr_header.Cells.Add(tc_DR_Code);

            TableCell tc_DR_Name = new TableCell();
            tc_DR_Name.BorderStyle = BorderStyle.Solid;
            tc_DR_Name.BorderWidth = 1;
            tc_DR_Name.Width = 200;
            tc_DR_Name.RowSpan = 2;
            Literal lit_DR_Name = new Literal();
            lit_DR_Name.Text = "<center>Field Force</center>";
            tc_DR_Name.Controls.Add(lit_DR_Name);
            tc_DR_Name.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_Name.Style.Add("color", "white");
            tc_DR_Name.Style.Add("font-weight", "bold");
            tc_DR_Name.Style.Add("font-family", "Calibri");
            tc_DR_Name.Style.Add("border-color", "Black");
            tr_header.Cells.Add(tc_DR_Name);

            TableCell tc_DR_State = new TableCell();
            tc_DR_State.BorderStyle = BorderStyle.Solid;
            tc_DR_State.BorderWidth = 1;
            tc_DR_State.Width = 200;
            tc_DR_State.RowSpan = 2;
            Literal lit_DR_State = new Literal();
            lit_DR_State.Text = "<center>State Name</center>";
            tc_DR_State.Controls.Add(lit_DR_State);
            tc_DR_State.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_State.Style.Add("color", "white");
            tc_DR_State.Style.Add("font-weight", "bold");
            tc_DR_State.Style.Add("font-family", "Calibri");
            tc_DR_State.Style.Add("border-color", "Black");
            tr_header.Cells.Add(tc_DR_State);

            TableCell tc_DR_EmpId = new TableCell();
            tc_DR_EmpId.BorderStyle = BorderStyle.Solid;
            tc_DR_EmpId.BorderWidth = 1;
            tc_DR_EmpId.Width = 200;
            tc_DR_EmpId.RowSpan = 2;
            Literal lit_DR_EmpId = new Literal();
            lit_DR_EmpId.Text = "<center>Emplyee Code</center>";
            tc_DR_EmpId.Controls.Add(lit_DR_EmpId);
            tc_DR_EmpId.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_EmpId.Style.Add("color", "white");
            tc_DR_EmpId.Style.Add("font-weight", "bold");
            tc_DR_EmpId.Style.Add("font-family", "Calibri");
            tc_DR_EmpId.Style.Add("border-color", "Black");
            tr_header.Cells.Add(tc_DR_EmpId);

            TableCell tc_DR_DOJ = new TableCell();
            tc_DR_DOJ.BorderStyle = BorderStyle.Solid;
            tc_DR_DOJ.BorderWidth = 1;
            tc_DR_DOJ.Width = 100;
            tc_DR_DOJ.RowSpan = 2;
            Literal lit_DR_DOJ = new Literal();
            lit_DR_DOJ.Text = "<center>DOJ</center>";
            tc_DR_DOJ.Controls.Add(lit_DR_DOJ);
            tc_DR_DOJ.HorizontalAlign = HorizontalAlign.Center;
            tc_DR_DOJ.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_DOJ.Style.Add("color", "white");
            tc_DR_DOJ.Style.Add("font-weight", "bold");
            tc_DR_DOJ.Style.Add("font-family", "Calibri");
            tc_DR_DOJ.Style.Add("border-color", "Black");
            tr_header.Cells.Add(tc_DR_DOJ);

            int months = Convert.ToInt32(iMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;


            ViewState["months"] = months;


            Doctor dr = new Doctor();
            dsDoctor = dr.getDocCat(divcode);


            tbl.Rows.Add(tr_header);

            //Sub Header
            months = Convert.ToInt16(ViewState["months"].ToString());

            //if (months > 0)
            //{
            TableRow tr_lst_det = new TableRow();

            TableCell tc_DR_DCR_SubDays = new TableCell();
            tc_DR_DCR_SubDays.BorderStyle = BorderStyle.Solid;
            tc_DR_DCR_SubDays.BorderWidth = 1;
            tc_DR_DCR_SubDays.Width = 50;

            Literal lit_DR_DCR_SubDays = new Literal();
            lit_DR_DCR_SubDays.Text = "<center>Dcr Sub.Days</center>";
            tc_DR_DCR_SubDays.Controls.Add(lit_DR_DCR_SubDays);
            tc_DR_DCR_SubDays.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_DCR_SubDays.Style.Add("color", "white");
            tc_DR_DCR_SubDays.Style.Add("font-weight", "bold");
            tc_DR_DCR_SubDays.Style.Add("font-family", "Calibri");
            tc_DR_DCR_SubDays.Style.Add("border-color", "Black");
            tr_lst_det.Cells.Add(tc_DR_DCR_SubDays);

            TableCell tc_DR_FldWrk = new TableCell();
            tc_DR_FldWrk.BorderStyle = BorderStyle.Solid;
            tc_DR_FldWrk.BorderWidth = 1;
            //tc_DR_FldWrk.BackColor = System.Drawing.Color.LavenderBlush;
            tc_DR_FldWrk.Width = 50;
            Literal lit_DR_FldWrk = new Literal();
            lit_DR_FldWrk.Text = "<center>No.of FWD</center>";
            tc_DR_FldWrk.Controls.Add(lit_DR_FldWrk);
            tc_DR_FldWrk.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_FldWrk.Style.Add("color", "white");
            tc_DR_FldWrk.Style.Add("font-weight", "bold");
            tc_DR_FldWrk.Style.Add("font-family", "Calibri");
            tc_DR_FldWrk.Style.Add("border-color", "Black");
            tr_lst_det.Cells.Add(tc_DR_FldWrk);

            TableCell tc_DR_Leave = new TableCell();
            tc_DR_Leave.BorderStyle = BorderStyle.Solid;
            tc_DR_Leave.BorderWidth = 1;
            //tc_DR_Leave.BackColor = System.Drawing.Color.LavenderBlush;
            tc_DR_Leave.Width = 50;
            Literal lit_DR_Leave = new Literal();
            lit_DR_Leave.Text = "<center>Leave</center>";
            tc_DR_Leave.Controls.Add(lit_DR_Leave);
            tc_DR_Leave.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_Leave.Style.Add("color", "white");
            tc_DR_Leave.Style.Add("font-weight", "bold");
            tc_DR_Leave.Style.Add("font-family", "Calibri");
            tc_DR_Leave.Style.Add("border-color", "Black");
            tr_lst_det.Cells.Add(tc_DR_Leave);

            TableCell tc_DR_Total = new TableCell();
            tc_DR_Total.BorderStyle = BorderStyle.Solid;
            tc_DR_Total.BorderWidth = 1;
            tc_DR_Total.Width = 50;
            Literal lit_DR_Total = new Literal();
            lit_DR_Total.Text = "<center>LDrs <br>Seen</center>";
            tc_DR_Total.Controls.Add(lit_DR_Total);
            tc_DR_Total.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_Total.Style.Add("color", "white");
            tc_DR_Total.Style.Add("font-weight", "bold");
            tc_DR_Total.Style.Add("font-family", "Calibri");
            tc_DR_Total.Style.Add("border-color", "Black");
            tr_lst_det.Cells.Add(tc_DR_Total);

            TableCell tc_average = new TableCell();
            tc_average.BorderStyle = BorderStyle.Solid;
            tc_average.BorderWidth = 1;
            tc_average.Width = 50;
            Literal lit_average = new Literal();
            lit_average.Text = "<center>Call <br>Average </center>";
            tc_average.Controls.Add(lit_average);
            tc_average.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_average.Style.Add("color", "white");
            tc_average.Style.Add("font-weight", "bold");
            tc_average.Style.Add("font-family", "Calibri");
            tc_average.Style.Add("border-color", "Black");
            tr_lst_det.Cells.Add(tc_average);

            TableCell tc_Docs_chemmet = new TableCell();
            tc_Docs_chemmet.BorderStyle = BorderStyle.Solid;
            tc_Docs_chemmet.BorderWidth = 1;
            tc_Docs_chemmet.Width = 50;
            Literal lit_Docs_Chemmet = new Literal();
            lit_Docs_Chemmet.Text = "<center>Chmist <br> Seen</center>";
            tc_Docs_chemmet.Controls.Add(lit_Docs_Chemmet);
            tc_Docs_chemmet.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_Docs_chemmet.Style.Add("color", "white");
            tc_Docs_chemmet.Style.Add("font-weight", "bold");
            tc_Docs_chemmet.Style.Add("font-family", "Calibri");
            tc_Docs_chemmet.Style.Add("border-color", "Black");
            tr_lst_det.Cells.Add(tc_Docs_chemmet);

            TableCell tc_Docs_CallAvg = new TableCell();
            tc_Docs_CallAvg.BorderStyle = BorderStyle.Solid;
            tc_Docs_CallAvg.BorderWidth = 1;
            tc_Docs_CallAvg.Width = 50;
            Literal lit_Docs_CallAvg = new Literal();
            lit_Docs_CallAvg.Text = "<center>Call <br> Avg</center>";
            tc_Docs_CallAvg.Controls.Add(lit_Docs_CallAvg);
            tc_Docs_CallAvg.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_Docs_CallAvg.Style.Add("color", "white");
            tc_Docs_CallAvg.Style.Add("font-weight", "bold");
            tc_Docs_CallAvg.Style.Add("font-family", "Calibri");
            tc_Docs_CallAvg.Style.Add("border-color", "Black");
            tr_lst_det.Cells.Add(tc_Docs_CallAvg);

            TableCell tc_Docs_ChemPOB = new TableCell();
            tc_Docs_ChemPOB.BorderStyle = BorderStyle.Solid;
            tc_Docs_ChemPOB.BorderWidth = 1;
            tc_Docs_ChemPOB.Width = 50;
            Literal lit_Docs_ChemPOB = new Literal();
            lit_Docs_ChemPOB.Text = "<center>Chem.POB</center>";
            tc_Docs_ChemPOB.Visible = false;
            tc_Docs_ChemPOB.Controls.Add(lit_Docs_ChemPOB);
            tc_Docs_ChemPOB.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_Docs_ChemPOB.Style.Add("color", "white");
            tc_Docs_ChemPOB.Style.Add("font-weight", "bold");
            tc_Docs_ChemPOB.Style.Add("font-family", "Calibri");
            tc_Docs_ChemPOB.Style.Add("border-color", "Black");
            tr_lst_det.Cells.Add(tc_Docs_ChemPOB);

            TableCell tc_Docs_Stockmet = new TableCell();
            tc_Docs_Stockmet.BorderStyle = BorderStyle.Solid;
            tc_Docs_Stockmet.BorderWidth = 1;
            tc_Docs_Stockmet.Width = 50;
            Literal lit_Docs_Stockmet = new Literal();
            lit_Docs_Stockmet.Text = "<center>Stockist <br> Seen</center>";
            tc_Docs_Stockmet.Controls.Add(lit_Docs_Stockmet);
            tc_Docs_Stockmet.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_Docs_Stockmet.Style.Add("color", "white");
            tc_Docs_Stockmet.Style.Add("font-weight", "bold");
            tc_Docs_Stockmet.Style.Add("font-family", "Calibri");
            tc_Docs_Stockmet.Style.Add("border-color", "Black");
            tr_lst_det.Cells.Add(tc_Docs_Stockmet);

            TableCell tc_Docs_Stock_CallAvg = new TableCell();
            tc_Docs_Stock_CallAvg.BorderStyle = BorderStyle.Solid;
            tc_Docs_Stock_CallAvg.BorderWidth = 1;
            tc_Docs_Stock_CallAvg.Width = 50;
            Literal lit_Docs_Stock_CallAvg = new Literal();
            lit_Docs_Stock_CallAvg.Text = "<center>Call <br> Avg</center>";
            tc_Docs_Stock_CallAvg.Controls.Add(lit_Docs_Stock_CallAvg);
            tc_Docs_Stock_CallAvg.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_Docs_Stock_CallAvg.Style.Add("color", "white");
            tc_Docs_Stock_CallAvg.Style.Add("font-weight", "bold");
            tc_Docs_Stock_CallAvg.Style.Add("font-family", "Calibri");
            tc_Docs_Stock_CallAvg.Style.Add("border-color", "Black");
            tr_lst_det.Cells.Add(tc_Docs_Stock_CallAvg);

            TableCell tc_Docs_New_Drs_met = new TableCell();
            tc_Docs_New_Drs_met.BorderStyle = BorderStyle.Solid;
            tc_Docs_New_Drs_met.BorderWidth = 1;
            tc_Docs_New_Drs_met.Width = 50;
            Literal lit_Docs_New_Drs_met = new Literal();
            lit_Docs_New_Drs_met.Text = "<center>UnLDrs <br> Seen</center>";
            tc_Docs_New_Drs_met.Controls.Add(lit_Docs_New_Drs_met);
            tc_Docs_New_Drs_met.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_Docs_New_Drs_met.Style.Add("color", "white");
            tc_Docs_New_Drs_met.Style.Add("font-weight", "bold");
            tc_Docs_New_Drs_met.Style.Add("font-family", "Calibri");
            tc_Docs_New_Drs_met.Style.Add("border-color", "Black");
            tr_lst_det.Cells.Add(tc_Docs_New_Drs_met);

            TableCell tc_Docs_New_Call_Avg = new TableCell();
            tc_Docs_New_Call_Avg.BorderStyle = BorderStyle.Solid;
            tc_Docs_New_Call_Avg.BorderWidth = 1;
            tc_Docs_New_Call_Avg.Width = 50;
            Literal lit_Docs_New_Call_Avg = new Literal();
            lit_Docs_New_Call_Avg.Text = "<center>Call <br> Avg</center>";
            tc_Docs_New_Call_Avg.Controls.Add(lit_Docs_New_Call_Avg);
            tc_Docs_New_Call_Avg.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_Docs_New_Call_Avg.Style.Add("color", "white");
            tc_Docs_New_Call_Avg.Style.Add("font-weight", "bold");
            tc_Docs_New_Call_Avg.Style.Add("font-family", "Calibri");
            tc_Docs_New_Call_Avg.Style.Add("border-color", "Black");
            tr_lst_det.Cells.Add(tc_Docs_New_Call_Avg);

            TableCell tc_Docs_Remarks = new TableCell();
            tc_Docs_Remarks.BorderStyle = BorderStyle.Solid;
            tc_Docs_Remarks.BorderWidth = 1;
            tc_Docs_Remarks.Width = 50;
            Literal lit_Docs_Remarks = new Literal();
            lit_Docs_Remarks.Text = "<center>Remarks</center>";
            tc_Docs_Remarks.Controls.Add(lit_Docs_Remarks);
            tc_Docs_Remarks.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_Docs_Remarks.Style.Add("color", "white");
            tc_Docs_Remarks.Style.Add("font-weight", "bold");
            tc_Docs_Remarks.Style.Add("font-family", "Calibri");
            tc_Docs_Remarks.Style.Add("border-color", "Black");
            tr_lst_det.Cells.Add(tc_Docs_Remarks);

            tbl.Rows.Add(tr_lst_det);
            //}


            // Details Section
            string sURL = string.Empty;
            int iCount = 0;
            int iCnt = 0;
            int imonth = 0;
            int iyear = 0;
            DCR dcs = new DCR();

            foreach (DataRow drFF in dsSalesForce.Tables[0].Rows)
            {
                //ListedDR lstDR = new ListedDR();
                //iCnt = lstDR.RecordCount(drFF["sf_code"].ToString());

                TableRow tr_det = new TableRow();
                if (Session["sf_type"].ToString() == "1")
                {
                    tr_det.Attributes.Add("style", "background-color:" + "#" + drFF["Des_Color"].ToString());
                }
                else
                {
                    tr_det.Attributes.Add("style", "background-color:" + "#" + drFF["Desig_Color"].ToString());
                }

                iCount += 1;
                TableCell tc_det_SNo = new TableCell();
                Literal lit_det_SNo = new Literal();
                lit_det_SNo.Text = "<center>" + iCount.ToString() + "</center>";
                tc_det_SNo.BorderStyle = BorderStyle.Solid;
                tc_det_SNo.BorderWidth = 1;
                tc_det_SNo.Width = 50;
                tc_det_SNo.Controls.Add(lit_det_SNo);
                tr_det.Cells.Add(tc_det_SNo);

                TableCell tc_det_doc_code = new TableCell();
                Literal lit_det_doc_code = new Literal();
                lit_det_doc_code.Text = "&nbsp;" + drFF["sf_code"].ToString();
                tc_det_doc_code.BorderStyle = BorderStyle.Solid;
                tc_det_doc_code.BorderWidth = 1;
                tc_det_doc_code.Controls.Add(lit_det_doc_code);
                tc_det_doc_code.Visible = false;
                tr_det.Cells.Add(tc_det_doc_code);

                TableCell tc_det_doc_name = new TableCell();
                HyperLink lit_det_doc_name = new HyperLink();
                //lit_det_doc_name.Text = "&nbsp;" + drFF["SF_Name"].ToString();
                DataSet dsSf = new DataSet();
                SalesForce sf1 = new SalesForce();

                dsSf = sf1.CheckSFNameVacant(drFF["sf_code"].ToString(), iMonth, iYear);


                if (dsSf.Tables[0].Rows.Count > 1)
                {
                    int i = dsSf.Tables[0].Rows.Count - 1;
                    string sf_name = dsSf.Tables[0].Rows[i].ItemArray.GetValue(0).ToString();

                    string[] str = sf_name.Split('(');
                    int str1 = str.Count();
                    if (str1 >= 2)
                    {

                        sf_name = dsSf.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                        str = sf_name.Split('(');
                        lit_det_doc_name.Text = "&nbsp;" + dsSf.Tables[0].Rows[0]["sf_name"].ToString().Replace(dsSf.Tables[0].Rows[0]["sf_name"].ToString(), "<span style='color:Red'>" + "( " + dsSf.Tables[0].Rows[0]["sf_name"].ToString() + " )" + "</span>");
                        lit_det_doc_name.Text = str[1];
                        lit_det_doc_name.Text = str[0] + lit_det_doc_name.Text.Replace(str[1], "<span style='color:Red'>" + "(" + str[1] + "</span>");

                        //lit_det_doc_name.Text = str[1];
                        //lit_det_doc_name.Text = str[0] + lit_det_doc_name.Text.Replace(str[1], "<span style='color:Red'>" + "(" + str[1] + "</span>");
                    }
                    else
                    {
                        //lit_det_doc_name.Text = str[1];
                        //lit_det_doc_name.Text = str[0] + lit_det_doc_name.Text.Replace(str[1], "<span style='color:Red'>" + "(" + str[1] + "</span>");

                        lit_det_doc_name.Text = "&nbsp;" + drFF["sf_name"].ToString();
                    }
                }
                else
                {
                    lit_det_doc_name.Text = "&nbsp;" + drFF["sf_name"].ToString();
                }

                tc_det_doc_name.HorizontalAlign = HorizontalAlign.Left;
                tc_det_doc_name.BorderStyle = BorderStyle.Solid;
                tc_det_doc_name.Style.Add("font-family", "Calibri");
                tc_det_doc_name.BorderWidth = 1;
                tc_det_doc_name.Width = 200;
                tc_det_doc_name.Controls.Add(lit_det_doc_name);
                tr_det.Cells.Add(tc_det_doc_name);

                TableCell tc_det_State = new TableCell();
                Literal lit_det_State = new Literal();
                lit_det_State.Text = "&nbsp;" + drFF["StateName"].ToString();
                tc_det_State.BorderStyle = BorderStyle.Solid;
                tc_det_State.BorderWidth = 1;
                tc_det_State.Style.Add("font-family", "Calibri");
                tc_det_State.HorizontalAlign = HorizontalAlign.Center;
                tc_det_State.Controls.Add(lit_det_State);
                tc_det_State.Width = 100;
                //tc_det_sf_HQ.Visible = false;
                tr_det.Cells.Add(tc_det_State);


                TableCell tc_det_EmpCode = new TableCell();
                Literal lit_det_EmpCode = new Literal();
                lit_det_EmpCode.Text = "&nbsp;" + drFF["sf_emp_id"].ToString();
                tc_det_EmpCode.BorderStyle = BorderStyle.Solid;
                tc_det_EmpCode.BorderWidth = 1;
                tc_det_EmpCode.Style.Add("font-family", "Calibri");
                tc_det_EmpCode.HorizontalAlign = HorizontalAlign.Center;
                tc_det_EmpCode.Controls.Add(lit_det_EmpCode);
                tc_det_EmpCode.Width = 100;
                //tc_det_sf_HQ.Visible = false;
                tr_det.Cells.Add(tc_det_EmpCode);

                TableCell tc_det_sf_doj = new TableCell();
                Literal lit_det_sf_doj = new Literal();
                lit_det_sf_doj.Text = "&nbsp;" + drFF["Sf_Joining_Date"].ToString();
                tc_det_sf_doj.BorderStyle = BorderStyle.Solid;
                tc_det_sf_doj.BorderWidth = 1;
                tc_det_sf_doj.Style.Add("font-family", "Calibri");
                tc_det_sf_doj.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_doj.Controls.Add(lit_det_sf_doj);
                tc_det_sf_doj.Width = 100;
                //tc_det_sf_HQ.Visible = false;
                tr_det.Cells.Add(tc_det_sf_doj);

                months = Convert.ToInt16(ViewState["months"].ToString());

                //if (months > 0)
                //{

                tot_fldwrk = "";
                tot_dr = "";
                tot_doc_met = "";
                tot_doc_calls_seen = "";
                tot_CSH_calls_seen = "";
                tot_Stock_Calls_Seen = "";
                fldwrk_total = 0;
                doctor_total = 0;
                Chemist_total = 0;
                Stock_toatal = 0;
                Stock_calls_Seen_Total = 0;
                Dcr_Leave = 0;
                UnListDoc = 0;
                Dcr_Sub_days = 0;
                doc_met_total = 0;
                UnLstdoc_calls_seen_total = 0;
                doc_calls_seen_total = 0;
                CSH_calls_seen_total = 0;
                dblCoverage = 0.00;
                dblaverage = 0.00;

                // DCR_Sub_Days
                // DCR_TotalSubDaysQuery   
                dsDoc = dcs.DCR_TotalSubDaysQuery_DateWise(drFF["sf_code"].ToString(), divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));

                if (dsDoc.Tables[0].Rows.Count > 0)
                    tot_Sub_days = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                Dcr_Sub_days = Dcr_Sub_days + Convert.ToInt16(tot_Sub_days);

                TableCell tc_det_sf_dsd = new TableCell();
                Literal lit_det_sf_dsd = new Literal();
                lit_det_sf_dsd.Text = "&nbsp;" + Dcr_Sub_days.ToString();
                tc_det_sf_dsd.BorderStyle = BorderStyle.Solid;
                tc_det_sf_dsd.BorderWidth = 1;
                tc_det_sf_dsd.Style.Add("font-family", "Calibri");
                tc_det_sf_dsd.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_dsd.Controls.Add(lit_det_sf_dsd);
                //tc_det_sf_HQ.Visible = false;
                tr_det.Cells.Add(tc_det_sf_dsd);

                // DCR_Sub_Days

                // Field Work
                if (drFF["sf_code"].ToString().Contains("MR"))
                {
                    dsDoc = dcs.DCR_TotalFLDWRKQuery_DateWise(drFF["sf_code"].ToString(), divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));
                }
                else
                {
                    dsDoc = dcs.DCR_TotalFLDWRKQuery_MGR_DateWise(drFF["sf_code"].ToString(), divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));
                }

                if (dsDoc.Tables[0].Rows.Count > 0)
                    tot_fldwrk = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                fldwrk_total = fldwrk_total + Convert.ToInt16(tot_fldwrk);

                TableCell tc_det_sf_FLDWRK = new TableCell();
                Literal lit_det_sf_FLDWRK = new Literal();
                lit_det_sf_FLDWRK.Text = "&nbsp;" + fldwrk_total.ToString();
                tc_det_sf_FLDWRK.BorderStyle = BorderStyle.Solid;
                tc_det_sf_FLDWRK.BorderWidth = 1;
                tc_det_sf_FLDWRK.Style.Add("font-family", "Calibri");
                tc_det_sf_FLDWRK.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_FLDWRK.VerticalAlign = VerticalAlign.Middle;
                tc_det_sf_FLDWRK.Controls.Add(lit_det_sf_FLDWRK);
                tr_det.Cells.Add(tc_det_sf_FLDWRK);

                // Field Work 

                // Leave

                dsDoc = dcs.DCR_TotalLeaveQuery_DateWise(drFF["sf_code"].ToString(), divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));

                if (dsDoc.Tables[0].Rows.Count > 0)
                    tot_Dcr_Leave = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                Dcr_Leave = Convert.ToInt16(tot_Dcr_Leave);

                TableCell tc_det_sf_Leave = new TableCell();
                Literal lit_det_sf_Leave = new Literal();
                lit_det_sf_Leave.Text = "&nbsp;" + Dcr_Leave.ToString();
                tc_det_sf_Leave.BorderStyle = BorderStyle.Solid;
                tc_det_sf_Leave.Style.Add("font-family", "Calibri");
                tc_det_sf_Leave.BorderWidth = 1;
                tc_det_sf_Leave.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_Leave.Controls.Add(lit_det_sf_Leave);
                //tc_det_sf_HQ.Visible = false;
                tr_det.Cells.Add(tc_det_sf_Leave);

                // Leave

                // Total Doctors
                sCurrentDate = months + "-01-" + iYear;
                //dtCurrent = Convert.ToDateTime(sCurrentDate);

                dsDoc = dcs.New_DCR_Visit_TotalDocQuery_DateWise(drFF["sf_code"].ToString(), divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));

                if (dsDoc.Tables[0].Rows.Count > 0)
                    tot_dr = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                doctor_total = doctor_total + Convert.ToInt16(tot_dr);

                // Total Doctors

                ////DRs Calls Seen

                //dsDoc = dcs.DCR_Doc_Calls_Seen(drFF["sf_code"].ToString(), divcode, iMonth, iYear);

                //if (dsDoc.Tables[0].Rows.Count > 0)
                //    tot_doc_calls_seen = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                //doc_calls_seen_total = doc_calls_seen_total + Convert.ToInt16(tot_doc_calls_seen);

                TableCell tc_det_sf_tot_doc = new TableCell();
                Literal lit_det_sf_tot_doc = new Literal();
                //  lit_det_sf_tot_doc.Text = "&nbsp;" + doc_calls_seen_total.ToString();
                lit_det_sf_tot_doc.Text = "&nbsp;" + doctor_total.ToString();
                tc_det_sf_tot_doc.BorderStyle = BorderStyle.Solid;
                tc_det_sf_tot_doc.BorderWidth = 1;
                tc_det_sf_tot_doc.Style.Add("font-family", "Calibri");
                tc_det_sf_tot_doc.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_tot_doc.VerticalAlign = VerticalAlign.Middle;
                tc_det_sf_tot_doc.Controls.Add(lit_det_sf_tot_doc);
                tr_det.Cells.Add(tc_det_sf_tot_doc);

                //DRs Calls Seen

                //Call Average

                decimal RoundLstCallAvg = new decimal();

                if (fldwrk_total > 0)
                {
                    //dblaverage = Convert.ToDouble((Convert.ToDecimal(doc_calls_seen_total) / Convert.ToDecimal(fldwrk_total)));
                    dblaverage = Convert.ToDouble((Convert.ToDecimal(doctor_total) / Convert.ToDecimal(fldwrk_total)));
                    RoundLstCallAvg = Math.Round((decimal)dblaverage, 2);
                }
                else
                {
                    dblaverage = 0;
                }

                if (dblaverage != 0.0)
                {
                    TableCell tc_det_average = new TableCell();
                    Literal lit_det_average = new Literal();
                    lit_det_average.Text = "&nbsp;" + RoundLstCallAvg;
                    tc_det_average.BorderStyle = BorderStyle.Solid;
                    tc_det_average.BorderWidth = 1;
                    tc_det_average.Style.Add("font-family", "Calibri");
                    tc_det_average.HorizontalAlign = HorizontalAlign.Center;
                    tc_det_average.VerticalAlign = VerticalAlign.Middle;
                    tc_det_average.Controls.Add(lit_det_average);
                    tr_det.Cells.Add(tc_det_average);
                }
                else
                {
                    TableCell tc_det_average = new TableCell();
                    Literal lit_det_average = new Literal();
                    lit_det_average.Text = "&nbsp;" + "0.0";
                    tc_det_average.BorderStyle = BorderStyle.Solid;
                    tc_det_average.BorderWidth = 1;
                    tc_det_average.Style.Add("font-family", "Calibri");
                    tc_det_average.HorizontalAlign = HorizontalAlign.Center;
                    tc_det_average.VerticalAlign = VerticalAlign.Middle;
                    tc_det_average.Controls.Add(lit_det_average);
                    tr_det.Cells.Add(tc_det_average);
                }

                // Call Average

                // Chemist tot

                dsDoc = dcs.New_DCR_TotalChemistQuery_DateWise(drFF["sf_code"].ToString(), divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));

                if (dsDoc.Tables[0].Rows.Count > 0)
                    Chemist_visit = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                Chemist_total = Chemist_total + Convert.ToInt16(Chemist_visit);



                // Chemist tot

                //Chemist Seen

                //dsDoc = dcs.DCR_CSH_Calls_Seen(drFF["sf_code"].ToString(), divcode, iMonth, iYear);

                //if (dsDoc.Tables[0].Rows.Count > 0)
                //    tot_CSH_calls_seen = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                //CSH_calls_seen_total = CSH_calls_seen_total + Convert.ToInt16(tot_CSH_calls_seen);

                TableCell tc_det_sf_tot_Chemist = new TableCell();
                Literal lit_det_sf_tot_Chemist = new Literal();
                //lit_det_sf_tot_Chemist.Text = "&nbsp;" + CSH_calls_seen_total.ToString();
                lit_det_sf_tot_Chemist.Text = "&nbsp;" + Chemist_total.ToString();

                tc_det_sf_tot_Chemist.BorderStyle = BorderStyle.Solid;
                tc_det_sf_tot_Chemist.BorderWidth = 1;
                tc_det_sf_tot_Chemist.Style.Add("font-family", "Calibri");
                tc_det_sf_tot_Chemist.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_tot_Chemist.VerticalAlign = VerticalAlign.Middle;
                tc_det_sf_tot_Chemist.Controls.Add(lit_det_sf_tot_Chemist);
                tr_det.Cells.Add(tc_det_sf_tot_Chemist);
                //Chemist Seen

                // Chemist Call Average    
                decimal RoundChemCallAvg = new decimal();
                if (fldwrk_total > 0)
                {
                    //dblaverage = Convert.ToDouble((Convert.ToDecimal(CSH_calls_seen_total) / Convert.ToDecimal(fldwrk_total)));
                    dblaverage = Convert.ToDouble((Convert.ToDecimal(Chemist_total) / Convert.ToDecimal(fldwrk_total)));
                    RoundChemCallAvg = Math.Round((decimal)dblaverage, 2);
                }
                else
                {
                    dblaverage = 0;
                }

                if (dblaverage != 0.0)
                {
                    TableCell tc_det_average = new TableCell();
                    Literal lit_det_average = new Literal();
                    lit_det_average.Text = "&nbsp;" + RoundChemCallAvg;
                    tc_det_average.BorderStyle = BorderStyle.Solid;
                    tc_det_average.BorderWidth = 1;
                    tc_det_average.Style.Add("font-family", "Calibri");
                    tc_det_average.HorizontalAlign = HorizontalAlign.Center;
                    tc_det_average.VerticalAlign = VerticalAlign.Middle;
                    tc_det_average.Controls.Add(lit_det_average);
                    tr_det.Cells.Add(tc_det_average);
                }
                else
                {
                    TableCell tc_det_average = new TableCell();
                    Literal lit_det_average = new Literal();
                    lit_det_average.Text = "&nbsp;" + "0.0";
                    tc_det_average.BorderStyle = BorderStyle.Solid;
                    tc_det_average.BorderWidth = 1;
                    tc_det_sf_Leave.Style.Add("font-family", "Calibri");
                    tc_det_average.HorizontalAlign = HorizontalAlign.Center;
                    tc_det_average.VerticalAlign = VerticalAlign.Middle;
                    tc_det_average.Controls.Add(lit_det_average);
                    tr_det.Cells.Add(tc_det_average);
                }

                // Chemist Call Average

                // Chemist POB

                //dsDoc = dcs.Get_Call_Total_Chemist_Visit_Report(drFF["sf_code"].ToString(), divcode);

                //if (dsDoc.Tables[0].Rows.Count > 0)
                //    ChemistPOB_visit = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                //ChemistPOB_total = ChemistPOB_total + Convert.ToInt16(ChemistPOB_visit);

                TableCell tc_det_sf_Chemist_POB = new TableCell();
                Literal lit_det_sf_tot_POB = new Literal();
                lit_det_sf_tot_POB.Text = "&nbsp;" + 0;
                tc_det_sf_Chemist_POB.BorderStyle = BorderStyle.Solid;
                tc_det_sf_Chemist_POB.BorderWidth = 1;
                tc_det_sf_Chemist_POB.Style.Add("font-family", "Calibri");
                tc_det_sf_Chemist_POB.Visible = false;
                tc_det_sf_Chemist_POB.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_Chemist_POB.VerticalAlign = VerticalAlign.Middle;
                tc_det_sf_Chemist_POB.Controls.Add(lit_det_sf_tot_POB);
                tr_det.Cells.Add(tc_det_sf_Chemist_POB);

                // Chemist POB

                // Stock tot

                dsDoc = dcs.New_DCR_TotalStockistQuery_DateWise(drFF["sf_code"].ToString(), divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));

                if (dsDoc.Tables[0].Rows.Count > 0)
                    Stock_Visit = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                Stock_toatal = Stock_toatal + Convert.ToInt16(Stock_Visit);


                // Stock tot

                //Stock Calls Seen                   


                //dsDoc = dcs.DCR_Stock_Calls_Seen(drFF["sf_code"].ToString(), divcode, iMonth, iYear);

                //if (dsDoc.Tables[0].Rows.Count > 0)
                //    tot_Stock_Calls_Seen = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                //Stock_calls_Seen_Total = Stock_calls_Seen_Total + Convert.ToInt16(tot_Stock_Calls_Seen);

                TableCell tc_det_sf_tot_Stock = new TableCell();
                Literal lit_det_sf_tot_Stock = new Literal();
                // lit_det_sf_tot_Stock.Text = "&nbsp;" + Stock_calls_Seen_Total.ToString();
                lit_det_sf_tot_Stock.Text = "&nbsp;" + Stock_toatal.ToString();
                tc_det_sf_tot_Stock.BorderStyle = BorderStyle.Solid;
                tc_det_sf_tot_Stock.BorderWidth = 1;
                tc_det_sf_tot_Stock.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_tot_Stock.VerticalAlign = VerticalAlign.Middle;
                tc_det_sf_tot_Stock.Controls.Add(lit_det_sf_tot_Stock);
                tr_det.Cells.Add(tc_det_sf_tot_Stock);

                //Stock Calls Seen

                // Call Avg Stock

                //dsDoc = dcs.Get_Call_Total_Stock_Visit_Report(drFF["sf_code"].ToString(), divcode);

                //if (dsDoc.Tables[0].Rows.Count > 0)
                //    Stock_Visit = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                //Stock_toatal = Stock_toatal + Convert.ToInt16(Stock_Visit);

                decimal RoundStockCallAvg = new decimal();
                if (fldwrk_total > 0)
                {
                    //dblaverage = Convert.ToDouble((Convert.ToDecimal(Stock_calls_Seen_Total) / Convert.ToDecimal(fldwrk_total)));

                    dblaverage = Convert.ToDouble((Convert.ToDecimal(Stock_toatal) / Convert.ToDecimal(fldwrk_total)));
                    RoundStockCallAvg = Math.Round((decimal)dblaverage, 2);

                }
                else
                {
                    dblaverage = 0;
                }

                if (dblaverage != 0.0)
                {
                    TableCell tc_det_sf_Call_Avg_Stock = new TableCell();
                    Literal lit_det_sf_Call_Avg_Stock = new Literal();
                    lit_det_sf_Call_Avg_Stock.Text = "&nbsp;" + RoundStockCallAvg.ToString();
                    tc_det_sf_Call_Avg_Stock.Style.Add("font-family", "Calibri");
                    tc_det_sf_Call_Avg_Stock.BorderStyle = BorderStyle.Solid;
                    tc_det_sf_Call_Avg_Stock.BorderWidth = 1;
                    tc_det_sf_Call_Avg_Stock.HorizontalAlign = HorizontalAlign.Center;
                    tc_det_sf_Call_Avg_Stock.VerticalAlign = VerticalAlign.Middle;
                    tc_det_sf_Call_Avg_Stock.Controls.Add(lit_det_sf_Call_Avg_Stock);
                    tr_det.Cells.Add(tc_det_sf_Call_Avg_Stock);
                }
                else
                {
                    TableCell tc_det_sf_Call_Avg_Stock = new TableCell();
                    Literal lit_det_sf_Call_Avg_Stock = new Literal();
                    lit_det_sf_Call_Avg_Stock.Text = "&nbsp;" + "0.0";
                    tc_det_sf_Call_Avg_Stock.BorderStyle = BorderStyle.Solid;
                    tc_det_sf_Call_Avg_Stock.Style.Add("font-family", "Calibri");
                    tc_det_sf_Call_Avg_Stock.BorderWidth = 1;
                    tc_det_sf_Call_Avg_Stock.HorizontalAlign = HorizontalAlign.Center;
                    tc_det_sf_Call_Avg_Stock.VerticalAlign = VerticalAlign.Middle;
                    tc_det_sf_Call_Avg_Stock.Controls.Add(lit_det_sf_Call_Avg_Stock);
                    tr_det.Cells.Add(tc_det_sf_Call_Avg_Stock);
                }

                // Call Avg Stock

                // Unlist Doc tot

                dsDoc = dcs.New_DCR_TotalUnlstDocQuery_DateWise(drFF["sf_code"].ToString(), divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));

                if (dsDoc.Tables[0].Rows.Count > 0)
                    UnlistVisit = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                UnListDoc = UnListDoc + Convert.ToInt16(UnlistVisit);

                // Unlist Doc tot

                // UnLstDRs Calls Seen

                //dsDoc = dcs.DCR_Unlst_Doc_Calls_Seen(drFF["sf_code"].ToString(), divcode, iMonth, iYear);

                //if (dsDoc.Tables[0].Rows.Count > 0)
                //    tot_doc_Unlstcalls_seen = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

                //UnLstdoc_calls_seen_total = UnLstdoc_calls_seen_total + Convert.ToInt16(tot_doc_Unlstcalls_seen);

                TableCell tc_det_sf_UnList_tot_Stock = new TableCell();
                Literal lit_det_sf_UnList_tot_Stock = new Literal();
                //lit_det_sf_UnList_tot_Stock.Text = "&nbsp;" + UnLstdoc_calls_seen_total.ToString();
                lit_det_sf_UnList_tot_Stock.Text = "&nbsp;" + UnListDoc.ToString();
                tc_det_sf_UnList_tot_Stock.BorderStyle = BorderStyle.Solid;
                tc_det_sf_UnList_tot_Stock.Style.Add("font-family", "Calibri");
                tc_det_sf_UnList_tot_Stock.BorderWidth = 1;
                tc_det_sf_UnList_tot_Stock.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_UnList_tot_Stock.VerticalAlign = VerticalAlign.Middle;
                tc_det_sf_UnList_tot_Stock.Controls.Add(lit_det_sf_UnList_tot_Stock);
                tr_det.Cells.Add(tc_det_sf_UnList_tot_Stock);

                // UnLstDRs Calls Seen

                //Call Average
                decimal RoundUnLstCallAvg = new decimal();
                if (fldwrk_total > 0)
                {
                    //dblaverage = Convert.ToDouble((Convert.ToDecimal(UnLstdoc_calls_seen_total) / Convert.ToDecimal(fldwrk_total)));
                    dblaverage = Convert.ToDouble((Convert.ToDecimal(UnListDoc) / Convert.ToDecimal(fldwrk_total)));
                    RoundUnLstCallAvg = Math.Round((decimal)dblaverage, 2);
                }
                else
                {
                    dblaverage = 0;
                }

                if (dblaverage != 0.0 && dblaverage != 0)
                {
                    TableCell tc_det_average = new TableCell();
                    Literal lit_det_average = new Literal();
                    lit_det_average.Text = "&nbsp;" + RoundUnLstCallAvg.ToString();
                    tc_det_average.Style.Add("font-family", "Calibri");
                    tc_det_average.BorderStyle = BorderStyle.Solid;
                    tc_det_average.BorderWidth = 1;
                    tc_det_average.HorizontalAlign = HorizontalAlign.Center;
                    tc_det_average.VerticalAlign = VerticalAlign.Middle;
                    tc_det_average.Controls.Add(lit_det_average);
                    tr_det.Cells.Add(tc_det_average);
                }
                else
                {
                    TableCell tc_det_average = new TableCell();
                    Literal lit_det_average = new Literal();
                    lit_det_average.Text = "&nbsp;" + "0.0";
                    tc_det_average.Style.Add("font-family", "Calibri");
                    tc_det_average.BorderStyle = BorderStyle.Solid;
                    tc_det_average.BorderWidth = 1;
                    tc_det_average.HorizontalAlign = HorizontalAlign.Center;
                    tc_det_average.VerticalAlign = VerticalAlign.Middle;
                    tc_det_average.Controls.Add(lit_det_average);
                    tr_det.Cells.Add(tc_det_average);
                }

                // Call Average 

                // Remarks

                TableCell tc_det_doc_Remarks = new TableCell();
                HyperLink lit_det_doc_Remarks = new HyperLink();
                lit_det_doc_Remarks.Text = "&nbsp;" + "Click here";
                sURL = "rptRemarks.aspx?sf_Name=" + drFF["SF_Name"].ToString() + "&sf_code=" + drFF["sf_code"].ToString() + "&Year=" + iYear + "&Month=" + iMonth + "";

                lit_det_doc_Remarks.Attributes["onclick"] = "javascript:window.open('" + sURL + "' ,'','resizable=yes,toolbar=no,menubar=no,scrollbars=1,status=no,width=500,height=600,left=0,top=0');";
                lit_det_doc_Remarks.NavigateUrl = "#";

                tc_det_doc_Remarks.BorderStyle = BorderStyle.Solid;
                tc_det_doc_Remarks.Style.Add("font-family", "Calibri");
                tc_det_doc_Remarks.BorderWidth = 1;
                tc_det_doc_Remarks.Width = 50;

                tc_det_doc_Remarks.Controls.Add(lit_det_doc_Remarks);
                tr_det.Cells.Add(tc_det_doc_Remarks);

                // Remarks

                // }


                tbl.Rows.Add(tr_det);

            }
        }
    }

    private void BindGrid()
    {
        SalesForce sf = new SalesForce();
        DCR dcs = new DCR();

        DataSet dsSalesForce = new DataSet();
        DataSet dsDoc = new DataSet();

        dsDoc = dcs.DCR_Total_Call_Doc_Visit_Report(sfCode, divcode, Convert.ToDateTime("10-01-2015"));

        dsSalesForce = sf.SF_ReportingTo_TourPlan(divcode, sfCode);

        dsSalesForce.Merge(dsDoc);

        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            //rptAverage.DataSource = dsSalesForce;
            //rptAverage.DataBind();
        }
    }

    //private void FillDateWise_WithOut_Approval()
    //{
    //    tbl.Rows.Clear();
    //    doctor_total = 0;
    //    BindSf_Code();

    //    if (dsSalesForce.Tables[0].Rows.Count > 0)
    //    {
    //        TableRow tr_header = new TableRow();
    //        tr_header.BorderStyle = BorderStyle.Solid;
    //        tr_header.BorderWidth = 1;

    //        TableCell tc_SNo = new TableCell();
    //        tc_SNo.BorderStyle = BorderStyle.Solid;
    //        tc_SNo.BorderWidth = 1;
    //        tc_SNo.Width = 50;
    //        tc_SNo.RowSpan = 2;
    //        Literal lit_SNo = new Literal();
    //        lit_SNo.Text = "S.No";
    //        tc_SNo.Controls.Add(lit_SNo);
    //        tc_SNo.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
    //        tc_SNo.Style.Add("color", "white");
    //        tc_SNo.Style.Add("font-weight", "bold");
    //        tc_SNo.Style.Add("border-color", "Black");
    //        tc_SNo.HorizontalAlign = HorizontalAlign.Center;
    //        tc_SNo.Style.Add("font-family", "Calibri");
    //        tr_header.Cells.Add(tc_SNo);
    //        //tr_header.BackColor = System.Drawing.Color.FromName("#A6A6D2");

    //        TableCell tc_DR_Code = new TableCell();
    //        tc_DR_Code.BorderStyle = BorderStyle.Solid;
    //        tc_DR_Code.BorderWidth = 1;
    //        tc_DR_Code.Width = 40;
    //        tc_DR_Code.RowSpan = 2;
    //        Literal lit_DR_Code = new Literal();
    //        lit_DR_Code.Text = "<center>SF Code</center>";
    //        tc_DR_Code.Controls.Add(lit_DR_Code);
    //        tc_DR_Code.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
    //        tc_DR_Code.Style.Add("color", "white");
    //        tc_DR_Code.Style.Add("font-weight", "bold");
    //        tc_DR_Code.Style.Add("font-family", "Calibri");
    //        tc_DR_Code.Style.Add("border-color", "Black");
    //        tc_DR_Code.Visible = false;
    //        tr_header.Cells.Add(tc_DR_Code);

    //        TableCell tc_DR_Name = new TableCell();
    //        tc_DR_Name.BorderStyle = BorderStyle.Solid;
    //        tc_DR_Name.BorderWidth = 1;
    //        tc_DR_Name.Width = 200;
    //        tc_DR_Name.RowSpan = 2;
    //        Literal lit_DR_Name = new Literal();
    //        lit_DR_Name.Text = "<center>Field Force</center>";
    //        tc_DR_Name.Controls.Add(lit_DR_Name);
    //        tc_DR_Name.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
    //        tc_DR_Name.Style.Add("color", "white");
    //        tc_DR_Name.Style.Add("font-weight", "bold");
    //        tc_DR_Name.Style.Add("font-family", "Calibri");
    //        tc_DR_Name.Style.Add("border-color", "Black");
    //        tr_header.Cells.Add(tc_DR_Name);

    //        TableCell tc_DR_Start = new TableCell();
    //        tc_DR_Start.BorderStyle = BorderStyle.Solid;
    //        tc_DR_Start.BorderWidth = 1;
    //        tc_DR_Start.Width = 50;
    //        tc_DR_Start.RowSpan = 2;
    //        Literal lit_DR_Start = new Literal();
    //        lit_DR_Start.Text = "<center>Start Time</center>";
    //        tc_DR_Start.Controls.Add(lit_DR_Start);
    //        tc_DR_Start.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
    //        tc_DR_Start.Style.Add("color", "white");
    //        tc_DR_Start.Style.Add("font-weight", "bold");
    //        tc_DR_Start.Style.Add("font-family", "Calibri");
    //        tc_DR_Start.Style.Add("border-color", "Black");
    //        tr_header.Cells.Add(tc_DR_Start);

    //        TableCell tc_DR_EndTime = new TableCell();
    //        tc_DR_EndTime.BorderStyle = BorderStyle.Solid;
    //        tc_DR_EndTime.BorderWidth = 1;
    //        tc_DR_EndTime.Width = 50;
    //        tc_DR_EndTime.RowSpan = 2;
    //        Literal lit_DR_EndTime = new Literal();
    //        lit_DR_EndTime.Text = "<center>End Time</center>";
    //        tc_DR_EndTime.Controls.Add(lit_DR_EndTime);
    //        tc_DR_EndTime.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
    //        tc_DR_EndTime.Style.Add("color", "white");
    //        tc_DR_EndTime.Style.Add("font-weight", "bold");
    //        tc_DR_EndTime.Style.Add("font-family", "Calibri");
    //        tc_DR_EndTime.Style.Add("border-color", "Black");
    //        tr_header.Cells.Add(tc_DR_EndTime);

    //        TableCell tc_DR_DOJ = new TableCell();
    //        tc_DR_DOJ.BorderStyle = BorderStyle.Solid;
    //        tc_DR_DOJ.BorderWidth = 1;
    //        tc_DR_DOJ.Width = 100;
    //        tc_DR_DOJ.RowSpan = 2;
    //        Literal lit_DR_DOJ = new Literal();
    //        lit_DR_DOJ.Text = "<center>DOJ</center>";
    //        tc_DR_DOJ.Controls.Add(lit_DR_DOJ);
    //        tc_DR_DOJ.HorizontalAlign = HorizontalAlign.Center;
    //        tc_DR_DOJ.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
    //        tc_DR_DOJ.Style.Add("color", "white");
    //        tc_DR_DOJ.Style.Add("font-weight", "bold");
    //        tc_DR_DOJ.Style.Add("font-family", "Calibri");
    //        tc_DR_DOJ.Style.Add("border-color", "Black");
    //        tr_header.Cells.Add(tc_DR_DOJ);

    //        int months = Convert.ToInt32(iMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;


    //        ViewState["months"] = months;


    //        Doctor dr = new Doctor();
    //        dsDoctor = dr.getDocCat(divcode);


    //        tbl.Rows.Add(tr_header);

    //        //Sub Header
    //        months = Convert.ToInt16(ViewState["months"].ToString());

    //        //if (months > 0)
    //        //{
    //        TableRow tr_lst_det = new TableRow();

    //        TableCell tc_DR_DCR_SubDays = new TableCell();
    //        tc_DR_DCR_SubDays.BorderStyle = BorderStyle.Solid;
    //        tc_DR_DCR_SubDays.BorderWidth = 1;
    //        tc_DR_DCR_SubDays.Width = 50;

    //        Literal lit_DR_DCR_SubDays = new Literal();
    //        lit_DR_DCR_SubDays.Text = "<center>Dcr Sub.Days</center>";
    //        tc_DR_DCR_SubDays.Controls.Add(lit_DR_DCR_SubDays);
    //        tc_DR_DCR_SubDays.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
    //        tc_DR_DCR_SubDays.Style.Add("color", "white");
    //        tc_DR_DCR_SubDays.Style.Add("font-weight", "bold");
    //        tc_DR_DCR_SubDays.Style.Add("font-family", "Calibri");
    //        tc_DR_DCR_SubDays.Style.Add("border-color", "Black");
    //        tr_lst_det.Cells.Add(tc_DR_DCR_SubDays);

    //        TableCell tc_DR_FldWrk = new TableCell();
    //        tc_DR_FldWrk.BorderStyle = BorderStyle.Solid;
    //        tc_DR_FldWrk.BorderWidth = 1;
    //        //tc_DR_FldWrk.BackColor = System.Drawing.Color.LavenderBlush;
    //        tc_DR_FldWrk.Width = 50;
    //        Literal lit_DR_FldWrk = new Literal();
    //        lit_DR_FldWrk.Text = "<center>No.of FWD</center>";
    //        tc_DR_FldWrk.Controls.Add(lit_DR_FldWrk);
    //        tc_DR_FldWrk.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
    //        tc_DR_FldWrk.Style.Add("color", "white");
    //        tc_DR_FldWrk.Style.Add("font-weight", "bold");
    //        tc_DR_FldWrk.Style.Add("font-family", "Calibri");
    //        tc_DR_FldWrk.Style.Add("border-color", "Black");
    //        tr_lst_det.Cells.Add(tc_DR_FldWrk);

    //        TableCell tc_DR_Leave = new TableCell();
    //        tc_DR_Leave.BorderStyle = BorderStyle.Solid;
    //        tc_DR_Leave.BorderWidth = 1;
    //        //tc_DR_Leave.BackColor = System.Drawing.Color.LavenderBlush;
    //        tc_DR_Leave.Width = 50;
    //        Literal lit_DR_Leave = new Literal();
    //        lit_DR_Leave.Text = "<center>Leave</center>";
    //        tc_DR_Leave.Controls.Add(lit_DR_Leave);
    //        tc_DR_Leave.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
    //        tc_DR_Leave.Style.Add("color", "white");
    //        tc_DR_Leave.Style.Add("font-weight", "bold");
    //        tc_DR_Leave.Style.Add("font-family", "Calibri");
    //        tc_DR_Leave.Style.Add("border-color", "Black");
    //        tr_lst_det.Cells.Add(tc_DR_Leave);

    //        TableCell tc_DR_Total = new TableCell();
    //        tc_DR_Total.BorderStyle = BorderStyle.Solid;
    //        tc_DR_Total.BorderWidth = 1;
    //        tc_DR_Total.Width = 50;
    //        Literal lit_DR_Total = new Literal();
    //        lit_DR_Total.Text = "<center>LDrs <br>Seen</center>";
    //        tc_DR_Total.Controls.Add(lit_DR_Total);
    //        tc_DR_Total.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
    //        tc_DR_Total.Style.Add("color", "white");
    //        tc_DR_Total.Style.Add("font-weight", "bold");
    //        tc_DR_Total.Style.Add("font-family", "Calibri");
    //        tc_DR_Total.Style.Add("border-color", "Black");
    //        tr_lst_det.Cells.Add(tc_DR_Total);

    //        TableCell tc_average = new TableCell();
    //        tc_average.BorderStyle = BorderStyle.Solid;
    //        tc_average.BorderWidth = 1;
    //        tc_average.Width = 50;
    //        Literal lit_average = new Literal();
    //        lit_average.Text = "<center>Call <br>Average </center>";
    //        tc_average.Controls.Add(lit_average);
    //        tc_average.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
    //        tc_average.Style.Add("color", "white");
    //        tc_average.Style.Add("font-weight", "bold");
    //        tc_average.Style.Add("font-family", "Calibri");
    //        tc_average.Style.Add("border-color", "Black");
    //        tr_lst_det.Cells.Add(tc_average);

    //        TableCell tc_Docs_chemmet = new TableCell();
    //        tc_Docs_chemmet.BorderStyle = BorderStyle.Solid;
    //        tc_Docs_chemmet.BorderWidth = 1;
    //        tc_Docs_chemmet.Width = 50;
    //        Literal lit_Docs_Chemmet = new Literal();
    //        lit_Docs_Chemmet.Text = "<center>Chmist <br> Seen</center>";
    //        tc_Docs_chemmet.Controls.Add(lit_Docs_Chemmet);
    //        tc_Docs_chemmet.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
    //        tc_Docs_chemmet.Style.Add("color", "white");
    //        tc_Docs_chemmet.Style.Add("font-weight", "bold");
    //        tc_Docs_chemmet.Style.Add("font-family", "Calibri");
    //        tc_Docs_chemmet.Style.Add("border-color", "Black");
    //        tr_lst_det.Cells.Add(tc_Docs_chemmet);

    //        TableCell tc_Docs_CallAvg = new TableCell();
    //        tc_Docs_CallAvg.BorderStyle = BorderStyle.Solid;
    //        tc_Docs_CallAvg.BorderWidth = 1;
    //        tc_Docs_CallAvg.Width = 50;
    //        Literal lit_Docs_CallAvg = new Literal();
    //        lit_Docs_CallAvg.Text = "<center>Call <br> Avg</center>";
    //        tc_Docs_CallAvg.Controls.Add(lit_Docs_CallAvg);
    //        tc_Docs_CallAvg.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
    //        tc_Docs_CallAvg.Style.Add("color", "white");
    //        tc_Docs_CallAvg.Style.Add("font-weight", "bold");
    //        tc_Docs_CallAvg.Style.Add("font-family", "Calibri");
    //        tc_Docs_CallAvg.Style.Add("border-color", "Black");
    //        tr_lst_det.Cells.Add(tc_Docs_CallAvg);

    //        TableCell tc_Docs_ChemPOB = new TableCell();
    //        tc_Docs_ChemPOB.BorderStyle = BorderStyle.Solid;
    //        tc_Docs_ChemPOB.BorderWidth = 1;
    //        tc_Docs_ChemPOB.Width = 50;
    //        Literal lit_Docs_ChemPOB = new Literal();
    //        lit_Docs_ChemPOB.Text = "<center>Chem.POB</center>";
    //        tc_Docs_ChemPOB.Visible = false;
    //        tc_Docs_ChemPOB.Controls.Add(lit_Docs_ChemPOB);
    //        tc_Docs_ChemPOB.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
    //        tc_Docs_ChemPOB.Style.Add("color", "white");
    //        tc_Docs_ChemPOB.Style.Add("font-weight", "bold");
    //        tc_Docs_ChemPOB.Style.Add("font-family", "Calibri");
    //        tc_Docs_ChemPOB.Style.Add("border-color", "Black");
    //        tr_lst_det.Cells.Add(tc_Docs_ChemPOB);

    //        TableCell tc_Docs_Stockmet = new TableCell();
    //        tc_Docs_Stockmet.BorderStyle = BorderStyle.Solid;
    //        tc_Docs_Stockmet.BorderWidth = 1;
    //        tc_Docs_Stockmet.Width = 50;
    //        Literal lit_Docs_Stockmet = new Literal();
    //        lit_Docs_Stockmet.Text = "<center>Stockist <br> Seen</center>";
    //        tc_Docs_Stockmet.Controls.Add(lit_Docs_Stockmet);
    //        tc_Docs_Stockmet.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
    //        tc_Docs_Stockmet.Style.Add("color", "white");
    //        tc_Docs_Stockmet.Style.Add("font-weight", "bold");
    //        tc_Docs_Stockmet.Style.Add("font-family", "Calibri");
    //        tc_Docs_Stockmet.Style.Add("border-color", "Black");
    //        tr_lst_det.Cells.Add(tc_Docs_Stockmet);

    //        TableCell tc_Docs_Stock_CallAvg = new TableCell();
    //        tc_Docs_Stock_CallAvg.BorderStyle = BorderStyle.Solid;
    //        tc_Docs_Stock_CallAvg.BorderWidth = 1;
    //        tc_Docs_Stock_CallAvg.Width = 50;
    //        Literal lit_Docs_Stock_CallAvg = new Literal();
    //        lit_Docs_Stock_CallAvg.Text = "<center>Call <br> Avg</center>";
    //        tc_Docs_Stock_CallAvg.Controls.Add(lit_Docs_Stock_CallAvg);
    //        tc_Docs_Stock_CallAvg.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
    //        tc_Docs_Stock_CallAvg.Style.Add("color", "white");
    //        tc_Docs_Stock_CallAvg.Style.Add("font-weight", "bold");
    //        tc_Docs_Stock_CallAvg.Style.Add("font-family", "Calibri");
    //        tc_Docs_Stock_CallAvg.Style.Add("border-color", "Black");
    //        tr_lst_det.Cells.Add(tc_Docs_Stock_CallAvg);

    //        TableCell tc_Docs_New_Drs_met = new TableCell();
    //        tc_Docs_New_Drs_met.BorderStyle = BorderStyle.Solid;
    //        tc_Docs_New_Drs_met.BorderWidth = 1;
    //        tc_Docs_New_Drs_met.Width = 50;
    //        Literal lit_Docs_New_Drs_met = new Literal();
    //        lit_Docs_New_Drs_met.Text = "<center>UnLDrs <br> Seen</center>";
    //        tc_Docs_New_Drs_met.Controls.Add(lit_Docs_New_Drs_met);
    //        tc_Docs_New_Drs_met.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
    //        tc_Docs_New_Drs_met.Style.Add("color", "white");
    //        tc_Docs_New_Drs_met.Style.Add("font-weight", "bold");
    //        tc_Docs_New_Drs_met.Style.Add("font-family", "Calibri");
    //        tc_Docs_New_Drs_met.Style.Add("border-color", "Black");
    //        tr_lst_det.Cells.Add(tc_Docs_New_Drs_met);

    //        TableCell tc_Docs_New_Call_Avg = new TableCell();
    //        tc_Docs_New_Call_Avg.BorderStyle = BorderStyle.Solid;
    //        tc_Docs_New_Call_Avg.BorderWidth = 1;
    //        tc_Docs_New_Call_Avg.Width = 50;
    //        Literal lit_Docs_New_Call_Avg = new Literal();
    //        lit_Docs_New_Call_Avg.Text = "<center>Call <br> Avg</center>";
    //        tc_Docs_New_Call_Avg.Controls.Add(lit_Docs_New_Call_Avg);
    //        tc_Docs_New_Call_Avg.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
    //        tc_Docs_New_Call_Avg.Style.Add("color", "white");
    //        tc_Docs_New_Call_Avg.Style.Add("font-weight", "bold");
    //        tc_Docs_New_Call_Avg.Style.Add("font-family", "Calibri");
    //        tc_Docs_New_Call_Avg.Style.Add("border-color", "Black");
    //        tr_lst_det.Cells.Add(tc_Docs_New_Call_Avg);

    //        //TableCell tc_Docs_Remarks = new TableCell();
    //        //tc_Docs_Remarks.BorderStyle = BorderStyle.Solid;
    //        //tc_Docs_Remarks.BorderWidth = 1;
    //        //tc_Docs_Remarks.Width = 50;
    //        //Literal lit_Docs_Remarks = new Literal();
    //        //lit_Docs_Remarks.Text = "<center>Remarks</center>";
    //        //tc_Docs_Remarks.Controls.Add(lit_Docs_Remarks);
    //        //tc_Docs_Remarks.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
    //        //tc_Docs_Remarks.Style.Add("color", "white");
    //        //tc_Docs_Remarks.Style.Add("font-weight", "bold");
    //        //tc_Docs_Remarks.Style.Add("font-family", "Calibri");
    //        //tc_Docs_Remarks.Style.Add("border-color", "Black");
    //        //tr_lst_det.Cells.Add(tc_Docs_Remarks);

    //        tbl.Rows.Add(tr_lst_det);
    //        //}


    //        // Details Section
    //        string sURL = string.Empty;
    //        int iCount = 0;
    //        int iCnt = 0;
    //        int imonth = 0;
    //        int iyear = 0;
    //        DCR dcs = new DCR();

    //        foreach (DataRow drFF in dsSalesForce.Tables[0].Rows)
    //        {
    //            //ListedDR lstDR = new ListedDR();
    //            //iCnt = lstDR.RecordCount(drFF["sf_code"].ToString());

    //            TableRow tr_det = new TableRow();
    //            if (Session["sf_type"].ToString() == "1")
    //            {
    //                tr_det.Attributes.Add("style", "background-color:" + "#" + drFF["Des_Color"].ToString());
    //            }
    //            else
    //            {
    //                tr_det.Attributes.Add("style", "background-color:" + "#" + drFF["Desig_Color"].ToString());
    //            }

    //            iCount += 1;
    //            TableCell tc_det_SNo = new TableCell();
    //            Literal lit_det_SNo = new Literal();
    //            lit_det_SNo.Text = "<center>" + iCount.ToString() + "</center>";
    //            tc_det_SNo.BorderStyle = BorderStyle.Solid;
    //            tc_det_SNo.BorderWidth = 1;
    //            tc_det_SNo.Width = 50;
    //            tc_det_SNo.Controls.Add(lit_det_SNo);
    //            tr_det.Cells.Add(tc_det_SNo);

    //            TableCell tc_det_doc_code = new TableCell();
    //            Literal lit_det_doc_code = new Literal();
    //            lit_det_doc_code.Text = "&nbsp;" + drFF["sf_code"].ToString();
    //            tc_det_doc_code.BorderStyle = BorderStyle.Solid;
    //            tc_det_doc_code.BorderWidth = 1;
    //            tc_det_doc_code.Controls.Add(lit_det_doc_code);
    //            tc_det_doc_code.Visible = false;
    //            tr_det.Cells.Add(tc_det_doc_code);

    //            TableCell tc_det_doc_name = new TableCell();
    //            HyperLink lit_det_doc_name = new HyperLink();
    //            //lit_det_doc_name.Text = "&nbsp;" + drFF["SF_Name"].ToString();
    //            DataSet dsSf = new DataSet();
    //            SalesForce sf1 = new SalesForce();

    //            dsSf = sf1.CheckSFNameVacant(drFF["sf_code"].ToString(), iMonth, iYear);


    //            if (dsSf.Tables[0].Rows.Count > 1)
    //            {
    //                int i = dsSf.Tables[0].Rows.Count - 1;
    //                string sf_name = dsSf.Tables[0].Rows[i].ItemArray.GetValue(0).ToString();

    //                string[] str = sf_name.Split('(');
    //                int str1 = str.Count();
    //                if (str1 >= 2)
    //                {

    //                    sf_name = dsSf.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
    //                    str = sf_name.Split('(');
    //                    lit_det_doc_name.Text = "&nbsp;" + dsSf.Tables[0].Rows[0]["sf_name"].ToString().Replace(dsSf.Tables[0].Rows[0]["sf_name"].ToString(), "<span style='color:Red'>" + "( " + dsSf.Tables[0].Rows[0]["sf_name"].ToString() + " )" + "</span>");
    //                    lit_det_doc_name.Text = str[1];
    //                    lit_det_doc_name.Text = str[0] + lit_det_doc_name.Text.Replace(str[1], "<span style='color:Red'>" + "(" + str[1] + "</span>");

    //                    //lit_det_doc_name.Text = str[1];
    //                    //lit_det_doc_name.Text = str[0] + lit_det_doc_name.Text.Replace(str[1], "<span style='color:Red'>" + "(" + str[1] + "</span>");
    //                }
    //                else
    //                {
    //                    //lit_det_doc_name.Text = str[1];
    //                    //lit_det_doc_name.Text = str[0] + lit_det_doc_name.Text.Replace(str[1], "<span style='color:Red'>" + "(" + str[1] + "</span>");

    //                    lit_det_doc_name.Text = "&nbsp;" + drFF["sf_name"].ToString();
    //                }
    //            }
    //            else
    //            {
    //                lit_det_doc_name.Text = "&nbsp;" + drFF["sf_name"].ToString();
    //            }

    //            lit_det_doc_name.Attributes.Add("href", "javascript:showModalPopUp('" + drFF["sf_code"].ToString() + "','" + drFF["sf_name"].ToString() + "','" + divcode + "','" + "Date Wise(With out Approval)" + "', '" + dtFrmDate + "', '" + dtToDate + "')");
    //            tc_det_doc_name.HorizontalAlign = HorizontalAlign.Left;
    //            tc_det_doc_name.BorderStyle = BorderStyle.Solid;
    //            tc_det_doc_name.Style.Add("font-family", "Calibri");
    //            tc_det_doc_name.BorderWidth = 1;
    //            tc_det_doc_name.Width = 200;
    //            tc_det_doc_name.Controls.Add(lit_det_doc_name);
    //            tr_det.Cells.Add(tc_det_doc_name);

    //            dsAtten.Tables[0].DefaultView.RowFilter = " sf_code = '" + drFF["sf_code"].ToString() + "' ";
    //            DataTable dt = dsAtten.Tables[0].DefaultView.ToTable("table1");
    //            DataSet dsAt1 = new DataSet();
    //            dsAt1.Merge(dt);

    //            string strStartTime = "";
    //            if (dsAt1.Tables[0].Rows.Count > 0)
    //            {
    //                strStartTime = dsAt1.Tables[0].Rows[0]["Start_Time"].ToString();
    //            }

    //            TableCell tc_det_Start = new TableCell();
    //            Literal lit_det_Start = new Literal();
    //            lit_det_Start.Text = "&nbsp;" + strStartTime.ToString();
    //            tc_det_Start.BorderStyle = BorderStyle.Solid;
    //            tc_det_Start.BorderWidth = 1;
    //            tc_det_Start.Style.Add("font-family", "Calibri");
    //            tc_det_Start.HorizontalAlign = HorizontalAlign.Center;
    //            tc_det_Start.Controls.Add(lit_det_Start);
    //            tc_det_Start.Width = 100;
    //            //tc_det_sf_HQ.Visible = false;
    //            tr_det.Cells.Add(tc_det_Start);

    //            string strEndTime = "";
    //            if (dsAt1.Tables[0].Rows.Count > 0)
    //            {
    //                strEndTime = dsAt1.Tables[0].Rows[0]["End_Time"].ToString();
    //            }

    //            TableCell tc_det_sf_EndTime = new TableCell();
    //            Literal lit_det_EndTime = new Literal();
    //            lit_det_EndTime.Text = "&nbsp;" + strEndTime.ToString();
    //            tc_det_sf_EndTime.BorderStyle = BorderStyle.Solid;
    //            tc_det_sf_EndTime.BorderWidth = 1;
    //            tc_det_sf_EndTime.Style.Add("font-family", "Calibri");
    //            tc_det_sf_EndTime.HorizontalAlign = HorizontalAlign.Center;
    //            tc_det_sf_EndTime.Controls.Add(lit_det_EndTime);
    //            tc_det_sf_EndTime.Width = 100;
    //            //tc_det_sf_HQ.Visible = false;
    //            tr_det.Cells.Add(tc_det_sf_EndTime);



    //            TableCell tc_det_sf_doj = new TableCell();
    //            Literal lit_det_sf_doj = new Literal();
    //            lit_det_sf_doj.Text = "&nbsp;" + drFF["Sf_Joining_Date"].ToString();
    //            tc_det_sf_doj.BorderStyle = BorderStyle.Solid;
    //            tc_det_sf_doj.BorderWidth = 1;
    //            tc_det_sf_doj.Style.Add("font-family", "Calibri");
    //            tc_det_sf_doj.HorizontalAlign = HorizontalAlign.Center;
    //            tc_det_sf_doj.Controls.Add(lit_det_sf_doj);
    //            tc_det_sf_doj.Width = 100;
    //            //tc_det_sf_HQ.Visible = false;
    //            tr_det.Cells.Add(tc_det_sf_doj);

    //            months = Convert.ToInt16(ViewState["months"].ToString());

    //            //if (months > 0)
    //            //{

    //            tot_fldwrk = "";
    //            tot_dr = "";
    //            tot_doc_met = "";
    //            tot_doc_calls_seen = "";
    //            tot_CSH_calls_seen = "";
    //            tot_Stock_Calls_Seen = "";
    //            fldwrk_total = 0;
    //            doctor_total = 0;
    //            Chemist_total = 0;
    //            Stock_toatal = 0;
    //            Stock_calls_Seen_Total = 0;
    //            Dcr_Leave = 0;
    //            UnListDoc = 0;
    //            Dcr_Sub_days = 0;
    //            doc_met_total = 0;
    //            UnLstdoc_calls_seen_total = 0;
    //            doc_calls_seen_total = 0;
    //            CSH_calls_seen_total = 0;
    //            dblCoverage = 0.00;
    //            dblaverage = 0.00;

    //            // DCR_Sub_Days
    //            // DCR_TotalSubDaysQuery   
    //            dsDoc = dcs.DCR_TotalSubDaysQuery_DateWise_WithOut(drFF["sf_code"].ToString(), divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));

    //            if (dsDoc.Tables[0].Rows.Count > 0)
    //                tot_Sub_days = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

    //            Dcr_Sub_days = Dcr_Sub_days + Convert.ToInt16(tot_Sub_days);

    //            TableCell tc_det_sf_dsd = new TableCell();
    //            Literal lit_det_sf_dsd = new Literal();
    //            if (Dcr_Sub_days != 0)
    //            {
    //                lit_det_sf_dsd.Text = "&nbsp;" + Dcr_Sub_days.ToString();
    //            }
    //            else
    //            {
    //                lit_det_sf_dsd.Text = "";
    //            }
    //            tc_det_sf_dsd.BorderStyle = BorderStyle.Solid;
    //            tc_det_sf_dsd.BorderWidth = 1;
    //            tc_det_sf_dsd.Style.Add("font-family", "Calibri");
    //            tc_det_sf_dsd.HorizontalAlign = HorizontalAlign.Center;
    //            tc_det_sf_dsd.Controls.Add(lit_det_sf_dsd);
    //            //tc_det_sf_HQ.Visible = false;
    //            tr_det.Cells.Add(tc_det_sf_dsd);

    //            // DCR_Sub_Days

    //            // Field Work
    //            if (drFF["sf_code"].ToString().Contains("MR"))
    //            {
    //                dsDoc = dcs.DCR_TotalFLDWRKQuery_DateWise_WithOut(drFF["sf_code"].ToString(), divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));
    //            }
    //            else
    //            {
    //                dsDoc = dcs.DCR_TotalFLDWRKQuery_MGR_DateWise_WithOut(drFF["sf_code"].ToString(), divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));
    //            }

    //            if (dsDoc.Tables[0].Rows.Count > 0)
    //                tot_fldwrk = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

    //            fldwrk_total = fldwrk_total + Convert.ToInt16(tot_fldwrk);

    //            TableCell tc_det_sf_FLDWRK = new TableCell();
    //            Literal lit_det_sf_FLDWRK = new Literal();
    //            if (fldwrk_total != 0)
    //            {
    //                lit_det_sf_FLDWRK.Text = "&nbsp;" + fldwrk_total.ToString();
    //            }
    //            else
    //            {
    //                lit_det_sf_FLDWRK.Text = "";
    //            }
    //            tc_det_sf_FLDWRK.BorderStyle = BorderStyle.Solid;
    //            tc_det_sf_FLDWRK.BorderWidth = 1;
    //            tc_det_sf_FLDWRK.Style.Add("font-family", "Calibri");
    //            tc_det_sf_FLDWRK.HorizontalAlign = HorizontalAlign.Center;
    //            tc_det_sf_FLDWRK.VerticalAlign = VerticalAlign.Middle;
    //            tc_det_sf_FLDWRK.Controls.Add(lit_det_sf_FLDWRK);
    //            tr_det.Cells.Add(tc_det_sf_FLDWRK);

    //            // Field Work 

    //            // Leave

    //            dsDoc = dcs.DCR_TotalLeaveQuery_DateWise_WithOut(drFF["sf_code"].ToString(), divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));

    //            if (dsDoc.Tables[0].Rows.Count > 0)
    //                tot_Dcr_Leave = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

    //            Dcr_Leave = Convert.ToInt16(tot_Dcr_Leave);

    //            TableCell tc_det_sf_Leave = new TableCell();
    //            Literal lit_det_sf_Leave = new Literal();
    //            if (Dcr_Leave != 0)
    //            {
    //                lit_det_sf_Leave.Text = "&nbsp;" + Dcr_Leave.ToString();
    //            }
    //            else
    //            {
    //                lit_det_sf_Leave.Text = "";
    //            }
    //            tc_det_sf_Leave.BorderStyle = BorderStyle.Solid;
    //            tc_det_sf_Leave.Style.Add("font-family", "Calibri");
    //            tc_det_sf_Leave.BorderWidth = 1;
    //            tc_det_sf_Leave.HorizontalAlign = HorizontalAlign.Center;
    //            tc_det_sf_Leave.Controls.Add(lit_det_sf_Leave);
    //            //tc_det_sf_HQ.Visible = false;
    //            tr_det.Cells.Add(tc_det_sf_Leave);

    //            // Leave

    //            // Total Doctors
    //            sCurrentDate = months + "-01-" + iYear;
    //            //dtCurrent = Convert.ToDateTime(sCurrentDate);

    //            dsDoc = dcs.New_DCR_Visit_TotalDocQuery_DateWise_WithOut(drFF["sf_code"].ToString(), divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));

    //            if (dsDoc.Tables[0].Rows.Count > 0)
    //                tot_dr = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
    //            doctor_total = doctor_total + Convert.ToInt16(tot_dr);

    //            // Total Doctors

    //            ////DRs Calls Seen

    //            //dsDoc = dcs.DCR_Doc_Calls_Seen(drFF["sf_code"].ToString(), divcode, iMonth, iYear);

    //            //if (dsDoc.Tables[0].Rows.Count > 0)
    //            //    tot_doc_calls_seen = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

    //            //doc_calls_seen_total = doc_calls_seen_total + Convert.ToInt16(tot_doc_calls_seen);

    //            TableCell tc_det_sf_tot_doc = new TableCell();
    //            Literal lit_det_sf_tot_doc = new Literal();
    //            //  lit_det_sf_tot_doc.Text = "&nbsp;" + doc_calls_seen_total.ToString();
    //            if (doctor_total != 0)
    //            {
    //                lit_det_sf_tot_doc.Text = "&nbsp;" + doctor_total.ToString();
    //            }
    //            else
    //            {
    //                lit_det_sf_tot_doc.Text = "";
    //            }
    //            tc_det_sf_tot_doc.BorderStyle = BorderStyle.Solid;
    //            tc_det_sf_tot_doc.BorderWidth = 1;
    //            tc_det_sf_tot_doc.Style.Add("font-family", "Calibri");
    //            tc_det_sf_tot_doc.HorizontalAlign = HorizontalAlign.Center;
    //            tc_det_sf_tot_doc.VerticalAlign = VerticalAlign.Middle;
    //            tc_det_sf_tot_doc.Controls.Add(lit_det_sf_tot_doc);
    //            tr_det.Cells.Add(tc_det_sf_tot_doc);

    //            //DRs Calls Seen

    //            //Call Average

    //            decimal RoundLstCallAvg = new decimal();

    //            if (fldwrk_total > 0)
    //            {
    //                //dblaverage = Convert.ToDouble((Convert.ToDecimal(doc_calls_seen_total) / Convert.ToDecimal(fldwrk_total)));
    //                dblaverage = Convert.ToDouble((Convert.ToDecimal(doctor_total) / Convert.ToDecimal(fldwrk_total)));
    //                RoundLstCallAvg = Math.Round((decimal)dblaverage, 2);
    //            }
    //            else
    //            {
    //                dblaverage = 0;
    //            }

    //            if (dblaverage != 0.0)
    //            {
    //                TableCell tc_det_average = new TableCell();
    //                Literal lit_det_average = new Literal();
    //                lit_det_average.Text = "&nbsp;" + RoundLstCallAvg;
    //                tc_det_average.BorderStyle = BorderStyle.Solid;
    //                tc_det_average.BorderWidth = 1;
    //                tc_det_average.Style.Add("font-family", "Calibri");
    //                tc_det_average.HorizontalAlign = HorizontalAlign.Center;
    //                tc_det_average.VerticalAlign = VerticalAlign.Middle;
    //                tc_det_average.Controls.Add(lit_det_average);
    //                tr_det.Cells.Add(tc_det_average);
    //            }
    //            else
    //            {
    //                TableCell tc_det_average = new TableCell();
    //                Literal lit_det_average = new Literal();
    //                lit_det_average.Text = "&nbsp;" + "";
    //                tc_det_average.BorderStyle = BorderStyle.Solid;
    //                tc_det_average.BorderWidth = 1;
    //                tc_det_average.Style.Add("font-family", "Calibri");
    //                tc_det_average.HorizontalAlign = HorizontalAlign.Center;
    //                tc_det_average.VerticalAlign = VerticalAlign.Middle;
    //                tc_det_average.Controls.Add(lit_det_average);
    //                tr_det.Cells.Add(tc_det_average);
    //            }

    //            // Call Average

    //            // Chemist tot

    //            dsDoc = dcs.New_DCR_TotalChemistQuery_DateWise_WithOut(drFF["sf_code"].ToString(), divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));

    //            if (dsDoc.Tables[0].Rows.Count > 0)
    //                Chemist_visit = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

    //            Chemist_total = Chemist_total + Convert.ToInt16(Chemist_visit);



    //            // Chemist tot

    //            //Chemist Seen

    //            //dsDoc = dcs.DCR_CSH_Calls_Seen(drFF["sf_code"].ToString(), divcode, iMonth, iYear);

    //            //if (dsDoc.Tables[0].Rows.Count > 0)
    //            //    tot_CSH_calls_seen = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

    //            //CSH_calls_seen_total = CSH_calls_seen_total + Convert.ToInt16(tot_CSH_calls_seen);

    //            TableCell tc_det_sf_tot_Chemist = new TableCell();
    //            Literal lit_det_sf_tot_Chemist = new Literal();
    //            //lit_det_sf_tot_Chemist.Text = "&nbsp;" + CSH_calls_seen_total.ToString();
    //            if (Chemist_total != 0)
    //            {
    //                lit_det_sf_tot_Chemist.Text = "&nbsp;" + Chemist_total.ToString();
    //            }
    //            else
    //            {
    //                lit_det_sf_tot_Chemist.Text = "";
    //            }

    //            tc_det_sf_tot_Chemist.BorderStyle = BorderStyle.Solid;
    //            tc_det_sf_tot_Chemist.BorderWidth = 1;
    //            tc_det_sf_tot_Chemist.Style.Add("font-family", "Calibri");
    //            tc_det_sf_tot_Chemist.HorizontalAlign = HorizontalAlign.Center;
    //            tc_det_sf_tot_Chemist.VerticalAlign = VerticalAlign.Middle;
    //            tc_det_sf_tot_Chemist.Controls.Add(lit_det_sf_tot_Chemist);
    //            tr_det.Cells.Add(tc_det_sf_tot_Chemist);
    //            //Chemist Seen

    //            // Chemist Call Average    
    //            decimal RoundChemCallAvg = new decimal();
    //            if (fldwrk_total > 0)
    //            {
    //                //dblaverage = Convert.ToDouble((Convert.ToDecimal(CSH_calls_seen_total) / Convert.ToDecimal(fldwrk_total)));
    //                dblaverage = Convert.ToDouble((Convert.ToDecimal(Chemist_total) / Convert.ToDecimal(fldwrk_total)));
    //                RoundChemCallAvg = Math.Round((decimal)dblaverage, 2);
    //            }
    //            else
    //            {
    //                dblaverage = 0;
    //            }

    //            if (dblaverage != 0.0)
    //            {
    //                TableCell tc_det_average = new TableCell();
    //                Literal lit_det_average = new Literal();
    //                lit_det_average.Text = "&nbsp;" + RoundChemCallAvg;
    //                tc_det_average.BorderStyle = BorderStyle.Solid;
    //                tc_det_average.BorderWidth = 1;
    //                tc_det_average.Style.Add("font-family", "Calibri");
    //                tc_det_average.HorizontalAlign = HorizontalAlign.Center;
    //                tc_det_average.VerticalAlign = VerticalAlign.Middle;
    //                tc_det_average.Controls.Add(lit_det_average);
    //                tr_det.Cells.Add(tc_det_average);
    //            }
    //            else
    //            {
    //                TableCell tc_det_average = new TableCell();
    //                Literal lit_det_average = new Literal();
    //                lit_det_average.Text = "&nbsp;" + "";
    //                tc_det_average.BorderStyle = BorderStyle.Solid;
    //                tc_det_average.BorderWidth = 1;
    //                tc_det_sf_Leave.Style.Add("font-family", "Calibri");
    //                tc_det_average.HorizontalAlign = HorizontalAlign.Center;
    //                tc_det_average.VerticalAlign = VerticalAlign.Middle;
    //                tc_det_average.Controls.Add(lit_det_average);
    //                tr_det.Cells.Add(tc_det_average);
    //            }

    //            // Chemist Call Average

    //            // Chemist POB

    //            //dsDoc = dcs.Get_Call_Total_Chemist_Visit_Report(drFF["sf_code"].ToString(), divcode);

    //            //if (dsDoc.Tables[0].Rows.Count > 0)
    //            //    ChemistPOB_visit = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

    //            //ChemistPOB_total = ChemistPOB_total + Convert.ToInt16(ChemistPOB_visit);

    //            TableCell tc_det_sf_Chemist_POB = new TableCell();
    //            Literal lit_det_sf_tot_POB = new Literal();
    //            lit_det_sf_tot_POB.Text = "&nbsp;" + 0;
    //            tc_det_sf_Chemist_POB.BorderStyle = BorderStyle.Solid;
    //            tc_det_sf_Chemist_POB.BorderWidth = 1;
    //            tc_det_sf_Chemist_POB.Style.Add("font-family", "Calibri");
    //            tc_det_sf_Chemist_POB.Visible = false;
    //            tc_det_sf_Chemist_POB.HorizontalAlign = HorizontalAlign.Center;
    //            tc_det_sf_Chemist_POB.VerticalAlign = VerticalAlign.Middle;
    //            tc_det_sf_Chemist_POB.Controls.Add(lit_det_sf_tot_POB);
    //            tr_det.Cells.Add(tc_det_sf_Chemist_POB);

    //            // Chemist POB

    //            // Stock tot

    //            dsDoc = dcs.New_DCR_TotalStockistQuery_DateWise_WithOut(drFF["sf_code"].ToString(), divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));

    //            if (dsDoc.Tables[0].Rows.Count > 0)
    //                Stock_Visit = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

    //            Stock_toatal = Stock_toatal + Convert.ToInt16(Stock_Visit);


    //            // Stock tot

    //            //Stock Calls Seen                   


    //            //dsDoc = dcs.DCR_Stock_Calls_Seen(drFF["sf_code"].ToString(), divcode, iMonth, iYear);

    //            //if (dsDoc.Tables[0].Rows.Count > 0)
    //            //    tot_Stock_Calls_Seen = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

    //            //Stock_calls_Seen_Total = Stock_calls_Seen_Total + Convert.ToInt16(tot_Stock_Calls_Seen);

    //            TableCell tc_det_sf_tot_Stock = new TableCell();
    //            Literal lit_det_sf_tot_Stock = new Literal();
    //            // lit_det_sf_tot_Stock.Text = "&nbsp;" + Stock_calls_Seen_Total.ToString();
    //            if (Stock_toatal != 0)
    //            {
    //                lit_det_sf_tot_Stock.Text = "&nbsp;" + Stock_toatal.ToString();
    //            }
    //            else
    //            {
    //                lit_det_sf_tot_Stock.Text = "";
    //            }

    //            tc_det_sf_tot_Stock.BorderStyle = BorderStyle.Solid;
    //            tc_det_sf_tot_Stock.BorderWidth = 1;
    //            tc_det_sf_tot_Stock.HorizontalAlign = HorizontalAlign.Center;
    //            tc_det_sf_tot_Stock.VerticalAlign = VerticalAlign.Middle;
    //            tc_det_sf_tot_Stock.Controls.Add(lit_det_sf_tot_Stock);
    //            tr_det.Cells.Add(tc_det_sf_tot_Stock);

    //            //Stock Calls Seen

    //            // Call Avg Stock

    //            //dsDoc = dcs.Get_Call_Total_Stock_Visit_Report(drFF["sf_code"].ToString(), divcode);

    //            //if (dsDoc.Tables[0].Rows.Count > 0)
    //            //    Stock_Visit = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

    //            //Stock_toatal = Stock_toatal + Convert.ToInt16(Stock_Visit);

    //            decimal RoundStockCallAvg = new decimal();
    //            if (fldwrk_total > 0)
    //            {
    //                //dblaverage = Convert.ToDouble((Convert.ToDecimal(Stock_calls_Seen_Total) / Convert.ToDecimal(fldwrk_total)));

    //                dblaverage = Convert.ToDouble((Convert.ToDecimal(Stock_toatal) / Convert.ToDecimal(fldwrk_total)));
    //                RoundStockCallAvg = Math.Round((decimal)dblaverage, 2);

    //            }
    //            else
    //            {
    //                dblaverage = 0;
    //            }

    //            if (dblaverage != 0.0)
    //            {
    //                TableCell tc_det_sf_Call_Avg_Stock = new TableCell();
    //                Literal lit_det_sf_Call_Avg_Stock = new Literal();
    //                lit_det_sf_Call_Avg_Stock.Text = "&nbsp;" + RoundStockCallAvg.ToString();
    //                tc_det_sf_Call_Avg_Stock.Style.Add("font-family", "Calibri");
    //                tc_det_sf_Call_Avg_Stock.BorderStyle = BorderStyle.Solid;
    //                tc_det_sf_Call_Avg_Stock.BorderWidth = 1;
    //                tc_det_sf_Call_Avg_Stock.HorizontalAlign = HorizontalAlign.Center;
    //                tc_det_sf_Call_Avg_Stock.VerticalAlign = VerticalAlign.Middle;
    //                tc_det_sf_Call_Avg_Stock.Controls.Add(lit_det_sf_Call_Avg_Stock);
    //                tr_det.Cells.Add(tc_det_sf_Call_Avg_Stock);
    //            }
    //            else
    //            {
    //                TableCell tc_det_sf_Call_Avg_Stock = new TableCell();
    //                Literal lit_det_sf_Call_Avg_Stock = new Literal();
    //                lit_det_sf_Call_Avg_Stock.Text = "&nbsp;" + "";
    //                tc_det_sf_Call_Avg_Stock.BorderStyle = BorderStyle.Solid;
    //                tc_det_sf_Call_Avg_Stock.Style.Add("font-family", "Calibri");
    //                tc_det_sf_Call_Avg_Stock.BorderWidth = 1;
    //                tc_det_sf_Call_Avg_Stock.HorizontalAlign = HorizontalAlign.Center;
    //                tc_det_sf_Call_Avg_Stock.VerticalAlign = VerticalAlign.Middle;
    //                tc_det_sf_Call_Avg_Stock.Controls.Add(lit_det_sf_Call_Avg_Stock);
    //                tr_det.Cells.Add(tc_det_sf_Call_Avg_Stock);
    //            }

    //            // Call Avg Stock

    //            // Unlist Doc tot

    //            dsDoc = dcs.New_DCR_TotalUnlstDocQuery_DateWise_WithOut(drFF["sf_code"].ToString(), divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));

    //            if (dsDoc.Tables[0].Rows.Count > 0)
    //                UnlistVisit = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

    //            UnListDoc = UnListDoc + Convert.ToInt16(UnlistVisit);

    //            // Unlist Doc tot

    //            // UnLstDRs Calls Seen

    //            //dsDoc = dcs.DCR_Unlst_Doc_Calls_Seen(drFF["sf_code"].ToString(), divcode, iMonth, iYear);

    //            //if (dsDoc.Tables[0].Rows.Count > 0)
    //            //    tot_doc_Unlstcalls_seen = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

    //            //UnLstdoc_calls_seen_total = UnLstdoc_calls_seen_total + Convert.ToInt16(tot_doc_Unlstcalls_seen);

    //            TableCell tc_det_sf_UnList_tot_Stock = new TableCell();
    //            Literal lit_det_sf_UnList_tot_Stock = new Literal();
    //            //lit_det_sf_UnList_tot_Stock.Text = "&nbsp;" + UnLstdoc_calls_seen_total.ToString();
    //            if (UnListDoc != 0)
    //            {
    //                lit_det_sf_UnList_tot_Stock.Text = "&nbsp;" + UnListDoc.ToString();
    //            }
    //            else
    //            {
    //                lit_det_sf_UnList_tot_Stock.Text = "";
    //            }
    //            tc_det_sf_UnList_tot_Stock.BorderStyle = BorderStyle.Solid;
    //            tc_det_sf_UnList_tot_Stock.Style.Add("font-family", "Calibri");
    //            tc_det_sf_UnList_tot_Stock.BorderWidth = 1;
    //            tc_det_sf_UnList_tot_Stock.HorizontalAlign = HorizontalAlign.Center;
    //            tc_det_sf_UnList_tot_Stock.VerticalAlign = VerticalAlign.Middle;
    //            tc_det_sf_UnList_tot_Stock.Controls.Add(lit_det_sf_UnList_tot_Stock);
    //            tr_det.Cells.Add(tc_det_sf_UnList_tot_Stock);

    //            // UnLstDRs Calls Seen

    //            //Call Average
    //            decimal RoundUnLstCallAvg = new decimal();
    //            if (fldwrk_total > 0)
    //            {
    //                //dblaverage = Convert.ToDouble((Convert.ToDecimal(UnLstdoc_calls_seen_total) / Convert.ToDecimal(fldwrk_total)));
    //                dblaverage = Convert.ToDouble((Convert.ToDecimal(UnListDoc) / Convert.ToDecimal(fldwrk_total)));
    //                RoundUnLstCallAvg = Math.Round((decimal)dblaverage, 2);
    //            }
    //            else
    //            {
    //                dblaverage = 0;
    //            }

    //            if (dblaverage != 0.0 && dblaverage != 0)
    //            {
    //                TableCell tc_det_average = new TableCell();
    //                Literal lit_det_average = new Literal();
    //                lit_det_average.Text = "&nbsp;" + RoundUnLstCallAvg.ToString();
    //                tc_det_average.Style.Add("font-family", "Calibri");
    //                tc_det_average.BorderStyle = BorderStyle.Solid;
    //                tc_det_average.BorderWidth = 1;
    //                tc_det_average.HorizontalAlign = HorizontalAlign.Center;
    //                tc_det_average.VerticalAlign = VerticalAlign.Middle;
    //                tc_det_average.Controls.Add(lit_det_average);
    //                tr_det.Cells.Add(tc_det_average);
    //            }
    //            else
    //            {
    //                TableCell tc_det_average = new TableCell();
    //                Literal lit_det_average = new Literal();
    //                lit_det_average.Text = "&nbsp;" + "";
    //                tc_det_average.Style.Add("font-family", "Calibri");
    //                tc_det_average.BorderStyle = BorderStyle.Solid;
    //                tc_det_average.BorderWidth = 1;
    //                tc_det_average.HorizontalAlign = HorizontalAlign.Center;
    //                tc_det_average.VerticalAlign = VerticalAlign.Middle;
    //                tc_det_average.Controls.Add(lit_det_average);
    //                tr_det.Cells.Add(tc_det_average);
    //            }

    //            // Call Average 

    //            // Remarks

    //            //TableCell tc_det_doc_Remarks = new TableCell();
    //            //HyperLink lit_det_doc_Remarks = new HyperLink();
    //            //lit_det_doc_Remarks.Text = "&nbsp;" + "Click here";
    //            //sURL = "rptRemarks.aspx?sf_Name=" + drFF["SF_Name"].ToString() + "&sf_code=" + drFF["sf_code"].ToString() + "&Year=" + iYear + "&Month=" + iMonth + "";

    //            //lit_det_doc_Remarks.Attributes["onclick"] = "javascript:window.open('" + sURL + "' ,'','resizable=yes,toolbar=no,menubar=no,scrollbars=1,status=no,width=500,height=600,left=0,top=0');";
    //            //lit_det_doc_Remarks.NavigateUrl = "#";

    //            //tc_det_doc_Remarks.BorderStyle = BorderStyle.Solid;
    //            //tc_det_doc_Remarks.Style.Add("font-family", "Calibri");
    //            //tc_det_doc_Remarks.BorderWidth = 1;
    //            //tc_det_doc_Remarks.Width = 50;

    //            //tc_det_doc_Remarks.Controls.Add(lit_det_doc_Remarks);
    //            //tr_det.Cells.Add(tc_det_doc_Remarks);

    //            // Remarks

    //            // }

    //            tbl.Rows.Add(tr_det);

    //        }
    //    }
    //}

    private void FillDateWise_WithOut_Approval()
    {
        tbl.Rows.Clear();
        doctor_total = 0;
        BindSf_Code();

        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            TableRow tr_header = new TableRow();
            tr_header.BorderStyle = BorderStyle.Solid;
            tr_header.BorderWidth = 1;

            TableCell tc_SNo = new TableCell();
            tc_SNo.BorderStyle = BorderStyle.Solid;
            tc_SNo.BorderWidth = 1;
            tc_SNo.Width = 50;
            tc_SNo.RowSpan = 2;
            Literal lit_SNo = new Literal();
            lit_SNo.Text = "S.No";
            tc_SNo.Controls.Add(lit_SNo);
            tc_SNo.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_SNo.Style.Add("color", "white");
            tc_SNo.Style.Add("font-weight", "bold");
            tc_SNo.Style.Add("border-color", "Black");
            tc_SNo.HorizontalAlign = HorizontalAlign.Center;
            tc_SNo.Style.Add("font-family", "Calibri");
            tr_header.Cells.Add(tc_SNo);
            //tr_header.BackColor = System.Drawing.Color.FromName("#A6A6D2");

            TableCell tc_DR_UserName = new TableCell();
            tc_DR_UserName.BorderStyle = BorderStyle.Solid;
            tc_DR_UserName.BorderWidth = 1;
            tc_DR_UserName.Width = 40;
            tc_DR_UserName.RowSpan = 2;
            Literal lit_DR_UserName = new Literal();
            lit_DR_UserName.Text = "<center>User Name</center>";
            tc_DR_UserName.Controls.Add(lit_DR_UserName);
            tc_DR_UserName.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_UserName.Style.Add("color", "white");
            tc_DR_UserName.Style.Add("font-weight", "bold");
            tc_DR_UserName.Style.Add("font-family", "Calibri");
            tc_DR_UserName.Style.Add("border-color", "Black");
            // tc_DR_UserName.Visible = false;
            tr_header.Cells.Add(tc_DR_UserName);

            TableCell tc_DR_Code = new TableCell();
            tc_DR_Code.BorderStyle = BorderStyle.Solid;
            tc_DR_Code.BorderWidth = 1;
            tc_DR_Code.Width = 40;
            tc_DR_Code.RowSpan = 2;
            Literal lit_DR_Code = new Literal();
            lit_DR_Code.Text = "<center>SF Code</center>";
            tc_DR_Code.Controls.Add(lit_DR_Code);
            tc_DR_Code.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_Code.Style.Add("color", "white");
            tc_DR_Code.Style.Add("font-weight", "bold");
            tc_DR_Code.Style.Add("font-family", "Calibri");
            tc_DR_Code.Style.Add("border-color", "Black");
            tc_DR_Code.Visible = false;
            tr_header.Cells.Add(tc_DR_Code);

            TableCell tc_DR_Name = new TableCell();
            tc_DR_Name.BorderStyle = BorderStyle.Solid;
            tc_DR_Name.BorderWidth = 1;
            tc_DR_Name.Width = 200;
            tc_DR_Name.RowSpan = 2;
            Literal lit_DR_Name = new Literal();
            lit_DR_Name.Text = "<center>Field Force</center>";
            tc_DR_Name.Controls.Add(lit_DR_Name);
            tc_DR_Name.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_Name.Style.Add("color", "white");
            tc_DR_Name.Style.Add("font-weight", "bold");
            tc_DR_Name.Style.Add("font-family", "Calibri");
            tc_DR_Name.Style.Add("border-color", "Black");
            tr_header.Cells.Add(tc_DR_Name);


            TableCell tc_DR_State = new TableCell();
            tc_DR_State.BorderStyle = BorderStyle.Solid;
            tc_DR_State.BorderWidth = 1;
            tc_DR_State.Width = 80;
            tc_DR_State.RowSpan = 2;
            Literal lit_DR_State = new Literal();
            lit_DR_State.Text = "<center>State Name</center>";
            tc_DR_State.Controls.Add(lit_DR_State);
            tc_DR_State.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_State.Style.Add("color", "white");
            tc_DR_State.Style.Add("font-weight", "bold");
            tc_DR_State.Style.Add("font-family", "Calibri");
            tc_DR_State.Style.Add("border-color", "Black");
            tr_header.Cells.Add(tc_DR_State);

            TableCell tc_DR_Start = new TableCell();
            tc_DR_Start.BorderStyle = BorderStyle.Solid;
            tc_DR_Start.BorderWidth = 1;
            tc_DR_Start.Width = 50;
            tc_DR_Start.RowSpan = 2;
            Literal lit_DR_Start = new Literal();
            lit_DR_Start.Text = "<center>Start Time</center>";
            tc_DR_Start.Controls.Add(lit_DR_Start);
            tc_DR_Start.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_Start.Style.Add("color", "white");
            tc_DR_Start.Style.Add("font-weight", "bold");
            tc_DR_Start.Style.Add("font-family", "Calibri");
            tc_DR_Start.Style.Add("border-color", "Black");
            tr_header.Cells.Add(tc_DR_Start);

            TableCell tc_DR_EndTime = new TableCell();
            tc_DR_EndTime.BorderStyle = BorderStyle.Solid;
            tc_DR_EndTime.BorderWidth = 1;
            tc_DR_EndTime.Width = 50;
            tc_DR_EndTime.RowSpan = 2;
            Literal lit_DR_EndTime = new Literal();
            lit_DR_EndTime.Text = "<center>End Time</center>";
            tc_DR_EndTime.Controls.Add(lit_DR_EndTime);
            tc_DR_EndTime.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_EndTime.Style.Add("color", "white");
            tc_DR_EndTime.Style.Add("font-weight", "bold");
            tc_DR_EndTime.Style.Add("font-family", "Calibri");
            tc_DR_EndTime.Style.Add("border-color", "Black");
            tr_header.Cells.Add(tc_DR_EndTime);

            TableCell tc_DR_FirstCall = new TableCell();
            tc_DR_FirstCall.BorderStyle = BorderStyle.Solid;
            tc_DR_FirstCall.BorderWidth = 1;
            tc_DR_FirstCall.Width = 50;
            tc_DR_FirstCall.RowSpan = 2;
            Literal lit_DR_FirstCall = new Literal();
            lit_DR_FirstCall.Text = "<center>First Call</center>";
            tc_DR_FirstCall.Controls.Add(lit_DR_FirstCall);
            tc_DR_FirstCall.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_FirstCall.Style.Add("color", "white");
            tc_DR_FirstCall.Style.Add("font-weight", "bold");
            tc_DR_FirstCall.Style.Add("font-family", "Calibri");
            tc_DR_FirstCall.Style.Add("border-color", "Black");
            tr_header.Cells.Add(tc_DR_FirstCall);

            TableCell tc_DR_LastCall = new TableCell();
            tc_DR_LastCall.BorderStyle = BorderStyle.Solid;
            tc_DR_LastCall.BorderWidth = 1;
            tc_DR_LastCall.Width = 50;
            tc_DR_LastCall.RowSpan = 2;
            Literal lit_DR_LastCall = new Literal();
            lit_DR_LastCall.Text = "<center>Last Call</center>";
            tc_DR_LastCall.Controls.Add(lit_DR_LastCall);
            tc_DR_LastCall.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_LastCall.Style.Add("color", "white");
            tc_DR_LastCall.Style.Add("font-weight", "bold");
            tc_DR_LastCall.Style.Add("font-family", "Calibri");
            tc_DR_LastCall.Style.Add("border-color", "Black");
            tr_header.Cells.Add(tc_DR_LastCall);

            TableCell tc_DR_DOJ = new TableCell();
            tc_DR_DOJ.BorderStyle = BorderStyle.Solid;
            tc_DR_DOJ.BorderWidth = 1;
            tc_DR_DOJ.Width = 100;
            tc_DR_DOJ.RowSpan = 2;
            Literal lit_DR_DOJ = new Literal();
            lit_DR_DOJ.Text = "<center>DOJ</center>";
            tc_DR_DOJ.Controls.Add(lit_DR_DOJ);
            tc_DR_DOJ.HorizontalAlign = HorizontalAlign.Center;
            tc_DR_DOJ.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_DOJ.Style.Add("color", "white");
            tc_DR_DOJ.Style.Add("font-weight", "bold");
            tc_DR_DOJ.Style.Add("font-family", "Calibri");
            tc_DR_DOJ.Style.Add("border-color", "Black");
            tr_header.Cells.Add(tc_DR_DOJ);

            int months = Convert.ToInt32(iMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;


            ViewState["months"] = months;


            Doctor dr = new Doctor();
            dsDoctor = dr.getDocCat(divcode);


            tbl.Rows.Add(tr_header);

            //Sub Header
            months = Convert.ToInt16(ViewState["months"].ToString());

            //if (months > 0)
            //{
            TableRow tr_lst_det = new TableRow();

            TableCell tc_DR_DCR_SubDays = new TableCell();
            tc_DR_DCR_SubDays.BorderStyle = BorderStyle.Solid;
            tc_DR_DCR_SubDays.BorderWidth = 1;
            tc_DR_DCR_SubDays.Width = 50;

            //Literal lit_DR_DCR_SubDays = new Literal();
            //lit_DR_DCR_SubDays.Text = "<center>Dcr Sub.Days</center>";
            //tc_DR_DCR_SubDays.Controls.Add(lit_DR_DCR_SubDays);
            //tc_DR_DCR_SubDays.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            //tc_DR_DCR_SubDays.Style.Add("color", "white");
            //tc_DR_DCR_SubDays.Style.Add("font-weight", "bold");
            //tc_DR_DCR_SubDays.Style.Add("font-family", "Calibri");
            //tc_DR_DCR_SubDays.Style.Add("border-color", "Black");
            //tr_lst_det.Cells.Add(tc_DR_DCR_SubDays);

            TableCell tc_DR_FldWrk = new TableCell();
            tc_DR_FldWrk.BorderStyle = BorderStyle.Solid;
            tc_DR_FldWrk.BorderWidth = 1;
            //tc_DR_FldWrk.BackColor = System.Drawing.Color.LavenderBlush;
            tc_DR_FldWrk.Width = 50;
            Literal lit_DR_FldWrk = new Literal();
            lit_DR_FldWrk.Text = "<center>No.of FWD</center>";
            tc_DR_FldWrk.Controls.Add(lit_DR_FldWrk);
            tc_DR_FldWrk.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_FldWrk.Style.Add("color", "white");
            tc_DR_FldWrk.Style.Add("font-weight", "bold");
            tc_DR_FldWrk.Style.Add("font-family", "Calibri");
            tc_DR_FldWrk.Style.Add("border-color", "Black");
            tr_lst_det.Cells.Add(tc_DR_FldWrk);

            TableCell tc_DR_Leave = new TableCell();
            tc_DR_Leave.BorderStyle = BorderStyle.Solid;
            tc_DR_Leave.BorderWidth = 1;
            //tc_DR_Leave.BackColor = System.Drawing.Color.LavenderBlush;
            tc_DR_Leave.Width = 50;
            Literal lit_DR_Leave = new Literal();
            lit_DR_Leave.Text = "<center>Leave</center>";
            tc_DR_Leave.Controls.Add(lit_DR_Leave);
            tc_DR_Leave.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_Leave.Style.Add("color", "white");
            tc_DR_Leave.Style.Add("font-weight", "bold");
            tc_DR_Leave.Style.Add("font-family", "Calibri");
            tc_DR_Leave.Style.Add("border-color", "Black");
            tr_lst_det.Cells.Add(tc_DR_Leave);

            TableCell tc_DR_Total = new TableCell();
            tc_DR_Total.BorderStyle = BorderStyle.Solid;
            tc_DR_Total.BorderWidth = 1;
            tc_DR_Total.Width = 50;
            Literal lit_DR_Total = new Literal();
            lit_DR_Total.Text = "<center>LDrs <br>Seen</center>";
            tc_DR_Total.Controls.Add(lit_DR_Total);
            tc_DR_Total.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_DR_Total.Style.Add("color", "white");
            tc_DR_Total.Style.Add("font-weight", "bold");
            tc_DR_Total.Style.Add("font-family", "Calibri");
            tc_DR_Total.Style.Add("border-color", "Black");
            tr_lst_det.Cells.Add(tc_DR_Total);

            //TableCell tc_average = new TableCell();
            //tc_average.BorderStyle = BorderStyle.Solid;
            //tc_average.BorderWidth = 1;
            //tc_average.Width = 50;
            //Literal lit_average = new Literal();
            //lit_average.Text = "<center>Call <br>Average </center>";
            //tc_average.Controls.Add(lit_average);
            //tc_average.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            //tc_average.Style.Add("color", "white");
            //tc_average.Style.Add("font-weight", "bold");
            //tc_average.Style.Add("font-family", "Calibri");
            //tc_average.Style.Add("border-color", "Black");
            //tr_lst_det.Cells.Add(tc_average);

            TableCell tc_Docs_chemmet = new TableCell();
            tc_Docs_chemmet.BorderStyle = BorderStyle.Solid;
            tc_Docs_chemmet.BorderWidth = 1;
            tc_Docs_chemmet.Width = 50;
            Literal lit_Docs_Chemmet = new Literal();
            lit_Docs_Chemmet.Text = "<center>Chmist <br> Seen</center>";
            tc_Docs_chemmet.Controls.Add(lit_Docs_Chemmet);
            tc_Docs_chemmet.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_Docs_chemmet.Style.Add("color", "white");
            tc_Docs_chemmet.Style.Add("font-weight", "bold");
            tc_Docs_chemmet.Style.Add("font-family", "Calibri");
            tc_Docs_chemmet.Style.Add("border-color", "Black");
            tr_lst_det.Cells.Add(tc_Docs_chemmet);

            //TableCell tc_Docs_CallAvg = new TableCell();
            //tc_Docs_CallAvg.BorderStyle = BorderStyle.Solid;
            //tc_Docs_CallAvg.BorderWidth = 1;
            //tc_Docs_CallAvg.Width = 50;
            //Literal lit_Docs_CallAvg = new Literal();
            //lit_Docs_CallAvg.Text = "<center>Call <br> Avg</center>";
            //tc_Docs_CallAvg.Controls.Add(lit_Docs_CallAvg);
            //tc_Docs_CallAvg.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            //tc_Docs_CallAvg.Style.Add("color", "white");
            //tc_Docs_CallAvg.Style.Add("font-weight", "bold");
            //tc_Docs_CallAvg.Style.Add("font-family", "Calibri");
            //tc_Docs_CallAvg.Style.Add("border-color", "Black");
            //tr_lst_det.Cells.Add(tc_Docs_CallAvg);

            TableCell tc_Docs_ChemPOB = new TableCell();
            tc_Docs_ChemPOB.BorderStyle = BorderStyle.Solid;
            tc_Docs_ChemPOB.BorderWidth = 1;
            tc_Docs_ChemPOB.Width = 50;
            Literal lit_Docs_ChemPOB = new Literal();
            lit_Docs_ChemPOB.Text = "<center>Chem.POB</center>";
            tc_Docs_ChemPOB.Visible = false;
            tc_Docs_ChemPOB.Controls.Add(lit_Docs_ChemPOB);
            tc_Docs_ChemPOB.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_Docs_ChemPOB.Style.Add("color", "white");
            tc_Docs_ChemPOB.Style.Add("font-weight", "bold");
            tc_Docs_ChemPOB.Style.Add("font-family", "Calibri");
            tc_Docs_ChemPOB.Style.Add("border-color", "Black");
            tr_lst_det.Cells.Add(tc_Docs_ChemPOB);

            TableCell tc_Docs_Stockmet = new TableCell();
            tc_Docs_Stockmet.BorderStyle = BorderStyle.Solid;
            tc_Docs_Stockmet.BorderWidth = 1;
            tc_Docs_Stockmet.Width = 50;
            Literal lit_Docs_Stockmet = new Literal();
            lit_Docs_Stockmet.Text = "<center>Stockist <br> Seen</center>";
            tc_Docs_Stockmet.Controls.Add(lit_Docs_Stockmet);
            tc_Docs_Stockmet.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_Docs_Stockmet.Style.Add("color", "white");
            tc_Docs_Stockmet.Style.Add("font-weight", "bold");
            tc_Docs_Stockmet.Style.Add("font-family", "Calibri");
            tc_Docs_Stockmet.Style.Add("border-color", "Black");
            tr_lst_det.Cells.Add(tc_Docs_Stockmet);

            //TableCell tc_Docs_Stock_CallAvg = new TableCell();
            //tc_Docs_Stock_CallAvg.BorderStyle = BorderStyle.Solid;
            //tc_Docs_Stock_CallAvg.BorderWidth = 1;
            //tc_Docs_Stock_CallAvg.Width = 50;
            //Literal lit_Docs_Stock_CallAvg = new Literal();
            //lit_Docs_Stock_CallAvg.Text = "<center>Call <br> Avg</center>";
            //tc_Docs_Stock_CallAvg.Controls.Add(lit_Docs_Stock_CallAvg);
            //tc_Docs_Stock_CallAvg.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            //tc_Docs_Stock_CallAvg.Style.Add("color", "white");
            //tc_Docs_Stock_CallAvg.Style.Add("font-weight", "bold");
            //tc_Docs_Stock_CallAvg.Style.Add("font-family", "Calibri");
            //tc_Docs_Stock_CallAvg.Style.Add("border-color", "Black");
            //tr_lst_det.Cells.Add(tc_Docs_Stock_CallAvg);

            TableCell tc_Docs_New_Drs_met = new TableCell();
            tc_Docs_New_Drs_met.BorderStyle = BorderStyle.Solid;
            tc_Docs_New_Drs_met.BorderWidth = 1;
            tc_Docs_New_Drs_met.Width = 50;
            Literal lit_Docs_New_Drs_met = new Literal();
            lit_Docs_New_Drs_met.Text = "<center>UnLDrs <br> Seen</center>";
            tc_Docs_New_Drs_met.Controls.Add(lit_Docs_New_Drs_met);
            tc_Docs_New_Drs_met.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            tc_Docs_New_Drs_met.Style.Add("color", "white");
            tc_Docs_New_Drs_met.Style.Add("font-weight", "bold");
            tc_Docs_New_Drs_met.Style.Add("font-family", "Calibri");
            tc_Docs_New_Drs_met.Style.Add("border-color", "Black");
            tr_lst_det.Cells.Add(tc_Docs_New_Drs_met);

            //TableCell tc_Docs_New_Call_Avg = new TableCell();
            //tc_Docs_New_Call_Avg.BorderStyle = BorderStyle.Solid;
            //tc_Docs_New_Call_Avg.BorderWidth = 1;
            //tc_Docs_New_Call_Avg.Width = 50;
            //Literal lit_Docs_New_Call_Avg = new Literal();
            //lit_Docs_New_Call_Avg.Text = "<center>Call <br> Avg</center>";
            //tc_Docs_New_Call_Avg.Controls.Add(lit_Docs_New_Call_Avg);
            //tc_Docs_New_Call_Avg.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            //tc_Docs_New_Call_Avg.Style.Add("color", "white");
            //tc_Docs_New_Call_Avg.Style.Add("font-weight", "bold");
            //tc_Docs_New_Call_Avg.Style.Add("font-family", "Calibri");
            //tc_Docs_New_Call_Avg.Style.Add("border-color", "Black");
            //tr_lst_det.Cells.Add(tc_Docs_New_Call_Avg);

            //TableCell tc_Docs_Remarks = new TableCell();
            //tc_Docs_Remarks.BorderStyle = BorderStyle.Solid;
            //tc_Docs_Remarks.BorderWidth = 1;
            //tc_Docs_Remarks.Width = 50;
            //Literal lit_Docs_Remarks = new Literal();
            //lit_Docs_Remarks.Text = "<center>Remarks</center>";
            //tc_Docs_Remarks.Controls.Add(lit_Docs_Remarks);
            //tc_Docs_Remarks.BackColor = System.Drawing.ColorTranslator.FromHtml("#0097AC");
            //tc_Docs_Remarks.Style.Add("color", "white");
            //tc_Docs_Remarks.Style.Add("font-weight", "bold");
            //tc_Docs_Remarks.Style.Add("font-family", "Calibri");
            //tc_Docs_Remarks.Style.Add("border-color", "Black");
            //tr_lst_det.Cells.Add(tc_Docs_Remarks);

            tbl.Rows.Add(tr_lst_det);
            //}


            // Details Section
            string sURL = string.Empty;
            int iCount = 0;
            int iCnt = 0;
            int imonth = 0;
            int iyear = 0;
            DCR dcs = new DCR();
            DataSet dsDocDate = new DataSet();
            DataSet dsAtten = new DataSet();
            DataSet dsFLDts = new DataSet();

            dsAtten = dcs.DCR_Atten_App(divcode, dtToDate.ToString("MM/dd/yyyy"));

            dsDocDate = dcs.sp_DCR_TotalSubDaysQuery_DateWise(divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));

            dsTotalQuery = dcs.sp_DCR_Visit_TotalDocQuery_DateWise(divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));

            dsChemist = dcs.New_DCR_TotalChemist(divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"), 2);

            dsStock = dcs.New_DCR_TotalChemist(divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"), 3);

            dsUnListDoc = dcs.sp_DCR_TotalUnlstDocQuery_DateWise(divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));
            dsFLDts = dcs.Get_sp_GetFLCallDts(divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));

            foreach (DataRow drFF in dsSalesForce.Tables[0].Rows)
            {
                //ListedDR lstDR = new ListedDR();
                //iCnt = lstDR.RecordCount(drFF["sf_code"].ToString());

                TableRow tr_det = new TableRow();
                if (Session["sf_type"].ToString() == "1")
                {
                    tr_det.Attributes.Add("style", "background-color:" + "#" + drFF["Des_Color"].ToString());
                }
                else
                {
                    tr_det.Attributes.Add("style", "background-color:" + "#" + drFF["Desig_Color"].ToString());
                }

                iCount += 1;
                TableCell tc_det_SNo = new TableCell();
                Literal lit_det_SNo = new Literal();
                lit_det_SNo.Text = "<center>" + iCount.ToString() + "</center>";
                tc_det_SNo.BorderStyle = BorderStyle.Solid;
                tc_det_SNo.BorderWidth = 1;
                tc_det_SNo.Width = 50;
                tc_det_SNo.Controls.Add(lit_det_SNo);
                tr_det.Cells.Add(tc_det_SNo);

                TableCell tc_det_UserName = new TableCell();
                Literal lit_det_UserName = new Literal();
                lit_det_UserName.Text = "&nbsp;" + drFF["UsrDfd_UserName"].ToString();
                tc_det_UserName.BorderStyle = BorderStyle.Solid;
                tc_det_UserName.BorderWidth = 1;
                tc_det_UserName.Controls.Add(lit_det_UserName);
                //tc_det_UserName.Visible = false;
                tr_det.Cells.Add(tc_det_UserName);

                TableCell tc_det_doc_code = new TableCell();
                Literal lit_det_doc_code = new Literal();
                lit_det_doc_code.Text = "&nbsp;" + drFF["sf_code"].ToString();
                tc_det_doc_code.BorderStyle = BorderStyle.Solid;
                tc_det_doc_code.BorderWidth = 1;
                tc_det_doc_code.Controls.Add(lit_det_doc_code);
                tc_det_doc_code.Visible = false;
                tr_det.Cells.Add(tc_det_doc_code);

                TableCell tc_det_doc_name = new TableCell();
                HyperLink lit_det_doc_name = new HyperLink();
                //lit_det_doc_name.Text = "&nbsp;" + drFF["SF_Name"].ToString();
                DataSet dsSf = new DataSet();
                SalesForce sf1 = new SalesForce();

                dsSf = sf1.CheckSFNameVacant(drFF["sf_code"].ToString(), iMonth, iYear);


                if (dsSf.Tables[0].Rows.Count > 1)
                {
                    int i = dsSf.Tables[0].Rows.Count - 1;
                    string sf_name = dsSf.Tables[0].Rows[i].ItemArray.GetValue(0).ToString();

                    string[] str = sf_name.Split('(');
                    int str1 = str.Count();
                    if (str1 >= 2)
                    {

                        sf_name = dsSf.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                        str = sf_name.Split('(');
                        lit_det_doc_name.Text = "&nbsp;" + dsSf.Tables[0].Rows[0]["sf_name"].ToString().Replace(dsSf.Tables[0].Rows[0]["sf_name"].ToString(), "<span style='color:Red'>" + "( " + dsSf.Tables[0].Rows[0]["sf_name"].ToString() + " )" + "</span>");
                        lit_det_doc_name.Text = str[1];
                        lit_det_doc_name.Text = str[0] + lit_det_doc_name.Text.Replace(str[1], "<span style='color:Red'>" + "(" + str[1] + "</span>");


                    }
                    else
                    {

                        lit_det_doc_name.Text = "&nbsp;" + drFF["sf_name"].ToString();
                    }
                }
                else
                {
                    lit_det_doc_name.Text = "&nbsp;" + drFF["sf_name"].ToString();
                }

                lit_det_doc_name.Attributes.Add("href", "javascript:showModalPopUp('" + drFF["sf_code"].ToString() + "','" + drFF["sf_name"].ToString() + "','" + divcode + "','" + "Date Wise(With out Approval)" + "', '" + dtFrmDate + "', '" + dtToDate + "')");
                tc_det_doc_name.HorizontalAlign = HorizontalAlign.Left;
                tc_det_doc_name.BorderStyle = BorderStyle.Solid;
                tc_det_doc_name.Style.Add("font-family", "Calibri");
                tc_det_doc_name.BorderWidth = 1;
                tc_det_doc_name.Width = 200;
                tc_det_doc_name.Controls.Add(lit_det_doc_name);
                tr_det.Cells.Add(tc_det_doc_name);


                TableCell tc_det_State = new TableCell();
                Literal lit_det_State = new Literal();
                lit_det_State.Text = "&nbsp;" + drFF["StateName"].ToString();
                tc_det_State.BorderStyle = BorderStyle.Solid;
                tc_det_State.BorderWidth = 1;
                tc_det_State.Style.Add("font-family", "Calibri");
                tc_det_State.HorizontalAlign = HorizontalAlign.Center;
                tc_det_State.Controls.Add(lit_det_State);
                tc_det_State.Width = 80;
                //tc_det_sf_HQ.Visible = false;
                tr_det.Cells.Add(tc_det_State);



                dsAtten.Tables[0].DefaultView.RowFilter = " sf_code = '" + drFF["sf_code"].ToString() + "' ";
                DataTable dt = dsAtten.Tables[0].DefaultView.ToTable("table1");
                DataSet dsAt1 = new DataSet();
                dsAt1.Merge(dt);

                string strStartTime = "";
                if (dsAt1.Tables[0].Rows.Count > 0)
                {
                    strStartTime = dsAt1.Tables[0].Rows[0]["Start_Time"].ToString();
                }

                TableCell tc_det_Start = new TableCell();
                Literal lit_det_Start = new Literal();
                lit_det_Start.Text = "&nbsp;" + strStartTime.ToString();
                tc_det_Start.BorderStyle = BorderStyle.Solid;
                tc_det_Start.BorderWidth = 1;
                tc_det_Start.Style.Add("font-family", "Calibri");
                tc_det_Start.HorizontalAlign = HorizontalAlign.Center;
                tc_det_Start.Controls.Add(lit_det_Start);
                tc_det_Start.Width = 100;
                //tc_det_sf_HQ.Visible = false;
                tr_det.Cells.Add(tc_det_Start);

                string strEndTime = "";
                if (dsAt1.Tables[0].Rows.Count > 0)
                {
                    strEndTime = dsAt1.Tables[0].Rows[0]["End_Time"].ToString();
                }

                TableCell tc_det_sf_EndTime = new TableCell();
                Literal lit_det_EndTime = new Literal();
                lit_det_EndTime.Text = "&nbsp;" + strEndTime.ToString();
                tc_det_sf_EndTime.BorderStyle = BorderStyle.Solid;
                tc_det_sf_EndTime.BorderWidth = 1;
                tc_det_sf_EndTime.Style.Add("font-family", "Calibri");
                tc_det_sf_EndTime.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_EndTime.Controls.Add(lit_det_EndTime);
                tc_det_sf_EndTime.Width = 100;
                //tc_det_sf_HQ.Visible = false;
                tr_det.Cells.Add(tc_det_sf_EndTime);



                dsFLDts.Tables[0].DefaultView.RowFilter = " sf_code = '" + drFF["sf_code"].ToString() + "' ";
                DataTable dsFL = dsFLDts.Tables[0].DefaultView.ToTable("table1");
                DataSet dsFL1 = new DataSet();
                dsFL1.Merge(dsFL);

                string strFirstCall = "";
                if (dsFL1.Tables[0].Rows.Count > 0)
                {
                    strFirstCall = dsFL1.Tables[0].Rows[0]["First_Call"].ToString();
                }
                string strLastCall = "";
                if (dsFL1.Tables[0].Rows.Count > 0)
                {
                    strLastCall = dsFL1.Tables[0].Rows[dsFL1.Tables[0].Rows.Count - 1]["First_Call"].ToString();
                }

                TableCell tc_det_First = new TableCell();
                Literal lit_det_First = new Literal();
                lit_det_First.Text = "&nbsp;" + strFirstCall.ToString();
                tc_det_First.BorderStyle = BorderStyle.Solid;
                tc_det_First.BorderWidth = 1;
                tc_det_First.Style.Add("font-family", "Calibri");
                tc_det_First.HorizontalAlign = HorizontalAlign.Center;
                tc_det_First.Controls.Add(lit_det_First);
                tc_det_First.Width = 100;
                //tc_det_sf_HQ.Visible = false;
                tr_det.Cells.Add(tc_det_First);


                TableCell tc_det_sf_LastCall = new TableCell();
                Literal lit_det_LastCall = new Literal();
                lit_det_LastCall.Text = "&nbsp;" + strLastCall.ToString();
                tc_det_sf_LastCall.BorderStyle = BorderStyle.Solid;
                tc_det_sf_LastCall.BorderWidth = 1;
                tc_det_sf_LastCall.Style.Add("font-family", "Calibri");
                tc_det_sf_LastCall.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_LastCall.Controls.Add(lit_det_LastCall);
                tc_det_sf_LastCall.Width = 100;
                //tc_det_sf_HQ.Visible = false;
                tr_det.Cells.Add(tc_det_sf_LastCall);

                TableCell tc_det_sf_doj = new TableCell();
                Literal lit_det_sf_doj = new Literal();
                lit_det_sf_doj.Text = "&nbsp;" + drFF["Sf_Joining_Date"].ToString();
                tc_det_sf_doj.BorderStyle = BorderStyle.Solid;
                tc_det_sf_doj.BorderWidth = 1;
                tc_det_sf_doj.Style.Add("font-family", "Calibri");
                tc_det_sf_doj.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_doj.Controls.Add(lit_det_sf_doj);
                tc_det_sf_doj.Width = 100;
                //tc_det_sf_HQ.Visible = false;
                tr_det.Cells.Add(tc_det_sf_doj);

                months = Convert.ToInt16(ViewState["months"].ToString());



                tot_fldwrk = "";
                tot_dr = "";
                tot_doc_met = "";
                tot_doc_calls_seen = "";
                tot_CSH_calls_seen = "";
                tot_Stock_Calls_Seen = "";
                fldwrk_total = 0;
                doctor_total = 0;
                Chemist_total = 0;
                Stock_toatal = 0;
                Stock_calls_Seen_Total = 0;
                Dcr_Leave = 0;
                UnListDoc = 0;
                Dcr_Sub_days = 0;
                doc_met_total = 0;
                UnLstdoc_calls_seen_total = 0;
                doc_calls_seen_total = 0;
                CSH_calls_seen_total = 0;
                dblCoverage = 0.00;
                dblaverage = 0.00;

                // DCR_Sub_Days
                // DCR_TotalSubDaysQuery   
                //dsDoc = dcs.DCR_TotalSubDaysQuery_DateWise_WithOut(drFF["sf_code"].ToString(), divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));

                dsDocDate.Tables[0].DefaultView.RowFilter = " sf_code = '" + drFF["sf_code"].ToString() + "' ";
                dt = dsDocDate.Tables[0].DefaultView.ToTable("table1");
                DataSet ds1 = new DataSet();
                //dsDoc.Clear();
                ds1.Merge(dt);


                if (ds1.Tables[0].Rows.Count > 0)
                {
                    tot_Sub_days = ds1.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                    Dcr_Sub_days = Dcr_Sub_days + Convert.ToInt16(tot_Sub_days);
                }

                TableCell tc_det_sf_dsd = new TableCell();
                Literal lit_det_sf_dsd = new Literal();
                if (Dcr_Sub_days != 0)
                {
                    lit_det_sf_dsd.Text = "&nbsp;" + Dcr_Sub_days.ToString();
                }
                else
                {
                    lit_det_sf_dsd.Text = "";
                }
                tc_det_sf_dsd.Visible = false;
                tc_det_sf_dsd.BorderStyle = BorderStyle.Solid;
                tc_det_sf_dsd.BorderWidth = 1;
                tc_det_sf_dsd.Style.Add("font-family", "Calibri");
                tc_det_sf_dsd.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_dsd.Controls.Add(lit_det_sf_dsd);
                //tc_det_sf_HQ.Visible = false;
                tr_det.Cells.Add(tc_det_sf_dsd);

                // DCR_Sub_Days

                // Field Work

                dsDocDate.Tables[0].DefaultView.RowFilter = " sf_code = '" + drFF["sf_code"].ToString() + "' and FieldWork_Indicator='F' ";
                dt = dsDocDate.Tables[0].DefaultView.ToTable("table1");
                dsDoc.Clear();
                dsDoc.Merge(dt);

                //if (drFF["sf_code"].ToString().Contains("MR"))
                //{
                //    dsDoc = dcs.DCR_TotalFLDWRKQuery_DateWise_WithOut(drFF["sf_code"].ToString(), divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));
                //}
                //else
                //{
                //    dsDoc = dcs.DCR_TotalFLDWRKQuery_MGR_DateWise_WithOut(drFF["sf_code"].ToString(), divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));
                //}

                if (dsDoc.Tables[0].Rows.Count > 0)
                {
                    tot_fldwrk = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                    fldwrk_total = fldwrk_total + Convert.ToInt16(tot_fldwrk);
                }

                TableCell tc_det_sf_FLDWRK = new TableCell();
                Literal lit_det_sf_FLDWRK = new Literal();
                if (fldwrk_total != 0)
                {
                    lit_det_sf_FLDWRK.Text = "&nbsp;" + fldwrk_total.ToString();
                }
                else
                {
                    lit_det_sf_FLDWRK.Text = "";
                }
                tc_det_sf_FLDWRK.BorderStyle = BorderStyle.Solid;
                tc_det_sf_FLDWRK.BorderWidth = 1;
                tc_det_sf_FLDWRK.Style.Add("font-family", "Calibri");
                tc_det_sf_FLDWRK.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_FLDWRK.VerticalAlign = VerticalAlign.Middle;
                tc_det_sf_FLDWRK.Controls.Add(lit_det_sf_FLDWRK);
                tr_det.Cells.Add(tc_det_sf_FLDWRK);

                // Field Work 

                // Leave

                //dsDoc = dcs.DCR_TotalLeaveQuery_DateWise_WithOut(drFF["sf_code"].ToString(), divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));

                dsDocDate.Tables[0].DefaultView.RowFilter = " sf_code = '" + drFF["sf_code"].ToString() + "' and FieldWork_Indicator='L' ";
                dt = dsDocDate.Tables[0].DefaultView.ToTable("table1");
                dsDoc.Clear();
                dsDoc.Merge(dt);

                if (dsDoc.Tables[0].Rows.Count > 0)
                {
                    tot_Dcr_Leave = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                    Dcr_Leave = Convert.ToInt16(tot_Dcr_Leave);
                }

                TableCell tc_det_sf_Leave = new TableCell();
                Literal lit_det_sf_Leave = new Literal();
                if (Dcr_Leave != 0)
                {
                    lit_det_sf_Leave.Text = "&nbsp;" + Dcr_Leave.ToString();
                }
                else
                {
                    lit_det_sf_Leave.Text = "";
                }
                tc_det_sf_Leave.BorderStyle = BorderStyle.Solid;
                tc_det_sf_Leave.Style.Add("font-family", "Calibri");
                tc_det_sf_Leave.BorderWidth = 1;
                tc_det_sf_Leave.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_Leave.Controls.Add(lit_det_sf_Leave);
                //tc_det_sf_HQ.Visible = false;
                tr_det.Cells.Add(tc_det_sf_Leave);

                // Leave

                // Total Doctors
                sCurrentDate = months + "-01-" + iYear;


                //dsDoc = dcs.New_DCR_Visit_TotalDocQuery_DateWise_WithOut(drFF["sf_code"].ToString(), divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));

                dsTotalQuery.Tables[0].DefaultView.RowFilter = " sf_code = '" + drFF["sf_code"].ToString() + "'";
                dt = dsTotalQuery.Tables[0].DefaultView.ToTable("table1");
                dsDoc.Clear();
                dsDoc.Merge(dt);

                if (dsDoc.Tables[0].Rows.Count > 0)
                {
                    tot_dr = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                    doctor_total = doctor_total + Convert.ToInt16(tot_dr);
                }

                // Total Doctors

                ////DRs Calls Seen


                TableCell tc_det_sf_tot_doc = new TableCell();
                Literal lit_det_sf_tot_doc = new Literal();
                //  lit_det_sf_tot_doc.Text = "&nbsp;" + doc_calls_seen_total.ToString();
                if (doctor_total != 0)
                {
                    lit_det_sf_tot_doc.Text = "&nbsp;" + doctor_total.ToString();
                }
                else
                {
                    lit_det_sf_tot_doc.Text = "";
                }
                tc_det_sf_tot_doc.BorderStyle = BorderStyle.Solid;
                tc_det_sf_tot_doc.BorderWidth = 1;
                tc_det_sf_tot_doc.Style.Add("font-family", "Calibri");
                tc_det_sf_tot_doc.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_tot_doc.VerticalAlign = VerticalAlign.Middle;
                tc_det_sf_tot_doc.Controls.Add(lit_det_sf_tot_doc);
                tr_det.Cells.Add(tc_det_sf_tot_doc);

                //DRs Calls Seen                

                // Chemist tot

                //dsDoc = dcs.New_DCR_TotalChemistQuery_DateWise_WithOut(drFF["sf_code"].ToString(), divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));

                dsChemist.Tables[0].DefaultView.RowFilter = " sf_code = '" + drFF["sf_code"].ToString() + "'";
                dt = dsChemist.Tables[0].DefaultView.ToTable("table1");
                dsDoc.Clear();
                dsDoc.Merge(dt);

                if (dsDoc.Tables[0].Rows.Count > 0)
                {
                    Chemist_visit = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                    Chemist_total = Chemist_total + Convert.ToInt16(Chemist_visit);
                }

                // Chemist tot

                //Chemist Seen                

                TableCell tc_det_sf_tot_Chemist = new TableCell();
                Literal lit_det_sf_tot_Chemist = new Literal();
                //lit_det_sf_tot_Chemist.Text = "&nbsp;" + CSH_calls_seen_total.ToString();
                if (Chemist_total != 0)
                {
                    lit_det_sf_tot_Chemist.Text = "&nbsp;" + Chemist_total.ToString();
                }
                else
                {
                    lit_det_sf_tot_Chemist.Text = "";
                }

                tc_det_sf_tot_Chemist.BorderStyle = BorderStyle.Solid;
                tc_det_sf_tot_Chemist.BorderWidth = 1;
                tc_det_sf_tot_Chemist.Style.Add("font-family", "Calibri");
                tc_det_sf_tot_Chemist.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_tot_Chemist.VerticalAlign = VerticalAlign.Middle;
                tc_det_sf_tot_Chemist.Controls.Add(lit_det_sf_tot_Chemist);
                tr_det.Cells.Add(tc_det_sf_tot_Chemist);

                //Chemist Seen


                // Chemist POB               

                TableCell tc_det_sf_Chemist_POB = new TableCell();
                Literal lit_det_sf_tot_POB = new Literal();
                lit_det_sf_tot_POB.Text = "&nbsp;" + 0;
                tc_det_sf_Chemist_POB.BorderStyle = BorderStyle.Solid;
                tc_det_sf_Chemist_POB.BorderWidth = 1;
                tc_det_sf_Chemist_POB.Style.Add("font-family", "Calibri");
                tc_det_sf_Chemist_POB.Visible = false;
                tc_det_sf_Chemist_POB.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_Chemist_POB.VerticalAlign = VerticalAlign.Middle;
                tc_det_sf_Chemist_POB.Controls.Add(lit_det_sf_tot_POB);
                tr_det.Cells.Add(tc_det_sf_Chemist_POB);

                // Chemist POB

                // Stock tot

                //dsDoc = dcs.New_DCR_TotalStockistQuery_DateWise_WithOut(drFF["sf_code"].ToString(), divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));

                dsStock.Tables[0].DefaultView.RowFilter = " sf_code = '" + drFF["sf_code"].ToString() + "'";
                dt = dsStock.Tables[0].DefaultView.ToTable("table1");
                dsDoc.Clear();
                dsDoc.Merge(dt);

                if (dsDoc.Tables[0].Rows.Count > 0)
                {
                    Stock_Visit = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                    Stock_toatal = Stock_toatal + Convert.ToInt16(Stock_Visit);
                }


                // Stock tot

                //Stock Calls Seen  

                TableCell tc_det_sf_tot_Stock = new TableCell();
                Literal lit_det_sf_tot_Stock = new Literal();
                // lit_det_sf_tot_Stock.Text = "&nbsp;" + Stock_calls_Seen_Total.ToString();
                if (Stock_toatal != 0)
                {
                    lit_det_sf_tot_Stock.Text = "&nbsp;" + Stock_toatal.ToString();
                }
                else
                {
                    lit_det_sf_tot_Stock.Text = "";
                }

                tc_det_sf_tot_Stock.BorderStyle = BorderStyle.Solid;
                tc_det_sf_tot_Stock.BorderWidth = 1;
                tc_det_sf_tot_Stock.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_tot_Stock.VerticalAlign = VerticalAlign.Middle;
                tc_det_sf_tot_Stock.Controls.Add(lit_det_sf_tot_Stock);
                tr_det.Cells.Add(tc_det_sf_tot_Stock);

                //Stock Calls Seen


                // Unlist Doc tot

                // dsDoc = dcs.New_DCR_TotalUnlstDocQuery_DateWise_WithOut(drFF["sf_code"].ToString(), divcode, dtFrmDate.ToString("MM/dd/yyyy"), dtToDate.ToString("MM/dd/yyyy"));

                dsUnListDoc.Tables[0].DefaultView.RowFilter = " sf_code = '" + drFF["sf_code"].ToString() + "'";
                dt = dsUnListDoc.Tables[0].DefaultView.ToTable("table1");
                dsDoc.Clear();
                dsDoc.Merge(dt);

                if (dsDoc.Tables[0].Rows.Count > 0)
                {
                    UnlistVisit = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                    UnListDoc = UnListDoc + Convert.ToInt16(UnlistVisit);
                }

                // Unlist Doc tot

                // UnLstDRs Calls Seen              

                TableCell tc_det_sf_UnList_tot_Stock = new TableCell();
                Literal lit_det_sf_UnList_tot_Stock = new Literal();
                //lit_det_sf_UnList_tot_Stock.Text = "&nbsp;" + UnLstdoc_calls_seen_total.ToString();
                if (UnListDoc != 0)
                {
                    lit_det_sf_UnList_tot_Stock.Text = "&nbsp;" + UnListDoc.ToString();
                }
                else
                {
                    lit_det_sf_UnList_tot_Stock.Text = "";
                }
                tc_det_sf_UnList_tot_Stock.BorderStyle = BorderStyle.Solid;
                tc_det_sf_UnList_tot_Stock.Style.Add("font-family", "Calibri");
                tc_det_sf_UnList_tot_Stock.BorderWidth = 1;
                tc_det_sf_UnList_tot_Stock.HorizontalAlign = HorizontalAlign.Center;
                tc_det_sf_UnList_tot_Stock.VerticalAlign = VerticalAlign.Middle;
                tc_det_sf_UnList_tot_Stock.Controls.Add(lit_det_sf_UnList_tot_Stock);
                tr_det.Cells.Add(tc_det_sf_UnList_tot_Stock);

                // UnLstDRs Calls Seen   

                tbl.Rows.Add(tr_det);

            }
        }
    }

    protected void btnPrint_Click(object sender, EventArgs e)
    {
        Session["ctrl"] = pnlContents;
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

    //protected void btnExcel_Click(object sender, EventArgs e)
    //{
    //    string Export = this.Page.Title;
    //    string attachment = "attachment; filename="+Export+".xls";
    //    Response.ClearContent();
    //    Response.AddHeader("content-disposition", attachment);
    //    Response.ContentType = "application/ms-excel";
    //    StringWriter sw = new StringWriter();
    //    HtmlTextWriter htw = new HtmlTextWriter(sw);
    //    HtmlForm frm = new HtmlForm();
    //    pnlContents.Parent.Controls.Add(frm);
    //    frm.Attributes["runat"] = "server";
    //    frm.Controls.Add(pnlContents);
    //    frm.RenderControl(htw);
    //    Response.Write(sw.ToString());
    //    Response.End();
    //}

    protected void btnPDF_Click(object sender, EventArgs e)
    {
        //string strFileName = Title;
        //Response.ContentType = "application/pdf";
        //Response.AddHeader("content-disposition", "attachment;filename=" + strFileName + ".pdf");
        //Response.Cache.SetCacheability(HttpCacheability.NoCache);
        //StringWriter sw = new StringWriter();
        //HtmlTextWriter hw = new HtmlTextWriter(sw);
        //HtmlForm frm = new HtmlForm();
        //pnlContents.Parent.Controls.Add(frm);
        //frm.Attributes["runat"] = "server";
        //frm.Controls.Add(pnlContents);
        //frm.RenderControl(hw);
        //StringReader sr = new StringReader(sw.ToString());
        //Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 10f, 4f);
        //iTextSharp.text.html.simpleparser.HTMLWorker htmlparser = new iTextSharp.text.html.simpleparser.HTMLWorker(pdfDoc);
        //PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
        //pdfDoc.Open();

        //htmlparser.Parse(sr);
        //pdfDoc.Close();
        //Response.Write(pdfDoc);
        //Response.End();


        Response.ContentType = "application/pdf";

        Response.AddHeader("content-disposition", "attachment;filename=Panel.pdf");

        Response.Cache.SetCacheability(HttpCacheability.NoCache);

        StringWriter sw = new StringWriter();

        HtmlTextWriter hw = new HtmlTextWriter(sw);

        pnlContents.RenderControl(hw);

        StringReader sr = new StringReader(sw.ToString());

        Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 100f, 0f);

        HTMLWorker htmlparser = new HTMLWorker(pdfDoc);

        PdfWriter.GetInstance(pdfDoc, Response.OutputStream);

        pdfDoc.Open();

        htmlparser.Parse(sr);

        pdfDoc.Close();

        Response.Write(pdfDoc);

        Response.End();

    }

    protected void btnClose_Click(object sender, EventArgs e)
    {

    }
}