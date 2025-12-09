using DBase_EReport;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Bus_EReport
{
    public class LeaveSetup
    {
        private string strQry = string.Empty;
        private int Sl_No;

        public DataSet FillLeave_Type(string div_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsAdmin = null;
            strQry = "SELECT 0 as Leave_code,'Common' as Leave_SName,'' as Leave_Name " +
                      " UNION " +
                        //"SELECT 0 as Leave_code,'--Select--' as Leave_SName,'' as Leave_Name " +
                        // " UNION " +
                       " SELECT Leave_code,Leave_SName,Leave_Name " +
                       " FROM mas_Leave_Type where Active_Flag = 0 and Division_Code='" + div_code + "' ";



            try
            {
                dsAdmin = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsAdmin;
        }

        public DataSet getLeave_Dynamic(string divcode, string Leave_Code)
        {

            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsAdmin = null;
            strQry = "select * from Mas_Leave_Policy_Dynamic where Division_Code = '" + divcode + "' and Leave_Code='" + Leave_Code + "'";

            try
            {
                dsAdmin = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsAdmin;
        }
        public int Leave_Dynamic_Entry(string div_code, string Leave_Code, string MaxContdays, string MaxdaysMonth, string MinDays, int HolidayInbetween, int StartHoliday, int EndHoliday, int StartSunday, int EndSunday, string LeaveExclude, string LeaveTakenBefore, string Attachment, int LeaveExcludeHWContinuity, int NationalHolidayInbetween)
        {
            int iReturn = -1;

            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "SELECT ISNULL(MAX(Sl_No),0)+1 FROM Mas_Leave_Policy_Dynamic";
                Sl_No = db.Exec_Scalar(strQry);

                strQry = "SELECT count(*) FROM Mas_Leave_Policy_Dynamic where Division_Code='" + div_code + "' and Leave_Code='" + Leave_Code + "'";
                int cnt = db.Exec_Scalar(strQry);
                if (cnt > 0)
                {
                    strQry = " UPDATE Mas_Leave_Policy_Dynamic  SET  Max_Continuous_Days = '" + MaxContdays + "' , " +
                                  " Max_Days_Per_Month = '" + MaxdaysMonth + "' , " +
                                  " No_of_Min_Days = '" + MinDays + "' , " +
                                  " Holiday_Sunday_Inbetween = '" + HolidayInbetween + "' , " +
                                  " Start_On_Holiday = '" + StartHoliday + "' , " +
                                  " End_On_Holiday = '" + EndHoliday + "' , " +
                                  " Start_On_Sunday = '" + StartSunday + "' , " +
                                  " End_On_Sunday = '" + EndSunday + "' , " +
                                  " Leave_Code_Exclude='" + LeaveExclude + "'," +
                                  " Leave_Taken_Before='" + LeaveTakenBefore + "'," +
                                  " Max_Days_Attachment = '" + Attachment + "'," +
                                  " Leave_Exclude_Weekoff_Continuity = '" + LeaveExcludeHWContinuity + "'," +
                                  " National_Holiday_Inbetween ='" + NationalHolidayInbetween + "' " +

                                  " WHERE Division_Code = '" + div_code + "' and Leave_Code='" + Leave_Code + "' ";
                }
                else
                {

                    strQry = "insert into Mas_Leave_Policy_Dynamic(Sl_No,Leave_Code,Division_Code,Created_Date,Max_Continuous_Days,Max_Days_Per_Month,No_of_Min_Days,Holiday_Sunday_Inbetween,Start_On_Holiday,End_On_Holiday,Start_On_Sunday,End_On_Sunday,Leave_Code_Exclude,Leave_Taken_Before,Max_Days_Attachment,Leave_Exclude_Weekoff_Continuity,National_Holiday_Inbetween)" +
                                                           " VALUES('" + Sl_No + "','" + Leave_Code + "' ," +
                                                           " '" + div_code + "',getdate(),'" + MaxContdays + "','" + MaxdaysMonth + "','" + MinDays + "','" + HolidayInbetween + "'," +
                                                           " '" + StartHoliday + "','" + EndHoliday + "','" + StartSunday + "','" + EndSunday + "','" + LeaveExclude + "','" + LeaveTakenBefore + "','" + Attachment + "','" + LeaveExcludeHWContinuity + "','"+ NationalHolidayInbetween + "')";
                }
                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return iReturn;
        }

        public DataSet getLeaveExclude_Dynamic(string sf_code, string Div_Code, string Leave_Code, DateTime leavedate)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsTP = null;
            string leave_date = leavedate.Month.ToString() + "-" + leavedate.Day + "-" + leavedate.Year;
            strQry = "select Leave_id,Leave_SName,Leave_Active_Flag from mas_Leave_Form f " +
                     "inner join mas_Leave_Type on Leave_Type=Leave_code where sf_code = '" + sf_code + "' and " +
                     "Leave_Type='" + Leave_Code + "' and f.Division_Code='" + Div_Code + "' and " +
                     "'" + leave_date + "' between From_Date and To_Date and Leave_Active_Flag != 1";
            try
            {
                dsTP = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsTP;
        }

        public int Insert_Leave_Mgr(string Leave_Type, DateTime From_Date, DateTime To_Date, string Reason, string Address, string No_of_Days, string Inform_by, string Valid_Reason, string sf_code, string Division_Code, string Informed_Ho, string Leave_Type_text, string sf_emp_id, string mgr_code, string mgr_emp_id, string Entry_Mode, string Sf_Name)
        {
            int iReturn = -1;

            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "SELECT isnull(max(Leave_Id)+1,'1') Leave_Id from mas_Leave_Form ";
                int Leave_Id = db.Exec_Scalar(strQry);

                string leave_From_Date = From_Date.Month.ToString() + "-" + From_Date.Day + "-" + From_Date.Year;
                string leave_To_Date = To_Date.Month.ToString() + "-" + To_Date.Day + "-" + To_Date.Year;

                strQry = " INSERT INTO mas_Leave_Form(Leave_Id,Leave_Type, From_Date,To_Date,Reason,Address,No_of_Days,Inform_by,Valid_Reason,Leave_Active_Flag,Created_Date,sf_code,Division_Code,Informed_Ho,Sf_Emp_Id,Mgr_Code,Mgr_Emp_Id,Entry_Mode,Sf_Name) " +
                         " VALUES ('" + Leave_Id + "', '" + Leave_Type + "' , '" + leave_From_Date + "' , '" + leave_To_Date + "', '" + Reason + "' , '" + Address + "', " +
                         " '" + No_of_Days + "','" + Inform_by + "','" + Valid_Reason + "',2, getdate(),'" + sf_code + "','" + Division_Code + "','" + Informed_Ho + "','" + sf_emp_id + "','" + mgr_code + "','" + mgr_emp_id + "','" + Entry_Mode + "','" + Sf_Name + "' ) ";

                iReturn = db.ExecQry(strQry);

                if (iReturn > 0)
                {
                    strQry = "SELECT MAX(Leave_Id) FROM mas_Leave_Form";
                    iReturn = db.Exec_Scalar(strQry);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return iReturn;
        }

        public DataSet get_Leave_days(string sf_code, string division_code, int Trans_year, string Leave_Code)
        {

            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsAdmin = null;

            strQry = "select No_Of_Days,Leave_Balance_Days from Trans_Leave_Entitle_Details a inner join Trans_Leave_Entitle_Head b on a.Division_Code=b.Division_Code and a.Sl_No=b.Sl_No where sf_code='" + sf_code + "' and a.Division_Code='" + division_code + "'  and Leave_code='" + Leave_Code + "' and b.active_flag=0 and b.Trans_year='" + Trans_year + "' ";

            try
            {
                dsAdmin = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsAdmin;




        }
        public string RecordHeadAdd_Leave_Entitle(string sf_code, string division_code, string transYear, string sf_emp_id)
        {
            int iReturn = -1;
            string strSfCode = string.Empty;
            DB_EReporting db = new DB_EReporting();

            try
            {
                

                strQry = " INSERT INTO [Trans_Leave_Entitle_Head]([sf_code] ,[Division_Code]  ,[Trans_Year] ,[Created_Date],sf_emp_id,active_flag) " +
                       " VALUES ( '" + sf_code + "' , '" + division_code + "', '" + transYear + "', getdate(),'" + sf_emp_id + "',0) ";

                iReturn = db.ExecQry(strQry);
             
            }
            catch (Exception ex)
            {
                throw ex;
            }

            if (iReturn > 0)
            {
                strQry = "SELECT MAX(Sl_No) FROM Trans_Leave_Entitle_Head";
                iReturn = db.Exec_Scalar(strQry);
            }
            return iReturn.ToString();
            
        }

        public int RecordDetails_Leave_Entitle_Update_New(int TransSlNo, string sf_code, string leavetype, string noofdays, string divition_code, string type, double bal_days, string Leavecode)
        {
            int iReturn = -1;
            string strSfCode = string.Empty;
            DB_EReporting db = new DB_EReporting();

            double balance_days;

            balance_days = Convert.ToDouble(noofdays) - bal_days;

            try
            {
                //int Division_Code = -1;

                //strQry = "select division_code from Mas_Salesforce_AM where Sf_Code = '" + sf_code + "' ";
                //Division_Code = db.Exec_Scalar(strQry);

                if (type == "1")
                {


                    strQry = " Update Trans_Leave_Entitle_Details set No_Of_Days='" + noofdays + "' " +
                             " where Division_Code='" + divition_code + "' and Leave_Type_Code='" + leavetype + "' and Sl_No='" + TransSlNo + "' ";

                    iReturn = db.ExecQry(strQry);
                }

                else if (type == "2")
                {

                    strQry = "select count(Leave_Type_Code) from Trans_Leave_Entitle_Details where Leave_code='" + Leavecode + "' and Sl_No='" + TransSlNo + "' ";
                    iReturn = db.Exec_Scalar(strQry);

                    if (iReturn > 0)
                    {

                        strQry = " Update Trans_Leave_Entitle_Details set No_Of_Days='" + noofdays + "',Leave_Balance_Days='" + balance_days + "' " +
                                 " where Division_Code='" + divition_code + "' and Leave_code='" + Leavecode + "' and Sl_No='" + TransSlNo + "' ";

                        iReturn = db.ExecQry(strQry);

                    }

                    else
                    {
                        strQry = " INSERT INTO [Trans_Leave_Entitle_Details]([Sl_No],[Leave_Type_Code],[No_Of_Days],[Division_Code],[Leave_Balance_Days],[Leave_code]) " +
                         " VALUES ( '" + TransSlNo + "' , '" + leavetype + "', '" + noofdays + "', '" + divition_code + "','" + noofdays + "','" + Leavecode + "')";

                        iReturn = db.ExecQry(strQry);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return iReturn;

        }

        public string RecordDetailsAdd_Leave_Entitle_New(string TransSlNo, string sf_code, string leavetype, string noofdays, string divition_code, string Leavecode)
        {
            int iReturn = -1;
            string strSfCode = string.Empty;
            DB_EReporting db = new DB_EReporting();

            try
            {
                //int Division_Code = -1;

                //strQry = "select division_code from Mas_Salesforce_AM where Sf_Code = '" + sf_code + "' ";
                //Division_Code = db.Exec_Scalar(strQry);

                strQry = " INSERT INTO [Trans_Leave_Entitle_Details]([Sl_No],[Leave_Type_Code],[No_Of_Days],[Division_Code],[Leave_Balance_Days],[Leave_code]) " +
                          " VALUES ( '" + TransSlNo + "' , '" + leavetype + "', '" + noofdays + "', '" + divition_code + "','" + noofdays + "','" + Leavecode + "') ";

                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            if (iReturn > 0)
            {
                return iReturn.ToString();
            }
            else
            {
                return "0";
            }
        }

        public DataSet getLeave(string sf_code, string Leave_Id)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsAdmin = null;

            strQry = " select a.Leave_Id,a.Leave_Type, convert(varchar(12), a.From_Date,103) From_Date, convert(varchar(12),a.To_Date,103) To_Date,a.Reason,a.Address,a.No_of_Days,a.Inform_by,a.Valid_Reason,a.Informed_Ho,File_Attachment " +
                     //  " b.Designation_Name,c.sf_name+' - '+b.Designation_Short_Name+' - '+ sf_HQ sf_name,c.sf_emp_id " +
                     " from  mas_Leave_Form a " +
                     " where a.sf_code = '" + sf_code + "' and a.Leave_Id = '" + Leave_Id + "' ";
            try
            {
                dsAdmin = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsAdmin;
        }

        public DataSet Get_Leave_Status(string div_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsProCat = null;



            strQry = " select LE_MR, LE_MGR, Leave_entitlement_need from Setup_Others a inner join " +
                      " access_master b on a.division_code = b.division_code " +
                     " where LE_MR='Y' and LE_MGR='Y' and Leave_entitlement_need = 0 and a.Division_Code='" + div_code + "' ";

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

        public DataSet Get_Leave_Bal(string div_code, string sf_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsAdmin = null;

            //strQry = " select Leave_Type_Code,No_Of_Days,Leave_Balance_Days,sf_code from Trans_Leave_Entitle_Head h," +
            //         " Trans_Leave_Entitle_Details d ,mas_Leave_Type t where sf_code='" + sf_code + "' and h.Division_code='" + div_code + "' and h.Sl_no =d.Sl_NO and Trans_Year=YEAR(GETDATE()) and h.active_flag=0 and d.Leave_code=t.Leave_code and t.Active_Flag=0";

            strQry = " select Leave_Type_Code,No_Of_Days,Leave_Balance_Days,sf_code from Trans_Leave_Entitle_Head h," +
                " Trans_Leave_Entitle_Details d ,mas_Leave_Type t where sf_code='" + sf_code + "' and h.Division_code='" + div_code + "' and h.Sl_no =d.Sl_NO and Trans_Year=YEAR(GETDATE()) " +
                " and h.active_flag=0 and d.Leave_code=t.Leave_code and t.Active_Flag=0 and sf_emp_id=(select sf_emp_id from Mas_Salesforce where sf_Code='" + sf_code + "')";


            try
            {
                dsAdmin = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsAdmin;
        }

        public DataSet Leave_App_Pending_Days_New(string div_code, string sf_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsAdmin = null;
            strQry = " select sum(No_Of_Days) as No_Of_Days,Leave_SName from mas_leave_form l, mas_leave_type t where Leave_Active_Flag=2 and sf_code='" + sf_code + "' and l.Division_Code='" + div_code + "'  " +
                     " and l.Leave_Type=t.Leave_code and year(from_date)=YEAR(GETDATE()) group by Leave_SName ";



            try
            {
                dsAdmin = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsAdmin;
        }

        public DataSet getleave_dates_convertleave(string div_code, string month, string Year, string sf_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsTP = null;
            //strQry = " select '0' sf_code,'--Select--' as sf_name " +
            //         " union " +
            //         " select distinct a.sf_code,(b.sf_name +' - ' + sf_Designation_Short_Name + ' - ' + Sf_HQ) as sf_name " +
            //         " from DCRMain_Trans a,mas_salesforce b where fieldwork_indicator='L' " +
            //         " and a.division_code='" + div_code + "' and month(a.activity_date)='" + month + "' " +
            //         " and year(a.activity_date)='" + Year + "' and a.sf_code=b.sf_code ";


            strQry = " select  a.Leave_id,a.sf_code,b.sf_emp_id, b.sf_name ,b.sf_Designation_Short_Name , b.Sf_HQ,a.No_of_Days,convert(varchar,a.Created_date,103) Created_date,'' status, " +
                   " (select sf_name from mas_salesforce c where sf_code=b.Reporting_To_SF) Approved_By, convert(varchar,From_Date,103) From_Date,convert(varchar,To_Date,103) To_Date , " +
                   " (select Leave_SName from mas_Leave_Type where division_code=a.division_code and leave_code=a.Leave_type) Leave_type,Leave_type as Leave_type_code,Leave_Active_Flag " +
                   " from " +
                   "  mas_leave_form a,mas_salesforce b where " +
                   "  month(a.from_date)='" + month + "' and " +
                   " year(a.from_date)='" + Year + "' and a.sf_code=b.sf_code and a.sf_code='" + sf_code + "' " +
                   " and a.division_code='" + div_code + "' and a.Leave_Active_Flag !=1 and " +
                   " b.sf_TP_Active_Flag=0 and b.sf_status !=2 order by 2 ";


            try
            {
                dsTP = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsTP;
        }
        public DataSet Fillleavetype(string divcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSubDiv = null;
            strQry = "EXEC Fillleavetype '" + divcode + "'";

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
        public int Leave_convert(string sf_code, DateTime From_date, DateTime To_date, int Leave_id, string div_code, string Leave_type_name, string Leave_type_code, string No_Of_Days, string convert_leave_code, string convert_leave_name, string Leave_active_flag)
        {
            int iReturn = -1;
            DataSet dsDelay;

            string fromdate2 = From_date.Month.ToString() + '-' + From_date.Day.ToString() + '-' + From_date.Year.ToString();
            string Todate2 = To_date.Month.ToString() + '-' + To_date.Day.ToString() + '-' + To_date.Year.ToString();

            try
            {

                DB_EReporting db = new DB_EReporting();

                strQry = "EXEC Leave_convert '" + sf_code + "','" + fromdate2 + "','" + Todate2 + "','" + Leave_id + "', '" + div_code + "','" + Leave_type_name + "','" + Leave_type_code + "', '" + No_Of_Days + "' ,'" + convert_leave_code + "','" + convert_leave_name + "','" + Leave_active_flag + "'";

                iReturn = db.ExecQry(strQry);


            }
            catch (Exception ex)
            {
                throw ex;
            }

            return iReturn;

        }
        public DataSet getleave_fieldName(string div_code, string month, string Year)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsTP = null;
            //strQry = " select '0' sf_code,'--Select--' as sf_name " +
            //         " union " +
            //         " select distinct a.sf_code,(b.sf_name +' - ' + sf_Designation_Short_Name + ' - ' + Sf_HQ) as sf_name " +
            //         " from DCRMain_Trans a,mas_salesforce b where fieldwork_indicator='L' " +
            //         " and a.division_code='"+div_code+"' and month(a.activity_date)='"+month+"' " +
            //         " and year(a.activity_date)='"+Year+"' and a.sf_code=b.sf_code ";

            strQry = " select '0' sf_code,'--Select--' as sf_name " +
                     " union " +
                    " select distinct a.sf_code,(b.sf_name +' - ' + sf_Designation_Short_Name + ' - ' + Sf_HQ) as sf_name from " +
                    " mas_leave_form a,mas_salesforce b where " +
                    " month(a.from_date)='" + month + "'  and " +
                    " year(a.from_date)='" + Year + "' and a.sf_code=b.sf_code " +
                    " and a.division_code='" + div_code + "' and a.Leave_Active_Flag=0 and b.sf_TP_Active_Flag=0 and b.sf_status !=2  ";
            try
            {
                dsTP = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsTP;
        }
        public DataSet Get_TP_Edit_Year(string div_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsAdmin = null;

            strQry = "select max([Year]-1) as Year from Mas_Division where Division_Code='" + div_code + "'";
            try
            {
                dsAdmin = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsAdmin;
        }
        public DataSet getDCR_Leave_Type(string div_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsDocCat = null;

            strQry = " select Leave_code,Leave_SName from mas_Leave_Type where Division_Code='" + div_code + "' and Active_Flag =0 ";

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
        public DataSet SalesForceListMgrGet_MgrOnly(string divcode, string sf_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;
            strQry = "EXEC sp_GetMgrTeam_MgrOnly '" + divcode + "', '" + sf_code + "' ";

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
        public DataSet UserList_Hierarchy(string divcode, string sf_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;
            strQry = "EXEC sp_UserList_Hierarchy '" + divcode + "', '" + sf_code + "' ";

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
        public DataSet sp_UserList_leave_Entitlement_New(string divcode, string sf_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;
            strQry = "EXEC FieldSummary_AllFieldforce_NoVacant '" + divcode + "', '" + sf_code + "' ";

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
        public DataSet getSfname_Desig(string Sf_Code, string div_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsProCat = null;

            strQry = " select a.sf_name,a.Sf_HQ,a.sf_emp_id,b.Designation_Name,c.Division_Name,a.state_code " +
                     " from Mas_Salesforce a,Mas_SF_Designation b, Mas_Division c where a.Sf_Code= '" + Sf_Code + "' and c.division_code = '" + div_code + "'" +
                     " and a.Designation_Code=b.Designation_Code ";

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
        public DataSet getHolidays_Mr_Leave_From(string state_code, string divcode, string year, string fromdate)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsHoliday = null;



            strQry = "SELECT a.sl_no,a.Academic_Year, a.state_code,  Holiday_Date, a.Holiday_Name_Sl_No, a.Holiday_Name, a.Created_Date, a.Division_Code, b.StateName as State_Name" +
                   " FROM mas_state b join Mas_Statewise_Holiday_Fixation a " +
                   " on a.state_code like '" + state_code + ',' + "%'  or " +
                   " a.state_code like '%" + ',' + state_code + "' or" +
                   " a.state_code like '%" + ',' + state_code + ',' + "%' or a.state_code like '" + state_code + "'" +
                   " WHERE convert(varchar,b.state_code)='" + state_code + "' and a.Academic_Year = '" + year + "'" +
                   " and a.Division_Code = '" + divcode + "' and Holiday_Date='" + fromdate + "'  " +
                   " ORDER BY month(Holiday_Date) ,day(Holiday_Date)";
            try
            {
                dsHoliday = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsHoliday;
        }
        public DataSet getHolidays_Mr_Leave(string state_code, string divcode, string year)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsHoliday = null;



            strQry = "SELECT a.sl_no,a.Academic_Year, a.state_code,  Holiday_Date, a.Holiday_Name_Sl_No, a.Holiday_Name, a.Created_Date, a.Division_Code, b.StateName as State_Name" +
                   " FROM mas_state b join Mas_Statewise_Holiday_Fixation a " +
                   " on a.state_code like '" + state_code + ',' + "%'  or " +
                   " a.state_code like '%" + ',' + state_code + "' or" +
                   " a.state_code like '%" + ',' + state_code + ',' + "%' or a.state_code like '" + state_code + "'" +
                   " WHERE convert(varchar,b.state_code)='" + state_code + "' and a.Academic_Year = '" + year + "'" +
                   " and a.Division_Code = '" + divcode + "' " +
                   " ORDER BY month(Holiday_Date) ,day(Holiday_Date)";
            try
            {
                dsHoliday = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsHoliday;
        }

        public DataSet getHolidays_Mr_Leave_New(string state_code, string divcode, string year)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsHoliday = null;



            strQry = "SELECT a.sl_no,a.Academic_Year, a.state_code,  Holiday_Date, a.Holiday_Name_Sl_No, a.Holiday_Name, a.Created_Date, a.Division_Code, b.StateName as State_Name,c.Fixed_date" +
                   " FROM mas_state b join Mas_Statewise_Holiday_Fixation a " +
                   " on a.state_code like '" + state_code + ',' + "%'  or " +
                   " a.state_code like '%" + ',' + state_code + "' or" +
                   " a.state_code like '%" + ',' + state_code + ',' + "%' or a.state_code like '" + state_code + "'" +
                   " left join Holidaylist c on a.Holiday_Name_Sl_No=c.Holiday_Id " +
                   " WHERE convert(varchar,b.state_code)='" + state_code + "' and a.Academic_Year = '" + year + "'" +
                   " and a.Division_Code = '" + divcode + "' " +
                   " and c.Holiday_Active_Flag=0 and c.Fixed_date is null" +
                   " ORDER BY month(Holiday_Date) ,day(Holiday_Date)";
            try
            {
                dsHoliday = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsHoliday;
        }

        public DataSet getNationalHolidays_Mr_Leave_New(string state_code, string divcode, string year)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsHoliday = null;



            strQry = "SELECT a.sl_no,a.Academic_Year, a.state_code,  Holiday_Date, a.Holiday_Name_Sl_No, a.Holiday_Name, a.Created_Date, a.Division_Code, b.StateName as State_Name,c.Fixed_date" +
                   " FROM mas_state b join Mas_Statewise_Holiday_Fixation a " +
                   " on a.state_code like '" + state_code + ',' + "%'  or " +
                   " a.state_code like '%" + ',' + state_code + "' or" +
                   " a.state_code like '%" + ',' + state_code + ',' + "%' or a.state_code like '" + state_code + "'" +
                   " left join Holidaylist c on a.Holiday_Name_Sl_No=c.Holiday_Id " +
                   " WHERE convert(varchar,b.state_code)='" + state_code + "' and a.Academic_Year = '" + year + "'" +
                   " and a.Division_Code = '" + divcode + "' " +
                   " and c.Holiday_Active_Flag=0 and c.Fixed_date is not null" +
                   " ORDER BY month(Holiday_Date) ,day(Holiday_Date)";
            try
            {
                dsHoliday = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsHoliday;
        }
        public DataSet getHolidays_Mr_Leave_BasedOnDate(string state_code, string divcode, string Date)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsHoliday = null;



            //strQry = "SELECT a.sl_no,a.Academic_Year, a.state_code,  Holiday_Date, a.Holiday_Name_Sl_No, a.Holiday_Name, a.Created_Date, a.Division_Code, b.StateName as State_Name" +
            //       " FROM mas_state b join Mas_Statewise_Holiday_Fixation a " +
            //       " on a.state_code like '" + state_code + ',' + "%'  or " +
            //       " a.state_code like '%" + ',' + state_code + "' or" +
            //       " a.state_code like '%" + ',' + state_code + ',' + "%' or a.state_code like '" + state_code + "'" +
            //       " WHERE convert(varchar,b.state_code)='" + state_code + "' and a.Holiday_Date = '" + Date + "'" +
            //       " and a.Division_Code = '" + divcode + "' " +
            //       " ORDER BY month(Holiday_Date) ,day(Holiday_Date)";
            strQry = "SELECT a.sl_no,a.Academic_Year, a.state_code,  Holiday_Date, a.Holiday_Name_Sl_No, a.Holiday_Name, a.Created_Date, a.Division_Code, b.StateName as State_Name" +
                 " FROM mas_state b join Mas_Statewise_Holiday_Fixation a " +
                 " on a.state_code like '" + state_code + ',' + "%'  or " +
                 " a.state_code like '%" + ',' + state_code + "' or" +
                 " a.state_code like '%" + ',' + state_code + ',' + "%' or a.state_code like '" + state_code + "'" +
                 " left join Holidaylist c on a.Holiday_Name_Sl_No = c.Holiday_Id " +
                 " WHERE convert(varchar,b.state_code)='" + state_code + "' and a.Holiday_Date = '" + Date + "'" +
                 " and a.Division_Code = '" + divcode + "' " +
                 " and c.Holiday_Active_Flag=0 and c.Fixed_date is null" +
                 " ORDER BY month(Holiday_Date) ,day(Holiday_Date)";
            try
            {
                dsHoliday = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsHoliday;
        }

        public DataSet getNationalHolidays_Mr_Leave_BasedOnDate(string state_code, string divcode, string Date)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsHoliday = null;


            strQry = "SELECT a.sl_no,a.Academic_Year, a.state_code,  Holiday_Date, a.Holiday_Name_Sl_No, a.Holiday_Name, a.Created_Date, a.Division_Code, b.StateName as State_Name" +
                   " FROM mas_state b join Mas_Statewise_Holiday_Fixation a " +
                   " on a.state_code like '" + state_code + ',' + "%'  or " +
                   " a.state_code like '%" + ',' + state_code + "' or" +
                   " a.state_code like '%" + ',' + state_code + ',' + "%' or a.state_code like '" + state_code + "'" +
                   " left join Holidaylist c on a.Holiday_Name_Sl_No = c.Holiday_Id " +
                   " WHERE convert(varchar,b.state_code)='" + state_code + "' and a.Holiday_Date = '" + Date + "'" +
                   " and a.Division_Code = '" + divcode + "' " +
                   " and c.Holiday_Active_Flag=0 and c.Fixed_date is not null" +
                   " ORDER BY month(Holiday_Date) ,day(Holiday_Date)";
            try
            {
                dsHoliday = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsHoliday;
        }
        public int Leave_SerialNo_Generate(string div_code, string Serial_No, string Leave_Code)
        {
            int iReturn = -1;

            try
            {
                DB_EReporting db = new DB_EReporting();


                strQry = "insert into Mas_Leave_Type_SerialNo(Leave_Code,Leave_Sl_No,Division_Code,Created_Date)" +
                                                           " VALUES('" + Leave_Code + "','" + Serial_No + "' ," +
                                                           " '" + div_code + "',getdate())";


                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return iReturn;
        }


        public int Delete_Record(string div_code)
        {
            int iReturn = -1;

            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "delete from Mas_Leave_Type_SerialNo where Division_Code='" + div_code + "'";
                iReturn = db.Exec_Scalar(strQry);

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return iReturn;
        }


        public DataSet FillLeave_WithSerialNo(string div_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsAdmin = null;
            strQry = " SELECT a.Leave_code,Leave_SName,Leave_Name ,Leave_Sl_No FROM mas_Leave_Type a " +
                     " left join Mas_Leave_Type_SerialNo b on a.Leave_code = b.Leave_Code and a.Division_Code = b.Division_Code " +
                     " where Active_Flag = 0 and a.Division_Code = '" + div_code + "'";

            try
            {
                dsAdmin = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsAdmin;
        }

        public int Leave_Dynamic_Entry_For_Common(string div_code, string Leave_Code, string Leave_Deduction, string Calender_Year)
        {
            int iReturn = -1;

            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "SELECT ISNULL(MAX(Sl_No),0)+1 FROM Mas_Leave_Policy_Dynamic";
                Sl_No = db.Exec_Scalar(strQry);

                strQry = "SELECT count(*) FROM Mas_Leave_Policy_Dynamic where Division_Code='" + div_code + "' and Leave_Code='" + Leave_Code + "'";
                int cnt = db.Exec_Scalar(strQry);
                if (cnt > 0)
                {
                    strQry = " UPDATE Mas_Leave_Policy_Dynamic  SET  Leave_Sequencial_Deduction = '" + Leave_Deduction + "' , " +
                                  " Calender_Year = '" + Calender_Year + "' " +
                                  " WHERE Division_Code = '" + div_code + "' and Leave_Code='" + Leave_Code + "' ";
                }
                else
                {

                    strQry = "insert into Mas_Leave_Policy_Dynamic(Sl_No,Leave_Code,Division_Code,Created_Date,Leave_Sequencial_Deduction,Calender_Year)" +
                                                           " VALUES('" + Sl_No + "','" + Leave_Code + "' ," +
                                                           " '" + div_code + "',getdate(),'" + Leave_Deduction + "','" + Calender_Year + "')";

                }
                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return iReturn;
        }

        public DataSet Get_Leave_Bal_With_Sequence(string div_code, string sf_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsAdmin = null;
            strQry = "select a.Leave_code,a.Leave_Type_Code,a.No_Of_Days,a.Leave_Balance_Days as Balance_Days,a.sf_code,a.Leave_Sl_No,isnull(b.Pending_Days, 0) Pending_Days," +
                      "(a.Leave_Balance_Days - isnull(b.Pending_Days, 0))Leave_Balance_Days from " +
                      " (select t.Leave_code, Leave_Type_Code, No_Of_Days, Leave_Balance_Days, sf_code, s.Leave_Sl_No from Trans_Leave_Entitle_Head h," +
                      " Trans_Leave_Entitle_Details d, mas_Leave_Type t, Mas_Leave_Type_SerialNo s where sf_code = '" + sf_code + "' and h.Division_code = '" + div_code + "' " +
                      " and h.Sl_no = d.Sl_NO and Trans_Year = YEAR(GETDATE()) and h.active_flag = 0 and d.Leave_code = t.Leave_code and t.Active_Flag = 0 " +
                      " and t.Leave_code = s.Leave_Code and t.Division_Code = s.Division_Code )a left join " +
                      " (select Leave_code, Leave_SName, sum(No_Of_Days) as Pending_Days from mas_leave_form l, mas_leave_type t where Leave_Active_Flag = 2 and sf_code = '" + sf_code + "' and l.Division_Code = '" + div_code + "' " +
                      " and l.Leave_Type = t.Leave_code and year(from_date) = YEAR(GETDATE()) group by Leave_SName, Leave_code)b " +
                      " on a.Leave_code = b.Leave_code order by Leave_Sl_No Asc ";



            try
            {
                dsAdmin = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsAdmin;
        }

        public DataSet Get_Leave_Bal_New(string div_code, string sf_code, string Year)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsAdmin = null;

            strQry = " select Leave_Type_Code,No_Of_Days,Leave_Balance_Days,sf_code from Trans_Leave_Entitle_Head h," +
             " Trans_Leave_Entitle_Details d ,mas_Leave_Type t where sf_code='" + sf_code + "' and h.Division_code='" + div_code + "' and h.Sl_no =d.Sl_NO and Trans_Year='" + Year + "' " +
             " and h.active_flag=0 and d.Leave_code=t.Leave_code and t.Active_Flag=0 and sf_emp_id=(select sf_emp_id from Mas_Salesforce where sf_Code='" + sf_code + "')";


            try
            {
                dsAdmin = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsAdmin;
        }
        public DataSet Leave_App_Pending_Days_New_Modify(string div_code, string sf_code, string Year)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsAdmin = null;
            strQry = " select sum(No_Of_Days) as No_Of_Days,Leave_SName from mas_leave_form l, mas_leave_type t where Leave_Active_Flag=2 and sf_code='" + sf_code + "' and l.Division_Code='" + div_code + "'  " +
                     " and l.Leave_Type=t.Leave_code and year(from_date)='" + Year + "' group by Leave_SName ";



            try
            {
                dsAdmin = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsAdmin;
        }
    }
}

