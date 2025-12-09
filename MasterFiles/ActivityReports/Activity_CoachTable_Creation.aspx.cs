using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Bus_EReport;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Services;
using System.Web.Configuration;

public partial class MasterFiles_ActivityReports_Activity_CoachTable_Creation : System.Web.UI.Page
{
    int SlNo;
    int Mas_Sl_No;
    string div_code = string.Empty;
    SqlConnection con;
    DataSet ds;
    SqlDataAdapter da;
    SqlCommand cmd;
    protected void Page_Load(object sender, EventArgs e)
    {
        //  AddNewRowToGrid();
        div_code = Session["div_code"].ToString();
        if (!Page.IsPostBack)
        {
            //menu1.Title = this.Page.Title;
            //menu1.FindControl("btnBack").Visible = false;
            FillName();
        }
    }

    private void SetInitialRow()
    {
        con = new SqlConnection(WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
        cmd = new SqlCommand("select Mas_Sl_No as RowNumber,Customized_SName as SName,Customized_Name as Name,Division_Code,Name_Tables,Created_Datetime,Active_Flag,Name_Table_Slno,Remark_Needed from Coaching_Mas_Customized_table_Custom_screen where Division_code='" + div_code + "' and Active_Flag=0 and Name_Table_Slno='" + ddlname.SelectedValue + "'", con);
        da = new SqlDataAdapter(cmd);
        DataTable dtr = new DataTable();
        da.Fill(dtr);
        if (dtr.Rows.Count > 0)
        {
            Gridview1.DataSource = dtr;
            Gridview1.DataBind();
            ViewState["CurrentTable"] = dtr;
            foreach (GridViewRow gridRow in Gridview1.Rows)
            {
                HiddenField hdnRemNeeded = (HiddenField)gridRow.Cells[1].FindControl("hdnRemNeeded");
                CheckBox ChkRemNeed = (CheckBox)gridRow.Cells[1].FindControl("ChkRemNeed");
                ChkRemNeed.Checked = hdnRemNeeded.Value == "1" ? true : false;
            }
        }
        else
        {
            DataTable dt = new DataTable();
            DataRow dr = null;

            //Define the Columns
            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("SName", typeof(string)));
            dt.Columns.Add(new DataColumn("Name", typeof(string)));
            dt.Columns.Add(new DataColumn("Remark_Needed", typeof(string)));
            //Add a Dummy Data on Initial Load
            dr = dt.NewRow();
            dr["RowNumber"] = "";
            dt.Rows.Add(dr);

            //Store the DataTable in ViewState
            ViewState["CurrentTable"] = dt;
            //Bind the DataTable to the Grid
            Gridview1.DataSource = dt;
            Gridview1.DataBind();
        }
    }
    private void AddNewRowToGrid()
    {

        if (ViewState["CurrentTable"] != null)
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
            DataRow drCurrentRow = null;

            if (dtCurrentTable.Rows.Count > 0)
            {
                drCurrentRow = dtCurrentTable.NewRow();
                //   drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                //add new row to DataTable
                dtCurrentTable.Rows.Add(drCurrentRow);
                //Store the current data to ViewState
                ViewState["CurrentTable"] = dtCurrentTable;

                for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                {
                    //extract the DropDownList Selected Items
                    TextBox SName = (TextBox)Gridview1.Rows[i].Cells[1].FindControl("txtSName");

                    dtCurrentTable.Rows[i]["SName"] = SName.Text;
                    TextBox Name = (TextBox)Gridview1.Rows[i].Cells[1].FindControl("txtName");

                    HiddenField hdnRemNeeded = (HiddenField)Gridview1.Rows[i].Cells[1].FindControl("hdnRemNeeded");
                    CheckBox ChkRemNeed = (CheckBox)Gridview1.Rows[i].Cells[1].FindControl("ChkRemNeed");
                    ChkRemNeed.Checked = hdnRemNeeded.Value == "1" ? true : false;
                    dtCurrentTable.Rows[i]["Name"] = Name.Text;

                }

                //Rebind the Grid with the current data
                Gridview1.DataSource = dtCurrentTable;
                Gridview1.DataBind();
            }
        }
        else
        {
            Response.Write("ViewState is null");
        }

        //Set Previous Data on Postbacks
        SetPreviousData();
    }
    protected void ButtonAdd_Click(object sender, EventArgs e)
    {
        AddNewRowToGrid();
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/BasicMaster.aspx");
    }
    protected void Gridview1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Deactivate")
        {


            string constr = WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString;

            using (SqlConnection con = new SqlConnection(constr))
            {

                int col_sno = Convert.ToInt16(e.CommandArgument);
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "update Coaching_Mas_Customized_table_Custom_screen set Active_Flag=1 where  Mas_Sl_No=@col_sno ";
                cmd.Connection = con;
                cmd.Parameters.Add(new SqlParameter("@col_sno", col_sno));
                con.Open();
                cmd.ExecuteNonQuery();
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Deactivated Successfully');</script>");

                SetInitialRow();
                con.Close();
            }

        }
    }
    private void SetPreviousData()
    {
        int rowIndex = 0;
        if (ViewState["CurrentTable"] != null)
        {
            DataTable dt = (DataTable)ViewState["CurrentTable"];
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    TextBox SName = (TextBox)Gridview1.Rows[i].Cells[1].FindControl("txtSName");
                    TextBox Name = (TextBox)Gridview1.Rows[i].Cells[1].FindControl("txtName");
                    HiddenField hdnRemNeeded = (HiddenField)Gridview1.Rows[i].Cells[1].FindControl("hdnRemNeeded");
                    CheckBox ChkRemNeed = (CheckBox)Gridview1.Rows[i].Cells[1].FindControl("ChkRemNeed");
                    
                    if (i < dt.Rows.Count - 1)
                    {

                        Name.Text = dt.Rows[i]["Name"].ToString();
                        SName.Text = dt.Rows[i]["SName"].ToString();
                        ChkRemNeed.Checked = hdnRemNeeded.Value == "1" ? true : false;
                    }
                    SName.Focus();
                    rowIndex++;
                }
            }
        }
    }
    private void FillName()
    {
        con = new SqlConnection(WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
        cmd = new SqlCommand("select Sl_No,Name_Table,Active_Flag,Division_Code from Coaching_Mas_Customized_table_Name where Division_code='" + div_code + "' and Active_Flag=0 ", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            ddlname.DataSource = ds;
            ddlname.DataValueField = ds.Tables[0].Columns["Sl_No"].ColumnName;
            ddlname.DataTextField = ds.Tables[0].Columns["Name_Table"].ColumnName;
            ddlname.DataBind();
            ListItem li = new ListItem();
            li.Text = "--Select--";
            li.Value = "0";
            ddlname.Items.Insert(0, li);
        }
    }

    protected void btnadd_Click(object sender, EventArgs e)
    {
        using (SqlConnection connection = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString))
        {

            DataSet dssl = new DataSet();
            DataSet dsname = new DataSet();
            if (txtcol.Text.Trim() != "")
            {
                string Sl_No = "SELECT isnull(max(Sl_No)+1,'1') Sl_No from Coaching_Mas_Customized_table_Name ";
                SqlCommand cmd1;
                cmd1 = new SqlCommand(Sl_No, connection);
                connection.Open();
                SqlDataAdapter da1 = new SqlDataAdapter(cmd1);

                da1.Fill(dssl);
                if (dssl.Tables[0].Rows.Count > 0)
                {
                    SlNo = Convert.ToInt32(dssl.Tables[0].Rows[0]["Sl_No"].ToString());
                }
                //   con1.Close();

                string name = "SELECT Name_Table from Coaching_Mas_Customized_table_Name where Division_Code='" + div_code + "' and Active_Flag=0 and Name_Table='" + txtcol.Text.Trim() + "' ";
                SqlCommand cmd2;
                cmd2 = new SqlCommand(name, connection);

                SqlDataAdapter da2 = new SqlDataAdapter(cmd2);

                da2.Fill(dsname);
                if (dsname.Tables[0].Rows.Count > 0)
                {
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Name Already Exist');</script>");
                    txtcol.Text = "";
                    connection.Close();
                }
                else
                {

                    SqlCommand command = connection.CreateCommand();
                    command.CommandText =

                         " insert into Coaching_Mas_Customized_table_Name(Sl_No,Name_Table,Active_Flag,Division_Code,Created_Date) values" +
                          "('" + SlNo + "','" + txtcol.Text.Trim() + "','0','" + div_code + "',getdate())";

                    command.ExecuteNonQuery();
                    connection.Close();
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Added Successfully');</script>");
                    FillName();
                    txtcol.Text = "";
                }
            }
        }
    }

    protected void ddlname_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtcol.Text = "";
        btnadd.Visible = false;
        txtcol.Text = ddlname.SelectedItem.Text;
        head.InnerText = ddlname.SelectedItem.Text;

        Gridview1.Visible = true;
        SetInitialRow();
        btnsave.Visible = true;
        btnClear.Visible = true;
    }

    protected void btnsave_Click(object sender, EventArgs e)
    {
        hdncol.Value = ddlname.SelectedValue;
        foreach (GridViewRow gridRow in Gridview1.Rows)
        {
            // int rowNo = Convert.ToInt32(gridRow.Cells[0].Text);
            Label lblsl = (Label)gridRow.Cells[1].FindControl("lblRowNumber");
            TextBox txtSName = (TextBox)gridRow.Cells[1].FindControl("txtSName");
            TextBox txtName = (TextBox)gridRow.Cells[1].FindControl("txtName");
            CheckBox ChkRemNeed = (CheckBox)gridRow.Cells[1].FindControl("ChkRemNeed");
            string RemNeed = ChkRemNeed.Checked ? "1" : "0";

            if (lblsl.Text.Trim() == "")
            {
                if (txtName.Text.Trim() != "")
                {
                    SqlConnection con1 = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
                    string Sl_No = "SELECT isnull(max(Mas_Sl_No)+1,'1') Mas_Sl_No from Coaching_Mas_Customized_table_Custom_screen ";
                    SqlCommand cmd1;
                    cmd1 = new SqlCommand(Sl_No, con1);
                    con1.Open();
                    SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
                    DataSet dssl = new DataSet();
                    da1.Fill(dssl);
                    if (dssl.Tables[0].Rows.Count > 0)
                    {
                        Mas_Sl_No = Convert.ToInt32(dssl.Tables[0].Rows[0]["Mas_Sl_No"].ToString());
                    }
                    SqlCommand command = con1.CreateCommand();
                    command.CommandText = "INSERT INTO Coaching_Mas_Customized_table_Custom_screen(Mas_Sl_No,Customized_SName,Customized_Name,Division_Code,Name_Tables,Created_Datetime,Active_Flag,Name_Table_Slno,Remark_Needed) " +
                                      " VALUES('" + Mas_Sl_No + "','" + txtSName.Text.Trim() + "','" + txtName.Text.Trim() + "','" + div_code + "','" + txtcol.Text.Trim() + "', " +
                                      " getdate(),'0','" + ddlname.SelectedValue + "','"+ RemNeed + "') ";
                    command.ExecuteNonQuery();

                    command.CommandText = "update Coaching_Mas_Customized_table_Name set Name_Table='" + txtcol.Text.Trim() + "' " +
                               " where Sl_No='" + ddlname.SelectedValue + "' and Division_Code='" + div_code + "' ";
                    command.ExecuteNonQuery();
                    con1.Close();
                }
            }
            else
            {
                SqlConnection con1 = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);

                SqlCommand command = con1.CreateCommand();
                con1.Open();
                command.CommandText = "update Coaching_Mas_Customized_table_Custom_screen set Customized_SName='" + txtSName.Text.Trim() + "',Customized_Name='" + txtName.Text.Trim() + "',Name_Tables='" + txtcol.Text.Trim() + "',Remark_Needed='"+ RemNeed + "' " +
                                  " where Mas_Sl_No='" + Convert.ToInt32(lblsl.Text.Trim()) + "' and Division_Code='" + div_code + "' ";
                command.ExecuteNonQuery();

                command.CommandText = "update Coaching_Mas_Customized_table_Name set Name_Table='" + txtcol.Text.Trim() + "' " +
                                " where Sl_No='" + ddlname.SelectedValue + "' and Division_Code='" + div_code + "' ";
                command.ExecuteNonQuery();

                con1.Close();

            }
        }
        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Saved Successfully');</script>");
        SetInitialRow();
        FillName();
        ddlname.SelectedValue = hdncol.Value;
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtcol.Text = "";
        btnadd.Visible = true;
        btnsave.Visible = false;
        btnClear.Visible = false;
        head.InnerText = "";
        Gridview1.Visible = false;
        ddlname.SelectedIndex = 0;

    }
    protected void btnscreen_Click(object sender, EventArgs e)
    {
        Response.Redirect("Activity_Coach_Screen_Creation.aspx");
    }
    protected void BtnCreate_Click(object sender, EventArgs e)
    {
        Response.Redirect("Activity_Coaching_Master_Creation.aspx");
    }
}