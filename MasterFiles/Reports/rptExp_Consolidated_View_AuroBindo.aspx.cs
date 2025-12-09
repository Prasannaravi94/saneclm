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

public partial class MasterFiles_Reports_rptExp_Consolidated_View : System.Web.UI.Page
{
    #region "Declaration"
    DataSet dsSubDivision = new DataSet();
    string divcode = string.Empty;
    string sfcode = string.Empty;
    int vacflg = 0;

    double DA = 0;
    double Fare = 0;
    double Miscellaneous = 0;
    double HQ = 0;
    double EX = 0;
    double OS = 0;
    double lev = 0;
    double holi = 0;
    double trans = 0;
    double addamt = 0;
    double Applied = 0;
    double AddDet = 0;
    double Confirm = 0;
    double fix1 = 0;
    double fix2 = 0;
    double fix3 = 0;
    double fix4 = 0;
    double fix5 = 0;

    string sf_code = string.Empty;
    string div_code = string.Empty;
    string FMonth = string.Empty;
    string FYear = string.Empty;
    string TMonth = string.Empty;
    string TYear = string.Empty;
    List<int> iLstMonth = new List<int>();
    List<int> iLstYear = new List<int>();
    DataTable dtrowClr = new System.Data.DataTable();

    string strMonth = string.Empty;
    string strYear = string.Empty;
    string strFieldForce = string.Empty;
    //DataTable dtrowClr = new System.Data.DataTable();
    int StrVac = 0;
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {

        strFieldForce = Request.QueryString["sf_name"].ToString();
        strMonth = Request.QueryString["cur_month"].ToString();
        strYear = Request.QueryString["cur_year"].ToString();
        sfcode = Request.QueryString["sf_code"].ToString();
        divcode = Convert.ToString(Session["div_code"]);
        hidmnth.Value = Request.QueryString["cur_month"].ToString();
        hidyr.Value = Request.QueryString["cur_year"].ToString();
        hiddiv.Value = Convert.ToString(Session["div_code"]);
        StrVac = Convert.ToInt16(Request.QueryString["StrVac"].ToString());
       // vacflg = Convert.ToInt16(Request.QueryString["vacflg"].ToString());
        Distance_calculation dv = new Distance_calculation();
        DataTable ds = dv.getFieldForce(divcode, sfcode);

        lblHead.Text = "Expense Consolidated View for the Month of " + getMonthName(Convert.ToInt16(strMonth)) + " - " + strYear.ToString();

        lblFieldForceName.Text = "Field Force Name : " + strFieldForce;
        lblHQ.Text = "HQ : " + ds.Rows[0]["sf_hq"].ToString();
        lblDesig.Text = "Designation : " + ds.Rows[0]["sf_designation_short_name"].ToString();
        if (StrVac == 0)
        {
            dsSubDivision = dv.getFilterRgn_Consolidated(divcode, sfcode, strMonth, strYear);
        }
        else
        {
            dsSubDivision = dv.getFilterRgn_Vacant_Consolidated(divcode, sfcode, strMonth, strYear);
        }
        DataTable dtHQEXOS = dv.getHQEXOS_Cons_View(strMonth, strYear);
        DataTable dtAllFare1 = dv.getAllowFare_View1(strMonth, strYear);
        DataTable dtAllFare2 = dv.getAllowFare_View2(strMonth, strYear);
        DataTable dtAllFare3 = dv.getAllowFare_View3(strMonth, strYear);
        DataTable dtAllFare4 = dv.getAllowFare_View4(strMonth, strYear);
        DataTable dtAllFare5 = dv.getAllowFare_View5(strMonth, strYear);
        DataTable dtAllFare6 = dv.getAllowFare_View6(strMonth, strYear);

        DataTable dtAllFare = dv.getAllowFare_View(strMonth, strYear);
        DataTable dt = dv.getOtherExpDetails1(strMonth, strYear, divcode);
        DataTable dt1 = dv.getFixedClmnName(divcode);
        DataTable dt2 = dv.getmis(strMonth, strYear);
        DataTable dt3 = dv.getApproveamnt(strMonth, strYear);
        DataTable dt4 = dv.getAdmnAdjust(strMonth, strYear);

        DataTable mainTable = dsSubDivision.Tables[0];


        string strRbnValue = string.Empty;
        string strRbnText = string.Empty;


        if (strRbnValue.Contains(","))
        {
            strRbnValue = strRbnValue.Remove(strRbnValue.Length - 1);
            strRbnText = strRbnText.Remove(strRbnText.Length - 1);
        }
        mainTable.Columns.Add("HQ");
        mainTable.Columns.Add("EX");
        mainTable.Columns.Add("OS");
        mainTable.Columns.Add("Holiday");
        mainTable.Columns.Add("Leave");
        mainTable.Columns.Add("transit");
        mainTable.Columns.Add("HQDA");
        mainTable.Columns.Add("EXDA");
        mainTable.Columns.Add("OSDA");
        mainTable.Columns.Add("allowance");
        mainTable.Columns.Add("EXKMS");
        mainTable.Columns.Add("OSKMS");
        mainTable.Columns.Add("HQFare");
        mainTable.Columns.Add("EXFare");
        mainTable.Columns.Add("OSFare");
        mainTable.Columns.Add("fare");
        if (dt1.Rows.Count > 0)
        {
            int a = dt1.Rows.Count - 1;
            for (int i = 0; i < dt1.Rows.Count; i++)
            {
                mainTable.Columns.Add("Fixed_Column"+(i+1));
                //mainTable.Columns.Add("Fixed_Column" + (i + 1));
                //grdExpense.Columns[16 + i].Visible = true;
                //grdExpense.Columns[16 + i].HeaderText = dt1.Rows[i]["Expense_Parameter_Name"].ToString();

            }
        }
        //mainTable.Columns.Add("Fixed_Column1");
        //mainTable.Columns.Add("Fixed_Column2");
        //mainTable.Columns.Add("Fixed_Column3");
        //mainTable.Columns.Add("Fixed_Column4");
        //mainTable.Columns.Add("Fixed_Column5");
        mainTable.Columns.Add("mis_Amt");
        mainTable.Columns.Add("rw_amt");
        mainTable.Columns.Add("tot");
        mainTable.Columns.Add("Status");
        mainTable.Columns.Add("appAmnt");
        mainTable.Columns.Add("mgr_flag");
        mainTable.Columns.Add("confirmAmnt");

        if (mainTable.Rows.Count > 0)
        {

            //            double totClaimedAmnt = 0;
            foreach (DataRow row in mainTable.Rows)
            {

                double totClaimedAmnt = 0;
                double totApprovedAmnt = 0;
                double totConfirmedAmnt = 0;
                String filter = "SF_Code='" + row["SF_Code"].ToString() + "'";
                DataRow[] rows1 = dtAllFare1.Select(filter);
                DataRow[] rows2 = dtAllFare2.Select(filter);
                DataRow[] rows3 = dtAllFare3.Select(filter);
                DataRow[] rows4 = dtAllFare4.Select(filter);
                DataRow[] rows5 = dtAllFare5.Select(filter);
                DataRow[] rows6 = dtAllFare6.Select(filter);
                DataRow[] rows = dtAllFare.Select(filter);
                DataRow[] othRows = dt.Select(filter);
                DataRow[] misRows = dt2.Select(filter);
                DataRow[] appRows = dt3.Select(filter);
                DataRow[] admRows = dt4.Select(filter);
                DataRow[] HQEXOS = dtHQEXOS.Select(filter);
                string st = "<span style='color:red;font-weight:bold'>Not Prepared</span>";
                int status = 0;
                if (HQEXOS.Count() > 0)
                {
                    row["HQ"] = HQEXOS[0]["HQ"];
                    row["EX"] = HQEXOS[0]["EX"];
                    row["OS"] = HQEXOS[0]["OS"];
                    row["EXKMS"] = HQEXOS[0]["EXKMS"];
                    row["OSKMS"] = HQEXOS[0]["OSKMS"];
                    row["Leave"] = HQEXOS[0]["Leave"];
                    row["Holiday"] = HQEXOS[0]["Holiday"];
                    row["transit"] = HQEXOS[0]["transit"];
                }
                if (rows.Count() > 0)
                {

                    row["allowance"] = rows[0]["allw"];
                    row["fare"] = rows[0]["fare"];
                    row["rw_amt"] = rows[0]["rw_amt"];
                    st = rows[0]["Status"].ToString();
                    status = Convert.ToInt32(st);


                    totClaimedAmnt = totClaimedAmnt + Convert.ToDouble(row["allowance"].ToString()) + Convert.ToDouble(row["fare"].ToString())+ Convert.ToDouble(row["rw_amt"].ToString());
                    totConfirmedAmnt = totConfirmedAmnt + Convert.ToDouble(row["allowance"].ToString()) + Convert.ToDouble(row["fare"].ToString()) + Convert.ToDouble(row["rw_amt"].ToString());

                    if (rows[0]["level2_code"].ToString() == "")
                    {
                        totApprovedAmnt = Convert.ToDouble(rows[0]["level1"].ToString() == "" ? "0" : rows[0]["level1"].ToString());
                    }
                    else
                    {
                        totApprovedAmnt = Convert.ToDouble(rows[0]["level2"].ToString() == "" ? "0" : rows[0]["level2"].ToString());

                    }

                }
                if (rows1.Count() > 0)
                {

                    row["HQDA"] = rows1[0]["HQ"];

                }
                if (rows2.Count() > 0)
                {

                    row["EXDA"] = rows2[0]["HQ"];

                }
                if (rows3.Count() > 0)
                {

                    row["OSDA"] = rows3[0]["HQ"];

                }
                if (rows4.Count() > 0)
                {

                    row["HQFare"] = rows4[0]["Fare"];

                }
                if (rows5.Count() > 0)
                {

                    row["EXFare"] = rows5[0]["Fare"];

                }
                if (rows6.Count() > 0)
                {

                    row["OSFare"] = rows6[0]["Fare"];

                }
                row["Status"] = st;
                if (misRows.Count() > 0)
                {
                    row["mis_Amt"] = misRows[0]["mis_Amt"];

                    totClaimedAmnt = totClaimedAmnt + Convert.ToDouble(row["mis_Amt"].ToString());
                    totApprovedAmnt = totApprovedAmnt + Convert.ToDouble(row["mis_Amt"].ToString());
                    totConfirmedAmnt = totConfirmedAmnt + Convert.ToDouble(row["mis_Amt"].ToString());
                }
                for (int i = 0; i < othRows.Count(); i++)
                {
                    //if (dt1.Rows.Count > 0)
                    //{
                    //    for (int j = 0; j < dt1.Rows.Count; j++)
                    //    {
                    //        row["Fixed_Column" + (i + 1)] = othRows[i]["Amt"];
                    //    }
                       
                    //}
                    row["Fixed_Column" + (i + 1)] = othRows[i]["Amt"];

                    totClaimedAmnt = totClaimedAmnt + Convert.ToDouble(othRows[i]["Amt"].ToString());
                    totApprovedAmnt = totApprovedAmnt + Convert.ToDouble(othRows[i]["Amt"].ToString());
                    totConfirmedAmnt = totConfirmedAmnt + Convert.ToDouble(othRows[i]["Amt"].ToString());
                }

                double iAdd = 0;
                double iDet = 0;
                for (int i = 0; i < admRows.Count(); i++)
                {
                    if (admRows[i]["typ"].ToString() == "0")
                    {
                        totConfirmedAmnt = totConfirmedAmnt - Convert.ToDouble(admRows[i]["amt"].ToString());
                        iDet = iDet + Convert.ToDouble(admRows[i]["amt"].ToString());
                    }
                    else if (admRows[i]["typ"].ToString() == "1")
                    {
                        totConfirmedAmnt = totConfirmedAmnt + Convert.ToDouble(admRows[i]["amt"].ToString());
                        iAdd = iAdd + Convert.ToDouble(admRows[i]["amt"].ToString());
                    }
                }

                double Final = iAdd - iDet;
                if (Final == 0)
                {
                    row["appAmnt"] = "";
                }
                else
                {
                    row["appAmnt"] = Final;
                }
                //if (appRows.Count() > 0)
                //{
                if (status == 2)
                {
                    //row["confirmAmnt"] = appRows[0]["grand_total"];
                    row["confirmAmnt"] = totConfirmedAmnt;
                }
                //}
                if (status > 0)
                    row["tot"] = totClaimedAmnt;
                // if (status > 1)
                //row["appAmnt"] = totApprovedAmnt;



            }
            //for (int i = 0; i < dt1.Rows.Count; i++)
            //{
            //    grdExpense.Columns[16 + i].Visible = true;
            //    grdExpense.Columns[16 + i].HeaderText = dt1.Rows[i]["Expense_Parameter_Name"].ToString();

            //}

            if (strRbnText != "")
            {
                DataSet ds1 = new DataSet();

                mainTable.DefaultView.RowFilter = " status in ('" + strRbnText + "') ";

                //break;
            }
            dtrowClr = mainTable.Copy();
            mainTable.Columns.Remove("sf_code");
            mainTable.Columns.Remove("mgr_flag");
            mainTable.Columns.Remove("status");
            //mainTable.Tables[0].Columns.RemoveAt(0);

            grdExpense.Visible = true;
            grdExpense.DataSource = mainTable;
            grdExpense.DataBind();




        }
        else
        {
            grdExpense.DataSource = dsSubDivision;
            grdExpense.DataBind();
            //GrdViewExpense.DataSource = dsSubDivision;
            //GrdViewExpense.DataBind();
        }
    }

    //protected void grdExpense_RowDataBound(object sender, GridViewRowEventArgs e)
    //{


    //    if (e.Row.RowType == DataControlRowType.DataRow)
    //    {
    //        string str = string.Empty;
    //        string con_Fare = string.Empty;
    //        string con_Mis = string.Empty;
    //        Label lblHQ = (Label)e.Row.FindControl("lblHQ");
    //        if (lblHQ.Text != "")
    //        {
    //            HQ += Convert.ToDouble(lblHQ.Text);
    //        }
    //        Label lblEX = (Label)e.Row.FindControl("lblEX");
    //        if (lblEX.Text != "")
    //        {
    //            EX += Convert.ToDouble(lblEX.Text);
    //        }
    //        Label lblOS = (Label)e.Row.FindControl("lblOS");
    //        if (lblOS.Text != "")
    //        {
    //            OS += Convert.ToDouble(lblOS.Text);
    //        }
    //        Label lblLeave = (Label)e.Row.FindControl("lblLeave");
    //        if (lblLeave.Text != "")
    //        {
    //            lev += Convert.ToDouble(lblLeave.Text);
    //        }

    //        Label lblHoliday = (Label)e.Row.FindControl("lblHoliday");
    //        if (lblLeave.Text != "")
    //        {
    //            holi += Convert.ToDouble(lblHoliday.Text);
    //        }

    //        Label lbltransit = (Label)e.Row.FindControl("lbltransit");
    //        if (lbltransit.Text != "")
    //        {
    //            trans += Convert.ToDouble(lbltransit.Text);
    //        }
    //        Label Label13 = (Label)e.Row.FindControl("Label13");
    //        if (Label13.Text != "")
    //        {
    //            fix1 += Convert.ToDouble(Label13.Text);
    //        }
    //        Label Label14 = (Label)e.Row.FindControl("Label14");
    //        if (Label14.Text != "")
    //        {
    //            fix2 += Convert.ToDouble(Label14.Text);
    //        }
    //        Label Label15 = (Label)e.Row.FindControl("Label15");
    //        if (Label15.Text != "")
    //        {
    //            fix3 += Convert.ToDouble(Label15.Text);
    //        }
    //        Label Label16 = (Label)e.Row.FindControl("Label16");
    //        if (Label16.Text != "")
    //        {
    //            fix4 += Convert.ToDouble(Label16.Text);
    //        }
    //        Label Label17 = (Label)e.Row.FindControl("Label17");
    //        if (Label17.Text != "")
    //        {
    //            fix5 += Convert.ToDouble(Label17.Text);
    //        }

    //        Label lblsfAll = (Label)e.Row.FindControl("lblsfAll");
    //        if (lblsfAll.Text != "")
    //        {
    //            DA += Convert.ToDouble(lblsfAll.Text);
    //        }

    //        Label lblFare = (Label)e.Row.FindControl("lblsfFare");
    //        if (lblFare.Text != "")
    //        {
    //            Fare += Convert.ToDouble(lblFare.Text);
    //        }

    //        Label lblmisamt = (Label)e.Row.FindControl("lblmisamt");
    //        if (lblmisamt.Text != "")
    //        {
    //            Miscellaneous += Convert.ToDouble(lblmisamt.Text);
    //        }
    //        Label lblAppliedAmnt = (Label)e.Row.FindControl("lblAppliedAmnt");
    //        if (lblAppliedAmnt.Text != "")
    //        {
    //            Applied += Convert.ToDouble(lblAppliedAmnt.Text);
    //        }

    //        Label lbladdamt = (Label)e.Row.FindControl("lbladdamt");
    //        if (lbladdamt.Text != "")
    //        {
    //            addamt += Convert.ToDouble(lbladdamt.Text);
    //        }

    //        LinkButton lblAddDetAmnt = (LinkButton)e.Row.FindControl("lblAddDetAmnt");

    //        if (lblAddDetAmnt.Text != "")
    //        {
    //            AddDet += Convert.ToDouble(lblAddDetAmnt.Text);
    //        }

    //        Label lblConfirmAmnt = (Label)e.Row.FindControl("lblConfirmAmnt");
    //        if (lblConfirmAmnt.Text != "")
    //        {
    //            Confirm += Convert.ToDouble(lblConfirmAmnt.Text);
    //        }
    //    }

    //    if (e.Row.RowType == DataControlRowType.Footer)
    //    {

    //        Label ftlblHQ = (Label)e.Row.FindControl("ftlblHQ");
    //        if (HQ != 0)
    //        {
    //            ftlblHQ.Text = HQ.ToString();
    //        }

    //        Label ftlblEX = (Label)e.Row.FindControl("ftlblEX");
    //        if (EX != 0)
    //        {
    //            ftlblEX.Text = EX.ToString();
    //        }
    //        Label ftlblOS = (Label)e.Row.FindControl("ftlblOS");
    //        if (OS != 0)
    //        {
    //            ftlblOS.Text = OS.ToString();
    //        }
    //        Label ftlblLeave = (Label)e.Row.FindControl("ftlblLeave");
    //        if (lev != 0)
    //        {
    //            ftlblLeave.Text = lev.ToString();
    //        }
    //        Label ftlblHoli = (Label)e.Row.FindControl("ftlblHoli");
    //        if (holi != 0)
    //        {
    //            ftlblHoli.Text = holi.ToString();
    //        }
    //        Label ftlbltransit = (Label)e.Row.FindControl("ftlbltransit");
    //        if (trans != 0)
    //        {
    //            ftlbltransit.Text = trans.ToString();
    //        }
    //        Label ftlbl3 = (Label)e.Row.FindControl("ftlbl3");
    //        if (fix1 != 0)
    //        {
    //            ftlbl3.Text = fix1.ToString();
    //        }
    //        Label ftlbl4 = (Label)e.Row.FindControl("ftlbl4");
    //        if (fix2 != 0)
    //        {
    //            ftlbl4.Text = fix2.ToString();
    //        }
    //        Label ftlbl5 = (Label)e.Row.FindControl("ftlbl5");
    //        if (fix3 != 0)
    //        {
    //            ftlbl5.Text = fix3.ToString();
    //        }
    //        Label ftlbl6 = (Label)e.Row.FindControl("ftlbl6");
    //        if (fix4 != 0)
    //        {
    //            ftlbl6.Text = fix4.ToString();
    //        }
    //        Label ftlbl7 = (Label)e.Row.FindControl("ftlbl7");
    //        if (fix5 != 0)
    //        {
    //            ftlbl7.Text = fix5.ToString();
    //        }
    //        Label ftlbladdamt = (Label)e.Row.FindControl("ftlbladdamt");
    //        if (addamt != 0)
    //        {
    //            ftlbladdamt.Text = addamt.ToString();
    //        }
    //        Label ftlblAll = (Label)e.Row.FindControl("ftlblAll");
    //        if (DA != 0)
    //        {
    //            ftlblAll.Text = DA.ToString();
    //        }

    //        Label ftlblFare = (Label)e.Row.FindControl("ftlblFare");
    //        if (Fare != 0)
    //        {
    //            ftlblFare.Text = Fare.ToString();
    //        }


    //        Label ftlblmisamt = (Label)e.Row.FindControl("ftlblmisamt");
    //        if (Miscellaneous != 0)
    //        {
    //            ftlblmisamt.Text = Miscellaneous.ToString();
    //        }

    //        Label ftlblAppliedAmt = (Label)e.Row.FindControl("ftlblAppliedAmt");
    //        if (Applied != 0)
    //        {
    //            ftlblAppliedAmt.Text = Applied.ToString();
    //        }

    //        Label ftlblAddDetAmnt = (Label)e.Row.FindControl("ftlblAddDetAmnt");
    //        if (AddDet != 0)
    //        {
    //            ftlblAddDetAmnt.Text = AddDet.ToString();
    //        }

    //        Label ftlblConfirmAmnt = (Label)e.Row.FindControl("ftlblConfirmAmnt");
    //        if (Confirm != 0)
    //        {
    //            ftlblConfirmAmnt.Text = Confirm.ToString();
    //        }
    //    }



    //}

    private string getMonthName(int iMonth)
    {
        string sReturn = string.Empty;

        if (iMonth == 1)
        {
            sReturn = "January";
        }
        else if (iMonth == 2)
        {
            sReturn = "February";
        }
        else if (iMonth == 3)
        {
            sReturn = "March";
        }
        else if (iMonth == 4)
        {
            sReturn = "April";
        }
        else if (iMonth == 5)
        {
            sReturn = "May";
        }
        else if (iMonth == 6)
        {
            sReturn = "June";
        }
        else if (iMonth == 7)
        {
            sReturn = "July";
        }
        else if (iMonth == 8)
        {
            sReturn = "August";
        }
        else if (iMonth == 9)
        {
            sReturn = "September";
        }
        else if (iMonth == 10)
        {
            sReturn = "October";
        }
        else if (iMonth == 11)
        {
            sReturn = "November";
        }
        else if (iMonth == 12)
        {
            sReturn = "December";
        }
        return sReturn;
    }

    //added by gowsi

    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        objtablecell.ColumnSpan = colspan;
        if ((colspan == 0) && bRowspan)
        {
            objtablecell.RowSpan = 2;
        }
        objtablecell.Style.Add("background-color", backcolor);
        objtablecell.Style.Add("color", "white");
        objtablecell.Style.Add("border-color", "black");
        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objgridviewrow.Cells.Add(objtablecell);
    }

    protected void grdExpense_RowCreated(object sender, GridViewRowEventArgs e)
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

            #region Merge cells

            AddMergedCells(objgridviewrow, objtablecell, 0, "Employee Code", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "FieldForce Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Designation", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Head Quater", "#0097AC", true);

            AddMergedCells(objgridviewrow, objtablecell, 0, "Bank Name", "#0097AC", true);

            AddMergedCells(objgridviewrow, objtablecell, 0, "Bank A/C No", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "HQ Visit", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "EX-HQ Vsit", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "OS Visit", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Leave", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Holiday", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Transit", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 4, "DA", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "EX KMS", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "OS KMS", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 4, "Fare", "#0097AC", true);
            Distance_calculation dv1 = new Distance_calculation();
            DataTable dat1 = dv1.getFixedClmnName(divcode);
            if (dat1.Rows.Count > 0)
            {
                int a = dat1.Rows.Count - 1;
                for (int i = 0; i < dat1.Rows.Count; i++)
                {
                    AddMergedCells(objgridviewrow, objtablecell, 0, dat1.Rows[i][1].ToString(), "#0097AC", true);

                    //grdExpense.Columns[16 + i].Visible = true;
                    //grdExpense.Columns[16 + i].HeaderText = dt1.Rows[i]["Expense_Parameter_Name"].ToString();

                }
            }
            AddMergedCells(objgridviewrow, objtablecell, 0, "Miscellaneous", "#0097AC", true);

            AddMergedCells(objgridviewrow, objtablecell, 0, "Additional Expenses", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Applied Amount(By MR)", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Addition & Deduction", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Confirmed Amount(By Admin)", "#0097AC", true);

            int months = 1;
            int cmonth = Convert.ToInt32(Request.QueryString["cur_month"].ToString());
            int cyear = Convert.ToInt32(Request.QueryString["cur_year"].ToString());
            //ViewState["months"] = months1;
            //ViewState["cmonth"] = cmonth1;
            //ViewState["cyear"] = cyear1;
            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            if (months >= 0)
            {

                for (int j = 1; j <= months + 1; j++)
                {
                    //iLstMonth.Add(cmonth);
                    //iLstYear.Add(cyear);
                    //AddMergedCells(objgridviewrow, objtablecell, 0, sf.getMonthName(cmonth.ToString()).Substring(0, 3) + " - " + cyear, "#0097AC", true);

                    TableCell objtablecell2 = new TableCell();
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, "HQ", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, "Ex", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, "OS", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, "Total", "#0097AC", false);

                    // AddMergedCells(objgridviewrow2, objtablecell2, 0, "Missed", "#0097AC", false);
                    // iLstVstmnt.Add(cmonth1);
                    // iLstVstyr.Add(cyear1);

                    cmonth = cmonth + 1;
                    if (cmonth == 13)
                    {
                        cmonth = 1;
                        cyear = cyear + 1;
                    }
                }

            }
            //Lastly add the gridrow object to the gridview object at the 0th position
            //Because, the header row position is 0.
            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);

            objGridView.Controls[0].Controls.AddAt(1, objgridviewrow2);
            #endregion
        }
    }

    protected void grdExpense_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;
            int k = e.Row.Cells.Count - 5;

            int mnth = Convert.ToInt32(Request.QueryString["cur_month"].ToString());
            int Yr = Convert.ToInt32(Request.QueryString["cur_year"].ToString());
            Distance_calculation dv1 = new Distance_calculation();
            DataTable dat1 = dv1.getFixedClmnName(divcode);
            for (int i = 22 + dat1.Rows.Count+3; i < e.Row.Cells.Count; i++)
            {
                //added by preethi
                if (i == 22 + dat1.Rows.Count+3)
                {
                    if (e.Row.Cells[i].Text != "0" && e.Row.Cells[i].Text != "" && e.Row.Cells[i].Text != "&nbsp;")
                    {
                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;

                        hLink.Attributes.Add("class", "btnDrSn");
                        hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sfcode + "',  '" + divcode + "', '" + mnth + "', '" + Yr + "', '" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][0].ToString()) + "')");
                        hLink.ToolTip = "Click here";
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.Font.Underline = true;
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                }
                else if (e.Row.Cells[i].Text == "0")
                {
                    if (e.Row.Cells[i].Text == "0")
                    {
                        e.Row.Cells[i].Text = "-";
                        e.Row.Cells[i].Attributes.Add("style", "color:black;font-weight:normal;");
                    }
                }
                e.Row.Cells[i].Attributes.Add("align", "center");
                try
                {
                    int j = Convert.ToInt32(e.Row.Cells[0].Text) - 1;
                    e.Row.Attributes.Add("style", "background-color:" + "#" + Convert.ToString(dtrowClr.Rows[j][7].ToString()));
                }
                catch
                {
                    e.Row.Attributes.Add("style", "background-color:" + "#FFFFFF");
                }
                e.Row.Cells[1].Wrap = false;
                e.Row.Cells[2].Wrap = false;
                e.Row.Cells[3].Wrap = false;
                e.Row.Cells[4].Wrap = false;
                e.Row.Cells[5].Wrap = false;
                e.Row.Cells[6].Wrap = false;
                e.Row.Cells[7].Wrap = false;
                e.Row.Cells[8].Wrap = false;
                e.Row.Cells[9].Wrap = false;
                e.Row.Cells[10].Wrap = false;
                e.Row.Cells[11].Wrap = false;
                e.Row.Cells[12].Wrap = false;
                e.Row.Cells[13].Wrap = false;
                //added by preethi
                // HyperLink hLink = new HyperLink();
                // hLink.Text = e.Row.Cells[i].Text;
                //string sSf_code = dtrowClr.Rows[iInx][1].ToString();
                //string sSf_name = dtrowClr.Rows[iInx][2].ToString();
                // //int cMnth = iLstMonth[j];
                // //int cYr = iLstYear[j];
                // //if (cMnth == 12)
                // //{
                // //    sCurrentDate = "01-01-" + (cYr + 1).ToString();
                // //}
                // //else
                // //{
                // //    sCurrentDate = (cMnth + 1).ToString() + "-01-" + cYr.ToString();
                // //}
                //// hLink.Attributes.Add("href", "javascript:showModalPopUp('" + sSf_code + "', '" + sSf_name + "', '" + cYr + "', '" + cMnth + "','" + sCurrentDate + "')");
                // //hLink.NavigateUrl = "#";
                // //hLink.ToolTip = "Click here";
                // hLink.ForeColor = System.Drawing.Color.Blue;
                // e.Row.Cells[i].Controls.Add(hLink);

                //int k = Convert.ToInt32(e.Row.Cells[0].Text) - 1;
                //e.Row.Attributes.Add("style", "background-color:" + "#" + Convert.ToString(dtrowClr.Rows[k][6].ToString()));
                //j++;


            }
        }
    }

}