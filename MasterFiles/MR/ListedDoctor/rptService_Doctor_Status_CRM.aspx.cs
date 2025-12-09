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
using DBase_EReport;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Text;

public partial class MasterFiles_MR_ListedDoctor_rptService_Doctor_Status_CRM : System.Web.UI.Page
{
    #region
    string div_code = string.Empty;
    DataSet dsSecSales = null;
    DataSet dsSale = null;
    DataSet dsState = new DataSet();
    DataSet dsReport = null;
    string state_code = string.Empty;
    string sf_code = string.Empty;
    int FMonth = -1;
    int FYear = -1;
    int TMonth = -1;
    int TYear = -1;
    int stock_code = -1;
    int iDay = -1;
    DateTime SelDate;
    string sDate = string.Empty;
    string sf_name = string.Empty;
    int rpttype = -1;
    DataSet dssf = null;
    DataSet dsStock = null;
    DataSet dsRate = new DataSet();

    DataSet dsSub = null;
    string sub_code = string.Empty;

    string Month = string.Empty;
    string Year = string.Empty;
    string sfName = string.Empty;

    DataSet dsDeisg = new DataSet();

    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        sf_code = Request.QueryString["sf_code"].ToString();
        Month = Request.QueryString["Month"].ToString();
        Year = Request.QueryString["Year"].ToString();
        sfName = Request.QueryString["S_Name"].ToString();

        if (!Page.IsPostBack)
        {
            // strFieledForceName = Request.QueryString["Sf_Name"].ToString();   
            SalesForce sf = new SalesForce();
            string strFrmMonth = sf.getMonthName(Month.Trim());
            // string strToMonth = sf.getMonthName(Year.Trim());
            lblHead.Text = "Doctorwise Service Detail " + strFrmMonth + " " + Year;
            LblForceName.Text = "Field Force Name : " + sfName;
            // // lblstock.Text = "Stockist Name : " + "<span style='font-weight: bold;color:Red;'> " + StName + "</span>";
            // FillReport();

            FillReport_1();
        }
    }

    private void FillReport_1()
    {

        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        string sProc_Name = "";

        SecSale ss = new SecSale();
        // dsDeisg = ss.GetDesignation_Head_CRM(div_code);

        sProc_Name = "SP_Get_Designation_CRM";
        SqlCommand cmd1 = new SqlCommand(sProc_Name, con);
        cmd1.CommandType = CommandType.StoredProcedure;
        cmd1.Parameters.AddWithValue("@Div_Code", div_code);
        SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
        da1.Fill(dsDeisg);

        if (sf_code.Contains("MGR"))
        {
            // sProc_Name = "SP_Get_Productwise_Chemists_DetailRpt";
            sProc_Name = "SP_Get_ApprovalPending_Status_CRM";
            SqlCommand cmd = new SqlCommand(sProc_Name, con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
            cmd.Parameters.AddWithValue("@Sf_Code", sf_code);
            cmd.Parameters.AddWithValue("@Month", Month);
            cmd.Parameters.AddWithValue("@Year", Year);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet dsts = new DataSet();
            da.Fill(dsts);
            dsts.Tables[0].Columns.Remove("Sf_Code");
            dsts.Tables[0].Columns.Remove("ListedDrCode");
            dsts.Tables[0].Columns.Remove("Created_Date");
            dsts.Tables[0].Columns.Remove("Crm_Mgr");
            dsts.Tables[0].Columns.Remove("LM_Status");
            dsts.Tables[0].Columns.Remove("Reporting_To");
            GrdDoctor.DataSource = dsts;
            GrdDoctor.DataBind();
        }
        else if (sf_code == "admin")
        {
            sProc_Name = "SP_Get_ApprovalPending_Status_CRM";
            SqlCommand cmd = new SqlCommand(sProc_Name, con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
            cmd.Parameters.AddWithValue("@Sf_Code", sf_code);
            cmd.Parameters.AddWithValue("@Month", Month);
            cmd.Parameters.AddWithValue("@Year", Year);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet dsts = new DataSet();
            da.Fill(dsts);
            dsts.Tables[0].Columns.Remove("Sf_Code");
            dsts.Tables[0].Columns.Remove("ListedDrCode");
            dsts.Tables[0].Columns.Remove("Created_Date");
            dsts.Tables[0].Columns.Remove("Crm_Mgr");
            dsts.Tables[0].Columns.Remove("LM_Status");
            dsts.Tables[0].Columns.Remove("Reporting_To");
            GrdDoctor.DataSource = dsts;
            GrdDoctor.DataBind();
        }
        else
        {
            sProc_Name = "SP_Get_ApprovalPending_Status_CRM";
            SqlCommand cmd = new SqlCommand(sProc_Name, con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
            cmd.Parameters.AddWithValue("@Sf_Code", sf_code);
            cmd.Parameters.AddWithValue("@Month", Month);
            cmd.Parameters.AddWithValue("@Year", Year);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet dsts = new DataSet();
            da.Fill(dsts);
            dsts.Tables[0].Columns.Remove("Sf_Code");
            dsts.Tables[0].Columns.Remove("ListedDrCode");
            dsts.Tables[0].Columns.Remove("Created_Date");
            dsts.Tables[0].Columns.Remove("Crm_Mgr");
            dsts.Tables[0].Columns.Remove("LM_Status");
            dsts.Tables[0].Columns.Remove("Reporting_To");
            GrdDoctor.DataSource = dsts;
            GrdDoctor.DataBind();
        }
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

            // GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);

            //Creating a table cell object
            TableCell objtablecell = new TableCell();

            #region Merge cells

            AddMergedCells(objgridviewrow, objtablecell, 0, "S.No", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Employee Code", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "FieldForce Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Designation", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "HQ", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Doctor Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Doctor HQ", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Service Given", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Service Amount(in Rs/-)", "#0097AC", true);

            if (dsDeisg.Tables[0].Rows.Count > 0)
            {
                for (int k = 0; k < dsDeisg.Tables[0].Rows.Count; k++)
                {
                    TableCell objtablecell2 = new TableCell();
                    TableCell objtablecell3 = new TableCell();

                    AddMergedCells(objgridviewrow, objtablecell, 0, dsDeisg.Tables[0].Rows[k]["Designation_Short_Name"].ToString(), "#0097AC", true);

                    //  AddMergedCells(objgridviewrow2, objtablecell2, 0, dsDeisg.Tables[0].Rows[k]["Designation_Short_Name"].ToString(), "#0097AC", false);

                }
            }

            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);
            // objGridView.Controls[0].Controls.AddAt(1, objgridviewrow2);
            #endregion
        }

    }
    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        //objtablecell.ColumnSpan = colspan;
        //if ((colspan == 0) && bRowspan)
        //{
        //    objtablecell.RowSpan = 1;
        //}
        objtablecell.Style.Add("background-color", backcolor);
        objtablecell.Style.Add("color", "white");
        objtablecell.Style.Add("border-color", "black");
        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objgridviewrow.Cells.Add(objtablecell);
    }

    protected void gvMyDayPlan_OnDataBound(object sender, GridViewRowEventArgs e)
    {

        for (int rowIndex = GrdDoctor.Rows.Count - 2; rowIndex >= 0; rowIndex--)
        {
            GridViewRow gvRow = GrdDoctor.Rows[rowIndex];
            GridViewRow gvPreviousRow = GrdDoctor.Rows[rowIndex + 1];
            for (int cellCount = 0; cellCount < gvRow.Cells.Count; cellCount++)
            {
                if (gvRow.Cells[1].Text ==
                                    gvPreviousRow.Cells[1].Text)
                {
                    if (gvPreviousRow.Cells[1].RowSpan < 2)
                    {
                        gvRow.Cells[1].RowSpan = 2;
                        gvRow.Cells[2].RowSpan = 2;
                        gvRow.Cells[3].RowSpan = 2;
                        gvRow.Cells[4].RowSpan = 2;
                    }
                    else
                    {
                        gvRow.Cells[1].RowSpan =
                            gvPreviousRow.Cells[1].RowSpan + 1;
                        gvRow.Cells[2].RowSpan =
                           gvPreviousRow.Cells[2].RowSpan + 1;
                        gvRow.Cells[3].RowSpan =
                           gvPreviousRow.Cells[3].RowSpan + 1;
                        gvRow.Cells[4].RowSpan =
                           gvPreviousRow.Cells[4].RowSpan + 1;
                    }
                    gvPreviousRow.Cells[1].Visible = false;
                    gvPreviousRow.Cells[2].Visible = false;
                    gvPreviousRow.Cells[3].Visible = false;
                    gvPreviousRow.Cells[4].Visible = false;
                }

            }

        }

        for (int i = 0; i < GrdDoctor.Rows.Count; i++)
        {
            GridViewRow gvRow = GrdDoctor.Rows[i];

            for (int cellCount = 0; cellCount < gvRow.Cells.Count; cellCount++)
            {
                gvRow.Cells[cellCount].Style.Add("font-size", "11px");

                if (gvRow.Cells[cellCount].Text == "Approved")
                {
                    // gvRow.Cells[cellCount].ForeColor = System.Drawing.Color.Blue;

                    gvRow.Cells[cellCount].Style.Add("color", "#36af17");
                    gvRow.Cells[cellCount].Font.Bold = true;
                }
                else if (gvRow.Cells[cellCount].Text.Contains("Pending"))
                {
                    //  gvRow.Cells[cellCount].Style.Add("color", "#36af17");

                    if (cellCount != gvRow.Cells.Count - 1)
                    {
                        gvRow.Cells[cellCount].Style.Add("font-size", "10px");
                        gvRow.Cells[cellCount].ForeColor = System.Drawing.Color.Red;
                        gvRow.Cells[cellCount].Font.Bold = true;
                    }
                }
            }
        }

    }

}