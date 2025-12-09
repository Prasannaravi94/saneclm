using System;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using System.IO;
using System.Net.Mail;
using ClosedXML.Excel;
using Bus_EReport;
using System.Data.SqlClient;
using DBase_EReport;


public partial class MasterFiles_Auto_Sentmail : System.Web.UI.Page
{
    string mode = string.Empty;
    string Date = string.Empty;
    string Datetimer = string.Empty;
    string smnthnam = string.Empty;
    string modename = string.Empty;
    string Subjctmail = string.Empty;
    string bodymail = string.Empty;
    string syear = string.Empty;
    DateTime Fdt = new DateTime();
    DateTime Tdt = new DateTime();
    System.Data.DataTable dt = new System.Data.DataTable();
    public static string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
    DB_EReporting db_ER = new DB_EReporting();
    protected void Page_Load(object sender, EventArgs e)
    {
        // Date = Request.QueryString["date"];
        Date = DateTime.Today.ToString("yyyy-MM-dd");
        Datetimer = DateTime.Now.ToString();
        Fdt = DateTime.Today.AddDays(-1);
        loaddaily(Date);
        loadjob(Date);
        loaddailyrule(Date);
        loadgracerule(Date);
    }

    protected void loaddailyrule(string Date)
    {
        DateTime date = DateTime.Parse(Date);
        string dayName = date.ToString("ddd");
        int monthNumber = date.Month;
        int dayOfMonth = date.Day;
        Fdt = DateTime.Today.AddDays(-1);
        Tdt = DateTime.Today.AddDays(-1);
        string datesd = "";
        modename = "( Daily )";
        loadmails("DA", "", "");

        modename = "( Weekly )";
        loadmails("WE", dayName, "");

        modename = "( Monthly )";
        loadmails("MO", dayOfMonth.ToString(), "");

        modename = "( Periodically )";
        if (dayOfMonth == 1) { datesd = "end"; } else { datesd = (dayOfMonth - 1).ToString();}
        loadmails("PE", "", datesd);
    }
    protected void loadgracerule(string Date)
    {
        DateTime date = DateTime.Parse(Date);
        string dayName = date.ToString("ddd");
        int monthNumber = date.Month;
        int dayOfMonth = date.Day;
        Fdt = DateTime.Today.AddDays(-dayOfMonth);
        Tdt = DateTime.Today.AddDays(-dayOfMonth);
        DBase_EReport.DB_EReporting dsp = new DBase_EReport.DB_EReporting();
        System.Data.DataTable dt = new System.Data.DataTable();
        dt = dsp.Exec_DataTable("WITH SplitFieldforce AS(SELECT Trans_Sl_No, Division_code, Rule_No, Rule_Name, Report_Name, CAST('<x>' + REPLACE(Fieldforce, ',', '</x><x>') + '</x>' AS XML) AS FieldforceXML, Mail_Start_Date, Mail_End_Date, " +
            "Mode_of_Mail, Mode_Of_Repeats, Email_Body, Email_Subject FROM  Mas_Automail_Rule WHERE Grace_Period='"+ dayOfMonth + "' and Active_Flag = 0  and Mail_Start_Date <= getdate() and Mail_End_Date >= getdate() ) " +
            "SELECT Trans_Sl_No, ms.Sf_Name, ms.SF_Email, SP.Division_code, Rule_No, Rule_Name, Report_Name, FFData.FF.value('.', 'VARCHAR(50)') AS Fieldforce," +
            "Mail_Start_Date, Mail_End_Date, Mode_of_Mail, Mode_Of_Repeats, Email_Body, Email_Subject FROM SplitFieldforce sp " +
            "CROSS APPLY FieldforceXML.nodes('/x') AS FFData(FF)  inner join Mas_Salesforce ms on ms.Sf_Code = FFData.FF.value('.', 'VARCHAR(50)')  and SF_Status = 0 and sf_TP_Active_Flag = 0 and ms.SF_Email<>'' ");

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            DataRow row = dt.Rows[i];
            string Report_Name = row["Report_Name"].ToString();
            string Divcode = row["Division_code"].ToString();
            string Tomailid = row["SF_Email"].ToString();
            string Ccmailid = "";
            string fdt = Fdt.ToString("yyyy-MM-dd");
            string tdt = Tdt.ToString("yyyy-MM-dd");
            string smnth = Fdt.ToString("MM");
            smnthnam = Fdt.ToString("MMM");
            //string smnth = "6";
            syear = Fdt.ToString("yyyy");
            string tmnth = Tdt.ToString("MM");
            string tyear = Tdt.ToString("yyyy");
            string fdat = Fdt.ToString("dd");
            string tdat = Tdt.ToString("dd");
            string sfcod = row["Fieldforce"].ToString();
            Subjctmail = row["Email_Subject"].ToString();
            bodymail = row["Email_Body"].ToString();

            Loadreoprts(sfcod, Report_Name, Divcode, Tomailid, Ccmailid, smnth, tmnth, tyear, fdat);
        }
    }
    protected void loadmails(string mode, string days, string peri)
    {
        DBase_EReport.DB_EReporting dsp = new DBase_EReport.DB_EReporting();
        System.Data.DataTable dt = new System.Data.DataTable();
        dt = dsp.Exec_DataTable("WITH SplitFieldforce AS(SELECT Trans_Sl_No, Division_code, Rule_No, Rule_Name, Report_Name, CAST('<x>' + REPLACE(Fieldforce, ',', '</x><x>') + '</x>' AS XML) AS FieldforceXML, Mail_Start_Date, Mail_End_Date, " +
            "Mode_of_Mail, Mode_Of_Repeats, Email_Body, Email_Subject FROM  Mas_Automail_Rule WHERE Mode_of_Mail = '" + mode + "' and Mode_Of_Repeats='" + days + "' and Period_to  like '%" + peri + "%' and Active_Flag = 0  and Mail_Start_Date <= getdate() and Mail_End_Date >= getdate()) " +
            "SELECT Trans_Sl_No, ms.Sf_Name, ms.SF_Email, SP.Division_code, Rule_No, Rule_Name, Report_Name, FFData.FF.value('.', 'VARCHAR(50)') AS Fieldforce," +
            "Mail_Start_Date, Mail_End_Date, Mode_of_Mail, Mode_Of_Repeats, Email_Body, Email_Subject FROM SplitFieldforce sp " +
            "CROSS APPLY FieldforceXML.nodes('/x') AS FFData(FF)  inner join Mas_Salesforce ms on ms.Sf_Code = FFData.FF.value('.', 'VARCHAR(50)')  and SF_Status = 0 and sf_TP_Active_Flag = 0 and ms.SF_Email<>'' ");

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            DataRow row = dt.Rows[i];
            string Report_Name = row["Report_Name"].ToString();
            string Divcode = row["Division_code"].ToString();
            string Tomailid = row["SF_Email"].ToString();
            string Ccmailid = "";
            string fdt = Fdt.ToString("yyyy-MM-dd");
            string tdt = Tdt.ToString("yyyy-MM-dd");
            string smnth = Fdt.ToString("MM");
            smnthnam = Fdt.ToString("MMM");
            //string smnth = "6";
            syear = Fdt.ToString("yyyy");
            string tmnth = Tdt.ToString("MM");
            string tyear = Tdt.ToString("yyyy");
            string fdat = Fdt.ToString("dd");
            string tdat = Tdt.ToString("dd");
            string sfcod = row["Fieldforce"].ToString();
            Subjctmail = row["Email_Subject"].ToString();
            bodymail = row["Email_Body"].ToString();

            Loadreoprts(sfcod, Report_Name, Divcode, Tomailid, Ccmailid, smnth, tmnth, tyear, fdat);
        }

    }


    protected void loaddaily(string Date)
    {
        DateTime date = DateTime.Parse(Date);
        string dayName = date.ToString("ddd");
        int monthNumber = date.Month;
        int dayOfMonth = date.Day;
        Fdt = DateTime.Today.AddDays(-1);
        Tdt = DateTime.Today.AddDays(-1);
        modename = "( Daily )";
        Loadmodes("D");
        if (dayOfMonth <= 7)
        {
            Fdt = DateTime.Today.AddDays(-dayOfMonth);
            Tdt = DateTime.Today.AddDays(-dayOfMonth);
            Loadmodes("D");
        }
    }
    protected void loadjob(string Date)
    {
        DateTime date = DateTime.Parse(Date);

        string dayName = date.ToString("ddd");
        int monthNumber = date.Month;
        int dayOfMonth = date.Day;

        Fdt = DateTime.Today.AddDays(-1);
        Tdt = DateTime.Today.AddDays(-1);

        if (dayOfMonth == 1 || dayOfMonth == 8 || dayOfMonth == 15 || dayOfMonth == 22 || dayOfMonth == 28)
        {
            modename = "( Weekly )";
            Loadmodes("W");
        }
        if (dayOfMonth == 1)
        {
            modename = "( Monthly )";
            Loadmodes("M");
        }
        if (dayOfMonth == 1 || dayOfMonth == 16)
        {
            modename = "( Bimonthly )";
            Loadmodes("B");
        }
        if (dayOfMonth <= 7)
        {
            Fdt = DateTime.Today.AddDays(-dayOfMonth);
            Tdt = DateTime.Today.AddDays(-dayOfMonth);
            modename = "( Weekly )";
            Loadmodes("W");
        }
        if (dayOfMonth <= 7)
        {
            Fdt = DateTime.Today.AddDays(-dayOfMonth);
            Tdt = DateTime.Today.AddDays(-dayOfMonth);
            modename = "( Monthly )";
            Loadmodes("M");
        }
        if (dayOfMonth <= 7)
        {
            Fdt = DateTime.Today.AddDays(-dayOfMonth);
            Tdt = DateTime.Today.AddDays(-dayOfMonth);
            modename = "( Bimonthly )";
            Loadmodes("B");
        }

    }
    protected void Loadmodes(string mode)
    {
        DBase_EReport.DB_EReporting dsp = new DBase_EReport.DB_EReporting();
        System.Data.DataTable dt = new System.Data.DataTable();
        dt = dsp.Exec_DataTable("Select sm.Sl_no,sm.Report_Name,sm.Mode,sm.Status,sm.Division_Code,isnull(STRING_AGG(CASE WHEN Type = 'TO' then mail_id end,','),'')as toaddr, " +
                            "isnull(STRING_AGG(CASE WHEN Type = 'CC' then mail_id end, ','), '') as ccaddr from Mas_AutoMail sm left outer join " +
                            "mailid_Automail ma on ma.id = sm.Sl_no " +
                            "Where sm.Status = 0 and mode='" + mode + "' and Starting_Date <= getdate()  " +
                            "group by sm.Sl_no, sm.Report_Name, sm.Mode, sm.Status, sm.Division_Code");
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            DataRow row = dt.Rows[i];
            string id = row["Sl_no"].ToString();
            string Report_Name = row["Report_Name"].ToString();
            string Divcode = row["Division_Code"].ToString();
            string Tomailid = row["toaddr"].ToString();
            string Ccmailid = row["ccaddr"].ToString();
            string fdt = Fdt.ToString("yyyy-MM-dd");
            string tdt = Tdt.ToString("yyyy-MM-dd");
            string smnth = Fdt.ToString("MM");
            smnthnam = Fdt.ToString("MMM");
            //string smnth = "6";
            syear = Fdt.ToString("yyyy");
            string tmnth = Tdt.ToString("MM");
            string tyear = Tdt.ToString("yyyy");
            string fdat = Fdt.ToString("dd");
            string tdat = Tdt.ToString("dd");
            string sfcod = "admin";

            Loadreoprts(sfcod, Report_Name, Divcode, Tomailid, Ccmailid, smnth, tmnth, tyear, fdat);
        }
    }


    protected void Loadreoprts(string sfcod, string Report_Name, string Divcode, string Tomailid, string Ccmailid, string smnth, string tmnth, string tyear, string fdat)
    {
        string proc = "";
        if (Report_Name == "Coverage Analysis")
        {
            try
            {
                DataSet dts = new DataSet();
                proc = "exec Coverage_Analysis_AMR '" + Divcode + "','" + sfcod + "','" + smnth + "','" + syear + "'";
                dts = Getdatafromdb(proc);
                if (dts.Tables[0].Rows.Count > 0)
                {
                    CAexcelreadymail(dts, Report_Name, Tomailid, Ccmailid);
                }
            }
            catch (Exception e)
            {
                Log(proc + "Request error: " + e.Message);
            }

        }
        else if (Report_Name == "Missed Call Report")
        {
            try
            {
                DataSet dts = new DataSet();
                proc = "exec MissedCall_AMR '" + Divcode + "','" + sfcod + "','" + smnth + "','" + tmnth + "','" + syear + "','" + tyear + "'";
                dts = Getdatafromdb(proc);
                if (dts.Tables[0].Rows.Count > 0)
                {
                    MCexcelreadymail(dts, Report_Name, Tomailid, Ccmailid);
                }
            }
            catch (Exception e)
            {
                Log(proc + "Request error: " + e.Message);
            }
        }
        else if (Report_Name == "Visit - Drs")
        {
            visitdrsrepo(Divcode, smnth, syear, Report_Name, Tomailid, Ccmailid, sfcod);
        }
        else if (Report_Name == "Daywise DCR - Dump")
        {
            DaywiseDCRrepo(Divcode, smnth, syear, Report_Name, Tomailid, Ccmailid, sfcod);
        }
        else if (Report_Name == "Call wise DCR - Dump")
        {
            CallwiseDCRrepo(Divcode, smnth, syear, Report_Name, Tomailid, Ccmailid, sfcod);
        }
        else if (Report_Name == "Call Average")
        {
            try
            {
                DataSet dts = new DataSet();
                proc = "exec CallAverge_Report_AMR '" + Divcode + "','" + sfcod + "','" + smnth + "','" + syear + "'";  ///change the procedure
                dts = Getdatafromdb(proc);
                if (dts.Tables[0].Rows.Count > 0)
                {
                    callavgrepo(dts, Report_Name, Tomailid, Ccmailid);
                }
            }
            catch (Exception e)
            {
                Log(proc + "Request error: " + e.Message);
            }
        }
        else if (Report_Name == "Sample Issued - Fieldforce wise")
        {
            try
            {
                DataSet dts = new DataSet();
                proc = "exec Sample_issuerepo_AMR '" + Divcode + "','" + sfcod + "','" + smnth + "','" + syear + "'";
                dts = Getdatafromdb(proc);
                if (dts.Tables[0].Rows.Count > 0)
                {
                    excelreadymail(dts, Report_Name, Tomailid, Ccmailid);
                }
            }
            catch (Exception e)
            {
                Log(proc + "Request error: " + e.Message);
            }
        }
        else if (Report_Name == "Input Issued - Fieldforce wise")
        {
            try
            {
                DataSet dts = new DataSet();
                proc = "exec Input_Issuedrepo_AMR '" + Divcode + "','" + sfcod + "','" + smnth + "','" + syear + "'";
                dts = Getdatafromdb(proc);
                if (dts.Tables[0].Rows.Count > 0)
                {
                    excelreadymail(dts, Report_Name, Tomailid, Ccmailid);
                }
            }
            catch (Exception e)
            {
                Log(proc + "Request error: " + e.Message);
            }

        }
        else if (Report_Name == "Visit at a glance")
        {
            visitatglancerepo(Divcode, smnth, syear, Report_Name, Tomailid, Ccmailid, sfcod);
        }
        else if (Report_Name == "Campaign Dr Visit-Dump")
        {
            campvisitdrsrepo(Divcode, smnth, syear, Report_Name, Tomailid, Ccmailid, sfcod);
        }
        else if (Report_Name == "TP Dump")
        {
            TPDumprepo(Divcode, "2", syear, Report_Name, Tomailid, Ccmailid, smnthnam, sfcod);
        }
        else if (Report_Name == "DCR _ Analysis Dump")
        {
            DCRAnlyDumprepo(Divcode, smnth, syear, Report_Name, Tomailid, Ccmailid, fdat, sfcod);
        }

    }
    public DataSet Getdatafromdb(string proc)
    {
        DataSet dt = new DataSet();
        try
        {
            DBase_EReport.DB_EReporting dsp = new DBase_EReport.DB_EReporting();
            dt = dsp.Exec_DataSet("" + proc + "");
            return dt;
            //sentmail(dt, Report_Name, Tomailid, Ccmailid);
        }
        catch (Exception e)
        {

            Log(proc + "Request error: " + e.Message);

        }
        return dt;
    }
    public void CAexcelreadymail(DataSet dt, string Report_Name, string Tomailid, string Ccmailid)
    {
        //ClosedXML.Excel.XLWorkbook wbook = new ClosedXML.Excel.XLWorkbook();
        //var ws = wbook.Worksheets.Add(dt.Tables[0], "tab1");

        var wbook = new XLWorkbook();
        var ws = wbook.Worksheets.Add("tab1");
        ws.Cell(2, 1).InsertTable(dt.Tables[0]);

        for (int i = 1; i <= 8; i++)
        {
            ws.Range(1, i, 2, i).Merge();
        }

        ws.Cell(1, 1).Value = "Sl.No";
        ws.Cell(1, 2).Value = "Emp.Code";
        ws.Cell(1, 3).Value = "DOJ";
        ws.Cell(1, 4).Value = "FieldForce Name";
        ws.Cell(1, 5).Value = "Desig Name";
        ws.Cell(1, 6).Value = "HQ";
        ws.Cell(1, 7).Value = "First Level Manager";
        ws.Cell(1, 8).Value = "Second Level Manager";

        ws.Range(1, 9, 1, 13).Merge().Value = "Call Details";
        ws.Range(1, 14, 1, 17).Merge().Value = "Attendance";
        ws.Range(1, 18, 1, 21).Merge().Value = "Summary";
        ws.Range(1, 22, 1, 25).Merge().Value = "Joint Work";
        ws.Range(1, 26, 1, 27).Merge().Value = "Repeated Calls";

        ws.Cell(2, 9).Value = "Master List Drs";
        ws.Cell(2, 10).Value = "Drs Met";
        ws.Cell(2, 11).Value = "Cvg (%)";
        ws.Cell(2, 12).Value = "Lst Drs Missed";
        ws.Cell(2, 13).Value = "UnLst Drs Met";

        ws.Cell(2, 14).Value = "Days Worked";
        ws.Cell(2, 15).Value = "Days Field";
        ws.Cell(2, 16).Value = "Days Non Field";
        ws.Cell(2, 17).Value = "Days On Leave";

        ws.Cell(2, 18).Value = "Drs Calls Seen";
        ws.Cell(2, 19).Value = "Call Avg";
        ws.Cell(2, 20).Value = "Chemist Calls Seen";
        ws.Cell(2, 21).Value = "Call Avg";

        ws.Cell(2, 22).Value = "Days";
        ws.Cell(2, 23).Value = "Calls Met";
        ws.Cell(2, 24).Value = "Calls Seen";
        ws.Cell(2, 25).Value = "Call Avg";

        ws.Cell(2, 26).Value = "Met";
        ws.Cell(2, 27).Value = "Cvg (%)";

        ws.Range(1, 1, 2, 27).Style.Font.Bold = true;
        ws.Range(1, 1, 2, 27).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        ws.Range(1, 1, 2, 27).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        ws.Range(1, 1, 2, 27).Style.Fill.BackgroundColor = XLColor.LightGray;
        ws.Range(1, 1, 2, 27).Style.Border.OutsideBorderColor = XLColor.Black;
        ws.Range(1, 1, 2, 27).Style.Border.InsideBorderColor = XLColor.Black;

        ws.Range(1, 1, 1, 27).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws.Range(1, 1, 1, 27).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

        sentmail(wbook, "Coverage Analysis Report", Tomailid, Ccmailid);
    }
    public void MCexcelreadymail(DataSet dts, string Report_Name, string Tomailid, string Ccmailid)
    {
        System.Data.DataTable dt = new System.Data.DataTable();
        dt = dts.Tables[0];

        var wbook = new XLWorkbook();
        var ws = wbook.Worksheets.Add("tab1");

        ws.Cell(3, 1).InsertTable(dt);


        for (int i = 1; i <= 4; i++)
        {
            ws.Range(2, i, 3, i).Merge();

        }
        ws.Cell(2, 1).Value = "Sl.No";
        ws.Cell(2, 2).Value = "FieldForce Name";
        ws.Cell(2, 3).Value = "Designation";
        ws.Cell(2, 4).Value = "HQ";

        var dateHeaders = dt.Columns.Cast<DataColumn>()
            .Skip(4)
            .Select(col => col.ColumnName.Split(' ')[0])
            .Distinct()
            .ToList();
        string[] subHeaders = new string[] { "Listed DR", "Met", "Missed" };
        int currentColumn = 5;
        foreach (var date in dateHeaders)
        {
            int startCol = currentColumn;
            int endCol = currentColumn + subHeaders.Length - 1;


            string[] dateParts = date.Split('_');
            string dayAndMonth = dateParts[1];
            ws.Cell(2, startCol).Value = dayAndMonth;
            ws.Range(2, startCol, 2, endCol).Merge();
            ws.Cell(2, startCol).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            ws.Cell(2, startCol).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
            ws.Cell(2, startCol).Style.Alignment.SetWrapText(true);
            for (int i = 0; i < subHeaders.Length; i++)
            {
                ws.Cell(3, currentColumn + i).Value = subHeaders[i];
            }

            currentColumn = endCol + 1;
        }
        ws.Columns().AdjustToContents();
        var headerRange = ws.Range(2, 1, 3, dt.Columns.Count);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        headerRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        headerRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
        headerRange.Style.Border.InsideBorderColor = XLColor.Black;
        headerRange.Style.Border.OutsideBorderColor = XLColor.Black;

        sentmail(wbook, "Missed Call Report", Tomailid, Ccmailid);

    }
    protected void visitdrsrepo(string div_code, string smnth, string syear, string Report_Name, string Tomailid, string Ccmailid, string sfcod)
    {

        try
        {
            DataSet dsDes = new DataSet();
            string strQry = "select Designation_Code,Designation_Short_Name from mas_sf_designation where division_code='" + div_code + "' and Designation_Active_Flag=0 and type=2 " +
           " order by Manager_SNo ";
            dsDes = db_ER.Exec_DataSet(strQry);
            string des_code = string.Empty;
            System.Data.DataTable dtSpec = new System.Data.DataTable();
            dtSpec.Columns.Add("INX", typeof(int)).AutoIncrement = true;
            dtSpec.Columns["INX"].AutoIncrementStep = 1;
            dtSpec.Columns["INX"].AutoIncrementSeed = 1;
            dtSpec.Columns.Add("SPECCIA", typeof(int));

            if (dsDes.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < dsDes.Tables[0].Rows.Count; i++)
                {
                    dtSpec.Rows.Add(null, dsDes.Tables[0].Rows[i]["Designation_Code"].ToString());
                }
            }
            if (div_code.Contains(','))
            {
                div_code = div_code.Remove(div_code.Length - 1);
            }
            SqlConnection con = new SqlConnection(strConn);
            con.Open();
            SqlCommand cmd = new SqlCommand("visitdrsrepo_AMR", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Div_Code", div_code);
            cmd.Parameters.AddWithValue("@Msf_code", sfcod);
            cmd.Parameters.AddWithValue("@cMnth", smnth);
            cmd.Parameters.AddWithValue("@cYr", syear);
            cmd.Parameters.AddWithValue("@dtdes", dtSpec);

            cmd.CommandTimeout = 8000;
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataSet ds = new DataSet();
            System.Data.DataTable dt = new System.Data.DataTable();
            SalesForce sf = new SalesForce();
            da.Fill(ds);


            ds.Tables[0].Columns.Remove("listeddrcode");
            ds.Tables[0].Columns.Remove("sf_code");
            ds.Tables[0].Columns.Remove("listeddrcode1");

            dt = ds.Tables[0];
            con.Close();
            int countRow = dt.Rows.Count;
            int countCol = dt.Columns.Count;

            for (int iCol = 0; iCol < countCol; iCol++)
            {
                DataColumn col = dt.Columns[iCol];
                if (col.ColumnName != "sno" && col.ColumnName != "sf_name" && col.ColumnName != "Uni code" && col.ColumnName != "ListedDr_Name" && col.ColumnName != "Cat" && col.ColumnName != "Spec" && col.ColumnName != "Doctor Type")
                {
                    if (col.ColumnName == "0_0_AAT")
                    {
                        dt.Columns[iCol].ColumnName = "MR Visit Count";
                        dt.AcceptChanges();
                    }
                    else if (col.ColumnName == "0_0_ABT")
                    {
                        dt.Columns[iCol].ColumnName = "MR Visit Date";
                        dt.AcceptChanges();
                    }
                    else
                    {
                        // des_code = col.ColumnName.Split('_').First();
                        string[] dess = col.ColumnName.Split('_');
                        des_code = dess[1].Trim().ToString();
                        Design des = new Design();
                        dsDes = des.getDesignationEd(des_code, div_code);
                        Boolean columnExists = dt.Columns.Contains(dsDes.Tables[0].Rows[0]["Designation_Short_Name"].ToString() + " Visit Count");
                        if (columnExists == true)
                        {
                            dt.Columns[iCol].ColumnName = dsDes.Tables[0].Rows[0]["Designation_Short_Name"].ToString() + " Visit Date";
                        }
                        else
                        {
                            dt.Columns[iCol].ColumnName = dsDes.Tables[0].Rows[0]["Designation_Short_Name"].ToString() + " Visit Count";
                        }
                        dt.AcceptChanges();
                    }
                }
            }

            var wbook = new XLWorkbook();
            var ws = wbook.Worksheets.Add("tab1");
            ws.Cell(1, 1).InsertTable(dt);

            sentmail(wbook, "Visit - Doctors Report", Tomailid, Ccmailid);
        }
        catch (Exception e)
        {

            Log("Request error: Visit - Doctors Report " + div_code + "__" + e.Message);

        }
    }
    protected void DaywiseDCRrepo(string div_code, string smnth, string syear, string Report_Name, string Tomailid, string Ccmailid, string sfcod)
    {
        try
        {
            SqlConnection con = new SqlConnection(strConn);
            con.Open();
            SqlCommand cmd = new SqlCommand("DaywiseDCRrepo_AMR", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Div_Code", div_code);
            cmd.Parameters.AddWithValue("@Msf_code", sfcod);
            //cmd.Parameters.AddWithValue("@cMnth", Convert.ToInt32(FMonth));
            //cmd.Parameters.AddWithValue("@cYr", Convert.ToInt32(FYear));
            cmd.Parameters.AddWithValue("@Self", 1);
            //
            string sDate = "";
            if (smnth == "12")
                sDate = "01-01-" + (Convert.ToInt32(syear) + 1).ToString();
            else
                sDate = (Convert.ToInt32(smnth) + 1).ToString() + "-01-" + syear;
            //
            if (sDate.Substring(0, 2).Contains("-"))
                sDate = "0" + sDate;
            //
            cmd.Parameters.AddWithValue("@cDate", sDate);
            cmd.CommandTimeout = 8000;
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataSet ds = new DataSet();
            SalesForce sf = new SalesForce();
            da.Fill(ds);
            ds.Tables[0].Columns.Remove("SNo");
            ds.Tables[0].Columns.Remove("SFCD");
            ds.Tables[0].Columns.Remove("main_sf_code");
            ds.Tables[0].Columns.Remove("clr");
            ds.Tables[0].Columns.Remove("trans_slno");
            ds.Tables[0].Columns.Remove("DAY");

            con.Close();
            dt = ds.Tables[0];

            var wbook = new XLWorkbook();
            var ws = wbook.Worksheets.Add("tab1");
            ws.Cell(1, 1).InsertTable(dt);

            sentmail(wbook, "DayWise DCR Report", Tomailid, Ccmailid);
        }
        catch (Exception e)
        {

            Log("Request error: DayWise DCR Report " + div_code + "__" + e.Message);

        }
    }
    protected void CallwiseDCRrepo(string div_code, string smnth, string syear, string Report_Name, string Tomailid, string Ccmailid, string sfcod)
    {
        try
        {
            SqlConnection con = new SqlConnection(strConn);

            con.Open();
            SqlCommand cmd = new SqlCommand();

            cmd = new SqlCommand("CallwiseDCRrepoMonthwise_AMR", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Div_Code", div_code);
            cmd.Parameters.AddWithValue("@Msf_code", sfcod);
            cmd.Parameters.AddWithValue("@cMnth", smnth);
            cmd.Parameters.AddWithValue("@cYr", syear);
            cmd.Parameters.AddWithValue("@vacant", "1");
            cmd.CommandTimeout = 8000;

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataSet ds = new DataSet();
            SalesForce sf = new SalesForce();
            da.Fill(ds);

            dt = ds.Tables[0];

            con.Close();

            var wbook = new XLWorkbook();
            var ws = wbook.Worksheets.Add("tab1");
            ws.Cell(1, 1).InsertTable(dt);
            sentmail(wbook, "CallWise DCR Report", Tomailid, Ccmailid);
        }
        catch (Exception e)
        {
            Log("Request error: CallWise DCR Report " + div_code + "__" + e.Message);
        }

    }
    public void callavgrepo(DataSet dt, string Report_Name, string Tomailid, string Ccmailid)
    {
        try
        {
            var wbook = new XLWorkbook();
            var ws = wbook.Worksheets.Add("tab1");
            dt.Tables[0].Columns.Remove("sf_code");
            ws.Cell(1, 1).InsertTable(dt.Tables[0]);



            ws.Cell(1, 1).Value = "Sl.No";
            ws.Cell(1, 2).Value = "Emp.Code";
            ws.Cell(1, 3).Value = "FieldForce Name";
            ws.Cell(1, 4).Value = "Desig Name";
            ws.Cell(1, 5).Value = "DOJ";
            ws.Cell(1, 6).Value = "HQ";
            ws.Cell(1, 7).Value = "Dcr Sub.Days";
            ws.Cell(1, 8).Value = "No.of FWD";
            ws.Cell(1, 9).Value = "Leave";
            ws.Cell(1, 10).Value = "LDrs Seen";
            ws.Cell(1, 11).Value = "Call Average";
            ws.Cell(1, 12).Value = "Chmist Seen";
            ws.Cell(1, 13).Value = "Call Avg";
            ws.Cell(1, 14).Value = "Stockist Seen";
            ws.Cell(1, 15).Value = "Call Avg";
            ws.Cell(1, 16).Value = "UnLDrs Seen";
            ws.Cell(1, 17).Value = "Call Avg";
            ws.Cell(1, 18).Value = "Reminder Call";
            sentmail(wbook, "Call Average View", Tomailid, Ccmailid);
        }
        catch (Exception e)
        {
            Log("Request error: Call Average View__" + e.Message);
        }
    }
    public void excelreadymail(DataSet dt, string Report_Name, string Tomailid, string Ccmailid)
    {
        try
        {
            string rptnam = string.Empty;
            if (Report_Name == "Sample Issued - Fieldforce wise")
            {
                dt.Tables[0].Columns.Remove("Product_Code_SlNo");
                dt.Tables[0].Columns.Remove("Trans_Detail_Info_Code");
                rptnam = "Sample Issued - Fieldforce Wise View";
            }
            else if (Report_Name == "Input Issued - Fieldforce wise")
            {
                dt.Tables[0].Columns.Remove("Gift_Code");
                dt.Tables[0].Columns.Remove("ListedDrCode");
                rptnam = "Input Issued - Fieldforce Wise View";
            }
            var wbook = new XLWorkbook();
            var ws = wbook.Worksheets.Add("tab1");
            ws.Cell(1, 1).InsertTable(dt.Tables[0]);
            sentmail(wbook, rptnam, Tomailid, Ccmailid);
        }
        catch (Exception e)
        {
            Log("Request error: " + Report_Name + "" + e.Message);
        }
    }
    protected void visitatglancerepo(string div_code, string smnth, string syear, string Report_Name, string Tomailid, string Ccmailid, string sfcod)
    {
        try
        {
            int months = (Convert.ToInt32(syear) - Convert.ToInt32(syear)) * 12 + Convert.ToInt32(smnth) - Convert.ToInt32(smnth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
            int cmonth = Convert.ToInt32(smnth);
            int cyear = Convert.ToInt32(syear);
            string Namemnth = Fdt.ToString("MMM");

            int iMn = 0, iYr = 0;
            System.Data.DataTable dtMnYr = new System.Data.DataTable();
            dtMnYr.Columns.Add("INX", typeof(int)).AutoIncrement = true;
            dtMnYr.Columns["INX"].AutoIncrementSeed = 1;
            dtMnYr.Columns["INX"].AutoIncrementStep = 1;
            dtMnYr.Columns.Add("MNTH", typeof(int));
            dtMnYr.Columns.Add("YR", typeof(int));

            while (months >= 0)
            {
                if (cmonth == 13)
                {
                    cmonth = 01; iMn = cmonth; cyear = cyear + 1; iYr = cyear;
                }
                else
                {
                    iMn = cmonth; iYr = cyear;
                }
                dtMnYr.Rows.Add(null, iMn, iYr);
                months--; cmonth++;
            }
            DB_EReporting db = new DB_EReporting();
            //string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
            SqlConnection con = new SqlConnection(strConn);
            con.Open();
            SqlCommand cmd = new SqlCommand("visit_At_a_Glance_AMR", con);  // added by sarala
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
            cmd.Parameters.AddWithValue("@Msf_code", sfcod);
            cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);
            cmd.CommandTimeout = 150;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet dsts = new DataSet();
            da.Fill(dsts);
            con.Close();
            dsts.Tables[0].Columns.RemoveAt(8);
            dsts.Tables[0].Columns.RemoveAt(5);
            dsts.Tables[0].Columns.RemoveAt(0);

            foreach (DataRow row in dsts.Tables[0].Rows)
            {
                int iDys = (row["1_0_ATTL"].ToString() == "-") ? 0 : Convert.ToInt32(row["1_0_ATTL"]);
                int iTtl_Drs = (row["1_0_ATTL"].ToString() == "-") ? 0 : Convert.ToInt32(row["1_0_ATTL"].ToString());
                int iDrs_Mt = (row["1_1_MT"].ToString() == "-") ? 0 : Convert.ToInt32(row["1_1_MT"].ToString());
                int iDrs_Sn = (row["1_1_SN"].ToString() == "-") ? 0 : Convert.ToInt32(row["1_1_SN"].ToString());
                int iDrs_Msd = iTtl_Drs - iDrs_Mt;
                if (row["sf_code"].ToString().Substring(0, 3) == "MGR" || row["sf_code"].ToString().ToLower().Trim() == "admin")
                {
                    iDrs_Msd = 0;
                }
                row["1_1_TMSD"] = iDrs_Msd.ToString();
                int iDrs_Rpt = (row["1_1_TRPT"].ToString() == "-") ? 0 : Convert.ToInt32(row["1_1_TRPT"].ToString());
                if (iTtl_Drs != 0)
                {
                    row["1_2_AA"] = (Decimal.Divide((iDrs_Mt * 100), iTtl_Drs)).ToString("0.##");
                    row["1_2_CC"] = (Decimal.Divide((iDrs_Msd * 100), iTtl_Drs)).ToString("0.##");
                    row["1_2_DD"] = (Decimal.Divide((iDrs_Rpt * 100), iTtl_Drs)).ToString("0.##");
                }
                if (iDys != 0)
                {
                    row["1_2_BB"] = (Decimal.Divide(iDrs_Sn, iDys)).ToString("0.##");
                }
            }
            dsts.Tables[0].Columns.RemoveAt(0);
            dsts.Tables[0].Columns["desg"].SetOrdinal(3);
            var wbook = new XLWorkbook();
            var ws = wbook.Worksheets.Add("tab1");
            ws.Cell(2, 1).InsertTable(dsts.Tables[0]);

            for (int i = 1; i <= 5; i++)
            {
                ws.Range(1, i, 2, i).Merge();
            }

            ws.Cell(1, 1).Value = "FieldForce Name";
            ws.Cell(1, 2).Value = "HQ";
            ws.Cell(1, 3).Value = "Employee ID";
            ws.Cell(1, 4).Value = "Design";
            ws.Cell(1, 5).Value = "Joining Date";

            ws.Range(1, 6, 1, 19).Merge().Value = Namemnth;

            ws.Cell(2, 6).Value = "No Of FWD";
            ws.Cell(2, 7).Value = "Ttl Drs";
            ws.Cell(2, 8).Value = "Drs Met";
            ws.Cell(2, 9).Value = "Met Once";
            ws.Cell(2, 10).Value = "Met Twice & Above";
            ws.Cell(2, 11).Value = "Drs Seen";
            ws.Cell(2, 12).Value = "Missed";
            ws.Cell(2, 13).Value = "Total Hrs Worked";
            ws.Cell(2, 14).Value = "Unlist Met";
            ws.Cell(2, 15).Value = "Rpt Calls";
            ws.Cell(2, 16).Value = "Coverage (%)";
            ws.Cell(2, 17).Value = "Call Avg";
            ws.Cell(2, 18).Value = "Missed (%)";
            ws.Cell(2, 19).Value = "Repeated (%)";

            ws.Range(1, 1, 2, 19).Style.Font.Bold = true;
            ws.Range(1, 1, 2, 19).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range(1, 1, 2, 19).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            ws.Range(1, 1, 2, 19).Style.Fill.BackgroundColor = XLColor.LightGray;
            ws.Range(1, 1, 2, 19).Style.Border.OutsideBorderColor = XLColor.Black;
            ws.Range(1, 1, 2, 19).Style.Border.InsideBorderColor = XLColor.Black;
            ws.Range(1, 1, 1, 19).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Range(1, 1, 1, 19).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

            sentmail(wbook, "Visit at a Glance Report", Tomailid, Ccmailid);
        }
        catch (Exception e)
        {
            Log("Request error: Visit at a Glance Report " + div_code + "__" + e.Message);
        }
    }
    protected void campvisitdrsrepo(string div_code, string smnth, string syear, string Report_Name, string Tomailid, string Ccmailid, string sfcod)
    {
        try
        {
            DataSet dsDes = new DataSet();
            string strQry = "select Designation_Code,Designation_Short_Name from mas_sf_designation where division_code='" + div_code + "' and Designation_Active_Flag=0 and type=2 " +
               " order by Manager_SNo ";
            dsDes = db_ER.Exec_DataSet(strQry);
            string des_code = string.Empty;
            System.Data.DataTable dtSpec = new System.Data.DataTable();
            dtSpec.Columns.Add("INX", typeof(int)).AutoIncrement = true;
            dtSpec.Columns["INX"].AutoIncrementStep = 1;
            dtSpec.Columns["INX"].AutoIncrementSeed = 1;
            dtSpec.Columns.Add("SPECCIA", typeof(int));

            if (dsDes.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < dsDes.Tables[0].Rows.Count; i++)
                {
                    dtSpec.Rows.Add(null, dsDes.Tables[0].Rows[i]["Designation_Code"].ToString());
                }
            }

            //string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
            SqlConnection con = new SqlConnection(strConn);
            con.Open();
            SqlCommand cmd = new SqlCommand("Campaign_dr_Visit_Dump_temp2_hq_AMR", con);//Campaign_dr_Visit_Dump//Campaign_dr_Visit_Dump_temp2//sujee
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Div_Code", div_code);
            cmd.Parameters.AddWithValue("@Msf_code", sfcod);
            cmd.Parameters.AddWithValue("@cMnth", Convert.ToInt32(smnth));
            cmd.Parameters.AddWithValue("@cYr", Convert.ToInt32(syear));
            cmd.Parameters.AddWithValue("@dtdes", dtSpec);

            cmd.CommandTimeout = 8000;
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataSet ds = new DataSet();
            SalesForce sf = new SalesForce();
            da.Fill(ds);
            ds.Tables[0].Columns.Remove("listeddrcode");
            ds.Tables[0].Columns.Remove("sf_code");
            ds.Tables[0].Columns.Remove("sf_code1");
            ds.Tables[0].Columns.Remove("listeddrcode1");
            ds.Tables[0].Columns.Remove("Doc_code");
            ds.Tables[0].Columns.Remove("Trans_Detail_Info_Code");
            ds.Tables[0].Columns.Remove("Territory_code");
            dt = ds.Tables[0];
            con.Close();
            int countRow = dt.Rows.Count;
            int countCol = dt.Columns.Count;

            for (int iCol = 0; iCol < countCol; iCol++)
            {
                DataColumn col = dt.Columns[iCol];
                if (col.ColumnName != "sno" && col.ColumnName != "sf_name" && col.ColumnName != "ListedDr_Name" && col.ColumnName != "Cat" && col.ColumnName != "Spec" && col.ColumnName != "Camp" && col.ColumnName != "Rcpa Potential" && col.ColumnName != "Rcpa Yield" && col.ColumnName != "Joint Work" && col.ColumnName != "Territory_code" && col.ColumnName != "sf_HQ" && col.ColumnName != "HQ Type" && col.ColumnName != "sf_Designation" && col.ColumnName != "Emp Code" && col.ColumnName != "Doctor mobile No" && col.ColumnName != "Input Given Date" && col.ColumnName != "Input Name" && col.ColumnName != "Input Qty" && col.ColumnName != "State Name" && col.ColumnName != "Qualification")
                {
                    if (col.ColumnName == "0_0_AAT")
                    {
                        dt.Columns[iCol].ColumnName = "MR Visit Count";
                        dt.AcceptChanges();
                    }
                    else if (col.ColumnName == "0_0_ABT")
                    {
                        dt.Columns[iCol].ColumnName = "MR Visit Date";
                        dt.AcceptChanges();
                    }
                    else if (col.ColumnName.Contains("HQ"))
                    {
                        string[] dess_HQ = col.ColumnName.Split('_');
                        string des_code_HQ = dess_HQ[2].Trim().ToString();

                        dt.Columns[iCol].ColumnName = des_code_HQ;
                        dt.AcceptChanges();
                    }
                    else
                    {
                        //  des_code = col.ColumnName.Split('_').Last();
                        string[] dess = col.ColumnName.Split('_');
                        des_code = dess[1].Trim().ToString();
                        Design des = new Design();
                        DataSet dsdes = new DataSet();
                        dsdes = des.getDesig_graph(des_code, div_code);
                        Boolean columnExists = dt.Columns.Contains(dsdes.Tables[0].Rows[0]["Designation_Short_Name"].ToString() + " Visit Count");
                        if (columnExists == true)
                        {
                            dt.Columns[iCol].ColumnName = dsdes.Tables[0].Rows[0]["Designation_Short_Name"].ToString() + " Visit Date";
                        }
                        else
                        {
                            dt.Columns[iCol].ColumnName = dsdes.Tables[0].Rows[0]["Designation_Short_Name"].ToString() + " Visit Count";
                        }
                        dt.AcceptChanges();
                    }
                }
            }
            var wbook = new XLWorkbook();
            var ws = wbook.Worksheets.Add("tab1");
            ws.Cell(1, 1).InsertTable(dt);

            sentmail(wbook, "Campaign Doctors view", Tomailid, Ccmailid);
        }
        catch (Exception e)
        {
            Log("Request error: Campaign Doctors view " + div_code + "__" + e.Message);
        }
    }
    protected void TPDumprepo(string div_code, string smnth, string syear, string Report_Name, string Tomailid, string Ccmailid, string smnthnam, string sfcod)
    {
        try
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            System.Data.DataTable dts = new System.Data.DataTable();
            //string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
            SqlConnection con = new SqlConnection(strConn);
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_TP_DUMP_2_AMR", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Div_Code", div_code);
            cmd.Parameters.AddWithValue("@Msf_code", sfcod);
            //cmd.Parameters.AddWithValue("@Mode", ddlMode.SelectedValue);
            cmd.Parameters.AddWithValue("@Month", smnth);
            cmd.Parameters.AddWithValue("@Year", syear);

            cmd.CommandTimeout = 8000;
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataSet ds = new DataSet();
            SalesForce sf = new SalesForce();
            da.Fill(ds);
            //ds.Tables[0].Columns.Remove("ListedDrCode");
            ds.Tables[0].Columns.Remove("Sf_Code");
            ds.Tables[1].Columns.Remove("Sf_Code");


            dt = ds.Tables[0];
            dts = ds.Tables[1];
            con.Close();

            ClosedXML.Excel.XLWorkbook wbook = new ClosedXML.Excel.XLWorkbook();
            var ws = wbook.Worksheets.Add(dt, "MR");
            ws.Row(1).InsertRowsAbove(1);
            ws.Cell(1, 1).Value = "Tp Dump (  " + smnthnam + "-" + syear + " )";
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Font.FontSize = 15;
            //  ws.Cell(1, 1).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightPink;
            ws.Row(1).Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
            ws.Range("A1:N1").Row(1).Merge();

            //ClosedXML.Excel.XLWorkbook wbook = new ClosedXML.Excel.XLWorkbook();
            ws = wbook.Worksheets.Add(dts, "MGR");
            ws.Row(1).InsertRowsAbove(1);
            ws.Cell(1, 1).Value = "Tp Dump (  " + smnthnam + "-" + syear + " )";
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Font.FontSize = 15;
            //  ws.Cell(1, 1).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightPink;
            ws.Row(1).Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
            ws.Range("A1:N1").Row(1).Merge();
            sentmail(wbook, "Tp at a Glance View", Tomailid, Ccmailid);
        }
        catch (Exception e)
        {
            Log("Request error: Tp at a Glance View " + div_code + "__" + e.Message);
        }
    }
    protected void DCRAnlyDumprepo(string div_code, string smnth, string syear, string Report_Name, string Tomailid, string Ccmailid, string fdat, string sfcod)
    {
        try
        {

            int dayone = 1;
            //string dd = fdat;
            System.Data.DataTable dtDays = new System.Data.DataTable();
            dtDays.Columns.Add("INX", typeof(int)).AutoIncrement = true;
            dtDays.Columns["INX"].AutoIncrementSeed = 1;
            dtDays.Columns["INX"].AutoIncrementStep = 1;
            dtDays.Columns.Add("Dayss", typeof(string));

            //int numRows = Convert.ToInt32(fdat);
            int numRows = DateTime.DaysInMonth(Convert.ToInt32(syear), Convert.ToInt32(smnth));
            for (int i = 1; i <= numRows; i++)
            {
                DataRow row = dtDays.NewRow();
                row["Dayss"] = i.ToString();
                dtDays.Rows.Add(row);
            }

            int days = DateTime.DaysInMonth(Convert.ToInt32(syear), Convert.ToInt32(smnth));

            string from = smnth.ToString() + '/' + dayone.ToString() + '/' + syear.ToString();
            string to = smnth.ToString() + '/' + days.ToString() + '/' + syear.ToString();
            //string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
            SqlConnection con = new SqlConnection(strConn);
            con.Open();
            SqlCommand cmd = new SqlCommand("DCR_Analys_Dump_AMR", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Div_Code", div_code);
            cmd.Parameters.AddWithValue("@sf_code", sfcod);
            cmd.Parameters.AddWithValue("@from_date", from);
            cmd.Parameters.AddWithValue("@to_date", to);
            cmd.Parameters.AddWithValue("@vacant", "1");
            cmd.Parameters.AddWithValue("@dtDays", dtDays);
            cmd.CommandTimeout = 8000;
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataSet ds = new DataSet();
            SalesForce sf = new SalesForce();
            da.Fill(ds);
            dt = ds.Tables[0];

            con.Close();
            var wbook = new XLWorkbook();
            var ws = wbook.Worksheets.Add("tab1");
            ws.Cell(1, 1).InsertTable(dt);
            sentmail(wbook, "DCR Analysis View", Tomailid, Ccmailid);
        }
        catch (Exception e)
        {
            Log("Request error: DCR Analysis View " + div_code + "__" + e.Message);
        }
    }
    protected void sentmail(XLWorkbook wbook, string Report_Name, string Tomailid, string Ccmailid)
    {
        //string smnthnam = "sept";
        //string modename = "Daily";
        //string syear = "2024";
        if (Subjctmail == "") { Subjctmail = " --- " + Report_Name + " " + modename + " From SANeForce... ---"; }
        if (bodymail == "") { bodymail = "Sir/Madam , <br/> Here with we have attached " + Report_Name + " " + modename + " for " + smnthnam + " - " + syear + " <br/><br/> Thanking You...<br/><br/> Regards<br/><br/><b>SANeFORCE.</b> <br/>"; }

        using (MemoryStream memoryStream = new MemoryStream())
        {
            wbook.SaveAs(memoryStream);

            memoryStream.Position = 0;


            MailMessage mail = new MailMessage();
            mail.To.Add(Tomailid);
            if (Ccmailid != "") { mail.CC.Add(Ccmailid); }
            mail.From = new MailAddress("customercare@saneforce.com", "SANeForce");
            //string smtpServer = "smtp.cloudzimail.com";
            //int smtpPort = 587;
            //string smtpUsername = "mobileapp@themismedicare.com";
            //string smtpPassword = "Ho@220823";
            SmtpClient smtp = new SmtpClient("smtp.sendgrid.net", 25);
            //smtp.Credentials = new System.Net.NetworkCredential("apikey", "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");
            smtp.Credentials = new System.Net.NetworkCredential("apikey", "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");
            smtp.EnableSsl = false;
            string currentMonthName = DateTime.Now.ToString("MMMM");
            //MailMessage mail = new MailMessage();
            mail.Subject = Subjctmail;
            mail.Body += bodymail.Replace("\n", "<br/>");
            mail.IsBodyHtml = true;
            mail.Attachments.Add(new Attachment(memoryStream, "" + Report_Name + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"));

            //SmtpClient smtp = new SmtpClient(smtpServer, smtpPort);
            //smtp.Credentials = new System.Net.NetworkCredential(smtpUsername, smtpPassword);
            //smtp.EnableSsl = true;
            try
            {
                smtp.Send(mail);
                //Page.RegisterStartupScript("UserMsg", "<script>alert('Successfully Send...')</script>");
                Log1("Successfully Send... to---["+ Tomailid + "] ---CC---["+ Ccmailid +"]  at time from  ["+ Datetimer +"]  to  ["+ DateTime.Now.ToString()+"]");
            }
            catch (Exception ex)
            {
                Exception ex2 = ex;
                string errorMessage = string.Empty;
                Log(ex.Message);
                while (ex2 != null)
                {
                    errorMessage += ex2.ToString();
                    ex2 = ex2.InnerException;
                }
                //Page.RegisterStartupScript("UserMsg", "<script>alert('Sending Failed...')</script>");
            }
        }
    }
    public static void Log(string logMessage)
    {
        using (StreamWriter w = File.AppendText(HttpContext.Current.Server.MapPath("/DCR") + "/log_autorepo/log_3_" + DateTime.Today.ToString("yyy_MM_dd") + ".txt"))
        {
            w.WriteLine("Log Entry :{0} {1} {2}", DateTime.Now.ToLongDateString(), DateTime.Now.ToLongTimeString(), logMessage);
            w.WriteLine("-------------------------------");
        }
    }
    public static void Log1(string logMessage)
    {
        using (StreamWriter w = File.AppendText(HttpContext.Current.Server.MapPath("/DCR") + "/log_autorepo/log_2_" + DateTime.Today.ToString("yyy_MM_dd") + ".txt"))
        {
            w.WriteLine("Log Entry :{0} {1} {2}", DateTime.Now.ToLongDateString(), DateTime.Now.ToLongTimeString(), logMessage);
            w.WriteLine("-------------------------------");
        }
    }
}

public class Design
{
    public DataSet getDesig_graph(string Designation_Code, string div_code)
    {
        DB_EReporting db_ER = new DB_EReporting();

        DataSet dsDesig = null;
        string strQry = " SELECT Designation_Code,Designation_Short_Name " +
                 " FROM Mas_SF_Designation " +
                 " WHERE Designation_Code in (" + Designation_Code + ") and Designation_Active_Flag=0 and Division_code='" + div_code + "'";

        try
        {
            dsDesig = db_ER.Exec_DataSet(strQry);
        }
        catch (Exception ex)
        {
            Log("getDesig_graph " + "Request error: " + ex.Message);
        }
        return dsDesig;
    }
    public DataSet getDesignationEd(string Designation_Code, string div_code)
    {
        DB_EReporting db_ER = new DB_EReporting();

        DataSet dsDesignation = null;
        string strQry = "Select Designation_Short_Name, Designation_Name,Designation_Code, Desig_Color, Type, Division_Code," +
                  " (select COUNT(s.Designation_Code) from Mas_Salesforce_two S where Designation_Code=S.Designation_Code and Designation_Code='" + Designation_Code + "' ) as sf_count " +
                  " From Mas_SF_Designation" +
                  " where Designation_Code='" + Designation_Code + "' and Designation_Active_Flag = 0 and Division_Code='" + div_code + "'" +
                  "ORDER BY 2";
        try
        {
            dsDesignation = db_ER.Exec_DataSet(strQry);
        }
        catch (Exception ex)
        {
            Log("getDesignationEd " + "Request error: " + ex.Message);
        }
        return dsDesignation;
    }
    public static void Log(string logMessage)
    {
        using (StreamWriter w = File.AppendText(HttpContext.Current.Server.MapPath("/DCR") + "/log_autorepo/log2" + DateTime.Today.ToString("yyy_MM_dd") + ".txt"))
        {
            w.WriteLine("Log Entry :{0} {1} {2}", DateTime.Now.ToLongDateString(), DateTime.Now.ToLongTimeString(), logMessage);
            w.WriteLine("-------------------------------");
        }
    }
}