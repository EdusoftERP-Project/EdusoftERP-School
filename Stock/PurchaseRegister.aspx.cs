using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
using System.Text;
using System.IO;

public partial class Stock_PurchaseRegister : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        HttpCookie myCookie = Request.Cookies["myCookie"];

        if (myCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
        }
        else
        {
            string UName = myCookie["UName"].ToString();
            string AC = myCookie["AC"].ToString();

            string UI = myCookie["UI"].ToString();
            string Name = myCookie["Name"].ToString();
            string GroupID = myCookie["GroupID"].ToString();
            string GroupName = myCookie["GroupName"].ToString();
            string Year = myCookie["Year"].ToString();
            string Sname = myCookie["Sname"].ToString();
            string trust = myCookie["trust"].ToString();


            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["UserID"] = UI;
            HttpContext.Current.Session["Name"] = Name;
            HttpContext.Current.Session["GroupID"] = GroupID;
            HttpContext.Current.Session["GroupName"] = GroupName;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
        }

    }

    [WebMethod]
    public static string GetVendorName1()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select distinct a.ID,UPPER(a.Vender_Name)as'Vender_Name' from tblVenderMaster a,tblPurchaseEntry b where a.ID=b.VendorID");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string GetProductName1(string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select distinct a.Id,UPPER(a.ProductType)as'ProductName' from tblStockTypeMaster a,tblPurchaseEntry b where a.Id=b.ProductName and b.VendorID={0}",Id);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string DisplayData(string StartDate, string EndDate, string VendorName, string ProductName)
    {
        string qry = "";
        string result = "";
        string condition = "";
        OperationClass op = new OperationClass();
        DataTable dt = new DataTable();

        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        string date = StartDate + "-" + EndDate;
        HttpContext.Current.Session["date"] = date;

        if (StartDate != "" && EndDate == "")
        {

            datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            StartDate = datestart.ToString("MM/dd/yyyy");
            condition = condition + " and  DATEDIFF(d,convert(varchar,b.Date,101),'" + StartDate + "')=0";

        }
        if (StartDate != "" && EndDate != "")
        {
            datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            StartDate = datestart.ToString("MM/dd/yyyy");

            dateend = DateTime.ParseExact(EndDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            EndDate = dateend.ToString("MM/dd/yyyy");

            condition = condition + " and  DATEDIFF(d,convert(varchar,b.Date,101),'" + StartDate + "')<=0 and DATEDIFF(d,convert(varchar,b.Date,101),'" + EndDate + "')>=0";

        }

        if (VendorName == "0" && ProductName == "0")
        {
            qry = string.Format(@"select distinct ROW_NUMBER() OVER(ORDER BY  a.Vender_Name) as 'SrNo', CONVERT(varchar,b.Date,103) 'Date', c.ProductType as 'Product', b.Quantity , b.Total as 'Amount', a.Vender_Name,upper(isnull(invoiceno,'-')) Invoiceno
        from tblVenderMaster a, tblPurchaseEntry b, tblStockTypeMaster c where a.ID=b.VendorID and b.ProductName=c.Id  {0}", condition, VendorName, ProductName);
            dt = op.GetTable4Command(qry);
        }
        else if (VendorName != "0" && ProductName == "0")
        {
            qry = string.Format(@"select distinct ROW_NUMBER() OVER(ORDER BY  a.Vender_Name) as 'SrNo', CONVERT(varchar,b.Date,103) 'Date', c.ProductType as 'Product', b.Quantity , b.Total as 'Amount', a.Vender_Name,upper(isnull(invoiceno,'-')) Invoiceno
        from tblVenderMaster a, tblPurchaseEntry b, tblStockTypeMaster c where a.ID=b.VendorID and b.ProductName=c.Id and b.VendorID={1} {0}", condition, VendorName, ProductName);
            dt = op.GetTable4Command(qry);
            }
        else
        {
            qry = string.Format(@"select distinct ROW_NUMBER() OVER(ORDER BY  a.Vender_Name) as 'SrNo', CONVERT(varchar,b.Date,103) 'Date', c.ProductType as 'Product', b.Quantity , b.Total as 'Amount', a.Vender_Name,upper(isnull(invoiceno,'-')) Invoiceno
        from tblVenderMaster a, tblPurchaseEntry b, tblStockTypeMaster c where a.ID=b.VendorID and b.ProductName=c.Id and b.ProductName={2} and b.VendorID={1} {0}", condition, VendorName, ProductName);
            dt = op.GetTable4Command(qry);
        }

        
        result = op.ConvertDataTableTojSonString(dt);
        HttpContext.Current.Session["dt1"] = dt;
        return result;
    }

    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt1"];
            createhtmlPurchaseRegister1(dtadmission, "PurchaseRegister", "Purchase Report", 0);

        }
        catch (Exception ex)
        {

            throw;
        }

    }

    public static void createhtmlPurchaseRegister1(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<Table   border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0'  style='font-size:11px width:100%; font-family:Calibri; background:white; '> <TR style='border:1px solid black;'>");
            Int32 columncount = dt.Columns.Count - MinusColumn;
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD style='border:1px solid black;' colspan='" + columncount + "'>");
                OperationClass operation = new OperationClass();
                string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

                sb.Append("<div align='center' style='colour:#ffffff; border:1px solid black;'><font size='5px'>" + CollegeName + "</font></div>");

                sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='5px'>" + HearderName + "</font></div>");



                sb.Append("</td></TR>");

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
            //if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
            //    Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));

            //FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + "/" + FileName + ".html");
            //if (ff1.Exists)
            //    ff1.Delete();
            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            //sw.WriteLine(sb);
            //sw.Close();
            //sb = null;



            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();
            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;

        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
}