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
using DBase_EReport;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Globalization;

public partial class MasterFiles_ActivityReports_rptDDProductBrand_Detail : System.Web.UI.Page
{
    #region Declaration
    string state_code = string.Empty;
    string sub_code = string.Empty;
    Product prd = new Product();
    DataSet dsProduct = new DataSet();
    DataSet dsPrd = new DataSet();
    DataSet dsSF = new DataSet();
    DataSet dsSub = new DataSet();
    DataSet dsState = new DataSet();
    DataSet dsDoctor = null;
    DataSet dssf = null;
    DataTable dtrowClr = new System.Data.DataTable();
    string div_code = string.Empty;
    string sf_code = string.Empty;
    string sfname = string.Empty;
    string FMonth = string.Empty;
    string FYear = string.Empty;
    string FDate2 = string.Empty;
    string FDate = string.Empty;
    string TDate = string.Empty;
    string mode = string.Empty;
    #endregion

    #region Page_Events
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        sf_code = Request.QueryString["Sf_Code"].ToString();
        sfname = Request.QueryString["Sf_Name"].ToString();
        FMonth = Request.QueryString["Frm_Month"].ToString();
        FYear = Request.QueryString["Frm_year"].ToString();
        mode = Request.QueryString["mode"].ToString();

        SalesForce sf = new SalesForce();
        string strFrmMonth = sf.getMonthName(FMonth.Trim());

        if (mode == "1")
        {
            lblHead.Text = "Listed_Doctorwise_Product_Analysis_for_" + strFrmMonth + " " + FYear;
        }
        else
        {
            lblHead.Text = "Listed_Doctorwise_Brandwise_Analysis_for_" + strFrmMonth + " " + FYear;
        }

        lblSfName.Text = "FieldForce Name: " + sfname;

        UnListedDR LstDR = new UnListedDR();
        dsState = LstDR.getState(sf_code);
        if (dsState.Tables[0].Rows.Count > 0)
        {
            state_code = dsState.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
        }

        SubDivision sb = new SubDivision();
        dsSub = sb.getSub_sf(sf_code);
        if (dsSub.Tables[0].Rows.Count > 0)
        {
            sub_code = dsSub.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
        }
        DCR sfDcr = new DCR();
        if (sf_code == "admin")
        {
            if (mode == "1")
            {
                dsProduct = sfDcr.getAppProdAdmin(div_code);
            }
            else
            {
                dsProduct = sfDcr.getAppBrandAdmin(div_code);
            }
        }
        else
        {
            if (mode == "1")
            {
                dsProduct = sfDcr.getAppProd(sf_code);
            }
            else
            {
                dsProduct = sfDcr.getAppBrand(sf_code);
            }
        }

        FDate = FMonth + "/01/" + FYear;
        TDate = FMonth + "/" + DateTime.DaysInMonth(Convert.ToInt32(FYear), Convert.ToInt32(FMonth)).ToString() + "/" + FYear;

        if (mode == "1")
        {
            dsPrd = prd.sp_get_DD_Prod_Time(sf_code, div_code, FDate, TDate);
            FillListedDrPrd();
        }
        else
        {
            dsPrd = prd.sp_get_DD_Brnd_Time(sf_code, div_code, FDate, TDate);
            FillListedDrBrd();
        }
    }
    #endregion

    #region FillListedDrPrd
    private void FillListedDrPrd()
    {
        Product sf = new Product();
        ListedDR LstDR = new ListedDR();

        dsSF = LstDR.Get_DD_ListedDr(sf_code, div_code, FDate, TDate);

        if (dsSF.Tables[0].Rows.Count > 0)
        {
            rowRepeaterDD.DataSource = dsSF;
            rowRepeaterDD.DataBind();

            foreach (RepeaterItem itemH in rowRepeaterDD.Items)
            {
                Repeater columnRepeater = itemH.FindControl("columnRepeater") as Repeater;
                Label lblDrCode = itemH.FindControl("lblDrCode") as Label;
                Label lblActivity_Date = itemH.FindControl("lblActivity_Date") as Label;
                Label lblTotal = itemH.FindControl("lblTotal") as Label;
                int tTot_Value_Val = 0;
                string totVal = string.Empty;
                int totalSeconds1 = 0;

                foreach (RepeaterItem item in columnRepeater.Items)
                {
                    int counter = 0;
                    counter = columnRepeater.Items.Count;

                    string Prod_Detail_Sl_No = ((Label)item.FindControl("lblProd_Detail_Sl_No")).Text;
                    Label lblVal = (Label)item.FindControl("lblTime");

                    totVal = "0";
                    if (dsPrd.Tables[0].Rows.Count > 0)
                    {
                        var rsTime = from row in dsPrd.Tables[0].AsEnumerable()
                                     where row.Field<decimal>("MSL_code") == Convert.ToDecimal(lblDrCode.Text)
                                       && row.Field<string>("Product_code") == Prod_Detail_Sl_No
                                       && row.Field<string>("Activity_Date") == lblActivity_Date.Text
                                     select new
                                     {
                                         time = row.Field<Int32>("time")
                                     };

                        if (rsTime.Any())
                        {
                            int totalSeconds = Convert.ToInt32(rsTime.Sum(i => i.time));
                            int seconds = totalSeconds % 60;
                            int minutes = totalSeconds / 60;
                            string time = minutes + "." + seconds;

                            lblVal.Text = time;
                            totalSeconds1 = Convert.ToInt32(rsTime.Sum(i => i.time));
                            totVal = totalSeconds1.ToString();
                        }
                        else
                        {
                            lblVal.Text = "0.00";
                            totVal = "0";
                        }
                    }
                    else
                    {
                        lblVal.Text = "0.00";
                        totVal = "0";
                    }
                    tTot_Value_Val += Convert.ToInt32(totVal);
                }
                TimeSpan timeTot = TimeSpan.FromSeconds(tTot_Value_Val);
                string str = timeTot.ToString(@"hh\:mm\:ss");
                lblTotal.Text = str;
            }

            foreach (RepeaterItem itemH in rowRepeaterDD.Items)
            {
                Repeater columnRepeater1 = rowRepeaterDD.Controls[rowRepeaterDD.Controls.Count - 1].Controls[0].FindControl("columnRepeater1") as Repeater;
                Repeater columnRepeater2 = rowRepeaterDD.Controls[rowRepeaterDD.Controls.Count - 1].Controls[0].FindControl("columnRepeater2") as Repeater;
                Repeater columnRepeater3 = rowRepeaterDD.Controls[rowRepeaterDD.Controls.Count - 1].Controls[0].FindControl("columnRepeater3") as Repeater;

                Label lblDrCode = itemH.FindControl("lblDrCode") as Label;
                Label lblCountTotal = rowRepeaterDD.Controls[rowRepeaterDD.Controls.Count - 1].Controls[0].FindControl("lblCountTotal") as Label;
                Label lblSumTotal = rowRepeaterDD.Controls[rowRepeaterDD.Controls.Count - 1].Controls[0].FindControl("lblSumTotal") as Label;
                Label lblAvgTotal = rowRepeaterDD.Controls[rowRepeaterDD.Controls.Count - 1].Controls[0].FindControl("lblAvgTotal") as Label;
                int tTot_Value_Val1 = 0;
                int tTot_Value_Val2 = 0;
                double tTot_Value_Val3 = 0;
                string totVal = string.Empty;
                int totalSeconds1 = 0;

                foreach (RepeaterItem item in columnRepeater1.Items)
                {
                    string Prod_Detail_Sl_No = ((Label)item.FindControl("lblProd_Detail_Sl_No")).Text;
                    Label lblVal = (Label)item.FindControl("lblCount");

                    if (dsPrd.Tables[0].Rows.Count > 0)
                    {
                        var rsTime = from row in dsPrd.Tables[0].AsEnumerable()
                                     where row.Field<string>("Product_code") == Prod_Detail_Sl_No
                                     select new
                                     {
                                         time = row.Field<Int32>("time")
                                     };

                        if (rsTime.Any())
                        {
                            int totalSeconds = rsTime.Count();
                            lblVal.Text = totalSeconds.ToString();
                        }
                        else
                        {
                            lblVal.Text = "0";
                        }
                    }
                    else
                    {
                        lblVal.Text = "0";
                    }
                    tTot_Value_Val1 += Convert.ToInt32(lblVal.Text);
                }
                lblCountTotal.Text = tTot_Value_Val1.ToString();

                foreach (RepeaterItem item in columnRepeater2.Items)
                {
                    string Prod_Detail_Sl_No = ((Label)item.FindControl("lblProd_Detail_Sl_No")).Text;
                    Label lblVal = (Label)item.FindControl("lblSum");

                    if (dsPrd.Tables[0].Rows.Count > 0)
                    {
                        var rsTime = from row in dsPrd.Tables[0].AsEnumerable()
                                     where row.Field<string>("Product_code") == Prod_Detail_Sl_No
                                     select new
                                     {
                                         time = row.Field<Int32>("time")
                                     };

                        if (rsTime.Any())
                        {
                            int totalSeconds = rsTime.Sum(i => i.time);
                            TimeSpan timeAll = TimeSpan.FromSeconds(totalSeconds);
                            string str1 = timeAll.ToString(@"hh\:mm\:ss");

                            lblVal.Text = str1;
                            totalSeconds1 = Convert.ToInt32(rsTime.Sum(i => i.time));
                        }
                        else
                        {
                            lblVal.Text = "00:00:00";
                            totalSeconds1 = 0;
                        }
                    }
                    else
                    {
                        lblVal.Text = "00:00:00";
                    }
                    tTot_Value_Val2 += totalSeconds1;
                }
                TimeSpan timeTot = TimeSpan.FromSeconds(tTot_Value_Val2);
                string str = timeTot.ToString(@"hh\:mm\:ss");
                lblSumTotal.Text = str;

                TimeSpan avg = new TimeSpan(0, 0, 0);
                foreach (RepeaterItem item in columnRepeater3.Items)
                {
                    Label lblCount = (Label)columnRepeater1.Items[item.ItemIndex].FindControl("lblCount");
                    Label lblSum = (Label)columnRepeater2.Items[item.ItemIndex].FindControl("lblSum");
                    Label lblVal = (Label)item.FindControl("lblAvg");

                    if (lblCount.Text != "0" && lblSum.Text != "0.00")
                    {
                        TimeSpan span;
                        TimeSpan.TryParseExact(lblSum.Text, @"hh\:mm\:ss", CultureInfo.InvariantCulture, out span);
                        avg = new TimeSpan(span.Ticks / Convert.ToInt32(lblCount.Text));
                        lblVal.Text = avg.ToString(@"hh\:mm\:ss");
                    }
                    else
                    {
                        lblVal.Text = "00:00:00";
                        avg = new TimeSpan(00, 00, 00);
                    }
                    if (string.IsNullOrEmpty(lblVal.Text))
                    {
                        lblVal.Text = "00:00:00";
                    }
                    string avgVal = lblVal.Text;
                    tTot_Value_Val3 += TimeSpan.Parse(avgVal).TotalSeconds;
                }
                TimeSpan timeTot3 = TimeSpan.FromSeconds(tTot_Value_Val3);
                string str3 = timeTot3.ToString(@"hh\:mm\:ss");
                lblAvgTotal.Text = str3;
            }
        }
        else
        {
            rowRepeaterDD.DataSource = dsSF;
            rowRepeaterDD.DataBind();
        }
    }
    #endregion

    #region FillListedDrBrd
    private void FillListedDrBrd()
    {
        Product sf = new Product();
        ListedDR LstDR = new ListedDR();

        int count = 0;
        string tTime = string.Empty;
        string avgTime = string.Empty;

        SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
        string div_code = HttpContext.Current.Session["div_code"].ToString();

        string FDate = FMonth + "/01/" + FYear;
        string TDate = FMonth + "/" + DateTime.DaysInMonth(Convert.ToInt32(FYear), Convert.ToInt32(FMonth)).ToString() + "/" + FYear;

        DataSet dsSalesforce = new DataSet();
        SqlCommand cmd = new SqlCommand("sp_get_DD_Brand_Consol_new", conn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@div_Code", SqlDbType.Int).Value = div_code;
        cmd.Parameters.Add("@sf_code", SqlDbType.VarChar).Value = "admin";
        cmd.Parameters.Add("@FTime", SqlDbType.VarChar).Value = FDate;
        cmd.Parameters.Add("@TTime", SqlDbType.VarChar).Value = TDate;
        SqlDataAdapter da = new SqlDataAdapter();
        da.SelectCommand = cmd;

        conn.Open();
        da.Fill(dsSalesforce);
        conn.Close();

        if (dsSalesforce.Tables[0].Rows.Count > 0)
        {
            DataRow[] dr = dsSalesforce.Tables[0].Select("[Sf_Code] = '" + sf_code.ToString() + "'");
            if (dr.Length > 0)
            {
                count = Convert.ToInt32(dr[0]["count"]);
                tTime = dr[0]["time"].ToString();

                TimeSpan avg = new TimeSpan(0, 0, 0);
                TimeSpan span;
                TimeSpan.TryParseExact(tTime, @"hh\:mm\:ss", CultureInfo.InvariantCulture, out span);
                if (count == 0) { avgTime = "00:00:00"; }
                else
                {
                    avg = new TimeSpan(span.Ticks / Convert.ToInt32(count));
                    avgTime = avg.ToString(@"hh\:mm\:ss");
                }
            }
            else
            {
                tTime = "00:00:00";
                avgTime = "00:00:00";
            }
        }
        else
        {
            tTime = "00:00:00";
            avgTime = "00:00:00";
        }


        dsSF = LstDR.Get_DD_ListedDr(sf_code, div_code, FDate, TDate);

        if (dsSF.Tables[0].Rows.Count > 0)
        {
            rowRepeaterDD.DataSource = dsSF;
            rowRepeaterDD.DataBind();

            foreach (RepeaterItem itemH in rowRepeaterDD.Items)
            {
                Repeater columnRepeater = itemH.FindControl("columnRepeater") as Repeater;
                Label lblDrCode = itemH.FindControl("lblDrCode") as Label;
                Label lblActivity_Date = itemH.FindControl("lblActivity_Date") as Label;
                Label lblTotal = itemH.FindControl("lblTotal") as Label;
                int tTot_Value_Val = 0;
                string totVal = string.Empty;
                int totalSeconds1 = 0;

                foreach (RepeaterItem item in columnRepeater.Items)
                {
                    int counter = 0;
                    counter = columnRepeater.Items.Count;

                    string Product_Brd_Code = ((Label)item.FindControl("lblProduct_Brd_Code")).Text;
                    Label lblVal = (Label)item.FindControl("lblTime");

                    totVal = string.Empty;
                    if (dsPrd.Tables[0].Rows.Count > 0)
                    {
                        var rsTime = from row in dsPrd.Tables[0].AsEnumerable()
                                     where row.Field<decimal>("MSL_code") == Convert.ToDecimal(lblDrCode.Text)
                                       && row.Field<string>("Product_code") == Product_Brd_Code
                                       && row.Field<string>("Activity_Date") == lblActivity_Date.Text
                                     select new
                                     {
                                         time = row.Field<Int32>("time")
                                     };

                        if (rsTime.Any())
                        {
                            int totalSeconds = Convert.ToInt32(rsTime.Sum(i => i.time));
                            TimeSpan timeBrand = TimeSpan.FromSeconds(totalSeconds);
                            //int seconds = totalSeconds % 60;
                            //int minutes = totalSeconds / 60;
                            //int hours = (totalSeconds / 60) / 60;
                            //string time = hours + ":" + minutes + ":" + seconds;

                            lblVal.Text = timeBrand.ToString(@"hh\:mm\:ss");
                            totalSeconds1 = Convert.ToInt32(rsTime.Sum(i => i.time));
                            totVal = totalSeconds1.ToString();
                        }
                        else
                        {
                            lblVal.Text = "00:00:00";
                            totVal = "0";
                        }
                    }
                    else
                    {
                        lblVal.Text = "00:00:00";
                        totVal = "0";
                    }
                    tTot_Value_Val += Convert.ToInt32(totVal);
                }
                TimeSpan timeTot = TimeSpan.FromSeconds(tTot_Value_Val);
                string str = timeTot.ToString(@"hh\:mm\:ss");
                lblTotal.Text = str;
            }

            foreach (RepeaterItem itemH in rowRepeaterDD.Items)
            {
                Repeater columnRepeater1 = rowRepeaterDD.Controls[rowRepeaterDD.Controls.Count - 1].Controls[0].FindControl("columnRepeater1") as Repeater;
                Repeater columnRepeater2 = rowRepeaterDD.Controls[rowRepeaterDD.Controls.Count - 1].Controls[0].FindControl("columnRepeater2") as Repeater;
                Repeater columnRepeater3 = rowRepeaterDD.Controls[rowRepeaterDD.Controls.Count - 1].Controls[0].FindControl("columnRepeater3") as Repeater;

                Label lblDrCode = itemH.FindControl("lblDrCode") as Label;
                Label lblCountTotal = rowRepeaterDD.Controls[rowRepeaterDD.Controls.Count - 1].Controls[0].FindControl("lblCountTotal") as Label;
                Label lblSumTotal = rowRepeaterDD.Controls[rowRepeaterDD.Controls.Count - 1].Controls[0].FindControl("lblSumTotal") as Label;
                Label lblAvgTotal = rowRepeaterDD.Controls[rowRepeaterDD.Controls.Count - 1].Controls[0].FindControl("lblAvgTotal") as Label;
                int tTot_Value_Val1 = 0;
                int tTot_Value_Val2 = 0;
                double tTot_Value_Val3 = 0;
                string totVal = string.Empty;
                int totalSeconds1 = 0;

                foreach (RepeaterItem item in columnRepeater1.Items)
                {
                    string Product_Brd_Code = ((Label)item.FindControl("lblProduct_Brd_Code")).Text;
                    Label lblVal = (Label)item.FindControl("lblCount");

                    if (dsPrd.Tables[0].Rows.Count > 0)
                    {
                        var rsTime = from row in dsPrd.Tables[0].AsEnumerable()
                                     where row.Field<string>("Product_code") == Product_Brd_Code
                                     select new
                                     {
                                         time = row.Field<Int32>("time")
                                     };

                        var rsTime1 = (from row in dsPrd.Tables[0].AsEnumerable()
                                       where row.Field<string>("Product_code") == Product_Brd_Code
                                       select new
                                       {
                                           time = row.Field<decimal>("MSL_code")
                                       }).Distinct();

                        if (rsTime1.Any())
                        {
                            int totalSeconds = rsTime1.Count();
                            lblVal.Text = totalSeconds.ToString();
                        }
                        else
                        {
                            lblVal.Text = "0";
                        }
                    }
                    else
                    {
                        lblVal.Text = "0";
                    }
                    tTot_Value_Val1 += Convert.ToInt32(lblVal.Text);
                }
                var rsTime2 = (from row in dsPrd.Tables[0].AsEnumerable()
                               select new
                               {
                                   time = row.Field<decimal>("MSL_code")
                               }).Distinct();
                int count1 = 0;
                if (rsTime2.Any())
                {
                    count1 = rsTime2.Count();
                }

                lblCountTotal.Text = count1.ToString();

                foreach (RepeaterItem item in columnRepeater2.Items)
                {
                    string Product_Brd_Code = ((Label)item.FindControl("lblProduct_Brd_Code")).Text;
                    Label lblVal = (Label)item.FindControl("lblSum");

                    if (dsPrd.Tables[0].Rows.Count > 0)
                    {
                        var rsTime = from row in dsPrd.Tables[0].AsEnumerable()
                                     where row.Field<string>("Product_code") == Product_Brd_Code
                                     select new
                                     {
                                         time = row.Field<Int32>("time")
                                     };

                        if (rsTime.Any())
                        {
                            int totalSeconds = rsTime.Sum(i => i.time);
                            TimeSpan timeAll = TimeSpan.FromSeconds(totalSeconds);
                            string str1 = timeAll.ToString(@"hh\:mm\:ss");

                            lblVal.Text = str1;
                            totalSeconds1 = Convert.ToInt32(rsTime.Sum(i => i.time));
                        }
                        else
                        {
                            lblVal.Text = "00:00:00";
                            totalSeconds1 = 0;
                        }
                    }
                    else
                    {
                        lblVal.Text = "00:00:00";
                    }
                    tTot_Value_Val2 += totalSeconds1;
                }

                TimeSpan timeTot = TimeSpan.FromSeconds(tTot_Value_Val2);
                string str = timeTot.ToString(@"hh\:mm\:ss");
                //lblSumTotal.Text = str;
                lblSumTotal.Text = str;//tTime;

                TimeSpan avg = new TimeSpan(0, 0, 0);
                foreach (RepeaterItem item in columnRepeater3.Items)
                {
                    Label lblCount = (Label)columnRepeater1.Items[item.ItemIndex].FindControl("lblCount");
                    Label lblSum = (Label)columnRepeater2.Items[item.ItemIndex].FindControl("lblSum");
                    Label lblVal = (Label)item.FindControl("lblAvg");

                    if (lblCount.Text != "0" && lblSum.Text != "0.00")
                    {
                        TimeSpan span;
                        TimeSpan.TryParseExact(lblSum.Text, @"hh\:mm\:ss", CultureInfo.InvariantCulture, out span);
                        avg = new TimeSpan(span.Ticks / Convert.ToInt32(lblCount.Text));
                        lblVal.Text = avg.ToString(@"hh\:mm\:ss");
                    }
                    else
                    {
                        lblVal.Text = "00:00:00";
                        avg = new TimeSpan(00, 00, 00);
                    }
                    if (string.IsNullOrEmpty(lblVal.Text))
                    {
                        lblVal.Text = "00:00:00";
                    }
                    string avgVal = lblVal.Text;
                    tTot_Value_Val3 += TimeSpan.Parse(avgVal).TotalSeconds;
                }
                TimeSpan timeTot3 = TimeSpan.FromSeconds(tTot_Value_Val3);
                string str3 = timeTot3.ToString(@"hh\:mm\:ss");
                lblAvgTotal.Text = str3;//avgTime;
            }
        }
        else
        {
            rowRepeaterDD.DataSource = dsSF;
            rowRepeaterDD.DataBind();
        }
    }
    #endregion

    #region rowRepeaterDD_ItemBound
    protected void rowRepeaterDD_ItemBound(object sender, RepeaterItemEventArgs e)
    {
        DataSet dsMonthVal = new DataSet();
        dsMonthVal.Tables.Add(new DataTable());
        dsMonthVal.Tables[0].Columns.Add("Time", typeof(System.String));

        if (e.Item.ItemType == ListItemType.Header)
        {
            Repeater headerRepeater1 = e.Item.FindControl("headerRepeater1") as Repeater;
            headerRepeater1.DataSource = dsProduct;
            headerRepeater1.DataBind();
        }
        else if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Repeater columnRepeater = e.Item.FindControl("columnRepeater") as Repeater;
            columnRepeater.DataSource = dsProduct;
            columnRepeater.DataBind();
        }
        else if (e.Item.ItemType == ListItemType.Footer)
        {
            Repeater columnRepeater1 = e.Item.FindControl("columnRepeater1") as Repeater;
            columnRepeater1.DataSource = dsProduct;
            columnRepeater1.DataBind();

            Repeater columnRepeater2 = e.Item.FindControl("columnRepeater2") as Repeater;
            columnRepeater2.DataSource = dsProduct;
            columnRepeater2.DataBind();

            Repeater columnRepeater3 = e.Item.FindControl("columnRepeater3") as Repeater;
            columnRepeater3.DataSource = dsProduct;
            columnRepeater3.DataBind();
        }
    }
    #endregion

    protected void btnPrint_Click(object sender, EventArgs e)
    {
        Session["ctrl"] = pnlContents;
        Control ctrl = (Control)Session["ctrl"];
        PrintWebControl(ctrl);
    }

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
        HttpContext.Current.Response.Write("<link rel=stylesheet type=text/css href=https://maxcdn.bootstrapcdn.com/bootstrap/4.0.0-beta.3/css/bootstrap.min.css>");
        HttpContext.Current.Response.Write("<link rel=stylesheet type=text/css href=https://cdn.datatables.net/1.10.16/css/jquery.dataTables.css />");
        HttpContext.Current.Response.Write("<link rel=stylesheet type=text/css href=https://cdn.datatables.net/buttons/1.5.1/css/buttons.dataTables.css />");
        HttpContext.Current.Response.Write("<link rel=stylesheet type=text/css href=https://cdn.datatables.net/responsive/2.2.1/css/responsive.dataTables.css />");
        HttpContext.Current.Response.Write(strHTML);
        HttpContext.Current.Response.Write("<script>window.print();</script>");
        HttpContext.Current.Response.End();
    }

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        string attachment = "attachment; filename=" + lblHead.Text.Replace(" ", "_") + ".xls";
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
}