using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DBase_EReport;
using System.Configuration;

namespace Bus_EReport
{
    public class PilesDetails
    {
        private string strQry = string.Empty;

        public int RecordAdd(string Piles_Clinic_Name, string piles_Address1, string piles_Terr, string piles_Terr_txt, string sf_code)
        {
            int iReturn = -1;

            if (!sRecordExist(Piles_Clinic_Name, sf_code))
            {
                try
                {

                    DB_EReporting db = new DB_EReporting();

                    int Division_Code = -1;
                    int piles_code = -1;

                    Piles_Clinic_Name = Piles_Clinic_Name.Replace("  ", " ");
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

                    //strQry = "SELECT ISNULL(MAX(Piles_Clinic_Sln),0)+1 FROM Mas_Piles_Clinic ";
                    //piles_code = db.Exec_Scalar(strQry);

                    strQry = "insert into Mas_Piles_Clinic (Piles_Clinic_Name,UserName,Sf_Code,Territory_Name, Territory_Code,Address,Piles_Clinic_Active_Flag,Division_Code,CreatedDate) " +
                             " VALUES('" + Piles_Clinic_Name + "','" + username + "','" + sf_code + "',  '" + piles_Terr_txt + "',  '" + piles_Terr + "', '" + piles_Address1 + "', 0, '" + Division_Code + "', getdate())";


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

        public bool RecordExist(string Piles_Clinic_Name)
        {

            bool bRecordExist = false;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "SELECT COUNT(Piles_Clinic_Name) FROM Mas_Piles_Clinic WHERE Piles_Clinic_Name='" + Piles_Clinic_Name + "' ";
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

        public int DeActivate(string Piles_Clinic_Sln)
        {
            int iReturn = -1;

            try
            {

                DB_EReporting db = new DB_EReporting();

                strQry = "UPDATE Mas_Piles_Clinic " +
                            " SET Piles_Clinic_Active_Flag=1 , " +
                            " Piles_Deact_Dt = getdate() " +
                            " WHERE Piles_Clinic_Sln = '" + Piles_Clinic_Sln + "' ";

                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return iReturn;

        }

        public int ReActivate(string Piles_Clinic_Sln)
        {
            int iReturn = -1;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = " UPDATE Mas_Piles_Clinic" +
                         " SET Piles_Clinic_Active_Flag=0, " +
                         " LastUpdt_Date = getdate() " +
                         " where Piles_Clinic_Sln = '" + Piles_Clinic_Sln + "' ";
                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iReturn;
        }
        public int BulkEdit(string str, string piles_code)
        {
            int iReturn = -1;
            try
            {
                DB_EReporting db = new DB_EReporting();
                strQry = "UPDATE Mas_Piles_Clinic SET " + str + "  Where Piles_Clinic_Sln='" + piles_code + "'";
                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iReturn;
        }

        public int BulkEdit_New(string sf_code, string Piles_Code, string Piles_name, string div_code)
        {
            int iReturn = -1;
            try
            {
                DataSet dsname = new DataSet();
                DB_EReporting db = new DB_EReporting();
                strQry = "Select Piles_Clinic_Name from Mas_Piles_Clinic where Sf_Code='" + sf_code + "' and Piles_Clinic_Sln<>'" + Piles_Code + "' and Piles_Clinic_Name='" + Piles_name + "' and Division_Code='" + div_code + "' and Piles_Clinic_Active_Flag=0";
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
        public DataSet getTerritory_piles(string Piles_Clinic_Sln, string sf_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsPiles = null;

            strQry = " SELECT Territory_Code FROM  Mas_Piles_Clinic " +
                     " WHERE Piles_Clinic_Sln='" + Piles_Clinic_Sln + "' AND sf_Code= '" + sf_code + "' ";
            try
            {
                dsPiles = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsPiles;
        }

        public DataSet getpilesDetails(string sfcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsPiles = null;

            strQry = "SELECT d.Piles_Clinic_Sln, d.Piles_Clinic_Name,d.Address,t.Territory_Code, t.territory_Name,convert(char(11),d.CreatedDate ,103)Created_Date FROM " +
                        "Mas_Piles_Clinic d, Mas_Territory_Creation t " +
                        "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code " +
                        "and d.Piles_Clinic_Active_Flag = 0 order by Piles_Clinic_Name";
            try
            {
                dsPiles = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsPiles;
        }
        
        public DataSet getpiles(string sfcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsPiles = null;

            strQry = "SELECT d.Piles_Clinic_Sln, d.Piles_Clinic_Name,d.Address,t.Territory_Code, t.territory_Name,convert(char(11),d.CreatedDate ,103)Created_Date FROM " +
                        "Mas_Piles_Clinic d, Mas_Territory_Creation t " +
                        "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code " +
                        "and d.Piles_Clinic_Active_Flag = 0 order by Piles_Clinic_Name";
            try
            {
                dsPiles = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsPiles;
        }

        public DataTable getpileslist_DataTable(string sfcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataTable dtpiles = null;

            strQry = "SELECT d.Piles_Clinic_Sln, d.Piles_Clinic_Name,d.Address,t.Territory_Code, t.territory_Name,convert(char(11),d.CreatedDate ,103)Created_Date FROM " +
                       "Mas_Piles_Clinic d, Mas_Territory_Creation t " +
                       "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code " +
                       "and d.Piles_Clinic_Active_Flag = 0 order by Piles_Clinic_Name";
            try
            {
                dtpiles = db_ER.Exec_DataTable(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dtpiles;
        }

        //sorting Reactivation

        public DataTable getpileslist_DataTable_ReAct(string sfcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataTable dtpiles = null;

            strQry = "SELECT d.Piles_Clinic_Sln, d.Piles_Clinic_Name,d.Address,t.Territory_Code, t.territory_Name,convert(char(11),d.CreatedDate ,103)Created_Date FROM " +
                        "Mas_Piles_Clinic d, Mas_Territory_Creation t, Mas_Doctor_Speciality s " +
                        "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code " +
                        "and d.Piles_Clinic_Active_Flag = 1 order by Piles_Clinic_Name";
            try
            {
                dtpiles = db_ER.Exec_DataTable(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dtpiles;
        }

        public DataTable getpilesAlpha_DataTable(string sfcode, string sAlpha)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataTable dtpiles = null;
            strQry = "SELECT d.Piles_Clinic_Sln, d.Piles_Clinic_Name,d.Address, t.territory_Name,convert(char(11),d.Created_Date ,103)Created_Date FROM " +
                         "Mas_piles d, Mas_Territory_Creation t, Mas_Doctor_Speciality s " +
                         "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code " +
                         "and d.Piles_Clinic_Active_Flag = 0" +
                     " AND LEFT(Piles_Clinic_Name,1) = '" + sAlpha + "' " +
                     " ORDER BY 2";
            try
            {
                dtpiles = db_ER.Exec_DataTable(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dtpiles;
        }
        public int RecordCount(string sf_code)
        {
            int iReturn = -1;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "SELECT COUNT(Piles_Clinic_Sln) FROM Mas_Piles_Clinic WHERE Sf_Code = '" + sf_code + "' and Piles_Clinic_Active_Flag = 0";
                iReturn = db.Exec_Scalar(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iReturn;
        }
        public DataSet getpiles(string sfcode, string Piles_Clinic_Sln)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsPiles = null;

            strQry = "SELECT d.Piles_Clinic_Sln, d.Piles_Clinic_Name,d.Address, t.territory_Name FROM " +
                        "Mas_Piles_Clinic d, Mas_Territory_Creation t " +
                        "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code  and d.Division_Code  = t.Division_Code " +
                        "and d.Piles_Clinic_Sln = '" + Piles_Clinic_Sln + "' and d.Piles_Clinic_Active_Flag = 0";
            try
            {
                dsPiles = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsPiles;
        }
 
        public DataSet getpiles_Alphabet(string sfcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsPiles = null;
            strQry = "select '1' val,'All' Piles_Clinic_Name " +
                     " union " +
                     " select distinct LEFT(Piles_Clinic_Name,1) val, LEFT(Piles_Clinic_Name,1) Piles_Clinic_Name" +
                     " FROM Mas_Piles_Clinic " +
                     " WHERE Piles_Clinic_Active_Flag=0 " +
                     " AND Sf_Code =  '" + sfcode + "' " +
                     " ORDER BY 1";
            try
            {
                dsPiles = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsPiles;
        }

        public DataSet getpiles_Alphabet(string sfcode, string sAlpha)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsPiles = null;
            strQry = "SELECT d.Piles_Clinic_Sln, d.Piles_Clinic_Name,d.Address, t.territory_Name FROM " +
                         "Mas_Piles_Clinic d, Mas_Territory_Creation t " +
                         "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code  and d.division_code  = t.division_code " +
                         "and d.Piles_Clinic_Active_Flag = 0" +
                     " AND LEFT(Piles_Clinic_Name,1) = '" + sAlpha + "' " +
                     " ORDER BY 2";
            try
            {
                dsPiles = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsPiles;
        }
         
        public int RecordUpdate_piles(string Piles_Clinic_Sln, string Piles_Clinic_Name, string Address, string Territory_Code, string sf_code)
        {
            int iReturn = -1;
            if (!RecordExist(Piles_Clinic_Sln, Piles_Clinic_Name, sf_code))
            {
                try
                {

                    DB_EReporting db = new DB_EReporting();
                    Piles_Clinic_Name = Piles_Clinic_Name.Replace("  ", " ");

                    strQry = "UPDATE Mas_Piles_Clinic " +
                             " SET Piles_Clinic_Name = '" + Piles_Clinic_Name + "', " +
                             " Address = '" + Address + "', " +
                             " Territory_Code = '" + Territory_Code + "'," +
                             " LastUpdt_Date = getdate() " +
                             " WHERE Piles_Clinic_Sln = '" + Piles_Clinic_Sln + "'  and  sf_code = '" + sf_code + "'";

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
        public DataSet getEmptypiles()
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsChemist = null;

            strQry = " SELECT TOP 10 '' Piles_Clinic_Name,'' Address " +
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

        
        public DataSet getpiles_React(string sfcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsPiles = null;

            strQry = "SELECT d.Piles_Clinic_Sln, d.Piles_Clinic_Name,d.Address,t.Territory_Code, t.territory_Name,convert(char(11),d.CreatedDate ,103)Created_Date,convert(char(11),d.Piles_Deact_Dt ,103)Piles_Deact_Dt FROM " +
                         "Mas_Piles_Clinic d, Mas_Territory_Creation t " +
                         "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code " +
                         "and d.Piles_Clinic_Active_Flag = 1  order by Piles_Clinic_Name";
            try
            {
                dsPiles = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsPiles;
        }
 
        public int GetpilesCode()
        {
            int iReturn = -1;

            try
            {

                DB_EReporting db = new DB_EReporting();

                strQry = "SELECT isnull(Max(Piles_Clinic_Sln)+1,'1') Piles_Clinic_Sln from Mas_Piles_Clinic";

                iReturn = db.Exec_Scalar(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return iReturn;

        }

        public DataSet getListedpilesforName(string sfcode, string Name)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsPiles = null;
 
            strQry = "SELECT d.Piles_Clinic_Sln, d.Piles_Clinic_Name,d.Address,t.Territory_Code, t.territory_Name,convert(char(11),d.CreatedDate ,103)Created_Date FROM " +
                        "Mas_Piles_Clinic d, Mas_Territory_Creation t " +
                        "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code " +
                        "and d.Piles_Clinic_Active_Flag = 0 and d.Piles_Clinic_Name like '%" + Name + "%' order by Piles_Clinic_Name";
            try
            {
                dsPiles = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsPiles;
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

            DataTable dsPiles = null;

            strQry = "SELECT d.Piles_Clinic_Sln, d.Piles_Clinic_Name,d.Address,t.Territory_Code, t.territory_Name,convert(char(11),d.CreatedDate ,103)Created_Date FROM " +
                        "Mas_Piles_Clinic d, Mas_Territory_Creation t " +
                        "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code " +
                        "and d.Piles_Clinic_Active_Flag = 0 and d.Territory_Code = '" + terr_code + "' order by Piles_Clinic_Name";
            try
            {
                dsPiles = db_ER.Exec_DataTable(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsPiles;
        }

        public DataSet getListedpilesforTerr(string sfcode, string terr_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsPiles = null;

            strQry = "SELECT d.Piles_Clinic_Sln, d.Piles_Clinic_Name,d.Address,t.Territory_Code, t.territory_Name,convert(char(11),d.CreatedDate ,103)Created_Date FROM " +
                        "Mas_Piles_Clinic d, Mas_Territory_Creation t " +
                        "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code and d.Division_Code=t.Division_Code " +
                        "and d.Piles_Clinic_Active_Flag = 0 and d.Territory_Code = '" + terr_code + "' order by Piles_Clinic_Name";
            try
            {
                dsPiles = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsPiles;
        }
        public DataTable getDTpiles_Name(string sfcode, string Name)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataTable dsPiles = null;

            strQry = "SELECT d.Piles_Clinic_Sln, d.Piles_Clinic_Name,d.Address,t.Territory_Code, t.territory_Name,convert(char(11),d.Created_Date ,103)Created_Date FROM " +
                        "Mas_piles d, Mas_Territory_Creation t" +
                        "WHERE d.Sf_Code =  '" + sfcode + "' and d.Territory_Code  = t.Territory_Code  and d.Division_Code=t.Division_Code " +
                        "and d.Piles_Clinic_Name like '%" + Name + "%'" +
                        "and d.Piles_Clinic_Active_Flag = 0";
            try
            {
                dsPiles = db_ER.Exec_DataTable(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsPiles;
        }
          
        public DataSet getpiles_Count(string sf_code, string div_code)
        {
            DB_EReporting db_ER = new DB_EReporting();
            DataSet dsChemist = null;

            strQry = "SELECT COUNT(Piles_Clinic_Sln) from Mas_Piles_Clinic WHERE Sf_Code = '" + sf_code + "' and Division_Code='" + div_code + "' and Piles_Clinic_Active_Flag= 0 ";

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
        public bool RecordExist(string Piles_Clinic_Sln, string Piles_Clinic_Name, string sf_code)
        {

            bool bRecordExist = false;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "SELECT COUNT(Piles_Clinic_Name) FROM Mas_Piles_Clinic WHERE Piles_Clinic_Name = '" + Piles_Clinic_Name + "' AND Piles_Clinic_Sln!='" + Piles_Clinic_Sln + "' AND Sf_Code ='" + sf_code + "' ";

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

        public bool sRecordExist(string Piles_Clinic_Name, string sf_code)
        {

            bool bRecordExist = false;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "SELECT COUNT(Piles_Clinic_Name) FROM Mas_Piles_Clinic WHERE Piles_Clinic_Name='" + Piles_Clinic_Name + "' AND Sf_Code='" + sf_code + "'";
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
