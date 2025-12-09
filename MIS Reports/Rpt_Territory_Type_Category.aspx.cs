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
using System.Net;
using System.Web.UI.DataVisualization.Charting;
using DBase_EReport;
using System.Data.SqlClient;
#endregion

public partial class MIS_Reports_Rpt_Territory_Type_Category : System.Web.UI.Page
{
    #region Variables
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
    string Prod = string.Empty;
    string Prod_Name = string.Empty;
    string sReturn = string.Empty;
    string sDay = string.Empty;
    string sCnt = string.Empty;
    string vMode = string.Empty;
    DataTable dtrowClr = new DataTable();
    DataSet dsSalesForce = new DataSet();
    DataSet dsSales = new DataSet();
    DataSet dsmgrsf = new DataSet();
    DataSet dsDoc = null;
    DataSet dsLeave = null;
    string Reporting2 = string.Empty;
    string Reporting3 = string.Empty;
    string Reporting4 = string.Empty;
    string Reporting5 = string.Empty;
    string Reporting6 = string.Empty;
    string Reporting7 = string.Empty;
    string Reporting8 = string.Empty;

    string Reporting1 = string.Empty;
    string Monthsub = string.Empty;
    string tot_dr = string.Empty;
    string Days = string.Empty;
    string strSf_Code = string.Empty;
    string sCurrentDate = string.Empty;
    string strDayName = string.Empty;
    int count = 0;
    string type = string.Empty;
    int iIndex;
    string test = string.Empty;
    int iCount;
    int intPreviousRowID = 0;
    int iTtlMnth = 0;
    DataTable dtMnYr = new DataTable();
    List<int> iLstColCnt = new List<int>();
    int intSubTotalIndex = 1;
    int j = -1;

    double totdrs = 0;
    double totcore = 0;
    double noncore = 0;
    double supercore = 0;
    double totdrvisit = 0;
    double DrVstcore = 0;
    double DrVstnoncore = 0;
    double DrVstsupercore = 0;
    double MissedDr = 0;
    double MissedDrcore = 0;
    double MissedDrnoncore = 0;
    double MissedDrsupercore = 0;
    double dblSubTotalTotalRevenue = 0;
    int tot_terr = 0;
    string mode = string.Empty;
    DataSet dsts = new DataSet();
    #endregion
    //
    #region Page_Load
    protected void Page_Load(object sender, EventArgs e)
    {
        divcode = Session["div_code"].ToString();
        sfCode = Request.QueryString["SF_code"].ToString();
        FMonth = Request.QueryString["cmon"].ToString();
        FYear = Request.QueryString["cyear"].ToString();
        sfname = Request.QueryString["SName"].ToString();
        mode = Request.QueryString["mode"];
        LblForceName.Text = sfname;

        System.Globalization.DateTimeFormatInfo mfi = new System.Globalization.DateTimeFormatInfo();
        string strFMonthName = mfi.GetMonthName(Convert.ToInt16(FMonth)).ToString().Substring(0, 3);


        if (mode == "1")
        {
            lblHead.Text = "Territory wise - Listed Doctor Visit Details for the Month of " + "<span style='color:#0077FF'>" + strFMonthName + " " + FYear + "</span>";
        }
        type = sfCode;

        if (type.Contains("MR"))
        {
            type = "MR";
        }
        else if (type.Contains("MGR"))
        {
            type = "MGR";
        }

        FillCatg();
    }
    #endregion

    #region getMonthName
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
    #endregion


    #region FillCatg
    private void FillCatg()
    {

        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);

        string sProc_Name = "";


        if (mode == "1")
            sProc_Name = "getTerr_TypeDrCnt_CategoryWise_New";

        con.Open();
        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@div_Code", divcode);
        cmd.Parameters.AddWithValue("@sf_code", sfCode);
        cmd.Parameters.AddWithValue("@month", Convert.ToInt32(FMonth));
        cmd.Parameters.AddWithValue("@Year", Convert.ToInt32(FYear));
        cmd.Parameters.AddWithValue("@mode", Convert.ToInt32(mode));
        cmd.CommandTimeout = 1000;
        SqlDataAdapter da = new SqlDataAdapter(cmd);

        da.Fill(dsts);
        con.Close();
        dtrowClr = dsts.Tables[0].Copy();


        dsts.Tables[0].Columns.RemoveAt(16);
        dsts.Tables[0].Columns.RemoveAt(15);
        dsts.Tables[0].Columns.RemoveAt(14);
        dsts.Tables[0].Columns.RemoveAt(13);
        dsts.Tables[0].Columns.RemoveAt(8);
         dsts.Tables[0].Columns.RemoveAt(5);
         dsts.Tables[0].Columns.RemoveAt(1);
        GrdFixation.DataSource = dsts;
        GrdFixation.DataBind();
    }
    #endregion
    //
    #region GrdFixation_RowCreated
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

            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell2 = new TableCell();
            GridViewRow objgridviewrow3 = new GridViewRow(3, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell3 = new TableCell();
            #endregion
            //
            #region Merge cells
            //
            AddMergedCells(objgridviewrow, objtablecell, 3, 0, "#", "#008080", true);
          //  AddMergedCells(objgridviewrow, objtablecell, 3, 0, "Sf_Code", "#008080", false);
            AddMergedCells(objgridviewrow, objtablecell, 3, 0, "FieldForce Name", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 3, 0, "Designation", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 3, 0, "HQ", "#008080", true);
          //  AddMergedCells(objgridviewrow, objtablecell, 3, 0, "Territory_Code", "#008080", false);
            AddMergedCells(objgridviewrow, objtablecell, 3, 0, "Territory_Name", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 3, 0, "Type", "#008080", true);

            AddMergedCells(objgridviewrow, objtablecell, 3, 0, "NO.OF DRS AVAILABLE", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 3, 0, "VISITED DR", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 3, 0, "MISSED DR", "#008080", true);

            AddMergedCells(objgridviewrow, objtablecell, 3, 0, "DATE OF VISIT", "#008080", true);
            //
            int sMode = Convert.ToInt32(Request.QueryString["mode"].ToString());
            string strQry = "";
            //
            if (sMode == 1)
            {
                strQry = "SELECT  Doc_Cat_SName as ShortName " +
                 " FROM  Mas_Doctor_Category WHERE Doc_Cat_Active_Flag=0 AND Division_Code= " + divcode + " order by Doc_Cat_Sl_No ";
            }

            DB_EReporting db = new DB_EReporting();
            dsDoctor = db.Exec_DataSet(strQry);
            //
            for (int j = 0, k = 0; j < dsDoctor.Tables[0].Rows.Count; j++)
            {
                int iCnt = 0;
                if (k == 0)
                {


                }
                //
                int iColSpan = 0;

                iColSpan += 3;
                iCnt = 3;
                iLstColCnt.Add(iCnt);
                AddMergedCells(objgridviewrow2, objtablecell2, 0, 3, dsDoctor.Tables[0].Rows[j]["ShortName"].ToString(), "#008080", false);

                AddMergedCells(objgridviewrow3, objtablecell3, 0, 0, "TOT DRS", "#008080", false);
                AddMergedCells(objgridviewrow3, objtablecell3, 0, 0, "VISITED DR", "#008080", false);
                AddMergedCells(objgridviewrow3, objtablecell3, 0, 0, "MISSED DR", "#008080", false);
            }

            #region Absolute values




            #endregion
            //
            //Lastly add the gridrow object to the gridview object at the 0th position
            //Because, the header row position is 0.   
            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);
            objGridView.Controls[0].Controls.AddAt(1, objgridviewrow2);
            objGridView.Controls[0].Controls.AddAt(2, objgridviewrow3);
            //
            #endregion
            //



        }

    }
    //
    #endregion

    #region AddMergedCells
    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int rowSpan, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        objtablecell.ColumnSpan = colspan;
        objtablecell.RowSpan = rowSpan;
        objtablecell.Style.Add("background-color", backcolor);
        objtablecell.Style.Add("color", "#FFFFFF");

        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objtablecell.VerticalAlign = VerticalAlign.Middle;
        objtablecell.Wrap = true;
        objgridviewrow.Cells.Add(objtablecell);
    }
    #endregion

    #region GrdFixation_RowDataBound
    protected void GrdFixation_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {



            int indx = e.Row.RowIndex;
            int k = e.Row.Cells.Count - 5;
            int iMsd = 0;
            string sURL = "";

            if ((e.Row.Cells[0].Text == Reporting1) && (e.Row.Cells[1].Text == Reporting3) && (e.Row.Cells[2].Text == Reporting4) && (e.Row.Cells[3].Text == Reporting5))
            {
                e.Row.Cells[0].Text = "";
                e.Row.Cells[1].Text = "";
                e.Row.Cells[2].Text = "";
                e.Row.Cells[3].Text = "";
               

            }
            if (e.Row.Cells[1].Text == Reporting3)
            {
                e.Row.Cells[0].Text = "";
                e.Row.Cells[1].Text = "";
                e.Row.Cells[2].Text = "";
                e.Row.Cells[3].Text = "";
              
            }
            //
            #region Calculations            

            for (int i = 10, j = 0; i < e.Row.Cells.Count; i += 3)
            {

                int iMax = (e.Row.Cells[i].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[i].Text);
                int iMin = (e.Row.Cells[i + 1].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[i + 1].Text);
                if (iMax != 0)
                {
                    iMsd = iMax - iMin;
                    e.Row.Cells[i + 2].Text = iMsd.ToString();
                }
                else
                {

                }

                e.Row.Cells[i].Text = (e.Row.Cells[i].Text == "0") ? "" : e.Row.Cells[i].Text;
                e.Row.Cells[i + 1].Text = (e.Row.Cells[i + 1].Text == "0") ? "" : e.Row.Cells[i + 1].Text;
                e.Row.Cells[i + 2].Text = (e.Row.Cells[i + 2].Text == "0") ? "" : e.Row.Cells[i + 2].Text;

                if (e.Row.Cells[i].Text == "-")
                {
                    e.Row.Cells[i].Text = "0";
                }

                if (e.Row.Cells[i + 1].Text == "-")
                {
                    e.Row.Cells[i + 1].Text = "0";
                }

                if (e.Row.Cells[i + 2].Text == "-")
                {
                    e.Row.Cells[i + 2].Text = "0";
                }

                j++;
            }



            //
            try
            {

            }
            catch
            {

            }
            //
            #endregion
            //
            



            if (e.Row.Cells[7].Text != "0")
            {
                HyperLink lb = new HyperLink();


                lb.Text = e.Row.Cells[7].Text;
                e.Row.Cells[7].Controls.Add((Control)lb);
                e.Row.Cells[7].Font.Bold = true;

                //  sURL = "rptDoctorCategory.aspx?div=" + ddlDivision.SelectedValue + "&sf_name=" + e.Row.Cells[2].Text + "&cat_code=" + dsSalesForce.Tables[0].Columns[i] + "&type=" + rdoType.SelectedValue.ToString() + "&sf_code=" + e.Row.Cells[1].Text;

                sURL = "Visit_Month_Vertical_Wise_Report_Cat_Zoom.aspx?sfcode=" + dtrowClr.Rows[indx][1].ToString() + "&FMnth=" + FMonth + "&FYear=" + FYear + "&TMonth=" + e.Row.Cells[6].Text + "&TYear=" + dtrowClr.Rows[indx][5].ToString() + "&mode=" + 6 + "&sf_name=" +dtrowClr.Rows[indx][2].ToString() ;
                lb.Attributes["onclick"] = "javascript:window.open('" + sURL + "',null,'resizable=yes,toolbar=no,menubar=no,scrollbars=1,status=no,width=500,height=600,left=0,top=0');";
                lb.NavigateUrl = "#";
            }

            //string id = e.Row.Cells[1].Text;
            //if (indx < dtrowClr.Rows.Count-1)

            //{
            //    if (dtrowClr.Rows[indx + 1][1].ToString() != e.Row.Cells[1].Text.ToString())
            //    {

            //    }
            //    else
            //    {
            //        e.Row.Cells[1].Text = "";
            //    }

            //}


            //if (e.Row.Cells[1].Text == id)
            //{

            //    e.Row.Cells[1].Text = "";
            //    e.Row.Cells[2].Text = "";
            //    e.Row.Cells[3].Text = "";
            //    e.Row.Cells[4].Text = "";
            //    e.Row.Cells[4].Text = "";
            //    e.Row.Cells[5].Text = "";
            //}

            Reporting1 = dtrowClr.Rows[indx][0].ToString();
          
            Reporting3 = dtrowClr.Rows[indx][2].ToString();
            Reporting4 = dtrowClr.Rows[indx][3].ToString();
            Reporting5 = dtrowClr.Rows[indx][4].ToString();
           




            e.Row.Cells[1].Wrap = false;
            e.Row.Cells[2].Wrap = false;
            e.Row.Cells[3].Wrap = false;
            e.Row.Cells[4].Wrap = false;
            e.Row.Cells[5].Wrap = false;
            e.Row.Cells[6].Wrap = false;
            e.Row.Cells[7].Wrap = false;
            e.Row.Cells[8].Wrap = false;
            e.Row.Cells[9].Wrap = false;

        }
        //
        #region merge columns

        #endregion
        //
    }
    #endregion
}