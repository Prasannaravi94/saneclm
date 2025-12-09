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

public partial class MasterFiles_SecSaleReport_rpt_Secondary_Recall_Degrowth : System.Web.UI.Page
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
            lblHead.Text = "Secondary, Recall & Degrowth Report For " + strFrmMonth + " " + Year;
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

        sProc_Name = "Secondary_Recall_Degrowth_v4";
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
        //dsts.Tables[0].Columns.RemoveAt(12);
        dsts.Tables[0].Columns.RemoveAt(11);
        dsts.Tables[0].Columns.RemoveAt(6);
        dsts.Tables[0].Columns.RemoveAt(4);
        dsts.Tables[0].Columns.RemoveAt(3);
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
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "Sales Division", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "Product Name", "#0097AC", true);


            int cmonth1 = Convert.ToInt32(Month);
            int cyear1 = Convert.ToInt32(Year);

            ViewState["cmonth"] = cmonth1;
            ViewState["cyear"] = cyear1;
            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            GridViewRow objgridviewrow3 = new GridViewRow(3, 0, DataControlRowType.Header, DataControlRowState.Insert);
            SecSale ss = new SecSale();
            //if (sf_type == "1")
            //{
            //dsSecSales = ss.getStockiestDet(sf_code, div_code);
            //}
            //else if (sf_type == "2")
            //{
            //    dsSecSales = ss.getStockiestDet_mgr(sf_code, div_code);
            //}
            //else if (sf_type == "3")
            //{
            //    dsSecSales = ss.getStockiestDet_admin(sf_code, div_code);
            //}

            TableCell objtablecell2 = new TableCell();
            TableCell objtablecell3 = new TableCell();

            
                    AddMergedCells(objgridviewrow, objtablecell, 0, 2, "LAST 4-6 MONTHS AVG.", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SEC", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "RECALL", "##FFD580", false);

                    AddMergedCells(objgridviewrow, objtablecell, 0, 2, "LAST 1-3 MONTHS AVG.", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SEC", "#0097AC", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "RECALL", "##FFD580", false);


            AddMergedCells(objgridviewrow, objtablecell, 0, 3, "LAST MONTH - 6", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SEC", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "RECALL", "##FFD580", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "DEGROWTH", "##FFD580", false);

            AddMergedCells(objgridviewrow, objtablecell, 0, 3, "LAST MONTH - 5", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SEC", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "RECALL", "##FFD580", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "DEGROWTH", "##FFD580", false);

            AddMergedCells(objgridviewrow, objtablecell, 0, 3, "LAST MONTH - 4", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SEC", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "RECALL", "##FFD580", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "DEGROWTH", "##FFD580", false);

            AddMergedCells(objgridviewrow, objtablecell, 0, 3, "LAST MONTH - 3", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SEC", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "RECALL", "##FFD580", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "DEGROWTH", "##FFD580", false);

            AddMergedCells(objgridviewrow, objtablecell, 0, 3, "LAST MONTH - 2", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SEC", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "RECALL", "##FFD580", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "DEGROWTH", "##FFD580", false);

            AddMergedCells(objgridviewrow, objtablecell, 0, 3, "LAST MONTH - 1", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "SEC", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "RECALL", "##FFD580", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "DEGROWTH", "##FFD580", false);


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


            #region Calculations

            int tqty1 = 0, tqty2 = 0, tqty3 = 0, tqty4 = 0;
            for (int i = 7, j = 0; i < 16; i += 3)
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
                    
                }
                int x = 3;
                if (e.Row.RowIndex != dtrowClr.Rows.Count - 1)
                {
                    e.Row.Cells[x].Text = tqty1.ToString();
                    dtrowClr.Rows[indx][x] = tqty1;
                    //
                    e.Row.Cells[x + 1].Text = tqty2.ToString();
                    dtrowClr.Rows[indx][x + 1] = tqty2;
                    //
                    
                }
                //

            }

            for (int i = 16, j = 0; i < e.Row.Cells.Count; i += 3)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {

                    if (e.Row.Cells[i].Text != "&nbsp;" && e.Row.Cells[i].Text != "0" && e.Row.Cells[i].Text != "-" && e.Row.Cells[i].Text != "")
                    {
                        tqty3 = tqty3 + Convert.ToInt32(e.Row.Cells[i].Text);
                    }
                    if (e.Row.Cells[i + 1].Text != "&nbsp;" && e.Row.Cells[i + 1].Text != "0" && e.Row.Cells[i + 1].Text != "-")
                    {
                        tqty4 = tqty4 + Convert.ToInt32(e.Row.Cells[i + 1].Text);
                    }

                }
                int x = 3;
                if (e.Row.RowIndex != dtrowClr.Rows.Count - 1)
                {

                    //
                    e.Row.Cells[x + 2].Text = tqty3.ToString();
                    dtrowClr.Rows[indx][x + 2] = tqty3;
                    //
                    e.Row.Cells[x + 3].Text = tqty4.ToString();
                    dtrowClr.Rows[indx][x + 3] = tqty4;
                    //

                }
                //

            }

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
                        e.Row.Cells[l].Attributes.Add("style", "color:##838383;font-weight:Bold;");

                    }
                }

            }


            //Grand Total Calculation 
            // Total columns



            Double appl1, pApplT1 = 0;
            for (int l = 3, j = 0; l < e.Row.Cells.Count; l++)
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


            //Recall color
            for (int l = 4; l < 7; l+=2)
            {
                if (e.Row.Cells[l].Text != "" && e.Row.Cells[l].Text != "&nbsp" && e.Row.Cells[l].Text != "0")
                {
                    e.Row.Cells[l].Attributes.Add("style", "background-color:#FFD68A;font-weight:Bold;");
                }
            }
            for (int l = 8; l < 25; l += 3)
            {
                if (e.Row.Cells[l].Text != "" && e.Row.Cells[l].Text != "&nbsp" && e.Row.Cells[l].Text != "0")
                {
                    e.Row.Cells[l].Attributes.Add("style", "background-color:#FFD68A;font-weight:Bold;");
                }
            }

            //secondary color
            for (int l = 7; l < 21; l += 3)
            {
               int s = (e.Row.Cells[l].Text == "") || (e.Row.Cells[l].Text == "&nbsp;") || (e.Row.Cells[l].Text == null) ? 0 : Convert.ToInt32(e.Row.Cells[l].Text);
                int s1 = (e.Row.Cells[l+3].Text == "") || (e.Row.Cells[l+3].Text == "&nbsp;") || (e.Row.Cells[l+3].Text == null) ? 0 : Convert.ToInt32(e.Row.Cells[l+3].Text);

                if (s1 < s)
                {
                    if (e.Row.Cells[l+3].Text != "" && e.Row.Cells[l+3].Text != "&nbsp" && e.Row.Cells[l+3].Text != "0")
                    {
                        e.Row.Cells[l+3].Attributes.Add("style", "background-color:#ff726f;font-weight:Bold;");
                    }
                }
            }

            //degrowth color
            for (int l = 9; l < 25; l += 3)
            {
                if (e.Row.Cells[l].Text != "" && e.Row.Cells[l].Text != "&nbsp" && e.Row.Cells[l].Text != "0")
                {
                    e.Row.Cells[l].Attributes.Add("style", "background-color:#ff726f;font-weight:Bold;");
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

            if (e.Row.Cells[1].Text == "zzzz")
            {
                e.Row.Cells[1].Text = "";
                e.Row.Cells[0].Text = "";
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