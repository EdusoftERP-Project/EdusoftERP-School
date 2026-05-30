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

public partial class Reports_Dailyuserwise : System.Web.UI.Page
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


        if (Request.QueryString["Name"] == "Daily Collection Register")
        {
            NormalExcelFileCollection("0");
        }
        if (Request.QueryString["Name"] == "Daily Collection Register For ALL Batches")
        {
            NormalExcelFileCollection1("0");
        }
    }

    [WebMethod]
    public static List<BusinessEntities> GetDailyCollection(string startdate, string enddate, string batchcode, string ClassID, string Division, string userid, string modeofpay)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", condition1 = "", usercondition = "",username="",moti="";
            string selectstatement = "";
            DateTime datestart = new DateTime();
            DataTable data = new DataTable();
            DateTime dateend = new DateTime();
            string Month = "";
            string date2 = startdate + "-" + enddate;
            HttpContext.Current.Session["date"] = date2;
            if (startdate != "" && enddate == "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
                moti = moti + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
            }
            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            {
                condition1 += "and a.Batch_Code='" + batchcode + "'";
                condition += "and a.Batch_Code='" + batchcode + "'";
            }
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
            {
                condition1 += "and a.class_name='" + ClassID + "'";
                condition += "and a.class_id='" + ClassID + "'";
            }
            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            {
                condition1 += "and lower(a.division)='" + Division + "'";
                condition += "and lower(a.division)='" + Division + "'";
            }
            if (userid.ToUpper().Trim() != "0")
            {
                // Comment: Denver
                //usercondition = string.Format("(a.created_by={0} or a.modified_by={0}) and isnull(a.modified_by,{0})={0} and ", userid);
                usercondition = string.Format(" and (a.created_by={0})  ", userid);                
                moti += "and a.created_by='" + userid + "'";

                //username = string.Format("select firstname as name from tblUserDetail where userid={0}", userid);
                //DataTable dtadmission12 = operation.GetTable4Command(username);

            }
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";


            if (modeofpay == "1") //cash
            {
                selectstatement = string.Format(@"select *, CONVERT(datetime, date, 120)av from (
select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'  
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name 
and  a.Division=d.division and ISNULL(a.Cheque_DD_No, 0) = 0 
and ISNULL(a.Bank_Name,'')='' and ISNULL(a.Branch,'')='' {2} {3}  and a.paymentmode=1 and a.batch_code in ({4})
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and ISNULL(a.Cheque_DD_No, 0) = 0 and ISNULL(a.Bank_Name,'')='' and ISNULL(a.Branch,'')=''
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name  and a.paymentmode=1 and a.batch_code in ({4})
{0} {3} 
 )xx
order by av
--order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition,BatchCodeList);
            }

            else if (modeofpay == "2") //cheque
            {
                selectstatement = string.Format(@"select *, CONVERT(datetime, date, 120)av from (
select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name' 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and 
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name 
and  a.Division=d.division and ISNULL(a.Cheque_DD_No, 0) != 0  {2} {3} and a.paymentmode=2 and a.batch_code in ({4})
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and ISNULL(a.Cheque_DD_No, 0) != 0 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name  and a.paymentmode=2  and a.batch_code in ({4})
{0} {3} 
 )xx
order by av
--order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition,BatchCodeList);
            }

            else if (modeofpay == "3") //online
            {
                selectstatement = string.Format(@"select *, CONVERT(datetime, date, 120)av from (
select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name' 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division and a.paymentmode=3 
and a.batch_code in ({4})  {2} {3}
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and a.paymentmode=3 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name  and a.batch_code in ({4})
{0} {3} 
 )xx
order by av
--order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition,BatchCodeList);
            }
            else if (modeofpay == "4") //DD
            {
                selectstatement = string.Format(@"select *, CONVERT(datetime, date, 120)av from (
select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name' 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and 
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and
a.Division=d.division and ISNULL(a.Cheque_DD_No, 0) != 0  {2} {3} and a.paymentmode=4 and a.batch_code in ({4})
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and ISNULL(a.Cheque_DD_No, 0) != 0 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name  and a.paymentmode=4  and a.batch_code in ({4})
{0} {3} 
 )xx
order by av
--order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition,BatchCodeList);
            }

            else if (modeofpay == "5") //card
            {
                selectstatement = string.Format(@"select *, CONVERT(datetime, date, 120)av from (
select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name' 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division and a.paymentmode=5  and a.batch_code in ({4}) {2} {3}
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and a.paymentmode=5 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name and a.batch_code in ({4})
{0} {3} 
 )xx
order by av
", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition,BatchCodeList);
            }

            else   //all
            {
                selectstatement = string.Format(@"select *, CONVERT(datetime, date, 120)av from (
select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'  
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name
and  a.Division=d.division and a.batch_code in ({5}) {2} {3}
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name' 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name and a.batch_code in ({5}) 
{0} {3}
 )xx
order by av
--order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition,moti,BatchCodeList);
            }
            #region //misc
//            union all
//select distinct a.receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar, a.applicant_no) 'Student Code', a.roll_number 'Roll No',      
//         d.surname + ' ' + d.name + ' ' + d.father_name as 'Student Name',a.receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar, a.Created_On, 101) 'Date',        
//           'MISC / ' + Additional_fee_type as  'Fee Type','-' Batch_Code,'-' 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,        
//         case  when a.paymentmode = 2 then 'Cheque / ' + a.Cheque_DD_No when a.paymentmode = 3  and a.Cheque_DD_No is not null then 'Online /' + a.Cheque_DD_No
//         when a.paymentmode = 4 then 'DD /' + a.Cheque_DD_No  when a.paymentmode = 5 then 'UPI /' + a.Cheque_DD_No
//         when a.paymentmode = 3 and a.Cheque_DD_No is null then 'Online'
//         else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode,         
//         a.No_Month_Fees 'No of month',a.id,isnull(a.Term_Fee_I, 0) 'Term Fee I', ISNULL(a.Term_Fee_II, 0) 'Term Fee II',  a.created_by 'User Name'
//         from tblfeemaster a
//   left
//         join tbladditionfee d on a.Applicant_No = d.Applicant_No and a.Acadmic_Year = d.Acadmic_Year and a.Receipt_No = d.Receipt_No,  
//   tblcompanymaster c where
//    a.Acadmic_Year = c.CompanyCode
//{ 4}
            #endregion
            decimal Cash = 0, Cheque = 0,Online=0, DD=0, Card=0;
            DataTable dtadmission = operation.GetTable4Command(selectstatement);
            if (dtadmission.Rows.Count > 0)
            {

                dtadmission.Columns.AddRange(new DataColumn[]{
                    new DataColumn("Month"),
                    });
                DataRow row1 = dtadmission.NewRow();
                foreach (DataRow dr in dtadmission.Rows)
                {

                    if (Convert.ToString(dr["Fee Type"]).ToUpper() == "ADMISSION")
                    {
                        Int32 intMonth = Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));
                        if (intMonth != 0)
                            Month = operation.GetMonth(6);
                        for (int i = 0; i < intMonth; i++)
                        {
                            if (i == intMonth - 1)
                                if (intMonth <= 6)
                                {
                                    if ((i + 6) != 6)
                                        Month = Month + "-" + operation.GetMonth(i + 6) + "|" + intMonth;
                                }
                                else
                                    Month = Month + "-" + operation.GetMonth(i - 6) + "|" + intMonth;
                        }
                    }
                    else if (Convert.ToString(dr["Fee Type"]) == "TU/CM/T-II/EX/IN")
                    {
                        string previousmonth = operation.ExecuteScalar4Command(string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1} and isnull(iscancelled,0)=0", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                        string NoofMonth_fee = operation.ExecuteScalar4Command(string.Format(@"select sum(No_Month_Fees) from  tblfeemaster where applicant_no={0} and fee_type=9 and acadmic_year={1} and id<{2}", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dr["id"])));
                        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                        Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                        Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));

                        if (intMonth <= 6)
                        {
                            Month = operation.GetMonth(PMonth + 6);
                            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                                Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                        }
                        else
                        {
                            intMonth = PMonth + 6;
                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                            }
                            else
                            {
                                if (intMonth > 12)
                                    Month = operation.GetMonth(intMonth - 12);
                                else
                                    Month = operation.GetMonth(intMonth);
                                int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                                for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                {
                                    if (i == (MonthNew + intMonth) - 1)
                                    {
                                        if (i > 12)
                                            Month = Month + "-" + operation.GetMonth(i - 12);
                                        else
                                            Month = Month + "-" + operation.GetMonth(i);

                                    }
                                }
                            }
                        }
                        //    Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                        //    Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));

                        //    if (intMonth > 6)
                        //    {
                        //        Month = operation.GetMonth(PMonth + 6);
                        //        if (Month != "")
                        //        {
                        //            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                        //                Month = Month + "-" + operation.GetMonth(Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 6 + NMonth - 1);
                        //        }
                        //        else
                        //        {
                        //            if (intMonth >= 12)
                        //            {
                        //                intMonth = intMonth - 6 - Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));
                        //                Month = operation.GetMonth(intMonth);
                        //            }
                        //            else
                        //            {
                        //                Month = operation.GetMonth(intMonth - 6 - Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"])));
                        //            }
                        //            int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                        //            for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                        //            {
                        //                if (i == (MonthNew + intMonth) - 1)
                        //                {
                        //                    if (i > 12)
                        //                        Month = Month + "-" + operation.GetMonth(i + MonthNew - 12);
                        //                    else
                        //                        Month = Month + "-" + operation.GetMonth(i);
                        //                }
                        //            }
                        //        }
                        //    }
                        //    else if (intMonth <= 6 && intMonth != 0)
                        //    {
                        //        intMonth = PMonth + 6;
                        //        if (intMonth <= 6)
                        //        {
                        //            Month = operation.GetMonth(PMonth + 6);
                        //            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                        //                Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                        //        }
                        //        else
                        //        {
                        //            if (intMonth > 12)
                        //            {
                        //                intMonth = intMonth - 12;
                        //            }
                        //            Month = operation.GetMonth(intMonth);
                        //            int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                        //            for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                        //            {
                        //                if (i == (MonthNew + intMonth) - 1)
                        //                {
                        //                    if (i > 12)
                        //                        Month = Month + "-" + operation.GetMonth(i - 12);
                        //                    else
                        //                        Month = Month + "-" + operation.GetMonth(i);

                        //                }
                        //            }
                        //        }
                        //    }
                    }
                    if (Month.Length == 6)
                        Month = Month.Remove(0, 1);

                    dr["Month"] = Month;
                    Month = "";
                }



                //data = dtadmission.DefaultView.ToTable(true, "Sr", "Receipt No", "Date", "Student Code", "Name", "Std", "Roll No", "Fee Type", "Amount");
               // data = dtadmission.DefaultView.ToTable(true, "Student Code", "Name", "Roll No", "Std", "Receipt No", "Fee Type", "Date", "payment", "Term Fee I", "Term Fee II", "Month", "Amount", "paymode", "User");
               // data = dtadmission.DefaultView.ToTable(true, "Date", "Name", "Std", "Roll No", "Student Code", "Fee Type", "Receipt No", "Amount", "payment", "User", "paymode", "Term Fee I", "Term Fee II", "Month");

                data = dtadmission.DefaultView.ToTable(true, "Date", "Student Name", "Std/Div", "Roll No", "Receipt No", "Fee Type", "Amount", "Payment Mode", "User Name", "Student Code", "paymode", "Term Fee I", "Term Fee II", "Month");

                DataTable dtadmission12;
                HttpContext.Current.Session["dt"] = data;
                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission.Rows)
                {
                    bussiness = new BusinessEntities();

                    if (Convert.ToString(row["paymode"]) == "3")
                    {
                        username = string.Format("select name as name from tbladmissionfeemaster where applicant_type='{0}'", Convert.ToString(row["User Name"]));
                        dtadmission12 = operation.GetTable4Command(username);
                    }

                    else
                    {
                        username = string.Format("select firstname as name from tblUserDetail where userid={0}", Convert.ToString(row["User Name"]));
                        dtadmission12 = operation.GetTable4Command(username);
                    }
                  
                  


                    string terms = "";
                  //  DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.StuSchool = Convert.ToString(dtadmission12.Rows[0][0]);
                    //string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    ////bussiness.Date = Convert.ToString(row["date"]);
                    string s = "";

                    if (dtadmission12.Rows.Count != 0)
                    {
                        DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);
                        bussiness.StuSchool = Convert.ToString(dtadmission12.Rows[0][0]);
                         s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    }
                    else
                    {
                    s ="a" ;
                    }



                    bussiness.Date = s;
                    bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                    bussiness.strClass = Convert.ToString(row["Std/Div"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Student Name"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student code"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["fee type"]);
                    bussiness.institute = Convert.ToString(row["INSTITUTE"]);
                    string admin_type;
                    if (Convert.ToString(row["fee type"]) == "Admission")
                    {
                        if (Convert.ToInt32(row["isrenewed"]) == 0)
                        {
                            admin_type = "New";
                        }
                        else
                        {
                            admin_type = "ReNew";
                        }
                    }
                    else
                    {
                        admin_type = "-";
                    }
                    if (Convert.ToString(row["Term Fee I"]) != "0.00")
                    {
                        terms += " Term-I";
                    }
                    if (Convert.ToString(row["Term Fee II"]) != "0.00")
                    {
                        terms += " Term-II";
                    }
                    if (Convert.ToString(row["paymode"]) == "1")
                        Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "3")
                        Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "2")
                        Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "4")
                        DD += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "5")
                        Card += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    // bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.NewAmount = Cash;
                    bussiness.NEWAmount = Cheque;
                    bussiness.GrandBus = Online;
                    bussiness.GrandExam = DD;
                    bussiness.GrandDance = Card;

                    bussiness.Address = terms;
                    bussiness.Destination = admin_type;
                    bussiness.TotalFee = totalAmount;
                    bussiness.Source = Convert.ToString(row["Payment Mode"]);
                    bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
                    ilist.Add(bussiness);



                }
            }
        }
        catch (Exception b)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetRefundAmountDetails(string startdate, string enddate)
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
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";

            //GET TRANSFER & CANCELLATION REFUND AMOUNT DETAILS
            DataTable dtTFCF = operation.GetTable4Command(
            string.Format(@"SELECT ROW_NUMBER() over(order by a.created_on) as Sr, b.receipt_no 'Receipt No',gr_number 'GR No',b.Applicant_type 'Student Code',b.roll_number 'Roll No',
surname+' '+name as 'Name',fee_refund 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date', 'Cash' 'payment',
'CF' 'Fee Type',c.BatchCode,a.created_on,isnull(istransfer,0) istransfer,a.Acadmic_Year,Roman_Keyword+'/'+b.Division 'Std'
FROM tbladmissioncancellationdetails a,tbladmissionfeemaster b,tblbatchmaster c,tblcompanymaster d,tblclassmaster e
WHERE  b.Acadmic_Year = d.CompanyCode and c.batchcode=b.batch_code and b.division=e.division and b.class_name=e.class_name and  b.Acadmic_Year=c.Acadmic_Year  and  
b.class_name=c.batch_for and a.Acadmic_Year=c.Acadmic_Year  and isnull(fee_refund,0) !='0.00' and b.batch_code in ({2})  {0} {1}", condition, orderClause,BatchCodeList));


            DataTable data = dtTFCF.DefaultView.ToTable(true, "Sr", "Student Code", "Name", "Roll No", "Std", "Receipt No", "Fee Type", "Date", "payment", "Amount");
            HttpContext.Current.Session["Cancel"] = data;
            decimal Cash = 0, Cheque = 0;
            if (dtTFCF.Rows.Count > 0)
            {
                decimal totalAmount = 0;
                foreach (DataRow rr in dtTFCF.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Date = Convert.ToString(rr["date"]);

                    bussiness.Acadmicyear = Convert.ToString(rr["year"]).ToUpper();
                    bussiness.ReceiptNo = Convert.ToInt16(rr["receipt no"]);
                    bussiness.strClass = Convert.ToString(rr["Std"]);
                    bussiness.BatchCode = Convert.ToString(rr["BatchCode"]);
                    bussiness.GRNumber = Convert.ToString(rr["Gr No"]).ToUpper();

                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(rr["amount"]) == "" ? "0.00" : rr["amount"]);
                    totalAmount += Convert.ToDecimal(Convert.ToString(rr["amount"]) == "" ? "0.00" : rr["amount"]);
                    bussiness.TotalFee = totalAmount;
                    bussiness.Source = "Cash";
                    bussiness.Name = Convert.ToString(rr["Name"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(rr["Student Code"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(rr["fee type"]);

                    if (Convert.ToString(rr["payment"]).ToLower() == "cash")
                        Cash += Convert.ToDecimal(Convert.ToString(rr["amount"]) == "" ? "0.00" : rr["amount"]);
                    else if (Convert.ToString(rr["payment"]).ToLower() == "cheque")
                        Cheque += Convert.ToDecimal(Convert.ToString(rr["amount"]) == "" ? "0.00" : rr["amount"]);

                    bussiness.NewAmount = Cash;
                    bussiness.NEWAmount = Cheque;
                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception)
        { return null; }
        return ilist;
    }

    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            DataTable dtnew = (DataTable)HttpContext.Current.Session["Cancel"];
            Reports_Dailyuserwise dsdsf = new Reports_Dailyuserwise();
            dsdsf.createhtmlDailyCollection(dtadmission, dtnew, "DailyCollectionUserWiseReport", "DailyCollectionUserWiseReport", 0);
        }
        catch (Exception)
        {
            throw;
        }

    }

    [WebMethod]
    public static List<BusinessEntities> getpreprimary(string batchcode, string startdate, string enddate, string userid, string modeofpay)
    {
        OperationClass op = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        string selectstatement = "";
        DateTime datestart = new DateTime();
        DataTable dtadmission1 = new DataTable();
        string Month = "";
        string Month1 = "";
        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        string condition = "", condition1 = "", usercondition = "",username="";
        try
        {
            if (batchcode == "1")
            {
                if (startdate != "" && enddate == "")
                {
                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    startdate = datestart.ToString("MM/dd/yyyy");
                    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
                }
                if (startdate != "" && enddate != "")
                {
                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    startdate = datestart.ToString("MM/dd/yyyy");

                    dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    enddate = dateend.ToString("MM/dd/yyyy");

                    condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
                    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
                }

                condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'pre%' ";

                condition += "and  ltrim(rtrim(a.Batch_Code)) like 'pre%' ";

                if (userid.ToUpper().Trim() != "0")
                {
                    // Comment: Denver
                    //usercondition = string.Format("(a.created_by={0} or a.modified_by={0}) and isnull(a.modified_by,{0})={0} and ", userid);
                    usercondition = string.Format(" and (a.created_by={0})  ", userid);
                }

            }
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";

            if (modeofpay == "1") //cash
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE, 
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name' 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name
and  a.Division=d.division and ISNULL(a.Cheque_DD_No, 0) = 0 
and ISNULL(a.Bank_Name,'')='' and ISNULL(a.Branch,'')='' {2}  {3} and a.paymentmode=1 and a.batch_code in ({4})
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode)  and ISNULL(a.Cheque_DD_No, 0) = 0 and ISNULL(a.Bank_Name,'')='' and ISNULL(a.Branch,'')=''
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name  and a.paymentmode=1 and a.batch_code in ({4})
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition,BatchCodeList);
            }
            else if (modeofpay == "2") //cheque
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE, 
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'  
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and 
a.Division=d.division and ISNULL(a.Cheque_DD_No, 0) != 0  {2}  {3}  and a.paymentmode=2  and a.batch_code in ({4})
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode)  and ISNULL(a.Cheque_DD_No, 0) != 0 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name  and a.paymentmode=2  and a.batch_code in ({4})
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition,BatchCodeList);
            }
            else if (modeofpay == "3") //online
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name' 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division and a.paymentmode=3 and a.batch_code in ({4}) {2} {3}
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and a.paymentmode=3 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name and a.batch_code in ({4})
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition,BatchCodeList);
            }

            else if (modeofpay == "4") //dd
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE, 
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'  
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name 
and  a.Division=d.division and ISNULL(a.Cheque_DD_No, 0) != 0  {2}  {3}  and a.paymentmode=4  and a.batch_code in ({4})
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode)  and ISNULL(a.Cheque_DD_No, 0) != 0 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name  and a.paymentmode=4 and a.batch_code in ({4})
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition,BatchCodeList);
            }
            else if (modeofpay == "5") //card
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name' 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division and a.paymentmode=5
and a.batch_code in ({4}) {2} {3}
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and a.paymentmode=5 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name and a.batch_code in ({4})
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition,BatchCodeList);
            }
            else //both
            {

                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE, 
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'  
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division and a.batch_code in ({4}) {2}  {3}
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name and a.batch_code in ({4})
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition, BatchCodeList);
            }
            decimal Cash = 0, Cheque = 0, Online = 0, DD=0, Card=0;


            dtadmission1 = op.GetTable4Command(selectstatement);

            if (dtadmission1.Rows.Count > 0)
            {


                dtadmission1.Columns.AddRange(new DataColumn[]{
                    new DataColumn("Month"),
                    });
                DataRow row1 = dtadmission1.NewRow();
                foreach (DataRow dr in dtadmission1.Rows)
                {

                    if (Convert.ToString(dr["Fee Type"]).ToUpper() == "ADMISSION")
                    {
                        Int32 intMonth = Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));
                        if (intMonth != 0)
                            Month = op.GetMonth(6);
                        for (int i = 0; i < intMonth; i++)
                        {
                            if (i == intMonth - 1)
                                if (intMonth <= 6)
                                {
                                    if ((i + 6) != 6)
                                        Month = Month + "-" + op.GetMonth(i + 6) + "|" + intMonth;
                                }
                                else
                                    Month = Month + "-" + op.GetMonth(i - 6) + "|" + intMonth;
                        }
                    }
                    else if (Convert.ToString(dr["Fee Type"]) == "TU/CM/T-II/EX/IN")
                    {
                        string previousmonth = op.ExecuteScalar4Command(string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1} and isnull(iscancelled,0)=0", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                        string NoofMonth_fee = op.ExecuteScalar4Command(string.Format(@"select sum(No_Month_Fees) from  tblfeemaster where applicant_no={0} and fee_type=9 and acadmic_year={1} and id<{2}", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dr["id"])));
                        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);
                        Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                        Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));

                        if (intMonth <= 6)
                        {
                            Month = op.GetMonth(PMonth + 6);
                            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                                Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                        }
                        else
                        {
                            intMonth = PMonth + 6;

                            if (intMonth <= 6)
                            {
                                Month = op.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                            }
                            else
                            {
                                if (intMonth > 12)
                                    Month = op.GetMonth(intMonth - 12);
                                else
                                    Month = op.GetMonth(intMonth);
                                int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                                for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                {
                                    if (i == (MonthNew + intMonth) - 1)
                                    {
                                        if (i > 12)
                                            Month = Month + "-" + op.GetMonth(i - 12);
                                        else
                                            Month = Month + "-" + op.GetMonth(i);

                                    }
                                }
                            }
                        }                       
                    }
                    if (Month.Length == 6)
                        Month = Month.Remove(0, 1);

                    dr["Month"] = Month;
                    Month = "";
                }

               
                //data = dtadmission.DefaultView.ToTable(true, "Sr", "Receipt No", "Date", "Student Code", "Name", "Std", "Roll No", "Fee Type", "Amount");
               // data1 = dtadmission1.DefaultView.ToTable(true, "Student Code", "Name", "Std", "Roll No", "Receipt No", "Fee Type", "Date", "payment", "Amount", "Batch_Code", "User", "paymode");
                data1 = dtadmission1.DefaultView.ToTable(true, "Date", "Student Name", "Std/Div", "Roll No", "Receipt No", "Fee Type", "Amount", "Payment Mode", "User Name", "Student Code", "Batch_Code", "paymode");
                
                HttpContext.Current.Session["dt11"] = data1;
                DataTable dtadmission12;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission1.Rows)
                {
                    bussiness = new BusinessEntities();
                    string terms = "";
                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);


                    if (Convert.ToString(row["paymode"]) == "3")
                    {
                        username = string.Format("select name as name from tbladmissionfeemaster where applicant_type='{0}'", Convert.ToString(row["User Name"]));
                        dtadmission12 = op.GetTable4Command(username);
                    }

                    else
                    {
                        username = string.Format("select firstname as name from tblUserDetail where userid={0}", Convert.ToString(row["User Name"]));
                        dtadmission12 = op.GetTable4Command(username);
                    }

                    string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.Date = s;
                    bussiness.StuSchool = Convert.ToString(dtadmission12.Rows[0][0]);
                    bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                    bussiness.strClass = Convert.ToString(row["Std/Div"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Student Name"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student code"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["fee type"]);
                    bussiness.institute = Convert.ToString(row["INSTITUTE"]);
                    string admin_type;
                    if (Convert.ToString(row["fee type"]) == "Admission")
                    {
                        if (Convert.ToInt32(row["isrenewed"]) == 0)
                        {
                            admin_type = "New";
                        }
                        else
                        {
                            admin_type = "ReNew";
                        }
                    }
                    else
                    {
                        admin_type = "-";
                    }
                    if (Convert.ToString(row["Term Fee I"]) != "0.00")
                    {
                        terms += " Term-I";
                    }
                    if (Convert.ToString(row["Term Fee II"]) != "0.00")
                    {
                        terms += " Term-II";
                    }
                    if (Convert.ToString(row["paymode"]) == "1")
                        Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "3")
                        Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "2")
                        Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "4")
                        DD += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "5")
                        Card += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    bussiness.NewAmount = Cash;
                    bussiness.NEWAmount = Cheque;
                    bussiness.GrandBus = Online;
                    bussiness.GrandExam = DD;
                    bussiness.GrandDance = Card;

                    //  bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.Address = terms;
                    bussiness.Destination = admin_type;
                    bussiness.TotalFee = totalAmount;
                    bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
                    bussiness.Source = Convert.ToString(row["Payment Mode"]);


                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }
    public void createhtmlDailyCollection1(DataTable dt11, DataTable dt12, DataTable dt13, DataTable dt14, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            string date = (string)HttpContext.Current.Session["date"];
            decimal Cash3 = 0, Cheque3 = 0, Online3 = 0, DD3=0, Card3=0;
            decimal Cash = 0, Cheque = 0, Online = 0, DD = 0, Card = 0;
            decimal Cash1 = 0, Cheque1 = 0, Online1 = 0, DD1 = 0, Card1 = 0;
            decimal Cash2 = 0, Cheque2 = 0, Online2 = 0, DD2 = 0, Card2 = 0;
            string strg = "";
            string Username = "";

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            decimal Total = 0, CancelTotal = 0, Total2 = 0, Total3 = 0, Total4 = 0;
            // int count = 1;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
            OperationClass operation = new OperationClass();
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
            sb.Append("<td>");
            sb.Append("<div align='center' style='width:900px; font-size:21px; font-weight:bold; font-family:algerian;'>" + SchoolName + "</div>");
            sb.Append("<div align='center' style='width:900px; font-size:15px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
            sb.Append("<div align='center' style='width:900px;font-weight:bold; font-family:calibri;'><font size='3px'>" + HearderName + "-" + date + "</font></div></td></tr>");

            
            if (dt11 != null)
            {
                Int32 columncount = dt11.Columns.Count - MinusColumn;
                sb.Append("<Table border='1'  borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                if (dt11.Rows.Count <= 65536)
                {
                    int count = 1;
                    // sb.Append("<TD colspan='" + (dt.Columns.Count + 1) + "'>");

                    dt11.Columns["Std/Div"].ColumnName = "Standard/Div";

                    sb.Append("</td></TR><tr><td colspan='12'  align='center'>" + dt11.Rows[0]["Batch_code"] + "</td></tr><TR>");
                    sb.Append("<td>Sr.No.</td>");
                    for (Int32 z = 0; z < columncount - 3; z++)
                    {
                        sb.Append("<Td align='center' style='font-weight:bold;'>");
                        sb.Append("<B>");
                        sb.Append(dt11.Columns[z].ColumnName);
                        sb.Append("</B>");
                        sb.Append("</Td>");
                    }
                    sb.Append("</TR>");

                    // Get DataTable Column's Row 
                    foreach (DataRow row in dt11.Rows)
                    {
                        //Write in new row 
                        sb.Append("<TR>");
                        sb.Append("<td>" + count + "</td>");
                        for (int i = 0; i <= columncount - 4; i++)
                        {
                            
                            if (i == 6)
                            {
                                sb.Append("<Td align='right'>");
                                Total2 += Convert.ToDecimal(row[i]);
                            }
                            else
                                sb.Append("<Td align='left'>");
                            if (i == 0)
                            {
                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }


                            if (i == 8)
                            {
                                if (Convert.ToString(row["paymode"]) == "3")
                                {
                                    Username = operation.ExecuteScalar4Command(string.Format("select upper(name) as name from tbladmissionfeemaster where applicant_type='{0}'", Convert.ToString(row["User Name"])));
                                    //sb.Append(Username);
                                }
                                else
                                {
                                    Username = operation.ExecuteScalar4Command(string.Format("select upper(firstname) as name from tblUserDetail where userid={0}", Convert.ToString(row["User Name"])));
                                    //sb.Append(Username);
                                }
                            }

                            if (Convert.ToString(row["paymode"]) == "1" && i == 7)
                                Cash1 += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                            else if (Convert.ToString(row["paymode"]) == "3" && i == 7)
                                Online1 += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                            else if (Convert.ToString(row["paymode"]) == "2" && i == 7)
                                Cheque1 += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                            else if (Convert.ToString(row["paymode"]) == "4" && i == 7)
                                DD1 += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                            else if (Convert.ToString(row["paymode"]) == "5" && i == 7)
                                Card1 += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                            if (i == 0)
                            {
                                sb.Append(strg);
                            }
                            else if (i == 8)
                            {
                                //Username = operation.ExecuteScalar4Command(string.Format("select name as name from tbladmissionfeemaster where applicant_type='{0}'", Convert.ToString(row["user"])));
                                sb.Append(Username);
                            }
                            else
                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                            sb.Append("</Td>");

                        }
                        sb.Append("</TR>");
                        count++;
                    }
                    sb.Append("<TR>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cash&emsp;&emsp;" + Cash1 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cheque&emsp;&emsp;" + Cheque1 + "</Td>");
                    
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DD1 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Card1 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Online&emsp;&emsp;" + Online1 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='1'>Total&emsp;&emsp;" + Total2+ "</Td>");
                    sb.Append("</TR>");
                }
                sb.Append("</Table>");
                sb.Append("</font>");
            }
            sb.Append("<br/><br/>");
            if (dt12 != null)
            {
                Int32 columncount = dt12.Columns.Count - MinusColumn;
                sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                if (dt12.Rows.Count <= 65536)
                {
                    int count = 1;
                    // sb.Append("<TD colspan='" + (dt2.Columns.Count + 1) + "'>");

                    dt12.Columns["Std/Div"].ColumnName = "Standard/Div";
                    sb.Append("</td></TR><tr><td colspan='12'  align='center'>" + dt12.Rows[0]["Batch_code"] + "</td></tr><TR>");
                    sb.Append("<td>Sr.No.</td>");
                    for (Int32 z = 0; z < columncount - 3; z++)
                    {
                        sb.Append("<Td align='center' style='font-weight:bold;'>");
                        sb.Append("<B>");
                        sb.Append(dt12.Columns[z].ColumnName);
                        sb.Append("</B>");
                        sb.Append("</Td>");
                    }
                    sb.Append("</TR>");

                    // Get DataTable Column's Row 
                    foreach (DataRow row in dt12.Rows)
                    {
                        //Write in new row 
                        sb.Append("<TR>");
                        sb.Append("<td>" + count + "</td>");
                        for (int i = 0; i <= columncount - 4; i++)
                        {
                            
                             if (i == 6)
                            {
                                sb.Append("<Td align='right'>");
                                Total3 += Convert.ToDecimal(row[i]);
                            }
                                
                            else
                                sb.Append("<Td align='left'>");

                            if (i == 0)
                            {
                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }

                            
                             if (i == 8)
                            {
                                if (Convert.ToString(row["paymode"]) == "3")
                                {
                                    Username = operation.ExecuteScalar4Command(string.Format("select upper(name) as name from tbladmissionfeemaster where applicant_type='{0}'", Convert.ToString(row["User Name"])));
                                    //sb.Append(Username);
                                }
                                else
                                {
                                    Username = operation.ExecuteScalar4Command(string.Format("select upper(firstname) as name from tblUserDetail where userid={0}", Convert.ToString(row["User Name"])));
                                    //sb.Append(Username);
                                }
                            }
                            if (Convert.ToString(row["paymode"]) == "1" && i == 7)
                                Cash2 += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                            else if (Convert.ToString(row["paymode"]) == "3" && i == 7)
                                Online2 += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                            else if (Convert.ToString(row["paymode"]) == "2" && i == 7)
                                Cheque2 += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                            else if (Convert.ToString(row["paymode"]) == "4" && i == 7)
                                DD2 += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                            else if (Convert.ToString(row["paymode"]) == "5" && i == 7)
                                Card2 += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                            if (i == 0)
                            {
                                sb.Append(strg);
                            }
                            else if (i == 8)
                            {
                                //Username = operation.ExecuteScalar4Command(string.Format("select name as name from tbladmissionfeemaster where applicant_type='{0}'", Convert.ToString(row["user"])));
                                 sb.Append(Username);
                            }
                            else
                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                            sb.Append("</Td>");

                        }
                        sb.Append("</TR>");
                        count++;
                    }
                    sb.Append("<TR>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cash&emsp;&emsp;" + Cash2 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cheque&emsp;&emsp;" + Cheque2+ "</Td>");
                    
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DD2 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Card2 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Online&emsp;&emsp;" + Online2 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='1'>Total&emsp;&emsp;" + Total3 + "</Td>");
                    sb.Append("</TR>");
                }
                sb.Append("</Table>");
                sb.Append("</font>");
            }
            sb.Append("<br/><br/>");
            if (dt13 != null)
            {
                Int32 columncount = dt13.Columns.Count - MinusColumn;
                sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                if (dt13.Rows.Count <= 65536)
                {
                    int count = 1;
                    //   sb.Append("<TD colspan='" + (dt3.Columns.Count + 1) + "'>");

                    dt13.Columns["Std/Div"].ColumnName = "Standard/Div";
                    sb.Append("</td></TR><tr><td colspan='12'  align='center'>" + dt13.Rows[0]["Batch_code"] + "</td></tr><TR>");
                    sb.Append("<td>Sr.No.</td>");
                    for (Int32 z = 0; z < columncount - 3; z++)
                    {
                        sb.Append("<Td align='center' style='font-weight:bold;'>");
                        sb.Append("<B>");
                        sb.Append(dt13.Columns[z].ColumnName);
                        sb.Append("</B>");
                        sb.Append("</Td>");
                    }
                    sb.Append("</TR>");

                    // Get DataTable Column's Row 
                    foreach (DataRow row in dt13.Rows)
                    {
                        //Write in new row 
                        sb.Append("<TR>");
                        sb.Append("<td>" + count + "</td>");
                        for (int i = 0; i <= columncount - 4; i++)
                        {
                            
                            if (i == 6)
                            {
                                sb.Append("<Td align='right'>");
                                Total4 += Convert.ToDecimal(row[i]);
                            }

                            else
                                sb.Append("<Td align='left'>");
                            if (i == 0)
                            {
                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }


                            if (i == 8)
                            {
                                if (Convert.ToString(row["paymode"]) == "3")
                                {
                                    Username = operation.ExecuteScalar4Command(string.Format("select upper(name) as name from tbladmissionfeemaster where applicant_type='{0}'", Convert.ToString(row["User Name"])));
                                    //sb.Append(Username);
                                }
                                else
                                {
                                    Username = operation.ExecuteScalar4Command(string.Format("select upper(firstname) as name from tblUserDetail where userid={0}", Convert.ToString(row["User Name"])));
                                    //sb.Append(Username);
                                }
                            }

                            if (Convert.ToString(row["paymode"]) == "1" && i == 7)
                                Cash3 += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                            else if (Convert.ToString(row["paymode"]) == "3" && i == 7)
                                Online3 += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                            else if (Convert.ToString(row["paymode"]) == "2" && i == 7)
                                Cheque3 += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                            else if (Convert.ToString(row["paymode"]) == "4" && i == 7)
                                DD3 += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                            else if (Convert.ToString(row["paymode"]) == "5" && i == 7)
                                Card3 += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                            if (i == 0)
                            {
                                sb.Append(strg);
                            }
                            else if (i == 8)
                            {
                                //Username = operation.ExecuteScalar4Command(string.Format("select name as name from tbladmissionfeemaster where applicant_type='{0}'", Convert.ToString(row["user"])));
                                sb.Append(Username);
                            }
                            else
                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                            sb.Append("</Td>");

                        }
                        sb.Append("</TR>");
                        count++;
                    }
                    sb.Append("<TR>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cash&emsp;&emsp;" + Cash3 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cheque&emsp;&emsp;" + Cheque3 + "</Td>");
                    
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DD3 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Card3 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Online&emsp;&emsp;" + Online3 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='1'>Total&emsp;&emsp;" + Total4 + "</Td>");
                    sb.Append("</TR>");
                }
                sb.Append("</Table>");
                sb.Append("</font>");
            }
            sb.Append("<br/><br/>");

            if (dt14 != null)
            {
                Int32 columncount = dt14.Columns.Count - MinusColumn;
                sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                if (dt14.Rows.Count <= 65536)
                {
                    int count = 1;
                    // sb.Append("<TD colspan='" + (dt4.Columns.Count + 1) + "'>");

                    dt14.Columns["Std/Div"].ColumnName = "Standard/Div";
                    sb.Append("</td></TR><tr><td colspan='12' align='center'>" + dt14.Rows[0]["Batch_code"] + "</td></tr><TR>");
                    sb.Append("<td>Sr.No.</td>");
                    for (Int32 z = 0; z < columncount - 3; z++)
                    {
                        sb.Append("<Td align='center' style='font-weight:bold;'>");
                        sb.Append("<B>");
                        sb.Append(dt14.Columns[z].ColumnName);
                        sb.Append("</B>");
                        sb.Append("</Td>");
                    }
                    sb.Append("</TR>");

                    // Get DataTable Column's Row 
                    foreach (DataRow row in dt14.Rows)
                    {
                        //Write in new row 
                        sb.Append("<TR>");
                        sb.Append("<td>" + count + "</td>");
                        for (int i = 0; i <= columncount - 4; i++)
                        {
                             if (i == 6)
                            {
                                sb.Append("<Td align='right'>");
                                Total += Convert.ToDecimal(row[i]);
                            }
                            else
                                sb.Append("<Td align='left'>");

                            if (i == 0)
                            {
                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }

                            if (i == 8)
                            {
                                if (Convert.ToString(row["paymode"]) == "3")
                                {
                                    Username = operation.ExecuteScalar4Command(string.Format("select upper(name) as name from tbladmissionfeemaster where applicant_type='{0}'", Convert.ToString(row["User Name"])));
                                    //sb.Append(Username);
                                }
                                else
                                {
                                    Username = operation.ExecuteScalar4Command(string.Format("select upper(firstname) as name from tblUserDetail where userid={0}", Convert.ToString(row["User Name"])));
                                    //sb.Append(Username);
                                }
                            }
                            if (Convert.ToString(row["paymode"]) == "1" && i == 7)
                                Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                            else if (Convert.ToString(row["paymode"]) == "3" && i == 7)
                                Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                            else if (Convert.ToString(row["paymode"]) == "2" && i == 7)
                                Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                            else if (Convert.ToString(row["paymode"]) == "4" && i == 7)
                                DD += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                            else if (Convert.ToString(row["paymode"]) == "5" && i == 7)
                                Card += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);



                            if (i == 0)
                            {
                                sb.Append(strg);
                            }
                            else if (i == 8)
                            {
                                //Username = operation.ExecuteScalar4Command(string.Format("select name as name from tbladmissionfeemaster where applicant_type='{0}'", Convert.ToString(row["user"])));
                                sb.Append(Username);
                            }
                            else
                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                            sb.Append("</Td>");

                        }
                        sb.Append("</TR>");
                        count++;
                    }
                    sb.Append("<TR>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cash&emsp;&emsp;" + Cash + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cheque&emsp;&emsp;" + Cheque + "</Td>");
                    
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DD + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Card + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Online&emsp;&emsp;" + Online + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='1'>Total&emsp;&emsp;" + Total + "</Td>");
                    sb.Append("</TR>");
                }
                sb.Append("</Table>");
                sb.Append("</font>");
            }
            
            decimal alltotal = Total + Total2 + Total3 + Total4;
            decimal Cashall = 0, Chequeall = 0,Onlineall=0, DDall=0, Cardall=0;
            Cashall = Cash + Cash1 + Cash2 + Cash3;
            Chequeall = Cheque1 + Cheque2 + Cheque3 + Cheque;
            Onlineall = Online + Online1 + Online2 + Online3;
            DDall = DD + DD1 + DD2 + DD3;
            Cardall = Card + Card1 + Card2 + Card3;

            sb.Append("<br/><br/>");
            sb.Append("<table  border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'>");
            sb.Append("<tr><td colspan='12' align='center'><b>TOTAL</b></td></tr>");
            sb.Append("<TR>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cash&emsp;&emsp;" + Cashall + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cheque&emsp;&emsp;" + Chequeall + "</Td>");
            
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DDall + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Cardall + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Online&emsp;&emsp;" + Onlineall + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Total&emsp;&emsp;" + alltotal + "</Td>");
            sb.Append("</TR>");
            sb.Append("</Table>");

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
    public static void ViewFile1(string startdate, string enddate)
    {
        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        Reports_Dailyuserwise dr = new Reports_Dailyuserwise();
        try
        {
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");


            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");


                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");
            }
            OperationClass operation = new OperationClass();
            DataTable dtadmission1 = (DataTable)HttpContext.Current.Session["dt11"];
            DataTable dtadmission2 = (DataTable)HttpContext.Current.Session["dt12"];
            DataTable dtadmission3 = (DataTable)HttpContext.Current.Session["dt13"];
            DataTable dtadmission4 = (DataTable)HttpContext.Current.Session["dt14"];


            dr.createhtmlDailyCollection1(dtadmission1, dtadmission2, dtadmission3, dtadmission4, "DailyCollectionUserWiseReport", "Daily Collection UserWise Report", 0);
        }
        catch (Exception)
        {
            throw;
        }

    }

    
    [WebMethod]
    public static List<BusinessEntities> getprimary(string batchcode, string startdate, string enddate, string userid, string modeofpay)
    {
        OperationClass op = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        string Month = "";
        string Month1 = "";
        string selectstatement = "";
        DateTime datestart = new DateTime();
        DataTable dtadmission2 = new DataTable();

        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        string condition = "", condition1 = "", usercondition = "",username="";
        try
        {
            if (batchcode == "2")
            {
                if (startdate != "" && enddate == "")
                {
                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    startdate = datestart.ToString("MM/dd/yyyy");
                    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
                }
                if (startdate != "" && enddate != "")
                {
                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    startdate = datestart.ToString("MM/dd/yyyy");

                    dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    enddate = dateend.ToString("MM/dd/yyyy");

                    condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
                    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
                }

                condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'pri%' ";

                condition += "and  ltrim(rtrim(a.Batch_Code)) like 'pri%' ";

                if (userid.ToUpper().Trim() != "0")
                {
                    // Comment: Denver
                    //usercondition = string.Format("(a.created_by={0} or a.modified_by={0}) and isnull(a.modified_by,{0})={0} and ", userid);
                    usercondition = string.Format(" and (a.created_by={0})  ", userid);
                }


            }
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            if (modeofpay == "1") //cash
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II' ,a.created_by 'User Name' 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name 
and  a.Division=d.division and  ISNULL(a.Cheque_DD_No, 0) = 0 and ISNULL(a.Bank_Name,'')='' and ISNULL(a.Branch,'')=''
{2} {3} and a.paymentmode=1 and a.batch_code in ({4})
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees 'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II' ,a.created_by 'User Name' 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and  ISNULL(a.Cheque_DD_No, 0) = 0 and ISNULL(a.Bank_Name,'')='' and ISNULL(a.Branch,'')='' 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name  and a.paymentmode=1 and a.batch_code in ({4})
{0} {3}order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition,BatchCodeList);
            }
            else if (modeofpay == "2") //cheque
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II' ,a.created_by 'User Name' 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division 
and ISNULL(a.Cheque_DD_No, 0) != 0  {2} {3} and a.paymentmode=2 and a.batch_code in ({4})
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees 'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II' ,a.created_by 'User Name' 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and ISNULL(a.Cheque_DD_No, 0) != 0 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name  and a.paymentmode=2 and a.batch_code in ({4})
{0} {3}order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition, BatchCodeList);
            }
            else if (modeofpay == "3") //online
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name' 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division and a.paymentmode=3 and a.batch_code in ({4})  {2} {3}
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and a.paymentmode=3 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name and a.batch_code in ({4})
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition, BatchCodeList);
            }
            else if (modeofpay == "4") //dd
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II' ,a.created_by 'User Name' 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division
and ISNULL(a.Cheque_DD_No, 0) != 0  {2} {3} and a.paymentmode=4 and a.batch_code in ({4})
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees 'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II' ,a.created_by 'User Name' 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and ISNULL(a.Cheque_DD_No, 0) != 0 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name  and a.paymentmode=4 and a.batch_code in ({4})
{0} {3}order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition, BatchCodeList);
            }
            else if (modeofpay == "5") //card
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name' 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division and a.paymentmode=5 and a.batch_code in ({4}) {2} {3}
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and a.paymentmode=5 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name and a.batch_code in ({4})
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition, BatchCodeList);
            }

            else  //both
            {

                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II' ,a.created_by 'User Name' 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division and a.batch_code in ({4}) {2} {3}
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees 'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II' ,a.created_by 'User Name' 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name and a.batch_code in ({4})
{0} {3}order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition, BatchCodeList);
            }
            decimal Cash = 0, Cheque = 0, Online = 0, DD=0, Card=0;


            dtadmission2 = op.GetTable4Command(selectstatement);

            if (dtadmission2.Rows.Count > 0)
            {
                dtadmission2.Columns.AddRange(new DataColumn[]{
                    new DataColumn("Month"),
                    });
                DataRow row1 = dtadmission2.NewRow();
                foreach (DataRow dr in dtadmission2.Rows)
                {

                    if (Convert.ToString(dr["Fee Type"]).ToUpper() == "ADMISSION")
                    {
                        Int32 intMonth = Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));
                        if (intMonth != 0)
                            Month = op.GetMonth(6);
                        for (int i = 0; i < intMonth; i++)
                        {
                            if (i == intMonth - 1)
                                if (intMonth <= 6)
                                {
                                    if ((i + 6) != 6)
                                        Month = Month + "-" + op.GetMonth(i + 6) + "|" + intMonth;
                                }
                                else
                                    Month = Month + "-" + op.GetMonth(i - 6) + "|" + intMonth;
                        }
                    }
                    else if (Convert.ToString(dr["Fee Type"]) == "TU/CM/T-II/EX/IN")
                    {
                        string previousmonth = op.ExecuteScalar4Command(string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1} and isnull(iscancelled,0)=0", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                        string NoofMonth_fee = op.ExecuteScalar4Command(string.Format(@"select sum(No_Month_Fees) from  tblfeemaster where applicant_no={0} and fee_type=9 and acadmic_year={1} and id<{2}", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dr["id"])));
                        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);
                        Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                        Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));

                        if (intMonth <= 6)
                        {
                            Month = op.GetMonth(PMonth + 6);
                            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                                Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                        }
                        else
                        {
                            intMonth = PMonth + 6;
                            if (intMonth <= 6)
                            {
                                Month = op.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                            }
                            else
                            {
                                if (intMonth > 12)
                                    Month = op.GetMonth(intMonth - 12);
                                else
                                    Month = op.GetMonth(intMonth);
                                int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                                for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                {
                                    if (i == (MonthNew + intMonth) - 1)
                                    {
                                        if (i > 12)
                                            Month = Month + "-" + op.GetMonth(i - 12);
                                        else
                                            Month = Month + "-" + op.GetMonth(i);

                                    }
                                }
                            }
                        }                     
                    }
                    if (Month.Length == 6)
                        Month = Month.Remove(0, 1);

                    dr["Month"] = Month;
                    Month = "";
                }


                //data = dtadmission.DefaultView.ToTable(true, "Sr", "Receipt No", "Date", "Student Code", "Name", "Std", "Roll No", "Fee Type", "Amount");
               // data1 = dtadmission2.DefaultView.ToTable(true, "Student Code", "Name", "Std", "Roll No", "Receipt No", "Fee Type", "Date", "payment", "Amount", "Batch_Code", "User", "paymode");
                data1 = dtadmission2.DefaultView.ToTable(true, "Date", "Student Name", "Std/Div", "Roll No", "Receipt No", "Fee Type", "Amount", "Payment Mode", "User Name", "Student Code", "Batch_Code", "paymode");
                
                HttpContext.Current.Session["dt12"] = data1;
                DataTable dtadmission12;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission2.Rows)
                {
                    bussiness = new BusinessEntities();
                    string terms = "";
                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    if (Convert.ToString(row["paymode"]) == "3")
                    {
                        username = string.Format("select name as name from tbladmissionfeemaster where applicant_type='{0}'", Convert.ToString(row["User Name"]));
                        dtadmission12 = op.GetTable4Command(username);
                    }

                    else
                    {
                        username = string.Format("select firstname as name from tblUserDetail where userid={0}", Convert.ToString(row["User Name"]));
                        dtadmission12 = op.GetTable4Command(username);
                    }

                    string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.Date = s;
                    bussiness.StuSchool = Convert.ToString(dtadmission12.Rows[0][0]);
                    bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                    bussiness.strClass = Convert.ToString(row["Std/Div"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Student Name"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student code"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["fee type"]);
                    bussiness.institute = Convert.ToString(row["INSTITUTE"]);
                    string admin_type;
                    if (Convert.ToString(row["fee type"]) == "Admission")
                    {
                        if (Convert.ToInt32(row["isrenewed"]) == 0)
                        {
                            admin_type = "New";
                        }
                        else
                        {
                            admin_type = "ReNew";
                        }
                    }
                    else
                    {
                        admin_type = "-";
                    }
                    if (Convert.ToString(row["Term Fee I"]) != "0.00")
                    {
                        terms += " Term-I";
                    }
                    if (Convert.ToString(row["Term Fee II"]) != "0.00")
                    {
                        terms += " Term-II";
                    }
                    if (Convert.ToString(row["paymode"]) == "1")
                        Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "3")
                        Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "2")
                        Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "4")
                        DD += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "5")
                        Card += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    bussiness.NewAmount = Cash;
                    bussiness.NEWAmount = Cheque;
                    bussiness.GrandBus = Online;
                    bussiness.GrandExam = DD;
                    bussiness.GrandDance = Card;

                    bussiness.Address = terms;
                    bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
                    bussiness.Destination = admin_type;
                    bussiness.TotalFee = totalAmount;
                    bussiness.Source = Convert.ToString(row["Payment Mode"]);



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
    public static List<BusinessEntities> getsecondary(string batchcode, string startdate, string enddate, string userid, string modeofpay)
    {
        OperationClass op = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        string selectstatement = "";
        DateTime datestart = new DateTime();
        DataTable dtadmission3 = new DataTable();
        string Month = "";
        string Month1 = "";
        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        string condition = "", condition1 = "", usercondition = "",username="";
        try
        {
            if (batchcode == "3")
            {
                if (startdate != "" && enddate == "")
                {
                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    startdate = datestart.ToString("MM/dd/yyyy");
                    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
                }
                if (startdate != "" && enddate != "")
                {
                    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    startdate = datestart.ToString("MM/dd/yyyy");

                    dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    enddate = dateend.ToString("MM/dd/yyyy");

                    condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
                    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
                }

                condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'seco%' ";

                condition += "and  ltrim(rtrim(a.Batch_Code)) like 'seco%' ";

                if (userid.ToUpper().Trim() != "0")
                {
                    // Comment: Denver
                    //usercondition = string.Format("(a.created_by={0} or a.modified_by={0}) and isnull(a.modified_by,{0})={0} and ", userid);
                    usercondition = string.Format(" and (a.created_by={0})  ", userid);
                }

            }
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            if (modeofpay == "1") //cash
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE ,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II' ,a.created_by 'User Name' 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name 
and  a.Division=d.division and  ISNULL(a.Cheque_DD_No, 0) = 0 and ISNULL(a.Bank_Name,'')=''
and ISNULL(a.Branch,'')='' {2} {3} and a.paymentmode=1 and a.batch_code in ({4})
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name' 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and  ISNULL(a.Cheque_DD_No, 0) = 0 and ISNULL(a.Bank_Name,'')='' and ISNULL(a.Branch,'')=''
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name  and a.paymentmode=1 and a.batch_code in ({4})
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition, BatchCodeList);
            }
            else if (modeofpay == "2") //cheque
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'  
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  
a.Division=d.division and ISNULL(a.Cheque_DD_No, 0) != 0 {2} {3} and a.paymentmode=2 and a.batch_code in ({4})
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name' 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode)  and ISNULL(a.Cheque_DD_No, 0) != 0
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name  and a.paymentmode=2 and a.batch_code in ({4})
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition, BatchCodeList);
            }
            else if (modeofpay == "3") //online
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name' 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division and a.paymentmode=3 and a.batch_code in ({4}) {2} {3}
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and a.paymentmode=3 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year
and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name and a.batch_code in ({4})
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition, BatchCodeList);
            }

            else if (modeofpay == "4") //dd
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'  
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and 
a.Division=d.division and ISNULL(a.Cheque_DD_No, 0) != 0 {2} {3} and a.paymentmode=4 and a.batch_code in ({4})
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name' 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode)  and ISNULL(a.Cheque_DD_No, 0) != 0
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name  and a.paymentmode=4 and a.batch_code in ({4})
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition, BatchCodeList);
            }
            else if (modeofpay == "5") //card
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name' 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division and a.paymentmode=5 and a.batch_code in ({4}) {2} {3}
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and a.paymentmode=5 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name and a.batch_code in ({4})
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition, BatchCodeList);
            }

            else  //both
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE, 
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II' ,a.created_by 'User Name' 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division and a.batch_code in ({4}) {2} {3}
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name' 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name and a.batch_code in ({4})
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition, BatchCodeList);
            }
            decimal Cash = 0, Cheque = 0, Online = 0, DD=0, Card=0;


            dtadmission3 = op.GetTable4Command(selectstatement);

            if (dtadmission3.Rows.Count > 0)
            {
                dtadmission3.Columns.AddRange(new DataColumn[]{
                    new DataColumn("Month"),
                    });
                DataRow row1 = dtadmission3.NewRow();

                foreach (DataRow dr in dtadmission3.Rows)
                {

                    if (Convert.ToString(dr["Fee Type"]).ToUpper() == "ADMISSION")
                    {
                        Int32 intMonth = Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));
                        if (intMonth != 0)
                            Month = op.GetMonth(6);
                        for (int i = 0; i < intMonth; i++)
                        {
                            if (i == intMonth - 1)
                                if (intMonth <= 6)
                                {
                                    if ((i + 6) != 6)
                                        Month = Month + "-" + op.GetMonth(i + 6) + "|" + intMonth;
                                }
                                else
                                    Month = Month + "-" + op.GetMonth(i - 6) + "|" + intMonth;
                        }
                    }
                    else if (Convert.ToString(dr["Fee Type"]) == "TU/CM/T-II/EX/IN")
                    {
                        string previousmonth = op.ExecuteScalar4Command(string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1} and isnull(iscancelled,0)=0", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                        string NoofMonth_fee = op.ExecuteScalar4Command(string.Format(@"select sum(No_Month_Fees) from  tblfeemaster where applicant_no={0} and fee_type=9 and acadmic_year={1} and id<{2}", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dr["id"])));
                        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);
                        Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                        Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));

                        if (intMonth <= 6)
                        {
                            Month = op.GetMonth(PMonth + 6);
                            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                                Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                        }
                        else
                        {
                            intMonth = PMonth + 6;
                            if (intMonth <= 6)
                            {
                                Month = op.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                            }
                            else
                            {
                                if (intMonth > 12)
                                    Month = op.GetMonth(intMonth - 12);
                                else
                                    Month = op.GetMonth(intMonth);
                                int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                                for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                {
                                    if (i == (MonthNew + intMonth) - 1)
                                    {
                                        if (i > 12)
                                            Month = Month + "-" + op.GetMonth(i - 12);
                                        else
                                            Month = Month + "-" + op.GetMonth(i);

                                    }
                                }
                            }
                        }                       
                    }
                    if (Month.Length == 6)
                        Month = Month.Remove(0, 1);

                    dr["Month"] = Month;
                    Month = "";
                }

                //data = dtadmission.DefaultView.ToTable(true, "Sr", "Receipt No", "Date", "Student Code", "Name", "Std", "Roll No", "Fee Type", "Amount");
               // data1 = dtadmission3.DefaultView.ToTable(true, "Student Code", "Name", "Std", "Roll No", "Receipt No", "Fee Type", "Date", "payment", "Amount", "Batch_Code", "User", "paymode");
                data1 = dtadmission3.DefaultView.ToTable(true, "Date", "Student Name", "Std/Div", "Roll No", "Receipt No", "Fee Type", "Amount", "Payment Mode", "User Name", "Student Code", "Batch_Code", "paymode");
                
                HttpContext.Current.Session["dt13"] = data1;
                DataTable dtadmission12;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission3.Rows)
                {
                    bussiness = new BusinessEntities();
                    string terms = "";
                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    if (Convert.ToString(row["paymode"]) == "3")
                    {
                        username = string.Format("select name as name from tbladmissionfeemaster where applicant_type='{0}'", Convert.ToString(row["User Name"]));
                        dtadmission12 = op.GetTable4Command(username);
                    }

                    else
                    {
                        username = string.Format("select firstname as name from tblUserDetail where userid={0}", Convert.ToString(row["User Name"]));
                        dtadmission12 = op.GetTable4Command(username);
                    }


                    string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.Date = s;
                    bussiness.StuSchool = Convert.ToString(dtadmission12.Rows[0][0]);
                    bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                    bussiness.strClass = Convert.ToString(row["Std/Div"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Student Name"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student code"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["fee type"]);
                    bussiness.institute = Convert.ToString(row["INSTITUTE"]);
                    string admin_type;
                    if (Convert.ToString(row["fee type"]) == "Admission")
                    {
                        if (Convert.ToInt32(row["isrenewed"]) == 0)
                        {
                            admin_type = "New";
                        }
                        else
                        {
                            admin_type = "ReNew";
                        }
                    }
                    else
                    {
                        admin_type = "-";
                    }
                    if (Convert.ToString(row["Term Fee I"]) != "0.00")
                    {
                        terms += " Term-I";
                    }
                    if (Convert.ToString(row["Term Fee II"]) != "0.00")
                    {
                        terms += " Term-II";
                    }
                    if (Convert.ToString(row["paymode"]) == "1")
                        Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "3")
                        Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "2")
                        Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "4")
                        DD += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "5")
                        Card += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    bussiness.NewAmount = Cash;
                    bussiness.NEWAmount = Cheque;
                    bussiness.GrandBus = Online;
                    bussiness.GrandExam = DD;
                    bussiness.GrandDance = Card;

                    bussiness.Address = terms;
                    // bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.Destination = admin_type;
                    bussiness.TotalFee = totalAmount;
                    bussiness.Source = Convert.ToString(row["Payment Mode"]);
                    bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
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
    public static List<BusinessEntities> getkinder(string batchcode, string startdate, string enddate, string userid, string modeofpay)
    {
        OperationClass op = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        string selectstatement = "";
        DateTime datestart = new DateTime();
        DataTable dtadmission4 = new DataTable();
        string Month = "";
        string Month1 = "";
        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        string condition = "", condition1 = "", usercondition = "",username="";
        try
        {

            if (startdate != "" && enddate == "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
            }

            condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'JR%' ";

            condition += "and  ltrim(rtrim(a.Batch_Code)) like 'JR%' ";


            if (userid.ToUpper().Trim() != "0")
            {
                // Comment: Denver
                //usercondition = string.Format("(a.created_by={0} or a.modified_by={0}) and isnull(a.modified_by,{0})={0} and ", userid);
                usercondition = string.Format(" and (a.created_by={0})  ", userid);
            }

            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";

            if (modeofpay == "1") //cash
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'    
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name
and  a.Division=d.division and  ISNULL(a.Cheque_DD_No, 0) = 0 and ISNULL(a.Bank_Name,'')='' and ISNULL(a.Branch,'')='' 
{2} {3}  and a.paymentmode=1 and a.batch_code in ({4})
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and  ISNULL(a.Cheque_DD_No, 0) = 0 and ISNULL(a.Bank_Name,'')='' and ISNULL(a.Branch,'')='' 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name and a.paymentmode=1 and a.batch_code in ({4})
{0} {3}order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition, BatchCodeList);
            }
            else if (modeofpay == "2") //cheque
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'   
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and
a.Division=d.division and ISNULL(a.Cheque_DD_No, 0) != 0  {2} {3}  and a.paymentmode=2 and a.batch_code in ({4})
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II' ,a.created_by 'User Name' 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and ISNULL(a.Cheque_DD_No, 0) != 0 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name and a.paymentmode=2 and a.batch_code in ({4})
{0} {3}order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition, BatchCodeList);
            }
            else if (modeofpay == "3") //online
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name' 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name
and  a.Division=d.division and a.paymentmode=3 and a.batch_code in ({4}) {2} {3}
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and a.paymentmode=3 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name and a.batch_code in ({4})
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition, BatchCodeList);
            }
            else if (modeofpay == "4") //dd
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'   
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name 
and  a.Division=d.division and ISNULL(a.Cheque_DD_No, 0) != 0  {2} {3}  and a.paymentmode=4 and a.batch_code in ({4})
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II' ,a.created_by 'User Name' 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and ISNULL(a.Cheque_DD_No, 0) != 0 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name and a.paymentmode=4 and a.batch_code in ({4})
{0} {3}order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition, BatchCodeList);
            }
            else if (modeofpay == "5") //card
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name' 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name 
and  a.Division=d.division and a.paymentmode=5 and a.batch_code in ({4}) {2} {3}
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and a.paymentmode=5 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name and a.batch_code in ({4})
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition, BatchCodeList);
            }
            else
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name as 'Student Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II' ,a.created_by 'User Name'   
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and a.batch_code in ({4}) and  a.Division=d.division {2} {3} 
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name as 'Student Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std/Div',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end collate database_default 'Payment Mode',a.paymentmode as paymode, 
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II',a.created_by 'User Name'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name and a.batch_code in ({4})
{0} {3}order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition, BatchCodeList);
            }
            decimal Cash = 0, Cheque = 0, Online = 0, DD=0, Card=0;


            dtadmission4 = op.GetTable4Command(selectstatement);

            if (dtadmission4.Rows.Count > 0)
            {
                dtadmission4.Columns.AddRange(new DataColumn[]{
                    new DataColumn("Month"),
                    });
                DataRow row1 = dtadmission4.NewRow();

                foreach (DataRow dr in dtadmission4.Rows)
                {

                    if (Convert.ToString(dr["Fee Type"]).ToUpper() == "ADMISSION")
                    {
                        Int32 intMonth = Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));
                        if (intMonth != 0)
                            Month = op.GetMonth(6);
                        for (int i = 0; i < intMonth; i++)
                        {
                            if (i == intMonth - 1)
                                if (intMonth <= 6)
                                {
                                    if ((i + 6) != 6)
                                        Month = Month + "-" + op.GetMonth(i + 6) + "|" + intMonth;
                                }
                                else
                                    Month = Month + "-" + op.GetMonth(i - 6) + "|" + intMonth;
                        }
                    }
                    else if (Convert.ToString(dr["Fee Type"]) == "TU/CM/T-II/EX/IN")
                    {
                        string previousmonth = op.ExecuteScalar4Command(string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1} and isnull(iscancelled,0)=0", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                        string NoofMonth_fee = op.ExecuteScalar4Command(string.Format(@"select sum(No_Month_Fees) from  tblfeemaster where applicant_no={0} and fee_type=9 and acadmic_year={1} and id<{2}", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dr["id"])));
                        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);
                        Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                        Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));

                        if (intMonth <= 6)
                        {
                            Month = op.GetMonth(PMonth + 6);
                            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                                Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                        }
                        else
                        {
                            intMonth = PMonth + 6;
                            if (intMonth <= 6)
                            {
                                Month = op.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                            }
                            else
                            {
                                if (intMonth > 12)
                                    Month = op.GetMonth(intMonth - 12);
                                else
                                    Month = op.GetMonth(intMonth);
                                int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                                for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                {
                                    if (i == (MonthNew + intMonth) - 1)
                                    {
                                        if (i > 12)
                                            Month = Month + "-" + op.GetMonth(i - 12);
                                        else
                                            Month = Month + "-" + op.GetMonth(i);

                                    }
                                }
                            }
                        }
                        //    Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                        //    Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));

                        //    if (intMonth > 6)
                        //    {
                        //        Month = operation.GetMonth(PMonth + 6);
                        //        if (Month != "")
                        //        {
                        //            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                        //                Month = Month + "-" + operation.GetMonth(Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 6 + NMonth - 1);
                        //        }
                        //        else
                        //        {
                        //            if (intMonth >= 12)
                        //            {
                        //                intMonth = intMonth - 6 - Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));
                        //                Month = operation.GetMonth(intMonth);
                        //            }
                        //            else
                        //            {
                        //                Month = operation.GetMonth(intMonth - 6 - Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"])));
                        //            }
                        //            int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                        //            for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                        //            {
                        //                if (i == (MonthNew + intMonth) - 1)
                        //                {
                        //                    if (i > 12)
                        //                        Month = Month + "-" + operation.GetMonth(i + MonthNew - 12);
                        //                    else
                        //                        Month = Month + "-" + operation.GetMonth(i);
                        //                }
                        //            }
                        //        }
                        //    }
                        //    else if (intMonth <= 6 && intMonth != 0)
                        //    {
                        //        intMonth = PMonth + 6;
                        //        if (intMonth <= 6)
                        //        {
                        //            Month = operation.GetMonth(PMonth + 6);
                        //            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                        //                Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                        //        }
                        //        else
                        //        {
                        //            if (intMonth > 12)
                        //            {
                        //                intMonth = intMonth - 12;
                        //            }
                        //            Month = operation.GetMonth(intMonth);
                        //            int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                        //            for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                        //            {
                        //                if (i == (MonthNew + intMonth) - 1)
                        //                {
                        //                    if (i > 12)
                        //                        Month = Month + "-" + operation.GetMonth(i - 12);
                        //                    else
                        //                        Month = Month + "-" + operation.GetMonth(i);

                        //                }
                        //            }
                        //        }
                        //    }
                    }
                    if (Month.Length == 6)
                        Month = Month.Remove(0, 1);

                    dr["Month"] = Month;
                    Month = "";
                }

                //data = dtadmission.DefaultView.ToTable(true, "Sr", "Receipt No", "Date", "Student Code", "Name", "Std", "Roll No", "Fee Type", "Amount");
              //  data1 = dtadmission4.DefaultView.ToTable(true, "Student Code", "Name", "Std", "Roll No", "Receipt No", "Fee Type", "Date", "payment", "Amount", "Batch_Code", "User", "paymode");
                data1 = dtadmission4.DefaultView.ToTable(true, "Date", "Student Name", "Std/Div", "Roll No", "Receipt No", "Fee Type", "Amount", "Payment Mode", "User Name", "Student Code", "Batch_Code", "paymode");
                
                HttpContext.Current.Session["dt14"] = data1;
                DataTable dtadmission12;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission4.Rows)
                {
                    bussiness = new BusinessEntities();
                    string terms = "";
                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    if (Convert.ToString(row["paymode"]) == "3")
                    {
                        username = string.Format("select name as name from tbladmissionfeemaster where applicant_type='{0}'", Convert.ToString(row["User Name"]));
                        dtadmission12 = op.GetTable4Command(username);
                    }

                    else
                    {
                        username = string.Format("select firstname as name from tblUserDetail where userid={0}", Convert.ToString(row["User Name"]));
                        dtadmission12 = op.GetTable4Command(username);
                    }


                    string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.Date = s;
                    bussiness.StuSchool = Convert.ToString(dtadmission12.Rows[0][0]);
                    bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                    bussiness.strClass = Convert.ToString(row["Std/Div"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Student Name"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student code"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["fee type"]);
                    bussiness.institute = Convert.ToString(row["INSTITUTE"]);
                    string admin_type;
                    if (Convert.ToString(row["fee type"]) == "Admission")
                    {
                        if (Convert.ToInt32(row["isrenewed"]) == 0)
                        {
                            admin_type = "New";
                        }
                        else
                        {
                            admin_type = "ReNew";
                        }
                    }
                    else
                    {
                        admin_type = "-";
                    }
                    if (Convert.ToString(row["Term Fee I"]) != "0.00")
                    {
                        terms += " Term-I";
                    }
                    if (Convert.ToString(row["Term Fee II"]) != "0.00")
                    {
                        terms += " Term-II";
                    }
                    if (Convert.ToString(row["paymode"]) == "1")
                        Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "3")
                        Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "2")
                        Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "4")
                        DD += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["paymode"]) == "5")
                        Card += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    bussiness.NewAmount = Cash;
                    bussiness.NEWAmount = Cheque;
                    bussiness.GrandBus = Online;
                    bussiness.GrandExam = DD;
                    bussiness.GrandDance = Card;

                    bussiness.Address = terms;
                    bussiness.Destination = admin_type;
                    bussiness.TotalFee = totalAmount;
                    bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
                    bussiness.Source = Convert.ToString(row["Payment Mode"]);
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
    public static List<string> GetUsers(string startdate, string enddate)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        try
        {
            string condition = "", orderClause = "";
            string userType = string.Empty;
            string selectstatement = string.Empty;
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            string qry = string.Format(@"declare @GroupId int = 5;
declare @AdminGroup int = 1;
declare @Result int = -1;
select @GroupId = (select b.GroupId
from tblusermaster a, tblUserDetail b
where a.UserId = b.UserId and a.UserId = {0});
--select @GroupId;
if(@GroupId = @AdminGroup)
begin
	select @Result = 1;
end	-- end if
else
begin
	select @Result = 0;
end		-- end else
select @Result;
", Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()));
            userType = operation.ExecuteScalar4Command(qry).ToString();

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

            if (userType == "1")
            {                
                selectstatement = string.Format(@"select distinct a.created_by,a.modified_by
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c 
where a.batch_code=b.batchcode and a.class_name=b.batch_for and a.Acadmic_Year = c.CompanyCode and  b.Acadmic_Year = c.CompanyCode and
 a.Acadmic_Year =  b.Acadmic_Year and  fee_paid != '0.00' and a.batch_code in ({2})  {0}
union all
select a.created_by,a.modified_by
from tblbatchmaster c,tblcompanymaster d,tblfeemaster a left outer join tblstudentmaster b on a.applicant_no = convert(varchar(12),b.Student_Code)
where a.batch_code = c.batchcode and a.Acadmic_Year=d.CompanyCode and a.Acadmic_Year=b.Acadmic_Year 
and b.Acadmic_Year = d.CompanyCode and a.class_id=c.batch_for and a.batch_code in ({2}) {0}", condition, orderClause, BatchCodeList);
            }
            else if (userType == "0")
            {
                selectstatement = string.Format(@"select distinct a.created_by,a.modified_by
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c 
where a.batch_code=b.batchcode and a.class_name=b.batch_for and a.Acadmic_Year = c.CompanyCode and  b.Acadmic_Year = c.CompanyCode and
 a.Acadmic_Year =  b.Acadmic_Year and  fee_paid != '0.00'  {0}  and a.Created_By = {2} and a.batch_code in ({3})
union all
select a.created_by,a.modified_by
from tblbatchmaster c,tblcompanymaster d,tblfeemaster a left outer join tblstudentmaster b on a.applicant_no = convert(varchar(12),b.Student_Code)
where a.batch_code = c.batchcode and a.Acadmic_Year=d.CompanyCode and a.Acadmic_Year=b.Acadmic_Year 
and b.Acadmic_Year = d.CompanyCode and a.class_id=c.batch_for {0} and a.batch_code in ({3}) and a.Created_By = {2};", condition, orderClause, Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()), BatchCodeList);
            }
            DataTable dtadmission = operation.GetTable4Command(selectstatement);
            DataTable finaldata = new DataTable();
            finaldata.Columns.Add("userid");
            finaldata.Columns.Add("username");

            DataView view = new DataView(dtadmission);
            DataTable distinctValues = view.ToTable(true, "created_by");
            for (int i = 0; i < distinctValues.Rows.Count; i++)
            {
                if (Convert.ToString(distinctValues.Rows[i][0]) != "")
                {
                    //string sql1 = string.Format("select UserName from tblUserMaster where UserId={0}", distinctValues.Rows[i][0]);
                    string sql1 = string.Format("select b.FirstName as UserName  from tblUserMaster as a left outer join  tbluserdetail as  b on  a.UserId=b.UserId where a.UserId={0}", distinctValues.Rows[i][0]);                    
                    DataTable usernametable = operation.GetTable4Command(sql1);
                    if (usernametable.Rows.Count > 0 && Convert.ToString(distinctValues.Rows[i][0]) != "0")
                    {

                        DataRow dr = finaldata.NewRow();
                        dr["userid"] = distinctValues.Rows[i][0];
                        dr["username"] = usernametable.Rows[0][0];
                        finaldata.Rows.Add(dr);
                    }
                }
            }

            DataView view1 = new DataView(dtadmission);
            DataTable distinctValues1 = view.ToTable(true, "modified_by");
            for (int i = 0; i < distinctValues1.Rows.Count; i++)
            {
                if (Convert.ToString(distinctValues1.Rows[i][0]) != "")
                {
                    //string sql1 = string.Format("select UserName from tblUserMaster where UserId={0}", distinctValues1.Rows[i][0]);
                    string sql1 = string.Format("select b.FirstName as UserName  from tblUserMaster as a left outer join  tbluserdetail as  b on  a.UserId=b.UserId where a.UserId={0}", distinctValues1.Rows[i][0]);                    
                    DataTable usernametable = operation.GetTable4Command(sql1);
                    if (usernametable.Rows.Count > 0 && Convert.ToString(distinctValues1.Rows[i][0]) != "0")
                    {

                        DataRow dr = finaldata.NewRow();
                        dr["userid"] = distinctValues1.Rows[i][0];
                        dr["username"] = usernametable.Rows[0][0];
                        finaldata.Rows.Add(dr);

                    }
                }
            }

            DataView view2 = new DataView(finaldata);
            DataTable distinctValues2 = view2.ToTable(true, "userid", "username");
            for (int i = 0; i < distinctValues2.Rows.Count; i++)
            {
                // Comment: Denver
                //ilist.Add(Convert.ToString(distinctValues2.Rows[i]["userid"]).Trim() + "|" + Convert.ToString(distinctValues2.Rows[i]["username"]).Trim().ToUpper());
                ilist.Add(Convert.ToString(distinctValues2.Rows[i]["userid"]).Trim() + "|" + Convert.ToString(distinctValues2.Rows[i]["username"]).Trim().ToUpper());

            }
            //DataTable temp1 = dtadmission.Select(true, "created_by");

        }
        catch (Exception ex)
        {

        }
        return ilist;

    }
    public void createhtmlDailyCollection(DataTable dt, DataTable dt2, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            string date = (string)HttpContext.Current.Session["date"];
            decimal Cash3 = 0, Cheque3 = 0, Online3 = 0, DD3 = 0, Card3 = 0;
            decimal Cash = 0, Cheque = 0, Online = 0, DD = 0, Card = 0;
            decimal Cash1 = 0, Cheque1 = 0, Online1 = 0, DD1 = 0, Card1 = 0;
            decimal Cash2 = 0, Cheque2 = 0, Online2 = 0, DD2 = 0, Card2 = 0;
            string strg = "";
            string Username = "";

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            decimal Total = 0, CancelTotal = 0, Total2 = 0, Total3 = 0, Total4 = 0;
            // int count = 1;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
            OperationClass operation = new OperationClass();
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
            sb.Append("<td>");
            sb.Append("<div align='center' style='width:900px; font-size:21px; font-weight:bold; font-family:algerian;'>" + SchoolName + "</div>");
            sb.Append("<div align='center' style='width:900px; font-size:15px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
            sb.Append("<div align='center' style='width:900px;font-weight:bold; font-family:calibri;'><font size='3px'>" + HearderName + "-" + date + "</font></div></td></tr>");


            sb.Append("<br/><br/>");
            if (dt != null)
            {
                Int32 columncount = dt.Columns.Count - MinusColumn;
                sb.Append("<Table border='1'  borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                if (dt.Rows.Count <= 65536)
                {
                    int count = 1;
                    // sb.Append("<TD colspan='" + (dt.Columns.Count + 1) + "'>");



                    sb.Append("</td></TR><tr><td colspan='14'  align='center'></td></tr><TR>");
                    sb.Append("<td>Sr.No.</td>");
                    for (Int32 z = 0; z < columncount-5; z++)
                    {
                        sb.Append("<Td align='center' style='font-weight:bold;'>");
                        sb.Append("<B>");
                        sb.Append(dt.Columns[z].ColumnName);
                        sb.Append("</B>");
                        sb.Append("</Td>");
                    }
                    sb.Append("</TR>");

                    // Get DataTable Column's Row 
                    foreach (DataRow row in dt.Rows)
                    {
                        //Write in new row 
                        sb.Append("<TR>");
                        sb.Append("<td>" + count + "</td>");
                        for (int i = 0; i <= columncount - 6; i++)
                        {
                            if (i == 6)
                            {
                                sb.Append("<Td align='right'>");
                                Total2 += Convert.ToDecimal(row[i]);
                            }
                            else
                                sb.Append("<Td align='left'>");
                            if (i == 0)
                            {
                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }

                            if (i == 8)
                            {
                                if (Convert.ToString(row["paymode"]) == "3")
                                {
                                    Username = operation.ExecuteScalar4Command(string.Format("select upper(name) as name from tbladmissionfeemaster where applicant_type='{0}'", Convert.ToString(row["User Name"])));
                                    //sb.Append(Username);
                                }
                                else
                                {
                                    Username = operation.ExecuteScalar4Command(string.Format("select upper(firstname) as name from tblUserDetail where userid={0}", Convert.ToString(row["User Name"])));
                                    //sb.Append(Username);
                                }
                            }

                            if (Convert.ToString(row["paymode"]) == "1" && i == 7)
                                Cash1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "3" && i == 7)
                                Online1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "2" && i == 7)
                                Cheque1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "4" && i == 7)
                                DD1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "5" && i == 7)
                                Card1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);

                            if (i == 0)
                            {
                                sb.Append(strg);
                            }
                            else if (i == 8)
                            {
                                //Username = operation.ExecuteScalar4Command(string.Format("select name as name from tbladmissionfeemaster where applicant_type='{0}'", Convert.ToString(row["user"])));
                                sb.Append(Username);
                            }
                            else
                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                            sb.Append("</Td>");

                        }
                        sb.Append("</TR>");
                        count++;
                    }
                    sb.Append("<TR>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cash&emsp;&emsp;" + Cash1 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cheque&emsp;&emsp;" + Cheque1 + "</Td>");
                    
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DD1 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Card1 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Online&emsp;&emsp;" + Online1 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Total&emsp;&emsp;" + Total2 + "</Td>");
                    sb.Append("</TR>");
                }
                sb.Append("</Table>");
                sb.Append("</font>");
            }
            sb.Append("<br/><br/>");
            if (dt2 != null)
            {
                Int32 columncount = dt2.Columns.Count - MinusColumn;
                sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                if (dt2.Rows.Count <= 65536)
                {
                    int count = 1;
                    // sb.Append("<TD colspan='" + (dt2.Columns.Count + 1) + "'>");


                    sb.Append("</td></TR><tr><td colspan='14'  align='center'>" + dt2.Rows[0]["Batch_code"] + "</td></tr><TR>");
                    sb.Append("<td>Sr.No.</td>");
                    for (Int32 z = 0; z < columncount - 1; z++)
                    {
                        sb.Append("<Td align='center' style='font-weight:bold;'>");
                        sb.Append("<B>");
                        sb.Append(dt2.Columns[z].ColumnName);
                        sb.Append("</B>");
                        sb.Append("</Td>");
                    }
                    sb.Append("</TR>");

                    // Get DataTable Column's Row 
                    foreach (DataRow row in dt2.Rows)
                    {
                        //Write in new row 
                        sb.Append("<TR>");
                        sb.Append("<td>" + count + "</td>");
                        for (int i = 0; i <= columncount - 2; i++)
                        {
                            if (i == 12)
                            {
                                sb.Append("<Td align='right'>");
                                Total3 += Convert.ToDecimal(row[i]);
                            }
                            else
                                sb.Append("<Td align='left'>");
                            if (i == 6)
                            {
                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }
                            if (Convert.ToString(row["paymode"]) == "1" && i == 7)
                                Cash2 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "3" && i == 7)
                                Online2 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "2" && i == 7)
                                Cheque2 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "4" && i == 7)
                                DD2 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "5" && i == 7)
                                Card2 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            if (i == 6)
                            {
                                sb.Append(strg);
                            }
                            else
                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                            sb.Append("</Td>");

                        }
                        sb.Append("</TR>");
                        count++;
                    }
                    sb.Append("<TR>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cash&emsp;&emsp;" + Cash2 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cheque&emsp;&emsp;" + Cheque2 + "</Td>");
                    
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DD2 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Card2 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Online&emsp;&emsp;" + Online2 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Total&emsp;&emsp;" + Total3 + "</Td>");
                    sb.Append("</TR>");
                }
                sb.Append("</Table>");
                sb.Append("</font>");
            }
            sb.Append("<br/><br/>");

            decimal alltotal = Total + Total2 + Total3 + Total4;
            decimal Cashall = 0, Chequeall = 0, Onlineall = 0, DDall = 0, Cardall = 0;
            Cashall = Cash + Cash1 + Cash2 + Cash3;
            Chequeall = Cheque1 + Cheque2 + Cheque3 + Cheque;
            Onlineall = Online + Online1 + Online2 + Online3;
            DDall = DD + DD1 + DD2 + DD3;
            Cardall = Card + Card1 + Card2 + Card3;
            sb.Append("<br/><br/>");
            sb.Append("<table  border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'>");
            sb.Append("<tr><td colspan='12' align='center'><b>TOTAL</b></td></tr>");
            sb.Append("<TR>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cash&emsp;&emsp;" + Cashall + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cheque&emsp;&emsp;" + Chequeall + "</Td>");
            
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DDall + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Cardall + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Online&emsp;&emsp;" + Onlineall + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Total&emsp;&emsp;" + alltotal + "</Td>");
            sb.Append("</TR>");
            sb.Append("</Table>");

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


    private void NormalExcelFileCollection(string MinusColumn)
    {
        try
        {
            string moti = "Daily Collection UserWise Report";
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            DataTable dta = (DataTable)HttpContext.Current.Session["Cancel"];
            decimal Cash1 = 0, Cheque1 = 0, Online1 = 0, DD1 = 0, Card1 = 0;
            string date = (string)HttpContext.Current.Session["date"];
            string strg = "";

            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=DailyCollectionReportUserwise_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='color:blue;width:100%; font-family:algerian;font-size:20px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
                //context.Response.Write("<div align='center'  style='width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + date + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + moti + " :- " + date + "</div>");
                //context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'>Academic Year:-" + Acadmicyear + "</div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");
                context.Response.Write("<tr><td align='center' colspan='9'><b>Collection Details</b></td></tr>");
                context.Response.Write("<TR>");

                decimal Total = 0, CancelTotal = 0, Cash = 0, Cheque = 0, online = 0, DD = 0, Card = 0;
                string Username = "";

                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo-5; i++)
                    {
                        context.Response.Write("<Td>");
                        context.Response.Write("<B>");
                        context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo-5; i++)
                        {
                            if (i == 6)
                            {
                                context.Response.Write("<Td>");
                                Total += Convert.ToDecimal(row[i]);
                            }
                            else
                                context.Response.Write("<Td style='text-align:left;'>");

                            if (i == 8)
                            {
                                if (Convert.ToString(row["paymode"]) == "3")
                                {
                                    Username = operation.ExecuteScalar4Command(string.Format("select upper(name) as name from tbladmissionfeemaster where applicant_type='{0}'", Convert.ToString(row["User Name"])));
                                    //context.Response.Write(Username);
                                }
                                else
                                {
                                    Username = operation.ExecuteScalar4Command(string.Format("select upper(firstname) as name from tblUserDetail where userid={0}", Convert.ToString(row["User Name"])));
                                    // context.Response.Write(Username);
                                }
                            }

                            if (i == 0)
                            {
                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }

                            if (Convert.ToString(row["paymode"]) == "1" && i == 7)
                                Cash += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "3" && i == 7)
                                online += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "2" && i == 7)
                                Cheque += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "4" && i == 7)
                                DD += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "5" && i == 7)
                                Card += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            
                            if (i == 0)
                            {
                                context.Response.Write(strg);
                            }
                            else if (i == 8)
                            {
                                context.Response.Write(Username);
                            }
                            else
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cash&emsp;&emsp;" + Cash + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cheque&emsp;&emsp;" + Cheque + "</Td>");

                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DD + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Card + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>Online&emsp;&emsp;" + online + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Total&emsp;&emsp;" + Total + "</Td>");
                    context.Response.Write("</TR>");
                }
                context.Response.Write("</Table>");

                if (dta != null)
                {
                    if (dta.Rows.Count > 0)
                    {
                        context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                        if (dta.Rows.Count <= 65536)
                        {
                            int ColumnNo = dta.Columns.Count;
                            if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                                ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                            for (int i = 0; i < ColumnNo; i++)
                            {
                                context.Response.Write("<Td>");
                                context.Response.Write("<B>");
                                context.Response.Write(dta.Columns[i].ColumnName.ToUpper());
                                context.Response.Write("</B>");
                                context.Response.Write("</Td>");
                            }
                            context.Response.Write("</TR>");
                            foreach (DataRow row in dta.Rows)
                            {
                                context.Response.Write("<TR>");
                                for (int i = 0; i < ColumnNo; i++)
                                {
                                    if (i == 9)
                                    {
                                        context.Response.Write("<Td>");
                                        CancelTotal += Convert.ToDecimal(row[i]);
                                    }
                                    else
                                        context.Response.Write("<Td style='text-align:left;'>");

                                    if (Convert.ToString(row["paymode"]) == "1" && i == 8)
                                        Cash1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                                    else if (Convert.ToString(row["paymode"]) == "3" && i == 8)
                                        Online1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                                    else if (Convert.ToString(row["paymode"]) == "2" && i == 8)
                                        Cheque1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                                    else if (Convert.ToString(row["paymode"]) == "4" && i == 8)
                                        DD1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                                    else if (Convert.ToString(row["paymode"]) == "5" && i == 8)
                                        Card1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);

                                    context.Response.Write(row[i].ToString());
                                    context.Response.Write("</Td>");
                                }
                                context.Response.Write("</TR>");
                            }
                            context.Response.Write("<TR>");
                            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cash&emsp;&emsp;" + Cash1 + "</Td>");
                            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>Cheque&emsp;&emsp;" + Cheque1 + "</Td>");

                            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DD1 + "</Td>");
                            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Card1 + "</Td>");
                            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>Online&emsp;&emsp;" + Online1 + "</Td>");
                            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>Total&emsp;&emsp;" + CancelTotal + "</Td>");
                            context.Response.Write("</TR>");
                        }
                        context.Response.Write("</Table>");
                    }
                }

                context.Response.Write("</font>");
                context.Response.Flush();
                context.Response.End();

            }
        }
        catch (Exception ex)
        {

        }
    }



    private void NormalExcelFileCollection1(string MinusColumn)
    {
        try
        {
            string moti = "Daily Collection UserWise Report";
            DataTable dtadmission11 = (DataTable)HttpContext.Current.Session["dt11"];
            DataTable dtadmission22 = (DataTable)HttpContext.Current.Session["dt12"];
            DataTable dtadmission33 = (DataTable)HttpContext.Current.Session["dt13"];
            DataTable dtadmission44 = (DataTable)HttpContext.Current.Session["dt14"];
            //decimal Cash1 = 0, Cheque1 = 0;
            string date = (string)HttpContext.Current.Session["date"];
            string strg = "";

            decimal Total3 = 0, Cash3 = 0, Cheque3 = 0, Online3 = 0, DD3 = 0, Card3 = 0;
            decimal Total = 0, CancelTotal = 0, Cash = 0, Cheque = 0, online = 0, DD = 0, Card = 0;
            decimal Total1 = 0, Cash1 = 0, Cheque1 = 0, Online1 = 0, DD1 = 0, Card1 = 0;
            decimal Total2 = 0, Cash2 = 0, Cheque2 = 0, Online2 = 0, DD2 = 0, Card2 = 0;
            string Username = "";

            HttpContext context = HttpContext.Current;
            context.Response.Clear();
            context.Response.ClearContent();
            context.Response.ClearHeaders();
            context.Response.Buffer = true;
            context.Response.ContentType = "application/vnd.ms-excel";
            context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            context.Response.AddHeader("content-disposition", "attachment;filename=DailyCollectionReportUserWiseReport_" + DateTime.Now + ".xls");
            context.Response.ContentEncoding = Encoding.UTF8;
            context.Response.Charset = "";
            context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
            context.Response.Write("<BR><BR><BR>");
            OperationClass operation = new OperationClass();
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            context.Response.Write("<div align='center'  style='width:100%; font-family:algerian;font-size:20px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
            context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
            //context.Response.Write("<div align='center'  style='width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + date + "</div>");
            context.Response.Write("<div align='center'  style='width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + moti + " :- " + date + "</div>");
            //context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'>Academic Year:-" + Acadmicyear + "</div>");
            context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");
            context.Response.Write("<tr><td align='center' colspan='9'><b>Collection Details</b></td></tr>");




            if (dtadmission11 != null)
            {
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");


                context.Response.Write("<TR><TD align='center' colspan='9'>" + dtadmission11.Rows[0]["Batch_Code"] + "</TD></TR>");

                if (dtadmission11.Rows.Count <= 65536)
                {
                    dtadmission11.Columns["Std/Div"].ColumnName = "Standard/Div";
                    int ColumnNo = dtadmission11.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo -3; i++)
                    {
                        context.Response.Write("<Td>");
                        context.Response.Write("<B>");
                        context.Response.Write(dtadmission11.Columns[i].ColumnName.ToUpper());
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dtadmission11.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo -3; i++)
                        {
                            if (i == 6)
                            {
                                context.Response.Write("<Td>");
                                Total1 += Convert.ToDecimal(row[i]);
                            }
                            else
                                context.Response.Write("<Td style='text-align:left;'>");
                            if (i == 8)
                            {
                                if (Convert.ToString(row["paymode"]) == "3")
                                {
                                    Username = operation.ExecuteScalar4Command(string.Format("select upper(name) as name from tbladmissionfeemaster where applicant_type='{0}'", Convert.ToString(row["User Name"])));
                                    //context.Response.Write(Username);
                                }
                                else
                                {
                                    Username = operation.ExecuteScalar4Command(string.Format("select upper(firstname) as name from tblUserDetail where userid={0}", Convert.ToString(row["User Name"])));
                                   // context.Response.Write(Username);
                                }
                            }
                            if (i == 0)
                            {
                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }

                            if (Convert.ToString(row["paymode"]) == "1" && i == 7)
                                Cash1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "3" && i == 7)
                                Online1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "2" && i == 7)
                                Cheque1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "4" && i == 7)
                                DD1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "5" && i == 7)
                                Card1 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);

                            if (i == 0)
                            {
                                context.Response.Write(strg);
                            }
                            else if (i == 8)
                            {
                                context.Response.Write(Username);
                            }

                            else
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cash&emsp;&emsp;" + Cash1 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cheque&emsp;&emsp;" + Cheque1 + "</Td>");

                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DD1 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Card1 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>Online&emsp;&emsp;" + Online1 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Total&emsp;&emsp;" + Total1 + "</Td>");
                    context.Response.Write("</TR>");
                }
                context.Response.Write("</Table>");
            }
            context.Response.Write("<BR><BR><BR>");
            if (dtadmission22 != null)
            {
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");


                context.Response.Write("<TR><TD align='center' colspan='9'>" + dtadmission22.Rows[0]["Batch_Code"] + "</TD></TR>");

                if (dtadmission22.Rows.Count <= 65536)
                {
                    dtadmission22.Columns["Std/Div"].ColumnName = "Standard/Div";
                    int ColumnNo = dtadmission22.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo -3; i++)
                    {
                        context.Response.Write("<Td>");
                        context.Response.Write("<B>");
                        context.Response.Write(dtadmission22.Columns[i].ColumnName.ToUpper());
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dtadmission22.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo -3; i++)
                        {
                            if (i == 6)
                            {
                                context.Response.Write("<Td>");
                                Total2 += Convert.ToDecimal(row[i]);
                            }
                            else
                                context.Response.Write("<Td style='text-align:left;'>");

                            if (i == 8)
                            {
                                if (Convert.ToString(row["paymode"]) == "3")
                                {
                                    Username = operation.ExecuteScalar4Command(string.Format("select upper(name) as name from tbladmissionfeemaster where applicant_type='{0}'", Convert.ToString(row["User Name"])));
                                    //context.Response.Write(Username);
                                }
                                else
                                {
                                    Username = operation.ExecuteScalar4Command(string.Format("select upper(firstname) as name from tblUserDetail where userid={0}", Convert.ToString(row["User Name"])));
                                    //context.Response.Write(Username);
                                }
                            }

                            if (i == 0)
                            {
                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }

                            if (Convert.ToString(row["paymode"]) == "1" && i == 7)
                                Cash2 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "3" && i == 7)
                                Online2 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "2" && i == 7)
                                Cheque2 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "4" && i == 7)
                                DD2 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "5" && i == 7)
                                Card2 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);

                            if (i == 0)
                            {
                                context.Response.Write(strg);
                            }
                            else if (i == 8)
                            {
                                context.Response.Write(Username);
                            }
                            else
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cash&emsp;&emsp;" + Cash2 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cheque&emsp;&emsp;" + Cheque2 + "</Td>");

                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DD2 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Card2 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>Online&emsp;&emsp;" + Online2 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Total&emsp;&emsp;" + Total2 + "</Td>");
                    context.Response.Write("</TR>");
                }
                context.Response.Write("</Table>");
            }
            context.Response.Write("<BR><BR><BR>");
            if (dtadmission33 != null)
            {
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");

                context.Response.Write("<TR><TD align='center' colspan='9'>" + dtadmission33.Rows[0]["Batch_Code"] + "</TD></TR>");

                if (dtadmission33.Rows.Count <= 65536)
                {
                    dtadmission33.Columns["Std/Div"].ColumnName = "Standard/Div";
                    int ColumnNo = dtadmission33.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo -3; i++)
                    {
                        context.Response.Write("<Td>");
                        context.Response.Write("<B>");
                        context.Response.Write(dtadmission33.Columns[i].ColumnName.ToUpper());
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dtadmission33.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo -3; i++)
                        {
                            if (i == 6)
                            {
                                context.Response.Write("<Td>");
                                Total3 += Convert.ToDecimal(row[i]);
                            }
                            else
                                context.Response.Write("<Td style='text-align:left;'>");

                            if (i == 8)
                            {
                                if (Convert.ToString(row["paymode"]) == "3")
                                {
                                    Username = operation.ExecuteScalar4Command(string.Format("select upper(name) as name from tbladmissionfeemaster where applicant_type='{0}'", Convert.ToString(row["User Name"])));
                                   // context.Response.Write(Username);
                                }
                                else
                                {
                                    Username = operation.ExecuteScalar4Command(string.Format("select upper(firstname) as name from tblUserDetail where userid={0}", Convert.ToString(row["User Name"])));
                                   // context.Response.Write(Username);
                                }
                            }

                            if (i == 0)
                            {
                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }

                            if (Convert.ToString(row["paymode"]) == "1" && i == 7)
                                Cash3 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "3" && i == 7)
                                Online3 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "2" && i == 7)
                                Cheque3 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "4" && i == 7)
                                DD3 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "5" && i == 7)
                                Card3 += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);

                            if (i == 0)
                            {
                                context.Response.Write(strg);
                            }
                            else if (i == 8)
                            {
                                context.Response.Write(Username);
                            }
                            else
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cash&emsp;&emsp;" + Cash3 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cheque&emsp;&emsp;" + Cheque3 + "</Td>");

                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DD3 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Card3 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>Online&emsp;&emsp;" + Online3 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Total&emsp;&emsp;" + Total3 + "</Td>");
                    context.Response.Write("</TR>");
                }
                context.Response.Write("</Table>");

            }

            context.Response.Write("<BR><BR><BR>");

            if (dtadmission44 != null)
            {
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");

                context.Response.Write("<TR><TD align='center' colspan='9'>" + dtadmission44.Rows[0]["Batch_Code"] + "</TD></TR>");

                if (dtadmission44.Rows.Count <= 65536)
                {
                    dtadmission44.Columns["Std/Div"].ColumnName = "Standard/Div";
                    int ColumnNo = dtadmission44.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo-3; i++)
                    {
                        context.Response.Write("<Td>");
                        context.Response.Write("<B>");
                        context.Response.Write(dtadmission44.Columns[i].ColumnName.ToUpper());
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dtadmission44.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo-3; i++)
                        {
                            if (i == 6)
                            {
                                context.Response.Write("<Td>");
                                Total += Convert.ToDecimal(row[i]);
                            }
                            else
                                context.Response.Write("<Td style='text-align:left;'>");

                            if (i == 8)
                            {
                                if (Convert.ToString(row["paymode"]) == "3")
                                {
                                    Username = operation.ExecuteScalar4Command(string.Format("select upper(name) as name from tbladmissionfeemaster where applicant_type='{0}'", Convert.ToString(row["User Name"])));
                                    //context.Response.Write(Username);
                                }
                                else
                                {
                                    Username = operation.ExecuteScalar4Command(string.Format("select upper(firstname) as name from tblUserDetail where userid={0}", Convert.ToString(row["User Name"])));
                                    //context.Response.Write(Username);
                                }
                            }

                            if (i == 0)
                            {
                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }

                            if (Convert.ToString(row["paymode"]) == "1" && i == 7)
                                Cash += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "3" && i == 7)
                                online += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "2" && i == 7)
                                Cheque += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "4" && i == 7)
                                DD += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                            else if (Convert.ToString(row["paymode"]) == "5" && i == 7)
                                Card += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);

                            if (i == 0)
                            {
                                context.Response.Write(strg);
                            }
                            else if (i == 8)
                            {
                                context.Response.Write(Username);
                            }
                            else
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cash&emsp;&emsp;" + Cash + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cheque&emsp;&emsp;" + Cheque + "</Td>");

                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + DD + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + Card + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>Online&emsp;&emsp;" + online + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Total&emsp;&emsp;" + Total + "</Td>");
                    context.Response.Write("</TR>");
                }
                context.Response.Write("</Table>");

            }

            //if (dta != null)
            //{
            //    if (dta.Rows.Count > 0)
            //    {
            //        context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
            //        if (dta.Rows.Count <= 65536)
            //        {
            //            int ColumnNo = dta.Columns.Count;
            //            if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
            //                ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
            //            for (int i = 0; i < ColumnNo; i++)
            //            {
            //                context.Response.Write("<Td>");
            //                context.Response.Write("<B>");
            //                context.Response.Write(dta.Columns[i].ColumnName.ToUpper());
            //                context.Response.Write("</B>");
            //                context.Response.Write("</Td>");
            //            }
            //            context.Response.Write("</TR>");
            //            foreach (DataRow row in dta.Rows)
            //            {
            //                context.Response.Write("<TR>");
            //                for (int i = 0; i < ColumnNo; i++)
            //                {
            //                    if (i == 9)
            //                    {
            //                        context.Response.Write("<Td>");
            //                        CancelTotal += Convert.ToDecimal(row[i]);
            //                    }
            //                    else
            //                        context.Response.Write("<Td style='text-align:left;'>");

            //                    if (Convert.ToString(row[8]).ToLower() == "cash" && i == 8)
            //                        Cash1 += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);
            //                    else if (Convert.ToString(row[8]).ToLower() == "cheque" && i == 8)
            //                        Cheque1 += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);

            //                    context.Response.Write(row[i].ToString());
            //                    context.Response.Write("</Td>");
            //                }
            //                context.Response.Write("</TR>");
            //            }
            //            context.Response.Write("<TR>");
            //            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash1 + "</Td>");
            //            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + Cheque1 + "</Td>");
            //            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;" + CancelTotal + "</Td>");
            //            context.Response.Write("</TR>");
            //        }
            //        context.Response.Write("</Table>");
            //    }
            //}
            decimal alltotal = Total + Total1 + Total2 + Total3;
            decimal cashall = Cash + Cash1 + Cash2 + Cash3;
            decimal chequeall = Cheque + Cheque1 + Cheque2 + Cheque3;
            decimal onlineall = online + Online1 + Online2 + Online3;
            decimal ddall = DD + DD1 + DD2 + DD3;
            decimal cardall = Card + Card1 + Card2 + Card3;

            context.Response.Write("</font>");
            context.Response.Write("<BR><BR>");
            context.Response.Write("<table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'>");
            context.Response.Write("<TR><td colspan='9' align='center'>TOTAL</td></tr>");
            context.Response.Write("<TR>");
            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cash&emsp;&emsp;" + cashall + "</Td>");
            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Cheque&emsp;&emsp;" + chequeall + "</Td>");

            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>DD&emsp;&emsp;" + ddall + "</Td>");
            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>UPI&emsp;&emsp;" + cardall + "</Td>");
            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='2'>Online&emsp;&emsp;" + onlineall + "</Td>");
            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='1'>Total&emsp;&emsp;" + alltotal + "</Td>");
            context.Response.Write("</TR></table>");
            context.Response.Flush();
            context.Response.End();


        }
        catch (Exception ex)
        {

        }
    }

}