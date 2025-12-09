using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DBase_EReport;
using System.Configuration;

namespace Bus_EReport
{
    public class OncoDetails
    {
        private string strQry = string.Empty;

        public int RecordAdd(string ONCO_Name, string onco_Address1, string onco_Cat, string onco_Cat_txt, string onco_Terr, string onco_Terr_txt, string sf_code)
        {
            int iReturn = -1;

            if (!sRecordExist(ONCO_Name, sf_code))
            {
                try
                {

                    DB_EReporting db = new DB_EReporting();

                    int Division_Code = -1;
                    int onco_code = -1;

                    ONCO_Name = ONCO_Name.Replace("  ", " ");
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

                    //strQry = "SELECT ISNULL(MAX(ONCO_Sln),0)+1 FROM Mas_OnCO ";
                    //onco_code = db.Exec_Scalar(strQry);

                    strQry = "insert into Mas_OnCO (ONCO_Name,UserName,Sf_Code,Speciality_Name,Speciality_Code,Territory_Name, Territory_Code,Address,ONCO_Active_Flag,Division_Code,CreatedDate) " +
                             " VALUES('" + ONCO_Name + "','" + username + "','" + sf_code + "','" + onco_Cat_txt + "','" + onco_Cat + "',  '" + onco_Terr_txt + "',  '" + onco_Terr + "', '" + onco_Address1 + "', 0, '" + Division_Code + "', getdate())";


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

        public bool RecordExist(string ONCO_Name)
        {

            bool bRecordExist = false;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "SELECT COUNT(ONCO_Name) FROM Mas_OnCO WHERE ONCO_Name='" + ONCO_Name + "' ";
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

        public int DeActivate(string ONCO_Sln)
        {
            int iReturn = -1;

            try
            {

                DB_EReporting db = new DB_EReporting();

                strQry = "UPDATE Mas_OnCO " +
                            " SET ONCO_Active_Flag=1 , " +
                            " ONCO_Deact_Dt = getdate() " +
                            " WHERE ONCO_Sln = '" + ONCO_Sln + "' ";

                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return iReturn;

        }

        public int ReActivate(string ONCO_Sln)
        {
            int iReturn = -1;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = " UPDATE Mas_OnCO" +
                         " SET ONCO_Active_Flag=0, " +
                         " LastUpdt_Date = getdate() " +
                         " where ONCO_Sln = '" + ONCO_Sln + "' ";
                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iReturn;
        }
        public int BulkEdit(string str, string onco_code)
        {
            int iReturn = -1;
            try
            {
                DB_EReporting db = new DB_EReporting();
                strQry = "UPDATE Mas_OnCO SET " + str + "  Where ONCO_Sln='" + onco_code + "'";
                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iReturn;
        }

        public int BulkEdit_New(string sf_code, string ONCO_Code, string ONCO_name, string div_code)
        {
            int iReturn = -1;
            try
            {
                DataSet dsname = new DataSet();
                DB_EReporting db = new DB_EReporting();
                strQry = "Select ONCO_Name from Mas_ONCO where Sf_Code='" + sf_code + "' and ONCO_Sln<>'" + ONCO_Code + "' and ONCO_Name='" + ONCO_name + "' and Division_Code='" + div_code + "' and ONCO_Active_Flag=0";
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

        public DataSet getTerritory_onco(string ONCO_Sln, string sf_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsOnco = null;

            strQry = " SELECT Territory_Code,Speciality_Code FROM  Mas_OnCO " +
                     " WHERE ONCO_Sln='" + ONCO_Sln + "' AND sf_Code= '" + sf_code + "' ";
            try
            {
                dsOnco = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsOnco;
        }

        public DataSet getoncoDetails(string sfcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsOnco = null;

            strQry = "SELECT d.ONCO_Sln, d.ONCO_Name,d.Address,t.Territory_Code, t.territory_Name,s.Doc_Special_Code, s.Doc_Special_Name,convert(char(11),d.CreatedDate ,103)Created_Date FROM " +
                        "Mas_OnCO d, Mas_Territory_Creation t, Mas_Doctor_Speciality s " +
                        "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code and d.Speciality_Code  = s.Doc_Special_Code and d.Division_Code=s.Division_Code " +
                        "and d.ONCO_Active_Flag = 0 order by ONCO_Name";
            try
            {
                dsOnco = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsOnco;
        }
        
        public DataSet getonco(string sfcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsOnco = null;

            strQry = "SELECT d.ONCO_Sln, d.ONCO_Name,d.Address,t.Territory_Code, t.territory_Name,s.Doc_Special_Code, s.Doc_Special_Name,convert(char(11),d.CreatedDate ,103)Created_Date FROM " +
                        "Mas_OnCO d, Mas_Territory_Creation t, Mas_Doctor_Speciality s " +
                        "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code and d.Speciality_Code  = s.Doc_Special_Code and d.Division_Code=s.Division_Code " +
                        "and d.ONCO_Active_Flag = 0 order by ONCO_Name";
            try
            {
                dsOnco = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsOnco;
        }

        public DataTable getoncolist_DataTable(string sfcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataTable dtonco = null;

            strQry = "SELECT d.ONCO_Sln, d.ONCO_Name,d.Address,t.Territory_Code, t.territory_Name,s.Doc_Special_Code, s.Doc_Special_Name,convert(char(11),d.CreatedDate ,103)Created_Date FROM " +
                       "Mas_OnCO d, Mas_Territory_Creation t, Mas_Doctor_Speciality s " +
                       "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code and d.Speciality_Code  = s.Doc_Special_Code and d.Division_Code=s.Division_Code " +
                       "and d.ONCO_Active_Flag = 0 order by ONCO_Name";
            try
            {
                dtonco = db_ER.Exec_DataTable(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dtonco;
        }

        //sorting Reactivation

        public DataTable getoncolist_DataTable_ReAct(string sfcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataTable dtonco = null;

            strQry = "SELECT d.ONCO_Sln, d.ONCO_Name,d.Address,t.Territory_Code, t.territory_Name,s.Doc_Special_Code, s.Doc_Special_Name,convert(char(11),d.CreatedDate ,103)Created_Date FROM " +
                        "Mas_OnCO d, Mas_Territory_Creation t, Mas_Doctor_Speciality s " +
                        "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code and d.Speciality_Code  = s.Doc_Special_Code and d.Division_Code=s.Division_Code " +
                        "and d.ONCO_Active_Flag = 1 order by ONCO_Name";
            try
            {
                dtonco = db_ER.Exec_DataTable(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dtonco;
        }

        public DataTable getoncoAlpha_DataTable(string sfcode, string sAlpha)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataTable dtonco = null;
            strQry = "SELECT d.ONCO_Sln, d.ONCO_Name,d.Address, t.territory_Name,s.Doc_Special_Code, s.Doc_Special_Name,convert(char(11),d.Created_Date ,103)Created_Date FROM " +
                         "Mas_onco d, Mas_Territory_Creation t, Mas_Doctor_Speciality s " +
                         "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code and d.Speciality_Code  = s.Doc_Special_Code and d.Division_Code=s.Division_Code " +
                         "and d.ONCO_Active_Flag = 0" +
                     " AND LEFT(ONCO_Name,1) = '" + sAlpha + "' " +
                     " ORDER BY 2";
            try
            {
                dtonco = db_ER.Exec_DataTable(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dtonco;
        }
        public int RecordCount(string sf_code)
        {
            int iReturn = -1;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "SELECT COUNT(ONCO_Sln) FROM Mas_OnCO WHERE Sf_Code = '" + sf_code + "' and ONCO_Active_Flag = 0";
                iReturn = db.Exec_Scalar(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iReturn;
        }
        public DataSet getonco(string sfcode, string ONCO_Sln)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsOnco = null;

            strQry = "SELECT d.ONCO_Sln, d.ONCO_Name,d.Address,s.Doc_Special_Name, t.territory_Name FROM " +
                        "Mas_OnCO d, Mas_Territory_Creation t , Mas_Doctor_Speciality s " +
                        "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code  and d.Division_Code  = t.Division_Code and d.Speciality_Code  = s.Doc_Special_Code  and d.Division_Code  = s.Division_Code " +
                        "and d.ONCO_Sln = '" + ONCO_Sln + "' and d.ONCO_Active_Flag = 0";
            try
            {
                dsOnco = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsOnco;
        }
 
        public DataSet getonco_Alphabet(string sfcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsOnco = null;
            strQry = "select '1' val,'All' ONCO_Name " +
                     " union " +
                     " select distinct LEFT(ONCO_Name,1) val, LEFT(ONCO_Name,1) ONCO_Name" +
                     " FROM Mas_OnCO " +
                     " WHERE ONCO_Active_Flag=0 " +
                     " AND Sf_Code =  '" + sfcode + "' " +
                     " ORDER BY 1";
            try
            {
                dsOnco = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsOnco;
        }

        public DataSet getonco_Alphabet(string sfcode, string sAlpha)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsOnco = null;
            strQry = "SELECT d.ONCO_Sln, d.ONCO_Name,d.Address, t.territory_Name,s.Doc_Special_Name FROM " +
                         "Mas_OnCO d, Mas_Territory_Creation t, Mas_Doctor_Speciality s " +
                         "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code  and d.division_code  = t.division_code and d.Speciality_Code  = s.Doc_Special_Code  and d.division_code  = s.division_code " +
                         "and d.ONCO_Active_Flag = 0" +
                     " AND LEFT(ONCO_Name,1) = '" + sAlpha + "' " +
                     " ORDER BY 2";
            try
            {
                dsOnco = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsOnco;
        }
         
        public int RecordUpdate_onco(string ONCO_Sln, string ONCO_Name, string Address, string Speciality_Code, string Territory_Code, string sf_code)
        {
            int iReturn = -1;
            if (!RecordExist(ONCO_Sln, ONCO_Name, sf_code))
            {
                try
                {

                    DB_EReporting db = new DB_EReporting();
                    ONCO_Name = ONCO_Name.Replace("  ", " ");

                    strQry = "UPDATE Mas_OnCO " +
                             " SET ONCO_Name = '" + ONCO_Name + "', " +
                             " Address = '" + Address + "', " +
                             " Speciality_Code = '" + Speciality_Code + "'," +
                             " Territory_Code = '" + Territory_Code + "'," +
                             " LastUpdt_Date = getdate() " +
                             " WHERE ONCO_Sln = '" + ONCO_Sln + "'  and  sf_code = '" + sf_code + "'";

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
        public DataSet getEmptyonco()
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsChemist = null;

            strQry = " SELECT TOP 10 '' ONCO_Name,'' Address " +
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

        
        public DataSet getonco_React(string sfcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsOnco = null;

            strQry = "SELECT d.ONCO_Sln, d.ONCO_Name,d.Address,t.Territory_Code, t.territory_Name,s.Doc_Special_Code, s.Doc_Special_Name,convert(char(11),d.CreatedDate ,103)Created_Date,convert(char(11),d.ONCO_Deact_Dt ,103)ONCO_Deact_Dt FROM " +
                         "Mas_OnCO d, Mas_Territory_Creation t, Mas_Doctor_Speciality s " +
                         "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code and d.Speciality_Code  = s.Doc_Special_Code and d.Division_Code=s.Division_Code " +
                         "and d.ONCO_Active_Flag = 1  order by ONCO_Name";
            try
            {
                dsOnco = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsOnco;
        }
 
        public int GetoncoCode()
        {
            int iReturn = -1;

            try
            {

                DB_EReporting db = new DB_EReporting();

                strQry = "SELECT isnull(Max(ONCO_Sln)+1,'1') ONCO_Sln from Mas_OnCO";

                iReturn = db.Exec_Scalar(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return iReturn;

        }

        public DataSet getListedoncoforName(string sfcode, string Name)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsOnco = null;
 
            strQry = "SELECT d.ONCO_Sln, d.ONCO_Name,d.Address,t.Territory_Code, t.territory_Name,s.Doc_Special_Code, s.Doc_Special_Name,convert(char(11),d.CreatedDate ,103)Created_Date FROM " +
                        "Mas_OnCO d, Mas_Territory_Creation t, Mas_Doctor_Speciality s " +
                        "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code and d.Speciality_Code  = s.Doc_Special_Code and d.Division_Code=s.Division_Code " +
                        "and d.ONCO_Active_Flag = 0 and d.ONCO_Name like '%" + Name + "%' order by ONCO_Name";
            try
            {
                dsOnco = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsOnco;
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

            DataTable dsonco = null;

            strQry = "SELECT d.ONCO_Sln, d.ONCO_Name,d.Address,t.Territory_Code, t.territory_Name,s.Doc_Special_Code, s.Doc_Special_Name,convert(char(11),d.CreatedDate ,103)Created_Date FROM " +
                        "Mas_OnCO d, Mas_Territory_Creation t, Mas_Doctor_Speciality s " +
                        "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code and d.Speciality_Code  = s.Doc_Special_Code and d.Division_Code=s.Division_Code " +
                        "and d.ONCO_Active_Flag = 0 and d.Territory_Code = '" + terr_code + "' order by ONCO_Name";
            try
            {
                dsonco = db_ER.Exec_DataTable(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsonco;
        }

        public DataSet getListedoncoforTerr(string sfcode, string terr_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsOnco = null;

            strQry = "SELECT d.ONCO_Sln, d.ONCO_Name,d.Address,t.Territory_Code, t.territory_Name,s.Doc_Special_Code, s.Doc_Special_Name,convert(char(11),d.CreatedDate ,103)Created_Date FROM " +
                        "Mas_OnCO d, Mas_Territory_Creation t, Mas_Doctor_Speciality s " +
                        "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code and d.Speciality_Code  = s.Doc_Special_Code and d.Division_Code=s.Division_Code " +
                        "and d.ONCO_Active_Flag = 0 and d.Territory_Code = '" + terr_code + "' order by ONCO_Name";
            try
            {
                dsOnco = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsOnco;
        }
        public DataTable getDTonco_Name(string sfcode, string Name)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataTable dsOnco = null;

            strQry = "SELECT d.ONCO_Sln, d.ONCO_Name,d.Address,t.Territory_Code, t.territory_Name,s.Doc_Special_Code, s.Doc_Special_Name,convert(char(11),d.Created_Date ,103)Created_Date FROM " +
                        "Mas_onco d, Mas_Territory_Creation t , Mas_Doctor_Speciality s" +
                        "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code  and d.Division_Code=t.Division_Code and d.Speciality_Code  = s.Doc_Special_Code and d.Division_Code=s.Division_Code " +
                        "and d.ONCO_Name like '%" + Name + "%'" +
                        "and d.ONCO_Active_Flag = 0";
            try
            {
                dsOnco = db_ER.Exec_DataTable(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsOnco;
        }
          
        public DataSet getonco_Count(string sf_code, string div_code)
        {
            DB_EReporting db_ER = new DB_EReporting();
            DataSet dsChemist = null;

            strQry = "SELECT COUNT(ONCO_Sln) from Mas_OnCO WHERE Sf_Code = '" + sf_code + "' and Division_Code='" + div_code + "' and ONCO_Active_Flag= 0 ";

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
        public bool RecordExist(string ONCO_Sln, string ONCO_Name, string sf_code)
        {

            bool bRecordExist = false;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "SELECT COUNT(ONCO_Name) FROM Mas_OnCO WHERE ONCO_Name = '" + ONCO_Name + "' AND ONCO_Sln!='" + ONCO_Sln + "' AND Sf_Code ='" + sf_code + "' ";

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

        public bool sRecordExist(string ONCO_Name, string sf_code)
        {

            bool bRecordExist = false;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "SELECT COUNT(ONCO_Name) FROM Mas_OnCO WHERE ONCO_Name='" + ONCO_Name + "' AND Sf_Code='" + sf_code + "'";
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
 
       
    }
}
