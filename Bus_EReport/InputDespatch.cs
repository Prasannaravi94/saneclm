using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DBase_EReport;
using System.Data;

namespace Bus_EReport
{
    public class InputDespatch
    {
        private string strQry = string.Empty;


        public string RecordHeadAdd(string sf_code, string divition_code, string transMonth, string transYear)
        {
            int iReturn = -1;
            string strSfCode = string.Empty;
            DB_EReporting db = new DB_EReporting();

            string trans_month_year = string.Empty;

            trans_month_year = "15" + "-" + transMonth + "-" + transYear;
            DateTime trans_month_year2 = Convert.ToDateTime(trans_month_year.ToString());

            trans_month_year = trans_month_year2.Month + "-" + trans_month_year2.Day + "-" + trans_month_year2.Year;
            
            try
            {
                int Division_Code = -1;

                strQry = "select division_code from Mas_Salesforce_AM where Sf_Code = '" + sf_code + "' ";
                Division_Code = db.Exec_Scalar(strQry);
                //strQry = "SELECT ISNULL(MAX(sf_Sl_No),0)+1 FROM mas_salesforce WHERE Sf_Code !='admin'";
                //sf_sl_no = db.Exec_Scalar(strQry);

                int transSlNo = this.RecordExistInputDespatchHead(sf_code, Convert.ToString(Division_Code), transMonth, transYear);
                if (transSlNo > 0)
                {
                    this.RecordDelete_InputDespatchDetails(Convert.ToString(transSlNo));
                    this.RecordDelete_InputDespatchHead(Convert.ToString(transSlNo));
                }

                strQry = " INSERT INTO [Trans_Input_Despatch_Head]([Sf_Code] ,[Division_Code] ,[Trans_Month] ,[Trans_Year] ,[Created_Date],Trans_month_year) " +
                       " VALUES ( '" + sf_code + "' , '" + Division_Code + "', '" + transMonth + "', '" + transYear + "', getdate(),'" + trans_month_year + "') ";

                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            
            if (iReturn > 0)
            {
                strQry = "SELECT MAX(Trans_sl_No) FROM Trans_Input_Despatch_Head";
                iReturn = db.Exec_Scalar(strQry);
            }
            return iReturn.ToString();
            //}
            //else
            //{
            //    return "Dup";
            //}

        }

        public string RecordDetailsAdd(string TransSlNo, string sf_code, string divition_code, string productCode, int Quantity)
        {
            int iReturn = -1;
            string strSfCode = string.Empty;
            DB_EReporting db = new DB_EReporting();
            
            try
            {
                int Division_Code = -1;

                strQry = "select division_code from Mas_Salesforce_AM where Sf_Code = '" + sf_code + "' ";
                Division_Code = db.Exec_Scalar(strQry);

                strQry = " INSERT INTO [Trans_Input_Despatch_Details]([Trans_sl_No],[Division_Code],[Gift_Code],[Despatch_Qty]) " +
                       " VALUES ( '" + TransSlNo + "' , '" + Division_Code + "', '" + productCode + "', '" + Quantity + "') ";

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

        public int RecordDelete_InputDespatchHead(string TransSlNo)
        {
            int iReturn = -1;
            try
            {

                DB_EReporting db = new DB_EReporting();

                strQry = "DELETE FROM Trans_Input_Despatch_Head WHERE Trans_sl_No = '" + TransSlNo + "' ";

                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iReturn;

        }

        public int RecordDelete_InputDespatchDetails(string TransSlNo)
        {
            int iReturn = -1;
            try
            {

                DB_EReporting db = new DB_EReporting();

                strQry = "DELETE FROM Trans_Input_Despatch_Details WHERE Trans_sl_No = '" + TransSlNo + "' ";

                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iReturn;

        }

        public int RecordUpdate_InputDespatchHead(string TransSlNo)
        {
            int iReturn = -1;
            try
            {

                DB_EReporting db = new DB_EReporting();

                strQry = "UPDATE Trans_Input_Despatch_Head " +
                            " SET Updated_Date = getdate() " +
                            " WHERE Trans_sl_No = '" + TransSlNo + "' ";


                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iReturn;

        }

        public DataSet GetInputDespatchGifts(string sf_code, string month, string year)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;
            strQry = "EXEC sp_DCR_InputDespatch_Gifts '" + sf_code + "','" + month + "','" + year + "' ";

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

        public DataSet GetInputDespatchStatus(string sf_code, string month, string year)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;
            strQry = "EXEC sp_DCR_InputDespatch_Status '" + sf_code + "','" + month + "','" + year + "' ";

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

        public int RecordExistInputDespatchHead(string sfCode,string divCode, string strmonth, string stryear)
        {

            int iTransSlNo = 0;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "Select Trans_sl_No from Trans_Input_Despatch_Head WHERE Sf_Code = '" + sfCode + "' AND Division_Code='" + divCode + "' AND Trans_Month='" + strmonth + "' AND Trans_Year ='" + stryear + "' ";
                iTransSlNo = db.Exec_Scalar(strQry);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iTransSlNo;
        }
        public string RecordDetailsAddinput(string TransSlNo, string sf_code, string divition_code, string productCode, int Quantity, string pid)
        {
            int iReturn = -1;
            string strSfCode = string.Empty;
            DB_EReporting db = new DB_EReporting();

            try
            {
                int Division_Code = -1;

                strQry = "select division_code from Mas_Salesforce_AM where Sf_Code = '" + sf_code + "' ";
                Division_Code = db.Exec_Scalar(strQry);

                strQry = " INSERT INTO [Trans_Input_Despatch_Details]([Trans_sl_No],[Division_Code],[Gift_Name],[Despatch_Qty],[productc]) " +
                       " VALUES ( '" + TransSlNo + "' , '" + Division_Code + "', '" + productCode + "', '" + Quantity + "','" + pid + "') ";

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
        public string Recorddelete(string sf_code, string division_code, string transMonth, string transYear)
        {
            int iReturn = -1;
            string strSfCode = string.Empty;
            DB_EReporting db = new DB_EReporting();

            try
            {
                int Division_Code = -1;

                strQry = "select division_code from Mas_Salesforce_AM where Sf_Code = '" + sf_code + "' ";
                Division_Code = db.Exec_Scalar(strQry);
                //strQry = "SELECT ISNULL(MAX(sf_Sl_No),0)+1 FROM mas_salesforce WHERE Sf_Code !='admin'";
                //sf_sl_no = db.Exec_Scalar(strQry);

                int transSlNo = this.RecordExistInputDespatchHead(sf_code, Convert.ToString(Division_Code), transMonth, transYear);
                if (transSlNo > 0)
                {
                    this.RecordDelete_InputDespatchDetails(Convert.ToString(transSlNo));
                    this.RecordDelete_InputDespatchHead(Convert.ToString(transSlNo));
                }

                //strQry = " INSERT INTO [Trans_Sample_Despatch_Head]([Sf_Code] ,[Division_Code] ,[Trans_Month] ,[Trans_Year] ,[Created_Date]) " +
                //       " VALUES ( '" + sf_code + "' , '" + Division_Code + "', '" + transMonth + "', '" + transYear + "', getdate()) ";

                //iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            if (iReturn > 0)
            {
                strQry = "SELECT MAX(Trans_sl_No) FROM Trans_Sample_Despatch_Head";
                iReturn = db.Exec_Scalar(strQry);
            }
            return iReturn.ToString();
            //}
            //else
            //{
            //    return "Dup";
            //}

        }
        public string RecordDetailsAddedit(string TransSlNo, string sf_code, string divition_code, string productCode, int Quantity, string pid)
        {
            int iReturn = -1;
            string strSfCode = string.Empty;
            DB_EReporting db = new DB_EReporting();

            try
            {
                int Division_Code = -1;

                strQry = "select division_code from Mas_Salesforce_AM where Sf_Code = '" + sf_code + "' ";
                Division_Code = db.Exec_Scalar(strQry);

                strQry = " INSERT INTO [Trans_Input_Despatch_Details]([Trans_sl_No],[Division_Code],[Gift_Name],[Despatch_Qty],[productc]) " +
                       " VALUES ( '" + TransSlNo + "' , '" + Division_Code + "', '" + productCode + "', '" + Quantity + "','" + pid + "') ";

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
        public DataSet Get_Input_Code(string div_code, string Input_Name)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;
            strQry = "select Gift_Code from Mas_Gift where Division_Code='" + div_code + "' and Gift_Name like '%" + Input_Name + "%' and Gift_Active_Flag=0 ";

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
        public DataSet Get_gift_SlNo(string div_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;
            strQry = "select gift_code,Gift_SName,Gift_Name from mas_gift where Division_Code='" + div_code + "' and Gift_Active_Flag=0 ";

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
        public string RecordHeadAdd_Upl(string sf_code, string divition_code, string transMonth, string transYear)
        {
            int iReturn = -1;
            string strSfCode = string.Empty;
            DB_EReporting db = new DB_EReporting();

            try
            {
                int Division_Code = -1;

                strQry = "select division_code from Mas_Salesforce_AM where Sf_Code = '" + sf_code + "' ";
                Division_Code = db.Exec_Scalar(strQry);
                //strQry = "SELECT ISNULL(MAX(sf_Sl_No),0)+1 FROM mas_salesforce WHERE Sf_Code !='admin'";
                //sf_sl_no = db.Exec_Scalar(strQry);

                //int transSlNo = this.RecordExistInputDespatchHead(sf_code, Convert.ToString(Division_Code), transMonth, transYear);
                //if (transSlNo > 0)
                //{
                //    this.RecordDelete_InputDespatchDetails(Convert.ToString(transSlNo));
                //    this.RecordDelete_InputDespatchHead(Convert.ToString(transSlNo));
                //}

                strQry = " INSERT INTO [Trans_Input_Despatch_Head]([Sf_Code] ,[Division_Code] ,[Trans_Month] ,[Trans_Year] ,[Created_Date]) " +
                       " VALUES ( '" + sf_code + "' , '" + Division_Code + "', '" + transMonth + "', '" + transYear + "', getdate()) ";

                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            if (iReturn > 0)
            {
                strQry = "SELECT MAX(Trans_sl_No) FROM Trans_Input_Despatch_Head";
                iReturn = db.Exec_Scalar(strQry);
            }
            return iReturn.ToString();
            //}
            //else
            //{
            //    return "Dup";
            //}

        }
        public DataSet InputAckneedbase(string div_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;
            strQry = "select InputQty_Validation_Needed from Admin_Setups where Division_Code='" + div_code + "'";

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
        public DataSet InputAckneedmgr(string div_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;
            strQry = "select InputQty_Validation_Needed from Admin_Setups_MGR where Division_Code='" + div_code + "'";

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
        public DataSet InputAck(string div_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;
            strQry = "select Input_Ack from Setup_Others where Division_Code='" + div_code + "' ";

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
        public DataSet getinputEntry(string div_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsDivision = null;

            strQry = "select Input_Ack from Setup_Others where Division_Code='" + div_code + "' and Input_Ack='N'";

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
        public DataSet InputAckdetail1(string div_code, string Month, string Year, string date)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;
            strQry = "select productc,Despatch_Actual_qty,Gift_Name,a.sf_code from trans_input_despatch_head a inner join trans_input_despatch_details b on a.Trans_sl_No=b.Trans_sl_No " +
                         "where Trans_Month = '" + Month + "' and Trans_Year = '" + Year + "' and b.Division_Code='" + div_code + "' and convert(varchar,create_dt,103)='" + date + "' ";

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
        public DataSet getinput_AsonDate(string sf_code, string div_code, string product_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsDivision = null;

            strQry = "select InputQty_AsonDate,Gift_Code from Trans_Input_Stock_FFWise_AsonDate where cast(Division_Code as varchar) ='" + div_code + "'  and SF_Code ='" + sf_code + "'  and Gift_Code = '" + product_code + "' ";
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
        public int UpdateInput_AS_ON_Date(string sf_code, string div_code, int Despatch_Qty, string product_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            int iReturn = -1;

            strQry = "UPDATE Trans_Input_Stock_FFWise_AsonDate SET  InputQty_AsonDate=" + Despatch_Qty + " where cast(Division_Code as varchar) = '" + div_code + "' and SF_Code = '" + sf_code + "' and Gift_Code = '" + product_code + "' ";

            iReturn = db_ER.ExecQry(strQry);


            try
            {
                iReturn = db_ER.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iReturn;
        }
        public int InsertInput_AS_ON_Date(string sf_code, string div_code, string Despatch_Qty, string product_code, string giftname)
        {
            DB_EReporting db_ER = new DB_EReporting();

            int iReturn = -1;

            strQry = "Insert Trans_input_Stock_FFWise_AsonDate (SF_Code,Gift_Code,Gift_SName,InputQty_AsonDate,Division_Code) values('" + sf_code + "','" + product_code + "','" + giftname + "','" + Despatch_Qty + "','" + div_code + "') ";

            // iReturn = db_ER.ExecQry(strQry);


            try
            {
                iReturn = db_ER.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iReturn;
        }
        public DataSet Get_gift_SlNo_update(string input_code, string input_name, string div_code, string lastDate)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;

            //strQry = "SELECT isnull(max(Gift_Code)+1,'1') Gift_Code from mas_gift WHERE Division_Code = '" + div_code + "'";
            //int Gift_Code = db_ER.Exec_Scalar(strQry);

            strQry = " Update mas_gift set Gift_Active_Flag = 0, Gift_Effective_To = '" + lastDate + "'" +
                " Where Gift_SName = '" + input_code + "' and Division_code = '" + div_code + "' ";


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
        public DataSet getinputstate(string div_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsDivision = null;
            strQry = "select state_code from mas_state where State_Active_Flag =0";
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
        public DataSet getinputsubdiv(string divcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSubDiv = null;
            strQry = "SELECT subdivision_code" +
                   " FROM mas_subdivision  WHERE SubDivision_Active_Flag=0 and Div_Code= '" + divcode + "'";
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
        public DataSet getinputbrand(string divcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSubDiv = null;
            strQry = "select Product_Brd_Code from Mas_Product_Brand WHERE Product_Brd_Active_Flag=0 and Division_Code= '" + divcode + "'";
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
        public DataSet Get_gift_SlNo_insert(string input_code, string input_name, string div_code, string frm_Date, string lastDate, string state_code, string subdivision_code, string Product_Brd_Code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;

            //strQry = "SELECT isnull(max(Gift_Code)+1,'1') Gift_Code from mas_gift WHERE Division_Code = '" + div_code + "'";
            //int Gift_Code = db_ER.Exec_Scalar(strQry);

            //string Gift_Type = "Ordinary Gift";
            strQry = "insert into mas_gift (Gift_Code,Gift_SName,Gift_Name,Division_code,Gift_Effective_From,Gift_Effective_To,Created_Date,Gift_Active_Flag,Gift_Type,Gift_Value,State_Code,subdivision_code,Product_Brd_Code)" +
                "Values ((SELECT isnull(max(Gift_Code)+1,'1') Gift_Code from Mas_Gift ),'" + input_code + "', '" + input_name + "', '" + div_code + "', '" + frm_Date + "', '" + lastDate + "',getdate(),0, 4,0, '" + state_code + "', '" + subdivision_code + "', '" + Product_Brd_Code + "')";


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

        public int InsertUpdateInput_AS_ON_Date(string sf_code, string div_code, string Gift_Code, string Despatch_Qty, string Gift_Name)
        {
            DB_EReporting db_ER = new DB_EReporting();

            int iReturn = -1;

            int transSlNo = this.RecordExistInputAson(sf_code, div_code, Gift_Code);
            if (transSlNo > 0)
            {
                strQry = "UPDATE Trans_Input_Stock_FFWise_AsonDate SET  InputQty_AsonDate = CASE WHEN InputQty_AsonDate < 0 THEN 0 ELSE InputQty_AsonDate END + '" + Despatch_Qty + "' where cast(Division_Code as varchar) = '" + div_code + "' and SF_Code = '" + sf_code + "' and Gift_Code = '" + Gift_Code + "' ";
            }
            else
            {
                strQry = "Insert Trans_input_Stock_FFWise_AsonDate (SF_Code,Gift_Code,Gift_SName,InputQty_AsonDate,Division_Code) values('" + sf_code + "','" + Gift_Code + "','" + Gift_Name + "','" + Despatch_Qty + "','" + div_code + "') ";
            }


            try
            {
                iReturn = db_ER.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iReturn;
        }

        public int RecordExistInputAson(string sf_code, string div_code, string Gift_Code)
        {

            int iTransSlNo = 0;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "select count(Gift_Code) as Gift_Code from Trans_Input_Stock_FFWise_AsonDate where cast(Division_Code as varchar) ='" + div_code + "' and SF_Code ='" + sf_code + "' and Gift_Code = '" + Gift_Code + "' ";
                iTransSlNo = db.Exec_Scalar(strQry);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iTransSlNo;
        }

        //public int RecordExistInputAson(string sf_code, string div_code, string Gift_Code)
        //{

        //    int iTransSlNo = 0;
        //    try
        //    {
        //        DB_EReporting db = new DB_EReporting();

        //        strQry = "select InputQty_AsonDate,Gift_Code from Trans_Input_Stock_FFWise_AsonDate where cast(Division_Code as varchar) ='" + div_code + "'  and SF_Code ='" + sf_code + "'  and Gift_Code = '" + Gift_Code + "' ";
        //        iTransSlNo = db.Exec_Scalar(strQry);

        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    return iTransSlNo;
        //}
    }
}
