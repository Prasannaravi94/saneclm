using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Data.OleDb;
using System.Data.Sql;
using System.Data.SqlClient;
using System.IO;
using System.Configuration;
using System.Data.Common;
using System.Collections;
using System.Text;
using System.Globalization;
using DBase_EReport;


public partial class MasterFiles_Reports_StockandSalesStatementView : System.Web.UI.Page
{
    string dspstr = string.Empty;
    string div_code = string.Empty;
    DataSet dsSalesForce = new DataSet();
    bool errupl = true;
    string sfall = string.Empty;
    string pfld = string.Empty;
    int grdvwrnt = 0;

    public string pfldnm = string.Empty;
    public string pempid = string.Empty;
    public string pmon = string.Empty;
    public string pmonstr = string.Empty;
    public string pyr = string.Empty;
    public string pstk = string.Empty;
    public string pstknm = string.Empty;
    DB_EReporting db_ER = new DB_EReporting();

    SqlCommand cmd1;
    string str1 = "";

    SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
    DataSet ds;
    DataTable Dt;
    protected void Page_Load(object sender, EventArgs e)
    {
        sfall = Session["sf_code"].ToString();
        div_code = Session["div_code"].ToString();
        pfld = Request.QueryString["fld"];
        pmon = Request.QueryString["mon"];
        pyr = Request.QueryString["yr"];
        pstk = Request.QueryString["stk"];

        DateTimeFormatInfo mfi = new DateTimeFormatInfo();
        pmonstr = mfi.GetMonthName(Convert.ToInt32(pmon)).ToString();
        //pmonstr = pmonstr.Substring(0, 3);

        if (!Page.IsPostBack)
        {
            str1 = "Select Sf_Name,Sf_HQ,sf_emp_id,(Select Stockist_Name From Mas_Stockist where cast(Stockist_Code as varchar)='" + pstk + "')Stockist_Name From Mas_Salesforce where Sf_Code='" + pfld + "'  ";
            DataSet ds1 = db_ER.Exec_DataSet(str1);
            if (ds1.Tables[0].Rows.Count > 0)
            {
                pfldnm = ds1.Tables[0].Rows[0]["Sf_Name"].ToString() + " - " + ds1.Tables[0].Rows[0]["Sf_HQ"].ToString();
                pempid = ds1.Tables[0].Rows[0]["sf_emp_id"].ToString();
                pstknm = ds1.Tables[0].Rows[0]["Stockist_Name"].ToString();
            }
            if (pstk == "All") { pstknm = "All"; }
            //and Sf_Code = '" + pfld + "'
            string str2 = "";
            if (pstk.ToString()!="" && pstk.ToString() != "All" && pstk.ToString() != "0")
            {
                str2 = " and H.Stockist_Code = '" + pstk + "'";
            }
                //and Stockist_Code = '" + pstk + "'
            //pyr = "2016";
            string div = div_code + ",";
           
            str1 = "Select P.Product_Detail_Code,P.Product_Detail_Name,P.Product_Sale_Unit, Replace(sum(Opn_Sal), '.00', '')Opn_Sal,Replace(sum(Opn_Free), '.00', '')Opn_Free,Replace(sum(Rec_Sal), '.00', '')Rec_Sal,Replace(sum(Rec_Free), '.00', '')Rec_Free,Replace(sum(Stock_Sal), '.00', '')Stock_Sal,Replace(sum(Stock_Free), '.00', '')Stock_Free,Replace(sum(Sal_Qty), '.00', '')Sal_Qty,Replace(sum(Free_Qty), '.00', '')Free_Qty,Replace(sum(Sal_Value), '.00', '')Sal_Value,Replace(sum(Free_Value), '.00', '')Free_Value,Replace(sum(Bal_Stock_Sal), '.00', '')Bal_Stock_Sal,Replace(sum(Bal_Stock_Free), '.00', '')Bal_Stock_Free,Replace(sum(Stock_Transit_Sal), '.00', '')Stock_Transit_Sal,Replace(sum(Stock_Transit_Free), '.00', '')Stock_Transit_Free,Replace(sum(Clo_Stock_Sal), '.00', '')Clo_Stock_Sal,Replace(sum(Clo_Stock_Free), '.00', '')Clo_Stock_Free,Replace(sum(Clo_Stock_Sal_Val), '.00', '')Clo_Stock_Sal_Val,Replace(sum(Clo_Stock_Free_Val), '.00', '')Clo_Stock_Free_Val,Det_Short_Dt_Stock=stuff((Select ',' + IsNull(Det_Short_Dt_Stock,'') From Trans_Stockist_Sales_Entry_Head HH join Trans_Stockist_Sales_Entry_Detail DD on HH.SS_Entry_No = DD.SS_Entry_No and HH.Trans_Month = '" + pmon + "' and HH.Trans_Year = '" + pyr + "' and cast(HH.Stockist_Code as varchar) = '" + pstk + "' and DD.Product_Code = P.Product_Detail_Code FOR XML PATH ('')), 1, 1, ''),0 typ From Trans_Stockist_Sales_Entry_Head H join Trans_Stockist_Sales_Entry_Detail D on H.SS_Entry_No = D.SS_Entry_No and Trans_Month = '" + pmon + "' and Trans_Year = '" + pyr + "' "+ str2 + " join fn_Sf_Det('" + div + "', '" + pfld + "') fn on H.Sf_Code=fn.Sf_Code  join Mas_Stockist  MS on H.Stockist_Code=MS.Stockist_Code and MS.Stockist_Active_Flag = 0 right outer join Mas_Product_Detail P on D.Product_Code = P.Product_Detail_Code where P.Division_Code = '" + div_code + "' and P.Product_Active_Flag = 0 group by Product_Detail_Code,Product_Detail_Name,Product_Sale_Unit" +
            " union " +
            "Select '' Product_Detail_Code,'' Product_Detail_Name,'' Product_Sale_Unit, Replace(sum(Opn_Sal), '.00', '')Opn_Sal,Replace(sum(Opn_Free), '.00', '')Opn_Free,Replace(sum(Rec_Sal), '.00', '')Rec_Sal,Replace(sum(Rec_Free), '.00', '')Rec_Free,Replace(sum(Stock_Sal), '.00', '')Stock_Sal,Replace(sum(Stock_Free), '.00', '')Stock_Free,Replace(sum(Sal_Qty), '.00', '')Sal_Qty,Replace(sum(Free_Qty), '.00', '')Free_Qty,Replace(sum(Sal_Value), '.00', '')Sal_Value,Replace(sum(Free_Value), '.00', '')Free_Value,Replace(sum(Bal_Stock_Sal), '.00', '')Bal_Stock_Sal,Replace(sum(Bal_Stock_Free), '.00', '')Bal_Stock_Free,Replace(sum(Stock_Transit_Sal), '.00', '')Stock_Transit_Sal,Replace(sum(Stock_Transit_Free), '.00', '')Stock_Transit_Free,Replace(sum(Clo_Stock_Sal), '.00', '')Clo_Stock_Sal,Replace(sum(Clo_Stock_Free), '.00', '')Clo_Stock_Free,Replace(sum(Clo_Stock_Sal_Val), '.00', '')Clo_Stock_Sal_Val,Replace(sum(Clo_Stock_Free_Val), '.00', '')Clo_Stock_Free_Val,'' Det_Short_Dt_Stock,1 typ From Trans_Stockist_Sales_Entry_Head H join Trans_Stockist_Sales_Entry_Detail D on H.SS_Entry_No = D.SS_Entry_No and Trans_Month = '" + pmon + "' and Trans_Year = '" + pyr + "' " + str2 + " join fn_Sf_Det('" + div + "', '" + pfld + "') fn on H.Sf_Code=fn.Sf_Code  join Mas_Stockist  MS on H.Stockist_Code=MS.Stockist_Code and MS.Stockist_Active_Flag = 0 " +
            "  order by typ,Product_Detail_Name";
            //Response.Write(str1);
            ds1 = db_ER.Exec_DataSet(str1);
            grdvw.DataSource = ds1;
            grdvw.DataBind();
            grdvwrnt = grdvw.Rows.Count;
            setbottomrow();
        }

    }
    protected void setbottomrow()
    {
        int gcnt1 = 0;
        grdvwrnt = grdvwrnt - 1;
        foreach (GridViewRow gridRow in grdvw.Rows)
        {   
            if (gcnt1 == grdvwrnt)
            {
                Label lblSNo = (Label)gridRow.Cells[0].FindControl("lblSNo");
                //lblSNo.BorderStyle = BorderStyle.None;
                //lblSNo.ReadOnly = true;    
                lblSNo.Text = "Grand Total";
                gridRow.Cells[0].ColumnSpan = 3;
                lblSNo.Width = 300;
                gridRow.Cells[0].VerticalAlign = VerticalAlign.Middle;
                gridRow.Cells[0].HorizontalAlign = HorizontalAlign.Center;
                gridRow.Cells[1].Visible = false;
                gridRow.Cells[2].Visible = false;
            }
            gcnt1 = gcnt1 + 1;
        }
    }

    protected void OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Attributes["style"] = "display:none";
        }
    }
    protected void grdvw_RowCreated(object sender, GridViewRowEventArgs e)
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
}
