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
using System.Web.Configuration;
#endregion

public partial class MasterFiles_AnalysisReports_lp_count_row_Zoom : System.Web.UI.Page
{
    #region Variables
    string sMode = string.Empty;
    string sf_code = string.Empty;
    string cat_name = string.Empty;
    string FMonth = string.Empty;
    string FYear = string.Empty;

    string div_code = string.Empty;
    string sReturn = string.Empty;
    string sDay = string.Empty;
    string sCnt = string.Empty;
    string vMode = string.Empty;
    string strmode = string.Empty;
    string cat_code = string.Empty;
    string t_cat_code = string.Empty;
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
    SqlConnection con;
    DataSet ds;
    SqlDataAdapter da;
    DataTable dt;
    SqlCommand cmd;
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        con = new SqlConnection(WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
        div_code = Session["div_code"].ToString();
        cat_name = Request.QueryString["cat_name"].ToString();
        FMonth = Request.QueryString["month"].ToString();
        FYear = Request.QueryString["year"].ToString();
        sf_code = Request.QueryString["sf_code"].ToString();
        SalesForce sf = new SalesForce();
        string strFrmMonth = sf.getMonthName(FMonth.Trim());
        lblHead.Text = "Productive Doctors count for the month of  " + strFrmMonth + " " + FYear;
        if (cat_name != "Total")
        {
            LblName.Text = "Category : " + cat_name;
            cmd = new SqlCommand("select Doc_Cat_Code from mas_doctor_category where Doc_Cat_SName= '" + cat_name + "' and division_code='" + div_code + "'  ", con);
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
            cat_code = dt.Rows[0][0].ToString();

            FillReport();
        }
        else
        {

            cmd = new SqlCommand("select Doc_Cat_SName from mas_doctor_category where   division_code='" + div_code + "'  ", con);
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
            //cat_code = dt.Rows[0][0].ToString();

            // if (dt.Rows.Count > 0)
            foreach (DataRow row in dt.Rows)
            {
                cat_code = row["Doc_Cat_SName"].ToString();
                t_cat_code += cat_code + ",";
            }


            LblName.Text = "Category : " + t_cat_code;
            FillReport2();

        }
    }

    private void FillReport()
    {

        int cmonth = Convert.ToInt32(FMonth);
        int cyear = Convert.ToInt32(FYear);
        int iMn = 0, iYr = 0;
        DataTable dtMnYr = new DataTable();
        dtMnYr.Columns.Add("INX", typeof(int)).AutoIncrement = true;
        dtMnYr.Columns["INX"].AutoIncrementSeed = 1;
        dtMnYr.Columns["INX"].AutoIncrementStep = 1;
        dtMnYr.Columns.Add("MNTH", typeof(int));
        dtMnYr.Columns.Add("YR", typeof(int));


        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        string sProc_Name = "";
        if (sf_code == "admin")
        {
            sProc_Name = "sp_category_count_sf"; //Listeddr_Period_Vst_Rxvalue

            SqlCommand cmd = new SqlCommand(sProc_Name, con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@div_code", Convert.ToInt32(div_code));
            cmd.Parameters.AddWithValue("@cat_code", cat_code);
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

            // dsts.Tables[0].Rows.Add();
            DataTable dt = dsts.Tables[0];
            //dsts.Tables[0].Columns.Add("Tot1");
            GrdFixation.DataSource = dsts;
            GrdFixation.DataBind();
        }
        else
        {
            sProc_Name = "sp_category_count_sf_MR_total"; //Listeddr_Period_Vst_Rxvalue

            SqlCommand cmd = new SqlCommand(sProc_Name, con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@div_code", Convert.ToInt32(div_code));
            cmd.Parameters.AddWithValue("@cat_code", cat_code);
            cmd.Parameters.AddWithValue("@Month", cmonth);
            cmd.Parameters.AddWithValue("@Year", cyear);
            cmd.Parameters.AddWithValue("@sf_code", sf_code);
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

            // dsts.Tables[0].Rows.Add();
            DataTable dt = dsts.Tables[0];
            //dsts.Tables[0].Columns.Add("Tot1");
            GrdFixation.DataSource = dsts;
            GrdFixation.DataBind();
        }
    }


    private void FillReport2()
    {

        int cmonth = Convert.ToInt32(FMonth);
        int cyear = Convert.ToInt32(FYear);
        int iMn = 0, iYr = 0;
        DataTable dtMnYr = new DataTable();
        dtMnYr.Columns.Add("INX", typeof(int)).AutoIncrement = true;
        dtMnYr.Columns["INX"].AutoIncrementSeed = 1;
        dtMnYr.Columns["INX"].AutoIncrementStep = 1;
        dtMnYr.Columns.Add("MNTH", typeof(int));
        dtMnYr.Columns.Add("YR", typeof(int));


        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        string sProc_Name = "";
        if (sf_code == "admin")
        {
            sProc_Name = "sp_category_count_sf_total"; //Listeddr_Period_Vst_Rxvalue

            SqlCommand cmd = new SqlCommand(sProc_Name, con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@div_code", Convert.ToInt32(div_code));
            //cmd.Parameters.AddWithValue("@cat_code", cat_code);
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
            //dsts.Tables[0].Columns.Add("Tot1");
            GrdFixation.DataSource = dsts;
            GrdFixation.DataBind();
        }
        else
        {
            sProc_Name = "sp_category_count_sf_total_MR"; //Listeddr_Period_Vst_Rxvalue

            SqlCommand cmd = new SqlCommand(sProc_Name, con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@div_code", Convert.ToInt32(div_code));
            //cmd.Parameters.AddWithValue("@cat_code", cat_code);
            cmd.Parameters.AddWithValue("@Month", cmonth);
            cmd.Parameters.AddWithValue("@Year", cyear);
            cmd.Parameters.AddWithValue("@sf_code", sf_code);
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
            //dsts.Tables[0].Columns.Add("Tot1");
            GrdFixation.DataSource = dsts;
            GrdFixation.DataBind();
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

            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Sl_no", "#0097AC", false, false);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Field Force Name", "#0097AC", false, false);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "HQ", "#0097AC", false, false);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Designation", "#0097AC", false, false);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Employee Code", "#0097AC", false, false);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "DOJ", "#0097AC", false, false);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Listed Doctor Name", "#0097AC", false, false);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Qualification", "#0097AC", false, false);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Category", "#0097AC", false, false);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Speciality", "#0097AC", false, false);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Class", "#0097AC", false, false);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Territory", "#0097AC", false, false);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Doctor Business Amount", "#0097AC", false, false);
            //SalesForce dr = new SalesForce();
            //if (sf_code == "admin" || sf_code.Contains("MGR"))
            //{
            //    DataSet dsfixclmn = dr.getCat_Name_ad(div_code, FYear, FMonth);
            //    for (int k = 0; k < dsfixclmn.Tables[0].Rows.Count; k++)
            //    {
            //        AddMergedCells(objgridviewrow, objtablecell, 0, 0, dsfixclmn.Tables[0].Rows[k]["Doc_Special_SName"].ToString(), "#0097AC", true, true);
            //    }
            //}
            //else
            //{
            //    DataSet dsfixclmn = dr.getCat_Name_ad(div_code, FYear, FMonth);
            //    for (int k = 0; k < dsfixclmn.Tables[0].Rows.Count; k++)
            //    {
            //        AddMergedCells(objgridviewrow, objtablecell, 0, 0, dsfixclmn.Tables[0].Rows[k]["Doc_Special_SName"].ToString(), "#0097AC", true, true);
            //    }
            //}


            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);

            //
            #endregion
            //

            e.Row.Cells[1].Wrap = false;
            e.Row.Cells[2].Wrap = false;
            e.Row.Cells[3].Wrap = false;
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

    protected void GrdFixation_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;
            int k = e.Row.Cells.Count - 5;
            //
            #region Calculations
            if (e.Row.RowIndex >= dtrowClr.Rows.Count - 1)
            {

            }

            TableCell objtablecell2 = new TableCell();
            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            for (int i = 11; i < 12; i++)
            {
                if (e.Row.RowIndex == dtrowClr.Rows.Count - 1)
                {

                    e.Row.Cells[i].Text = "Grand Total";
                    e.Row.Cells[i].Attributes.Add("style", "color:red;font-weight:Bold;");

                }
                i++;
            }


            for (int l = 12; l < e.Row.Cells.Count; l++)
            {
                if (e.Row.RowIndex == dtrowClr.Rows.Count - 1)
                {
                    e.Row.Cells[l].Text = dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString();
                    //e.Row.Cells[l + 1].Text = dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1].ToString();
                    e.Row.Cells[l].Attributes.Add("style", "color:red;font-weight:normal;");
                    //e.Row.Cells[l + 1].Attributes.Add("style", "color:red;font-weight:normal;");


                }

                double appl = (e.Row.Cells[l].Text == "") || (e.Row.Cells[l].Text == "&nbsp;") || (e.Row.Cells[l].Text == "-") ? 0 : Convert.ToDouble(e.Row.Cells[l].Text);
                // int appr = (e.Row.Cells[l + 1].Text == "") || (e.Row.Cells[l + 1].Text == "&nbsp;") || (e.Row.Cells[l + 1].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[l + 1].Text);

                double pApplT = (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString());
                // int pApprT = (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1].ToString() == "") ? 0 : Convert.ToInt32(dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1].ToString());




                dtrowClr.Rows[dtrowClr.Rows.Count - 1][l] = (pApplT + appl).ToString();
                // dtrowClr.Rows[dtrowClr.Rows.Count - 1][l + 1] = (pApprT + appr).ToString();
                //applied = applied + appl;
                //approved = approved + appr;

                // l++;

                //j++;
            }



            #endregion
            //

        }
    }
}