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


public partial class BillPaidandUnpaid : System.Web.UI.Page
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

        if (Request.QueryString["Name"] == "SALE BALANCE REPORT")
            NormalExcelFileBirthday("0");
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
    public static List<BusinessEntities> GetDetails(string StartDate, string EndDate, string AccountHolder, string status, string Acadmicyear)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string query = "", condition = "", a = "", condition1 = "", condition2 = "";

        DateTime Start = new DateTime();
        DateTime End = new DateTime();

        string s = operation.ExecuteScalar4Command(string.Format("select AccountNo from tbl_AccountBankAccount  where id={0}", AccountHolder));
     

        Start = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        StartDate = Start.ToString("MM/dd/yyyy");

        End = DateTime.ParseExact(EndDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        EndDate = End.ToString("MM/dd/yyyy");

        condition = "where DateDiff(D, Convert(varchar(10), a.Date, 101), '" + StartDate + "') <= 0 and DateDiff(D, Convert(varchar(10), a.Date, 101), '" + EndDate + "') >= 0";


      
        if (AccountHolder != "0")
        {
            condition = condition+ " AND h.AccountNo= '"+s+"'";
        }
        if (status != "0" && status=="1")
        {
            condition = condition + "AND a.is_billPaid_Unpaid=1 ";
        }
        if (status != "0" && status == "2")
        {
            condition = condition + "AND a.is_billPaid_Unpaid=0 ";
        }

        if (Acadmicyear != "" && Acadmicyear != "0" && Acadmicyear != "null" && Acadmicyear.ToLower() != "select" && Acadmicyear.ToLower() != "yyy")
        {
            condition = condition + "and a.Acadamic_Year='" + Acadmicyear + "'";
        }



        string[] paramName = { "@query" };
        object[] paramValue = { condition };
        DataTable abc = operation.Arvind_Returndt("Sp_SalePaidUnpaidReport", paramName, paramValue);
        DataTable dt = abc;
        HttpContext.Current.Session["dt"] = dt;
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow rr in dt.Rows)
            {
                BusinessEntities bs = new BusinessEntities();
                bs.ID = Convert.ToInt32(rr["Bill_id"]);
                bs.Date = Convert.ToString(rr["Date"]);
                bs.Name = Convert.ToString(rr["CompanyIncome_Name"]);
                bs.Bill_Invoice_No = Convert.ToString(rr["Bill_Invoice_No"]);
                bs.Expenditure_Type = Convert.ToString(rr["Income_Type"]);
                bs.Particulars = Convert.ToString(rr["Product_Service"]);
                bs.ContactNo1 = Convert.ToString(rr["billamount"]);
                bs.ContactNo2 = Convert.ToString(rr["CGST"]);
                bs.ProjectName = Convert.ToString(rr["SGST"]);
                bs.MotherName = Convert.ToString(rr["AmountToPay"]);
                bs.Sector_Name = Convert.ToString(rr["tds"] == "0" ? "0.00" : rr["tds"]);
                bs.state = Convert.ToString(rr["Concession"]);
                bs.FaxNo = Convert.ToString(rr["Paid_Amount"]);
                bs.FatherMobile = Convert.ToString(rr["Balance_Amount"]);
                bs.Acadmicyear = Convert.ToString(rr["Acadamic_Year"]);

                ilist.Add(bs);
            }
        }
        StartDate = Start.ToString("dd/MM/yyyy");
        EndDate = End.ToString("dd/MM/yyyy");
        CreateHtmlBalance(dt, "BalanceReport", StartDate, EndDate);
        return ilist;
    }


    public static void CreateHtmlBalance(DataTable dt, string FileName, string StartDate, string EndDate)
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

            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:105%;'>");
            sb.Append("<tr>");
            sb.Append("<td rowspan='3' style='text-align:left; width:15%;' >");
          //  sb.Append("<img style='width:90px;height:95px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/logo1.gif")) + "\"/></td>");
            sb.Append("<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>" + name + "</td>");
            sb.Append("</tr>");
            sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
            sb.Append("<tr><td style='font-family:Lucida Fax; font-size:14pt; text-align:center; font-weight:bold;'  > SALE BALANCE REPORT <br> " + StartDate + " - " + EndDate + "</td></tr>");
            // sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >StartDate " + StartDate + " EndDate " + EndDate + "</td></tr>");
            sb.Append("</table>");
            //sb.Append(StartDate + "-" + EndDate);

            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:8.0pt; font-family:Lucida Fax; width:100%;' border='1'>");
            sb.Append("<tr STYLE='font-weight:bold;text-align:center;'>");
            sb.Append("<td>Sr NO</td>");
            sb.Append("<td>SALE SERIAL NO</td>");
            sb.Append("<td>SALE DATE</td>");
            sb.Append("<td>COMPANY NAME</td>");
            sb.Append("<td>SALE/INVOICE NO</td>");
            sb.Append("<td>EXPENDITURE TYPE</td>");
            sb.Append("<td>PARTICULAR</td>");
            sb.Append("<td>TOTAL SALE</td>");
            sb.Append("<td>CGST</td>");
            sb.Append("<td>SGST</td>");
            sb.Append("<td>SALE AMOUNT</td>");
            sb.Append("<td>TDS</td>");
            sb.Append("<td>CONSESION</td>");
            sb.Append("<td>PAID AMOUNT</td>");
            sb.Append("<td>BALANCE AMOUNT</td>");
            sb.Append("<td>Financial Year</td>");

            sb.Append("</tr>");

            int sr = 0;
            decimal billamount = 0,  CGST=0, SGST=0,  AmountToPay=0, tds=0,  Concession=0, Paid_Amount=0,  Balance_Amount=0;  //6
            foreach (DataRow row in dt.Rows)
            {
                sr++;
                //Write in new row 
                sb.Append("<TR>");
                sb.Append("<td>" + sr + "</td>");
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    if (i >=6)
                    {
                        sb.Append("<Td style='border:1px solid black;' align='right'>"); 
                        sb.Append(row[i].ToString());
                        sb.Append("</Td>");
                    }
                    else { 
                    sb.Append("<Td style='border:1px solid black;' align:'left;'>");
                    sb.Append(row[i].ToString());
                    sb.Append("</Td>");
                    }

                    if (i == 6)
                    {
                        billamount += Convert.ToDecimal(row[i]);
                    }
                    else if (i == 7)
                    {
                        CGST += Convert.ToDecimal(row[i]);
                    }
                    else if (i == 8)
                    {
                        SGST += Convert.ToDecimal(row[i]);
                    }
                    else if (i == 9)
                    {
                        AmountToPay += Convert.ToDecimal(row[i]);
                    }
                    else if (i == 10)
                    {
                        tds += Convert.ToDecimal(row[i]);
                    }
                    else if (i == 11)
                    {
                        Concession += Convert.ToDecimal(row[i]);
                    }
                    else if (i == 12)
                    {
                        Paid_Amount += Convert.ToDecimal(row[i]);
                    }
                    else if (i == 13)
                    {
                        if(Convert.ToDecimal(row[i]) > 0)
                        {
                            Balance_Amount += Convert.ToDecimal(row[i]);
                        }
                        
                    }
                    
                }
                sb.Append("</TR>");
            }
           
            sb.Append("<TR'>");
            sb.Append("<td colspan='7' style='text-align:right;'>TOTAL</td>");
            sb.Append("<td align='right'>" + billamount.ToString("F2") + "</td>");
            sb.Append("<td align='right'>" + CGST.ToString("F2") + "</td>");
            sb.Append("<td align='right'>" + SGST.ToString("F2") + "</td>");
            sb.Append("<td align='right'>" + AmountToPay.ToString("F2") + "</td>");
            sb.Append("<td align='right'>" + tds.ToString("F2") + "</td>");
            sb.Append("<td align='right'>" + Concession.ToString("F2") + "</td>");
            sb.Append("<td align='right'>" + Paid_Amount.ToString("F2") + "</td>");
            sb.Append("<td align='right'>" + Balance_Amount.ToString("F2") + "</td>");
            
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

    [WebMethod]
    public static string Getsection()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();

        System.Data.DataTable dt = new System.Data.DataTable();
        string qry = string.Format(@"select id, PettyCashType from tbl_PettyCashEntry where Acadamic_Year={0} ", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string GetAcadmicyear()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        string qry = string.Format(@"select CompanyCode,acadmicyear from tblcompanymaster ORDER BY CompanyCode;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    private void NormalExcelFileBirthday(string MinusColumn)
    {
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            string date = (string)HttpContext.Current.Session["date"];
            //int decimalPlaces = 2;
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='width:100%; font-family:algerian;font-size:20px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='color:blue;width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + DateTime.Today.ToString("dd/MM/yyyy") + "</div>");
                //context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'>Academic Year:-" + Acadmicyear + "</div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                decimal Total = 0;
                if (dt.Rows.Count <= 65536)
                {
                   
                    int ColumnNo = dt.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);


                    context.Response.Write("<td style=' width:5%' class='rightborder' align='center'><b>Sr NO</b></td>");
                    context.Response.Write("<td style=' width:10%' class='rightborder' align='center'><b>SALE SERIAL NO</b></td>");
                    context.Response.Write("<td style=' width:5%' class='rightborder'  align='center'><b>SALE DATE</b></td>");
                    context.Response.Write("<td style=' width:20%' class='rightborder' align='center'><b>COMPANY NAME</b></td>");
                    context.Response.Write("<td style=' width:10%'  class='rightborder' align='center'><b>SALE/INVOICE NO</b></td>");
                    context.Response.Write("<td style=' width:5%' class='rightborder'  align='center'><b>EXPENDITURE TYPE</b></td>");
                    context.Response.Write("<td style=' width:5%' class='rightborder' align='center'><b>PARTICULAR</b></td>");
                    context.Response.Write("<td style=' width:5%' class='rightborder' align='center'><b>TOTAL SALE</b></td>");
                    context.Response.Write("<td style=' width:5%' class='rightborder' align='center'><b>CGST</b></td>");
                    context.Response.Write("<td style=' width:5%' class='rightborder' align='center'><b>SGST</b></td>");
                    context.Response.Write("<td style=' width:5%' class='rightborder'  align='center'><b>SALE AMOUNT</b></td>");
                    context.Response.Write("<td style=' width:5%' class='rightborder'  align='center'><b>TDS</b></td>");
                    context.Response.Write("<td style=' width:5%' class='rightborder'  align='center'><b>CONSESION</b></td>");
                    context.Response.Write("<td style=' width:20%' class='rightborder' align='center'><b>PAID AMOUNT</b></td>");
                    context.Response.Write("<td style=' width:10%'  class='rightborder' align='center'><b>BALANCE AMOUNT</b></td>");
                    context.Response.Write("<td style=' width:10%'  class='rightborder' align='center'><b>Financial Year</b></td>");


                    context.Response.Write("</TR>");
                    int sr = 0;
                    
                    decimal billamount = 0, CGST = 0, SGST = 0, AmountToPay = 0, tds = 0, Concession = 0, Paid_Amount = 0, Balance_Amount = 0;//6
                    foreach (DataRow row in dt.Rows)
                    {
                        sr++;
                        //Write in new row 
                        context.Response.Write("<TR>");
                        context.Response.Write("<td>" + sr + "</td>");
                        for (int i = 0; i < dt.Columns.Count; i++)
                        {
                            context.Response.Write("<Td style='border:1px solid black;'>");
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");

                            if (i == 6)
                            {
                               
                                billamount += Convert.ToDecimal(row[i]);
                            }
                            else if (i == 7)
                            {
                                CGST += Convert.ToDecimal(row[i]);
                            }
                            else if (i == 8)
                            {
                                SGST += Convert.ToDecimal(row[i]);
                            }
                            else if (i == 9)
                            {
                                AmountToPay += Convert.ToDecimal(row[i]);
                            }
                            else if (i == 10)
                            {
                                tds += Convert.ToDecimal(row[i]);
                            }
                            else if (i == 11)
                            {
                                Concession += Convert.ToDecimal(row[i]);
                            }
                            else if (i == 12)
                            {
                                Paid_Amount += Convert.ToDecimal(row[i]);
                            }
                            else if (i == 13)
                            {
                                if (Convert.ToDecimal(row[i]) > 0)
                                {
                                    Balance_Amount += Convert.ToDecimal(row[i]);
                                }

                            }
                       
                        }
                       
                        context.Response.Write("</TR>");
                    }
                    context.Response.Write("<TR>");
                    context.Response.Write("<td colspan='7'  style=' width:10%'  class='rightborder' align='Right'><b>Total</b></td>");
                    context.Response.Write("<td style='align='right';>" + billamount.ToString("F2") + "</td>");
                    context.Response.Write("<td style='align='right';>" + CGST.ToString("F2") + "</td>");
                    context.Response.Write("<td style='align='right';>" + SGST.ToString("F2") + "</td>");
                    context.Response.Write("<td style='align='right';>" + AmountToPay.ToString("F2") + "</td>");
                    context.Response.Write("<td style='align='right';>" + tds.ToString("F2") + "</td>");
                    context.Response.Write("<td style='align='right';>" + Concession.ToString("F2") + "</td>");
                    context.Response.Write("<td style='align='right';>" + Paid_Amount.ToString("F2") + "</td>");
                    context.Response.Write("<td style='align='right';>" + Balance_Amount.ToString("F2") + "</td>");
                    context.Response.Write("</TR>");
                }

                context.Response.Write("</Table>");
                context.Response.Write("</font>");
                context.Response.Flush();
                context.Response.End();
            }
        }
        catch (Exception ex)
        {

        }
    }



}