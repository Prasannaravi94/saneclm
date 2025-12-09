using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DBase_EReport;
using System.Configuration;
using System.Data.SqlClient;

namespace Bus_EReport
{
    public class SfDetails
    {

        #region "Variable Declarations"
        private string strQry = string.Empty;
        SqlCommand comm;
        SqlCommand sCommand;
        string sError = string.Empty;
        int iErrReturn = -1;
        #endregion


        #region SfDetails
        public DataSet State_Details(string sfdiv)
        {
            DataSet dsstate = null;
            try
            {
                DB_EReporting db = new DB_EReporting();
                string strqry = "";
                strqry = "Select '0' State_Code,'---Select---' StateName union all Select State_Code,StateName From Mas_State where State_Active_Flag=0 order by StateName";
                dsstate = db.Exec_DataSet(strqry);
            } catch(Exception ex)
            { }
            return dsstate;
        }
        public DataSet Sf_Div_Details(string sfcode, string sfdiv)
        {
            DataSet dssfdivdet = null;
            try
            {
                DB_EReporting db = new DB_EReporting();
                string strQry2 = "";
                if (sfdiv == "" || sfdiv == null)
                {
                    string strdiv = "";
                    strQry = "Select ''''+cast(replace(Division_Code,',',''',''')+'' as varchar)+'''' divcde From Mas_HO_ID_Creation where User_Name='" + sfcode + "' union all Select ''''+cast(replace(Division_Code,',',''',''')+'' as varchar)+'''' from Mas_Salesforce where Sf_UserName='" + sfcode + "'";
                    dssfdivdet = db.Exec_DataSet(strQry);
                    if (dssfdivdet.Tables[0].Rows.Count > 0)
                    {
                        strdiv = dssfdivdet.Tables[0].Rows[0][0].ToString();
                    }
                    strQry2 = "Select Division_Code, Division_Name from Mas_Division where cast(Division_Code as varchar) in (" + strdiv + ") order by Division_Code";
                }
                else{
                    strQry2 = "Select Division_Code, Division_Name from Mas_Division where cast(Division_Code as varchar)='"+ sfdiv + "' order by Division_Code";
                }
                dssfdivdet = db.Exec_DataSet(strQry2);
            } catch(Exception ex)
            {
                throw ex;
            }
            return dssfdivdet;
        }

        public DataSet Sf_Reporting_Search(string divcode, string sfcode)
        {
            DataSet dsrc = null;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "Select IsNull((Select Sf_Code from Mas_Salesforce where sf_type=1 and Sf_Code=MS.Sf_Code),'') Sf,                        IsNull((Select top 1 Reporting_To_SF from Mas_Salesforce where sf_type=1 and Reporting_To_SF=MS.Sf_Code),'')AM,IsNull((Select top 1 Reporting_To_SF from Mas_Salesforce where sf_type=2 and Reporting_To_SF=MS.Sf_Code),'')RM,IsNull((Select Reporting_To_SF from Mas_Salesforce where Sf_Code in (Select Reporting_To_SF from Mas_Salesforce where sf_type = 2 and Sf_Code = MS.Sf_Code)),'')ZM,IsNull((Select Reporting_To_SF from Mas_Salesforce where Sf_Code in (Select Reporting_To_SF from Mas_Salesforce where Sf_Code in (Select Reporting_To_SF from Mas_Salesforce where sf_type = 2 and Sf_Code = MS.Sf_Code))),'')DM_Admin,IsNull((Select Reporting_To_SF from Mas_Salesforce where Sf_Code in (Select Reporting_To_SF from Mas_Salesforce where Sf_Code in (Select Reporting_To_SF from Mas_Salesforce where Sf_Code in (Select Reporting_To_SF from Mas_Salesforce where sf_type = 2 and Sf_Code = MS.Sf_Code)))),'')GM_Admin from Mas_Salesforce MS where Sf_Code = '" + sfcode+"'";
                dsrc = db.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsrc;
        }


        public DataSet getSf_Detail(string sf_code, string div_code, string srchtyp)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSfDet = null;

            if (srchtyp == "1")
            {
                strQry = " select a.Sf_Code,a.Sf_Name,a.Sf_Name + ' - ' + a.sf_Designation_Short_Name + ' - ' + a.Sf_HQ Sf_Name_HQ,a.Sf_HQ,a.sf_emp_id,b.Designation_Name,c.Division_Name,a.state_code,convert(varchar(10),a.Sf_Joining_Date,103)SfDoj " +
                     " from Mas_Salesforce a,Mas_SF_Designation b, Mas_Division c where a.Sf_Code= '" + sf_code + "' and c.division_code = '" + div_code + "'" +
                     " and a.Designation_Code=b.Designation_Code ";
            }
            else if (srchtyp == "2")
            {
                strQry = "select '' Sf_Code,'---Select---' Sf_Name,'' Sf_Name_HQ,'' Sf_HQ,'' sf_emp_id,'' Designation_Name,'' Division_Name,'' state_code,'' SfDoj union select a.Sf_Code,a.Sf_Name,a.Sf_HQ+'('+a.Sf_Name + ' - ' + a.sf_Designation_Short_Name+')'Sf_Name_HQ,a.Sf_HQ,a.sf_emp_id,b.Designation_Name,c.Division_Name,a.state_code,convert(varchar(10),a.Sf_Joining_Date,103)SfDoj " +
                     " from Mas_Salesforce a,Mas_SF_Designation b, Mas_Division c where (a.Reporting_To_Sf= '" + sf_code + "' or a.Reporting_To_Sf in (Select Sf_Code from Mas_Salesforce where Reporting_To_Sf='" + sf_code.ToString() + "') or a.Reporting_To_Sf in (Select Sf_Code from Mas_Salesforce where Reporting_To_Sf in (Select Sf_Code from Mas_Salesforce where Reporting_To_Sf='" + sf_code.ToString() + "')) or a.Reporting_To_Sf in (Select Sf_Code from Mas_Salesforce where Reporting_To_Sf in (Select Sf_Code from Mas_Salesforce where Reporting_To_Sf in (Select Sf_Code from Mas_Salesforce where Reporting_To_Sf='" + sf_code.ToString() + "'))) or a.Reporting_To_Sf in (Select Sf_Code from Mas_Salesforce where Reporting_To_Sf in (Select Sf_Code from Mas_Salesforce where Reporting_To_Sf in (Select Sf_Code from Mas_Salesforce where Reporting_To_Sf in (Select Sf_Code from Mas_Salesforce where Reporting_To_Sf='" + sf_code.ToString() + "'))))  or a.Reporting_To_Sf in (Select Sf_Code from Mas_Salesforce where Reporting_To_Sf in (Select Sf_Code from Mas_Salesforce where Reporting_To_Sf in (Select Sf_Code from Mas_Salesforce where Reporting_To_Sf in (Select Sf_Code from Mas_Salesforce where Reporting_To_Sf in (Select Sf_Code from Mas_Salesforce where Reporting_To_Sf='" + sf_code.ToString() + "'))))) ) and c.division_code = '" + div_code + "'" +
                     " and a.Designation_Code=b.Designation_Code and SF_Status=0 AND sf_type = 1 order by Sf_HQ ";
            } else if (srchtyp == "3")
            {
                strQry = " select MS1.state_code,convert(varchar(10), MS1.Sf_Joining_Date, 103)SfDoj,MS2.Sf_Name + ' - ' + MS2.sf_Designation_Short_Name + ' - ' + MS2.Sf_HQ Sfam,MS3.Sf_Name + ' - ' + MS3.sf_Designation_Short_Name + ' - ' + MS3.Sf_HQ Sfrm,MS4.Sf_Name + ' - ' + MS4.sf_Designation_Short_Name + ' - ' + MS4.Sf_HQ Sfzm,MS5.Sf_Name + ' - ' + MS5.sf_Designation_Short_Name + ' - ' + MS5.Sf_HQ Sfdm from Mas_Salesforce MS1 left join Mas_Salesforce MS2  on MS1.Reporting_To_Sf = MS2.Sf_Code left join Mas_Salesforce MS3 on MS2.Reporting_To_Sf = MS3.Sf_Code left join Mas_Salesforce MS4 on MS3.Reporting_To_Sf = MS4.Sf_Code left join Mas_Salesforce MS5 on MS4.Reporting_To_Sf = MS5.Sf_Code where MS1.Sf_Code = '" + sf_code + "'";
            }
            try
            {
                dsSfDet = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsSfDet;
        }


        public DataSet Qualification(string divcode)
        {
            DataSet dsrc = null;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "Select '' Doc_QuaCode ,'---Select---' Doc_QuaName,1 typ union Select cast(Doc_QuaCode as varchar)Doc_QuaCode,Doc_QuaName,2 typ From Mas_Doc_Qualification where Division_Code='" + divcode + "' and Doc_Qua_ActiveFlag=0 order by typ,Doc_QuaName";
                dsrc = db.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsrc;
        }
        public DataSet Category(string divcode)
        {
            DataSet dsrc = null;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "Select '' Doc_Cat_Code,'---Select---' Doc_Cat_Name union Select cast(Doc_Cat_Code as varchar)Doc_Cat_Code,Doc_Cat_Name from Mas_Doctor_Category where Division_Code='" + divcode + "' and Doc_Cat_Active_Flag=0 order by Doc_Cat_Name";
                dsrc = db.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsrc;
        }
        public DataSet Speciality(string divcode)
        {
            DataSet dsrc = null;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "Select '' Doc_Special_Code,'---Select---' Doc_Special_Name union Select cast(Doc_Special_Code as varchar)Doc_Special_Code,Doc_Special_Name from Mas_Doctor_Speciality where Division_Code='" + divcode + "' and Doc_Special_Active_Flag=0 order by Doc_Special_Name";
                dsrc = db.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsrc;
        }
        public DataSet Territory(string divcode, string sfcode)
        {
            DataSet dsrc = null;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "Select '' Territory_Code,'---Select---' Territory_Name union Select cast(Territory_Code as varchar)Territory_Code,Territory_Name from Mas_Territory_Creation where Division_Code='" + divcode + "' and Territory_Active_Flag=0 and Sf_Code='"+ sfcode + "' order by Territory_Name";
                dsrc = db.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsrc;
        }
        public DataSet Class(string divcode)
        {
            DataSet dsrc = null;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "Select '' Doc_ClsCode,'---Select---' Doc_ClsName,'---Select---' Doc_ClsSName union Select cast(Doc_ClsCode as varchar)Doc_ClsCode,Doc_ClsName,Doc_ClsSName from Mas_Doc_Class where Division_Code='" + divcode + "' and Doc_Cls_ActiveFlag=0 order by Doc_ClsName";
                dsrc = db.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsrc;
        }
        public DataSet CCL_ExitDoc(string divcode, string sfcode)
        {
            DataSet dsrc = null;
            try
            {
                DB_EReporting db = new DB_EReporting();

                //strQry = "Select '' Doc_Sln_Ccl_No,'---Select---' ListedDr_Name union Select cast(M.Doc_Sln_Ccl_No as varchar)Doc_Sln_Ccl_No,D.ListedDr_Name from Mas_Proposed_Doctor_Details M join Mas_ListedDr D on M.Listed_Dr_Code=D.ListedDrCode and M.Sf_Code=D.Sf_Code and M.Act_Status=2 and ListedDr_Active_Flag = 0 and D.Division_Code='" + divcode + "'  and D.Sf_Code='" + sfcode + "' order by ListedDr_Name";
                strQry = "Select '' Doc_Sln_Ccl_No,'---Select---' ListedDr_Name union Select cast(M.Doc_Sln_Ccl_No as varchar)Doc_Sln_Ccl_No,D.ListedDr_Name from Mas_Proposed_Doctor_Details M join Mas_ListedDr D on M.Listed_Dr_Code=D.ListedDrCode and M.Sf_Code=D.Sf_Code and M.Act_Status=2 and ListedDr_Active_Flag = 0 and D.Division_Code='" + divcode + "'  and D.Sf_Code='" + sfcode + "' and Doc_Sln_Ccl_No not in (Select distinct Exist_Doc_Sln_Ccl_No from Mas_Proposed_Doctor_Details where Sf_Code='" + sfcode + "' and Division_Code='" + divcode + "' and Act_Status in(0,2) and Exist_Doc_Sln_Ccl_No is not null and IsNull(cast(Exist_Doc_Sln_Ccl_No as varchar),'')<>'')  order by ListedDr_Name";
                dsrc = db.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsrc;
        }
        #endregion
    }

}
