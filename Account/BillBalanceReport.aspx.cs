using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Globalization;
using System.IO;
using System.Text;

public partial class Account_BillBalanceReport : System.Web.UI.Page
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
            //   string Sname = myCookie["Sname"].ToString();
            //       string trust = myCookie["trust"].ToString();


            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["UserID"] = UI;
            HttpContext.Current.Session["Name"] = Name;
            HttpContext.Current.Session["GroupID"] = GroupID;
            HttpContext.Current.Session["GroupName"] = GroupName;
            HttpContext.Current.Session["Year"] = Year;
            //      HttpContext.Current.Session["Sname"] = Sname;
            //   HttpContext.Current.Session["trust"] = trust;
        }
    }

    [WebMethod]
    public static void createhtml(string dtsb, string FileName, string HearderName)
    {
        try
        {
            OperationClass operation = new OperationClass();
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            sb.Append("<div align='center' style='width:100%; font-size:21px; font-weight:bold; font-family:book-antiqua;'>" + SchoolName + "</div>");
            sb.Append("<div align='center' style='width:100%; font-size:15px; font-weight:bold; font-family:book-antiqua;'>" + Address + "</div>");
            sb.Append("<div align='center' style='width:100%;font-weight:bold; font-family:book-antiqua; color:red'><font size='3px'>" + HearderName + " : " + DateTime.Now.ToString("dd/MM/yyyy") + "</font></div>");
            sb.Append("<tr>");
            sb.Append(dtsb);
            sb.Append("</tr>");
            sb.Append("</Table>");
            sb.Append("</font>");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception m)
        {

        }
    }


    [WebMethod]
    public static void createExcel(string dtsb, string FileName, string HearderName)
    {
        try
        {
            OperationClass operation = new OperationClass();
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            sb.Append("<div align='center' style='width:100%; font-size:21px; font-weight:bold; font-family:book-antiqua;'>" + SchoolName + "</div>");
            sb.Append("<div align='center' style='width:100%; font-size:15px; font-weight:bold; font-family:book-antiqua;'>" + Address + "</div>");
            sb.Append("<div align='center' style='width:100%;font-weight:bold; font-family:book-antiqua; color:red'><font size='3px'>" + HearderName + " : " + DateTime.Now.ToString("dd/MM/yyyy") + "</font></div>");
            //sb.Append("<tr>");
            sb.Append(dtsb);
            //sb.Append("</tr>");
            sb.Append("</table>");
            sb.Append("</font></body></html>");

            // Save to file
            string folderPath = HttpContext.Current.Server.MapPath("../reportfiles/");
            string fullPath = Path.Combine(folderPath, FileName + ".xls");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            File.WriteAllText(fullPath, sb.ToString(), Encoding.UTF8);
        }
        catch (Exception ex)
        {
            File.WriteAllText(HttpContext.Current.Server.MapPath("~/reportfiles/error_excel_log.txt"), ex.ToString());
            throw new Exception("Error while generating Excel file.");
        }
    }
    [WebMethod]
    public static List<BusinessEntities> GetDetails(string StartDate, string EndDate)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string query = "",condition="";

        DateTime Start = new DateTime();
        DateTime End = new DateTime();

        Start = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        StartDate = Start.ToString("MM/dd/yyyy");

        End = DateTime.ParseExact(EndDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        EndDate = End.ToString("MM/dd/yyyy");


        condition = "and DateDiff(D,Convert(varchar(10),Date,101),'" + StartDate + "')<=0 and DateDiff(D,Convert(varchar(10),Date,101),'" + EndDate + "')>=0";

        query = string.Format(@"Select distinct a.Bill_id,Convert(varchar(10),Date,103)Date,b.CompanyExpense_Name,Bill_Invoice_No,a.Expenditure_Code,Particulars,AmountToPay,
isnull(Paid_Amount,0)Paid_Amount,Balance_Amount from tblBillEntry a,tblCompanyExpenseMaster b,tblExpenditureMaster c
where is_billPaid_Unpaid=0 and a.Company_Expense_code=b.CompanyExpense_code {0}", condition);

        DataTable dt = operation.GetTable4Command(query);

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow rr in dt.Rows)
            {
                BusinessEntities bs = new BusinessEntities();
                bs.ID = Convert.ToInt32(rr["Bill_id"]);
                bs.Date = Convert.ToString(rr["Date"]);
                bs.Name = Convert.ToString(rr["CompanyExpense_Name"]);
                bs.Bill_Invoice_No = Convert.ToString(rr["Bill_Invoice_No"]);
                bs.Expenditure_Type = Convert.ToString(rr["Expenditure_Code"]);
                bs.Particulars = Convert.ToString(rr["Particulars"]);
                bs.TotalFee = Convert.ToDecimal(rr["AmountToPay"]);
                bs.PaidFee = Convert.ToDecimal(rr["Paid_Amount"]);
                bs.BalanceFee = Convert.ToDecimal(rr["Balance_Amount"]);

                ilist.Add(bs);
            }
        }
        StartDate = Start.ToString("dd/MM/yyyy");
        EndDate = End.ToString("dd/MM/yyyy");
        CreateHtmlBalance(dt, "BalanceReport", StartDate,EndDate);
        return ilist;
    }


    public static void CreateHtmlBalance(DataTable dt, string FileName, string StartDate,string EndDate)
    {
        try
        {
            OperationClass operation = new OperationClass();

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();

            string schoolName = string.Format(@"select upper(companyname) companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();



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
            sb.Append("</style>");
            sb.Append("</head>");

            sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");

            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td rowspan='3' style='text-align:left; width:15%;' >");
            sb.Append("<img style='width:90px;height:95px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/th.jpg")) + "\"/></td>");
            sb.Append("<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>" + name + "</td>");
            sb.Append("</tr>");
            sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
            sb.Append("<tr><td style='font-family:Lucida Fax; font-size:14pt; text-align:center; font-weight:bold;'  > BILL BALANCE REPORT <br> " + StartDate + " - " + EndDate + "</td></tr>");
           // sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >StartDate " + StartDate + " EndDate " + EndDate + "</td></tr>");
            sb.Append("</table>");
            //sb.Append(StartDate + "-" + EndDate);

            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:10.0pt; font-family:Lucida Fax; width:100%;' border='1'>");
            sb.Append("<tr STYLE='font-weight:bold;text-align:center;'>");
            sb.Append("<td>Sr NO</td>");
            sb.Append("<td>BILL SERIAL NO</td>");
            sb.Append("<td>BILL DATE</td>");
            sb.Append("<td>COMPANY NAME</td>");
            sb.Append("<td>BILL/INVOICE NO</td>");
            sb.Append("<td>EXPENDITURE TYPE</td>");
            sb.Append("<td>PARTICULAR</td>");
            sb.Append("<td>BILL AMOUNT</td>");
            sb.Append("<td>PAID AMOUNT</td>");
            sb.Append("<td>BALANCE AMOUNT</td>"); 
            sb.Append("</tr>");

            int sr = 0;
            decimal total=0, paid=0, balance = 0; //6
            foreach (DataRow row in dt.Rows)
            {
                sr++;
                int i;
                //Write in new row 
                sb.Append("<TR>");
                sb.Append("<td>"+sr+"</td>"); 
                for ( i = 0; i < dt.Columns.Count; i++)
                {
                    if (i==4)
                    {
                        string ExpenditureType = row[i].ToString();
                        string[] authorsList = ExpenditureType.Split (new Char [] {','} );

                        sb.Append("<Td style='border:1px solid black;'>");
                        for (var j = 1; j < authorsList.Length; j++)
                        {
                           sb.Append(authorsList[j] + "<br/>");
                           //sb.Append(authorsList[j].ToString());
                        }
                    }

                    if (i != 4)
                    {
                        sb.Append("<Td style='border:1px solid black;'>");
                        sb.Append(row[i].ToString());
                    }
                    sb.Append("</Td>");

                    if (i == 6)
                    {
                        total += Convert.ToDecimal(row[i]);
                    }
                    else if (i == 7)
                    {
                        paid += Convert.ToDecimal(row[i]);
                    }
                    else if (i == 8)
                    {
                        balance += Convert.ToDecimal(row[i]);
                    }

                }
                sb.Append("</TR>");
            }

            sb.Append("<TR'>");
            sb.Append("<td colspan='7' style='text-align:right;'>TOTAL</td>");
            sb.Append("<td>" + total + "</td>");
            sb.Append("<td>" + paid + "</td>");
            sb.Append("<td>" + balance + "</td>"); 
            sb.Append("</TR>");

            sb.Append("</table>");
            sb.Append("</div>");
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }

        }
        catch (Exception acc)
        { 
        }
    }


}