using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.Text;
using System.Xml;
using System.IO;
using System.Web.Services;
using System.Web.Script.Services;
using System.Xml.Linq;
using System.Collections;
using Newtonsoft.Json;

/// <summary>
/// Summary description for EDetailingWebService
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class EDetailingWebService : System.Web.Services.WebService
{
    public class DB_EReporting
    {

        //private string strConn = System.Configuration.ConfigurationManager.AppSettings["Ereportcon"];
        private string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Allergan"].ToString();
        private int iReturn = -1;

        public DataTable Exec_DataTable(string strQry)
        {
            DataSet ds_EReport = null;
            DataTable dt_EReport = null;

            try
            {
                ds_EReport = Exec_DataSet(strQry);
                dt_EReport = ds_EReport.Tables[0];
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return dt_EReport;
        }


        public DataSet Exec_DataSet(string strQry)
        {
            DataSet ds_EReport = new DataSet();

            SqlConnection _conn = new SqlConnection(strConn);
            try
            {


                SqlCommand selectCMD = new SqlCommand(strQry, _conn);
                selectCMD.CommandTimeout = 800;

                SqlDataAdapter da_EReport = new SqlDataAdapter();
                da_EReport.SelectCommand = selectCMD;

                _conn.Open();

                da_EReport.Fill(ds_EReport, "Customers");

                // _conn.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                _conn.Close();
            }
            return ds_EReport;
        }

        public DataSet Exec_DataSet(string strQry, SqlCommand cmd)
        {
            DataSet ds_EReport = new DataSet();

            SqlConnection _conn = new SqlConnection(strConn);
            try
            {
                //SqlConnection _conn = new SqlConnection(strConn);

                //SqlCommand selectCMD = new SqlCommand(strQry, _conn);
                cmd.Connection = _conn;
                cmd.CommandText = strQry;
                cmd.CommandTimeout = 800;

                SqlDataAdapter da_EReport = new SqlDataAdapter();
                da_EReport.SelectCommand = cmd;

                _conn.Open();

                da_EReport.Fill(ds_EReport, "Customers");

                //_conn.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                _conn.Close();
            }
            return ds_EReport;
        }

        public int Exec_Scalar(string strQry)
        {
            SqlConnection _conn = new SqlConnection(strConn);
            try
            {
                iReturn = -1;
                // SqlConnection _conn = new SqlConnection(strConn);
                SqlCommand selectCMD = new SqlCommand(strQry, _conn);
                selectCMD.CommandTimeout = 800;
                _conn.Open();
                iReturn = Convert.ToInt32(selectCMD.ExecuteScalar());
                // _conn.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                _conn.Close();
            }
            return iReturn;
        }

        public int Exec_Scalar(string strQry, SqlCommand cmd)
        {
            SqlConnection _conn = new SqlConnection(strConn);
            try
            {
                iReturn = -1;
                //SqlConnection _conn = new SqlConnection(strConn);
                //SqlCommand selectCMD = new SqlCommand(strQry, _conn);
                cmd.Connection = _conn;
                cmd.CommandText = strQry;
                cmd.CommandTimeout = 800;
                _conn.Open();
                iReturn = Convert.ToInt32(cmd.ExecuteScalar());
                //_conn.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                _conn.Close();
            }
            return iReturn;
        }

        public int ExecQry(string sQry)
        {
            iReturn = -1;
            SqlConnection _conn = new SqlConnection(strConn);
            try
            {
                //SqlConnection _conn = new SqlConnection(strConn);
                System.Data.SqlClient.SqlCommand cmd;
                cmd = new System.Data.SqlClient.SqlCommand();
                cmd.Connection = _conn;
                cmd.CommandText = sQry;
                _conn.Open();
                iReturn = cmd.ExecuteNonQuery();
                // _conn.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                _conn.Close();
            }
            return iReturn;
        }

        public int ExecQry(string sQry, SqlCommand cmd)
        {
            iReturn = -1;
            SqlConnection _conn = new SqlConnection(strConn);
            try
            {
                // SqlConnection _conn = new SqlConnection(strConn);
                //System.Data.SqlClient.SqlCommand cmd;
                //cmd = new System.Data.SqlClient.SqlCommand();
                cmd.Connection = _conn;
                cmd.CommandText = sQry;
                _conn.Open();
                iReturn = cmd.ExecuteNonQuery();
                // _conn.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                _conn.Close();
            }
            return iReturn;
        }
        public int ExecQry(string sQry, SqlConnection _conn, SqlTransaction tran)
        {
            iReturn = -1;
            try
            {
                //SqlConnection _conn = new SqlConnection(strConn);
                System.Data.SqlClient.SqlCommand cmd;
                cmd = new System.Data.SqlClient.SqlCommand();
                cmd.Connection = _conn;
                cmd.CommandText = sQry;
                cmd.Transaction = tran;
                //_conn.Open();
                iReturn = cmd.ExecuteNonQuery();

                //_conn.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iReturn;
        }




        public int Exec_Scalar(string strQry, SqlConnection _conn, SqlTransaction tran)
        {
            try
            {
                iReturn = -1;
                //SqlConnection _conn = new SqlConnection(strConn);
                SqlCommand selectCMD = new SqlCommand(strQry, _conn, tran);
                selectCMD.CommandTimeout = 800;
                //_conn.Open();
                iReturn = Convert.ToInt32(selectCMD.ExecuteScalar());
                //_conn.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iReturn;
        }
        internal DataTable Exec_DataTableWithParam(string CommandName, CommandType cmdType, SqlParameter[] param)
        {
            DataTable table = new DataTable();

            using (SqlConnection con = new SqlConnection(strConn))
            {
                using (SqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandType = cmdType;
                    cmd.CommandText = CommandName;
                    cmd.Parameters.AddRange(param);

                    try
                    {
                        if (con.State != ConnectionState.Open)
                        {
                            con.Open();
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(table);
                        }
                    }
                    catch
                    {
                        throw;
                    }
                }
            }

            return table;
        }

        internal bool Exec_NonQueryWithParam(string CommandName, CommandType cmdType, SqlParameter[] pars)
        {
            int result = 0;

            using (SqlConnection con = new SqlConnection(strConn))
            {
                using (SqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandType = cmdType;
                    cmd.CommandText = CommandName;
                    cmd.Parameters.AddRange(pars);

                    try
                    {
                        if (con.State != ConnectionState.Open)
                        {
                            con.Open();
                        }

                        result = cmd.ExecuteNonQuery();
                    }
                    catch
                    {
                        throw;
                    }
                }
            }

            return (result > 0);
        }
    }
    public class Product
    {
        private string strQry = string.Empty;

        public DataSet getProd(string divcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsProCat = null;

            strQry = " SELECT Product_Code Product_Detail_Code,Product_Name Product_Detail_Name,Unit Product_Sale_Unit,Product_Type Product_Type_Code,Product_Desc Product_Description,Sample_Unit Product_Sample_Unit_One,MRP_Price Product_Sample_Unit_Two,Retailer_Price Product_Sample_Unit_Three,Product_Sl_No Product_Code_SlNo FROM  Product_master WHERE Product_DeActivation_Flag=0  ORDER BY Product_Sl_No";
            try
            {
                dsProCat = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsProCat;
        }
        public DataSet getProductBrand(string divcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsProBrd = null;

            strQry = "SELECT '' as Product_Brd_Code, '---Select---' as Product_Brd_Name  UNION SELECT Category_Code Product_Brd_Code,Category_Name Product_Brd_Name FROM  Type_Master  ORDER BY Product_Brd_Name";
            try
            {
                dsProBrd = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsProBrd;
        }
        public DataSet GetMultiBrandProduct(string divcode, string BrdValue, string Sub_Div)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsProCat = null;

            strQry = " EXEC GetMultiBrandProduct '" + divcode + "','" + BrdValue + "','" + Sub_Div + "' ";
            try
            {
                dsProCat = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsProCat;
        }
        public DataSet getProductGroup(string divcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsProCat = null;

            strQry = "SELECT '' as Product_Grp_Code, '---Select---' as Product_Grp_Name UNION  SELECT Category_Code Product_Grp_Code,Category_Name Product_Grp_Name FROM  type_master";
            try
            {
                dsProCat = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsProCat;
        }
        public DataSet getProductRating(string divcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsProCat = null;

            strQry = "SELECT '1' code,'1 Star' name UNION  SELECT '2','2 Star' UNION  SELECT '3','3 Star' UNION  SELECT '4','4 Star' UNION  SELECT '5','5 Star'";
            try
            {
                dsProCat = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsProCat;
        }
        public DataSet RecordExists(string divcode, string brandCode, string subCode, string filename)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;
            strQry = "Select Product_Detail_Code, Product_Detail_Name, Doc_Special_Code, " +
                        " Doc_Special_Name, Product_Grp_Code, Product_Grp_Name, Subdivision_code ,isnull(rating, 0)rating " +
                        " from Product_Image_List " +
                        " where " +
                        "  Product_Brand_Code = '" + brandCode + "' " +
                        " AND Img_Name='" + filename + "' AND ',' + Subdivision_code like '%," + subCode + ",%'";

            try
            {
                dsSF = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsSF;
        }
        public int Insert_Image(string Image_Name, string Product_Brand_Name, string Product_Brand_Code, string divcode, string SubDivision, string lPrdValue, string lPrdText, string lSpecValue, string lSpecText, string lTheraValue, string lTheraText, string lRatingValue, string lRatingText)
        {
            int iReturn = -1;

            DB_EReporting db = new DB_EReporting();

            strQry = "EXEC sp_Insert_Prd_Image '" + Image_Name + "','" + Product_Brand_Name + "','" + Product_Brand_Code + "','" + divcode + "','" + SubDivision + "','" + lPrdValue + "','" + lPrdText + "','" + lSpecValue + "','" + lSpecText + "','" + lTheraValue + "','" + lTheraText + "','" + lRatingValue + "','" + lRatingText + "' ";

            iReturn = db.ExecQry(strQry);

            return iReturn;
        }

        public int Update_Image(string Image_Sl_No, string Image_Name, string Product_Brand_Name, string Product_Brand_Code, string divcode, string SubDivision, string lPrdValue, string lPrdText, string lSpecValue, string lSpecText, string lTheraValue, string lTheraText, string lRatingValue, string lRatingText, string Common)
        {
            int iReturn = -1;

            DB_EReporting db = new DB_EReporting();

            strQry = "EXEC sp_Update_Prd_Image '" + Image_Sl_No + "', '" + Image_Name + "','" + Product_Brand_Name + "','" + Product_Brand_Code + "','" + divcode + "','" + SubDivision + "','" + lPrdValue + "','" + lPrdText + "','" + lSpecValue + "','" + lSpecText + "','" + lTheraValue + "','" + lTheraText + "','" + lRatingValue + "','" + lRatingText + "', '" + Common + "' ";

            iReturn = db.ExecQry(strQry);

            return iReturn;
        }
        public DataSet GetImageFile(string divcode, string strBrand, string SubDiv, string Product, string Spec, string Therapy)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;

            strQry = "Exec sp_GetImages '" + divcode + "','" + strBrand + "','" + SubDiv + "', " + Product + ", " + Spec + ", " + Therapy + " ";
            // strQry = "Exec sp_GetImages1 '" + divcode + "','" + strBrand + "','" + SubDiv + "' ";

            try
            {
                dsSF = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsSF;
        }
        public DataSet GetSlidePriority(string divcode, string strBrand, string SubDiv, string modeVal, string mode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;

            strQry = "Exec sp_GetImgSlidePriority '" + divcode + "','" + strBrand + "'," + SubDiv + ", " + modeVal + "," + mode + "  ";

            try
            {
                dsSF = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsSF;
        }

        public int Delete_Img(string SI_No)
        {
            int iReturn = -1;

            DB_EReporting db = new DB_EReporting();
            strQry = "EXEC sp_Upd_Prd_Del '" + SI_No + "'";
            iReturn = db.ExecQry(strQry);

            return iReturn;
        }

        public int Update_Common(string SLNO, string Cmn)
        {
            int iReturn = -1;

            DB_EReporting db = new DB_EReporting();
            strQry = "EXEC sp_Update_Common '" + SLNO + "', '" + Cmn + "'";
            iReturn = db.ExecQry(strQry);

            return iReturn;
        }

        public int Update_Mas_Priority(string div_code, string code, int Priority, string mode, string subDiv, string modeVal)
        {
            int iReturn = -1;

            DB_EReporting db = new DB_EReporting();
            strQry = "EXEC sp_Upd_Mas_Priority '" + div_code + "', '" + code + "', " + Priority + ", '" + mode + "', '" + modeVal + "', '" + subDiv + "'";
            iReturn = db.ExecQry(strQry);

            return iReturn;
        }

        public int Update_Slide_Priority(string div_code, string imgSlno, int Priority, string mode, string subDiv, string modeVal, string BrndVal)
        {
            int iReturn = -1;

            DB_EReporting db = new DB_EReporting();
            strQry = "EXEC sp_Upd_Slide_Priority '" + div_code + "', '" + imgSlno + "', " + Priority + ", '" + mode + "', '" + modeVal + "', '" + subDiv + "', '" + BrndVal + "'";
            iReturn = db.ExecQry(strQry);

            return iReturn;
        }
        public DataSet GetPriorityView(string divcode, string mode, string strBrand, string SubDiv)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;

            strQry = "Exec sp_GetPriorityList '" + divcode + "', '" + mode + "','" + strBrand + "','" + SubDiv + "' ";

            try
            {
                dsSF = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsSF;
        }

    }
    public class Division
    {
        private string strQry = string.Empty;

        public DataSet getLocation()
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsLocation = null;
            strQry = "SELECT state_code,statename,shortname FROM mas_state WHERE state_active_flag=0" +
                " order by 2";
            try
            {
                dsLocation = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsLocation;
        }
        public DataSet getDivision()
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsDivision = null;

            strQry = "SELECT Division_Code Division_Code,Division_Name Division_Name,Division_City Division_City,Division_SName Division_SName,Division_Code Div_Sl_No " +
                     " FROM division_master " +
                     " WHERE Division_Active_Flag='0' " +
                     " ORDER BY Division_Code";
            try
            {
                dsDivision = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsDivision;
        }
        public DataSet getDivisionHO(string div_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsDivision = null;

            strQry = " SELECT Division_Code,Division_Name" +
                     " FROM division_master " +
                     " WHERE Division_Code= '" + div_code + "' and Division_Active_Flag='0' ";

            try
            {
                dsDivision = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsDivision;
        }
        public DataSet getDivision_Name()
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsDivision = null;

            strQry = "Select Division_code Division_Code,Division_name Division_Name,Division_code Div_Sl_No from Division_Master where Division_Active_Flag=0 order by Division_Name";

            try
            {
                dsDivision = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsDivision;
        }

    }
    public class SubDivision
    {
        private string strQry = string.Empty;

        public DataSet getSubDiv(string divcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSubDiv = null;
            strQry = "SELECT SF_Cat_Code subdivision_code,a.SF_Cat_Name subdivision_sname,a.SF_Cat_Name subdivision_name,(select count(d.mrp_price) from product_master d where mrp_price=a.SF_Cat_Code and Product_DeActivation_Flag=0) Sub_Count ,(select count(e.mas_sf_catg) from salesforce_master e where mas_sf_catg=a.SF_Cat_Code and  sf_code_status=0 and sf_TP_Active_status=0) SubField_Count  FROM mas_sf_category a ";
            try
            {
                dsSubDiv = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsSubDiv;
        }


    }
    public class Doctor
    {
        private string strQry = string.Empty;

        public DataSet getDocSpec(string divcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsDocCat = null;

            strQry = " SELECT Specialty_Code Doc_Cat_Code, Specialty_Name  Doc_Cat_Name,  Specialty_Code Doc_Cat_SName FROM  Doctor_Specialty WHERE Deactivate_flag =0 ";
            try
            {
                dsDocCat = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsDocCat;
        }
    }
    #region EDetailing
    public EDetailingWebService()
    {
        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod]
    public List<Division_Detail> GetDivision()
    {
        List<Division_Detail> objField = new List<Division_Detail>();


        try
        {
            Division dv = new Division();
            DataSet dsDivision = new DataSet();

            dsDivision = dv.getDivision_Name();
            if (dsDivision.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in dsDivision.Tables[0].Rows)
                {
                    Division_Detail objFFDet = new Division_Detail();
                    objFFDet.Division_Code = dr["Division_Code"].ToString();
                    objFFDet.Division_Name = dr["Division_Name"].ToString();
                    objField.Add(objFFDet);
                }
            }
        }

        catch (Exception ex)
        {
            throw ex;
        }

        return objField;
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod]
    public List<SubDivision_Detail> GetSubDivision()
    {
        List<SubDivision_Detail> objField = new List<SubDivision_Detail>();

        string objDivCode = "1";
        try
        {
            SubDivision subDiv = new SubDivision();
            DataSet dsSub = new DataSet();

            dsSub = subDiv.getSubDiv(objDivCode);
            if (dsSub.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in dsSub.Tables[0].Rows)
                {
                    SubDivision_Detail objFFDet = new SubDivision_Detail();
                    objFFDet.SubDivision_Code = dr["subdivision_code"].ToString();
                    objFFDet.SubDivision_Name = dr["subdivision_name"].ToString();
                    objField.Add(objFFDet);
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return objField;
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod]
    public List<Brand_Detail> GetBrand()
    {
        List<Brand_Detail> objField = new List<Brand_Detail>();
        string objDivCode = "1";
        try
        {
            DataSet dsBrand = new DataSet();
            Product Prd = new Product();

            dsBrand = Prd.getProductBrand(objDivCode);
            if (dsBrand.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in dsBrand.Tables[0].Rows)
                {
                    Brand_Detail objFFDet = new Brand_Detail();
                    objFFDet.Brand_Code = dr["Product_Brd_Code"].ToString();
                    objFFDet.Brand_Name = dr["Product_Brd_Name"].ToString();
                    objField.Add(objFFDet);
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return objField;
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod]
    public List<Product_Detail1> GetProductGroup(string objSubBrnd)
    {
        List<Product_Detail1> objField = new List<Product_Detail1>();
        string objDivCode = "1";
        string objSubDiv = objSubBrnd.Split('^')[0];
        string objDDBrand = objSubBrnd.Split('^')[1];

        try
        {
            DataSet dsProduct = new DataSet();
            Product Prd = new Product();

            dsProduct = Prd.GetMultiBrandProduct(objDivCode, objDDBrand, objSubDiv);
            if (dsProduct.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in dsProduct.Tables[0].Rows)
                {
                    Product_Detail1 objFFDet = new Product_Detail1();
                    objFFDet.Product_Code = dr["Product_Detail_Code"].ToString();
                    objFFDet.Product_Name = dr["Product_Detail_Name"].ToString();
                    objField.Add(objFFDet);
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return objField;
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod]
    public List<Spec_Detail> GetSpecGroup()
    {
        List<Spec_Detail> objField = new List<Spec_Detail>();
        string objDivCode = "1";
        Doctor Doc = new Doctor();
        DataSet dsFillProduct = new DataSet();

        dsFillProduct = Doc.getDocSpec(objDivCode);
        foreach (DataRow dr in dsFillProduct.Tables[0].Rows)
        {
            Spec_Detail objFFDet = new Spec_Detail();
            objFFDet.Spec_Code = dr["Doc_Cat_Code"].ToString();
            objFFDet.Spec_Name = dr["Doc_Cat_Name"].ToString();
            objField.Add(objFFDet);

        }
        return objField;
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod]
    public List<Therapy_Detail> GetTherapyGroup()
    {
        List<Therapy_Detail> objField = new List<Therapy_Detail>();
        string objDivCode = "1";
        Product Prd = new Product();
        DataSet dsFillProduct = new DataSet();

        dsFillProduct = Prd.getProductGroup(objDivCode);
        foreach (DataRow column in dsFillProduct.Tables[0].Rows)
        {
            Therapy_Detail objFFDet = new Therapy_Detail();
            objFFDet.Therapy_Code = column["Product_Grp_Code"].ToString();
            objFFDet.Therapy_Name = column["Product_Grp_Name"].ToString();
            objField.Add(objFFDet);
        }
        return objField;
    }
    [WebMethod(EnableSession = true)]
    [ScriptMethod]
    public List<Rating_Detail> GetRating()
    {
        List<Rating_Detail> objField = new List<Rating_Detail>();
        string objDivCode = "1";
        Product Prd = new Product();
        DataSet dsFillProduct = new DataSet();

        dsFillProduct = Prd.getProductRating(objDivCode);
        foreach (DataRow column in dsFillProduct.Tables[0].Rows)
        {
            Rating_Detail objFFDet = new Rating_Detail();
            objFFDet.Rating_Code = column["code"].ToString();
            objFFDet.Rating_Name = column["name"].ToString();
            objField.Add(objFFDet);
        }
        return objField;
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod]
    public string Upload_Files(string objUpload_Files)
    {
        string objField = "false";
        string objPrdCode = objUpload_Files.Split('^')[0];
        string objPrdName = objUpload_Files.Split('^')[1];
        string objSpecCode = objUpload_Files.Split('^')[2];
        string objSpecName = objUpload_Files.Split('^')[3];
        string objThrCode = objUpload_Files.Split('^')[4];
        string objThrName = objUpload_Files.Split('^')[5];
        string objRatCode = objUpload_Files.Split('^')[6];
        string objRatName = objUpload_Files.Split('^')[7];
        string objFileName = objUpload_Files.Split('^')[8];
        string objDivCode = objUpload_Files.Split('^')[9];
        string objSubDivCode = objUpload_Files.Split('^')[10];
        string objBrdCode = objUpload_Files.Split('^')[11];
        string objBrdName = objUpload_Files.Split('^')[12];
        try
        {
            Product Prd = new Product();
            int iReturn = -1;
            int brdNameidx = 0;
            foreach (string brndCode in objBrdCode.Split(','))
            {
                string brdName = objBrdName.Split(',')[brdNameidx];

                foreach (string subCode in objSubDivCode.Split(','))
                {
                    DataSet dsImg = new DataSet();

                    dsImg = Prd.RecordExists(objDivCode, brndCode, subCode, objFileName.Replace(" ", "_"));

                    if (dsImg.Tables[0].Rows.Count > 0)
                    {
                        string obj_OPrdCode = string.Empty;
                        string obj_OPrdName = string.Empty;
                        string obj_OSpecCode = string.Empty;
                        string obj_OSpecName = string.Empty;
                        string obj_OThrCode = string.Empty;
                        string obj_OThrName = string.Empty;
                        string obj_ORatCode = string.Empty;
                        string obj_ORatName = string.Empty;
                        string obj_OSubDivCode = string.Empty;

                        if (dsImg.Tables[0].Rows[0][0] != DBNull.Value)
                        {
                            if (!string.IsNullOrEmpty(objPrdCode))
                            {
                                obj_OPrdCode = dsImg.Tables[0].Rows[0][0].ToString() + objPrdCode;
                                List<string> u_PrdCode = obj_OPrdCode.Split(',').Distinct().ToList();
                                objPrdCode = string.Join(",", u_PrdCode);
                            }
                            else
                            {
                                objPrdCode = dsImg.Tables[0].Rows[0][0].ToString();
                            }
                        }

                        if (dsImg.Tables[0].Rows[0][1] != DBNull.Value)
                        {
                            if (!string.IsNullOrEmpty(objPrdName))
                            {
                                obj_OPrdName = dsImg.Tables[0].Rows[0][1].ToString() + objPrdName;
                                List<string> u_PrdName = obj_OPrdName.Split(',').Distinct().ToList();
                                objPrdName = string.Join(",", u_PrdName);
                            }
                            else
                            {
                                objPrdName = dsImg.Tables[0].Rows[0][1].ToString();
                            }
                        }

                        if (dsImg.Tables[0].Rows[0][2] != DBNull.Value)
                        {
                            if (!string.IsNullOrEmpty(objSpecCode))
                            {
                                obj_OSpecCode = dsImg.Tables[0].Rows[0][2].ToString() + objSpecCode;
                                List<string> u_SpecCode = obj_OSpecCode.Split(',').Distinct().ToList();
                                objSpecCode = string.Join(",", u_SpecCode);
                            }
                            else
                            {
                                objSpecCode = dsImg.Tables[0].Rows[0][2].ToString();
                            }
                        }

                        if (dsImg.Tables[0].Rows[0][3] != DBNull.Value)
                        {
                            if (!string.IsNullOrEmpty(objSpecName))
                            {
                                obj_OSpecName = dsImg.Tables[0].Rows[0][3].ToString() + objSpecName;
                                List<string> u_SpecName = obj_OSpecName.Split(',').Distinct().ToList();
                                objSpecName = string.Join(",", u_SpecName);
                            }
                            else
                            {
                                objSpecName = dsImg.Tables[0].Rows[0][3].ToString();
                            }
                        }

                        if (dsImg.Tables[0].Rows[0][4] != DBNull.Value)
                        {
                            if (!string.IsNullOrEmpty(objThrCode))
                            {
                                obj_OThrCode = dsImg.Tables[0].Rows[0][4].ToString() + objThrCode;
                                List<string> u_ThrCode = obj_OThrCode.Split(',').Distinct().ToList();
                                objThrCode = string.Join(",", u_ThrCode);
                            }
                            else
                            {
                                objThrCode = dsImg.Tables[0].Rows[0][4].ToString();
                            }
                        }

                        if (dsImg.Tables[0].Rows[0][5] != DBNull.Value)
                        {
                            if (!string.IsNullOrEmpty(objThrName))
                            {
                                obj_OThrName = dsImg.Tables[0].Rows[0][5].ToString() + objThrName;
                                List<string> u_ThrName = obj_OThrName.Split(',').Distinct().ToList();
                                objThrName = string.Join(",", u_ThrName);
                            }
                            else
                            {
                                objThrName = dsImg.Tables[0].Rows[0][5].ToString();
                            }
                        }

                        if (dsImg.Tables[0].Rows[0][7] != DBNull.Value)
                        {
                            if (!string.IsNullOrEmpty(objRatName))
                            {
                                obj_ORatName = dsImg.Tables[0].Rows[0][7].ToString() + objRatName;
                                List<string> u_RatName = obj_ORatName.Split(',').Distinct().ToList();
                                objRatName = string.Join(",", u_RatName);
                            }
                            else
                            {
                                objRatName = dsImg.Tables[0].Rows[0][7].ToString();
                            }
                        }

                        if (dsImg.Tables[0].Rows[0][7] != DBNull.Value)
                        {
                            if (!string.IsNullOrEmpty(objRatCode))
                            {
                                obj_ORatCode = dsImg.Tables[0].Rows[0][7].ToString() + objRatCode;
                                List<string> u_RatCode = obj_ORatCode.Split(',').Distinct().ToList();
                                objRatCode = string.Join(",", u_RatCode);
                            }
                            else
                            {
                                objRatCode = dsImg.Tables[0].Rows[0][7].ToString();
                            }
                        }
                    }

                    iReturn = Prd.Insert_Image(objFileName.Replace(" ", "_"), brdName, brndCode, objDivCode, subCode + ","
                        , string.IsNullOrEmpty(objPrdCode) ? null : objPrdCode + ","
                        , string.IsNullOrEmpty(objPrdName) ? null : objPrdName + ","
                        , string.IsNullOrEmpty(objSpecCode) ? null : objSpecCode + ","
                        , string.IsNullOrEmpty(objSpecName) ? null : objSpecName + ","
                        , string.IsNullOrEmpty(objThrCode) ? null : objThrCode + ","
                        , string.IsNullOrEmpty(objThrName) ? null : objThrName + ","
                        , string.IsNullOrEmpty(objRatCode) ? null : objRatCode + ","
                        , string.IsNullOrEmpty(objRatName) ? null : objRatName + ",");
                    brdNameidx++;
                }
            }
            if (iReturn > 0)
            {
                objField = "true";
            }
        }
        catch (Exception ex)
        {

        }
        return objField;
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod]
    public List<Upload_View> GetUploadView(string objSubBrnd)
    {
        List<Upload_View> objField = new List<Upload_View>();
        string objDivCode = "1";
        string objSubDiv = objSubBrnd.Split('^')[0];
        string objDDBrand = objSubBrnd.Split('^')[1];
        string objDDProduct = string.IsNullOrEmpty(objSubBrnd.Split('^')[2]) ? "NULL" : objSubBrnd.Split('^')[2];
        string objDDSpec = string.IsNullOrEmpty(objSubBrnd.Split('^')[3]) ? "NULL" : objSubBrnd.Split('^')[3];
        string objDDTherapy = string.IsNullOrEmpty(objSubBrnd.Split('^')[4]) ? "NULL" : objSubBrnd.Split('^')[4];

        Product Prd = new Product();
        DataSet dsImg = new DataSet();

        dsImg = Prd.GetImageFile(objDivCode, objDDBrand, objSubDiv, objDDProduct, objDDSpec, objDDTherapy);

        if (dsImg.Tables[0].Rows.Count == 0)
        {
            return null;
        }
        else
        {
            foreach (DataRow column in dsImg.Tables[0].Rows)
            {
                Upload_View objFFDet = new Upload_View();
                objFFDet.SI_NO = column["SI_NO"].ToString();
                objFFDet.Img_Src = column["Img_Src"].ToString();
                objFFDet.Img_Name = column["Img_Name"].ToString();
                objFFDet.Product_Brand_Code = column["Product_Brand_Code"].ToString();
                objFFDet.Product_Brand = column["Product_Brand"].ToString();
                objFFDet.Product_Detail_Code = column["Product_Detail_Code"].ToString();
                objFFDet.Product_Detail_Name = column["Product_Detail_Name"].ToString();
                objFFDet.Doc_Special_Code = column["Doc_Special_Code"].ToString();
                objFFDet.Doc_Special_Name = column["Doc_Special_Name"].ToString();
                objFFDet.Product_Grp_Code = column["Product_Grp_Code"].ToString();
                objFFDet.Product_Grp_Name = column["Product_Grp_Name"].ToString();
                objFFDet.Priority = column["Priority"].ToString();
                objFFDet.File_type = column["File_type"].ToString();
                objFFDet.R_Code = column["rating"].ToString();
                objFFDet.R_Name = column["rating"].ToString();
                objField.Add(objFFDet);
            }
        }
        return objField;
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod]
    public List<Upload_View> GetSlidePriority(string objSlidePriority)
    {
        List<Upload_View> objField = new List<Upload_View>();
        string objDivCode = "1";
        string objDDBrand = objSlidePriority.Split('^')[1];
        string objSubDiv = string.IsNullOrEmpty(objSlidePriority.Split('^')[0]) ? "NULL" : objSlidePriority.Split('^')[0];
        string objModeVal = string.IsNullOrEmpty(objSlidePriority.Split('^')[2]) ? "NULL" : objSlidePriority.Split('^')[2];
        string objMode = objSlidePriority.Split('^')[3];

        Product Prd = new Product();
        DataSet dsImg = new DataSet();

        dsImg = Prd.GetSlidePriority(objDivCode, objDDBrand, objSubDiv, objModeVal, objMode);

        if (dsImg.Tables[0].Rows.Count == 0)
        {
            return null;
        }
        else
        {
            foreach (DataRow column in dsImg.Tables[0].Rows)
            {
                Upload_View objFFDet = new Upload_View();
                objFFDet.SI_NO = column["SI_NO"].ToString();
                objFFDet.Img_Src = column["Img_Src"].ToString();
                objFFDet.Img_Name = column["Img_Name"].ToString();
                objFFDet.Priority = column["Priority"].ToString();
                objFFDet.File_type = column["File_type"].ToString();
                objField.Add(objFFDet);
            }
        }
        return objField;
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod]
    public string Update_Files(string objUpload_Files)
    {
        int iReturn = -1;

        string objField = "false";
        string objPrdCode = objUpload_Files.Split('^')[0];
        string objPrdName = objUpload_Files.Split('^')[1];
        string objSpecCode = objUpload_Files.Split('^')[2];
        string objSpecName = objUpload_Files.Split('^')[3];
        string objThrCode = objUpload_Files.Split('^')[4];
        string objThrName = objUpload_Files.Split('^')[5];
        string objRatCode = objUpload_Files.Split('^')[6];
        string objRatName = objUpload_Files.Split('^')[7];
        string objFileName = objUpload_Files.Split('^')[8];
        string objDivCode = objUpload_Files.Split('^')[9];
        string objSubDivCode = objUpload_Files.Split('^')[10];
        string objBrdCode = objUpload_Files.Split('^')[11];
        string objBrdName = objUpload_Files.Split('^')[12];
        string objSL_No = objUpload_Files.Split('^')[13];
        string objComn = objUpload_Files.Split('^')[14];
        //string objAlt_Brand = objUpload_Files.Split('^')[12];
        if (objComn == "false")
        {
            objComn = "";
        }
        try
        {
            Product Prd = new Product();

            iReturn = Prd.Update_Image(objSL_No, objFileName.Replace(" ", "_"), objBrdName, objBrdCode, objDivCode, objSubDivCode
                , string.IsNullOrEmpty(objPrdCode) ? null : objPrdCode + ","
                , string.IsNullOrEmpty(objPrdName) ? null : objPrdName + ","
                , string.IsNullOrEmpty(objSpecCode) ? null : objSpecCode + ","
                , string.IsNullOrEmpty(objSpecName) ? null : objSpecName + ","
                , string.IsNullOrEmpty(objThrCode) ? null : objThrCode + ","
                , string.IsNullOrEmpty(objThrName) ? null : objThrName + ","
                , string.IsNullOrEmpty(objRatCode) ? null : objRatCode + ","
                , string.IsNullOrEmpty(objRatName) ? null : objRatName + ",", objComn);

            if (iReturn > 0)
            {
                objField = "true";
            }
        }
        catch (Exception ex)
        {

        }
        return objField;
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod]
    public string Delete_Files(string objSl_No)
    {
        string objField = "false";
        try
        {
            Product Prd = new Product();
            int iReturn = -1;

            iReturn = Prd.Delete_Img(objSl_No);
            if (iReturn > 0)
            {
                objField = "true";
            }
        }
        catch (Exception ex)
        {

        }
        return objField;
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod]
    public string Update_Common(string objImg_Common)
    {
        string objField = "false";
        try
        {
            string[] objImg_Cmn = new string[] { };
            int iReturn = -1;
            objImg_Cmn = objImg_Common.Split(',');
            foreach (string strPr in objImg_Cmn)
            {
                string imgSlNO = strPr.Split('^')[0].Trim();
                string Cmn = strPr.Split('^')[1].Trim();

                if (Cmn == "false")
                {
                    Cmn = "";
                }

                Product Prd = new Product();
                iReturn = Prd.Update_Common(imgSlNO, Cmn);
                //iReturn = Prd.Delete_Img(imgSlNO);
            }
            if (iReturn > 0)
            {
                objField = "true";
            }
        }
        catch (Exception ex)
        {

        }
        return objField;
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod]
    public string Update_Priority(string objPriority)
    {
        string objField = "false";
        string objDivCode = "1";
        try
        {
            int iReturn = -1;
            string[] objPriorityArr = new string[] { };
            objPriorityArr = objPriority.Split(',');
            foreach (string strPr in objPriorityArr)
            {
                string code = strPr.Split('^')[0].Trim();
                int prt = Convert.ToInt32(strPr.Split('^')[1].Trim());
                string mode = strPr.Split('^')[2].Trim();
                string subDiv = strPr.Split('^')[3].Trim();
                string modeVal = strPr.Split('^')[4].Trim();

                Product Prd = new Product();
                iReturn = Prd.Update_Mas_Priority(objDivCode, code, prt, mode, subDiv, modeVal);
            }
            if (iReturn > 0)
            {
                objField = "true";
            }
        }
        catch (Exception ex)
        {

        }
        return objField;
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod]
    public string Update_Slide_Priority(string objPriority)
    {
        string objField = "false";
        string objDivCode = "1";
        try
        {
            int iReturn = -1;
            string[] objPriorityArr = new string[] { };
            objPriorityArr = objPriority.Split(',');
            foreach (string strPr in objPriorityArr)
            {
                string slno = strPr.Split('^')[0].Trim();
                int prt = Convert.ToInt32(strPr.Split('^')[1].Trim());
                string mode = strPr.Split('^')[2].Trim();
                string subDiv = strPr.Split('^')[3].Trim();
                string modeVal = strPr.Split('^')[4].Trim();
                string brndVal = strPr.Split('^')[5].Trim();

                Product Prd = new Product();
                iReturn = Prd.Update_Slide_Priority(objDivCode, slno, prt, mode, subDiv, modeVal, brndVal);
            }
            if (iReturn > 0)
            {
                objField = "true";
            }
        }
        catch (Exception ex)
        {

        }
        return objField;
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod]
    public List<Priority_View> GetPriority(string objmodePriority)
    {
        List<Priority_View> objField = new List<Priority_View>();
        string objDivCode = "1";
        string objSubDivCode = string.Empty;
        string objModeVal = string.Empty;

        Product Prd = new Product();
        DataSet dsPrt = new DataSet();

        if (objmodePriority.Contains('^'))
        {
            objSubDivCode = objmodePriority.Split('^')[0].Trim();
            objModeVal = objmodePriority.Split('^')[1].Trim();
            objmodePriority = objmodePriority.Split('^')[2].Trim();
        }

        dsPrt = Prd.GetPriorityView(objDivCode, objmodePriority, objModeVal, objSubDivCode);

        if (dsPrt.Tables[0].Rows.Count == 0)
        {
            return null;
        }
        else
        {
            foreach (DataRow column in dsPrt.Tables[0].Rows)
            {
                Priority_View objFFDet = new Priority_View();
                objFFDet.Product_Brd_Code = column["Product_Brd_Code"].ToString();
                objFFDet.Product_Brd_Name = column["Product_Brd_Name"].ToString();
                objFFDet.Priority = column["Priority"].ToString();
                objField.Add(objFFDet);
            }
        }
        return objField;
    }

    //public string TimeStamp
    //{
    //    get
    //    {
    //        return (HttpContext.Current.Session["TimeStamp"] !=
    //        null ? HttpContext.Current.Session["TimeStamp"].ToString() : "0");
    //    }
    //    set
    //    {
    //        HttpContext.Current.Session["TimeStamp"] = value;
    //    }
    //}

    //public string TimeStamp_Product
    //{
    //    get
    //    {
    //        return (HttpContext.Current.Session["TimpStamp_Product"] !=
    //        null ? HttpContext.Current.Session["TimpStamp_Product"].ToString() : "0");
    //    }
    //    set
    //    {
    //        HttpContext.Current.Session["TimpStamp_Product"] = value;
    //    }
    //}

    //public string TimeStamp_Value
    //{
    //    get
    //    {
    //        return (HttpContext.Current.Session["TimeStamp_Value"] !=
    //        null ? HttpContext.Current.Session["TimeStamp_Value"].ToString() : "0");
    //    }
    //    set
    //    {
    //        HttpContext.Current.Session["TimeStamp_Value"] = value;
    //    }
    //}

    //public void DisplayContactUI(string Month, string Year, string StockistCode)
    //{
    //    //Contact Display code here

    //    string div_code = HttpContext.Current.Session["div_code"].ToString();

    //    SecSale ss = new SecSale();
    //    DataSet ds = ss.Get_TransHead_TimeStamp(div_code, Month, Year, StockistCode);

    //    if (ds.Tables[0].Rows.Count > 0)
    //    {
    //        TimeStamp = ds.Tables[0].Rows[0]["TimeStamp"].ToString();
    //    }
    //    else
    //    {
    //        TimeStamp = null;
    //    }

    //}
    #endregion
}

#region EDetailingParam
public class Division_Detail
{
    public string Division_Code { get; set; }
    public string Division_Name { get; set; }
}
public class SubDivision_Detail
{
    public string SubDivision_Code { get; set; }
    public string SubDivision_Name { get; set; }
}
public class Brand_Detail
{
    public string Brand_Code { get; set; }
    public string Brand_Name { get; set; }
}
public class Product_Detail1
{
    public string Product_Code { get; set; }
    public string Product_Name { get; set; }
}
public class Spec_Detail
{
    public string Spec_Code { get; set; }
    public string Spec_Name { get; set; }
}
public class Therapy_Detail
{
    public string Therapy_Code { get; set; }
    public string Therapy_Name { get; set; }
}
public class Rating_Detail
{
    public string Rating_Code { get; set; }
    public string Rating_Name { get; set; }
}
public class Upload_View
{
    public string SI_NO { get; set; }
    public string Img_Src { get; set; }
    public string Img_Name { get; set; }
    public string Product_Brand_Code { get; set; }
    public string Product_Brand { get; set; }
    public string Product_Detail_Code { get; set; }
    public string Product_Detail_Name { get; set; }
    public string Doc_Special_Code { get; set; }
    public string Doc_Special_Name { get; set; }
    public string Product_Grp_Code { get; set; }
    public string Product_Grp_Name { get; set; }
    public string Priority { get; set; }
    public string File_type { get; set; }
    public string R_Code { get; set; }
    public string R_Name { get; set; }
}

public class Priority_View
{
    public string Product_Brd_Code { get; set; }
    public string Product_Brd_Name { get; set; }
    public string Product_Detail_Code { get; set; }
    public string Product_Detail_Name { get; set; }
    public string Doc_Cat_Code { get; set; }
    public string Doc_Cat_Name { get; set; }
    public string Product_Grp_Code { get; set; }
    public string Product_Grp_Name { get; set; }
    public string Priority { get; set; }
}
#endregion