using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Globalization;
using Newtonsoft.Json;
using System.Web.Services;

public partial class Default4 : System.Web.UI.Page
{
    DataSet dsSalesForce = null;
    string SFCode = string.Empty;
    string div_code = string.Empty;
	string sf_type = string.Empty;
	string sSFstr=string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
		SFCode=Request.QueryString["SFCode"]; 
		 div_code=Request.QueryString["DivID"];

         if (Request.QueryString.Count<1) SFCode = Session["SF_Code"].ToString();
         if (Request.QueryString.Count < 1) div_code = Session["div_code"].ToString();

		//div_code=div_code.ToString().Replace(",", "");
        if (!Page.IsPostBack)
        {
            //FillReporting();
        }
    }
    private void FillReporting()
    {
        SalesForce sf = new SalesForce();
        //dsSalesForce = sf.SalesForceList_new(div_code,SFCode);
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            selSF.DataTextField = "Sf_Name";
            selSF.DataValueField = "Sf_Code";
            selSF.DataSource = dsSalesForce;
            selSF.DataBind();
        }
		for(int il=0;il<dsSalesForce.Tables[0].Rows.Count;il++)
		{
			sSFstr+="{\"id\":\""+dsSalesForce.Tables[0].Rows[il]["Sf_Code"].ToString() + "\",\"pId\":\""+ dsSalesForce.Tables[0].Rows[il]["Reporting_To_SF"].ToString() +"\",\"name\":\""+ dsSalesForce.Tables[0].Rows[il]["Sf_Name"].ToString() +"\"}";

        	if (il<dsSalesForce.Tables[0].Rows.Count-1) sSFstr+=",";
        }
            string ScriptValues = "datas=["+sSFstr+"];genTreeView();";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "DatasLoad", ScriptValues, true);
    }
    [WebMethod]
    public static string fillreport(string SF_Code, string StrDate, string Mode)
    {
        string str = "";
        DataSet result = new DataSet();
        DBase_EReport.DB_EReporting dber = new DBase_EReport.DB_EReporting();

        if (Mode == "D")
        {
            //str = "select * from ((select replace(convert(varchar,Time,9),':000',' ') DtTime,lati lat,Long lng,Trans_Detail_Name,GeoAddrs,Time DtTm,0 ordfld from vwActivity_MSL_Details where  cast(convert(varchar,Time,101) as datetime)=cast(convert(varchar,cast('"+ StrDate + "' as datetime),101) as datetime)  and sf_code='"+ SF_Code + "')union(select replace(convert(varchar,DtTm,9),':000',' ') DtTime,lat,Lon lng,'','',DtTm,1 from tbTrackLoction where SF_Code='"+ SF_Code + "'  and cast(convert(varchar,DtTm,101) as datetime)=cast(convert(varchar(10),cast('"+ StrDate + "' as datetime),101) as datetime) and DtTm>'"+ StrDate + "' )) as t order by DtTm,ordfld";
            str = "select replace(convert(varchar,Time,9),':000',' ') DtTime,lati lat,Long lng,Trans_Detail_Name,GeoAddrs,Time DtTm,0 ordfld from vwActivity_MSL_Details where  DCRDt=cast(convert(varchar,cast('" + StrDate + "' as datetime),101) as datetime) and sf_code='" + SF_Code + "' and Time>'" + StrDate + "'  order by DtTm,ordfld";

            result = dber.Exec_DataSet(str);
        }
        else if (Mode == "C")
        {
            str = "select replace(convert(varchar,ATime,9),':000',' ') DtTime,lati lat,Long lng,Trans_Detail_Name,GeoAddrs,ATime DtTm,0 ordfld from vwActivity_CSH_Detail where  DCRDt=cast(convert(varchar,cast('" + StrDate + "' as datetime),101) as datetime) and sf_code='" + SF_Code + "' and Trans_Detail_Info_Type=2  order by DtTm,ordfld";
            result = dber.Exec_DataSet(str);

        }
        else if (Mode == "S")
        {
            str = "select replace(convert(varchar,ATime,9),':000',' ') DtTime,lati lat,Long lng,Trans_Detail_Name,GeoAddrs,ATime DtTm,0 ordfld from vwActivity_CSH_Detail where  DCRDt=cast(convert(varchar,cast('" + StrDate + "' as datetime),101) as datetime) and sf_code='" + SF_Code + "' and Trans_Detail_Info_Type=3 order by DtTm,ordfld";
            result = dber.Exec_DataSet(str);

        }


        else if (Mode == "ULD")
        {
            str = "select replace(convert(varchar,ETime,9),':000',' ') DtTime,lati lat,Long lng,Trans_Detail_Name,GeoAddrs,ETime DtTm,0 ordfld from vwActivity_Unlst_Detail where  DCRDt=cast(convert(varchar,cast('" + StrDate + "' as datetime),101) as datetime) and sf_code='" + SF_Code + "'  order by DtTm,ordfld";
            // str = "select * from vwActivity_Unlst_Detail where  DCRDt=cast(convert(varchar,cast('"+ StrDate + "' as datetime),101) as datetime) and sf_code='"+ SF_Code + "'";
            result = dber.Exec_DataSet(str);
            //echo $result;
        }

        else if (Mode == "N")
        {
            //str = "select '' DtTime ,'' lat,'' lng,'' Trans_Detail_Name,'NA' GeoAddrs,'' DtTm,'0' ordfld from vwActivity_Unlst_Detail where  cast(DCRDt as date)=cast('"+ StrDate + "' as date) and sf_code='"+ SF_Code + "' ";
            //str = "exec get_unlst_location '"+ SF_Code + "','"+ StrDate + "' ";
            //echo str;
            str = "select * from vwActivity_Unlst_Detail where  DCRDt=cast(convert(varchar,cast('" + StrDate + "' as datetime),101) as datetime) and sf_code='" + SF_Code + "'";
            result = dber.Exec_DataSet(str);
            //echo $result;
        }

        else if (Mode == "NF")
        {
            str = "exec getNonFielfworklatlong '" + SF_Code + "', '" + StrDate + "' ";
            result = dber.Exec_DataSet(str);
        }
        return JsonConvert.SerializeObject(result.Tables[0]);
    }
}