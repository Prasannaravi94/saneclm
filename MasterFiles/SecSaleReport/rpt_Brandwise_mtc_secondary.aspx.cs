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
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using System.Drawing;

public partial class MasterFiles_SecSaleReport_rpt_Brandwise_mtc_secondary : System.Web.UI.Page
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
            subname = Request.QueryString["subname"].ToString(); 
            sub_code = Request.QueryString["subcode"].ToString();
            SalesForce sf = new SalesForce();
            string strFrmMonth = sf.getMonthName(Month.Trim());
            lblHead.Text = "Product wise MTC & Business Report " + strFrmMonth + " " + Year;
            LblForceName.Text = strFieledForceName + " - " + sf_code + " - " + subname + " Division" ;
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
            sProc_Name = "Brandwise_mtc_secondary_v4";
        }
        else
        {
            sProc_Name = "Brandwise_mtc_secondary_v5";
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
        dsts.Tables[0].Columns.RemoveAt(12);
        dsts.Tables[0].Columns.RemoveAt(5);
        dsts.Tables[0].Columns.RemoveAt(1);

        dtrowClr = dsts.Tables[0].Copy();
        dtrowClr.Rows.Add();
        dtrowClr.Rows.Add();
        dtrowClr.Rows.Add();
       // dtrowClr.Rows.Add();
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
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "Product", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "Doctor Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 1, "MTC", "#0097AC", true);
            

            int cmonth1 = Convert.ToInt32(Month);
            int cyear1 = Convert.ToInt32(Year);

            ViewState["cmonth"] = cmonth1;
            ViewState["cyear"] = cyear1;
            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            GridViewRow objgridviewrow3 = new GridViewRow(3, 0, DataControlRowType.Header, DataControlRowState.Insert);
            SecSale ss = new SecSale();
           

            TableCell objtablecell2 = new TableCell();
            TableCell objtablecell3 = new TableCell();

            
            AddMergedCells(objgridviewrow, objtablecell, 0, 7, "Business value", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "LAST MONTH - 6", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "LAST MONTH - 5", "##FFD580", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "LAST MONTH - 4", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "LAST MONTH - 3", "##FFD580", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "LAST MONTH - 2", "#0097AC", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "CURRENT MONTH", "##FFD580", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "TOTAL", "##FFD580", false);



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
        for (int i = GrdFixation.Rows.Count - 4; i >= 0; i--)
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

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;



           


            //Subtotal name

            for (int i = 2; i < 3; i++)
            {
                if (e.Row.Cells[i].Text == "zzzz")
                {
                    e.Row.Cells[i].Text = "Product Total";
                    e.Row.Cells[i].Attributes.Add("style", "color:##838383;font-weight:Bold;");
                   
                }
                else if (e.Row.Cells[i].Text == "zzzz1")
                {
                    e.Row.Cells[i].Text = "Product Degrowth Total";
                    e.Row.Cells[i].Attributes.Add("style", "color:##838383;font-weight:Bold;");
                }
                else if (e.Row.Cells[i].Text == "zzzz2")
                {
                    e.Row.Cells[i].Text = "Product Growth Total";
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
                if (e.Row.RowIndex < dtrowClr.Rows.Count - 3)
                {
                    if (e.Row.Cells[2].Text.Contains("Product Total"))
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
                        dtrowClr.Rows[e.Row.RowIndex][l] = subtotal1;
                    }
                }

            }

            //growth cells



            for (int l = 9; l < 10; l++)
            {
                if (e.Row.RowIndex < dtrowClr.Rows.Count - 3)
                {
                    if (e.Row.Cells[2].Text.Contains("Product Growth Total"))
                    {
                        string brnd = e.Row.Cells[1].Text;
                        int p = 3;
                        double subtotal1 = 0;
                        while (dtrowClr.Rows[indx - p][1].ToString() == brnd)
                        {
                            if (e.Row.Cells[2].Text != "Product Total" && e.Row.Cells[2].Text != "Product Degrowth Total" && e.Row.Cells[2].Text != "Product growth Total")
                            {
                              double m1= ((dtrowClr.Rows[indx - p][8] == null) || (dtrowClr.Rows[indx - p][8].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[indx - p][8].ToString()));
                                double m2 = ((dtrowClr.Rows[indx - p][9] == null) || (dtrowClr.Rows[indx - p][9].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[indx - p][9].ToString()));
                                
                                if(m2>m1)

                                    subtotal1 = subtotal1 + ((dtrowClr.Rows[indx - p][9] == null) || (dtrowClr.Rows[indx - p][9].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[indx - p][9].ToString()));
                            }
                                dtrowClr.Rows[indx - p][l].ToString();
                                p++;
                                if (indx - p < 0)
                                    break;
                        }

                        e.Row.Cells[l].Text = subtotal1.ToString();
                        dtrowClr.Rows[e.Row.RowIndex][l] = subtotal1;
                        if (e.Row.Cells[l].Text !="0")
                        e.Row.Cells[l].Attributes.Add("style", "background-color:#B2D2A4;font-weight:Bold;");
                    }
                }

            }


            //degrowth cells

            for (int l = 9; l < 10; l++)
            {
                if (e.Row.RowIndex < dtrowClr.Rows.Count - 3)
                {
                    if (e.Row.Cells[2].Text.Contains("Product Degrowth Total"))
                    {
                        string brnd = e.Row.Cells[1].Text;
                        int p = 2;
                        double subtotal1 = 0;
                        while (dtrowClr.Rows[indx - p][1].ToString() == brnd)
                        {
                            if (e.Row.Cells[2].Text != "Brand Total" && e.Row.Cells[2].Text != "Brand Growth Total" && e.Row.Cells[2].Text != "Brand Degrowth Total")
                            {
                                double m1 = ((dtrowClr.Rows[indx - p][8] == null) || (dtrowClr.Rows[indx - p][8].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[indx - p][8].ToString()));
                                double m2 = ((dtrowClr.Rows[indx - p][9] == null) || (dtrowClr.Rows[indx - p][9].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[indx - p][9].ToString()));

                                if (m1 > m2)

                                    subtotal1 = subtotal1 + ((dtrowClr.Rows[indx - p][9] == null) || (dtrowClr.Rows[indx - p][9].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[indx - p][9].ToString()));
                            }
                            dtrowClr.Rows[indx - p][l].ToString();
                            p++;
                            if (indx - p < 0)
                                break;
                        }

                        e.Row.Cells[l].Text = subtotal1.ToString();
                        dtrowClr.Rows[e.Row.RowIndex][l] = subtotal1;
                        if (e.Row.Cells[l].Text != "0")
                            e.Row.Cells[l].Attributes.Add("style", "background-color:#ff726f;font-weight:Bold;");
                    }
                }

            }

            //degrowth and growth color

            double m11 = ((e.Row.Cells[9].Text == null) || (e.Row.Cells[9].Text == "") || (e.Row.Cells[9].Text == "&nbsp;") ? 0 : Convert.ToDouble(e.Row.Cells[9].Text));
            double m12 = ((e.Row.Cells[8].Text == null) || (e.Row.Cells[8].Text == "") || (e.Row.Cells[8].Text == "&nbsp;") ? 0 : Convert.ToDouble(e.Row.Cells[8].Text));
           
            if (m11 < m12)
            {
                if (e.Row.Cells[2].Text != "Product Total" && e.Row.Cells[2].Text != "Product growth Total" && e.Row.Cells[2].Text != "Product degrowth Total")
                    e.Row.Cells[9].Attributes.Add("style", "background-color:#ff726f;font-weight:Bold;");
            }
            else if (m11 > m12)
            {
                if (e.Row.Cells[2].Text != "Product Total" && e.Row.Cells[2].Text != "Product growth Total" && e.Row.Cells[2].Text != "Product degrowth Total")
                    e.Row.Cells[9].Attributes.Add("style", "background-color:#B2D2A4;font-weight:Bold;");
            }


            //6 month total

            double tqty1 = 0;

            for (int i = 4; i < 10; i++)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    if (e.Row.Cells[i].Text != "&nbsp;" && e.Row.Cells[i].Text != "0" && e.Row.Cells[i].Text != "-" && e.Row.Cells[i].Text != "")
                    {
                        tqty1 = tqty1 + Convert.ToDouble(e.Row.Cells[i].Text);
                    }
                }
                e.Row.Cells[10].Text = tqty1.ToString();
                dtrowClr.Rows[indx][10] = tqty1;

            }



            //grand total

            for (int l = 4, j = 0; l < 10; l++)
            {
                if (e.Row.RowIndex == dtrowClr.Rows.Count - 3)
                {
                    e.Row.Cells[2].Text = "Grand Product Total";
                    e.Row.Cells[2].Attributes.Add("style", "color:red;font-weight:bold;");
                    e.Row.Cells[l].Attributes.Add("style", "color:red;font-weight:bold;");


                }
                if (e.Row.Cells[2].Text == "Product Total") 
                {
                    Double appl = (e.Row.Cells[l].Text == "") || (e.Row.Cells[l].Text == "&nbsp;") ? 0 : Convert.ToDouble(e.Row.Cells[l].Text);
                    Double pApplT = (dtrowClr.Rows[dtrowClr.Rows.Count - 3][l] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 3][l].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[dtrowClr.Rows.Count - 3][l].ToString());

                    dtrowClr.Rows[dtrowClr.Rows.Count - 3][l] = (pApplT + appl).ToString();
                }

                j++;
            }



            for (int l = 4, j = 0; l < 10; l++)
            {
                if (e.Row.RowIndex == dtrowClr.Rows.Count - 2)
                {
                    e.Row.Cells[2].Text = "Grand Product Degrowth Total";
                    e.Row.Cells[2].Attributes.Add("style", "color:red;font-weight:bold;");
                    e.Row.Cells[l].Attributes.Add("style", "color:red;font-weight:bold;");


                }
                if (e.Row.Cells[2].Text == "Product Degrowth Total") 
                {
                    Double appl = (e.Row.Cells[l].Text == "") || (e.Row.Cells[l].Text == "&nbsp;") ? 0 : Convert.ToDouble(e.Row.Cells[l].Text);
                    Double pApplT = (dtrowClr.Rows[dtrowClr.Rows.Count - 2][l] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 2][l].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[dtrowClr.Rows.Count - 2][l].ToString());

                    dtrowClr.Rows[dtrowClr.Rows.Count - 2][l] = (pApplT + appl).ToString();
                }

                j++;
            }

            for (int l = 4, j = 0; l < 10; l++)
            {
                if (e.Row.RowIndex == dtrowClr.Rows.Count - 1)
                {
                    e.Row.Cells[2].Text = "Grand Product Growth Total";
                    e.Row.Cells[2].Attributes.Add("style", "color:red;font-weight:bold;");
                    e.Row.Cells[l].Attributes.Add("style", "color:red;font-weight:bold;");


                }
                if (e.Row.Cells[2].Text == "Product Growth Total") 
                {
                    Double appl = (e.Row.Cells[l].Text == "") || (e.Row.Cells[l].Text == "&nbsp;") ? 0 : Convert.ToDouble(e.Row.Cells[l].Text);
                    Double pApplT = (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString() == "") ? 0 : Convert.ToDouble(dtrowClr.Rows[dtrowClr.Rows.Count - 1][l].ToString());

                    dtrowClr.Rows[dtrowClr.Rows.Count - 1][l] = (pApplT + appl).ToString();
                }

                j++;
            }






            e.Row.Cells[1].Wrap = false;
            e.Row.Cells[2].Wrap = false;


        }
           
       
    }

    
    public override void VerifyRenderingInServerForm(Control control)
    {
    }



}