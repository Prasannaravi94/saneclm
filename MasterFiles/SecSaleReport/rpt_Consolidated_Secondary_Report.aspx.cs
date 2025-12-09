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

public partial class MasterFiles_SecSaleReport_rpt_Consolidated_Secondary_Report : System.Web.UI.Page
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
            lblHead.Text = "Consolidated Secondary Report For " + strFrmMonth + " " + Year;
            LblForceName.Text = "HQ Name : " + strFieledForceName + " - " + sf_code;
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

        sProc_Name = "Consolidated_secondary_Report_v4";
        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@msf_code", sf_code);
        //cmd.Parameters.AddWithValue("@subdiv", sub_code);
        cmd.Parameters.AddWithValue("@month", cmonth);
        cmd.Parameters.AddWithValue("@year", cyear);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        dtrowClr1 = dsts.Tables[0].Copy();
        //dsts.Tables[0].Columns.RemoveAt(10);
        dsts.Tables[0].Columns.Remove("0");
        dsts.Tables[0].Columns.Remove("Product_code");
        dsts.Tables[0].Columns.Remove("prod_det_code");
        dsts.Tables[0].Columns.Remove("sale_unit");
        dsts.Tables[0].Columns.Remove("prod_code");
        dsts.Tables[0].Columns.Remove("subdivision_code");
        dsts.Tables[0].Columns.Remove("slno");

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
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "Sales Division", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "Product Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "Rate", "#0097AC", true);


            int cmonth1 = Convert.ToInt32(Month);
            int cyear1 = Convert.ToInt32(Year);

            ViewState["cmonth"] = cmonth1;
            ViewState["cyear"] = cyear1;
            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            GridViewRow objgridviewrow3 = new GridViewRow(3, 0, DataControlRowType.Header, DataControlRowState.Insert);
            SecSale ss = new SecSale();
            //if (sf_code.Contains("MR"))
           // {
                dsSecSales = ss.getStockiestDet_mgr(sf_code, div_code, cyear1.ToString(), cmonth1.ToString()); //ss.getStockiestDet(sf_code, div_code);
            //}
            //else if (sf_code.Contains("MGR"))
            //{
            //    dsSecSales = ss.getStockiestDet_mgr(sf_code, div_code, cyear1.ToString(), cmonth1.ToString());
            //}
            //else if (sf_code.Contains("admin"))
            //{
            //    dsSecSales = ss.getStockiestDet_mgr(sf_code, div_code, cyear1.ToString(), cmonth1.ToString()); //ss.getStockiestDet_admin(sf_code, div_code, cyear1.ToString(), cmonth1.ToString());
            //}

            TableCell objtablecell2 = new TableCell();
            TableCell objtablecell3 = new TableCell();

            if (dsSecSales.Tables[0].Rows.Count > 0)
            {
                for (int k = 0; k < dsSecSales.Tables[0].Rows.Count; k++)
                {
                    AddMergedCells(objgridviewrow, objtablecell, 0, 3, dsSecSales.Tables[0].Rows[k]["Stockist_Name"].ToString(), "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SEC", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "CLO", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "RECALL", "##FFD580", false);
                }
            }

            AddMergedCells(objgridviewrow, objtablecell, 0, 2, "TOTAL QTY", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SEC", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "CLO", "#0097AC", false);

            AddMergedCells(objgridviewrow, objtablecell, 0, 2, "TOTAL VALUE", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SEC", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "CLO", "#0097AC", false);

            AddMergedCells(objgridviewrow, objtablecell, 0, 2, "TOTAL RECALL", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "QTY", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "VALUE", "#0097AC", false);

            AddMergedCells(objgridviewrow, objtablecell, 0, 2, "HIGHEST SALE ", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "MONTH", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "QTY", "#0097AC", false);

            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "SURPLUS/DEFICIT", "#0097AC", false);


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
            int k = dsSecSales.Tables[0].Rows.Count;

            #region Calculations


            int tqty1 = 0, tqty2 = 0, trec1 = 0; double trec2 = 0, surdef = 0;
            double tval1 = 0, tval2 = 0;

            //Subtotal name

            for (int i = 2; i < 3; i++)
            {
                if (e.Row.Cells[i].Text == "zzzz")
                {
                    e.Row.Cells[i].Text = "Sub Total";
                    e.Row.Cells[i].Attributes.Add("style", "color:##838383;font-weight:Bold;");
                }
                else
                {
                    e.Row.Cells[i].Attributes.Add("style", "background-color: #f1f5f8;text-align: center;");
                }
            }

            //Total Calculation

            for (int i = 4; i < 3 * k + 4; i += 3)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    if (e.Row.Cells[i].Text != "&nbsp;" && e.Row.Cells[i].Text != "0" && e.Row.Cells[i].Text != "-" && e.Row.Cells[i].Text != "")
                    {
                        tqty1 = tqty1 + Convert.ToInt32(e.Row.Cells[i].Text);
                    }
                    if (e.Row.Cells[i + 1].Text != "&nbsp;" && e.Row.Cells[i + 1].Text != "0" && e.Row.Cells[i + 1].Text != "-")
                    {
                        tqty2 = tqty2 + Convert.ToInt32(e.Row.Cells[i + 1].Text);
                    }
                    if (e.Row.Cells[i].Text != "&nbsp;" && e.Row.Cells[i].Text != "0" && e.Row.Cells[i].Text != "-" && e.Row.Cells[i].Text != "")
                    {
                        tval1 = tval1 + (Convert.ToInt32(e.Row.Cells[i].Text) * Convert.ToDouble(e.Row.Cells[3].Text));
                    }
                    if (e.Row.Cells[i + 1].Text != "&nbsp;" && e.Row.Cells[i + 1].Text != "0" && e.Row.Cells[i + 1].Text != "-")
                    {
                        tval2 = tval2 + (Convert.ToInt32(e.Row.Cells[i + 1].Text) * Convert.ToDouble(e.Row.Cells[3].Text));
                    }
                    if (e.Row.Cells[i + 2].Text != "&nbsp;" && e.Row.Cells[i + 2].Text != "0" && e.Row.Cells[i + 2].Text != "-")
                    {
                        trec1 = trec1 + Convert.ToInt32(e.Row.Cells[i + 2].Text);
                    }
                    if (e.Row.Cells[i + 2].Text != "&nbsp;" && e.Row.Cells[i + 2].Text != "0" && e.Row.Cells[i + 2].Text != "-")
                    {
                        trec2 = trec2 + (Convert.ToInt32(e.Row.Cells[i + 2].Text) * Convert.ToDouble(e.Row.Cells[3].Text));
                    }
                }
                int x = (k * 3) + 4;
                if (e.Row.RowIndex != dtrowClr.Rows.Count - 1)
                {
                    e.Row.Cells[x].Text = tqty1.ToString();
                    dtrowClr.Rows[indx][x] = tqty1;
                    //
                    e.Row.Cells[x + 1].Text = tqty2.ToString();
                    dtrowClr.Rows[indx][x + 1] = tqty2;
                    //
                    e.Row.Cells[x + 2].Text = tval1.ToString();
                    dtrowClr.Rows[indx][x + 2] = tval1;
                    //
                    e.Row.Cells[x + 3].Text = tval2.ToString();
                    dtrowClr.Rows[indx][x + 3] = tval2;
                    //
                    e.Row.Cells[x + 4].Text = trec1.ToString();
                    dtrowClr.Rows[indx][x + 4] = trec1;
                    //
                    e.Row.Cells[x + 5].Text = trec2.ToString();
                    dtrowClr.Rows[indx][x + 5] = trec2;
                }
                //

            }


            //Surplus-Deficit Calculation

            for (int i = (k * 3) + 4; i <= (3 * k) + 11; i += 7)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {

                    if (e.Row.Cells[i].Text != "&nbsp;" && e.Row.Cells[i].Text != "0" && e.Row.Cells[i].Text != "-")
                    {
                        surdef = (Convert.ToInt32(e.Row.Cells[i].Text)) - surdef;
                    }

                }
                int x = (k * 3) + 12;
                if (e.Row.RowIndex != dtrowClr.Rows.Count - 1)
                {
                    e.Row.Cells[x].Text = (-1 * surdef).ToString();
                    dtrowClr.Rows[indx][x] = (-1 * surdef);
                }
            }




            //Subtotal Calculation

            double subtotal = 0;
            int a = 1;
            String currentid = Convert.ToString(e.Row.Cells[a].Text);



            for (int l = 4; l < e.Row.Cells.Count; l++)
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

            //Recall color

            int y = dsSecSales.Tables[0].Rows.Count;

            for (int i = 3; i < (y * 3) + 3; i += 3)
            {
                if (e.Row.Cells[i + 3].Text != "" && e.Row.Cells[i + 3].Text != "&nbsp;" && e.Row.Cells[i + 3].Text != "0" && e.Row.Cells[i + 3].Text != null)
                {
                    e.Row.Cells[i + 3].Attributes.Add("style", "background-color:#FFD68A;font-weight:normal;");

                    if (e.Row.Cells[2].Text.Contains("Sub Total"))
                    {
                        e.Row.Cells[i + 3].Attributes.Add("style", "background-color:#FFD68A;font-weight:Bold;");
                    }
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
            // Stockist columns

            for (int l = 4, j = 0; l < (k * 3) + 4; l++)
            {
                if (e.Row.RowIndex == dtrowClr.Rows.Count - 1)
                {
                    e.Row.Cells[l].Text = dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString();
                    e.Row.Cells[l].Attributes.Add("style", "color:red;font-weight:bold;");


                }
                if (e.Row.Cells[2].Text != "Sub Total")
                {
                    Double appl = (e.Row.Cells[l].Text == "") || (e.Row.Cells[l].Text == "&nbsp;") ? 0 : Convert.ToDouble(e.Row.Cells[l].Text);
                    Double pApplT = (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString());
                    dtrowClr.Rows[dtrowClr.Rows.Count - 1][l] = (pApplT + appl).ToString();
                }

                j++;
            }

            //Grand Total Calculation 
            // Total columns



            Double appl1, pApplT1 = 0;
            for (int l = (k * 3) + 4, j = 0; l < e.Row.Cells.Count; l++)
            {
                if (e.Row.RowIndex == dtrowClr.Rows.Count - 1)
                {
                    e.Row.Cells[l].Text = dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString();
                    e.Row.Cells[l].Attributes.Add("style", "color:red;font-weight:bold;");


                }
                if (e.Row.Cells[2].Text != "Sub Total")
                {
                    appl1 = (e.Row.Cells[l].Text == "") || (e.Row.Cells[l].Text == "&nbsp;") ? 0 : Convert.ToDouble(e.Row.Cells[l].Text);
                    pApplT1 = (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString());
                    dtrowClr.Rows[dtrowClr.Rows.Count - 1][l] = (pApplT1 + appl1).ToString();
                }

                j++;
            }



            for (int i = 2; i < 3; i++)
            {
                if (e.Row.Cells[i].Text == "Sub Total")
                {
                    e.Row.Cells[e.Row.Cells.Count - 3].Text = "";

                }
            }
            for (int i = 2; i < 3; i++)
            {
                if (e.Row.Cells[i].Text == "Grand Total")
                {
                    e.Row.Cells[e.Row.Cells.Count - 3].Text = "";

                }
            }

            //secondary color
            int b = 0;
            for (int i = 4; i < (y * 3) + 3; i += 3)
            {
                if ((e.Row.Cells[i].Text != "") && (e.Row.Cells[i].Text != "&nbsp;") && (e.Row.Cells[i].Text != null))
                {
                    a = Convert.ToInt32(e.Row.Cells[i].Text);
                }
                if ((e.Row.Cells[i + 1].Text != "") && (e.Row.Cells[i + 1].Text != "&nbsp;") && (e.Row.Cells[i].Text != null))
                {
                    b = (Convert.ToInt32(e.Row.Cells[i + 1].Text)) / 3;
                }
                if ((a < b))
                {
                    e.Row.Cells[i].Attributes.Add("style", "background-color:#ff726f;font-weight:Bold;");
                }
            }

            //emptying 0
            for (int i = 1; i < e.Row.Cells.Count; i++)
            {
                if (e.Row.Cells[i].Text == "0")
                {
                    e.Row.Cells[i].Text = "&nbsp;";
                }
            }

            //highest sale
            if (e.Row.Cells[(3 * y) + 11].Text == "" || e.Row.Cells[(3 * y) + 11].Text == "&nbsp;" || e.Row.Cells[(3 * y) + 11].Text == null)
            {
                e.Row.Cells[(3 * y) + 10].Text = "";
            }
            else if (e.Row.Cells[(3 * y) + 10].Text != "0" && e.Row.Cells[(3 * y) + 10].Text != "" && e.Row.Cells[(3 * y) + 10].Text != "&nbsp;" && e.Row.Cells[(3 * y) + 10].Text != null)
            {
                // int k1 = Convert.ToInt16(e.Row.Cells[(3 * y) + 10].Text);
                // SalesForce sf = new SalesForce();
                // string strFrmMonth = sf.getMonthName(k1.ToString().Trim());
                // e.Row.Cells[(3 * y) + 10].Text = strFrmMonth;
				SalesForce sf = new SalesForce();
                string strFrmMonth = string.Empty;
                if (e.Row.Cells[(3 * y) + 10].Text.Contains(","))
                {
                    foreach (string splitComma in e.Row.Cells[(3 * y) + 10].Text.Split(','))
                    {
                        strFrmMonth += sf.getMonthName(splitComma.Trim()) +",";
                    }
                    e.Row.Cells[(3 * y) + 10].Text = strFrmMonth.TrimEnd(',');
                }
                else
                {
                    int k1 = Convert.ToInt16(e.Row.Cells[(3 * y) + 10].Text);
                   
                     strFrmMonth = sf.getMonthName(k1.ToString().Trim());
                    e.Row.Cells[(3 * y) + 10].Text = strFrmMonth;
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