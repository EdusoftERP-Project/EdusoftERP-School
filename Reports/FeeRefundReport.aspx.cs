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
using System.Collections.Generic;
using System.Web.Services;
using System.Globalization;
using System.Text;
using System.IO;

public partial class Reports_FeeRefundReport : System.Web.UI.Page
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

        if (Request.QueryString["Name"] == "Fee Refund Report")
        {
            NormalExcelFileCollection("0");
        }        
    }    
    [WebMethod]
    public static List<BusinessEntities> GetRefundAmountDetails(string startdate, string enddate, string batchcode, string ClassID, string Division,  string acadmicyear)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            #region
            //            string condition = "", orderClause = "";
            //            DateTime datestart = new DateTime();
            //            DateTime dateend = new DateTime();
            //            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            //            {
            //                condition += "and b.Batch_Code='" + batchcode + "'";
            //            }
            //            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select" && ClassID.ToLower() != "yyy")
            //            {
            //                condition += "and b.Class_Name='" + ClassID + "'";
            //            }
            //            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select" && Division.ToLower() != "yyy")
            //            {
            //                condition += "and lower(b.division)='" + Division + "'";
            //            }
            //            if (acadmicyear != "" && acadmicyear != "0" && acadmicyear != "null" && acadmicyear.ToLower() != "select" && acadmicyear.ToLower() != "yyy")
            //            {
            //                condition += "and b.acadmic_year='" + acadmicyear + "'";
            //            }
            //            if (startdate != "" && enddate == "")
            //            {

            //                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //                startdate = datestart.ToString("MM/dd/yyyy");

            //                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";

            //                orderClause = " order by a.created_on asc";
            //            }
            //            if (startdate != "" && enddate != "")
            //            {

            //                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //                startdate = datestart.ToString("MM/dd/yyyy");


            //                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //                enddate = dateend.ToString("MM/dd/yyyy");

            //                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + enddate + "')>=0";

            //                orderClause = " order by a.created_on asc";
            //            }

            //            //GET TRANSFER & CANCELLATION REFUND AMOUNT DETAILS
            //            DataTable dtTFCF = operation.GetTable4Command(
            //            string.Format(@"SELECT  b.receipt_no 'Receipt No',convert(varchar,a.Created_On,103) 'Date', b.Applicant_type 'Student Code',
            //surname+' '+name+' '+father_name as 'Name',b.Batch_Code,B.Class_Name,
            //b.Division,fee_refund 'Amount',
            //case when  paymentmode=2 then 'Cheque / '+b.Cheque_DD_No 
            //when  paymentmode=3  and b.Cheque_DD_No is not null then 'Online /'+b.Cheque_DD_No 
            //when  paymentmode=4 then 'DD /'+b.Cheque_DD_No  
            //when  paymentmode=5 then 'UPI /'+b.Cheque_DD_No   
            //when  paymentmode=3 and b.Cheque_DD_No  is null then 'Online' 
            //else Convert(varchar(25),'Cash') 
            //end 'Payment Mode',
            //paymentmode as paymode, a.Reason_Cancellation, Upper(f.UserName) as 'UserName'
            //FROM tbladmissioncancellationdetails a,tbladmissionfeemaster b,tblbatchmaster c
            // ,tblusermaster f
            //WHERE  c.batchcode=b.batch_code  and  b.Acadmic_Year=c.Acadmic_Year  and  
            //b.class_name=c.batch_for and a.Acadmic_Year=c.Acadmic_Year and a.Created_By = f.UserId 
            //and isnull(fee_refund,0) !='0.00'  and Upper(b.Applicant_type)!='NEW'
            //and a.Applicant_type=b.Applicant_type {0} {1}", condition, orderClause));


            //DataTable data = dtTFCF.DefaultView.ToTable(true, "Sr", "Student Code", "Name", "Roll No", "Std", "Receipt No", "Fee Type", "Date", "payment", "Amount", "paymode");
            #endregion
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();            
            string BatchCodeList = string.Join(",", batchCodes);
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            startdate = datestart.ToString("MM/dd/yyyy");
            dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            enddate = dateend.ToString("MM/dd/yyyy");
            bool is_procedure = true;
            Hashtable ht = new Hashtable();
            ht.Add("@startdate", startdate);
            ht.Add("@enddate", enddate);
            //ht.Add("@batchcode", batchcode);
            ht.Add("@batchcode", BatchCodeList);
            ht.Add("@ClassID", ClassID);
            ht.Add("@Division", Division);
            ht.Add("@acadmicyear", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtTFCF = operation.SPFetchDatatable("Arvind_GetFeeRefundData", ht, is_procedure);                        
            HttpContext.Current.Session["FeeRefundReport"] = dtTFCF;
            HttpContext.Current.Session["sdate"] = startdate;
            HttpContext.Current.Session["edate"] = enddate;
            decimal Cash = 0, Cheque = 0, Online = 0, DD = 0, Card = 0;
            if (dtTFCF.Rows.Count > 0)
            {
                decimal totalAmount = 0;
                foreach (DataRow rr in dtTFCF.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Date = Convert.ToString(rr["date"]);                   
                    bussiness.ReceiptNo = Convert.ToInt16(rr["Receipt No"]);
                    bussiness.StudentCode = Convert.ToString(rr["Student Code"]);
                    bussiness.Name = Convert.ToString(rr["Name"]);                    
                    bussiness.BatchCode = Convert.ToString(rr["Batch_Code"]);
                    bussiness.strClass = Convert.ToString(rr["Class_Name"]);
                    bussiness.Division = Convert.ToString(rr["Division"]).ToUpper();

                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(rr["Amount"]) == "" ? "0.00" : rr["Amount"]);
                    totalAmount += Convert.ToDecimal(Convert.ToString(rr["Amount"]) == "" ? "0.00" : rr["Amount"]);
                    bussiness.TotalFee = totalAmount;
                    
                    bussiness.TransMode = Convert.ToString(rr["Payment Mode"]).ToUpper();

                    bussiness.Caste = Convert.ToString(rr["Reason_Cancellation"] ==null ? "-" : rr["Reason_Cancellation"]).ToUpper();
                    bussiness.UserName = Convert.ToString(rr["UserName"]);

                    //if (Convert.ToString(rr["payment"]).ToLower() == "cash")
                    //    Cash += Convert.ToDecimal(Convert.ToString(rr["amount"]) == "" ? "0.00" : rr["amount"]);
                    //else if (Convert.ToString(rr["payment"]).ToLower() == "cheque")
                    //    Cheque += Convert.ToDecimal(Convert.ToString(rr["amount"]) == "" ? "0.00" : rr["amount"]);


                    if (Convert.ToString(rr["paymode"]) == "1")
                        Cash += Convert.ToDecimal(Convert.ToString(rr["amount"]) == "" ? "0.00" : rr["amount"]);

                    else if (Convert.ToString(rr["paymode"]) == "3")
                        Online += Convert.ToDecimal(Convert.ToString(rr["amount"]) == "" ? "0.00" : rr["amount"]);
                    else if (Convert.ToString(rr["paymode"]) == "2")
                        Cheque += Convert.ToDecimal(Convert.ToString(rr["amount"]) == "" ? "0.00" : rr["amount"]);

                    else if (Convert.ToString(rr["paymode"]) == "4")
                        DD += Convert.ToDecimal(Convert.ToString(rr["amount"]) == "" ? "0.00" : rr["amount"]);
                    else if (Convert.ToString(rr["paymode"]) == "5")
                        Card += Convert.ToDecimal(Convert.ToString(rr["amount"]) == "" ? "0.00" : rr["amount"]);

                    // bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.NewAmount = Cash;
                    bussiness.NEWAmount = Cheque;
                    bussiness.GrandBus = Online;
                    bussiness.GrandExam = DD;
                    bussiness.GrandDance = Card;


                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception abc)
        { 
            return null; 
        }
        return ilist;
    }

    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();            
            DataTable moti = (DataTable)HttpContext.Current.Session["FeeRefundReport"];
            Reports_FeeRefundReport dsdsf = new Reports_FeeRefundReport();
            dsdsf.createhtmlDailyCollection(moti, "FeeRefundReport", "Fee Refund Report", 0);
        }
        catch (Exception)
        {
            throw;
        }

    }

    public void createhtmlDailyCollection(DataTable dt,string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            string Startdate = (string)HttpContext.Current.Session["sdate"];
            string Enddate = (string)HttpContext.Current.Session["edate"];
            decimal Cash = 0, Cheque = 0, Online = 0, DD = 0, Card = 0;           
            string strg = "";            

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            decimal Total = 0;
            // int count = 1;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
            OperationClass operation = new OperationClass();
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
            sb.Append("<td>");
            sb.Append("<div align='center' style='width:900px; font-size:21px; font-weight:bold; font-family:algerian;'>" + SchoolName + "</div>");
            sb.Append("<div align='center' style='width:900px; font-size:15px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
            sb.Append("<div align='center' style='width:900px;font-weight:bold; font-family:calibri;'><font size='3px'>" + HearderName + "-" + Startdate + "-"+ Enddate + "</font></div></td></tr>");


            sb.Append("<br/><br/>");
            if (dt != null)
            {
                Int32 columncount = dt.Columns.Count - MinusColumn;
                sb.Append("<Table border='1'  borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                if (dt.Rows.Count <= 65536)
                {
                    int count = 1;                   
                    sb.Append("</td></TR><tr><td colspan='12'  align='center'></td></tr><TR>");
                    sb.Append("<td><b>SR.NO.</b></td>");
                    for (Int32 z = 0; z < columncount; z++)
                    {
                        if (z != 9)
                        {
                            sb.Append("<Td align='center' style='font-weight:bold;'>");
                            sb.Append("<B>");
                            sb.Append(dt.Columns[z].ColumnName);
                            sb.Append("</B>");
                            sb.Append("</Td>");
                        }
                    }
                    sb.Append("</TR>");

                    // Get DataTable Column's Row 
                    foreach (DataRow row in dt.Rows)
                    {
                        //Write in new row 
                        sb.Append("<TR>");
                        sb.Append("<td>" + count + "</td>");
                        for (int i = 0; i <= columncount - 1; i++)
                        {                                                      
                                if (Convert.ToString(row["paymode"]) == "1" && i == 9)
                                    Cash += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                                else if (Convert.ToString(row["paymode"]) == "3" && i == 9)
                                    Online += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                                else if (Convert.ToString(row["paymode"]) == "2" && i == 9)
                                    Cheque += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                                else if (Convert.ToString(row["paymode"]) == "4" && i == 9)
                                    DD += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                                else if (Convert.ToString(row["paymode"]) == "5" && i == 9)
                                    Card += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                                
                                if (i != 9)
                                {
                                    sb.Append("<Td align='left'>");
                                    sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                    sb.Append("</Td>");
                                }                            
                        }
                        sb.Append("</TR>");
                        count++;
                    }
                    Total = Cash + Online + Cheque + DD + Card;
                    sb.Append("<TR>");
                    sb.Append("<Td style='text-align:center;font-weight:bold; ' colspan='2'>Cash&emsp;" + Cash + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cheque&emsp;" + Cheque + "</Td>");

                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='1'>DD&emsp;" + DD + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;" + Card + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'></Td>");//Online&emsp;" + Online + "
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='3'>Total&emsp;" + Total + "</Td>");
                    sb.Append("</TR>");
                }
                sb.Append("</Table>");
                sb.Append("</font>");
            }                                   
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
    private void NormalExcelFileCollection(string MinusColumn)
    {
        try
        {
            decimal Total = 0;
            decimal Cash = 0, Cheque = 0, Online = 0, DD = 0, Card = 0;
            DataTable dt = (DataTable)HttpContext.Current.Session["FeeRefundReport"];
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
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;  font-family:algerian;color:blue'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                context.Response.Write("<div align='center'  style='width:100%; color:red;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + "-" + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                if (dt.Rows.Count <= 65536)
                {
                    int count = 1;
                    int ColumnNo = dt.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo; i++)
                    {
                        if (i != 9)
                        {
                            context.Response.Write("<Td>");
                            context.Response.Write("<B>");
                            context.Response.Write("SR.NO.");
                            context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                            context.Response.Write("</B>");
                            context.Response.Write("</Td>");
                        }
                    }
                    foreach (DataRow row in dt.Rows)
                    {

                        for (int i = 0; i < ColumnNo; i++)
                        {
                            context.Response.Write("<TR>");
                            if (Convert.ToString(row["paymode"]) == "1" && i == 9)
                                Cash += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "3" && i == 9)
                                Online += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "2" && i == 9)
                                Cheque += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "4" && i == 9)
                                DD += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "5" && i == 9)
                                Card += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            if (i != 9)
                            {
                                context.Response.Write("<Td align='left'>");
                                context.Response.Write(row[i].ToString() == "" ? "-" : row[i].ToString());
                                context.Response.Write("</Td>");
                            }
                            context.Response.Write("</TR>");
                            count++;
                        }
                        Total = Cash + Online + Cheque + DD + Card;
                    }
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td align='center' colspan='7'><b>Total</b></Td>");

                    context.Response.Write("<Td align='right'><b>" + Total + "</b></Td>");
                    context.Response.Write("</TR>");
                    context.Response.Write("</Table>");
                    context.Response.Write("</font>");
                    context.Response.Flush();
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                    //context.Response.End();
                }
                              
            }
        }
        catch (Exception sk)
        {
            Console.Write(sk.Message.ToString());
        }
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
}


