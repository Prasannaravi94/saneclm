#region Assembly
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
using iTextSharp.text.xml.simpleparser;
using iTextSharp.text.xml;
using iTextSharp.text.io;
using Bus_EReport;
using DBase_EReport;
using System.Net;
using System.Data;
using System.Data.SqlClient;
#endregion


public partial class MasterFiles_AnalysisReports_rpt_LP_count : System.Web.UI.Page
{
    #region Variables
    string sMode = string.Empty;
    string sf_code = string.Empty;
    string FMonth = string.Empty;
    string FYear = string.Empty;

    string div_code = string.Empty;
    string sReturn = string.Empty;
    string sDay = string.Empty;
    string sCnt = string.Empty;
    string vMode = string.Empty;
    string strmode = string.Empty;
    string strFieledForceName = string.Empty;
    string sCurrentDate = string.Empty;
    DataSet dsFF = new DataSet();
    DataSet dsdoc = new DataSet();
    DataTable dtrowClr = new System.Data.DataTable();
    DataTable dtrowdt = new System.Data.DataTable();
    SalesForce dcrdoc = new SalesForce();
    DataSet dsDoctor = new DataSet();
    string sHeading; int sReportType;
    string strCase = string.Empty;
    List<int> iLstVstmnt = new List<int>();
    List<int> iLstVstyr = new List<int>();
    List<DataTable> result = new List<System.Data.DataTable>();
    List<string> Spe1 = new List<string>();
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        sf_code = Request.QueryString["sf_code"].ToString();
        FYear = Request.QueryString["Frm_year"].ToString();
        FMonth = Request.QueryString["Frm_Month"].ToString();


        strFieledForceName = Request.QueryString["sf_name"].ToString();

        SalesForce sf = new SalesForce();
        string strFrmMonth = sf.getMonthName(FMonth.Trim());

        lblHead.Text = "LISTED DOCTOR COUNT REPORT FOR THE MONTH OF  " + strFrmMonth + " " + FYear;
        LblForceName.Text = "Field Force Name : " + strFieledForceName;
        FillReport();
        FillReport2();
    }

    private void FillReport()
    {
        //int months =  Convert.ToInt32(FYear) * 12  - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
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
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        string sProc_Name = "";
        if (div_code == "69")
        {
            sProc_Name = "sp_lp_counts_test";
        }
        else
        {
            sProc_Name = "sp_lp_counts"; //Listeddr_Period_Vst_Rxvalue
        }
        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@div_code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@Msf_code", sf_code);
        cmd.Parameters.AddWithValue("@Month", cmonth);
        cmd.Parameters.AddWithValue("@Year", cyear);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        dsts.Tables[0].Rows.Add();
        dtrowClr = dsts.Tables[0].Copy();
        // dtrowdt = dsts.Tables[1].Copy();

        // result = dsts.Tables[1].AsEnumerable()
        //.GroupBy(row => row.Field<string>("VST"))
        //.Select(g => g.CopyToDataTable()).ToList();

        //dsts.Tables[0].Columns.RemoveAt(0);
        ///dsts.Tables[0].Columns.RemoveAt(2);
        ///dsts.Tables[0].Columns.RemoveAt(1);
        // dsts.Tables[0].Columns.RemoveAt(0);

        //dsts.Tables[0].Columns.RemoveAt(3);
        //dsts.Tables[0].Columns.RemoveAt(4);
        //dsts.Tables[0].Columns.RemoveAt(5);
        //dsts.Tables[0].Columns.RemoveAt(6);
        //dsts.Tables[0].Columns.RemoveAt(1);

        DataTable dt = dsts.Tables[0];
        //dt.Columns.Add(new DataColumn("sl_no", typeof(string)));
        //DataRow dr = dt.NewRow();
        //dr["sl_no"] = "Total";
        //dt.Rows.Add(dr);
        //dsts.Tables.Add(dt);
        dsts.Tables[0].Columns.Add("Tot1");
        GrdFixation.DataSource = dsts;
        GrdFixation.DataBind();

        if (dsts.Tables[0].Rows.Count > 0)
        {
            //tbl.Rows.Clear();
            TableRow tr_header = new TableRow();
            TableCell tc_DR_Des1 = new TableCell();
            tc_DR_Des1.BorderStyle = BorderStyle.Solid;
            tc_DR_Des1.BorderWidth = 1;
            tc_DR_Des1.Width = 80;
            tc_DR_Des1.RowSpan = 1;
            Literal lit_DR_Des1 = new Literal();
            lit_DR_Des1.Text = "<center>Total</center>";
            tc_DR_Des1.BorderColor = System.Drawing.Color.FromName("#DCE2E8");
            tc_DR_Des1.Attributes.Add("Class", "rptCellBorder");
            tc_DR_Des1.Controls.Add(lit_DR_Des1);
            tr_header.Cells.Add(tc_DR_Des1);
            //tbl.Rows.Add(tr_header);
        }




        //DataTable dt = dsts.Tables[0];
        //int sum = 0;
        //foreach (DataRow dr in dt.Rows)
        //{
        //    foreach (DataColumn dc in dt.Columns)
        //    {
        //        sum += (int)dr[dc];
        //    }
        //} 
        //int total = 0;
        //GrdFixation.FooterRow.Cells[0].Text = "Total";
        //GrdFixation.FooterRow.Cells[1].Font.Bold = true;
        //GrdFixation.FooterRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;
        //for (int k = 1; k < dt.Columns.Count - 1; k++)
        //{
        //    //total = dsts.Tables[0].AsEnumerable().Sum(row => row.Field<Int32>(dsts.Tables[0].Columns[k].ToString()));
        //    //GrdFixation.Columns[0].FooterText = dsts.Tables[0].AsEnumerable().Select(x => x.Field<double>("sl_no")).Sum().ToString();
        //    //total = dt.AsEnumerable().Sum(row => row.Field<Int32>(dt.Columns[k].ToString()));  
        //    GrdFixation.FooterRow.Cells[k].Text = total.ToString();
        //    GrdFixation.FooterRow.Cells[k].Font.Bold = true;
        //    GrdFixation.FooterRow.BackColor = System.Drawing.Color.Beige;
        //}  

    }

    private void FillReport2()
    {
        //int months =  Convert.ToInt32(FYear) * 12  - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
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
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        string sProc_Name = "";
        if (div_code == "69")
        {
            sProc_Name = "sp_lp_count2_test";
        }
        else
        {
            sProc_Name = "sp_lp_count2"; //Listeddr_Period_Vst_Rxvalue
        }
        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@div_code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@Msf_code", sf_code);
        cmd.Parameters.AddWithValue("@Month", cmonth);
        cmd.Parameters.AddWithValue("@Year", cyear);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        if (dsts.Tables[0].Rows.Count > 0)
        {
            dsts.Tables[0].Rows.Add();
        }
        dtrowClr = dsts.Tables[0].Copy();
        // dtrowdt = dsts.Tables[1].Copy();

        // result = dsts.Tables[1].AsEnumerable()
        //.GroupBy(row => row.Field<string>("VST"))
        //.Select(g => g.CopyToDataTable()).ToList();

        //dsts.Tables[0].Columns.RemoveAt(0);
        ///dsts.Tables[0].Columns.RemoveAt(3);
        ///dsts.Tables[0].Columns.RemoveAt(1);
        // dsts.Tables[0].Columns.RemoveAt(0);

        //if (sf_code != "admin" || sf_code.Contains("MR"))
        //{


        //dsts.Tables[0].Columns.RemoveAt(14);
        //dsts.Tables[0].Columns.RemoveAt(15);
        //dsts.Tables[0].Columns.RemoveAt(16);
        //dsts.Tables[0].Columns.RemoveAt(17);
        //dsts.Tables[0].Columns.RemoveAt(18);
        //dsts.Tables[0].Columns.RemoveAt(19);
        //dsts.Tables[0].Columns.RemoveAt(20);
        //dsts.Tables[0].Columns.RemoveAt(13);
        //dsts.Tables[0].Columns.RemoveAt(12);
        //dsts.Tables[0].Columns.RemoveAt(11);
        //dsts.Tables[0].Columns.RemoveAt(10);
        //dsts.Tables[0].Columns.RemoveAt(9);
        //dsts.Tables[0].Columns.RemoveAt(8);    }
        // dsts.Tables[0].Columns.RemoveAt(23);
        DataTable dt = dsts.Tables[0];

        dsts.Tables[0].Columns.Add("Tot1");
        GridView1.DataSource = dsts;
        GridView1.DataBind();
    }

    private void fillsf()
    {
        //total = 0;
        //if (dsts.Tables[0].Rows.Count > 0)
        {
        }
    }

    protected void GrdFixation_RowCreated(object sender, GridViewRowEventArgs e)
    {


        if (e.Row.RowType == DataControlRowType.Header)
        {
            //
            #region Object
            //Creating a gridview object            
            GridView objGridView = (GridView)sender;

            //Creating a gridview row object
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
            //Creating a table cell object
            TableCell objtablecell = new TableCell();

            #endregion
            //
            #region Merge cells

            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Sl_no", "#0097AC", true, true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Category", "#0097AC", true, true);
            //AddMergedCells(objgridviewrow, objtablecell, 0, 0, "S.No", "#5E5D8E", true, true);
            SalesForce dr = new SalesForce();
            if (sf_code == "admin" || sf_code.Contains("MGR"))
            {
                DataSet dsfixclmn = dr.getCat_Name_ad444(div_code);
                for (int k = 0; k < dsfixclmn.Tables[0].Rows.Count; k++)
                {
                    AddMergedCells(objgridviewrow, objtablecell, 0, 0, dsfixclmn.Tables[0].Rows[k]["Doc_Special_SName"].ToString(), "#0097AC", true, true);
                }
            }
            else
            {
                DataSet dsfixclmn = dr.getCat_Name_ad444(div_code);
                for (int k = 0; k < dsfixclmn.Tables[0].Rows.Count; k++)
                {
                    AddMergedCells(objgridviewrow, objtablecell, 0, 0, dsfixclmn.Tables[0].Rows[k]["Doc_Special_SName"].ToString(), "#0097AC", true, true);
                }
            }

            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Total", "#0097AC", true, true);



            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);

            //
            #endregion
            //
        }


    }

    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int rowSpan, int colspan, string celltext, string backcolor, bool bRowspan, bool wra)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        objtablecell.ColumnSpan = colspan;
        objtablecell.RowSpan = rowSpan;
        objtablecell.RowSpan = rowSpan;
        objtablecell.Style.Add("background-color", backcolor);
        objtablecell.Style.Add("color", "white");
        objtablecell.Wrap = wra;
        objtablecell.Style.Add("border-color", "black");
        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objgridviewrow.Cells.Add(objtablecell);
    }



    int sfirst = 0;
    protected void GridView2_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;
            int k = e.Row.Cells.Count - 5;
            //

            #region Calculations
            if (e.Row.RowIndex >= dtrowClr.Rows.Count - 1 || dtrowClr.Rows[indx][1].ToString().Substring(0, 3) == "MGR" || dtrowClr.Rows[indx][1].ToString().ToLower().Trim() == "admin")
            {

            }
            int approved = 0;
            int applied = 0;
            TableCell objtablecell2 = new TableCell();
            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            for (int l1 = 1; l1 < 2; l1++)
            {
                if (e.Row.RowIndex == dtrowClr.Rows.Count - 1)
                {

                    e.Row.Cells[l1].Text = "Total";
                    e.Row.Cells[l1].Attributes.Add("style", "color:red;font-weight:Bold;");

                }
                l1++;
            }
            for (int l = 2, j = 0; l < e.Row.Cells.Count - 1; l++)
            {
                if (e.Row.RowIndex == dtrowClr.Rows.Count - 1)
                {
                    e.Row.Cells[l].Text = dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString();
                    //e.Row.Cells[l + 1].Text = dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1].ToString();
                    e.Row.Cells[l].Attributes.Add("style", "color:red;font-weight:normal;");
                    //e.Row.Cells[l + 1].Attributes.Add("style", "color:red;font-weight:normal;");
                    HyperLink link1 = new HyperLink();
                    link1.Text = "<span>" + e.Row.Cells[l].Text + "</span>";
                    string sURL1 = "";
                    BoundField field = (BoundField)((DataControlFieldCell)e.Row.Cells[l]).ContainingField;
                    string spec_code1 = field.HeaderText;
                    //string spec_code = dtrowClr.Rows[0][l].ToString();
                    sURL1 = "lp_count_row_Zoom_master_speciality.aspx?cat_name=" + spec_code1 + "&month=" + FMonth + "&year=" + FYear + "&sf_code=" + sf_code + "";

                    link1.Attributes["onclick"] = "javascript:window.open('" + sURL1 + "',null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=500,height=600,left=0,top=0');";
                    link1.NavigateUrl = "#";
                    e.Row.Cells[l].Controls.Add(link1);

                }

                int appl = (e.Row.Cells[l].Text == "") || (e.Row.Cells[l].Text == "&nbsp;") || (e.Row.Cells[l].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[l].Text);
                // int appr = (e.Row.Cells[l + 1].Text == "") || (e.Row.Cells[l + 1].Text == "&nbsp;") || (e.Row.Cells[l + 1].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[l + 1].Text);

                int pApplT = (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString() == "") ? 0 : Convert.ToInt32(dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString());
                // int pApprT = (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1].ToString() == "") ? 0 : Convert.ToInt32(dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1].ToString());




                dtrowClr.Rows[dtrowClr.Rows.Count - 1][l] = (pApplT + appl).ToString();



                // dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1] = (pApprT + appr).ToString();
                applied = applied + appl;
                //approved = approved + appr;

                // l++;

                j++;
            }

            HyperLink link = new HyperLink();

            e.Row.Cells[e.Row.Cells.Count - 1].Attributes.Add("style", "color:red;font-weight:normal;");
            e.Row.Cells[e.Row.Cells.Count - 1].Attributes.Add("align", "right");
            e.Row.Cells[e.Row.Cells.Count - 1].Text = applied.ToString();
            link.Text = "<span>" + applied + "</span>";
            string sURL = "";
            string ctcode = e.Row.Cells[1].Text;
            sURL = "lp_count_row_Zoom_master_category.aspx?cat_name=" + ctcode + "&month=" + FMonth + "&year=" + FYear + "&sf_code=" + sf_code + "";

            link.Attributes["onclick"] = "javascript:window.open('" + sURL + "',null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=500,height=600,left=0,top=0');";
            link.NavigateUrl = "#";
            e.Row.Cells[e.Row.Cells.Count - 1].Controls.Add(link);
            for (int i = 2, j = 0; i < e.Row.Cells.Count - 1; i++)
            {

                if (e.Row.Cells[i].Text != "0" && e.Row.Cells[i].Text != "-")
                {
                }
                else if (e.Row.Cells[i].Text == "0")
                {
                    if (e.Row.Cells[i].Text == "0")
                    {
                        e.Row.Cells[i].Text = "-";
                        e.Row.Cells[i].Attributes.Add("style", "color:black;font-weight:normal;");
                    }
                }
                e.Row.Cells[i].Attributes.Add("align", "right");
            }


            #endregion

        }
    }
    //protected void GridView2_RowDataBound(object sender, GridViewRowEventArgs e)
    //{
    //    if (e.Row.RowType == DataControlRowType.DataRow)
    //    {
    //        int indx = e.Row.RowIndex;
    //        int k = e.Row.Cells.Count - 5;
    //        //
    //        #region Calculations
    //        if (e.Row.RowIndex >= dtrowClr.Rows.Count - 1 || dtrowClr.Rows[indx][1].ToString().Substring(0, 3) == "MGR" || dtrowClr.Rows[indx][1].ToString().ToLower().Trim() == "admin")
    //        {

    //        }
    //        int approved = 0;
    //        int applied = 0;
    //        TableCell objtablecell2 = new TableCell();
    //        GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
    //        for (int l1 = 1; l1 < 2; l1++)
    //        {
    //            if (e.Row.RowIndex == dtrowClr.Rows.Count - 1)
    //            {

    //                e.Row.Cells[l1].Text = "Total";
    //                e.Row.Cells[l1].Attributes.Add("style", "color:red;font-weight:Bold;");

    //            }
    //            l1++;
    //        }
    //        for (int l = 2, j = 0; l < e.Row.Cells.Count - 1; l++)
    //        {
    //            if (e.Row.RowIndex == dtrowClr.Rows.Count - 1)
    //            {
    //                e.Row.Cells[l].Text = dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString();
    //                //e.Row.Cells[l + 1].Text = dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1].ToString();
    //                e.Row.Cells[l].Attributes.Add("style", "color:red;font-weight:normal;");
    //                //e.Row.Cells[l + 1].Attributes.Add("style", "color:red;font-weight:normal;");


    //            }

    //            int appl = (e.Row.Cells[l].Text == "") || (e.Row.Cells[l].Text == "&nbsp;") || (e.Row.Cells[l].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[l].Text);
    //            // int appr = (e.Row.Cells[l + 1].Text == "") || (e.Row.Cells[l + 1].Text == "&nbsp;") || (e.Row.Cells[l + 1].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[l + 1].Text);

    //            int pApplT = (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString() == "") ? 0 : Convert.ToInt32(dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString());
    //            // int pApprT = (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1].ToString() == "") ? 0 : Convert.ToInt32(dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1].ToString());




    //            dtrowClr.Rows[dtrowClr.Rows.Count - 1][l] = (pApplT + appl).ToString();
    //            // dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1] = (pApprT + appr).ToString();
    //            applied = applied + appl;
    //            //approved = approved + appr;

    //            // l++;

    //            j++;
    //        }



    //        e.Row.Cells[e.Row.Cells.Count - 1].Attributes.Add("style", "color:red;font-weight:normal;");
    //        e.Row.Cells[e.Row.Cells.Count - 1].Attributes.Add("align", "right");
    //        e.Row.Cells[e.Row.Cells.Count - 1].Text = applied.ToString();

    //        HyperLink hp_link = new HyperLink();
    //        hp_link.Text = e.Row.Cells[e.Row.Cells.Count - 1].Text;

    //        for (int i = 2, j = 0; i < e.Row.Cells.Count - 1; i++)
    //        {

    //            if (e.Row.Cells[i].Text != "0" && e.Row.Cells[i].Text != "-")
    //            {
    //            }
    //            else if (e.Row.Cells[i].Text == "0")
    //            {
    //                if (e.Row.Cells[i].Text == "0")
    //                {
    //                    e.Row.Cells[i].Text = "-";
    //                    e.Row.Cells[i].Attributes.Add("style", "color:black;font-weight:normal;");
    //                }
    //            }
    //            e.Row.Cells[i].Attributes.Add("align", "right");
    //        }


    //        #endregion

    //    }
    //}

    protected void GridView3_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;
            int k = e.Row.Cells.Count - 5;
            //
            #region Calculations
            if (e.Row.RowIndex >= dtrowClr.Rows.Count - 1 || dtrowClr.Rows[indx][1].ToString().Substring(0, 3) == "MGR" || dtrowClr.Rows[indx][1].ToString().ToLower().Trim() == "admin")
            {

            }
            int approved = 0;
            int applied = 0;
            TableCell objtablecell2 = new TableCell();
            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            for (int l1 = 1; l1 < 2; l1++)
            {
                if (e.Row.RowIndex == dtrowClr.Rows.Count - 1)
                {

                    e.Row.Cells[l1].Text = "Total";
                    e.Row.Cells[l1].Attributes.Add("style", "color:red;font-weight:Bold;");

                }
                l1++;
            }
            for (int l = 2, j = 0; l < e.Row.Cells.Count - 1; l++)
            {
                if (e.Row.RowIndex == dtrowClr.Rows.Count - 1)
                {
                    e.Row.Cells[l].Text = dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString();
                    //e.Row.Cells[l + 1].Text = dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1].ToString();
                    e.Row.Cells[l].Attributes.Add("style", "color:red;font-weight:normal;");
                    //e.Row.Cells[l + 1].Attributes.Add("style", "color:red;font-weight:normal;");
                    HyperLink link1 = new HyperLink();
                    link1.Text = "<span>" + e.Row.Cells[l].Text + "</span>";
                    string sURL1 = "";
                    BoundField field = (BoundField)((DataControlFieldCell)e.Row.Cells[l]).ContainingField;
                    string spec_code1 = field.HeaderText;
                    //string spec_code = dtrowClr.Rows[0][l].ToString();
                    sURL1 = "lp_count_row_Zoom1.aspx?cat_name=" + spec_code1 + "&month=" + FMonth + "&year=" + FYear + "&sf_code=" + sf_code + "";

                    link1.Attributes["onclick"] = "javascript:window.open('" + sURL1 + "',null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=500,height=600,left=0,top=0');";
                    link1.NavigateUrl = "#";
                    e.Row.Cells[l].Controls.Add(link1);

                }

                int appl = (e.Row.Cells[l].Text == "") || (e.Row.Cells[l].Text == "&nbsp;") || (e.Row.Cells[l].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[l].Text);
                // int appr = (e.Row.Cells[l + 1].Text == "") || (e.Row.Cells[l + 1].Text == "&nbsp;") || (e.Row.Cells[l + 1].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[l + 1].Text);

                int pApplT = (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString() == "") ? 0 : Convert.ToInt32(dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString());
                // int pApprT = (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1].ToString() == "") ? 0 : Convert.ToInt32(dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1].ToString());




                dtrowClr.Rows[dtrowClr.Rows.Count - 1][l] = (pApplT + appl).ToString();
                // dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1] = (pApprT + appr).ToString();
                applied = applied + appl;
                //approved = approved + appr;

                // l++;

                j++;
            }


            HyperLink link = new HyperLink();

            e.Row.Cells[e.Row.Cells.Count - 1].Attributes.Add("style", "color:red;font-weight:normal;");
            e.Row.Cells[e.Row.Cells.Count - 1].Attributes.Add("align", "right");
            e.Row.Cells[e.Row.Cells.Count - 1].Text = applied.ToString();
            link.Text = "<span>" + applied + "</span>";
            string sURL = "";
            string ctcode = e.Row.Cells[1].Text;
            sURL = "lp_count_row_Zoom.aspx?cat_name=" + ctcode + "&month=" + FMonth + "&year=" + FYear + "&sf_code=" + sf_code + "";

            link.Attributes["onclick"] = "javascript:window.open('" + sURL + "',null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=500,height=600,left=0,top=0');";
            link.NavigateUrl = "#";
            e.Row.Cells[e.Row.Cells.Count - 1].Controls.Add(link);

            for (int i = 2, j = 0; i < e.Row.Cells.Count - 1; i++)
            {

                if (e.Row.Cells[i].Text != "0" && e.Row.Cells[i].Text != "-")
                {
                }
                else if (e.Row.Cells[i].Text == "0")
                {
                    if (e.Row.Cells[i].Text == "0")
                    {
                        e.Row.Cells[i].Text = "-";
                        e.Row.Cells[i].Attributes.Add("style", "color:black;font-weight:normal;");
                    }
                }
                e.Row.Cells[i].Attributes.Add("align", "right");
            }


            #endregion

        }
    }
    //protected void GridView3_RowDataBound(object sender, GridViewRowEventArgs e)
    //{
    //    if (e.Row.RowType == DataControlRowType.DataRow)
    //    {
    //        int indx = e.Row.RowIndex;
    //        int k = e.Row.Cells.Count - 5;
    //        //
    //        #region Calculations
    //        if (e.Row.RowIndex >= dtrowClr.Rows.Count - 1)
    //        {

    //        }

    //        TableCell objtablecell2 = new TableCell();
    //        GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
    //        for (int l1 = 1; l1 < 2; l1++)
    //        {
    //            if (e.Row.RowIndex == dtrowClr.Rows.Count - 1)
    //            {

    //                e.Row.Cells[l1].Text = "Total";
    //                e.Row.Cells[l1].Attributes.Add("style", "color:red;font-weight:Bold;");

    //            }
    //            l1++;
    //        }


    //        for (int l = 2; l < e.Row.Cells.Count; l++)
    //        {
    //            if (e.Row.RowIndex == dtrowClr.Rows.Count - 1)
    //            {
    //                e.Row.Cells[l].Text = dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString();
    //                //e.Row.Cells[l + 1].Text = dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1].ToString();
    //                e.Row.Cells[l].Attributes.Add("style", "color:red;font-weight:normal;");
    //                //e.Row.Cells[l + 1].Attributes.Add("style", "color:red;font-weight:normal;");


    //            }

    //            int appl = (e.Row.Cells[l].Text == "") || (e.Row.Cells[l].Text == "&nbsp;") || (e.Row.Cells[l].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[l].Text);
    //            // int appr = (e.Row.Cells[l + 1].Text == "") || (e.Row.Cells[l + 1].Text == "&nbsp;") || (e.Row.Cells[l + 1].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[l + 1].Text);

    //            int pApplT = (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString() == "") ? 0 : Convert.ToInt32(dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString());
    //            // int pApprT = (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1].ToString() == "") ? 0 : Convert.ToInt32(dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1].ToString());




    //            dtrowClr.Rows[dtrowClr.Rows.Count - 1][l] = (pApplT + appl).ToString();
    //            // dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1] = (pApprT + appr).ToString();
    //            //applied = applied + appl;
    //            //approved = approved + appr;

    //            // l++;

    //            //j++;
    //        }



    //        #endregion
    //        //

    //    }
    //}
    protected void GridView1_RowCreated(object sender, GridViewRowEventArgs e)
    {


        if (e.Row.RowType == DataControlRowType.Header)
        {
            //
            #region Object
            //Creating a gridview object            
            GridView objGridView = (GridView)sender;

            //Creating a gridview row object
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
            //Creating a table cell object
            TableCell objtablecell = new TableCell();

            #endregion
            //
            #region Merge cells

            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Sl_no", "#0097AC", true, true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Category", "#0097AC", true, true);
            //AddMergedCells(objgridviewrow, objtablecell, 0, 0, "DA", "#5E5D8E", true, true);
            SalesForce dr = new SalesForce();
            if (sf_code == "admin" || sf_code.Contains("MGR"))
            {
                DataSet dsfixclmn = dr.getCat_Name_ad(div_code, FYear, FMonth);
                for (int k = 0; k < dsfixclmn.Tables[0].Rows.Count; k++)
                {
                    AddMergedCells(objgridviewrow, objtablecell, 0, 0, dsfixclmn.Tables[0].Rows[k]["Doc_Special_SName"].ToString(), "#0097AC", true, true);
                }
            }
            else
            {
                DataSet dsfixclmn = dr.getCat_Name_ad(div_code, FYear, FMonth);
                for (int k = 0; k < dsfixclmn.Tables[0].Rows.Count; k++)
                {
                    AddMergedCells(objgridviewrow, objtablecell, 0, 0, dsfixclmn.Tables[0].Rows[k]["Doc_Special_SName"].ToString(), "#0097AC", true, true);
                }
            }

            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Total", "#0097AC", true, true);

            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);

            //
            #endregion
            //
        }


    }

}