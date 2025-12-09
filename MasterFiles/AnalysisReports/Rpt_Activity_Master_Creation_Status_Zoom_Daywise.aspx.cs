using System;
using System.Web.UI.HtmlControls;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Windows;
using System.IO;
using System.Data;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.xml.simpleparser;
using iTextSharp.text.xml;
using iTextSharp.text.io;
using Bus_EReport;
using System.Net;
using System.Drawing;
using DBase_EReport;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

public partial class MasterFiles_AnalysisReports_Rpt_Activity_Master_Creation_Status_Zoom_Daywise : System.Web.UI.Page
{
    DataSet dsDoctor = null;
    DataSet dsMailCompose = null;
    string sMode = string.Empty;
    string sf_code = string.Empty;
    string FMonth = string.Empty;
    string FYear = string.Empty;
    string TMonth = string.Empty;
    string TYear = string.Empty;
    string div_code = string.Empty;
    string sReturn = string.Empty;
    string sDay = string.Empty;
    string sCnt = string.Empty;
    string vMode = string.Empty;
    DataSet dsSalesForce = null;
    DataSet dsDocMet = null;
    DataSet dsCov = null;
    string strmode = string.Empty;
    string strFieledForceName = string.Empty;
    string sCurrentDate = string.Empty;
    DataSet dsFF = new DataSet();
    DataSet dsdoc = new DataSet();
    DataSet dsUndoc = new DataSet();
    DataSet dsFw = new DataSet();
    DataSet dsField = new DataSet();
    DataSet dsNoFW = new DataSet();
    DataSet dsleave = new DataSet();
    DataSet dsCall = new DataSet();
    DataSet dsworkday = new DataSet();
    DataSet dsJwMet = new DataSet();
    DataSet dsJwSeen = new DataSet();
    DataSet dsdocseen = new DataSet();
    SalesForce dcrdoc = new SalesForce();
    List<int> iLstVstCnt = new List<int>();
    DataSet dschem = new DataSet();
    DataTable dtrowClr = new System.Data.DataTable();
    int imissed_dr = 0;
    string Act_SlNo = string.Empty;
    string Act_Name = string.Empty;
    string Day = string.Empty;
    string Act_Mode = string.Empty;
    string DCSUP_Name = string.Empty;
    string DCSUP_Code = string.Empty;
    DataSet dsimage = new DataSet();

    protected void Page_Load(object sender, EventArgs e)
    {
        //if (!Page.IsPostBack)
        {
            //div_code = Session["div_code"].ToString();
            //sMode = Request.QueryString["cMode"].ToString();
            div_code = Request.QueryString["div_code"].ToString();
            sf_code = Request.QueryString["sf_code"].ToString();
            FMonth = Request.QueryString["FMonth"].ToString();
            FYear = Request.QueryString["Fyear"].ToString();
            Act_SlNo = Request.QueryString["Act_SlNo"].ToString();
            Act_Name = Request.QueryString["Act_Name"].ToString();
            strFieledForceName = Request.QueryString["sf_name"].ToString();
            Day = Request.QueryString["Day"].ToString();

            Act_Mode = Request.QueryString["Act_Mode"].ToString();
            DCSUP_Name = Request.QueryString["DCSUP_Name"].ToString();
            DCSUP_Code = Request.QueryString["DCSUP_Code"].ToString();
            SalesForce sf = new SalesForce();
            string strFrmMonth = sf.getMonthName(FMonth);
            //string strToMonth = sf.getMonthName(TMonth);
            lblHead.Text = "DCR Activity Status - " + strFrmMonth + " " + FYear;
            LblForceName.Text = "Field Force Name : " + strFieledForceName;
            lblActName.Text = Act_Name;
            lblActName.Attributes.Add("style", "Fore-color:#ff6666");
            // txtsub.Text = "Coverage Analysis - " + strFrmMonth + " " + FYear;
            if (Request.QueryString["Act_Mode"].ToString() == "0")
            {
                lblDoc.Visible = false;
                lbldscu.Visible = false;
                txtDoc.Visible = false;
            }
            else
            {
                lblDoc.Visible = true;
                lbldscu.Visible = true;
                txtDoc.Visible = true;
                if (Request.QueryString["Act_Mode"].ToString() == "1")
                {
                    lblDoc.Text = "Doctor Name";
                }
                else if (Request.QueryString["Act_Mode"].ToString() == "2")
                {
                    lblDoc.Text = "Chemist Name";
                }
                else if (Request.QueryString["Act_Mode"].ToString() == "3")
                {
                    lblDoc.Text = "Stockist Name";
                }
                else if (Request.QueryString["Act_Mode"].ToString() == "4")
                {
                    lblDoc.Text = "UnlstDr Name";
                }
                else if (Request.QueryString["Act_Mode"].ToString() == "5")
                {
                    lblDoc.Text = "Hospital Name";
                }
                else if (Request.QueryString["Act_Mode"].ToString() == "6")
                {
                    lblDoc.Text = "CIP Name";
                }

                txtDoc.Text = DCSUP_Name;
                txtDoc.Attributes.Add("style", "Fore-color:#ff6666");
            }
            FillReport();
        }
    }

    //protected void Button1_Click(object sender, EventArgs e)
    //{
    //    //Render the current page to PDF
    //    ASPXToPDF1.RenderAsPDF();
    //    HtmlToPdf.ConvertUrl(urlOrHtmlFile, outputFileName);
    //}


    private void FillReport()
    {
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        string sProc_Name = "";

        sProc_Name = "sp_DCR_Activity_Status_View_daywise";

        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@Msf_code", sf_code);
        cmd.Parameters.AddWithValue("@cMnth", Convert.ToInt32(FMonth));
        cmd.Parameters.AddWithValue("@cYrs", Convert.ToInt32(FYear));
        cmd.Parameters.AddWithValue("@Actv_Slno", Act_SlNo);
        cmd.Parameters.AddWithValue("@Day", Day);
        cmd.Parameters.AddWithValue("@DCSUP_Code", Request.QueryString["DCSUP_Code"].ToString());
        cmd.Parameters.AddWithValue("Act_Mode", Request.QueryString["Act_Mode"].ToString());

        cmd.CommandTimeout = 600;
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        con.Close();
        dtrowClr = dsts.Tables[0].Copy();

        if (dsts.Tables[0].Rows.Count > 0)
        {
            LblForceName.Text = dsts.Tables[0].Rows[0]["sf_name"].ToString();
            lblHQ.Text = dsts.Tables[0].Rows[0]["hq"].ToString();
            lblDesig.Text = dsts.Tables[0].Rows[0]["desg"].ToString();
            lblEmp.Text = dsts.Tables[0].Rows[0]["emp_id"].ToString();
            lblDOJ.Text = dsts.Tables[0].Rows[0]["DOJ"].ToString();
            lblDate.Text = dsts.Tables[0].Rows[0]["Dates"].ToString();


            lblFF.Attributes.Add("font-size", "14pt");
            FF.Attributes.Add("font-size", "14pt");
            LblForceName.Attributes.Add("font-size", "14pt");

            lblsfhq.Attributes.Add("font-size", "14pt");
            hq.Attributes.Add("font-size", "14pt");
            lblHQ.Attributes.Add("font-size", "14pt");

            lbldes.Attributes.Add("font-size", "14pt");
            desig.Attributes.Add("font-size", "14pt");
            lblDesig.Attributes.Add("font-size", "14pt");

            lblEmpHd.Attributes.Add("font-size", "14pt");
            emp.Attributes.Add("font-size", "14pt");
            lblEmp.Attributes.Add("font-size", "14pt");

            lblDOJHd.Attributes.Add("font-size", "14pt");
            DOJ.Attributes.Add("font-size", "14pt");
            lblDOJ.Attributes.Add("font-size", "14pt");


            lblAct_Date.Attributes.Add("font-size", "14pt");
            ActDate.Attributes.Add("font-size", "14pt");
            lblDate.Attributes.Add("font-size", "14pt");


            lblAct_Name.Attributes.Add("font-size", "14pt");
            ActName.Attributes.Add("font-size", "14pt");
            lblActName.Attributes.Add("font-size", "14pt");


            lblDoc.Attributes.Add("font-size", "14pt");
            lbldscu.Attributes.Add("font-size", "14pt");
            txtDoc.Attributes.Add("font-size", "14pt");

            LblForceName.Attributes.Add("style", "Fore-color:#ff6666");
            lblHQ.Attributes.Add("style", "Fore-color:#ff6666");
            lblDesig.Attributes.Add("style", "Fore-color:#ff6666");
            lblEmp.Attributes.Add("style", "Fore-color:#ff6666");
            lblDOJ.Attributes.Add("style", "Fore-color:#ff6666");
            lblDate.Attributes.Add("style", "Fore-color:#ff6666");


           
        }
        //dsCallAd = lst.Get_Cat_Visit_days(sf_code, div_code, Convert.ToInt32(FMonth), Convert.ToInt32(FYear));
        if (dsts.Tables[1].Rows.Count > 0)
        {
            foreach (DataRow drFF in dsts.Tables[1].Rows)
            {
                TableRow tr_det2 = new TableRow();

                TableCell tc_det_FF2 = new TableCell();
                Literal lit_det_FF2 = new Literal();
                lit_det_FF2.Text = drFF["SlNo"].ToString();
                tc_det_FF2.Style.Add("width", "5px");
                tc_det_FF2.Controls.Add(lit_det_FF2);
                tr_det2.Cells.Add(tc_det_FF2);

                TableCell tc_det_FF3 = new TableCell();
                Literal lit_det_FF3 = new Literal();
                lit_det_FF3.Text = drFF["Field_Name"].ToString();
                tc_det_FF3.Controls.Add(lit_det_FF3);
                tr_det2.Cells.Add(tc_det_FF3);

                TableCell tc_det_FF4 = new TableCell();
                Literal lit_det_FF4 = new Literal();
                lit_det_FF4.Text = drFF["cnt"].ToString();
                dsimage = dcc.getimageid(div_code, sf_code, FMonth, FYear, Day);
                string imageval = drFF["cnt"].ToString().Trim();
                if (drFF["cnt"].ToString() == "")
                {
                    lit_det_FF4.Text = drFF["cnt"].ToString().Trim();
                }               
                else if (dsimage.Tables[0].Rows.Count > 0 && (imageval.ToLower().Contains(".jpg") || imageval.ToLower().Contains(".jpeg") || imageval.ToLower().Contains(".png")))
                {
                    
                    //string imageval = drFF["cnt"].ToString().Trim();
                
                    lit_det_FF4.Text = "<img src='../../IOSServer/Activity/" + imageval + "'>"; //doble quote or single quote

                }
                else
                {
                    lit_det_FF4.Text = drFF["cnt"].ToString();
                }
                tc_det_FF4.Controls.Add(lit_det_FF4);
                tr_det2.Cells.Add(tc_det_FF4);

                tblActivity_SingleDate.Rows.Add(tr_det2);
            }
        }

    }



    protected void btnGenerate_Click(object sender, EventArgs e)
    {
        try
        {
            //Document pdfDoc = new Document(PageSize.A4, 25, 10, 25, 10);
            //PdfWriter pdfWriter = PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
            //pdfDoc.Open();
            //Paragraph Text = new Paragraph(pnlActivity.ToString());
            //pdfDoc.Add(Text);
            //pdfWriter.CloseStream = false;
            //pdfDoc.Close();
            //Response.Buffer = true;
            //Response.ContentType = "application/pdf";
            //Response.AddHeader("content-disposition", "attachment;filename=Example.pdf");
            //Response.Cache.SetCacheability(HttpCacheability.NoCache);
            //Response.Write(pdfDoc);
            //Response.End();


            string strFileName = "Activity";
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", "attachment;filename=" + strFileName + ".pdf");
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            //string headerTable = @"<Table cellspacing='0' cellpadding='0'><tr><td></td></tr><tr><td colspan='20' style='font-size: 12pt; font-weight: bold;'>VESSEL PLAN DETAILS</td></tr><tr><td></td></tr></Table>";
            //Response.Write(headerTable);
            hw.AddStyleAttribute("font-size", "8pt");

            HtmlForm frm = new HtmlForm();
            pnlContents.Parent.Controls.Add(frm);
            frm.Attributes["runat"] = "server";
            frm.Controls.Add(pnlContents);
            frm.RenderControl(hw);
            StringReader sr = new StringReader(sw.ToString());
            //Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 10f, 4f);
            //Document pdfDoc = new Document(PageSize.A2, 10f, 10f, 10f, 2f);
            //Document pdfDoc = new Document(PageSize.A2, 4f, 4f, 4f, 0f);
            Document pdfDoc = new Document(PageSize.A2, 180f, 180f, 10f, 10f);
            //pdfDoc.PageSize.Height = "2403px";
             
            iTextSharp.text.html.simpleparser.HTMLWorker htmlparser = new iTextSharp.text.html.simpleparser.HTMLWorker(pdfDoc);
            PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
            
            pdfDoc.Open();
            htmlparser.Parse(sr);
             
            pdfDoc.Close();
            Response.Write(pdfDoc);
            Response.End();

            


            //Document doc = new Document(PageSize.A4);
            //PdfReader reader = new PdfReader(pdfDoc.ToString());
            //Document document = new Document(reader.GetPageSize(1));
            //PdfCopy copier = new PdfCopy(doc, new FileStream("2.pdf", FileMode.Create));

            //for (int pageCounter = 1; pageCounter < reader.NumberOfPages + 1; pageCounter++)
            //{
            //    //byte[] page = reader.GetPageContent(pageCounter);
            //    copier.AddPage(copier.GetImportedPage(reader, pageCounter));
            //}

            //copier.NewPage();
            //copier.Add(new Paragraph("This is added text"));

            //document.Close();
            //reader.Close();


        }
        catch (Exception ex)
        { Response.Write(ex.Message); }
    }
}



