using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using Bus_EReport;
using System.Data.SqlClient;

public partial class MasterFiles_Geo_ShowMap : System.Web.UI.Page
{
    DataSet dsdoc = new DataSet();
    string sf_code = string.Empty;
    string sfname = string.Empty;
    string sf_Desg = string.Empty;
    string sf_HQ = string.Empty;
    string division = string.Empty;
    string Mode = string.Empty;
    string strDate = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {
        DCR dc = new DCR();

        sf_code = Request.QueryString["sfcode"].ToString();
        sfname = Request.QueryString["sf_name"].ToString();
        sf_Desg = Request.QueryString["sf_short"].ToString();
        sf_HQ = Request.QueryString["sf_hq"].ToString();
        division = Request.QueryString["Div_Code"].ToString();
        Mode = Request.QueryString["Mode"].ToString();

        lblFF.Text = "Fieldforce Name: <br />" + sfname + " - " + sf_Desg + " - " + sf_HQ;

        string mode = string.Empty;
        if (Mode == "D") {
            lblMode.Text = "Tagged Doctor(s): ";
            mode = "D";
        } else if (Mode == "C") {
            lblMode.Text = "Tagged Chemist(s): ";
            mode = "C";
        } else if (Mode == "S") {
            lblMode.Text = "Tagged Stockist(s): ";
            mode = "S";
        }
        else if (Mode == "U")
        {
            lblMode.Text = "Tagged Unlisted Doctor(s): ";
            mode = "U";
        }

        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        string sProc_Name = "";

        sProc_Name = "Geo_Tagged_Status";
        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", division);
        cmd.Parameters.AddWithValue("@Sf_Code", sf_code);
        cmd.Parameters.AddWithValue("@Mode", mode);
        //cmd.CommandTimeout = 600;
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        dsdoc = new DataSet();
        da.Fill(dsdoc);

        if (dsdoc.Tables[0].Rows.Count > 0)
        {
            GVMap.DataSource = dsdoc;
            GVMap.DataBind();
            if (GVMap.Rows.Count > 0)
            {
                //Adds THEAD and TBODY Section.
                GVMap.HeaderRow.TableSection = TableRowSection.TableHeader;

                //Adds TH element in Header Row.  
                GVMap.UseAccessibleHeader = true;
            }
        }
    }
}