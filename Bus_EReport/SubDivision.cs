using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DBase_EReport;

namespace Bus_EReport
{
    public class SubDivision
    {
        private string strQry = string.Empty;

        public DataSet getSubDiv(string divcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSubDiv = null;
            strQry = "SELECT subdivision_code,a.subdivision_sname,a.subdivision_name, " +
                     " (select count(d.subdivision_code) from Mas_Product_Detail d where charindex(cast(a.subdivision_code as varchar),d.subdivision_code )> 0 and d.Division_Code ='" + divcode + "' and Product_Active_Flag=0) Sub_Count" +
                     ",(select count(e.subdivision_code) from Mas_Salesforce_two e where charindex(cast(a.subdivision_code as varchar),e.subdivision_code )> 0 and e.Division_Code ='" + divcode + ",' and sf_status=0 and sf_TP_Active_Flag=0) SubField_Count" +
                    " FROM mas_subdivision a WHERE a.subdivision_active_flag=0 And a.Div_Code= '" + divcode + "'" +
                    " ORDER BY 2";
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
        // Sorting
        public DataTable getSubDivisionlist_DataTable(string divcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataTable dtSubDiv = null;

            strQry = "SELECT subdivision_code,subdivision_sname,subdivision_name, " +
                            " (select count(d.subdivision_code) from Mas_Product_Detail d where charindex(cast(a.subdivision_code as varchar),d.subdivision_code )> 0 and d.Division_Code ='" + divcode + "') Sub_Count" +
                            ",(select count(e.subdivision_code) from Mas_Salesforce e where charindex(cast(a.subdivision_code as varchar),e.subdivision_code )> 0 and e.Division_Code ='" + divcode + ",') SubField_Count" +
                           " FROM mas_subdivision a WHERE subdivision_active_flag=0 And Div_Code= '" + divcode + "'" +
                           " ORDER BY 2";
            try
            {
                dtSubDiv = db_ER.Exec_DataTable(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dtSubDiv;
        }
        public DataSet getSubDiv_Name(string div_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsDocCat = null;
            strQry = " select subdivision_code,subdivision_sname,subdivision_name from mas_subdivision " +
                     " where  Div_Code = '" + div_code + "' and subdivision_active_flag=0 ";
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
        public DataSet getSubDiv(string divcode,string subdivcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSubDiv = null;
            strQry = "SELECT subdivision_sname,subdivision_name " +
                     " FROM mas_subdivision WHERE subdivision_active_flag=0 And subdivision_code= '" + subdivcode + "' AND Div_Code= '" + divcode + "'" +
                     " ORDER BY 2";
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
        public bool RecordExist(string subdiv_sname, string divcode)
        {

            bool bRecordExist = false;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "SELECT COUNT(subdivision_code) FROM mas_subdivision WHERE subdivision_sname='" + subdiv_sname + "' and Div_Code= '" + divcode + "' ";
                int iRecordExist = db.Exec_Scalar(strQry);

                if (iRecordExist > 0)
                    bRecordExist = true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return bRecordExist;
        }
        public bool sRecordExist(string subdiv_name, string divcode)
        {

            bool bRecordExist = false;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "SELECT COUNT(subdivision_code) FROM mas_subdivision WHERE subdivision_name='" + subdiv_name + "' and Div_Code= '" + divcode + "' ";
                int iRecordExist = db.Exec_Scalar(strQry);

                if (iRecordExist > 0)
                    bRecordExist = true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return bRecordExist;
        }

        public bool RecordExist(int subdivision_code, string subdiv_sname, string divcode)
        {

            bool bRecordExist = false;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "SELECT COUNT(subdivision_code) FROM mas_subdivision WHERE subdivision_code != '" + subdivision_code + "' AND subdivision_sname ='" + subdiv_sname + "' and Div_Code= '" + divcode + "' ";
   
                int iRecordExist = db.Exec_Scalar(strQry);

                if (iRecordExist > 0)
                    bRecordExist = true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return bRecordExist;
        }
        public bool sRecordExist(int subdivision_code, string subdiv_name, string divcode)
        {

            bool bRecordExist = false;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "SELECT COUNT(subdivision_code) FROM mas_subdivision WHERE subdivision_code != '" + subdivision_code + "' AND subdivision_name ='" + subdiv_name + "' and Div_Code= '" + divcode + "' ";

                int iRecordExist = db.Exec_Scalar(strQry);

                if (iRecordExist > 0)
                    bRecordExist = true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return bRecordExist;
        }

        public int RecordAdd(string divcode,string subdiv_sname, string subdiv_name)
        {
            int iReturn = -1;
            if (!RecordExist(subdiv_sname, divcode))
            {
                if (!sRecordExist(subdiv_name, divcode))
                {
                    try
                    {
                        DB_EReporting db = new DB_EReporting();

                        strQry = "SELECT isnull(max(subdivision_code)+1,'1') subdivision_code from mas_subdivision ";
                        int subdivision_code = db.Exec_Scalar(strQry);

                        strQry = "INSERT INTO mas_subdivision(subdivision_code,div_code,subdivision_sname,subdivision_name,created_Date,LastUpdt_Date,SubDivision_Active_Flag)" +
                                 "values('" + subdivision_code + "','" + divcode + "','" + subdiv_sname + "', '" + subdiv_name + "',getdate(),getdate(),0) ";

                        iReturn = db.ExecQry(strQry);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
                else
                {
                    iReturn = -2;
                }
            }
            else
            {
                iReturn = -3;
            }
            return iReturn;
        }
         public int RecordUpdate(int subdivision_code, string subdiv_sname, string subdiv_name, string divcode)
            {
                int iReturn = -1;
                if (!RecordExist(subdivision_code,subdiv_sname, divcode))
            {
                if (!sRecordExist(subdivision_code,subdiv_name,divcode))
                {
                    try
                    {

                        DB_EReporting db = new DB_EReporting();

                        strQry = "UPDATE mas_subdivision " +
                                 " SET subdivision_sname = '" + subdiv_sname + "', " +
                                 " subdivision_name = '" + subdiv_name + "' , " +
                                 " LastUpdt_Date = getdate() " +
                                 " WHERE subdivision_code = '" + subdivision_code + "' ";

                        iReturn = db.ExecQry(strQry);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
                else
                {
                    iReturn = -2;
                }
            }
              else
              {
                  iReturn = -3;
              }
                return iReturn;

            }

            public int RecordDelete(int  subdivision_code)
            {
                int iReturn = -1;
                try
                {

                    DB_EReporting db = new DB_EReporting();

                    strQry = "DELETE FROM  mas_subdivision WHERE subdivision_code = '" + subdivision_code + "' ";

                    iReturn = db.ExecQry(strQry);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                return iReturn;

            }
        //Changes done by priya

            public int DeActivate(int subdivision_code)
            {
                int iReturn = -1;

                try
                {

                    DB_EReporting db = new DB_EReporting();

                    strQry = "UPDATE mas_subdivision " +
                                " SET subdivision_active_flag=1 , " +
                                " LastUpdt_Date = getdate() " +
                                " WHERE subdivision_code = '" + subdivision_code + "' ";

                    iReturn = db.ExecQry(strQry);
                }
                catch (Exception ex)
                {
                    throw ex;
                }

                return iReturn;

            }   
        //end
            public DataSet getSubdivision(string divcode)
            {
                DB_EReporting db_ER = new DB_EReporting();

                DataSet dsSubDiv = null;
        
                strQry = " SELECT 0 as subdivision_code,'---Select---' as subdivision_name " +
                          " UNION " +
                      " SELECT subdivision_code,subdivision_name " +
                      " FROM  mas_subdivision where Div_Code='" + divcode + "'" +
                      " and subdivision_active_flag=0 ";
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
            public DataSet getSubdiv_Prod(string divcode, string subdivision_code)
            {
                DB_EReporting db_ER = new DB_EReporting();

                DataSet dsProCat = null;             
                
                strQry = " SELECT a.Product_Detail_Code,a.Product_Detail_Name,a.Product_Sale_Unit,a.Product_Description, " +
                          " a.Product_Sample_Unit_One,a.Product_Sample_Unit_Two,a.Product_Sample_Unit_Three,b.Product_Cat_Name," +
                           " c.Product_Grp_Name, d.subdivision_code FROM  mas_subdivision d,Mas_Product_Category b, " +
                           " Mas_Product_Group c join Mas_Product_Detail a on a.subdivision_code like '" + subdivision_code + ',' + "%'  or " +
                            " a.subdivision_code like '%" + ',' + subdivision_code + "' or a.subdivision_code like '%" + ',' + subdivision_code + ',' + "%' " +
                            " WHERE a.product_cat_code = b.product_cat_code AND a.Product_Grp_Code = c.product_grp_code" +
                            " AND d.SubDivision_Active_Flag=0 AND a.Product_Active_Flag=0 and  a.Division_Code= '" + divcode + "' and d.subdivision_code ='" + subdivision_code + "'" +
                            "order by Product_Detail_Name";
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
            public DataSet getSubdiv_Sales(string divcode, string subdivision_code)
            {
                DB_EReporting db_ER = new DB_EReporting();

                DataSet dsDivision = null;
                strQry = " SELECT a.SF_Code, a.Sf_Name, a.Division_Code,a.Sf_HQ,case when a.sf_Type = 1 THEN 'Medical Rep' ELSE 'Manager' END as sf_type,  " +
                    " (select Sf_Name from mas_salesforce where sf_code=a.Reporting_To_SF) as Reporting_To,c.Designation_Name " +
                       " FROM Mas_SF_Designation c, mas_subdivision b join  mas_salesforce a on a.subdivision_code like '" + subdivision_code + ',' + "%'  or " +
                        " a.subdivision_code like '%" + ',' + subdivision_code + "' or a.subdivision_code like '%" + ',' + subdivision_code + ',' + "%' " +
                        " WHERE SF_Status=0  AND lower(sf_code) != 'admin' AND a.SF_Status = 0 AND a.sf_Tp_Active_flag = 0 " +
                        " and b.SubDivision_Active_Flag=0  and  b.subdivision_code ='" + subdivision_code + "' AND (a.Division_Code like '" + divcode + ',' + "%'  or " +
                        " a.Division_Code like '%" + ',' + divcode + ',' + "%') and a.Designation_Code=c.Designation_Code ORDER BY 2";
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

        //Changes done by Priya

            public DataSet getSubDiv_Create(string divcode)
            {
                DB_EReporting db_ER = new DB_EReporting();

                DataSet dsSubDiv = null;
                strQry = "SELECT subdivision_code,subdivision_sname,subdivision_name " +
                         " FROM mas_subdivision WHERE subdivision_active_flag=0 And Div_Code= '" + divcode + "'" +
                         " union select '' subdivision_code,'ALL' subdivision_sname,'ALL' subdivision_name ORDER BY 2";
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

            public DataSet GetSubdiv_Code(string subdivision_name, string div_code)
            {
                DB_EReporting db_ER = new DB_EReporting();

                DataSet dsListedDR = null;
                if (div_code.Contains(','))
                {
                    div_code = div_code.Remove(div_code.Length - 1);
                }
                strQry = "select subdivision_code from mas_subdivision where subdivision_name='" + subdivision_name + "' and Div_Code = '" + div_code + "'";

                try
                {
                    dsListedDR = db_ER.Exec_DataSet(strQry);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                return dsListedDR;
            }

            public DataSet getSub_sf(string sfcode)
            {
                DB_EReporting db_ER = new DB_EReporting();

                DataSet dsListedDR = null;


                strQry = "SELECT subdivision_code,Division_Code  " +
                            " FROM Mas_Salesforce " +
                            " WHERE Sf_Code =  '" + sfcode + "' ";
                try
                {
                    dsListedDR = db_ER.Exec_DataSet(strQry);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                return dsListedDR;
            }

        //start
        public DataSet getSubdiv_Prodbrand(string divcode, string subdivision_code)
        {
            DB_EReporting db_ER = new DB_EReporting();
            DataSet dsSubDivbrand = null;
            strQry = "select distinct B.product_brd_code,b.Product_Brd_Name,Product_Detail_Code,Product_Detail_Name, s.subdivision_name,s.subdivision_code " +
                    "from mas_subdivision s, Mas_Product_Brand b " +
                    "join Mas_Product_Detail d on d.subdivision_code like '" + subdivision_code + ',' + "%'  or " +
                        " d.subdivision_code like '%" + ',' + subdivision_code + "' or d.subdivision_code like '%" + ',' + subdivision_code + ',' + "%' " +
                    "WHere B.Product_Brd_Code = D.Product_Brd_Code and s.SubDivision_Active_Flag=0 AND  d.Division_Code= ' " + divcode + " ' and s.subdivision_code ='" + subdivision_code + "' " +
                    "order by b.Product_Brd_Name";


            try
            {
                dsSubDivbrand = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsSubDivbrand;
        }

        public DataSet getSubdiv_brand(string divcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dssubdiv_brand = null;

            strQry = " SELECT 0 as subdivision_code,'---Select---' as subdivision_name " +
                      " UNION " +
                  " SELECT subdivision_code,subdivision_name " +
                  " FROM  mas_subdivision where Div_Code='" + divcode + "'" +
                  " and subdivision_active_flag=0 ";
            try
            {
                dssubdiv_brand = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dssubdiv_brand;
        }
        //end
        //by sujeetha
        public DataSet getSubdivisionSF(string divcode, string Sf_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSubDiv = null;

            strQry = " SELECT 0 as subdivision_code,'---Select---' as subdivision_name  UNION SELECT MS.subdivision_code,subdivision_name FROM  mas_subdivision MS, Mas_Salesforce Sf where Div_Code = '" + divcode + "' and subdivision_active_flag = 0 and Sf_Code = '" + Sf_code + "' AND ( sf.subdivision_code like CONVERT(varchar, MS.subdivision_code) +','+'%' )";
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
        public DataSet GetDoctor(string div_code, string sf_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsDivision = null;

            strQry = " Select Listeddrcode,Listeddr_name from mas_listeddr where listeddr_active_flag=0 and sf_code='" + sf_code + "' and division_code='" + div_code + "'";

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
        public DataSet GetSpecBrd(string div_code, string Spec_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsDivision = null;

            strQry = "select distinct Product_Brand,Product_Brand_Code from Product_Image_List  where Division_code ='" + div_code + "' and Doc_Special_Code like '%" + Spec_code + "%' and Flag = 0 ";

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
        public DataSet GetTherapyBrd(string div_code, string Therapy_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsDivision = null;

            strQry = "select distinct Product_Brand,Product_Brand_Code from Product_Image_List  where Division_code ='" + div_code + "' and Product_Grp_Code like '%" + Therapy_code + "%' and Flag = 0 ";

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
        public DataSet GetDoctorProductBrd(string div_code, string sf_code, string listeddrcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsDivision = null;

            strQry = " SELECT DISTINCT a.Product_Code, pil.Product_Brand,pil.Product_Brand_Code FROM Map_LstDrs_Product a JOIN Product_Image_List pil  ON ',' + pil.Product_Detail_Code + ',' LIKE '%,' + CAST(a.Product_Code AS VARCHAR) + ',%' " +
                       " WHERE a.Division_Code = '" + div_code + "'  AND a.listeddr_code = '" + listeddrcode + "'   AND a.Sf_Code = '" + sf_code + "' ";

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
}
