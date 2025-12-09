
#region Assembly
using System;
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
using System.Web.UI.DataVisualization.Charting;
using DBase_EReport;
using System.Data.SqlClient;
using System.ComponentModel;
#endregion

public partial class MasterFiles_MR_TP_Entry_STP_Consol_View : System.Web.UI.Page
{
    string div_code = string.Empty;
    string sf_code = string.Empty;
    string Stp = string.Empty;
    string sProc_Name = string.Empty;
    DataTable dtrowClr = new DataTable();
    DataSet dsDoctor = new DataSet();
    int Doc_Count_head = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Request.QueryString["div_code"].ToString();
        sf_code = Request.QueryString["sf_code"].ToString();
        Stp = Request.QueryString["STP"].ToString();

        lblHead.Text = "Consolidated View For Planned Doctors in MTP" ;
        FillReport();
    }
    private void FillReport()
    {
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);

        con.Open();

        sProc_Name = "Planned_stp_cat_list"; // SFE_KPI_Terri_Wise_Dr_Cat_View

        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@div_code", div_code);
        cmd.Parameters.AddWithValue("@sf_code", sf_code);

        cmd.Parameters.AddWithValue("@STP", Stp);

        cmd.CommandTimeout = 250;
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        con.Close();
        dtrowClr = dsts.Tables[0].Copy();

        dsts.Tables[0].Columns.Remove("doc_cat_code");
        dsts.Tables[0].Columns.Remove("doc_cat_code1");
        dsts.Tables[0].Columns.Remove("no_of_visit");
        dsts.Tables[0].Columns.Remove("c_doc_code");
        dsts.Tables[0].Columns.Remove("p_doc_code");
        dsts.Tables[0].Columns.Remove("listeddrcode");



        //dsts.Tables[0].Columns.Remove("FieldWork_Indicator");
        if (dsts.Tables[0].Rows.Count > 0)
        {
            GrdFixationMode.DataSource = dsts;
            GrdFixationMode.DataBind();
        }
        else
        {
            GrdFixationMode.DataSource = dsts;
            GrdFixationMode.DataBind();
        }
    }
    protected void GrdFixationMode_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //

            GridView objGridView = (GridView)sender;
            DB_EReporting db = new DB_EReporting();
            string strQry = "";
            string strQry1 = "";

            strQry = " select Doc_Cat_Name,Doc_Cat_Code,CASE ISNULL(No_of_visit,'') WHEN '' THEN 1 WHEN 0 THEN 1 ELSE No_of_visit END No_of_visit   from Mas_Doctor_Category  where  Doc_Cat_Active_Flag=0 and division_code='"+ div_code + "'  order by No_of_visit";

            dsDoctor = db.Exec_DataSet(strQry);
            Doc_Count_head = dsDoctor.Tables[0].Rows.Count;
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
            //Creating a table cell object
            TableCell objtablecell = new TableCell();

            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell2 = new TableCell();
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Category", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Master List", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 2 + (Doc_Count_head), "Planned List", "#0097AC", true);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "DR List", "#0097AC", true);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "0 V", "#0097AC", true);
            foreach (DataRow dtRow in dsDoctor.Tables[0].Rows)
            {
                AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, " " + dtRow["No_of_visit"] + " V".ToString(), "#0097AC", true);
            }
            AddMergedCells(objgridviewrow, objtablecell, 0, 2, "Extra List", "#0097AC", true);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "Listeddr Name", "#0097AC", true);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, "No of Visit", "#0097AC", true);

            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);
            objGridView.Controls[0].Controls.AddAt(1, objgridviewrow2);
        }
    }
    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int rowSpan, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        objtablecell.ColumnSpan = colspan;
        objtablecell.RowSpan = rowSpan;
        objtablecell.Font.Size = 12;
        objtablecell.Style.Add("background-color", backcolor);
        objtablecell.Style.Add("color", "white");
        objtablecell.Style.Add("border-color", "black");
        objtablecell.Style.Add("font-weight", "bold");
        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objtablecell.VerticalAlign = VerticalAlign.Middle;
        objtablecell.Wrap = true;
        objgridviewrow.Cells.Add(objtablecell);
    }
    protected void GrdFixationMode_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;
            int RowSpan = 2;
            //foreach (TableCell tc in e.Row.Cells)
            //{
            //    tc.BorderStyle = BorderStyle.None;
            //    tc.BorderWidth = 0;
            //    tc.BorderColor = System.Drawing.Color.Transparent;
            //}
            for (int i1 = 0; i1 < e.Row.Cells.Count; i1++)
            {
                //e.Row.Cells[i1].BorderStyle = BorderStyle.None;
                //e.Row.Cells[i1].BorderWidth = 0;
                e.Row.VerticalAlign = VerticalAlign.Top;
                if (e.Row.Cells[i1].Text == "-" || e.Row.Cells[i1].Text == "&nbsp;")
                {
                    e.Row.Cells[i1].Text = "";

                }
                e.Row.Cells[0].Style.Add("back-color", "Green");
                e.Row.Cells[0].Style.Add("color", "Red");
                e.Row.Cells[0].Style.Add("border-color", "black");
                e.Row.Cells[0].Style.Add("font-size", "14pt");
                e.Row.Cells[0].Style.Add("font-weight", "bold");
            }

            for (int i = GrdFixationMode.Rows.Count - 2; i >= 0; i--)
            {
                string a = GrdFixationMode.Rows[indx - 1].Cells[0].Text;

                GridViewRow currRow = GrdFixationMode.Rows[i];
                GridViewRow prevRow = GrdFixationMode.Rows[i + 1];
                if (currRow.Cells[0].Text == prevRow.Cells[0].Text)
                {
                    currRow.Cells[0].RowSpan = RowSpan;
                    prevRow.Cells[0].Visible = false;
                    RowSpan++;
                }
                else
                {
                    RowSpan = 2;

                }

            }
            if (e.Row.RowIndex == dtrowClr.Rows.Count - 1)
            {
                e.Row.Cells[0].Text = "";

                e.Row.Cells[0].Style.Add("border", "none");
            }

        }
    }
}