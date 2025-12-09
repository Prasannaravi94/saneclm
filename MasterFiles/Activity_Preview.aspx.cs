using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using Bus_EReport;
using AjaxControlToolkit;
public partial class MasterFiles_Activity_Preview : System.Web.UI.Page
{
    string div_code = string.Empty;
    string Act_Id = string.Empty;
    string Act_Name = string.Empty;
    SqlDataAdapter da;
    DataSet ds;
    SqlCommand cmd;
    SqlConnection con;
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();

        Act_Id = Request.QueryString["Act_Id"];
        Act_Name = Request.QueryString["Act_Name"];
        if (!Page.IsPostBack)
        {
            FillActivityScreen();
            lblact.Text = Act_Name;
        }

    }
    private void FillActivityScreen()
    {
        try
        {
            AdminSetup adm = new AdminSetup();
            DataSet dsAct = new DataSet();
            dsAct = adm.getActivity_screen(div_code, Act_Id);
            if (dsAct.Tables[0].Rows.Count > 0)
            {
                grdActivity.DataSource = dsAct;
                grdActivity.DataBind();
            }
            else
            {
                grdActivity.DataSource = dsAct;
                grdActivity.DataBind();
            }
        }
        catch (Exception ex)
        {
        }
    }
    public void grdActivity_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            SqlConnection con = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);

            if (e.Row.DataItem != null)
            {
                int create_id = Convert.ToInt32(((System.Data.DataRowView)(e.Row.DataItem)).Row.ItemArray[0]);
                int con_id = Convert.ToInt32(((System.Data.DataRowView)(e.Row.DataItem)).Row.ItemArray[3]);
                string para = Convert.ToString(((System.Data.DataRowView)(e.Row.DataItem)).Row.ItemArray[5]);
                System.Web.UI.WebControls.Panel pnl = (System.Web.UI.WebControls.Panel)e.Row.FindControl("pnlView");

                if (con_id == 1 || con_id == 2)
                {

                    System.Web.UI.WebControls.TextBox txt = new System.Web.UI.WebControls.TextBox();
                    //   txt.TextMode = TextBoxMode.MultiLine;
                    txt.MaxLength = Convert.ToInt32(para);
                    pnl.Controls.Add(txt);
                }
                else if (con_id == 3)
                {

                    System.Web.UI.WebControls.TextBox txt = new System.Web.UI.WebControls.TextBox();
                    txt.TextMode = TextBoxMode.MultiLine;
                    txt.MaxLength = Convert.ToInt32(para);
                    pnl.Controls.Add(txt);
                }
                else if (con_id == 4)
                {


                    System.Web.UI.WebControls.TextBox txtDate = new System.Web.UI.WebControls.TextBox();
                    //txtd.ID = "txtid";
                    //txtDate.ID = "txtDate" + create_id;
                    //CalendarExtender myCalExt = new CalendarExtender();
                    //myCalExt.ID = "Calendar1";
                    //myCalExt.TargetControlID = "txtDate" + create_id;
                    //myCalExt.Format = "MM/dd/yyyy";
                    //myCalExt.PopupPosition = CalendarPosition.BottomLeft;
                    //pnl.Controls.Add(txtDate);
                    txtDate.Width = 100;
                    txtDate.CssClass = "FDate";
                    pnl.Controls.Add(txtDate);
                }
                else if (con_id == 5)
                {
                    System.Web.UI.WebControls.TextBox txtDate = new System.Web.UI.WebControls.TextBox();
                    System.Web.UI.WebControls.TextBox txtDate2 = new System.Web.UI.WebControls.TextBox();
                    Label lbl = new Label();
                    lbl.Text = " : ";
                    txtDate.Width = 100;
                    txtDate.CssClass = "FDate";
                    txtDate2.Width = 100;
                    txtDate2.CssClass = "TDate";
                    pnl.Controls.Add(txtDate);
                    pnl.Controls.Add(lbl);
                    pnl.Controls.Add(txtDate2);
                }
                else if (con_id == 6)
                {
                    DropDownList rbl = new DropDownList();
                    DropDownList rbl2 = new DropDownList();
                    Label lbl = new Label();
                    lbl.Text = " : ";
                    for (int index = 1; index <= 24; index++)
                    {
                        rbl.Items.Add(index.ToString("00"));
                    }
                    for (int index1 = 1; index1 <= 60; index1++)
                    {
                        rbl2.Items.Add(index1.ToString("00"));
                    }
                    pnl.Controls.Add(rbl);
                    pnl.Controls.Add(lbl);
                    pnl.Controls.Add(rbl2);
                }
                else if (con_id == 7)
                {
                    DropDownList rbl = new DropDownList();
                    DropDownList rbl2 = new DropDownList();
                    DropDownList rbl3 = new DropDownList();
                    DropDownList rbl4 = new DropDownList();
                    Label lbl = new Label();
                    Label lbl2 = new Label();
                    Label lbl3 = new Label();
                    lbl.Text = " : ";
                    lbl2.Text = " : ";
                    lbl3.Text = " : ";
                    for (int index = 1; index <= 24; index++)
                    {
                        rbl.Items.Add(index.ToString("00"));
                    }
                    for (int index1 = 1; index1 <= 60; index1++)
                    {
                        rbl2.Items.Add(index1.ToString("00"));
                    }
                    for (int index = 1; index <= 24; index++)
                    {
                        rbl3.Items.Add(index.ToString("00"));
                    }
                    for (int index1 = 1; index1 <= 60; index1++)
                    {
                        rbl4.Items.Add(index1.ToString("00"));
                    }
                    pnl.Controls.Add(rbl);
                    pnl.Controls.Add(lbl);
                    pnl.Controls.Add(rbl2);
                    pnl.Controls.Add(lbl3);
                    pnl.Controls.Add(rbl3);
                    pnl.Controls.Add(lbl2);
                    pnl.Controls.Add(rbl4);
                }
                else if (con_id == 8)
                {
                    ds = new DataSet();
                    DropDownList rbl = new DropDownList();
                    if (para == "Mas_Product_Brand")
                    {
                        cmd = new SqlCommand("select top(20) Product_Brd_Code,Product_Brd_Name from Mas_Product_Brand where Division_code='" + div_code + "'  ", con);
                    }
                    else if (para == "Mas_Gift")
                    {
                        cmd = new SqlCommand("select top(20) Gift_Code,Gift_Name from Mas_Gift where Division_code='" + div_code + "' and Gift_Active_Flag=0  ", con);
                    }
                    else if (para == "Mas_Product_Detail")
                    {
                        cmd = new SqlCommand("select top(20) Product_Detail_Code,Product_Detail_Name from Mas_Product_Detail where Division_code='" + div_code + "' and Product_Active_Flag=0  ", con);
                    }
                    else if (para == "Mas_ListedDr")
                    {
                        cmd = new SqlCommand("select top(10) ListedDrCode,ListedDr_Name from Mas_ListedDr where Division_code='" + div_code + "' and ListedDr_Active_Flag=0  ", con);
                    }
                    else if (para == "Mas_Chemists")
                    {
                        cmd = new SqlCommand("select top(20) Chemists_Code,Chemists_Name from Mas_Chemists where Division_code='" + div_code + "' and Chemists_Active_Flag=0  ", con);
                    }
                    else if (para == "mas_subdivision")
                    {
                        cmd = new SqlCommand("select subdivision_code,subdivision_name from mas_subdivision where Div_Code='" + div_code + "' and SubDivision_Active_Flag=0  ", con);
                    }
                    else if (para == "Mas_Doc_SubCategory")
                    {
                        cmd = new SqlCommand("select top(20) Doc_SubCatCode,Doc_SubCatName from Mas_Doc_SubCategory where Division_code='" + div_code + "' and Doc_SubCat_ActiveFlag=0  ", con);
                    }
                    else if (para == "Mas_Stockist")
                    {
                        cmd = new SqlCommand("select top(20) Stockist_Code,Stockist_Name from Mas_Stockist where Division_code='" + div_code + "' and Stockist_Active_Flag=0  ", con);
                    }
                    else if (para == "Mas_UnListedDr")
                    {
                        cmd = new SqlCommand("select top(20) UnListedDrCode,UnListedDr_Name from Mas_UnListedDr where Division_code='" + div_code + "'  ", con);
                    }
                    da = new SqlDataAdapter(cmd);

                    da.Fill(ds);
                    rbl.DataSource = ds;
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        rbl.DataValueField = ds.Tables[0].Columns[0].ColumnName;
                        rbl.DataTextField = ds.Tables[0].Columns[1].ColumnName;
                        rbl.DataBind();
                    }
                    pnl.Controls.Add(rbl);

                }
                else if (con_id == 9)
                {

                    ListBox rbl = new ListBox();
                    rbl.ID = "lst";
                    rbl.SelectionMode = ListSelectionMode.Multiple;

                    rbl.Width = 200;
                    if (para == "Mas_Product_Brand")
                    {
                        cmd = new SqlCommand("select top(20) Product_Brd_Code,Product_Brd_Name from Mas_Product_Brand where Division_code='" + div_code + "'  ", con);
                    }
                    else if (para == "Mas_Gift")
                    {
                        cmd = new SqlCommand("select top(20) Gift_Code,Gift_Name from Mas_Gift where Division_code='" + div_code + "' and Gift_Active_Flag=0  ", con);
                    }
                    else if (para == "Mas_Product_Detail")
                    {
                        cmd = new SqlCommand("select top(20) Product_Detail_Code,Product_Detail_Name from Mas_Product_Detail where Division_code='" + div_code + "' and Product_Active_Flag=0  ", con);
                    }
                    else if (para == "Mas_ListedDr")
                    {
                        cmd = new SqlCommand("select top(10) ListedDrCode,ListedDr_Name from Mas_ListedDr where Division_code='" + div_code + "' and ListedDr_Active_Flag=0  ", con);
                    }
                    else if (para == "Mas_Chemists")
                    {
                        cmd = new SqlCommand("select top(20) Chemists_Code,Chemists_Name from Mas_Chemists where Division_code='" + div_code + "' and Chemists_Active_Flag=0  ", con);
                    }
                    else if (para == "mas_subdivision")
                    {
                        cmd = new SqlCommand("select subdivision_code,subdivision_name from mas_subdivision where Div_Code='" + div_code + "' and SubDivision_Active_Flag=0  ", con);
                    }
                    else if (para == "Mas_Doc_SubCategory")
                    {
                        cmd = new SqlCommand("select top(20) Doc_SubCatCode,Doc_SubCatName from Mas_Doc_SubCategory where Division_code='" + div_code + "' and Doc_SubCat_ActiveFlag=0  ", con);
                    }
                    else if (para == "Mas_Stockist")
                    {
                        cmd = new SqlCommand("select top(20) Stockist_Code,Stockist_Name from Mas_Stockist where Division_code='" + div_code + "' and Stockist_Active_Flag=0  ", con);
                    }
                    else if (para == "Mas_UnListedDr")
                    {
                        cmd = new SqlCommand("select top(20) UnListedDrCode,UnListedDr_Name from Mas_UnListedDr where Division_code='" + div_code + "'  ", con);
                    }
                    da = new SqlDataAdapter(cmd);

                    ds = new DataSet();
                    da.Fill(ds);
                    rbl.DataSource = ds;
                    rbl.DataValueField = ds.Tables[0].Columns[0].ColumnName;
                    rbl.DataTextField = ds.Tables[0].Columns[1].ColumnName;
                    rbl.DataBind();
                    pnl.Controls.Add(rbl);
                }
                else if (con_id == 10)
                {

                    System.Web.UI.WebControls.FileUpload txt = new System.Web.UI.WebControls.FileUpload();

                    pnl.Controls.Add(txt);
                }
                else if (con_id == 11)
                {
                    ds = new DataSet();
                    DropDownList rbl = new DropDownList();
                    Label lbl = new Label();
                    System.Web.UI.WebControls.TextBox txt = new System.Web.UI.WebControls.TextBox();
                    lbl.Text = "  ";
                    txt.Width = 50;
                    var dt = new System.Data.DataTable("dt");

                    // create fields
                    dt.Columns.Add("val", typeof(int));
                    dt.Columns.Add("currency", typeof(string));


                    // insert row values
                    dt.Rows.Add(new Object[]{
                1,
                "Rs"
           });
                    dt.Rows.Add(new Object[]{
                2,
                "Dollar"
           });
                    dt.Rows.Add(new Object[]{
               3,
                "Euro"
           });
                    dt.Rows.Add(new Object[]{
                4,
                "Yen"
           });

                    rbl.DataSource = dt;
                    rbl.DataValueField = "val";
                    rbl.DataTextField = "currency";
                    rbl.DataBind();
                    pnl.Controls.Add(rbl);
                    pnl.Controls.Add(lbl);
                    pnl.Controls.Add(txt);


                }
                else if (con_id == 12)
                {
                    ds = new DataSet();
                    DropDownList rbl = new DropDownList();

                    cmd = new SqlCommand("select Mas_Sl_No,Customized_Name from Mas_Customized_Table where Division_code='" + div_code + "' and Name_Tables='" + para.Trim() + "' and Active_Flag=0 ", con);
                    da = new SqlDataAdapter(cmd);

                    da.Fill(ds);
                    rbl.DataSource = ds;
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        rbl.DataValueField = ds.Tables[0].Columns[0].ColumnName;
                        rbl.DataTextField = ds.Tables[0].Columns[1].ColumnName;
                        rbl.DataBind();
                    }
                    pnl.Controls.Add(rbl);
                }
                else if (con_id == 13)
                {
                    ds = new DataSet();
                    ListBox rbl = new ListBox();
                    rbl.ID = "lst";
                    rbl.SelectionMode = ListSelectionMode.Multiple;

                    rbl.Width = 200;

                    cmd = new SqlCommand("select Mas_Sl_No,Customized_Name from Mas_Customized_Table where Division_code='" + div_code + "' and Name_Tables='"+para.Trim()+ "' and Active_Flag=0 ", con);
                    da = new SqlDataAdapter(cmd);

                    da.Fill(ds);
                    rbl.DataSource = ds;
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        rbl.DataValueField = ds.Tables[0].Columns[0].ColumnName;
                        rbl.DataTextField = ds.Tables[0].Columns[1].ColumnName;
                        rbl.DataBind();
                    }
                    pnl.Controls.Add(rbl);
                }
                //else if (con_id == 17)
                //{
                //    ds = new DataSet();
                //    DropDownList rbl = new DropDownList();
                //    if (para == "Mas_UnListedDr")
                //    {
                //        cmd = new SqlCommand("select top(20) UnListedDrCode,UnListedDr_Name from Mas_UnListedDr where Division_code='" + div_code + "'  ", con);
                //    }
                //    da = new SqlDataAdapter(cmd);

                //    da.Fill(ds);
                //    rbl.DataSource = ds;
                //    if (ds.Tables[0].Rows.Count > 0)
                //    {
                //        rbl.DataValueField = ds.Tables[0].Columns[0].ColumnName;
                //        rbl.DataTextField = ds.Tables[0].Columns[1].ColumnName;
                //        rbl.DataBind();
                //    }
                //    pnl.Controls.Add(rbl);

                //}
            }
        }
    }
}