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

public partial class Stock_VendorList : System.Web.UI.Page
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
    public static string DisplayData(string VendorName)
    {
        string qry = "";
        string result = "";
     //   string condition = "";
        OperationClass op = new OperationClass();
        DataTable dt = new DataTable();

        //DateTime datestart = new DateTime();
        //DateTime dateend = new DateTime();
        //string date = StartDate + "-" + EndDate;
        //HttpContext.Current.Session["date"] = date;

        if (VendorName == "1")
        {
            qry = string.Format(@"select ID,Vender_Name,Address,Email,Purpose,contact from tblVenderMaster");
            dt = op.GetTable4Command(qry);
            result = op.ConvertDataTableTojSonString(dt);
            HttpContext.Current.Session["dt1"] = dt;
            //datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //StartDate = datestart.ToString("MM/dd/yyyy");
            //condition = condition + " and  DATEDIFF(d,convert(varchar,b.Date,101),'" + StartDate + "')=0";

        }
        else 
        {
            qry = string.Format(@"select ID,Vender_Name,Address,Email,contact,Purpose from tblVenderMaster where id='{0}'", VendorName);
            dt = op.GetTable4Command(qry);
            result = op.ConvertDataTableTojSonString(dt);
            HttpContext.Current.Session["dt1"] = dt;
        }

//        qry = string.Format(@"select distinct ROW_NUMBER() OVER(ORDER BY  a.Vender_Name) as 'SrNo', CONVERT(varchar,b.Date,103) 'Date', c.ProductType, b.Quantity , b.Total, a.Vender_Name
//        from tblVenderMaster a, tblPurchaseEntry b, tblStockTypeMaster c where a.ID=b.VendorID and b.ProductName=c.Id and b.ProductName={2} and b.VendorID={1} {0}", condition, VendorName, ProductName);
//        dt = op.GetTable4Command(qry);
//        result = op.ConvertDataTableTojSonString(dt);
//        HttpContext.Current.Session["dt1"] = dt;
        return result;
    }


    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt1"];
            createhtmlPurchaseRegister1(dtadmission, "VendorList", "Vendor List", 0);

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
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR style='border:1px solid black;'>");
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
    public static List<BusinessEntities> GetVenodrList()
    {
        List<BusinessEntities> ilist1 = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();

        try
        {
            string sql = string.Format(@"select  distinct Vender_Name, convert(varchar,Date,103)'Date', Contact, Email, Address, Purpose from tblVenderMaster where Academic_year={0} ", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = operation.GetTable4Command(sql);
            HttpContext.Current.Session["store"] = dt;
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.SurName = Convert.ToString(row["Vender_Name"]);
                    bussiness.Subject = Convert.ToString(row["Date"]);
                    bussiness.Tele_No = Convert.ToString(row["Contact"]);
                    bussiness.Access = Convert.ToString(row["Email"]);
                    bussiness.Address = Convert.ToString(row["Address"]);
                    bussiness.result = Convert.ToString(row["Purpose"]);
                    ilist1.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ilist1;
    }




    //[WebMethod]
    //public static string ViewDetails()
    //{
    //    try
    //    {
    //        displayreports a = new displayreports();
    //        DataTable dt1 = (DataTable)HttpContext.Current.Session["store"];
    //        a.viewfile(dt1, "VendorList", "Vendor List", 0);
    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //    return "success";
    //}
    //class displayreports
    //{
    //    public void viewfile(DataTable dt1, string FileName, string HeaderName, Int32 MinusColumn)
    //    {
    //        string startdate = Convert.ToString(HttpContext.Current.Session["vendorstartdate"]);
    //        string enddate = Convert.ToString(HttpContext.Current.Session["vendorenddate"]);
    //        try
    //        {
    //            StringBuilder sb = new StringBuilder();
    //            Int32 columncount = dt1.Columns.Count - MinusColumn;
    //            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
    //            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
    //            sb.Append("<Table border='1' BgColor:'#ffffff'; BorderColor:'#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0px; font-family:Calibri;background:white; margin:0px auto;'><TR> ");
    //            if (dt1.Rows.Count <= 65538)
    //            {
    //                sb.Append("<TD colspan='" + dt1.Columns.Count + "'>");
    //                OperationClass op = new OperationClass();
    //                string schoolname = string.Format(@"select * from tblcompanymaster where isselected=1");
    //                DataTable dt = op.GetTable4Command(schoolname);
    //                sb.Append("<div align='center' style='width:800px;'><font size='6px'><b>" + Convert.ToString(dt.Rows[0]["CompanyName"]) + "</b></font></div>");
    //                sb.Append("<div align='center' style='width:800px'><font size='4px'>" + Convert.ToString(dt.Rows[0]["address"]) + "</div>");
    //                sb.Append("</TD></TR>");
    //                sb.Append("<TR><td align='center' style='width:800px' colspan='" + dt1.Columns.Count + "'><font size='4px'>Vendor List From <b>" + startdate + "</b> To <b>" + enddate + "</b></td></TR><TR>");
    //                for (Int32 z = 0; z < columncount; z++)
    //                {

    //                    sb.Append("<Td align='center' style='font-weight:bold;font-size:18px'>");
    //                    sb.Append("<B>");

    //                    sb.Append(dt1.Columns[z].ColumnName);
    //                    sb.Append("</B>");
    //                    sb.Append("</Td>");
    //                }
    //                sb.Append("</TR>");

    //                foreach (DataRow row in dt1.Rows)
    //                {
    //                    //Write in new row 
    //                    sb.Append("<TR>");
    //                    for (int i = 0; i <= columncount - 1; i++)
    //                    {
    //                        sb.Append("<Td align='left' style='font-size:16px'>");
    //                        sb.Append("&emsp;&emsp;" + row[i].ToString() == "" ? "-" : row[i].ToString());
    //                        sb.Append("</Td>");
    //                    }
    //                    sb.Append("</TR>");
    //                }
    //            }
    //            sb.Append("</Table>");
    //            sb.Append("</font>");

    //            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
    //                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

    //            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
    //            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
    //            if (ff.Exists)
    //                ff.Delete();
    //            if (ff1.Exists)
    //                ff1.Delete();

    //            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
    //            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
    //            sw.WriteLine(sb);
    //            sw.Close();

    //            sw1.WriteLine(sb);
    //            sw1.Close();
    //            sb = null;
    //        }
    //        catch (Exception)
    //        {
    //        }
    //    }
    //}

}