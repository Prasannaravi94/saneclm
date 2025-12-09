using Bus_EReport;
using System;
using System.Data;
using System.IO;
using System.Web.UI.WebControls;

public partial class MasterFiles_MR_SecSales_SecSalesUpload : System.Web.UI.Page
{
    DataSet dsTP = null;
    DataSet dsStock = null;
    string div_code = string.Empty;
    string sf_code = string.Empty;
    Stockist stock = new Stockist();
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        sf_code = Session["sf_code"].ToString();
        if (!Page.IsPostBack)
        {
            if (Session["sf_type"].ToString() == "1")
            {
                UserControl_MR_Menu c1 =
                    (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.FindControl("btnBack").Visible = false;
                c1.Title = this.Page.Title;
            }
            else if (Session["sf_type"].ToString() == "2")
            {
                UserControl_MGR_Menu c1 =
                (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.FindControl("btnBack").Visible = false;
                c1.Title = this.Page.Title;

            }
            else
            {
                UserControl_MenuUserControl c1 =
                (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(c1);
                c1.FindControl("btnBack").Visible = false;
                c1.Title = this.Page.Title;
            }
            FillYear();
        }
        else
        {
            if (Session["sf_type"].ToString() == "1")
            {
                UserControl_MR_Menu c1 =
                    (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.FindControl("btnBack").Visible = false;
                c1.Title = this.Page.Title;
            }
            else if (Session["sf_type"].ToString() == "2")
            {
                UserControl_MGR_Menu c1 =
                (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.FindControl("btnBack").Visible = false;
                c1.Title = this.Page.Title;
            }
            else
            {
                UserControl_MenuUserControl c1 =
                (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(c1);
                c1.FindControl("btnBack").Visible = false;
                c1.Title = this.Page.Title;
            }
        }
    }

    private void FillYear()
    {
        TourPlan tp = new TourPlan();
        dsTP = tp.Get_TP_Edit_Year(div_code);
        if (dsTP.Tables[0].Rows.Count > 0)
        {
            for (int k = Convert.ToInt16(dsTP.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
            {
                ddlFYear.Items.Add(k.ToString());
                ddlFYear.SelectedValue = DateTime.Now.Year.ToString();
            }
        }
        ddlMonth.SelectedValue = DateTime.Now.Month.ToString();
    }

    protected void btnGo_Click(object sender, EventArgs e)
    {
        BindStockist();
    }

    private void BindStockist()
    {
        dsStock = stock.Get_Stockist_DetUpload(div_code, sf_code,ddlMonth.SelectedValue,ddlFYear.SelectedValue);

        if (dsStock.Tables[0].Rows.Count > 0)
        {
            
            grdStock.DataSource = dsStock;
            grdStock.DataBind();
            ddlMonth.Enabled = false;
            ddlFYear.Enabled = false;
        }
        else
        {
            grdStock.DataSource = null;
            grdStock.DataBind();
        }
        grdStock.Visible = true;
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        grdStock.Visible = false;
        ddlMonth.Enabled = true;
        ddlFYear.Enabled = true;
    }

    protected void grdStock_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdStock.PageIndex = e.NewPageIndex;
        BindStockist(); // Rebind your grid data
    }


    protected void grdStock_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Upload")
        {
            //Determine the RowIndex of the Row whose Button was clicked.
            int rowIndex = Convert.ToInt32(e.CommandArgument);
            int iReturn = -1;
            //Reference the GridView Row.
            GridViewRow row = grdStock.Rows[rowIndex];

            string Stockist_Code = (row.FindControl("lblStockist_Code") as Label).Text;
            string Stockist_name = (row.FindControl("lblStockist_Name") as Label).Text;
            string Stockist_ERP_Code = (row.FindControl("lblStockist_ERP_Code") as HiddenField).Value;
            string HQ = (row.FindControl("lblHQ") as Label).Text;
            string State = (row.FindControl("lblState") as Label).Text;

            FileUpload FileUpload1 = (row.FindControl("FileUpload1") as FileUpload);
            if (FileUpload1.HasFile)
            {
                string UploadFilename = div_code+"_"+ sf_code+"_"+ Stockist_Code+"_"+ddlMonth.SelectedValue + "_"+ddlFYear.SelectedValue+"_"+ FileUpload1.FileName.ToString();
                string folderPath = Server.MapPath("~/SSUploadStatement/");

                if (!Directory.Exists(folderPath))
                {
                    //If Directory (Folder) does not exists. Create it.
                    Directory.CreateDirectory(folderPath);
                }

                FileUpload1.SaveAs(folderPath + Path.GetFileName(UploadFilename));

                iReturn = stock.StockistUploadRecord(sf_code, ddlMonth.SelectedValue, ddlFYear.SelectedValue, Stockist_Code, Stockist_name, HQ, State, UploadFilename, Stockist_ERP_Code, div_code);
            }
            if (iReturn > 0)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "Alert",
                    "alert('Uploaded successfully \\nStockist Name: " + Stockist_name + " - " + HQ + " - " + State + "\\nFile Name: " + FileUpload1.FileName.ToString() + "');",
                    true);
                BindStockist();
            }

          //  BindStockist();
        }
    }
}