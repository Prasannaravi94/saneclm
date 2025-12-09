using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Drawing.Imaging;
using System.Data.SqlClient;

public partial class MasterFiles_Reports_StockandSalesStatement : System.Web.UI.Page
{
    SqlCommand cmd1;
    string str1 = "", psf="", phsf_name="";
    SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);

    int grdvwrnt = 0;
    DataSet dsFld = null;
    DataSet dsStockist = null;
    DataSet dsProduct = null;
    DataSet dsComData = null;
    string div_code = string.Empty;
    DataSet dsDivision = null;
    DataSet dsState = null;
    string sState = string.Empty;

    string[] statecd;
    string state_cd = string.Empty;
 
    protected void Page_Load(object sender, EventArgs e)
    {
        if(Session["div_code"]!=null)
        { 
            div_code = Session["div_code"].ToString();
            psf = Session["sf_code"].ToString();
            phsf_name = Session["sf_name"].ToString() +" - " + Session["Designation_Short_Name"].ToString() + " - " + Session["Sf_HQ"].ToString();
            hdiv.Value = div_code;
            hsf.Value = psf;
            hsf_name.Value = phsf_name;
        }

        if (div_code==null)
        {
            div_code = hdiv.Value;
            psf = hsf.Value;
            phsf_name = hsf_name.Value;
        }

        btnGo.Focus();
        if (!Page.IsPostBack)
        {
            FillManagers();
            FillColor();
            FillYear();

            //menu1.Title = this.Page.Title;
            //menu1.FindControl("btnBack").Visible = false;
        }
        FillColor();
        hHeading.InnerText = Page.Title;

        //sfdiv = hsfdiv.Value;
       // if (sfdiv == "" || sfdiv == null)
       // {
         //   btndivback.Visible = true;
       // }
        if (Session["sf_type"].ToString() == "1")
        {
            UserControl_MR_Menu c1 =
                (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
            Divid.Controls.Add(c1);
            c1.FindControl("btnBack").Visible = false;
            c1.Title = this.Page.Title;


            ddlFieldForce.SelectedValue = Session["sf_code"].ToString();
            //ddlFieldForce.Enabled = false;
            ddlFieldForce_SelectedIndexChanged(null, null);
        }
        else if (Session["sf_type"].ToString() == "2")
        {
            UserControl_MGR_Menu c1 =
            (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
            Divid.Controls.Add(c1);
            c1.FindControl("btnBack").Visible = false;
            c1.Title = this.Page.Title;
            Session["backurl"] = "Online_Test_Results.aspx";

            // Fill_MGR_Rpt();
        }
        else
        {
            if (Session["div_code"] != null)
            {
                UserControl_MenuUserControl c1 =
            (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(c1);
                //c1.FindControl("btnBack").Visible = true;
                c1.Title = this.Page.Title;
            }
            else if (Session["div_code"] == null)
            {
                UserControl_pnlMenu c1 =
            (UserControl_pnlMenu)LoadControl("~/UserControl/pnlMenu.ascx");
                Divid.Controls.Add(c1);
                //c1.FindControl("btnBack").Visible = true;
                c1.Title = this.Page.Title;
            }
        }
    }

    private void FillColor()
    {
        int j = 0;
        foreach (ListItem ColorItems in ddlSF.Items)
        {
            //ddlFieldForce.Items[j].Selected = true;
            string bcolor = "#" + ColorItems.Text;
            ddlFieldForce.Items[j].Attributes.Add("style", "background-color:" + bcolor);
         
            j = j + 1;

        }
    }
    
    private void FillManagers()
    {
        string div = div_code.ToString() + ",";
        conn.Open();
        str1 = "select '' Sf_Code,'---select---' sf_desig_hq union select sf_code,sf_desig_hq from fn_Sf_Det('" + div + "', '"+ psf + "')  ";
        cmd1 = new SqlCommand(str1, conn);
        DataTable tbl1 = new DataTable();
        dsFld = new DataSet();
        tbl1.Load(cmd1.ExecuteReader());
        dsFld.Clear();
        dsFld.Tables.Add(tbl1);
        conn.Close();
        ddlFieldForce.DataValueField = "Sf_Code";
        ddlFieldForce.DataTextField = "sf_desig_hq";
        ddlFieldForce.DataSource = dsFld;
        ddlFieldForce.DataBind();
    }

  private void Stockist()
    {
        ddlstk.DataSource = null;
        ddlstk.DataBind();
        string div = div_code.ToString() + ",";
        conn.Open();
   
        str1 = "select '' Stockist_Code,'---select---' Stockist_Name union select 'All' Stockist_Code,'All' Stockist_Name union Select cast(Stockist_Code as varchar), Stockist_Name  from(Select Sf_Code, Sf_Name from fn_Sf_Det('" + div + "', '" + ddlFieldForce.SelectedValue + "') fn where Sf_Type = 1) as P join Mas_Stockist  MS on MS.Sf_Code LIKE CONCAT('%', P.Sf_Code, '%') and Stockist_Active_Flag = 0  order by Stockist_Name ";

        cmd1 = new SqlCommand(str1, conn);
        DataTable tbl1 = new DataTable();
        dsStockist = new DataSet();
        tbl1.Load(cmd1.ExecuteReader());
        dsStockist.Clear();
        dsStockist.Tables.Add(tbl1);
        conn.Close();
        ddlstk.DataValueField = "Stockist_Code";
        ddlstk.DataTextField = "Stockist_Name";
        ddlstk.DataSource = dsStockist;
        ddlstk.DataBind();
    }

      
    protected void ddlFFType_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillManagers();
        FillColor();
    }

    protected void grdSSEntry_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        
        if (e.Row.RowType == System.Web.UI.WebControls.DataControlRowType.DataRow)
        {

            // when mouse is over the row, save original color to new attribute, and change it to highlight color
            e.Row.Attributes.Add("onmouseover", "this.originalstyle=this.style.backgroundColor;this.style.backgroundColor='#EEFFAA'");

            // when mouse leaves the row, change the bg color to its original value   
            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=this.originalstyle;");
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover", "setfocus(this)");
            e.Row.Attributes.Add("onmouseout", "setblur(this)");
        }
    }

    protected void grdSSEntry_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {

            e.Row.Attributes.Add("onmouseover", "this.className='highlight'");
            e.Row.Attributes.Add("onmouseout", "this.className='normal'");
            //Creating a gridview object            
            GridView objGridView = (GridView)sender;

            //Creating a gridview row object
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);

            //Creating a table cell object
            TableCell objtablecell = new TableCell();
            Territory terr = new Territory();
             
            #region Merge cells

            AddMergedCells(objgridviewrow, objtablecell, 0, "S.No", System.Drawing.Color.Lavender.Name, true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Product Name  ", System.Drawing.Color.Lavender.Name, true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Pack", System.Drawing.Color.Lavender.Name, true);
            AddMergedCells(objgridviewrow, objtablecell, 2, "Opening Stock", System.Drawing.Color.Lavender.Name, true);
            AddMergedCells(objgridviewrow, objtablecell, 2, "Receipts during the month", System.Drawing.Color.Lavender.Name, true);
            AddMergedCells(objgridviewrow, objtablecell, 2, "Total Stock", System.Drawing.Color.Lavender.Name, true);
            AddMergedCells(objgridviewrow, objtablecell, 2, "Sales during the month", System.Drawing.Color.Lavender.Name, true);
            AddMergedCells(objgridviewrow, objtablecell, 2, "Sale Value Rs.", System.Drawing.Color.Lavender.Name, true);
            AddMergedCells(objgridviewrow, objtablecell, 2, "Balance Stock.", System.Drawing.Color.Lavender.Name, true);
            AddMergedCells(objgridviewrow, objtablecell, 2, "Stock in Transit", System.Drawing.Color.Lavender.Name, true);
            AddMergedCells(objgridviewrow, objtablecell, 2, "Total Closing Stock", System.Drawing.Color.Lavender.Name, true);
            AddMergedCells(objgridviewrow, objtablecell, 2, "Total Closing Stock Value", System.Drawing.Color.Lavender.Name, true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Details of Short Dated stock (Batch No & Qty)", System.Drawing.Color.Lavender.Name, true);
            
            //Lastly add the gridrow object to the gridview object at the 0th position
            //Because, the header row position is 0.
            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);

            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell2 = new TableCell();
           
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "Sale", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "Free", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "Sale", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "Free", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "Sale", System.Drawing.Color.Lavender.Name, false);

            AddMergedCells(objgridviewrow2, objtablecell2, 0, "Free", System.Drawing.Color.Lavender.Name, false);

            AddMergedCells(objgridviewrow2, objtablecell2, 0, "Sale", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "Free", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "Sale", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "Free", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "Sale", System.Drawing.Color.Lavender.Name, false);

            AddMergedCells(objgridviewrow2, objtablecell2, 0, "Free", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "Sale", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "Free", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "Sale", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "Free", System.Drawing.Color.Lavender.Name, false);

            AddMergedCells(objgridviewrow2, objtablecell2, 0, "Sale", System.Drawing.Color.Lavender.Name, false);
            AddMergedCells(objgridviewrow2, objtablecell2, 0, "Free", System.Drawing.Color.Lavender.Name, false);
   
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
        objtablecell.Style.Add("background-color", backcolor);
        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objgridviewrow.Cells.Add(objtablecell);
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        ddlFieldForce.SelectedValue = "";
        ddlFieldForce_SelectedIndexChanged(null, null);
        //ddlstk.SelectedValue = "";
        //ddlFMonth.SelectedValue = "";
        //ddlFYear.SelectedValue = "";
    }
     
    private void FillYear()
    {
        try
        {
            TourPlan tp = new TourPlan();
            DataSet dsYear = tp.Get_TP_Edit_Year(div_code); // Get the Year for the Division
            //ddlFYear.Items.Insert(0, new ListItem("---Select---", "-1"));
            if (dsYear.Tables[0].Rows.Count > 0)
            {
                for (int k = Convert.ToInt16(dsYear.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
                {
                    int Year = k + 1;
                    string F_Year = k + "-" + Year;
                    
                    ddlFYear.Items.Add(k.ToString());
                    
                }
            }
            string CurYear = DateTime.Now.Year.ToString() + "-" + (Convert.ToInt32(DateTime.Now.Year.ToString()) + 1);
             
            ddlFYear.Items.FindByText(DateTime.Now.Year.ToString()).Selected = true;
           
            //ddlTMonth.Items.FindByText(DateTime.Now.Month.ToString()).Selected = true;
            ddlFMonth.SelectedValue = DateTime.Now.Month.ToString();
            

        }
        catch (Exception ex)
        {
            //ErrorLog err = new ErrorLog();
            // iErrReturn = err.LogError(Convert.ToInt32(div_code), ex.Message.ToString().Trim(), "Sec Sales Entry", "FillYear()");
            //ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Unknown error exists. Please contact customer care for support');</script>");
        }
    }
    protected void btnGo_Click(object sender, EventArgs e)
    {
        if(ddlFieldForce.SelectedValue=="" || ddlstk.SelectedValue == "" || ddlstk.SelectedValue == "0" || ddlFMonth.SelectedValue == "" || ddlFYear.SelectedValue == "")
        {
            if (ddlFieldForce.SelectedValue == "") { lbldsp.Text = "Select the Fieldforce Name"; }
            if (ddlstk.SelectedValue == "" || ddlstk.SelectedValue == "0") { lbldsp.Text = "Select the Stockist Name"; }
            if (ddlFMonth.SelectedValue == "") { lbldsp.Text = "Select the Month"; }
            if (ddlFYear.SelectedValue == "") { lbldsp.Text = "Select the Year"; }
        }
        else { 
           lbldsp.Text = "";
 
        }
    }
    
    protected void ddlFieldForce_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlstk.DataSource = null;
        ddlstk.DataBind();
        Stockist();
    }

    protected void btnclear_OnClick(object sender, EventArgs e)
    {
        ddlFMonth.SelectedIndex = 0;
        ddlFYear.SelectedIndex = 0;
        ddlstk.SelectedValue = "";
        ddlFieldForce.SelectedValue = "";
    }
}