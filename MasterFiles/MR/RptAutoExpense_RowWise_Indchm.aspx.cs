using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data;
using System.Collections;
using System.Configuration;
using Bus_EReport;
using System.Data.SqlClient;
using System.Globalization;
public partial class MasterFiles_MR_RptAutoExpense : System.Web.UI.Page
{

    bool isSavedPage = false;
    bool isEmpty = true;
    string strFileDateTime = string.Empty;
    string sfcode = string.Empty;
    string divcode = string.Empty;
    DataSet expenseDataset = null;
    DataSet placeDataset = null;
    DataSet AliasplaceDataset = null;
    DataTable HillStationPlaces = null;
    double otherExpAmnttot = 0;
    int typ = 0;
    double TotZom = 0;
    double TotZom1 = 0;
    DataSet dsparam = null;
    string frmToPls = string.Empty;
    ArrayList pList = new ArrayList();
    ArrayList pList1 = new ArrayList();
    string home = string.Empty;
    DataSet dsWrktype = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        sfcode = Convert.ToString(Session["Sf_Code"]);
        divcode = Convert.ToString(Session["div_code"]);
        sfCode.Value = sfcode;
        divCode.Value = divcode;
        //grdExpMain.Columns[0].Visible = true;
        //grdExpMain.Columns[1].Visible = false;

        if (Request.QueryString["home"] != null)
        {
            home = Request.QueryString["home"].ToString();
        }
        if (!IsPostBack)
        {
            GetMyMonthList();
            bind_year_ddl();

        }
        if (Request.QueryString["type"] != null)
        {
            //mainDiv.Style.Remove("background-color");
            //heading.Visible = true;
            string mon = Request.QueryString["mon"].ToString();
            string yr = Request.QueryString["year"].ToString();
            sfcode = Request.QueryString["sf_code"].ToString();
            monthId.SelectedValue = mon;
            yearID.SelectedValue = yr;


            //menu1.Visible = false;
            btnBack.Visible = false;
            //menuId.Visible = false;
            //heading.Visible = true;
            //twdid.Visible = true;
            //misExp.Visible = true;
            //grdExpMain.Visible = true;

            btnSubmit_Click(btnSubmit, null);
        }
    }



    public void GetMyMonthList()
    {
        DateTime month = Convert.ToDateTime("1/1/2012");
        for (int i = 0; i < 12; i++)
        {
            DateTime nextMonth = month.AddMonths(i);
            ListItem list = new ListItem();
            list.Text = nextMonth.ToString("MMMM");
            list.Value = nextMonth.Month.ToString();
            monthId.Items.Add(list);
        }
        monthId.Items.Insert(0, new ListItem("  Select Month  ", "0"));
    }

    private void bind_year_ddl()
    {
        int year = (System.DateTime.Now.Year);
        for (int intCount = 2019; intCount <= year + 1; intCount++)
        {
            yearID.Items.Add(intCount.ToString());
        }
        yearID.Items.Insert(0, new ListItem("  Select Year  ", "0"));
    }
    private string getDisplayToPlaces(string places)
    {
        string distinctValues = "";
        if (null != places && places != "")
        {
            String[] iteams = places.Split(',');
            var distSet = new HashSet<String>(iteams);
            int counter = 0;
            foreach (string p in distSet)
            {
                string p1 = p.Substring(0, p.LastIndexOf('('));

                if (distinctValues != "")
                {
                    if ((counter % 2) == 0)
                        distinctValues = distinctValues + "," + p1;
                    else
                        distinctValues = distinctValues + "," + p1;
                }
                else
                    distinctValues = p1;


                counter++;

            }
        }
        return distinctValues;
    }
    private string getDisplayPlaceOfWork(string places)
    {
        string distinctValues = "";
        if (null != places && places != "")
        {
            String[] iteams = places.Split(',');
            var distSet = new HashSet<String>(iteams);
            int counter = 0;
            foreach (string p in distSet)
            {
                int startInx = p.LastIndexOf('(');
                int endInx = p.LastIndexOf(')') + 1;
                string type = p.Substring(startInx, endInx - startInx);
                string p1 = p.Substring(0, p.LastIndexOf('(')) + "<span style=\"background-color:yellow\">" + type + "</span>";

                if (distinctValues != "")
                {
                    if ((counter % 2) == 0)
                        //distinctValues = distinctValues + p1;
                        distinctValues = distinctValues + "," + p1;
                    else
                        distinctValues = distinctValues + "," + p1;

                }
                else
                    distinctValues = p1;

                counter++;
            }
        }
        return distinctValues;
    }

    private string getDistinctPlaces(string places)
    {
        string distinctValues = "";
        if (null != places && places != "")
        {
            String[] iteams = places.Split(',');
            var distSet = new HashSet<String>(iteams);
            foreach (string p in distSet)
            {
                if (distinctValues != "")
                    distinctValues = distinctValues + "," + p;
                else
                    distinctValues = p;
            }
        }
        return distinctValues;
    }
    private string getOSPlace(string places)
    {
        if (null != places && places != "")
        {

            String[] iteams = places.Split(',');
            foreach (string i in iteams)
            {
                if (i.Contains("(OS") && !i.Contains("(OS-EX"))
                {
                    return "'" + i.Substring(0, i.LastIndexOf('(')) + "'";
                }
            }
        }
        return "''";
    }
    private string getOSEXPlace(string places)
    {
        if (null != places && places != "")
        {

            String[] iteams = places.Split(',');
            foreach (string i in iteams)
            {
                if (!i.Contains("(OS)") && i.Contains("(OS-EX"))
                {
                    return "'" + i.Substring(0, i.LastIndexOf('(')) + "'";
                }
            }
        }
        return "''";
    }
    private string getDistinctPlacesQry(string places)
    {

        HashSet<string> temp = new HashSet<string>();
        String[] iteams = places.Split(',');
        ArrayList list = new ArrayList();

        foreach (string i in iteams)
        {
            if (i.Contains("(OS") && !i.Contains("(OS-EX"))
            {

            }
            else
            {
                list.Add(i);
            }

        }
        //var distSet = new HashSet<String>(iteams);
        string distinctValues = "";
        foreach (string p in list)
        {
            string p1 = p.Substring(0, p.LastIndexOf('('));
            if (distinctValues != "")
                distinctValues = distinctValues + ",'" + p1 + "'";
            else
                distinctValues = "'" + distinctValues + p1 + "'";
        }

        return distinctValues;
    }
    private string getSingleOsDistinctPlacesQry(string places)
    {

        HashSet<string> temp = new HashSet<string>();
        String[] iteams = places.Split(',');

        var distSet = new HashSet<String>(iteams);
        string distinctValues = "'";
        foreach (string p in distSet)
        {
            string p1 = p.Substring(0, p.LastIndexOf('('));
            if (distinctValues != "'")
                distinctValues = distinctValues + ",'" + p1 + "'";
            else
                distinctValues = distinctValues + p1 + "'";
        }

        return distinctValues.Replace("<span style=\"background-color:yellow\">", "");
    }
    private string getDisplayRemoveHQPlaces(string places)
    {
        string distinctValues = "";
        if (null != places && places != "")
        {
            String[] iteams = places.Split(',');
            var distSet = new HashSet<String>(iteams);
            int counter = 0;
            foreach (string p in distSet)
            {
                if (p.Contains("(EX") || p.Contains("(OS") || p.Contains("(OS-EX"))
                {

                    string p1 = p.Substring(0, p.IndexOf('('));

                    if (distinctValues != "")
                    {
                        if ((counter % 2) == 0)
                            distinctValues = distinctValues + "," + p1;
                        else
                            distinctValues = distinctValues + "," + p1;
                    }
                    else
                        distinctValues = p1;


                    counter++;
                }
            }
        }
        return distinctValues;
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        //mainDiv.Visible = false;
        //System.Threading.Thread.Sleep(time);
        //_css = "removeMainDiv";
        Response.Redirect("RptAutoExpense_RowWise_Indchm.aspx");
        mainDiv.Style.Remove("background-color");
        //mainDiv.Attributes.Add("class", mainDiv.Attributes["class"].Replace("mainDiv", "removeMainDiv"));
    }
    double fare = 0;
    double rangeFare2 = 0;
    int range2 = 0;
    String rangeType2 = "Consolidated";
    double rangeFare = 0;
    int range = 0;
    String rangeType = "Consolidated";

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            mainDiv.Style.Value = "background-color:white;padding:0 100px 100px";
            Distance_calculation_Plus_Indchm Exp = new Distance_calculation_Plus_Indchm();
            DataTable ds = Exp.getFieldForce(divcode, sfcode);
            DataTable owt = Exp.getotherWorkType(divcode);
            DataTable ofwt = Exp.getotherFieldWorkType(divcode);
            DataTable ofwtexos = Exp.getotherFieldWorkTypeEXOS(divcode);
            DataTable wt = Exp.getwrktyp(divcode);
            menuId.Visible = false;
            heading.Visible = true;
            twdid.Visible = true;
            mnthtxtId.InnerHtml = monthId.SelectedItem.ToString();
            yrtxtId.InnerHtml = yearID.SelectedValue.ToString();
            fieldforceId.InnerHtml = "Fieldforce Name :" + ds.Rows[0]["sf"].ToString();
            doj.InnerHtml = "DOJ :" + ds.Rows[0]["doj"].ToString();
            empId.InnerHtml = "Employee Code :" + ds.Rows[0]["Employee_Id"].ToString();
            double totalAllowance = 0;
            double salesobject = 0;
            double totalDistance = 0;
            double totalFare = 0;
            double grandTotal = 0;
            double totaddexp = 0;
            otherExpAmnttot = 0;
            DataTable TD = Exp.TWD(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
            twd.InnerHtml = TD.Rows[0]["cnt"].ToString();
            DataTable FW = Exp.FW(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
            fw.InnerHtml = FW.Rows[0]["cnt"].ToString();
            DataTable HQ = Exp.THQ(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
            hhq.InnerHtml = HQ.Rows[0]["cnt"].ToString();
            DataTable EX = Exp.TEX(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
            eex.InnerHtml = EX.Rows[0]["cnt"].ToString();
            DataTable OS = Exp.TOS(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
            oos.InnerHtml = OS.Rows[0]["cnt"].ToString();
            DataTable drsmet = Exp.Drsmet(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
            met.InnerHtml = drsmet.Rows[0]["metcnt"].ToString();
            made.InnerHtml = drsmet.Rows[0]["madecnt"].ToString();
            cavg.InnerHtml = drsmet.Rows[0]["calavg"].ToString();

            
            DataTable otherExpTable = Exp.getOthrExp(divcode);




            Distance_calculation_Plus_Indchm dsCa = new Distance_calculation_Plus_Indchm();
            DataSet dsFileName = new DataSet();
            dsFileName = dsCa.getFileNamePath(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());

            if (dsFileName.Tables[0].Rows.Count > 0)
            {
                if (dsFileName.Tables[0].Rows[0][0].ToString() != "" && dsFileName.Tables[0].Rows[0]["sndhqfl"].ToString() != "0")
                {
                    divLinkattach.Visible = true;

                    aTagAttach.HRef = "~/" + dsFileName.Tables[0].Rows[0]["File_Path"].ToString();
                    string[] str = dsFileName.Tables[0].Rows[0]["File_Path"].ToString().Split('/');
                    lblViewAttach.Text = "Bills Download Here";
                }
                else
                {
                    //lnkAttachment.Visible = false;
                    //lbFileDel.Visible = false;
                    //divAttach.Visible = false;
                    //dvPage.Visible = false;
                    //divAttach.Visible = false;
                    dvPage.Visible = true;
                    divAttach.Visible = true;
                }
            }
            else
            {
                dvPage.Visible = true;
                divAttach.Visible = true;
            }
            string dt3 = ds.Rows[0]["sf_joining_date"].ToString();
            if (Exp.headRecordExist(monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString(), sfcode, dt3))
            {

                //grdExpMain.Columns[0].Visible = true;
                //grdExpMain.Columns[1].Visible = false;

                //DataTable zoomExpTable = new DataTable();
                //zoomExpTable.Columns.Add("dt");
                //zoomExpTable.Columns.Add("Expense_Parameter_name");
                //zoomExpTable.Columns.Add("addamt");
                //zoomExpTable.Columns.Add("Minusamt");
                //zoomExpTable.Columns.Add("Total");

                //DataTable zoomParamsAmnt = Exp.zoomParamAmt(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());

                //if (zoomParamsAmnt.Rows.Count > 0)
                //{
                //    for (int i = 0; i < zoomParamsAmnt.Rows.Count; i++)
                //    {

                //        zoomExpTable.Rows.Add();

                //        zoomExpTable.Rows[zoomExpTable.Rows.Count - 1]["dt"] = zoomParamsAmnt.Rows[i]["dt"];
                //        zoomExpTable.Rows[zoomExpTable.Rows.Count - 1]["Expense_Parameter_name"] = zoomParamsAmnt.Rows[i]["Expense_Parameter_name"];
                //        zoomExpTable.Rows[zoomExpTable.Rows.Count - 1]["addamt"] = zoomParamsAmnt.Rows[i]["addamt"] == "" ? "0" : zoomParamsAmnt.Rows[i]["addamt"];
                //        zoomExpTable.Rows[zoomExpTable.Rows.Count - 1]["Minusamt"] = zoomParamsAmnt.Rows[i]["Minusamt"] == "" ? "0" : zoomParamsAmnt.Rows[i]["Minusamt"];
                //        zoomExpTable.Rows[zoomExpTable.Rows.Count - 1]["Total"] = zoomParamsAmnt.Rows[i]["Total"] == "" ? "0" : zoomParamsAmnt.Rows[i]["Total"];

                //    }
                //    Grdzoom.DataSource = zoomExpTable;
                //    Grdzoom.DataBind();
                //}
                DataTable t1 = null;
                DataTable headR1 = Exp.getHeadRecord(monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString(), sfcode, dt3);
                placeDataset = Exp.getPlace(divcode, sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
                DataTable t2 = placeDataset.Tables[0];
                if (headR1.Rows[0]["Status"].ToString() == "0")
                {
                    t1 = Exp.getSavedRecord_Draft(monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString(), sfcode);
                    foreach (DataRow row in t1.Rows)
                    {




                        //String filter = "Activity_Date='" + row["Activity_Date"].ToString() + "'";
                        //DataRow[] rows = t2.Select(filter);
                        //foreach (DataRow r in rows)
                        //{

                        //    if (row["Territory_Name"] != null && row["Territory_Name"].ToString() != "")
                        //    {
                        //        row["Territory_Name"] = row["Territory_Name"].ToString() + "," + r["Territory_Name"] + "(" + r["Territory_Cat"].ToString() + "-" + r["cnt"].ToString() + ")";
                        //    }
                        //    else
                        //    {
                        //        row["Territory_Name"] = r["Territory_Name"] + "(" + r["Territory_Cat"].ToString() + "-" + r["cnt"].ToString() + ")";
                        //    }


                        //}
                        // row["Territory_Name"] = getDisplayPlaceOfWork(row["Territory_Name"].ToString());



                        //if (row["Worktype_Name_B"].ToString().Equals("Weekly Off") || row["Worktype_Name_B"].ToString().Equals("Holiday"))
                        //{

                        //    row["theDayName"] = "<span style='background-color:#FFE2D5'>" + row["theDayName"].ToString() + "</span>";
                        //}

                    }
                    for (int i = 0; i < t1.Rows.Count; i++)
                    {
                        try
                        {


                            int prevIndex = (i == 0 ? i : i - 1);
                            int nextIndex = (i == t1.Rows.Count - 1 ? i : i + 1);
                            DataRow currRow = t1.Rows[i];
                            DataRow prevRow = t1.Rows[prevIndex];
                            DataRow nextRow = t1.Rows[nextIndex];

                            // currRow["Territory_Name"] = getDisplayPlaceOfWork(currRow["Territory_Name"].ToString());


                            if (currRow["Activity_Date"].ToString() == null || currRow["Activity_Date"].ToString() == "")
                            {
                                currRow["Allowance"] = totalAllowance;
                                currRow["Distance"] = totalDistance;
                                currRow["Fare"] = totalFare;
                                currRow["sales_objective_KSH"] = salesobject;
                                currRow["Total"] = grandTotal;
                            }
                            if (currRow["Worktype_Name_B"].ToString().Equals("Weekly Off") || currRow["Worktype_Name_B"].ToString().Equals("Holiday"))
                            {
                                // currRow["Adate"] = "<span style='background-color:#FFE2D5'>" + currRow["Adate"].ToString() + "</span>";
                                currRow["theDayName"] = "<span style='background-color:#FFE2D5'>" + currRow["theDayName"].ToString() + "</span>";
                            }




                        }
                        catch (Exception ex1)
                        {
                            Console.WriteLine("Exception Type: {0}", ex1.GetType());
                            Console.WriteLine("  Message: {0}", ex1.Message);
                        }

                    }
                }
                else
                {
                    t1 = Exp.getSavedRecord(monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString(), sfcode, dt3);
                }

                foreach (DataRow row in t1.Rows)
                {
                    totalAllowance = totalAllowance + Convert.ToDouble(row["Allowance"].ToString());
                    salesobject= salesobject+ Convert.ToDouble(row["sales_objective_KSH"].ToString());
                    totalDistance = totalDistance + Convert.ToDouble(row["Distance"].ToString());
                    totalFare = totalFare + Convert.ToDouble(row["Fare"].ToString());
                    totaddexp = totaddexp + Convert.ToDouble(row["rw_amount"].ToString());
                    grandTotal = grandTotal + Convert.ToDouble(row["Total"].ToString());
                    String filter = "Work_Type_Name='" + row["Worktype_Name_B"].ToString() + "'";
                    if (frmTovalues.Value == "")
                        frmTovalues.Value = row["frmTovalues"].ToString();

                    else
                        frmTovalues.Value = frmTovalues.Value + "#" + row["frmTovalues"].ToString();

                }
                t1.Rows.Add();
                t1.Rows[t1.Rows.Count - 1]["Allowance"] = totalAllowance;
                t1.Rows[t1.Rows.Count - 1]["sales_objective_KSH"] = salesobject;
                t1.Rows[t1.Rows.Count - 1]["Distance"] = totalDistance;
                t1.Rows[t1.Rows.Count - 1]["Fare"] = totalFare;
                t1.Rows[t1.Rows.Count - 1]["rw_amount"] = totaddexp;
                t1.Rows[t1.Rows.Count - 1]["Total"] = grandTotal;


                misExp.Visible = true;
                grdExpMain.Visible = true;
                grdExpMain.DataSource = t1;
                grdExpMain.DataBind();
                //if (!isEmpty)
                //{
                generateOtherExpControls(Exp);
                //}
                //else
                //{
                //generateOtherExpListData(otherExpTable);
                //}

                DataTable headR = Exp.getHeadRecord(monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString(), sfcode, dt3);
                if (headR.Rows[0]["Status"].ToString() == "1" || headR.Rows[0]["Status"].ToString() == "7" || headR.Rows[0]["Status"].ToString() == "8")
                {
                    btnSave.Visible = false;
                    btnDrftSave.Visible = false;
                    messageId.Visible = true;
                    messageId.Text = "Expense yet to proccess";
                    if (dsFileName.Tables[0].Rows[0][0].ToString() != "")
                    {
                        divLinkattach.Visible = true;
                        aTagAttach.HRef = "~/" + dsFileName.Tables[0].Rows[0]["File_Path"].ToString();
                        string[] str = dsFileName.Tables[0].Rows[0]["File_Path"].ToString().Split('/');
                        lblViewAttach.Text = "Bills Download Here";
                        dvPage.Visible = false;
                        divAttach.Visible = false;
                    }
                    else
                    {
                        lnkAttachment.Visible = false;
                        lbFileDel.Visible = false;
                        divAttach.Visible = false;
                    }
                }
                else if (headR.Rows[0]["Status"].ToString() == "2")
                {
                    messageId.Visible = true;
                    messageId.Text = "Expense proccessed";
                    btnSave.Visible = false;
                    btnDrftSave.Visible = false;

                    if (dsFileName.Tables[0].Rows[0][0].ToString() != "")
                    {
                        divLinkattach.Visible = true;
                        aTagAttach.HRef = "~/" + dsFileName.Tables[0].Rows[0]["File_Path"].ToString();
                        string[] str = dsFileName.Tables[0].Rows[0]["File_Path"].ToString().Split('/');
                        lblViewAttach.Text = "Bills Download Here";
                        dvPage.Visible = false;
                        divAttach.Visible = false;
                    }
                    else
                    {
                        lnkAttachment.Visible = false;
                        lbFileDel.Visible = false;
                        divAttach.Visible = false;
                    }
                }
                else
                {
                    messageId.Visible = false;

                }




            }
            else
            {


                //DataSet dsExDist = null;
                //DataSet dsleavetyp = null;
                //DataSet dsExPlaces = null;
                expenseDataset = Exp.getExpense_Alldates(monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());

                //dsleavetyp = Exp.getleaveTyp(monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString(), sfcode);
                //DataTable leavtyp = dsleavetyp.Tables[0];
                Dictionary<String, String> allowValues = new Dictionary<String, String>();


                DataTable t1 = expenseDataset.Tables[0];
                //DataTable t2 = placeDataset.Tables[0];
                if (t1.Rows.Count <= 0)
                {
                    btnSave.Visible = false;
                    btnDrftSave.Visible = false;
                }

                t1.Columns.Add("PrevType");
                t1.Columns.Add("NextType");
                t1.Columns.Add("Allowance");
                t1.Columns.Add("Distance");
                t1.Columns.Add("From_place");
                t1.Columns.Add("To_place");
                t1.Columns.Add("Fare");
                t1.Columns.Add("Total");
                t1.Columns.Add("chemist_calls");
                t1.Columns.Add("doctor_calls");
                t1.Columns.Add("sales_objective_KSH");
                t1.Columns.Add("catTemp");
                t1.Columns.Add("temtyp");
                t1.Columns.Add("rw_amount");
                t1.Columns.Add("rw_rmks");
                t1.Columns.Add("PrevPlace");
                t1.Columns.Add("NextPlace");

                t1.Columns.Add("PrevWtype");
                t1.Columns.Add("NextWtype");

                t1.Rows.Add();

                for (int i = 0; i < t1.Rows.Count; i++)
                {
                    try
                    {


                        int prevIndex = (i == 0 ? i : i - 1);
                        int nextIndex = (i == t1.Rows.Count - 1 ? i : i + 1);
                        DataRow currRow = t1.Rows[i];
                        DataRow prevRow = t1.Rows[prevIndex];
                        DataRow nextRow = t1.Rows[nextIndex];

                        //currRow["Territory_Name"] = getDisplayPlaceOfWork(currRow["Territory_Name"].ToString());


                        if (currRow["Activity_Date"].ToString() == null || currRow["Activity_Date"].ToString() == "")
                        {
                            currRow["Allowance"] = totalAllowance;
                            currRow["Distance"] = totalDistance;
                            currRow["cFare"] = totalFare;
                            currRow["Total"] = grandTotal;
                        }
                        if (currRow["Worktype_Name_B"].ToString().Equals("Weekly Off") || currRow["Worktype_Name_B"].ToString().Equals("Holiday"))
                        {
                            // currRow["Adate"] = "<span style='background-color:#FFE2D5'>" + currRow["Adate"].ToString() + "</span>";
                            currRow["theDayName"] = "<span style='background-color:#FFE2D5'>" + currRow["theDayName"].ToString() + "</span>";
                        }




                    }
                    catch (Exception ex1)
                    {
                        Console.WriteLine("Exception Type: {0}", ex1.GetType());
                        Console.WriteLine("  Message: {0}", ex1.Message);
                    }

                }


                misExp.Visible = true;
                grdExpMain.Visible = true;
                grdExpMain.DataSource = t1;
                grdExpMain.DataBind();
                generateOtherExpListData(otherExpTable);

            }

            DataTable customExpTable = new DataTable();
            customExpTable.Columns.Add("Expense_Parameter_Name");
            customExpTable.Columns.Add("amount");
            customExpTable.Columns.Add("Expense_Parameter_Code");

            //DataTable expParamsAmnt = Exp.getExpParamAmt(sfcode, divcode);
            customExpTable.Columns.Add("pro_Rate");

            DataTable expParamsAmnt = Exp.sp_Get_Fixed_expense(divcode, sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
            DataTable expDCRjoining = Exp.sp_DCRjoining(divcode, sfcode, dt3, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
            double otherExAmnt = 0;
            double twdys = 0;
            if (expParamsAmnt.Rows.Count > 0)
            {
                for (int i = 0; i < expParamsAmnt.Rows.Count; i++)
                {
                    string colName = "Fixed_Column" + (i + 1);
                    string prt = "pr" + (i + 1);
                    string fcdt = "fc" + (i + 1);
                    if (expParamsAmnt.Rows[i][colName].ToString() != "" && expDCRjoining.Rows.Count > 0)
                    {
                        //otherExAmnt = otherExAmnt + Convert.ToDouble(expParamsAmnt.Rows[i][colName].ToString());
                        twdys = Convert.ToDouble(expParamsAmnt.Rows[i]["cnt"].ToString());
                        otherExAmnt = otherExAmnt + Convert.ToDouble(expParamsAmnt.Rows[i][prt].ToString());
                    }
                    else
                    {
                        if (expParamsAmnt.Rows[i][colName].ToString() != "")
                        {
                            otherExAmnt = otherExAmnt + Convert.ToDouble(expParamsAmnt.Rows[i][colName].ToString());
                        }
                    }
                    customExpTable.Rows.Add();
                    if (expDCRjoining.Rows.Count > 0)
                    {
                        twdys1.Visible = true;
                        Tworkdys.InnerHtml = twdys.ToString();
                        customExpTable.Rows[customExpTable.Rows.Count - 1]["Expense_Parameter_Name"] = expParamsAmnt.Rows[i]["Expense_Parameter_Name"] + "<span style=\"background-color:yellow\">" + " ( " + expParamsAmnt.Rows[i][fcdt] + " /- )" + "</span>";
                        customExpTable.Rows[customExpTable.Rows.Count - 1]["Expense_Parameter_Code"] = expParamsAmnt.Rows[i]["Expense_Parameter_Code"];
                        customExpTable.Rows[customExpTable.Rows.Count - 1]["amount"] = expParamsAmnt.Rows[i][colName].ToString() == "" ? "0" : expParamsAmnt.Rows[i][colName];
                        customExpTable.Rows[customExpTable.Rows.Count - 1]["pro_Rate"] = expParamsAmnt.Rows[i][prt].ToString() == "" ? "0" : expParamsAmnt.Rows[i][prt];
                    }
                    else
                    {

                        customExpTable.Rows[customExpTable.Rows.Count - 1]["Expense_Parameter_Name"] = expParamsAmnt.Rows[i]["Expense_Parameter_Name"];
                        customExpTable.Rows[customExpTable.Rows.Count - 1]["Expense_Parameter_Code"] = expParamsAmnt.Rows[i]["Expense_Parameter_Code"];
                        customExpTable.Rows[customExpTable.Rows.Count - 1]["amount"] = expParamsAmnt.Rows[i][colName].ToString() == "" ? "0" : expParamsAmnt.Rows[i][colName];
                        customExpTable.Rows[customExpTable.Rows.Count - 1]["pro_Rate"] = expParamsAmnt.Rows[i][colName].ToString() == "" ? "0" : expParamsAmnt.Rows[i][colName];
                    }
                }
                otherExpGrid.DataSource = customExpTable;
                otherExpGrid.DataBind();
            }


            Othtotal.Value = "0";
            double tot = otherExAmnt + grandTotal + otherExpAmnttot;
            grandTotalName.InnerHtml = tot.ToString("0,0.00", CultureInfo.CreateSpecificCulture("hi-IN"));


            foreach (GridViewRow gridRow in grdExpMain.Rows)
            {
                Label lblCat = (Label)gridRow.FindControl("lblCat");

                DropDownList ddlwrktype = ((DropDownList)gridRow.FindControl("ddlwrktype"));
                HiddenField wrkTypeVal = (HiddenField)gridRow.FindControl("wrkTypeHidden");

                Label adate = (Label)gridRow.FindControl("lbl_ADate");

                HiddenField allowString1 = (HiddenField)gridRow.FindControl("allowString1");

                TextBox txtAllow = ((TextBox)gridRow.FindControl("txtAllow"));
                Label allowLbl = ((Label)gridRow.FindControl("lblAllw"));
                TextBox txtFare = ((TextBox)gridRow.FindControl("txtFare"));
                TextBox lblDistance = ((TextBox)gridRow.FindControl("lblDistance"));
                Label fareLbl = ((Label)gridRow.FindControl("lblFare"));
                Label lbldist = ((Label)gridRow.FindControl("lbldist"));
                Label lblTotal = ((Label)gridRow.FindControl("lblTotal"));
                TextBox txtfrom = ((TextBox)gridRow.FindControl("txtTerrname"));
                Label lblTerrName = ((Label)gridRow.FindControl("lblTerrName"));
                TextBox txtTerrnameto = ((TextBox)gridRow.FindControl("txtTerrnameto"));
                Label lblTerrNameTo = ((Label)gridRow.FindControl("lblTerrNameTo"));
                TextBox txtlbladdexp = ((TextBox)gridRow.FindControl("lbladdexp"));
                Label lbladdexp3 = ((Label)gridRow.FindControl("lbladdexp3"));
                TextBox txtlbladdexp1 = ((TextBox)gridRow.FindControl("lbladdexp1"));
                Label lbladdexp4 = ((Label)gridRow.FindControl("lbladdexp4"));
                TextBox txtlbladdexp2 = ((TextBox)gridRow.FindControl("lbladdexp2"));
                Label lbladdexp5 = ((Label)gridRow.FindControl("lbladdexp5"));
                ddlwrktype.SelectedItem.Text = wrkTypeVal.Value;
                if (adate.Text == "")
                {
                    txtAllow.Visible = false;
                    allowLbl.Visible = true;
                    lblDistance.Visible = false;
                    lbldist.Visible = true;
                    txtFare.Visible = false;
                    fareLbl.Visible = true;
                    txtfrom.Visible = false;
                    lblTerrName.Visible = true;
                    txtTerrnameto.Visible = false;
                    lblTerrNameTo.Visible = true;
                    txtlbladdexp.Visible = false;
                    lbladdexp3.Visible = true;
                    txtlbladdexp1.Visible = false;
                    lbladdexp4.Visible = false;
                    lbladdexp5.Visible = true;
                    txtlbladdexp2.Visible = false;
                    ddlwrktype.Visible = false;
                }
                //if (lblTotal.Text == "0")
                //{
                //    lblTotal.Text = "";
                //}
                //if (txtFare.Text == "0")
                //{
                //    txtFare.Text = "";
                //}
                //if (fareLbl.Text == "0")
                //{
                //    fareLbl.Text = "";
                //}

                //if (lblDistance.Text == "0")
                //{
                //    lblDistance.Text = "";
                //}
                //if (txtAllow.Text == "0")
                //{
                //    txtAllow.Text = "";
                //}

            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Exception Type: {0}", ex.GetType());
            Console.WriteLine("  Message: {0}", ex.Message);
            Response.Write(ex.Message);
        }
    }
    protected void lbFileDel_Onclick(object sender, EventArgs e)
    {
        lblAttachment.Text = "";
        lbFileDel.Visible = false;


    }



    protected DataSet FillWorkType()
    {
        TP_New tp = new TP_New();
        dsWrktype = tp.FetchWorkType_New(divcode);
        return dsWrktype;
    }
    private void generateOtherExpListData(DataTable otherExpTable)
    {
        if (otherExpTable.Rows.Count > 0)
        {
            foreach (DataRow row in otherExpTable.Rows)
            {
                ListItem list = new ListItem();
                list.Text = row["Expense_Parameter_Name"].ToString();
                list.Value = row["Expense_Parameter_Code"].ToString() + "##" + row["Fixed_Amount"].ToString();
                otherExp.Items.Add(list);
            }
            //otherExp.Items.Insert(0, new ListItem("  --Select--  ", "0"));
            //otherExp.DataTextField = "Expense_Parameter_Name";
        }
    }
    //private void generatewtListData(DataTable wt)
    //{
    //    if (wt.Rows.Count > 0)
    //    {
    //        foreach (DataRow row in wt.Rows)
    //        {
    //            ListItem list = new ListItem();
    //            list.Text = row["WorkType_Code_B"].ToString();
    //            list.Value = row["Worktype_Name_B"].ToString();
    //            ddlWorkType.Items.Add(list);

    //        }
    //        //otherExp.Items.Insert(0, new ListItem("  --Select--  ", "0"));
    //        //otherExp.DataTextField = "Expense_Parameter_Name";
    //    }
    //}







    protected void btnField_Click(object sender, EventArgs e)
    {
        Distance_calculation dist = new Distance_calculation();


        //dist.sp_Delete_Expense_indchm(monthId.SelectedValue, yearID.SelectedValue, sfcode);
        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('deleted Successfully');window.location='RptAutoExpense_RowWise_Indchm.aspx'</script>");
        //        string close = @"<script type='text/javascript'>
        //                                window.returnValue = true;
        //                                window.close();
        //                                </script>";
        //        base.Response.Write(close);


        // Response.Redirect("RptAutoExpense_Approve.aspx");
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {

        saveData("1");
    }
    protected void btnSaveDraft_Click(object sender, EventArgs e)
    {

        saveData("0");
    }
    private void saveData(string flag)
    {
        isSavedPage = true;
        string Attachpath = string.Empty;

        string strFileName = "";
        lblAttachment.Text = FileUpload2.FileName;
        if (lblAttachment.Text != "")
        {
            strFileDateTime = DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss");
            Session["strFileDateTime"] = strFileDateTime;
            FileUpload2.PostedFile.SaveAs(Server.MapPath("~/MasterFiles/Expense/Attachment/" + strFileDateTime + FileUpload2.FileName));
        }
        lblAttachment.Focus();

        if (lblAttachment.Text == "")
        {
            lbFileDel.Visible = false;
        }
        else
        {
            lbFileDel.Visible = true;
        }

        if (Session["strFileDateTime"] != null)
        {
            strFileName = Session["strFileDateTime"].ToString();
        }

        if (Session["strFileDateTime"] != null)
        {
            strFileName = Session["strFileDateTime"].ToString();
        }

        string filename = lblAttachment.Text;
        //FileUpload2.FileName=FileUpload1.FileName;
        if (filename != "")
        {
            //FileUpload1.PostedFile.SaveAs(Server.MapPath("~/MasterFiles/Mails/Attachment/" + filename));            
            Attachpath = "MasterFiles/Expense/Attachment/" + strFileName + filename;   // Modified by Sridevi - To add ToString()         
        }
        Dictionary<String, String> values = new Dictionary<String, String>();
        values["sf_code"] = sfcode;
        values["div_code"] = divcode;
        values["month"] = monthId.SelectedValue.ToString();
        values["year"] = yearID.SelectedValue.ToString();
        values["period"] = "";
        values["flag"] = flag;
        values["s_date"] = "2016-01-03 20:43:47.643";
        values["File_Path"] = Attachpath;
        HiddenField frmTovalues = (HiddenField)FindControl("frmTovalues");
        values["frmTovalues"] = frmTovalues.Value;
        //int iReturn = -1;
        Distance_calculation_Plus_Indchm dist = new Distance_calculation_Plus_Indchm();
        DataTable table = dist.getMgrAppr(divcode);
        DataTable ds1 = dist.getFieldForce(divcode, sfcode);
        string soj = ds1.Rows[0]["sf_joining_date"].ToString();
        if (table.Rows.Count > 0 && Request.QueryString["type"] == null)
        {
            if ("1".Equals(table.Rows[0]["MgrAppr_Remark"].ToString()) && flag == "1")
            {
                values["flag"] = "7";

            }
        }
        values["soj"] = soj;
        using (SqlConnection connection = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString))
        {

            connection.Open();
            SqlCommand command = connection.CreateCommand();
            SqlTransaction transaction;

            transaction = connection.BeginTransaction();

            command.Connection = connection;

            command.Transaction = transaction;



            try
            {
                Int32 count1 = 0;
                command.CommandText = "SELECT COUNT(sl_No) FROM Trans_Expense_Head WHERE SF_Code='" + values["sf_code"] + "' and Expense_Month=" + values["month"] + " and Expense_Year=" + values["year"] + " and sf_joining_date='" + values["soj"] + "'";
                count1 = (Int32)command.ExecuteScalar();
                if (count1 > 0)
                {
                    command.CommandText = "delete from Exp_others " +
                     "where sl_no in(SELECT sl_No FROM Trans_Expense_Head WHERE Resigned_flag is null and SF_Code='" + values["sf_code"] + "' and Expense_Month=" + values["month"] + " and Expense_Year=" + values["year"] + " and sf_joining_date='" + values["soj"] + "') ";
                    command.ExecuteNonQuery();
                    command.CommandText = "delete from Exp_fixed " +
                         "where sl_no in(SELECT sl_No FROM Trans_Expense_Head WHERE Resigned_flag is null and SF_Code='" + values["sf_code"] + "' and Expense_Month=" + values["month"] + " and Expense_Year=" + values["year"] + " and sf_joining_date='" + values["soj"] + "') ";
                    command.ExecuteNonQuery();
                    command.CommandText = "delete from exp_accinf where sl_no in(SELECT sl_No FROM Trans_Expense_Head WHERE SF_Code='" + values["sf_code"] + "' and Expense_Month=" + values["month"] + " and Expense_Year=" + values["year"] + " and sf_joining_date='" + values["soj"] + "')";
                    command.ExecuteNonQuery();
                    command.CommandText = "delete from Trans_Expense_detail " +
                     "where sl_no in(SELECT sl_No FROM Trans_Expense_Head WHERE SF_Code='" + values["sf_code"] + "' and Expense_Month=" + values["month"] + " and Expense_Year=" + values["year"] + " and sf_joining_date='" + values["soj"] + "') ";
                    command.ExecuteNonQuery();


                    command.CommandText = "update Trans_Expense_Head set sndhqfl=" + values["flag"] + ",resibmit_date=getdate(),file_path='" + values["File_Path"] + "' WHERE sl_no in(select max(sl_no) from trans_Expense_head where SF_Code='" + values["sf_code"] + "' and resigned_flag is null and sf_joining_date='" + values["soj"] + "' and Expense_Month=" + values["month"] + " and Expense_Year=" + values["year"] + ")";
                    command.ExecuteNonQuery();
                }
                else
                {
                    command.CommandText = "INSERT INTO Trans_Expense_Head " +
                     "(Sl_No,SF_Code,Expense_Month,Expense_Year,Division_Code,sndhqfl,submission_date,Expense_Period,File_Path,frmTovalues,SF_JOINING_DATE)" +
                     "VALUES ((select isnull(max(Sl_No)+1,1) id from Trans_Expense_Head),'" +
                     values["sf_code"] + "'," + values["month"] + "," + values["year"] + "," + values["div_code"] + "," + values["flag"] + ",getdate()," + values["flag"] + ",'" + values["File_Path"] + "','" + values["frmTovalues"] + "','" + values["soj"] + "')";
                    command.ExecuteNonQuery();
                }

                if (Request.QueryString["type"] != null)
                {
                    DateTime dt1 = DateTime.Now;
                    int curr_month = dt1.Month;
                    int curr_year = dt1.Year;

                    var today = DateTime.Today;
                    var mnth = new DateTime(today.Year, today.Month, 1);
                    var first = mnth.AddMonths(-1);
                    var last_month_date = mnth.AddDays(-1);

                    int last_month = last_month_date.Month;
                    int last_month_year = last_month_date.Year;

                    if (curr_month == Convert.ToInt32(monthId.SelectedValue) && curr_year == Convert.ToInt32(yearID.SelectedValue))
                    {

                        int icnt2 = 0;
                        command.CommandText = "select count(sf_code) from Trans_Expense_Head WHERE SF_Code='" + values["sf_code"] + "' and Expense_Month=" + values["month"] + " and Expense_Year=" + values["year"] + " and sf_joining_date='" + values["soj"] + "'";
                        icnt2 = (Int32)command.ExecuteScalar();
                        if (icnt2 > 0)
                        {
                            command.CommandText = "update Trans_Expense_Head set resigned_flag=1 WHERE SF_Code='" + values["sf_code"] + "' and Expense_Month=" + values["month"] + " and Expense_Year=" + values["year"] + " and sf_joining_date='" + values["soj"] + "'";
                            command.ExecuteNonQuery();
                        }
                        else
                        {

                            command.CommandText = "update Trans_Expense_Head set resigned_flag=1 WHERE SF_Code='" + values["sf_code"] + "' and Expense_Month=" + last_month + " and Expense_Year=" + last_month_year + " and sf_joining_date='" + values["soj"] + "'";
                            command.ExecuteNonQuery();
                        }
                    }

                    else if (last_month == Convert.ToInt32(monthId.SelectedValue) && last_month_year == Convert.ToInt32(yearID.SelectedValue))
                    {

                        int iCount3 = 0;
                        command.CommandText = "  SELECT COUNT(trans_slno) FROM DCRMain_trans a , mas_salesforce b WHERE a.sf_code='" + values["sf_code"] + "' " +
                        " and month(activity_date)='" + curr_month + "' and year(activity_date)='" + curr_year + "' " +
                        " and activity_date>=sf_joining_date and a.sf_code=b.sf_code ";
                        iCount3 = (Int32)command.ExecuteScalar();
                        if (iCount3 == 0)
                        {
                            command.CommandText = "update Trans_Expense_Head set resigned_flag=1 WHERE SF_Code='" + values["sf_code"] + "' and Expense_Month=" + last_month + " and Expense_Year=" + last_month_year + " and sf_joining_date='" + values["soj"] + "'";
                            command.ExecuteNonQuery();
                        }
                    }

                }


                Dictionary<int, Dictionary<String, String>> valueList = new Dictionary<int, Dictionary<String, String>>();

                foreach (GridViewRow gridRow in grdExpMain.Rows)
                {

                    values = new Dictionary<String, String>();
                    values["sf_code"] = sfcode;
                    values["div_code"] = divcode;
                    values["month"] = monthId.SelectedValue.ToString();
                    values["year"] = yearID.SelectedValue.ToString();
                    values["soj"] = soj;
                    Label lbl_aDate = (Label)gridRow.FindControl("lbl_ADate");
                    string date = lbl_aDate.Text;
                    Label lblDayName = (Label)gridRow.FindControl("lblDayName");
                    //Label lblWorkType = (Label)gridRow.FindControl("lblWorkType");
                    TextBox txtTerrname = (TextBox)gridRow.FindControl("txtTerrname");
                    TextBox txtTerrnameto = (TextBox)gridRow.FindControl("txtTerrnameto");


                    HiddenField adateHidden = (HiddenField)gridRow.FindControl("adateHidden");
                    HiddenField expdthdn = (HiddenField)gridRow.FindControl("expdthdn");

                    Label lblAllw = (Label)gridRow.FindControl("lblAllw");
                    HiddenField allowHidden = (HiddenField)gridRow.FindControl("allowHidden");


                    TextBox lblDistance = (TextBox)gridRow.FindControl("lblDistance");
                    Label lblFare = (Label)gridRow.FindControl("lblFare");
                    HiddenField fareHidden = (HiddenField)gridRow.FindControl("fareHidden");
                    //Label lbladdExp = (Label)gridRow.FindControl("lbladdExp");
                    HiddenField addExpHidden = (HiddenField)gridRow.FindControl("addExpHidden");
                    Label lblTotal = (Label)gridRow.FindControl("lblTotal");
                    HiddenField totHidden = (HiddenField)gridRow.FindControl("totHidden");
                    HiddenField distHidden = (HiddenField)gridRow.FindControl("distHidden");
                    TextBox lbladdexp = ((TextBox)gridRow.FindControl("lbladdexp"));
                    TextBox lbladdexp1 = ((TextBox)gridRow.FindControl("lbladdexp1"));
                    TextBox lbladdexp2 = ((TextBox)gridRow.FindControl("lbladdexp2"));
                    DropDownList ddlwrktype = ((DropDownList)gridRow.FindControl("ddlwrktype"));
                    values["dayName"] = lblDayName.Text;
                    values["adate"] = date;
                    values["adate1"] = adateHidden.Value;
                    values["expdt"] = expdthdn.Value;
                    values["dayName"] = lblDayName.Text;
                    values["workType"] = ddlwrktype.SelectedItem.Text;
                    values["terrName"] = txtTerrname.Text;
                    values["cat"] = "";
                    values["allowance"] = allowHidden.Value;
                    values["distance"] = distHidden.Value;
                    values["fare"] = fareHidden.Value;
                    values["claimed_fare"] = fareHidden.Value;
                    values["rw_amount"] = addExpHidden.Value;
                    values["rw_rmks"] = "";
                    values["total"] = totHidden.Value;
                    values["from"] = txtTerrname.Text;
                    values["to"] = txtTerrnameto.Text;
                    values["chemist_calls"] = lbladdexp.Text;
                    values["doctor_calls"] = lbladdexp1.Text;
                    values["sales_objective_KSH"] = lbladdexp2.Text;
                    values["catTemp"] = "";
                    values["temtyp"] = "";



                    if (date != "")
                    {
                        command.CommandText = "INSERT INTO Trans_Expense_Detail " +
                                                           "(Sl_No,Expense_Date,Expense_Day,Expense_wtype,adate1,Expense_All_Type,Expense_Allowance,Expense_Distance,Expense_Fare,Expense_Total,Division_Code,from_place,to_place,exp_dt,chemist_calls,doctor_calls,sales_objective_KSH)" +
                                                           "VALUES ((SELECT sl_No FROM Trans_Expense_Head WHERE SF_Code='" + values["sf_code"] + "' and Expense_Month=" + values["month"] + " and Expense_Year=" + values["year"] + " and sf_joining_date='" + values["soj"] + "'),'" +
                                                           values["adate"].Replace("'", "\"") + "','" + values["dayName"].Replace("'", "\"") + "','" + values["workType"] + "','" + values["adate1"] + "','" + values["cat"]
                                                           + "','" + values["allowance"] + "','" + values["distance"] + "','" + values["fare"] + "','" + values["total"] + "','" + values["div_code"] + "','" + values["from"] + "','" + values["to"] + "','" + values["expdt"] + "','" + values["chemist_calls"] + "','" + values["doctor_calls"] + "','" + values["sales_objective_KSH"] + "')";
                        command.ExecuteNonQuery();
                    }
                }


                foreach (GridViewRow gridRow in otherExpGrid.Rows)
                {

                    HiddenField Expense_Parameter_Code = (HiddenField)gridRow.FindControl("hdnSexpName");
                    Label amnt = (Label)gridRow.FindControl("lblProAmnt");
                    values["Amt"] = amnt.Text;
                    values["Expense_Parameter_Code"] = Expense_Parameter_Code.Value;


                    command.CommandText = "INSERT INTO Exp_Fixed " +
                    "(sl_No,Expense_Parameter_Code,Amt,SF_Code)" +
                    "VALUES ((SELECT sl_No FROM Trans_Expense_Head WHERE SF_Code='" + values["sf_code"] + "' and Expense_Month=" + values["month"] + " and Expense_Year=" + values["year"] + " and sf_joining_date='" + values["soj"] + "'),'" +
                    values["Expense_Parameter_Code"] + "','" + values["Amt"] + "','" + values["sf_code"] + "')";
                    command.ExecuteNonQuery();

                }
                HiddenField otherExpValues = (HiddenField)FindControl("otherExpValues");

                string[] splitVal = otherExpValues.Value.Split('~');

                string[] rms = splitVal[0].Split(',');
                string[] amount = splitVal[1].Split(',');
                string[] exp = splitVal[2].Split(',');
                for (int p = 0; p < exp.Length; p++)
                {
                    isEmpty = false;
                    string[] e = exp[p].Split('=');
                    if (amount[p] != "")
                    {
                        if (e[0] != "0")
                        {
                            command.CommandText = "INSERT INTO Exp_others " +
                                           "(sl_No,expval,Paritulars,Amt,Remarks)" +
                                           "VALUES ((SELECT sl_No FROM Trans_Expense_Head WHERE SF_Code='" + values["sf_code"] + "' and Expense_Month=" + values["month"] + " and Expense_Year=" + values["year"] + " and sf_joining_date='" + values["soj"] + "'),'" +
                                           e[0] + "','" + e[1] + "'," + amount[p] + ",'" + rms[p] + "')";
                            command.ExecuteNonQuery();
                        }
                    }
                }
                transaction.Commit();
                connection.Close();



                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Saved Successfully');window.location='RptAutoExpense_RowWise_Indchm.aspx'</script>");

            }
            catch (Exception ex)
            {

                Console.WriteLine("Commit Exception Type: {0}", ex.GetType());

                Console.WriteLine("Message: {0}", ex.Message);


                try
                {

                    transaction.Rollback();

                }

                catch (Exception ex2)
                {


                    Console.WriteLine("Rollback Exception Type: {0}", ex2.GetType());

                    Console.WriteLine("  Message: {0}", ex2.Message);

                }
                if (Request.QueryString["type"] != null)
                {
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Error Exists!');window.location='../../MasterFiles/SalesforceList.aspx'</script>");
                }
                else
                {
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Error Exists!');window.location='RptAutoExpense_RowWise_Indchm.aspx'</script>");
                }


            }
        }
    }


    protected override void OnLoadComplete(EventArgs e)
    {
        if (isSavedPage)
        {
            Distance_calculation_Plus_Indchm dist = new Distance_calculation_Plus_Indchm();
            if (!isEmpty)
                generateOtherExpControls(dist);
        }
    }


    private void generateOtherExpControls(Distance_calculation_Plus_Indchm dist)
    {
        DataTable ds = dist.getFieldForce(divcode, sfcode);
        string dt3 = ds.Rows[0]["sf_joining_date"].ToString();
        DataTable t2 = dist.getSavedOtheExpRecord(monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString(), sfcode, dt3);
        HtmlTable htmlTable = (HtmlTable)FindControl("tableId");
        DataTable otherExp1 = dist.getOthrExp(divcode);

        for (int p = htmlTable.Rows.Count - 1; p > 0; p--)
        {
            if (t2.Rows.Count > 0)
                htmlTable.Rows.RemoveAt(p);
            else
            {
                generateOtherExpListData(otherExp1);
            }

        }
        for (int i = 0; i < t2.Rows.Count; i++)
        {

            HtmlTableRow r = new HtmlTableRow();
            DropDownList d = new DropDownList();
            d.ID = "otherExp_" + i;
            d.CssClass = "otherExp";


            if (otherExp1.Rows.Count > 0)
            {
                foreach (DataRow row in otherExp1.Rows)
                {
                    ListItem list = new ListItem();
                    list.Text = row["Expense_Parameter_Name"].ToString();
                    list.Value = row["Expense_Parameter_Code"].ToString() + "##" + row["Fixed_Amount"].ToString();
                    d.Items.Add(list);
                }
                d.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            string amnt = t2.Rows[i]["amt"].ToString();
            otherExpAmnttot = otherExpAmnttot + Convert.ToInt32(amnt);
            string rm = t2.Rows[i]["remarks"].ToString();
            d.Text = t2.Rows[i]["Paritulars"].ToString();
            d.Items.FindByText(t2.Rows[i]["Paritulars"].ToString()).Selected = true;
            HtmlTableCell cell1 = new HtmlTableCell();
            cell1.Controls.Add(d);
            r.Cells.Add(cell1);

            HtmlTableCell cell2 = new HtmlTableCell();
            TextBox box = new TextBox();
            Literal lit = new Literal();
            lit.Text = @"<input type='text' class='textbox' name='OthExpVal' id='OthExpVal_" + i + "' runat='server' value='" + amnt + "' size='6' maxlength=4 onkeyup='OthExpCalc(this)'/>";
            HtmlTable table = new HtmlTable();
            System.Text.StringBuilder sb = new System.Text.StringBuilder("");
            System.IO.StringWriter tw = new System.IO.StringWriter(sb);
            HtmlTextWriter hw = new HtmlTextWriter(tw);
            box.RenderControl(hw);


            cell2.Controls.Add(lit);
            r.Cells.Add(cell2);
            HtmlTableCell cell3 = new HtmlTableCell();
            TextBox box1 = new TextBox();
            lit = new Literal();
            lit.Text = @"<input type='text' class='textbox' name='OthExpRmk' id='OthExpRmk_" + i + "' runat='server' value='" + rm + "' size='50' onkeypress='AlphaNumeric_NoSpecialChars(event);' onkeyup='OthExpCalc(this)'/>";
            sb = new System.Text.StringBuilder("");
            tw = new System.IO.StringWriter(sb);
            hw = new HtmlTextWriter(tw);
            box1.RenderControl(hw);

            cell3.Controls.Add(lit);
            r.Cells.Add(cell3);
            HtmlTableCell cell4 = new HtmlTableCell();
            Button b1 = new Button();
            lit = new Literal();
            lit.Text = @"<input type='button' id='btnadd' value=' + ' class='btnSave' onclick='_AdRowByCurrElem(this)' />";
            sb = new System.Text.StringBuilder("");
            tw = new System.IO.StringWriter(sb);
            hw = new HtmlTextWriter(tw);
            b1.RenderControl(hw);
            cell4.Controls.Add(lit);
            r.Cells.Add(cell4);
            HtmlTableCell cell5 = new HtmlTableCell();
            Button b2 = new Button();
            lit = new Literal();
            lit.Text = @"<input type='button' id='btndel' value=' - ' class='btnSave' onclick='DRForOthExp(this,this.parentNode.parentNode,1)' />";
            sb = new System.Text.StringBuilder("");
            tw = new System.IO.StringWriter(sb);
            hw = new HtmlTextWriter(tw);
            b2.RenderControl(hw);

            cell5.Controls.Add(lit);
            r.Cells.Add(cell5);

            htmlTable.Rows.Add(r);
        }
    }
    protected void grvMergeHeader_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            GridView grdExpMain = (GridView)sender;
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
            //Creating a table cell object
            TableCell objtablecell = new TableCell();

            GridViewRow objgridviewrow1 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            //Creating a table cell object
            TableCell objtablecell1 = new TableCell();
            GridViewRow objgridviewrow2 = new GridViewRow(3, 0, DataControlRowType.Header, DataControlRowState.Insert);
            //Creating a table cell object
            TableCell objtablecell2 = new TableCell();


            AddMergedCells(objgridviewrow, objtablecell, 0, "Date", "#FFEFD5", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Day", "#FFEFD5", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Work Type", "#FFEFD5", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "H.Q./ Town", "#FFEFD5", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Area/ Ex./ N.O.", "#FFEFD5", false);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Daily Allowance", "#FFEFD5", false);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Overnight Allowance", "#FFEFD5", false);
            AddMergedCells(objgridviewrow, objtablecell, 0, "To and Fro</br>Transportation", "#FFEFD5", false);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Total", "#FFEFD5", false);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Pharmacy</br>chemist call ", "#FFEFD5", false);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Doctor call ", "#FFEFD5", false);
            AddMergedCells(objgridviewrow, objtablecell, 0, "sales objective </br>for the day</br> (in KSH)", "#FFEFD5", false);


            grdExpMain.Controls[0].Controls.AddAt(0, objgridviewrow);
            grdExpMain.Controls[0].Controls.AddAt(1, objgridviewrow1);

        }
    }

    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        objtablecell.ColumnSpan = colspan;
        if ((colspan == 0) && bRowspan)
        {
            objtablecell.RowSpan = 2;
        }
        objtablecell.Style.Add("background-color", backcolor);
        objtablecell.Style.Add("color", "black");
        objtablecell.Style.Add("font-weight", "bold");
        objtablecell.Style.Add("BorderWidth", "1px");
        // objtablecell.Style.Add("BorderStyle", "solid");
        //objtablecell.Style.Add("BorderColor", "Black");
        objtablecell.BorderColor = System.Drawing.Color.Black;
        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objtablecell.Wrap = false;
        objgridviewrow.Cells.Add(objtablecell);
    }




}