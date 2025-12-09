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

public partial class MasterFiles_SecSaleReport_rpt_divisionwise_mtc_vs_support : System.Web.UI.Page
{
    DataSet dsDoctor = null;
    string sf_code = string.Empty;
    string sf_type = string.Empty;
    string Month = string.Empty;
    string Year = string.Empty;
    string div_code = string.Empty;
    DataSet dsSalesForce = null;
    DataSet dsDoc = null;
    DataSet dsSal = new DataSet();
    string strFieledForceName = string.Empty;
    DataTable dtrowClr = new System.Data.DataTable();
    DataTable dtrowClr1 = new System.Data.DataTable();
    SalesForce dcrdoc = new SalesForce();
    DataSet dsSecSales = new DataSet();
    string sub_code = string.Empty;
    DataSet dsSub = new DataSet();
    DataTable dtsf_code = new DataTable();
    DataSet dsmgrsf = new DataSet();
    string hq = string.Empty;
    string hqcode = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            div_code = Session["div_code"].ToString();
            sf_type = Session["sf_type"].ToString();
            sf_code = Request.QueryString["sf_code"].ToString();
            Month = Request.QueryString["Frm_Month"].ToString();
            Year = Request.QueryString["Frm_year"].ToString();
            strFieledForceName = Request.QueryString["sf_name"].ToString();
            hq = Request.QueryString["hq"].ToString();
            hqcode = Request.QueryString["hqcode"].ToString();
            SalesForce sf = new SalesForce();
            string strFrmMonth = sf.getMonthName(Month.Trim());
            lblHead.Text = "Divisionwise MTC vs Support Report For " + strFrmMonth + " " + Year;
            LblForceName.Text = hq + " - " + strFieledForceName + " Division";
            SubDivision sb = new SubDivision();
            if (sf_code.Trim() == "admin")
            {
                if (div_code == "2")
                {
                    sub_code = "59";
                }
            }
            else
            {
                dsSub = sb.getSub_sf(sf_code);
                if (dsSub.Tables[0].Rows.Count > 0)
                {
                    sub_code = dsSub.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                    sub_code = sub_code.Remove(sub_code.Length - 1);
                }
            }
            FillReport();
        }

    }
    private void FillReport()
    {
        int cmonth = Convert.ToInt32(Month);
        int cyear = Convert.ToInt32(Year);
        SalesForce sf1 = new SalesForce();
       

        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        string sProc_Name = "";
        if (sf_code == "1")
        {
            sProc_Name = "divisionwise_mtc_vs_support_v5a";
        }
        else
        {
            sProc_Name = "divisionwise_mtc_vs_support_v5";
        }
        
        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@hq", hqcode);
        if (sf_code != "1")
        {
            cmd.Parameters.AddWithValue("@msf_code", sf_code);
        }
        //cmd.Parameters.AddWithValue("@subdiv", sub_code);
        cmd.Parameters.AddWithValue("@month", cmonth);
        cmd.Parameters.AddWithValue("@year", cyear);
        //cmd.Parameters.AddWithValue("@Mgr_Codes", dtsf_code);

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        dtrowClr1 = dsts.Tables[0].Copy();

        //dsts.Tables[0].Columns.RemoveAt(9);
        dsts.Tables[0].Columns.RemoveAt(1);

        dtrowClr = dsts.Tables[0].Copy();

        GrdFixation.DataSource = dtrowClr;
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
            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            GridViewRow objgridviewrow3 = new GridViewRow(3, 0, DataControlRowType.Header, DataControlRowState.Insert);

            //Creating a table cell object
            TableCell objtablecell = new TableCell();
            TableCell objtablecell2 = new TableCell();
            TableCell objtablecell3 = new TableCell();

            #region Merge cells

            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "Sl No", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "Doctor NAme", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "Category", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "DOB", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "DOA", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "MTC", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "SEC", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "SURPLUS / DEFICIT", "#0097AC", true);
           

            AddMergedCells(objgridviewrow, objtablecell, 0, 3, "TOTAL", "#0097AC", true);
            AddMergedCells(objgridviewrow2, objtablecell2, 2, 1, "MR", "#0097AC", true);
            AddMergedCells(objgridviewrow2, objtablecell2, 2, 1, "MGR", "#0097AC", true);
            AddMergedCells(objgridviewrow2, objtablecell2, 2, 1, "CRM", "#0097AC", true);



            int cmonth1 = Convert.ToInt32(Month);
            int cyear1 = Convert.ToInt32(Year);

            ViewState["cmonth"] = cmonth1;
            ViewState["cyear"] = cyear1;
   
            SecSale ss = new SecSale();

            int a = 1;
            //for (int j = 1; j <= 3 ; j++)
            //{


            //    int iColSpan = 0;


            //    dsmgrsf = (DataSet)ViewState["dsmgrsf"];

            //    for (int w = 0; w < dsmgrsf.Tables[0].Rows.Count; w++)
            //    {
            //        int iCnt = 0;
            //        iColSpan = ((dsmgrsf.Tables[0].Rows.Count)) * 2;

            //        AddMergedCells(objgridviewrow2, objtablecell2, 2,1, dsmgrsf.Tables[0].Rows[w]["sf_Designation_Short_Name"].ToString(), "#0097AC", false);


            //    }
            //    AddMergedCells(objgridviewrow2, objtablecell2, 2, 1, "CRm", "#0097AC", false);
            //    AddMergedCells(objgridviewrow, objtablecell,0, 3, "week" + a, "#0097AC", true);
            //    a++;
            //}

            AddMergedCells(objgridviewrow, objtablecell, 0, 3, "Week 1", "#0097AC", true);
            AddMergedCells(objgridviewrow2, objtablecell2, 2, 1, "MR", "#0097AC", true);
            AddMergedCells(objgridviewrow2, objtablecell2, 2, 1, "MGR", "#0097AC", true);
            AddMergedCells(objgridviewrow2, objtablecell2, 2, 1, "CRM", "#0097AC", true);

            AddMergedCells(objgridviewrow, objtablecell, 0, 3, "Week 2", "#0097AC", true);
            AddMergedCells(objgridviewrow2, objtablecell2, 2, 1, "MR", "#0097AC", true);
            AddMergedCells(objgridviewrow2, objtablecell2, 2, 1, "MGR", "#0097AC", true);
            AddMergedCells(objgridviewrow2, objtablecell2, 2, 1, "CRM", "#0097AC", true);

            AddMergedCells(objgridviewrow, objtablecell, 0, 3, "Week 3", "#0097AC", true);
            AddMergedCells(objgridviewrow2, objtablecell2, 2, 1, "MR", "#0097AC", true);
            AddMergedCells(objgridviewrow2, objtablecell2, 2, 1, "MGR", "#0097AC", true);
            AddMergedCells(objgridviewrow2, objtablecell2, 2, 1, "CRM", "#0097AC", true);

            AddMergedCells(objgridviewrow, objtablecell, 0, 3, "Week 4", "#0097AC", true);
            AddMergedCells(objgridviewrow2, objtablecell2, 2, 1, "MR", "#0097AC", true);
            AddMergedCells(objgridviewrow2, objtablecell2, 2, 1, "MGR", "#0097AC", true);
            AddMergedCells(objgridviewrow2, objtablecell2, 2, 1, "CRM", "#0097AC", true);


            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);
            objGridView.Controls[0].Controls.AddAt(1, objgridviewrow2);
            objGridView.Controls[0].Controls.AddAt(2, objgridviewrow3);
            #endregion
        }
    }
    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int rowspan, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        objtablecell.ColumnSpan = colspan;
        objtablecell.RowSpan = rowspan;

        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objgridviewrow.Cells.Add(objtablecell);
    }

    protected void GrdFixation_RowDataBound(object sender, GridViewRowEventArgs e)
    {


        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;

            //surplus/ deficit Calculation

            int tqty1 = 0;
            for (int i = 5; i < 7; i++)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    if (e.Row.Cells[i].Text != "&nbsp;" && e.Row.Cells[i].Text != "0" && e.Row.Cells[i].Text != "-" && e.Row.Cells[i].Text != "")
                    {
                        tqty1 = -tqty1 + Convert.ToInt32(e.Row.Cells[i].Text);
                    }

                }
                int x = 7;
                if (tqty1 != 0)
                {
                    e.Row.Cells[x].Text = tqty1.ToString();
                    dtrowClr.Rows[indx][x] = tqty1;
                }

            }
      }

           // e.Row.Cells[1].Wrap = true;
           // e.Row.Cells[2].Wrap = true;


          


    }



}