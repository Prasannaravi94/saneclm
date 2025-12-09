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

public partial class MasterFiles_SecSaleReport_rpt_Secondary_MTC_Breakup : System.Web.UI.Page
{
    DataSet dsDoctor = null;
    string sf_code = string.Empty;
    string sf_type = string.Empty;
    string Month = string.Empty;
    string Year = string.Empty;
    string div_code = string.Empty;
    string based_on = null;
    DataSet dsadminsetup = null;
    DataSet dsSalesForce = null;
    DataSet dsDoc = null;
    DataSet dsSal = new DataSet();
    string strFieledForceName = string.Empty;
    DataTable dtrowClr = new System.Data.DataTable();
    DataTable dtrowClr1 = new System.Data.DataTable();
    SalesForce dcrdoc = new SalesForce();
    DataSet Producthead = new DataSet();
    DataSet ActualSec = new DataSet();
    string sub_code = string.Empty;
    DataSet dsSub = new DataSet();
    string subdiv = string.Empty;
    string hqcode = string.Empty;
    string hqname = string.Empty;
    string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            div_code = Session["div_code"].ToString();
            sf_type = Session["sf_type"].ToString();
            //sf_code = Request.QueryString["sf_code"].ToString();
            subdiv = Request.QueryString["subdiv"].ToString();

            Month = Request.QueryString["Frm_Month"].ToString();
            Year = Request.QueryString["Frm_year"].ToString();
            strFieledForceName = Request.QueryString["subName"].ToString();
            hqcode = Request.QueryString["HQcode"].ToString();
            hqname = Request.QueryString["HQname"].ToString();
            SalesForce sf = new SalesForce();
            string strFrmMonth = sf.getMonthName(Month.Trim());
            lblHead.Text = "Secondary & MTC Breakup Report For " + strFrmMonth + " " + Year;
            LblForceName.Text = hqname + " - " + strFieledForceName + " Division ";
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
        
        SqlConnection con = new SqlConnection(strConn);
        string sProc_Name = "";

        AdminSetup ad = new AdminSetup();
        dsadminsetup = ad.getOtherSetupfor_Drbus_Cal_Based(div_code);
        based_on = (string)dsadminsetup.Tables[0].Rows[0][0];
        if (subdiv == "1")
        {
            sProc_Name = "Secondary_MTC_breakup_v5a";
        }
        else
        {
            sProc_Name = "Secondary_MTC_breakup_v5";
        }
        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@hqcode", hqcode);
        if (subdiv != "1")
        {
            cmd.Parameters.AddWithValue("@subdiv", subdiv);
        }
        cmd.Parameters.AddWithValue("@month", cmonth);
        cmd.Parameters.AddWithValue("@year", cyear);
        cmd.Parameters.AddWithValue("@basedon", based_on);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        dtrowClr1 = dsts.Tables[0].Copy();
        // dsts.Tables[0].Columns.RemoveAt(12);
        dsts.Tables[0].Columns.RemoveAt(6);
        dsts.Tables[0].Columns.RemoveAt(5);
        dsts.Tables[0].Columns.RemoveAt(3);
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

            //Creating a table cell object
            TableCell objtablecell = new TableCell();

            #region Merge cells

            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Sl No.", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Doctors Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, " ", "#0097AC", true);


            int cmonth1 = Convert.ToInt32(Month);
            int cyear1 = Convert.ToInt32(Year);

            ViewState["cmonth"] = cmonth1;
            ViewState["cyear"] = cyear1;
            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            GridViewRow objgridviewrow3 = new GridViewRow(3, 0, DataControlRowType.Header, DataControlRowState.Insert);
            AdminSetup ss = new AdminSetup();
            if (subdiv == "1")
            {
                SqlConnection con = new SqlConnection(strConn);
                SqlCommand cmd = new SqlCommand("product_header_woSubDiv", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@div_Code", Convert.ToInt32(div_code));
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet dsts = new DataSet();
                da.Fill(dsts);
                Producthead = dsts;
            }
            else {
                Producthead = ss.product_header_new(div_code, subdiv);
            }
                
            ActualSec = ss.Actual_secondary(div_code, sf_code, cmonth1, cyear1, subdiv);


            TableCell objtablecell2 = new TableCell();
            TableCell objtablecell3 = new TableCell();

            if (Producthead.Tables[0].Rows.Count > 0)
            {
                for (int k = 0; k < Producthead.Tables[0].Rows.Count; k++)
                {
                    AddMergedCells(objgridviewrow, objtablecell, 0, 0, Producthead.Tables[0].Rows[k]["Product_Detail_Name"].ToString(), "#0097AC", false);

                }
            }
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Total Value", "#0097AC", false);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Surplus/ Deficit", "#0097AC", false);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "MTC %", "#0097AC", false);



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

            // MTC color
            if (indx % 2 != 0)
            {
                e.Row.Attributes.Add("style", "background-color:#DCDCDC");

            }


            //int terms of values
            // int k1 = Producthead.Tables[0].Rows.Count;

            //if (indx < dtrowClr.Rows.Count - 10)
            //{

            //    double fin = 0;
            //    for (int l = 3, i = 0; l < e.Row.Cells.Count - 2 && i < Producthead.Tables[0].Rows.Count; l++, i++)
            //    {

            //        if (e.Row.Cells[2].Text != "QTY" && e.Row.Cells[2].Text != "VALUE")
            //        {
            //            if (e.Row.Cells[l].Text != "&nbsp;" && e.Row.Cells[l].Text != "0" && e.Row.Cells[l].Text != "-" && e.Row.Cells[l].Text != "" && e.Row.Cells[l].Text != null)
            //            {
            //                double q = Convert.ToDouble(e.Row.Cells[l].Text);

            //                double dc = Convert.ToDouble(Producthead.Tables[0].Rows[i][3]);
            //                fin = Math.Round(((q * dc)), 2);
            //                e.Row.Cells[l].Text = fin.ToString();
            //                dtrowClr.Rows[dtrowClr.Rows.Count - 9][l] = fin.ToString();
            //            }
            //        }


            //    }

            //}







            //Total Value
            double tot = 0;
            if (indx < dtrowClr.Rows.Count)
            {
                if (e.Row.Cells[2].Text != "VALUE")
                {
                    for (int i = 3, l = 0; i < e.Row.Cells.Count - 3 && l < Producthead.Tables[0].Rows.Count; i++, l++)
                    {
                        if (e.Row.Cells[i].Text != "&nbsp;" && e.Row.Cells[i].Text != "0" && e.Row.Cells[i].Text != "-" && e.Row.Cells[i].Text != "")
                        {
                            double dc = Convert.ToDouble(Producthead.Tables[0].Rows[l][4]);
                            tot = tot + (Convert.ToDouble(e.Row.Cells[i].Text) * dc);
                        }
                        int x = e.Row.Cells.Count - 3;

                        e.Row.Cells[x].Text = tot.ToString();
                        dtrowClr.Rows[indx][x] = tot;
                    }
                }
                else if (e.Row.Cells[2].Text == "VALUE")
                {
                    for (int i = 3, l = 0; i < e.Row.Cells.Count - 3 && l < Producthead.Tables[0].Rows.Count; i++, l++)
                    {
                        if (e.Row.Cells[i].Text != "&nbsp;" && e.Row.Cells[i].Text != "0" && e.Row.Cells[i].Text != "-" && e.Row.Cells[i].Text != "")
                        {
                            // double dc = Convert.ToDouble(Producthead.Tables[0].Rows[l][3]);
                            tot = tot + (Convert.ToDouble(e.Row.Cells[i].Text));// * dc);
                        }
                        int x = e.Row.Cells.Count - 3;

                        e.Row.Cells[x].Text = tot.ToString();
                        dtrowClr.Rows[indx][x] = tot;
                    }
                }
            }

            //Surplus/deficit
            if (indx < dtrowClr.Rows.Count - 10)
            {

                for (int l = e.Row.Cells.Count - 3, j = 0; l < e.Row.Cells.Count - 2; l++)
                {

                    if (e.Row.RowIndex != dtrowClr.Rows.Count - 1)
                    {
                        if (e.Row.Cells[2].Text.Contains("MTC"))
                        {
                            string brnd = e.Row.Cells[1].Text;
                            int p = 1;
                            double subtotal1, subtotal2, surdef = 0;
                            while (dtrowClr.Rows[indx - p][1].ToString() == brnd)
                            {
                                subtotal1 = ((dtrowClr.Rows[indx - p][l] == null) || (dtrowClr.Rows[indx - p][l].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[indx - p][l].ToString()));
                                subtotal2 = ((dtrowClr.Rows[indx][l] == null) || (dtrowClr.Rows[indx][l].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[indx][l].ToString()));
                                surdef = subtotal1 - subtotal2;
                                dtrowClr.Rows[indx - p][l].ToString();
                                p++;
                                if (indx - p < 0)
                                    break;

                            }
                            int x = e.Row.Cells.Count - 2;
                            e.Row.Cells[x].Text = surdef.ToString();
                            dtrowClr.Rows[indx][x] = surdef;

                        }
                    }


                }
            }

            //MTC % 
            //if (indx < dtrowClr.Rows.Count - 10)
            {

                for (int l = e.Row.Cells.Count - 3, j = 0; l < e.Row.Cells.Count - 2; l++)
                {

                    if (e.Row.RowIndex != dtrowClr.Rows.Count - 1)
                    {
                        if (e.Row.Cells[2].Text.Contains("MTC"))
                        {
                            string brnd = e.Row.Cells[1].Text;
                            int p = 1;
                            double subtotal1, subtotal2, surdef = 0;
                            while (dtrowClr.Rows[indx - p][1].ToString() == brnd)
                            {
                                subtotal1 = ((dtrowClr.Rows[indx - p][l] == null) || (dtrowClr.Rows[indx - p][l].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[indx - p][l].ToString()));
                                subtotal2 = ((dtrowClr.Rows[indx][l] == null) || (dtrowClr.Rows[indx][l].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[indx][l].ToString()));
                                surdef = subtotal1 / subtotal2;
                                dtrowClr.Rows[indx - p][l].ToString();
                                p++;
                                if (indx - p < 0)
                                    break;

                            }

                            int x = e.Row.Cells.Count - 1;
                            Double dc = Math.Round((Double)surdef, 2);


                            if (dc > 0)
                            {
                                e.Row.Cells[x].Text = (dc * 100).ToString();
                                dtrowClr.Rows[indx][x] = dc * 100;
                            }
                            else
                            {
                                e.Row.Cells[x].Text = "0";
                                dtrowClr.Rows[indx][x] = 0;
                            }

                        }
                    }


                }
            }

            //TOTAL NAMES


            if (e.Row.Cells[1].Text == "zzzz_1")
            {
                e.Row.Cells[1].Text = "TOTAl SECONDARY";
            }
            else if (e.Row.Cells[1].Text == "zzzz_2")
            {
                e.Row.Cells[1].Text = "TOTAl SECONDARY";
            }
            else if (e.Row.Cells[1].Text == "zzzz_3")
            {
                e.Row.Cells[1].Text = "TOTAl MTC";
            }
            else if (e.Row.Cells[1].Text == "zzzz_4")
            {
                e.Row.Cells[1].Text = "TOTAl MTC";
            }
            else if (e.Row.Cells[1].Text == "zzzz_5")
            {
                e.Row.Cells[1].Text = "SURPLUS/DEFICIT";
            }
            else if (e.Row.Cells[1].Text == "zzzz_6")
            {
                e.Row.Cells[1].Text = "SURPLUS/DEFICIT";
            }
            else if (e.Row.Cells[1].Text == "zzzz_7")
            {
                e.Row.Cells[1].Text = "ACTUAL SECONDARY";
            }
            else if (e.Row.Cells[1].Text == "zzzz_8")
            {
                e.Row.Cells[1].Text = "ACTUAL SECONDARY";
            }
            else if (e.Row.Cells[1].Text == "zzzz_9")
            {
                e.Row.Cells[1].Text = "SURPLUS/DEFICIT";
            }
            else if (e.Row.Cells[1].Text == "zzzz_91")
            {
                e.Row.Cells[1].Text = "SURPLUS/DEFICIT";
            }


            //GRAND TOTAL CALCULATION



            //TOTAL SECONDARY QTY
            if (indx < dtrowClr.Rows.Count - 10)
            {


                for (int l = 3, j = 0; l < e.Row.Cells.Count - 2; l++)
                {

                    if (e.Row.Cells[2].Text == "SEC")
                    {
                        Double appl1 = (e.Row.Cells[l].Text == "") || (e.Row.Cells[l].Text == "&nbsp;") || (e.Row.Cells[l].Text == null) ? 0 : Convert.ToDouble(e.Row.Cells[l].Text);
                        Double pApplT1 = (dtrowClr.Rows[dtrowClr.Rows.Count - 10][l] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 10][l].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[dtrowClr.Rows.Count - 10][l].ToString());
                        dtrowClr.Rows[dtrowClr.Rows.Count - 10][l] = (pApplT1 + appl1).ToString();
                    }

                    j++;
                }
            }
            //TOTAL MTC QTY

            if (indx < dtrowClr.Rows.Count - 8)
            {


                for (int l = 3, j = 0; l < e.Row.Cells.Count - 2; l++)
                {

                    if (e.Row.Cells[2].Text == "MTC")
                    {

                        Double appl1 = (e.Row.Cells[l].Text == "") || (e.Row.Cells[l].Text == "&nbsp;") || (e.Row.Cells[l].Text == null) ? 0 : Convert.ToDouble(e.Row.Cells[l].Text);

                        Double pApplT1 = (dtrowClr.Rows[dtrowClr.Rows.Count - 8][l] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 8][l].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[dtrowClr.Rows.Count - 8][l].ToString());
                        dtrowClr.Rows[dtrowClr.Rows.Count - 8][l] = (pApplT1 + appl1).ToString();
                    }

                    j++;
                }
            }
            //SURPLUS / DEFICIT QTY

            if (indx < dtrowClr.Rows.Count - 6)
            {


                for (int l = 3, j = 0; l < e.Row.Cells.Count - 2; l++)
                {

                    if (e.Row.Cells[2].Text == "QTY")
                    {
                        Double appl1 = (e.Row.Cells[l].Text == "") || (e.Row.Cells[l].Text == "&nbsp;") || (e.Row.Cells[l].Text == null) ? 0 : Convert.ToDouble(e.Row.Cells[l].Text);
                        Double pApplT1 = (dtrowClr.Rows[dtrowClr.Rows.Count - 6][l] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 6][l].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[dtrowClr.Rows.Count - 6][l].ToString());
                        dtrowClr.Rows[dtrowClr.Rows.Count - 6][l] = ((-pApplT1 - appl1)).ToString();
                    }

                    j++;
                }
            }

            //TOTAL SECONDARY VALUE

            int k = Producthead.Tables[0].Rows.Count;

            if (indx < dtrowClr.Rows.Count - 10)
            {

                double fin = 0;
                for (int l = 3, i = 0; l < e.Row.Cells.Count - 2 && i < Producthead.Tables[0].Rows.Count; l++, i++)
                {

                    if (e.Row.Cells[2].Text == "SEC")
                    {
                        //Double appl1 = (e.Row.Cells[l].Text == "") || (e.Row.Cells[l].Text == "&nbsp;") || (e.Row.Cells[l].Text == null) ? 0 : Convert.ToDouble(e.Row.Cells[l].Text);
                        Double pApplT1 = (dtrowClr.Rows[dtrowClr.Rows.Count - 10][l] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 10][l].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[dtrowClr.Rows.Count - 10][l].ToString());
                        double sum = (pApplT1);//+ appl1);
                        double dc = Convert.ToDouble(Producthead.Tables[0].Rows[i][4]);
                        fin = Math.Round(((dc * sum)), 2);
                        dtrowClr.Rows[dtrowClr.Rows.Count - 9][l] = fin.ToString();
                    }


                }

            }

            //TOTAL MTC VALUE

            //int k = Producthead.Tables[0].Rows.Count;

            if (indx < dtrowClr.Rows.Count - 8)
            {

                double fin = 0;
                for (int l = 3, i = 0; l < e.Row.Cells.Count - 2 && i < Producthead.Tables[0].Rows.Count; l++, i++)
                {

                    if (e.Row.Cells[2].Text == "MTC")
                    {
                        // Double appl1 = (e.Row.Cells[l].Text == "") || (e.Row.Cells[l].Text == "&nbsp;") || (e.Row.Cells[l].Text == null) ? 0 : Convert.ToDouble(e.Row.Cells[l].Text);
                        Double pApplT1 = (dtrowClr.Rows[dtrowClr.Rows.Count - 8][l] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 8][l].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[dtrowClr.Rows.Count - 8][l].ToString());
                        double sum = (pApplT1);// + appl1);
                        double dc = Convert.ToDouble(Producthead.Tables[0].Rows[i][4]);
                        fin = Math.Round(((dc * sum)), 2);
                        dtrowClr.Rows[dtrowClr.Rows.Count - 7][l] = fin.ToString();
                    }


                }

            }



            //ACTUAL SECONDARY QTY

            if (indx < dtrowClr.Rows.Count - 4)
            {

                for (int l = 3, i = 0; l < e.Row.Cells.Count - 3 && i < Producthead.Tables[0].Rows.Count; l++, i++)
                {

                    if (e.Row.Cells[2].Text == "QTY")
                    {

                        double dc = 0;
                        if (ActualSec.Tables[0].Rows.Count > i)
                        {
                            if (ActualSec.Tables[0].Rows[i][1] == DBNull.Value)
                            {
                                dc = 0;
                            }
                            else
                            {
                                dc = Convert.ToDouble(ActualSec.Tables[0].Rows[i][1].ToString());
                            }
                        }

                        dtrowClr.Rows[dtrowClr.Rows.Count - 4][l] = dc.ToString();
                    }


                }

            }

            //ACTUAL SECONDARY VALUE

            if (indx < dtrowClr.Rows.Count - 3)
            {

                for (int l = 3, i = 0; l < e.Row.Cells.Count - 3 && i < Producthead.Tables[0].Rows.Count; l++, i++)
                {

                    if (e.Row.Cells[2].Text == "VALUE")
                    {
                        double dc = 0;
                        if (ActualSec.Tables[0].Rows.Count > i)
                        {
                            if (ActualSec.Tables[0].Rows[i][3] == DBNull.Value)
                            {
                                dc = 0;
                            }
                            else
                            {
                                dc = Convert.ToDouble(ActualSec.Tables[0].Rows[i][3]);
                            }
                        }
                        
                        dtrowClr.Rows[dtrowClr.Rows.Count - 3][l] = dc.ToString();
                    }


                }

            }

            //SURPLUS / DEFICIT QTY ACTUAL

            // if (indx < dtrowClr.Rows.Count - 2)
            // {
            if (e.Row.Cells[2].Text == "QTY")
            {

                for (int l = 3, j = 0; l < e.Row.Cells.Count - 3; l++)
                {


                    Double appl1 = 0;

                    Double pApplT1 = 0;


                    if ((dtrowClr.Rows[dtrowClr.Rows.Count - 4][l]) == DBNull.Value)
                    {
                        appl1 = 0;
                    }
                    else
                    {
                        appl1 = Convert.ToDouble(dtrowClr.Rows[dtrowClr.Rows.Count - 4][l]);
                    }

                    if ((dtrowClr.Rows[dtrowClr.Rows.Count - 10][l]) == DBNull.Value)
                    {
                        pApplT1 = 0;
                    }
                    else
                    {
                        pApplT1 = Convert.ToDouble(dtrowClr.Rows[dtrowClr.Rows.Count - 10][l]);
                    }

                    dtrowClr.Rows[dtrowClr.Rows.Count - 2][l] = ((-pApplT1 + appl1)).ToString();


                    j++;
                }
            }
            // }

            //SURPLUS / DEFICIT VALUE ACTUAL

            //if (indx < dtrowClr.Rows.Count - 1)
            //{
            if (e.Row.Cells[2].Text == "VALUE" && e.Row.Cells[1].Text != "SURPLUS/DEFICIT")
            {

                for (int l = 3, j = 0; l < e.Row.Cells.Count - 3; l++)
                {


                    Double appl1 = 0;
                    if ((dtrowClr.Rows[dtrowClr.Rows.Count - 3][l]) == DBNull.Value)
                    {
                        appl1 = 0;
                    }
                    else
                    {
                        appl1 = Convert.ToDouble(dtrowClr.Rows[dtrowClr.Rows.Count - 3][l]);
                    }
                    Double pApplT1 = 0;
                    if ((dtrowClr.Rows[dtrowClr.Rows.Count - 9][l]) == DBNull.Value)
                    {
                        pApplT1 = 0;
                    }
                    else
                    {
                        pApplT1=Convert.ToDouble(dtrowClr.Rows[dtrowClr.Rows.Count - 9][l]);
                    }
                    dtrowClr.Rows[dtrowClr.Rows.Count - 1][l] = ((-pApplT1 + appl1)).ToString();


                    j++;
                }
            }
            // }

            //SURPLUS / DEFICIT VALUE

            if (indx < dtrowClr.Rows.Count - 5)
            {


                for (int l = 3, j = 0; l < e.Row.Cells.Count - 3; l++)
                {

                    if (e.Row.Cells[2].Text == "VALUE")
                    {
                        Double appl1 = (e.Row.Cells[l].Text == "") || (e.Row.Cells[l].Text == "&nbsp;") || (e.Row.Cells[l].Text == null) ? 0 : Convert.ToDouble(e.Row.Cells[l].Text);
                        Double pApplT1 = (dtrowClr.Rows[dtrowClr.Rows.Count - 5][l] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 5][l].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[dtrowClr.Rows.Count - 5][l].ToString());
                        dtrowClr.Rows[dtrowClr.Rows.Count - 5][l] = ((-pApplT1 - appl1)).ToString();
                    }

                    j++;
                }
            }


            //total color

            if (indx > dtrowClr.Rows.Count - 11 && indx < dtrowClr.Rows.Count - 9)

            {

                for (int i = 3, j = 0; i < e.Row.Cells.Count - 3; i++)
                {
                    double a = 0, b = 0;

                    int indx1 = dtrowClr.Rows.Count - 10;
                    a = (dtrowClr.Rows[indx1][i].ToString() == null) || (dtrowClr.Rows[indx1][i].ToString() == "") || (dtrowClr.Rows[indx1][i].ToString() == "&nbsp;") ? 0 : Convert.ToDouble(dtrowClr.Rows[indx1][i].ToString());
                    b = (dtrowClr.Rows[indx1 + 6][i].ToString() == null) || (dtrowClr.Rows[indx1 + 6][i].ToString() == "") || (dtrowClr.Rows[indx1 + 6][i].ToString() == "&nbsp;") ? 0 : Convert.ToDouble(dtrowClr.Rows[indx1 + 6][i].ToString());


                    if (a < b)
                    {

                        e.Row.Cells[i].Attributes.Add("style", "background-color:#7EC8E3;font-weight:Bold;"); //blue

                    }
                    else if (a > b)
                    {

                        e.Row.Cells[i].Attributes.Add("style", "background-color:#ff726f;font-weight:Bold;"); //red

                    }
                }
            }

            for (int i = 3; i < e.Row.Cells.Count - 3; i++)
            {

            }




            e.Row.Cells[1].Wrap = false;




        }

    }

}