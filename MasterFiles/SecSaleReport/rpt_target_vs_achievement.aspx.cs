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

public partial class MasterFiles_SecSaleReport_rpt_target_vs_achievement : System.Web.UI.Page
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
            SalesForce sf = new SalesForce();
            string strFrmMonth = sf.getMonthName(Month.Trim());
            lblHead.Text = "Target vs Achievement Report For " + strFrmMonth + " " + Year;
            LblForceName.Text = "Field Force Name : " + strFieledForceName;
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


        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        string sProc_Name = "";

        sProc_Name = "target_vs_achievement_quality_sj";
        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@msf_code", sf_code);
        cmd.Parameters.AddWithValue("@subdiv", sub_code);
        cmd.Parameters.AddWithValue("@month", cmonth);
        cmd.Parameters.AddWithValue("@year", cyear);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        dtrowClr1 = dsts.Tables[0].Copy();

        dsts.Tables[0].Columns.RemoveAt(10);
       // dsts.Tables[0].Columns.RemoveAt(9);
        //dsts.Tables[0].Columns.RemoveAt(8);
        dsts.Tables[0].Columns.RemoveAt(7);
        dsts.Tables[0].Columns.RemoveAt(6);
        dsts.Tables[0].Columns.RemoveAt(3);
        dsts.Tables[0].Columns.RemoveAt(2);
        dsts.Tables[0].Columns.RemoveAt(1);

        dtrowClr = dsts.Tables[0].Copy();

        GrdFixation.DataSource = dsts.Tables[0]; ;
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

            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "#", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "Group Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "Product Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "Rate", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "MTC Total", "#0097AC", true);


            int cmonth1 = Convert.ToInt32(Month);
            int cyear1 = Convert.ToInt32(Year);

            ViewState["cmonth"] = cmonth1;
            ViewState["cyear"] = cyear1;
            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            GridViewRow objgridviewrow3 = new GridViewRow(3, 0, DataControlRowType.Header, DataControlRowState.Insert);
            SecSale ss = new SecSale();

            int mon = Convert.ToInt16(Month);
            Year = Request.QueryString["Frm_year"].ToString();

            TableCell objtablecell2 = new TableCell();
            TableCell objtablecell3 = new TableCell();
            if (mon != 1 && mon != 2)
            {

                for (int k = mon - 2; k <= mon; k++)
                {
                    string strFrmMonth = sf.getMonthName(k.ToString().Trim());

                    AddMergedCells(objgridviewrow, objtablecell, 0, 6, strFrmMonth + "-" + Year, "#0097AC", false);

                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Target", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Gross Primary", "##FFD580", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SRN", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Net Primary", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SEC", "##FFD580", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "closing", "##FFD580", false);

                }
            }
            else if (mon == 1)
            {
                int k = 11;
                    string strFrmMonth = sf.getMonthName(k.ToString().Trim());

                    AddMergedCells(objgridviewrow, objtablecell, 0, 6, strFrmMonth + "-" + Year, "#0097AC", false);

                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Target", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Gross Primary", "##FFD580", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SRN", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Net Primary", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SEC", "##FFD580", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "closing", "##FFD580", false);

                int i = 12;
                     string strFrmMonth1 = sf.getMonthName(i.ToString().Trim());

                    AddMergedCells(objgridviewrow, objtablecell, 0, 6, strFrmMonth1 + "-" + Year, "#0097AC", false);

                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Target", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Gross Primary", "##FFD580", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SRN", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Net Primary", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SEC", "##FFD580", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "closing", "##FFD580", false);

                int j = 1;
                    string strFrmMonth2 = sf.getMonthName(j.ToString().Trim());

                    AddMergedCells(objgridviewrow, objtablecell, 0, 6, strFrmMonth2 + "-" + Year, "#0097AC", false);

                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Target", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Gross Primary", "##FFD580", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SRN", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Net Primary", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SEC", "##FFD580", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "closing", "##FFD580", false);

            }

            else if (mon == 2)
            {
                int k = 12;
                string strFrmMonth = sf.getMonthName(k.ToString().Trim());

                AddMergedCells(objgridviewrow, objtablecell, 0, 6, strFrmMonth + "-" + Year, "#0097AC", false);

                AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Target", "#0097AC", false);
                AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Gross Primary", "##FFD580", false);
                AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SRN", "#0097AC", false);
                AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Net Primary", "#0097AC", false);
                AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SEC", "##FFD580", false);
                AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "closing", "##FFD580", false);

                int i = 1;
                string strFrmMonth1 = sf.getMonthName(i.ToString().Trim());

                AddMergedCells(objgridviewrow, objtablecell, 0, 6, strFrmMonth1 + "-" + Year, "#0097AC", false);

                AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Target", "#0097AC", false);
                AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Gross Primary", "##FFD580", false);
                AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SRN", "#0097AC", false);
                AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Net Primary", "#0097AC", false);
                AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SEC", "##FFD580", false);
                AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "closing", "##FFD580", false);

                int j = 2;
                string strFrmMonth2 = sf.getMonthName(j.ToString().Trim());

                AddMergedCells(objgridviewrow, objtablecell, 0, 6, strFrmMonth2 + "-" + Year, "#0097AC", false);

                AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Target", "#0097AC", false);
                AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Gross Primary", "##FFD580", false);
                AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SRN", "#0097AC", false);
                AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Net Primary", "#0097AC", false);
                AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SEC", "##FFD580", false);
                AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "closing", "##FFD580", false);
            }





            AddMergedCells(objgridviewrow, objtablecell, 0, 6, "QUArter total", "#0097AC", false);
            
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Target", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "order", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Net Primary", "#0097AC", false);
            
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SRN", "#0097AC", false);
           
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SEC", "##FFD580", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "closing", "##FFD580", false);
           // AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "REcall stock", "##FFD580", false);
           // AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Recall value", "##FFD580", false);

            AddMergedCells(objgridviewrow, objtablecell, 0, 1, "SURPLUS/DEFICIT", "#0097AC", false);
           // AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "qty", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "value", "#0097AC", false);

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
        //Grouping with category

        int RowSpan = 2;
        for (int i = GrdFixation.Rows.Count - 2; i >= 0; i--)
        {
            GridViewRow currRow = GrdFixation.Rows[i];
            GridViewRow prevRow = GrdFixation.Rows[i + 1];
            if (currRow.Cells[1].Text == prevRow.Cells[1].Text)
            {
                currRow.Cells[0].RowSpan = RowSpan;
                prevRow.Cells[0].Visible = false;
                currRow.Cells[1].RowSpan = RowSpan;
                prevRow.Cells[1].Visible = false;

                RowSpan++;
            }
            else
            {
                RowSpan = 2;
            }
        }

        //Total Quantity, Value, Recall calculation

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;
           // int k = dsSecSales.Tables[0].Rows.Count;

            #region Calculations


            int tqty1 = 0, tqty2 = 0, trec1 = 0; double trec2 = 0, surdef = 0;
            double tval1 = 0, tval2 = 0;

            if (e.Row.RowIndex != dtrowClr.Rows.Count - 1)
            {
                for (int i = 4; i < 29; i++)
                {
                    double rt = e.Row.Cells[3].Text == null || e.Row.Cells[3].Text == "" || e.Row.Cells[3].Text == "&nbsp;" || e.Row.Cells[3].Text == "-" ? 0 : Convert.ToDouble(e.Row.Cells[3].Text);
                    double cl = e.Row.Cells[i].Text == null || e.Row.Cells[i].Text == "" || e.Row.Cells[i].Text == "&nbsp;" || e.Row.Cells[i].Text == "-" ? 0 : Convert.ToDouble(e.Row.Cells[i].Text);
                    double ii = rt * cl;
                    e.Row.Cells[i].Text = ii.ToString();
                    dtrowClr.Rows[indx][i] = ii;
                }
            }








            //Subtotal name

            for (int i = 2; i < 3; i++)
            {
                if (e.Row.Cells[i].Text == "zzzz")
                {
                    e.Row.Cells[i].Text = "Sub Total";
                    e.Row.Cells[i].Attributes.Add("style", "color:##838383;font-weight:Bold;");
                }
            }

            //Total Calculation

            for (int i = 5, j = 0; i < e.Row.Cells.Count-7; i += 6)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    if (e.Row.Cells[i].Text != "&nbsp;" && e.Row.Cells[i].Text != "0" && e.Row.Cells[i].Text != "-" && e.Row.Cells[i].Text != "")
                    {
                        tqty1 = tqty1 + Convert.ToInt32(e.Row.Cells[i].Text);
                    }
                    if (e.Row.Cells[i + 2].Text != "&nbsp;" && e.Row.Cells[i + 2].Text != "0" && e.Row.Cells[i + 2].Text != "-")
                    {
                        tqty2 = tqty2 + Convert.ToInt32(e.Row.Cells[i + 2].Text);
                    }
                    if (e.Row.Cells[i+3].Text != "&nbsp;" && e.Row.Cells[i+3].Text != "0" && e.Row.Cells[i+3].Text != "-" && e.Row.Cells[i+3].Text != "")
                    {
                        tval1 = tval1 + (Convert.ToInt32(e.Row.Cells[i + 3].Text));
                    }
                    if (e.Row.Cells[i + 4].Text != "&nbsp;" && e.Row.Cells[i + 4].Text != "0" && e.Row.Cells[i + 4].Text != "-")
                    {
                        tval2 = tval2 + (Convert.ToInt32(e.Row.Cells[i + 4].Text));
                    }
                    if (e.Row.Cells[i + 5].Text != "&nbsp;" && e.Row.Cells[i + 5].Text != "0" && e.Row.Cells[i + 5].Text != "-")
                    {
                        trec1 = trec1 + Convert.ToInt32(e.Row.Cells[i + 5].Text);
                    }
                    //if (e.Row.Cells[i + 6].Text != "&nbsp;" && e.Row.Cells[i + 6].Text != "0" && e.Row.Cells[i + 6].Text != "-")
                    //{
                    //    trec2 = trec2 + (Convert.ToInt32(e.Row.Cells[i + 5].Text) - ( Convert.ToDouble(e.Row.Cells[i+4].Text) * 3));
                    //}

                  
                }
                int x = (e.Row.Cells.Count - 7);
                if (e.Row.RowIndex != dtrowClr.Rows.Count - 1)
                {
                    e.Row.Cells[x].Text = tqty1.ToString();
                    dtrowClr.Rows[indx][x] = tqty1;
                    //
                    e.Row.Cells[x + 3].Text = tqty2.ToString();
                    dtrowClr.Rows[indx][x + 3] = tqty2;
                    //
                    e.Row.Cells[x + 2].Text = tval1.ToString();
                    dtrowClr.Rows[indx][x + 2] = tval1;
                    //
                    e.Row.Cells[x + 4].Text = tval2.ToString();
                    dtrowClr.Rows[indx][x + 4] = tval2;
                    //
                    e.Row.Cells[x + 5].Text = trec1.ToString();
                    dtrowClr.Rows[indx][x + 5] = trec1;
                    //


                    trec2 = trec1 - (tval2 * 3);


                    //e.Row.Cells[x + 6].Text = trec2.ToString();
                    //dtrowClr.Rows[indx][x + 6] = trec2;
                    //
                    //if (e.Row.Cells[3].Text != "&nbsp;" &&  e.Row.Cells[3].Text != "-")
                    //{
                    //double q = e.Row.Cells[3].Text == null || e.Row.Cells[3].Text == "" || e.Row.Cells[3].Text == "&nbsp;" || e.Row.Cells[3].Text == "-" ? 0 : Convert.ToDouble(e.Row.Cells[3].Text);
                    //e.Row.Cells[x + 7].Text = (trec2 * q).ToString();
                    //    dtrowClr.Rows[indx][x + 7] = (trec2 * q);
                    ////}
                    //////
                    //e.Row.Cells[x + 8].Text = (tval1 - tqty1).ToString();
                    //dtrowClr.Rows[indx][x + 8] = (tval1 - tqty1);
                    //////
                    ////if (e.Row.Cells[3].Text != "&nbsp;" && e.Row.Cells[3].Text != "-")
                    ////{
                    //    e.Row.Cells[x + 9].Text = ((tval1 - tqty1) * (q)).ToString();
                    //    dtrowClr.Rows[indx][x + 9] = ((tval1 - tqty1) * (q));
                    //}

                }
                //

            }





            //Subtotal Calculation

            double subtotal = 0;
            int a = 1;
            String currentid = Convert.ToString(e.Row.Cells[a].Text);



            for (int l = 3; l < e.Row.Cells.Count; l++)
            {
                if (e.Row.RowIndex != dtrowClr.Rows.Count - 1)
                {
                    if (e.Row.Cells[2].Text.Contains("Sub Total"))
                    {
                        string brnd = e.Row.Cells[1].Text;
                        int p = 1;
                        double subtotal1 = 0;
                        while (dtrowClr.Rows[indx - p][1].ToString() == brnd)
                        {
                            subtotal1 = subtotal1 + ((dtrowClr.Rows[indx - p][l] == null) || (dtrowClr.Rows[indx - p][l].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[indx - p][l].ToString()));
                            dtrowClr.Rows[indx - p][l].ToString();
                            p++;
                            if (indx - p < 0)
                                break;

                        }

                        e.Row.Cells[l].Text = subtotal1.ToString();

                    }
                }

            }




            //sub total color
            for (int l = 4; l < e.Row.Cells.Count; l++)
            {

                if (e.Row.Cells[2].Text.Contains("Sub Total"))
                {

                    e.Row.Cells[l].Attributes.Add("style", "color:##838383;font-weight:Bold;");
                }

            }




            //Grand Total color

            for (int l1 = 2; l1 < 3; l1++)
            {
                if (e.Row.RowIndex == dtrowClr.Rows.Count - 1)
                {
                    e.Row.Cells[l1 - 2].Text = "";
                    e.Row.Cells[l1 - 1].Text = "";
                    e.Row.Cells[l1].Text = "Grand Total";
                    e.Row.Cells[l1].Attributes.Add("style", "color:red;font-weight:Bold;");

                }
                l1++;
            }


            //Grand Total Calculation 
            // Total columns



            Double appl1, pApplT1 = 0;

            for (int l = 5, j = 0; l < e.Row.Cells.Count; l++)
            {
                if (e.Row.RowIndex == dtrowClr.Rows.Count - 1)
                {
                    e.Row.Cells[l].Text = dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString();
                    e.Row.Cells[l].Attributes.Add("style", "color:red;font-weight:bold;");


                }
                if (e.Row.Cells[2].Text != "Sub Total")
                {
                    appl1 = (e.Row.Cells[l].Text == "") || (e.Row.Cells[l].Text == "&nbsp;") || (e.Row.Cells[l].Text == null)  ? 0 : Convert.ToDouble(e.Row.Cells[l].Text);

                    pApplT1 = (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l] == DBNull.Value) || (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString() == "&nbsp;") || (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString() == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString());
                    dtrowClr.Rows[dtrowClr.Rows.Count - 1][l] = (pApplT1 + appl1).ToString();
                }

                j++;
            }

            for (int i = 3; i < e.Row.Cells.Count; i++)
            {
                if (e.Row.Cells[i].Text == "0")
                {
                    e.Row.Cells[i].Text = "";
                }
            }




            try
            {
                int j = Convert.ToInt32(e.Row.Cells[0].Text) - 1;
            }
            catch
            {
                e.Row.Attributes.Add("style", "background-color:" + "#FFFFFF");
            }
            e.Row.Cells[1].Wrap = false;
            e.Row.Cells[2].Wrap = false;


            #endregion

        }



   }



}