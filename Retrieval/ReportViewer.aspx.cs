using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.IO;
using LibraryConvertor;
public partial class Reports_ReportViewer : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        HttpContext.Current.Request.Cookies.Clear();

        WordXLS conv = new WordXLS();
        //lblText.Text = "FileName :nil.xls";
        //string strFilePath = Server.MapPath("../reportfiles/"+ Convert.ToString(HttpContext.Current.Session["UserName"]) + "/");//ConfigurationManager.AppSettings["ConvertLocation"].ToString().Trim();
        string strFilePath = Server.MapPath("../reportfiles/");
        string strFile =Convert.ToString(Request.QueryString["FileName"]);
        string strForm = Convert.ToString(Request.QueryString["Form"]);
        if(strForm=="document")
            strFilePath= Server.MapPath("../reportfiles/");

        string strExtension = strFile.Split('.')[1].ToString().Trim().ToUpper();
        string strUrl = "http://" + Request.Url.Authority + "/sms/reportfiles/";

        if (strExtension == "DOCX" || strExtension == "DOC")
        {
            conv.WordToHTML(strFilePath + strFile, strFilePath + strFile.Split('.')[0] + ".html");
            if (conv.Status == WordXLS.StatusType.SUCCESS)
                //docPreview.Attributes["src"] = "../reportfiles/" +  strFile.Split('.')[0] + ".html";
                if(strForm=="document")
                    docPreview.Attributes["src"] = "../reportfiles/" +  "/" + strFile.Split('.')[0] + ".html";
                else
                docPreview.Attributes["src"] = "../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + strFile.Split('.')[0] + ".html";
        }
        else if (strExtension == "XLS" || strExtension == "XLSX")
        {
            FileInfo ff = new FileInfo(strFilePath + strFile.Split('.')[0] + ".html");
            if (ff.Exists)
                ff.Delete();

            conv.ExcelToHTML(strFilePath + strFile, strFilePath + strFile.Split('.')[0] + ".html");
            if (conv.Status == WordXLS.StatusType.SUCCESS)
            {
               // docPreview.Attributes["src"] = "../reportfiles/"  + "/" + strFile.Split('.')[0] + ".html";
                docPreview.Attributes["src"] = "../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + strFile.Split('.')[0] + ".html";

            }
        }
        else if (strExtension == "HTML")
            //docPreview.Attributes["src"] = "../reportfiles/"  + "/" + strFile.Split('.')[0] + ".html";
            docPreview.Attributes["src"] = "../reportfiles/" + strFile.Split('.')[0] + ".html";

       // ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "msg", "window.print();", true);
    }
    //private void CreateHTML
}
