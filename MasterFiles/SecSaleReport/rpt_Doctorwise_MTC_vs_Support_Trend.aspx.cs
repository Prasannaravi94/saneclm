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

public partial class MasterFiles_SecSaleReport_rpt_Doctorwise_MTC_vs_Support_Trend : System.Web.UI.Page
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
    string subname = string.Empty;
    DataSet dsSub = new DataSet();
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
            sub_code = Request.QueryString["subcode"].ToString();
            subname = Request.QueryString["subname"].ToString();
            SalesForce sf = new SalesForce();
            string strFrmMonth = sf.getMonthName(Month.Trim());
            lblHead.Text = "Doctorwise MTC vs Support Trend Report For " + strFrmMonth + " " + Year;
            LblForceName.Text =  strFieledForceName + " - " + sf_code + " - " + subname + " Division";
            SubDivision sb = new SubDivision();
            
            FillReport();
        }

    }
    private void FillReport()
    {
        int cmonth = Convert.ToInt32(Month);
        int cyear = Convert.ToInt32(Year);


        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        string sProc_Name = "";
        if (sub_code == "1")
        {
            sProc_Name = "Doctorwise_MTC_vs_Support_Trend_v5a";
        }
        else
        {
            sProc_Name = "Doctorwise_MTC_vs_Support_Trend_v5";
        }
        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@msf_code", sf_code);
        if (sub_code != "1")
        {
            cmd.Parameters.AddWithValue("@subdiv", sub_code);
        }
        cmd.Parameters.AddWithValue("@month", cmonth);
        cmd.Parameters.AddWithValue("@year", cyear);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        dtrowClr1 = dsts.Tables[0].Copy();

        dsts.Tables[0].Columns.RemoveAt(14);
        dsts.Tables[0].Columns.RemoveAt(5);
        dsts.Tables[0].Columns.RemoveAt(2);
        dsts.Tables[0].Columns.RemoveAt(1);
       
        dtrowClr = dsts.Tables[0].Copy();
        dtrowClr.Rows.Add();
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

            //Creating a table cell object
            TableCell objtablecell = new TableCell();

            #region Merge cells

            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "Sl No", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "Doctor Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "Category", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "Potential Value", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "Avg MTC", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "Avg Support", "#0097AC", true);


            int cmonth1 = Convert.ToInt32(Month);
            int cyear1 = Convert.ToInt32(Year);

            ViewState["cmonth"] = cmonth1;
            ViewState["cyear"] = cyear1;
            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            GridViewRow objgridviewrow3 = new GridViewRow(3, 0, DataControlRowType.Header, DataControlRowState.Insert);
            SecSale ss = new SecSale();
           

            TableCell objtablecell2 = new TableCell();
            TableCell objtablecell3 = new TableCell();

            
            AddMergedCells(objgridviewrow, objtablecell, 0, 6, "Surplus / DEficit", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "LAST MONTH - 6", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "LAST MONTH - 5", "##FFD580", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "LAST MONTH - 4", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "LAST MONTH - 3", "##FFD580", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "LAST MONTH - 2", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "LAST MONTH - 1", "##FFD580", false);

            AddMergedCells(objgridviewrow, objtablecell, 0, 6, "Support", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "LAST MONTH - 6", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "LAST MONTH - 5", "##FFD580", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "LAST MONTH - 4", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "LAST MONTH - 3", "##FFD580", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "LAST MONTH - 2", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "LAST MONTH - 1", "##FFD580", false);

            AddMergedCells(objgridviewrow, objtablecell, 0, 6, "MTC", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "LAST MONTH - 6", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "LAST MONTH - 5", "##FFD580", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "LAST MONTH - 4", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "LAST MONTH - 3", "##FFD580", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "LAST MONTH - 2", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "LAST MONTH - 1", "##FFD580", false);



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

            
            

            double tqty1 = 0, tqty2 = 0;

            //AVERAGE MTC

            for (int i = 18; i <= 23; i++)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    if (e.Row.Cells[i].Text != "&nbsp;" && e.Row.Cells[i].Text != "0" && e.Row.Cells[i].Text != "-" && e.Row.Cells[i].Text != "" && e.Row.Cells[i].Text != null)
                    {
                        tqty2 = tqty2 + Convert.ToInt32(e.Row.Cells[i].Text);
                    }

                }
                int x = 4;

                e.Row.Cells[x].Text = Math.Round((tqty2 / 6), 2).ToString();
                dtrowClr.Rows[indx][x] = tqty2 / 6;

            }

            //AVERAGE SUPPORT

            for (int i = 12; i < 18; i++)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    if (e.Row.Cells[i].Text != "&nbsp;" && e.Row.Cells[i].Text != "0" && e.Row.Cells[i].Text != "-" && e.Row.Cells[i].Text != "")
                    {
                        tqty1 = tqty1 + Convert.ToInt32(e.Row.Cells[i].Text);
                    }

                }
                int x = 5;

                e.Row.Cells[x].Text = Math.Round((tqty1 / 6),2).ToString();
                dtrowClr.Rows[indx][x] = tqty1 / 6;

            }

            //SURPLUS / DEFICIT

            int s1 = 0, s2 = 0, s3 = 0, s4 = 0, s5 = 0, s6 = 0;

            for (int i = 12; i < 24; i+=6)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    if (e.Row.Cells[i].Text != "&nbsp;" && e.Row.Cells[i].Text != "0" && e.Row.Cells[i].Text != "-" && e.Row.Cells[i].Text != "")
                    {
                        s1 = -s1+Convert.ToInt32(e.Row.Cells[i].Text) ;
                    }
                    if (e.Row.Cells[i+1].Text != "&nbsp;" && e.Row.Cells[i+1].Text != "0" && e.Row.Cells[i+1].Text != "-" && e.Row.Cells[i+1].Text != "")
                    {
                        s2 = -s2 + Convert.ToInt32(e.Row.Cells[i+1].Text);
                    }
                    if (e.Row.Cells[i + 2].Text != "&nbsp;" && e.Row.Cells[i + 2].Text != "0" && e.Row.Cells[i + 2].Text != "-" && e.Row.Cells[i + 2].Text != "")
                    {
                        s3 = -s3 + Convert.ToInt32(e.Row.Cells[i + 2].Text);
                    }
                    if (e.Row.Cells[i + 3].Text != "&nbsp;" && e.Row.Cells[i + 3].Text != "0" && e.Row.Cells[i + 3].Text != "-" && e.Row.Cells[i + 3].Text != "")
                    {
                        s4 = -s4 + Convert.ToInt32(e.Row.Cells[i + 3].Text);
                    }
                    if (e.Row.Cells[i + 4].Text != "&nbsp;" && e.Row.Cells[i + 4].Text != "0" && e.Row.Cells[i + 4].Text != "-" && e.Row.Cells[i + 4].Text != "")
                    {
                        s5 = -s5 + Convert.ToInt32(e.Row.Cells[i + 4].Text);
                    }
                    if (e.Row.Cells[i + 5].Text != "&nbsp;" && e.Row.Cells[i + 5].Text != "0" && e.Row.Cells[i + 5].Text != "-" && e.Row.Cells[i + 5].Text != "")
                    {
                        s6 = -s6 + Convert.ToInt32(e.Row.Cells[i + 5].Text);
                    }


                }
                int x = 6;

                e.Row.Cells[x].Text = (-1*s1).ToString();
                dtrowClr.Rows[indx][x] = -1*s1;

                e.Row.Cells[x+1].Text = (-1*s2).ToString();
                dtrowClr.Rows[indx][x+1] = -1*s2;

                e.Row.Cells[x + 2].Text = (-1*s3).ToString();
                dtrowClr.Rows[indx][x + 2] = -1*s3;

                e.Row.Cells[x + 3].Text = (-1 * s4).ToString();
                dtrowClr.Rows[indx][x + 3] = -1 * s4;

                e.Row.Cells[x + 4].Text = (-1 * s5).ToString();
                dtrowClr.Rows[indx][x + 4] = -1 * s5;

                e.Row.Cells[x + 5].Text = (-1 * s6).ToString();
                dtrowClr.Rows[indx][x + 5] = -1 * s6;

               
            }

            //AVERAGE MTC COLOR

            if (Convert.ToDouble(e.Row.Cells[4].Text) < Convert.ToDouble(e.Row.Cells[5].Text))
            {
                e.Row.Cells[4].Attributes.Add("style", "background-color:	#FF6347;font-weight:normal;");
            }


            //GRAND TOTAL
            for (int l = 3, j = 0; l < e.Row.Cells.Count; l++)
            {
                if (e.Row.RowIndex == dtrowClr.Rows.Count - 1)
                {
                    e.Row.Cells[2].Text = "GRAND TOTAL";
                    double tx = Math.Round(Convert.ToDouble(dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString()),2);
                    e.Row.Cells[l].Text = tx.ToString(); // dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString();
                    e.Row.Cells[l].Attributes.Add("style", "color:red;font-weight:bold;");


                }
               
                    Double appl = (e.Row.Cells[l].Text == "") || (e.Row.Cells[l].Text == "&nbsp;") ? 0 : Convert.ToDouble(e.Row.Cells[l].Text);
                    Double pApplT = (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString());
                    dtrowClr.Rows[dtrowClr.Rows.Count - 1][l] = (Math.Round(pApplT,2) + Math.Round(appl,2)).ToString();
               

                j++;
            }


            // EMPTY CELLS

            for (int i = 0; i < e.Row.Cells.Count; i++)
            {
                if (e.Row.Cells[i].Text == "&nbsp;" || e.Row.Cells[i].Text == "0" || e.Row.Cells[i].Text == "-" || e.Row.Cells[i].Text == "")
                {
                    e.Row.Cells[i].Text = "-";
                }
            }


            e.Row.Cells[1].Wrap = false;
            e.Row.Cells[2].Wrap = false;


        }
           
       
    }



}