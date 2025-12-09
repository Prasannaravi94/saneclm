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
public partial class MasterFiles_AnalysisReports_Rpt_Activity_Master_Creation_Status : System.Web.UI.Page
{
    DataTable dsDoctor_mode1 = null;
    DataSet dsDoctor = null;
    DataSet dsDoctor_mode = null;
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
    string Mode = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {

        //div_code = Session["div_code"].ToString();
        //sMode = Request.QueryString["cMode"].ToString();

        div_code = Request.QueryString["div_code"].ToString();
        sf_code = Request.QueryString["sf_code"].ToString();
        FMonth = Request.QueryString["FMonth"].ToString();
        FYear = Request.QueryString["Fyear"].ToString();
        Mode = Request.QueryString["Mode"].ToString();


        strFieledForceName = Request.QueryString["sf_name"].ToString();
        SalesForce sf = new SalesForce();
        string strFrmMonth = sf.getMonthName(FMonth);
        //string strToMonth = sf.getMonthName(TMonth);
        lblHead.Text = "DCR Activity Status - " + strFrmMonth + " " + FYear;
        LblForceName.Text = "Field Force Name : " + strFieledForceName;

        // txtsub.Text = "Coverage Analysis - " + strFrmMonth + " " + FYear;
        if (!Page.IsPostBack)
        {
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

        if (Request.QueryString["Mode"].ToString() == "1")
        {
            //  sProc_Name = "sp_DCR_Activity_Status_new";
            sProc_Name = "sp_DCR_Activity_Status_new";
        }
        else if (Request.QueryString["Mode"].ToString() == "2")
        {
            //sProc_Name = "sp_DCR_Activity_Status_Modwise";
            sProc_Name = "sp_DCR_Activity_Status_Modwise_Tot";
        }

        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@Msf_code", sf_code);
        cmd.Parameters.AddWithValue("@cMnth", Convert.ToInt32(FMonth));
        cmd.Parameters.AddWithValue("@cYrs", Convert.ToInt32(FYear));

        cmd.CommandTimeout = 600;
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        con.Close();
        if (Request.QueryString["Mode"].ToString() == "1")
        {
            dsts.Tables[0].Rows.Add();
        }
        dtrowClr = dsts.Tables[0].Copy();
        dsts.Tables[0].Columns.Remove("Sf_Code");
        dsts.Tables[0].Columns.Remove("clr");
        dsts.Tables[0].Columns.Remove("0");
        dsts.Tables[0].Columns.Remove("Sf_Code1");


        GrdFixation.DataSource = dsts;
        GrdFixation.DataBind();
    }

    protected void GrdFixation_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        DB_EReporting db = new DB_EReporting();
        string strQry1 = "";

        strQry1 = " select Distinct Activity_SlNo,Activity_Name from mas_activity where division_code='" + div_code + "' and Active_Flag=0 and Activity_For='0,' order  by Activity_SlNo ";

        dsDoctor_mode1 = db.Exec_DataTable(strQry1);

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;
            int k = e.Row.Cells.Count - 5;
            //
            #region Calculations
            int Act = 0;
            int Act_Mode = 1;
            for (int i = 6, j = 0; i < e.Row.Cells.Count; i++)
            {

                if (e.Row.Cells[i].Text == "0" || e.Row.Cells[i].Text == "" || e.Row.Cells[i].Text == "-" || e.Row.Cells[i].Text == "&nbsp;")
                {
                    e.Row.Cells[i].Text = "-";
                    e.Row.Cells[i].Attributes.Add("style", "color:black;font-weight:normal;");
                }
                e.Row.Cells[i].Attributes.Add("align", "center");
                if (Request.QueryString["Mode"].ToString() == "1")
                {
                    if (i > 6)
                    {
                        if (e.Row.Cells[i].Text != "&nbsp;" && e.Row.Cells[i].Text != "0" && e.Row.Cells[i].Text != "-")
                        {
                            string Act_SlNo = dsDoctor.Tables[0].Rows[Act].ItemArray.GetValue(0).ToString();
                            string Act_Name = dsDoctor.Tables[0].Rows[Act].ItemArray.GetValue(1).ToString();
                            HyperLink hLink = new HyperLink();
                            hLink.Text = e.Row.Cells[i].Text;
                            hLink.Attributes.Add("class", "btnDrSn");
                            hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "', '" + Request.QueryString["FMonth"].ToString() + "', '" + Request.QueryString["Fyear"].ToString() + "', '" + Act_SlNo + "', '" + Act_Name + "', '" + Convert.ToString(dtrowClr.Rows[indx][2].ToString()) + "','" + "0" + "','" + div_code + "')");
                            hLink.ToolTip = "Click here";
                            hLink.Attributes.Add("style", "cursor:pointer");
                            hLink.Font.Underline = true;
                            hLink.ForeColor = System.Drawing.Color.Blue;
                            e.Row.Cells[i].Controls.Add(hLink);
                            e.Row.Cells[i].Attributes.Add("align", "center");
                            //j = j + 1;
                        }
                        Act = Act + 1;
                    }
                }
                else if (Request.QueryString["Mode"].ToString() == "2")
                {
                    if (e.Row.Cells[i].Text != "&nbsp;" && e.Row.Cells[i].Text != "0" && e.Row.Cells[i].Text != "-")
                    {
                        string Act_SlNo = dsDoctor_mode.Tables[0].Rows[Act].ItemArray.GetValue(0).ToString();
                        string Act_Name = dsDoctor_mode.Tables[0].Rows[Act].ItemArray.GetValue(1).ToString();
                        if (e.Row.Cells[1].Text.ToLower() == "tmp")
                        {
                            HyperLink link1 = new HyperLink();
                            link1.Text = "<span>" + e.Row.Cells[i].Text + "</span>";

                            link1.Attributes.Add("onclick", "javascript:callServerButtonEventDCSHC('" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "', '" + Request.QueryString["FMonth"].ToString() + "', '" + Request.QueryString["Fyear"].ToString() + "', '" + Act_SlNo + "', '" + Act_Name + "', '" + Convert.ToString(dtrowClr.Rows[indx][2].ToString()) + "','" + Act_Mode + "','" + div_code + "','all')");

                            link1.NavigateUrl = "#";
                            e.Row.Cells[i].Controls.Add(link1);
                        }
                        else
                        {
                            
                            HyperLink hLink = new HyperLink();
                            hLink.Text = e.Row.Cells[i].Text;
                            hLink.Attributes.Add("class", "btnDrSn");
                            hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "', '" + Request.QueryString["FMonth"].ToString() + "', '" + Request.QueryString["Fyear"].ToString() + "', '" + Act_SlNo + "', '" + Act_Name + "', '" + Convert.ToString(dtrowClr.Rows[indx][2].ToString()) + "','" + Act_Mode + "','" + div_code + "')");
                            hLink.ToolTip = "Click here";
                            hLink.Attributes.Add("style", "cursor:pointer");
                            hLink.Font.Underline = true;
                            hLink.ForeColor = System.Drawing.Color.Blue;
                            e.Row.Cells[i].Controls.Add(hLink);
                            e.Row.Cells[i].Attributes.Add("align", "center");
                            //j = j + 1;
                        }
                    }

                    Act_Mode = Act_Mode + 1;

                    if (Act_Mode == 7)
                    {
                        Act = Act + 1;
                        Act_Mode = 1;
                    }
                }

                if (Request.QueryString["Mode"].ToString() == "1")
                {
                    int Act1 = 0;
                    for (int l1 = 1; l1 < 2; l1++)
                    {
                        if (e.Row.RowIndex == dtrowClr.Rows.Count - 1)
                        {

                            e.Row.Cells[l1].Text = "Total";
                            e.Row.Cells[l1].Attributes.Add("style", "color:black;font-weight:Bold;");

                        }
                        l1++;
                    }
                    for (int i1 =6; i1 < e.Row.Cells.Count; i1 += 2)
                    {

                        if (e.Row.RowIndex == dtrowClr.Rows.Count - 1)
                        {

                            string Act_SlNo = dsDoctor_mode1.Rows[Act1].ItemArray.GetValue(0).ToString();
                            string Act_Name = dsDoctor_mode1.Rows[Act1].ItemArray.GetValue(1).ToString();
                            e.Row.Cells[i1].Text = dtrowClr.Rows[dtrowClr.Rows.Count - 1][i1].ToString();
                            e.Row.Cells[i1].Attributes.Add("style", "color:black;font-weight:normal;");
                            HyperLink link1 = new HyperLink();
                            link1.Text = "<span>" + e.Row.Cells[i1].Text + "</span>";

                            link1.Attributes.Add("onclick", "javascript:callServerButtonEvent('" + sf_code + "' , '" + Request.QueryString["FMonth"].ToString() + "', '" + Request.QueryString["Fyear"].ToString() + "', '" + Act_SlNo + "','all')");

                            link1.NavigateUrl = "#";
                            e.Row.Cells[i1].Controls.Add(link1);
                            Act1 = Act1 + 1;
                        }

                        string appl = (e.Row.Cells[i1].Text == "") || (e.Row.Cells[i1].Text == "&nbsp;") || (e.Row.Cells[i1].Text == "-") ? "0" : e.Row.Cells[i1].Text.ToString();

                        int pApplT = (dtrowClr.Rows[dtrowClr.Rows.Count - 1][i1] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 1][i1].ToString() == "") ? 0 : Convert.ToInt32(dtrowClr.Rows[dtrowClr.Rows.Count - 1][i1].ToString());
                        string str2 = appl.ToString();
                        String[] strary = null;
                        int len1 = 0;
                        if (str2 != "0")
                        {
                            strary = str2.Split(',');
                            len1 = strary.Length;
                        }



                        dtrowClr.Rows[dtrowClr.Rows.Count - 1][i1] = (pApplT + len1).ToString();

                        //j1++;

                    }

                    //int sum = 0, sum1 = 0;
                    for (int i2 = 8; i2 < e.Row.Cells.Count; i2 += 3)
                    {

                        if (e.Row.RowIndex == dtrowClr.Rows.Count - 1)
                        {
                            e.Row.Cells[i2].Text = dtrowClr.Rows[dtrowClr.Rows.Count - 1][i2].ToString();
                            e.Row.Cells[i2].Attributes.Add("style", "color:black;font-weight:normal;");

                            Label mylbl = new Label();
                            mylbl.Text = "<span>" + e.Row.Cells[i2].Text + "</span>";

                        }

                        string appl1 = (e.Row.Cells[i2].Text == "") || (e.Row.Cells[i2].Text == "&nbsp;") || (e.Row.Cells[i2].Text == "-") ? "0" : e.Row.Cells[i2].Text.ToString();


                        int pApplT1 = (dtrowClr.Rows[dtrowClr.Rows.Count - 1][i2] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 1][i2].ToString() == "") ? 0 : Convert.ToInt32(dtrowClr.Rows[dtrowClr.Rows.Count - 1][i2].ToString());

                        string str2 = appl1.ToString();
                        String[] strary = null;
                        int len1 = 0;
                        if (str2 != "0")
                        {
                            strary = str2.Split(',');
                            len1 = strary.Length;
                        }

                        dtrowClr.Rows[dtrowClr.Rows.Count - 1][i2] = (pApplT1 + len1).ToString();
                        //j2++;

                    }
                    for (int i3 = 8; i3 < e.Row.Cells.Count; i3 += 3)
                    {
                        if (e.Row.RowIndex == dtrowClr.Rows.Count - 1)
                        {
                            e.Row.Cells[i3].Text = dtrowClr.Rows[dtrowClr.Rows.Count - 1][i3].ToString();
                            e.Row.Cells[i3].Attributes.Add("style", "color:black;font-weight:normal;");
                            Label mylbl = new Label();
                            mylbl.Text = "<span>" + e.Row.Cells[i3].Text + "</span>";
                        }
                        int appl1 = (e.Row.Cells[i3].Text == "") || (e.Row.Cells[i3].Text == "&nbsp;") || (e.Row.Cells[i3].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[i3].Text.ToString());
                        int pApplT1 = (dtrowClr.Rows[dtrowClr.Rows.Count - 1][i3] == null) || (dtrowClr.Rows[dtrowClr.Rows.Count - 1][i3].ToString() == "") ? 0 : Convert.ToInt32(dtrowClr.Rows[dtrowClr.Rows.Count - 1][i3].ToString());
                        dtrowClr.Rows[dtrowClr.Rows.Count - 1][i3] = (pApplT1 + appl1).ToString();
                    }
                }


            }
            if (Request.QueryString["Mode"].ToString() == "2")
            {
                if (e.Row.Cells[1].Text.ToLower() == "tmp")
                {
                    e.Row.Cells[0].Text = "";
                    e.Row.Cells[1].Text = "TOTAL";
                    e.Row.Cells[2].Text = "";
                    e.Row.Cells[3].Text = "";
                    e.Row.Cells[4].Text = "";
                    e.Row.Cells[5].Text = "";
                    e.Row.Cells[1].Attributes.Add("style", "color:red;font-weight:900;");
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

            #endregion
            //
            e.Row.Cells[1].Wrap = false;
            e.Row.Cells[2].Wrap = false;
            e.Row.Cells[3].Wrap = false;
            e.Row.Cells[4].Wrap = false;
            e.Row.Cells[5].Wrap = false;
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

            GridViewRow objgridviewrow1 = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell1 = new TableCell();

            GridViewRow objgridviewrow2 = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell2 = new TableCell();

            GridViewRow objgridviewrow3 = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell3 = new TableCell();

            DB_EReporting db = new DB_EReporting();
            string strQry = "";
            string strQry1 = "";

            strQry = " select Distinct Activity_SlNo,Activity_Name from mas_activity where division_code='" + div_code + "' and Active_Flag=0 and Activity_For='0,' order  by Activity_SlNo ";

            dsDoctor = db.Exec_DataSet(strQry);

            strQry1 = "select Distinct cast((Activity_SlNo)as varchar(20))Activity_SlNo,Activity_Name  from mas_activity a, " +
                " (select 1 as Activity_For,'D' as Activity_ForMode union All select 2,'C' union All select 3,'S' union All select 4 ,'UL' union All select 5 ,'H' union All select 6 ,'CIP') b " +
                " where Division_Code='" + div_code + "' and Active_Flag=0 and charindex(','+cast(b.Activity_For as varchar)+',',','+ a.Activity_For) >0 order by Activity_SlNo";
            dsDoctor_mode = db.Exec_DataSet(strQry1);

            #region Merge cells
            //if (Request.QueryString["Mode"].ToString() == "1")
            //{
            //    AddMergedCells(objgridviewrow, objtablecell, 3, 0, "S.No", "#0097AC", true);
            //    AddMergedCells(objgridviewrow, objtablecell, 3, 0, "FieldForce Name", "#0097AC", true);
            //    AddMergedCells(objgridviewrow, objtablecell, 3, 0, "Designation Name", "#0097AC", true);
            //    AddMergedCells(objgridviewrow, objtablecell, 3, 0, "HQ", "#0097AC", true);
            //    AddMergedCells(objgridviewrow, objtablecell, 3, 0, "Emp.Code", "#0097AC", true);
            //    AddMergedCells(objgridviewrow, objtablecell, 3, 0, "DOJ", "#0097AC", true);

            //    if (dsDoctor.Tables[0].Rows.Count > 0)
            //    {
            //        AddMergedCells(objgridviewrow, objtablecell, 0, (dsDoctor.Tables[0].Rows.Count)*2, "Activity Name", "#0097AC", true);
            //    }
            //    foreach (DataRow dtRow in dsDoctor.Tables[0].Rows)
            //    {
            //        AddMergedCells(objgridviewrow1, objtablecell1, 0, 2, dtRow["Activity_Name"].ToString(), "#0097AC", true);
            //        AddMergedCells(objgridviewrow3, objtablecell3, 0, 0, "Count", "#0097AC", true);
            //        AddMergedCells(objgridviewrow3, objtablecell3, 0, 0, "Date", "#0097AC", true);
            //    }

            //    objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);
            //    objGridView.Controls[0].Controls.AddAt(1, objgridviewrow1);
            //    objGridView.Controls[0].Controls.AddAt(2, objgridviewrow2);
            if (Request.QueryString["Mode"].ToString() == "1")
            {
                AddMergedCells(objgridviewrow, objtablecell, 3, 0, "S.No", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 3, 0, "FieldForce Name", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 3, 0, "Designation Name", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 3, 0, "HQ", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 3, 0, "Emp.Code", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 3, 0, "DOJ", "#0097AC", true);

                if (dsDoctor.Tables[0].Rows.Count > 0)
                {
                    AddMergedCells(objgridviewrow, objtablecell, 0, (dsDoctor.Tables[0].Rows.Count) * 2, "Activity Name", "#0097AC", true);
                }
                foreach (DataRow dtRow in dsDoctor.Tables[0].Rows)
                {
                    AddMergedCells(objgridviewrow1, objtablecell1, 0, 2, dtRow["Activity_Name"].ToString(), "#0097AC", true);
                    AddMergedCells(objgridviewrow3, objtablecell3, 0, 0, "Count", "#0097AC", true);
                    AddMergedCells(objgridviewrow3, objtablecell3, 0, 0, "Date", "#0097AC", true);
                }

                objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);
                objGridView.Controls[0].Controls.AddAt(1, objgridviewrow1);
                objGridView.Controls[0].Controls.AddAt(2, objgridviewrow3);
            }
            else if (Request.QueryString["Mode"].ToString() == "2")
            {
                AddMergedCells(objgridviewrow, objtablecell, 3, 0, "S.No", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 3, 0, "FieldForce Name", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 3, 0, "Designation Name", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 3, 0, "HQ", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 3, 0, "Emp.Code", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 3, 0, "DOJ", "#0097AC", true);

                if (dsDoctor_mode.Tables[0].Rows.Count > 0)
                {
                    AddMergedCells(objgridviewrow, objtablecell, 0, (dsDoctor_mode.Tables[0].Rows.Count) * 6, "Activity Name", "#0097AC", true);
                }
                foreach (DataRow dtRow in dsDoctor_mode.Tables[0].Rows)
                {
                    AddMergedCells(objgridviewrow1, objtablecell1, 0, 6, dtRow["Activity_Name"].ToString(), "#0097AC", true);

                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Drs Date", "#0097AC", true);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Chm Date", "#0097AC", true);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Stk Date", "#0097AC", true);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "UnlstDrs Date", "#0097AC", true);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Hos Date", "#0097AC", true);
                    AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "CIP Date", "#0097AC", true);
                }

                objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);
                objGridView.Controls[0].Controls.AddAt(1, objgridviewrow1);
                objGridView.Controls[0].Controls.AddAt(2, objgridviewrow2);

            }

            #endregion
        }
    }


    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int RowSpan, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        objtablecell.ColumnSpan = colspan;
        objtablecell.RowSpan = RowSpan;

        objtablecell.Style.Add("background-color", backcolor);
        objtablecell.Style.Add("color", "white");
        objtablecell.Style.Add("border-color", "black");
        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objgridviewrow.Cells.Add(objtablecell);
    }
    protected void btnExcelGrid_Click(object sender, EventArgs e)
    {
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        string sProc_Name = string.Empty;
        if (Request.QueryString["Mode"].ToString() == "1")
        {
            if (hdnmode.Value == "all")
            {
                sProc_Name = "sp_DCR_Activity_Status_View_ExcelTot";
            }

            SqlCommand cmd = new SqlCommand(sProc_Name, con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
            cmd.Parameters.AddWithValue("@Msf_code", hdnSf_Code.Value);
            cmd.Parameters.AddWithValue("@cMnth", Convert.ToInt32(hdncmonth.Value));
            cmd.Parameters.AddWithValue("@cYrs", Convert.ToInt32(hdncyear.Value));
            cmd.Parameters.AddWithValue("@Actv_Slno", hdnAct_SlNo.Value);
            cmd.CommandTimeout = 600;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet dsts = new DataSet();
            da.Fill(dsts);
            con.Close();
            dsts.Tables[0].Columns.Remove("Sf_Code");
            dsts.Tables[0].Columns.Remove("Act_Day");
            ClosedXML.Excel.XLWorkbook wbook = new ClosedXML.Excel.XLWorkbook();
            wbook.Worksheets.Add(dsts.Tables[0], "tab1");
            // Prepare the response
            HttpResponse httpResponse = Response;
            httpResponse.Clear();
            httpResponse.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            //Provide you file name here
            httpResponse.AddHeader("content-disposition", "attachment;filename=\"ActivityStatusAll.xlsx\"");

            // Flush the workbook to the Response.OutputStream
            using (MemoryStream memoryStream = new MemoryStream())
            {
                wbook.SaveAs(memoryStream);
                memoryStream.WriteTo(httpResponse.OutputStream);
                memoryStream.Close();
            }

            httpResponse.End();
        }
        else
        {
            //sProc_Name = "sp_DCR_Activity_Status_Modwise_View_Excel";
            sProc_Name = "sp_DCR_Activity_Status_Modwise_View_Excel_Erpcode";
            SqlCommand cmd = new SqlCommand(sProc_Name, con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
            cmd.Parameters.AddWithValue("@Msf_code", sf_code);
            cmd.Parameters.AddWithValue("@cMnth", Convert.ToInt32(FMonth));
            cmd.Parameters.AddWithValue("@cYrs", Convert.ToInt32(FYear));
            cmd.Parameters.AddWithValue("@Actv_Slno", hdnAct_SlNo.Value);
            cmd.Parameters.AddWithValue("@Actv_Mode", hdnmode.Value);
            cmd.CommandTimeout = 600;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet dsts = new DataSet();
            da.Fill(dsts);
            con.Close();
            dsts.Tables[0].Columns.Remove("Sf_Code");
            dsts.Tables[0].Columns.Remove("clr");
            dsts.Tables[0].Columns.Remove("Sf_Code1");
            dsts.Tables[0].Columns.Remove("Act_Day");

            dsts.Tables[0].Columns.Remove("Trans_Detail_Info_Code");


            ClosedXML.Excel.XLWorkbook wbook = new ClosedXML.Excel.XLWorkbook();
            wbook.Worksheets.Add(dsts.Tables[0], "tab1");
            // Prepare the response
            HttpResponse httpResponse = Response;
            httpResponse.Clear();
            httpResponse.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            //Provide you file name here
            httpResponse.AddHeader("content-disposition", "attachment;filename=\"ActivityStatusMode.xlsx\"");

            // Flush the workbook to the Response.OutputStream
            using (MemoryStream memoryStream = new MemoryStream())
            {
                wbook.SaveAs(memoryStream);
                memoryStream.WriteTo(httpResponse.OutputStream);
                memoryStream.Close();
            }

            httpResponse.End();
        }
    }
}



