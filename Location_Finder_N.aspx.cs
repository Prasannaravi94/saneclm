using Bus_EReport;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Location_Finder_N : System.Web.UI.Page
{
    DataSet dsSalesForce = null;
    string SFCode = string.Empty;
    string div_code = string.Empty;
    string sf_type = string.Empty;
    string sSFstr = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        SFCode = Request.QueryString["SFCode"];
        div_code = Request.QueryString["DivID"];

        if (Request.QueryString.Count < 1) SFCode = Session["SF_Code"].ToString();
        if (Request.QueryString.Count < 1) div_code = Session["div_code"].ToString();

        div_code = div_code.ToString().Replace(",", "");

        LF_SfCode.Value = SFCode;
        LF_DivCode.Value = div_code;

        if (!Page.IsPostBack)
        {
            //FillReporting();
        }
    }

    private void FillReporting()
    {
        SalesForce sf = new SalesForce();
        dsSalesForce = sf.SalesForceList_New(div_code, SFCode);
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            selSF.DataTextField = "Sf_Name";
            selSF.DataValueField = "Sf_Code";
            selSF.DataSource = dsSalesForce;
            selSF.DataBind();
        }
        //for (int il = 0; il < dsSalesForce.Tables[0].Rows.Count; il++)
        //{
        //    sSFstr += "{\"id\":\"" + dsSalesForce.Tables[0].Rows[il]["Sf_Code"].ToString() + "\",\"pId\":\"" + dsSalesForce.Tables[0].Rows[il]["Reporting_To_SF"].ToString() + "\",\"name\":\"" + dsSalesForce.Tables[0].Rows[il]["Sf_Name"].ToString() + "\"}";

        //    if (il < dsSalesForce.Tables[0].Rows.Count - 1) sSFstr += ",";
        //}
        //string ScriptValues = "datas=[" + sSFstr + "];genTreeView();";
        //ScriptManager.RegisterStartupScript(this, this.GetType(), "DatasLoad", ScriptValues, true);
    }

    [WebMethod(EnableSession = true)]
    public static List<FieldForceAct> GetFF(string objFFData)
    {
        List<FieldForceAct> objField = new List<FieldForceAct>();

        string div_code, sf_Code = string.Empty;
        sf_Code = objFFData.Split('^')[0].Trim();
        div_code = objFFData.Split('^')[1].Trim();

        try
        {
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);

            string[] arr = new string[] { };

            DataSet dsRep = new DataSet();
            SqlCommand cmd = new SqlCommand("getHyrSFList_Act", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@SF", SqlDbType.VarChar).Value = sf_Code;
            cmd.Parameters.Add("@Div", SqlDbType.VarChar).Value = div_code;
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd;

            conn.Open();
            da.Fill(dsRep);
            conn.Close();

            if (dsRep.Tables[0].Rows.Count > 0)
            {
                objField = dsRep.Tables[0].AsEnumerable()
                            .Select(row => new FieldForceAct
                            {
                                SF_Code = row.Field<string>("SF_Code").ToString(),
                                Sf_Name = row.Field<string>("Sf_Name").ToString(),
                                sf_color = row.Field<string>("sf_color").ToString(),
                                Desig_Color = row.Field<string>("Desig_Color").ToString(),
                                Reporting_To_SF = row.Field<string>("Reporting_To_SF").ToString(),
                                sf_type = row.Field<byte>("sf_type").ToString(),
                            }).ToList();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return objField;
    }

    [WebMethod(EnableSession = true)]
    public static List<Trans_GEO_Info> Trans_Detail_Info(string objSf_Date)
    {
        List<Trans_GEO_Info> objField = new List<Trans_GEO_Info>();

        string date, sf_Code = string.Empty;
        sf_Code = objSf_Date.Split('^')[0].Trim();
        date = objSf_Date.Split('^')[1].Trim();

        try
        {
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);

            string[] arr = new string[] { };

            DataSet dsRep = new DataSet();
            SqlCommand cmd = new SqlCommand("sp_Location_Finder", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 180;
            cmd.Parameters.Add("@Sf_Code", SqlDbType.VarChar).Value = sf_Code;
            cmd.Parameters.Add("@Date", SqlDbType.VarChar).Value = date;
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd;

            conn.Open();
            da.Fill(dsRep);
            conn.Close();

            if (dsRep.Tables[0].Rows.Count > 0)
            {
                objField = dsRep.Tables[0].AsEnumerable()
                            .Select(row => new Trans_GEO_Info
                            {
                                Trans_Type = row.Field<string>("Trans_Type").ToString(),
                                DtTime = row.Field<string>("DtTime").ToString(),
                                lat = row.Field<string>("lat").ToString(),
                                lng = row.Field<string>("lng").ToString(),
                                Trans_Detail_Name = row.Field<string>("Trans_Detail_Name").ToString(),
                                GeoAddrs = row.Field<string>("GeoAddrs").ToString(),
                                DtTm = row.Field<DateTime>("DtTm").ToString(),
                                ordfld = row.Field<Int32>("ordfld").ToString()
                            }).ToList();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return objField;
    }

    public class FieldForceAct
    {
        public string SF_Code { get; set; }
        public string Sf_Name { get; set; }
        public string sf_color { get; set; }
        public string Desig_Color { get; set; }
        public string Reporting_To_SF { get; set; }
        public string sf_type { get; set; }
    }
    public class Trans_GEO_Info
    {
        public string Trans_Type { get; set; }
        public string DtTime { get; set; }
        public string lat { get; set; }
        public string lng { get; set; }
        public string Trans_Detail_Name { get; set; }
        public string GeoAddrs { get; set; }
        public string DtTm { get; set; }
        public string ordfld { get; set; }
    }
}