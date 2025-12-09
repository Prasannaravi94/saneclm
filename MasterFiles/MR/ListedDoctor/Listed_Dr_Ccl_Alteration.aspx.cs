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

public partial class MasterFiles_Options_MR_ListedDoctor_Listed_Dr_Ccl_Alteration : System.Web.UI.Page
{
    SqlCommand cmd1;
    string str1 = "", psf="", phsf_name="";
    SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
    public string pdocnm,pdocaddr,pphno,pemail,pdob,pdow,pqua,pspec,pcat,pter,pclass, pgender, pagegroup, prem, pexists;
    public int prescnt = 0;
    public int DOMSln = 0;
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
        if(Session["div_code"]!=null)
        { 
            div_code = Session["div_code"].ToString();
            psf = Session["sf_code"].ToString();
            phsf_name = Session["sf_name"].ToString() +" - " + Session["Designation_Short_Name"].ToString() + " - " + Session["Sf_HQ"].ToString();
            hdiv.Value = div_code;
            hsf.Value = psf;
            hsf_name.Value = phsf_name;
        }

        if (div_code==null)
        {
            div_code = hdiv.Value;
            psf = hsf.Value;
            phsf_name = hsf_name.Value;
        }

        btnGo.Focus();
        if (!Page.IsPostBack)
        {
            FillManagers();
            //FillColor();
          
            //menu1.Title = this.Page.Title;
            //menu1.FindControl("btnBack").Visible = false;
            if(Session["sf_type"]!=null)
            {
                if (Session["sf_type"].ToString() =="1")
                { 
                    ddlFieldForce.SelectedValue = Session["Sf_Code"].ToString();
                    ddlFieldForce_SelectedIndexChanged(null, null);
                }
            }
        }
        //FillColor();
        //hHeading.InnerText = Page.Title;

        //sfdiv = hsfdiv.Value;
       // if (sfdiv == "" || sfdiv == null)
       // {
         //   btndivback.Visible = true;
       // }
        if (Session["sf_type"].ToString() == "1")
        {
            UserControl_MR_Menu c1 =
                (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
            Divid.Controls.Add(c1);
            c1.FindControl("btnBack").Visible = false;
            c1.Title = this.Page.Title;


            //ddlFieldForce.SelectedValue = Session["sf_code"].ToString();
           // ddlFieldForce.Enabled = false;
        }
        else if (Session["sf_type"].ToString() == "2")
        {
            UserControl_MGR_Menu c1 =
            (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
            Divid.Controls.Add(c1);
            c1.FindControl("btnBack").Visible = false;
            c1.Title = this.Page.Title;
            Session["backurl"] = "Listed_Dr_Ccl_Alteration.aspx";

            // Fill_MGR_Rpt();
        }
        else
        {
            if (Session["div_code"] != null)
            {
                UserControl_MenuUserControl c1 =
            (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(c1);
                //c1.FindControl("btnBack").Visible = true;
                c1.Title = this.Page.Title;
            }
            else if (Session["div_code"] == null)
            {
                UserControl_pnlMenu c1 =
            (UserControl_pnlMenu)LoadControl("~/UserControl/pnlMenu.ascx");
                Divid.Controls.Add(c1);
                //c1.FindControl("btnBack").Visible = true;
                c1.Title = this.Page.Title;
            }
        }
    }
    private void FillManagers()
    {
        string div = div_code.ToString() + ",";
        str1 = "select '' Sf_Code,'---select---' sf_desig_hq union select sf_code,sf_desig_hq from fn_Sf_Det('" + div + "', '"+ psf + "') where sf_type=1";
        dsFld = db_ER.Exec_DataSet(str1);
        ddlFieldForce.DataValueField = "Sf_Code";
        ddlFieldForce.DataTextField = "sf_desig_hq";
        ddlFieldForce.DataSource = dsFld;
        ddlFieldForce.DataBind();
    }
    private void Qualification()
    {
        dscom = sfd.Qualification(div_code);
        {
            ddlqua.DataValueField = "Doc_QuaCode";
            ddlqua.DataTextField = "Doc_QuaName";
            ddlqua.DataSource = dscom;
            ddlqua.DataBind();
        }
    }
    private void Category()
    {
        dscom = sfd.Category(div_code);
        {
            ddlcategory.DataValueField = "Doc_Cat_Code";
            ddlcategory.DataTextField = "Doc_Cat_Name";
            ddlcategory.DataSource = dscom;
            ddlcategory.DataBind();
        }
    }
    private void Speciality()
    {
        dscom = sfd.Speciality(div_code);
        {
            ddlspec.DataValueField = "Doc_Special_Code";
            ddlspec.DataTextField = "Doc_Special_Name";
            ddlspec.DataSource = dscom;
            ddlspec.DataBind();
        }
    }
    private void Territory()
    {
        dscom = sfd.Territory(div_code,ddlFieldForce.SelectedValue);
        {
            ddlterr.DataValueField = "Territory_Code";
            ddlterr.DataTextField = "Territory_Name";
            ddlterr.DataSource = dscom;
            ddlterr.DataBind();
        }
    }
    private void Class()
    {
        dscom = sfd.Class(div_code);
        {
            ddlclass.DataValueField = "Doc_ClsCode";
            ddlclass.DataTextField = "Doc_ClsName";
            ddlclass.DataSource = dscom;
            ddlclass.DataBind();
        }
    }
    protected DataSet FillPriority()
    {
        //str1 = "Select '-1' id ,'---Select Priority---' name,'' Product_Detail_Name,1 typ union all Select '0' id,'0' name,'' Product_Detail_Name,2 typ union all Select cast(ROW_NUMBER() OVER (ORDER BY Product_Detail_Name) as varchar) id,cast(ROW_NUMBER() OVER (ORDER BY Product_Detail_Name) as varchar) name,Product_Detail_Name,3 typ  From Mas_Product_Detail P where P.Division_Code = '" + div_code + "' and P.Product_Active_Flag = 0  order by typ,Product_Detail_Name";
        str1 = "Select '-1' id ,'---Select Priority---' name,'' Product_Detail_Name,1 typ union all Select cast(ROW_NUMBER() OVER (ORDER BY Product_Detail_Name) as varchar) id,cast(ROW_NUMBER() OVER (ORDER BY Product_Detail_Name) as varchar) name,Product_Detail_Name,2 typ  From Mas_Product_Detail P where P.Division_Code = '" + div_code + "' and P.Product_Active_Flag = 0  order by typ,Product_Detail_Name";
        dsProduct = db_ER.Exec_DataSet(str1);
        return dsProduct;
    }
    private void FillDocDetails()
    {
        str1 = "Select Doc_Name,Doc_Address,Doc_Phone,Doc_Email,convert(varchar(10),Doc_DOB,126)Doc_DOB_DDMMYYYY,convert(varchar(10),Doc_DOW,126)Doc_DOW_DDMMYYYY,Doc_Qual,Doc_Special_Code,Doc_Cat_Code,Territory_Code,Doc_Class_Code,Remarks,Reject_Reason,Sex,Age From Mas_Proposed_Doctor_Details H where Sf_Code = '" + ddlFieldForce.SelectedValue + "' and H.Division_Code = '" + div_code + "' ";

        dsProduct = db_ER.Exec_DataSet(str1);
        if (dsProduct.Tables[0].Rows.Count > 0)
        {
            for (int kv = 0; kv < dsProduct.Tables[0].Rows.Count; kv++)
            {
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
                if (ddlqua.Items.FindByValue(dsProduct.Tables[0].Rows[kv]["Doc_Qual"].ToString()) != null)
                {
                    ddlqua.SelectedValue = dsProduct.Tables[0].Rows[kv]["Doc_Qual"].ToString();
                }
                if (ddlspec.Items.FindByValue(dsProduct.Tables[0].Rows[kv]["Doc_Special_Code"].ToString()) != null)
                {
                    ddlspec.SelectedValue = dsProduct.Tables[0].Rows[kv]["Doc_Special_Code"].ToString();
                }
                if (ddlcategory.Items.FindByValue(dsProduct.Tables[0].Rows[kv]["Doc_Cat_Code"].ToString()) != null)
                {
                    ddlcategory.SelectedValue = dsProduct.Tables[0].Rows[kv]["Doc_Cat_Code"].ToString();
                }
                if (ddlterr.Items.FindByValue(dsProduct.Tables[0].Rows[kv]["Territory_Code"].ToString()) != null)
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
                txtrejreason.Text = dsProduct.Tables[0].Rows[kv]["Reject_Reason"].ToString();
            }
        }
    }
    private void FillPromote()
    {
        //str1 = "Select P.Product_Detail_Code,P.Product_Detail_Name,P.Product_Sale_Unit,Product_Checked,No_Of_Priority,IsNull(D.Product_Detail_Code, 0)Upcode  From Mas_Proposed_Doctor_Details H join Mas_Proposed_Doctor_Details_Promoted D on H.Doc_Sln_Ccl_No = D.Doc_Sln_Ccl_No and Sf_Code = '" + ddlFieldForce.SelectedValue + "'  join Mas_Product_Detail P1 on D.Product_Detail_Code = P1.Product_Detail_Code  and P1.Product_Active_Flag = 0 and P1.Division_Code = '" + div_code + "'   right outer join Mas_Product_Detail P on D.Product_Detail_Code = P.Product_Detail_Code   where P.Division_Code = '" + div_code + "' and P.Product_Active_Flag = 0  order by Product_Detail_Name";
        str1 = "Select P.Product_Detail_Code,P.Product_Detail_Name,P.Product_Sale_Unit,0 Product_Checked,'' No_Of_Priority,0 Upcode  From   Mas_Product_Detail P where P.Division_Code = '" + div_code + "' and P.Product_Active_Flag = 0  order by Product_Detail_Name";

        dsProduct = db_ER.Exec_DataSet(str1);
        prolen = dsProduct.Tables[0].Rows.Count - 1;
        hprolen.Value = prolen.ToString();
        if (dsProduct.Tables[0].Rows.Count > 0)
        {
            ddlproducts.DataTextField = "Product_Detail_Name";
            ddlproducts.DataValueField = "Product_Detail_Code";
            ddlproducts.DataSource = dsProduct;
            ddlproducts.DataBind();
            ddlproducts.Items.Insert(0, new ListItem("---Select---", ""));

            btnSubmit.Visible = true;
            btnClear.Visible = true;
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
                grdProdPromote.DataSource = dt;
                grdProdPromote.DataBind();

                if(lstval== "")
                { 
                    DropDownList ddlstr = (DropDownList)grdProdPromote.Rows[grdProdPromote.Rows.Count - 1].Cells[4].FindControl("ddlpri2");
                    ddlstr.Visible = false;
                    CheckBox chkpnamestr = (CheckBox)grdProdPromote.Rows[grdProdPromote.Rows.Count - 1].Cells[4].FindControl("chkpname2");
                    chkpnamestr.Visible = false;
                }
            }
        } else
        {
            grdProdPromote.DataSource = null;
            grdProdPromote.DataBind();
        }
 
        grdvwrnt = dsProduct.Tables[0].Rows.Count;
          
    }
    private void FillPrescribe()
    {
        str1 = "Select Product_Ord_Slno,Product_Detail_Code,Product_Detail_Name From Mas_Proposed_Doctor_Details H join Mas_Proposed_Doctor_Details_Prescribed D on H.Doc_Sln_Ccl_No = D.Doc_Sln_Ccl_No and Sf_Code = '" + ddlFieldForce.SelectedValue + "' and H.Division_Code = '" + div_code + "' order by Product_Ord_Slno";
        dsProduct = db_ER.Exec_DataSet(str1);
        if (dsProduct.Tables[0].Rows.Count > 0)
        {
            for (int kv = 0; kv < dsProduct.Tables[0].Rows.Count; kv++)
            {
                gethprdpres.Value = gethprdpres.Value + dsProduct.Tables[0].Rows[kv]["Product_Detail_Code"] + "@";
            }
        }
    }
    protected void ddlFFType_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillManagers();
        //FillColor();
    }
    protected void grdProdPromote_RowDataBound(object sender, GridViewRowEventArgs e)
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
    protected void grdProdPromote_RowCreated(object sender, GridViewRowEventArgs e)
    {
        
    }
    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int colspan, string celltext, string backcolor, bool bRowspan)
    {
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        Response.Redirect("Listed_Dr_CCl_Alteration.aspx");
        Response.End();
     }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        gethprdpres.Value = "";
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

                    gethprdpres.Value = gethprdpres.Value + spp2 + "@";

                }
            }
        }
        str1 = "Select * From Mas_Proposed_Doctor_Details H where Sf_Code = '" + ddlFieldForce.SelectedValue + "'   and Division_Code = '" + div_code + "' and Act_Status= 0 and Doc_Name='" + txtdocname.Text.ToString().Trim() + "' ";
        dsComData = db_ER.Exec_DataSet(str1);
        if (dsComData.Tables[0].Rows.Count > 0)
        {

            //Response.Write(hprdprescibe.Value);
            //Response.Write(gethprdpres.Value);
            //Response.End();
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Same Doctor Name approval pending');</script>");
            btnGo_Click_Exit_Doc_Check();
        }
        else
        {
            str1 = "Select * From Mas_ListedDr H where Sf_Code = '" + ddlFieldForce.SelectedValue + "'   and Division_Code = '" + div_code + "' and ListedDr_Active_Flag= 0 and ListedDr_Name='" + txtdocname.Text + "' ";
            dsComData = db_ER.Exec_DataSet(str1);
            if (dsComData.Tables[0].Rows.Count > 0)
            {
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Doctor Exists!!!!');</script>");
                btnGo_Click_Exit_Doc_Check();
            }
            else
            {
                bool updstus = false;
                decimal headersln = 0;
                string strdob = txtdob.Text;
                string strdow = txtdow.Text;
                //if(conn.State == ConnectionState.Closed) conn.Open();
                //str1 = "Select * From Mas_Proposed_Doctor_Details H where Sf_Code = '" + ddlFieldForce.SelectedValue + "'   and Division_Code = '" + div_code + "' and Act_Status= 0 ";
                //cmd1 = new SqlCommand(str1, conn);
                //DataTable tbl1 = new DataTable();
                //dsComData = new DataSet();
                //tbl1.Load(cmd1.ExecuteReader());
                //dsComData.Clear();
                //dsComData.Tables.Add(tbl1);
                //conn.Close();
                //string strdob = txtdob.Text;
                //string strdow = txtdow.Text;
                //if (dsComData.Tables[0].Rows.Count > 0)
                //{
                //        headersln = Convert.ToDecimal(dsComData.Tables[0].Rows[0]["Doc_Sln_Ccl_No"].ToString());
                //        if (conn.State == ConnectionState.Closed) conn.Open();
                //        str1 = "Update Mas_Proposed_Doctor_Details set Doc_Name='"+txtdocname.Text.ToString().Trim() + "',Doc_Address='"+txtaddr.Text+"',Doc_Phone='"+txtphone.Text+"',Doc_Email='"+txtemail.Text+"',Doc_DOB='"+strdob+"',Doc_DOW='"+strdow+"',Doc_Qual='"+ddlqua.SelectedValue+"',Doc_Special_Code='"+ddlspec.SelectedValue+"',Doc_Cat_Code='"+ddlcategory.SelectedValue+"',Territory_Code='"+ddlterr.SelectedValue+ "',Remarks='"+txtrem.Text+"',Updt=getdate() where Sf_Code = '" + ddlFieldForce.SelectedValue + "'   and Division_Code = '" + div_code + "' and Act_Status= 0 ";
                //        cmd1 = new SqlCommand(str1, conn);
                //        tbl1 = new DataTable();
                //        dsComData = new DataSet();
                //        tbl1.Load(cmd1.ExecuteReader());
                //        conn.Close();
                //        updstus = true;
                //}
                //else
                //{

                str1 = "Insert into Mas_Proposed_Doctor_Details (Exist_Doc_Sln_Ccl_No,Sess_Id,Sess_Name,Sf_Code,Doc_Name,Doc_Address,Doc_Phone,Doc_Email,Doc_DOB,Doc_DOW,Doc_Qual,Doc_Special_Code,Doc_Cat_Code,Territory_Code,Doc_Class_Code,Remarks,Division_Code,Act_Status,Crdt,Rej_Level,Sex,Age) values ('" + ddldoc.SelectedValue + "','" + psf + "','" + phsf_name + "','" + ddlFieldForce.SelectedValue + "','" + txtdocname.Text.ToString().Trim() + "','" + txtaddr.Text + "','" + txtphone.Text + "','" + txtemail.Text + "','" + strdob + "','" + strdow + "','" + ddlqua.SelectedValue + "','" + ddlspec.SelectedValue + "','" + ddlcategory.SelectedValue + "','" + ddlterr.SelectedValue + "','" + ddlclass.SelectedValue + "','" + txtrem.Text + "','" + div_code + "',0,getdate(),0,'" + ddlgender.SelectedValue + "','" + ddlagegroup.SelectedValue + "') ";
                dsComData = db_ER.Exec_DataSet(str1);

                str1 = "Select * From Mas_Proposed_Doctor_Details H where Sf_Code = '" + ddlFieldForce.SelectedValue + "' and Doc_Name = '" + txtdocname.Text.ToString().Trim() + "'  and Doc_Special_Code = '" + ddlspec.SelectedValue + "' and Doc_Cat_Code = '" + ddlcategory.SelectedValue + "' and Territory_Code = '" + ddlterr.SelectedValue + "'  and Division_Code = '" + div_code + "' and Act_Status= 0 ";
                dsComData = db_ER.Exec_DataSet(str1);

                if (dsComData.Tables[0].Rows.Count > 0)
                {
                    headersln = Convert.ToDecimal(dsComData.Tables[0].Rows[0]["Doc_Sln_Ccl_No"].ToString());
                }
                //}

                int rsln = 0;


                //if (conn.State == ConnectionState.Closed) conn.Open();
                //str1 = "Select IsNull(Max(Row_Max_Sln),0)+1 from Mas_Proposed_Doctor_Details_Row_Slno where Doc_Sln_Ccl_No='" + headersln + "'";
                //cmd1 = new SqlCommand(str1, conn);
                //tbl1 = new DataTable();
                //dsComData = new DataSet();
                //tbl1.Load(cmd1.ExecuteReader());
                //dsComData.Clear();
                //dsComData.Tables.Add(tbl1);
                //conn.Close();
                //if (dsComData.Tables[0].Rows.Count > 0)
                //{
                //    DOMSln = Convert.ToInt32(dsComData.Tables[0].Rows[0][0]);
                //}
                DOMSln = 0;
                if (conn.State == ConnectionState.Closed) conn.Open();
                str1 = "Insert into Mas_Proposed_Doctor_Details_Row_Slno (Doc_Sln_Ccl_No,Sess_Id,Sess_Name,Row_Max_Sln,Approve_Status) values('" + headersln + "','" + psf + "','" + phsf_name + "','" + DOMSln + "',0) ";
                cmd1 = new SqlCommand(str1, conn);
                rsln = cmd1.ExecuteNonQuery();

                if (conn.State == ConnectionState.Closed) conn.Open();
                str1 = "Insert into Mas_Proposed_Doctor_Details_History select Doc_Sln_Ccl_No,'" + DOMSln + "','" + psf + "','" + phsf_name + "',Sf_Code,Doc_Name,Doc_Address,Doc_Phone,Doc_Email,Doc_DOB,Doc_DOW,Doc_Qual,Doc_Special_Code,Doc_Cat_Code,Territory_Code,Doc_Class_Code,Remarks,Division_Code,Act_Status,Crdt,Updt,Deactdt,Sex,Age from Mas_Proposed_Doctor_Details where Doc_Sln_Ccl_No ='" + headersln + "'";
                cmd1 = new SqlCommand(str1, conn);
                rsln = cmd1.ExecuteNonQuery();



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
                foreach (GridViewRow gridRow in grdProdPromote.Rows)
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

                    if (phUpcode > 0)
                    {
                        str1 = "Update Mas_Proposed_Doctor_Details_Promoted set Product_Detail_Code='" + pcde + "'" +
                            ",Product_Checked='" + pchkpname + "',No_Of_Priority='" + ppriorty + "',Updt=getdate() where Doc_Sln_Ccl_No='" + headersln + "' and Product_Detail_Code='" + pcde + "' ";
                        dsComData = db_ER.Exec_DataSet(str1);

                    }
                    else
                    {
                        if (phUpcode != -1)
                        {
                            DataRow dr1 = tbl.NewRow();
                            tbl.Rows.Add(dr1);
                            dr1["Doc_Sln_Ccl_No"] = headersln;
                            dr1["Row_Max_Sln"] = DOMSln;
                            dr1["Sess_Id"] = psf;
                            dr1["Sess_Name"] = phsf_name;
                            dr1["Product_Detail_Code"] = pcde;
                            dr1["Product_Checked"] = pchkpname;
                            dr1["No_Of_Priority"] = ppriorty;
                            dr1["Division_Code"] = div_code.ToString();
                            dr1["Act_Status"] = 0;
                            dr1["Crdt"] = DateTime.Now;

                        }
                    }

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
                    }


                    if (conn.State == ConnectionState.Closed) conn.Open();
                    str1 = "delete from  Mas_Proposed_Doctor_Details_Prescribed where Doc_Sln_Ccl_No='" + headersln + "'";
                    dsComData = db_ER.Exec_DataSet(str1);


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

                                str1 = "Insert into Mas_Proposed_Doctor_Details_Prescribed (Doc_Sln_Ccl_No,Row_Max_Sln,Sess_Id,Sess_Name,Product_Ord_Slno,Product_Detail_Code,Product_Detail_Name,Division_Code,Act_Status,Crdt) values ('" + headersln + "','" + DOMSln + "','" + psf + "','" + phsf_name + "','" + spp1 + "','" + spp2 + "','" + spp3 + "','" + div_code + "',0,getdate()) ";
                                dsComData = db_ER.Exec_DataSet(str1);

                            }
                        }
                    }

                    //menu1.Status = "Setup for Screen Access have been updated successfully";
                    if (updstus == true)
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('CCL Changes has been Updated');window.location.href='Listed_Dr_Ccl_Alteration.aspx'</script>");
                    }
                    else
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('CCL Changes has been saved successfully');window.location.href='Listed_Dr_Ccl_Alteration.aspx'</script>");
                    }
                }
                catch (Exception ex)
                {
                }
            }
        }
    }
    
    protected void btnGo_Click(object sender, EventArgs e)
    {
        btnback.Visible = false;
        ddlproducts.DataSource = null;
        ddlproducts.DataBind();
        btnSubmit.Visible = false;
        btnClear.Visible = false;
        hprdprescibe.Value = "";
        gethprdpres.Value = "";
        if (ddlFieldForce.SelectedValue==""  )
        {
            if (ddlFieldForce.SelectedValue == "") { lbldsp.Text = "Select the Fieldforce Name"; }
           
        }
        else if (ddldoc.SelectedValue == "")
        {
            if (ddldoc.SelectedValue == "") { lbldsp.Text = "Select the Doctor Name"; }

        }
        else {
            divinpt.Visible = false;
            btnback.Visible = true;
            lbldsp.Text = "";
            Qualification();
            Category();
            Speciality();
            Territory();
            Class();
            //FillDocDetails();
            FillPromote();
            //FillPrescribe();
            Div2.Visible = true;
            Div1.Visible = true;
            div3.Visible = true;
            iddocdet.Visible = true;
            prdpres.Visible = true;
            idrem.Visible = true;
            pexists = ddldoc.SelectedValue;
            FillDocDetails_Exists();
            propromo();
            proprescribe();
            
        }
    }

    protected void btnGo_Click_Exit_Doc_Check()
    {
        pexists = ddldoc.SelectedValue;
        FillDocDetails_Exists();
        propromo();
        proprescribe();
    }

    protected void ddlFieldForce_SelectedIndexChanged(object sender, EventArgs e)
    {
        grdProdPromote.DataSource = null;
        grdProdPromote.DataBind();
        //ddlstk.DataSource = null;
        //ddlstk.DataBind();
        btnSubmit.Visible = false;
        btnClear.Visible = false;
        prdpres.Visible = false;
        iddocdet.Visible = false;
        idrem.Visible = false;
        //Stockist();
        txtdocname.Text = "";
        txtaddr.Text = "";
        txtphone.Text = "";
        txtemail.Text = "";
        txtdob.Text = "";
        txtdow.Text = "";
        ddlqua.SelectedValue = "";
        ddlspec.SelectedValue = "";
        ddlcategory.SelectedValue = "";
        ddlterr.SelectedValue = "";
        txtrem.Text = "";
        fillextdoc();
    }
    private void FillDocDetails_Exists()
    {
        str1 = "Select H.Sf_Code,Doc_Name,Doc_Address,Doc_Phone,Doc_Email,convert(varchar(10),Doc_DOB,126)Doc_DOB_DDMMYYYY,convert(varchar(10),Doc_DOW,126)Doc_DOW_DDMMYYYY,H.Doc_Qual,H.Doc_Special_Code,H.Doc_Cat_Code,H.Territory_Code,H.Doc_Class_Code,Remarks,Doc_QuaName,Doc_Cat_Name,Doc_Special_Name," +
            "Territory_Name,Doc_ClsName,Sex,Age,case Age when 'Young_Age' then 'Young Age (Below 45 Years)' when 'Middle_Age' then 'Middle Age (45 – 60 Years)' " +
            "when 'Aged' then 'Aged (above 60 Years)' else '' end Age_Group From Mas_Proposed_Doctor_Details_History H join Mas_Doc_Qualification Q " +
            "on " +
            "H.Doc_Qual=Q.Doc_QuaCode and H.Division_Code=Q.Division_Code join Mas_Doctor_Category C on H.Doc_Cat_Code=C.Doc_Cat_Code and H.Division_Code=C.Division_Code join Mas_Doctor_Speciality S on H.Doc_Special_Code=S.Doc_Special_Code and H.Division_Code=S.Division_Code join Mas_Territory_Creation T " +
            "on " +
            "H.Territory_Code=T.Territory_Code and H.Division_Code=T.Division_Code join Mas_Doc_Class MC on H.Doc_Class_Code=MC.Doc_ClsCode and H.Division_Code=MC.Division_Code and Doc_Sln_Ccl_No='" + pexists + "' and H.Row_Max_Sln in (Select Max(Row_Max_Sln) from Mas_Proposed_Doctor_Details_History where Doc_Sln_Ccl_No='" + pexists + "') ";

        dsProduct = db_ER.Exec_DataSet(str1);
        if (dsProduct.Tables[0].Rows.Count > 0)
        {
            for (int kv = 0; kv < dsProduct.Tables[0].Rows.Count; kv++)
            {
                pdocnm = dsProduct.Tables[0].Rows[kv]["Doc_Name"].ToString();
                pdocaddr = dsProduct.Tables[0].Rows[kv]["Doc_Address"].ToString();
                pphno = dsProduct.Tables[0].Rows[kv]["Doc_Phone"].ToString();
                pemail = dsProduct.Tables[0].Rows[kv]["Doc_Email"].ToString();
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
    private void propromo()
    {
        str1 = "Select M.Product_Detail_Name,No_Of_Priority from  Mas_Proposed_Doctor_Details_Promoted P join Mas_Product_Detail M on P.Product_Detail_Code=M.Product_Detail_Code and P.Division_Code=M.Division_Code and M.Product_Active_Flag = 0 and P.Doc_Sln_Ccl_No='" + pexists + "' and Product_Checked=1 and P.Row_Max_Sln in (Select Max(Row_Max_Sln) from Mas_Proposed_Doctor_Details_Promoted where Doc_Sln_Ccl_No='" + pexists + "') ";
        DataSet ds1 = db_ER.Exec_DataSet(str1);
        grdprodpromo1.DataSource = ds1;
        grdprodpromo1.DataBind();
    }

    private void proprescribe()
    {
        str1 = "Select M.Product_Detail_Name from Mas_Proposed_Doctor_Details_Prescribed P join Mas_Product_Detail M on P.Product_Detail_Code=M.Product_Detail_Code and P.Division_Code=M.Division_Code and P.Doc_Sln_Ccl_No='" + pexists + "' and P.Row_Max_Sln in (Select Max(Row_Max_Sln) from Mas_Proposed_Doctor_Details_Prescribed where Doc_Sln_Ccl_No='" + pexists + "')  ";
        DataSet ds1 = db_ER.Exec_DataSet(str1);
        grdprodprescribe.DataSource = ds1;
        grdprodprescribe.DataBind();
        prescnt = ds1.Tables[0].Rows.Count;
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
    protected void grdprodprescribe_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover",
        "this.originalcolor=this.style.backgroundColor;" + " this.style.backgroundColor='#FDCB0A';");

            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=this.originalcolor;");

        }
    }
    protected void fillextdoc()
    {
        dscom = sfd.CCL_ExitDoc(div_code, ddlFieldForce.SelectedValue);
        {
            ddldoc.DataValueField = "Doc_Sln_Ccl_No";
            ddldoc.DataTextField = "ListedDr_Name";
            ddldoc.DataSource = dscom;
            ddldoc.DataBind();
        }
    }
    protected void ddldoc_SelectedIndexChanged(object sender, EventArgs e)
    {
        Div2.Visible = false;
        Div1.Visible = false;
        div3.Visible = false;
        iddocdet.Visible = false;
        prdpres.Visible = false;
        idrem.Visible = false;
        btnSubmit.Visible = false;
        btnClear.Visible = false;
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        ddlFieldForce.SelectedValue = "";
        ddldoc.SelectedValue = "";
        divinpt.Visible = true;
        btnback.Visible = false;
        Div2.Visible = false;
        Div1.Visible = false;
        iddocdet.Visible = false;
        div3.Visible = false;
        prdpres.Visible = false;
        idrem.Visible = false;
        btnSubmit.Visible = false;
        btnClear.Visible = false;
    }
}