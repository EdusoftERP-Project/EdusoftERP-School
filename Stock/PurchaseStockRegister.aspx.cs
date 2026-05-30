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

public partial class Reports_PurchaseStockRegister : System.Web.UI.Page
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
    public static List<BusinessEntities> GetPurchaseStockDetails(string startdate, string enddate)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass op = new OperationClass();
            
        try
        {
            string condition = "", orderClause = "";
            DataTable dta = new DataTable();
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            string date = startdate + "-" + enddate;
            HttpContext.Current.Session["date"] = date;

            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,b.date,101),'"+startdate+"')=0";
                
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,b.date,101),'"+startdate+"')<=0 and DATEDIFF(d,convert(varchar,b.date,101),'"+enddate+"')>=0";
                
            }


            string sql = string.Format(@"select distinct ROW_NUMBER() OVER(ORDER BY  a.Vender_Name) as 'SrNo', CONVERT(varchar,b.Date,103) 'Date',  c.Type, b.Quantity, a.Vender_Name
from tblVenderMaster a,tblPurchaseMaster b, tblstocktypemaster c where  Vendor_type_id=a.ID and c.ID=b.Stock_type_id {0}", condition);
            System.Data.DataTable dt = op.GetTable4Command(sql);

            HttpContext.Current.Session["studentlist"] = dt;


            
                foreach (DataRow row in dt.Rows)
                {

                    BusinessEntities bussiness = new BusinessEntities();
                   // bussiness.ID = Convert.ToInt32(row["ID"]);
                    bussiness.ClassGroup = Convert.ToString(row["Type"]);
                    bussiness.BatchCode = Convert.ToString(row["Date"]);

                    bussiness.NoofUniformSet = Convert.ToInt32(row["Quantity"]);
                    bussiness.AdditionalFeeTypeStr = Convert.ToString(row["Vender_Name"]);
                    ilist.Add(bussiness);


                }
            }
        

        catch (Exception ex)
        {
            return null;
        }
        return ilist;

    }

    [WebMethod]
    public static string CreateStudentListinHtml()
    {
        string strmsg = "Error";
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dta = (DataTable)HttpContext.Current.Session["Studentlist"];
            CreateHTMLFileStudent(dta, "StudentsList");
            strmsg = "Success";
        }
        catch (Exception es)
        {

        }
        return strmsg;
    }

    public static string CreateHTMLFileStudent(DataTable dt, string FileName)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");

            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                byte[] byt = new byte[fs.Length];
                fs.Read(byt, 0, (int)fs.Length);
                dataLogo = HexEncoding.ToString(byt);
            }
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();


            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();

            //DataView dvV = new DataView(dt);
            //DataTable dtfiler = dvV.ToTable(true, "StudentCode", "Name", "Roll_No");

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<head>");
            sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
            sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
            sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
            sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: center; }");
            sb.Append(" .bottomtopborder  { border-bottom:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
            sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left: }");
            sb.Append(" .topborder  { border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
            sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-top:solid 1px;  text-align: center; }");
            sb.Append(" .zerorightborder  { border:solid 1px; }");
            sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");
            //sb.Append("table , tr, td, thead, tbody {page-break-inside: avoid !important;}");
            //sb.Append("thead, tbody {page-break-inside: avoid; page-break-before: always;}");
            sb.Append("</style>");
            sb.Append("</head>");
            sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%; text-align:center;'>");
            sb.Append("<tr>");
            sb.Append("<td rowspan='3' style='text-align:left; width:15%; display: table-header-group;' >");
            sb.Append("<img style='width:160px;height:115px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            sb.Append("<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>" + name + "</td>");
            sb.Append("<td rowspan='3' style='text-align:left; width:15%;' ></td>");
            sb.Append("</tr>");
            sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
            sb.Append("<tr><td style='font-family:Lucida Fax; font-size:12pt; text-align:center;' >&nbsp;</td></tr>");
            sb.Append("<br/>");
            sb.Append("</table>");
            sb.Append("<center><font size='5px';family='calibri'>Purchase Stock List</font></center>");
            sb.Append("<div>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td style=' width:8%' class='rightborder'><b>Sr No.</b></td>");
            sb.Append("<td style=' width:10%' class='rightborder' ><b>Vendor Name</b></td>");
            sb.Append("<td style=' width:30%' class='rightborder'><b>Type</b></td>");
            sb.Append("<td style=' width:10%'  class='rightborder'><b>Quantity</b></td>");
            sb.Append("<td style=' width:8%' class='rightborder' ><b>Date</b></td>");
            
            sb.Append("</tr>");
            //sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
            //sb.Append("<thead>");

            //sb.Append("</thead>");

            //sb.Append("<tbody>");
            int y;
            int os = 26;

            for (y = 0; y < dt.Rows.Count; y++)
            {
                //DataView dvdetails = new DataView(dt, "StudentCode=" + Convert.ToString(dtfiler.Rows[y][0]), "", DataViewRowState.CurrentRows);
                //DataTable dtnew = dvdetails.ToTable();
                if (y >= os)
                {
                    if (y == os)
                    {
                        sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
                        sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
                        sb.Append("<tr>");
                        sb.Append("<td rowspan='3' style='text-align:left; width:15%; display: table-header-group;' >");
                        sb.Append("<img style='width:160px;height:115px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                        sb.Append("<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>" + name + "</td>");
                        sb.Append("<td rowspan='3' style='text-align:left; width:15%;' ></td>");
                        sb.Append("</tr>");
                        sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
                        sb.Append("<tr><td style='font-family:Lucida Fax; font-size:12pt; text-align:center;' >&nbsp;</td></tr>");
                        sb.Append("<br/>");
                        sb.Append("</table>");
                        sb.Append("<center><font size='5px';family='calibri'>STUDENTS LIST</font></center>");
                        sb.Append("<div>");

                        sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");

                        os = os + 26;
                        sb.Append("<tr>");
                        sb.Append("<td style=' width:8%' class='rightborder'><b>Sr No.</b></td>");
                        sb.Append("<td style=' width:10%' class='rightborder' ><b>Vendor Name</b></td>");
                        sb.Append("<td style=' width:30%' class='rightborder'><b>Type</b></td>");
                        sb.Append("<td style=' width:10%'  class='rightborder'><b>Quantity</b></td>");
                        sb.Append("<td style=' width:8%' class='rightborder' ><b>Date</b></td>");
                        sb.Append("</tr>");

                        sb.Append("<tr>");
                        sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["SrNo"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Vender_Name"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:30%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Type"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Quantity"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Date"]).ToUpper() + "</td>");
                        
                        sb.Append("</tr>");
                    }
                    if ((y + 1) == dt.Rows.Count)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["SrNo"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Vender_Name"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:30%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Type"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Quantity"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Date"]).ToUpper() + "</td>");
                        sb.Append("</tr>");
                    }
                }
                else
                {
                    sb.Append("<tr>");
                    sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["SrNo"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Vender_Name"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:30%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Type"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Quantity"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Date"]).ToUpper() + "</td>");
                    sb.Append("</tr>");
                    if (os - (y + 1) == 0)
                    {
                        sb.Append("</table>");
                        sb.Append("</div>");
                        sb.Append("</div>");
                        sb.Append("<p style='page-break-after:always'></p>");
                    }
                }
            }
            //sb.Append("</tbody>");
            if (os - (y + 1) != 0)
            {
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("</div>");
            }
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception m)
        {

        }
        return FileName + ".html";
    }

 public static string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }

}