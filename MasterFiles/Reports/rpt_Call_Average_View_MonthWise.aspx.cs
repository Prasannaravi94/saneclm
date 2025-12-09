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

public partial class MasterFiles_Reports_rpt_Call_Average_View_MonthWise : System.Web.UI.Page
{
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
    DataSet dsFF = new DataSet();
    DataSet dsdoc = new DataSet();
    DataTable dtrowClr = new System.Data.DataTable();
    DataTable dtrowdt = new System.Data.DataTable();
    string sfCode = string.Empty;
    string sfname = string.Empty;
    string divcode = string.Empty;
    int iMonth = -1;
    int iYear = -1;
    string strMode = string.Empty;
    string chkMgr = string.Empty;
    string chkVacant = string.Empty;
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        divcode = Request.QueryString["div_Code"].ToString();
        sfCode = Request.QueryString["sf_code"].ToString();
        sfname = Request.QueryString["sf_name"].ToString();
        strMode = Request.QueryString["Mode"].ToString();
        chkMgr = Request.QueryString["chkMgr"].ToString();
        chkVacant = Request.QueryString["chkVacant"].ToString();

        iMonth = Convert.ToInt32(Request.QueryString["frm_month"].ToString());
        iYear = Convert.ToInt32(Request.QueryString["frm_year"].ToString());

        lblRegionName.Text = sfname;
        System.Globalization.DateTimeFormatInfo mfi = new System.Globalization.DateTimeFormatInfo();

        string strMonthName = mfi.GetMonthName(iMonth).ToString();
        lblMonth.Text = strMonthName;
        lblYear.Text = iYear.ToString();

         
        FillReport();
    }

    private void FillReport()
    {
         
        
        //
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        string sProc_Name = "";

           sProc_Name = "Call_Average_View";
         
       
        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(divcode));
        cmd.Parameters.AddWithValue("@Sf_code", sfCode);
        cmd.Parameters.AddWithValue("@Month", iMonth);
        cmd.Parameters.AddWithValue("@Year", iYear);
        cmd.Parameters.AddWithValue("@vacant", chkVacant);

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        dtrowClr = dsts.Tables[0].Copy();
        dsts.Tables[0].Columns.RemoveAt(7);

        GrdFixation.DataSource = dsts;
        GrdFixation.DataBind();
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
            TableCell objtablecell = new TableCell();
            #endregion
            //
            #region Merge cells


            AddMergedCells(objgridviewrow, objtablecell, 0, "S.No", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Field Force Name", "#0097AC", true);            
            AddMergedCells(objgridviewrow, objtablecell, 0, "HQ", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Designation", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Emp Code", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "DOJ", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Last DCR Date", "#0097AC", true);

            AddMergedCells(objgridviewrow, objtablecell, 0, "Dcr Sub.Days", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "No.of FWD", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "No.of NFWD", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Leave", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Holiday & Sunday", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "LDrs Seen", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Call Average", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Chmist Seen", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Call Avg", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Stockist Seen", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Call Avg", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "UnLDrs Seen", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Call Avg", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Remarks", "#0097AC", true);

            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);


            //objGridView.Controls[0].Controls.AddAt(1, objgridviewrow2);
            //lblHead.Text = "Month Wise Visit Details between : " + Convert.ToDateTime("01-" + ttlSpc[0].Substring(0, 2).ToString() + "-" + ttlSpc[0].Substring(3, 4).ToString()).ToString("MMMMM-yyyy")
            //    + " To " + Convert.ToDateTime("01-" + ttlSpc[ttlSpc.Length - 1].Substring(0, 2).ToString() + "-" + ttlSpc[ttlSpc.Length - 1].Substring(3, 4).ToString()).ToString("MMMMM-yyyy");

            //Lastly add the gridrow object to the gridview object at the 0th position
            //Because, the header row position is 0.   
           // objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);
            //objGridView.Controls[0].Controls.AddAt(1, objgridviewrow2);
            //objGridView.Controls[0].Controls.AddAt(2, objgridviewrow3);
            //
            #endregion
            //
        }
    }
    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        objtablecell.ColumnSpan = colspan;
        //if ((colspan == 0) && bRowspan)
        //{
        //    objtablecell.RowSpan = 2;
        //}
        objtablecell.Style.Add("background-color", backcolor);
        objtablecell.Style.Add("border-color", "black");
        objtablecell.Style.Add("color", "white");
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
             
            string FWDays = e.Row.Cells[8].Text;
            string DrSeen = e.Row.Cells[12].Text;
            string ChemSeen = e.Row.Cells[14].Text;
            string StkSeen = e.Row.Cells[16].Text;
            string UnLstDrSeen = e.Row.Cells[18].Text;
            int fwDaysValue;
            int drSeenValue;
            int chemSeenValue;
            int StkSeenValue;
            int UnlstSeenValue;
            if (int.TryParse(FWDays, out fwDaysValue) && int.TryParse(DrSeen, out drSeenValue))
            {
                // Perform the division and handle possible division by zero
                if (fwDaysValue != 0)
                {
                    e.Row.Cells[13].Text = (drSeenValue / (double)fwDaysValue).ToString("F2"); // You can use "F2" for formatting to 2 decimal places
                }
                else
                {
                    e.Row.Cells[13].Text = "";
                }
            }
            if (int.TryParse(FWDays, out fwDaysValue) && int.TryParse(ChemSeen, out chemSeenValue))
            {
                // Perform the division and handle possible division by zero
                if (fwDaysValue != 0)
                {
                    e.Row.Cells[15].Text = (chemSeenValue / (double)fwDaysValue).ToString("F2"); // You can use "F2" for formatting to 2 decimal places
                }
                else
                {
                    e.Row.Cells[15].Text = "";
                }
            }
            if (int.TryParse(FWDays, out fwDaysValue) && int.TryParse(StkSeen, out StkSeenValue))
            {
                // Perform the division and handle possible division by zero
                if (fwDaysValue != 0)
                {
                    e.Row.Cells[17].Text = (StkSeenValue / (double)fwDaysValue).ToString("F2"); // You can use "F2" for formatting to 2 decimal places
                }
                else
                {
                    e.Row.Cells[17].Text = "";
                }
            }
            if (int.TryParse(FWDays, out fwDaysValue) && int.TryParse(UnLstDrSeen, out UnlstSeenValue))
            {
                // Perform the division and handle possible division by zero
                if (fwDaysValue != 0)
                {
                    e.Row.Cells[19].Text = (UnlstSeenValue / (double)fwDaysValue).ToString("F2"); // You can use "F2" for formatting to 2 decimal places
                }
                else
                {
                    e.Row.Cells[19].Text = "";
                }
            }
            if (e.Row.Cells[20].Text == "Click Here")
            {
                string sf_code = dtrowClr.Rows[indx][7].ToString();
                HyperLink hLink = new HyperLink();
                hLink.Text = e.Row.Cells[20].Text;
                hLink.Attributes.Add("class", "btnLstDr");
                 
                hLink.Attributes.Add("onClick", "showModalPopUp('" + sfname + "','" + sf_code + "','" + iYear + "','" + iMonth + "',0)"); // Chemist Active Code
                 
                hLink.ToolTip = "Click here";
                hLink.Attributes.Add("style", "cursor:pointer");
                hLink.Font.Underline = true;
                hLink.ForeColor = System.Drawing.Color.Blue;
                e.Row.Cells[20].Controls.Add(hLink);
                e.Row.Cells[20].Attributes.Add("align", "center");
            }
            for (int l = 6, j = 0; l < e.Row.Cells.Count; l++)
            {
                e.Row.Cells[l].Attributes.Add("style", "text-align:center;");

                if (e.Row.Cells[l].Text == "0")
                {
                    e.Row.Cells[l].Text = "";
                }               

               // l += 1;
            }
            #endregion
            //
            int serialNumber = e.Row.RowIndex + 1; // Adding 1 to start from 1
            e.Row.Cells[0].Text = serialNumber.ToString();
            e.Row.Cells[1].Wrap = false;
            e.Row.Cells[2].Wrap = false;
            e.Row.Cells[3].Wrap = false;
        }
    }

   
    
}