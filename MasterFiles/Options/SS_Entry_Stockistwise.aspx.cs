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
using DBase_EReport;

public partial class MasterFiles_Options_SS_Entry_Stockistwise : System.Web.UI.Page
{
    SqlCommand cmd1;
    string str1 = "", psf="", phsf_name="";
    SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);

    public int prolen = 0;
    public int pstate = 0;
    public int grdvwrnt = 0;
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
    DB_EReporting db_ER = new DB_EReporting();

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
            if (Session["sf_type"].ToString() == "1")
            {
                ddlFieldForce.SelectedValue = Session["sf_code"].ToString();
                ddlFieldForce_SelectedIndexChanged(null, null);
            }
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

           
            //ddlFieldForce.SelectedValue = Session["sf_code"].ToString();
            // ddlFieldForce.Enabled = false;
        }
        else if (Session["sf_type"].ToString() == "2")
        {
            UserControl_MGR_Menu c1 =
            (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
            Divid.Controls.Add(c1);
            c1.FindControl("btnBack").Visible = false;
            c1.Title = this.Page.Title;
            Session["backurl"] = "SS_Entry_Stockistwise.aspx";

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
        str1 = "select '' Sf_Code,'---select---' sf_desig_hq union select sf_code,sf_desig_hq from fn_Sf_Det('" + div + "', '"+ psf + "') where sf_type=1";
        dsFld = db_ER.Exec_DataSet(str1);
        ddlFieldForce.DataValueField = "Sf_Code";
        ddlFieldForce.DataTextField = "sf_desig_hq";
        ddlFieldForce.DataSource = dsFld;
        ddlFieldForce.DataBind();
    }

  private void Stockist()
   {
        str1 = "Select State_Code From Mas_Salesforce where Sf_Code='"+ ddlFieldForce.SelectedValue +"'";
        dsStockist = db_ER.Exec_DataSet(str1);

        if(dsStockist.Tables[0].Rows.Count>0)
        {
            if(dsStockist.Tables[0].Rows[0]["State_Code"].ToString()!="")
            { 
            pstate = Convert.ToInt32(dsStockist.Tables[0].Rows[0]["State_Code"]);
            hpstate.Value = pstate.ToString();
            }
        }
        

        if(ddlFieldForce.SelectedValue!="")
        { 
        str1 = "select '' Stockist_Code,'---select---' Stockist_Name union Select Stockist_Code,Stockist_Name From Mas_Stockist where Stockist_Active_Flag=0 and SF_Code like '%" + ddlFieldForce.SelectedValue + "%' order by Stockist_Name  ";
        }
        else
        {
            str1 = "select '' Stockist_Code,'---select---' Stockist_Name ";
        }
        dsStockist = db_ER.Exec_DataSet(str1);
        ddlstk.DataValueField = "Stockist_Code";
        ddlstk.DataTextField = "Stockist_Name";
        ddlstk.DataSource = dsStockist;
        ddlstk.DataBind();
    }

    private void FillProduct()
    {
          str1 = "Select P.Product_Detail_Code,P.Product_Detail_Name,P.Product_Sale_Unit,IsNull(MPR.Distributor_Price,0)Distributor_Price, Replace(Opn_Sal, '.00', '')Opn_Sal,Replace(Opn_Free, '.00', '')Opn_Free,Replace(Rec_Sal, '.00', '')Rec_Sal,Replace(Rec_Free, '.00', '')Rec_Free,Replace(Stock_Sal, '.00', '')Stock_Sal,Replace(Stock_Free, '.00', '')Stock_Free,Replace(Sal_Qty, '.00', '')Sal_Qty,Replace(Free_Qty, '.00', '')Free_Qty,Replace(Sal_Value, '.00', '')Sal_Value,Replace(Free_Value, '.00', '')Free_Value,Replace(Bal_Stock_Sal, '.00', '')Bal_Stock_Sal,Replace(Bal_Stock_Free, '.00', '')Bal_Stock_Free,Replace(Stock_Transit_Sal, '.00', '')Stock_Transit_Sal,Replace(Stock_Transit_Free, '.00', '')Stock_Transit_Free,Replace(Clo_Stock_Sal, '.00', '')Clo_Stock_Sal,Replace(Clo_Stock_Free, '.00', '')Clo_Stock_Free,Replace(Clo_Stock_Sal_Val, '.00', '')Clo_Stock_Sal_Val,Replace(Clo_Stock_Free_Val, '.00', '')Clo_Stock_Free_Val,Replace(Det_Short_Dt_Stock, '.00', '')Det_Short_Dt_Stock,IsNull(D.Product_Code, 0)Upcode,0 typ From Trans_Stockist_Sales_Entry_Head H join Trans_Stockist_Sales_Entry_Detail D on H.SS_Entry_No = D.SS_Entry_No and Sf_Code = '" + ddlFieldForce.SelectedValue + "' and Stockist_Code = '" + ddlstk.SelectedValue + "'  and Trans_Month = '" + ddlFMonth.SelectedValue + "' and Trans_Year = '" + ddlFYear.SelectedValue + "' right outer join Mas_Product_Detail P on D.Product_Code = P.Product_Detail_Code left outer join Mas_Product_State_Rates MPR on P.Product_Detail_Code=MPR.Product_Detail_Code and P.Division_Code=MPR.Division_Code and MPR.State_Code='" + hpstate.Value + "' where P.Division_Code = '" + div_code + "' and P.Product_Active_Flag = 0  " +
            " union " +
            "Select '' Product_Detail_Code,'Grand Total' Product_Detail_Name,'' Product_Sale_Unit,0 Distributor_Price, Replace(sum(Opn_Sal), '.00', '')Opn_Sal,Replace(sum(Opn_Free), '.00', '')Opn_Free,Replace(sum(Rec_Sal), '.00', '')Rec_Sal,Replace(sum(Rec_Free), '.00', '')Rec_Free,Replace(sum(Stock_Sal), '.00', '')Stock_Sal,Replace(sum(Stock_Free), '.00', '')Stock_Free,Replace(sum(Sal_Qty), '.00', '')Sal_Qty,Replace(sum(Free_Qty), '.00', '')Free_Qty,Replace(sum(Sal_Value), '.00', '')Sal_Value,Replace(sum(Free_Value), '.00', '')Free_Value,Replace(sum(Bal_Stock_Sal), '.00', '')Bal_Stock_Sal,Replace(sum(Bal_Stock_Free), '.00', '')Bal_Stock_Free,Replace(sum(Stock_Transit_Sal), '.00', '')Stock_Transit_Sal,Replace(sum(Stock_Transit_Free), '.00', '')Stock_Transit_Free,Replace(sum(Clo_Stock_Sal), '.00', '')Clo_Stock_Sal,Replace(sum(Clo_Stock_Free), '.00', '')Clo_Stock_Free,Replace(sum(Clo_Stock_Sal_Val), '.00', '')Clo_Stock_Sal_Val,Replace(sum(Clo_Stock_Free_Val), '.00', '')Clo_Stock_Free_Val,'' Det_Short_Dt_Stock,0 Upcode,1 typ From Trans_Stockist_Sales_Entry_Head H join Trans_Stockist_Sales_Entry_Detail D on H.SS_Entry_No = D.SS_Entry_No and Sf_Code = '" + ddlFieldForce.SelectedValue + "' and Stockist_Code = '" + ddlstk.SelectedValue + "'  and Trans_Month = '" + ddlFMonth.SelectedValue + "' and Trans_Year = '" + ddlFYear.SelectedValue + "' " +
            " order by typ,Product_Detail_Name";

        dsProduct = db_ER.Exec_DataSet(str1);
        prolen = dsProduct.Tables[0].Rows.Count - 1;
        hprolen.Value = prolen.ToString();
        if (dsProduct.Tables[0].Rows.Count > 0)
        {
            btnSubmit.Visible = true;
            btnClear.Visible = true;
            grdSSEntry.Visible = true;
            grdSSEntry.DataSource = dsProduct;
            grdSSEntry.DataBind();
        }
        else
        {
            btnSubmit.Visible = false;
            btnClear.Visible = false;
            grdSSEntry.Visible = true;
            grdSSEntry.DataSource = null;
            grdSSEntry.DataBind();
         
        }
        grdvwrnt = dsProduct.Tables[0].Rows.Count;
        setbottomrow();
    }

    protected void setbottomrow()
    {
        int gcnt1 = 0;
        //grdvwrnt = grdvwrnt - 1;
        foreach (GridViewRow gridRow in grdSSEntry.Rows)
        {
            if(gcnt1== Convert.ToInt32(hprolen.Value))
            {
                Label lblSNo = (Label)gridRow.Cells[0].FindControl("lblSNo");
                //lblSNo.BorderStyle = BorderStyle.None;
                //lblSNo.ReadOnly = true;    
                //lblSNo.Text = "Grand Total";
                //gridRow.Cells[0].ColumnSpan = 3;
                //lblSNo.Width = 300;
                gridRow.Cells[0].Text = "";

                Label lblpname = (Label)gridRow.Cells[2].FindControl("lblpname");
                lblpname.BorderStyle = BorderStyle.None;
                lblpname.Text = "Grand Total";
                //gridRow.Cells[2].Visible=false;
                //gridRow.Cells[3].Visible = false;
                gridRow.Cells[4].Text = "";

                TextBox opnsal = (TextBox)gridRow.Cells[5].FindControl("opnsal");
                opnsal.BorderStyle = BorderStyle.None;
                opnsal.ReadOnly = true;

                TextBox opnfree = (TextBox)gridRow.Cells[6].FindControl("opnfree");
                opnfree.BorderStyle = BorderStyle.None;
                opnfree.ReadOnly = true;

                TextBox recsal = (TextBox)gridRow.Cells[7].FindControl("recsal");
                recsal.BorderStyle = BorderStyle.None;
                recsal.ReadOnly = true;

                TextBox recfree = (TextBox)gridRow.Cells[8].FindControl("recfree");
                recfree.BorderStyle = BorderStyle.None;
                recfree.ReadOnly = true;

                Label stocksal = (Label)gridRow.Cells[9].FindControl("stocksal");
                stocksal.BorderStyle = BorderStyle.None;
                //stocksal.ReadOnly = true;

                Label stockfree = (Label)gridRow.Cells[10].FindControl("stockfree");
                stockfree.BorderStyle = BorderStyle.None;
                //stockfree.ReadOnly = true;

                TextBox salqty = (TextBox)gridRow.Cells[11].FindControl("salqty");
                salqty.BorderStyle = BorderStyle.None;
                salqty.ReadOnly = true;

                TextBox freeqty = (TextBox)gridRow.Cells[12].FindControl("freeqty");
                freeqty.BorderStyle = BorderStyle.None;
                freeqty.ReadOnly = true;

                Label salvalue = (Label)gridRow.Cells[13].FindControl("salvalue");
                salvalue.BorderStyle = BorderStyle.None;
                //salvalue.ReadOnly = true;

                Label freevalue = (Label)gridRow.Cells[14].FindControl("freevalue");
                freevalue.BorderStyle = BorderStyle.None;
                //freevalue.ReadOnly = true;

                Label balstocksal = (Label)gridRow.Cells[15].FindControl("balstocksal");
                balstocksal.BorderStyle = BorderStyle.None;
                //balstocksal.ReadOnly = true;

                Label balstockfree = (Label)gridRow.Cells[16].FindControl("balstockfree");
                balstockfree.BorderStyle = BorderStyle.None;
                //balstockfree.ReadOnly = true;

                TextBox stocktransitsal = (TextBox)gridRow.Cells[17].FindControl("stocktransitsal");
                stocktransitsal.BorderStyle = BorderStyle.None;
                stocktransitsal.ReadOnly = true;

                
                TextBox stocktransitfree = (TextBox)gridRow.Cells[18].FindControl("stocktransitfree");
                stocktransitfree.BorderStyle = BorderStyle.None;
                stocktransitfree.ReadOnly = true;

                Label clostocksal = (Label)gridRow.Cells[19].FindControl("clostocksal");
                clostocksal.BorderStyle = BorderStyle.None;
                //clostocksal.ReadOnly = true;

                Label clostockfree = (Label)gridRow.Cells[20].FindControl("clostockfree");
                clostockfree.BorderStyle = BorderStyle.None;
                //clostockfree.ReadOnly = true;

                Label clostocksalval = (Label)gridRow.Cells[21].FindControl("clostocksalval");
                clostocksalval.BorderStyle = BorderStyle.None;
                //clostocksalval.ReadOnly = true;

                Label clostockfreeval = (Label)gridRow.Cells[22].FindControl("clostockfreeval");
                clostockfreeval.BorderStyle = BorderStyle.None;
                //clostockfreeval.ReadOnly = true;

                TextBox detshortdtstock = (TextBox)gridRow.Cells[23].FindControl("detshortdtstock");
                detshortdtstock.BorderStyle = BorderStyle.None;
                detshortdtstock.ReadOnly = true;

            }
            gcnt1 = gcnt1 + 1;
        }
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
            AddMergedCells(objgridviewrow, objtablecell, 0, "Price", System.Drawing.Color.Lavender.Name, true);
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
        //ddlFieldForce.SelectedValue = "";
        //ddlFieldForce_SelectedIndexChanged(null, null);
        btnGo_Click(null, null);
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        bool updstus = false;
        decimal headersln =0;
        str1 = "Select * From Trans_Stockist_Sales_Entry_Head H where Sf_Code = '" + ddlFieldForce.SelectedValue + "' and Stockist_Code = '" + ddlstk.SelectedValue + "'  and Trans_Month = '" + ddlFMonth.SelectedValue + "' and Trans_Year = '" + ddlFYear.SelectedValue + "' and Division_Code = '" + div_code + "' and Act_Status= 0 ";
        dsComData = db_ER.Exec_DataSet(str1);
        if (dsComData.Tables[0].Rows.Count > 0)
        {
                headersln = Convert.ToDecimal(dsComData.Tables[0].Rows[0]["SS_Entry_No"].ToString());
                str1 = "Update Trans_Stockist_Sales_Entry_Head set Updt=getdate()where Sf_Code = '" + ddlFieldForce.SelectedValue + "' and Stockist_Code = '" + ddlstk.SelectedValue + "'  and Trans_Month = '" + ddlFMonth.SelectedValue + "' and Trans_Year = '" + ddlFYear.SelectedValue + "' and Division_Code = '" + div_code + "' and Act_Status= 0 ";
                dsComData = db_ER.Exec_DataSet(str1);
                updstus = true;
        }
        else
        {
            str1 = "Insert into Trans_Stockist_Sales_Entry_Head (Sess_Id,Sess_Name,Sf_Code,Stockist_Code,Trans_Month,Trans_Year,Division_Code,Act_Status,Crdt,Com_Release_Flag) values ('" + psf + "','" + phsf_name + "','" + ddlFieldForce.SelectedValue + "','" + ddlstk.SelectedValue + "','" + ddlFMonth.SelectedValue + "','" + ddlFYear.SelectedValue + "','" + div_code + "',0,getdate(),1) ";
            dsComData = db_ER.Exec_DataSet(str1);

            str1 = "Select * From Trans_Stockist_Sales_Entry_Head H where Sf_Code = '" + ddlFieldForce.SelectedValue + "' and Stockist_Code = '" + ddlstk.SelectedValue + "'  and Trans_Month = '" + ddlFMonth.SelectedValue + "' and Trans_Year = '" + ddlFYear.SelectedValue + "' and Division_Code = '" + div_code + "' and Act_Status= 0 ";
            dsComData = db_ER.Exec_DataSet(str1);
            if (dsComData.Tables[0].Rows.Count > 0)
            {
                headersln = Convert.ToDecimal(dsComData.Tables[0].Rows[0]["SS_Entry_No"].ToString());
            }
        }

        string sln = string.Empty;
        decimal phUpcode = 0;
        string pcde = string.Empty;
        string pnm = string.Empty;
        string punit = string.Empty;
        string punitprice = string.Empty;


        DataTable tbl = new DataTable();
        tbl.Columns.Add(new DataColumn("SS_Entry_No", typeof(decimal)));
        tbl.Columns.Add(new DataColumn("Ord_Slno", typeof(Int32)));
        tbl.Columns.Add(new DataColumn("Product_Code", typeof(string)));
        tbl.Columns.Add(new DataColumn("Product_Name", typeof(string)));
        tbl.Columns.Add(new DataColumn("Product_Unit", typeof(string)));
        tbl.Columns.Add(new DataColumn("Unit_Price", typeof(string)));
        tbl.Columns.Add(new DataColumn("Opn_Sal", typeof(string)));
        tbl.Columns.Add(new DataColumn("Opn_Free", typeof(string)));
        tbl.Columns.Add(new DataColumn("Rec_Sal", typeof(string)));
        tbl.Columns.Add(new DataColumn("Rec_Free", typeof(string)));
        tbl.Columns.Add(new DataColumn("Stock_Sal", typeof(string)));
        tbl.Columns.Add(new DataColumn("Stock_Free", typeof(string)));
        tbl.Columns.Add(new DataColumn("Sal_Qty", typeof(string)));
        tbl.Columns.Add(new DataColumn("Free_Qty", typeof(string)));
        tbl.Columns.Add(new DataColumn("Sal_Value", typeof(string)));
        tbl.Columns.Add(new DataColumn("Free_Value", typeof(string)));
        tbl.Columns.Add(new DataColumn("Bal_Stock_Sal", typeof(string)));
        tbl.Columns.Add(new DataColumn("Bal_Stock_Free", typeof(string)));
        tbl.Columns.Add(new DataColumn("Stock_Transit_Sal", typeof(string)));
        tbl.Columns.Add(new DataColumn("Stock_Transit_Free", typeof(string)));
        tbl.Columns.Add(new DataColumn("Clo_Stock_Sal", typeof(string)));
        tbl.Columns.Add(new DataColumn("Clo_Stock_Free", typeof(string)));
        tbl.Columns.Add(new DataColumn("Clo_Stock_Sal_Val", typeof(string)));
        tbl.Columns.Add(new DataColumn("Clo_Stock_Free_Val", typeof(string)));
        tbl.Columns.Add(new DataColumn("Det_Short_Dt_Stock", typeof(string)));
        tbl.Columns.Add(new DataColumn("Divison_Code", typeof(string)));
        tbl.Columns.Add(new DataColumn("Act_Status", typeof(string)));

        int gcnt1 = 0;
        //grdvwrnt = grdvwrnt - 1;
        foreach (GridViewRow gridRow in grdSSEntry.Rows)
        {
            if (gcnt1 < Convert.ToInt32(hprolen.Value))
            {
                Label lblSNo = (Label)gridRow.Cells[0].FindControl("lblSNo");
                sln = lblSNo.Text;

                Label lblpcde = (Label)gridRow.Cells[1].FindControl("lblpcde");
                pcde = lblpcde.Text;

                Label hUpcode = (Label)gridRow.Cells[1].FindControl("hUpcode");
                phUpcode = Convert.ToDecimal(hUpcode.Text.ToString());

                

                Label lblpname = (Label)gridRow.Cells[1].FindControl("lblpname");
                pnm = lblpname.Text;

                Label lblpunit = (Label)gridRow.Cells[1].FindControl("lblpunit");
                punit = lblpunit.Text;

                if (punit.ToString() == "") { punit = "0"; }

                Label lblprice = (Label)gridRow.Cells[4].FindControl("lblprice");
                punitprice = lblprice.Text;

                TextBox opn_sal = (TextBox)gridRow.Cells[5].FindControl("opnsal");
                TextBox opn_free = (TextBox)gridRow.Cells[6].FindControl("opnfree");
                TextBox rec_sal = (TextBox)gridRow.Cells[7].FindControl("recsal");
                TextBox rec_free = (TextBox)gridRow.Cells[8].FindControl("recfree");
                Label stock_sal = (Label)gridRow.Cells[9].FindControl("stocksal");
                Label stock_free = (Label)gridRow.Cells[10].FindControl("stockfree");
                TextBox sal_qty = (TextBox)gridRow.Cells[11].FindControl("salqty");
                TextBox free_qty = (TextBox)gridRow.Cells[12].FindControl("freeqty");
                Label sal_value = (Label)gridRow.Cells[13].FindControl("salvalue");
                Label free_value = (Label)gridRow.Cells[14].FindControl("freevalue");
                Label bal_stock_sal = (Label)gridRow.Cells[15].FindControl("balstocksal");
                Label bal_stock_free = (Label)gridRow.Cells[16].FindControl("balstockfree");
                TextBox stock_transit_sal = (TextBox)gridRow.Cells[17].FindControl("stocktransitsal");
                TextBox stock_transit_free = (TextBox)gridRow.Cells[18].FindControl("stocktransitfree");
                Label clo_stock_sal = (Label)gridRow.Cells[19].FindControl("clostocksal");
                Label clo_stock_free = (Label)gridRow.Cells[20].FindControl("clostockfree");
                Label clo_stock_sal_val = (Label)gridRow.Cells[21].FindControl("clostocksalval");
                Label clo_stock_free_val = (Label)gridRow.Cells[22].FindControl("clostockfreeval");
                TextBox det_short_dt_stock = (TextBox)gridRow.Cells[23].FindControl("detshortdtstock");

                string opn_sal_val = opn_sal.Text.ToString();
                string opn_free_val = opn_free.Text.ToString();
                string rec_sal_val = rec_sal.Text.ToString();
                string rec_free_val = rec_free.Text.ToString();
                //string stock_sal_val = stock_sal.Text.ToString();
                decimal stock_sal_val;
                //string stock_free_val = stock_free.Text.ToString();
                decimal stock_free_val;
                string sal_qty_val = sal_qty.Text.ToString();
                string free_qty_val = free_qty.Text.ToString();
                //string sal_value_val = sal_value.Text.ToString();
                decimal sal_value_val = 0;
                //string free_value_val = free_value.Text.ToString();
                decimal free_value_val = 0;
                //string bal_stock_sal_val = bal_stock_sal.Text.ToString();
                decimal bal_stock_sal_val = 0;
                //string bal_stock_free_val = bal_stock_free.Text.ToString();
                decimal bal_stock_free_val = 0;
                string stock_transit_sal_val = stock_transit_sal.Text.ToString();
                string stock_transit_free_val = stock_transit_free.Text.ToString();
                //string clo_stock_sal_val_1 = clo_stock_sal.Text.ToString();
                decimal clo_stock_sal_val_1 = 0;
                //string clo_stock_free_val_1 = clo_stock_free.Text.ToString();
                decimal clo_stock_free_val_1 = 0;
                //string clo_stock_sal_val_val = clo_stock_sal_val.Text.ToString();
                decimal clo_stock_sal_val_val = 0;
                //string clo_stock_free_val_val = clo_stock_free_val.Text.ToString();
                decimal clo_stock_free_val_val = 0;
                string det_short_dt_stock_val = det_short_dt_stock.Text.ToString();

                
                if (punitprice == "") { punitprice = "0"; }
                if (opn_sal_val == "") { opn_sal_val = "0"; }
                if (opn_free_val == "") { opn_free_val = "0"; }
                if (rec_sal_val == "") { rec_sal_val = "0"; }
                if (rec_free_val == "") { rec_free_val = "0"; }

                //stock_sal_val = Convert.ToDecimal((Convert.ToDecimal(opn_sal_val) + Convert.ToDecimal(rec_sal_val)) * Convert.ToDecimal(punitprice));
                stock_sal_val = Convert.ToDecimal((Convert.ToDecimal(opn_sal_val) + Convert.ToDecimal(rec_sal_val)));
                if (stock_sal_val.ToString() == "") { stock_sal_val = 0; }

                stock_free_val = Convert.ToDecimal((Convert.ToDecimal(opn_free_val) + Convert.ToDecimal(rec_free_val)));
                if (stock_free_val.ToString() == "") { stock_free_val = 0; }

                
                if (sal_qty_val == "") { sal_qty_val = "0"; }
                sal_value_val = Convert.ToDecimal((Convert.ToDecimal(sal_qty_val) * Convert.ToDecimal(punitprice)));
                if (sal_value_val.ToString() == "") { sal_value_val = 0; }

                if (free_qty_val == "") { free_qty_val = "0"; }
                free_value_val = Convert.ToDecimal((Convert.ToDecimal(free_qty_val) * Convert.ToDecimal(punitprice)));
                if (free_value_val.ToString() == "") { free_value_val = 0; }

                bal_stock_sal_val = Convert.ToDecimal((Convert.ToDecimal(stock_sal_val) - Convert.ToDecimal(sal_qty_val)));
                if (bal_stock_sal_val.ToString() == "") { bal_stock_sal_val = 0; }

                bal_stock_free_val = Convert.ToDecimal((Convert.ToDecimal(stock_free_val) - Convert.ToDecimal(free_qty_val)));
                if (bal_stock_free_val.ToString() == "") { bal_stock_free_val = 0; }

                if (stock_transit_sal_val == "") { stock_transit_sal_val = "0"; }
                if (stock_transit_free_val == "") { stock_transit_free_val = "0"; }


                clo_stock_sal_val_1 = Convert.ToDecimal((Convert.ToDecimal(bal_stock_sal_val) + Convert.ToDecimal(stock_transit_sal_val)));
                if (clo_stock_sal_val_1.ToString() == "") { clo_stock_sal_val_1 = 0; }

                clo_stock_free_val_1 = Convert.ToDecimal((Convert.ToDecimal(bal_stock_free_val) + Convert.ToDecimal(stock_transit_free_val)));
                if (clo_stock_free_val_1.ToString() == "") { clo_stock_free_val_1 = 0; }


                clo_stock_sal_val_val = Convert.ToDecimal((Convert.ToDecimal(clo_stock_sal_val_1) * Convert.ToDecimal(punitprice)));
                if (clo_stock_sal_val_val.ToString() == "") { clo_stock_sal_val_val = 0; }

                clo_stock_free_val_val = Convert.ToDecimal((Convert.ToDecimal(clo_stock_free_val_1) * Convert.ToDecimal(punitprice)));
                if (clo_stock_free_val_val.ToString() == "") { clo_stock_free_val_val = 0; }
                //if (det_short_dt_stock_val == "") { det_short_dt_stock_val = "0"; }

                if (phUpcode > 0)
                {
                    
                    str1 = "Update Trans_Stockist_Sales_Entry_Detail set Ord_Slno='" + sln + "',Product_Code='" + pcde + "'" +
                        ",Product_Name='" + pnm + "',Product_Unit='" + punit + "',Unit_Price='" + punitprice + "',Opn_Sal='" + opn_sal_val + "',Opn_Free='" + opn_free_val + "',Rec_Sal='" + rec_sal_val + "',Rec_Free='" + rec_free_val + "',Stock_Sal='" + stock_sal_val + "',Stock_Free='" + stock_free_val + "',Sal_Qty='" + sal_qty_val + "' ,Free_Qty='" + free_qty_val + "',Sal_Value='" + sal_value_val + "',Free_Value='" + free_value_val + "',Bal_Stock_Sal='" + bal_stock_sal_val + "',Bal_Stock_Free='" + bal_stock_free_val + "',Stock_Transit_Sal='" + stock_transit_sal_val + "',Stock_Transit_Free='" + stock_transit_free_val + "',Clo_Stock_Sal='" + clo_stock_sal_val_1 + "',Clo_Stock_Free='" + clo_stock_free_val_1 + "',Clo_Stock_Sal_Val='" + clo_stock_sal_val_val + "',Clo_Stock_Free_Val='" + clo_stock_free_val_val + "',Det_Short_Dt_Stock='" + det_short_dt_stock_val + "' where SS_Entry_No='" + headersln + "' and Product_Code='" + pcde + "' ";
                    dsComData = db_ER.Exec_DataSet(str1);

                }
                else
                {
                    DataRow dr1 = tbl.NewRow();
                    tbl.Rows.Add(dr1);
                    dr1["SS_Entry_No"] = headersln;
                    dr1["Ord_Slno"] = sln;
                    dr1["Product_Code"] = pcde;
                    dr1["Product_Name"] = pnm;
                    dr1["Product_Unit"] = punit;
                    dr1["Unit_Price"] = punitprice;
                    dr1["Opn_Sal"] = opn_sal_val.ToString();
                    dr1["Opn_Free"] = opn_free_val.ToString();
                    dr1["Rec_Sal"] = rec_sal_val.ToString();
                    dr1["Rec_Free"] = rec_free_val.ToString();
                    dr1["Stock_Sal"] = stock_sal_val.ToString();
                    dr1["Stock_Free"] = stock_free_val.ToString();
                    dr1["Sal_Qty"] = sal_qty_val.ToString();
                    dr1["Free_Qty"] = free_qty_val.ToString();
                    dr1["Sal_Value"] = sal_value_val.ToString();
                    dr1["Free_Value"] = free_value_val.ToString();
                    dr1["Bal_Stock_Sal"] = bal_stock_sal_val.ToString();
                    dr1["Bal_Stock_Free"] = bal_stock_free_val.ToString();
                    dr1["Stock_Transit_Sal"] = stock_transit_sal_val.ToString();
                    dr1["Stock_Transit_Free"] = stock_transit_free_val.ToString();
                    dr1["Clo_Stock_Sal"] = clo_stock_sal_val_1.ToString();
                    dr1["Clo_Stock_Free"] = clo_stock_free_val_1.ToString();
                    dr1["Clo_Stock_Sal_Val"] = clo_stock_sal_val_val.ToString();
                    dr1["Clo_Stock_Free_Val"] = clo_stock_free_val_val.ToString();
                    dr1["Det_Short_Dt_Stock"] = det_short_dt_stock_val.ToString();
                    dr1["Divison_Code"] = div_code.ToString();
                    dr1["Act_Status"] = 0;
                }
            }
            gcnt1 = gcnt1 + 1;
        }
            try
            {
                if (tbl.Rows.Count > 0)
                {
                    SqlBulkCopy objbulk = new SqlBulkCopy(conn);
                    objbulk.DestinationTableName = "Trans_Stockist_Sales_Entry_Detail";
                    objbulk.ColumnMappings.Add("SS_Entry_No", "SS_Entry_No");
                    objbulk.ColumnMappings.Add("Ord_Slno", "Ord_Slno");
                    objbulk.ColumnMappings.Add("Product_Code", "Product_Code");
                    objbulk.ColumnMappings.Add("Product_Name", "Product_Name");
                    objbulk.ColumnMappings.Add("Product_Unit", "Product_Unit");
                    objbulk.ColumnMappings.Add("Unit_Price", "Unit_Price");
                    objbulk.ColumnMappings.Add("Opn_Sal", "Opn_Sal");
                    objbulk.ColumnMappings.Add("Opn_Free", "Opn_Free");
                    objbulk.ColumnMappings.Add("Rec_Sal", "Rec_Sal");
                    objbulk.ColumnMappings.Add("Rec_Free", "Rec_Free");
                    objbulk.ColumnMappings.Add("Stock_Sal", "Stock_Sal");
                    objbulk.ColumnMappings.Add("Stock_Free", "Stock_Free");
                    objbulk.ColumnMappings.Add("Sal_Qty", "Sal_Qty");
                    objbulk.ColumnMappings.Add("Free_Qty", "Free_Qty");
                    objbulk.ColumnMappings.Add("Sal_Value", "Sal_Value");
                    objbulk.ColumnMappings.Add("Free_Value", "Free_Value");
                    objbulk.ColumnMappings.Add("Bal_Stock_Sal", "Bal_Stock_Sal");
                    objbulk.ColumnMappings.Add("Bal_Stock_Free", "Bal_Stock_Free");
                    objbulk.ColumnMappings.Add("Stock_Transit_Sal", "Stock_Transit_Sal");
                    objbulk.ColumnMappings.Add("Stock_Transit_Free", "Stock_Transit_Free");
                    objbulk.ColumnMappings.Add("Clo_Stock_Sal", "Clo_Stock_Sal");
                    objbulk.ColumnMappings.Add("Clo_Stock_Free", "Clo_Stock_Free");
                    objbulk.ColumnMappings.Add("Clo_Stock_Sal_Val", "Clo_Stock_Sal_Val");
                    objbulk.ColumnMappings.Add("Clo_Stock_Free_Val", "Clo_Stock_Free_Val");
                    objbulk.ColumnMappings.Add("Det_Short_Dt_Stock", "Det_Short_Dt_Stock");
                    objbulk.ColumnMappings.Add("Divison_Code", "Divison_Code");
                    objbulk.ColumnMappings.Add("Act_Status", "Act_Status");
                    if (conn.State == ConnectionState.Closed) conn.Open();
                    objbulk.WriteToServer(tbl);
                    conn.Close();
                }
                //menu1.Status = "Setup for Screen Access have been updated successfully";
                if (updstus == true)
                {
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Stockistwise Sale Entry has been Updated');window.location.href='SS_Entry_Stockistwise.aspx'</script>");
                }
                else
                {
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Stockistwise Sale Entry has been saved successfully');window.location.href='SS_Entry_Stockistwise.aspx'</script>");
                }
            }
            catch (Exception ex)
            {
            }
       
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

        btnSubmit.Visible = false;
        btnClear.Visible = false;
        grdSSEntry.Visible = false;

        lblsel.Text = "";
        divsav.Visible = true;
        int mon = DateTime.Now.Month;
        int yr = DateTime.Now.Year;
        if ((mon == Convert.ToInt32(ddlFMonth.SelectedValue) && yr == Convert.ToInt32(ddlFYear.SelectedValue)) || (mon == Convert.ToInt32(ddlFMonth.SelectedValue) && yr > Convert.ToInt32(ddlFYear.SelectedValue)) || (mon > Convert.ToInt32(ddlFMonth.SelectedValue) && yr == Convert.ToInt32(ddlFYear.SelectedValue)) || (mon < Convert.ToInt32(ddlFMonth.SelectedValue) && yr > Convert.ToInt32(ddlFYear.SelectedValue)) || (mon > Convert.ToInt32(ddlFMonth.SelectedValue) && yr > Convert.ToInt32(ddlFYear.SelectedValue)))
        { 
            if (ddlFieldForce.SelectedValue=="" || ddlstk.SelectedValue == "" || ddlstk.SelectedValue == "0" || ddlFMonth.SelectedValue == "" || ddlFYear.SelectedValue == "")
            {
                if (ddlFieldForce.SelectedValue == "") { lbldsp.Text = "Select the Fieldforce Name"; }
                if (ddlstk.SelectedValue == "" || ddlstk.SelectedValue == "0") { lbldsp.Text = "Select the Stockist Name"; }
                if (ddlFMonth.SelectedValue == "") { lbldsp.Text = "Select the Month"; }
                if (ddlFYear.SelectedValue == "") { lbldsp.Text = "Select the Year"; }
            } 
            else {

                str1 = "Select Com_Release_Flag From Trans_Stockist_Sales_Entry_Head where Sf_Code='" + ddlFieldForce.SelectedValue + "' and Stockist_Code='" + ddlstk.SelectedValue + "' and Trans_Month='"+ ddlFMonth.SelectedValue + "' and Trans_Year='" + ddlFYear.SelectedValue + "' and Com_Release_Flag=1  ";
                dsStockist = db_ER.Exec_DataSet(str1);

                if (dsStockist.Tables[0].Rows.Count > 0)
                {
                    if (dsStockist.Tables[0].Rows[0]["Com_Release_Flag"].ToString() == "1")
                    {
                        lblsel.Text = " Selected Month/Year - " + ddlFMonth.SelectedItem.Text + " ' " + ddlFYear.SelectedItem.Text;
                        lbldsp.Text = "Stockist Sale Submitted. Contact Admin for modification.";
                    }
                } else
                { 
                    lblsel.Text = " Selected Month/Year - " + ddlFMonth.SelectedItem.Text +" ' "+ddlFYear.SelectedItem.Text;
                    lbldsp.Text = "";
                    FillProduct();
                }
            }
        }
        else
        {
            lbldsp.Text = "Future Month Not Possible";
            grdSSEntry.DataSource = null;
            grdSSEntry.DataBind();
            divsav.Visible = false;
        }
    }
    
    protected void ddlFieldForce_SelectedIndexChanged(object sender, EventArgs e)
    {
        grdSSEntry.DataSource = null;
        grdSSEntry.DataBind();
        ddlstk.DataSource = null;
        ddlstk.DataBind();
        btnSubmit.Visible = false;
        btnClear.Visible = false;
        Stockist();
    }
}