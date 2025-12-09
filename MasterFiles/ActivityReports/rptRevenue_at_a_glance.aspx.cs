using Bus_EReport;
using DBase_EReport;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MasterFiles_ActivityReports_rptRevenue_at_a_glance : System.Web.UI.Page
{
    string div_code = string.Empty;
    string sf_code = string.Empty;
    string sf_name = string.Empty;
    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            div_code = Session["div_code"].ToString();
            sf_code = Request.QueryString["sfcode"].ToString();
            sf_name = Request.QueryString["sf_name"].ToString();
            lblHead.Text = "Revenue at a glance ";
            LblForceName.Text = "Field Force Name : " + sf_name;
            FillMgr();
        }
    }

    private void FillMgr()
    {
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        SqlCommand cmd = new SqlCommand("sp_revenueGlance", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@Msf_code", sf_code);

        cmd.CommandTimeout = 600;
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dstsmgr = new DataSet();
        da.Fill(dstsmgr);
        con.Close();
        dstsmgr.Tables[0].Columns.Remove("sf_code");
        dstsmgr.Tables[0].Columns.Remove("listeddrcode");
        GrdFixation.DataSource = dstsmgr;
        GrdFixation.DataBind();
    }
    protected void GrdFixation_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

        }
    }
    protected void GrdFixation_RowCreated(object sender, GridViewRowEventArgs e)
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
            //
            #region Merge cells

            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "#", "#99FF99", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "FieldForce Name", "#99FF99", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "HQ", "#99FF99", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Design", "#99FF99", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Emp Code", "#99FF99", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Corp Refer ID", "#99FF99", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "DOJ", "#99FF99", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Listed dr", "#99FF99", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Speciality", "#99FF99", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Category", "#99FF99", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Qual.", "#99FF99", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Class", "#99FF99", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Territory Name", "#99FF99", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Transaction date", "#99FF99", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Revenue", "#99FF99", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Sys Date", "#99FF99", true);

            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);
            //
            #endregion
            //
        }
    }
    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int rowSpan, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        objtablecell.ColumnSpan = colspan;
        objtablecell.RowSpan = rowSpan;
        if (objgridviewrow.RowIndex == 1)
        {
            objtablecell.Attributes.Add("class", "stickyFirstRow");
            objtablecell.HorizontalAlign = HorizontalAlign.Center;
            objtablecell.VerticalAlign = VerticalAlign.Middle;
        }
        else
        {
            objtablecell.Attributes.Add("class", "stickySecondRow");
        }
     
        objtablecell.Wrap = true;
        objgridviewrow.Cells.Add(objtablecell);
    }
}