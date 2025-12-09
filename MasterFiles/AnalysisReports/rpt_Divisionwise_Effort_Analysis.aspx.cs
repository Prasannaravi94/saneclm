//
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
using System.Text;
#endregion
//
//
public partial class MasterFiles_AnalysisReports_rpt_Divisionwise_Effort_Analysis : System.Web.UI.Page
{
    //
    #region Variables
    string sMode = string.Empty;
    string sf_code = string.Empty;
    string FMonth = string.Empty;
    string FYear = string.Empty;
    string TMonth = string.Empty;
    string TYear = string.Empty;
    string div_code = string.Empty;
    string sReturn = string.Empty;
    string sDay = string.Empty;
    string sCnt = string.Empty;
    string vMode = string.Empty;
    string strmode = string.Empty;
    string strFieledForceName = string.Empty;
    string sCurrentDate = string.Empty;
    string strChkWorktype = string.Empty;
    DataSet dsDoctor = new DataSet();
    DataSet dsdoc = new DataSet();
    DataTable dtrowClr = new System.Data.DataTable();
    SalesForce dcrdoc = new SalesForce();
    List<int> iLstMonthStart = new List<int>();
    List<int> iLstMonth = new List<int>();
    List<int> iLstYear = new List<int>();
    List<string> sLstCat_Spclty_Cls = new List<string>();
    List<int> iLstCat_Spclty_Cls = new List<int>();
    string sSpeciality;
    string strval = string.Empty;
    string strvalue = string.Empty;
    #endregion
    //
    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Request.QueryString["div_Code"].ToString();
        //sMode = Request.QueryString["cMode"].ToString();
        sf_code = Request.QueryString["sf_code"].ToString();
        FMonth = Request.QueryString["cMonth"].ToString();
        FYear = Request.QueryString["cYear"].ToString();
   
        if (Request.QueryString["sf_name"].ToString() == "admin")
        {
            strFieledForceName = "admin";
        }
        else
        {
            strFieledForceName = Request.QueryString["sf_name"].ToString();
        }
        strChkWorktype = Request.QueryString["Designation"].ToString();
        //    strChkWorktype = Request.QueryString["ChkWorkType"].ToString();

        strChkWorktype = Request.QueryString["Designation"].ToString().Replace("undefined", "");
        strChkWorktype = strChkWorktype.Replace("NaN", "");
        strChkWorktype = strChkWorktype.Remove(strChkWorktype.Length - 1);
        if (Session["sf_type"].ToString() == "1")
        {
            div_code = Session["div_code"].ToString();
            sf_code = Session["sf_code"].ToString();
        }

        //sType = Request.QueryString["Type"].ToString();
        SalesForce sf = new SalesForce();
        string strFrmMonth = sf.getMonthName(FMonth);
        string strToMonth = sf.getMonthName(TMonth);

        lblHead.Text = "Division Wise Efforts For the Month of " + strFrmMonth + " " + FYear;
        LblForceName.Text = "Field Force Name : " + strFieledForceName;
        FillSalesForce();
    }

    #endregion
    //
    #region FillSalesForce
    private void FillSalesForce()
    {
      
        DataTable dtSpclty = new DataTable();
        dtSpclty.Columns.Add("INX", typeof(int)).AutoIncrement = true;
        dtSpclty.Columns["INX"].AutoIncrementSeed = 1;
        dtSpclty.Columns["INX"].AutoIncrementStep = 1;
        dtSpclty.Columns.Add("Desig", typeof(string));

        string spclty = strChkWorktype;
        //  spclty = spclty.Remove(spclty.LastIndexOf(','));
        string[] ttlSpc = spclty.Split(',');

        foreach (string sSpclty in ttlSpc)
        {
            if (sSpclty != "")
                dtSpclty.Rows.Add(null, sSpclty);
        }
        string sProcName = "", sTblName = "";

        //

        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);

        con.Open();
        sProcName = "Divisionwise_Effort";
        SqlCommand cmd = new SqlCommand(sProcName, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", div_code);
        cmd.Parameters.AddWithValue("@Msf_code", sf_code);
        cmd.Parameters.AddWithValue("@cmnth", FMonth);
        cmd.Parameters.AddWithValue("@cyr", FYear);
        cmd.Parameters.AddWithValue("@desg", dtSpclty);
        cmd.CommandTimeout = 600;

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        con.Close();
      
        //sMode = Request.QueryString["cMode"].ToString();
        dsts.Tables[0].Columns.RemoveAt(6);
        dsts.Tables[0].Columns.RemoveAt(5);
      //  dsts.Tables[0].Columns.RemoveAt(3);
        dsts.Tables[0].Columns.RemoveAt(2);
        dsts.Tables[0].Columns.RemoveAt(1);
        dsts.Tables[0].Columns.RemoveAt(0);
        //
        dtrowClr = dsts.Tables[0].Copy();
        GrdDoctor.DataSource = dsts;
        GrdDoctor.DataBind();

    }
    #endregion
    // 
    #region GridView Header
    protected void GrdDoctor_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Creating a gridview object            
            GridView objGridView = (GridView)sender;

            //Creating a gridview row object
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
            //Creating a table cell object
            TableCell objtablecell = new TableCell();
            //
            GridViewRow objgridviewrow1 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell1 = new TableCell();
            //
            GridViewRow objgridviewrow2 = new GridViewRow(3, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell2 = new TableCell();
            string strQry = " SELECT c.Doc_Cat_Code,c.Doc_Cat_SName AS ShortName,c.Doc_Cat_Name,case isnull(c.No_of_visit,'') " +
        " when '' then 1 when 0 then 1 else c.No_of_visit end No_of_visit, " +
        " (select count(d.Doc_Cat_Code) from Mas_ListedDr d where d.Doc_Cat_Code = c.Doc_Cat_Code) as Cat_Count" +
        " FROM  Mas_Doctor_Category c WHERE c.Doc_Cat_Active_Flag=0 AND c.Division_Code= '" + div_code + "' " +
        " ORDER BY c.Doc_Cat_Code";
            DB_EReporting db = new DB_EReporting();

            dsDoctor = db.Exec_DataSet(strQry);

            #region Merge cells
            //

            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "HQ", "#DDEECC", true);
            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "Desig", "#DDEECC", true);
            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "Report Submission", "#DDEECC", true);
            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "Field Days", "#DDEECC", true);
            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "Total Calls", "#DDEECC", true);
            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "Call Average", "#DDEECC", true);
            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "Coverage (%)", "#DDEECC", true);
            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "Chemist Call Avg.", "#DDEECC", true);
            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "Missed Customer (%)", "#DDEECC", true);
            for (int j = 0; j < dsDoctor.Tables[0].Rows.Count; j++)
            {

                AddMergedCells(objgridviewrow, objtablecell, 1, 0, dsDoctor.Tables[0].Rows[j]["ShortName"].ToString() + " Coverage %", "#008080", false);
            }

            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "% Delay Reporting", "#DDEECC", true);


            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);
           
            //
            #endregion
        }
    }

    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int rowspan, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        objtablecell.ColumnSpan = colspan;
        objtablecell.RowSpan = rowspan;
        //objtablecell.Style.Add("background-color", backcolor);
        //objtablecell.Style.Add("color", "#FFFFFF");
       
            objtablecell.Attributes.Add("class", "stickyFirstRow");
      
      //  objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objtablecell.VerticalAlign = VerticalAlign.Middle;
        objtablecell.Wrap = false;
       

        objgridviewrow.Cells.Add(objtablecell);
    }
    #endregion
    //    
    #region grid doctor rowdatabound
    int index;
    protected void GrdDoctor_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            if(e.Row.Cells[8].Text.Contains("-"))
            {
                e.Row.Cells[8].Text = e.Row.Cells[8].Text.Replace("-", "");
            }

            for (int i = 1; i < e.Row.Cells.Count; i++)
            {
                //if (e.Row.Cells[i].Text == "0")
                //{
                //    e.Row.Cells[i].Text = "-";
                //}
                e.Row.Cells[i].Attributes.Add("align", "center");
                //e.Row.Cells[e.Row.Cells.Count].Text = "0";
            }
            for (int l = 2, j = 0; l < e.Row.Cells.Count; l++)
            {
                if (e.Row.RowIndex == dtrowClr.Rows.Count - 1)
                {
                    e.Row.Cells[l].Text = dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString();

                    e.Row.Cells[l].Attributes.Add("style", "color:red;font-weight:normal;background:LightBlue");



                }

                Double appl = (e.Row.Cells[l].Text == "") || (e.Row.Cells[l].Text == "&nbsp;") || (e.Row.Cells[l].Text == "-") ? 0 : Convert.ToDouble(e.Row.Cells[l].Text);


                Double pApplT = (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString());



                dtrowClr.Rows[dtrowClr.Rows.Count - 1][l] = (pApplT + appl).ToString();
            }
            for (int i = 2, j = 0; i < e.Row.Cells.Count; i++)
            {
                if (e.Row.RowIndex == dtrowClr.Rows.Count - 1)
                {

                    Double tot = (e.Row.Cells[i].Text == "") || (e.Row.Cells[i].Text == "&nbsp;") || (e.Row.Cells[i].Text == "-") ? 0 : Convert.ToDouble(e.Row.Cells[i].Text);
                    double final = tot / (dtrowClr.Rows.Count - 1);
                    e.Row.Cells[i].Text = final.ToString("#0.00");
                }
            }
                try
                {
                int k = Convert.ToInt32(e.Row.Cells[0].Text) - 1;
                e.Row.Attributes.Add("style", "background-color:" + "#" + Convert.ToString(dtrowClr.Rows[k][6].ToString()));
            }
            catch
            {
                e.Row.Attributes.Add("style", "background-color:" + "#FFFFFF");
            }
            //
            if (e.Row.Cells[0].Text == "Grand Total")
            {
                e.Row.Cells[0].Text = "Total";
                e.Row.Cells[1].Text = "";
                e.Row.Cells[0].Attributes.Add("style", "color:red;font-weight:normal;background:LightBlue");

                e.Row.Cells[1].Attributes.Add("style", "color:red;font-weight:normal;background:LightBlue");

            }
            e.Row.Cells[0].Wrap = false;
            //e.Row.Cells[2].Wrap = false;
            //e.Row.Cells[3].Wrap = false;
            //e.Row.Cells[4].Wrap = false;
            //e.Row.Cells[5].Wrap = false;
            //e.Row.Cells[6].Wrap = false;
            //e.Row.Cells[7].Wrap = false;
            //
        }
    }
    //
    private string AssignToolTip(string sMnth, string sYr, string sCode, string sType)
    {
        SalesForce sf = new SalesForce();
        string sTxt = sf.getMonthName(sMnth.ToString()).Substring(0, 3) + "/" + sYr.Substring(2, 2);
        return sTxt += " (" + sCode + " - " + sType + ")";
    }
    //
    #endregion
    //

    
    
}