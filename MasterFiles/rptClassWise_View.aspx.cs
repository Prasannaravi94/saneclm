using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.IO;
using System.Data;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using System.Text;
using Bus_EReport;
using System.Net;
using DBase_EReport;

using System.Data.SqlClient;
using System.IO;
using System.Data.Sql;
using ClosedXML;

public partial class MasterFiles_rptClassWise_View : System.Web.UI.Page
{
    string sfCode = string.Empty;
    string sfname = string.Empty;
    string divcode = string.Empty;
    decimal iTotLstCount1 = 0;
    decimal iTotLstCount2 = 0;
    int iMonth = -1;
    int iYear = -1;
    DataSet dsDoctor = null;
    string sMode = string.Empty;
    string FMonth = string.Empty;
    string FYear = string.Empty;
    string TMonth = string.Empty;
    string TYear = string.Empty;
    string Prod = string.Empty;
    string Prod_Name = string.Empty;
    string sReturn = string.Empty;
    string sDay = string.Empty;
    string sCnt = string.Empty;
    string vMode = string.Empty;
    DataSet dsSalesForce = new DataSet();
    DataSet dsmgrsf = new DataSet();
    DataSet dsDoc = null;
    int fldwrk_total = 0;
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
    string tot_doc_calls_seen = string.Empty;
    string tot_doc_Unlstcalls_seen = string.Empty;
    string tot_CSH_calls_seen = string.Empty;
    string Monthsub = string.Empty;
    string strSf_Code = string.Empty;
    string MultiSf_Code = string.Empty;
    DataSet dsprd = new DataSet();
    string MultiProd_Code = string.Empty;
    string Multi_Prod = string.Empty;

    string strQry = string.Empty;
    DataSet dsDes = new DataSet();
    DB_EReporting db_ER = new DB_EReporting();
    DataTable dt = new DataTable();
    string basedOn = string.Empty;
    //string Vacant = string.Empty;
    double GTcount=0 ;
    string GTcount_total = string.Empty;

    DataTable dtrowClr = new DataTable();
    DB_EReporting db = new DB_EReporting();
    string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
    string sProc_Name = "";
    string tot = string.Empty;
    Double total;
    Double Valuee;
    int Qty;


    string sCurrentDate = string.Empty;
    string[] sfnameSplit;

    protected void Page_Load(object sender, EventArgs e)
    {
        divcode = Session["div_code"].ToString();
        sfCode = Request.QueryString["sf_code"].ToString();
        FMonth = Request.QueryString["fmonth"].ToString();
        FYear = Request.QueryString["fyear"].ToString();
        TMonth = Request.QueryString["tmonth"].ToString();
        TYear = Request.QueryString["tyear"].ToString();
        sfname = Request.QueryString["sf_name"].ToString();
        sfnameSplit = sfname.Split('-');
        lblRegionName.Text = sfnameSplit[0];
        lblDesg.Text = sfnameSplit[1];
        lblHQ.Text = sfnameSplit[2];


        DataSet dsAdmin = null;

        strQry = "select Convert(varchar,Sf_Joining_Date,103) DOJ,Employee_Id from Mas_Salesforce where Sf_Code='" + sfCode + "' and Division_Code like '%" + divcode + "%'";
        dsAdmin = db_ER.Exec_DataSet(strQry);
        lblEmp.Text = dsAdmin.Tables[0].Rows[0].ItemArray[1].ToString();
        lblDOJ.Text = dsAdmin.Tables[0].Rows[0].ItemArray[0].ToString();
        System.Globalization.DateTimeFormatInfo mfi = new System.Globalization.DateTimeFormatInfo();
        string strFMonthName = mfi.GetMonthName(Convert.ToInt16(FMonth)).ToString().Substring(0, 3);
        string strTMonthName = mfi.GetMonthName(Convert.ToInt16(TMonth)).ToString().Substring(0, 3);

        lblHead.Text = "Doctor Class Wise View from " + strFMonthName + " " + FYear + " " + "To" + " " + strTMonthName + " " + TYear;

        FillReport();
    }


    #region GrdFixation
    private void FillReport()
    {
        int months = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
        int cmonth = Convert.ToInt32(FMonth);
        int cyear = Convert.ToInt32(FYear);

        int iMn = 0, iYr = 0;
        DataTable dtMnYr = new DataTable();
        dtMnYr.Columns.Add("INX", typeof(int)).AutoIncrement = true;
        dtMnYr.Columns["INX"].AutoIncrementSeed = 1;
        dtMnYr.Columns["INX"].AutoIncrementStep = 1;
        dtMnYr.Columns.Add("MNTH", typeof(int));
        dtMnYr.Columns.Add("YR", typeof(int));
        //
        while (months >= 0)
        {
            if (cmonth == 13)
            {
                cmonth = 01; iMn = cmonth; cyear = cyear + 1; iYr = cyear;
            }
            else
            {
                iMn = cmonth; iYr = cyear;
            }
            dtMnYr.Rows.Add(null, iMn, iYr);
            months--; cmonth++;
        }
        //
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();

        SqlConnection con = new SqlConnection(strConn);
        DataSet dsts = new DataSet();

        //sProc_Name = "sp_DocClassWiseView";
        sProc_Name = "sp_DocClassWiseView_master";

        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(divcode));
        cmd.Parameters.AddWithValue("@sf_code", sfCode);
        cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);

        cmd.CommandTimeout = 600;
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        da.Fill(dsts);

        dsts.Tables[0].Columns.Remove("Sf_code");
        //dsts.Tables[0].Columns.Remove("Trans_sl_No");
        dsts.Tables[0].Columns.Remove("ListedDrCode");
        dsts.Tables[0].Columns.Remove("Sf_Code1");
        //dsts.Tables[0].Columns.Remove("Trans_sl_No1");
        dsts.Tables[0].Columns.Remove("ListedDr_Code");

        dtrowClr = dsts.Tables[0].Copy();
        //dsts.Tables[0].Columns.Add("Tot1");
        dsts.Tables[0].Rows.Add();
        GrdFixation.DataSource = dsts;
        GrdFixation.DataBind();
    }


    protected void GrdFixation_RowCreated(object sender, GridViewRowEventArgs e)
    {
        SalesForce sf = new SalesForce();
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Creating a gridview object            
            GridView objGridView = (GridView)sender;

            //Creating a gridview row object
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);

            //Creating a table cell object
            TableCell objtablecell = new TableCell();
            HyperLink hlink = new HyperLink();

            #region Merge cells

            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "Sl No", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "Listed dr Name", "#0097AC", true);
            //AddMergedCells(objgridviewrow, objtablecell, 2, 1, "Created Date", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "Speciality Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "Category Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "Class Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "Territory Name", "#0097AC", true);

            FMonth = Request.QueryString["FMonth"].ToString();
            FYear = Request.QueryString["FYear"].ToString();
            TMonth = Request.QueryString["TMonth"].ToString();
            TYear = Request.QueryString["TYear"].ToString();


            int months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
            int cmonth1 = Convert.ToInt32(FMonth);
            int cyear1 = Convert.ToInt32(FYear);
            //AddMergedCells(objgridviewrow, objtablecell, 0, months1 + 1, "Visit Date", "#0097AC", true);

            ViewState["months"] = months1;
            ViewState["cmonth"] = cmonth1;
            ViewState["cyear"] = cyear1;
            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            GridViewRow objgridviewrow3 = new GridViewRow(3, 0, DataControlRowType.Header, DataControlRowState.Insert);
            SecSale ss = new SecSale();
            TableCell objtablecell2 = new TableCell();
            TableCell objtablecell3 = new TableCell();
            if (months1 >= 0)
            {
                for (int j = 1; j <= months1 + 1; j++)
                {
                    AddMergedCells(objgridviewrow, objtablecell, 1, 2, sf.getMonthName(cmonth1.ToString()).Substring(0, 3) + " - " + cyear1, "#0097AC", true);

                    cmonth1 = cmonth1 + 1;
                    if (cmonth1 == 13)
                    {
                        cmonth1 = 1;
                        cyear1 = cyear1 + 1;
                    }
                    AddMergedCells(objgridviewrow3, objtablecell3, 0, 0, "Business Amount", "#0097AC", false);
                    AddMergedCells(objgridviewrow3, objtablecell3, 0, 0, "Class Name", "#0097AC", false);
                }
            }

            AddMergedCells(objgridviewrow, objtablecell, 2, 2, "Total Amount", "#0097AC", true);
            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);
            objGridView.Controls[0].Controls.AddAt(1, objgridviewrow3);
            #endregion
        }
    }



    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int rowSpan, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        objtablecell.ColumnSpan = colspan;
        objtablecell.RowSpan = rowSpan;
        objtablecell.Font.Size = 10;
        objtablecell.Style.Add("background-color", backcolor);
        objtablecell.Style.Add("color", "white");
        objtablecell.Style.Add("border-color", "black");
        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objtablecell.VerticalAlign = VerticalAlign.Middle;
        objtablecell.Wrap = false;
        objgridviewrow.Cells.Add(objtablecell);
    }



    protected void GrdFixation_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;
            int k = e.Row.Cells.Count - 5;
            int qty = 0;

            e.Row.Cells[0].Text = (indx + 1).ToString();

            #region Calculations
            int months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth);
            #endregion
            string a1 = e.Row.Cells[1].Text;
            string z = "-";
            for (int i1 = 0; i1 < e.Row.Cells.Count - 1; i1++)
            {
                e.Row.Cells[i1].Style.Add("font-size", "10pt");
                if (i1 >= 6)
                {
                    if (e.Row.Cells[i1].Text == "0")
                    {
                        e.Row.Cells[i1].Text = z;
                    }
                    e.Row.Cells[i1].Attributes.Add("align", "center");
                    e.Row.Cells[i1].Style.Add("background-color", "White");
                    e.Row.Cells[i1].Style.Add("color", "black");
                    e.Row.Cells[i1].Style.Add("border-color", "black");
                    e.Row.Cells[i1].Attributes.Add("style", "font-weight:bold;");

                }

            }

            for (int l1 = 1; l1 < 2; l1++)
            {
                if (e.Row.RowIndex == dtrowClr.Rows.Count)
                {

                    e.Row.Cells[l1].Text = "Grand Total";
                    e.Row.Cells[l1].Attributes.Add("style", "color:red;font-weight:Bold;");

                }
                l1++;
            }
            for (int i2 = e.Row.Cells.Count - 1; i2 < e.Row.Cells.Count; i2++)
            {
                e.Row.Cells[i2].Style.Add("font-size", "10pt");
                e.Row.Cells[i2].Attributes.Add("align", "center");
                e.Row.Cells[i2].Style.Add("background-color", "White");
                e.Row.Cells[i2].Style.Add("color", "#ff0000");
                //e.Row.Cells[i2].Style.Add("border-color", "ff0000");
                e.Row.Cells[i2].Style.Add("font-weight", "bold");
            }
            int a = 6;
            months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
            int cmonth1 = Convert.ToInt32(FMonth);
            int cyear1 = Convert.ToInt32(FYear);

            for (int l = 6; l < e.Row.Cells.Count - 2; l++)
            {
                if (l % 2 == 0)
                {
                    if (e.Row.RowIndex == dtrowClr.Rows.Count)
                    {
                        e.Row.Cells[l].Text = dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString();
                        //e.Row.Cells[l + 1].Text = dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1].ToString();
                        e.Row.Cells[l].Attributes.Add("style", "color:red;font-weight:Bold;");
                        //e.Row.Cells[l + 1].Attributes.Add("style", "color:red;font-weight:normal;");
                        GTcount += Convert.ToDouble(dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString());
                        //GTcount_total += GTcount;
                    }

                    double appl = (e.Row.Cells[l].Text == "") || (e.Row.Cells[l].Text == "&nbsp;") || (e.Row.Cells[l].Text == "-") ? 0 : Convert.ToDouble(e.Row.Cells[l].Text);
                    // int appr = (e.Row.Cells[l + 1].Text == "") || (e.Row.Cells[l + 1].Text == "&nbsp;") || (e.Row.Cells[l + 1].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[l + 1].Text);

                    double pApplT = (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString());
                    // int pApprT = (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1].ToString() == "") ? 0 : Convert.ToInt32(dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1].ToString());

                    dtrowClr.Rows[dtrowClr.Rows.Count - 1][l] = (pApplT + appl).ToString();
                    //dtrowClr.Rows[dtrowClr.Rows.Count - 1][l] = (pApplT + appl).ToString();
                    // dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1] = (pApprT + appr).ToString();
                    //applied = applied + appl;
                    //approved = approved + appr;

                    // l++;

                    //j++;

                }
                else
                {

                }

            }
            //for (int m =18; m <=18; m++)
            {
                if (e.Row.RowIndex == dtrowClr.Rows.Count)
                {

                    //e.Row.Cells[m].Text = "Total";
                    e.Row.Cells[e.Row.Cells.Count-1].Text = GTcount.ToString();
                    e.Row.Cells[e.Row.Cells.Count-1].Attributes.Add("style", "color:red;font-weight:Bold;");
                    //GTcount = string.Empty;

                }
                //double appl = (e.Row.Cells[m].Text == "") || (e.Row.Cells[m].Text == "&nbsp;") || (e.Row.Cells[m].Text == "-") ? 0 : Convert.ToDouble(e.Row.Cells[m].Text);
                // int appr = (e.Row.Cells[l + 1].Text == "") || (e.Row.Cells[l + 1].Text == "&nbsp;") || (e.Row.Cells[l + 1].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[l + 1].Text);

                //double pApplT = (dtrowClr.Rows[dtrowClr.Rows.Count ][m] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count][m].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[dtrowClr.Rows.Count][m].ToString());
                // int pApprT = (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1].ToString() == "") ? 0 : Convert.ToInt32(dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1].ToString());

                //dtrowClr.Rows[dtrowClr.Rows.Count][m] = (pApplT  ).ToString();


                //m++;
            }



        }
        e.Row.Cells[0].Attributes.Add("align", "center");
        //e.Row.Cells[2].Attributes.Add("align", "center");
        //e.Row.Cells[3].Attributes.Add("align", "center");


    }
    #endregion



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

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        string attachment = "attachment; filename=" + lblHead.Text + ".xls";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        Response.ContentType = "application/ms-excel";
        StringWriter sw = new StringWriter();
        HtmlTextWriter htw = new HtmlTextWriter(sw);
        HtmlForm frm = new HtmlForm();
        form1.Parent.Controls.Add(frm);
        frm.Attributes["runat"] = "server";
        frm.Controls.Add(pnlContents);
        frm.RenderControl(htw);
        Response.Write(sw.ToString());
        Response.End();
    }

    protected void btnClose_Click(object sender, EventArgs e)
    {

    }


    //protected void GrdFixation_RowDataBound(object sender, GridViewRowEventArgs e)
    //{

    //    if (e.Row.RowType == DataControlRowType.DataRow)
    //    {
    //        int indx = e.Row.RowIndex;
    //        int k = e.Row.Cells.Count - 5;
    //        bool Check = true;
    //        //
    //        #region Calculations

    //        for (int l = 6, j = 0; l < e.Row.Cells.Count; l++)
    //        {


    //            if (e.Row.Cells[l].Text != "0")
    //            {
    //                HyperLink hLink = new HyperLink();
    //                hLink.Text = e.Row.Cells[l].Text;

    //                tot = hLink.Text;
    //                //if (tot != "-" && tot != "&nbsp;")
    //                if (tot == "^[0-9]*$")
    //                {
    //                    //total += Convert.ToDouble(tot);

    //                    //if (Check == true)
    //                    //{
    //                    //    Qty += Convert.ToInt32(Math.Round(double.Parse(e.Row.Cells[l].Text), 0).ToString());



    //                    //    Check = false;
    //                    //}
    //                    //else
    //                    {
    //                        Valuee += Convert.ToDouble(Math.Round(double.Parse(e.Row.Cells[l].Text), 0).ToString());
    //                        Check = true;
    //                    }
    //                }
    //            }
    //            if (e.Row.Cells[l].Text == "0")
    //            {

    //                e.Row.Cells[l].Text = "";
    //            }


    //            j++;
    //        }

    //        for (int l = 3, j = 0; l < e.Row.Cells.Count; l++)
    //        {


    //            if (e.Row.Cells[l].Text != "0")
    //            {


    //            }


    //            j++;
    //        }

    //        for (int i = 3, j = 0; i < e.Row.Cells.Count; i++)
    //        {


    //            e.Row.Cells[i].Attributes.Add("align", "Right");
    //        }
    //        try
    //        {
    //            int j = Convert.ToInt32(e.Row.Cells[0].Text) - 1;
    //            //  e.Row.Attributes.Add("style", "background-color:" + "#" + Convert.ToString(dtrowClr.Rows[j][5].ToString()));
    //        }
    //        catch
    //        {
    //            e.Row.Attributes.Add("style", "background-color:" + "#FFFFFF");
    //        }

    //        #endregion
    //        //
    //        if (dtrowClr.Rows[indx][0].ToString() == "Grand Total")
    //        {
    //            e.Row.Attributes.Add("style", "background-color:LightBlue;font-bold:true; font-size:14px; Color:Red; border-color:Black");
    //            e.Row.Cells[0].Text = "";
    //            for (int l = 3, j = 0; l < e.Row.Cells.Count; l++)
    //            {
    //                //e.Row.Cells[l].Text = "";

    //                l += 1;
    //            }

    //        }


    //        //TableCell tblRow_Count = new TableCell();
    //        //tblRow_Count.Text = Qty.ToString();

    //        //if (tblRow_Count.Text == "0")
    //        //{
    //        //    tblRow_Count.Text = "";
    //        //}
    //        //e.Row.Cells.Add(tblRow_Count);
    //        //tblRow_Count.Attributes.Add("align", "Right");

    //        TableCell tblRow_Count2 = new TableCell();
    //        tblRow_Count2.Text = Valuee.ToString();

    //        if (tblRow_Count2.Text == "0")
    //        {
    //            tblRow_Count2.Text = "";
    //        }
    //        e.Row.Cells.Add(tblRow_Count2);
    //        tblRow_Count2.Attributes.Add("align", "Right");
    //        total = 0;
    //        Qty = 0;
    //        Valuee = 0;



    //    }

    //}

}