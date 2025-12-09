using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;

using System.Data.SqlClient;
public partial class MasterFiles_MR_Territory_Territory_Visit_Map : System.Web.UI.Page
{
    #region "Declaration"
    DataSet dsTerritory = null;
    string sf_code = string.Empty;
    string Territory_Code = string.Empty;
    string Territory_Type = string.Empty;
    string Territory_Name = string.Empty;
    string Territory_SName = string.Empty;
    string Territory_Ali_Name = string.Empty;
    string div_code = string.Empty;
    int i;
    int iReturn = -1;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    int time;
    string Town_Name = string.Empty;
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        if (!Page.IsPostBack)
        {
            ServerStartTime = DateTime.Now;
            base.OnPreInit(e);
            //GetWorkName();
            sf_code = Session["sf_code"].ToString();
            if (Session["sf_code_Temp"] != null)
            {
                sf_code = Session["sf_code_Temp"].ToString();
            }
            getddlSF_Code();
            ViewTerritory();
            Session["backurl"] = "Territory.aspx";
            //ViewTerritory();
        }
        if (Session["sf_type"].ToString() == "1")
        {
            sf_code = Session["sf_code"].ToString();
            UserControl_MR_Menu Usc_MR =
       (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
            Divid.Controls.Add(Usc_MR);
            Usc_MR.Title = this.Page.Title;
            //Usc_MR.FindControl("btnBack").Visible = false;
            //btnBack.Visible = false;
            //menu1.Visible = true;
            //menu1.FindControl("btnBack").Visible = false; 
            lblTerrritory.Text = "( " + "<span style='font-weight: bold;color:Maroon;'>For " + ddlSFCode.SelectedItem.Text + " </span>" + " )";
            btnBack.Visible = false;
            //getddlSF_Code();
        }
        else
        {
            
            //menu1.Visible = false;
            UserControl_MenuUserControl c1 =
        (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
            Divid.Controls.Add(c1);
            c1.Title = this.Page.Title;
            Session["backurl"] = "Territory.aspx";
            //c1.FindControl("btnBack").Visible = false;
            lblTerrritory.Text = "( " + "<span style='font-weight: bold;color:#696D6E;'>For " + ddlSFCode.SelectedItem.Text + " </span>"   + " )";
            btnBack.Visible = false;
            //getddlSF_Code();
        }
    }
    protected override void OnLoadComplete(EventArgs e)
    {

        ServerEndTime = DateTime.Now;
        TrackPageTime();//It will give you page load time  
    }
    public void TrackPageTime()
    {
        TimeSpan serverTimeDiff = ServerEndTime.Subtract(ServerStartTime);
        time = serverTimeDiff.Minutes;
    }


    private void ViewTerritory()
    {
        Territory terr = new Territory();
        dsTerritory = terr.getTerritory(ddlSFCode.SelectedValue);
        if (dsTerritory.Tables[0].Rows.Count > 0)
        {
            grdTerritory.Visible = true;
            grdTerritory.DataSource = dsTerritory;
            grdTerritory.DataBind();
        }
        else
        {
            grdTerritory.DataSource = dsTerritory;
            grdTerritory.DataBind();
            btnSubmit.Visible = false;
        }
    }

    protected void grdTerritory_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DropDownList Territory_Type = (DropDownList)e.Row.FindControl("Territory_Type");
            if (Territory_Type != null)
            {
                DataRowView row = (DataRowView)e.Row.DataItem;
                Territory_Type.SelectedIndex = Territory_Type.Items.IndexOf(Territory_Type.Items.FindByText(row["Territory_Visit"].ToString()));
            }
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        //Doctor dv = new Doctor();
        System.Threading.Thread.Sleep(time);
        foreach (GridViewRow gridRow in grdTerritory.Rows)
        {
            Label lbl_Territory_Code = (Label)gridRow.Cells[1].FindControl("lblTerritory_Code");
            Territory_Code = lbl_Territory_Code.Text.ToString();
            
            DropDownList ddl_Territory_Type = (DropDownList)gridRow.Cells[1].FindControl("Territory_Type");
            Territory_Type = ddl_Territory_Type.SelectedValue.ToString();
            if (Session["sf_code_Temp"] != null)
            {
                sf_code = Session["sf_code_Temp"].ToString();
            }
            else
            {
                sf_code = Session["sf_code"].ToString();
            }
            // Update Territory
            Territory Terr = new Territory();
            //  iReturn = Terr.RecordUpdate_aliasName(Territory_Code, Territory_Name, Territory_SName, Territory_Type, Territory_Ali_Name,sf_code);
            using (SqlConnection connection = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString))
            {

                connection.Open();
                SqlCommand command = connection.CreateCommand();
                SqlTransaction transaction;

                transaction = connection.BeginTransaction();

                command.Connection = connection;

                command.Transaction = transaction;
                 
                try
                {

                    SqlConnection con1 = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
                    
                    command.CommandText = "UPDATE Mas_Territory_Creation " +
                        " SET Territory_Visit = '" + Territory_Type + "', " +
                        " LastUpdt_Date= getdate() " +
                        " WHERE Territory_Code = '" + Territory_Code + "' and sf_code='" + sf_code + "' ";
                    command.ExecuteNonQuery();

                    command.CommandText = "UPDATE Mas_Territory_Creation_one " +
                        " SET Territory_Visit = '" + Territory_Type + "', " +
                        " LastUpdt_Date= getdate() " +
                        " WHERE Territory_Code = '" + Territory_Code + "' and sf_code='" + sf_code + "' ";
                    command.ExecuteNonQuery();
                    
                    transaction.Commit();
                    connection.Close();
                    //  ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Created Successfully'); { self.close() };</script>");
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Updated Successfully');</script>");
                }


                catch (Exception ex)
                {

                    Console.WriteLine("Commit Exception Type: {0}", ex.GetType());

                    Console.WriteLine("Message: {0}", ex.Message);


                    // Attempt to roll back the transaction.
                    try
                    {

                        transaction.Rollback();

                    }

                    catch (Exception ex2)
                    {

                        // This catch block will handle any errors that may have occurred
                        // on the server that would cause the rollback to fail, such as
                        // a closed connection.
                        Console.WriteLine("Rollback Exception Type: {0}", ex2.GetType());

                        Console.WriteLine("  Message: {0}", ex2.Message);

                    }
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Error Exists!');</script>");

                }
            }
        }

    }
    private void getddlSF_Code()
    {
        Territory terr = new Territory();
        if (Session["sf_type"].ToString() == "1")
        {
            dsTerritory = terr.getSfname_Desig(sf_code, div_code);
        }
        else
        {
            dsTerritory = terr.getSFCode(div_code);
        }
        if (dsTerritory.Tables[0].Rows.Count > 0)
        {
            ddlSFCode.DataTextField = "Sf_Name";
            ddlSFCode.DataValueField = "Sf_Code";
            ddlSFCode.DataSource = dsTerritory;
            ddlSFCode.DataBind();

            if (Session["sf_code"] == null || Session["sf_code"].ToString() == "admin")
            {
                ddlSFCode.SelectedIndex = 1;
                sf_code = ddlSFCode.SelectedValue.ToString();
                Session["sf_code_Temp"] = sf_code;
            }

        }

    }
    protected void btnGo_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        try
        {
            //sf_code = ddlSFCode.SelectedValue.ToString();
            //Session["sf_code_Temp"] = sf_code;
            Session["sf_code_Temp"] = ddlSFCode.SelectedValue.ToString();
            ViewTerritory();
        }
        catch (Exception ex)
        {

        }
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        Server.Transfer("Territory.aspx");
    }
}