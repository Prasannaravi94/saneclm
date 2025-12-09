<%@ WebHandler Language="C#" Class="orderbookHandler" %>

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.Services;
using System.Web.UI.WebControls;
using Bus_EReport;
using System.Web.Script.Services;
using System.Data;
using System.IO;


public class orderbookHandler : IHttpHandler
{

    public void ProcessRequest (HttpContext context) {
        HttpFileCollection files = context.Request.Files;
        string customFileName = files.AllKeys[0].ToString();


        int year = DateTime.Now.Year;
        int month = DateTime.Now.Month;
        //string monthFormatted = month.ToString("D2"); 
        //string subname = monthFormatted  + '-' + year.ToString();
        string subname = month.ToString()  + '-' + year.ToString();
        var folder = HttpContext.Current.Server.MapPath("~/Orderbookattach/" + subname);


        if (!Directory.Exists(folder))
        {
            Directory.CreateDirectory(folder);
        }

        //ds = prd.GetFileFolderPath(Div_Code);
        string strAlrFile = "";

        for (int i = 0; i < files.Count; i++)
        {
            HttpPostedFile file = files[i];
            string filePath = context.Server.MapPath("~/Orderbookattach/"+ subname +"/" + customFileName);
            if (System.IO.File.Exists(filePath))
            {
                strAlrFile += customFileName +',';
            }
            else
            {
                string[] strSplitName = file.FileName.Split('.');
                //string fname = context.Server.MapPath("~/Edetailing_files/KS/download/" + strSplitName[0] + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + "." + strSplitName[1]);
                string fname = context.Server.MapPath("~/Orderbookattach/" + subname + "/" + customFileName);
                file.SaveAs(fname);
            }
        }

        if (strAlrFile.Length > 0)
        {
            context.Response.Write("File "+ strAlrFile + "This are files are already Exit");
        }
        else
        {
            context.Response.Write("File Uploaded Successfully");
        }

    }

    public bool IsReusable {
        get {
            return false;
        }
    }



}