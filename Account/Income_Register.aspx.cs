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

public partial class Account_Income_Register : System.Web.UI.Page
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
    public static List<BusinessEntities> GetFeeReceipt(string startdate, string enddate)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
           
            string condition = "", orderClause = "";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            string date2 = startdate + "-" + enddate;
            HttpContext.Current.Session["date"] = date2;
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";

                orderClause = " order by a.created_on asc";
            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");


                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition = condition + " where DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,created_on,101),'" + enddate + "')>=0";

                orderClause = " order by a.created_on asc";
            }


//            DataTable dt1 = operation.GetTable4Command(string.Format(@"select distinct convert(varchar,a.admission_date,103) Date, sum((isnull(fee_paid,0)+ISNULL(charityfee,0))) 'Admissionamount',isnull(null,0) as amount ,
//sum((isnull(fee_paid,0)+ISNULL(charityfee,0)))+isnull(null,0) as totalamount,
//datepart(year,admission_date) as ranjeet,datepart(month,admission_date) as ranjeet1 ,datepart(day,admission_date) as ranjeet2
//from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
//where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year 
//and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
//fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division 
// and  DATEDIFF(d,convert(varchar,a.admission_date,101),'{0}')<=0 
// and DATEDIFF(d,convert(varchar,a.admission_date,101), '{1}')>=0  group by  a.Admission_Date", startdate, enddate));



            string dt = string.Format(@"
select distinct Date ,sum(Admissionamount)Admissionamount,sum(amount)Amount, sum(totalamount)Totalamount,
 MAX(year),MAX(month) , MAX(day)
from
( select distinct convert(varchar,a.admission_date,103) Date, sum((isnull(fee_paid,0)+ISNULL(charityfee,0))) 'Admissionamount',isnull(null,0) as amount ,
sum((isnull(fee_paid,0)+ISNULL(charityfee,0)))+isnull(null,0) as totalamount, 
datepart(year,admission_date) as year,datepart(month,admission_date) as month ,datepart(day,admission_date) as day
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year 
and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and 
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division 
 and  DATEDIFF(d,convert(varchar,a.admission_date,101),'{0}')<=0 
 and DATEDIFF(d,convert(varchar,a.admission_date,101),'{1}')>=0  group by  a.Admission_Date
 union all
select distinct  convert(varchar,a.created_on,103)as Date ,SUM(receipt_amount)  'Amount',isnull(null,0) as amount,
SUM(receipt_amount)  + isnull(null,0) as totalamount ,
datepart(year,a.created_on) as year,datepart(month,a.Created_On) as month ,datepart(day,a.Created_On) as day    
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
 and  DATEDIFF(d,convert(varchar,a.created_on,101),'{0}')<=0 
 and DATEDIFF(d,convert(varchar,a.created_on,101), '{1}')>=0 
 group by a.Created_On
union all
 select  Expenditure_Date as date,isnull(null,0) as Admissionamount, Amount,
 isnull(null,0) + Amount  as totalamount,datepart(year,convert(datetime, Expenditure_Date, 103)) as year,datepart(month,convert(datetime, Expenditure_Date, 103)) as month ,
datepart(day,convert(datetime, Expenditure_Date, 103)) as day  from DonationPaymet_Entry where Acadmic_year=1 and DATEDIFF(d,convert(varchar,Expenditure_Date,101),'{0}')<=0 
 and DATEDIFF(d,convert(varchar,Expenditure_Date,101), ' {1}')>=0 
   ) Derived GROUP BY Date
   order by    MAX(year),MAX(month) , MAX(day)  asc", startdate, enddate);
   

//            string dt = string.Format(@"
//select  'Addmission Fee' as Addmision,sum(fee_paid) 'Fee' from tbladmissionfeemaster   {1} and  Acadmic_year={0}
//union all
//select 'Instalment Fee' as tution,sum(receipt_amount) from tblfeemaster {1} and isnull(isbounced,0)!=1 
//and ISNULL(receipt_amount,0)!=0 AND  Acadmic_year={0}
//union all
//select 'NGO Gift Amount' as tution,sum(Amount) from tblNgoandGiftAmountEntry {1}  and isnull(Amount,0)!=1 
//and ISNULL(Amount,0)!=0 AND  Acadmic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause);
            DataTable dtadmission = operation.GetTable4Command(dt);
            if (dtadmission.Rows.Count > 0)
            {
                //save datatable for downloadselect  'Addmission Fee' as Addmision,sum(fee_paid) 'Fee' from tbladmissionfeemaster  {1} and isnull(isbounced,0)!=1 and  
//Acadmic_year={0}
//union all
//select 'Instalment Fee' as tution,sum(receipt_amount) from tblfeemaster {1}  and isnull(isbounced,0)!=1 
//and ISNULL(receipt_amount,0)!=0 AND  Acadmic_year={0}
                HttpContext.Current.Session["dt"] = dtadmission;
                // operation.createhtml(dtadmission, "FeeReceiptRegister", "Installment Receipt Register");
                int cnt = 0;
                decimal GrandPaidFee = 0;
                foreach (DataRow row in dtadmission.Rows)
                {
                    cnt += 1;
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.SrNo = cnt;
                   
                    bussiness.StudentCode = Convert.ToString(row["date"]);

                    bussiness.CollgCode = Convert.ToString(row["Admissionamount"]);
                    bussiness.Name = Convert.ToString(row["Amount"]);
                    bussiness.FatherName = Convert.ToString(row["totalamount"]);

                    GrandPaidFee += Convert.ToDecimal(Convert.ToString(row["Admissionamount"]) == "" ? "0.00" : row["Admissionamount"]) + Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                    bussiness.TotalFee = GrandPaidFee;
                    ilist.Add(bussiness);
                    HttpContext.Current.Session["TotalAmount"] = GrandPaidFee;
                }
            }

        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetFeeReceiptOnBatchEnter(string startdate, string enddate, string student, string batchcode, string Feetype)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";

                orderClause = " order by a.created_on asc";
            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");


                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + enddate + "')>=0";

                orderClause = " order by a.created_on asc";
            }
            //if (student != "")
            //{
            //    if (student.ToLower() != "yyy")
            //    {
            //        condition = condition + " and applicant_no=" + student.Trim();
            //    }
            //    orderClause = "  order by a.batch_id asc";

            //}
            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy")
                {
                    //condition = condition + " and  rtrim(ltrim(lower(batchcode)))='" + batchcode.ToLower().Trim() + "'";
                    condition = condition + " and a.batch_ID in (select Batch_ID from tblbatchmaster_new where rtrim(ltrim(lower(BatchCode)))like '" + batchcode.ToLower().Trim() + "%' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by BatchCode asc";
            }
            if (Feetype != "")
            {
                Feetype = Feetype.Trim().ToLower() == "r" ? "2" : "3";
                condition = condition + " and  fee_type=" + Feetype;
                orderClause = "  order by a.batch_id asc";

            }

            // selectstatment = string.Format(@"select Emp_Id ,Name,convert(varchar,joint_date,103) joint_date ,b.Designation,Mobile_No from employee_master a,designation_master b where a.designation=b.id  {0}", condition);


            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select BatchCode,

Name +' '+
Father_Name+' '+ Surname as 'Name',
a.GR_Number GR,
isnull(a.Roll_Number,0) RN,
convert(varchar,Applicant_No) as 'Student Code',
Receipt_No 'Receipt No',
receipt_amount 'Paid Fees', convert(varchar,a.created_on,103) Date ,'{3}' 'Acadmic Year',0
Balance_fee
 from tblfeemaster a,tblbatchmaster_new b,tblstudentmaster c where a.batch_id = b.batch_id and a.Applicant_No=c.Student_Code and a.acadmic_year={0} {1} {2}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause, Convert.ToString(HttpContext.Current.Session["acadmicyear"])));
            if (dtadmission.Rows.Count > 0)
            {
                //save datatable for download
                HttpContext.Current.Session["dt"] = dtadmission;
                // operation.createhtml(dtadmission, "FeeReceiptRegister", "Installment Receipt Register");
                int cnt = 0;
                decimal GrandPaidFee = 0;
                foreach (DataRow row in dtadmission.Rows)
                {
                    cnt += 1;
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.SrNo = cnt;
                    bussiness.ReceiptNo = Convert.ToInt32(row["Receipt No"]);
                    bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                    bussiness.StudentCode = Convert.ToString(row["Student Code"]);
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.GRNumber = Convert.ToString(row["GR"]);
                    //bussiness.PaidFee = Convert.ToDecimal(row["Fee_Paid"]);

                    bussiness.PaidFee = Convert.ToDecimal(row["Paid Fees"]);
                    GrandPaidFee += Convert.ToDecimal(row["Paid Fees"]);
                    bussiness.GrandTotalPaidFee = GrandPaidFee;

                    bussiness.BalanceFee = Convert.ToDecimal(row["Balance_fee"]);
                    bussiness.Date = Convert.ToString(row["Date"]);
                    ilist.Add(bussiness);
                }
            }

        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetFeeReceiptOnStudentEnter(string startdate, string enddate, string student, string batchcode, string Feetype)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "";

            if (student != "")
            {
                if (student.ToLower() != "yyy")
                {
                    condition = condition + " and applicant_no='" + student.Trim() + "'";
                }
                orderClause = "  order by a.batch_id asc";

            }
            if (Feetype != "")
            {
                Feetype = Feetype.Trim().ToLower() == "r" ? "2" : "3";
                condition = condition + " and  fee_type=" + Feetype;
                orderClause = "  order by a.batch_id asc";

            }
            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select BatchCode,Name +' '+ Father_Name+' '+ Surname as 'Name',a.GR_Number GR,isnull(a.Roll_Number,0) RN,
convert(varchar,Applicant_No) as 'Student Code',Receipt_No 'Receipt No',receipt_amount 'Paid Fees', convert(varchar,a.created_on,103) Date ,
'{3}' 'Acadmic Year',0 Balance_fee
 from tblfeemaster a,tblbatchmaster_new b,tblstudentmaster c where a.batch_id = b.batch_id and a.Applicant_No=c.Student_Code and a.acadmic_year={0} {1} {2}",
 Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause, Convert.ToString(HttpContext.Current.Session["acadmicyear"])));
            if (dtadmission.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dtadmission;
                // operation.createhtml(dtadmission, "FeeReceiptRegister", "Installment Receipt Register");
                int cnt = 0;
                decimal GrandPaidFee = 0;
                foreach (DataRow row in dtadmission.Rows)
                {
                    cnt += 1;
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.SrNo = cnt;
                    bussiness.ReceiptNo = Convert.ToInt32(row["Receipt No"]);
                    bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                    bussiness.StudentCode = Convert.ToString(row["Student Code"]);
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.GRNumber = Convert.ToString(row["GR"]);
                    bussiness.PaidFee = Convert.ToDecimal(row["Paid Fees"]);
                    GrandPaidFee += Convert.ToDecimal(row["Paid Fees"]);
                    bussiness.GrandTotalPaidFee = GrandPaidFee;

                    bussiness.BalanceFee = Convert.ToDecimal(row["Balance_fee"]);
                    bussiness.Date = Convert.ToString(row["Date"]);
                    ilist.Add(bussiness);
                }
            }

        }
        catch (Exception ex)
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
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            decimal total = (decimal)HttpContext.Current.Session["TotalAmount"];
            Account_Income_Register rs = new Account_Income_Register();
            rs.createhtmlFeeInstallmentRegister(dt, total, "IncomeRegistr", "Income Register", 1);

        }
        catch (Exception ex)
        {

            throw;
        }

    }

    public void createhtmlFeeInstallmentRegister(System.Data.DataTable dt, decimal total, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            string date = (string)HttpContext.Current.Session["date"];
            StringBuilder sb = new StringBuilder();
            OperationClass operation = new OperationClass();
            decimal grandtotal = (decimal)HttpContext.Current.Session["TotalAmount"];

            string NGO = operation.ExecuteScalar4Command(string.Format(@"select max(CONVERT(VARCHAR(10),cast(Created_On as date), 103)) as Date from tblNgoandGiftAmountEntry where Acadmic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string Admissionfee = operation.ExecuteScalar4Command(string.Format(@"select max(CONVERT(VARCHAR(10),cast(Created_On as date), 103)) as Date from tbladmissionfeemaster where Acadmic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string Feemaster = operation.ExecuteScalar4Command(string.Format(@"select max(CONVERT(VARCHAR(10),cast(Created_On as date), 103)) as Date from tblfeemaster where Acadmic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            //Sets the table border, cell spacing, border color, font of the text, background, 
            //foreground, font height 

            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR style='border:1px solid black;'>");
            // Check not to increase number of records more than 65k according to excel,03 
            Int32 columncount = dt.Columns.Count;
            if (dt.Rows.Count <= 65536)
            {

                sb.Append("<TD style='border:1px solid black;' colspan='5'>");
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<Tr><Td align='right' style='margin-top:5px;margin-left:7px;margin-right:7px;' rowspan='3' colspan='3'>");
                // sb.Append("<img style='width:95px;margin-top:0px;height:90px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/gks_logo10.png")) + "\"/></td>");
                // OperationClass operation = new OperationClass();


                sb.Append("<Td align='left'>");
                sb.Append("<span style='font-size:11.0pt;font-family:algerian;text-align:  center;padding-left: 111px;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;SHREE SANATAN DHARAM EDUCATION SOCIETY (REGD.)</span><br/>");
                //sb.Append("<span style='font-size:11.5pt; font-family:Book Antiqua;font-weight:Bold;'>KAMLA RAHEJA VIDYANIDHI INSTITUTE FOR</span><br/>");
                sb.Append("<span style='font-size:11.0pt;font-family:algerian;text-align:  center;padding-left: 129px;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;SHREE SANATAN DHARAM VIDYALAYA & JR. COLLEGE</span>");
                //sb.Append("<Tr><Td align='center'>" + Convert.ToString(dt.Rows[0]["Address"]) + "</Td></Tr>");
                sb.Append("<tr><td align='left'><span style='font-size:11.0pt;font-family:Calibri;padding-left: 56px;'>R.C. MARG, CHEMBUR, MUMBAI-74.<br>&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span><br/>");
                sb.Append("<span style='font-size:11.0pt;font-family:Calibri;padding-left: 170px;'>TEL NO.: 022 25532887</span></Td></Tr>");
                sb.Append("</Td></Tr></TABLE>");
                sb.Append("</header>");



                sb.Append("<tr style='border:1px solid black;'>");
                // Get DataTable Column's Header 
                //foreach (DataColumn column in dt.Columns)
                // for (Int32 z = 0; z < columncount; z++)
                //{
                //Write in new column 
                //sb.Append("<Td style='border:1px solid black;'>"); sb.Append("<B>"); sb.Append("SrNo."); sb.Append("</B>"); sb.Append("</Td>");
                //sb.Append("<Td style='border:1px solid black;'>"); sb.Append("<B>"); sb.Append("Date"); sb.Append("</B>"); sb.Append("</Td>");
                //sb.Append("<Td style='border:1px solid black;'>"); sb.Append("<B>"); sb.Append("School's Collection"); sb.Append("</B>"); sb.Append("</Td>");
                //sb.Append("<Td style='border:1px solid black;'>"); sb.Append("<B>"); sb.Append("Donation's Collection"); sb.Append("</B>"); sb.Append("</Td>");
                //sb.Append("<Td style='border:1px solid black;'>"); sb.Append("<B>"); sb.Append("Total"); sb.Append("</B>"); sb.Append("</Td>");
                //Get column headers  and make it as bold in excel columns 
                //sb.Append(dt.Columns[z].ColumnName);Srno
                // }
                //  Int32 columncount = dt.Columns.Count;
                //    
                //foreach (DataRow row in dtmain.Rows)
                //{
               // Int32 columncount = dtmain.Columns.Count;
                //    
                //foreach (DataRow row in dtmain.Rows)
                //{
                sb.Append("<tr>");
                for (Int32 z = 0; z < columncount; z++)
                {
                    if (z == 0 || z == 1 || z == 2 || z == 3 )
                    {
                        //Write in new column 
                        sb.Append("<Td style='border:1px solid black;'>");
                        //Get column headers  and make it as bold in excel columns 
                        sb.Append("<B>");
                        sb.Append(dt.Columns[z].ColumnName);
                        sb.Append("</B>");
                        sb.Append("</Td>");
                    }
                }
                sb.Append("</tr>");// 
                //}
                // Get DataTable Column's Row 
                foreach (DataRow row in dt.Rows)
                {
                    //Write in new row 
                    sb.Append("<tr>");// 
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        if (i == 0 || i == 1 || i == 2 || i == 3)
                        {
                            sb.Append("<Td style='border:1px solid black;'>");

                            sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString() == "NA" ? "-" : row[i].ToString());
                            sb.Append("</Td>");
                        }
                    }
                    sb.Append("</tr>");// 
                }

                sb.Append("</Table>");
                sb.Append("</font>");
                //context.Response.TransmitFile(Server.MapPath(".")+"\\Report_"+DateTime.Now+".xls");

                if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                    Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));

                FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + "/" + FileName + ".html");
                if (ff1.Exists)
                    ff1.Delete();
                StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
       // Button1.Enabled = false;
        ExportToWord(sender, e);
    }

    protected void ExportToWord(object sender, EventArgs e)
    {
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        HttpContext.Current.Request.Cookies.Clear();
        OperationClass operation = new OperationClass();
        DataTable data1 = (DataTable)HttpContext.Current.Session["dt"];
        DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
        decimal total = (decimal)HttpContext.Current.Session["TotalAmount"];
        decimal grandtotal = (decimal)HttpContext.Current.Session["TotalAmount"];

        string NGO = operation.ExecuteScalar4Command(string.Format(@"select max(CONVERT(VARCHAR(10),cast(Created_On as date), 103)) as Date from tblNgoandGiftAmountEntry where Acadmic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
        string Admissionfee = operation.ExecuteScalar4Command(string.Format(@"select max(CONVERT(VARCHAR(10),cast(Created_On as date), 103)) as Date from tbladmissionfeemaster where Acadmic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
        string Feemaster = operation.ExecuteScalar4Command(string.Format(@"select max(CONVERT(VARCHAR(10),cast(Created_On as date), 103)) as Date from tblfeemaster where Acadmic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
        if (dtadmission.Rows.Count > 0)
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

            string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            //context.Response.Write("<div align='center'  style='width:100%;'><font size='7'>" + CollegeName + "</font></div>");
            //context.Response.Write("<div style='width:100%;'><span style='align:right;'><font size='5'>Batch Code:" + dt.Rows[0]["batchcode"] + "</font></span>&emsp;&emsp;&emsp;&emsp;<span><font size='5'>Class:" + dt.Rows[0]["class"] + "</font></span>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<span style='align:left;'><font size='5'>Division:" + dt.Rows[0]["divison"] + "</font></span></div>");


            context.Response.Write("<Td align='center'>");
            context.Response.Write("<span style='font-size:12pt; font-family:algerian; align='center'>SHREE SANATAN DHARAM VIDYALAYA & JR. COLLEGE</span><br/>");
            // context.Response.Write("<span style='font-size:16pt; font-family:Cooper Black; align='center'>NIGHT DEGREE COLLEGE</span>");
            //StringBuilder sb = new StringBuilder();
            context.Response.Write("<tr><td align='center'><span style='font-size:11.0pt; font-family:Calibri; div align='center'><br/>R.C. MARG, CHEMBUR, MUMBAI-74.");
            //   context.Response.Write("<tr><td align='left'><b> Batch Code </b>" + Rows.Add(Convert.ToString(data1.Rows[i]["BatchCode"])+ "<br/>");
            context.Response.Write("&nbsp;&nbsp;&nbsp;TEL NO.:022 25532887</span><br/><br/></Td>");
            //context.Response.Write("<tr><td align='center'>&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;&emsp;&emsp;<b> Batch Code </b>" + Convert.ToString(data1.Rows[0]["BatchCode"]) + "<br/>");
            context.Response.Write("</Td></Tr></TABLE>");
            context.Response.Write("</header>");



            //if (HttpContext.Current.Session["BatchFor"] != null)
            //{
            //    context.Response.Write("<tr style='border:0'><td colspan='26'style='border-right:0px;'>"); context.Response.Write("<div align='left' style='width:4  0%;'><font size='3px'><b>" + htEmpInformaiton["BatchFor"].ToString() + "</b><b> Div:" + htEmpInformaiton["div"].ToString() + "</b> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>" + htEmpInformaiton["MONTH"].ToString() + "</b></font></div>");
            //}

            context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");

            int coulumncount = 0;
            coulumncount = dtadmission.Columns.Count;
            //for (int z = 0; z < coulumncount; z++)
            //{

            //    context.Response.Write("<Td>");

            //    context.Response.Write("<B>");
            //    context.Response.Write(dtadmission.Columns[z].ColumnName);
            //    context.Response.Write("</B>");
            //    context.Response.Write("</Td>");
            //}
            //context.Response.Write("</TR>");
            context.Response.Write("<tr style='border:1px solid black;'>");
            // Get DataTable Column's Header 
            //foreach (DataColumn column in dt.Columns)
            // for (Int32 z = 0; z < columncount; z++)
            //{
            //Write in new column 
            context.Response.Write("<Td style='border:1px solid black;'>"); context.Response.Write("<B>"); context.Response.Write("SrNo."); context.Response.Write("</B>"); context.Response.Write("</Td>");
            context.Response.Write("<Td style='border:1px solid black;'>"); context.Response.Write("<B>"); context.Response.Write("Date"); context.Response.Write("</B>"); context.Response.Write("</Td>");
            context.Response.Write("<Td style='border:1px solid black;'>"); context.Response.Write("<B>"); context.Response.Write("Type of income"); context.Response.Write("</B>"); context.Response.Write("</Td>");
            context.Response.Write("<Td style='border:1px solid black;'>"); context.Response.Write("<B>"); context.Response.Write("Amount(Rs)"); context.Response.Write("</B>"); context.Response.Write("</Td>");
            //Get column headers  and make it as bold in excel columns 
            //sb.Append(dt.Columns[z].ColumnName);Srno
            // }
            context.Response.Write("</TR>");

            int count = 0;
            foreach (DataRow row in dtadmission.Rows)
            {
                //Write in new row 
                context.Response.Write("<TR style='border:1px solid black;'>");

                count += 1;
                context.Response.Write("<Td style='border:1px solid black;'>" + count + "</Td>");
                if (count == 1)
                {
                    context.Response.Write("<Td style='border:1px solid black;'>" + Admissionfee + "</Td>");
                }
                else if (count == 2)
                {
                    context.Response.Write("<Td style='border:1px solid black;'>" + Feemaster + "</Td>");
                }
                else if (count == 3)
                {
                    context.Response.Write("<Td style='border:1px solid black;'>" + NGO + "</Td>");
                }
                for (int i = 0; i <= coulumncount - 1; i++)
                {
                    context.Response.Write("<Td>");
                    context.Response.Write(row[i].ToString());
                    context.Response.Write("</Td>");
                }
                context.Response.Write("</TR>");



            }
            context.Response.Write("<tr><td></td><td></td><td>Total Amount</td><td style='border:0px solid black;'>" + grandtotal + "</td></tr>");
            context.Response.Write("</Table>");
            context.Response.Write("</font>");
            context.Response.Flush();
            context.Response.End();
        }
    }
}