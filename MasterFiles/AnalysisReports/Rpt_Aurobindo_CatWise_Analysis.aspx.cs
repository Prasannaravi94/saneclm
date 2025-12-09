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
using System.Drawing;
using DBase_EReport;
using System.Data;
using System.Data.SqlClient;
using System.Text;

public partial class MasterFiles_AnalysisReports_Rpt_Aurobindo_CatWise_Analysis : System.Web.UI.Page
{
    DataSet dsDoctor = null;
    DataSet dsMailCompose = null;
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
    DataSet dsSalesForce = null;
    DataSet dsDocMet = null;
    DataSet dsCov = null;
    string strmode = string.Empty;
    string strFieledForceName = string.Empty;
    string sCurrentDate = string.Empty;
    DataSet dsFF = new DataSet();
    DataSet dsdoc = new DataSet();
    DataSet dsUndoc = new DataSet();
    DataSet dsFw = new DataSet();
    DataSet dsField = new DataSet();
    DataSet dsNoFW = new DataSet();
    DataSet dsleave = new DataSet();
    DataSet dsCall = new DataSet();
    DataSet dsworkday = new DataSet();
    DataSet dsJwMet = new DataSet();
    DataSet dsJwSeen = new DataSet();
    DataSet dsdocseen = new DataSet();
    SalesForce dcrdoc = new SalesForce();
    List<int> iLstVstCnt = new List<int>();
    DataSet dschem = new DataSet();
    DataTable dtrowClr = new System.Data.DataTable();
    int imissed_dr = 0;
    string screen_name = string.Empty;
    DB_EReporting db = new DB_EReporting();
    string query = string.Empty;
    SalesForce sf = new SalesForce();
    string strFrmMonth = string.Empty;
    DataSet ds = new DataSet();
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        //sMode = Request.QueryString["cMode"].ToString();
        sf_code = Request.QueryString["sf_code"].ToString();
        FMonth = Request.QueryString["FMonth"].ToString();
        FYear = Request.QueryString["Fyear"].ToString();
        //strmode = Request.QueryString["Vacant"].ToString();
        strFieledForceName = Request.QueryString["sf_name"].ToString();

        strFrmMonth = sf.getMonthName(FMonth);

        //string strToMonth = sf.getMonthName(TMonth);
        lblHead.Text = "Visit Fixation - " + strFrmMonth + " " + FYear;
        LblForceName.Text = "Field Force Name : " + strFieledForceName;
        //lblFrom.Text = strFieledForceName;
        //txtsub.Text = "Coverage Analysis - " + strFrmMonth + " " + FYear;
        screen_name = "Visit Fixation";
        if (!Page.IsPostBack)
        {
           // FillList();
            FillReport();

        }

    }
    //private void FillList()
    //{
    //    SalesForce sf = new SalesForce();
    //    dsSalesForce = sf.SalesForceListMgrGet(div_code, sf_code);
    //    if (dsSalesForce.Tables[0].Rows.Count > 0)
    //    {

    //        lstFruits.DataTextField = "sf_name";
    //        lstFruits.DataValueField = "sf_code";
    //        lstFruits.DataSource = dsSalesForce;
    //        lstFruits.DataBind();

    //    }

    //}
    private void FillReport()
    {
        // int months = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
        int cmonth = Convert.ToInt32(FMonth);
        int cyear = Convert.ToInt32(FYear);

        //int iMn = 0, iYr = 0;
        //DataTable dtMnYr = new DataTable();
        //dtMnYr.Columns.Add("INX", typeof(int)).AutoIncrement = true;
        //dtMnYr.Columns.Add("MNTH", typeof(int));
        //dtMnYr.Columns.Add("YR", typeof(int));
        ////
        //while (months >= 0)
        //{
        //    if (cmonth == 13)
        //    {
        //        cmonth = 01; iMn = cmonth; cyear = cyear + 1; iYr = cyear;
        //    }
        //    else
        //    {
        //        iMn = cmonth; iYr = cyear;
        //    }
        //    dtMnYr.Rows.Add(null, iMn, iYr);
        //    months--; cmonth++;
        //}
        //
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        string sProc_Name = "";

        sProc_Name = "CategoryWiseAnalysisAurobindo";//Coverage_Analysis

        //string sqry = "EXEC visit_fixation_Cat " + Convert.ToInt32(div_code) + ",'" + ddlFieldForce.SelectedValue.ToString() + "',"+dtMnYr+"";
        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@MSf_Code", sf_code);
        cmd.Parameters.AddWithValue("@CMonth", cmonth);
        cmd.Parameters.AddWithValue("@CYear", cyear);
        //cmd.Parameters.AddWithValue("@Vacant", strmode);
        cmd.CommandTimeout = 600;
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        con.Close();
        dtrowClr = dsts.Tables[0].Copy();

        dsts.Tables[0].Columns.RemoveAt(10);
        dsts.Tables[0].Columns.RemoveAt(8);
        dsts.Tables[0].Columns.RemoveAt(1);
        //changes done by Vasanthi-Begin
        //dsts.Tables[0].Columns["sf_name"].SetOrdinal(1);
        //dsts.Tables[0].Columns["hq"].SetOrdinal(2);
        //dsts.Tables[0].Columns["desg"].SetOrdinal(3);
        //End
        GrdFixation.DataSource = dsts;
        GrdFixation.DataBind();
    }
    protected void GrdFixation_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;
            int k = e.Row.Cells.Count - 5;
            //
            #region Calculations

            int kz = 0;
            int kz1 = 0;
            int noofvisit = 0;
            int missed = 0;

            for(int i=12,j=0;i<e.Row.Cells.Count-5;i++)
            {
                //for(int j=0;j<ds.Tables[0].Rows.Count;j++)
                //{
                noofvisit = Convert.ToInt32(ds.Tables[0].Rows[j]["No_of_visit"].ToString());
                if (Convert.ToInt32(ds.Tables[0].Rows[j]["No_of_visit"].ToString()) > 1)
                    {
                      
                        kz = kz+Convert.ToInt32(e.Row.Cells[i+1].Text == "" || e.Row.Cells[i + 1].Text == "&nbsp;" || e.Row.Cells[i + 1].Text == "-" ? "0" : e.Row.Cells[i + 1].Text) * noofvisit;
                        kz = kz + Convert.ToInt32(e.Row.Cells[i + 2].Text =="" || e.Row.Cells[i + 2].Text == "&nbsp;" || e.Row.Cells[i + 2].Text == "-" ? "0" : e.Row.Cells[i + 2].Text) * (noofvisit-1);
                        kz1 = Convert.ToInt32(e.Row.Cells[i+2].Text =="0" || e.Row.Cells[i + 2].Text == "&nbsp;" || e.Row.Cells[i + 2].Text == "-" ? "0" : e.Row.Cells[i + 2].Text) * (noofvisit-1);
                        kz1 = kz1+Convert.ToInt32(e.Row.Cells[i + 3].Text=="" || e.Row.Cells[i + 3].Text == "&nbsp;" || e.Row.Cells[i + 3].Text == "-" ? "0": e.Row.Cells[i + 3].Text) * (noofvisit);
                        missed = Convert.ToInt32(e.Row.Cells[i + 3].Text=="" || e.Row.Cells[i + 3].Text == "&nbsp;" || e.Row.Cells[i + 3].Text == "-" ?  "0" : e.Row.Cells[i + 3].Text);
                    i = i + 3;
                    }
                    else
                    {
                    kz = kz + Convert.ToInt32(e.Row.Cells[i+1].Text=="" || e.Row.Cells[i + 1].Text == "&nbsp;" || e.Row.Cells[i + 1].Text == "-" ? "0": e.Row.Cells[i + 1].Text) * noofvisit;
                    kz1 = kz1 + Convert.ToInt32(e.Row.Cells[i + 2].Text=="" || e.Row.Cells[i + 2].Text == "&nbsp;" || e.Row.Cells[i + 2].Text == "-" ? "0": e.Row.Cells[i + 2].Text) * (noofvisit);
                    missed = missed + Convert.ToInt32(e.Row.Cells[i + 2].Text=="" || e.Row.Cells[i + 2].Text== "&nbsp;" || e.Row.Cells[i + 2].Text == "-" ? "0": e.Row.Cells[i + 2].Text);
                    i = i + 2;
                    }
                j++;
                   // break;

                //}
            }

            e.Row.Cells[e.Row.Cells.Count - 5].Text = kz.ToString();
            e.Row.Cells[e.Row.Cells.Count - 4].Text = kz1.ToString();
            e.Row.Cells[e.Row.Cells.Count - 3].Text = missed.ToString();

            if(e.Row.Cells[9].Text!="" && e.Row.Cells[9].Text!="-" && e.Row.Cells[9].Text != "&nbsp;")
            {
                e.Row.Cells[e.Row.Cells.Count - 1].Text = (kz / Convert.ToDecimal(e.Row.Cells[9].Text =="" || e.Row.Cells[9].Text == "&nbsp;" ? "0" : e.Row.Cells[9].Text) *100).ToString("0.00");
            }

            //if (dtrowClr.Rows[indx][1].ToString().Substring(0, 3) == "MGR" || dtrowClr.Rows[indx][1].ToString().ToLower().Trim() == "admin")
            //{
            //}

            //for (int l = 8; l < e.Row.Cells.Count; l++)
            //{
            //    int iDys = (e.Row.Cells[l + 6].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[l + 6].Text);
            //    int iTtl_Drs = (e.Row.Cells[l].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[l].Text);
            //    int iDrs_Mt = (e.Row.Cells[l + 1].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[l + 1].Text);
            //    int iDrs_Sn = (e.Row.Cells[l + 9].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[l + 9].Text);
            //    int iChem_Sn = (e.Row.Cells[l + 11].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[l + 11].Text);
            //    int iDrs_Msd = iTtl_Drs - iDrs_Mt;
            //    e.Row.Cells[l + 3].Text = iDrs_Msd.ToString();
            //    int iJDys = (e.Row.Cells[l + 13].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[l + 13].Text);
            //    int iJDrs_Seen = (e.Row.Cells[l + 15].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[l + 15].Text);


            //    int iDrs_Rpt = (e.Row.Cells[l + 17].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[l + 17].Text);
            //    if (iTtl_Drs != 0)
            //    {
            //        e.Row.Cells[l + 2].Text = (Decimal.Divide((iDrs_Mt * 100), iTtl_Drs)).ToString("0.##");
            //        e.Row.Cells[l + 18].Text = (Decimal.Divide((iDrs_Rpt * 100), iTtl_Drs)).ToString("0.##");

            //    }
            //    if (iDys != 0)
            //    {
            //        e.Row.Cells[l + 10].Text = (Decimal.Divide(iDrs_Sn, iDys)).ToString("0.##");
            //        e.Row.Cells[l + 12].Text = (Decimal.Divide(iChem_Sn, iDys)).ToString("0.##");

            //    }
            //    if (iJDys != 0)
            //    {
            //        e.Row.Cells[l + 16].Text = (Decimal.Divide(iJDrs_Seen, iJDys)).ToString("0.##");
            //    }

            //    l += 19;
            //}

            //for (int i = 8, j = 0; i < e.Row.Cells.Count; i++)
            //{

            //    if (e.Row.Cells[i].Text != "0" && e.Row.Cells[i].Text != "-")
            //    {
            //    }
            //    else if (e.Row.Cells[i].Text == "0")
            //    {
            //        if (e.Row.Cells[i].Text == "0")
            //        {
            //            e.Row.Cells[i].Text = "-";
            //            e.Row.Cells[i].Attributes.Add("style", "color:black;font-weight:normal;");
            //        }
            //    }
            //    e.Row.Cells[i].Attributes.Add("align", "center");
            //}


            ////RP 
            //int A = 9;
            //int i1 = 17;
            //{

            //    {
            //        HyperLink hLink = new HyperLink();
            //        hLink.Text = e.Row.Cells[i1].Text;
            //        hLink.Attributes.Add("class", "btnDrSn");
            //        hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + FMonth + "', '" + FYear + "', '" + TMonth + "', '" + TYear + "','" + "2" + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "','" + strmode + "')");
            //        hLink.ToolTip = "Click here";
            //        hLink.Attributes.Add("style", "cursor:pointer");
            //        hLink.Font.Underline = true;
            //        hLink.ForeColor = System.Drawing.Color.Blue;
            //        e.Row.Cells[i1].Controls.Add(hLink);
            //    }

            //    int i2 = 19;

            //    {
            //        HyperLink hLink = new HyperLink();
            //        hLink.Text = e.Row.Cells[i2].Text;
            //        hLink.Attributes.Add("class", "btnDrMt");
            //        hLink.Attributes.Add("onclick", "javascript:showModalPopUpChmst('" + sf_code + "',  '" + FMonth + "', '" + FYear + "', '" + TMonth + "', '" + TYear + "','" + "2" + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");
            //        hLink.ToolTip = "Click here";
            //        hLink.Attributes.Add("style", "cursor:pointer");
            //        hLink.Font.Underline = true;
            //        hLink.ForeColor = System.Drawing.Color.Fuchsia;
            //        e.Row.Cells[i2].Controls.Add(hLink);
            //    }
            //}
            ////RP  

            //try
            //{
            //    int j = Convert.ToInt32(e.Row.Cells[0].Text) - 1;
            //    e.Row.Attributes.Add("style", "background-color:" + "#" + Convert.ToString(dtrowClr.Rows[j][7].ToString()));
            //}
            //catch
            //{
            //    e.Row.Attributes.Add("style", "background-color:" + "#FFFFFF");
            //}

            #endregion
            //
            //e.Row.Cells[1].Wrap = false;
            e.Row.Cells[2].Wrap = false;
            e.Row.Cells[3].Wrap = false;
            e.Row.Cells[4].Wrap = false;
            e.Row.Cells[5].Wrap = false;
            e.Row.Cells[6].Wrap = false;
            e.Row.Cells[7].Wrap = false;
        }
    }


    protected void GrdFixation_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Creating a gridview object            
            GridView objGridView = (GridView)sender;

            //Creating a gridview row object
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);

            //Creating a table cell object
            TableCell objtablecell = new TableCell();

            #region Merge cells

            AddMergedCells(objgridviewrow, objtablecell, 0, "#", "#91DDCF", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Zone", "#91DDCF", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Region", "#91DDCF", true);


            AddMergedCells(objgridviewrow, objtablecell, 0, "Emp Code", "#91DDCF", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "SO Name", "#91DDCF", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "HQ Name", "#91DDCF", true);

            AddMergedCells(objgridviewrow, objtablecell, 0, "Designation", "#91DDCF", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Joining Date", "#91DDCF", true);


            //AddMergedCells(objgridviewrow, objtablecell, 5, "Call Details", "#91DDCF", true);
            //AddMergedCells(objgridviewrow, objtablecell, 4, "Attendance", "#91DDCF", true);
            //AddMergedCells(objgridviewrow, objtablecell, 4, "Summary", "#91DDCF", true);
            //AddMergedCells(objgridviewrow, objtablecell, 4, "Joint Work", "#91DDCF", true);
            //AddMergedCells(objgridviewrow, objtablecell, 2, "Repeated Calls", "#91DDCF", true);
            //Lastly add the gridrow object to the gridview object at the 0th position
            //Because, the header row position is 0.
            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);

            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell2 = new TableCell();



            query = "select Doc_Cat_Name,Doc_Cat_Code,No_of_visit from Mas_Doctor_Category where Division_Code='" + div_code+"' and Doc_Cat_Active_Flag=0 and Analysis_needed=1";

            ds = db.Exec_DataSet(query);

            //string strFrmMonth = sf.getMonthName(FMonth);

            AddMergedCells(objgridviewrow, objtablecell, 4, strFrmMonth+"-"+FYear, "#91DDCF", true); /*#91DDCF*/ 



            AddMergedCells(objgridviewrow2, objtablecell2, 0, "Total Docs in List", "#91DDCF", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "Total Calls in List", "#91DDCF", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "Total Doctors Met", "#91DDCF", false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "Total Calls Met", "#91DDCF", false);

            for(int i=0;i<ds.Tables[0].Rows.Count;i++)
            {
                if (Convert.ToInt32(ds.Tables[0].Rows[i]["No_of_visit"].ToString()) > 1)
                {
                    AddMergedCells(objgridviewrow, objtablecell, 4, ds.Tables[0].Rows[i]["Doc_Cat_Name"].ToString()+" "+ "Visited Doctors", "#91DDCF", true);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, "In List", "#91DDCF", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, "Met Twice & Above", "#91DDCF", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, "Met Once", "#91DDCF", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, "Missed", "#91DDCF", false);
                }
                else
                {
                    AddMergedCells(objgridviewrow, objtablecell, 3, ds.Tables[0].Rows[i]["Doc_Cat_Name"].ToString() + " " + "Visited Doctors", "#91DDCF", true);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, "In List", "#91DDCF", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, "Met Twice & Above", "#91DDCF", false);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, "Missed", "#91DDCF", false);
                }

            }
            AddMergedCells(objgridviewrow, objtablecell, 0, "Total Actual  Calls met as per policy", "#91DDCF", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Total Missed calls as per policy", "#91DDCF", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Total Missed Doctors", "#91DDCF", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Visit Frequency %", "#91DDCF", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Coverage %", "#91DDCF", true);


            //AddMergedCells(objgridviewrow2, objtablecell2, 0, "Days Worked", "#91DDCF", false);
            //AddMergedCells(objgridviewrow2, objtablecell2, 0, "Days Field", "#91DDCF", false);
            //AddMergedCells(objgridviewrow2, objtablecell2, 0, "Days Non Field", "#91DDCF", false);
            //AddMergedCells(objgridviewrow2, objtablecell2, 0, "Days On Leave", "#91DDCF", false);


            //AddMergedCells(objgridviewrow2, objtablecell2, 0, "Doctors Calls Seen", "#91DDCF", false);
            //AddMergedCells(objgridviewrow2, objtablecell2, 0, "Call Average", "#91DDCF", false);
            //AddMergedCells(objgridviewrow2, objtablecell2, 0, "Chemist Calls Seen", "#91DDCF", false);
            //AddMergedCells(objgridviewrow2, objtablecell2, 0, "Call Average", "#91DDCF", false);

            //AddMergedCells(objgridviewrow2, objtablecell2, 0, "Days", "#91DDCF", false);
            //AddMergedCells(objgridviewrow2, objtablecell2, 0, "Calls Met", "#91DDCF", false);
            //AddMergedCells(objgridviewrow2, objtablecell2, 0, "Calls Seen", "#91DDCF", false);
            //AddMergedCells(objgridviewrow2, objtablecell2, 0, "Call Average", "#91DDCF", false);
            //AddMergedCells(objgridviewrow2, objtablecell2, 0, "Met", "#91DDCF", false);
            //AddMergedCells(objgridviewrow2, objtablecell2, 0, "Coverage (%)", "#91DDCF", false);
            objGridView.Controls[0].Controls.AddAt(1, objgridviewrow2);
            #endregion
        }
    }
    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        objtablecell.ColumnSpan = colspan;
        if ((colspan == 0) && bRowspan)
        {
            objtablecell.RowSpan = 2;
        }
        if (objgridviewrow.RowIndex == 1)
        {
            objtablecell.Attributes.Add("class", "stickyFirstRow");
        }
        else
        {
            objtablecell.Attributes.Add("class", "stickySecondRow");
        }
        objtablecell.Style.Add("background-color", backcolor);
        //objtablecell.Style.Add("color", "white");
        //    objtablecell.Style.Add("border-color", "black");
        objtablecell.HorizontalAlign = HorizontalAlign.Center;

        objgridviewrow.Cells.Add(objtablecell);
    }
}