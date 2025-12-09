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
using DBase_EReport;
using System.Data.SqlClient;
public partial class MasterFiles_MR_RptAutoExpense_AuroBindo : System.Web.UI.Page
{

    bool isSavedPage = false;
    bool isEmpty = true;
    string sfcode = string.Empty;
    string strFileDateTime = string.Empty;
    string divcode = string.Empty;
    DataSet expenseDataset = null;
    DataSet placeDataset = null;
    double otherExpAmnttot = 0;
    int distrng;
    ArrayList pList = new ArrayList();
    string home = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        sfcode = Convert.ToString(Session["Sf_Code"]);
        divcode = Convert.ToString(Session["div_code"]);
        sfCode.Value = sfcode;
        divCode.Value = divcode;
        if (Request.QueryString["home"] != null)
        {
            home = Request.QueryString["home"].ToString();
        }


        if (!IsPostBack)
        {
            GetMyMonthList();
            bind_year_ddl();
            if ("1".Equals(home))
            {
                menuId.Visible = false;
                btnBack.Visible = false;
            }


        }
        if (Request.QueryString["type"] != null)
        {

            string mon = Request.QueryString["mon"].ToString();
            string yr = Request.QueryString["year"].ToString();
            sfcode = Request.QueryString["sf_code"].ToString();
            monthId.SelectedValue = mon;
            yearID.SelectedValue = yr;



            btnBack.Visible = false;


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
        for (int intCount = 2022; intCount <= year + 1; intCount++)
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
                int startInx = p.IndexOf('(');
                int endInx = p.LastIndexOf(')') + 1;
                string type = p.Substring(startInx, endInx - startInx);
                string p1 = p.Substring(0, p.IndexOf('(')) + "<span style=\"background-color:yellow\">" + type + "</span>";

                if (distinctValues != "")
                {
                    if ((counter % 2) == 0)
                        // distinctValues = distinctValues + p1;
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
                    return "'" + i.Substring(0, i.IndexOf('(')) + "'";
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
                    return "'" + i.Substring(0, i.IndexOf('(')) + "'";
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
            string p1 = p.Substring(0, p.IndexOf('('));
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
            string p1 = p.Substring(0, p.IndexOf('('));
            if (distinctValues != "'")
                distinctValues = distinctValues + ",'" + p1 + "'";
            else
                distinctValues = distinctValues + p1 + "'";
        }

        return distinctValues.Replace("<span style=\"background-color:yellow\">", "");
    }
    private string getDisplayRemoveHQEXPlaces(string places)
    {
        string distinctValues = "";
        if (null != places && places != "")
        {
            String[] iteams = places.Split(',');
            var distSet = new HashSet<String>(iteams);
            int counter = 0;
            foreach (string p in distSet)
            {
                if (p.Contains("(OS") || p.Contains("(OS-EX"))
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
        Response.Redirect("RptAutoExpense_RowWise_AuroBindo.aspx");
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
            //if (divcode == "12" || divcode == "18" || divcode == "19" || divcode == "20" || divcode == "21" || divcode == "37")
            //{
            //    msgId.Visible = true;
            //    mainDiv.Visible = false;
            //    menuId.Visible = true;
            //}
            //else
            //{
            //    msgId.Visible = false;
            //    mainDiv.Visible = true;
            //    menuId.Visible = false;
            //}

            mainDiv.Style.Value = "background-color:white;padding:0 100px 100px";
            //_css = "mainDiv";
            Distance_calculation Exp = new Distance_calculation();
            DataTable ds = Exp.getFieldForce(divcode, sfcode);
            DataTable owt = Exp.getotherWorkType(divcode);
            DataTable ofwt = Exp.getotherFieldWorkType(divcode);
            DataTable ofwtos = Exp.getotherFieldWorkTypeOS(divcode);
            DataTable ofwtexos = Exp.getotherFieldWorkTypeEXOS(divcode);
            // mainDiv.Visible = true; 
            // mainDiv.Attributes.Add("class", mainDiv.Attributes["class"].Replace("removeMainDiv", "mainDiv"));
            monthyearDiv.Visible = false;
            heading.Visible = true;
            twdid.Visible = true;
            mnthtxtId.InnerHtml = monthId.SelectedItem.ToString();
            yrtxtId.InnerHtml = yearID.SelectedValue.ToString();
            fieldforceId.InnerHtml = "Fieldforce Name :" + ds.Rows[0]["sf_name"].ToString();
            hqId.InnerHtml = "HQ :" + ds.Rows[0]["sf_hq"].ToString();
            empId.InnerHtml = "Employee Code :" + ds.Rows[0]["Employee_Id"].ToString();

            DataSet dsdiv = null;
            Division div = new Division();
            dsdiv = div.getLogo(divcode);

            if (dsdiv.Tables[0].Rows.Count > 0)
            {
                img.Src = dsdiv.Tables[0].Rows[0]["div_logo"].ToString();
            }


            double totalAllowance = 0;
            double totalDistance = 0;
            double totalFare = 0;
            double grandTotal = 0;
            otherExpAmnttot = 0;
            DataTable TD = Exp.TWD(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
            twd.InnerHtml = TD.Rows[0]["cnt"].ToString();
            DataTable FW = Exp.FW(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
            DataTable FW_M = Exp.FW(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
            
            fw.InnerHtml = FW.Rows[0]["cnt"].ToString();
            DataTable HQ = Exp.THQ(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
            hhq.InnerHtml = HQ.Rows[0]["cnt"].ToString();
            DataTable EX = Exp.TEX(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
            eex.InnerHtml = EX.Rows[0]["cnt"].ToString();
            DataTable OS = Exp.TOS(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
            oos.InnerHtml = OS.Rows[0]["cnt"].ToString();
            DataTable OSEX = Exp.TOSEX(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
            osex.InnerHtml = OSEX.Rows[0]["cnt"].ToString();
            DataTable drsmet = Exp.Drsmet(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
            met.InnerHtml = drsmet.Rows[0]["metcnt"].ToString();
            made.InnerHtml = drsmet.Rows[0]["madecnt"].ToString();
            cavg.InnerHtml = drsmet.Rows[0]["calavg"].ToString();
            DataTable frmPlaceDT = Exp.getFrmandTo(divcode, sfcode);
            DataTable dist = Exp.getDist(divcode, sfcode);

            
            ListItem[] toLists = new ListItem[frmPlaceDT.Rows.Count];

            if (frmPlaceDT.Rows.Count > 0)
            {
                for (int i = 0; i < frmPlaceDT.Rows.Count; i++)
                {
                    DataRow row = frmPlaceDT.Rows[i];
                    ListItem list = new ListItem();
                    list.Text = row["Territory_Name"].ToString();
                    list.Value = row["territory_code"].ToString() + "~~" + row["Town_Cat"];
                    toLists[i] = list;
                }
            }
            if (ds.Rows.Count > 0)
            {
                for (int i = frmPlaceDT.Rows.Count; i < (ds.Rows.Count + frmPlaceDT.Rows.Count); i++)
                {
                    int j = i - (frmPlaceDT.Rows.Count);
                    DataRow row = ds.Rows[j];
                    ListItem list = new ListItem();
                    list.Text = row["sf_hq"].ToString();
                    list.Value = row["sf_code"].ToString();
                   // frmLists[i] = list;
                }
            }

           
            DataSet dsAllowance = Exp.getAllow(sfcode);
            DataTable allowanceTab = dsAllowance.Tables[0];
            DataTable otherExpTable = Exp.getOthrExp(divcode);

            String ex = "0";
            String os = "0";
            String hq = "0";
            String hill = "0";

            DataTable rGdT = new DataTable();
            SalesForce sf = new SalesForce();
            rGdT = sf.GetRange(divcode);
            if (rGdT.Rows.Count > 0)
            {
                range = Convert.ToInt32(rGdT.Rows[0]["Range1_KMS"].ToString());
                range2 = Convert.ToInt32(rGdT.Rows[0]["Range2_KMS"].ToString());
                rangeType = rGdT.Rows[0]["Range1_status"].ToString();
                rangeType2 = rGdT.Rows[0]["Range2_status"].ToString();

            }

            string allowStr = "";
            if (allowanceTab != null)
            {
                foreach (DataRow row in allowanceTab.Rows)
                {
                    ex = row["ex_allowance"].ToString();
                    os = row["os_allowance"].ToString();
                    hq = row["hq_allowance"].ToString();
                    hill = row["hill_allowance"].ToString();
                    fare = Convert.ToDouble(row["fare"].ToString());
                    rangeFare = Convert.ToDouble(row["Range_of_Fare1"].ToString());
                    rangeFare2 = Convert.ToDouble(row["Range_of_Fare2"].ToString());
                    allowStr = ex + "@" + os + "@" + hq + "@" + fare + "@" + hill;
                }
                allowString.Value = allowStr;
            }
            String disValue = "";
            foreach (DataRow r in dist.Rows)
            {
                //disValue = disValue + r["FrmTown"].ToString().Trim() + "#" + r["ToTown"].ToString().Trim() + "#" + r["Distance"] + "$";
                double fare11 = rangeDistanceCalcOtherType(Convert.ToInt32(r["Distance"]), fare, Convert.ToInt32(r["Distance"]));
                disValue = disValue + r["ToTown"].ToString().Trim() + "#" + r["Distance"] + "@" + fare11 + "$";

            }
            distString.Value = disValue;


            Distance_calculation dsCa = new Distance_calculation();
            DataSet dsFileName = new DataSet();
            dsFileName = dsCa.getFileNamePath(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());

            if (dsFileName.Tables[0].Rows.Count > 0)
            {
                if (dsFileName.Tables[0].Rows[0][0].ToString() != "")
                {
                    lblAttachment.Attributes.Add("style", "display:block");
                    string[] str = dsFileName.Tables[0].Rows[0]["File_Path"].ToString().Split('/');
                    lblAttachment.Text = str[3].Remove(0, 19);
                    FileUpload2.Visible = false;
                    //lnkAttachment.Visible = false;
                    //lbFileDel.Visible = false;
                    dvPage.Visible = true;
                    divAttach.Visible = true;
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
                dvPage.Visible = true;
                divAttach.Visible = true;
            }
            string dt3 = ds.Rows[0]["sf_joining_date"].ToString();
            if (Exp.headRecordExist(monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString(), sfcode, dt3))
            {
                DataTable t1 = Exp.getSavedRecord(monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString(), sfcode, dt3);

                DataTable FW_MM = Exp.FW_M(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());

                fw.InnerHtml = FW_MM.Rows[0]["cnt"].ToString();

                foreach (DataRow row in t1.Rows)
                {
                    totalAllowance = totalAllowance + Convert.ToDouble(row["Allowance"].ToString());
                    totalDistance = totalDistance + Convert.ToDouble(row["Distance"].ToString());
                    totalFare = totalFare + Convert.ToDouble(row["Fare"].ToString());
                    grandTotal = grandTotal + Convert.ToDouble(row["Total"].ToString());
                    String filter = "Work_Type_Name='" + row["Worktype_Name_B"].ToString() + "'";
                    if (!"Field Work".Equals(row["Worktype_Name_B"].ToString()))
                    {
                        /*DataRow[] dr =owt.Select(filter);
                        if (dr.Count() > 0)
                        {
                            row["Territory_Cat"] = dr[0]["Allow_type"];
                        }*/
                    }

                }
                t1.Rows.Add();
                t1.Rows[t1.Rows.Count - 1]["Allowance"] = totalAllowance;
                t1.Rows[t1.Rows.Count - 1]["Distance"] = totalDistance;
                t1.Rows[t1.Rows.Count - 1]["Fare"] = totalFare;
                t1.Rows[t1.Rows.Count - 1]["Total"] = grandTotal;


                misExp.Visible = true;
                grdExpMain.Visible = true;
                grdExpMain.DataSource = t1;
                grdExpMain.DataBind();
                //if (!isEmpty)
                //{
                DataTable tt = Exp.getMgrAppr(divcode);
                string osSingleContn = "OS";
                if (tt.Rows.Count > 0)
                {
                    if ("EX".Equals(tt.Rows[0]["Single_OS_Consider_as"].ToString()))
                    {
                        osSingleContn = "EX";
                    }
                    else
                    {
                        osSingleContn = "OS";
                    }
                }

                if (tt.Rows.Count > 0)
                {
                    if ("Y".Equals(tt.Rows[0]["Row_wise_textbox"].ToString()))
                    {
                        grdExpMain.Columns[9].Visible = true;
                        grdExpMain.Columns[10].Visible = true;

                    }
                }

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
                        lblAttachment.Attributes.Add("style", "display:block");
                        string[] str = dsFileName.Tables[0].Rows[0]["File_Path"].ToString().Split('/');
                        lblAttachment.Text = str[3].Remove(0, 19);
                        FileUpload2.Visible = false;
                        lnkAttachment.Visible = false;
                        lbFileDel.Visible = false;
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
                        lblAttachment.Attributes.Add("style", "display:block");
                        string[] str = dsFileName.Tables[0].Rows[0]["File_Path"].ToString().Split('/');
                        lblAttachment.Text = str[3].Remove(0, 19);
                        FileUpload2.Visible = false;
                        lnkAttachment.Visible = false;
                        lbFileDel.Visible = false;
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


                DataSet dsExDist = null;
                expenseDataset = Exp.getExpense(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
                placeDataset = Exp.getPlace(divcode, sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
                Dictionary<String, String> allowValues = new Dictionary<String, String>();
                bool FA = false;
                bool VA = false;

                DataTable tt = Exp.getMgrAppr(divcode);
                DataTable tt1 = Exp.getmultipleRange(divcode);
                string osContn = "OS";
                int rng_km_oneway = 0;

                if (tt.Rows.Count > 0)
                {
                    if ("EX".Equals(tt.Rows[0]["Last_Os_Wrkconsider"].ToString()))
                    {
                        osContn = "EX";
                    }
                    else
                    {
                        osContn = "OS";
                    }
                    if ("1".Equals(tt.Rows[0]["rng_km_oneway"].ToString()))
                    {
                        rng_km_oneway = 1;
                    }
                }
                string osSingleContn = "OS";
                if (tt.Rows.Count > 0)
                {
                    if ("EX".Equals(tt.Rows[0]["Single_OS_Consider_as"].ToString()))
                    {
                        osSingleContn = "EX";
                    }
                    else
                    {
                        osSingleContn = "OS";
                    }
                }

                 if (tt.Rows.Count > 0)
                {
                    if ("Y".Equals(tt.Rows[0]["Row_wise_textbox"].ToString()))
                    {
                        grdExpMain.Columns[9].Visible = true;
                        grdExpMain.Columns[10].Visible = true;

                    }
                }
                // DataTable contacts = expenseDataset.Tables[0];
                //DataTable tb22 = placeDataset.Tables[0];

                DataTable t1 = expenseDataset.Tables[0];
                if (t1.Rows.Count <= 0)
                {
                    btnSave.Visible = false;
                }
                DataTable t2 = placeDataset.Tables[0];

                foreach (DataRow row in t1.Rows)
                {
                    String filter = "Activity_Date='" + row["Activity_Date"].ToString() + "'";
                    DataRow[] rows = t2.Select(filter);
                    if (!(row["Worktype_Name_B"].Equals("Field Work")))
                    {
                        filter = "Work_Type_Name='" + row["Worktype_Name_B"].ToString() + "'";
                        DataRow[] ss = owt.Select(filter);
                        if (ss.Count() > 0)
                        {
                            row["Territory_Cat"] = ss[0]["Allow_type"];
                        }
                    }

                    foreach (DataRow r in rows)
                    {

                        if (row["Territory_Name"] != null && row["Territory_Name"].ToString() != "")
                        {
                            row["Territory_Name"] = row["Territory_Name"].ToString() + "," + r["Territory_Name"] + "(" + r["Territory_Cat"].ToString() + "-" + r["cnt"].ToString() + ")";
                        }
                        else
                        {
                            row["Territory_Name"] = r["Territory_Name"] + "(" + r["Territory_Cat"].ToString() + "-" + r["cnt"].ToString() + ")";
                        }

                        String old = "";
                        String curr = "";
                        string curr1 = r["Hill_station"].ToString();

                        if ((curr1 != "" || curr1 != null) && curr1 == "Y")
                        {
                            row["Hill_Station"] = "Y";
                        }
                        if (row["Territory_Cat"] != null)
                        {
                            old = row["Territory_Cat"].ToString();
                        }
                        if (r["Territory_Cat"] != null)
                        {
                            curr = r["Territory_Cat"].ToString();
                        }
                        if (old == "")
                        {
                            row["Territory_Cat"] = curr;
                        }
                        else if (old.Equals("OS-EX"))
                        {
                        }
                        else if (curr.Equals("OS-EX"))
                        {
                            row["Territory_Cat"] = curr;
                        }
                        else if (curr.Equals("OS") && !old.Equals("OS-EX"))
                        {
                            row["Territory_Cat"] = curr;
                        }
                        else if (old.Equals("OS"))
                        {
                        }
                        else if (old.Equals("EX"))
                        {
                        }
                        else if (old.Equals("HQ") && curr.Equals("EX"))
                        {
                            row["Territory_Cat"] = curr;
                        }
                        else
                        {
                            row["Territory_Cat"] = curr;
                        }
                    }
                }
                t1.Columns.Add("PrevType");
                t1.Columns.Add("NextType");
                t1.Columns.Add("Allowance");
                t1.Columns.Add("Distance");
                t1.Columns.Add("From_place");
                t1.Columns.Add("To_place");
                t1.Columns.Add("Fare");
                t1.Columns.Add("Total");
                t1.Columns.Add("catTemp");
                t1.Columns.Add("PrevPlace");
                t1.Columns.Add("NextPlace");
                t1.Columns.Add("rw_amount");
                
                t1.Rows.Add();
                string toPlace = "";
                double tDistance = 0;
                for (int i = 0; i < t1.Rows.Count; i++)
                {
                    try
                    {

                        int prevIndex = (i == 0 ? i : i - 1);
                        int nextIndex = (i == t1.Rows.Count - 1 ? i : i + 1);
                        DataRow currRow = t1.Rows[i];
                        DataRow prevRow = t1.Rows[prevIndex];
                        DataRow nextRow = t1.Rows[nextIndex];
                        currRow["PrevType"] = prevRow["Territory_Cat"];
                        currRow["NextType"] = nextRow["Territory_Cat"];
                        String prev = currRow["PrevType"].ToString();
                        String next = currRow["PrevType"].ToString();
                        currRow["PrevPlace"] = prevRow["Territory_Name"];
                        currRow["NextPlace"] = nextRow["Territory_Name"];
                        currRow["Allowance"] = (currRow["Territory_Cat"] == null ? "0" : (currRow["Territory_Cat"].ToString() == "HQ" ? hq : currRow["Territory_Cat"].ToString() == "OS" ? os : currRow["Territory_Cat"].ToString() == "EX" ? ex : currRow["Territory_Cat"].ToString() == "OS-EX" ? os : "0"));
                        String nextPlace = currRow["NextPlace"].ToString();
                        String currPlace = currRow["Territory_Name"].ToString();
                        string prevPlace = currRow["PrevPlace"].ToString();
                        String currCatType = "";
                        String prevCatType = "";
                        String nextCatType = "";


                        if (currRow["Territory_Cat"] != null)
                        {
                            currCatType = currRow["Territory_Cat"].ToString();
                        }
                        if (prevRow["prevType"] != null)
                        {
                            prevCatType = currRow["prevType"].ToString();
                        }
                        if (nextRow["nextType"] != null)
                        {
                            nextCatType = currRow["nextType"].ToString();

                        }
                        currRow["catTemp"] = currCatType;
                        //if ((currRow["Worktype_Name_B"].Equals("Field Work")) || currRow["Activity_Date"].ToString() == null || currRow["Activity_Date"].ToString() == "")
                        // {
                        if (currCatType == "HQ")
                        {
                            currRow["From_place"] = "";
                            currRow["To_place"] = "";
                            currRow["Distance"] = "0";
                            currRow["Fare"] = 0;
                            double allow;
                            if (currRow["Hill_Station"].ToString() == "Y")
                            {
                                currRow["Allowance"] = hill;
                                allow = Convert.ToDouble(hill.ToString());
                            }
                            else
                            {
                                currRow["Allowance"] = hq;
                                allow = Convert.ToDouble(currRow["Allowance"].ToString());
                            }
                            // currRow["Allowance"] = hq;
                            currRow["Total"] = allow;
                            //double allow = Convert.ToDouble(currRow["Allowance"].ToString());
                            totalAllowance = totalAllowance + allow;
                            grandTotal = grandTotal + allow;
                            currRow["Territory_Name"] = getDisplayPlaceOfWork(currRow["Territory_Name"].ToString());

                        }
                        else if (currCatType == "EX")
                        {
                            dsExDist = Exp.getExDistance(divcode, sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
                            DataTable exDistTab = dsExDist.Tables[0];
                            if (currRow["Worktype_Name_B"].Equals("Field Work"))
                            {
                                currRow["From_place"] = currRow["sf_hq"];
                                currRow["To_place"] = getDisplayToPlaces(currRow["Territory_Name"].ToString());
                                currRow["Territory_Name"] = getDisplayPlaceOfWork(currRow["Territory_Name"].ToString());
                            }
                            String filter = "adate='" + currRow["Activity_Date"].ToString() + "'";
                            DataRow[] rows = exDistTab.Select(filter);
                            int d = 0;
                            foreach (DataRow r in rows)
                            {
                                d = Convert.ToInt32(r["dist"].ToString());
                                currRow["Distance"] = d;
                            }


                            double totFare = 0;

                            int inddist = d / 2;
                            if (rng_km_oneway.ToString() == "1")
                            {
                                String filter4 = "OneWayKms='" + inddist + "'";
                                DataRow[] rows4 = tt1.Select(filter4);
                                foreach (DataRow r4 in rows4)
                                {
                                    totFare = Convert.ToDouble(r4["Amount"].ToString()) * 2;
                                }

                            }
                            else
                            {
                                totFare = d * fare;
                                if (range > 0)
                                {
                                    totFare = rangeDistanceCalc(d, totFare, inddist);
                                }
                            }



                            currRow["Fare"] = Math.Round(totFare, 2);
                            double allow;
                            if (currRow["Hill_Station"].ToString() == "Y")
                            {
                                currRow["Allowance"] = hill;
                                allow = Convert.ToDouble(hill.ToString());
                            }
                            else
                            {
                                currRow["Allowance"] = ex;
                                allow = Convert.ToDouble(currRow["Allowance"].ToString());
                            }

                            double total = Math.Round(totFare, 2) + allow;
                            currRow["Total"] = total;
                            totalAllowance = totalAllowance + allow;
                            totalDistance = totalDistance + d;
                            totalFare = totalFare + Math.Round(totFare, 2);
                            grandTotal = grandTotal + total;
                        }
                        else if ((!currRow["Worktype_Name_B"].Equals("Field Work")) && currRow["Activity_Date"].ToString() != null && currRow["Activity_Date"].ToString() != "")
                        {
                            double allow1 = 0;
                            if (!currRow["Worktype_Name_B"].Equals("Field Work") && (currCatType.Equals("VA") || currCatType.Equals("FA")))
                            {
                                DataTable allDT = null;
                                if (currCatType.Equals("VA") && !VA)
                                {
                                    allDT = Exp.getVA_FA_Details(sfcode, divcode, "VA");

                                    for (int j = 0; j < allDT.Rows.Count; j++)
                                    {
                                        DataRow row = allDT.Rows[j];
                                        allowValues[row["Work_Type_Name"].ToString()] = row["Wtype_Fixed_Column" + (j + 1)].ToString();
                                    }
                                    VA = true;

                                }
                                else if (currCatType.Equals("FA") && !FA)
                                {
                                    allDT = Exp.getVA_FA_Details(sfcode, divcode, "FA");
                                    foreach (DataRow row in allDT.Rows)
                                    {
                                        allowValues[row["Work_Type_Name"].ToString()] = row["fixed_amount"].ToString();
                                    }
                                    FA = true;
                                }
                                allow1 = Convert.ToDouble(allowValues[currRow["Worktype_Name_B"].ToString()]);
                                currRow["Allowance"] = allow1;

                            }
                            currRow["From_place"] = "";
                            currRow["To_place"] = "";
                            currRow["Distance"] = "0";
                            currRow["Fare"] = 0;
                            currRow["Allowance"] = currCatType == "HQ" ? hq : currCatType == "EX" ? ex : currCatType == "OS" ? os : allow1.ToString();
                            currRow["Total"] = currCatType == "HQ" ? hq : currCatType == "EX" ? ex : currCatType == "OS" ? os : allow1.ToString();
                            double allow = Convert.ToDouble(currRow["Allowance"].ToString());
                            totalAllowance = totalAllowance + allow;
                            grandTotal = grandTotal + allow;
                            currRow["Territory_Name"] = getDisplayPlaceOfWork(currRow["Territory_Name"].ToString());
                        }
                        else if ((currCatType.Equals("OS") || currCatType.Equals("OS-EX")) && (prevCatType.Equals("HQ") || prevCatType.Equals("EX") || prevCatType.Equals("AA-FA") || prevCatType.Equals("NA") || prevCatType.Equals("") || prevCatType.Equals("AS-FE") || prevCatType.Equals("FA") || i == 0) && (nextCatType.Equals("HQ") || nextCatType.Equals("EX") || nextCatType.Equals("NA") || nextCatType.Equals("") || nextCatType.Equals("AS-FE") || nextCatType.Equals("AS-FA") || nextCatType.Equals("FA") || nextCatType.Equals("AA-FA")))
                        {
                            int osexdist = 0;
                            if ("EX".Equals(osSingleContn))
                            {
                                if (currCatType.Equals("OS") || currCatType.Equals("OS-EX"))
                                {
                                    currRow["Allowance"] = ex;
                                    currRow["Territory_Cat"] = "EX";
                                }

                            }
                            else
                            {
                                if (currCatType.Equals("OS") || currCatType.Equals("OS-EX"))
                                {
                                    currRow["Allowance"] = os;
                                    currRow["Territory_Cat"] = "OS";
                                }

                            }
                            if (currRow["Hill_Station"].ToString() == "Y")
                            {
                                currRow["Allowance"] = hill;

                            }
                            currRow["From_place"] = currRow["sf_hq"];
                            if (toPlace != "")
                                toPlace = toPlace + "," + currRow["Territory_Name"];
                            else
                            {
                                toPlace = currRow["Territory_Name"].ToString();
                            }
                            toPlace = getDistinctPlaces(toPlace);
                            pList.Add(currRow["Territory_Name"].ToString());

                            string p = getDisplayToPlaces(toPlace);
                            string pp1 = getDisplayRemoveHQEXPlaces(toPlace);
                            currRow["To_place"] = p;
                            currRow["Territory_Name"] = getDisplayPlaceOfWork(currRow["Territory_Name"].ToString());

                            int osDistance;

                            string osFrmCode;
                            double OSEXRangeDist = 0;
                            bool OStoOS = false;
                            OStoOS = isOStoOSRelation(Exp);
                            if (OStoOS)
                            {
                                getExpenseAlloscondition(Exp, "S-END", pp1, out osDistance, "", currCatType);
                            }
                            else
                            {
                                if (currCatType.Equals("OS-EX"))
                                {

                                    getOsEXFrmCode(Exp, currPlace, out osDistance, out osFrmCode);
                                    osexdist = osDistance;
                                    osDistance = getOsExDistance(Exp, toPlace, osDistance, osFrmCode, out OSEXRangeDist);
                                }
                                else
                                {
                                    getSingleOsDistAndFrmCode(Exp, toPlace, out osDistance, out osFrmCode);
                                    osexdist = osDistance;
                                }
                            }
                            currRow["Distance"] = osDistance;
                            double distrnd = osDistance / 2;
                            int singleosdist = osDistance / 2;
                            double totFare = 0;

                            if (rng_km_oneway.ToString() == "1")
                            {
                                String filter4 = "OneWayKms='" + singleosdist + "'";
                                DataRow[] rows4 = tt1.Select(filter4);
                                foreach (DataRow r4 in rows4)
                                {
                                    totFare = Convert.ToDouble(r4["Amount"].ToString()) * 2;
                                }

                            }
                            else
                            {
                                totFare = osDistance * fare;
                                if (range > 0)
                                {

                                    totFare = OSEXRangeDist + rangeDistanceCalcOS(osexdist, totFare, osexdist / 2);

                                }
                            }


                            currRow["Fare"] = Math.Round(totFare, 2);
                            double allow;
                            if (currRow["Hill_Station"].ToString() == "Y")
                            {

                                allow = Convert.ToDouble(hill.ToString());
                            }
                            else
                            {

                                allow = Convert.ToDouble(currRow["Allowance"].ToString());
                            }

                            double total = Math.Round(totFare, 2) + allow;
                            currRow["Total"] = total;
                            totalAllowance = totalAllowance + allow;
                            totalDistance = totalDistance + osDistance;
                            totalFare = totalFare + Math.Round(totFare, 2);
                            grandTotal = grandTotal + total;
                            pList = new ArrayList();
                            toPlace = "";
                        }
                        else if ((currCatType.Equals("OS") || currCatType.Equals("OS-EX")) && (nextCatType.Equals("HQ") || nextCatType.Equals("EX") || nextCatType.Equals("NA") || nextCatType.Equals("") || nextCatType.Equals("AS-FA") || nextCatType.Equals("AS-FE") || nextCatType.Equals("FA") || nextCatType.Equals("AA-FA")))
                        {
                            if ("EX".Equals(osContn))
                            {
                                if (currCatType.Equals("OS") || currCatType.Equals("OS-EX"))
                                {
                                    currRow["Allowance"] = ex;
                                    currRow["Territory_Cat"] = "EX";
                                }

                            }
                            else
                            {
                                if (currCatType.Equals("OS") || currCatType.Equals("OS-EX"))
                                {
                                    currRow["Allowance"] = os;
                                    currRow["Territory_Cat"] = "OS";
                                }

                            }
                            if (currRow["Hill_Station"].ToString() == "Y")
                            {
                                currRow["Allowance"] = hill;

                            }
                            bool isPvPkg = false;
                            int osDistance;
                            string osFrmCode;
                            if (prevPlace != "")
                            {
                                if (currCatType.Equals("OS-EX"))
                                {



                                    getOsEXFrmCode(Exp, currPlace, out osDistance, out osFrmCode);


                                    isPvPkg = isRelationPrev(Exp, currPlace, prevPlace, currCatType, prevCatType, osFrmCode);
                                }
                                else if (currCatType.Equals("OS"))
                                {


                                    getOsDistAndFrmCode(Exp, currPlace, out osDistance, out osFrmCode);

                                    isPvPkg = isOSRelationPrev(Exp, currPlace, prevPlace, currCatType, prevCatType, osFrmCode);
                                }
                            }
                            // osFlag = false;
                            currRow["From_place"] = currRow["sf_hq"];
                            if (toPlace != "")
                                toPlace = toPlace + "," + currRow["Territory_Name"];
                            else
                            {
                                toPlace = currRow["Territory_Name"].ToString();
                            }
                            pList.Add(currRow["Territory_Name"].ToString());
                            currRow["Territory_Name"] = getDisplayPlaceOfWork(currRow["Territory_Name"].ToString());
                            string places = getDistinctPlaces(toPlace);
                            //currRow["To_place"] = getDisplayToPlaces(places);
                            string p = getDisplayToPlaces(places);
                            string pp1 = getDisplayRemoveHQEXPlaces(places);
                            currRow["To_place"] = p;
                            double OSEXRangeDist = 0;
                            int individualDis = 0;
                            double distrnd1 = 0;
                            double distrnd2 = 0;
                            double distrnd3 = 0;
                            bool OStoOS = false;
                            OStoOS = isOStoOSRelation(Exp);
                            if (OStoOS)
                            {
                                string pPlace = getSingleOsDistinctPlacesQry(prevPlace);
                                String[] s = pPlace.Split(',');
                                string withsingle = s[s.Length - 1];
                                string pp = withsingle.Substring(1, withsingle.Length - 2);
                                getExpenseAlloscondition(Exp, "END", pp1, out osDistance, pp, currCatType);
                                distrnd1 = osDistance;


                            }
                            else
                            {
                                if ((currCatType.Equals("OS") || currCatType.Equals("OS-EX")) && (prevCatType.Equals("OS") || prevCatType.Equals("OS-EX")) && isPvPkg == false)
                                {
                                    // getOsDistAndFrmCode(Exp, places, out osDistance, out osFrmCode);
                                    getSingleOsDistAndFrmCode(Exp, places, out osDistance, out osFrmCode);
                                    individualDis = osDistance / 2;

                                }
                                else
                                {
                                    getOsDistAndFrmCodeNext(Exp, places, out osDistance, out osFrmCode);
                                    individualDis = osDistance;

                                }
                                

                                osDistance = getOsExDistanceOS(Exp, places, osDistance, osFrmCode, out OSEXRangeDist);

                                if (individualDis == osDistance)
                                {
                                    distrnd1 = osDistance;
                                }
                                else
                                {
                                    distrnd1 = individualDis;
                                    distrnd2 = osDistance - individualDis;
                                    distrnd3 = distrnd2 / 2;
                                }

                            }
                            if (currCatType.Equals("OS-EX"))
                            {
                                //individualDis = osDistance - individualDis;
                            }

                            tDistance = tDistance + osDistance;
                            currRow["Distance"] = tDistance;

                            //double totFare = osDistance * fare;
                            //if (range > 0)
                            //{
                            //    totFare = OSEXRangeDist + rangeDistanceCalc(individualDis, totFare, individualDis);
                            //}
                            double distrnd = 0;
                            int onewaydist = 0;
                            if ((currCatType.Equals("OS") || currCatType.Equals("OS-EX")) && (prevCatType.Equals("OS") || prevCatType.Equals("OS-EX")) && isPvPkg == false)
                            {
                                onewaydist = 1;
                                distrnd = tDistance / 2;
                            }
                            else
                            {

                                distrnd = tDistance;
                            }
                            double totFare = 0;
                            double tott1 = 0;
                            double tott2 = 0;
                            if (distrnd1 == 0)
                                distrnd1 = distrnd;
                            if (rng_km_oneway.ToString() == "1")
                            {
                                String filter4 = "OneWayKms='" + distrnd1 + "'";
                                DataRow[] rows4 = tt1.Select(filter4);
                                foreach (DataRow r4 in rows4)
                                {
                                    if (rng_km_oneway.ToString() == "1")
                                    {
                                        tott1 = Convert.ToDouble(r4["Amount"].ToString());
                                    }

                                }
                                String filter6 = "OneWayKms='" + distrnd3 + "'";
                                DataRow[] rows6 = tt1.Select(filter6);
                                foreach (DataRow r6 in rows6)
                                {
                                    if (rng_km_oneway.ToString() == "1")
                                    {
                                        tott2 = Convert.ToDouble(r6["Amount"].ToString()) * 2;
                                    }

                                }
                                totFare = tott1 + tott2;

                            }
                            else
                            {
                                totFare = osDistance * fare;

                                if (range > 0)
                                {

                                    // totFare = OSEXRangeDist + rangeDistanceCalc(osDistance, totFare, individualDis);
                                    if ((currCatType.Equals("OS") || currCatType.Equals("OS-EX")) && (prevCatType.Equals("OS") || prevCatType.Equals("OS-EX")) && isPvPkg == false)
                                    {
                                        // totFare = OSEXRangeDist + rangeDistanceCalcOS(individualDis, totFare, individualDis / 2);
                                        totFare = OSEXRangeDist + rangeDistanceCalc(osDistance, totFare, individualDis);
                                    }
                                    else
                                    {
                                        totFare = OSEXRangeDist + rangeDistanceCalcOS(individualDis, totFare, individualDis);
                                    }

                                }
                            }
                            currRow["Fare"] = Math.Round(totFare, 2);
                            double allow;
                            if (currRow["Hill_Station"].ToString() == "Y")
                            {
                                //currRow["Allowance"] = hill;
                                allow = Convert.ToDouble(hill.ToString());
                            }
                            else
                            {
                                // currRow["Allowance"] = ex;
                                allow = Convert.ToDouble(currRow["Allowance"].ToString());
                            }
                            // double allow = Convert.ToDouble(currRow["Allowance"].ToString());
                            double total = Math.Round(totFare, 2) + allow;
                            currRow["Total"] = total;
                            totalAllowance = totalAllowance + allow;
                            totalDistance = totalDistance + osDistance;
                            totalFare = totalFare + Math.Round(totFare, 2);
                            grandTotal = grandTotal + total;

                            toPlace = "";
                            // osCalculated = false;
                            tDistance = 0;

                            pList = new ArrayList();
                        }

                        else if ((currCatType.Equals("OS") || currCatType.Equals("OS-EX")) && (nextCatType.Equals("OS") || nextCatType.Equals("OS-EX") || nextCatType.Equals("")))
                        {
                            //  osFlag = true;

                            bool isPkg = false;
                            bool isPvPkg = false;
                            if (currCatType.Equals("OS-EX"))
                            {


                                int osDistance;
                                string osFrmCode;
                                getOsEXFrmCode(Exp, currPlace, out osDistance, out osFrmCode);


                                isPkg = isRelation(Exp, currPlace, nextPlace, currCatType, nextCatType, osFrmCode);
                            }
                            else if (currCatType.Equals("OS"))
                            {

                                int osDistance;
                                string osFrmCode;
                                getOsDistAndFrmCode(Exp, currPlace, out osDistance, out osFrmCode);

                                isPkg = isOSRelation(Exp, currPlace, nextPlace, currCatType, nextCatType, osFrmCode);
                            }
                            if (i != 0 && prevPlace != "")
                            
                            {
                                if (currCatType.Equals("OS-EX"))
                                {

                                    int osDistance;
                                    string osFrmCode;

                                    getOsEXFrmCode(Exp, currPlace, out osDistance, out osFrmCode);


                                    isPvPkg = isRelationPrev(Exp, currPlace, prevPlace, currCatType, prevCatType, osFrmCode);
                                }
                                else if (currCatType.Equals("OS"))
                                {

                                    int osDistance;
                                    string osFrmCode;
                                    getOsDistAndFrmCode(Exp, currPlace, out osDistance, out osFrmCode);

                                    isPvPkg = isOSRelationPrev(Exp, currPlace, prevPlace, currCatType, prevCatType, osFrmCode);
                                }
                            }
                            bool OStoOS = false;
                            OStoOS = isOStoOSRelation(Exp);
                            if (OStoOS)
                            {
                                int osDistance = 0;

                                currRow["From_place"] = currRow["sf_hq"];
                                toPlace = currRow["Territory_Name"].ToString();
                                pList.Add(currRow["Territory_Name"].ToString());
                                currRow["Territory_Name"] = getDisplayPlaceOfWork(currRow["Territory_Name"].ToString());
                                string places = getDistinctPlaces(toPlace);
                                string p = getDisplayToPlaces(places);
                                string pp1 = getDisplayRemoveHQEXPlaces(places);
                                currRow["To_place"] = p;
                                if (i != 0 && (prevCatType.Equals("OS") || prevCatType.Equals("OS-EX")))
                                {

                                    string pPlace = getSingleOsDistinctPlacesQry(prevPlace);


                                    String[] s = pPlace.Split(',');
                                    string withsingle = s[s.Length - 1];
                                    string pp = withsingle.Substring(1, withsingle.Length - 2);
                                    getExpenseAlloscondition(Exp, "START", pp1, out osDistance, pp, currCatType);
                                }
                                else
                                {
                                    getExpenseAlloscondition(Exp, "START", pp1, out osDistance, "", currCatType);
                                }
                                // getExpenseAlloscondition(Exp, "START", p, out osDistance, "");

                                tDistance = tDistance + osDistance;
                                currRow["Distance"] = tDistance;
                                double totFare = 0;
                                if (rng_km_oneway.ToString() == "1")
                                {
                                    String filter4 = "OneWayKms='" + tDistance + "'";
                                    DataRow[] rows4 = tt1.Select(filter4);
                                    foreach (DataRow r4 in rows4)
                                    {

                                        totFare = Convert.ToDouble(r4["Amount"].ToString());
                                    }

                                }

                                else
                                {
                                    totFare = osDistance * fare;
                                }
                                currRow["Fare"] = Math.Round(totFare, 2);
                                if (currRow["Hill_Station"].ToString() == "Y")
                                {
                                    currRow["Allowance"] = hill;

                                }
                                double allow;
                                if (currRow["Hill_Station"].ToString() == "Y")
                                {
                                    // currRow["Allowance"] = hill;
                                    allow = Convert.ToDouble(hill.ToString());
                                }
                                else
                                {
                                    // currRow["Allowance"] = ex;
                                    allow = Convert.ToDouble(currRow["Allowance"].ToString());
                                }
                                // double allow = Convert.ToDouble(currRow["Allowance"].ToString());
                                double total = Math.Round(totFare, 2) + allow;
                                currRow["Total"] = total;
                                totalAllowance = totalAllowance + allow;
                                totalDistance = totalDistance + osDistance;
                                totalFare = totalFare + Math.Round(totFare, 2);
                                grandTotal = grandTotal + total;

                                toPlace = "";
                                tDistance = 0;

                                pList = new ArrayList();

                            }

                            else
                            {
                                if (currRow["Territory_Name"].ToString() != "" && isPkg && currCatType.Equals("OS") && (prevCatType.Equals("OS") || prevCatType.Equals("OS-EX")) && prevPlace != "" && isPvPkg == true)
                                {
                                    currRow["From_place"] = "";
                                    currRow["To_place"] = "";
                                    currRow["Distance"] = "0";
                                    currRow["Fare"] = 0;
                                    if (toPlace != "")
                                    {
                                        toPlace = toPlace + "," + currRow["Territory_Name"];
                                    }
                                    else
                                    {
                                        toPlace = currRow["Territory_Name"].ToString();
                                    }
                                    pList.Add(currRow["Territory_Name"].ToString());
                                    currRow["Territory_Name"] = getDisplayPlaceOfWork(currRow["Territory_Name"].ToString());

                                    //int osDistance;
                                    //string osFrmCode;
                                    //getOsDistAndFrmCode(Exp, currRow["Territory_Name"].ToString(), out osDistance, out osFrmCode);
                                    //osDistance = getOsExDistance(Exp, currRow["Territory_Name"].ToString(), osDistance, osFrmCode);
                                    //tDistance = tDistance + osDistance;
                                    //totalDistance = totalDistance + totalDistance;
                                    //getSingleOsDistAndFrmCode(Exp, toPlace, out osDistance, out osFrmCode);

                                    if (currRow["Hill_Station"].ToString() == "Y")
                                    {
                                        currRow["Allowance"] = hill;

                                    }
                                    double allow;
                                    if (currRow["Hill_Station"].ToString() == "Y")
                                    {
                                        // currRow["Allowance"] = hill;
                                        allow = Convert.ToDouble(hill.ToString());
                                    }
                                    else
                                    {
                                        // currRow["Allowance"] = ex;
                                        allow = Convert.ToDouble(currRow["Allowance"].ToString());
                                    }
                                    //double allow = Convert.ToDouble(currRow["Allowance"].ToString());
                                    currRow["Total"] = allow;
                                    grandTotal = grandTotal + allow;
                                    totalAllowance = totalAllowance + allow;
                                }
                                else
                                {
                                    //currRow["Allowance"] = ex;
                                    // currRow["Territory_Cat"] = "EX";
                                    currRow["From_place"] = currRow["sf_hq"];
                                    if (toPlace != "")
                                        toPlace = toPlace + "," + currRow["Territory_Name"];
                                    else
                                    {
                                        toPlace = currRow["Territory_Name"].ToString();
                                    }
                                    pList.Add(currRow["Territory_Name"].ToString());
                                    currRow["Territory_Name"] = getDisplayPlaceOfWork(currRow["Territory_Name"].ToString());
                                    string places = getDistinctPlaces(toPlace);
                                    currRow["To_place"] = getDisplayToPlaces(places);
                                    int osDistance;
                                    string osFrmCode;
                                    double OSEXRangeDist = 0;
                                    int individualDis;
                                    int indosex = 0;
                                    int singleos = 0;
                                    //if ((currCatType.Equals("OS") || currCatType.Equals("OS-EX")) && (prevCatType.Equals("HQ") || prevCatType.Equals("EX") || prevCatType.Equals("NA") || prevCatType.Equals("")))
                                    //{
                                    //    getOsDistAndFrmCodeNext(Exp, places, out osDistance, out osFrmCode);
                                    //    individualDis = osDistance;
                                    //    osDistance = getOsExDistance(Exp, places, osDistance, osFrmCode, out OSEXRangeDist);
                                    //}
                                    //else
                                    //{
                                    //    if ((currCatType.Equals("OS") || currCatType.Equals("OS-EX")) && isPkg == false)
                                    //    {
                                    //        getOsDistAndFrmCodeNext(Exp, places, out osDistance, out osFrmCode);
                                    //        individualDis = osDistance;
                                    //        osDistance = getOsExDistance(Exp, places, osDistance, osFrmCode, out OSEXRangeDist);
                                    //    }
                                    //    else
                                    //    {
                                    //        getOsDistAndFrmCodeSameOSEX(Exp, places, out osDistance, out osFrmCode);
                                    //        individualDis = osDistance;
                                    //        osDistance = getOsExDistanceSameOSEX(Exp, places, osDistance, osFrmCode, out OSEXRangeDist);
                                    //    }
                                    //}
                                    if ((currCatType.Equals("OS") || currCatType.Equals("OS-EX")) && isPkg == false && (prevCatType.Equals("HQ") || prevCatType.Equals("EX") || prevCatType.Equals("NA") || prevCatType.Equals("") || prevCatType.Equals("FA") || prevCatType.Equals("AA-FA")))
                                    {
                                        singleos = 1;
                                        getOsDistAndFrmCode(Exp, places, out osDistance, out osFrmCode);
                                        individualDis = osDistance / 2;
                                        if (currCatType.Equals("OS"))
                                        {
                                            getSingleOsDistAndFrmCode(Exp, places, out osDistance, out osFrmCode);
                                        }
                                        else
                                        {
                                            osDistance = getOsExDistance(Exp, places, osDistance, osFrmCode, out OSEXRangeDist);
                                        }
                                        if ("EX".Equals(osSingleContn))
                                        {
                                            if (currCatType.Equals("OS") || currCatType.Equals("OS-EX"))
                                            {
                                                currRow["Allowance"] = ex;
                                                currRow["Territory_Cat"] = "EX";
                                            }
                                        }
                                    }
                                    else if ((currCatType.Equals("OS") || currCatType.Equals("OS-EX")) && isPkg == false && prevPlace != "" && isPvPkg == false)
                                    {
                                        singleos = 1;
                                        getOsDistAndFrmCode(Exp, places, out osDistance, out osFrmCode);
                                        individualDis = osDistance / 2;
                                        osDistance = getOsExDistance(Exp, places, osDistance, osFrmCode, out OSEXRangeDist);
                                        if ("EX".Equals(osSingleContn))
                                        {
                                            if (currCatType.Equals("OS") || currCatType.Equals("OS-EX"))
                                            {
                                                currRow["Allowance"] = ex;
                                                currRow["Territory_Cat"] = "EX";
                                            }
                                        }

                                    }
                                    else if ((currCatType.Equals("OS") || currCatType.Equals("OS-EX")) && isPkg == true && prevPlace != "" && isPvPkg == false)
                                    {
                                        indosex = 1;
                                        getOsDistAndFrmCodeNext(Exp, places, out osDistance, out osFrmCode);
                                        individualDis = osDistance;
                                        osDistance = getOsExDistanceOS(Exp, places, osDistance, osFrmCode, out OSEXRangeDist);

                                    }
                                    else if ((currCatType.Equals("OS") || currCatType.Equals("OS-EX")) && (prevCatType.Equals("HQ") || prevCatType.Equals("EX") || prevCatType.Equals("NA") || prevCatType.Equals("") || prevCatType.Equals("FA") || prevCatType.Equals("AA-FA")))
                                    {
                                        getOsDistAndFrmCodeNext(Exp, places, out osDistance, out osFrmCode);
                                        individualDis = osDistance;
                                        osDistance = getOsExDistanceOS(Exp, places, osDistance, osFrmCode, out OSEXRangeDist);
                                    }
                                    else if ((currCatType.Equals("OS") || currCatType.Equals("OS-EX")) && isPkg == false)
                                    {
                                        indosex = 1;
                                        getOsDistAndFrmCodeNext(Exp, places, out osDistance, out osFrmCode);
                                        individualDis = osDistance;
                                        osDistance = getOsExDistanceOS(Exp, places, osDistance, osFrmCode, out OSEXRangeDist);
                                    }

                                    else
                                    {
                                        indosex = 2;
                                        getOsDistAndFrmCodeSameOSEX(Exp, places, out osDistance, out osFrmCode);
                                        individualDis = osDistance;
                                        osDistance = getOsExDistanceSameOSEX(Exp, places, osDistance, osFrmCode, out OSEXRangeDist);
                                    }
                                    tDistance = tDistance + osDistance;
                                    currRow["Distance"] = tDistance;

                                    double distrnd;
                                    double totFare = 0;
                                    if (indosex == 2 || singleos == 1)
                                    {
                                        distrnd = tDistance / 2;
                                    }
                                    else
                                    {
                                        distrnd = tDistance;
                                    }
                                    if (rng_km_oneway.ToString() == "1")
                                    {
                                        String filter4 = "OneWayKms='" + distrnd + "'";
                                        DataRow[] rows4 = tt1.Select(filter4);
                                        foreach (DataRow r4 in rows4)
                                        {
                                            if (indosex == 2 || singleos == 1)
                                            {
                                                totFare = Convert.ToDouble(r4["Amount"].ToString()) * 2;
                                            }
                                            else
                                            {
                                                totFare = Convert.ToDouble(r4["Amount"].ToString());
                                            }


                                        }

                                    }
                                    else
                                    {
                                        if ((currCatType.Equals("OS") || currCatType.Equals("OS-EX")) && isPkg == false && (prevCatType.Equals("HQ") || prevCatType.Equals("EX") || prevCatType.Equals("NA") || prevCatType.Equals("") || prevCatType.Equals("FA") || prevCatType.Equals("AA-FA")))
                                        {
                                            distrnd = tDistance / 2;
                                        }
                                        else
                                        {
                                            distrnd = tDistance / 2;
                                        }

                                        if (range > 0)
                                        {

                                            if (indosex == 1)
                                            {
                                                if (currCatType.Equals("OS-EX"))
                                                {
                                                    totFare = OSEXRangeDist + rangeDistanceCalcOS(individualDis, totFare, individualDis);
                                                }
                                                else
                                                {
                                                    totFare = OSEXRangeDist + rangeDistanceCalcOS(osDistance, totFare, individualDis);
                                                }
                                            }
                                            else if (indosex == 2)
                                            {
                                                totFare = OSEXRangeDist;
                                            }
                                            else
                                            {
                                                if (currCatType.Equals("OS-EX"))
                                                {

                                                    totFare = OSEXRangeDist + rangeDistanceCalc(individualDis, totFare, individualDis);
                                                }
                                                else
                                                {
                                                    totFare = OSEXRangeDist + rangeDistanceCalc(osDistance, totFare, individualDis);

                                                }
                                            }


                                        }

                                        else
                                        {


                                            totFare = tDistance * fare;

                                        }
                                    }

                                    currRow["Fare"] = Math.Round(totFare, 2);
                                    if (currRow["Hill_Station"].ToString() == "Y")
                                    {
                                        currRow["Allowance"] = hill;

                                    }
                                    double allow;
                                    if (currRow["Hill_Station"].ToString() == "Y")
                                    {
                                        // currRow["Allowance"] = hill;
                                        allow = Convert.ToDouble(hill.ToString());
                                    }
                                    else
                                    {
                                        // currRow["Allowance"] = ex;
                                        allow = Convert.ToDouble(currRow["Allowance"].ToString());
                                    }
                                    //double allow = Convert.ToDouble(currRow["Allowance"].ToString());
                                    double total = Math.Round(totFare, 2) + allow;
                                    currRow["Total"] = total;
                                    totalAllowance = totalAllowance + allow;
                                    totalDistance = totalDistance + osDistance;
                                    totalFare = totalFare + Math.Round(totFare, 2);
                                    grandTotal = grandTotal + total;

                                    toPlace = "";
                                    // osCalculated = false;
                                    tDistance = 0;

                                    pList = new ArrayList();
                                }
                            }
                        }
                        //            else if (!(currRow["Worktype_Name_B"].Equals("Field Work")) && (prevCatType.Equals("OS") || prevCatType.Equals("OS-EX")) && (nextCatType.Equals("OS") || nextCatType.Equals("OS-EX") || nextCatType.Equals("")))
                        else if (!(currRow["Worktype_Name_B"].Equals("Field Work")) && (prevCatType.Equals("OS") || prevCatType.Equals("OS-EX") || prevCatType.Equals("")))
                        {
                            currRow["Total"] = "0";
                            currRow["From_place"] = "";
                            currRow["To_place"] = "";
                            currRow["Distance"] = "0";
                            currRow["Fare"] = 0;
                            String filter = "Work_Type_Name='" + currRow["Worktype_Name_B"].ToString() + "'";
                            DataRow[] ss = owt.Select(filter);
                            if (ss.Count() > 0)
                            {
                                currRow["catTemp"] = ss[0]["Allow_type"];
                            }
                        }
                        else
                        {
                            double allow = Convert.ToDouble(currRow["Allowance"].ToString());
                            currRow["Total"] = allow;
                            String filter = "Work_Type_Name='" + currRow["Worktype_Name_B"].ToString() + "'";
                            DataRow[] ss = owt.Select(filter);
                            if (ss.Count() > 0)
                            {
                                currRow["Territory_Cat"] = ss[0]["Allow_type"];
                            }
                            if (currRow["Allowance"].ToString().Equals("0"))
                            {
                                currRow["From_place"] = "";
                                currRow["Allowance"] = "";
                                currRow["Distance"] = "0";
                            }
                            else
                            {
                                if (currRow["Worktype_Name_B"].Equals("Field Work"))
                                {
                                    currRow["From_place"] = currRow["sf_hq"];
                                }
                                currRow["Distance"] = "0";
                            }

                            currRow["To_place"] = currRow["Territory_Name"];

                            double totFare = fare;
                            //currRow["Fare"] = totFare;
                            totalAllowance = totalAllowance + allow;
                            totalDistance = totalDistance + 0;
                            //totalFare = totalFare + totFare;
                            grandTotal = grandTotal + allow;

                            toPlace = "";
                        }
                        if (currRow["Activity_Date"].ToString() == null || currRow["Activity_Date"].ToString() == "")
                        {
                            currRow["Allowance"] = totalAllowance;
                            currRow["Distance"] = totalDistance;
                            currRow["Fare"] = Math.Round(totalFare, 2);
                            currRow["Total"] = grandTotal;
                        }
                        if (currRow["Worktype_Name_B"].ToString().Equals("Weekly Off") || currRow["Worktype_Name_B"].ToString().Equals("Holiday"))
                        {
                            currRow["Adate"] = "<span style='background-color:#FFE2D5'>" + currRow["Adate"].ToString() + "</span>";
                            currRow["theDayName"] = "<span style='background-color:#FFE2D5'>" + currRow["theDayName"].ToString() + "</span>";
                        }
                        if (currRow["Hill_Station"].ToString() == "Y")
                        {
                            currRow["Adate"] = "<span style='background-color:#98C157' >" + currRow["Adate"].ToString() + "</span>";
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
                generateEmptyOtherExpControls(Exp);
            }

            DataTable customExpTable = new DataTable();
            customExpTable.Columns.Add("Expense_Parameter_Name");
            customExpTable.Columns.Add("amount");
            customExpTable.Columns.Add("Expense_Parameter_Code");
           
            DataTable expParamsAmnt = Exp.getExpParamAmt(sfcode, divcode);
            double otherExAmnt = 0;
            if (expParamsAmnt.Rows.Count > 0)
            {
                for (int i = 0; i < expParamsAmnt.Rows.Count; i++)
                {
                    string colName = "Fixed_Column" + (i + 1);
                    if (expParamsAmnt.Rows[i][colName].ToString() != "")
                    {
                        otherExAmnt = otherExAmnt + Convert.ToDouble(expParamsAmnt.Rows[i][colName].ToString());
                    }
                    customExpTable.Rows.Add();

                    customExpTable.Rows[customExpTable.Rows.Count - 1]["Expense_Parameter_Name"] = expParamsAmnt.Rows[i]["Expense_Parameter_Name"];
                    customExpTable.Rows[customExpTable.Rows.Count - 1]["Expense_Parameter_Code"] = expParamsAmnt.Rows[i]["Expense_Parameter_Code"];
                    customExpTable.Rows[customExpTable.Rows.Count - 1]["amount"] = expParamsAmnt.Rows[i][colName].ToString() == "" ? "0" : expParamsAmnt.Rows[i][colName];
                }
                otherExpGrid.DataSource = customExpTable;
                otherExpGrid.DataBind();
            }

            // fixedExpense.InnerHtml = "180";
            Othtotal.Value = "0";
            double tot = otherExAmnt + grandTotal + otherExpAmnttot;
            grandTotalName.InnerHtml = Math.Round(tot,0).ToString();


            foreach (GridViewRow gridRow in grdExpMain.Rows)
            {
                Label lblCat = (Label)gridRow.FindControl("lblCat");
                Label lblWorkType = (Label)gridRow.FindControl("lblWorkType");
                Label lblDayName = (Label)gridRow.FindControl("lblDayName");
                HiddenField allowTypeVal = (HiddenField)gridRow.FindControl("allowTypeHidden");
                HiddenField allowTypeHidden = (HiddenField)gridRow.FindControl("allowTypeHidden1");

                Label frmLbl = ((Label)gridRow.FindControl("lblFrom"));
                Label toLbl = ((Label)gridRow.FindControl("lblTo"));
                HiddenField fromHidden = (HiddenField)gridRow.FindControl("fromHidden");
                HiddenField toHidden = (HiddenField)gridRow.FindControl("toHidden");

                DropDownList frmBox = ((DropDownList)gridRow.FindControl("fromPlace"));
                DropDownList toBox = ((DropDownList)gridRow.FindControl("toPlace"));
                DropDownList allowType = ((DropDownList)gridRow.FindControl("AllowType"));
                Label allTypLbl = ((Label)gridRow.FindControl("lblCat"));
                TextBox txtAllow = ((TextBox)gridRow.FindControl("txtAllow"));
                Label allowLbl = ((Label)gridRow.FindControl("lblAllw"));
                TextBox txtFare = ((TextBox)gridRow.FindControl("txtFare"));
                Label fareLbl = ((Label)gridRow.FindControl("lblFare"));
                TextBox txtaddexp = ((TextBox)gridRow.FindControl("txtaddexp")); 

                String filter = "Work_Type_Name='" + lblWorkType.Text + "' and Allow_type='" + allTypLbl.Text + "'";
                String filter1 = "Work_Type_Name='" + lblWorkType.Text + "'";
                string filter2 = "work_Type_Name='" + lblWorkType.Text + "'";
                if ("Field Work".Equals(lblWorkType.Text) && ("".Equals(allTypLbl.Text) || "--Select--".Equals(allTypLbl.Text) || "0".Equals(allTypLbl.Text)))
                {
                    allTypLbl.Text = "AS-FE";
                    allowTypeHidden.Value = "AS-FE";

                }
                if (lblWorkType.Text == "")
                {
                    txtaddexp.Visible = false;
                }
                if (lblWorkType.Text == "Weekly Off" || lblWorkType.Text == "Holiday" || lblWorkType.Text == "Leave" || lblDayName.Text == "Sunday")
                {
                    gridRow.BackColor = System.Drawing.Color.LightSeaGreen; txtaddexp.Visible = false;
                }
                if ("Field Work".Equals(lblWorkType.Text))
                {
                    //if (divcode == "5")
                    //{
                    //    distrng = 300;
                    //}
                    //else
                    //{
                    //    distrng = 100;
                    //}
                    //if (allTypLbl.Text == "EX")
                    //{
                    //    if (dis > distrng)
                    //    {

                    //        txtFare.Visible = true;
                    //        fareLbl.Visible = false;
                    //        txtFare.Text = "";
                    //    }
                    //    else
                    //    {

                    //        txtFare.Visible = true;
                    //        fareLbl.Visible = false;

                    //    }
                    //}
                    DataTable tt = Exp.getMgrAppr(divcode);
                    string osSingleContn = "OS";
                    if (tt.Rows.Count > 0)
                    {
                        if ("EX".Equals(tt.Rows[0]["Single_OS_Consider_as"].ToString()))
                        {
                            osSingleContn = "EX";
                        }
                        else
                        {
                            osSingleContn = "OS";
                        }
                    }


                }
                if ("Field Work".Equals(lblWorkType.Text))
                {
                    if ("0".Equals(fareLbl.Text) && !("HQ".Equals(lblCat.Text)))
                    {
                        txtFare.Visible = true;
                        fareLbl.Visible = false;
                        txtFare.Text = "";
                    }
                    DataRow[] dr1 = ofwtexos.Select(filter1);
                    if (dr1.Count() > 0)
                    {

                        txtFare.Visible = true;
                        txtFare.ReadOnly = true;
                       
                        fareLbl.Visible = false;


                    }
                }
                if ("Field Work".Equals(lblWorkType.Text))
                {
                    DataRow[] dr2 = ofwtos.Select(filter2);
                    if (dr2.Count() > 0)
                    {
                        if (allTypLbl.Text == "OS" || allTypLbl.Text == "OS-EX")
                        {

                            txtFare.Visible = true;
                            fareLbl.Visible = false;


                        }
                    }
                }
                if ("AA-NF".Equals(allowTypeHidden.Value, StringComparison.OrdinalIgnoreCase))
                {

                    allowType.Visible = false;
                    allTypLbl.Visible = true;
                    txtAllow.Visible = false;
                    allowLbl.Visible = true;
                    txtFare.Visible = false;
                    fareLbl.Visible = true;
                    changeFromToCtrl( toLists,  toLbl, toBox, toHidden.Value);
                }
                else if ("NA-FA".Equals(allowTypeHidden.Value, StringComparison.OrdinalIgnoreCase))
                {
                    allowType.Visible = false;
                    allTypLbl.Visible = true;
                    allowLbl.Text = "";
                    txtAllow.Visible = false;
                    allowLbl.Visible = true;
                    allowLbl.Text = "0";
                    txtFare.Visible = false;
                    fareLbl.Visible = true;
                    //changeFromToCtrl(frmLists, toLists, frmLbl, toLbl, frmBox, toBox, fromHidden.Value, toHidden.Value);
                    changeFromToCtrl(toLists, toLbl, toBox, toHidden.Value);
                }
                else if ("AE-FE".Equals(allowTypeHidden.Value, StringComparison.OrdinalIgnoreCase))
                {

                    allowType.Visible = false;
                    allTypLbl.Visible = true;
                    txtAllow.Visible = true;
                    allowLbl.Visible = false;
                    txtFare.Visible = true;
                    fareLbl.Visible = false;
                    //changeFromToCtrl(frmLists, toLists, frmLbl, toLbl, frmBox, toBox, fromHidden.Value, toHidden.Value);
                    changeFromToCtrl(toLists, toLbl, toBox, toHidden.Value);
                }
                else if ("AA-FE".Equals(allowTypeHidden.Value, StringComparison.OrdinalIgnoreCase))
                {

                    allowType.Visible = false;
                    allTypLbl.Visible = true;
                    txtAllow.Visible = false;
                    allowLbl.Visible = true;
                    txtFare.Visible = true;
                    fareLbl.Visible = false;
                    //changeFromToCtrl(frmLists, toLists, frmLbl, toLbl, frmBox, toBox, fromHidden.Value, toHidden.Value);
                    changeFromToCtrl(toLists, toLbl, toBox, toHidden.Value);
                }
                else if ("AA-FA".Equals(allowTypeHidden.Value, StringComparison.OrdinalIgnoreCase))
                {
                    allowType.Visible = false;
                    allTypLbl.Visible = true;
                    txtAllow.Visible = false;
                    allowLbl.Visible = true;
                    txtFare.Visible = false;
                    fareLbl.Visible = true;
                    //changeFromToCtrl(frmLists, toLists, frmLbl, toLbl, frmBox, toBox, fromHidden.Value, toHidden.Value);
                    changeFromToCtrl(toLists, toLbl, toBox, toHidden.Value);
                }
                else if ("AS-FA".Equals(allowTypeHidden.Value, StringComparison.OrdinalIgnoreCase))
                {
                    allowType.Visible = true;
                    allowType.SelectedValue = allowTypeVal.Value;
                    allTypLbl.Visible = false;
                    txtAllow.Visible = false;
                    allowLbl.Visible = true;
                    txtFare.Visible = false;
                    fareLbl.Visible = true;
                    //changeFromToCtrl(frmLists, toLists, frmLbl, toLbl, frmBox, toBox, fromHidden.Value, toHidden.Value);
                    changeFromToCtrl(toLists, toLbl, toBox, toHidden.Value);
                }
                else if ("AS-FE".Equals(allowTypeHidden.Value, StringComparison.OrdinalIgnoreCase))
                {
                    allowType.Visible = true;
                    allowType.SelectedValue = allowTypeVal.Value;
                    allTypLbl.Visible = false;
                    txtAllow.Visible = false;
                    allowLbl.Visible = true;
                    txtFare.Visible = true;
                    fareLbl.Visible = false;
                    //changeFromToCtrl(frmLists, toLists, frmLbl, toLbl, frmBox, toBox, fromHidden.Value, toHidden.Value);
                    changeFromToCtrl(toLists, toLbl, toBox, toHidden.Value);
                }
                else if ("AE-FA".Equals(allowTypeHidden.Value, StringComparison.OrdinalIgnoreCase))
                {

                    allowType.Visible = false;
                    allTypLbl.Visible = true;
                    txtAllow.Visible = true;
                    allowLbl.Visible = false;
                    txtFare.Visible = false;
                    fareLbl.Visible = true;
                   // changeFromToCtrl(frmLists, toLists, frmLbl, toLbl, frmBox, toBox, fromHidden.Value, toHidden.Value);
                    changeFromToCtrl(toLists, toLbl, toBox, toHidden.Value);
                }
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
        //pnlViewInbox.Style.Add("visibility", "hidden");
        //pnlViewMailInbox.Style.Add("visibility", "hidden");

    }
    private double rangeDistanceCalc(int d, double totFare, int indOs)
    {
        if (range > 0)
        {
            int onewayDistance = indOs;
            if (onewayDistance > range2 && range2 > 0)
            {
                if ("Consolidated".Equals(rangeType2))
                {
                    totFare = d * rangeFare2;
                }
                else
                {
                    //double f1 = ((onewayDistance - range2) * rangeFare2)*2;
                    // double f2 = (range2*2) * fare;
                    double f1 = ((onewayDistance - range2) * rangeFare2) * 2;
                    double f2 = ((range2 - range) * rangeFare) * 2;
                    double f3 = (range * 2) * fare;
                    totFare = f1 + f2 + f3;
                }
            }
            else if (onewayDistance > range && range > 0)
            {
                if ("Consolidated".Equals(rangeType))
                {
                    totFare = d * rangeFare;
                }
                else
                {
                    double f1 = ((onewayDistance - range) * rangeFare) * 2;
                    double f2 = (range * 2) * fare;

                    totFare = f1 + f2;
                }
            }
            else
            {
                totFare = d * fare;
            }

        }
        return totFare;
    }
    private double rangeDistanceCalcOS(int d, double totFare, int indOs)
    {
        if (range > 0)
        {
            int onewayDistance = indOs;
            if (onewayDistance > range2 && range2 > 0)
            {
                if ("Consolidated".Equals(rangeType2))
                {
                    totFare = d * rangeFare2;
                }
                else
                {
                    //double f1 = ((onewayDistance - range2) * rangeFare2)*2;
                    // double f2 = (range2*2) * fare;
                    double f1 = ((onewayDistance - range2) * rangeFare2);
                    double f2 = ((range2 - range) * rangeFare);
                    double f3 = range * fare;
                    totFare = f1 + f2 + f3;
                }
            }
            else if (onewayDistance > range && range > 0)
            {
                if ("Consolidated".Equals(rangeType))
                {
                    totFare = d * rangeFare;
                }
                else
                {
                    double f1 = ((onewayDistance - range) * rangeFare);
                    double f2 = range * fare;

                    totFare = f1 + f2;
                }
            }
            else
            {
                totFare = d * fare;
            }

        }
        return totFare;
    }
    private double rangeDistanceCalcOSEX(int d, double totFare, int indOs)
    {
        if (range > 0)
        {
            int onewayDistance = indOs / 2;
            if (onewayDistance > range2 && range2 > 0)
            {
                if ("Consolidated".Equals(rangeType2))
                {
                    totFare = d * rangeFare2;
                }
                else
                {
                    //double f1 = ((onewayDistance - range2) * rangeFare2)*2;
                    // double f2 = (range2*2) * fare;
                    double f1 = ((onewayDistance - range2) * rangeFare2) * 2;
                    double f2 = ((range2 - range) * rangeFare) * 2;
                    double f3 = (range * 2) * fare;
                    totFare = f1 + f2 + f3;
                }
            }
            else if (onewayDistance > range && range > 0)
            {
                if ("Consolidated".Equals(rangeType))
                {
                    totFare = d * rangeFare;
                }
                else
                {
                    double f1 = ((onewayDistance - range) * rangeFare) * 2;
                    double f2 = (range * 2) * fare;

                    totFare = f1 + f2;
                }
            }
            else
            {
                totFare = d * fare;
            }

        }
        return totFare;
    }
    private double rangeDistanceCalcOtherType(int d, double totFare, int indOs)
    {
        if (range > 0)
        {
            int onewayDistance = indOs;
            if (onewayDistance > range2 && range2 > 0)
            {
                if ("Consolidated".Equals(rangeType2))
                {
                    totFare = d * rangeFare2;
                }
                else
                {
                    //double f1 = ((onewayDistance - range2) * rangeFare2)*2;
                    // double f2 = (range2*2) * fare;
                    double f1 = ((onewayDistance - range2) * rangeFare2);
                    double f2 = ((range2 - range) * rangeFare);
                    double f3 = (range) * fare;
                    totFare = f1 + f2 + f3;
                }
            }
            else if (onewayDistance > range && range > 0)
            {
                if ("Consolidated".Equals(rangeType))
                {
                    totFare = d * rangeFare;
                }
                else
                {
                    double f1 = ((onewayDistance - range) * rangeFare);
                    double f2 = (range) * fare;

                    totFare = f1 + f2;
                }
            }
            else
            {
                totFare = d * fare;
            }

        }
        else
        {
            totFare = d * fare;
        }
        return totFare;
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

        }
    }
    private static void changeFromToCtrl(ListItem[] toLists, Label toLbl, DropDownList toBox, string to)
    {
        //ListItem[] newfrmLists = new ListItem[frmLists.Count()];
        ListItem[] newtoLists = new ListItem[toLists.Count()];
        //for (int i = 0; i < frmLists.Count(); i++)
        //{
        //    ListItem l = new ListItem();
        //    l.Text = frmLists[i].Text;
        //    l.Value = frmLists[i].Value;
        //    newfrmLists[i] = l;
        //}
        for (int i = 0; i < toLists.Count(); i++)
        {
            ListItem l = new ListItem();
            l.Text = toLists[i].Text;
            l.Value = toLists[i].Value;
            newtoLists[i] = l;
        }

        //frmLbl.Visible = false;
        //frmBox.Items.AddRange(newfrmLists);
        //if (from != null && from != "")
        //{
        //    frmBox.ClearSelection();
        //    frmBox.Items.FindByText(from).Selected = true;
        //}
        toBox.Visible = true;
        toLbl.Visible = false;
        toBox.Items.AddRange(newtoLists);
        if (to != null && to != "")
        {
            toBox.ClearSelection();
            toBox.Items.FindByText(to).Selected = true;
        }
    }
    //private static void changeFromToCtrl(ListItem[] frmLists, ListItem[] toLists, Label frmLbl, Label toLbl, DropDownList frmBox, DropDownList toBox, string from, string to)
    //{
    //    ListItem[] newfrmLists = new ListItem[frmLists.Count()];
    //    ListItem[] newtoLists = new ListItem[toLists.Count()];
    //    for (int i = 0; i < frmLists.Count(); i++)
    //    {
    //        ListItem l = new ListItem();
    //        l.Text = frmLists[i].Text;
    //        l.Value = frmLists[i].Value;
    //        newfrmLists[i] = l;
    //    }
    //    for (int i = 0; i < toLists.Count(); i++)
    //    {
    //        ListItem l = new ListItem();
    //        l.Text = toLists[i].Text;
    //        l.Value = toLists[i].Value;
    //        newtoLists[i] = l;
    //    }
    //    frmBox.Visible = true;
    //    frmLbl.Visible = false;
    //    frmBox.Items.AddRange(newfrmLists);
    //    if (from != null && from != "")
    //    {
    //        frmBox.ClearSelection();
    //        frmBox.Items.FindByText(from).Selected = true;
    //    }
    //    toBox.Visible = true;
    //    toLbl.Visible = false;
    //    toBox.Items.AddRange(newtoLists);
    //    if (to != null && to != "")
    //    {
    //        toBox.ClearSelection();
    //        toBox.Items.FindByText(to).Selected = true;
    //    }
    //}
    private bool isRelation(Distance_calculation Exp, string currPlace, string nextPlace, string currCatType, string nextCatType, string fromCode)
    {

        return Exp.isRelationExist(getSingleOsDistinctPlacesQry(currPlace), getSingleOsDistinctPlacesQry(nextPlace), currCatType, nextCatType, sfcode, fromCode);
    }
    private bool isOSRelation(Distance_calculation Exp, string currPlace, string nextPlace, string currCatType, string nextCatType, string fromCode)
    {

        return Exp.isRelationosExist(getSingleOsDistinctPlacesQry(currPlace), getSingleOsDistinctPlacesQry(nextPlace), currCatType, nextCatType, sfcode, fromCode);
    }
    private bool isRelationPrev(Distance_calculation Exp, string currPlace, string nextPlace, string currCatType, string nextCatType, string fromCode)
    {

        return Exp.isRelationExistPrev(getSingleOsDistinctPlacesQry(currPlace), getSingleOsDistinctPlacesQry(nextPlace), currCatType, nextCatType, sfcode, fromCode);
    }
    private bool isOSRelationPrev(Distance_calculation Exp, string currPlace, string nextPlace, string currCatType, string nextCatType, string fromCode)
    {

        return Exp.isRelationosExistPrev(getSingleOsDistinctPlacesQry(currPlace), getSingleOsDistinctPlacesQry(nextPlace), currCatType, nextCatType, sfcode, fromCode);
    }
    private bool isOStoOSRelation(Distance_calculation Exp)
    {

        return Exp.isRelationostoosExist(sfcode);
    }
    private void getExpenseAlloscondition(Distance_calculation Exp, string callType, string places, out int osDistance, string prevPlace, string currtyp)
    {
        osDistance = Exp.getOSDistanceBySP(callType, places, prevPlace, sfcode, currtyp);

    }
    private int getOsExDistance(Distance_calculation Exp, string places, int osDistance, string osFrmCode, out double OSEXRangeDist)
    {
        OSEXRangeDist = 0;
        string osPlace = getOSPlace(places);
        foreach (string p in pList)
        {
            string qryPlaces = getDistinctPlacesQry(p);

            if (qryPlaces == "")
            {
                qryPlaces = "''";
            }
            DataSet dsOsExDis = Exp.getOsExDistance(sfcode, qryPlaces, osFrmCode);
            if (dsOsExDis.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in dsOsExDis.Tables[0].Rows)
                {
                    int dist = Convert.ToInt32(row["distance_in_kms"].ToString());
                    OSEXRangeDist = OSEXRangeDist + Convert.ToDouble(rangeDistanceCalc(dist, 0, dist));

                    osDistance = osDistance + Convert.ToInt32(row["distance_in_kms"].ToString());
                }
            }
        }
        return osDistance;
    }
    private int getOsExDistanceSameOSEX(Distance_calculation Exp, string places, int osDistance, string osFrmCode, out double OSEXRangeDist)
    {
        OSEXRangeDist = 0;
        string osPlace = getOSPlace(places);
        foreach (string p in pList)
        {
            string qryPlaces = getDistinctPlacesQry(p);

            if (qryPlaces == "")
            {
                qryPlaces = "''";
            }
            DataSet dsOsExDis = Exp.getOsExDistance(sfcode, qryPlaces, osFrmCode);
            if (dsOsExDis.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in dsOsExDis.Tables[0].Rows)
                {
                    int dist = Convert.ToInt32(row["distance_in_kms"].ToString());
                    OSEXRangeDist = OSEXRangeDist + Convert.ToDouble(rangeDistanceCalcOSEX(dist, 0, dist));

                    osDistance = Convert.ToInt32(row["distance_in_kms"].ToString());
                }
            }
        }
        return osDistance;
    }
    private int getOsExDistanceOS(Distance_calculation Exp, string places, int osDistance, string osFrmCode, out double OSEXRangeDist)
    {
        OSEXRangeDist = 0;
        string osPlace = getOSPlace(places);
        foreach (string p in pList)
        {
            string qryPlaces = getDistinctPlacesQry(p);

            if (qryPlaces == "")
            {
                qryPlaces = "''";
            }
            DataSet dsOsExDis = Exp.getOsExDistance(sfcode, qryPlaces, osFrmCode);
            if (dsOsExDis.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in dsOsExDis.Tables[0].Rows)
                {
                    int dist = Convert.ToInt32(row["distance_in_kms"].ToString());
                    OSEXRangeDist = OSEXRangeDist + Convert.ToDouble(rangeDistanceCalcOSEX(dist, 0, dist));

                    osDistance = osDistance + Convert.ToInt32(row["distance_in_kms"].ToString());
                }
            }
        }
        return osDistance;
    }
    private void getOsEXFrmCode(Distance_calculation Exp, string places, out int osDistance, out string osFrmCode)
    {

        string osPlace = getOSEXPlace(places);

        DataSet dsDis = null;
        string qryPlaces = getDistinctPlacesQry(places);
        dsDis = Exp.getOsEXFrmCode(sfcode, osPlace);
        osFrmCode = "";
        osDistance = 0;
        if (dsDis.Tables[0].Rows.Count > 0)
        {
            osFrmCode = dsDis.Tables[0].Rows[0]["from_Code"].ToString();
            osDistance = Convert.ToInt32(dsDis.Tables[0].Rows[0]["distance_in_kms"].ToString());
        }

    }
    private void getOsEXFrmCoderws(Distance_calculation Exp, string places, out int osDistance, out string osFrmCode)
    {

        string osPlace = getOSEXPlace(places);

        DataSet dsDis = null;
        string qryPlaces = getDistinctPlacesQry(places);
        dsDis = Exp.getOsEXFrmCoderws(sfcode, osPlace);
        osFrmCode = "";
        osDistance = 0;
        if (dsDis.Tables[0].Rows.Count > 0)
        {
            osFrmCode = dsDis.Tables[0].Rows[0]["from_Code"].ToString();
            osDistance = Convert.ToInt32(dsDis.Tables[0].Rows[0]["distance_in_kms"].ToString());
        }

    }
    private void getOsEXFrmCodeRw(Distance_calculation Exp, string places, out int osDistance, out string osFrmCode)
    {

        string osPlace = getOSEXPlace(places);

        DataSet dsDis = null;
        string qryPlaces = getDistinctPlacesQry(places);
        dsDis = Exp.getOsEXFrmCodeRw(sfcode, osPlace);
        osFrmCode = "";
        osDistance = 0;
        if (dsDis.Tables[0].Rows.Count > 0)
        {
            osFrmCode = dsDis.Tables[0].Rows[0]["from_Code"].ToString();
            osDistance = Convert.ToInt32(dsDis.Tables[0].Rows[0]["distance_in_kms"].ToString());
        }

    }

    private void getOsDistAndFrmCode(Distance_calculation Exp, string places, out int osDistance, out string osFrmCode)
    {

        string osPlace = getOSPlace(places);
        if ("''" == osPlace)
        {
            getOsEXFrmCode(Exp, places, out osDistance, out osFrmCode);
            return;
        }
        DataSet dsDis = null;
        string qryPlaces = getDistinctPlacesQry(places);
        dsDis = Exp.getOsDistance(sfcode, osPlace);
        osDistance = 0;
        osFrmCode = "";

        if (dsDis.Tables[0].Rows.Count > 0)
        {
            osFrmCode = dsDis.Tables[0].Rows[0]["Territory_Code"].ToString();
            osDistance = Convert.ToInt32(dsDis.Tables[0].Rows[0]["distance_in_kms"].ToString());
        }

    }

    private void getOsDistAndFrmCodeSameOSEX(Distance_calculation Exp, string places, out int osDistance, out string osFrmCode)
    {

        string osPlace = getOSPlace(places);
        if ("''" == osPlace)
        {
            getOsEXFrmCode(Exp, places, out osDistance, out osFrmCode);
            return;
        }
        DataSet dsDis = null;
        string qryPlaces = getDistinctPlacesQry(places);
        dsDis = Exp.getOsDistance(sfcode, osPlace);
        osDistance = 0;
        osFrmCode = "";

        if (dsDis.Tables[0].Rows.Count > 0)
        {
            osFrmCode = dsDis.Tables[0].Rows[0]["Territory_Code"].ToString();
            osDistance = 0;
        }

    }
    private void getOsDistAndFrmCodeNext(Distance_calculation Exp, string places, out int osDistance, out string osFrmCode)
    {

        string osPlace = getOSPlace(places);
        if ("''" == osPlace)
        {
            getOsEXFrmCoderws(Exp, places, out osDistance, out osFrmCode);
            return;
        }
        DataSet dsDis = null;
        string qryPlaces = getDistinctPlacesQry(places);
        dsDis = Exp.getOsDistancenext(sfcode, osPlace);
        osDistance = 0;
        osFrmCode = "";

        if (dsDis.Tables[0].Rows.Count > 0)
        {
            osFrmCode = dsDis.Tables[0].Rows[0]["Territory_Code"].ToString();
            osDistance = Convert.ToInt32(dsDis.Tables[0].Rows[0]["distance_in_kms"].ToString());
        }

    }
    private void getSingleOsDistAndFrmCode(Distance_calculation Exp, string places, out int osDistance, out string osFrmCode)
    {
        DataSet dsDis = null;
        string qryPlaces = getSingleOsDistinctPlacesQry(places);
        dsDis = Exp.getSingleOsDistance(sfcode, qryPlaces);
        osDistance = 0;
        osFrmCode = "";

        if (dsDis.Tables[0].Rows.Count > 0)
        {
            osFrmCode = dsDis.Tables[0].Rows[0]["Territory_Code"].ToString();
            osDistance = Convert.ToInt32(dsDis.Tables[0].Rows[0]["distance_in_kms"].ToString());
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        //if (Request.QueryString["type"] != null)
        //{
        //    saveData("1");
        //}
        //else
        //{
        saveData("1");
        //}
    }
    protected void btnSaveDraft_Click(object sender, EventArgs e)
    {
        //if (Request.QueryString["type"] != null)
        //{
        //    saveData("1");
        //}
        //else
        //{
        saveData("0");
        // }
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
        values["callmet"] = met.InnerHtml;
        values["callmade"] = made.InnerHtml;
        values["callavg"] = cavg.InnerHtml;

        int iReturn = -1;
        Distance_calculation dist = new Distance_calculation();
        DataTable table = dist.getMgrAppr(divcode);
        DataTable ds1 = dist.getFieldForce(divcode, sfcode);
        string soj = ds1.Rows[0]["sf_joining_date"].ToString();
        values["soj"] = soj;
        if (table.Rows.Count > 0 && Request.QueryString["type"] == null)
        {
            if ("1".Equals(table.Rows[0]["MgrAppr_Remark"].ToString()))
            {
                values["flag"] = "7";

            }
        }

        if (ds1.Rows[0]["reporting_to_sf"].ToString() == "admin")
        {
            values["flag"] = "1";
        }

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
                    command.CommandText = "delete from Trans_Expense_Head WHERE SF_Code='" + values["sf_code"] + "' and Expense_Month=" + values["month"] + " and Expense_Year=" + values["year"] + "  and sf_joining_date='" + values["soj"] + "'";
                    command.ExecuteNonQuery();

                    command.CommandText = "INSERT INTO Trans_Expense_Head " +
               "(Sl_No,SF_Code,Expense_Month,Expense_Year,Division_Code,sndhqfl,submission_date,Expense_Period,File_Path,call_met,call_made,call_avg,sf_joining_date)" +
               "VALUES ((select isnull(max(Sl_No)+1,1) id from Trans_Expense_Head),'" +
               values["sf_code"] + "'," + values["month"] + "," + values["year"] + "," + values["div_code"] + "," + values["flag"] + ",getdate()," + values["flag"] + ",'" + values["File_Path"] + "','" + values["callmet"] + "','" + values["callmade"] + "','" + values["callavg"] + "','" + values["soj"] + "')";
                    command.ExecuteNonQuery();
                }
                else
                {
                    command.CommandText = "INSERT INTO Trans_Expense_Head " +
                   "(Sl_No,SF_Code,Expense_Month,Expense_Year,Division_Code,sndhqfl,submission_date,Expense_Period,File_Path,call_met,call_made,call_avg,sf_joining_date)" +
                   "VALUES ((select isnull(max(Sl_No)+1,1) id from Trans_Expense_Head),'" +
                   values["sf_code"] + "'," + values["month"] + "," + values["year"] + "," + values["div_code"] + "," + values["flag"] + ",getdate()," + values["flag"] + ",'" + values["File_Path"] + "','" + values["callmet"] + "','" + values["callmade"] + "','" + values["callavg"] + "','" + values["soj"] + "')";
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
                    values = new Dictionary<String, String>();
                    values["sf_code"] = sfcode;
                    values["div_code"] = divcode;
                    values["month"] = monthId.SelectedValue.ToString();
                    values["year"] = yearID.SelectedValue.ToString();
                    values["soj"] = soj;
                    Label lbl_aDate = (Label)gridRow.FindControl("lbl_ADate");
                    string date = lbl_aDate.Text;
                    Label lblDayName = (Label)gridRow.FindControl("lblDayName");
                    Label lblWorkType = (Label)gridRow.FindControl("lblWorkType");
                    Label lblTerrName = (Label)gridRow.FindControl("lblTerrName");
                    Label lblCat = (Label)gridRow.FindControl("lblCat");

                    HiddenField adateHidden = (HiddenField)gridRow.FindControl("adateHidden");
                    HiddenField allowTypeHidden = (HiddenField)gridRow.FindControl("allowTypeHidden");
                    HiddenField allowTypeHidden1 = (HiddenField)gridRow.FindControl("allowTypeHidden1");
                    Label lblAllw = (Label)gridRow.FindControl("lblAllw");
                    HiddenField allowHidden = (HiddenField)gridRow.FindControl("allowHidden");
                    Label lblFrom = (Label)gridRow.FindControl("lblFrom");
                    HiddenField fromHidden = (HiddenField)gridRow.FindControl("fromHidden");
                    Label lblTo = (Label)gridRow.FindControl("lblTo");
                    HiddenField toHidden = (HiddenField)gridRow.FindControl("toHidden");
                    Label lblDistance = (Label)gridRow.FindControl("lblDistance");
                    Label lblFare = (Label)gridRow.FindControl("lblFare");
                    HiddenField fareHidden = (HiddenField)gridRow.FindControl("fareHidden");
                    Label lblTotal = (Label)gridRow.FindControl("lblTotal");
                    HiddenField totHidden = (HiddenField)gridRow.FindControl("totHidden");
                    HiddenField distHidden = (HiddenField)gridRow.FindControl("distHidden");
                    HiddenField addExpHidden = (HiddenField)gridRow.FindControl("addExpHidden"); 

                    values["dayName"] = lblDayName.Text;
                    values["adate"] = date;
                    values["adate1"] = adateHidden.Value;
                    values["dayName"] = lblDayName.Text;
                    values["workType"] = lblWorkType.Text;
                    values["terrName"] = lblTerrName.Text;
                    values["cat"] = allowTypeHidden.Value;
                    values["allowance"] = allowHidden.Value;
                    values["distance"] = distHidden.Value;
                    values["fare"] = fareHidden.Value;
                    values["rw_amount"] = addExpHidden.Value;
                    values["rw_rmks"] = "";
                    values["total"] = totHidden.Value;
                    values["from"] = fromHidden.Value;
                    values["to"] = toHidden.Value;
                    values["catTemp"] = allowTypeHidden1.Value;

                    if (date != "")
                    {

                        command.CommandText = "INSERT INTO Trans_Expense_Detail " +
                           "(Sl_No,Expense_Date,Expense_Day,Expense_wtype,adate1,Place_of_Work,Expense_All_Type,Expense_Allowance,Expense_Distance,Expense_Fare,catTemp,Expense_Total,Division_Code,from_place,to_place,rw_amount,rw_rmks)" +
                           "VALUES ((SELECT sl_No FROM Trans_Expense_Head WHERE SF_Code='" + values["sf_code"] + "' and Expense_Month=" + values["month"] + " and Expense_Year=" + values["year"] + " and sf_joining_date='" + values["soj"] + "'),'" +
                           values["adate"].Replace("'", "\"") + "','" + values["dayName"].Replace("'", "\"") + "','" + values["workType"] + "','" + values["adate1"] + "','" + values["terrName"] + "','" + values["cat"]
                           + "','" + values["allowance"] + "','" + values["distance"] + "','" + values["fare"] + "','" + values["catTemp"] + "','" + values["total"] + "','" + values["div_code"] + "','" + values["from"] + "','" + values["to"] + "','" + values["rw_amount"] + "','" + values["rw_rmks"] + "')";
                        command.ExecuteNonQuery();
                    }
                }


                foreach (GridViewRow gridRow in otherExpGrid.Rows)
                {

                    HiddenField Expense_Parameter_Code = (HiddenField)gridRow.FindControl("hdnSexpName");
                    Label amnt = (Label)gridRow.FindControl("lblSexpAmnt");
                    values["Amt"] = amnt.Text;
                    values["Expense_Parameter_Code"] = Expense_Parameter_Code.Value;


                    command.CommandText = "INSERT INTO Exp_Fixed " +
                                  "(sl_No,Expense_Parameter_Code,Amt,SF_Code)" +
                                  "VALUES ((SELECT sl_No FROM Trans_Expense_Head WHERE SF_Code='" + values["sf_code"] + "' and Expense_Month=" + values["month"] + " and Expense_Year=" + values["year"] + " and sf_joining_date='" + values["soj"] + "'),'" +
                                  values["Expense_Parameter_Code"] + "','" + values["Amt"] + "','" + values["sf_code"] + "')";
                    command.ExecuteNonQuery();

                }
                //HiddenField otherExpValues = (HiddenField)FindControl("otherExpValues");

                //string[] splitVal = otherExpValues.Value.Split('~');

                //string[] rms = splitVal[0].Split(',');
                //string[] amount = splitVal[1].Split(',');
                //string[] exp = splitVal[2].Split(',');
                //for (int p = 0; p < exp.Length; p++)
                //{
                //    isEmpty = false;
                //    string[] e = exp[p].Split('=');
                //    if (!e[1].Contains("Select"))
                //    {
                //        command.CommandText = "INSERT INTO Exp_others " +
                //                       "(sl_No,expval,Paritulars,Amt,Remarks)" +
                //                       "VALUES ((SELECT sl_No FROM Trans_Expense_Head WHERE SF_Code='" + values["sf_code"] + "' and Expense_Month=" + values["month"] + " and Expense_Year=" + values["year"] + " and sf_joining_date='" + values["soj"] + "'),'" +
                //                       e[0] + "','" + e[1] + "'," + amount[p] + ",'" + rms[p] + "')";
                //        command.ExecuteNonQuery();
                //    }
                //}

                HiddenField otherExpValues = (HiddenField)FindControl("otherExpValues");

                string[] splitVal = otherExpValues.Value.Split('~');

                string[] pert = splitVal[0].Split(',');
                string[] amount = splitVal[1].Split(',');
                string[] date1 = splitVal[2].Split(',');
                string[] misExpVal = splitVal[3].Split(',');
                for (int p = 0; p < misExpVal.Length; p++)
                {
                    isEmpty = false;

                    string[] dateVal = date1[p].Split('=');
                    string[] misExp = misExpVal[p].Split('=');
                    if (pert[p] == "")
                    {
                        pert[p] = "0";
                    }
                    if (amount[p] == "")
                    {
                        amount[p] = "0";
                    }
                    if (!misExp[1].Contains("Select"))
                    {
                        command.CommandText = "INSERT INTO Exp_others " +
                                           "(sl_No,expval,Paritulars,Amt,Remarks,mrAdjDate)" +
                                           "VALUES ((SELECT sl_No FROM Trans_Expense_Head WHERE SF_Code='" + values["sf_code"] + "' and Expense_Month=" + values["month"] + " and Expense_Year=" + values["year"] + " and sf_joining_date='" + values["soj"] + "'),'" +
                                           misExp[0] + "','" + misExp[1] + "'," + amount[p] + ",'" + pert[p] + "','" + dateVal[0] + "')";
                        command.ExecuteNonQuery();
                    }

                }
                transaction.Commit();
                connection.Close();


                if (Request.QueryString["type"] != null)
                {
                    SalesForce sf = new SalesForce();
                    iReturn = sf.check_vac_ex(sfcode);

                    if (iReturn > 1)
                    {

                        var today = DateTime.Today;
                        var month = new DateTime(today.Year, today.Month, 1);
                        var first = month.AddMonths(-1);
                        var last_month_date = month.AddDays(-1);

                        int last_month = last_month_date.Month;
                        int last_month_year = last_month_date.Year;

                        DateTime dt = DateTime.Now;
                        int curr_month = dt.Month;
                        int curr_year = dt.Year;
                        if (iReturn == 5)
                        {

                            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Saved Successfully');window.location='RptAutoExpense_RowWise_AuroBindo.aspx?type=" + Request.QueryString["type"] + "&mon=" + last_month + "&year=" + last_month_year + "&sf_code=" + sfcode + "'</script>");
                        }
                        else if (iReturn == 6)
                        {

                            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Saved Successfully');window.location='RptAutoExpense_RowWise_AuroBindo.aspx?type=" + Request.QueryString["type"] + "&mon=" + curr_month + "&year=" + curr_year + "&sf_code=" + sfcode + "'</script>");
                        }


                    }
                    else
                    {


                        if (Request.QueryString["type"] == "Promote")
                        {

                            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Saved Successfully');window.location='../../MasterFiles/Salesforce.aspx?sf_hq=Vacant" + "&sfcode=" + sfcode + "&Designation_Name=Promote'</script>");
                        }

                        else if (Request.QueryString["type"] == "DePromote")
                        {

                            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Saved Successfully');window.location='../../MasterFiles/Salesforce.aspx?sf_hq=Vacant" + "&sfcode=" + sfcode + "&Reporting_To_Manager=DePromote'</script>");
                        }
                        else
                        {

                            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Saved Successfully');window.location='../../MasterFiles/Salesforce.aspx?sf_hq=Vacant" + "&sfcode=" + sfcode + "'</script>");
                        }
                    }

                }

                else
                {

                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Saved Successfully');window.location='RptAutoExpense_RowWise_AuroBindo.aspx'</script>");
                }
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
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Error Exists!');window.location='RptAutoExpense_RowWise_AuroBindo.aspx'</script>");
                }


            }
        }


    }

    private void generateOtherExpControls(Distance_calculation dist)
    {



        DataTable ds = dist.getFieldForce(divcode, sfcode);
        string dt3 = ds.Rows[0]["sf_joining_date"].ToString();
        HtmlTable htmlTable = (HtmlTable)FindControl("tableId");
        DataTable t2 = dist.getSavedOtheExpRecord(monthId.SelectedValue, yearID.SelectedValue, sfcode, dt3);

        for (int p = htmlTable.Rows.Count - 1; p > 0; p--)
        {
            htmlTable.Rows.RemoveAt(p);
        }
        double totAmnt = 0;
        for (int i = 0; i < t2.Rows.Count; i++)
        {

            HtmlTableRow r = new HtmlTableRow();


            DropDownList d1 = new DropDownList();
            d1.ID = "date_" + i;
            d1.CssClass = "date";
            d1.Attributes["disabled"] = "true";
            //d1.Attributes.Add("onchange", "adminAdjustCalc(this,0)");

            d1.Items.Insert(0, new ListItem(" --Select-- ", "0"));

            int dateRange = 31;
            int currentMonth = Convert.ToInt32(monthId.SelectedValue);
            int year = Convert.ToInt32(yearID.SelectedValue);
            if (currentMonth == 8)
            {
                dateRange = 31;
            }
            else if ((currentMonth % 2) == 0)
            {
                dateRange = 30;
                if (currentMonth == 2)
                {
                    dateRange = 28;

                    if ((year % 400 == 0) || ((year % 4 == 0) && (year % 100 != 0)))
                    {
                        dateRange = 29;
                    }
                }

            }


            for (int j = 1; j <= dateRange; j++)
            {
                d1.Items.Insert(j, new ListItem(j + "", j + ""));
            }
            d1.SelectedValue = t2.Rows[i]["mrAdjDate"].ToString();
            HtmlTableCell cell11 = new HtmlTableCell();
            cell11.Controls.Add(d1);
            DataTable otherExp1 = dist.getOthrExp(divcode);
            DropDownList d2 = new DropDownList();
            d2.ID = "misExpList_" + i;
            d2.CssClass = "misExpList";
            d2.Attributes["disabled"] = "true";
            //d2.Attributes.Add("onchange", "adminAdjustCalc(this,0)");

            d2.Items.Insert(0, new ListItem(" --Select-- ", "0"));
            //d2.Items.Insert(1, new ListItem("exp1", "1"));
            //d2.Items.Insert(2, new ListItem("exp2", "2"));
            if (otherExp1.Rows.Count > 0)
            {
                foreach (DataRow row in otherExp1.Rows)
                {
                    ListItem list = new ListItem();
                    list.Text = row["Expense_Parameter_Name"].ToString();
                    list.Value = row["Expense_Parameter_Code"].ToString() + "##" + row["Fixed_Amount"].ToString();
                    d2.Items.Add(list);
                }
                //otherExp.Items.Insert(0, new ListItem("  --Select--  ", "0"));
                //otherExp.DataTextField = "Expense_Parameter_Name";
            }
            d2.SelectedValue = t2.Rows[i]["expval"].ToString();

            HtmlTableCell cell22 = new HtmlTableCell();
            cell22.Controls.Add(d2);

            r.Cells.Add(cell11);
            r.Cells.Add(cell22);

            //DropDownList d = new DropDownList();
            //d.ID = "Combovalue_" + i;
            //d.CssClass = "Combovalue";
            //d.Attributes.Add("onchange", "adminAdjustCalc(this,0)");
            ////d.Attributes.AddAttributes("onchange", "adminAdjustCalc(this,0)");

            //d.Items.Insert(0, new ListItem(" --Select-- ", "2"));
            //d.Items.Insert(1, new ListItem("+", "1"));
            //d.Items.Insert(2, new ListItem("-", "0"));
            string amnt = t2.Rows[i]["amt"].ToString();
            otherExpAmnttot = otherExpAmnttot + Convert.ToDouble(amnt);
            string rm = t2.Rows[i]["remarks"].ToString();
            if (rm == "0")
            {
                rm = "";
            }
            if (amnt == "0")
            {
                amnt = "";
            }
            //string type = t2.Rows[i]["typ"].ToString();
            //d.SelectedValue = type;


            //if ("1".Equals(type))
            //{
            //    if (amnt != "")
            //    {
            //        totAmnt = totAmnt + Convert.ToDouble(amnt);
            //    }
            //}
            //else if ("0".Equals(type))
            //{
            //    if (amnt != "")
            //    {
            //        totAmnt = totAmnt - Convert.ToDouble(amnt);
            //    }
            //}
            //HtmlTableCell cell1 = new HtmlTableCell();
            //cell1.Controls.Add(d);

            HtmlTableCell cell2 = new HtmlTableCell();
            TextBox box = new TextBox();
            Literal lit = new Literal();
            lit.Text = @"<input type='text' value='" + rm + "' name='tP' size='500' maxlength='500' disabled='true' class='textbox' onkeypress='AlphaNumeric_NoSpecialChars(event);' onkeydown='if(event.shiftKey==true && event.keyCode==9){this.parentNode.previousSibling.focus();return false}' style='width:90%;height:19px'/>";
            HtmlTable table = new HtmlTable();
            System.Text.StringBuilder sb = new System.Text.StringBuilder("");
            System.IO.StringWriter tw = new System.IO.StringWriter(sb);
            HtmlTextWriter hw = new HtmlTextWriter(tw);
            box.RenderControl(hw);
            cell2.Controls.Add(lit);
            // r.Cells.Add(cell1);

            HtmlTableCell cell3 = new HtmlTableCell();
            TextBox box1 = new TextBox();
            lit = new Literal();
            lit.Text = @"<input type='text' value='" + amnt + "' name='tAmt' disabled='true' maxlength='500' size='500' onkeypress='_fNvALIDeNTRY(D,7)' onkeyup='OthExpCalc(this)' class='textbox' style='width:90%;height:19px;text-align:right' />";
            sb = new System.Text.StringBuilder("");
            tw = new System.IO.StringWriter(sb);
            hw = new HtmlTextWriter(tw);
            box1.RenderControl(hw);

            cell3.Controls.Add(lit);
            r.Cells.Add(cell3);
            r.Cells.Add(cell2);
            HtmlTableCell cell4 = new HtmlTableCell();
            Button b1 = new Button();
            lit = new Literal();
            lit.Text = @"<input type='button' id='btnadd' value=' + ' class='btnSave' disabled='true' onclick='_AdRowByCurrElem(this)' />";
            sb = new System.Text.StringBuilder("");
            tw = new System.IO.StringWriter(sb);
            hw = new HtmlTextWriter(tw);
            b1.RenderControl(hw);
            cell4.Controls.Add(lit);
            r.Cells.Add(cell4);
            HtmlTableCell cell5 = new HtmlTableCell();
            Button b2 = new Button();
            lit = new Literal();
            lit.Text = @"<input type='button' id='btndel' value=' - ' class='btnSave' disabled='true' onclick='DRForOthExp(this,this.parentNode.parentNode,1)' />";
            sb = new System.Text.StringBuilder("");
            tw = new System.IO.StringWriter(sb);
            hw = new HtmlTextWriter(tw);
            b2.RenderControl(hw);

            cell5.Controls.Add(lit);

            r.Cells.Add(cell5);

            htmlTable.Rows.Add(r);
        }
        hidtamtval.Value = totAmnt + "";

    }

    private void generateEmptyOtherExpControls(Distance_calculation dist)
    {
        // DataTable t2 = dist.getSavedOtheExpRecord(monthId, yearID, sfcode);
        DataTable ds = dist.getFieldForce(divcode, sfcode);
        string dt3 = ds.Rows[0]["sf_joining_date"].ToString();
        HtmlTable htmlTable = (HtmlTable)FindControl("tableId");
        DataTable t2 = dist.getSavedOtheExpRecord(monthId.SelectedValue, yearID.SelectedValue, sfcode, dt3);

        for (int p = htmlTable.Rows.Count - 1; p > 0; p--)
        {
            htmlTable.Rows.RemoveAt(p);
        }
        //int totAmnt = 0;
        //for (int i = 0; i < t2.Rows.Count; i++)
        //{

        HtmlTableRow r = new HtmlTableRow();


        DropDownList d1 = new DropDownList();
        d1.ID = "date_" + 0;
        d1.CssClass = "date";
        //d1.Attributes.Add("onchange", "adminAdjustCalc(this,0)");

        d1.Items.Insert(0, new ListItem(" --Select-- ", "0"));

        int dateRange = 31;
        int currentMonth = Convert.ToInt32(monthId.SelectedValue);
        int year = Convert.ToInt32(yearID.SelectedValue);
        if (currentMonth == 8)
        {
            dateRange = 31;
        }
        else if ((currentMonth % 2) == 0)
        {
            dateRange = 30;
            if (currentMonth == 2)
            {
                dateRange = 28;

                if ((year % 400 == 0) || ((year % 4 == 0) && (year % 100 != 0)))
                {
                    dateRange = 29;
                }
            }

        }


        for (int j = 1; j <= dateRange; j++)
        {
            d1.Items.Insert(j, new ListItem(j + "", j + ""));
        }

        HtmlTableCell cell11 = new HtmlTableCell();
        cell11.Controls.Add(d1);
        DataTable otherExp1 = dist.getOthrExp(divcode);
        DropDownList d2 = new DropDownList();
        d2.ID = "misExpList_" + 0;
        d2.CssClass = "misExpList";



        d2.Items.Insert(0, new ListItem(" --Select-- ", "0"));

        if (otherExp1.Rows.Count > 0)
        {
            foreach (DataRow row in otherExp1.Rows)
            {
                ListItem list = new ListItem();
                list.Text = row["Expense_Parameter_Name"].ToString();
                list.Value = row["Expense_Parameter_Code"].ToString() + "##" + row["Fixed_Amount"].ToString();
                d2.Items.Add(list);
            }

        }


        HtmlTableCell cell22 = new HtmlTableCell();
        cell22.Controls.Add(d2);

        r.Cells.Add(cell11);
        r.Cells.Add(cell22);



        HtmlTableCell cell2 = new HtmlTableCell();
        TextBox box = new TextBox();
        Literal lit = new Literal();
        lit.Text = @"<input type='text' value='" + "" + "' name='tP' size='500' width='60px' maxlength='500' class='textbox' onkeyup='OthExpCalc(this)' onkeypress='AlphaNumeric_NoSpecialChars(event);' onkeydown='if(event.shiftKey==true && event.keyCode==9){this.parentNode.previousSibling.focus();return false}' style='width:90%;height:19px'/>";
        HtmlTable table = new HtmlTable();
        System.Text.StringBuilder sb = new System.Text.StringBuilder("");
        System.IO.StringWriter tw = new System.IO.StringWriter(sb);
        HtmlTextWriter hw = new HtmlTextWriter(tw);
        box.RenderControl(hw);


        cell2.Controls.Add(lit);
        //r.Cells.Add(cell1);

        HtmlTableCell cell3 = new HtmlTableCell();
        TextBox box1 = new TextBox();
        lit = new Literal();
        lit.Text = @"<input type='text' value='" + "" + "' name='tAmt' maxlength='50' size='100' onkeypress='_fNvALIDeNTRY(D,7)' onkeyup='OthExpCalc(this)' class='textbox' style='width:90%;height:19px;text-align:right' />";
        sb = new System.Text.StringBuilder("");
        tw = new System.IO.StringWriter(sb);
        hw = new HtmlTextWriter(tw);
        box1.RenderControl(hw);

        cell3.Controls.Add(lit);
        r.Cells.Add(cell3);
        r.Cells.Add(cell2);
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
        //}
        hidtamtval.Value = "0";

    }
    protected override void OnLoadComplete(EventArgs e)
    {
        if (isSavedPage)
        {
            Distance_calculation dist = new Distance_calculation();
            if (!isEmpty)
                generateOtherExpControls(dist);
        }
    }



    //private void generateOtherExpControls(Distance_calculation dist)
    //{

    //    DataTable t2 = dist.getSavedOtheExpRecord(monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString(), sfcode);
    //    HtmlTable htmlTable = (HtmlTable)FindControl("tableId");
    //    DataTable otherExp1 = dist.getOthrExp(divcode);

    //    for (int p = htmlTable.Rows.Count - 1; p > 0; p--)
    //    {
    //        if (t2.Rows.Count > 0)
    //            htmlTable.Rows.RemoveAt(p);
    //        else
    //        {
    //            generateOtherExpListData(otherExp1);
    //        }

    //    }
    //    for (int i = 0; i < t2.Rows.Count; i++)
    //    {

    //        HtmlTableRow r = new HtmlTableRow();
    //        DropDownList d = new DropDownList();
    //        d.ID = "otherExp_" + i;
    //        d.CssClass = "otherExp";


    //        if (otherExp1.Rows.Count > 0)
    //        {
    //            foreach (DataRow row in otherExp1.Rows)
    //            {
    //                ListItem list = new ListItem();
    //                list.Text = row["Expense_Parameter_Name"].ToString();
    //                list.Value = row["Expense_Parameter_Code"].ToString() + "##" + row["Fixed_Amount"].ToString();
    //                d.Items.Add(list);
    //            }
    //            d.Items.Insert(0, new ListItem("--Select--", "0"));

    //        }
    //        string amnt = t2.Rows[i]["amt"].ToString();
    //        otherExpAmnttot = otherExpAmnttot + Convert.ToInt32(amnt);
    //        string rm = t2.Rows[i]["remarks"].ToString();
    //        d.Text = t2.Rows[i]["Paritulars"].ToString();
    //        d.Items.FindByText(t2.Rows[i]["Paritulars"].ToString()).Selected = true;
    //        HtmlTableCell cell1 = new HtmlTableCell();
    //        cell1.Controls.Add(d);
    //        r.Cells.Add(cell1);

    //        HtmlTableCell cell2 = new HtmlTableCell();
    //        TextBox box = new TextBox();
    //        Literal lit = new Literal();
    //        lit.Text = @"<input type='text' class='textbox' name='OthExpVal' id='OthExpVal_" + i + "' runat='server' value='" + amnt + "' size='6' maxlength=4 onkeyup='OthExpCalc(this)'/>";
    //        HtmlTable table = new HtmlTable();
    //        System.Text.StringBuilder sb = new System.Text.StringBuilder("");
    //        System.IO.StringWriter tw = new System.IO.StringWriter(sb);
    //        HtmlTextWriter hw = new HtmlTextWriter(tw);
    //        box.RenderControl(hw);


    //        cell2.Controls.Add(lit);
    //        r.Cells.Add(cell2);
    //        HtmlTableCell cell3 = new HtmlTableCell();
    //        TextBox box1 = new TextBox();
    //        lit = new Literal();
    //        lit.Text = @"<input type='text' class='textbox' name='OthExpRmk' id='OthExpRmk_" + i + "' runat='server' value='" + rm + "' size='500' onkeyup='OthExpCalc(this)'/>";
    //        sb = new System.Text.StringBuilder("");
    //        tw = new System.IO.StringWriter(sb);
    //        hw = new HtmlTextWriter(tw);
    //        box1.RenderControl(hw);

    //        cell3.Controls.Add(lit);
    //        r.Cells.Add(cell3);
    //        HtmlTableCell cell4 = new HtmlTableCell();
    //        Button b1 = new Button();
    //        lit = new Literal();
    //        lit.Text = @"<input type='button' id='btnadd' value=' + ' class='btnSave' onclick='_AdRowByCurrElem(this)' />";
    //        sb = new System.Text.StringBuilder("");
    //        tw = new System.IO.StringWriter(sb);
    //        hw = new HtmlTextWriter(tw);
    //        b1.RenderControl(hw);
    //        cell4.Controls.Add(lit);
    //        r.Cells.Add(cell4);
    //        HtmlTableCell cell5 = new HtmlTableCell();
    //        Button b2 = new Button();
    //        lit = new Literal();
    //        lit.Text = @"<input type='button' id='btndel' value=' - ' class='btnSave' onclick='DRForOthExp(this,this.parentNode.parentNode,1)' />";
    //        sb = new System.Text.StringBuilder("");
    //        tw = new System.IO.StringWriter(sb);
    //        hw = new HtmlTextWriter(tw);
    //        b2.RenderControl(hw);

    //        cell5.Controls.Add(lit);
    //        r.Cells.Add(cell5);

    //        htmlTable.Rows.Add(r);
    //    }
    //}


}