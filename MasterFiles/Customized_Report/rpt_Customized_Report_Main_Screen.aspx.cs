//
#region Assembly
using Bus_EReport;
using DBase_EReport;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
#endregion
//
#region MIS_Reports_Visit_Details_Basedonfield_Level1
public partial class MasterFiles_Customized_Report_rpt_Customized_Report_Main_Screen : System.Web.UI.Page
{
    //
    #region variables
    DataSet dsDoctor = null;
    DataSet dsDCR = null;
    DataSet dsmgrsf = new DataSet();
    DataTable dtMnYr = new DataTable();
    SalesForce sf = new SalesForce();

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
    DataSet dsDoc = null;
    DataTable dtrowClr = new DataTable();
    List<int> iLstColCnt = new List<int>();

    int tot_miss = 0, TempValue = 0, iTtlMnth = 0, iTtl_Visit = 0;
    int fldwrk_total = 0;
    int doctor_total = 0;
    int doc_met_total = 0;
    int doc_calls_seen_total = 0;
    double dblCoverage = 0.00;
    double dblCatg = 0.00;
    double dblaverage = 0.00;
    DateTime dtCurrent;
    string tot_fldwrk = string.Empty;
    string tot_dr = string.Empty;
    string tot_dcr_dr = string.Empty;
    string tot_doc_met = string.Empty;
    string tot_doc_calls_seen = string.Empty;
    string sCurrentDate = string.Empty;
    string sType = string.Empty, sLvl = "";
    string screen_name = string.Empty;
    string Parameter = string.Empty;
    DataSet dsGridShowHideColumn = new DataSet();
    DataSet dsGridShowHideColumn1 = new DataSet();
    string Sf_Code = string.Empty;
    string XlsDown = string.Empty;
    DataTable dtmain = new DataTable();
    DataSet dsmain = new DataSet();
    SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
    string mode = string.Empty;
    #endregion
    //
    #region Page_Load
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        Sf_Code = Session["sf_code"].ToString();
        string sf_name = Request.QueryString["sf_name"].ToString();
        sf_code = Request.QueryString["sfcode"].ToString();
        FMonth = Request.QueryString["FMonth"].ToString();
        FYear = Request.QueryString["FYear"].ToString();
        TMonth = Request.QueryString["TMonth"].ToString();
        TYear = Request.QueryString["TYear"].ToString();
        XlsDown = Request.QueryString["XlsDown"].ToString();
        ViewState["div_code"] = div_code;
        string head = string.Empty;
        string strFrmMonth = sf.getMonthName(FMonth);
        string strToMonth = sf.getMonthName(TMonth);
       
        mode = Request.QueryString["mode"].ToString();
        DB_EReporting db = new DB_EReporting();
        string strQry = " SELECT Sl_No,Report_Name FROM Custom_Report_Name WHERE Sl_No='" + Request.QueryString["Report_Id"].ToString().Trim() + "' " +
                     " and Active_Flag=0 AND Division_Code= '" + div_code + "'   ";
        hdnparameter.Value = Request.QueryString["Parameter"].ToString();

        DataSet ds = db.Exec_DataSet(strQry);
        if (ds.Tables[0].Rows.Count > 0)
        {
            head = ds.Tables[0].Rows[0][1].ToString();
        }

        lblHead.Text = head + " - " + strFrmMonth.Substring(0, 3) + " " + FYear + "  To  " + strToMonth.Substring(0, 3) + " " + TYear;
        LblForceName.Text = "Field Force Name : " + sf_name;
        screen_name = "rpt_Customized_Report_Main_Screen";
        if (!Page.IsPostBack)
        {
            string strQry3 = " SELECT Custom_Report_Name_Sl_No, Custom_Report_Name,  Main_Head_Name,Unique_No,  " +
                              " Split.a.value('.', 'VARCHAR(100)') AS subName into #Report3 from " +
                              " (SELECT Custom_Report_Name_Sl_No, Custom_Report_Name, Main_Head_Name, Unique_No," +
                              " CAST('<M>' + REPLACE(Sub_Head_parameter_Name, '/', '</M><M>') + '</M>' AS XML) AS String " +
                              " FROM Custom_Report_Generation where custom_Report_Name_Sl_No = '" + Request.QueryString["Report_Id"].ToString().Trim() + "')AS A CROSS APPLY String.nodes('/M') AS Split(a); " +
                              " select subName as Sub_Head_parameter_Name, Unique_No from #Report3 where  subName !='' " +
                              " drop table #Report3";


            DataSet dssub2 = db.Exec_DataSet(strQry3);
            ddlpara.DataValueField = "Sub_Head_parameter_Name";
            ddlpara.DataTextField = "Sub_Head_parameter_Name";
            ddlpara.DataSource = dssub2;
            ddlpara.DataBind();
            ddlpara.Items.Insert(0, new System.Web.UI.WebControls.ListItem("---Select---", "0"));
            FillCatg();
            if (XlsDown == "0") // download excel
            { FrameDownload(); }

        }
    }
    private void PopulateTreeview()
    {
        try
        {
            DataSet ds = new DataSet();
            DataTable dtparent = new DataTable();
            DataTable dtchild = new DataTable();
            dtparent = FillParentTable();
            dtparent.TableName = "A";
            dtchild = FillChildTable();
            dtchild.TableName = "B";
            ds.Tables.Add(dtparent);
            ds.Tables.Add(dtchild);
            ds.Relations.Add("children", dtparent.Columns["Unique_No"], dtchild.Columns["Unique_No"]);
            if (ds.Tables[0].Rows.Count > 0)
            {
                cblGridColumnList.Nodes.Clear();
                int HeaderNode = 0;
                foreach (DataRow masterRow in ds.Tables[0].Rows)
                {
                    //TreeNode masterNode = new TreeNode((string)masterRow["Main_Head_Name"], Convert.ToString(masterRow["Main_Head_Sl_No"]));
                    cblGridColumnList.Nodes.Add(AddNode(masterRow["Main_Head_Name"].ToString(), Convert.ToString(masterRow["Unique_No"])));
                    cblGridColumnList.CollapseAll();
                    foreach (DataRow childRow in masterRow.GetChildRows("Children"))
                    {
                        //TreeNode childNode = new TreeNode((string)childRow["Sub_Head_parameter_Name"], Convert.ToString(childRow["Main_Head_Sl_No"]));
                        //childNode.Value = Convert.ToString(childRow["Main_Head_Sl_No"]);
                        cblGridColumnList.Nodes[HeaderNode].ChildNodes.Add(AddNode((string)childRow["Sub_Head_parameter_Name"], Convert.ToString(childRow["Unique_No"])));
                    }
                    HeaderNode += 1;
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Unable to populate treeview" + ex.Message);
        }
    }
    private TreeNode AddNode(string text, string value)
    {
        return new TreeNode
        {
            Checked = true,
            Text = text,
            Value = value,
            ToolTip = value,
            SelectAction = TreeNodeSelectAction.None
        };
    }
    private DataTable FillParentTable()
    {
        DataTable dt = new DataTable();
        conn.Open();
        //string cmdstr = " SELECT Custom_Report_Name_Sl_No, Custom_Report_Name,  Main_Head_Name,Main_Head_Sl_No,   " +
        //                    "  Split.a.value('.', 'VARCHAR(100)') AS subName into #Report2 from " +
        //                    "  (SELECT Custom_Report_Name_Sl_No, Custom_Report_Name, Main_Head_Name, Main_Head_Sl_No," +
        //                    "  CAST('<M>' + REPLACE(Sub_Head_parameter_Name, '/', '</M><M>') + '</M>' AS XML) AS String " +
        //                    "  FROM Custom_Report_Generation where custom_Report_Name_Sl_No = '" + Request.QueryString["Report_Id"].ToString().Trim() + "')AS A CROSS APPLY String.nodes('/M') AS Split(a);" +
        //                    "  select distinct Main_Head_Name,Main_Head_Sl_No,count(Main_Head_Sl_No) cnt into #tt from #Report2 where  subName !=''" +
        //                    "  group by Main_Head_Name,Main_Head_Sl_No order by Main_Head_Sl_No " +
        //                    " select Main_Head_Name,sum(cnt) cnt into #tt2  from #tt " +
        //                    "  group by Main_Head_Name " +
        //                    "  select  a.Main_Head_Name,Main_Head_Sl_No,a.cnt from #tt2 a , #tt b where a.Main_Head_Name=b.Main_Head_Name " +
        //                    "  order by Main_Head_Sl_No asc" +
        //                    "  drop table #Report2" +
        //                      "  drop table #tt2" +
        //                       "  drop table #tt";
        string cmdstr = " SELECT Custom_Report_Name_Sl_No, Custom_Report_Name,  Main_Head_Name,Unique_No, Split.a.value('.', 'VARCHAR(100)') AS subName into #Report2 " +
            "from   (SELECT Custom_Report_Name_Sl_No, Custom_Report_Name, Main_Head_Name, Unique_No, " +
            " CAST('<M>' + REPLACE(Sub_Head_parameter_Name, '/', '</M><M>') + '</M>' AS XML) AS String   " +
            "FROM Custom_Report_Generation where custom_Report_Name_Sl_No = '" + Request.QueryString["Report_Id"].ToString().Trim() + "')" +
            "AS A CROSS APPLY String.nodes('/M') AS Split(a);  select distinct Main_Head_Name,count(Unique_No) cnt,Unique_No into #tt from #Report2 where  subName !=''  group by Main_Head_Name,Unique_No order by Unique_No select Unique_No, Main_Head_Name, sum(cnt) cnt into #tt2  from #tt   group by Main_Head_Name," +
            "Unique_No select a.Unique_No,a.Main_Head_Name,a.cnt from #tt2 a , #tt b where a.Main_Head_Name=b.Main_Head_Name   order by Unique_No asc  " +
            "drop table #Report2  drop table #tt2  drop table #tt";
        SqlCommand cmd = new SqlCommand(cmdstr, conn);
        SqlDataAdapter adp = new SqlDataAdapter(cmd);
        adp.Fill(dt);
        conn.Close();
        return dt;
    }
    private DataTable FillChildTable()
    {
        DataTable dt = new DataTable();
        conn.Open();
        //string cmdstr = " SELECT Custom_Report_Name_Sl_No, Custom_Report_Name, Main_Head_Name, Main_Head_Sl_No,  " +
        //                     " Split.a.value('.', 'VARCHAR(100)') AS subName into #Report3 from " +
        //                     " (SELECT Custom_Report_Name_Sl_No, Custom_Report_Name, Main_Head_Name, Main_Head_Sl_No," +
        //                     " CAST('<M>' + REPLACE(Sub_Head_parameter_Name, '/', '</M><M>') + '</M>' AS XML) AS String " +
        //                     " FROM Custom_Report_Generation where custom_Report_Name_Sl_No = '" + Request.QueryString["Report_Id"].ToString().Trim() + "')AS A CROSS APPLY String.nodes('/M') AS Split(a); " +
        //                     " select subName as Sub_Head_parameter_Name, Main_Head_Sl_No from #Report3 where  subName !='' " +
        //                     " drop table #Report3";
        string cmdstr = " SELECT Custom_Report_Name_Sl_No, Custom_Report_Name, Main_Head_Name, Main_Head_Sl_No,Unique_No,  " +
                             " Split.a.value('.', 'VARCHAR(100)') AS subName into #Report3 from " +
                             " (SELECT Custom_Report_Name_Sl_No, Custom_Report_Name, Main_Head_Name, Main_Head_Sl_No,Unique_No," +
                             " CAST('<M>' + REPLACE(Sub_Head_parameter_Name, '/', '</M><M>') + '</M>' AS XML) AS String " +
                             " FROM Custom_Report_Generation where custom_Report_Name_Sl_No = '" + Request.QueryString["Report_Id"].ToString().Trim() + "')AS A CROSS APPLY String.nodes('/M') AS Split(a); " +
                             " select subName as Sub_Head_parameter_Name, Main_Head_Sl_No,Unique_No from #Report3 where  subName !='' " +
                             " drop table #Report3";
        SqlCommand cmd = new SqlCommand(cmdstr, conn);
        SqlDataAdapter adp = new SqlDataAdapter(cmd);
        adp.Fill(dt);
        conn.Close();
        return dt;
    }
    //
    #endregion
    //
    #region getMonthName
    private string getMonthName(int iMonth)
    {
        string sReturn = string.Empty;

        if (iMonth == 1)
        {
            sReturn = "January";
        }
        else if (iMonth == 2)
        {
            sReturn = "February";
        }
        else if (iMonth == 3)
        {
            sReturn = "March";
        }
        else if (iMonth == 4)
        {
            sReturn = "April";
        }
        else if (iMonth == 5)
        {
            sReturn = "May";
        }
        else if (iMonth == 6)
        {
            sReturn = "June";
        }
        else if (iMonth == 7)
        {
            sReturn = "July";
        }
        else if (iMonth == 8)
        {
            sReturn = "August";
        }
        else if (iMonth == 9)
        {
            sReturn = "September";
        }
        else if (iMonth == 10)
        {
            sReturn = "October";
        }
        else if (iMonth == 11)
        {
            sReturn = "November";
        }
        else if (iMonth == 12)
        {
            sReturn = "December";
        }
        return sReturn;
    }
    #endregion
    //
    #region btnPrint_Click
    protected void btnPrint_Click(object sender, EventArgs e)
    {
        Session["ctrl"] = pnlContents;
        Control ctrl = (Control)Session["ctrl"];
        PrintWebControl(ctrl);
    }
    #endregion
    //
    #region btnExcel_Click
    protected void btnExcel_Click(object sender, EventArgs e)
    {
        string Export = this.Page.Title;
        string attachment = "attachment; filename=" + Export + ".xls";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        Response.ContentType = "application/ms-excel";
        StringWriter sw = new StringWriter();
        HtmlTextWriter htw = new HtmlTextWriter(sw);
        HtmlForm frm = new HtmlForm();
        pnlContents.Parent.Controls.Add(frm);
        frm.Attributes["runat"] = "server";
        frm.Controls.Add(pnlContents);
        frm.RenderControl(htw);
        Response.Write(sw.ToString());
        Response.End();
    }
    #endregion
    //
    #region btnPDF_Click
    protected void btnPDF_Click(object sender, EventArgs e)
    {
        string strFileName = "rptTPView";
        Response.ContentType = "application/pdf";
        Response.AddHeader("content-disposition", "attachment;filename=" + strFileName + ".pdf");
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        StringWriter sw = new StringWriter();
        HtmlTextWriter hw = new HtmlTextWriter(sw);
        HtmlForm frm = new HtmlForm();
        pnlContents.Parent.Controls.Add(frm);
        frm.Attributes["runat"] = "server";
        frm.Controls.Add(pnlContents);
        frm.RenderControl(hw);
        StringReader sr = new StringReader(sw.ToString());
        Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 10f, 4f);
        iTextSharp.text.html.simpleparser.HTMLWorker htmlparser = new iTextSharp.text.html.simpleparser.HTMLWorker(pdfDoc);
        PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
        pdfDoc.Open();
        htmlparser.Parse(sr);
        pdfDoc.Close();
        Response.Write(pdfDoc);
        Response.End();
    }
    #endregion
    //
    #region PrintWebControl
    public static void PrintWebControl(Control ControlToPrint)
    {
        StringWriter stringWrite = new StringWriter();
        System.Web.UI.HtmlTextWriter htmlWrite = new System.Web.UI.HtmlTextWriter(stringWrite);
        if (ControlToPrint is WebControl)
        {
            Unit w = new Unit(100, UnitType.Percentage);
            ((WebControl)ControlToPrint).Width = w;
        }
        Page pg = new Page();
        pg.EnableEventValidation = false;
        HtmlForm frm = new HtmlForm();
        pg.Controls.Add(frm);
        frm.Attributes.Add("runat", "server");
        frm.Controls.Add(ControlToPrint);
        pg.DesignerInitialize();
        pg.RenderControl(htmlWrite);
        string strHTML = stringWrite.ToString();
        HttpContext.Current.Response.Clear();
        HttpContext.Current.Response.Write(strHTML);
        HttpContext.Current.Response.Write("<script>window.print();</script>");
        HttpContext.Current.Response.End();
    }
    //
    #endregion
    //
    #region FillCatg
    private void FillCatg()
    {
        int months = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
        int cmonth = Convert.ToInt32(FMonth);
        int cyear = Convert.ToInt32(FYear);
        iTtlMnth = months;

        int iMn = 0, iYr = 0;
        dtMnYr.Columns.Add("INX", typeof(int)).AutoIncrement = true;
        dtMnYr.Columns["INX"].AutoIncrementSeed = 1;
        dtMnYr.Columns["INX"].AutoIncrementStep = 1;
        dtMnYr.Columns.Add("MNTH", typeof(int));
        dtMnYr.Columns.Add("YR", typeof(int));
        //
        while (months >= 0)
        {
            if (cmonth == 13)
            {
                cmonth = 01; iMn = cmonth; cyear = cyear + 1; iYr = cyear;
            }
            else
            {
                iMn = cmonth; iYr = cyear;
            }
            dtMnYr.Rows.Add(null, iMn, iYr);
            months--; cmonth++;
        }
        //
        DB_EReporting db = new DB_EReporting();
        //string strQry = " SELECT Custom_Report_Name_Sl_No, Custom_Report_Name,  Main_Head_Name,Main_Head_Sl_No, " +
        //                " Split.a.value('.', 'VARCHAR(100)') AS subName  into #Report_Gen " +
        //                " FROM(SELECT Custom_Report_Name_Sl_No, Custom_Report_Name, Main_Head_Name, Main_Head_Sl_No, " +
        //                " CAST ('<M>' + REPLACE(Sub_Head_Parameter_Code, '/', '</M><M>') + '</M>' AS XML) AS String " +
        //                " FROM Custom_Report_Generation where custom_Report_Name_Sl_No = '" + Request.QueryString["Report_Id"].ToString().Trim() + "') AS A CROSS APPLY String.nodes('/M') AS Split(a); " +
        //                " select ROW_NUMBER() OVER(ORDER BY Main_Head_SlNo ASC) INX, Main_Head_SlNo as Main_Head, Sub_Head_Parameter_Code as Para from #Report_Gen r,  Customized_Report_Parameter d where r.subName=sub_head_parameter_code and r.Main_Head_Sl_No=d.Main_Head_SlNo " +
        //                " and subName != '' " +
        //                " drop table #Report_Gen ";


        string strQry = " SELECT Custom_Report_Name_Sl_No, Custom_Report_Name, Main_Head_Name, Main_Head_Sl_No, " +
                        " Split.a.value('.', 'VARCHAR(100)') AS subName into #Report from  " +
                        " (SELECT Custom_Report_Name_Sl_No, Custom_Report_Name, Main_Head_Name, Main_Head_Sl_No, " +
                        " CAST('<M>' + REPLACE(sub_head_parameter_code, '/', '</M><M>') + '</M>' AS XML) AS String " +
                        " FROM Custom_Report_Generation where custom_Report_Name_Sl_No = '" + Request.QueryString["Report_Id"].ToString().Trim() + "')AS A CROSS APPLY String.nodes('/M') AS Split(a); " +
                        " select ROW_NUMBER() OVER(ORDER BY Main_Head_Sl_No ASC) INX,Main_Head_Sl_No as Main_Head,subName from #Report where  subName !=''" +
                        " drop table #Report ";

        DataTable dthead = db.Exec_DataTable(strQry);

        if (dthead.Rows.Count > 0)
        {
            SalesForce sf = new SalesForce();
            DCR dcc = new DCR();

            string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
            SqlConnection con = new SqlConnection(strConn);
            //string sqry = "EXEC visit_fixation_Cat " + Convert.ToInt32(div_code) + ",'" + ddlFieldForce.SelectedValue.ToString() + "',"+dtMnYr+"";
            string sProc_Name = "";

            sProc_Name = "Customized_Report_Generation_Final";

            con.Open();
            SqlCommand cmd = new SqlCommand(sProc_Name, con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
            cmd.Parameters.AddWithValue("@Msf_code", sf_code);
            cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);
            cmd.Parameters.AddWithValue("@ParaTbl", dthead);
            cmd.Parameters.AddWithValue("@mode", mode);

            cmd.CommandTimeout = 650;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet dsts = new DataSet();
            da.Fill(dsts);
            con.Close();
            dtrowClr = dsts.Tables[0].Copy();
            dsts.Tables[0].Columns.RemoveAt(14);
            //dsts.Tables[0].Columns.RemoveAt(9);
            dsts.Tables[0].Columns.RemoveAt(7);
            dsts.Tables[0].Columns.RemoveAt(1);
            //  dsts.Tables[0].Columns["sf_emp_id"].SetOrdinal(4);
            //  dsts.Tables[0].Columns["hq"].SetOrdinal(2);
            GrdFixationMode.DataSource = dsts;
            GrdFixationMode.DataBind();
        }
        else
        {
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Kindly Add the parameter');</script>");

        }
    }
    #endregion
    //
    #region GrdFixationMode_RowCreated
    protected void GrdFixationMode_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //
            #region Object
            //Creating a gridview object            
            GridView objGridView = (GridView)sender;

            //Creating a gridview row object
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
            //Creating a table cell object
            TableCell objtablecell = new TableCell();

            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell2 = new TableCell();
            GridViewRow objgridviewrow3 = new GridViewRow(3, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell3 = new TableCell();
            #endregion

            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "#", "#008080", true);

            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Field Force Name", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "HQ", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Designation", "#008080", true);

            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Employee Code", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "DOJ", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Reporting Manager I", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Reporting HQ I", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Reporting Manager II", "#008080", true);
          
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Reporting HQ II", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "State", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Subdivision", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Month", "#008080", true);
            //
            div_code = ViewState["div_code"].ToString();
            string strQry = "";


            //
            #region Absolute values

            int months = (Convert.ToInt32(Request.QueryString["Tyear"].ToString()) - Convert.ToInt32(Request.QueryString["Fyear"].ToString())) * 12 + Convert.ToInt32(Request.QueryString["TMonth"].ToString()) - Convert.ToInt32(Request.QueryString["FMonth"].ToString()); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
            int cmonth = Convert.ToInt32(Request.QueryString["FMonth"].ToString());
            int cyear = Convert.ToInt32(Request.QueryString["Fyear"].ToString());

            DB_EReporting db = new DB_EReporting();

            SalesForce sf = new SalesForce();

            //string strQry2 = " SELECT Custom_Report_Name_Sl_No, Custom_Report_Name,  Main_Head_Name,Main_Head_Sl_No, " +
            //                " Split.a.value('.', 'VARCHAR(100)') AS subName  into #Report_Gen2 " +
            //                " FROM(SELECT Custom_Report_Name_Sl_No, Custom_Report_Name, Main_Head_Name, Main_Head_Sl_No, " +
            //                " CAST ('<M>' + REPLACE(Sub_Head_Parameter_Code, '/', '</M><M>') + '</M>' AS XML) AS String " +
            //                " FROM Custom_Report_Generation where custom_Report_Name_Sl_No = '" + Request.QueryString["Report_Id"].ToString().Trim() + "') AS A CROSS APPLY String.nodes('/M') AS Split(a); " +
            //                " select distinct r.Main_Head_Name,Main_Head_Sl_No,count(Main_Head_Sl_No) cnt from #Report_Gen2 r,  Customized_Report_Parameter d where r.subName=sub_head_parameter_code and r.Main_Head_Sl_No=d.Main_Head_SlNo " +
            //                " and subName != '' " +
            //                " group by r.Main_Head_Name,r.Main_Head_Sl_No " +
            //                " order by Main_Head_Sl_No " +
            //                " drop table #Report_Gen2 ";

            string strQry2 = " SELECT Custom_Report_Name_Sl_No, Custom_Report_Name,  Main_Head_Name,Unique_No,   " +
                            "  Split.a.value('.', 'VARCHAR(100)') AS subName into #Report2 from " +
                            "  (SELECT Custom_Report_Name_Sl_No, Custom_Report_Name, Main_Head_Name, Unique_No," +
                            "  CAST('<M>' + REPLACE(Sub_Head_parameter_Name, '/', '</M><M>') + '</M>' AS XML) AS String " +
                            "  FROM Custom_Report_Generation where custom_Report_Name_Sl_No = '" + Request.QueryString["Report_Id"].ToString().Trim() + "')AS A CROSS APPLY String.nodes('/M') AS Split(a);" +
                            "  select distinct Main_Head_Name,Unique_No,count(Unique_No) cnt into #tt from #Report2 where  subName !=''" +
                            "  group by Main_Head_Name,Unique_No order by Unique_No " +
                            " select Main_Head_Name,sum(cnt) cnt into #tt2  from #tt " +
                            "  group by Main_Head_Name " +
                            "  select  Unique_No,a.Main_Head_Name,a.cnt from #tt2 a , #tt b where a.Main_Head_Name=b.Main_Head_Name " +
                            "  order by Unique_No asc" +
                            "  drop table #Report2" +
                              "  drop table #tt2" +
                               "  drop table #tt";
            DataSet dshead = db.Exec_DataSet(strQry2);
            DataTable dthead = dshead.Tables[0].Copy();

            DataTable distinctTable = dthead.DefaultView.ToTable( /*distinct*/ true);

            string strQry3 = " SELECT Custom_Report_Name_Sl_No, Custom_Report_Name,  Main_Head_Name,Unique_No,  " +
                             " Split.a.value('.', 'VARCHAR(100)') AS subName,Main_Head_Sl_No into #Report3 from " +
                             " (SELECT Custom_Report_Name_Sl_No, Custom_Report_Name, Main_Head_Name, Unique_No," +
                             " CAST('<M>' + REPLACE(Sub_Head_parameter_Name, '/', '</M><M>') + '</M>' AS XML) AS String,Main_Head_Sl_No " +
                             " FROM Custom_Report_Generation where custom_Report_Name_Sl_No = '" + Request.QueryString["Report_Id"].ToString().Trim() + "')AS A CROSS APPLY String.nodes('/M') AS Split(a); " +
                             " select subName as Sub_Head_parameter_Name, Unique_No,Main_Head_Sl_No from #Report3 where  subName !='' order by Unique_No,Main_Head_Sl_No " +
                             " drop table #Report3 ";


            DataSet dssub = db.Exec_DataSet(strQry3);


            //string strMonthName = Convert.ToDateTime("01-" + i.ToString() + "-2016").ToString("MMM-yy"); 

            for (int j = 0; j < distinctTable.Rows.Count; j++)
            {

                AddMergedCells(objgridviewrow, objtablecell, 0, Convert.ToInt32(distinctTable.Rows[j]["cnt"].ToString()),
                        distinctTable.Rows[j]["Main_Head_Name"].ToString() + "#" + distinctTable.Rows[j]["Unique_No"].ToString(), "#008080", false);
                //AddMergedCells(objgridviewrow, objtablecell, 0, Convert.ToInt32(distinctTable.Rows[j]["cnt"].ToString()), distinctTable.Rows[j]["Main_Head_Name"].ToString(), "#008080", false);
                //for (int k = 0; k < dssub.Tables[0].Rows.Count; k++)
                //{
                //    if (dssub.Tables[0].Rows[k]["Main_Head_Sl_No"].ToString() == dshead.Tables[0].Rows[j]["Main_Head_Sl_No"].ToString())
                //    {
                //        AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, dssub.Tables[0].Rows[k]["Sub_Head_parameter_Name"].ToString(), "#008080", false);
                //    }
                //}

            }
            for (int k = 0; k < dssub.Tables[0].Rows.Count; k++)
            {

                //AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, dssub.Tables[0].Rows[k]["Sub_Head_parameter_Name"].ToString(), "#008080", false);
                AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, dssub.Tables[0].Rows[k]["Sub_Head_parameter_Name"].ToString() + "#" + dssub.Tables[0].Rows[k]["Unique_No"].ToString(), "#008080", false);

            }

            //


            // string sTxt = "&nbsp;" + sf.getMonthName(cmonth.ToString()) + "-" + cyear;
            //   AddMergedCells(objgridviewrow, objtablecell, 0, iColSpan, sTxt, "#008080", true);

            #endregion
            //
            //Lastly add the gridrow object to the gridview object at the 0th position
            //Because, the header row position is 0.   
            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);
            objGridView.Controls[0].Controls.AddAt(1, objgridviewrow2);
            objGridView.Controls[0].Controls.AddAt(2, objgridviewrow3);
            //
            #endregion
            //
        }
    }

    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int rowSpan, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        //objtablecell.Text = celltext;
        if (celltext.Contains("#"))
        {
            string[] Splitcelltext = celltext.ToString().Split('#');
            objtablecell.Text = Splitcelltext[0].ToString();
        }
        else { objtablecell.Text = celltext; }

        objtablecell.ColumnSpan = colspan;
        objtablecell.RowSpan = rowSpan;
        if (objgridviewrow.RowIndex == 1)
        {
            objtablecell.Attributes.Add("class", "stickyFirstRow");
        }
        else if (objgridviewrow.RowIndex == 2)
        {
            objtablecell.Attributes.Add("class", "stickySecondRow");
        }
        else
        {
            objtablecell.Attributes.Add("class", "stickyThirdRow");
        }
        //objtablecell.Style.Add("background-color", backcolor);
        //objtablecell.Style.Add("color", "#FFFFFF");
        //objtablecell.Style.Add("border-color", "#000000");
        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objtablecell.VerticalAlign = VerticalAlign.Middle;
        objtablecell.Wrap = true;
        Chemist chem = new Chemist();
        DB_EReporting db = new DB_EReporting();
        string strQry = " SELECT Sl_No,Report_Name,Para_Name FROM Custom_Report_Name WHERE Sl_No='" + Request.QueryString["Report_Id"].ToString().Trim() + "' " +
                     " and Active_Flag=0 AND Division_Code= '" + div_code + "'   ";

        DataSet dsGridShowHideColumn = db.Exec_DataSet(strQry);

        string para = string.Empty;
        if (dsGridShowHideColumn.Tables[0].Rows.Count > 0)
        {
            if (objtablecell.Text == "DOJ" || objtablecell.Text == "Reporting Manager I" || objtablecell.Text == "Reporting HQ I" || objtablecell.Text == "Reporting Manager II" || objtablecell.Text == "Reporting HQ II" || objtablecell.Text == "State" || objtablecell.Text == "Subdivision")
            {
                para = dsGridShowHideColumn.Tables[0].Rows[0]["Para_Name"].ToString();
                para = para.Remove(para.Length - 1); ;
                string[] str = para.Split('/');


                if (str.Contains(objtablecell.Text))
                {


                }
                else
                {
                    //objtablecell.Style.Add("display", "none");
                    objtablecell.Visible = false;
                }
            }
            else
            {
                objtablecell.Attributes.Add("data-title", celltext);
            }
        }
        objgridviewrow.Cells.Add(objtablecell);
    }

    protected void GrdFixationMode_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        DataTable dtchild = FillChildTable();
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;
            int k = e.Row.Cells.Count - 5;
            int TextValueIndx = 13;
            //
            #region Calculations            
            //int iEnd = e.Row.Cells.Count;
            //e.Row.Cells[iTtl_Visit + ((iTtl_Visit - 3) / 3) + 13].Text = (Convert.ToInt32(e.Row.Cells[8].Text == "&nbsp;" ? "0" : e.Row.Cells[8].Text) - Convert.ToInt32(e.Row.Cells[iEnd - 1].Text == "&nbsp;" ? "0" : e.Row.Cells[iEnd - 1].Text)).ToString();
            //e.Row.Cells[iEnd-1].Visible = false;
            //e.Row.Cells[iTtl_Visit + ((iTtl_Visit - 3) / 3) + 13].ForeColor = System.Drawing.Color.Red;
            //
            for (int i = 13, j = 0; i < e.Row.Cells.Count; i++)
            {
                e.Row.Cells[i].Text = (e.Row.Cells[i].Text == "0") ? "" : e.Row.Cells[i].Text;
                e.Row.Cells[i].Attributes.Add("align", "center");
                if (e.Row.Cells[i].Text != "&nbsp;")
                {
                    BoundField field = (BoundField)((DataControlFieldCell)e.Row.Cells[i]).ContainingField;
                    if (field.HeaderText.Contains("1_AAA") || field.HeaderText.Contains("1_AAB") || field.HeaderText.Contains("1_AAC") || field.HeaderText.Contains("1_AAD") || field.HeaderText.Contains("1_AAE"))
                    {
                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../Reports/rptDCR_Status_New.aspx?sf_code=" + dtrowClr.Rows[indx][1].ToString() + "&sf_name=" + dtrowClr.Rows[indx][2].ToString() + "&cmon=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&cyear=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() +
                                 "&chkatten=0&checkVacant=1&type=1' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("2_AAA"))
                    {
                        string Fmonth = sf.getMonthName(dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()).Substring(0, 3);
                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../Reports/rptMRStatus.aspx?Sf_Code=" + dtrowClr.Rows[indx][1].ToString() + "&sf_name=" + dtrowClr.Rows[indx][2].ToString() +
                                 "&type=2&status=0' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("2_AAB"))
                    {
                        string Fmonth = sf.getMonthName(dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()).Substring(0, 3);
                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../Reports/rptMRStatus.aspx?Sf_Code=" + dtrowClr.Rows[indx][1].ToString() + "&sf_name=" + dtrowClr.Rows[indx][2].ToString() +
                               "&type=4&status=0' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("2_AAC"))
                    {
                        string Fmonth = sf.getMonthName(dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()).Substring(0, 3);
                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");
                        hLink.Attributes.Add("onclick", "javascript:window.open('../Reports/rptMRStatus.aspx?Sf_Code=" + dtrowClr.Rows[indx][1].ToString() + "&sf_name=" + dtrowClr.Rows[indx][2].ToString() +
                                                     "&type=3&status=0' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("3_AAA") || field.HeaderText.Contains("3_AAB"))
                    {
                        string Fmonth = sf.getMonthName(dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()).Substring(0, 3);
                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../AnalysisReports/rptMgr_Coverage_Detail_Zoom.aspx?sfcode=" + Sf_Code + "&sf_name=" + dtrowClr.Rows[indx][2].ToString() + "&FMnth=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&FYear=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() + "&TMonth=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&TYear=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() +
                                 "&mode=2&SfMGR=" + dtrowClr.Rows[indx][1].ToString() + "' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("4_AAA") || field.HeaderText.Contains("4_AAB"))
                    {
                        string Fmonth = sf.getMonthName(dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()).Substring(0, 3);
                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../../MIS Reports/Visit_Details_Chmst_UnLstDr_Zoom_Report.aspx?sfcode=" + dtrowClr.Rows[indx][1].ToString() + "&SfName=" + dtrowClr.Rows[indx][2].ToString() + "&Months=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&Year=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() + "&FMonth=" + Fmonth + "&FYear=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() +
                                "&cMode=0&Type=1' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("5_AAA") || field.HeaderText.Contains("5_AAB"))
                    {
                        string Fmonth = sf.getMonthName(dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()).Substring(0, 3);
                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../../MIS Reports/Visit_Details_Chmst_UnLstDr_Zoom_UnListDrs_Report.aspx?sfcode=" + dtrowClr.Rows[indx][1].ToString() + "&SfName=" + dtrowClr.Rows[indx][2].ToString() + "&Months=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&Year=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() + "&FMonth=" + Fmonth + "&FYear=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() +
                                "&cMode=" + dtrowClr.Rows[indx][5].ToString() + "&Type=" + dtrowClr.Rows[indx][4].ToString() + "' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("7_AAA") || field.HeaderText.Contains("7_AAB") | field.HeaderText.Contains("7_AAC"))
                    {
                        string Fmonth = sf.getMonthName(dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()).Substring(0, 3);
                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../AnalysisReports/rpt_Consolidated_Report_Zoom.aspx?sfcode=" + Sf_Code + "&sf_name=" + dtrowClr.Rows[indx][2].ToString() + "&FMnth=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&FYear=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() + "&TMonth=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&TYear=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() +
                                "&mode=5&SfMGR=" + dtrowClr.Rows[indx][1].ToString() + "' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    //else if (field.HeaderText.Contains("7_AAA") || field.HeaderText.Contains("7_AAB") | field.HeaderText.Contains("7_AAC"))
                    //{
                    //    string Fmonth = sf.getMonthName(dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()).Substring(0, 3);
                    //    HyperLink hLink = new HyperLink();
                    //    hLink.Text = e.Row.Cells[i].Text;
                    //    hLink.Attributes.Add("class", "btnDrSn");
                    //    // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                    //    hLink.Attributes.Add("onclick", "javascript:window.open('../AnalysisReports/rpt_Consolidated_Report_Zoom.aspx?sfcode=" + Sf_Code + "&sf_name=" + dtrowClr.Rows[indx][3].ToString() + "&FMnth=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&FYear=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() + "&TMonth=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&TYear=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() +
                    //            "&mode=5&SfMGR=" + dtrowClr.Rows[indx][1].ToString() + "' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                    //    hLink.ToolTip = "Click here";
                    //    hLink.Font.Underline = true;
                    //    hLink.Attributes.Add("style", "cursor:pointer");
                    //    hLink.ForeColor = System.Drawing.Color.Blue;
                    //    e.Row.Cells[i].Controls.Add(hLink);
                    //}
                    else if (field.HeaderText.Contains("UAA"))
                    {
                        string Fmonth = sf.getMonthName(dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()).Substring(0, 3);
                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../Report/rpt_TP_View.aspx?sf_code=" + dtrowClr.Rows[indx][1].ToString() + "&sf_name=" + dtrowClr.Rows[indx][2].ToString() + "&cur_month=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&cur_year=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() +
                                 "&level=-1' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("QAA"))
                    {
                        string[] searchItems = field.HeaderText.Split('_');
                        string Prod = searchItems[1].Trim();
                        Product pd = new Product();
                        DataSet dsprod = pd.getProduct_Dump(div_code, Prod);
                        string prod_name = string.Empty;
                        if (dsprod.Tables[0].Rows.Count > 0)
                        {
                            prod_name = dsprod.Tables[0].Rows[0]["Product_Detail_Name"].ToString();
                        }
                        string Fmonth = sf.getMonthName(dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()).Substring(0, 3);
                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../../MIS Reports/rptProduct_Exp_Detail.aspx?sfcode=" + dtrowClr.Rows[indx][1].ToString() + "&sf_name=" + dtrowClr.Rows[indx][2].ToString() + "&FMonth=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&FYear=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() + "&TMonth=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&TYear=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() +
                                 "&Prod=" + Prod + "&Prod_Name=" + prod_name + "&div_code=" + div_code + "&modee=1' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("RAA"))
                    {
                        string[] searchItems = field.HeaderText.Split('_');
                        string Prod = searchItems[1].Trim();
                        Product pd = new Product();
                        DataSet dsprod = pd.getProdBrd(div_code, Prod);
                        string prod_name = string.Empty;
                        if (dsprod.Tables[0].Rows.Count > 0)
                        {
                            prod_name = dsprod.Tables[0].Rows[0]["Product_Brd_Name"].ToString();
                        }
                        string Fmonth = sf.getMonthName(dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()).Substring(0, 3);
                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../../MIS Reports/rptProduct_Exp_Detail.aspx?sfcode=" + dtrowClr.Rows[indx][1].ToString() + "&sf_name=" + dtrowClr.Rows[indx][2].ToString() + "&FMonth=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&FYear=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() + "&TMonth=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&TYear=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() +
                                 "&Prod="+Prod+"&Prod_Name="+prod_name+"&div_code=" + div_code + "&modee=3' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("AAN"))
                    {
                        string[] searchItems = field.HeaderText.Split('_');
                        string cate = searchItems[1].Trim();
                        string Fmonth = sf.getMonthName(dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()).Substring(0, 3);
                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../AnalysisReports/ViewDetails_DrWise_Report.aspx?sf_code=" + dtrowClr.Rows[indx][1].ToString() + "&sf_name=" + dtrowClr.Rows[indx][2].ToString() + "&cMnth=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&cYr=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() +
                                 "&typ=1&cTyp_cd=" + cate + "&cMode=1' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("CAB") || field.HeaderText.Contains("CAC"))
                    {
                        string[] searchItems = field.HeaderText.Split('_');
                        string cate = searchItems[1].Trim();
                        string Fmonth = sf.getMonthName(dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()).Substring(0, 3);
                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../AnalysisReports/ViewDetails_DrWise_Report.aspx?sf_code=" + dtrowClr.Rows[indx][1].ToString() + "&sf_name=" + dtrowClr.Rows[indx][2].ToString() + "&cMnth=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&cYr=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() +
                                 "&typ=4&cTyp_cd=" + cate + "&cMode=1' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("GAA"))
                    {
                        string[] searchItems = field.HeaderText.Split('_');
                        string cate = searchItems[1].Trim();
                        string Fmonth = sf.getMonthName(dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()).Substring(0, 3);
                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../AnalysisReports/ViewDetails_DrWise_Report.aspx?sf_code=" + dtrowClr.Rows[indx][1].ToString() + "&sf_name=" + dtrowClr.Rows[indx][2].ToString() + "&cMnth=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&cYr=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() +
                                 "&typ=1&cTyp_cd=" + cate + "&cMode=3' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("HAA") || field.HeaderText.Contains("IAA"))
                    {
                        string[] searchItems = field.HeaderText.Split('_');
                        string cate = searchItems[1].Trim();
                        string Fmonth = sf.getMonthName(dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()).Substring(0, 3);
                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../AnalysisReports/ViewDetails_DrWise_Report.aspx?sf_code=" + dtrowClr.Rows[indx][1].ToString() + "&sf_name=" + dtrowClr.Rows[indx][2].ToString() + "&cMnth=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&cYr=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() +
                                 "&typ=4&cTyp_cd=" + cate + "&cMode=3' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("KAA"))
                    {
                        string[] searchItems = field.HeaderText.Split('_');
                        string spec = searchItems[1].Trim();
                        string Fmonth = sf.getMonthName(dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()).Substring(0, 3);
                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../AnalysisReports/ViewDetails_DrWise_Report.aspx?sf_code=" + dtrowClr.Rows[indx][1].ToString() + "&sf_name=" + dtrowClr.Rows[indx][2].ToString() + "&cMnth=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&cYr=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() +
                                 "&typ=1&cTyp_cd=" + spec + "&cMode=2' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("LAA") || field.HeaderText.Contains("MAA"))
                    {
                        string[] searchItems = field.HeaderText.Split('_');
                        string spec = searchItems[1].Trim();
                        string Fmonth = sf.getMonthName(dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()).Substring(0, 3);
                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../AnalysisReports/ViewDetails_DrWise_Report.aspx?sf_code=" + dtrowClr.Rows[indx][1].ToString() + "&sf_name=" + dtrowClr.Rows[indx][2].ToString() + "&cMnth=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&cYr=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() +
                                 "&typ=4&cTyp_cd=" + spec + "&cMode=2' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("PAA"))
                    {
                        string[] searchItems = field.HeaderText.Split('_');
                        string cate = searchItems[1].Trim();
                        string Fmonth = sf.getMonthName(dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()).Substring(0, 3);
                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../AnalysisReports/ViewDetails_DrWise_Report.aspx?sf_code=" + dtrowClr.Rows[indx][1].ToString() + "&sf_name=" + dtrowClr.Rows[indx][2].ToString() + "&cMnth=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&cYr=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() +
                                 "&typ=1&cTyp_cd=" + cate + "&cMode=5' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("PAB") || field.HeaderText.Contains("PAC"))
                    {
                        string[] searchItems = field.HeaderText.Split('_');
                        string spec = searchItems[1].Trim();
                        string Fmonth = sf.getMonthName(dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()).Substring(0, 3);
                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../AnalysisReports/ViewDetails_DrWise_Report.aspx?sf_code=" + dtrowClr.Rows[indx][1].ToString() + "&sf_name=" + dtrowClr.Rows[indx][2].ToString() + "&cMnth=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&cYr=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() +
                                 "&typ=4&cTyp_cd=" + spec + "&cMode=5',null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("FAA") || field.HeaderText.Contains("FAB") || field.HeaderText.Contains("FAC") || field.HeaderText.Contains("FAD") || field.HeaderText.Contains("FAF") || field.HeaderText.Contains("FAG") || field.HeaderText.Contains("FAH") || field.HeaderText.Contains("FAI") || field.HeaderText.Contains("FAL") || field.HeaderText.Contains("FAM") || field.HeaderText.Contains("FAN") || field.HeaderText.Contains("FAK"))
                    {
                        string[] searchItems = field.HeaderText.Split('_');
                        string spec = searchItems[1].Trim();

                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../../MIS Reports/rptTerrTypeWise_DrVisit.aspx?SF_code=" + dtrowClr.Rows[indx][1].ToString() + "&SName=" + dtrowClr.Rows[indx][2].ToString() + "&cmon=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&cyear=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() +
                                 "&mode=1' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("AAF") || field.HeaderText.Contains("AAG") || field.HeaderText.Contains("AAH") || field.HeaderText.Contains("AAI"))
                    {
                        string[] searchItems = field.HeaderText.Split('_');
                        string spec = searchItems[1].Trim();

                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../../MIS Reports/Visit_Month_Vertical_Wise_Report_Cat_Zoom.aspx?sfcode=" + sf_code + "&sf_name=" + dtrowClr.Rows[indx][2].ToString() + "&FMnth=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&FYear=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() + "&TMonth=365&TYear=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() +
                                 "&SfMGR=" + dtrowClr.Rows[indx][1].ToString() + "&mode=8' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("WAB"))
                    {
                        string[] searchItems = field.HeaderText.Split('_');
                        string leave = searchItems[1].Trim();

                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../MR/Leave_Status_type.aspx?Sf_code=" + dtrowClr.Rows[indx][1].ToString() + "&sf_name=" + dtrowClr.Rows[indx][2].ToString() + "&Fmonth=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&Fyear=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() +
                                 "&typecode=" + leave + "&typename=' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("WBA") || field.HeaderText.Contains("WBB") || field.HeaderText.Contains("WBC"))
                    {
                        string[] searchItems = field.HeaderText.Split('_');
                        string leave = searchItems[1].Trim();

                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../../MIS Reports/rptMissed_DCR_Status.aspx?SF_code=" + dtrowClr.Rows[indx][1].ToString() + "&sf_name=" + dtrowClr.Rows[indx][2].ToString() + "&cmon=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&cyear=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() +
                                 "' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("TAA"))
                    {
                        //string[] searchItems = field.HeaderText.Split('_');
                       // string leave = searchItems[1].Trim();

                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../Customized_Report/rpt_Sample_Info_Zoom.aspx?sf_code=" + dtrowClr.Rows[indx][1].ToString() + "&sf_name=" + dtrowClr.Rows[indx][2].ToString() + "&Month=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&Year=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString()  +
                                 "&mode=1' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("TAB"))
                    {
                        //string[] searchItems = field.HeaderText.Split('_');
                        // string leave = searchItems[1].Trim();

                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../Customized_Report/rpt_Sample_Info_Zoom.aspx?sf_code=" + dtrowClr.Rows[indx][1].ToString() + "&sf_name=" + dtrowClr.Rows[indx][2].ToString() + "&Month=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&Year=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() +
                                 "&mode=2' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("TAC"))
                    {
                        //string[] searchItems = field.HeaderText.Split('_');
                        // string leave = searchItems[1].Trim();

                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../Customized_Report/rpt_Sample_Info_Zoom.aspx?sf_code=" + dtrowClr.Rows[indx][1].ToString() + "&sf_name=" + dtrowClr.Rows[indx][2].ToString() + "&Month=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&Year=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() +
                                 "&mode=3' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("TAD"))
                    {
                        //string[] searchItems = field.HeaderText.Split('_');
                        // string leave = searchItems[1].Trim();

                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../Customized_Report/rpt_Sample_Info_Zoom.aspx?sf_code=" + dtrowClr.Rows[indx][1].ToString() + "&sf_name=" + dtrowClr.Rows[indx][2].ToString() + "&Month=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&Year=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() +
                                 "&mode=4' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("TAE"))
                    {
                        //string[] searchItems = field.HeaderText.Split('_');
                        // string leave = searchItems[1].Trim();

                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../Customized_Report/rpt_Sample_Info_Zoom.aspx?sf_code=" + dtrowClr.Rows[indx][1].ToString() + "&sf_name=" + dtrowClr.Rows[indx][2].ToString() + "&Month=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&Year=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() +
                                 "&mode=5' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                    else if (field.HeaderText.Contains("TAF"))
                    {
                        //string[] searchItems = field.HeaderText.Split('_');
                        // string leave = searchItems[1].Trim();

                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        // hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + sf_code + "',  '" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["MNTH"].ToString()) + "', '" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[7].Text) - 1]["YR"].ToString() + "', '" + TMonth + "', '" + TYear + "','" + sLvl + "','" + Request.QueryString["sf_name"].ToString() + "','" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "')");

                        hLink.Attributes.Add("onclick", "javascript:window.open('../Customized_Report/rpt_Sample_Info_Zoom.aspx?sf_code=" + dtrowClr.Rows[indx][1].ToString() + "&sf_name=" + dtrowClr.Rows[indx][2].ToString() + "&Month=" + (dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()) + "&Year=" + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString() +
                                 "&mode=6' ,null,'resizable=yes,scrollbars=1,toolbar=no,menubar=no,status=no,width=650,height=450,left=0,top=0');");
                        hLink.ToolTip = "Click here";
                        hLink.Font.Underline = true;
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                    }
                }
                if (dtchild.Rows.Count > (i - TextValueIndx))
                {
                    e.Row.Cells[i].Attributes.Add("data-title", dtchild.Rows[i - TextValueIndx]["Sub_Head_parameter_Name"] + "#" + dtchild.Rows[i - TextValueIndx]["Unique_No"]);
                }
            }
            //
            try
            {
                e.Row.Attributes.Add("style", "background-color:" + "#" + Convert.ToString(dtrowClr.Rows[indx][7].ToString()));
            }
            catch
            {
                e.Row.Attributes.Add("style", "background-color:" + "#FFFFFF");
            }
            //
            #endregion
            //

            if (e.Row.Cells[12].Text != "&nbsp;")
            {
                var result = e.Row.Cells[12].Text.Aggregate("", (res, c) => res + ((byte)c).ToString("X"));
                if (Convert.ToInt32(result) > 40)
                {
                    e.Row.Cells[12].Text = (Convert.ToInt32(result) - 31).ToString();
                }
                e.Row.Cells[12].Text = sf.getMonthName(dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["MNTH"].ToString()).Substring(0, 3) +
                    " - " + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[12].Text) - 1]["YR"].ToString();

                e.Row.Cells[12].Attributes.Add("align", "left");
                e.Row.Cells[12].Attributes.Add("style", "color:#0000CD;");
                e.Row.Cells[12].Font.Bold = true;
                e.Row.Cells[1].Wrap = false;
                e.Row.Cells[2].Wrap = false;
                e.Row.Cells[3].Wrap = false;
                e.Row.Cells[4].Wrap = false;
                e.Row.Cells[5].Wrap = false;
                e.Row.Cells[6].Wrap = false;
                e.Row.Cells[7].Wrap = false;
                e.Row.Cells[8].Wrap = false;
                e.Row.Cells[9].Wrap = false;
                e.Row.Cells[10].Wrap = false;
                e.Row.Cells[11].Wrap = false;
                e.Row.Cells[12].Wrap = false;

            }
            e.Row.Cells[2].Attributes.Add("align", "left");
            e.Row.Cells[3].Attributes.Add("align", "left");
            e.Row.Cells[4].Attributes.Add("align", "left");
            e.Row.Cells[0].Attributes.Add("class", "stickyfirstdata");
            e.Row.Cells[1].Attributes.Add("class", "stickySeconddata");
            e.Row.Cells[2].Attributes.Add("class", "stickyThirddata");

        }
        PopulateTreeview();
        //
        //#region merge columns
        //int RowSpan = 2;
        //for (int i = GrdFixationMode.Rows.Count - 2; i >= 0; i--)
        //{
        //    GridViewRow currRow = GrdFixationMode.Rows[i];
        //    GridViewRow prevRow = GrdFixationMode.Rows[i + 1];
        //    if (currRow.Cells[0].Text == prevRow.Cells[0].Text)
        //    {
        //        currRow.Cells[0].RowSpan = RowSpan;
        //        prevRow.Cells[0].Visible = false;
        //        currRow.Cells[1].RowSpan = RowSpan;
        //        prevRow.Cells[1].Visible = false;
        //        currRow.Cells[2].RowSpan = RowSpan;
        //        prevRow.Cells[2].Visible = false;
        //        currRow.Cells[3].RowSpan = RowSpan;
        //        prevRow.Cells[3].Visible = false;
        //        currRow.Cells[4].RowSpan = RowSpan;
        //        prevRow.Cells[4].Visible = false;
        //        currRow.Cells[5].RowSpan = RowSpan;
        //        prevRow.Cells[5].Visible = false;
        //        currRow.Cells[6].RowSpan = RowSpan;
        //        prevRow.Cells[6].Visible = false;
        //        currRow.Cells[7].RowSpan = RowSpan;
        //        prevRow.Cells[7].Visible = false;
        //        currRow.Cells[8].RowSpan = RowSpan;
        //        prevRow.Cells[8].Visible = false;
        //        currRow.Cells[9].RowSpan = RowSpan;
        //        prevRow.Cells[9].Visible = false;
        //        RowSpan += 1;
        //    }
        //    else
        //    {
        //        RowSpan = 2;
        //    }
        //}
        //#endregion
        //

        Chemist chem = new Chemist();

        DB_EReporting db = new DB_EReporting();
        string strQry = " SELECT Sl_No,Report_Name,Para_Name FROM Custom_Report_Name WHERE Sl_No='" + Request.QueryString["Report_Id"].ToString().Trim() + "' " +
                     " and Active_Flag=0 AND Division_Code= '" + div_code + "'   ";

        DataSet dsGridShowHideColumn2 = db.Exec_DataSet(strQry);
        string strQry2 = " SELECT Para_Code,Para_Name,visible FROM Custom_Default_Parameter   ";

        DataSet dsGridShowHideColumn = db.Exec_DataSet(strQry2);


        if (dsGridShowHideColumn.Tables[0].Rows.Count > 0)
        {

            string headerText = string.Empty;
            string para = string.Empty;
            bool col = true;
            for (int i = 0; i < dsGridShowHideColumn.Tables[0].Rows.Count; i++)
            {
                headerText = dsGridShowHideColumn.Tables[0].Rows[i]["Para_Name"].ToString();
                para = dsGridShowHideColumn2.Tables[0].Rows[0]["Para_Name"].ToString();
                para = para.Remove(para.Length - 1); ;
                string[] str = para.Split('/');

                if (str.Contains(dsGridShowHideColumn.Tables[0].Rows[i]["Para_Name"].ToString()))
                {

                }
                else
                {


                    e.Row.Cells[i].Visible = false;

                }
            }
        }
    }

    private void FrameDownload()
    {
        string Export = this.Page.Title;
        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>FrameDownload();</script>");
       
    }
    #endregion
    //


}
