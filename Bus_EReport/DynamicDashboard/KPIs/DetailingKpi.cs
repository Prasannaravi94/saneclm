using DBase_EReport;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.UI.WebControls;


namespace Bus_EReport.DynamicDashboard.KPIs
{
    public class DetailingKpiModel : KpiModal
    {
        private String strQry = string.Empty;
        private int StartMonth = 0;
        private int StartYear = 0;
        private int endMonth = 0;
        private int endYear = 0;
        private string startDate = "";
        private string endDate = "";

        string productIds = "";
        string brandIds = "";
        string SpecialityIds = "";
        string categoryIds = "";
        string groupIds = "";
        string classIds = "";

        public WidgetDataOutputModal getData(string sfcode)
        {
            if (WidgetDataInput.Filters.ContainsKey("monthStart"))
            {
                string[] monthStart = WidgetDataInput.Filters["monthStart"].Split('-');
                StartMonth = Convert.ToInt32(monthStart[0]);
                StartYear = Convert.ToInt32(monthStart[1]);

                string[] monthEnd = WidgetDataInput.Filters["monthEnd"].Split('-');
                endMonth = Convert.ToInt32(monthEnd[0]);
                endYear = Convert.ToInt32(monthEnd[1]);


                startDate = StartYear + "-" + StartMonth + "-01";
                endDate = endYear + "-" + endMonth + "-" + DateTime.DaysInMonth(endYear, endMonth);
            }


            if (WidgetDataInput.WidgetFiters.ContainsKey("product"))
            {
                productIds = WidgetDataInput.WidgetFiters["product"].ToString();
            }
            if (WidgetDataInput.WidgetFiters.ContainsKey("brands"))
            {
                brandIds = WidgetDataInput.WidgetFiters["brands"].ToString();
            }
            if (WidgetDataInput.WidgetFiters.ContainsKey("category"))
            {
                categoryIds = WidgetDataInput.WidgetFiters["category"].ToString();
            }
            if (WidgetDataInput.WidgetFiters.ContainsKey("groups"))
            {
                groupIds = WidgetDataInput.WidgetFiters["groups"].ToString();
            }
            if (WidgetDataInput.WidgetFiters.ContainsKey("speciality"))
            {
                SpecialityIds = WidgetDataInput.WidgetFiters["speciality"].ToString();
            }
            if (WidgetDataInput.WidgetFiters.ContainsKey("class"))
            {
                classIds = WidgetDataInput.WidgetFiters["class"].ToString();
            }


            DataSet result = null;
            if (WidgetDataInput.MeasureBy == "brand_detailed")
            {
                MeasureByTitle = "Value";
                SeriresTitles.Add("Brands");
                result = getDigitalDetailing(sfcode);
            }
            else if (WidgetDataInput.MeasureBy == "speciality_detailed")
            {
                MeasureByTitle = "Value";
                SeriresTitles.Add("Specialities");
                result = getDigitalDetailing(sfcode);
            }
            else if (WidgetDataInput.MeasureBy == "therapeutics_detailed")
            {
                MeasureByTitle = "Value";
                SeriresTitles.Add("Therapeutics");
                result = getDigitalDetailing(sfcode);
            }
            else if (WidgetDataInput.MeasureBy == "product_detailed")
            {
                MeasureByTitle = "Value";
                SeriresTitles.Add("Therapeutics");
                result = getDigitalDetailing(sfcode);
            }
            else if (WidgetDataInput.MeasureBy == "ratings")
            {
                MeasureByTitle = "Value";
                SeriresTitles.Add("Ratings");
                result = getstarratings(sfcode);
            }
            else if (WidgetDataInput.MeasureBy == "brand_matrix")
            {
                MeasureByTitle = "Value";
                SeriresTitles.Add("Brand_matrix");
                result = getbrandmatrix(sfcode);
            }
            else if (WidgetDataInput.MeasureBy == "at_a_glance")
            {
                MeasureByTitle = "Detailed Doctors";
                SeriresTitles.Add("At_a_glance");
                result = getataglance(sfcode);
            }
            else if (WidgetDataInput.MeasureBy == "slide_wise")
            {
                MeasureByTitle = "Value";
                SeriresTitles.Add("Slide wise");
                result = getataglance(sfcode);
            }




            WidgetDataOutputModal Output = new WidgetDataOutputModal();


            if (WidgetDataInput.MeasureBy == "brand_detailed" || WidgetDataInput.MeasureBy == "speciality_detailed" || WidgetDataInput.MeasureBy == "therapeutics_detailed" || WidgetDataInput.MeasureBy == "product_detailed")
            {
                Output.LabelIds = new List<string>();
                Output.Labels = new List<string>();
                Output.SeriesIds = new List<string> { "No.of Doctors Visited", "Slides Shown", "Time Spent" };
                Output.Series = new List<WidgetSeriesModal> {
                    //new WidgetSeriesModal{
                    //    name="Covered Doctors",
                    //    data =new List<int>()
                    //},
                    new WidgetSeriesModal{
                        name="No.of Doctors Visited",
                        data =new List<int>()
                    },
                    new WidgetSeriesModal{
                        name="Slides Shown (Nos)",
                        data =new List<int>()
                    },
                    new WidgetSeriesModal{
                        name="Time Spent (Mins)",
                        data =new List<int>()
                    },

                };
                foreach (DataRow Row in result.Tables[0].Rows)
                {
                    Output.LabelIds.Add(Row["LabelId"].ToString());
                    Output.Labels.Add(Row["Label"].ToString());

                    if (Row["VisitedDoctors"] != DBNull.Value)
                    {
                        Output.Series[0].data.Add(Convert.ToInt32(Row["VisitedDoctors"]));
                    }
                    else
                    {
                        Output.Series[0].data.Add(0);
                    }
                    if (Row["slide_shown"] != DBNull.Value)
                    {
                        Output.Series[1].data.Add(Convert.ToInt32(Row["slide_shown"]));
                    }
                    else
                    {
                        Output.Series[1].data.Add(0);
                    }
                    if (Row["TimeSpent"] != DBNull.Value)
                    {
                        Output.Series[2].data.Add(Convert.ToInt32(Row["TimeSpent"]));
                    }
                    else
                    {
                        Output.Series[2].data.Add(0);
                    }


                }
            }
            else if (WidgetDataInput.MeasureBy == "ratings")
            {
                Output.LabelIds = new List<string>();
                Output.Labels = new List<string>();
                Output.SeriesIds = new List<string> { "5 Star", "4 Star", "3 Star", "2 Star", "1 Star" };
                Output.Series = new List<WidgetSeriesModal> {
                    new WidgetSeriesModal{
                        name="5 Star",
                        data =new List<int>()
                    },
                    new WidgetSeriesModal{
                        name="4 Star",
                        data =new List<int>()
                    },
                    new WidgetSeriesModal{
                        name="3 Star",
                        data =new List<int>()
                    },
                    new WidgetSeriesModal{
                        name="2 Star",
                        data =new List<int>()
                    },
                    new WidgetSeriesModal{
                        name="1 Star",
                        data =new List<int>()
                    },

                };
                foreach (DataRow Row in result.Tables[0].Rows)
                {
                    Output.LabelIds.Add(Row["LabelId"].ToString());
                    Output.Labels.Add(Row["Label"].ToString());

                    if (Row["5_star"] != DBNull.Value)
                    {
                        Output.Series[0].data.Add(Convert.ToInt32(Row["5_star"]));
                    }
                    else
                    {
                        Output.Series[0].data.Add(0);
                    }
                    if (Row["4_star"] != DBNull.Value)
                    {
                        Output.Series[1].data.Add(Convert.ToInt32(Row["4_star"]));
                    }
                    else
                    {
                        Output.Series[1].data.Add(0);
                    }
                    if (Row["3_star"] != DBNull.Value)
                    {
                        Output.Series[2].data.Add(Convert.ToInt32(Row["3_star"]));
                    }
                    else
                    {
                        Output.Series[2].data.Add(0);
                    }
                    if (Row["2_star"] != DBNull.Value)
                    {
                        Output.Series[3].data.Add(Convert.ToInt32(Row["2_star"]));
                    }
                    else
                    {
                        Output.Series[3].data.Add(0);
                    }
                    if (Row["1_star"] != DBNull.Value)
                    {
                        Output.Series[4].data.Add(Convert.ToInt32(Row["1_star"]));
                    }
                    else
                    {
                        Output.Series[4].data.Add(0);
                    }


                }
            }
            else if (WidgetDataInput.MeasureBy == "brand_matrix")
            {
                Output.LabelIds = new List<string>();
                Output.Labels = new List<string>();
                Output.SeriesIds = new List<string> { "Mapped Doctors", "Visited Doctors", "Slide Shown", "Time Spend" };
                Output.Series = new List<WidgetSeriesModal> {
                    new WidgetSeriesModal{
                        name="Mapped Doctors",
                        data =new List<int>()
                    },
                    new WidgetSeriesModal{
                        name="Visited Doctors",
                        data =new List<int>()
                    },
                    new WidgetSeriesModal{
                        name="Slide Shown",
                        data =new List<int>()
                    },
                    new WidgetSeriesModal{
                        name="Time Spend",
                        data =new List<int>()
                    },

                };
                foreach (DataRow Row in result.Tables[0].Rows)
                {
                    Output.LabelIds.Add(Row["LabelId"].ToString());
                    Output.Labels.Add(Row["Label"].ToString());

                    if (Row["mapped_doc"] != DBNull.Value)
                    {
                        Output.Series[0].data.Add(Convert.ToInt32(Row["mapped_doc"]));
                    }
                    else
                    {
                        Output.Series[0].data.Add(0);
                    }
                    if (Row["visited_Doc"] != DBNull.Value)
                    {
                        Output.Series[1].data.Add(Convert.ToInt32(Row["visited_Doc"]));
                    }
                    else
                    {
                        Output.Series[1].data.Add(0);
                    }
                    if (Row["slideshown"] != DBNull.Value)
                    {
                        Output.Series[2].data.Add(Convert.ToInt32(Row["slideshown"]));
                    }
                    else
                    {
                        Output.Series[2].data.Add(0);
                    }
                    if (Row["Time_spent"] != DBNull.Value)
                    {
                        Output.Series[3].data.Add(Convert.ToInt32(Row["Time_spent"]));
                    }
                    else
                    {
                        Output.Series[3].data.Add(0);
                    }



                }
            }
            else if (WidgetDataInput.MeasureBy == "at_a_glance")
            {
                Output.LabelIds = new List<string>();
                Output.Labels = new List<string>();
                Output.SeriesIds = new List<string> { "Detailed Doctors", "Time Spend" };
                Output.Series = new List<WidgetSeriesModal> {
                    new WidgetSeriesModal{
                        name="Detailed Doctors",
                        data =new List<int>()
                    },
                    new WidgetSeriesModal{
                        name="Time Spend",
                        data =new List<int>()
                    },

                };
                foreach (DataRow Row in result.Tables[0].Rows)
                {
                    Output.LabelIds.Add(Row["LabelId"].ToString());
                    Output.Labels.Add(Row["Label"].ToString());

                    if (Row["VisitedDoctors"] != DBNull.Value)
                    {
                        Output.Series[0].data.Add(Convert.ToInt32(Row["VisitedDoctors"]));
                    }
                    else
                    {
                        Output.Series[0].data.Add(0);
                    }
                    if (Row["TimeSpent"] != DBNull.Value)
                    {
                        Output.Series[1].data.Add(Convert.ToInt32(Row["TimeSpent"]));
                    }
                    else
                    {
                        Output.Series[1].data.Add(0);
                    }



                }
            }
            else if (WidgetDataInput.MeasureBy == "slide_wise")
            {
                Output.LabelIds = new List<string>();
                Output.Labels = new List<string>();
                Output.SeriesIds = new List<string> { "No of Visit Doctors", "Time Spend" };
                Output.Series = new List<WidgetSeriesModal> {
                    new WidgetSeriesModal{
                        name="No of Visit Doctors",
                        data =new List<int>()
                    },
                    new WidgetSeriesModal{
                        name="Time Spend",
                        data =new List<int>()
                    },

                };
                foreach (DataRow Row in result.Tables[0].Rows)
                {
                    Output.LabelIds.Add(Row["LabelId"].ToString());
                    Output.Labels.Add(Row["Label"].ToString());

                    if (Row["VisitedDoctors"] != DBNull.Value)
                    {
                        Output.Series[0].data.Add(Convert.ToInt32(Row["VisitedDoctors"]));
                    }
                    else
                    {
                        Output.Series[0].data.Add(0);
                    }
                    if (Row["TimeSpent"] != DBNull.Value)
                    {
                        Output.Series[1].data.Add(Convert.ToInt32(Row["TimeSpent"]));
                    }
                    else
                    {
                        Output.Series[1].data.Add(0);
                    }



                }
            }
            Output.MeasureByTitle = MeasureByTitle;
            Output.ViewByTitle = ViewByTitle;

            return Output;
        }
        public DataSet getataglance(string sfcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet result = null;
            strQry = "; with cte as (select Sf_Code, sf_emp_id, sf_joining_date, sf_name + ' - ' + sf_Designation_Short_Name + ' - ' + sf_hq + ' - ' + UsrDfd_UserName as sf_name, " +
                             "sf_Designation_Short_Name,Sf_HQ,sf_TP_Active_Dt, UsrDfd_UserName,(select b.Desig_Color from Mas_SF_Designation b where a.Designation_Code = b.Designation_Code) as desig_color, " +
                             "TP_Reporting_SF,a.Last_DCR_Date,lvl = 0, Sortid = cast(Sf_Code as varchar(max)) from Mas_Salesforce a " +
                             "where Sf_Code = '" + sfcode + "'   and sf_status!= 2 and(Division_Code like  '" + DivisionCode + "'+ ',' + '%' or Division_Code like '%' + ',' + '" + DivisionCode + "' + ',' + '%') and sf_tp_active_flag = 0 " +
                             " union all " +
                             "select a.Sf_Code,a.sf_emp_id,a.sf_joining_date,  a.sf_name + ' - ' + a.sf_Designation_Short_Name + ' - ' + a.sf_hq + ' - ' + a.UsrDfd_UserName as sf_name,a.sf_Designation_Short_Name, " +
                             "a.Sf_HQ,a.sf_TP_Active_Dt,a.UsrDfd_UserName, (select b.Desig_Color from Mas_SF_Designation b where a.Designation_Code = b.Designation_Code) as desig_color, " +
                             "a.TP_Reporting_SF,a.Last_DCR_Date, lvl = lvl + 1, Sortid = Sortid + cast(a.sf_code as varchar(max)) from Mas_Salesforce a " +
                             "join cte b  on a.TP_Reporting_SF = b.Sf_Code and a.sf_status != 2 and(a.Division_Code like  '" + DivisionCode + "' + ',' + '%' or a.Division_Code like '%' + ',' + '" + DivisionCode + "' + ',' + '%') and a.sf_tp_active_flag = 0) ";

            switch (WidgetDataInput.ViewBy)
            {
                case "product_wise":
                    ViewByTitle = "Products";
                    if (productIds != "")
                    {
                        productIds = string.Join(",", productIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += "SELECT   pd.Product_Code_SlNo LabelId,pd.Product_Detail_Name Label,COUNT(DISTINCT dgh.MSL_code) AS VisitedDoctors, " +
                            " CAST(ROUND(SUM(DATEDIFF(SECOND, dgh.StartTime, dgh.EndTime)) / 60.0, 1) AS DECIMAL(10, 1)) AS TimeSpent " +
                            "from cte inner join DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code and dcr.Division_Code = '" + DivisionCode + "' and dcr.Activity_Date >=  '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "inner join Mas_Product_Detail pd on pd.Division_Code = dcr.Division_Code  inner join tbDigitalDetailing_Head dgh on dgh.Activity_Report_code = dcr.Trans_SlNo  and pd.Product_Brd_Code = dgh.Product_Code " +
                            "inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No = dgh.DDSl_No inner join  Product_Image_List il on il.Img_Name = sd.SlideName and charindex(',' + cast(pd.Product_Code_SlNo as varchar) + ',',',' + il.Product_Detail_Code + ',')> 0 " +
                            "inner join mas_listeddr dr on dr.ListedDrCode = dgh.MSL_code and dr.division_code = '" + DivisionCode + "' where pd.Product_Code_SlNo in (" + productIds + ") " +
                            "group by pd.Product_Code_SlNo ,pd.Product_Detail_Name";
                    }
                    else
                    {
                        strQry += "SELECT   '0' LabelId,'All' Label,COUNT(DISTINCT dgh.MSL_code) AS VisitedDoctors, " +
                            " CAST(ROUND(SUM(DATEDIFF(SECOND, dgh.StartTime, dgh.EndTime)) / 60.0, 1) AS DECIMAL(10, 1)) AS TimeSpent " +
                            "from cte inner join DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code and dcr.Division_Code = '" + DivisionCode + "' and dcr.Activity_Date >=  '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "inner join Mas_Product_Detail pd on pd.Division_Code = dcr.Division_Code  inner join tbDigitalDetailing_Head dgh on dgh.Activity_Report_code = dcr.Trans_SlNo  and pd.Product_Brd_Code = dgh.Product_Code " +
                            "inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No = dgh.DDSl_No inner join  Product_Image_List il on il.Img_Name = sd.SlideName and charindex(',' + cast(pd.Product_Code_SlNo as varchar) + ',',',' + il.Product_Detail_Code + ',')> 0 " +
                            "inner join mas_listeddr dr on dr.ListedDrCode = dgh.MSL_code and dr.division_code = '" + DivisionCode + "'";
                    }
                    break;
                case "brandwise":
                    ViewByTitle = "Brands";
                    if (brandIds != "")
                    {
                        brandIds = string.Join(",", brandIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += "SELECT   dgh.Product_Code LabelId,dgh.Product_Name Label,COUNT(DISTINCT dgh.MSL_code) AS VisitedDoctors, CAST(ROUND(SUM(DATEDIFF(SECOND, dgh.StartTime, dgh.EndTime)) / 60.0, 1) AS DECIMAL(10, 1)) AS TimeSpent " +
                            "from cte inner join DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code and dcr.Division_Code = '" + DivisionCode + "' and dcr.Activity_Date >=  '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "inner join tbDigitalDetailing_Head dgh on dgh.Activity_Report_code = dcr.Trans_SlNo " +
                            "inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No = dgh.DDSl_No  " +
                            "inner join mas_listeddr dr on dr.ListedDrCode = dgh.MSL_code and dr.division_code = '" + DivisionCode + "' " +
                            "where dgh.Product_Code in (" + brandIds + ") group by dgh.Product_Code ,dgh.Product_Name";
                    }
                    else
                    {
                        strQry += "SELECT  '0' LabelId,'All' Label,COUNT(DISTINCT dgh.MSL_code) AS VisitedDoctors, CAST(ROUND(SUM(DATEDIFF(SECOND, dgh.StartTime, dgh.EndTime)) / 60.0, 1) AS DECIMAL(10, 1)) AS TimeSpent " +
                            "from cte inner join DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code and dcr.Division_Code = '" + DivisionCode + "' and dcr.Activity_Date >= '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "left outer join tbDigitalDetailing_Head  dgh on dgh.Activity_Report_code = dcr.Trans_SlNo " +
                            "inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No = dgh.DDSl_No " +
                            "inner join mas_listeddr dr on dr.ListedDrCode = dgh.MSL_code and dr.division_code =  '" + DivisionCode + "'";
                    }
                    break;
                case "specialitywise":
                    ViewByTitle = "Specialities";
                    if (SpecialityIds != "")
                    {
                        SpecialityIds = string.Join(",", SpecialityIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += "SELECT   sp.Doc_Special_Code LabelId,sp.Doc_Special_Name Label,COUNT(DISTINCT dgh.MSL_code) AS VisitedDoctors, CAST(ROUND(SUM(DATEDIFF(SECOND, dgh.StartTime, dgh.EndTime)) / 60.0, 1) AS DECIMAL(10, 1)) AS TimeSpent " +
                            "from cte inner join DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code and dcr.Division_Code = '" + DivisionCode + "' and dcr.Activity_Date >=  '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "inner join tbDigitalDetailing_Head dgh on dgh.Activity_Report_code = dcr.Trans_SlNo " +
                            "inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No = dgh.DDSl_No  " +
                            "inner join mas_listeddr dr on dr.ListedDrCode = dgh.MSL_code and dr.division_code = '" + DivisionCode + "' inner join Mas_Doctor_Speciality sp on sp.Doc_Special_Code=dr.Doc_Special_Code " +
                            "where sp.Doc_Special_Code in (" + SpecialityIds + ") group by sp.Doc_Special_Code ,sp.Doc_Special_Name";
                    }
                    else
                    {
                        strQry += "SELECT  '0' LabelId,'All' Label,COUNT(DISTINCT dgh.MSL_code) AS VisitedDoctors, CAST(ROUND(SUM(DATEDIFF(SECOND, dgh.StartTime, dgh.EndTime)) / 60.0, 1) AS DECIMAL(10, 1)) AS TimeSpent " +
                            "from cte inner join DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code and dcr.Division_Code = '" + DivisionCode + "' and dcr.Activity_Date >= '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "left outer join tbDigitalDetailing_Head  dgh on dgh.Activity_Report_code = dcr.Trans_SlNo " +
                            "inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No = dgh.DDSl_No " +
                            "inner join mas_listeddr dr on dr.ListedDrCode = dgh.MSL_code and dr.division_code =  '" + DivisionCode + "' inner join Mas_Doctor_Speciality sp on sp.Doc_Special_Code=dr.Doc_Special_Code";
                    }
                    break;
                case "categorywise":
                    ViewByTitle = "Categories";
                    if (categoryIds != "")
                    {
                        categoryIds = string.Join(",", categoryIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += "SELECT   sp.Doc_Cat_Code LabelId,sp.Doc_Cat_Name Label,COUNT(DISTINCT dgh.MSL_code) AS VisitedDoctors, CAST(ROUND(SUM(DATEDIFF(SECOND, dgh.StartTime, dgh.EndTime)) / 60.0, 1) AS DECIMAL(10, 1)) AS TimeSpent " +
                            "from cte inner join DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code and dcr.Division_Code = '" + DivisionCode + "' and dcr.Activity_Date >=  '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "inner join tbDigitalDetailing_Head dgh on dgh.Activity_Report_code = dcr.Trans_SlNo " +
                            "inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No = dgh.DDSl_No  " +
                            "inner join mas_listeddr dr on dr.ListedDrCode = dgh.MSL_code and dr.division_code = '" + DivisionCode + "' inner join Mas_Doctor_Category sp on sp.Doc_Cat_Code=dr.Doc_Cat_Code " +
                            "where sp.Doc_Cat_Code in (" + categoryIds + ") group by sp.Doc_Cat_Code ,sp.Doc_Cat_Name";
                    }
                    else
                    {
                        strQry += "SELECT  '0' LabelId,'All' Label,COUNT(DISTINCT dgh.MSL_code) AS VisitedDoctors, CAST(ROUND(SUM(DATEDIFF(SECOND, dgh.StartTime, dgh.EndTime)) / 60.0, 1) AS DECIMAL(10, 1)) AS TimeSpent " +
                            "from cte inner join DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code and dcr.Division_Code = '" + DivisionCode + "' and dcr.Activity_Date >= '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "left outer join tbDigitalDetailing_Head  dgh on dgh.Activity_Report_code = dcr.Trans_SlNo " +
                            "inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No = dgh.DDSl_No " +
                            "inner join mas_listeddr dr on dr.ListedDrCode = dgh.MSL_code and dr.division_code =  '" + DivisionCode + "' inner join Mas_Doctor_Category sp on sp.Doc_Cat_Code=dr.Doc_Cat_Code";
                    }
                    break;
                case "classwise":
                    ViewByTitle = "Classes";
                    if (classIds != "")
                    {
                        classIds = string.Join(",", classIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += "SELECT   sp.Doc_ClsCode LabelId,sp.Doc_ClsName Label,COUNT(DISTINCT dgh.MSL_code) AS VisitedDoctors, CAST(ROUND(SUM(DATEDIFF(SECOND, dgh.StartTime, dgh.EndTime)) / 60.0, 1) AS DECIMAL(10, 1)) AS TimeSpent " +
                            "from cte inner join DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code and dcr.Division_Code = '" + DivisionCode + "' and dcr.Activity_Date >=  '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "inner join tbDigitalDetailing_Head dgh on dgh.Activity_Report_code = dcr.Trans_SlNo " +
                            "inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No = dgh.DDSl_No  " +
                            "inner join mas_listeddr dr on dr.ListedDrCode = dgh.MSL_code and dr.division_code = '" + DivisionCode + "' inner join Mas_Doc_Class sp on sp.Doc_ClsCode=dr.Doc_ClsCode " +
                            "where sp.Doc_ClsCode in (" + classIds + ") group by sp.Doc_ClsCode ,sp.Doc_ClsName";
                    }
                    else
                    {
                        strQry += "SELECT  '0' LabelId,'All' Label,COUNT(DISTINCT dgh.MSL_code) AS VisitedDoctors, CAST(ROUND(SUM(DATEDIFF(SECOND, dgh.StartTime, dgh.EndTime)) / 60.0, 1) AS DECIMAL(10, 1)) AS TimeSpent " +
                            "from cte inner join DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code and dcr.Division_Code = '" + DivisionCode + "' and dcr.Activity_Date >= '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "left outer join tbDigitalDetailing_Head  dgh on dgh.Activity_Report_code = dcr.Trans_SlNo " +
                            "inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No = dgh.DDSl_No " +
                            "inner join mas_listeddr dr on dr.ListedDrCode = dgh.MSL_code and dr.division_code =  '" + DivisionCode + "' inner join Mas_Doc_Class sp on sp.Doc_ClsCode=dr.Doc_ClsCode ";
                    }
                    break;

                case "brand_slide":
                    ViewByTitle = "Slide Names";
                    if (brandIds != "")
                    {
                        brandIds = string.Join(",", brandIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += "SELECT   il.SI_NO LabelId,il.Img_Name Label,COUNT(DISTINCT dgh.MSL_code) AS VisitedDoctors, CAST(ROUND(SUM(DATEDIFF(SECOND, sd.StartTime, sd.EndTime)) / 60.0, 1) AS DECIMAL(10, 1)) AS TimeSpent " +
                            "from cte inner join DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code and dcr.Division_Code = '" + DivisionCode + "' and dcr.Activity_Date >= '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "inner join tbDigitalDetailing_Head dgh on dgh.Activity_Report_code = dcr.Trans_SlNo inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No = dgh.DDSl_No  " +
                            "inner join Product_Image_List il on il.Img_Name = sd.SlideName and dgh.Product_Code = il.Product_Brand_Code inner join mas_listeddr dr on dr.ListedDrCode = dgh.MSL_code and dr.division_code = '" + DivisionCode + "' " +
                            "where dgh.[Product_Code] in(" + brandIds + ")  group by  il.SI_NO,il.Img_Name";
                    }
                    else
                    {
                        strQry += "SELECT  '0' LabelId,'All' Label,COUNT(DISTINCT dgh.MSL_code) AS VisitedDoctors, CAST(ROUND(SUM(DATEDIFF(SECOND, sd.StartTime, sd.EndTime)) / 60.0, 1) AS DECIMAL(10, 1)) AS TimeSpent " +
                            "from cte inner join DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code and dcr.Division_Code = '" + DivisionCode + "' and dcr.Activity_Date >= '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "inner join tbDigitalDetailing_Head dgh on dgh.Activity_Report_code = dcr.Trans_SlNo inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No = dgh.DDSl_No  " +
                            "inner join Product_Image_List il on il.Img_Name = sd.SlideName and dgh.Product_Code = il.Product_Brand_Code inner join mas_listeddr dr on dr.ListedDrCode = dgh.MSL_code and dr.division_code = '" + DivisionCode + "'";
                    }
                    break;
                case "speciality_slide":
                    ViewByTitle = "Slide Names";
                    if (SpecialityIds != "")
                    {
                        SpecialityIds = string.Join(",", SpecialityIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += "SELECT   il.SI_NO LabelId,il.Img_Name Label,COUNT(DISTINCT dgh.MSL_code) AS VisitedDoctors, CAST(ROUND(SUM(DATEDIFF(SECOND, sd.StartTime, sd.EndTime)) / 60.0, 1) AS DECIMAL(10, 1)) AS TimeSpent " +
                            "from cte inner join DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code and dcr.Division_Code = '" + DivisionCode + "' and dcr.Activity_Date >= '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "inner join tbDigitalDetailing_Head dgh on dgh.Activity_Report_code = dcr.Trans_SlNo inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No = dgh.DDSl_No  " +
                            "inner join Product_Image_List il on il.Img_Name = sd.SlideName and dgh.Product_Code = il.Product_Brand_Code " +
                            "inner join mas_listeddr dr on dr.ListedDrCode = dgh.MSL_code and dr.division_code = '" + DivisionCode + "' inner join Mas_Doctor_Speciality sp on sp.Doc_Special_Code = dr.Doc_Special_Code  " +
                            "where dgh.[Product_Code] in(" + brandIds + ") and  sp.Doc_Special_Code in (" + SpecialityIds + ")  group by  il.SI_NO,il.Img_Name";
                    }
                    else
                    {
                        strQry += "SELECT  '0' LabelId,'All' Label,COUNT(DISTINCT dgh.MSL_code) AS VisitedDoctors, CAST(ROUND(SUM(DATEDIFF(SECOND, sd.StartTime, sd.EndTime)) / 60.0, 1) AS DECIMAL(10, 1)) AS TimeSpent " +
                            "from cte inner join DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code and dcr.Division_Code = '" + DivisionCode + "' and dcr.Activity_Date >= '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "inner join tbDigitalDetailing_Head dgh on dgh.Activity_Report_code = dcr.Trans_SlNo inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No = dgh.DDSl_No  " +
                            "inner join Product_Image_List il on il.Img_Name = sd.SlideName and dgh.Product_Code = il.Product_Brand_Code " +
                            "inner join mas_listeddr dr on dr.ListedDrCode = dgh.MSL_code and dr.division_code = '" + DivisionCode + "' " +
                            "inner join Mas_Doctor_Speciality sp on sp.Doc_Special_Code = dr.Doc_Special_Code where dgh.[Product_Code] in(" + brandIds + ") ";
                    }
                    break;


                default:
                    break;


            }
            try
            {
                result = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }
        public DataSet getbrandmatrix(string sfcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet result = null;
            strQry = "; with cte as (select Sf_Code, sf_emp_id, sf_joining_date, sf_name + ' - ' + sf_Designation_Short_Name + ' - ' + sf_hq + ' - ' + UsrDfd_UserName as sf_name, " +
                             "sf_Designation_Short_Name,Sf_HQ,sf_TP_Active_Dt, UsrDfd_UserName,(select b.Desig_Color from Mas_SF_Designation b where a.Designation_Code = b.Designation_Code) as desig_color, " +
                             "TP_Reporting_SF,a.Last_DCR_Date,lvl = 0, Sortid = cast(Sf_Code as varchar(max)) from Mas_Salesforce a " +
                             "where Sf_Code = '" + sfcode + "'   and sf_status!= 2 and(Division_Code like  '" + DivisionCode + "'+ ',' + '%' or Division_Code like '%' + ',' + '" + DivisionCode + "' + ',' + '%') and sf_tp_active_flag = 0 " +
                             " union all " +
                             "select a.Sf_Code,a.sf_emp_id,a.sf_joining_date,  a.sf_name + ' - ' + a.sf_Designation_Short_Name + ' - ' + a.sf_hq + ' - ' + a.UsrDfd_UserName as sf_name,a.sf_Designation_Short_Name, " +
                             "a.Sf_HQ,a.sf_TP_Active_Dt,a.UsrDfd_UserName, (select b.Desig_Color from Mas_SF_Designation b where a.Designation_Code = b.Designation_Code) as desig_color, " +
                             "a.TP_Reporting_SF,a.Last_DCR_Date, lvl = lvl + 1, Sortid = Sortid + cast(a.sf_code as varchar(max)) from Mas_Salesforce a " +
                             "join cte b  on a.TP_Reporting_SF = b.Sf_Code and a.sf_status != 2 and(a.Division_Code like  '" + DivisionCode + "' + ',' + '%' or a.Division_Code like '%' + ',' + '" + DivisionCode + "' + ',' + '%') and a.sf_tp_active_flag = 0) ";


            switch (WidgetDataInput.ViewBy)
            {
                case "product_wise":
                    ViewByTitle = "Products";
                    if (productIds != "")
                    {
                        productIds = string.Join(",", productIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += " SELECT Product_Code_SlNo, Product_Detail_Name, listeddr_code, MSL_code, sd.file_name SlideName,sd.StartTime,sd.EndTime INTO #fin " +
                            "FROM cte INNER JOIN DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code AND dcr.Division_Code = '" + DivisionCode + "' AND dcr.Activity_Date >=  '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "INNER JOIN Mas_Product_Detail pd ON pd.Division_Code = dcr.Division_Code INNER JOIN Map_LstDrs_Product mp ON mp.Sf_Code = cte.Sf_Code AND mp.Product_Code = pd.Product_Code_SlNo " +
                            "LEFT OUTER JOIN tbDigitalDetailing_Head dgh ON dgh.Activity_Report_code = dcr.Trans_SlNo AND pd.Product_Brd_Code = dgh.Product_Code inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No=dgh.DDSl_No " +
                            "INNER JOIN mas_listeddr dr ON dr.ListedDrCode = dgh.MSL_code AND dr.division_code = '" + DivisionCode + "' WHERE pd.Product_Code_SlNo IN (" + productIds + ") " +
                            " " +
                            "SELECT Product_Code_SlNo AS LabelId, Product_Detail_Name AS Label, COUNT(DISTINCT listeddr_code) AS mapped_doc, (SELECT COUNT(DISTINCT MSL_code) FROM #fin a WHERE CAST(a.Listeddr_Code AS VARCHAR) = a.MSL_code and a.Product_Code_SlNo=v.Product_Code_SlNo) AS visited_Doc, " +
                            "(SELECT COUNT( SlideName) FROM #fin a WHERE CAST(a.Listeddr_Code AS VARCHAR) = a.MSL_code and a.Product_Code_SlNo=v.Product_Code_SlNo) AS slideshown, (Select isnull(CAST(ROUND(SUM(DATEDIFF(SECOND, StartTime, EndTime)) / 60.0, 1) AS DECIMAL(10, 1)),0) " +
                            " FROM #fin a WHERE CAST(a.Listeddr_Code AS VARCHAR) = a.MSL_code and a.Product_Code_SlNo=v.Product_Code_SlNo) AS Time_spent FROM #fin v GROUP BY Product_Code_SlNo, Product_Detail_Name; drop table #fin";
                    }
                    else
                    {
                        strQry += "SELECT Product_Code_SlNo,Product_Detail_Name,listeddr_code,MSL_code,sd.file_name SlideName,sd.StartTime,sd.EndTime  " +
                            "INTO #fin FROM cte INNER JOIN DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code AND dcr.Division_Code = '" + DivisionCode + "' AND dcr.Activity_Date >=  '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "INNER JOIN Mas_Product_Detail pd ON pd.Division_Code = dcr.Division_Code INNER JOIN Map_LstDrs_Product mp ON mp.Sf_Code = cte.Sf_Code AND mp.Product_Code = pd.Product_Code_SlNo  " +
                            "LEFT JOIN tbDigitalDetailing_Head dgh ON dgh.Activity_Report_code = dcr.Trans_SlNo AND pd.Product_Brd_Code = dgh.Product_Code INNER JOIN tbDgDetailing_SlideDetails sd ON sd.DDSl_No = dgh.DDSl_No " +
                            "INNER JOIN mas_listeddr dr ON dr.ListedDrCode = dgh.MSL_code AND dr.division_code = '" + DivisionCode + "'   " +
                            " " +
                            "SELECT '0' AS LabelId,'All' AS Label,SUM(mapped) AS mapped_doc,SUM(VisitedDoctors) AS visited_doc,SUM(SLIDE) AS slideshown,SUM(TimeSpent) AS Time_spent " +
                            "FROM (SELECT '0' AS LabelId, 'All' AS Label,COUNT(DISTINCT listeddr_code) AS mapped,(SELECT COUNT(DISTINCT MSL_code)FROM #fin a  " +
                            "WHERE CAST(a.Listeddr_Code AS VARCHAR) = a.MSL_code AND a.Product_Code_SlNo = v.Product_Code_SlNo) AS VisitedDoctors, " +
                            "(SELECT COUNT(SlideName) FROM #fin a WHERE CAST(a.Listeddr_Code AS VARCHAR) = a.MSL_code AND a.Product_Code_SlNo = v.Product_Code_SlNo) AS SLIDE, " +
                            "(SELECT ISNULL(CAST(ROUND(SUM(DATEDIFF(SECOND, StartTime, EndTime)) / 60.0, 1) AS DECIMAL(10, 1)), 0)  " +
                            "FROM #fin a WHERE CAST(a.Listeddr_Code AS VARCHAR) = a.MSL_code AND a.Product_Code_SlNo = v.Product_Code_SlNo) AS TimeSpent " +
                            "FROM #fin v GROUP BY Product_Code_SlNo, Product_Detail_Name) AS aggregated_data; DROP TABLE #fin";
                    }
                    break;
                case "product_speciality":
                    ViewByTitle = "Products wise Speciality";
                    if (SpecialityIds != "")
                    {
                        SpecialityIds = string.Join(",", SpecialityIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += " SELECT sp.Doc_Special_Code, sp.Doc_Special_Name, listeddr_code, MSL_code, sd.file_name SlideName,sd.StartTime,sd.EndTime INTO #fin " +
                            "FROM cte INNER JOIN DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code AND dcr.Division_Code = '" + DivisionCode + "' AND dcr.Activity_Date >=  '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "INNER JOIN Mas_Product_Detail pd ON pd.Division_Code = dcr.Division_Code INNER JOIN Map_LstDrs_Product mp ON mp.Sf_Code = cte.Sf_Code AND mp.Product_Code = pd.Product_Code_SlNo " +
                            "LEFT OUTER JOIN tbDigitalDetailing_Head dgh ON dgh.Activity_Report_code = dcr.Trans_SlNo AND pd.Product_Brd_Code = dgh.Product_Code inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No=dgh.DDSl_No " +
                            "INNER JOIN mas_listeddr dr ON dr.ListedDrCode = dgh.MSL_code AND dr.division_code = '" + DivisionCode + "' inner join Mas_Doctor_Speciality sp on sp.Doc_Special_Code=dr.Doc_Special_Code  WHERE pd.Product_Code_SlNo IN (" + productIds + ") and  sp.Doc_Special_Code in (" + SpecialityIds + ") " +
                            " " +
                            "SELECT Doc_Special_Code AS LabelId, Doc_Special_Name AS Label, COUNT(DISTINCT listeddr_code) AS mapped_doc, (SELECT COUNT(DISTINCT MSL_code) FROM #fin a WHERE CAST(a.Listeddr_Code AS VARCHAR) = a.MSL_code and a.Doc_Special_Code=v.Doc_Special_Code) AS visited_Doc, " +
                            "(SELECT COUNT( SlideName) FROM #fin a WHERE CAST(a.Listeddr_Code AS VARCHAR) = a.MSL_code and a.Doc_Special_Code=v.Doc_Special_Code) AS slideshown, (Select isnull(CAST(ROUND(SUM(DATEDIFF(SECOND, StartTime, EndTime)) / 60.0, 1) AS DECIMAL(10, 1)),0) " +
                            " FROM #fin a WHERE CAST(a.Listeddr_Code AS VARCHAR) = a.MSL_code and a.Doc_Special_Code=v.Doc_Special_Code) AS Time_spent FROM #fin v GROUP BY Doc_Special_Code , Doc_Special_Name ; drop table #fin";
                    }
                    else
                    {
                        strQry += "SELECT sp.Doc_Special_Code,sp.Doc_Special_Name,listeddr_code,MSL_code,sd.file_name SlideName,sd.StartTime,sd.EndTime  " +
                            "INTO #fin FROM cte INNER JOIN DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code AND dcr.Division_Code = '" + DivisionCode + "' AND dcr.Activity_Date >=  '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "INNER JOIN Mas_Product_Detail pd ON pd.Division_Code = dcr.Division_Code INNER JOIN Map_LstDrs_Product mp ON mp.Sf_Code = cte.Sf_Code AND mp.Product_Code = pd.Product_Code_SlNo  " +
                            "LEFT JOIN tbDigitalDetailing_Head dgh ON dgh.Activity_Report_code = dcr.Trans_SlNo AND pd.Product_Brd_Code = dgh.Product_Code INNER JOIN tbDgDetailing_SlideDetails sd ON sd.DDSl_No = dgh.DDSl_No " +
                            "INNER JOIN mas_listeddr dr ON dr.ListedDrCode = dgh.MSL_code AND dr.division_code = '" + DivisionCode + "' " +
                            "inner join Mas_Doctor_Speciality sp on sp.Doc_Special_Code=dr.Doc_Special_Code where pd.Product_Code_SlNo in (" + productIds + ")  " +
                            " " +
                            "SELECT '0' AS LabelId,'All' AS Label,SUM(mapped) AS mapped_doc,SUM(VisitedDoctors) AS visited_doc,SUM(SLIDE) AS slideshown,SUM(TimeSpent) AS Time_spent " +
                            "FROM (SELECT '0' AS LabelId, 'All' AS Label,COUNT(DISTINCT listeddr_code) AS mapped,(SELECT COUNT(DISTINCT MSL_code)FROM #fin a  " +
                            "WHERE CAST(a.Listeddr_Code AS VARCHAR) = a.MSL_code AND a.Doc_Special_Code = v.Doc_Special_Code) AS VisitedDoctors, " +
                            "(SELECT COUNT(SlideName) FROM #fin a WHERE CAST(a.Listeddr_Code AS VARCHAR) = a.MSL_code AND a.Doc_Special_Code = v.Doc_Special_Code) AS SLIDE, " +
                            "(SELECT ISNULL(CAST(ROUND(SUM(DATEDIFF(SECOND, StartTime, EndTime)) / 60.0, 1) AS DECIMAL(10, 1)), 0)  " +
                            "FROM #fin a WHERE CAST(a.Listeddr_Code AS VARCHAR) = a.MSL_code AND a.Doc_Special_Code = v.Doc_Special_Code) AS TimeSpent " +
                            "FROM #fin v GROUP BY Doc_Special_Code, Doc_Special_Name) AS aggregated_data; DROP TABLE #fin";
                    }
                    break;
                case "product_category":
                    ViewByTitle = "Products wise Speciality";
                    if (categoryIds != "")
                    {
                        categoryIds = string.Join(",", categoryIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += " SELECT sp.Doc_Cat_Code, sp.Doc_Cat_Name, listeddr_code, MSL_code, sd.file_name SlideName,sd.StartTime,sd.EndTime INTO #fin " +
                            "FROM cte INNER JOIN DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code AND dcr.Division_Code = '" + DivisionCode + "' AND dcr.Activity_Date >=  '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "INNER JOIN Mas_Product_Detail pd ON pd.Division_Code = dcr.Division_Code INNER JOIN Map_LstDrs_Product mp ON mp.Sf_Code = cte.Sf_Code AND mp.Product_Code = pd.Product_Code_SlNo " +
                            "LEFT OUTER JOIN tbDigitalDetailing_Head dgh ON dgh.Activity_Report_code = dcr.Trans_SlNo AND pd.Product_Brd_Code = dgh.Product_Code inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No=dgh.DDSl_No " +
                            "INNER JOIN mas_listeddr dr ON dr.ListedDrCode = dgh.MSL_code AND dr.division_code = '" + DivisionCode + "' inner join Mas_Doctor_Category sp on sp.Doc_Cat_Code=dr.Doc_Cat_Code  WHERE pd.Product_Code_SlNo IN (" + productIds + ") and  sp.Doc_Cat_Code in (" + categoryIds + ") " +
                            " " +
                            "SELECT Doc_Cat_Code AS LabelId, Doc_Cat_Name AS Label, COUNT(DISTINCT listeddr_code) AS mapped_doc, (SELECT COUNT(DISTINCT MSL_code) FROM #fin a WHERE CAST(a.Listeddr_Code AS VARCHAR) = a.MSL_code and a.Doc_Cat_Code=v.Doc_Cat_Code) AS visited_Doc, " +
                            "(SELECT COUNT( SlideName) FROM #fin a WHERE CAST(a.Listeddr_Code AS VARCHAR) = a.MSL_code and a.Doc_Cat_Code=v.Doc_Cat_Code) AS slideshown, (Select isnull(CAST(ROUND(SUM(DATEDIFF(SECOND, StartTime, EndTime)) / 60.0, 1) AS DECIMAL(10, 1)),0) " +
                            " FROM #fin a WHERE CAST(a.Listeddr_Code AS VARCHAR) = a.MSL_code and a.Doc_Cat_Code=v.Doc_Cat_Code) AS Time_spent FROM #fin v GROUP BY Doc_Cat_Code , Doc_Cat_Name ; drop table #fin";
                    }
                    else
                    {
                        strQry += "SELECT sp.Doc_Cat_Code,sp.Doc_Cat_Name,listeddr_code,MSL_code,sd.file_name SlideName,sd.StartTime,sd.EndTime  " +
                            "INTO #fin FROM cte INNER JOIN DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code AND dcr.Division_Code = '" + DivisionCode + "' AND dcr.Activity_Date >=  '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "INNER JOIN Mas_Product_Detail pd ON pd.Division_Code = dcr.Division_Code INNER JOIN Map_LstDrs_Product mp ON mp.Sf_Code = cte.Sf_Code AND mp.Product_Code = pd.Product_Code_SlNo  " +
                            "LEFT JOIN tbDigitalDetailing_Head dgh ON dgh.Activity_Report_code = dcr.Trans_SlNo AND pd.Product_Brd_Code = dgh.Product_Code INNER JOIN tbDgDetailing_SlideDetails sd ON sd.DDSl_No = dgh.DDSl_No " +
                            "INNER JOIN mas_listeddr dr ON dr.ListedDrCode = dgh.MSL_code AND dr.division_code = '" + DivisionCode + "' " +
                            "inner join Mas_Doctor_Category sp on sp.Doc_Cat_Code=dr.Doc_Cat_Code where pd.Product_Code_SlNo in (" + productIds + ")  " +
                            " " +
                            "SELECT '0' AS LabelId,'All' AS Label,SUM(mapped) AS mapped_doc,SUM(VisitedDoctors) AS visited_doc,SUM(SLIDE) AS slideshown,SUM(TimeSpent) AS Time_spent " +
                            "FROM (SELECT '0' AS LabelId, 'All' AS Label,COUNT(DISTINCT listeddr_code) AS mapped,(SELECT COUNT(DISTINCT MSL_code)FROM #fin a  " +
                            "WHERE CAST(a.Listeddr_Code AS VARCHAR) = a.MSL_code AND a.Doc_Cat_Code = v.Doc_Cat_Code) AS VisitedDoctors, " +
                            "(SELECT COUNT(SlideName) FROM #fin a WHERE CAST(a.Listeddr_Code AS VARCHAR) = a.MSL_code AND a.Doc_Cat_Code = v.Doc_Cat_Code) AS SLIDE, " +
                            "(SELECT ISNULL(CAST(ROUND(SUM(DATEDIFF(SECOND, StartTime, EndTime)) / 60.0, 1) AS DECIMAL(10, 1)), 0)  " +
                            "FROM #fin a WHERE CAST(a.Listeddr_Code AS VARCHAR) = a.MSL_code AND a.Doc_Cat_Code = v.Doc_Cat_Code) AS TimeSpent " +
                            "FROM #fin v GROUP BY Doc_Cat_Code, Doc_Cat_Name) AS aggregated_data; DROP TABLE #fin";
                    }
                    break;
                case "product_class":
                    ViewByTitle = "Products wise Speciality";
                    if (classIds != "")
                    {
                        classIds = string.Join(",", classIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += " SELECT sp.Doc_ClsCode, sp.Doc_ClsName, listeddr_code, MSL_code, sd.file_name SlideName,sd.StartTime,sd.EndTime INTO #fin " +
                            "FROM cte INNER JOIN DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code AND dcr.Division_Code = '" + DivisionCode + "' AND dcr.Activity_Date >=  '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "INNER JOIN Mas_Product_Detail pd ON pd.Division_Code = dcr.Division_Code INNER JOIN Map_LstDrs_Product mp ON mp.Sf_Code = cte.Sf_Code AND mp.Product_Code = pd.Product_Code_SlNo " +
                            "LEFT OUTER JOIN tbDigitalDetailing_Head dgh ON dgh.Activity_Report_code = dcr.Trans_SlNo AND pd.Product_Brd_Code = dgh.Product_Code inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No=dgh.DDSl_No " +
                            "INNER JOIN mas_listeddr dr ON dr.ListedDrCode = dgh.MSL_code AND dr.division_code = '" + DivisionCode + "' inner join Mas_Doc_Class sp on sp.Doc_ClsCode=dr.Doc_ClsCode  WHERE pd.Product_Code_SlNo IN (" + productIds + ") and  sp.Doc_ClsCode in (" + classIds + ") " +
                            " " +
                            "SELECT Doc_ClsCode AS LabelId, Doc_ClsName AS Label, COUNT(DISTINCT listeddr_code) AS mapped_doc, (SELECT COUNT(DISTINCT MSL_code) FROM #fin a WHERE CAST(a.Listeddr_Code AS VARCHAR) = a.MSL_code and a.Doc_ClsCode=v.Doc_ClsCode) AS visited_Doc, " +
                            "(SELECT COUNT( SlideName) FROM #fin a WHERE CAST(a.Listeddr_Code AS VARCHAR) = a.MSL_code and a.Doc_ClsCode=v.Doc_ClsCode) AS slideshown, (Select isnull(CAST(ROUND(SUM(DATEDIFF(SECOND, StartTime, EndTime)) / 60.0, 1) AS DECIMAL(10, 1)),0) " +
                            " FROM #fin a WHERE CAST(a.Listeddr_Code AS VARCHAR) = a.MSL_code and a.Doc_ClsCode=v.Doc_ClsCode) AS Time_spent FROM #fin v GROUP BY Doc_ClsCode , Doc_ClsName ; drop table #fin";
                    }
                    else
                    {
                        strQry += "SELECT sp.Doc_ClsCode,sp.Doc_ClsName,listeddr_code,MSL_code,sd.file_name SlideName,sd.StartTime,sd.EndTime  " +
                            "INTO #fin FROM cte INNER JOIN DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code AND dcr.Division_Code = '" + DivisionCode + "' AND dcr.Activity_Date >=  '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "INNER JOIN Mas_Product_Detail pd ON pd.Division_Code = dcr.Division_Code INNER JOIN Map_LstDrs_Product mp ON mp.Sf_Code = cte.Sf_Code AND mp.Product_Code = pd.Product_Code_SlNo  " +
                            "LEFT JOIN tbDigitalDetailing_Head dgh ON dgh.Activity_Report_code = dcr.Trans_SlNo AND pd.Product_Brd_Code = dgh.Product_Code INNER JOIN tbDgDetailing_SlideDetails sd ON sd.DDSl_No = dgh.DDSl_No " +
                            "INNER JOIN mas_listeddr dr ON dr.ListedDrCode = dgh.MSL_code AND dr.division_code = '" + DivisionCode + "' " +
                            "inner join Mas_Doc_Class sp on sp.Doc_ClsCode=dr.Doc_ClsCode where pd.Product_Code_SlNo in (" + productIds + ")  " +
                            " " +
                            "SELECT '0' AS LabelId,'All' AS Label,SUM(mapped) AS mapped_doc,SUM(VisitedDoctors) AS visited_doc,SUM(SLIDE) AS slideshown,SUM(TimeSpent) AS Time_spent " +
                            "FROM (SELECT '0' AS LabelId, 'All' AS Label,COUNT(DISTINCT listeddr_code) AS mapped,(SELECT COUNT(DISTINCT MSL_code)FROM #fin a  " +
                            "WHERE CAST(a.Listeddr_Code AS VARCHAR) = a.MSL_code AND a.Doc_ClsCode = v.Doc_CDoc_ClsCodeat_Code) AS VisitedDoctors, " +
                            "(SELECT COUNT(SlideName) FROM #fin a WHERE CAST(a.Listeddr_Code AS VARCHAR) = a.MSL_code AND a.Doc_ClsCode = v.Doc_ClsCode) AS SLIDE, " +
                            "(SELECT ISNULL(CAST(ROUND(SUM(DATEDIFF(SECOND, StartTime, EndTime)) / 60.0, 1) AS DECIMAL(10, 1)), 0)  " +
                            "FROM #fin a WHERE CAST(a.Listeddr_Code AS VARCHAR) = a.MSL_code AND a.Doc_ClsCode = v.Doc_ClsCode) AS TimeSpent " +
                            "FROM #fin v GROUP BY Doc_ClsCode, Doc_ClsName) AS aggregated_data; DROP TABLE #fin";
                    }
                    break;
                default:
                    break;


            }
            try
            {
                result = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }
        public DataSet getstarratings(string sfcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet result = null;
            strQry = "; with cte as (select Sf_Code, sf_emp_id, sf_joining_date, sf_name + ' - ' + sf_Designation_Short_Name + ' - ' + sf_hq + ' - ' + UsrDfd_UserName as sf_name, " +
                             "sf_Designation_Short_Name,Sf_HQ,sf_TP_Active_Dt, UsrDfd_UserName,(select b.Desig_Color from Mas_SF_Designation b where a.Designation_Code = b.Designation_Code) as desig_color, " +
                             "TP_Reporting_SF,a.Last_DCR_Date,lvl = 0, Sortid = cast(Sf_Code as varchar(max)) from Mas_Salesforce a " +
                             "where Sf_Code = '" + sfcode + "'   and sf_status!= 2 and(Division_Code like  '" + DivisionCode + "'+ ',' + '%' or Division_Code like '%' + ',' + '" + DivisionCode + "' + ',' + '%') and sf_tp_active_flag = 0 " +
                             " union all " +
                             "select a.Sf_Code,a.sf_emp_id,a.sf_joining_date,  a.sf_name + ' - ' + a.sf_Designation_Short_Name + ' - ' + a.sf_hq + ' - ' + a.UsrDfd_UserName as sf_name,a.sf_Designation_Short_Name, " +
                             "a.Sf_HQ,a.sf_TP_Active_Dt,a.UsrDfd_UserName, (select b.Desig_Color from Mas_SF_Designation b where a.Designation_Code = b.Designation_Code) as desig_color, " +
                             "a.TP_Reporting_SF,a.Last_DCR_Date, lvl = lvl + 1, Sortid = Sortid + cast(a.sf_code as varchar(max)) from Mas_Salesforce a " +
                             "join cte b  on a.TP_Reporting_SF = b.Sf_Code and a.sf_status != 2 and(a.Division_Code like  '" + DivisionCode + "' + ',' + '%' or a.Division_Code like '%' + ',' + '" + DivisionCode + "' + ',' + '%') and a.sf_tp_active_flag = 0) ";

            string rateqry = "SUM(CASE WHEN Rating = 5 THEN 1 ELSE 0 END) AS[5_star],SUM(CASE WHEN Rating = 4 THEN 1 ELSE 0 END) AS[4_star],SUM(CASE WHEN Rating = 3 THEN 1 ELSE 0 END) AS[3_star],SUM(CASE WHEN Rating = 2 THEN 1 ELSE 0 END) AS[2_star],SUM(CASE WHEN Rating = 1 THEN 1 ELSE 0 END) AS[1_star]" +
                "from cte inner join DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code and dcr.Division_Code = '" + DivisionCode + "' and dcr.Activity_Date >=  '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "'  inner join tbDigitalDetailing_Head dgh on dgh.Activity_Report_code = dcr.Trans_SlNo ";
            switch (WidgetDataInput.ViewBy)
            {
                case "brandwise":
                    ViewByTitle = "Brands";
                    if (brandIds != "")
                    {
                        brandIds = string.Join(",", brandIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += "SELECT   dgh.Product_Code LabelId,dgh.Product_Name Label," + rateqry + " " +
                            "where Rating != 0 and Product_Code in (" + brandIds + ") GROUP BY dgh.Product_Code ,dgh.Product_Name ORDER BY Product_Name; ";
                    }
                    else
                    {
                        strQry += "SELECT  '0' LabelId,'All' Label," + rateqry + " where Rating != 0";
                    }
                    break;
                case "brand_speciality":
                    ViewByTitle = "Brand Speciality Wise";
                    if (SpecialityIds != "")
                    {
                        SpecialityIds = string.Join(",", SpecialityIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += "SELECT   sp.Doc_Special_Code LabelId,sp.Doc_Special_Name Label," + rateqry + " " +
                            "inner join mas_listeddr dr on dr.ListedDrCode=dgh.MSL_code inner join Mas_Doctor_Speciality sp on sp.Doc_Special_Code=dr.Doc_Special_Code " +
                            "where Rating != 0 and Product_Code in (" + brandIds + ") and sp.Doc_Special_Code in(" + SpecialityIds + ") GROUP BY sp.Doc_Special_Code,sp.Doc_Special_Name ";
                    }
                    else
                    {
                        strQry += "SELECT  '0' LabelId,'All' Label," + rateqry + " " +
                            "inner join mas_listeddr dr on dr.ListedDrCode=dgh.MSL_code inner join Mas_Doctor_Speciality sp on sp.Doc_Special_Code=dr.Doc_Special_Code " +
                            " where Rating != 0 and Product_Code in (" + brandIds + ") ";
                    }
                    break;
                case "brand_category":
                    ViewByTitle = "Brand Category Wise";
                    if (categoryIds != "")
                    {
                        categoryIds = string.Join(",", categoryIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += "SELECT   sp.Doc_Cat_Code LabelId,sp.Doc_Cat_Name Label," + rateqry + " " +
                            "inner join mas_listeddr dr on dr.ListedDrCode=dgh.MSL_code inner join Mas_Doctor_Category sp on sp.Doc_Cat_Code=dr.Doc_Cat_Code " +
                            "where Rating != 0 and Product_Code in (" + brandIds + ") and sp.Doc_Cat_Code in(" + categoryIds + ") GROUP BY sp.Doc_Cat_Code ,sp.Doc_Cat_Name ";
                    }
                    else
                    {
                        strQry += "SELECT  '0' LabelId,'All' Label," + rateqry + " " +
                            "inner join mas_listeddr dr on dr.ListedDrCode=dgh.MSL_code inner join Mas_Doctor_Category sp on sp.Doc_Cat_Code=dr.Doc_Cat_Code  " +
                            "where Rating != 0 and Product_Code in (" + brandIds + ") ";
                    }
                    break;
                case "brand_class":
                    ViewByTitle = "Brand Category Wise";
                    if (classIds != "")
                    {
                        classIds = string.Join(",", classIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += "SELECT   sp.Doc_ClsCode LabelId,sp.Doc_ClsName Label," + rateqry + " " +
                            "inner join mas_listeddr dr on dr.ListedDrCode=dgh.MSL_code inner join Mas_Doc_Class sp on sp.Doc_ClsCode=dr.Doc_ClsCode " +
                            "where Rating != 0 and Product_Code in (" + brandIds + ") and sp.Doc_ClsCode in(" + classIds + ") GROUP BY sp.Doc_ClsCode ,sp.Doc_ClsName ";
                    }
                    else
                    {
                        strQry += "SELECT  '0' LabelId,'All' Label," + rateqry + " " +
                            "inner join mas_listeddr dr on dr.ListedDrCode=dgh.MSL_code inner join Mas_Doc_Class sp on sp.Doc_ClsCode=dr.Doc_ClsCode  " +
                            "where Rating != 0 and Product_Code in (" + brandIds + ") ";
                    }
                    break;
                default:
                    break;


            }
            try
            {
                result = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }
        public DataSet getDigitalDetailing(string sfcode)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet result = null;
            strQry = "; with cte as (select Sf_Code, sf_emp_id, sf_joining_date, sf_name + ' - ' + sf_Designation_Short_Name + ' - ' + sf_hq + ' - ' + UsrDfd_UserName as sf_name, " +
                             "sf_Designation_Short_Name,Sf_HQ,sf_TP_Active_Dt, UsrDfd_UserName,(select b.Desig_Color from Mas_SF_Designation b where a.Designation_Code = b.Designation_Code) as desig_color, " +
                             "TP_Reporting_SF,a.Last_DCR_Date,lvl = 0, Sortid = cast(Sf_Code as varchar(max)) from Mas_Salesforce a " +
                             "where Sf_Code = '" + sfcode + "'   and sf_status!= 2 and(Division_Code like  '" + DivisionCode + "'+ ',' + '%' or Division_Code like '%' + ',' + '" + DivisionCode + "' + ',' + '%') and sf_tp_active_flag = 0 " +
                             " union all " +
                             "select a.Sf_Code,a.sf_emp_id,a.sf_joining_date,  a.sf_name + ' - ' + a.sf_Designation_Short_Name + ' - ' + a.sf_hq + ' - ' + a.UsrDfd_UserName as sf_name,a.sf_Designation_Short_Name, " +
                             "a.Sf_HQ,a.sf_TP_Active_Dt,a.UsrDfd_UserName, (select b.Desig_Color from Mas_SF_Designation b where a.Designation_Code = b.Designation_Code) as desig_color, " +
                             "a.TP_Reporting_SF,a.Last_DCR_Date, lvl = lvl + 1, Sortid = Sortid + cast(a.sf_code as varchar(max)) from Mas_Salesforce a " +
                             "join cte b  on a.TP_Reporting_SF = b.Sf_Code and a.sf_status != 2 and(a.Division_Code like  '" + DivisionCode + "' + ',' + '%' or a.Division_Code like '%' + ',' + '" + DivisionCode + "' + ',' + '%') and a.sf_tp_active_flag = 0) ";
           
            string commonqry = "COUNT(DISTINCT dgh.MSL_code) AS VisitedDoctors, count( sd.file_name) slide_shown,CAST(ROUND(SUM(DATEDIFF(SECOND, dgh.StartTime, dgh.EndTime)) / 60.0, 1) AS DECIMAL(10, 1)) AS TimeSpent " +
                                "from cte inner join DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code and dcr.Activity_Date >=  '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                                "inner join tbDigitalDetailing_Head dgh on dgh.Activity_Report_code = dcr.Trans_SlNo inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No = dgh.DDSl_No " +
                                "inner join mas_listeddr dr on dr.listeddrcode = dgh.MSL_code and dr.Division_Code = '" + DivisionCode + "'";
            switch (WidgetDataInput.ViewBy)
            { 
                case "brandwise":
                    ViewByTitle = "Brands";
                    if (brandIds != "")
                    {
                        brandIds = string.Join(",", brandIds.Split(',').Select(s => "'" + s + "'"));

                        strQry += "select dgh.Product_Code LabelId,dgh.Product_Name Label, "+ commonqry + " where  dgh.Product_Code IN( " + brandIds + ")   group by Product_Code,Product_Name";
                    }
                    else
                    {
                        strQry += "select '0' LabelId,'All' Label, " + commonqry + " ";
                    }
                    break;
                case "brand_speciality":

                    ViewByTitle = "Brand Specialities";

                    if (SpecialityIds != "")
                    {
                        SpecialityIds = string.Join(",", SpecialityIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += "select sp.doc_Special_code LabelId,sp.doc_Special_name Label," + commonqry + " inner join mas_Doctor_speciality sp on sp.doc_Special_code=dr.doc_Special_code " +
                            "where sp.doc_Special_code in (" + SpecialityIds + ") and dgh.Product_Code IN('" + brandIds + "') group by sp.doc_Special_code ,sp.doc_Special_name  ";
                    }
                    else
                    {
                        strQry += "select '0' LabelId,'All' Label," + commonqry + " inner join mas_Doctor_speciality sp on sp.doc_Special_code=dr.doc_Special_code " +
                            "where dgh.Product_Code IN('" + brandIds + "')";
                    }
                    break;
                case "brand_category":
                    ViewByTitle = "Brand Categories";
                    if (categoryIds != "")
                    {
                        categoryIds = string.Join(",", categoryIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += "select sp.Doc_Cat_Code LabelId,sp.Doc_Cat_Name Label," + commonqry + " inner join mas_Doctor_category sp on sp.doc_cat_code=dr.doc_cat_code " +
                            "where sp.doc_cat_code in (" + categoryIds + ") and dgh.Product_Code IN('" + brandIds + "') group by sp.doc_cat_code ,sp.Doc_Cat_Name  ";
                    }
                    else
                    {
                        strQry += "select '0' LabelId,'All' Label," + commonqry + " inner join mas_Doctor_category sp on sp.doc_cat_code=dr.doc_cat_code " +
                            "where dgh.Product_Code IN('" + brandIds + "')";
                    }

                    break;
                case "brand_class":
                    ViewByTitle = "Brand Classes";
                    if (classIds != "")
                    {
                        classIds = string.Join(",", classIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += "select sp.Doc_ClsCode LabelId,sp.Doc_ClsName Label," + commonqry + " inner join Mas_Doc_Class sp on sp.Doc_ClsCode=dr.Doc_ClsCode  " +
                            "where sp.Doc_ClsCode in (" + classIds + ") and dgh.Product_Code IN('" + brandIds + "') group by sp.Doc_ClsCode ,sp.Doc_ClsName  ";
                    }
                    else
                    {
                        strQry += "select '0' LabelId,'All' Label," + commonqry + " inner join Mas_Doc_Class sp on sp.Doc_ClsCode=dr.Doc_ClsCode  " +
                            "where dgh.Product_Code IN('" + brandIds + "')";
                    }
                    break;
                case "brand_product":
                    ViewByTitle = "Brand Products";
                    if (productIds != "")
                    {
                        productIds = string.Join(",", productIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += "SELECT  pd.Product_Code_SlNo LabelId,pd.Product_Detail_Name Label," + commonqry + " " +
                            " inner join Mas_Product_Detail pd on pd.Product_Brd_Code=dgh.Product_Code " +
                            "where pd.Product_Code_SlNo in (" + productIds + ") and dgh.Product_Code IN('" + brandIds + "') group by pd.Product_Code_SlNo ,pd.Product_Detail_Name ";
                    }
                    else
                    {
                        strQry += "SELECT   '0' LabelId,'All' Label," + commonqry + " " +
                            " inner join Mas_Product_Detail pd on pd.Product_Brd_Code=dgh.Product_Code " +
                            "where dgh.Product_Code IN('" + brandIds + "') ";
                    }
                    break;
                    
                //----------------------------------------------------------------------------

                case "specialitywise":
                    ViewByTitle = "Specialities";
                    if (SpecialityIds != "")
                    {
                        SpecialityIds = string.Join(",", SpecialityIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += "SELECT   sp.Doc_Special_Code LabelId,sp.Doc_Special_Name Label," + commonqry + " " +
                            " inner join Mas_Doctor_Speciality sp on sp.Doc_Special_Code=dr.Doc_Special_Code  " +
                            "where sp.Doc_Special_Code in (" + SpecialityIds + ")  group by sp.Doc_Special_Code,sp.Doc_Special_Name ";
                    }
                    else
                    {
                        strQry += "SELECT   '0' LabelId,'All' Label," + commonqry + " " +
                            " inner join Mas_Doctor_Speciality sp on sp.Doc_Special_Code=dr.Doc_Special_Code ";
                    }
                    break;
                case "speciality_category":
                    ViewByTitle = "Speciality Categories";
                    if (categoryIds != "")
                    {
                        categoryIds = string.Join(",", categoryIds.Split(',').Select(s => "'" + s + "'"));

                        strQry += "SELECT   cg.Doc_Cat_Code LabelId,cg.Doc_Cat_Name Label," + commonqry + " " +
                            " inner join Mas_Doctor_Speciality sp on sp.Doc_Special_Code=dr.Doc_Special_Code  " +
                            "inner join Mas_Doctor_Category cg on cg.Doc_Cat_Code=dr.Doc_Cat_Code and dr.Division_Code=cg.Division_Code " +
                            "where sp.Doc_Special_Code in (" + SpecialityIds + ") and cg.Doc_Cat_Code in(" + categoryIds + ")  group by cg.Doc_Cat_Code,cg.Doc_Cat_Name ";
                    }
                    else
                    {
                        strQry += "SELECT   '0' LabelId,'All' Label," + commonqry + " " +
                            " inner join Mas_Doctor_Speciality sp on sp.Doc_Special_Code=dr.Doc_Special_Code " +
                            "inner join Mas_Doctor_Category cg on cg.Doc_Cat_Code=dr.Doc_Cat_Code and dr.Division_Code=cg.Division_Code " +
                            "where sp.Doc_Special_Code in (" + SpecialityIds + ")";
                    }
                    break;
                case "speciality_class":
                    ViewByTitle = "Speciality Classes";
                    if (classIds != "")
                    {
                        classIds = string.Join(",", classIds.Split(',').Select(s => "'" + s + "'"));

                        strQry += "SELECT   dc.Doc_ClsCode LabelId,dc.Doc_ClsName Label," + commonqry + " " +
                            " inner join Mas_Doctor_Speciality sp on sp.Doc_Special_Code=dr.Doc_Special_Code  " +
                            "inner join Mas_Doc_Class dc on dc.Doc_ClsCode=dr.Doc_ClsCode and dr.Division_Code=dc.Division_Code " +
                            "where sp.Doc_Special_Code in (" + SpecialityIds + ") and dc.Doc_ClsCode in(" + classIds + ")   group by dc.Doc_ClsCode ,dc.Doc_ClsName ";
                    }
                    else
                    {
                        strQry += "SELECT   '0' LabelId,'All' Label," + commonqry + " " +
                            " inner join Mas_Doctor_Speciality sp on sp.Doc_Special_Code=dr.Doc_Special_Code " +
                            "inner join Mas_Doc_Class dc on dc.Doc_ClsCode=dr.Doc_ClsCode and dr.Division_Code=dc.Division_Code " +
                            "where sp.Doc_Special_Code in (" + SpecialityIds + ")";
                    }
                    break;
                //-------------------------------------------------------------------
                case "therapeuticswise":
                    ViewByTitle = "Therapeutics";
                    if (groupIds != "")
                    {
                        groupIds = string.Join(",", groupIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += "SELECT   pg.Product_Grp_Code LabelId,pg.Product_Grp_Name Label," + commonqry + " " +
                            " inner join Mas_Product_Detail pd on pd.Product_Brd_Code=dgh.Product_Code  inner join Mas_Product_Group pg on pg.Product_Grp_Code=pd.Product_Grp_Code  " +
                            "where pg.Product_Grp_Code in (" + groupIds + ")  group by pg.Product_Grp_Code ,pg.Product_Grp_Name ";
                    }
                    else
                    {
                        strQry += "SELECT   '0' LabelId,'All' Label," + commonqry + " " +
                            " inner join Mas_Product_Detail pd on pd.Product_Brd_Code=dgh.Product_Code  inner join Mas_Product_Group pg on pg.Product_Grp_Code=pd.Product_Grp_Code ";
                    }
                    break;
                case "therapeutics_speciality":
                    ViewByTitle = "Therapeutic Specialities";
                    if (SpecialityIds != "")
                    {
                        SpecialityIds = string.Join(",", SpecialityIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += "SELECT   ds.Doc_Special_Code LabelId,ds.Doc_Special_Name Label," + commonqry + " " +
                            "inner join Mas_Doctor_Speciality ds on ds.Doc_Special_Code=dr.Doc_Special_Code " +
                            " inner join Mas_Product_Detail pd on pd.Product_Brd_Code=dgh.Product_Code  inner join Mas_Product_Group pg on pg.Product_Grp_Code=pd.Product_Grp_Code  " +
                            "where pg.Product_Grp_Code in (" + groupIds + ") and ds.Doc_Special_Code in(" + SpecialityIds + ")  group by ds.Doc_Special_Code ,ds.Doc_Special_Name ";
                    }
                    else
                    {
                        strQry += "SELECT   '0' LabelId,'All' Label," + commonqry + " " +
                            "inner join Mas_Doctor_Speciality ds on ds.Doc_Special_Code=dr.Doc_Special_Code " +
                            " inner join Mas_Product_Detail pd on pd.Product_Brd_Code=dgh.Product_Code  inner join Mas_Product_Group pg on pg.Product_Grp_Code=pd.Product_Grp_Code  " +
                            "where pg.Product_Grp_Code in (" + groupIds + ")  ";
                    }
                    break;
                case "therapeutics_category":
                    ViewByTitle = "Therapeutic Categories";
                    if (categoryIds != "")
                    {
                        categoryIds = string.Join(",", categoryIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += "SELECT   sp.Doc_Cat_Code LabelId,sp.Doc_Cat_Name Label," + commonqry + " " +
                            "inner join Mas_Doctor_Category ds on ds.Doc_Cat_Code=dr.Doc_Cat_Code " +
                            " inner join Mas_Product_Detail pd on pd.Product_Brd_Code=dgh.Product_Code  inner join Mas_Product_Group pg on pg.Product_Grp_Code=pd.Product_Grp_Code  " +
                            "where pg.Product_Grp_Code in (" + groupIds + ") and ds.Doc_Cat_Code in(" + categoryIds + ")  group by ds.Doc_Cat_Code ,ds.Doc_Cat_Name ";
                    }
                    else
                    {
                        strQry += "SELECT   '0' LabelId,'All' Label," + commonqry + " " +
                            "inner join Mas_Doctor_Category ds on ds.Doc_Cat_Code=dr.Doc_Cat_Code " +
                            " inner join Mas_Product_Detail pd on pd.Product_Brd_Code=dgh.Product_Code  inner join Mas_Product_Group pg on pg.Product_Grp_Code=pd.Product_Grp_Code  " +
                            "where pg.Product_Grp_Code in (" + groupIds + ")  ";
                    }
                    break;
                //---------------------------------
                case "productwise":
                    ViewByTitle = "Products";
                    if (productIds != "")
                    {
                        productIds = string.Join(",", productIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += "SELECT   pd.Product_Code_SlNo LabelId,pd.Product_Detail_Name Label,COUNT(DISTINCT dgh.MSL_code) AS VisitedDoctors, count(sd.file_name) slide_shown," +
                            "CAST(ROUND(SUM(DATEDIFF(SECOND, sd.StartTime, sd.EndTime)) / 60.0, 1) AS DECIMAL(10, 1)) AS TimeSpent " +
                            "from cte inner join DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code and dcr.Activity_Date >=  '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "inner join tbDigitalDetailing_Head dgh on dgh.Activity_Report_code = dcr.Trans_SlNo " +
                            "inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No = dgh.DDSl_No " +
                            "inner join mas_listeddr dr on dr.listeddrcode = dgh.MSL_code and dr.Division_Code = '" + DivisionCode + "' " +
                            "inner join Mas_Product_Detail pd on pd.Product_Brd_Code = dgh.Product_Code " +
                            "inner join Product_Image_List il on il.Img_Name = sd.SlideName and charindex(',' + cast(pd.Product_Code_SlNo as varchar) + ',',',' + il.Product_Detail_Code + ',')> 0 " +
                            "where pd.Product_Code_SlNo in (" + productIds + ") group by pd.Product_Code_SlNo ,pd.Product_Detail_Name";
                    }
                    else
                    {
                        strQry += "SELECT  '0' LabelId,'All' Label,COUNT(DISTINCT dgh.MSL_code) AS VisitedDoctors, count(sd.file_name) slide_shown," +
                            "CAST(ROUND(SUM(DATEDIFF(SECOND, sd.StartTime, sd.EndTime)) / 60.0, 1) AS DECIMAL(10, 1)) AS TimeSpent " +
                            "from cte inner join DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code and dcr.Activity_Date >=  '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "inner join tbDigitalDetailing_Head dgh on dgh.Activity_Report_code = dcr.Trans_SlNo " +
                            "inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No = dgh.DDSl_No " +
                            "inner join mas_listeddr dr on dr.listeddrcode = dgh.MSL_code and dr.Division_Code = '" + DivisionCode + "' " +
                            "inner join Mas_Product_Detail pd on pd.Product_Brd_Code = dgh.Product_Code " +
                            "inner join Product_Image_List il on il.Img_Name = sd.SlideName and charindex(',' + cast(pd.Product_Code_SlNo as varchar) + ',',',' + il.Product_Detail_Code + ',')> 0";
                    }
                    break;
                case "product_speciality":
                    ViewByTitle = "Products Speciality";
                    if (SpecialityIds != "")
                    {
                        SpecialityIds = string.Join(",", SpecialityIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += "SELECT   sp.Doc_Special_Code LabelId,sp.Doc_Special_Name Label,COUNT(DISTINCT dgh.MSL_code) AS VisitedDoctors, count(sd.file_name) slide_shown," +
                            "CAST(ROUND(SUM(DATEDIFF(SECOND, sd.StartTime, sd.EndTime)) / 60.0, 1) AS DECIMAL(10, 1)) AS TimeSpent " +
                            "from cte inner join DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code and dcr.Activity_Date >=  '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "inner join tbDigitalDetailing_Head dgh on dgh.Activity_Report_code = dcr.Trans_SlNo " +
                            "inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No = dgh.DDSl_No " +
                            "inner join mas_listeddr dr on dr.listeddrcode = dgh.MSL_code and dr.Division_Code = '" + DivisionCode + "' " +
                            "inner join Mas_Doctor_Speciality sp on sp.Doc_Special_Code=dr.Doc_Special_Code " +
                            "inner join Mas_Product_Detail pd on pd.Product_Brd_Code = dgh.Product_Code " +
                            "inner join Product_Image_List il on il.Img_Name = sd.SlideName and charindex(',' + cast(pd.Product_Code_SlNo as varchar) + ',',',' + il.Product_Detail_Code + ',')> 0 " +
                            "where pd.Product_Code_SlNo in (" + productIds + ") and sp.Doc_Special_Code in (" + SpecialityIds + ") group by sp.Doc_Special_Code ,sp.Doc_Special_Name";
                    }
                    else
                    {
                        strQry += "SELECT  '0' LabelId,'All' Label,COUNT(DISTINCT dgh.MSL_code) AS VisitedDoctors, count(sd.file_name) slide_shown," +
                            "CAST(ROUND(SUM(DATEDIFF(SECOND, sd.StartTime, sd.EndTime)) / 60.0, 1) AS DECIMAL(10, 1)) AS TimeSpent " +
                            "from cte inner join DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code and dcr.Activity_Date >=  '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "inner join tbDigitalDetailing_Head dgh on dgh.Activity_Report_code = dcr.Trans_SlNo " +
                            "inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No = dgh.DDSl_No " +
                            "inner join mas_listeddr dr on dr.listeddrcode = dgh.MSL_code and dr.Division_Code = '" + DivisionCode + "' " +
                            "inner join Mas_Doctor_Speciality sp on sp.Doc_Special_Code=dr.Doc_Special_Code " +
                            "inner join Mas_Product_Detail pd on pd.Product_Brd_Code = dgh.Product_Code " +
                            "inner join Product_Image_List il on il.Img_Name = sd.SlideName and charindex(',' + cast(pd.Product_Code_SlNo as varchar) + ',',',' + il.Product_Detail_Code + ',')> 0 " +
                            " where pd.Product_Code_SlNo in (" + productIds + ") ";
                    }
                    break;
                case "product_category":
                    ViewByTitle = "Products Categories";
                    if (categoryIds != "")
                    {
                        categoryIds = string.Join(",", categoryIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += "SELECT   sp.Doc_Cat_Code LabelId,sp.Doc_Cat_Name Label,COUNT(DISTINCT dgh.MSL_code) AS VisitedDoctors, count(sd.file_name) slide_shown," +
                            "CAST(ROUND(SUM(DATEDIFF(SECOND, sd.StartTime, sd.EndTime)) / 60.0, 1) AS DECIMAL(10, 1)) AS TimeSpent " +
                            "from cte inner join DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code and dcr.Activity_Date >=  '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "inner join tbDigitalDetailing_Head dgh on dgh.Activity_Report_code = dcr.Trans_SlNo " +
                            "inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No = dgh.DDSl_No " +
                            "inner join mas_listeddr dr on dr.listeddrcode = dgh.MSL_code and dr.Division_Code = '" + DivisionCode + "' " +
                            "inner join Mas_Doctor_Category sp on sp.Doc_Cat_Code=dr.Doc_Cat_Code " +
                            "inner join Mas_Product_Detail pd on pd.Product_Brd_Code = dgh.Product_Code " +
                            "inner join Product_Image_List il on il.Img_Name = sd.SlideName and charindex(',' + cast(pd.Product_Code_SlNo as varchar) + ',',',' + il.Product_Detail_Code + ',')> 0 " +
                            "where pd.Product_Code_SlNo in (" + productIds + ") and sp.Doc_Cat_Code in (" + categoryIds + ") group by sp.Doc_Cat_Code ,sp.Doc_Cat_Name";
                    }
                    else
                    {
                        strQry += "SELECT  '0' LabelId,'All' Label,COUNT(DISTINCT dgh.MSL_code) AS VisitedDoctors, count(sd.file_name) slide_shown," +
                            "CAST(ROUND(SUM(DATEDIFF(SECOND, sd.StartTime, sd.EndTime)) / 60.0, 1) AS DECIMAL(10, 1)) AS TimeSpent " +
                            "from cte inner join DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code and dcr.Activity_Date >=  '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "inner join tbDigitalDetailing_Head dgh on dgh.Activity_Report_code = dcr.Trans_SlNo " +
                            "inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No = dgh.DDSl_No " +
                            "inner join mas_listeddr dr on dr.listeddrcode = dgh.MSL_code and dr.Division_Code = '" + DivisionCode + "' " +
                            "inner join Mas_Doctor_Category sp on sp.Doc_Cat_Code=dr.Doc_Cat_Code " +
                            "inner join Mas_Product_Detail pd on pd.Product_Brd_Code = dgh.Product_Code " +
                            "inner join Product_Image_List il on il.Img_Name = sd.SlideName and charindex(',' + cast(pd.Product_Code_SlNo as varchar) + ',',',' + il.Product_Detail_Code + ',')> 0 " +
                            " where pd.Product_Code_SlNo in (" + productIds + ") ";
                    }
                    break;
                case "product_class":
                    ViewByTitle = "Products Classes";
                    if (classIds != "")
                    {
                        classIds = string.Join(",", classIds.Split(',').Select(s => "'" + s + "'"));
                        strQry += "SELECT   sp.Doc_ClsCode LabelId,sp.Doc_ClsName Label,COUNT(DISTINCT dgh.MSL_code) AS VisitedDoctors, count(sd.file_name) slide_shown," +
                            "CAST(ROUND(SUM(DATEDIFF(SECOND, sd.StartTime, sd.EndTime)) / 60.0, 1) AS DECIMAL(10, 1)) AS TimeSpent " +
                            "from cte inner join DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code and dcr.Activity_Date >=  '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "inner join tbDigitalDetailing_Head dgh on dgh.Activity_Report_code = dcr.Trans_SlNo " +
                            "inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No = dgh.DDSl_No " +
                            "inner join mas_listeddr dr on dr.listeddrcode = dgh.MSL_code and dr.Division_Code = '" + DivisionCode + "' " +
                            "inner join Mas_Doc_Class sp on sp.Doc_ClsCode=dr.Doc_ClsCode " +
                            "inner join Mas_Product_Detail pd on pd.Product_Brd_Code = dgh.Product_Code " +
                            "inner join Product_Image_List il on il.Img_Name = sd.SlideName and charindex(',' + cast(pd.Product_Code_SlNo as varchar) + ',',',' + il.Product_Detail_Code + ',')> 0 " +
                            "where pd.Product_Code_SlNo in (" + productIds + ") and sp.Doc_ClsCode in (" + classIds + ") group by sp.Doc_ClsCode ,sp.Doc_ClsName";
                    }
                    else
                    {
                        strQry += "SELECT  '0' LabelId,'All' Label,COUNT(DISTINCT dgh.MSL_code) AS VisitedDoctors, count(sd.file_name) slide_shown," +
                            "CAST(ROUND(SUM(DATEDIFF(SECOND, sd.StartTime, sd.EndTime)) / 60.0, 1) AS DECIMAL(10, 1)) AS TimeSpent " +
                            "from cte inner join DCRMain_Trans dcr ON dcr.Sf_Code = cte.sf_code and dcr.Activity_Date >=  '" + startDate + "' AND dcr.Activity_Date <= '" + endDate + "' " +
                            "inner join tbDigitalDetailing_Head dgh on dgh.Activity_Report_code = dcr.Trans_SlNo " +
                            "inner join tbDgDetailing_SlideDetails sd on sd.DDSl_No = dgh.DDSl_No " +
                            "inner join mas_listeddr dr on dr.listeddrcode = dgh.MSL_code and dr.Division_Code = '" + DivisionCode + "' " +
                            "inner join Mas_Doc_Class sp on sp.Doc_ClsCode=dr.Doc_ClsCode " +
                            "inner join Mas_Product_Detail pd on pd.Product_Brd_Code = dgh.Product_Code " +
                            "inner join Product_Image_List il on il.Img_Name = sd.SlideName and charindex(',' + cast(pd.Product_Code_SlNo as varchar) + ',',',' + il.Product_Detail_Code + ',')> 0 " +
                            " where pd.Product_Code_SlNo in (" + productIds + ") ";
                    }
                    break;
                default:
                    break;


            }
            try
            {
                result = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }
    }
}