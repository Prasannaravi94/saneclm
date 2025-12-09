using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DBase_EReport;
using System.Configuration;

namespace Bus_EReport
{
    public class Listedetails
    {
        private string strQry = string.Empty;

        public int RecordAdd(string CCU_Name, string Ccu_Address1, string Ccu_Cat, string Ccu_Cat_txt, string Ccu_Terr, string Ccu_Terr_txt, string sf_code)
        {
            int iReturn = -1;

            if (!sRecordExist(CCU_Name, sf_code))
            {
                try
                {

                    DB_EReporting db = new DB_EReporting();

                    int Division_Code = -1;
                    int ccu_code = -1;

                    CCU_Name = CCU_Name.Replace("  ", " ");
                    string username = "-";
                    DataSet dscmn = new DataSet();
                    strQry = "select division_code,Sf_Name +' - '+Sf_HQ Sf_Name_HQ from Mas_Salesforce_AM where Sf_Code = '" + sf_code + "' ";
                    //Division_Code = db.Exec_Scalar(strQry);
                    dscmn = db.Exec_DataSet(strQry);
                    if(dscmn.Tables[0].Rows.Count>0)
                    {
                        Division_Code = Convert.ToInt32(dscmn.Tables[0].Rows[0]["division_code"].ToString());
                        username = dscmn.Tables[0].Rows[0]["Sf_Name_HQ"].ToString();
                    }

                    //strQry = "SELECT ISNULL(MAX(CCU_Sln),0)+1 FROM Mas_CCU ";
                    //ccu_code = db.Exec_Scalar(strQry);

                    strQry = "insert into Mas_CCU (CCU_Name,UserName,Sf_Code,Speciality_Name,Speciality_Code,Territory_Name, Territory_Code,Address,CCU_Active_Flag,Division_Code,CreatedDate) " +
                             " VALUES('" + CCU_Name + "','" + username + "','" + sf_code + "','" + Ccu_Cat_txt + "','" + Ccu_Cat + "',  '" + Ccu_Terr_txt + "',  '" + Ccu_Terr + "', '" + Ccu_Address1 + "', 0, '" + Division_Code + "', getdate())";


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
            return iReturn;
        }

        public bool RecordExist(string CCU_Name)
        {

            bool bRecordExist = false;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "SELECT COUNT(CCU_Name) FROM Mas_CCU WHERE CCU_Name='" + CCU_Name + "' ";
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

        public int DeActivate(string CCU_Sln)
        {
            int iReturn = -1;

            try
            {

                DB_EReporting db = new DB_EReporting();

                strQry = "UPDATE Mas_CCU " +
                            " SET CCU_Active_Flag=1 , " +
                            " CCU_Deact_Dt = getdate() " +
                            " WHERE CCU_Sln = '" + CCU_Sln + "' ";

                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return iReturn;

        }

        public int ReActivate(string CCU_Sln)
        {
            int iReturn = -1;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = " UPDATE Mas_CCU" +
                         " SET CCU_Active_Flag=0, " +
                         " LastUpdt_Date = getdate() " +
                         " where CCU_Sln = '" + CCU_Sln + "' ";
                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iReturn;
        }
        public int BulkEdit(string str, string ccu_code)
        {
            int iReturn = -1;
            try
            {
                DB_EReporting db = new DB_EReporting();
                strQry = "UPDATE Mas_CCU SET " + str + "  Where CCU_Sln='" + ccu_code + "'";
                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iReturn;
        }

        public int BulkEdit_New(string sf_code, string CCU_Code, string CCU_name, string div_code)
        {
            int iReturn = -1;
            try
            {
                DataSet dsname = new DataSet();
                DB_EReporting db = new DB_EReporting();
                strQry = "Select CCU_Name from Mas_CCU where Sf_Code='" + sf_code + "' and CCU_Sln<>'" + CCU_Code + "' and CCU_Name='" + CCU_name + "' and Division_Code='" + div_code + "' and CCU_Active_Flag=0";
                dsname = db.Exec_DataSet(strQry);
                if (dsname.Tables[0].Rows.Count > 0)
                {
                    iReturn = 1;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iReturn;
        }
        public int BulkEdit_Map_DHCOP(string sf, string div, string Hospital_Code,string CCU_Sln,string ONCO_Sln,string Piles_Clinic_Sln, string doc_code)
        {
            int iReturn = -1;
            try
            {
                DataSet docds = null;
                DB_EReporting db = new DB_EReporting();
                //strQry = "UPDATE Mas_CCU SET " + str + "  Where CCU_Sln='" + doc_code + "'";
                strQry = "Select Doctor_Code from Map_Doctor_Hospital_CCU_ONCO_PilesClinic where Doctor_Code='" + doc_code + "' ";
                docds = db.Exec_DataSet(strQry);
                if(docds.Tables[0].Rows.Count>0)
                {
                    strQry = "Update Map_Doctor_Hospital_CCU_ONCO_PilesClinic set Hospital_Code='"+ Hospital_Code  + "',CCU_Sln='"+ CCU_Sln  + "',ONCO_Sln='"+ ONCO_Sln + "',Piles_Clinic_Sln='"+ Piles_Clinic_Sln  + "'  where Doctor_Code='" + doc_code + "'";
                } else { 
                    strQry = "insert into Map_Doctor_Hospital_CCU_ONCO_PilesClinic values('" + sf + "','" + div + "','" + doc_code + "','"+ Hospital_Code + "','"+ CCU_Sln + "','"+ ONCO_Sln + "','"+ Piles_Clinic_Sln + "',GETDATE(),0,'')";
                }
                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iReturn;
        }
        public int BulkEdit_Map_DHCOP_Del(string sf, string div, string terr)
        {
            int iReturn = -1;
            try
            {
                DB_EReporting db = new DB_EReporting();

                string str = "";
                if (terr != "" && terr != "0") { str = " and DR.Territory_Code='" + terr + "' "; }

                strQry = "delete from Map_Doctor_Hospital_CCU_ONCO_PilesClinic where Sf_Code = '" + sf + "' and Doctor_Code in (Select ListedDrCode from Mas_ListedDr DR where Sf_Code = '" + sf + "' " + str + ") ";

                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iReturn;
        }
        public DataSet getTerritory_CCU(string CCU_Sln, string sf_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsCCU = null;

            strQry = " SELECT Territory_Code,Speciality_Code FROM  Mas_CCU " +
                     " WHERE CCU_Sln='" + CCU_Sln + "' AND sf_Code= '" + sf_code + "' ";
            try
            {
                dsCCU = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsCCU;
        }

        public DataSet getCcuDetails(string sfcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsCCU = null;

            strQry = "SELECT d.CCU_Sln, d.CCU_Name,d.Address,t.Territory_Code, t.territory_Name,s.Doc_Special_Code, s.Doc_Special_Name,convert(char(11),d.CreatedDate ,103)Created_Date FROM " +
                        "Mas_CCU d, Mas_Territory_Creation t, Mas_Doctor_Speciality s " +
                        "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code and d.Speciality_Code  = s.Doc_Special_Code and d.Division_Code=s.Division_Code " +
                        "and d.CCU_Active_Flag = 0 order by CCU_Name";
            try
            {
                dsCCU = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsCCU;
        }
        
        public DataSet getCCU(string sfcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsCCU = null;

            strQry = "SELECT d.CCU_Sln, d.CCU_Name,d.Address,t.Territory_Code, t.territory_Name,s.Doc_Special_Code, s.Doc_Special_Name,convert(char(11),d.CreatedDate ,103)Created_Date FROM " +
                        "Mas_CCU d, Mas_Territory_Creation t, Mas_Doctor_Speciality s " +
                        "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code and d.Speciality_Code  = s.Doc_Special_Code and d.Division_Code=s.Division_Code " +
                        "and d.CCU_Active_Flag = 0 order by CCU_Name";
            try
            {
                dsCCU = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsCCU;
        }

        public DataTable getCculist_DataTable(string sfcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataTable dtCcu = null;

            strQry = "SELECT d.CCU_Sln, d.CCU_Name,d.Address,t.Territory_Code, t.territory_Name,s.Doc_Special_Code, s.Doc_Special_Name,convert(char(11),d.CreatedDate ,103)Created_Date FROM " +
                       "Mas_CCU d, Mas_Territory_Creation t, Mas_Doctor_Speciality s " +
                       "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code and d.Speciality_Code  = s.Doc_Special_Code and d.Division_Code=s.Division_Code " +
                       "and d.CCU_Active_Flag = 0 order by CCU_Name";
            try
            {
                dtCcu = db_ER.Exec_DataTable(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dtCcu;
        }

        //sorting Reactivation

        public DataTable getCculist_DataTable_ReAct(string sfcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataTable dtCcu = null;

            strQry = "SELECT d.CCU_Sln, d.CCU_Name,d.Address,t.Territory_Code, t.territory_Name,s.Doc_Special_Code, s.Doc_Special_Name,convert(char(11),d.CreatedDate ,103)Created_Date FROM " +
                        "Mas_CCU d, Mas_Territory_Creation t, Mas_Doctor_Speciality s " +
                        "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code and d.Speciality_Code  = s.Doc_Special_Code and d.Division_Code=s.Division_Code " +
                        "and d.CCU_Active_Flag = 1 order by CCU_Name";
            try
            {
                dtCcu = db_ER.Exec_DataTable(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dtCcu;
        }

        public DataTable getCcuAlpha_DataTable(string sfcode, string sAlpha)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataTable dtCcu = null;
            strQry = "SELECT d.CCU_Sln, d.CCU_Name,d.Address, t.territory_Name,s.Doc_Special_Code, s.Doc_Special_Name,convert(char(11),d.Created_Date ,103)Created_Date FROM " +
                         "Mas_Ccu d, Mas_Territory_Creation t, Mas_Doctor_Speciality s " +
                         "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code and d.Speciality_Code  = s.Doc_Special_Code and d.Division_Code=s.Division_Code " +
                         "and d.CCU_Active_Flag = 0" +
                     " AND LEFT(CCU_Name,1) = '" + sAlpha + "' " +
                     " ORDER BY 2";
            try
            {
                dtCcu = db_ER.Exec_DataTable(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dtCcu;
        }
        public int RecordCount(string sf_code)
        {
            int iReturn = -1;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "SELECT COUNT(CCU_Sln) FROM Mas_CCU WHERE Sf_Code = '" + sf_code + "' and CCU_Active_Flag = 0";
                iReturn = db.Exec_Scalar(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iReturn;
        }
        public DataSet getCCU(string sfcode, string CCU_Sln)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsCCU = null;

            strQry = "SELECT d.CCU_Sln, d.CCU_Name,d.Address,s.Doc_Special_Name, t.territory_Name FROM " +
                        "Mas_CCU d, Mas_Territory_Creation t , Mas_Doctor_Speciality s " +
                        "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code  and d.Division_Code  = t.Division_Code and d.Speciality_Code  = s.Doc_Special_Code  and d.Division_Code  = s.Division_Code " +
                        "and d.CCU_Sln = '" + CCU_Sln + "' and d.CCU_Active_Flag = 0";
            try
            {
                dsCCU = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsCCU;
        }
 
        public DataSet getCcu_Alphabet(string sfcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsCCU = null;
            strQry = "select '1' val,'All' CCU_Name " +
                     " union " +
                     " select distinct LEFT(CCU_Name,1) val, LEFT(CCU_Name,1) CCU_Name" +
                     " FROM Mas_CCU " +
                     " WHERE CCU_Active_Flag=0 " +
                     " AND Sf_Code =  '" + sfcode + "' " +
                     " ORDER BY 1";
            try
            {
                dsCCU = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsCCU;
        }

        public DataSet getCcu_Alphabet(string sfcode, string sAlpha)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsCCU = null;
            strQry = "SELECT d.CCU_Sln, d.CCU_Name,d.Address, t.territory_Name,s.Doc_Special_Name FROM " +
                         "Mas_CCU d, Mas_Territory_Creation t, Mas_Doctor_Speciality s " +
                         "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code  and d.division_code  = t.division_code and d.Speciality_Code  = s.Doc_Special_Code  and d.division_code  = s.division_code " +
                         "and d.CCU_Active_Flag = 0" +
                     " AND LEFT(CCU_Name,1) = '" + sAlpha + "' " +
                     " ORDER BY 2";
            try
            {
                dsCCU = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsCCU;
        }
         
        public int RecordUpdate_CCU(string CCU_Sln, string CCU_Name, string Address, string Speciality_Code, string Territory_Code, string sf_code)
        {
            int iReturn = -1;
            if (!RecordExist(CCU_Sln, CCU_Name, sf_code))
            {
                try
                {

                    DB_EReporting db = new DB_EReporting();
                    CCU_Name = CCU_Name.Replace("  ", " ");

                    strQry = "UPDATE Mas_CCU " +
                             " SET CCU_Name = '" + CCU_Name + "', " +
                             " Address = '" + Address + "', " +
                             " Speciality_Code = '" + Speciality_Code + "'," +
                             " Territory_Code = '" + Territory_Code + "'," +
                             " LastUpdt_Date = getdate() " +
                             " WHERE CCU_Sln = '" + CCU_Sln + "'  and  sf_code = '" + sf_code + "'";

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
            return iReturn;
        }
        public DataSet get_Speciality(string sfcode)
        {
            DB_EReporting db_ER = new DB_EReporting();
            int Division_Code = -1;
            DataSet dscmn = new DataSet();
            strQry = "select division_code from Mas_Salesforce_AM where Sf_Code = '" + sfcode + "' ";
            //Division_Code = db.Exec_Scalar(strQry);
            dscmn = db_ER.Exec_DataSet(strQry);
            if (dscmn.Tables[0].Rows.Count > 0)
            {
                Division_Code = Convert.ToInt32(dscmn.Tables[0].Rows[0]["division_code"].ToString());
            }

            DataSet dsSF = null;

            strQry = " SELECT 0 as Doc_Special_Code,'---Select---' as Doc_Special_Name " +
                           " UNION " +
                       " SELECT Doc_Special_Code,Doc_Special_Name " +
                       " FROM  Mas_Doctor_Speciality where Division_Code='" + Division_Code + "'" +
                       " and Doc_Special_Active_Flag=0 ";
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
        public DataSet get_Territory(string sfcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;

            strQry = " SELECT 0 as Territory_Code,'---Select---' as Territory_Name " +
                           " UNION " +
                       " SELECT Territory_Code,Territory_Name " +
                       " FROM  Mas_Territory_Creation where Sf_Code='" + sfcode + "'" +
                       " and territory_active_flag=0 ";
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
        public DataSet getEmptyCcu()
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsChemist = null;

            strQry = " SELECT TOP 10 '' CCU_Name,'' Address " +
                     " FROM  sys.tables ";
            try
            {
                dsChemist = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsChemist;
        }

        
        public DataSet getCcu_React(string sfcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsCCU = null;

            strQry = "SELECT d.CCU_Sln, d.CCU_Name,d.Address,t.Territory_Code, t.territory_Name,s.Doc_Special_Code, s.Doc_Special_Name,convert(char(11),d.CreatedDate ,103)Created_Date,convert(char(11),d.CCU_Deact_Dt ,103)CCU_Deact_Dt FROM " +
                         "Mas_CCU d, Mas_Territory_Creation t, Mas_Doctor_Speciality s " +
                         "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code and d.Speciality_Code  = s.Doc_Special_Code and d.Division_Code=s.Division_Code " +
                         "and d.CCU_Active_Flag = 1  order by CCU_Name";
            try
            {
                dsCCU = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsCCU;
        }
 
        public int GetCcuCode()
        {
            int iReturn = -1;

            try
            {

                DB_EReporting db = new DB_EReporting();

                strQry = "SELECT isnull(Max(CCU_Sln)+1,'1') CCU_Sln from Mas_CCU";

                iReturn = db.Exec_Scalar(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return iReturn;

        }

        public DataSet getListedCcuforName(string sfcode, string Name)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsCCU = null;
 
            strQry = "SELECT d.CCU_Sln, d.CCU_Name,d.Address,t.Territory_Code, t.territory_Name,s.Doc_Special_Code, s.Doc_Special_Name,convert(char(11),d.CreatedDate ,103)Created_Date FROM " +
                        "Mas_CCU d, Mas_Territory_Creation t, Mas_Doctor_Speciality s " +
                        "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code and d.Speciality_Code  = s.Doc_Special_Code and d.Division_Code=s.Division_Code " +
                        "and d.CCU_Active_Flag = 0 and d.CCU_Name like '%" + Name + "%' order by CCU_Name";
            try
            {
                dsCCU = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsCCU;
        }

        public DataSet getTerritory(string sfcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;

            strQry = " SELECT 0 as Territory_Code,'---Select---' as Territory_Name " +
                           " UNION " +
                       " SELECT Territory_Code,Territory_Name " +
                       " FROM  Mas_Territory_Creation where Sf_Code='" + sfcode + "'" +
                       " and territory_active_flag=0 ";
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

        public DataTable getDTTerr(string sfcode, string terr_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataTable dsCcu = null;

            strQry = "SELECT d.CCU_Sln, d.CCU_Name,d.Address,t.Territory_Code, t.territory_Name,s.Doc_Special_Code, s.Doc_Special_Name,convert(char(11),d.CreatedDate ,103)Created_Date FROM " +
                        "Mas_CCU d, Mas_Territory_Creation t, Mas_Doctor_Speciality s " +
                        "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code and d.Speciality_Code  = s.Doc_Special_Code and d.Division_Code=s.Division_Code " +
                        "and d.CCU_Active_Flag = 0 and d.Territory_Code = '" + terr_code + "' order by CCU_Name";
            try
            {
                dsCcu = db_ER.Exec_DataTable(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsCcu;
        }

        public DataSet getListedCcuforTerr(string sfcode, string terr_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsCCU = null;

            strQry = "SELECT d.CCU_Sln, d.CCU_Name,d.Address,t.Territory_Code, t.territory_Name,s.Doc_Special_Code, s.Doc_Special_Name,convert(char(11),d.CreatedDate ,103)Created_Date FROM " +
                        "Mas_CCU d, Mas_Territory_Creation t, Mas_Doctor_Speciality s " +
                        "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code and d.Speciality_Code  = s.Doc_Special_Code and d.Division_Code=s.Division_Code " +
                        "and d.CCU_Active_Flag = 0 and d.Territory_Code = '" + terr_code + "' order by CCU_Name";
            try
            {
                dsCCU = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsCCU;
        }
        public DataTable getDTCcu_Name(string sfcode, string Name)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataTable dsCCU = null;

            strQry = "SELECT d.CCU_Sln, d.CCU_Name,d.Address,t.Territory_Code, t.territory_Name,s.Doc_Special_Code, s.Doc_Special_Name,convert(char(11),d.Created_Date ,103)Created_Date FROM " +
                        "Mas_Ccu d, Mas_Territory_Creation t , Mas_Doctor_Speciality s" +
                        "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code  and d.Division_Code=t.Division_Code and d.Speciality_Code  = s.Doc_Special_Code and d.Division_Code=s.Division_Code " +
                        "and d.CCU_Name like '%" + Name + "%'" +
                        "and d.CCU_Active_Flag = 0";
            try
            {
                dsCCU = db_ER.Exec_DataTable(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsCCU;
        }
          
        public DataSet getCcu_Count(string sf_code, string div_code)
        {
            DB_EReporting db_ER = new DB_EReporting();
            DataSet dsChemist = null;

            strQry = "SELECT COUNT(CCU_Sln) from Mas_CCU WHERE Sf_Code = '" + sf_code + "' and Division_Code='" + div_code + "' and CCU_Active_Flag= 0 ";

            try
            {
                dsChemist = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsChemist;
        }
        public bool RecordExist(string CCU_Sln, string CCU_Name, string sf_code)
        {

            bool bRecordExist = false;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "SELECT COUNT(CCU_Name) FROM Mas_CCU WHERE CCU_Name = '" + CCU_Name + "' AND CCU_Sln!='" + CCU_Sln + "' AND Sf_Code ='" + sf_code + "' ";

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

        public bool sRecordExist(string CCU_Name, string sf_code)
        {

            bool bRecordExist = false;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "SELECT COUNT(CCU_Name) FROM Mas_CCU WHERE CCU_Name='" + CCU_Name + "' AND Sf_Code='" + sf_code + "'";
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
 
        public DataSet FetchCategory(string sf_code)
        {
            DB_EReporting db_ER = new DB_EReporting();
            int div_code = -1;

            DataSet dsTerr = null;

            strQry = "select division_code from Mas_Salesforce_AM where Sf_Code = '" + sf_code + "' ";
            div_code = db_ER.Exec_Scalar(strQry);

            strQry = " SELECT 0 as Cat_Code,'---Select---' as Chem_Cat_SName, '' as Chem_Cat_Name " +
                         " UNION " +
                     " SELECT Cat_Code,Chem_Cat_SName,Chem_Cat_Name " +
                     " FROM  Mas_Chemist_Category where division_Code = '" + div_code + "' AND Chem_Cat_Active_Flag=0 ";
            try
            {
                dsTerr = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsTerr;
        }

        public DataSet FetchSpeciality(string sf_code)
        {
            DB_EReporting db_ER = new DB_EReporting();
            int div_code = -1;

            DataSet dsTerr = null;

            strQry = "select division_code from Mas_Salesforce_AM where Sf_Code = '" + sf_code + "' ";
            div_code = db_ER.Exec_Scalar(strQry);

            strQry = " SELECT 0 as Doc_Special_Code,'---Select---' as Doc_Special_SName, '---Select---' as Doc_Special_Name " +
                         " UNION " +
                     " SELECT Doc_Special_Code,Doc_Special_SName,Doc_Special_Name " +
                     " FROM  Mas_Doctor_Speciality where division_Code = '" + div_code + "' AND Doc_Special_Active_Flag=0 ";
            try
            {
                dsTerr = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsTerr;
        }
        public DataSet FetchHospital(string sf_code, string terr, string div, string srchstr)
        {
            DB_EReporting db_ER = new DB_EReporting();

            div = div + ",";

            string str = "";
            if (terr != "" && terr != "0") { str = " and TR.Territory_Code='" + terr + "' "; }

            DataSet dsHos = null;
            if(srchstr.ToString()=="All")
            {
                strQry = " SELECT '' as Hospital_Code,'---Select---' as Hospital_Name " +
                         " UNION " +
                         " SELECT '0' as Hospital_Code,'All' as Hospital_Name " +
                         " UNION " +
                     " SELECT cast(Hospital_Code as varchar)Hospital_Code,Hospital_Name " +
                     " FROM fn_Sf_Det('" + div + "','" + sf_code + "') fn join Mas_Hospital TR on fn.Sf_Code=TR.Sf_Code " + str + " AND Hospital_Active_Flag=0 order by Hospital_Name ";
            } else { 
            strQry = " SELECT 0 as Hospital_Code,'---Select---' as Hospital_Name " +
                         " UNION " +
                     " SELECT Hospital_Code,Hospital_Name " +
                     " FROM fn_Sf_Det('" + div + "','" + sf_code + "') fn join Mas_Hospital TR on fn.Sf_Code=TR.Sf_Code " + str + " AND Hospital_Active_Flag=0 order by Hospital_Name ";
            }
            try
            {
                dsHos = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsHos;
        }
        public DataSet FetchCcu(string sf_code, string terr, string div, string srchstr)
        {
            DB_EReporting db_ER = new DB_EReporting();
           
            div = div + ",";

            string str = "";
            if (terr != "" && terr != "0") { str = " and MC.Territory_Code='" + terr + "' "; }

            DataSet dsTerr = null;
            if (srchstr.ToString() == "All")
            {
                strQry = " SELECT '' as CCU_Sln,'---Select---' as CCU_Name " +
                         " UNION " +
                         " SELECT '0' as CCU_Sln,'All' as CCU_Name " +
                         " UNION " +
                     " SELECT cast(CCU_Sln as varchar)CCU_Sln,CCU_Name " +
                     " FROM fn_Sf_Det('" + div + "','" + sf_code + "') fn join Mas_CCU MC on fn.sf_code=MC.Sf_Code " + str + " AND CCU_Active_Flag=0";
            } else
            {
                strQry = " SELECT 0 as CCU_Sln,'---Select---' as CCU_Name " +
                         " UNION " +
                     " SELECT CCU_Sln,CCU_Name " +
                     " FROM fn_Sf_Det('" + div + "','" + sf_code + "') fn join Mas_CCU MC on fn.sf_code=MC.Sf_Code " + str + " AND CCU_Active_Flag=0";
            }
            try
            {
                dsTerr = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsTerr;
        }
        public DataSet FetchOnco(string sf_code, string terr, string div, string srchstr)
        {
            DB_EReporting db_ER = new DB_EReporting();
          
            div = div + ",";

            string str = "";
            if (terr != "" && terr != "0") { str = " and MO.Territory_Code='" + terr + "' "; }

            DataSet dsTerr = null;

            if (srchstr.ToString() == "All")
            {
                strQry = " SELECT '' as ONCO_Sln,'---Select---' as ONCO_Name " +
                         " UNION " +
                         " SELECT '0' as ONCO_Sln,'All' as ONCO_Name " +
                         " UNION " +
                     " SELECT cast(ONCO_Sln as varchar)ONCO_Sln,ONCO_Name " +
                     " FROM fn_Sf_Det('" + div + "','" + sf_code + "') fn join Mas_ONCO MO on fn.sf_code=MO.Sf_Code " + str + " AND ONCO_Active_Flag=0 ";
            } else
            {
                strQry = " SELECT 0 as ONCO_Sln,'---Select---' as ONCO_Name " +
                         " UNION " +
                     " SELECT ONCO_Sln,ONCO_Name " +
                     " FROM fn_Sf_Det('" + div + "','" + sf_code + "') fn join Mas_ONCO MO on fn.sf_code=MO.Sf_Code " + str + " AND ONCO_Active_Flag=0 ";

            }
            try
            {
                dsTerr = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsTerr;
        }
        public DataSet FetchPilesClinic(string sf_code, string terr, string div, string srchstr)
        {
            DB_EReporting db_ER = new DB_EReporting();

            div = div + ",";

            string str = "";
            if (terr != "" && terr != "0") { str = " and MP.Territory_Code='" + terr + "' "; }

            DataSet dsTerr = null;

            if (srchstr.ToString() == "All")
            {
                strQry = " SELECT '' as Piles_Clinic_Sln,'---Select---' as Piles_Clinic_Name " +
                         " UNION " +
                         " SELECT '0' as Piles_Clinic_Sln,'All' as Piles_Clinic_Name " +
                         " UNION " +
                     " SELECT cast(Piles_Clinic_Sln as varchar)Piles_Clinic_Sln,Piles_Clinic_Name " +
                     " FROM fn_Sf_Det('" + div + "','" + sf_code + "') fn join Mas_Piles_Clinic MP on fn.sf_code=MP.Sf_Code " + str + " AND Piles_Clinic_Active_Flag=0 ";
            } else
            {
                strQry = " SELECT 0 as Piles_Clinic_Sln,'---Select---' as Piles_Clinic_Name " +
                         " UNION " +
                     " SELECT Piles_Clinic_Sln,Piles_Clinic_Name " +
                     " FROM fn_Sf_Det('" + div + "','" + sf_code + "') fn join Mas_Piles_Clinic MP on fn.sf_code=MP.Sf_Code " + str + " AND Piles_Clinic_Active_Flag=0 ";
            }
            try
            {
                dsTerr = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsTerr;
        }
        public DataSet getLstDetails(string sfcode,string Terr)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsCCU = null;
            string str = "";
            if(Terr!="" && Terr != "0") { str = " and DR.Territory_Code='"+ Terr  + "' "; }

            strQry = "Select ListedDrCode, ListedDr_Name, Doc_Special_Name, Doc_Cat_Name,Hospital_Code,CCU_Sln,ONCO_Sln,Piles_Clinic_Sln from Mas_ListedDr DR join Mas_Doctor_Category DC on DR.Doc_Cat_Code = DC.Doc_Cat_Code and DR.Division_Code = DC.Division_Code join Mas_Doctor_Speciality DS on DR.Doc_Special_Code = DS.Doc_Special_Code and DR.Division_Code = DS.Division_Code left outer join Map_Doctor_Hospital_CCU_ONCO_PilesClinic MP on DR.ListedDrCode=MP.Doctor_Code   where DR.Sf_Code = '" + sfcode + "' "+ str + " and ListedDr_Active_Flag = 0 order by ListedDr_Name";

            try
            {
                dsCCU = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsCCU;
        }
        public DataSet getHospital_CCU_ONCO_Piles_Details(string div, string sf_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsCCU = null;

            strQry = " Select * from Trans_Visit_Details_Desig_Month_Wise " +
                     " WHERE sf_Code_HQ= '" + sf_code + "' ";
            try
            {
                dsCCU = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsCCU;
        }
    }
}
