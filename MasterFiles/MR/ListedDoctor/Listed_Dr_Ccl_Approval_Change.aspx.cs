using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Drawing.Imaging;
using System.Data.SqlClient;
using DBase_EReport;

public partial class MasterFiles_Options_MR_ListedDoctor_Listed_Dr_Ccl_Approval_Change : System.Web.UI.Page
{

    public string pDoc_Sln_Ccl_No = string.Empty;
    string pexists = string.Empty; 
    string psf_code = string.Empty;
    string pdiv_code = string.Empty;
    SqlCommand cmd1;
    public string str1 = "", psf = "", phsf_name = "", pappsf = "";
    SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);

    public string pdocnm,pdocaddr,pphno,pemail,pdob,pdow,pqua,pspec,pcat,pter, pclass, pgender, pagegroup, prem;
    public string pdocnm_pro, pdocaddr_pro, pphno_pro, pemail_pro, pdob_pro, pdow_pro, pqua_pro, pspec_pro, pcat_pro, pter_pro, pclass_pro, pgender_pro, pagegroup_pro, prem_pro;

    public int prescnt=0;
    public int prescnt_pro = 0;

    public int prolen = 0;
    public int pstate = 0;
    public int grdvwrnt = 0;
    DataSet dscom = null;
    DataSet dsFld = null;
    DataSet dsStockist = null;
    DataSet dsProduct = null;
    DataSet dsComData = null;
    string div_code = string.Empty;
    DataSet dsDivision = null;
    DataSet dsState = null;
    string sState = string.Empty;

    string[] statecd;
    string state_cd = string.Empty;

    List<string> Lst1 = new List<string>();
    List<string> Lst2 = new List<string>();
    SfDetails sfd = new SfDetails();
    DB_EReporting db_ER = new DB_EReporting();

    protected void Page_Load(object sender, EventArgs e)
    {
        pDoc_Sln_Ccl_No = Request.QueryString["Doc_Sln_Ccl_No"];
        psf = Request.QueryString["sf"];
        pappsf = Request.QueryString["appsf"];

        if (happrej.Value != "Approve" && happrej.Value != "Reject")
        {
            //if (Request.QueryString["promo"] != null)
            //{
            //    if (Request.QueryString["promo"].ToString() == "y")
            //    {
            //        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('CCL Changes Promoted has been Updated')</script>");
            //    }
            //}
            if (Request.QueryString["qry"] != null)
            {
                if (Request.QueryString["qry"].ToString() == "1")
                {
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('CCL Changes Promoted has been Updated')</script>");
                }
                if (Request.QueryString["qry"].ToString() == "2")
                {
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('CCL Changes Prescribed has been Updated')</script>");
                }
                if (Request.QueryString["qry"].ToString() == "3")
                {
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('CCL Changes has been Updated')</script>");
                }
            }
        }

        //if (Session["div_code"]!=null)
        //{ 
        //    div_code = Session["div_code"].ToString();
        //    psf = Session["sf_code"].ToString();
        //    phsf_name = Session["sf_name"].ToString() +" - " + Session["Designation_Short_Name"].ToString() + " - " + Session["Sf_HQ"].ToString();
        //    hdiv.Value = div_code;
        //    hsf.Value = psf;
        //    hsf_name.Value = phsf_name;
        //}

        //if (div_code==null)
        //{
        //    div_code = hdiv.Value;
        //    psf = hsf.Value;
        //    phsf_name = hsf_name.Value;
        //}

        //btnGo.Focus();
        if (!Page.IsPostBack)
        {
            LoadDetails();
            //FillColor();
          
            //menu1.Title = this.Page.Title;
            //menu1.FindControl("btnBack").Visible = false;
        }
        //FillColor();
        //hHeading.InnerText = Page.Title;

        //sfdiv = hsfdiv.Value;
       // if (sfdiv == "" || sfdiv == null)
       // {
         //   btndivback.Visible = true;
       // }
        
    }
    private void Qualification()
    {
        dscom = sfd.Qualification(pdiv_code);
        {
            ddlqua.DataValueField = "Doc_QuaCode";
            ddlqua.DataTextField = "Doc_QuaName";
            ddlqua.DataSource = dscom;
            ddlqua.DataBind();
        }
    }
    private void Category()
    {
        dscom = sfd.Category(pdiv_code);
        {
            ddlcategory.DataValueField = "Doc_Cat_Code";
            ddlcategory.DataTextField = "Doc_Cat_Name";
            ddlcategory.DataSource = dscom;
            ddlcategory.DataBind();
        }
    }
    private void Speciality()
    {
        dscom = sfd.Speciality(pdiv_code);
        {
            ddlspec.DataValueField = "Doc_Special_Code";
            ddlspec.DataTextField = "Doc_Special_Name";
            ddlspec.DataSource = dscom;
            ddlspec.DataBind();
        }
    }
    private void Territory()
    {
        dscom = sfd.Territory(pdiv_code, psf_code);
        {
            ddlterr.DataValueField = "Territory_Code";
            ddlterr.DataTextField = "Territory_Name";
            ddlterr.DataSource = dscom;
            ddlterr.DataBind();
        }
    }
    private void Class()
    {
        dscom = sfd.Class(pdiv_code);
        {
            ddlclass.DataValueField = "Doc_ClsCode";
            ddlclass.DataTextField = "Doc_ClsName";
            ddlclass.DataSource = dscom;
            ddlclass.DataBind();
        }
    }
    protected DataSet FillPriority()
    {
        ////str1 = "Select '-1' id ,'---Select Priority---' name,'' Product_Detail_Name,1 typ union all Select '0' id,'0' name,'' Product_Detail_Name,2 typ union all Select cast(ROW_NUMBER() OVER (ORDER BY Product_Detail_Name) as varchar) id,cast(ROW_NUMBER() OVER (ORDER BY Product_Detail_Name) as varchar) name,Product_Detail_Name,3 typ  From Mas_Product_Detail P where P.Division_Code = '" + pdiv_code + "' and P.Product_Active_Flag = 0  order by typ,Product_Detail_Name";
        //str1 = "Select '-1' id ,'---Select Priority---' name,'' Product_Detail_Name,1 typ union all Select '0' id,'0' name,'' Product_Detail_Name,2 typ union all Select cast(ROW_NUMBER() OVER (ORDER BY Product_Detail_Name) as varchar) id,cast(ROW_NUMBER() OVER (ORDER BY Product_Detail_Name) as varchar) name,Product_Detail_Name,3 typ  From Mas_Product_Detail P where P.Division_Code = '" + pdiv_code + "' and P.Product_Active_Flag = 0  order by typ,Product_Detail_Name";
        str1 = "Select '-1' id ,'---Select Priority---' name,'' Product_Detail_Name,1 typ union all Select cast(ROW_NUMBER() OVER (ORDER BY Product_Detail_Name) as varchar) id,cast(ROW_NUMBER() OVER (ORDER BY Product_Detail_Name) as varchar) name,Product_Detail_Name,2 typ  From Mas_Product_Detail P where P.Division_Code = '" + pdiv_code + "' and P.Product_Active_Flag = 0  order by typ,Product_Detail_Name";
        dsProduct = db_ER.Exec_DataSet(str1);
        return dsProduct;
    }
    private void GetDivDetails()
    {
        str1 = "Select H.Sf_Code,H.Division_Code,H.Exist_Doc_Sln_Ccl_No,H2.Listed_Dr_Code From Mas_Proposed_Doctor_Details H join Mas_Proposed_Doctor_Details H2 on H.Exist_Doc_Sln_Ccl_No=H2.Doc_Sln_Ccl_No and H.Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "' and H.Act_Status=0 ";
        dsProduct = db_ER.Exec_DataSet(str1);
        if (dsProduct.Tables[0].Rows.Count > 0)
        {
            pexists = dsProduct.Tables[0].Rows[0]["Exist_Doc_Sln_Ccl_No"].ToString();
            psf_code = dsProduct.Tables[0].Rows[0]["Sf_Code"].ToString();
            pdiv_code = dsProduct.Tables[0].Rows[0]["Division_Code"].ToString();
            hsf.Value = psf_code;
            hdiv.Value = pdiv_code;
            hexists.Value = pexists;
            hdoc.Value = dsProduct.Tables[0].Rows[0]["Listed_Dr_Code"].ToString();
        } else {
            Response.Write("<center><br><Br><Br><br>Record's Not Found.</center>");
            Response.End();
        }
    }

    private void FillDocDetails_Exists()
    {
        //str1 = "Select H.Sf_Code,Doc_Name,Doc_Address,Doc_Phone,Doc_Email,convert(varchar(10),Doc_DOB,126)Doc_DOB_DDMMYYYY,convert(varchar(10),Doc_DOW,126)Doc_DOW_DDMMYYYY,H.Doc_Qual,H.Doc_Special_Code,H.Doc_Cat_Code,H.Territory_Code,H.Doc_Class_Code,Remarks,Doc_QuaName,Doc_Cat_Name,Doc_Special_Name,Territory_Name,Doc_ClsName From Mas_Proposed_Doctor_Details_History H join Mas_Doc_Qualification Q on H.Doc_Qual=Q.Doc_QuaCode and H.Division_Code=Q.Division_Code join Mas_Doctor_Category C on H.Doc_Cat_Code=C.Doc_Cat_Code and H.Division_Code=C.Division_Code join Mas_Doctor_Speciality S on H.Doc_Special_Code=S.Doc_Special_Code and H.Division_Code=S.Division_Code join Mas_Territory_Creation T on H.Territory_Code=T.Territory_Code and H.Division_Code=T.Division_Code join Mas_Doc_Class MC on H.Doc_Class_Code=MC.Doc_ClsCode and H.Division_Code=MC.Division_Code and Doc_Sln_Ccl_No='" + hexists.Value + "' and H.Row_Max_Sln in (Select Max(Row_Max_Sln) from Mas_Proposed_Doctor_Details_History where Doc_Sln_Ccl_No='" + hexists.Value + "') ";

        str1 = "Select H.Sf_Code,ListedDr_Name,ListedDr_Address1,ListedDr_Phone,ListedDr_Email,convert(varchar(10),ListedDr_DOB,126)Doc_DOB_DDMMYYYY," +
            "convert(varchar(10),ListedDr_DOW,126)Doc_DOW_DDMMYYYY,H.Doc_Qual,H.Doc_Special_Code,H.Doc_Cat_Code,H.Territory_Code,H.Doc_Class_Code,Remarks,Doc_QuaName,Doc_Cat_Name,Doc_Special_Name," +
                "Territory_Name,Doc_ClsName,H.Sex,H.Age,case H.Age when 'Young_Age' then 'Young Age (Below 45 Years)' when 'Middle_Age' then 'Middle Age (45 – 60 Years)' " +
                "when 'Aged' then 'Aged (above 60 Years)' else '' end Age_Group From Mas_Proposed_Doctor_Details H join Mas_ListedDr D " +
            "on " +
                "H.Listed_Dr_Code=D.ListedDrCode and Doc_Sln_Ccl_No='" + hexists.Value + "' join  Mas_Doc_Qualification Q on D.Doc_QuaCode=Q.Doc_QuaCode " +
                "and H.Division_Code=Q.Division_Code join Mas_Doctor_Category C on D.Doc_Cat_Code=C.Doc_Cat_Code and H.Division_Code=C.Division_Code join Mas_Doctor_Speciality S " +
            "on " +
                "D.Doc_Special_Code=S.Doc_Special_Code and H.Division_Code=S.Division_Code join Mas_Territory_Creation T on D.Territory_Code=T.Territory_Code and H.Division_Code=T.Division_Code join Mas_Doc_Class MC on D.Doc_ClsCode=MC.Doc_ClsCode and H.Division_Code=MC.Division_Code ";
        dsProduct = db_ER.Exec_DataSet(str1);
        if (dsProduct.Tables[0].Rows.Count > 0)
        {
            for (int kv = 0; kv < dsProduct.Tables[0].Rows.Count; kv++)
            {
                pdocnm = dsProduct.Tables[0].Rows[kv]["ListedDr_Name"].ToString();
                pdocaddr = dsProduct.Tables[0].Rows[kv]["ListedDr_Address1"].ToString();
                pphno = dsProduct.Tables[0].Rows[kv]["ListedDr_Phone"].ToString();
                pemail = dsProduct.Tables[0].Rows[kv]["ListedDr_Email"].ToString();
                if (dsProduct.Tables[0].Rows[kv]["Doc_DOB_DDMMYYYY"].ToString() != "1900-01-01")
                {
                    pdob = DateTime.Now.ToString(dsProduct.Tables[0].Rows[kv]["Doc_DOB_DDMMYYYY"].ToString());
                }

                if (dsProduct.Tables[0].Rows[kv]["Doc_DOW_DDMMYYYY"].ToString() != "1900-01-01")
                {
                    pdow = DateTime.Now.ToString(dsProduct.Tables[0].Rows[kv]["Doc_DOW_DDMMYYYY"].ToString());
                }
                pqua = dsProduct.Tables[0].Rows[kv]["Doc_QuaName"].ToString();
                pspec = dsProduct.Tables[0].Rows[kv]["Doc_Special_Name"].ToString();
                pcat = dsProduct.Tables[0].Rows[kv]["Doc_Cat_Name"].ToString();
                pter = dsProduct.Tables[0].Rows[kv]["Territory_Name"].ToString();
                pclass = dsProduct.Tables[0].Rows[kv]["Doc_ClsName"].ToString();
                pgender = dsProduct.Tables[0].Rows[kv]["Sex"].ToString();
                pagegroup = dsProduct.Tables[0].Rows[kv]["Age_Group"].ToString();
                prem = dsProduct.Tables[0].Rows[kv]["Remarks"].ToString();
            }
        }
    }

    private void FillDocDetails_Pro()
    {
        str1 = "Select H.Sf_Code,Doc_Name,Doc_Address,Doc_Phone,Doc_Email,convert(varchar(10),Doc_DOB,126)Doc_DOB_DDMMYYYY,convert(varchar(10),Doc_DOW,126)Doc_DOW_DDMMYYYY,H.Doc_Qual,H.Doc_Special_Code,H.Doc_Cat_Code,H.Territory_Code,H.Doc_Class_Code,Remarks,Doc_QuaName,Doc_Cat_Name,Doc_Special_Name,Territory_Name,Doc_ClsName,H.Sex,H.Age,case H.Age when 'Young_Age' then 'Young Age (Below 45 Years)' when 'Middle_Age' then 'Middle Age (45 – 60 Years)' when 'Aged' then 'Aged (above 60 Years)' else '' end Age_Group From Mas_Proposed_Doctor_Details_History H join Mas_Doc_Qualification Q on H.Doc_Qual=Q.Doc_QuaCode and H.Division_Code=Q.Division_Code join Mas_Doctor_Category C on H.Doc_Cat_Code=C.Doc_Cat_Code and H.Division_Code=C.Division_Code join Mas_Doctor_Speciality S on H.Doc_Special_Code=S.Doc_Special_Code and H.Division_Code=S.Division_Code join Mas_Territory_Creation T on H.Territory_Code=T.Territory_Code and H.Division_Code=T.Division_Code join Mas_Doc_Class MC on H.Doc_Class_Code=MC.Doc_ClsCode and H.Division_Code=MC.Division_Code and Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "' and H.Row_Max_Sln in (Select Max(Row_Max_Sln) from Mas_Proposed_Doctor_Details_History where Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "') ";
        dsProduct = db_ER.Exec_DataSet(str1);
        if (dsProduct.Tables[0].Rows.Count > 0)
        {
            for (int kv = 0; kv < dsProduct.Tables[0].Rows.Count; kv++)
            {
                pdocnm_pro = dsProduct.Tables[0].Rows[kv]["Doc_Name"].ToString();
                pdocaddr_pro = dsProduct.Tables[0].Rows[kv]["Doc_Address"].ToString();
                pphno_pro = dsProduct.Tables[0].Rows[kv]["Doc_Phone"].ToString();
                pemail_pro = dsProduct.Tables[0].Rows[kv]["Doc_Email"].ToString();
                if (dsProduct.Tables[0].Rows[kv]["Doc_DOB_DDMMYYYY"].ToString() != "1900-01-01")
                {
                    pdob_pro = DateTime.Now.ToString(dsProduct.Tables[0].Rows[kv]["Doc_DOB_DDMMYYYY"].ToString());
                }

                if (dsProduct.Tables[0].Rows[kv]["Doc_DOW_DDMMYYYY"].ToString() != "1900-01-01")
                {
                    pdow_pro = DateTime.Now.ToString(dsProduct.Tables[0].Rows[kv]["Doc_DOW_DDMMYYYY"].ToString());
                }
                pqua_pro = dsProduct.Tables[0].Rows[kv]["Doc_QuaName"].ToString();
                pspec_pro = dsProduct.Tables[0].Rows[kv]["Doc_Special_Name"].ToString();
                pcat_pro = dsProduct.Tables[0].Rows[kv]["Doc_Cat_Name"].ToString();
                pter_pro = dsProduct.Tables[0].Rows[kv]["Territory_Name"].ToString();
                pclass_pro = dsProduct.Tables[0].Rows[kv]["Doc_ClsName"].ToString();
                pgender_pro = dsProduct.Tables[0].Rows[kv]["Sex"].ToString();
                pagegroup_pro = dsProduct.Tables[0].Rows[kv]["Age_Group"].ToString();
                prem_pro = dsProduct.Tables[0].Rows[kv]["Remarks"].ToString();
            }
        }
    }

    private void FillDocDetails()
    {
        str1 = "Select H.Sf_Code,Doc_Name,Doc_Address,Doc_Phone,Doc_Email,convert(varchar(10),Doc_DOB,126)Doc_DOB_DDMMYYYY,convert(varchar(10),Doc_DOW,126)Doc_DOW_DDMMYYYY,H.Doc_Qual,H.Doc_Special_Code,H.Doc_Cat_Code,H.Territory_Code,H.Doc_Class_Code,Remarks,Doc_QuaName,Doc_Cat_Name,Doc_Special_Name," +
            "Territory_Name,Doc_ClsName,H.Sex,H.Age From Mas_Proposed_Doctor_Details_History H join Mas_Doc_Qualification Q on H.Doc_Qual=Q.Doc_QuaCode " +
            "and H.Division_Code=Q.Division_Code join Mas_Doctor_Category C on H.Doc_Cat_Code=C.Doc_Cat_Code and H.Division_Code=C.Division_Code join Mas_Doctor_Speciality S " +
            "on " +
                "H.Doc_Special_Code=S.Doc_Special_Code and H.Division_Code=S.Division_Code join Mas_Territory_Creation T " +
            "on " +
            "H.Territory_Code=T.Territory_Code and H.Division_Code=T.Division_Code join Mas_Doc_Class MC on H.Doc_Class_Code=MC.Doc_ClsCode " +
            "and H.Division_Code=MC.Division_Code and Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "' and H.Row_Max_Sln " +
            "in (Select Max(Row_Max_Sln) from Mas_Proposed_Doctor_Details_History where Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "') ";
        dsProduct = db_ER.Exec_DataSet(str1);
        if (dsProduct.Tables[0].Rows.Count > 0)
        {
            for (int kv = 0; kv < dsProduct.Tables[0].Rows.Count; kv++)
            {
                hfledid.Value = dsProduct.Tables[0].Rows[kv]["Sf_Code"].ToString();
                txtdocname.Text =  dsProduct.Tables[0].Rows[kv]["Doc_Name"].ToString();
                txtaddr.Text = dsProduct.Tables[0].Rows[kv]["Doc_Address"].ToString();
                txtphone.Text = dsProduct.Tables[0].Rows[kv]["Doc_Phone"].ToString();
                txtemail.Text = dsProduct.Tables[0].Rows[kv]["Doc_Email"].ToString();
                txtdob.Text = "";
                if (dsProduct.Tables[0].Rows[kv]["Doc_DOB_DDMMYYYY"].ToString()!= "1900-01-01")
                { 
                    txtdob.Text = DateTime.Now.ToString(dsProduct.Tables[0].Rows[kv]["Doc_DOB_DDMMYYYY"].ToString());
                }
                
                txtdow.Text = "";
                if(dsProduct.Tables[0].Rows[kv]["Doc_DOW_DDMMYYYY"].ToString()!= "1900-01-01")
                { 
                    txtdow.Text = DateTime.Now.ToString(dsProduct.Tables[0].Rows[kv]["Doc_DOW_DDMMYYYY"].ToString());
                }
                if(ddlqua.Items.FindByValue(dsProduct.Tables[0].Rows[kv]["Doc_Qual"].ToString()) !=null)
                { 
                    ddlqua.SelectedValue = dsProduct.Tables[0].Rows[kv]["Doc_Qual"].ToString();
                }
                if(ddlspec.Items.FindByValue(dsProduct.Tables[0].Rows[kv]["Doc_Special_Code"].ToString())!=null)
                { 
                    ddlspec.SelectedValue = dsProduct.Tables[0].Rows[kv]["Doc_Special_Code"].ToString();
                }
                if(ddlcategory.Items.FindByValue(dsProduct.Tables[0].Rows[kv]["Doc_Cat_Code"].ToString())!=null)
                { 
                    ddlcategory.SelectedValue = dsProduct.Tables[0].Rows[kv]["Doc_Cat_Code"].ToString();
                }
                if(ddlterr.Items.FindByValue(dsProduct.Tables[0].Rows[kv]["Territory_Code"].ToString())!=null)
                { 
                    ddlterr.SelectedValue = dsProduct.Tables[0].Rows[kv]["Territory_Code"].ToString();
                }
                if (ddlclass.Items.FindByValue(dsProduct.Tables[0].Rows[kv]["Doc_Class_Code"].ToString()) != null)
                {
                    ddlclass.SelectedValue = dsProduct.Tables[0].Rows[kv]["Doc_Class_Code"].ToString();
                }
                if (ddlgender.Items.FindByValue(dsProduct.Tables[0].Rows[kv]["Sex"].ToString()) != null)
                {
                    ddlgender.SelectedValue = dsProduct.Tables[0].Rows[kv]["Sex"].ToString();
                }
                if (ddlagegroup.Items.FindByValue(dsProduct.Tables[0].Rows[kv]["Age"].ToString()) != null)
                {
                    ddlagegroup.SelectedValue = dsProduct.Tables[0].Rows[kv]["Age"].ToString();
                }
                txtrem.Text = dsProduct.Tables[0].Rows[kv]["Remarks"].ToString();
            }
        }
    }
    private void FillProduct()
    {
        str1 = "Select P.Product_Detail_Code,P.Product_Detail_Name,P.Product_Sale_Unit From Mas_Product_Detail P where P.Product_Active_Flag = 0 and P.Division_Code = '" + pdiv_code + "'  and P.Product_Active_Flag = 0 order by Product_Detail_Name";

        dsProduct = db_ER.Exec_DataSet(str1);

        ddlproducts.DataTextField = "Product_Detail_Name";
        ddlproducts.DataValueField = "Product_Detail_Code";
        ddlproducts.DataSource = dsProduct;
        ddlproducts.DataBind();
        ddlproducts.Items.Insert(0, new ListItem("---Select---", ""));

    }
    private void FillPromote()
    {
          str1 = "Select P.Product_Detail_Code,P.Product_Detail_Name,P.Product_Sale_Unit,Product_Checked,No_Of_Priority,IsNull(D.Product_Detail_Code, 0)Upcode  From Mas_Proposed_Doctor_Details_Promoted D join Mas_Product_Detail P on D.Product_Detail_Code = P.Product_Detail_Code  and P.Product_Active_Flag = 0 and P.Division_Code = '" + hdiv.Value + "' and D.Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "' and D.Row_Max_Sln in (Select Max(Row_Max_Sln) from Mas_Proposed_Doctor_Details_Promoted where Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "')  and Product_Checked in (0,1)  order by No_Of_Priority";

        dsProduct = db_ER.Exec_DataSet(str1);
        prolen = dsProduct.Tables[0].Rows.Count - 1;
        hprolen.Value = prolen.ToString();
        if (dsProduct.Tables[0].Rows.Count > 0)
        {
            //btnSubmit.Visible = true;
            prdpres.Visible = true;
            iddocdet.Visible = true;
            idrem.Visible = true;
            DataTable dt = new DataTable();
            //dt.Columns.AddRange(new DataColumn[3] { new DataColumn("ItemId", typeof(int)),
            //new DataColumn("ItemName", typeof(string)),
            //new DataColumn("ItemQuantity",typeof(string)) });
            dt.Columns.AddRange(new DataColumn[10] {
                new DataColumn("Product_Detail_Code1",typeof(string)),
                new DataColumn("Upcode1",typeof(string)),
                new DataColumn("Product_Detail_Name1",typeof(string)),
                new DataColumn("Product_Checked1",typeof(string)),
                new DataColumn("Noofpriority1",typeof(string)),
                new DataColumn("Product_Detail_Code2",typeof(string)),
                new DataColumn("Upcode2",typeof(string)),
                new DataColumn("Product_Detail_Name2",typeof(string)),
                new DataColumn("Product_Checked2",typeof(string)),
                new DataColumn("Noofpriority2",typeof(string))});

            int idvde = 0;
            int sln = 1;
            for (int kv = 0; kv <= dsProduct.Tables[0].Rows.Count-1; kv++)
            {
                idvde = sln % 2;
                if(idvde==0)
                {
                    Lst2.Add(dsProduct.Tables[0].Rows[kv]["Product_Detail_Code"].ToString()+"~"+ dsProduct.Tables[0].Rows[kv]["Upcode"].ToString() + "~" + dsProduct.Tables[0].Rows[kv]["Product_Detail_Name"].ToString() + "~" + dsProduct.Tables[0].Rows[kv]["Product_Checked"].ToString() + "~" + dsProduct.Tables[0].Rows[kv]["No_Of_Priority"].ToString());
                } else
                {
                    Lst1.Add(dsProduct.Tables[0].Rows[kv]["Product_Detail_Code"].ToString() + "~" + dsProduct.Tables[0].Rows[kv]["Upcode"].ToString() + "~" + dsProduct.Tables[0].Rows[kv]["Product_Detail_Name"].ToString() + "~" + dsProduct.Tables[0].Rows[kv]["Product_Checked"].ToString() + "~" + dsProduct.Tables[0].Rows[kv]["No_Of_Priority"].ToString());
                }
                sln = sln + 1;
            }
            if(Lst1.Count>0)
            {
                int totgrdrw = 0;
                string lstval = "";
                string sp1 = "", sp2 = "", sp3 = "", sp4 = "", sp5 = "";
                int lstchk = 1;
                for(int kv=0;kv<=Lst1.Count-1;kv++)
                {
                    lstval = ""; sp1=""; sp2 = ""; sp3 = ""; sp4 = ""; sp5 = "";
                    if (lstchk <= Lst2.Count)
                    {
                        lstval = Lst2[kv];
                    } 
                    if(Lst1[kv]!=null)
                    {
                        string [] splstr1 = Lst1[kv].ToString().Split('~');
                        if(lstval!="")
                        { 
                            string[] splstr2 = lstval.ToString().Split('~');
                            sp1 = splstr2[0];
                            sp2 = splstr2[1];
                            sp3 = splstr2[2];
                            sp4 = splstr2[3];
                            sp5 = splstr2[4];
                        }
                        dt.Rows.Add(splstr1[0], splstr1[1], splstr1[2], splstr1[3], splstr1[4], sp1, sp2, sp3, sp4, sp5);
                        lstchk = lstchk + 1;
                        totgrdrw = totgrdrw + 1;
                    }
                   
                }
                grdprodpromo2.DataSource = dt;
                grdprodpromo2.DataBind();

                for (int kv = 0; kv <= grdprodpromo2.Rows.Count - 1; kv++)
                {
                    CheckBox ddlstrn = (CheckBox)grdprodpromo2.Rows[kv].Cells[4].FindControl("chkpname1");
                    ddlstrn.Visible = false;
                    ddlstrn = (CheckBox)grdprodpromo2.Rows[kv].Cells[4].FindControl("chkpname2");
                    ddlstrn.Visible = false;
                }

                if (lstval== "")
                { 
                    DropDownList ddlstr = (DropDownList)grdprodpromo2.Rows[grdprodpromo2.Rows.Count - 1].Cells[4].FindControl("ddlpri2");
                    ddlstr.Visible = false;
                    CheckBox chkpnamestr = (CheckBox)grdprodpromo2.Rows[grdprodpromo2.Rows.Count - 1].Cells[4].FindControl("chkpname2");
                    chkpnamestr.Visible = false;
                }
            }
        } else
        {
            btnproprmote.Visible = false;
            grdprodpromo2.DataSource = null;
            grdprodpromo2.DataBind();
        }
 
        grdvwrnt = dsProduct.Tables[0].Rows.Count;
          
    }
    private void FillPrescribe()
    {
        gethprdpres.Value = "";
        str1 = "Select Product_Ord_Slno,Product_Detail_Code,Product_Detail_Name From Mas_Proposed_Doctor_Details_Prescribed D where D.Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "'  and D.Row_Max_Sln in (Select Max(Row_Max_Sln) from Mas_Proposed_Doctor_Details_Prescribed where Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "') order by Product_Ord_Slno";

        dsProduct = db_ER.Exec_DataSet(str1);
        if (dsProduct.Tables[0].Rows.Count > 0)
        {
            for (int kv = 0; kv < dsProduct.Tables[0].Rows.Count; kv++)
            {
                gethprdpres.Value = gethprdpres.Value + dsProduct.Tables[0].Rows[kv]["Product_Detail_Code"] + "@";
            }
        }
    }
     
    protected void grdprodpromo1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover",
        "this.originalcolor=this.style.backgroundColor;" + " this.style.backgroundColor='#FDCB0A';");

            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=this.originalcolor;");

        }
    }
    protected void grdprodpromo1_pro_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover",
        "this.originalcolor=this.style.backgroundColor;" + " this.style.backgroundColor='#FDCB0A';");

            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=this.originalcolor;");

        }
    }
    protected void grdprodprescribe_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover",
        "this.originalcolor=this.style.backgroundColor;" + " this.style.backgroundColor='#FDCB0A';");

            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=this.originalcolor;");

        }
    }
    protected void grdprodprescribe_pro_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover",
        "this.originalcolor=this.style.backgroundColor;" + " this.style.backgroundColor='#FDCB0A';");

            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=this.originalcolor;");

        }
    }
    protected void grdprodpromo2_RowDataBound(object sender, GridViewRowEventArgs e)
    {
         
        if(e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblget1 = (Label)e.Row.FindControl("lblchkpname1");
            if(lblget1.Text=="1")
            {
                CheckBox chkpname1 = (CheckBox)e.Row.FindControl("chkpname1");
                chkpname1.Checked = true;
            }
            Label lblget2 = (Label)e.Row.FindControl("lblchkpname2");
            if (lblget2.Text == "1")
            {
                CheckBox chkpname2 = (CheckBox)e.Row.FindControl("chkpname2");
                chkpname2.Checked = true;
            }
            HiddenField hfld1 = (HiddenField)e.Row.FindControl("hddlpri1");
            DropDownList drpdwn1 = (DropDownList)e.Row.FindControl("ddlpri1");
            drpdwn1.SelectedValue = hfld1.Value;

            HiddenField hfld2 = (HiddenField)e.Row.FindControl("hddlpri2");
            DropDownList drpdwn2 = (DropDownList)e.Row.FindControl("ddlpri2");
            drpdwn2.SelectedValue = hfld2.Value;
        }
        if(e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover",
        "this.originalcolor=this.style.backgroundColor;" + " this.style.backgroundColor='#FDCB0A';");

            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=this.originalcolor;");

        }
    }
    protected void grdprodpromo2_RowCreated(object sender, GridViewRowEventArgs e)
    {
        
    }
    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int colspan, string celltext, string backcolor, bool bRowspan)
    {
    }
     
    private void propromo()
    {
        str1 = "Select M.Product_Detail_Name,No_Of_Priority from  Mas_Proposed_Doctor_Details_Promoted P join Mas_Product_Detail M on P.Product_Detail_Code=M.Product_Detail_Code and P.Division_Code=M.Division_Code and M.Product_Active_Flag = 0 and P.Doc_Sln_Ccl_No='" + hexists.Value + "' and Product_Checked in(1) and No_Of_Priority>=0 and P.Row_Max_Sln in (Select Max(Row_Max_Sln) from Mas_Proposed_Doctor_Details_Promoted where Doc_Sln_Ccl_No='" + hexists.Value + "') order by No_Of_Priority ";
        DataSet ds1 = db_ER.Exec_DataSet(str1);
        grdprodpromo1.DataSource = ds1;
        grdprodpromo1.DataBind();
    }

    private void proprescribe()
    {
        str1 = "Select M.Product_Detail_Name from Mas_Proposed_Doctor_Details_Prescribed P join Mas_Product_Detail M on P.Product_Detail_Code=M.Product_Detail_Code and P.Division_Code=M.Division_Code and P.Doc_Sln_Ccl_No='" + hexists.Value + "' and P.Row_Max_Sln in (Select Max(Row_Max_Sln) from Mas_Proposed_Doctor_Details_Prescribed where Doc_Sln_Ccl_No='" + hexists.Value + "')  ";
        DataSet ds1 = db_ER.Exec_DataSet(str1);
        grdprodprescribe.DataSource = ds1;
        grdprodprescribe.DataBind();
        prescnt = ds1.Tables[0].Rows.Count;
    }

    private void propromo_pro()
    {
        str1 = "Select M.Product_Detail_Name,No_Of_Priority from  Mas_Proposed_Doctor_Details_Promoted P join Mas_Product_Detail M on P.Product_Detail_Code=M.Product_Detail_Code and P.Division_Code=M.Division_Code and M.Product_Active_Flag = 0 and P.Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "' and Product_Checked in(1) and No_Of_Priority>=0 and P.Row_Max_Sln in (Select Max(Row_Max_Sln) from Mas_Proposed_Doctor_Details_Promoted where Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "') order by No_Of_Priority ";
        DataSet ds1 = db_ER.Exec_DataSet(str1);
        grdprodpromo1_pro.DataSource = ds1;
        grdprodpromo1_pro.DataBind();
    }

    private void proprescribe_pro()
    {
        str1 = "Select M.Product_Detail_Name from Mas_Proposed_Doctor_Details_Prescribed P join Mas_Product_Detail M on P.Product_Detail_Code=M.Product_Detail_Code and P.Division_Code=M.Division_Code and P.Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "' and P.Row_Max_Sln in (Select Max(Row_Max_Sln) from Mas_Proposed_Doctor_Details_Prescribed where Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "')  ";
        DataSet ds1 = db_ER.Exec_DataSet(str1);
        grdprodprescribe_pro.DataSource = ds1;
        grdprodprescribe_pro.DataBind();
        prescnt_pro = ds1.Tables[0].Rows.Count;
    }


    protected void LoadDetails()
    {
        GetSf();
        ddlproducts.DataSource = null;
        ddlproducts.DataBind();
        //btnSubmit.Visible = false;
        hprdprescibe.Value = "";
        gethprdpres.Value = "";
        //lbldsp.Text = "";
        GetDivDetails();
        Qualification();
        Category();
        Speciality();
        Territory();
        Class();
        FillProduct();
        FillDocDetails_Exists();
        FillDocDetails_Pro();
        FillDocDetails();
        FillPromote();
        FillPrescribe();
        propromo();
        proprescribe();
        propromo_pro();
        proprescribe_pro();
    }
    protected void GetSf()
    {
        str1 = "Select Sf_Name,sf_Designation_Short_Name,Sf_HQ from Mas_Salesforce where Sf_Code='"+ psf +"'";
        cmd1 = new SqlCommand(str1, conn);
        dsProduct = db_ER.Exec_DataSet(str1);
        if (dsProduct.Tables[0].Rows.Count > 0)
        {
            phsf_name = dsProduct.Tables[0].Rows[0]["Sf_Name"].ToString() + " - " + dsProduct.Tables[0].Rows[0]["sf_Designation_Short_Name"].ToString() + " - " + dsProduct.Tables[0].Rows[0]["Sf_HQ"].ToString();
            hsf_name.Value = phsf_name;
        }
        if (psf != null) { 
        if (psf.ToString() == "pmt") { phsf_name = "Pmt - Pmt - "; hsf_name.Value = "Pmt - Pmt - "; }
        }
    }
     
    protected void btnave()
    {
        if (conn.State == ConnectionState.Closed) conn.Open();
        str1 = "delete from Mas_Proposed_Doctor_Details_History  where  Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "' and Sess_Id='" + psf + "'";
        cmd1 = new SqlCommand(str1, conn);
        int inttbl = cmd1.ExecuteNonQuery();
        conn.Close();

        if (conn.State == ConnectionState.Closed) conn.Open();
        string strdob = txtdob.Text;
        string strdow = txtdow.Text;
        str1 = "Insert into Mas_Proposed_Doctor_Details_History (Doc_Sln_Ccl_No,Row_Max_Sln,Sess_Id,Sess_Name,Sf_Code,Doc_Name,Doc_Address,Doc_Phone,Doc_Email,Doc_DOB,Doc_DOW,Doc_Qual,Doc_Special_Code,Doc_Cat_Code,Territory_Code,Doc_Class_Code,Remarks,Division_Code,Act_Status,Crdt,Sex,Age) values ('" + pDoc_Sln_Ccl_No + "','" + hRowSln.Value + "','" + psf + "','" + hsf_name.Value + "','" + hsf.Value + "','" + txtdocname.Text.ToString().Trim() + "','" + txtaddr.Text + "','" + txtphone.Text + "','" + txtemail.Text + "','" + strdob + "','" + strdow + "','" + ddlqua.SelectedValue + "','" + ddlspec.SelectedValue + "','" + ddlcategory.SelectedValue + "','" + ddlterr.SelectedValue + "','" + ddlclass.SelectedValue + "','" + txtrem.Text + "','" + hdiv.Value + "',0,getdate(),'" + ddlgender.SelectedValue + "','" + ddlagegroup.SelectedValue + "') ";
        cmd1 = new SqlCommand(str1, conn);
        int editflg = cmd1.ExecuteNonQuery();
        conn.Close();
    }
    protected void btnEdit_Click(object sender, EventArgs e)
    {
        RowSln();
        btnave();
        //ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('CCL Changes Proposal has been Updated')</script>");
        Response.Redirect("Listed_Dr_Ccl_Approval_Change.aspx?qry=3&Doc_Sln_Ccl_No=" + pDoc_Sln_Ccl_No + "&appsf=" + pappsf + "&sf=" + psf + "&promo=y");
        FillDocDetails_Pro();
        FillDocDetails();
        propromo_pro();
        proprescribe_pro();
    }
    protected void btnReject_Click(object sender, EventArgs e)
    {
        RowSln();
        if (conn.State == ConnectionState.Closed) conn.Open();
        str1 = "Update Mas_Proposed_Doctor_Details set Act_Status=1,Deactdt=getdate(),Reject_Reason='" + txtrej.Text +"',Reject_By='"+ psf +"',Reject_ByName='"+ hsf_name.Value + "',Rej_Level='" + hRowSln.Value + "' where Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "'";
        cmd1 = new SqlCommand(str1, conn);
        int rejflg = cmd1.ExecuteNonQuery();
        conn.Close();
        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('CCL Changes  Rejected!!!!');window.opener.location.reload();window.opener.document.getElementById('form1').click();window.close();</script>");
    }
    protected void btnApprove_Click(object sender, EventArgs e)
    {
        RowSln();
        if (conn.State == ConnectionState.Closed) conn.Open();
        str1 = "Update Mas_Proposed_Doctor_Details_Row_Slno set Approve_Status=1,Approve_Date=getdate() where Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "' and Sess_Id='" + pappsf + "'";
        cmd1 = new SqlCommand(str1, conn);
        int apprvflg = cmd1.ExecuteNonQuery();
        conn.Close();

        if(psf=="pmt")
        {

            if (conn.State == ConnectionState.Closed) conn.Open();
            str1 = "Select IsNull(Max(ListedDrCode),0)+1 lstdr from Mas_ListedDr ";
            cmd1 = new SqlCommand(str1, conn);
            DataTable tbl = new DataTable();
            tbl.Load(cmd1.ExecuteReader());
            DataSet ds1 = new DataSet();
            ds1.Clear();
            ds1.Tables.Add(tbl);
            conn.Close();
            if(ds1.Tables[0].Rows.Count>0)
            { 
                if (conn.State == ConnectionState.Closed) conn.Open();
                str1 = "insert into Mas_ListedDr (ListedDrCode,Sf_Code,ListedDr_Name,ListedDr_Address1,ListedDr_Phone,ListedDr_Email,ListedDr_DOB,ListedDr_DOW,Doc_Special_Code,Doc_Cat_Code,Territory_Code,Doc_QuaCode,ListedDr_Active_Flag,ListedDr_Created_Date,ListedDr_Sl_No,Division_Code,SLVNo,Doc_ClsCode,LastUpdt_Date,Doc_Cat_ShortName,Doc_Spec_ShortName,Doc_Qua_Name,Doc_Class_ShortName,Listeddr_App_Mgr,Geo_Tag_Count,ListedDr_Sex,Age) values ('" + ds1.Tables[0].Rows[0]["lstdr"] + "','" + hfledid.Value + "','"+ txtdocname.Text + "','" + txtaddr.Text + "','" + txtphone.Text + "','" + txtemail.Text + "','" + txtdob.Text + "','" + txtdow.Text + "','" + ddlspec.SelectedValue + "','" + ddlcategory.SelectedValue + "','" + ddlterr.SelectedValue + "','" + ddlqua.SelectedValue + "',0,getdate(),'" + ds1.Tables[0].Rows[0]["lstdr"] + "','" + hdiv.Value + "','" + ds1.Tables[0].Rows[0]["lstdr"] + "','" + ddlclass.SelectedValue + "',getdate(),'" + ddlcategory.SelectedItem.Text + "','" + ddlspec.SelectedItem.Text + "','" + ddlqua.SelectedItem.Text + "','" + ddlclass.SelectedItem.Text + "','" + hsf_name.Value + "','1','" + ddlgender.SelectedValue + "','" + ddlagegroup.SelectedValue + "') ";
                cmd1 = new SqlCommand(str1, conn);
                apprvflg = cmd1.ExecuteNonQuery();
                conn.Close();

                if (conn.State == ConnectionState.Closed) conn.Open();
                str1 = "update Mas_ListedDr set  ListedDr_Active_Flag=1,ListedDr_Deactivate_Date=getdate() where ListedDrCode='" + hdoc.Value + "'";
                cmd1 = new SqlCommand(str1, conn);
                apprvflg = cmd1.ExecuteNonQuery();
                conn.Close();

                if (conn.State == ConnectionState.Closed) conn.Open();
                str1 = "update Mas_Proposed_Doctor_Details set Listed_Dr_Code='"+ ds1.Tables[0].Rows[0]["lstdr"] + "' where Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "'";
                cmd1 = new SqlCommand(str1, conn);
                apprvflg = cmd1.ExecuteNonQuery();
                conn.Close();

                if (conn.State == ConnectionState.Closed) conn.Open();
                str1 = "update Mas_Proposed_Doctor_Details set Act_Status=2 where Doc_Sln_Ccl_No='" + hexists.Value + "'";
                cmd1 = new SqlCommand(str1, conn);
                apprvflg = cmd1.ExecuteNonQuery();
                conn.Close();

                

            }
        }

        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('CCL Changes  Approved!!!!');window.opener.location.reload();window.opener.document.getElementById('form1').click();window.close();</script>");
    }
    protected void RowSln()
    {
        if (conn.State == ConnectionState.Closed) conn.Open();
        str1 = "Select Row_Max_Sln from Mas_Proposed_Doctor_Details_Row_Slno where Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "' and Sess_Id='"+ psf + "' ";
        cmd1 = new SqlCommand(str1, conn);
        DataTable tbl = new DataTable();
        tbl.Load(cmd1.ExecuteReader());
        DataSet ds1 = new DataSet();
        ds1.Clear();
        ds1.Tables.Add(tbl);
        conn.Close();
        if(ds1.Tables[0].Rows.Count==0)
        { 
            if (conn.State == ConnectionState.Closed) conn.Open();
            str1 = "Insert into Mas_Proposed_Doctor_Details_Row_Slno Select '" + pDoc_Sln_Ccl_No + "','"+ psf +"','"+ hsf_name.Value + "',IsNull((Select Max(Row_Max_Sln)+1 from Mas_Proposed_Doctor_Details_Row_Slno where Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "'),1),0,'' ";
            cmd1 = new SqlCommand(str1, conn);
            int rslnflg = cmd1.ExecuteNonQuery();
            conn.Close();
        }
        if (conn.State == ConnectionState.Closed) conn.Open();
        str1 = "Select Row_Max_Sln from Mas_Proposed_Doctor_Details_Row_Slno where Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "' and Sess_Id='" + psf + "' ";
        cmd1 = new SqlCommand(str1, conn);
        tbl = new DataTable();
        tbl.Load(cmd1.ExecuteReader());
        ds1 = new DataSet();
        ds1.Clear();
        ds1.Tables.Add(tbl);
        conn.Close();
        if (ds1.Tables[0].Rows.Count > 0)
        {
            hRowSln.Value = ds1.Tables[0].Rows[0]["Row_Max_Sln"].ToString();
        }
    }
    protected void btnproprmote_Click(object sender, EventArgs e)
    {
        RowSln();
        btnave();
        if (conn.State == ConnectionState.Closed) conn.Open();
        str1 = "delete from Mas_Proposed_Doctor_Details_Promoted where Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "' and Sess_Id='" + psf + "'";
        cmd1 = new SqlCommand(str1, conn);
        int inttbl = cmd1.ExecuteNonQuery();
        conn.Close();

        string sln = string.Empty;
        int phUpcode = 0;
        int phUpcode1 = 0;
        int phUpcode2 = 0;
        int ppriorty = 0;
        string pcde = string.Empty;
        string pcde1 = string.Empty;
        string pcde2 = string.Empty;
        string pchkpname = string.Empty;
        string pchkpname1 = string.Empty;
        string pchkpname2 = string.Empty;
        string pddlpri1 = string.Empty;
        string pddlpri2 = string.Empty;

        DataTable tbl = new DataTable();
        tbl.Columns.Add(new DataColumn("Doc_Sln_Ccl_No", typeof(decimal)));
        tbl.Columns.Add(new DataColumn("Row_Max_Sln", typeof(int)));
        tbl.Columns.Add(new DataColumn("Sess_Id", typeof(string)));
        tbl.Columns.Add(new DataColumn("Sess_Name", typeof(string)));
        tbl.Columns.Add(new DataColumn("Product_Detail_Code", typeof(string)));
        tbl.Columns.Add(new DataColumn("Product_Checked", typeof(string)));
        tbl.Columns.Add(new DataColumn("No_Of_Priority", typeof(Int32)));
        tbl.Columns.Add(new DataColumn("Division_Code", typeof(string)));
        tbl.Columns.Add(new DataColumn("Act_Status", typeof(string)));
        tbl.Columns.Add(new DataColumn("Crdt", typeof(DateTime)));

        List<string> lst3 = new List<string>();

        //grdvwrnt = grdvwrnt - 1;
        foreach (GridViewRow gridRow in grdprodpromo2.Rows)
        {

            Label hUpcode1 = (Label)gridRow.Cells[0].FindControl("hUpcode1");
            phUpcode1 = Convert.ToInt32(hUpcode1.Text.ToString());

            Label lblpcde1 = (Label)gridRow.Cells[0].FindControl("lblpcde1");
            pcde1 = lblpcde1.Text;

            pchkpname1 = "0";
            CheckBox chkpname1 = (CheckBox)gridRow.Cells[1].FindControl("chkpname1");
            if (chkpname1.Checked) { pchkpname1 = "1"; }

            DropDownList ddlpri1 = (DropDownList)gridRow.Cells[2].FindControl("ddlpri1");
            pddlpri1 = ddlpri1.SelectedValue.ToString();

            if (pddlpri1.ToString() != "" && pddlpri1.ToString() != "-1")
            {
                if (chkpname1.Checked == false) { chkpname1.Checked = true; pchkpname1 = "1"; }
            }
            else
            {
                chkpname1.Checked = false; pchkpname1 = "0";
            }

            lst3.Add(phUpcode1 + "~" + pcde1 + "~" + pchkpname1 + "~" + pddlpri1);

            phUpcode2 = -1;
            Label hUpcode2 = (Label)gridRow.Cells[4].FindControl("hUpcode2");
            if (hUpcode2.Text.ToString() != "")
            {
                phUpcode2 = Convert.ToInt32(hUpcode2.Text.ToString());
            }

            Label lblpcde2 = (Label)gridRow.Cells[4].FindControl("lblpcde2");
            pcde2 = lblpcde2.Text;

            pchkpname2 = "0";
            CheckBox chkpname2 = (CheckBox)gridRow.Cells[5].FindControl("chkpname2");
            if (chkpname2.Checked) { pchkpname2 = "1"; }

            DropDownList ddlpri2 = (DropDownList)gridRow.Cells[6].FindControl("ddlpri2");
            pddlpri2 = ddlpri2.SelectedValue.ToString();

            if (pddlpri2.ToString() != "" && pddlpri2.ToString() != "-1")
            {
                if (chkpname2.Checked == false) { chkpname2.Checked = true; pchkpname2 = "1"; }
            }
            else
            {
                chkpname2.Checked = false; pchkpname2 = "0";
            }

            lst3.Add(phUpcode2 + "~" + pcde2 + "~" + pchkpname2 + "~" + pddlpri2);

        }
        for (int kv = 0; kv < lst3.Count; kv++)
        {

            string[] splstr3 = lst3[kv].ToString().Split('~');

            phUpcode = Convert.ToInt32(splstr3[0]);
            pcde = splstr3[1];
            pchkpname = splstr3[2];
            ppriorty = 0;
            if (splstr3[3] != "")
            {
                ppriorty = Convert.ToInt32(splstr3[3]);
            }

            //if (phUpcode > 0)
            //{
            //    if (conn.State == ConnectionState.Closed) conn.Open();
            //    str1 = "Update Mas_Proposed_Doctor_Details_Promoted set Product_Detail_Code='" + pcde + "'" +
            //        ",Product_Checked='" + pchkpname + "',No_Of_Priority='" + ppriorty + "',Updt=getdate() where Doc_Sln_Ccl_No='" + headersln + "' and Product_Detail_Code='" + pcde + "' ";
            //    cmd1 = new SqlCommand(str1, conn);
            //    DataTable tbl1 = new DataTable();
            //    tbl1 = new DataTable();
            //    dsComData = new DataSet();
            //    tbl1.Load(cmd1.ExecuteReader());
            //    conn.Close();
            //}
            //else
            //{
            if (phUpcode != -1)
            {
                DataRow dr1 = tbl.NewRow();
                tbl.Rows.Add(dr1);
                dr1["Doc_Sln_Ccl_No"] = pDoc_Sln_Ccl_No;
                dr1["Row_Max_Sln"] = hRowSln.Value;
                dr1["Sess_Id"] = psf;
                dr1["Sess_Name"] = hsf_name.Value;
                dr1["Product_Detail_Code"] = pcde;
                dr1["Product_Checked"] = pchkpname;
                dr1["No_Of_Priority"] = ppriorty;
                dr1["Division_Code"] = hdiv.Value.ToString();
                dr1["Act_Status"] = 0;
                dr1["Crdt"] = DateTime.Now;

            }
            //}

        }
        try
        {
            if (tbl.Rows.Count > 0)
            {
                SqlBulkCopy objbulk = new SqlBulkCopy(conn);
                objbulk.DestinationTableName = "Mas_Proposed_Doctor_Details_Promoted";
                objbulk.ColumnMappings.Add("Doc_Sln_Ccl_No", "Doc_Sln_Ccl_No");
                objbulk.ColumnMappings.Add("Row_Max_Sln", "Row_Max_Sln");
                objbulk.ColumnMappings.Add("Sess_Id", "Sess_Id");
                objbulk.ColumnMappings.Add("Sess_Name", "Sess_Name");
                objbulk.ColumnMappings.Add("Product_Detail_Code", "Product_Detail_Code");
                objbulk.ColumnMappings.Add("Product_Checked", "Product_Checked");
                objbulk.ColumnMappings.Add("No_Of_Priority", "No_Of_Priority");
                objbulk.ColumnMappings.Add("Division_Code", "Division_Code");
                objbulk.ColumnMappings.Add("Act_Status", "Act_Status");
                objbulk.ColumnMappings.Add("Crdt", "Crdt");
                if (conn.State == ConnectionState.Closed) conn.Open();
                objbulk.WriteToServer(tbl);
                conn.Close();
                //ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('CCL Changes Promoted has been Updated')</script>");
                //FillPromote();
                //propromo();
                //FillDocDetails();
                Response.Redirect("Listed_Dr_Ccl_Approval_Change.aspx?qry=1&Doc_Sln_Ccl_No=" + pDoc_Sln_Ccl_No + "&appsf=" + pappsf + "&sf=" + psf + "&promo=y");
            }
       
        }
        catch (Exception ex)
        {

        }
    }
    protected void btnprescribe_Click(object sender, EventArgs e)
    {
        RowSln();
        btnave();
        if (conn.State == ConnectionState.Closed) conn.Open();
        str1 = "delete from Mas_Proposed_Doctor_Details_Prescribed  where  Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "' and Sess_Id='" + psf + "'";
        cmd1 = new SqlCommand(str1, conn);
        int inttbl = cmd1.ExecuteNonQuery();
        conn.Close();

        if (hprdprescibe.Value != "")
        {
            string[] splstrpres = hprdprescibe.Value.ToString().Split('$');
            for (int kv = 0; kv < (splstrpres.Length - 1); kv++)
            {
                if (splstrpres[kv] != "")
                {
                    string[] splstrpresprd = splstrpres[kv].ToString().Split('#');
                    string spp1 = splstrpresprd[0];
                    string spp2 = splstrpresprd[1];
                    string spp3 = splstrpresprd[2];

                    if (conn.State == ConnectionState.Closed) conn.Open();
                    str1 = "delete from Mas_Proposed_Doctor_Details_Prescribed  where  Doc_Sln_Ccl_No='" + pDoc_Sln_Ccl_No + "' and Sess_Id='" + psf + "' and Product_Detail_Code='"+ spp2 + "'";
                    cmd1 = new SqlCommand(str1, conn);
                    inttbl = cmd1.ExecuteNonQuery();
                    conn.Close();

                    if (conn.State == ConnectionState.Closed) conn.Open();
                    str1 = "Insert into Mas_Proposed_Doctor_Details_Prescribed (Doc_Sln_Ccl_No,Row_Max_Sln,Sess_Id,Sess_Name,Product_Ord_Slno,Product_Detail_Code,Product_Detail_Name,Division_Code,Act_Status,Crdt) values ('" + pDoc_Sln_Ccl_No + "','" + hRowSln.Value + "','" + psf + "','" + hsf_name.Value + "','" + spp1 + "','" + spp2 + "','" + spp3 + "','" + hdiv.Value + "',0,getdate()) ";
                    cmd1 = new SqlCommand(str1, conn);
                    inttbl = cmd1.ExecuteNonQuery();
                    conn.Close();
                   
                }
            }
            //ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('CCL Changes Prescribed has been Updated')</script>");
            //FillPrescribe();
            //proprescribe();
            //FillDocDetails_Pro();
            //FillDocDetails();
            //propromo_pro();
            //proprescribe_pro();
            Response.Redirect("Listed_Dr_Ccl_Approval_Change.aspx?qry=2&Doc_Sln_Ccl_No=" + pDoc_Sln_Ccl_No + "&appsf=" + pappsf + "&sf=" + psf + "&promo=y");
        }
        

    }
}