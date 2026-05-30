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


public partial class PaymentSummaryReport : System.Web.UI.Page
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

        if (Request.QueryString["Name"] == "DailyBalanceReport")
            NormalExcelFileBirthday("0");
    }

    [WebMethod]
    public static string getpersons()
    {
        string strresult = string.Empty;

        BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();
        compliment p = new compliment();

        string result = string.Format(@"select Id,Class_Name from Enquiryclass  ");

        DataTable dt = op.GetTable4Command(result);
        result = p.ConvertDataTableTojSonString(dt);
        return result;
    }

    class compliment
    {
        public String ConvertDataTableTojSonString(DataTable dataTable)
        {
            System.Web.Script.Serialization.JavaScriptSerializer serializer =
                   new System.Web.Script.Serialization.JavaScriptSerializer();

            List<Dictionary<String, Object>> tableRows = new List<Dictionary<String, Object>>();

            Dictionary<String, Object> row;

            foreach (DataRow dr in dataTable.Rows)
            {
                row = new Dictionary<String, Object>();
                foreach (DataColumn col in dataTable.Columns)
                {
                    row.Add(col.ColumnName, Convert.ToString(dr[col]).ToUpper());
                }
                tableRows.Add(row);
            }
            return serializer.Serialize(tableRows);
        }
    }

    [WebMethod]
    public static List<BusinessEntities> GetDetails(string StartDate, string EndDate, string Product, string Acadmicyear, string client,string AccountHolder )
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string query = "", condition = ""; decimal a = 0, b = 0, c = 0, d = 0;

        DateTime Start = new DateTime();
        DateTime End = new DateTime();


        if (StartDate != "")
        {
            try
            {

                Start = DateTime.ParseExact(StartDate, "dd-MM-yyyy", CultureInfo.InvariantCulture);
                StartDate = Start.ToString("MM/dd/yyyy");
            }
            catch (FormatException)
            {

                Start = DateTime.ParseExact(StartDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                StartDate = Start.ToString("MM/dd/yyyy");
            }
        }
        if (EndDate != "")
        {
            try
            {
                End = DateTime.ParseExact(EndDate, "dd-MM-yyyy", CultureInfo.InvariantCulture);
                EndDate = End.ToString("MM/dd/yyyy");
            }
            catch (FormatException)
            {
                End = DateTime.ParseExact(EndDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                EndDate = End.ToString("MM/dd/yyyy");
            }
        }
        if (StartDate != "")
        {
            condition = "where DateDiff(D, Convert(varchar(10),A.Cheque_Date, 101), '" + StartDate + "') <= 0 and DateDiff(D, Convert(varchar(10),A.Cheque_Date, 101), '" + EndDate + "') >= 0";

        }



        if (Acadmicyear != "" && Acadmicyear != "0" && Acadmicyear != "null" && Acadmicyear.ToLower() != "select" && Acadmicyear.ToLower() != "yyy")
        {
            if (condition == "")
            { condition = condition + "Where A.Acadamic_Year='" + Acadmicyear + "'"; }
            else { condition = condition + "and A.Acadamic_Year='" + Acadmicyear + "'"; }

        }
        if (AccountHolder != "" && AccountHolder != "0" && AccountHolder != "null" && AccountHolder.ToLower() != "select" && AccountHolder.ToLower() != "yyy")
        {
            if (condition == "")
            { condition = condition + "Where e.For_College_School= '" + AccountHolder + "'"; }
            else { condition = condition + "and e.For_College_School='" + AccountHolder + "'"; }

        }
        string[] paramName = { "@query" };
        object[] paramValue ={condition};      
        DataTable abc = operation.Arvind_Returndt("Sp_PaymentSummaryReport", paramName, paramValue);
       // query = Convert.ToString(abc.Rows[0]["msg"]);

        DataTable dt = abc;
        HttpContext.Current.Session["dt"] = dt;
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow rr in dt.Rows)
            {
                BusinessEntities bs = new BusinessEntities();
                bs.ID = Convert.ToInt32(rr["Bill_Id"]);
                bs.Bill_Invoice_No = Convert.ToString(rr["Bill_Invoice_No"]);
                bs.Name = Convert.ToString(rr["CompanyIncome_Name"]);
                bs.Particulars = Convert.ToString(rr["Particulars"]);
                bs.Name1 = Convert.ToString(rr["Expenditure_Name"]);
                bs.NativeAddress = Convert.ToString(rr["AmountToPay"]);
                bs.Date = Convert.ToString(rr["Date"]);
                bs.AccountId = Convert.ToInt32(rr["Pay_ID"]);
                bs.Expenditure_Type = Convert.ToString(rr["Is_Cheque_Cash"]);
                bs.FaxNo = Convert.ToString(rr["Paid_Amount"]);
                //bs.TotalFee_b = Convert.ToDecimal(rr[" Balance_Amount"]);
                bs.NewAmount = Convert.ToDecimal(rr["TDS"]);
                bs.NEWAmount = Convert.ToDecimal(rr["Concession"]);
                bs.Acadmicyear = Convert.ToString(rr["acadmicyear"]);
               
                
                
               
                
                
                ilist.Add(bs);
            }
        }
        
        CreateHtmlBalance(dt, "DailyBalanceReport", StartDate, EndDate);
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
            sb.Append("<td>Date</td>");
            sb.Append("<td>Pay ID</td>"); 
            sb.Append("<td>Sale / Invoice NO</td>");
            sb.Append("<td>Client Name</td>");
            sb.Append("<td>Product</td>");
            sb.Append("<td>Pay Mode</td>");
            sb.Append("<td>Recieved Amount</td>");
            sb.Append("<td>Time</td>");
            sb.Append("<td>	Financial Year</td>");
        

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
                    if (i <=8)
                    {
                        sb.Append("<Td style='border:1px solid black;' align='left'>"); 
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
                   
                    
                }
                sb.Append("</TR>");
            }
           
            sb.Append("<TR'>");
            sb.Append("<td colspan='2' style='text-align:center;'>UPI : " + billamount.ToString("F2") + " </td>");
            
            sb.Append("<td colspan='2' style='text-align:center;'>DD : " + CGST.ToString("F2") + "</td>");
           
            sb.Append("<td colspan='2' style='text-align:center;'>CASH : " + SGST.ToString("F2") + "</td>");
           
            sb.Append("<td colspan='2' style='text-align:center;'>CHEQUE : " + AmountToPay.ToString("F2") + "</td>");
            
            sb.Append("<td colspan='2' style='text-align:center;'>TOTAL : " + tds.ToString("F2") + "</td>");
        
            
                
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
            //throw;
        }
    }
  
    


    [WebMethod]
    public static string Getsection()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();

        System.Data.DataTable dt = new System.Data.DataTable();
        //string qry = string.Format(@"select id, PettyCashType from tbl_PettyCashEntry where Acadamic_Year={0} ", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        string qry = string.Format(@"select  AccountHolderName as id,PettyCashType from tbl_PettyCashEntry where Acadamic_Year={0}  order by id ASC;", Convert.ToInt32(HttpContext.Current.Session["Year"]));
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