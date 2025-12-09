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
    int osexcnt = 0;
    int excnt = 0;
    bool isSavedPage = false;
    bool isEmpty = true;
    string sfcode = string.Empty;
    string strFileDateTime = string.Empty;
    string divcode = string.Empty;
    string home = string.Empty;
    DataSet expenseDataset = null;
    DataSet placeDataset = null;
    DataSet MgrAllwTyp = null;
    double otherExpAmnttot = 0;
    string osFrmCode1 = string.Empty;
    int distrng;
    int contos = 0;
    int sNo = 0;
    int typ = 0;
    string frmToPls = string.Empty;

    ArrayList pList = new ArrayList();
    public Dictionary<String, String> colors = new Dictionary<string, string>();
    public ArrayList colList = new ArrayList();
    protected void Page_Load(object sender, EventArgs e)
    {
        sfcode = Convert.ToString(Session["Sf_Code"]);
        divcode = Convert.ToString(Session["div_code"]);
        if (Request.QueryString["home"] != null)
        {
            home = Request.QueryString["home"].ToString();
        }
        colList.Add("LightCoral");
        colList.Add("Green");
        colList.Add("Yellow");
        colList.Add("Orange");
        colList.Add("Aquamarine");
        colList.Add("DarkSalmon");
        colList.Add("MediumSlateBlue");
        colList.Add("OliveDrab");
        colList.Add("LightSeaGreen");
        colList.Add("MediumSeaGreen ");
        colList.Add("LightCoral");
        colList.Add("Green");
        colList.Add("Yellow");
        colList.Add("Orange");
        colList.Add("Aquamarine");
        colList.Add("DarkSalmon");
        colList.Add("MediumSlateBlue");
        colList.Add("OliveDrab");
        colList.Add("LightSeaGreen");
        colList.Add("MediumSeaGreen ");
        colList.Add("LightCoral");
        colList.Add("Green");
        colList.Add("Yellow");
        colList.Add("Orange");
        colList.Add("Aquamarine");
        colList.Add("DarkSalmon");
        colList.Add("MediumSlateBlue");
        colList.Add("OliveDrab");
        colList.Add("LightSeaGreen");
        colList.Add("MediumSeaGreen ");
        colList.Add("LightCoral");
        colList.Add("Green");
        colList.Add("Yellow");
        colList.Add("Orange");
        colList.Add("Aquamarine");
        colList.Add("DarkSalmon");
        colList.Add("MediumSlateBlue");
        colList.Add("OliveDrab");
        colList.Add("LightSeaGreen");
        colList.Add("MediumSeaGreen ");
        colList.Add("LightCoral");
        colList.Add("Green");
        colList.Add("Yellow");
        colList.Add("Orange");
        colList.Add("Aquamarine");
        colList.Add("DarkSalmon");
        colList.Add("MediumSlateBlue");
        colList.Add("OliveDrab");
        colList.Add("LightSeaGreen");
        colList.Add("MediumSeaGreen ");
        sfCode.Value = sfcode;
        divCode.Value = divcode;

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
        monthId.Items.Insert(0, new ListItem("  Select Month  ", "0"));
    }

    private void bind_year_ddl()
    {
        int year = (System.DateTime.Now.Year);
        for (int intCount = 2022; intCount <= year + 1; intCount++)
        {
            yearID.Items.Add(intCount.ToString());
        }
        yearID.Items.Insert(0, new ListItem("  Select Year  ", "0"));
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
    private string getAllTypes(string places)
    {
        string distinctPlaces = "";
        if (null != places && places != "")
        {
            String[] iteams = places.Split(',');
            var distSet = new HashSet<String>(iteams);
            int counter = 0;
            osexcnt = 0;
            excnt = 0;
            foreach (string p in distSet)
            {
                string p1 = "";
                if ((p.Length - p.LastIndexOf('(')) == 4)
                {
                    p1 = p.Substring(p.LastIndexOf('(') + 1, 2);
                }
                else
                    p1 = p.Substring(p.LastIndexOf('(') + 1, 5);
                {
                }
                if ("OS-EX" == p1)
                {
                    osexcnt++;
                }
                else if ("EX" == p1)
                {
                    excnt++;
                }
                p1 = p.Substring(0, p.IndexOf('('));

                if (distinctPlaces != "")
                {
                    if ((counter % 2) == 0)
                        distinctPlaces = distinctPlaces + ",'" + p1 + "'";
                    else
                        distinctPlaces = distinctPlaces + ",'" + p1 + "'";
                }
                else
                    distinctPlaces = "'" + p1 + "'";



                counter++;

            }
        }
        return distinctPlaces;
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
                list.Add(i);
            }
            else
            {
                list.Add(i);
            }

        }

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
                if (p.Contains("(EX"))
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

        Response.Redirect("RptAutoExpense_Mgr_AuroBindo.aspx");
        mainDiv.Style.Remove("background-color");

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

            Distance_calculation_001_New Exp = new Distance_calculation_001_New();

            Distance_calculation_New Exp1 = new Distance_calculation_New();
            Distance_calculation Exp2 = new Distance_calculation();
            DataTable ds = Exp.getFieldForce(divcode, sfcode);
            DataTable owt = Exp.getotherWorkTypeMGR(divcode);
            //DataTable oscondnMGR = Exp1.OSCondnMGR(divcode, sfcode);
            DataTable excondnMGR = Exp1.EXCondnMGR(divcode, sfcode);
            menuId.Visible = false;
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
            DataTable TD = Exp1.TWD(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
            twd.InnerHtml = TD.Rows[0]["cnt"].ToString();
            DataTable FW = Exp1.FW(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
            fw.InnerHtml = FW.Rows[0]["cnt"].ToString();
            DataTable HQ = Exp1.THQ(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
            hhq.InnerHtml = HQ.Rows[0]["cnt"].ToString();
            DataTable EX = Exp1.TEX(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
            eex.InnerHtml = EX.Rows[0]["cnt"].ToString();
            DataTable OS = Exp1.TOS(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
            oos.InnerHtml = OS.Rows[0]["cnt"].ToString();
            DataTable OSEX = Exp2.TOSEX(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
            osex.InnerHtml = OSEX.Rows[0]["cnt"].ToString();
            DataTable drsmet = Exp1.Drsmet(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
            met.InnerHtml = drsmet.Rows[0]["metcnt"].ToString();
            made.InnerHtml = drsmet.Rows[0]["madecnt"].ToString();
            cavg.InnerHtml = drsmet.Rows[0]["calavg"].ToString();

            DataTable frmPlaceDT = Exp.getFrmandTo(divcode, sfcode);
            DataTable dist = Exp.getDist(divcode, sfcode);


            ListItem[] toLists = new ListItem[frmPlaceDT.Rows.Count];

            if (frmPlaceDT.Rows.Count > 0)
            {
                //int cnt = 0;
                for (int i = 0; i < frmPlaceDT.Rows.Count; i++)
                {
                    DataRow row = frmPlaceDT.Rows[i];
                    ListItem list = new ListItem();
                    list.Text = row["Territory_Name"].ToString();
                    list.Value = row["territory_code"].ToString() + "~" + row["Town_Cat"] + "~" + row["sf_code"];
                    toLists[i] = list;
                    //if (!colors.ContainsKey(row["sf_code"].ToString()))
                    //{
                    //    colors.Add(row["sf_code"].ToString(), colList[cnt].ToString());
                    //    cnt++;
                    //}
                }
            }
            DataSet dsAllowance = Exp1.getAllow(sfcode);
            DataTable allowanceTab = dsAllowance.Tables[0];
            DataTable otherExpTable = Exp.getOthrExp(divcode);

            String ex = "0";
            String os = "0";
            String hq = "0";
            String hill = "0";
            String ex11 = "0";
            String os1 = "0";
            String hq1 = "0";
            string wtyp = "";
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
                    hill = row["os_allowance"].ToString();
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
                // disValue = disValue + r["ToTown"].ToString().Trim() + "#" + r["Distance"] + "$";
                double fare11 = rangeDistanceCalcOtherType(Convert.ToInt32(r["Distance"]), fare, Convert.ToInt32(r["Distance"]));
                disValue = disValue + r["ToTown"].ToString().Trim() + "#" + r["Distance"] + "@" + fare11 + "$";

            }
            distString.Value = disValue;

            string dt3 = ds.Rows[0]["sf_joining_date"].ToString();
            Distance_calculation_001_New dsCa = new Distance_calculation_001_New();
            DataSet dsFileName = new DataSet();
            dsFileName = dsCa.getFileNamePath(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString(),dt3);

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


            Distance_calculation dd = new Distance_calculation();
            
            if (Exp.headRecordExist(monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString(), sfcode, dt3))
            {
                DataTable t1 = Exp.getSavedRecord(monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString(), sfcode, dt3);

                DataTable FW_MM = dd.FW_M(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());

                fw.InnerHtml = FW_MM.Rows[0]["cnt"].ToString();


                foreach (DataRow row in t1.Rows)
                {
                    totalAllowance = totalAllowance + Convert.ToDouble(row["Allowance"].ToString());
                    totalDistance = totalDistance + Convert.ToDouble(row["Distance"].ToString());
                    totalFare = totalFare + Convert.ToDouble(row["Fare"].ToString());
                    grandTotal = grandTotal + Convert.ToDouble(row["Total"].ToString());
                    String filter = "Work_Type_Name='" + row["Worktype_Name_M"].ToString() + "'";
                    if (frmTovalues.Value == "")
                        frmTovalues.Value = row["frmTovalues"].ToString();

                    else
                        frmTovalues.Value = frmTovalues.Value + "#" + row["frmTovalues"].ToString();

                }
                t1.Rows.Add();
                t1.Rows[t1.Rows.Count - 1]["Allowance"] = totalAllowance;
                t1.Rows[t1.Rows.Count - 1]["Distance"] = totalDistance;
                t1.Rows[t1.Rows.Count - 1]["Fare"] = totalFare;
                t1.Rows[t1.Rows.Count - 1]["Total"] = grandTotal;
                Distance_calculation cal = new Distance_calculation();

                misExp.Visible = true;
                grdExpMain.Visible = true;
                grdExpMain.DataSource = t1;
                grdExpMain.DataBind();
                generateOtherExpControls(cal);
                DataTable headR = Exp.getHeadRecord(monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString(), sfcode, dt3);
                if (headR.Rows[0]["Status"].ToString() == "1" || headR.Rows[0]["Status"].ToString() == "7" || headR.Rows[0]["Status"].ToString() == "3" || headR.Rows[0]["Status"].ToString() == "8")
                {
                    btnSave.Visible = true;
                    btnDrftSave.Visible = false;
                    messageId.Visible = true;
                    messageId.Text = "Expense yet to proccess";

                }
                else if (headR.Rows[0]["Status"].ToString() == "2")
                {
                    messageId.Visible = true;
                    messageId.Text = "Expense proccessed";
                    btnSave.Visible = false;
                    btnDrftSave.Visible = false;


                }
                else
                {
                    messageId.Visible = false;

                }



            }
            else
            {


                DataSet dsExDist = null;
                expenseDataset = Exp.getExpense_MGR_prevnextrelation_AuroBindo(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
                placeDataset = Exp.getPlaceMGRNEW(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString(), divcode);
                MgrAllwTyp = Exp.getMGRAllowTyp(sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
                dsExDist = Exp.getExDistance(divcode, sfcode, monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString());
                bool FA = false;
                bool VA = false;
                DataTable exDistTab = dsExDist.Tables[0];
                Dictionary<String, String> allowValues = new Dictionary<String, String>();
                DataTable tt = Exp1.getMgrAppr(divcode);
                 DataTable tt1 = Exp1.getmultipleRange(divcode);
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

                DataTable t1 = expenseDataset.Tables[0];
                DataTable t2 = placeDataset.Tables[0];
                DataTable t7 = MgrAllwTyp.Tables[0];
                if (t1.Rows.Count <= 0)
                {
                    btnSave.Visible = false;
                }
                foreach (DataRow row in t1.Rows)
                {
                    String filter = "Activity_Date='" + row["Activity_Date"].ToString() + "'";
                    DataRow[] rows = t2.Select(filter);


                    if (!(row["Worktype_Name_M"].Equals("Field Work")))
                    {
                        string filter8 = "Work_Type_Name='" + row["Worktype_Name_M"].ToString() + "'";
                        DataRow[] ss = owt.Select(filter8);
                        if (ss.Count() > 0)
                        {
                            row["Type_Code"] = "NA";
                        }
                    }

                    foreach (DataRow r in rows)
                    {

                        if (row["TerrPlaces"] != null && row["TerrPlaces"].ToString() != "")
                        {
                            row["TerrPlaces"] = row["TerrPlaces"].ToString() + "," + r["TerrPlaces"] + "(" + r["Type_Code"].ToString() + ")";
                        }
                        else
                        {
                            row["TerrPlaces"] = r["TerrPlaces"] + "(" + r["Type_Code"].ToString() + ")";
                        }

                        String old = "";
                        String curr = "";

                        if (row["Type_Code"] != null)
                        {
                            old = row["Type_Code"].ToString();
                        }
                        if (r["Type_Code"] != null)
                        {
                            curr = r["Type_Code"].ToString();
                        }
                        if (old == "")
                        {
                            row["Type_Code"] = curr;
                        }
                        else if (old.Equals("OS-EX"))
                        {
                        }
                        else if (curr.Equals("OS-EX"))
                        {
                            row["Type_Code"] = curr;
                        }
                        else if (curr.Equals("OS") && !old.Equals("OS-EX"))
                        {
                            row["Type_Code"] = curr;
                        }
                        else if (old.Equals("OS"))
                        {
                        }
                        else if (old.Equals("EX"))
                        {
                        }
                        else if (old.Equals("HQ") && curr.Equals("EX"))
                        {
                            row["Type_Code"] = curr;
                        }
                        else
                        {
                            row["Type_Code"] = curr;
                        }
                        row["CurMRTyp"] = row["Type_Code"];
                    }
                    DataRow[] rows1 = t7.Select(filter);
                    foreach (DataRow r1 in rows1)
                    {
                        string tp1 = r1["typcode"].ToString();
                        row["TypMGR"] = r1["typcode"];

                        if (tp1 == "OS")
                        {
                            row["Type_Code"] = "OS";
                        }
                        else if (tp1 == "EX")
                        {
                            row["Type_Code"] = "EX";
                        }

                    }
                    if (!(row["Worktype_Name_M"].Equals("Field Work")))
                    {
                        string filter8 = "Work_Type_Name='" + row["Worktype_Name_M"].ToString() + "'";
                        DataRow[] ss = owt.Select(filter8);
                        if (ss.Count() > 0)
                        {
                            row["Type_Code"] = ss[0]["Work_Type_Code"];
                        }
                    }

                }

                t1.Columns.Add("PrevType");
                t1.Columns.Add("NextType");
                t1.Columns.Add("PrevName");
                t1.Columns.Add("NextName");
                t1.Columns.Add("Allowance");
                t1.Columns.Add("Distance");
                t1.Columns.Add("Fare");
                t1.Columns.Add("Total");
                t1.Columns.Add("catTemp");
                t1.Columns.Add("temtyp");
                t1.Columns.Add("PrevPlace");
                t1.Columns.Add("NextPlace");
                t1.Columns.Add("Nextsfcode");
                t1.Columns.Add("Prevsfcode");
                t1.Columns.Add("PrevMGRType");
                t1.Columns.Add("NextMGRType");
                t1.Columns.Add("PrevWtype");
                t1.Columns.Add("NextWtype");
                t1.Columns.Add("PrevMRtyp");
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
                        currRow["PrevType"] = prevRow["Type_Code"];
                        currRow["NextType"] = nextRow["Type_Code"];
                        currRow["PrevMGRType"] = prevRow["TypMGR"];
                        currRow["NextMGRType"] = nextRow["TypMGR"];
                        String prev = currRow["PrevType"].ToString();
                        String next = currRow["PrevType"].ToString();
                        currRow["PrevName"] = prevRow["sf_Name"];
                        currRow["NextName"] = nextRow["sf_Name"];
                        String prev1 = currRow["PrevName"].ToString();
                        String next1 = currRow["NextName"].ToString();
                        currRow["PrevPlace"] = prevRow["TerrPlaces"];
                        currRow["NextPlace"] = nextRow["TerrPlaces"];
                        currRow["PrevWtype"] = prevRow["Worktype_Name_M"];
                        currRow["NextWtype"] = nextRow["Worktype_Name_M"];
                        currRow["Prevsfcode"] = prevRow["Territory_Name1"];
                        currRow["Nextsfcode"] = nextRow["Territory_Name1"];
                        currRow["PrevMRtyp"] = prevRow["CurMRTyp"];
                        currRow["Allowance"] = (currRow["Type_Code"] == null ? "0" : (currRow["Type_Code"].ToString() == "HQ" ? hq : currRow["Type_Code"].ToString() == "OS" ? os : currRow["Type_Code"].ToString() == "EX" ? ex : currRow["Type_Code"].ToString() == "OS-EX" ? os : "0"));
                        string nextPlace = currRow["NextPlace"].ToString();
                        string currPlace = currRow["TerrPlaces"].ToString();
                        string prevPlace = currRow["PrevPlace"].ToString();
                        string curwtype = currRow["Worktype_Name_M"].ToString();
                        string prevwtype = currRow["PrevWtype"].ToString();
                        string nextwtype = currRow["NextWtype"].ToString();
                        string prevsfcode = currRow["Prevsfcode"].ToString();
                        string nextsfcode = currRow["Nextsfcode"].ToString();
                        string currsfcode = currRow["Territory_Name1"].ToString();
                        string prevMGRTyp = currRow["PrevMGRType"].ToString();
                        string nextMGRTyp = currRow["NextMGRType"].ToString();
                        string currMGRTyp = currRow["TypMGR"].ToString();
                        string prevMRTyp = currRow["PrevMRtyp"].ToString();
                        String currCatType = "";
                        String prevCatType = "";
                        String nextCatType = "";
                        String currsfname = "";
                        currsfname = currRow["sf_name"].ToString();
                        if (currsfname.Contains(','))
                        {
                            currsfname = currRow["Territory_name1"].ToString();
                        }
                        if (currRow["TypMGR"].ToString() == "OS")
                        {
                            currRow["Type_Code"] = "OS";
                        }
                        if (currRow["Type_Code"] != null)
                        {
                            currCatType = currRow["Type_Code"].ToString();
                        }
                        if (prevRow["prevType"] != null)
                        {
                            prevCatType = currRow["prevType"].ToString();
                        }
                        if (nextRow["nextType"] != null)
                        {
                            nextCatType = currRow["nextType"].ToString();

                        }
                        int intcnt = 0;
                        string temptype = "";
                        if (curwtype != "Field Work")
                        {

                            if ((currCatType == "FA" || currCatType == "AS-FA" || currCatType == "AA-FA") && (nextCatType == "FA" || nextCatType == "AS-FA" || nextCatType == "AA-FA") && curwtype == nextwtype && curwtype == prevwtype && i != 0 && (prevCatType == "FA" || prevCatType == "FF" || prevCatType == "FM" || prevCatType == "AS-FA" || prevCatType == "AA-FA"))
                            {
                                intcnt = 1;
                                temptype = "FM";
                            }
                            else if ((currCatType == "FA" || currCatType == "AS-FA" || currCatType == "AA-FA") && (nextCatType == "FA" || nextCatType == "AS-FA" || nextCatType == "AA-FA") && curwtype != nextwtype && curwtype != prevwtype && (prevCatType == "FA" || prevCatType == "FF" || prevCatType == "FM" || prevCatType == "AS-FA" || prevCatType == "AA-FA"))
                            {
                                intcnt = 1;
                                temptype = "FD";
                            }
                            else if ((currCatType == "FA" || currCatType == "AS-FA" || currCatType == "AA-FA") && (nextCatType == "FA" || nextCatType == "AS-FA" || nextCatType == "AA-FA") && curwtype != nextwtype && curwtype == prevwtype && (prevCatType == "FA" || prevCatType == "FF" || prevCatType == "FM" || prevCatType == "AS-FA" || prevCatType == "AA-FA"))
                            {
                                intcnt = 1;
                                temptype = "FF";
                            }
                            else if ((currCatType == "FA" || currCatType == "AS-FA" || currCatType == "AA-FA") && (nextCatType != "AS-FA" || nextCatType != "AA-FA" || nextCatType != "FA") && curwtype == nextwtype && curwtype != prevwtype && (prevCatType == "FA" || prevCatType == "FF" || prevCatType == "FM" || prevCatType == "AS-FA" || prevCatType == "AA-FA"))
                            {
                                intcnt = 1;
                                temptype = "FF";
                            }
                            else if ((currCatType == "FA" || currCatType == "AS-FA" || currCatType == "AA-FA") && (prevCatType != "FA" || prevCatType != "AA-FA" || prevCatType != "AS-FA" || i == 0) && curwtype == nextwtype)
                            {
                                intcnt = 1;
                                temptype = "FF";
                            }
                            else if ((currCatType == "FA" || currCatType == "AS-FA" || currCatType == "AA-FA") && curwtype != nextwtype && curwtype != prevwtype )
                            {
                                intcnt = 1;
                                temptype = "FD";
                            }
                            else if ((currCatType == "FA" || currCatType == "AS-FA" || currCatType == "AA-FA") && curwtype != nextwtype && i==0)
                            {
                                intcnt = 1;
                                temptype = "FD";
                            }
                            else if ((currCatType == "FA" || currCatType == "AS-FA" || currCatType == "AA-FA") && curwtype != nextwtype)
                            {
                                intcnt = 1;
                                temptype = "FF";
                            }
                        }
                        currRow["temtyp"] = temptype;
                       
                        if (currCatType == "HQ")
                        {
                            currRow["Territory_Name"] = getDisplayPlaceOfWork(currRow["Territory_Name"].ToString());
                            currRow["Distance"] = "0";
                            currRow["Fare"] = 0;
                            double allow;
                            //String filter = "sf_code='" + currsfname + "'";
                            //DataRow[] ss1 = oscondnMGR.Select(filter);
                            //if (ss1.Count() > 0)
                            //{
                            //    currRow["Allowance"] = os;
                            //    currRow["Type_Code"] = "OS";
                            //}
                            //else
                            //{
                                
                           // }
                                DataTable oscondnMGR = Exp1.OSCondnMGR(divcode, sfcode, currsfname);
                                String filterex = "sf_code='" + currsfname + "'";
                                DataRow[] ssex = excondnMGR.Select(filterex);
                                if (oscondnMGR.Rows.Count > 0)
                                {
                                    currRow["Allowance"] = os;
                                    currRow["Type_Code"] = "OS";
                                    if ("EX".Equals(osSingleContn))
                                    {
                                        //if (currCatType.Equals("OS") || currCatType.Equals("OS-EX"))
                                            if ((currCatType.Equals("OS") || currCatType.Equals("OS-EX")) && (prevCatType.Equals("HQ") || prevCatType.Equals("EX") || prevCatType.Equals("NA") || prevCatType.Equals("") || prevCatType.Equals("AS-FA") || prevCatType.Equals("FA") || prevCatType.Equals("FD") || prevCatType.Equals("FF") || i == 0 || prevwtype != "Field Work") && (nextCatType.Equals("HQ") || nextCatType.Equals("EX") || nextCatType.Equals("NA") || nextCatType.Equals("") || nextCatType.Equals("AS-FE") || nextCatType.Equals("AS-FA") || nextCatType.Equals("FA") || nextCatType.Equals("FD") || nextCatType.Equals("FF") || nextwtype != "Field Work"))
                                        {
                                            currRow["Allowance"] = ex;
                                            currRow["Type_Code"] = "EX";
                                        }

                                    }
                                }

                                else if (ssex.Count() > 0)
                                {
                                    currRow["Allowance"] = ex;
                                    currRow["Type_Code"] = "EX";
                                }
                                else
                                {
                                    currRow["Allowance"] = hq;
                                currRow["Type_Code"] = "HQ";
                            }

                               // currRow["Allowance"] = hq;

                                allow = Convert.ToDouble(currRow["Allowance"].ToString());
                                if (toPlace != "")
                                    toPlace = toPlace + "," + currRow["TerrPlaces"];
                                else
                                {
                                    toPlace = currRow["TerrPlaces"].ToString();
                                }
                                pList.Add(currRow["TerrPlaces"].ToString());
                                toPlace = getDistinctPlaces(toPlace);
                                string pp1 = "";
                                pp1 = getDisplayToPlaces(toPlace);
                                double osDistance = 0;
                                double rngfare = 0;
                            if (currRow["Type_Code"].ToString() != "HQ")
                            {
                                if (rng_km_oneway.ToString() == "1")
                                {
                                    getExpenseAlloscondition_Veritaz(Exp1, "S-END", pp1, "", "", "", "", currsfname, out osDistance, out rngfare, out typ, out frmToPls, "EX", currRow["CurMRTyp"].ToString(), getDisplayToPlaces(prevPlace), prevMRTyp);
                                }
                                else
                                {
                                    getExpenseAlloscondition(Exp1, "S-END", pp1, "", "", "", "", currsfname, out osDistance, out rngfare, out typ, out frmToPls, "EX", currRow["CurMRTyp"].ToString(), getDisplayToPlaces(prevPlace), prevMRTyp);
                                }
                            }

                                if (frmTovalues.Value == "")
                                    frmTovalues.Value = currRow["Activity_Date"].ToString() + frmToPls;
                                else
                                    frmTovalues.Value = frmTovalues.Value + "#" + currRow["Activity_Date"].ToString() + frmToPls;

                                currRow["Distance"] = osDistance;



                                currRow["Fare"] = rngfare;


                                allow = Convert.ToDouble(currRow["Allowance"].ToString());


                                double total = Math.Round(rngfare, 2) + allow;
                                currRow["Total"] = total;
                                totalAllowance = totalAllowance + allow;
                                totalDistance = totalDistance + osDistance;
                                totalFare = totalFare + Math.Round(rngfare, 2);
                                grandTotal = grandTotal + total;
                                pList = new ArrayList();
                                toPlace = "";



                        }
                        else if (currCatType == "EX" && curwtype == "Field Work")
                        {
                            currRow["Territory_Name"] = getDisplayPlaceOfWork(currRow["Territory_Name"].ToString());
                            
                            DataTable oscondnMGR = Exp1.OSCondnMGR(divcode, sfcode, currsfname);
                            if (oscondnMGR.Rows.Count > 0)
                            {
                                currRow["Allowance"] = os;
                                currRow["Type_Code"] = "OS";
                            }
                            else
                            {
                                currRow["Allowance"] = ex;
                                currRow["Type_Code"] = "EX";
                            }

                            if (toPlace != "")
                                toPlace = toPlace + "," + currRow["TerrPlaces"];
                            else
                            {
                                toPlace = currRow["TerrPlaces"].ToString();
                            }
                            pList.Add(currRow["TerrPlaces"].ToString());
                            toPlace = getDistinctPlaces(toPlace);
                            string pp1 = "";
                            pp1 = getDisplayToPlaces(toPlace);
                            double osDistance = 0;
                            double rngfare = 0.0;
                            if (rng_km_oneway.ToString() == "1")
                            {
                                getExpenseAlloscondition_Veritaz(Exp1, "S-END", pp1, "", "", "", "", currsfname, out osDistance, out rngfare, out typ, out frmToPls, "EX", currRow["CurMRTyp"].ToString(), getDisplayToPlaces(prevPlace), prevMRTyp);
                            }
                            else
                            {
                                getExpenseAlloscondition(Exp1, "S-END", pp1, "", "", "", "", currsfname, out osDistance, out rngfare, out typ, out frmToPls, "EX", currRow["CurMRTyp"].ToString(), getDisplayToPlaces(prevPlace), prevMRTyp);
                            }

                            if (frmTovalues.Value == "")
                                frmTovalues.Value = currRow["Activity_Date"].ToString() + frmToPls;
                            else
                                frmTovalues.Value = frmTovalues.Value + "#" + currRow["Activity_Date"].ToString() + frmToPls;
                           
                            currRow["Distance"] = osDistance;

                                                   
                           
                            currRow["Fare"] =rngfare;
                            double allow;

                            allow = Convert.ToDouble(currRow["Allowance"].ToString());


                            double total = Math.Round(rngfare,2) + allow;
                            currRow["Total"] = total;
                            totalAllowance = totalAllowance + allow;
                            totalDistance = totalDistance + osDistance;
                            totalFare = totalFare + Math.Round(rngfare,2);
                            grandTotal = grandTotal + total;
                            pList = new ArrayList();
                            toPlace = "";
                        }
                        else if ((!currRow["Worktype_Name_M"].Equals("Field Work")) && currRow["Activity_Date"].ToString() != null && currRow["Activity_Date"].ToString() != "")
                        {
                            double allow1 = 0;
                            if (!currRow["Worktype_Name_M"].Equals("Field Work") && (currCatType.Equals("VA") || currCatType.Equals("FA")))
                            {
                                DataTable allDT = null;
                                if (currCatType.Equals("VA") && !VA)
                                {
                                    allDT = Exp1.getVA_FA_Details_MGR(sfcode, divcode, "VA");

                                    for (int j = 0; j < allDT.Rows.Count; j++)
                                    {
                                        DataRow row = allDT.Rows[j];
                                        allowValues[row["Work_Type_Name"].ToString()] = row["Wtype_Fixed_Column" + (j + 1)].ToString();
                                    }
                                    VA = true;

                                }
                                else if (currCatType.Equals("FA") && !FA)
                                {
                                    allDT = Exp1.getVA_FA_Details_MGR(sfcode, divcode, "FA");
                                    foreach (DataRow row in allDT.Rows)
                                    {
                                        allowValues[row["Work_Type_Name"].ToString()] = row["fixed_amount"].ToString();
                                    }
                                    FA = true;
                                }
                                allow1 = Convert.ToDouble(allowValues[currRow["Worktype_Name_M"].ToString()]);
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
                        else if ((currCatType.Equals("OS") || currCatType.Equals("OS-EX")) && (prevCatType.Equals("HQ") || prevCatType.Equals("EX") || prevCatType.Equals("0") || prevCatType.Equals("NA") || prevCatType.Equals("") || prevCatType.Equals("AS-FA") || prevCatType.Equals("FA") || prevCatType.Equals("FD") || prevCatType.Equals("FF") || prevCatType.Equals("AA-FA") || i == 0 || prevwtype != "Field Work") && (nextCatType.Equals("HQ") || nextCatType.Equals("EX") || nextCatType.Equals("NA") || nextCatType.Equals("") || nextCatType.Equals("AS-FE") || nextCatType.Equals("AS-FA") || nextCatType.Equals("FA") || nextCatType.Equals("FD") || nextCatType.Equals("FF") || nextCatType.Equals("AA-FA") || nextwtype != "Field Work"))
                        {
                            currRow["Territory_Name"] = getDisplayPlaceOfWork(currRow["Territory_Name"].ToString());
                            if ("EX".Equals(osSingleContn))
                            {
                                if (currCatType.Equals("OS") || currCatType.Equals("OS-EX"))
                                {
                                    currRow["Allowance"] = ex;
                                    currRow["Type_Code"] = "EX";
                                }

                            }
                            else
                            {
                                if (currCatType.Equals("OS") || currCatType.Equals("OS-EX"))
                                {
                                    currRow["Allowance"] = os;
                                    currRow["Type_Code"] = "OS";
                                }

                            }
                            String filterex = "sf_code='" + currsfname + "'";
                             DataRow[] ssex = excondnMGR.Select(filterex);
                                 if (ssex.Count() > 0)
                                {
                                    currRow["Allowance"] = ex;
                                    currRow["Type_Code"] = "EX";
                                }
                                

                            if (toPlace != "")
                                toPlace = toPlace + "," + currRow["TerrPlaces"];
                            else
                            {
                                toPlace = currRow["TerrPlaces"].ToString();
                            }
                            toPlace = getDistinctPlaces(toPlace);
                            pList.Add(currRow["TerrPlaces"].ToString());

                            //string p = getDisplayToPlaces(toPlace);
                            //string pp1 = getDisplayRemoveHQEXPlaces(toPlace);
                            string types = "";
                            string pp1 = "";
                            if (currsfname.Contains(',') || currRow["TypMGR"].ToString() == "OS")
                            {
                                pp1 = getDisplayToPlaces(toPlace);
                                types = getAllTypes(toPlace);
                            }
                            else
                            {
                                pp1 = getDisplayToPlaces(toPlace);
                                types = getAllTypes(toPlace);
                            }
                            double osDistance = 0;
                            double rngfare = 0;
                            //getExpenseAlloscondition(Exp1, "S-END", pp1, out osDistance, out rngfare, "", "", "", currsfname, osexcnt, excnt, types);
                            if (rng_km_oneway.ToString() == "1")
                            {
                                if (currCatType.Equals("OS-EX"))
                                {
                                    getExpenseAlloscondition_Veritaz(Exp1, "S-END", pp1, "", "", "", "", currsfname, out osDistance, out rngfare, out typ, out frmToPls, "OS-EX", currRow["CurMRTyp"].ToString(), getDisplayToPlaces(prevPlace), prevMRTyp);
                                }
                                else
                                {
                                    getExpenseAlloscondition_Veritaz(Exp1, "S-END", pp1, "", "", "", "", currsfname, out osDistance, out rngfare, out typ, out frmToPls, "OS", currRow["CurMRTyp"].ToString(), getDisplayToPlaces(prevPlace), prevMRTyp);
                                }
                            }
                            else
                            {
                                getExpenseAlloscondition(Exp1, "S-END", pp1, "", "", "", "", currsfname, out osDistance, out rngfare, out typ, out frmToPls, "OS", currRow["CurMRTyp"].ToString(), getDisplayToPlaces(prevPlace), prevMRTyp);
                            }
                            //Console.WriteLine("ssss");
                            // Response.Write(types);
                            // frmToPls = frmToPls.Replace("Head Place", currRow["sf_hq"].ToString());
                            if (frmTovalues.Value == "")
                                frmTovalues.Value = currRow["Activity_Date"].ToString() + frmToPls;
                            else
                                frmTovalues.Value = frmTovalues.Value + "#" + currRow["Activity_Date"].ToString() + frmToPls;

                            currRow["Distance"] = osDistance;
                            
                           
                            currRow["Fare"] = Math.Round(rngfare,2);
                            // currRow["Distance"] = types;
                            double allow;
                            allow = Convert.ToDouble(currRow["Allowance"].ToString());
                            double total = Math.Round(rngfare,2) + allow;
                            currRow["Total"] = total;
                            totalAllowance = totalAllowance + allow;
                            totalDistance = totalDistance + osDistance;
                            totalFare = totalFare + Math.Round(rngfare,2);
                            grandTotal = grandTotal + total;
                            pList = new ArrayList();
                            toPlace = "";
                        }
                        else if ((currCatType.Equals("OS") || currCatType.Equals("OS-EX")) && (nextCatType.Equals("HQ") || nextCatType.Equals("EX") || nextCatType.Equals("NA") || nextCatType.Equals("") || nextCatType.Equals("AS-FA") || nextCatType.Equals("FA") || nextCatType.Equals("AS-FE") || nextCatType.Equals("AA-FA") || nextwtype != "Field Work"))
                        {
                            currRow["Territory_Name"] = getDisplayPlaceOfWork(currRow["Territory_Name"].ToString());
                            if ("EX".Equals(osContn))
                            {
                                if (currCatType.Equals("OS") || currCatType.Equals("OS-EX"))
                                {
                                    currRow["Allowance"] = ex;
                                    currRow["Type_Code"] = "EX";
                                }

                            }
                            else
                            {
                                if (currCatType.Equals("OS") || currCatType.Equals("OS-EX"))
                                {
                                    currRow["Allowance"] = os;
                                    currRow["Type_Code"] = "OS";
                                }

                            }
                            String filterex = "sf_code='" + currsfname + "'";
                            DataRow[] ssex = excondnMGR.Select(filterex);
                            if (ssex.Count() > 0)
                            {
                                currRow["Allowance"] = ex;
                                currRow["Type_Code"] = "EX";
                            }

                            double osDistance = 0;
                            double rngfare = 0;
                            bool isPvPkg = false;

                            string osFrmCode;

                            // osFlag = false;
                            if (toPlace != "")
                                toPlace = toPlace + "," + currRow["TerrPlaces"];
                            else
                            {
                                toPlace = currRow["TerrPlaces"].ToString();
                            }
                            pList.Add(currRow["TerrPlaces"].ToString());

                            string places = getDistinctPlaces(toPlace);

                            string p = getDisplayToPlaces(places);
                            string pp1 = "";
                            string types = "";
                            if (currsfname.Contains(',') || currRow["TypMGR"].ToString() == "OS")
                            {
                                pp1 = getDisplayToPlaces(places);
                                types = getAllTypes(toPlace);
                            }
                            else
                            {
                                //pp1 = getDisplayRemoveHQEXPlaces(places);
                                pp1 = getDisplayToPlaces(places);
                                types = getAllTypes(toPlace);
                            }
                            double OSEXRangeDist = 0;
                            double individualDis = 0;
                            bool OStoOS = true;
                            // OStoOS = isOStoOSRelation(Exp1,currsfname);
                            if (OStoOS)
                            {
                                string withsingle = "";
                                string pPlace = getSingleOsDistinctPlacesQry(prevPlace);
                                String[] s = pPlace.Split(',');
                                withsingle = s[s.Length - 1];
                                string pp = withsingle.Substring(1, withsingle.Length - 2);

                                string pSfcode = "";
                                string nPlace = "";
                                string np = "";

                                String[] ps = prevsfcode.Split(',');
                                if (ps.Length > 0)
                                {
                                    pSfcode = ps[ps.Length - 1];
                                }
                                if (nextPlace != "")
                                {
                                    nPlace = getSingleOsDistinctPlacesQry(nextPlace);


                                    String[] s1 = nPlace.Split(',');
                                    withsingle = s1[0];
                                    np = withsingle.Substring(1, withsingle.Length - 2);
                                }
                                string nSfcode = "";
                                String[] ns = nextsfcode.Split(',');
                                if (ns.Length > 0)
                                {
                                    nSfcode = ns[0];
                                }
                                if (rng_km_oneway.ToString() == "1")
                                {
                                    if (typ == 1)
                                    {
                                        if (currCatType.Equals("OS-EX"))
                                        {
                                            getExpenseAlloscondition_Veritaz(Exp1, "S-END", pp1, pp, "", pSfcode, "", currsfname, out osDistance, out rngfare, out typ, out frmToPls, "OS-EX", currRow["CurMRTyp"].ToString(), getDisplayToPlaces(prevPlace), prevMRTyp);
                                        }
                                        else
                                        {
                                            getExpenseAlloscondition_Veritaz(Exp1, "S-END", pp1, pp, "", pSfcode, "", currsfname, out osDistance, out rngfare, out typ, out frmToPls, "OS", currRow["CurMRTyp"].ToString(), getDisplayToPlaces(prevPlace), prevMRTyp);
                                        }
                                    }
                                    else
                                    {
                                        if (currCatType.Equals("OS-EX"))
                                        {
                                            getExpenseAlloscondition_Veritaz(Exp1, "END", pp1, pp, "", pSfcode, "", currsfname, out osDistance, out rngfare, out typ, out frmToPls, "OS-EX", currRow["CurMRTyp"].ToString(), getDisplayToPlaces(prevPlace), prevMRTyp);
                                        }
                                        else
                                        {
                                            getExpenseAlloscondition_Veritaz(Exp1, "END", pp1, pp, "", pSfcode, "", currsfname, out osDistance, out rngfare, out typ, out frmToPls, "OS", currRow["CurMRTyp"].ToString(), getDisplayToPlaces(prevPlace), prevMRTyp);
                                        }
                                    }
                                }
                                else
                                {
                                    if (typ == 1)
                                    {
                                        getExpenseAlloscondition(Exp1, "S-END", pp1, pp, "", pSfcode, "", currsfname, out osDistance, out rngfare, out typ, out frmToPls, "OS", currRow["CurMRTyp"].ToString(), getDisplayToPlaces(prevPlace), prevMRTyp);
                                    }
                                    else
                                    {
                                        getExpenseAlloscondition(Exp1, "END", pp1, pp, "", pSfcode, "", currsfname, out osDistance, out rngfare, out typ, out frmToPls, "OS", currRow["CurMRTyp"].ToString(), getDisplayToPlaces(prevPlace), prevMRTyp);
                                    }
                                }
                                if (frmTovalues.Value == "")
                                    frmTovalues.Value = currRow["Activity_Date"].ToString() + frmToPls;
                                else
                                    frmTovalues.Value = frmTovalues.Value + "#" + currRow["Activity_Date"].ToString() + frmToPls;


                            }
                           
                          

                            tDistance = tDistance + osDistance;

                            currRow["Distance"] = tDistance;
                            

                            double totFare = 0;
                            
                          
                            totFare = rngfare;


                            currRow["Fare"] = Math.Round(totFare,2);
                            double allow;
                            allow = Convert.ToDouble(currRow["Allowance"].ToString());

                            // double allow = Convert.ToDouble(currRow["Allowance"].ToString());
                            double total = Math.Round(totFare,2) + allow;
                            currRow["Total"] = total;
                            totalAllowance = totalAllowance + allow;
                            totalDistance = totalDistance + osDistance;
                            totalFare = Math.Round(totalFare,2) + totFare;
                            grandTotal = grandTotal + total;

                            toPlace = "";
                            // osCalculated = false;
                            tDistance = 0;

                            pList = new ArrayList();
                        }

                        else if ((currCatType.Equals("OS") || currCatType.Equals("OS-EX")) && (nextCatType.Equals("OS") || nextCatType.Equals("OS-EX") || nextCatType.Equals("")))
                        {
                            String filterex = "sf_code='" + currsfname + "'";
                            int allwchg = 0;
                            DataRow[] ssex = excondnMGR.Select(filterex);
                            if (ssex.Count() > 0)
                            {
                                currRow["Allowance"] = ex;
                                currRow["Type_Code"] = "EX";
                                allwchg = 1;
                            }
                            currRow["Territory_Name"] = getDisplayPlaceOfWork(currRow["Territory_Name"].ToString());
                            double osDistance = 0;
                            double rngfare = 0;

                            toPlace = currRow["TerrPlaces"].ToString();
                            pList.Add(currRow["TerrPlaces"].ToString());
                            // currRow["Territory_Name"] = getDisplayPlaceOfWork(currRow["Territory_Name"].ToString());
                            string places = getDistinctPlaces(toPlace);
                            string p = getDisplayToPlaces(places);
                            //string pp1 = getDisplayRemoveHQEXPlaces(places);
                            string pp1 = "";
                            string types = "";
                            if (currsfname.Contains(',') || currRow["TypMGR"].ToString() == "OS")
                            {
                                pp1 = getDisplayToPlaces(places);
                                types = getAllTypes(toPlace);
                            }
                            else
                            {
                               // pp1 = getDisplayRemoveHQEXPlaces(places);
                                pp1 = getDisplayToPlaces(places);
                                types = getAllTypes(toPlace);
                            }
                            string nSfcode = "";
                            string pSfcode = "";
                            string pPlace = "";
                            string nPlace = "";
                            string withsingle = "";
                            string pp = "";
                            string np = "";
                            if (prevPlace != "" && i != 0)
                            {
                                if (prevCatType.Equals("OS") || prevCatType.Equals("OS-EX"))
                                {
                                    pPlace = getSingleOsDistinctPlacesQry(prevPlace);


                                    String[] s = pPlace.Split(',');
                                    withsingle = s[s.Length - 1];
                                    pp = withsingle.Substring(1, withsingle.Length - 2);
                                    String[] ps = prevsfcode.Split(',');
                                    if (ps.Length > 0)
                                    {
                                        pSfcode = ps[ps.Length - 1];
                                    }
                                }
                            }


                            if (nextPlace != "")
                            {
                                nPlace = getSingleOsDistinctPlacesQry(nextPlace);


                                String[] s = nPlace.Split(',');
                                withsingle = s[0];
                                np = withsingle.Substring(1, withsingle.Length - 2);
                                String[] ns = nextsfcode.Split(',');
                                if (ns.Length > 0)
                                {
                                    nSfcode = ns[0];
                                }
                            }

                            string con = "CON";
                           // if (typ == 1 || prevCatType == "EX" || prevCatType == "HQ")
                                if (typ == 1 || prevCatType == "EX" || prevCatType == "HQ" || prevCatType == "" || i == 0)
                                {
                                con = "START";
                            }
                            if (rng_km_oneway.ToString() == "1")
                            {
                                if (allwchg == 1)
                                {
                                    getExpenseAlloscondition_Veritaz(Exp1, "S-END", pp1, "", "", "", "", currsfname, out osDistance, out rngfare, out typ, out frmToPls, "EX", currRow["CurMRTyp"].ToString(), getDisplayToPlaces(prevPlace), prevMRTyp);
                                }
                                else
                                {
                                    if (prevPlace != "")
                                    {
                                        if (currCatType.Equals("OS-EX"))
                                        {
                                            getExpenseAlloscondition_Veritaz(Exp1, con, pp1, pp, np, pSfcode, nSfcode, currsfname, out osDistance, out rngfare, out typ, out frmToPls, "OS-EX", currRow["CurMRTyp"].ToString(), getDisplayToPlaces(prevPlace), prevMRTyp);
                                        }
                                        else
                                        {
                                            getExpenseAlloscondition_Veritaz(Exp1, con, pp1, pp, np, pSfcode, nSfcode, currsfname, out osDistance, out rngfare, out typ, out frmToPls, "OS", currRow["CurMRTyp"].ToString(), getDisplayToPlaces(prevPlace), prevMRTyp);
                                        }
                                    }
                                    else
                                    {
                                        if (currCatType.Equals("OS-EX"))
                                        {
                                            getExpenseAlloscondition_Veritaz(Exp1, "START", pp1, pp, np, pSfcode, nSfcode, currsfname, out osDistance, out rngfare, out typ, out frmToPls, "OS-EX", currRow["CurMRTyp"].ToString(), getDisplayToPlaces(prevPlace), prevMRTyp);
                                        }
                                        else
                                        {
                                            getExpenseAlloscondition_Veritaz(Exp1, "START", pp1, pp, np, pSfcode, nSfcode, currsfname, out osDistance, out rngfare, out typ, out frmToPls, "OS", currRow["CurMRTyp"].ToString(), getDisplayToPlaces(prevPlace), prevMRTyp);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                if (prevPlace != "")
                                {
                                    getExpenseAlloscondition(Exp1, con, pp1, pp, np, pSfcode, nSfcode, currsfname, out osDistance, out rngfare, out typ, out frmToPls, "OS", currRow["CurMRTyp"].ToString(), getDisplayToPlaces(prevPlace), prevMRTyp);
                                }
                                else
                                {
                                    getExpenseAlloscondition(Exp1, "START", pp1, pp, np, pSfcode, nSfcode, currsfname, out osDistance, out rngfare, out typ, out frmToPls, "OS", currRow["CurMRTyp"].ToString(), getDisplayToPlaces(prevPlace), prevMRTyp);
                                }
                            }
                            //frmToPls = frmToPls.Replace("Head Place", currRow["sf_hq"].ToString());
                            if (frmTovalues.Value == "")
                                frmTovalues.Value = currRow["Activity_Date"].ToString() + frmToPls;
                            else
                                frmTovalues.Value = frmTovalues.Value + "#" + currRow["Activity_Date"].ToString() + frmToPls;

                           
                            tDistance = tDistance + osDistance;
                            currRow["Distance"] = tDistance;
                          

                       
                            double totFare = rngfare;

                            currRow["Fare"] = Math.Round(rngfare,2);

                            double allow;

                           
                            allow = Convert.ToDouble(currRow["Allowance"].ToString());

                           
                            double total = Math.Round(totFare,2) + allow;
                            currRow["Total"] = total;
                            totalAllowance = totalAllowance + allow;
                            totalDistance = totalDistance + osDistance;
                            totalFare = totalFare + Math.Round(totFare,2);
                            grandTotal = grandTotal + total;


                            toPlace = "";
                            tDistance = 0;

                            pList = new ArrayList();





                        }
                        //            else if (!(currRow["Worktype_Name_M"].Equals("Field Work")) && (prevCatType.Equals("OS") || prevCatType.Equals("OS-EX")) && (nextCatType.Equals("OS") || nextCatType.Equals("OS-EX") || nextCatType.Equals("")))
                        else if (!(currRow["Worktype_Name_M"].Equals("Field Work")) && !(currRow["Worktype_Name_M"].Equals("Weekly Off")) && !(currRow["Worktype_Name_M"].Equals("Holiday")))
                        {
                            currRow["Total"] = "0";

                            currRow["Distance"] = "0";
                            currRow["Fare"] = 0;
                            String filter = "Work_Type_Name='" + currRow["Worktype_Name_M"].ToString() + "'";
                            DataRow[] ss = owt.Select(filter);
                            if (ss.Count() > 0)
                            {
                               
                                    currRow["catTemp"] = ss[0]["Work_Type_Code"];
                                

                            }
                        }
                        else
                        {
                            currRow["Territory_Name"] = getDisplayPlaceOfWork(currRow["Territory_Name"].ToString());
                            double allow = Convert.ToDouble(currRow["Allowance"].ToString());
                            currRow["Total"] = allow;
                            String filter = "Work_Type_Name='" + currRow["Worktype_Name_M"].ToString() + "'";
                            DataRow[] ss = owt.Select(filter);
                            if (ss.Count() > 0)
                            {
                                currRow["Type_Code"] = ss[0]["Work_Type_Code"];
                            }
                            if (currRow["Allowance"].ToString().Equals("0"))
                            {

                                currRow["Allowance"] = "";
                                currRow["Distance"] = "0";
                            }
                            else
                            {

                                currRow["Distance"] = "0";
                            }

                            double totFare = fare;

                            totalAllowance = totalAllowance + allow;
                            totalDistance = totalDistance + 0;
                            grandTotal = grandTotal + allow;

                            toPlace = "";
                        }
                        if (currRow["Activity_Date"].ToString() == null || currRow["Activity_Date"].ToString() == "")
                        {
                            currRow["Allowance"] = totalAllowance;
                            currRow["Distance"] = totalDistance;
                            currRow["Fare"] = totalFare;
                            currRow["Total"] = grandTotal;
                        }
                        if (currRow["Worktype_Name_M"].ToString().Equals("Weekly Off") || currRow["Worktype_Name_M"].ToString().Equals("Holiday"))
                        {
                            //currRow["Adate"] = "<span style='background-color:#FFE2D5'>" + currRow["Adate"].ToString() + "</span>";
                            currRow["theDayName"] = "<span style='background-color:#FFE2D5'>" + currRow["theDayName"].ToString() + "</span>";
                        }

                    }
                    catch (Exception ex1)
                    {
                        Console.WriteLine("Exception Type: {0}", ex1.GetType());
                        Console.WriteLine("  Message: {0}", ex1.Message);
                    }

                }

                Distance_calculation cal = new Distance_calculation();
                misExp.Visible = true;
                grdExpMain.Visible = true;
                grdExpMain.DataSource = t1;
                grdExpMain.DataBind();
                generateOtherExpListData(otherExpTable);
                generateEmptyOtherExpControls(cal);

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
                HiddenField allowTypeVal = (HiddenField)gridRow.FindControl("allowTypeHidden");
                HiddenField allowTypeHidden = (HiddenField)gridRow.FindControl("allowTypeHidden1");
                HiddenField allowTypeHidden2 = (HiddenField)gridRow.FindControl("allowTypeHidden2");
                DropDownList allowType = ((DropDownList)gridRow.FindControl("AllowType"));
                DropDownList toBox = ((DropDownList)gridRow.FindControl("toPlace"));
                Label allTypLbl = ((Label)gridRow.FindControl("lblCat"));
                TextBox txtAllow = ((TextBox)gridRow.FindControl("txtAllow"));
                Label allowLbl = ((Label)gridRow.FindControl("lblAllw"));
                TextBox txtFare = ((TextBox)gridRow.FindControl("txtFare"));
                Label fareLbl = ((Label)gridRow.FindControl("lblFare"));
                TextBox txtdist = ((TextBox)gridRow.FindControl("txtdist"));
                Label lblDistance = (Label)gridRow.FindControl("lblDistance");
                HiddenField toHidden = (HiddenField)gridRow.FindControl("toHidden");

                HtmlButton dtlBtn = ((HtmlButton)gridRow.FindControl("dtlBtn"));
                String filter = "Work_Type_Name='" + lblWorkType.Text + "' and Allow_type='" + allTypLbl.Text + "'";
                String filter1 = "Work_Type_Name='" + lblWorkType.Text + "'";
                string filter2 = "work_Type_Name='" + lblWorkType.Text + "'";
                Label lblDayName = (Label)gridRow.FindControl("lblDayName");
                if ("Field Work".Equals(lblWorkType.Text) && ("".Equals(allTypLbl.Text) || "--Select--".Equals(allTypLbl.Text) || "0".Equals(allTypLbl.Text)))
                {
                    allTypLbl.Text = "AS-FE";
                    allowTypeHidden.Value = "AS-FE";
                }

                if (lblWorkType.Text == "Weekly Off" || lblWorkType.Text == "Holiday" || lblWorkType.Text == "Leave" || lblDayName.Text == "Sunday")
                {
                    gridRow.BackColor = System.Drawing.Color.LightSeaGreen;
                }

                if ("Field Work".Equals(lblWorkType.Text) && (("OS".Equals(allTypLbl.Text)) || ("OS-EX".Equals(allTypLbl.Text)) || ("EX".Equals(allTypLbl.Text))))
                {
                    dtlBtn.Style.Add("visibility", "visible");

                }

                if (!"Weekly Off".Equals(lblWorkType.Text) && !"Holiday".Equals(lblWorkType.Text) && !"Leave".Equals(lblWorkType.Text))
                {

                    if ("AA-NF".Equals(allowTypeHidden.Value, StringComparison.OrdinalIgnoreCase))
                    {

                        allowType.Visible = false;
                        allTypLbl.Visible = true;
                        txtAllow.Visible = false;
                        allowLbl.Visible = true;
                        txtFare.Visible = false;
                        fareLbl.Visible = true;
                        changeFromToCtrl(toLists, toBox, toHidden.Value);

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
                        changeFromToCtrl(toLists, toBox, toHidden.Value);
                    }
                    else if ("AE-FE".Equals(allowTypeHidden.Value, StringComparison.OrdinalIgnoreCase))
                    {

                        allowType.Visible = false;
                        allTypLbl.Visible = true;
                        txtAllow.Visible = true;
                        allowLbl.Visible = false;
                        txtFare.Visible = true;
                        fareLbl.Visible = false;
                        changeFromToCtrl(toLists, toBox, toHidden.Value);
                    }
                    else if ("AA-FE".Equals(allowTypeHidden.Value, StringComparison.OrdinalIgnoreCase))
                    {

                        allowType.Visible = false;
                        allTypLbl.Visible = true;
                        txtAllow.Visible = false;
                        allowLbl.Visible = true;
                        txtFare.Visible = true;
                        fareLbl.Visible = false;
                        changeFromToCtrl(toLists, toBox, toHidden.Value);
                    }
                    else if ("AA-FA".Equals(allowTypeHidden.Value, StringComparison.OrdinalIgnoreCase) && ("FD".Equals(allowTypeHidden2.Value, StringComparison.OrdinalIgnoreCase) || "FF".Equals(allowTypeHidden2.Value, StringComparison.OrdinalIgnoreCase) || "FM".Equals(allowTypeHidden2.Value, StringComparison.OrdinalIgnoreCase)|| "FA".Equals(allowTypeHidden2.Value, StringComparison.OrdinalIgnoreCase)))
                    {
                        allowType.Visible = false;
                        allTypLbl.Visible = true;
                        txtAllow.Visible = false;
                        allowLbl.Visible = true;
                        txtFare.Visible = false;
                        fareLbl.Visible = true;
                        changeFromToCtrl(toLists, toBox, toHidden.Value);
                    }
                    else if ("AS-FA".Equals(allowTypeHidden.Value, StringComparison.OrdinalIgnoreCase) && ("FD".Equals(allowTypeHidden2.Value, StringComparison.OrdinalIgnoreCase) || "FF".Equals(allowTypeHidden2.Value, StringComparison.OrdinalIgnoreCase) || "FM".Equals(allowTypeHidden2.Value, StringComparison.OrdinalIgnoreCase)|| "FA".Equals(allowTypeHidden2.Value, StringComparison.OrdinalIgnoreCase)))
                    {
                        allowType.Visible = true;
                        allowType.SelectedValue = allowTypeVal.Value;
                        allTypLbl.Visible = false;
                        txtAllow.Visible = false;
                        allowLbl.Visible = true;
                        txtFare.Visible = false;
                        fareLbl.Visible = true;
                        changeFromToCtrl(toLists, toBox, toHidden.Value);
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
                        changeFromToCtrl(toLists, toBox, toHidden.Value);
                    }
                    else if ("AE-FA".Equals(allowTypeHidden.Value, StringComparison.OrdinalIgnoreCase))
                    {

                        allowType.Visible = false;
                        allTypLbl.Visible = true;
                        txtAllow.Visible = true;
                        allowLbl.Visible = false;
                        txtFare.Visible = false;
                        fareLbl.Visible = true;
                        changeFromToCtrl(toLists, toBox, toHidden.Value);
                    }
                }

            }



        }
        catch (Exception ex)
        {
            Console.WriteLine("Exception Type: {0}", ex.GetType());
            Console.WriteLine("  Message: {0}", ex.Message);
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
    private double rangeDistanceCalc(double d, double totFare, double indOs)
    {
        if (range > 0)
        {
            double onewayDistance = indOs;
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
    private double rangeDistanceCalcOS(double d, double totFare, double indOs)
    {
        if (range > 0)
        {
            double onewayDistance = indOs;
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
    private double rangeDistanceCalcOSEX(double d, double totFare, double indOs)
    {
        if (range > 0)
        {
            double onewayDistance = indOs / 2;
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

    private static void changeFromToCtrl(ListItem[] toLists, DropDownList toBox, string to)
    {

        ListItem[] newtoLists = new ListItem[toLists.Count()];

        for (int i = 0; i < toLists.Count(); i++)
        {
            ListItem l = new ListItem();
            l.Text = toLists[i].Text;
            l.Value = toLists[i].Value;
            newtoLists[i] = l;
        }



        toBox.Visible = true;

        toBox.Items.AddRange(newtoLists);
        if (to != null && to != "")
        {
            toBox.ClearSelection();
            toBox.Items.FindByText(to).Selected = true;
        }
    }
    private bool isRelation(Distance_calculation_New Exp, string currPlace, string nextPlace, string currCatType, string nextCatType, string fromCode, string currsfname)
    {

        return Exp.isRelationExist(getSingleOsDistinctPlacesQry(currPlace), getSingleOsDistinctPlacesQry(nextPlace), currCatType, nextCatType, currsfname, fromCode);
    }
    private bool isOSRelation(Distance_calculation_New Exp, string currPlace, string nextPlace, string currCatType, string nextCatType, string fromCode, string currsfname)
    {

        return Exp.isRelationosExist(getSingleOsDistinctPlacesQry(currPlace), getSingleOsDistinctPlacesQry(nextPlace), currCatType, nextCatType, currsfname, fromCode);
    }
    private bool isRelationPrev(Distance_calculation_New Exp, string currPlace, string nextPlace, string currCatType, string nextCatType, string fromCode, string currsfname)
    {

        return Exp.isRelationExistPrev(getSingleOsDistinctPlacesQry(currPlace), getSingleOsDistinctPlacesQry(nextPlace), currCatType, nextCatType, currsfname, fromCode);
    }
    private bool isOSRelationPrev(Distance_calculation_New Exp, string currPlace, string nextPlace, string currCatType, string nextCatType, string fromCode, string currsfname)
    {

        return Exp.isRelationosExistPrev(getSingleOsDistinctPlacesQry(currPlace), getSingleOsDistinctPlacesQry(nextPlace), currCatType, nextCatType, currsfname, fromCode);
    }

    private bool isOStoOSRelation(Distance_calculation_New Exp, string cursfname)
    {

        return Exp.isRelationostoosExist(cursfname);
    }

    private void getExpenseAlloscondition(Distance_calculation_New Exp, string callType, string places, string prevPlace, string nextplace, string prevSf, string nextSf, string cursfname, out double osDistance, out double rngfare, out int typs, out string frmToPls, string allwTyp, string CurMRTyp, string prevcurPlace, string prevCatType)
    {
        rngfare = Exp.getOSDistanceBySP_bak_onlineMGR(callType, places, prevPlace, nextplace, cursfname, sfcode, prevSf, nextSf, out osDistance, out typs, out frmToPls);
    }


    private void getExpenseAlloscondition_Veritaz(Distance_calculation_New Exp, string callType, string places, string prevPlace, string nextplace, string prevSf, string nextSf, string cursfname, out double osDistance, out double rngfare, out int typs, out string frmToPls, string allwTyp, string CurMRTyp, string prevcurPlace, string prevCatType)
    {
        rngfare = Exp.getOSDistanceBySP_bak_onlineMGR_Veritaz(callType, places, prevPlace, nextplace, cursfname, sfcode, prevSf, nextSf, out osDistance, out typs, out frmToPls, allwTyp, CurMRTyp, prevcurPlace, prevCatType,divcode);
    }

    private double getOsExDistance(Distance_calculation_New Exp, string places, double osDistance, string osFrmCode, out double OSEXRangeDist, string cursfname)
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
            DataSet dsOsExDis = Exp.getOsExDistance(cursfname, qryPlaces, osFrmCode);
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
    private double getOsExDistanceSameOSEX(Distance_calculation_New Exp, string places, double osDistance, string osFrmCode, out double OSEXRangeDist, string currsfname)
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
            DataSet dsOsExDis = Exp.getOsExDistance(currsfname, qryPlaces, osFrmCode);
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
    private double getOsExDistanceOS(Distance_calculation_New Exp, string places, double osDistance, string osFrmCode, out double OSEXRangeDist, string currsfname)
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
            DataSet dsOsExDis = Exp.getOsExDistance(currsfname, qryPlaces, osFrmCode);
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
    private void getOsEXFrmCode(Distance_calculation_New Exp, string places, out double osDistance, out string osFrmCode, string currsfname)
    {

        string osPlace = getOSEXPlace(places);

        DataSet dsDis = null;
        string qryPlaces = getDistinctPlacesQry(places);
        dsDis = Exp.getOsEXFrmCode(currsfname, osPlace);
        osFrmCode = "";
        osDistance = 0;
        if (dsDis.Tables[0].Rows.Count > 0)
        {
            osFrmCode = dsDis.Tables[0].Rows[0]["from_Code"].ToString();
            osDistance = Convert.ToInt32(dsDis.Tables[0].Rows[0]["distance_in_kms"].ToString());
        }

    }
    private void getOsEXFrmCoderws(Distance_calculation_New Exp, string places, out double osDistance, out string osFrmCode, string currsfname)
    {

        string osPlace = getOSEXPlace(places);

        DataSet dsDis = null;
        string qryPlaces = getDistinctPlacesQry(places);
        dsDis = Exp.getOsEXFrmCoderws(currsfname, osPlace);
        osFrmCode = "";
        osDistance = 0;
        if (dsDis.Tables[0].Rows.Count > 0)
        {
            osFrmCode = dsDis.Tables[0].Rows[0]["from_Code"].ToString();
            osDistance = Convert.ToInt32(dsDis.Tables[0].Rows[0]["distance_in_kms"].ToString());
        }

    }

    private void getOsDistAndFrmCode(Distance_calculation_New Exp, string places, out double osDistance, out string osFrmCode, string currsfname)
    {

        string osPlace = getOSPlace(places);
        if ("''" == osPlace)
        {
            getOsEXFrmCode(Exp, places, out osDistance, out osFrmCode, currsfname);
            return;
        }
        DataSet dsDis = null;
        string qryPlaces = getDistinctPlacesQry(places);
        dsDis = Exp.getOsDistance(currsfname, osPlace);
        osDistance = 0;
        osFrmCode = "";

        if (dsDis.Tables[0].Rows.Count > 0)
        {
            osFrmCode = dsDis.Tables[0].Rows[0]["Territory_Code"].ToString();
            osDistance = Convert.ToInt32(dsDis.Tables[0].Rows[0]["distance_in_kms"].ToString());
        }

    }

    private void getOsDistAndFrmCodeSameOSEX(Distance_calculation_New Exp, string places, out double osDistance, out string osFrmCode, string currsfname)
    {

        string osPlace = getOSPlace(places);
        if ("''" == osPlace)
        {
            getOsEXFrmCode(Exp, places, out osDistance, out osFrmCode, currsfname);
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
    private void getOsDistAndFrmCodeNext(Distance_calculation_New Exp, string places, out double osDistance, out string osFrmCode, string currsfname)
    {

        string osPlace = getOSPlace(places);
        if ("''" == osPlace)
        {
            getOsEXFrmCoderws(Exp, places, out osDistance, out osFrmCode, currsfname);
            return;
        }
        DataSet dsDis = null;
        string qryPlaces = getDistinctPlacesQry(places);
        dsDis = Exp.getOsDistancenext(currsfname, osPlace);
        osDistance = 0;
        osFrmCode = "";

        if (dsDis.Tables[0].Rows.Count > 0)
        {
            osFrmCode = dsDis.Tables[0].Rows[0]["Territory_Code"].ToString();
            osDistance = Convert.ToInt32(dsDis.Tables[0].Rows[0]["distance_in_kms"].ToString());
        }


    }
    //private void getOsDistAndFrmCodeNextMultipeOS(Distance_calculation_New Exp, out double osDistance, string osFrmCode, string currsfname)
    //{



    //    DataSet dsDis = null;

    //    dsDis = Exp.getOsDistancenextMultipleOS(currsfname, osFrmCode);
    //    osDistance = 0;


    //    if (dsDis.Tables[0].Rows.Count > 0)
    //    {

    //        osDistance = Convert.ToInt32(dsDis.Tables[0].Rows[0]["distance_in_kms"].ToString());
    //    }


    //}
    private void getSingleOsDistAndFrmCode(Distance_calculation_New Exp, string places, out double osDistance, out string osFrmCode, string currsfname)
    {
        DataSet dsDis = null;
        string qryPlaces = getSingleOsDistinctPlacesQry(places);
        dsDis = Exp.getSingleOsDistance(currsfname, qryPlaces);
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

        saveData(true);

    }
    protected void btnSaveDraft_Click(object sender, EventArgs e)
    {

        saveData(false);

    }
    private void saveData(bool flag)
    {
        Expense ex = new Expense();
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
        HiddenField frmTovalues = (HiddenField)FindControl("frmTovalues");
        values["frmTovalues"] = frmTovalues.Value;
        values["File_Path"] = Attachpath;
        values["callmet"] = met.InnerHtml;
        values["callmade"] = made.InnerHtml;
        values["callavg"] = cavg.InnerHtml;
        if (flag)
        {
            values["flag"] = "1";
        }
        else
        {
            values["flag"] = "0";
        }


        int iReturn = -1;
        Distance_calculation_001_New dist = new Distance_calculation_001_New();

        Distance_calculation dist1 = new Distance_calculation();
        DataTable table = dist1.getMgrAppr(divcode);
        DataTable sf = dist1.getFieldForce(divcode, sfcode);

        if (table.Rows.Count > 0 && Request.QueryString["type"] == null)
        {
            if ("1".Equals(table.Rows[0]["MgrAppr_Remark"].ToString()))
            {
                values["flag"] = "7";

            }
        }
        if (sf.Rows[0]["reporting_to_sf"].ToString() == "admin")
        {
            values["flag"] = "1";
        }

        DataTable ds1 = dist.getFieldForce(divcode, sfcode);
        string soj = ds1.Rows[0]["sf_joining_date"].ToString();
        values["soj"] = soj;
        sNo = dist.getValidheadRecordNo(monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString(), sfcode, soj);
        values["sNo"] = sNo.ToString();

        DataTable ds = dist.getFieldForce(divcode, sfcode);
        if (ds.Rows.Count > 0)
        {
            values["EmpNo"] = ds.Rows[0]["SF_Emp_Id"].ToString();
            values["SfEmpNo"] = ds.Rows[0]["Employee_Id"].ToString();
        }
        else
        {
            values["EmpNo"] = "null";
            values["SfEmpNo"] = "null";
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
                    //command.CommandText = "delete from Trans_Expense_Head WHERE SF_Code='" + values["sf_code"] + "' and Expense_Month=" + values["month"] + " and Expense_Year=" + values["year"] + "  and sf_joining_date='" + values["soj"] + "'";
                    //command.ExecuteNonQuery();
                    if (values["sNo"] == "0")
                    {
                        command.CommandText = "INSERT INTO Trans_Expense_Head " +
                        "(Sl_No,SF_Code,Expense_Month,Expense_Year,Division_Code,sndhqfl,submission_date,Expense_Period,Status_flg,Employee_Id,sf_emp_id,frmTovalues,sf_joining_date,File_Path,call_met,call_made,call_avg)" +
                        "VALUES ((select isnull(max(Sl_No)+1,1) id from Trans_Expense_Head),'" +
                        values["sf_code"] + "'," + values["month"] + "," + values["year"] + "," + values["div_code"] + "," + values["flag"] + ",getdate()," + values["flag"] + ",0,'" + values["EmpNo"] + "','" + values["SfEmpNo"] + "','" + values["frmTovalues"] + "','" + values["soj"] + "','" + values["File_Path"] + "','" + values["callmet"] + "','" + values["callmade"] + "','" + values["callavg"] + "')";
                        command.ExecuteNonQuery();
                    }
                    else
                    {
                        command.CommandText = "update Trans_Expense_Head set sndhqfl=" + values["flag"] + " WHERE sl_no=" + values["sNo"];
                        command.ExecuteNonQuery();
                    }
                }
                else
                {
                    command.CommandText = "INSERT INTO Trans_Expense_Head " +
                    "(Sl_No,SF_Code,Expense_Month,Expense_Year,Division_Code,sndhqfl,submission_date,Expense_Period,Status_flg,Employee_Id,sf_emp_id,frmTovalues,sf_joining_date,File_Path,call_met,call_made,call_avg)" +
                    "VALUES ((select isnull(max(Sl_No)+1,1) id from Trans_Expense_Head),'" +
                    values["sf_code"] + "'," + values["month"] + "," + values["year"] + "," + values["div_code"] + "," + values["flag"] + ",getdate()," + values["flag"] + ",0,'" + values["EmpNo"] + "','" + values["SfEmpNo"] + "','" + values["frmTovalues"] + "','" + values["soj"] + "','" + values["File_Path"] + "','" + values["callmet"] + "','" + values["callmade"] + "','" + values["callavg"] + "')";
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
                    Label lbl_aDate = (Label)gridRow.FindControl("lbl_ADate");
                    string date = lbl_aDate.Text;
                    Label lblDayName = (Label)gridRow.FindControl("lblDayName");
                    Label lblWorkType = (Label)gridRow.FindControl("lblWorkType");
                    Label lblTerritoryName = (Label)gridRow.FindControl("lblTerrName");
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
                    //TextBox txtRemarks = (TextBox)gridRow.FindControl("txtRemarks");
                    Label lblFare = (Label)gridRow.FindControl("lblFare");
                    HiddenField fareHidden = (HiddenField)gridRow.FindControl("fareHidden");
                    Label lblTotal = (Label)gridRow.FindControl("lblTotal");
                    HiddenField totHidden = (HiddenField)gridRow.FindControl("totHidden");
                    HiddenField distHidden = (HiddenField)gridRow.FindControl("distHidden");
                    //HiddenField remarksHidden = (HiddenField)gridRow.FindControl("remarksHidden");
                    values["dayName"] = lblDayName.Text;
                    values["adate"] = date;
                    values["soj"] = soj;
                    values["adate1"] = adateHidden.Value;
                    values["dayName"] = lblDayName.Text;
                    values["workType"] = lblWorkType.Text;
                    values["terrName"] = lblTerritoryName.Text;
                    values["cat"] = allowTypeHidden.Value;
                    values["allowance"] = allowHidden.Value;
                    values["distance"] = distHidden.Value;
                    values["remarks"] = "";
                    values["fare"] = fareHidden.Value;
                    values["total"] = totHidden.Value;
                    values["from"] = "";
                    values["to"] = toHidden.Value;
                    values["catTemp"] = allowTypeHidden1.Value;
                    if (date != "")
                    {
                        command.CommandText = "INSERT INTO Trans_Expense_Detail " +
                                    "(Sl_No,Expense_Date,Expense_Day,Expense_wtype,adate1,Place_of_Work,Expense_All_Type,Expense_Allowance,Expense_Distance,Expense_Fare,catTemp,Expense_Total,Division_Code,from_place,to_place,Mgr_allow,Mgr_amount,Mgr_Remarks,Mgr_total,exp_remarks)" +
                                    "VALUES ((SELECT sl_No FROM Trans_Expense_Head WHERE SF_Code='" + values["sf_code"] + "' and Expense_Month=" + values["month"] + " and Expense_Year=" + values["year"] + " and sf_joining_date='" + values["soj"] + "'),'" +
                                    values["adate"].Replace("'", "\"") + "','" + values["dayName"].Replace("'", "\"") + "','" + values["workType"] + "','" + values["adate1"] + "','" + values["terrName"] + "','" + values["cat"]
                                    + "','" + values["allowance"] + "','" + values["distance"] + "','" + values["fare"] + "','" + values["catTemp"] + "','" + values["total"] + "','" + values["div_code"] + "','" + values["from"] + "','" + values["to"] + "','" + values["allowance"] + "','" + values["fare"] + "','" + values["remarks"] + "','" + values["total"] + "','" + values["remarks"] + "')";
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
                //    if (amount[p] != "" && !e[1].Contains("--Select--"))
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
                    SalesForce sf1 = new SalesForce();
                    iReturn = sf1.check_vac_ex(sfcode);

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

                            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Saved Successfully');window.location='RptAutoExpense_Mgr_AuroBindo.aspx?type=" + Request.QueryString["type"] + "&mon=" + last_month + "&year=" + last_month_year + "&sf_code=" + sfcode + "'</script>");
                        }
                        else if (iReturn == 6)
                        {

                            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Saved Successfully');window.location='RptAutoExpense_Mgr_AuroBindo.aspx?type=" + Request.QueryString["type"] + "&mon=" + curr_month + "&year=" + curr_year + "&sf_code=" + sfcode + "'</script>");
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
                    if ("1".Equals(home))
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Saved Successfully');window.location='../../Default_Mgr.aspx'</script>");
                    }
                    else
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Saved Successfully');window.location='RptAutoExpense_Mgr_AuroBindo.aspx'</script>");
                    }
                }
            }
            catch (Exception ex1)
            {

                Console.WriteLine("Commit Exception Type: {0}", ex1.GetType());

                Console.WriteLine("Message: {0}", ex1.Message);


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
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Error Exists!');window.location='RptAutoExpense_Mgr_AuroBindo.aspx'</script>");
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
            lit.Text = @"<input type='text' value='" + rm + "' name='tP' size='500' maxlength='500' class='textbox' onkeypress='AlphaNumeric_NoSpecialChars(event);' onkeydown='if(event.shiftKey==true && event.keyCode==9){this.parentNode.previousSibling.focus();return false}' style='width:90%;height:19px'/>";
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
            lit.Text = @"<input type='text' value='" + amnt + "' name='tAmt' maxlength='500' size='500' onkeypress='_fNvALIDeNTRY(D,7)' onkeyup='OthExpCalc(this)' class='textbox' style='width:90%;height:19px;text-align:right' />";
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

    //private void generateOtherExpControls(Distance_calculation_001_New dist)
    //{
    //    DataTable ds = dist.getFieldForce(divcode, sfcode);
    //    string dt3 = ds.Rows[0]["sf_joining_date"].ToString();
    //    DataTable t2 = dist.getSavedOtheExpRecord(monthId.SelectedValue.ToString(), yearID.SelectedValue.ToString(), sfcode, dt3);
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
    //        lit.Text = @"<input type='text' class='textbox' name='OthExpRmk' id='OthExpRmk_" + i + "' runat='server' value='" + rm + "' size='50' onkeyup='OthExpCalc(this)'/>";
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