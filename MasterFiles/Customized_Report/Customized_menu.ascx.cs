using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using System.Data;

public partial class MasterFiles_Customized_Report_Customized_menu : System.Web.UI.UserControl
{
    string div_code = string.Empty;
    SqlConnection con = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
    SqlDataAdapter da;
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        
        if (Session["sf_type"].ToString() == "3")
        {
             da = new SqlDataAdapter("Select Main_Menu_Id,Main_Menu_Name,Main_Url_Name from Customized_Main_Menu where division_code='" + div_code + "' and Active_Flag=0", con);
        }
       else if (Session["sf_type"].ToString() == "2")
        {
            da = new SqlDataAdapter("Select Main_Menu_Id,Main_Menu_Name,'/../../mgr_home.aspx' as Main_Url_Name from Customized_Main_Menu where division_code='" + div_code + "' and Active_Flag=0 and Main_Menu_Name !='Custom Report Creation'", con);
        }
        DataTable dttc = new DataTable();
        da.Fill(dttc);
        HtmlGenericControl main = UList("Menuid", "nav");
        foreach (DataRow row in dttc.Rows)
        {
            da = new SqlDataAdapter("select Sub_Menu_Id,Sub_Menu_Name,Sub_Url_Name from Customized_Sub_Menu where Active_Flag=0 and Main_Menu_Id=" + row["Main_Menu_Id"].ToString(), con);
            DataTable dtDist = new DataTable();
            da.Fill(dtDist);
            if (dtDist.Rows.Count > 0)
            {
                HtmlGenericControl sub_menu = LIList(row["Main_Menu_Name"].ToString(), row["Main_Menu_Id"].ToString(), row["Main_Url_Name"].ToString());
                HtmlGenericControl ul = new HtmlGenericControl("ul");
                foreach (DataRow r in dtDist.Rows)
                {
                    ul.Controls.Add(LIList(r["Sub_Menu_Name"].ToString(), r["Sub_Menu_Id"].ToString(), r["Sub_Url_Name"].ToString()));
                }
                sub_menu.Controls.Add(ul);
                main.Controls.Add(sub_menu);
            }
            else
            {
                main.Controls.Add(LIList(row["Main_Menu_Name"].ToString(), row["Main_Menu_Id"].ToString(), row["Main_Url_Name"].ToString()));
            }
        }
        Panel1.Controls.Add(main);
    }
    private HtmlGenericControl UList(string id, string cssClass)
    {
        HtmlGenericControl ul = new HtmlGenericControl("ul");
        ul.ID = id;
        ul.Attributes.Add("class", cssClass);
        return ul;
    }

    private HtmlGenericControl LIList(string innerHtml, string rel, string url)
    {              
        HtmlGenericControl li = new HtmlGenericControl("li");
        li.Attributes.Add("rel", rel);
      //  string url2 = HttpContext.Current.Request.Url.AbsoluteUri;

        li.InnerHtml = "<a href=" +url + ">" + innerHtml + "</a>";
        return li;
    }
}