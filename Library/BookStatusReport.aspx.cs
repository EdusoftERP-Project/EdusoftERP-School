using System;
using System.Collections;
using System.Collections.Generic;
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
using System.Web.Services;
using System.Globalization;
using System.IO;
using System.Text;

public partial class Library_BookStatusReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
    }

    //Accession
    [WebMethod]
    public static List<string> AccessAutoComple(string AccessionNo)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        string sql = string.Format(@"Select distinct BookCode from  tblbookmaster", AccessionNo);
        DataTable dt = operation.GetTable4Command(sql);

        foreach (DataRow row in dt.Rows)
        {
            ilist.Add(row["BookCode"].ToString());
        }

        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetrackDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct BookRackID,Rack_Name from tblrackmaster order by Rack_Name");

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Category = Convert.ToString(rows["Rack_Name"]);
                    bussiness.ID = Convert.ToInt32(rows["BookRackID"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


[WebMethod]
    public static List<BusinessEntities> Getbookstatus()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct status from tblbookmaster ");

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Category = Convert.ToString(rows["status"]);
                    //bussiness.ID = Convert.ToInt32(rows["BookRackID"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

[WebMethod]
public static List<BusinessEntities> GetBookDetails()
{
    List<BusinessEntities> ilist = new List<BusinessEntities>();
    OperationClass opration = new OperationClass();
    try
    {
        string selectstatment = string.Format(@"select distinct BookTitle from tblbookmaster  ");

        DataTable dt = opration.GetTable4Command(selectstatment);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();
                bussiness.Category = Convert.ToString(rows["BookTitle"]);
                //bussiness.ID = Convert.ToInt32(rows["BookRackID"]);
                ilist.Add(bussiness);
            }
        }
    }
    catch (Exception ex)
    {
    }
    return ilist;
}

[WebMethod]
public static List<BusinessEntities> GetAuthorDetails()
{
    List<BusinessEntities> ilist = new List<BusinessEntities>();
    OperationClass opration = new OperationClass();
    try
    {
        string selectstatment = string.Format(@"select distinct Author from tblbookmaster ");

        DataTable dt = opration.GetTable4Command(selectstatment);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();
                bussiness.Category = Convert.ToString(rows["Author"]);
                //bussiness.ID = Convert.ToInt32(rows["BookRackID"]);
                ilist.Add(bussiness);
            }
        }
    }
    catch (Exception ex)
    {
    }
    return ilist;
}

#region Commented NK

//[WebMethod]
//public static List<BusinessEntities> InsetMethod(string AccessionNo, string BookSatatus, string RackNo, string BookTitle, string AuthorName)
//{
//    string selectStatement = "";
//    List<BusinessEntities> ilist = new List<BusinessEntities>();
//    OperationClass operation = new OperationClass();

//    string condition = "";
//    if (AccessionNo.ToUpper () != "YYY")
//    {
//        condition += "where  a.BookCode='" + AccessionNo + "'";
//    }
//    if (BookSatatus.ToUpper() != "YYY")
//    {
//        if (condition == "")
//        {
//            condition += "where a.status='" + BookSatatus + "'";
//        }
//        else
//        {
//            condition += "and a.status='" + BookSatatus + "'";
//        }
//    }
//    if (RackNo.ToUpper() != "YYY")
//    {
    
//         if (condition == "")
//        {
//            condition += "where a.RackNumber='" + RackNo + "'";
//        }
//        else
//        {
//            condition += "and a.RackNumber='" + RackNo + "'";
//        }
    
//    }
//    if (BookTitle.ToUpper() != "YYY")
//    {
      
//        if (condition == "")
//        {
//            condition += "where a.BookTitle='" + BookTitle + "'";
//        }
//        else
//        {
//            condition += "and a.BookTitle='" + BookTitle + "'";
//        }
//    }
//    if (AuthorName.ToUpper() != "YYY")
//    {

//        if (condition == "")
//        {
//            condition += "where a.Author='" + AuthorName + "'";
//        }
//        else
//        {
//            condition += "and a.Author='" + AuthorName + "'";
//        }
//    }

//    //selectStatement = string.Format(@"select distinct BookCode 'Accession No',BookTitle,Author,status,RackNumber from tblbookmaster {0} ", condition);

//    selectStatement = string.Format(@"Select distinct a.BookCode 'Accession No',a.BookTitle,a.Author,a.status,Rack_Name from tblbookmaster  a, tblrackmaster b
//where a.RackNumber=b.BookRackID  {0} ", condition);

//    DataTable dt = operation.GetTable4Command(selectStatement);

//    if (dt.Rows.Count > 0)
//    {
//        foreach (DataRow row in dt.Rows)
//        {
//            BusinessEntities bussiness = new BusinessEntities();

//            bussiness.Access = Convert.ToString(row["Accession No"]);
//            //bussiness.Category = Convert.ToString(row["Category"]);
//            bussiness.BookName = Convert.ToString(row["BookTitle"]).ToUpper();
//            bussiness.Title = Convert.ToString(row["Author"]);
//            bussiness.Status = Convert.ToString(row["status"]);
//            bussiness.Rate = Convert.ToString(row["Rack_Name"]);
//            ilist.Add(bussiness);
//        }
//    }
//    createhtml(dt, "BookStatusReport", " Book Status Report", 0);
//    return ilist;
//}

#endregion Commented NK

#region Code NK

[WebMethod]
public static List<BusinessEntities> InsetMethod(string AccessionNo, string BookSatatus, string RackNo, string BookTitle, string AuthorName)
{
    string selectStatement = "";
    List<BusinessEntities> ilist = new List<BusinessEntities>();
    OperationClass operation = new OperationClass();

    string condition = "";
    if (AccessionNo.ToUpper() != "YYY")
    {
        condition += "and  a.BookCode='" + AccessionNo + "'";
    }
    if (BookSatatus.ToUpper() != "YYY")
    {
        condition += "and a.status='" + BookSatatus + "'";
    }
    if (RackNo.ToUpper() != "YYY")
    {
        condition += "and a.RackNumber='" + RackNo + "'";

    }
    if (BookTitle.ToUpper() != "YYY")
    {
        condition += "and a.BookTitle='" + BookTitle + "'";
    }
    if (AuthorName.ToUpper() != "YYY")
    {
        condition += "and a.Author='" + AuthorName + "'";
    }

    //selectStatement = string.Format(@"select distinct BookCode 'Accession No',BookTitle,Author,status,RackNumber from tblbookmaster {0} ", condition);

    selectStatement = string.Format(@"Select distinct a.BookCode 'Accession No',a.BookTitle,a.Author,a.Status,Rack_Name from tblbookmaster  a, tblrackmaster b
where a.RackNumber=b.BookRackID  {0} ", condition);

    DataTable dt = operation.GetTable4Command(selectStatement);

    if (dt.Rows.Count > 0)
    {
        foreach (DataRow row in dt.Rows)
        {
            BusinessEntities bussiness = new BusinessEntities();

            bussiness.Access = Convert.ToString(row["Accession No"]);
            //bussiness.Category = Convert.ToString(row["Category"]);
            bussiness.BookName = Convert.ToString(row["BookTitle"]).ToUpper();
            bussiness.Title = Convert.ToString(row["Author"]);
            bussiness.Status = Convert.ToString(row["status"]);
            bussiness.Rate = Convert.ToString(row["Rack_Name"]);
            ilist.Add(bussiness);
        }
    }
    createhtml(dt, "BookStatusReport", " Book Status Report", 0);
    return ilist;
}

#endregion Code NK

public static string MakeImageSrcData(string filename)
{
    FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
    byte[] filebytes = new byte[fs.Length];
    fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
    return "data:image/png;base64," +
      Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
}

public static void createhtml(System.Data.DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
{
    try
    {
        string date = (string)HttpContext.Current.Session["date"];
        StringBuilder sb = new StringBuilder();


        sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
        sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
        sb.Append("<BR><BR><BR>");

        sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR style='border:1px solid black;'>");

        Int32 columncount = dt.Columns.Count - MinusColumn;
        if (dt.Rows.Count <= 65536)
        {
            sb.Append("<TD style='border:1px solid black;' colspan='" + columncount + "'>");
            sb.Append("<header valign='top'>");
            sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
            sb.Append("<Tr><Td align='right' style='margin-top:0px; width:200px;' rowspan='3' colspan='3'>");
            sb.Append("<img style='width:95px;margin-top:0px;height:90px; padding-right: 70px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            OperationClass operation = new OperationClass();

            DataTable qry = operation.GetTable4Command(string.Format(@"SELECT CompanyName,Address,phonenumber FROM tblcompanymaster WHERE CompanyCode = {0};", Convert.ToString(HttpContext.Current.Session["Year"].ToString())));

            sb.Append("<Td align='left'>");
            sb.Append("<div style='text-align: center; font-family:Times New Roman;font-weight:bold; color:blue; font-size: 15px;'><h3>" + qry.Rows[0]["CompanyName"] + "</h3></div>");
            sb.Append("<div style='text-align: center; font-family:Times New Roman;font-weight:bold; line-height: 0.0; padding-right: 60px;'><h3>" + qry.Rows[0]["Address"] + "</h3></div>");
            sb.Append("<div style='text-align: center; font-family:Times New Roman;font-weight:bold;'><h3>TEL NO.:" + qry.Rows[0]["phonenumber"] + "</h3></div>");

            sb.Append("</table>");
            sb.Append("</header>");
            
            Hashtable htEmpInformaiton = (Hashtable)HttpContext.Current.Session["BatchFor"];
            if (HttpContext.Current.Session["BatchFor"] != null)
            {

                sb.Append("<tr style='border:1px solid black'><td colspan='26'style='border-right:0px;'>"); sb.Append("<div align='left' style='width:4  0%;'><font size='3px'><b>" + htEmpInformaiton["BatchFor"].ToString() + "</b><b> Div:" + htEmpInformaiton["div"].ToString() + "</b> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>" + htEmpInformaiton["MONTH"].ToString() + "</b></font></div>");
             
            }
            sb.Append("<tr><td style='text-align:center; font-size:11.5pt; font-family:Book Antiqua;font-weight:Bold;' colspan=" + columncount + ">" + HearderName + "</td></tr>");
            sb.Append("<tr style='border:1px solid black;'>");
       
            for (Int32 z = 0; z < columncount; z++)
            {

                sb.Append("<Td style='border:1px solid black;'>");

                sb.Append("<B>");
                sb.Append(dt.Columns[z].ColumnName);
                sb.Append("</B>");
                sb.Append("</Td>");
            }
            sb.Append("</TR>");

            foreach (DataRow row in dt.Rows)
            {
                
                sb.Append("<TR style='border:1px solid black;'>");
                for (int i = 0; i <= columncount - 1; i++)
                {
                    sb.Append("<Td style='border:1px solid black;'>");
                    sb.Append(row[i].ToString());
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");
            }
        }
        sb.Append("</Table>");
        sb.Append("</font>");


        if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles//")))
            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles//"));

        FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles//") + "/" + FileName + ".html");
        if (ff1.Exists)
            ff1.Delete();
        StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles//") + FileName + ".html", false);
        sw.WriteLine(sb);
        sw.Close();
        sb = null;


    }
    catch (Exception ex)
    {
        throw ex;
    }
}


}