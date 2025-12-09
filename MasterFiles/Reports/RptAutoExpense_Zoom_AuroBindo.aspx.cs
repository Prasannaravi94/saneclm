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
public partial class MasterFiles_MR_RptAutoExpense_AuroBindo : System.Web.UI.Page
{
    bool isSavedPage  = false;
    string sfcode = "";
    string monthId = "";
    string yearID = "";
    string divCode = "";
    string gt = "";
    Distance_calculation Exp = new Distance_calculation();
    protected void Page_Load(object sender, EventArgs e)
    {
        gt = grandTotalName.InnerHtml;
        sfcode = Request.QueryString["sf_code"].ToString();
        divCode = Request.QueryString["divCode"].ToString();
        monthId = Request.QueryString["month"].ToString();
        yearID = Request.QueryString["year"].ToString();
        mnthtxtId.InnerHtml = monthId;
        yrtxtId.InnerHtml = yearID;
 		DataTable rt = Exp.getMgrAppr(divCode);
        if (rt.Rows.Count > 0)
        {
            if ("Y".Equals(rt.Rows[0]["Row_wise_textbox"].ToString()))
            {
                grdExpMain.Columns[10].Visible = true;
                grdExpMain.Columns[11].Visible = true;

            }
        }
        DataTable table = Exp.getSavedHeadRecord(monthId, yearID, sfcode);

        if (table.Rows.Count > 0)
        {
            if ("2".Equals(table.Rows[0]["sndhqfl"].ToString()))
            {
                msgId.Visible = false;
                MainId.Visible = true;

            }
            else
            {
                msgId.Visible = true;
                MainId.Visible = false;
                
            }
        }
        else
        {
            msgId.Visible = true;
            return;
        }

        DataTable ds = Exp.getFieldForce(divCode, sfcode);
        string dt3 = ds.Rows[0]["sf_joining_date"].ToString();
        if ("2".Equals(ds.Rows[0]["sf_type"].ToString()))
        {
            grdExpMain.Columns[7].Visible = false;
            grdExpMain.Columns[10].Visible = true;
            grdExpMain.Columns[11].Visible = true;


        }
        fieldforceId.InnerHtml = "Fieldforce Name :" + ds.Rows[0]["sf_name"].ToString();
        hqId.InnerHtml = "HQ :" + ds.Rows[0]["sf_hq"].ToString();
        empId.InnerHtml = "Employee_ID :" + ds.Rows[0]["Employee_Id"].ToString();

        DataSet dsdiv = null;
        Division div = new Division();
        dsdiv = div.getLogo(divCode);

        if (dsdiv.Tables[0].Rows.Count > 0)
        {
            img.Src = dsdiv.Tables[0].Rows[0]["div_logo"].ToString();
        }


        DataTable t1 = Exp.getSavedRecord(monthId, yearID, sfcode,dt3);
        double totalAllowance = 0;
        double totalDistance = 0;
        double totalFare = 0;
        double totaddExp = 0;
        double grandTotal = 0;
        foreach (DataRow row in t1.Rows)
        {
            totalAllowance = totalAllowance + Convert.ToDouble(row["Allowance"].ToString());
            totalDistance = totalDistance + Convert.ToDouble(row["Distance"].ToString());
            totalFare = totalFare + Convert.ToDouble(row["Fare"].ToString());
            totaddExp = totaddExp + Convert.ToDouble(row["rw_amount"].ToString());
            grandTotal = grandTotal + Convert.ToDouble(row["Total"].ToString());

            if (frmTovalues.Value == "")
                frmTovalues.Value = row["frmTovalues"].ToString();

            else
                frmTovalues.Value = frmTovalues.Value + "#" + row["frmTovalues"].ToString();
        }
        t1.Rows.Add();
        t1.Rows[t1.Rows.Count - 1]["Allowance"] = totalAllowance;
        t1.Rows[t1.Rows.Count - 1]["Distance"] = totalDistance;
        t1.Rows[t1.Rows.Count - 1]["Fare"] = totalFare;
        t1.Rows[t1.Rows.Count - 1]["rw_amount"] = totaddExp;
        t1.Rows[t1.Rows.Count - 1]["Total"] = grandTotal;

       

        misExp.Visible = true;
        grdExpMain.Visible = true;
        grdExpMain.DataSource = t1;
        grdExpMain.DataBind();




        foreach (GridViewRow gridRow in grdExpMain.Rows)
        {
            Label lblCat = (Label)gridRow.FindControl("lblCat");
            Label lblWorkType = (Label)gridRow.FindControl("lblWorkType");
            //Label lblDistance = (Label)gridRow.FindControl("lblDistance");
            Label adateHidden = (Label)gridRow.FindControl("lbl_ADate");
            HtmlButton dtlBtn = ((HtmlButton)gridRow.FindControl("dtlBtn"));

            HtmlTable FrmToTable = ((HtmlTable)gridRow.FindControl("MT_table"));
            String sVal = frmTovalues.Value;
            if (FrmToTable != null && (lblCat.Text == "EX" || lblCat.Text == "OS" || lblCat.Text == "OS-EX") && sVal.Contains(adateHidden.Text) && sVal.Contains("~") && lblWorkType.Text == "Field Work")
            {
                getMTTableF(FrmToTable, sVal, adateHidden.Text);
            }
        }
            //generateOtherExpControls(Exp);
            double otherExAmnt = 0;
            DataTable customExpTable = Exp.getSavedFixedExp(monthId, yearID, sfcode); 
            otherExpGrid.DataSource = customExpTable;
            otherExpGrid.DataBind();
            foreach (DataRow r in customExpTable.Rows)
            {
                otherExAmnt = otherExAmnt + Convert.ToDouble(r["amount"].ToString());

            }
    
            DataTable dtExp = Exp.getSavedOtheExpRecord(monthId, yearID, sfcode);
            expGrid.DataSource = dtExp;
            expGrid.DataBind();
            foreach(DataRow r in dtExp.Rows)
            {
                otherExAmnt = otherExAmnt + Convert.ToDouble(r["amt"].ToString());

            }
          
           
            double tot = otherExAmnt + grandTotal;
            grandTotalName.InnerHtml = tot.ToString();
            DataTable t2 = Exp.getAdmnAdjustExp(sfcode, monthId, yearID);
            double adminExpSum = 0;
            foreach (DataRow r in t2.Rows)
            {
                if (r["typ"].ToString() == "1")
                {
                    adminExpSum = adminExpSum + Convert.ToDouble(r["amt"].ToString());
                }
                else if (r["typ"].ToString() == "0")
                {
                    adminExpSum = adminExpSum - Convert.ToDouble(r["amt"].ToString());
                }

            }

            if (t2.Rows.Count > 0)
            {
                isSavedPage = true;
                grandTotalName.InnerHtml = (tot + adminExpSum).ToString();
            }
            else
            {
                grandTotalName.InnerHtml = tot.ToString();
            }

            //if (t2.Rows.Count > 0)
            //{
            //    isSavedPage = true;
            //    grandTotalName.InnerHtml = t2.Rows[0]["grand_total"].ToString();
            //}
            foreach (GridViewRow gridRow in adminExpGrid.Rows)
            {
                Label lblTyp = (Label)gridRow.FindControl("lblTyp");
                if (lblTyp.Text == "0")
                {
                    lblTyp.Text = " - ";
                }
                else if (lblTyp.Text == "1")
                {
                    lblTyp.Text = " + ";
                }
            }
            DataTable adminExp = Exp.getSavedAdminExpRecord(monthId, yearID, sfcode);
            adminExpGrid.DataSource = adminExp;
            adminExpGrid.DataBind();
      
      
    }

    protected void grdExpMain_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (sfcode.Contains("MGR"))
            {
                grdExpMain.Columns[7].Visible = false;
            }
            else if (sfcode.Contains("MR"))
            {
                grdExpMain.Columns[8].Visible = false;
            }

        }
    }

    double Tot = 0;

    protected void otherExpGrid_RowDataBound(object sender, GridViewRowEventArgs e)
    {


        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label LblAmt = (Label)e.Row.FindControl("lblSexpAmnt");
            if (LblAmt.Text != "")
            {
                Tot += Convert.ToDouble(LblAmt.Text);
            }
        }

        if (e.Row.RowType == DataControlRowType.Footer)
        {

            Label ftlblHQ = (Label)e.Row.FindControl("FlblAmt");
            if (Tot != 0)
            {
                ftlblHQ.Text = Tot.ToString();
            }
        }
    }
    double Tot2 = 0;
    protected void ExpGrid_RowDataBound(object sender, GridViewRowEventArgs e)
    {


        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label LblAmt1 = (Label)e.Row.FindControl("lblAmount");
            if (LblAmt1.Text != "")
            {
                Tot2 += Convert.ToDouble(LblAmt1.Text);
            }
        }

        if (e.Row.RowType == DataControlRowType.Footer)
        {

            Label ftlblAmt = (Label)e.Row.FindControl("FlblAmt2");
            if (Tot2 != 0)
            {
                ftlblAmt.Text = Tot2.ToString();
            }
        }
    }

    double Tot3 = 0;
    protected void ExpGridAdmin_RowDataBound(object sender, GridViewRowEventArgs e)
    {


        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label LblAmt1 = (Label)e.Row.FindControl("lblAmt");
            if (LblAmt1.Text != "")
            {
                Tot3 += Convert.ToDouble(LblAmt1.Text);
            }
        }

        if (e.Row.RowType == DataControlRowType.Footer)
        {

            Label ftlblAmt = (Label)e.Row.FindControl("FotTot");
            if (Tot3 != 0)
            {
                ftlblAmt.Text = Tot3.ToString();
            }
        }
    }

    private HtmlTable getMTTableF(HtmlTable htmlTable, String hidValues, String date)
    {

        for (int p = htmlTable.Rows.Count - 1; p >= 0; p--)
        {
            if (htmlTable.Rows.Count > 0)
                htmlTable.Rows.RemoveAt(p);
            else
            {
                //generateOtherExpListData(otherExp1);
            }

        }

        HtmlTableRow r = new HtmlTableRow();
        HtmlTableCell cell1 = new HtmlTableCell();
        Label label = new Label();
        label.Text = "From";
        addHeaderColStyle2(cell1);
        cell1.Controls.Add(label);
        addColStyle2(cell1);

        HtmlTableCell cell2 = new HtmlTableCell();
        label = new Label();
        label.Text = "To";
        addHeaderColStyle2(cell2);
        cell2.Controls.Add(label);
        addColStyle2(cell2);


        HtmlTableCell cell3 = new HtmlTableCell();
        label = new Label();
        label.Text = "Distance";
        addHeaderColStyle2(cell3);
        cell3.Controls.Add(label);
        addColStyle2(cell3);
        cell3.NoWrap = true;

        HtmlTableCell cell4 = new HtmlTableCell();
        label = new Label();
        label.Text = "Fare";
        addHeaderColStyle2(cell4);
        cell4.Controls.Add(label);
        addColStyle2(cell4);

        r.Cells.Add(cell1);
        r.Cells.Add(cell2);
        r.Cells.Add(cell3);
        r.Cells.Add(cell4);
        // htmlTable.Rows.Add(r);

        hidValues = hidValues + '#';
        int idx = hidValues.IndexOf(date);
        //alert(date);
        //alert(sVal);
        String[] placewithdis = "From$To$0$0".Split('$');
        //alert($st);
        if (idx > -1)
        {
            idx = idx + (date).Length + 9;
            int et = hidValues.IndexOf("#", idx);
            //alert($et);
            placewithdis = hidValues.Substring(idx, et - idx).Split('$');
            //alert(placewithdis[0]);

        }
        Double fareTot = 0;
        Double distTot = 0;
        Dictionary<String, String> distances = new Dictionary<String, String>();
        distances.Add("Row1", "From$To$Distance$Fare");
        for (int i = 0; i < placewithdis.Length; i++)
        {
            String[] data = placewithdis[i].Split('~');
            //if (data.Length > 1)
            //{
            //    if (data[3] == "" || data[3] == "undefined")
            //        data[3] = "0";
            //    if ((data[4] == "") || (data[4] == "undefined"))
            //        data[4] = "0";
            //    String values = data[0] + "$" + data[1] + "$" + data[2] + " X " + data[4] + "$" + data[3];
            //    distances.Add("Row" + (i + 2), values);
            //    if (data[2] == "" || data[2] == "undefined")
            //        data[2] = "0";

            //    fareTot = fareTot + Double.Parse(data[3]);
            //    distTot = distTot + Double.Parse(data[2]);
            //}

            if (data.Length == 1)
            {

                String values = data[0] + "$" + 0 + "$" + 0 + " X " + 0 + "$" + 0;
                distances.Add("Row" + (i + 2), values);

                fareTot = fareTot + Double.Parse("0");
                distTot = distTot + Double.Parse("0");
            }
            else if (data.Length == 2)
            {

                String values = data[0] + "$" + data[1] + "$" + 0 + " X " + 0 + "$" + 0;
                distances.Add("Row" + (i + 2), values);

                fareTot = fareTot + Double.Parse("0");
                distTot = distTot + Double.Parse("0");
            }
            else if (data.Length == 3)
            {

                if (data[2] == "" || data[2] == "undefined")
                    data[2] = "0";

                String values = data[0] + "$" + data[1] + "$" + data[2] + " X " + 0 + "$" + 0;
                distances.Add("Row" + (i + 2), values);

                fareTot = fareTot + Double.Parse("0");
                distTot = distTot + Double.Parse(data[2]);
            }
            else if (data.Length == 4)
            {

                if (data[2] == "" || data[2] == "undefined")
                    data[2] = "0";
                if (data[3] == "" || data[3] == "undefined")
                    data[3] = "0";
                String values = data[0] + "$" + data[1] + "$" + data[2] + " X " + 0 + "$" + data[3];
                distances.Add("Row" + (i + 2), values);

                fareTot = fareTot + Double.Parse(data[3]);
                distTot = distTot + Double.Parse(data[2]);
            }
            else if (data.Length == 5)
            {
                if ((data[4] == "") || (data[4] == "undefined"))
                    data[4] = "0";
                if (data[2] == "" || data[2] == "undefined")
                    data[2] = "0";
                if (data[3] == "" || data[3] == "undefined")
                    data[3] = "0";
                String values = data[0] + "$" + data[1] + "$" + data[2] + " X " + data[4] + "$" + data[3];
                distances.Add("Row" + (i + 2), values);

                fareTot = fareTot + Double.Parse(data[3]);
                distTot = distTot + Double.Parse(data[2]);
            }
        }
        distances.Add("Row" + placewithdis.Length + 1, "Total" + "$$" + distTot + "$" + fareTot);

        foreach (String val in distances.Values)
        {
            String[] rowVal = val.Split('$');

            //HtmlTable htmlTable = new HtmlTable();
            r = new HtmlTableRow();
            cell1 = new HtmlTableCell();
            label = new Label();
            label.Text = rowVal[0] != null ? rowVal[0] : "";
            cell1.Controls.Add(label);
            addColStyle2(cell1);

            cell2 = new HtmlTableCell();
            label = new Label();
            label.Text = rowVal[1] != null ? rowVal[1] : "";
            cell2.Controls.Add(label);
            addColStyle2(cell2);


            cell3 = new HtmlTableCell();
            label = new Label();
            label.Text = rowVal[2] != null ? rowVal[2] : "";
            cell3.Controls.Add(label);
            addColStyle2(cell3);

            cell4 = new HtmlTableCell();
            label = new Label();
            label.Text = rowVal[3] != null ? rowVal[3] : "";
            cell4.Controls.Add(label);
            addColStyle2(cell4);

            r.Cells.Add(cell1);
            r.Cells.Add(cell2);
            r.Cells.Add(cell3);
            r.Cells.Add(cell4);
            htmlTable.Rows.Add(r);
        }
        return htmlTable;

    }

    private void addColStyle2(HtmlTableCell cell)
    {
        cell.Style.Add(HtmlTextWriterStyle.BorderColor, "#9AA3A9");
        cell.Style.Add(HtmlTextWriterStyle.BorderWidth, "1px");
        cell.Style.Add(HtmlTextWriterStyle.BorderStyle, "Solid");
        cell.Style.Add(HtmlTextWriterStyle.Padding, "10");
    }
    private void addHeaderColStyle2(HtmlTableCell cell)
    {
        cell.Style.Add(HtmlTextWriterStyle.BorderColor, "#9AA3A9");
        cell.Style.Add(HtmlTextWriterStyle.BackgroundColor, "white");
        cell.Style.Add(HtmlTextWriterStyle.BorderWidth, "1px");
        cell.Style.Add(HtmlTextWriterStyle.FontWeight, "bold");
        cell.Style.Add(HtmlTextWriterStyle.BorderStyle, "Solid");
        cell.Style.Add(HtmlTextWriterStyle.Padding, "10");

    }

}