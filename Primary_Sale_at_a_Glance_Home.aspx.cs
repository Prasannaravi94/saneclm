using Bus_EReport;
using DBase_EReport;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
public partial class Primary_Sale_at_a_Glance_Home : System.Web.UI.Page
{
    string div_code = string.Empty;
    string sf_code = string.Empty;
    string sSf_Code = string.Empty;
    DataTable dtrowClr = new DataTable();
    DataTable dtrowClr2 = new DataTable();
    DataTable dtrowClr3 = new DataTable();
    DataTable dtrowClr4 = new DataTable();
    string sf_type = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        sf_code = Session["sf_code"].ToString();
        div_code = Session["div_code"].ToString();
        sf_type = Session["sf_type"].ToString();
        if (!Page.IsPostBack)
        {
            LblUser.Text = Session["sf_name"] + " - " + Session["Designation_Short_Name"] + " - " + Session["Sf_HQ"];
            FillManagers();
            sSf_Code = ddlFieldForce.SelectedValue;
            BindDate();
            FillStock();
            FillProd();
            FillHQ();
            FillSt();
        }
    }
    private void FillManagers()
    {
        SalesForce sf = new SalesForce();
        DataSet dsSalesForce = new DataSet();
        dsSalesForce = sf.SalesForceListMgrGet(div_code, sf_code);

        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();

        }
    }
    private void FillStock()
    {
        int months = (Convert.ToInt32(ddlFrmYear.SelectedValue) - Convert.ToInt32(ddlFrmYear.SelectedValue)) * 12 + Convert.ToInt32(ddlFrmMonth.SelectedValue) - Convert.ToInt32(ddlFrmMonth.SelectedValue); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
        int cmonth = Convert.ToInt32(ddlFrmMonth.SelectedValue);
        int cyear = Convert.ToInt32(ddlFrmYear.SelectedValue);

        int iMn = 0, iYr = 0;
        DataTable dtMnYr = new DataTable();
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
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        string sProc_Name = "";

        sProc_Name = "Primary_at_a_glance_Stockistwise";

        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@Msf_code", sSf_Code);
        cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);
        cmd.CommandTimeout = 300;
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();

        da.Fill(dsts);
        dtrowClr = dsts.Tables[0].Copy();
        con.Close();

        GrdStock.DataSource = dsts;
        GrdStock.DataBind();
    }
    protected void GrdStock_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {

            GridView objGridView = (GridView)sender;


            //Creating a gridview row object
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell = new TableCell();



            AddMergedCells(objgridviewrow, objtablecell, 0, "SlNo", "#2E4D7B", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Stockist Name", "#2E4D7B", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Value", "#2E4D7B", true);

            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);

        }
    }
    protected void GrdStock_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        int indx = e.Row.RowIndex;
        int k = e.Row.Cells.Count - 5;
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (dtrowClr.Rows[indx][1].ToString() == "ZZ Total")
            {
                e.Row.Cells[1].Text = "Grand Total";
                e.Row.Attributes.Add("style", "background-color:LightBlue;font-bold:true; font-size:14px; Color:Red; border-color:Black");
                e.Row.Cells[0].Text = "";

            }
        }

    }

    protected void GrdProd_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {

            GridView objGridView = (GridView)sender;


            //Creating a gridview row object
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell = new TableCell();



            AddMergedCells(objgridviewrow, objtablecell, 0, "SlNo", "#2E4D7B", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Product Name", "#2E4D7B", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Value", "#2E4D7B", true);

            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);

        }
    }
    protected void GrdProd_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        int indx = e.Row.RowIndex;
        int k = e.Row.Cells.Count - 5;
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (dtrowClr2.Rows[indx][1].ToString() == "Grand Total")
            {
                e.Row.Attributes.Add("style", "background-color:LightBlue;font-bold:true; font-size:14px; Color:Red; border-color:Black");
                e.Row.Cells[0].Text = "";

            }
        }

    }
    private void FillHQ()
    {
        int months = (Convert.ToInt32(ddlFrmYear.SelectedValue) - Convert.ToInt32(ddlFrmYear.SelectedValue)) * 12 + Convert.ToInt32(ddlFrmMonth.SelectedValue) - Convert.ToInt32(ddlFrmMonth.SelectedValue); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
        int cmonth = Convert.ToInt32(ddlFrmMonth.SelectedValue);
        int cyear = Convert.ToInt32(ddlFrmYear.SelectedValue);

        int iMn = 0, iYr = 0;
        DataTable dtMnYr = new DataTable();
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
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        string sProc_Name = "";

        sProc_Name = "Primary_at_a_glance_HQwise";

        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@Msf_code", sSf_Code);
        cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);
        cmd.CommandTimeout = 300;
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        dtrowClr3 = dsts.Tables[0].Copy();
        con.Close();
        dsts.Tables[0].Columns.RemoveAt(1);
        GrdHQwise.DataSource = dsts;
        GrdHQwise.DataBind();
    }
    protected void GrdHQwise_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {

            GridView objGridView = (GridView)sender;


            //Creating a gridview row object
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell = new TableCell();



            AddMergedCells(objgridviewrow, objtablecell, 0, "SlNo", "#2E4D7B", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "HQ Name", "#2E4D7B", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Value", "#2E4D7B", true);

            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);

        }
    }
    protected void GrdHQwise_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        int indx = e.Row.RowIndex;
        int k = e.Row.Cells.Count - 5;
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (dtrowClr3.Rows[indx][2].ToString() == "ZZ Total")
            {
                e.Row.Cells[1].Text = "Grand Total";
                e.Row.Attributes.Add("style", "background-color:LightBlue;font-bold:true; font-size:14px; Color:Red; border-color:Black");
                e.Row.Cells[0].Text = "";

            }
        }

    }
    private void FillSt()
    {
        int months = (Convert.ToInt32(ddlFrmYear.SelectedValue) - Convert.ToInt32(ddlFrmYear.SelectedValue)) * 12 + Convert.ToInt32(ddlFrmMonth.SelectedValue) - Convert.ToInt32(ddlFrmMonth.SelectedValue); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
        int cmonth = Convert.ToInt32(ddlFrmMonth.SelectedValue);
        int cyear = Convert.ToInt32(ddlFrmYear.SelectedValue);

        int iMn = 0, iYr = 0;
        DataTable dtMnYr = new DataTable();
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
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        string sProc_Name = "";

        sProc_Name = "Primary_at_a_glance_Stwise";

        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@Msf_code", sSf_Code);
        cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);
        cmd.CommandTimeout = 300;
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        dtrowClr4 = dsts.Tables[0].Copy();
        con.Close();
        dsts.Tables[0].Columns.RemoveAt(1);
        GrdSt.DataSource = dsts;
        GrdSt.DataBind();
    }
    protected void GrdSt_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {

            GridView objGridView = (GridView)sender;


            //Creating a gridview row object
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell = new TableCell();



            AddMergedCells(objgridviewrow, objtablecell, 0, "SlNo", "#2E4D7B", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "State Name", "#2E4D7B", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Value", "#2E4D7B", true);

            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);

        }
    }
    protected void GrdSt_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        int indx = e.Row.RowIndex;
        int k = e.Row.Cells.Count - 5;
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (dtrowClr4.Rows[indx][2].ToString() == "")
            {
                e.Row.Cells[1].Text = "Grand Total";
                e.Row.Attributes.Add("style", "background-color:LightBlue;font-bold:true; font-size:14px; Color:Red; border-color:Black");
                e.Row.Cells[0].Text = "";

            }
        }

    }
    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        objtablecell.ColumnSpan = colspan;

        //objtablecell.Style.Add("background-color", backcolor);
        //objtablecell.Style.Add("border-color", "black");
        //objtablecell.Style.Add("color", "white");
        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objgridviewrow.Cells.Add(objtablecell);
    }
    private void FillProd()
    {
        int months = (Convert.ToInt32(ddlFrmYear.SelectedValue) - Convert.ToInt32(ddlFrmYear.SelectedValue)) * 12 + Convert.ToInt32(ddlFrmMonth.SelectedValue) - Convert.ToInt32(ddlFrmMonth.SelectedValue); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
        int cmonth = Convert.ToInt32(ddlFrmMonth.SelectedValue);
        int cyear = Convert.ToInt32(ddlFrmYear.SelectedValue);

        int iMn = 0, iYr = 0;
        DataTable dtMnYr = new DataTable();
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
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        string sProc_Name = "";

        sProc_Name = "Primary_at_a_glance_Productwise";

        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@Msf_code", sSf_Code);
        cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);
        cmd.CommandTimeout = 300;
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        dtrowClr2 = dsts.Tables[0].Copy();
        con.Close();

        GrdProd.DataSource = dsts;
        GrdProd.DataBind();
    }

    private void BindDate()
    {
        TourPlan tp = new TourPlan();
        DataSet dsTP = new DataSet();

        dsTP = tp.Get_TP_Edit_Year(div_code);
        if (dsTP.Tables[0].Rows.Count > 0)
        {
            for (int k = Convert.ToInt16(dsTP.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
            {
                ddlFrmYear.Items.Add(k.ToString());

            }

            ddlFrmYear.Text = DateTime.Now.Year.ToString();

            ddlFrmMonth.SelectedValue = DateTime.Now.Month.ToString();

        }
    }
    protected void btnGo_Click(object sender, EventArgs e)
    {
        sSf_Code = ddlFieldForce.SelectedValue;
        FillStock();
        FillProd();
        FillHQ();
        FillSt();
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        if (Session["sf_type"].ToString() == "1")
        {
            Response.Redirect("~/Default_MR.aspx");
        }
        else if (Session["sf_type"].ToString() == "2")
        {
            Response.Redirect("~/MGR_Home.aspx");
        }
        else if (Session["sf_type"].ToString() == "3")
        {
          
            Response.Redirect("~/BasicMaster.aspx");
        }
    }
}