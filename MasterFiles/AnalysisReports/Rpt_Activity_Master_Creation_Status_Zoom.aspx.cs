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

public partial class MasterFiles_AnalysisReports_Rpt_Activity_Master_Creation_Status_Zoom : System.Web.UI.Page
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
    string Act_SlNo = string.Empty;
    string Act_Name = string.Empty;
    string Day = string.Empty;
    string Act_Mode = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            //div_code = Session["div_code"].ToString();
            //sMode = Request.QueryString["cMode"].ToString();
            div_code = Request.QueryString["div_code"].ToString();
            sf_code = Request.QueryString["sf_code"].ToString();
            FMonth = Request.QueryString["FMonth"].ToString();
            FYear = Request.QueryString["Fyear"].ToString();
            Act_SlNo = Request.QueryString["Act_SlNo"].ToString();
            Act_Name = Request.QueryString["Act_Name"].ToString();
            strFieledForceName = Request.QueryString["sf_name"].ToString();
            Act_Mode = Request.QueryString["Act_Mode"].ToString();

            SalesForce sf = new SalesForce();
            string strFrmMonth = sf.getMonthName(FMonth);
            //string strToMonth = sf.getMonthName(TMonth);
            lblHead.Text = "DCR Activity Status - " + strFrmMonth + " " + FYear;
            LblForceName.Text = "Field Force Name : " + strFieledForceName;
            lblActName.Text = "Activity Name : " + Act_Name;
            // txtsub.Text = "Coverage Analysis - " + strFrmMonth + " " + FYear;
            FillReport();
        }
    }

    private void FillReport()
    {
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        string sProc_Name = "";
        if (Request.QueryString["Act_Mode"].ToString() == "0")
        {
            sProc_Name = "sp_DCR_Activity_Status_View";
        }
        else
        {
            sProc_Name = "sp_DCR_Activity_Status_Modwise_View";
        }

        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@Msf_code", sf_code);
        cmd.Parameters.AddWithValue("@cMnth", Convert.ToInt32(FMonth));
        cmd.Parameters.AddWithValue("@cYrs", Convert.ToInt32(FYear));
        cmd.Parameters.AddWithValue("@Actv_Slno", Act_SlNo);

        if (Request.QueryString["Act_Mode"].ToString() != "0")
        {
            cmd.Parameters.AddWithValue("@Actv_Mode", Request.QueryString["Act_Mode"].ToString());
        }

        //cmd.Parameters.AddWithValue("@Day", Day);
        cmd.CommandTimeout = 600;
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        con.Close();
        dtrowClr = dsts.Tables[0].Copy();
        dsts.Tables[0].Columns.Remove("Sf_Code");
        dsts.Tables[0].Columns.Remove("clr");
        dsts.Tables[0].Columns.Remove("Sf_Code1");
        if (Request.QueryString["Act_Mode"].ToString() != "0")
        {
            dsts.Tables[0].Columns.Remove("Trans_Detail_Info_Code");
        }
        dsts.Tables[0].Columns.Remove("Act_Day");
        dsts.Tables[0].Columns.Remove("0");
        GrdFixation.DataSource = dsts;
        GrdFixation.DataBind();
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

            GridViewRow objgridviewrow1 = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell1 = new TableCell();

            DB_EReporting db = new DB_EReporting();
            string strQry = "";
            string strQry1 = "";

            strQry = " select distinct Activity_SlNo,Control_Id,Field_Name,Creation_Id,cast((Order_by)as int)Order_by  from mas_dynamic_screen_creation where division_code='" + div_code + "' and Active_Flag=0 and Activity_SlNo='" + Act_SlNo + "'  order by Order_by ";

            dsDoctor = db.Exec_DataSet(strQry);

            #region Merge cells

            AddMergedCells(objgridviewrow, objtablecell, 0, "S.No", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "FieldForce Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Designation Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "HQ", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Emp.Code", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "DOJ", "#0097AC", true);

            if (Request.QueryString["Act_Mode"].ToString() == "1")
            {
                AddMergedCells(objgridviewrow, objtablecell, 0, "Doctor Name", "#0097AC", true);
            }
            else if (Request.QueryString["Act_Mode"].ToString() == "2")
            {
                AddMergedCells(objgridviewrow, objtablecell, 0, "Chemist Name", "#0097AC", true);
            }
            else if (Request.QueryString["Act_Mode"].ToString() == "3")
            {
                AddMergedCells(objgridviewrow, objtablecell, 0, "Stockist Name", "#0097AC", true);
            }
            else if (Request.QueryString["Act_Mode"].ToString() == "4")
            {
                AddMergedCells(objgridviewrow, objtablecell, 0, "UnlstDr Name", "#0097AC", true);
            }
            else if (Request.QueryString["Act_Mode"].ToString() == "5")
            {
                AddMergedCells(objgridviewrow, objtablecell, 0, "Hospital Name", "#0097AC", true);
            }
            else if (Request.QueryString["Act_Mode"].ToString() == "6")
            {
                AddMergedCells(objgridviewrow, objtablecell, 0, "CIP Name", "#0097AC", true);
            }
            AddMergedCells(objgridviewrow, objtablecell, 0, "Date", "#0097AC", true);

            if (dsDoctor.Tables[0].Rows.Count > 0)
            {
                AddMergedCells(objgridviewrow, objtablecell, (dsDoctor.Tables[0].Rows.Count), "Question Name", "#0097AC", false);
            }
            foreach (DataRow dtRow in dsDoctor.Tables[0].Rows)
            {
                AddMergedCells(objgridviewrow1, objtablecell1, 0, dtRow["Field_Name"].ToString(), "#0097AC", false);
            }

            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);
            objGridView.Controls[0].Controls.AddAt(1, objgridviewrow1);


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
        objtablecell.Style.Add("background-color", backcolor);
        objtablecell.Style.Add("color", "white");
        objtablecell.Style.Add("border-color", "black");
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

            int a = 0;
            if (Request.QueryString["Act_Mode"].ToString() == "0")
            {
                a = 6;
            }
            else //if (Request.QueryString["Act_Mode"].ToString() == "1")
            {
                a = 7;
            }

            for (int i = a, j = 0; i < e.Row.Cells.Count; i++)
            {
                if (e.Row.Cells[i].Text == "0" || e.Row.Cells[i].Text == "" || e.Row.Cells[i].Text == "-" || e.Row.Cells[i].Text == "&nbsp;")
                {
                    e.Row.Cells[i].Text = "-";
                    e.Row.Cells[i].Attributes.Add("style", "color:black;font-weight:normal;");
                }
                e.Row.Cells[i].Attributes.Add("align", "center");

                e.Row.Cells[i].Wrap = false;
            }
            if (Request.QueryString["Act_Mode"].ToString() == "0")
            {
                if (e.Row.Cells[a].Text != "&nbsp;" && e.Row.Cells[a].Text != "0" && e.Row.Cells[a].Text != "-")
                {
                    HyperLink hLink = new HyperLink();
                    hLink.Text = e.Row.Cells[a].Text;
                    hLink.Attributes.Add("class", "btnDrSn");
                    hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "', '" + Request.QueryString["FMonth"].ToString() + "', '" + Request.QueryString["Fyear"].ToString() + "','" + Request.QueryString["Act_SlNo"].ToString() + "', '" + Request.QueryString["Act_Name"].ToString() + "', '" + Convert.ToString(dtrowClr.Rows[indx][2].ToString()) + "', '" + Convert.ToString(dtrowClr.Rows[indx][10].ToString()) + "','" + Request.QueryString["Act_Mode"].ToString() + "', '" + Convert.ToString(dtrowClr.Rows[indx][8].ToString()) + "', '" + Convert.ToString(dtrowClr.Rows[indx][10].ToString()) + "','"+div_code+"')");
                    hLink.ToolTip = "Click here";
                    hLink.Attributes.Add("style", "cursor:pointer");
                    hLink.Font.Underline = true;
                    hLink.ForeColor = System.Drawing.Color.Blue;
                    e.Row.Cells[a].Controls.Add(hLink);
                    e.Row.Cells[a].Attributes.Add("align", "center");
                    //j = j + 1;
                }
            }
            else
            {
                if (e.Row.Cells[a].Text != "&nbsp;" && e.Row.Cells[a].Text != "0" && e.Row.Cells[a].Text != "-")
                {
                    HyperLink hLink = new HyperLink();
                    hLink.Text = e.Row.Cells[a].Text;
                    hLink.Attributes.Add("class", "btnDrSn");
                    hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "', '" + Request.QueryString["FMonth"].ToString() + "', '" + Request.QueryString["Fyear"].ToString() + "','" + Request.QueryString["Act_SlNo"].ToString() + "', '" + Request.QueryString["Act_Name"].ToString() + "', '" + Convert.ToString(dtrowClr.Rows[indx][2].ToString()) + "', '" + Convert.ToString(dtrowClr.Rows[indx][12].ToString()) + "','" + Request.QueryString["Act_Mode"].ToString() + "', '" + Convert.ToString(dtrowClr.Rows[indx][8].ToString()) + "', '" + Convert.ToString(dtrowClr.Rows[indx][10].ToString()) + "','" + div_code + "')");
                    hLink.ToolTip = "Click here";
                    hLink.Attributes.Add("style", "cursor:pointer");
                    hLink.Font.Underline = true;
                    hLink.ForeColor = System.Drawing.Color.Blue;
                    e.Row.Cells[a].Controls.Add(hLink);
                    e.Row.Cells[a].Attributes.Add("align", "center");
                    //j = j + 1;
                }
            }
            try
            {
                int j = Convert.ToInt32(e.Row.Cells[0].Text) - 1;
                e.Row.Attributes.Add("style", "background-color:" + "#" + Convert.ToString(dtrowClr.Rows[j][7].ToString()));
            }
            catch
            {
                e.Row.Attributes.Add("style", "background-color:" + "#FFFFFF");
            }
            //e.Row.Cells[6].Attributes.Add("style", "background-color:#ffdab9");
            e.Row.Cells[6].Style.Add("color", "Red");
            e.Row.Cells[6].Style.Add("border-color", "black");
            #endregion
            //
            e.Row.Cells[1].Wrap = false;
            e.Row.Cells[2].Wrap = false;
            e.Row.Cells[3].Wrap = false;
            e.Row.Cells[4].Wrap = false;
            e.Row.Cells[5].Wrap = false;

            //e.Row.Cells[7].Wrap = false;
        }
    }
}



